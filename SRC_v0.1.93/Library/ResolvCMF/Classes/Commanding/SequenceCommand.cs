using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Resolv.CMF.Entities;
using Resolv.CMF;


namespace Resolv.CMF.Commanding
{
    public class SequenceCommand : Command, IEnumerable
    {
        protected List<Command> _commands;

        #region Constructors

        public SequenceCommand(string label, string description, CMFEnvironment environment, bool executeInBatch = true)
            : base(label, description, null, environment, executeInBatch)
        {
            // Instantiate a SequenceUndo command and link it to this sequence. It will 
            // automatically iterate backwards over the commands in this collection, 
            // calling each command's undo.
            new SequenceUndoCommand(this, environment, executeInBatch);
        }


        #endregion Constructors

        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            return _commands.GetEnumerator();
        }

        #endregion

        public Command this[int index]
        {
            get
            {
                return _commands[index];
            }
        }

        public int CommandsCount
        {
            get
            {
                if (_commands == null)
                    return 0;
                else
                    return _commands.Count;
            }
        }

        public void AddCommand(Command command)
        {
            if (_commands == null)
                    _commands = new List<Command>();

            if (command.Status == CommandStatus.Executed)
            {
                if(_commands.Count == 0)
                    this._status = CommandStatus.Executed;
            }
            else
            {
                if(this._status == CommandStatus.Executed)
                    this._status = CommandStatus.ParticallyExecuted;
            }

            _commands.Add(command);
        }

        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result = 0;

            // STEP 1: Check State and Quit if nothing to do
            if (CommandsCount == 0)
                return OperationResult.Success | OperationResult.Cancelled;

            // STEP 2: Perform each command
            foreach (Command command in _commands)
            {
                OperationResult commandResult = command.Execute();

                if (commandResult.IsSuccess())
                {
                    result |= OperationResult.Success;
                }
                else
                {
                    //TODO: Consider: shoudn't the whole set stop execute if one command fails?
                    //Also, once a command fails, shoudn't we revert any previous changes made by this
                    //set? Maybe CommandSet should be refactored to represent a logic group of commands
                    //rather than a real list of commands??
                    result &= ~OperationResult.Success;
                    result |= OperationResult.Failure;
                }

                if (commandResult.IsDataChanged())
                    result |= OperationResult.DataChanged;

                // Append messages from sub-command to overall result
                if (command.ResultMessagesCount > 0)
                {
                    if (messages == null)
                        messages = new MessageCollection();

                    messages.Add(command.ResultMessages);
                }

                // Quit further processing if an operation failed
                if (!result.IsSuccess())
                {
                    return result;
                }
            }

            return result;
        
        }


        protected override void OnEnvironmentChange(CMFEnvironment previousEnvironment)
        {
            base.OnEnvironmentChange(previousEnvironment);

            // Synchronise undo command
            if (UndoCommand is SequenceUndoCommand)
                UndoCommand.Environment = Environment;
        }

        protected override void OnLabelChange(string previousLabel)
        {
            base.OnLabelChange(previousLabel);

            // Synchronise undo command
            if (UndoCommand is SequenceUndoCommand)
                ((SequenceUndoCommand)UndoCommand).RefreshLabel();
        }
    }
}
