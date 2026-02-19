using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Resolv.CMF.Entities;
using Resolv.CMF;


namespace Resolv.CMF.Commanding
{

    public enum CommandStatus : int
    {
        Uninitialized = 0,
        Initialized = 1,
        Executed = 2,
        ParticallyExecuted = 3 //Or rename this to "Executing", this should be used with a Sequence Command where some it's command chain has already executed.
    }


    public abstract class Command
    {
        private string _label;
        private string _description;
        private Command _undoCommand;
        private Command _redoCommand;

        private OperationResult _result;
        private MessageCollection _resultMessages;

        private CMFEnvironment _environment;
        private bool _executeInBatch;

        protected CommandStatus _status = CommandStatus.Uninitialized;


        protected Command()
        {
        }

        protected Command(string label, string description, Command redoCommand, CMFEnvironment environment, bool executeInBatch = true) 
            : this()
        {
            this.InitializeCommand(label, description, redoCommand, environment);
            _executeInBatch = executeInBatch;
        }

        protected void InitializeCommand(string label, string description, Command redoCommand, CMFEnvironment environment)
        {
            if (environment == null)
                throw new ArgumentNullException("environment");

            _environment = environment;

            _label = Label;
            _description = Description;

            _redoCommand = redoCommand;

            if (_redoCommand != null)
                _redoCommand.UndoCommand = this;

            _status = CommandStatus.Initialized;            
        }


        public Command UndoCommand
        {
            get { return _undoCommand; }
            set {
                if (_undoCommand == value)
                    return;

                if (_undoCommand != null)
                    _undoCommand.RedoCommand = null;

                _undoCommand = value;

                if (_undoCommand != null)
                    _undoCommand.RedoCommand = this;
            }
        }

        public Command RedoCommand
        {
            get { return _redoCommand; }
            protected set { _redoCommand = value; }
        }

        public string Label
        {
            get { return _label; }
            set {
                if (_label != value)
                {
                    string previousValue = _label;
                    _label = value;

                    OnLabelChange(previousValue);
                }
            
            }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public CMFEnvironment Environment
        {
            get { return _environment; }
            set {
                if (_environment != value)
                {
                    CMFEnvironment previousValue = value;
                    _environment = value;

                    OnEnvironmentChange(previousValue);
                }
            }
        }

        public CommandStatus Status
        {
            get { return _status; }
        }

        /// <summary>
        /// Gets or Sets an option that specifies whether this command should use the 
        /// linked Environment (if available) to perform actions as part of a Batch Edit. 
        /// 
        /// This can be used by event listers to prevent unnecessary refreshes and actions 
        /// being performed on events. It can also be used to prevent event listeners trying 
        /// to work on Entities whose properties are in an inconsistent state due to a 
        /// multiple-step operation that requires setting several properties in sequence.
        /// </summary>
        public bool ExecuteInBatch
        {
            get { return _executeInBatch; }
            set { 
                if (_executeInBatch != value) 
                {
                    _executeInBatch = value;
                    OnExecuteInBatchChange(!value); 
                }
            }
        }


        public bool CanUndo
        {
            get { return (_undoCommand != null); }
        }

        public OperationResult Result
        {
            get { return (_result); }
            protected set { _result = value; }
        }

        public MessageCollection ResultMessages
        {
            get 
            { 
                if (_resultMessages == null)
                    _resultMessages = new MessageCollection();

                return _resultMessages; 
            }
            protected set { _resultMessages = value; }
        }

        public int ResultMessagesCount
        {
            get
            {
                if (_resultMessages == null)
                    return 0;
                else
                    return _resultMessages.Count;
            }
        }

        public OperationResult Execute()
        {
            // STEP 1: Initialise Variables
                _resultMessages = null;

            // STEP 2: Begin batch edit if asked/is possible.
                bool bCloseBatchOnFinish = 
                    this._executeInBatch && 
                    this._environment != null && 
                    this._environment.TryBatchEditBegin();  // Will begin batch edit if not already in progress (and return true only if a batch edit was started)

            // STEP 3: Perform command and get result
                _result = PerformCommand(ref _resultMessages);

            // STEP 4: Close batch edit if required
                if (bCloseBatchOnFinish)
                    _environment.BatchEditFinish();

            // STEP 5: Update status if command successful
                if (_result.IsSuccess())
                {
                    _status = CommandStatus.Executed;
                }

            // RETURN: Result of command
            return _result;
        }

        public OperationResult Undo()
        {
            // Initialise Vars
            OperationResult result;

            // STEP 1: Perform undo command if defined, and if this command 
            //         executed
            if (_undoCommand != null)
            {
                if (_status == CommandStatus.Executed)
                {
                    result = _undoCommand.Execute();

                    if (result.IsSuccess())
                        _status = CommandStatus.Initialized;                    
                }
                else
                {
                    // Nothing to do - we are "undone" already
                    result = OperationResult.Success | OperationResult.Cancelled;
                }
            }
            else
            {
                // YZ: We label this as success - because, certain sequence commands 
                // will have one or more commands in it's queue that have no undo
                result = OperationResult.Success | OperationResult.Cancelled;   
            }

            return result;
        }


        protected abstract OperationResult PerformCommand(ref MessageCollection messages);



        protected virtual void OnEnvironmentChange(CMFEnvironment previousEnvironment)
        {
            // Do nothing
        }

        protected virtual void OnExecuteInBatchChange(bool previousValue)
        {
            // Do nothing
        }

        protected virtual void OnLabelChange(string previousLabel)
        {
            // Do nothing
        }

        #region static methods

        public static void ExecuteCommandAndAddToSequence(Command commandToExecute, SequenceCommand sequence)
        {
            if (commandToExecute != null)
            {
                if (commandToExecute.Status != CommandStatus.Executed)
                    commandToExecute.Execute();
                sequence.AddCommand(commandToExecute);
            }
        }

        #endregion
    }
}
