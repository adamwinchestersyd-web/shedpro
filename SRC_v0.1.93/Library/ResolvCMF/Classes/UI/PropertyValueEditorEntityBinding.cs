using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Text;

using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF;
using Resolv.CMF.Commanding;

namespace Resolv.CMF.UI
{
    /// <summary>
    /// EventArgs class for various *ing events for operations in progress. Provides 
    /// mechanism for event listeners to cancel the operation(s).
    /// </summary>
    public class PreviewOperationArgs : EventArgs
    {
        public PreviewOperationArgs(bool cancelOperation)
        {
            this.CancelOperation = cancelOperation;
        }

        public bool CancelOperation
        {
            get;
            set;
        }
    }


    /// <summary>
    /// EventArgs class for various events for external operation handlers
    /// </summary>
    public class ExternalOperationArgs : EventArgs
    {
        public ExternalOperationArgs()
        {
        }

        public ExternalOperationArgs(OperationResult result, bool isHandled, MessageCollection messages)
        {
            this.Result = result;
            this.IsHandled = isHandled;
            this.Messages = messages;
        }


        /// <summary>
        /// Event listeners should set this to TRUE to prevent further processing
        /// </summary>
        public bool IsHandled
        {
            get;
            set;
        }

        /// <summary>
        /// It is up to event handlers to set the operation result here
        /// </summary>
        public OperationResult Result
        {
            get;
            set;
        }

        /// <summary>
        /// Allows event handlers to store a list of messages for display 
        /// to the user
        /// </summary>
        public MessageCollection Messages
        {
            get;
            set;
        }

    }


    /// <summary>
    /// EventArgs class for various events for completion of operations
    /// </summary>
    public class CompletedOperationArgs : EventArgs
    {
        public CompletedOperationArgs()
        {
        }

        public CompletedOperationArgs(OperationResult result, MessageCollection messages)
        {
            this.Result = result;
            this.Messages = messages;
        }

        public CompletedOperationArgs(ExternalOperationArgs argsSource)
        {
            if (argsSource != null)
            {
                this.Result = argsSource.Result;
                this.Messages = argsSource.Messages;
            }
        }


        /// <summary>
        /// Result of operation
        /// </summary>
        public OperationResult Result
        {
            get;
            set;
        }

        /// <summary>
        /// Collection of messages returned by the operation. Listeners may choose 
        /// to display these to the user
        /// </summary>
        public MessageCollection Messages
        {
            get;
            set;
        }

    }



    #region Event Handler Delegates

    /// <summary>
    /// Event Handler signature for property value editor's ValueChanged event
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void ValueChangedEventHandler(object sender, PVEValueChangedArgs e);

    /// <summary>
    /// Event handler signature for property value editor's various *ing events
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void PreviewOperationEventHandler(object sender, PreviewOperationArgs e);

    /// <summary>
    /// Event halder signature for external operation events (i.e. events which request that an 
    /// external listener perform the actual operation).
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="args"></param>
    public delegate void ExternalOperationEventHandler(object sender, ExternalOperationArgs e);



    public delegate void EntitiesChangedEventHandler(object sender, NotifyCollectionChangedEventArgs e);


    #endregion



    public abstract class PropertyValueEditorEntityBinding
    {
        #region Field Declarations

        private string _propertyName;
        private bool _isAutoUpdate;


        private CMFEnvironment _environment;
        private Property _property;

        private PropertyValuePolicy _propertyValuePolicy;
        private PropertySettings _propertySettings;

        private PropertyValue _propertyValueStored;

        private EntitySelection _entities;

        private IPropertyValueEditor _editorControl;
        private bool _isDisplayValueChanging;

        #endregion // Field Declarations



        #region Event Declarations

        public event EventHandler IsDisplayValueChangingFlagChanged;

        public event EntitiesChangedEventHandler EntitiesChanged;
        
        /// <summary>
        /// Raised when the property value changes
        /// </summary>
        public event EntityPropertyChangedEventHandler PropertyValueChanged;

        /// <summary>
        /// Raised when the bound ValuePolicy changes
        /// </summary>
        public event EntityPropertyValuePolicyChangedEventHandler PropertyValuePolicyChanged;

        /// <summary>
        /// Raised when the bound Property changes
        /// </summary>
        public event EventHandler PropertyDefinitionChanged;

        /// <summary>
        /// Raised when the linked Property changes
        /// </summary>
        public event EventHandler LinkedPropertyDefinitionChanged;

        /// <summary>
        /// Event raised before commit action takes place. Event listeners have the 
        /// opportunity to cancel the operation.
        /// </summary>
        public event PreviewOperationEventHandler PreviewCommit;


        /// <summary>
        /// Event raised after commit operation has returned. Raised regardless 
        /// of whether operation was successful or not. It is up to listeners 
        /// to examine the args to see whether operation succeeded.
        /// </summary>
        public event PVECompletedOperationEventHandler Committed;
        public event PVECompletedOperationEventHandler CommitFailed;


        /// <summary>
        /// Event raised before Revert is about to take place. Event 
        /// listeners have the opportunity to cancel the operation. Revert operation 
        /// returns the current (working) value of the editor control to the value 
        /// currently stored in the underlying entity/entities. Typically this is 
        /// done on pressing ESC
        /// </summary>
        public event PreviewOperationEventHandler PreviewRevert;


        /// <summary>
        /// Event raised after revert operation has returned. Raised regardless 
        /// of whether operation was successful or not. It is up to listeners 
        /// to examine the args to see whether operation succeeded.
        /// </summary>
        public event PVECompletedOperationEventHandler Reverted;
        public event PVECompletedOperationEventHandler RevertFailed;



        #endregion // Event Declarations



        #region Constructors

        protected PropertyValueEditorEntityBinding()
        {
        }

        #endregion



        #region Public Properties

        public bool UseCommands
        {
            get;
            set;
        }

        /// <summary>
        /// Returns TRUE whilst a notification of display value change is being 
        /// raised for any reason (property value changed, or being reverted etc)
        /// </summary>
        public bool IsDisplayValueChanging
        {
            get { return _isDisplayValueChanging; }
            protected set
            {
                bool changed = (_isDisplayValueChanging != value);

                _isDisplayValueChanging = value;

                if (changed)
                {
                    this.OnIsDisplayValueChangingFlagChanged();
                }
            }
        }

        /// <summary>
        /// Ensures that the IsDisplayValueChanging flag is set. Returns TRUE if 
        /// it was previously un-set (and will need restoring to its previous value)
        /// </summary>
        /// <returns></returns>
        protected bool FlagDisplayValueChanging(out bool previousValue)
        {
            previousValue = this.IsDisplayValueChanging;
            this.IsDisplayValueChanging = true;
            return !previousValue;      // Returns TRUE if previousValue was false (and we have changed the value of the flag)
        }


        public bool IsAutoUpdate
        {
            get { return _isAutoUpdate; }
            set
            {
                if (value == _isAutoUpdate)
                    return;

                _isAutoUpdate = value;

                if (_isAutoUpdate)
                {
                    // Perform Refresh
                    DoRevert();
                }
            }
        }


        /// <summary>
        /// Gets the Environment in use by the current selection 
        /// of entities
        /// </summary>
        public CMFEnvironment Environment
        {
            get 
            {
                if ((Entities != null) && (Entities.Environment != null))
                    return Entities.Environment;
                else
                    return _environment;
            }
            set
            {
                _environment = value;

                // TODO: Invalidate property reference / ensure System hasn't changed etc
            }
        }


        public CMFSystem System
        {
            get
            { 
                CMFEnvironment env = this.Environment;
                return (env != null) ? env.System : null;
            }
        }


        // TODO: Implement convenience shortcut for binding to a single entity
        /*
        public Entity Entity
        {
        }
         * */

        public EntitySelection Entities
        {
            get { return _entities; }
            set
            {
                if (_entities == value)
                    return;

                // detach event listener from previous collection
                if (_entities != null)
                {
                    _entities.CollectionChanged -= new NotifyCollectionChangedEventHandler(OnEntitiesCollectionChanged);
                    _entities.EntityPropertyChanged -= new EntityPropertyChangedEventHandler(OnEntitiesPropertyValueChanged);
                    _entities.EntityPropertyValuePolicyChanged -= new EntityPropertyValuePolicyChangedEventHandler(OnEntitiesPropertyValuePolicyChanged);
                }

                // Replace selection reference
                _entities = value;

                // Attach event listener to collection
                if (_entities != null)
                {
                    _entities.CollectionChanged += new NotifyCollectionChangedEventHandler(OnEntitiesCollectionChanged);
                    _entities.EntityPropertyChanged += new EntityPropertyChangedEventHandler(OnEntitiesPropertyValueChanged);
                    _entities.EntityPropertyValuePolicyChanged += new EntityPropertyValuePolicyChangedEventHandler(OnEntitiesPropertyValuePolicyChanged);
                }

                // Attempt to load property reference now that we have a reference to a CMFSystem and Environment
                DoRefreshProperty();

                // Invalidate any previously cached property value
                InvalidateCachedValues();

                // RAISE: Selection Changed Event
                OnEntitiesChanged( new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset) );

                // RAISE: Reverted event - and clear any in-progress edit(s)
                this.Revert();
            }
        }



        private void InvalidateCachedValues()
        {
            _propertyValueStored = null;
        }

        public IPropertyValueEditor EditorControl
        {
            get { return _editorControl; }
            set
            {
                if (_editorControl != value)
                {
                    if (_editorControl != null)
                        UnbindEditorControl(_editorControl);

                    _editorControl = value;

                    if (_editorControl != null)
                        BindEditorControl(_editorControl);
                }
            }
        }

        /// <summary>
        /// Gets or sets the property being bound to
        /// </summary>
        public Property Property
        {
            get { return _property; }
            set
            {
                if (_property == value)
                    return;

                _property = value;
                _propertyName = (_property != null) ? _property.Name : "";

                // Raise a "Property Definition Changed" event
                OnPropertyDefinitionChanged(new EventArgs());

                if (IsAutoUpdate)
                {
                    DoRevert();        // Refresh Property Editor display
                }
            }
        }



        private void DoRefreshProperty()
        {
            if (!String.IsNullOrEmpty(_propertyName) && this.System != null)
            {
                if ((_property == null) || (_property.Name != _propertyName))
                {
                    // TODO: Figure out a scheme for determining which domain to use for loading properties. Perhaps the Environment should contain a default domain?
                    this.Property = this.Environment.Properties.GetItem(this.Environment.Root.Id, _propertyName);
                }
            }
        }

        public PropertyValue PropertyValue
        {
            get 
            {
                if ((_propertyValueStored == null) || (_propertyValueStored.IsIndeterminate))
                {
                    if ((_entities != null) && (_property != null))
                    {
                        _propertyValueStored = _entities.GetPropertyValue(_property);
                    }

                    //if (_propertyValueStored == null)
                    //{
                    //    _propertyValueStored = new IndeterminatePropertyValue(null, _property, "Could not get property value");
                    //}
                }

                return _propertyValueStored; 
            }
            set
            {
                // STEP 1: Check to see if specific value is equal to the value currently stored in the 
                //         entity/entities.
                    if (PropertyValue.ValueEquals(this.PropertyValue, value))
                        return;

                // STEP 2: Assign value to property, using command(s) if applicable
                    DoSetPropertyValue(value, PropertySetArgs.SystemSpecifiedValue);
            }
        }


        public PropertyValuePolicy PropertyValuePolicy
        {
            get { return _propertyValuePolicy; }
            set
            {
                if (!PropertyValuePolicy.ValueEquals(_propertyValuePolicy, value))
                {
                    _propertyValuePolicy = value;
                    OnPropertyValuePolicyChanged(new EntityPropertyValuePolicyChangedArgs(null, this.Property));
                }
            }
        }

        public CompletedOperationArgs OperationArgs
        {
            get;
            set;
        }

        #endregion Public Properties



        #region Public Methods


        public PropertySetResult Commit()
        {
            IPropertyValueEditor editor = this.EditorControl;
            PropertyValue editorValue = (editor != null) ? editor.Value : null;
            string editorValueStringDiagnostic = (editorValue != null) ? editorValue.ToString() : "(ERR: NULL VALUE!!)";
            string editorPropertyName = (editor != null && editor.DataSource != null && editor.DataSource.Property != null) 
                ? editor.DataSource.Property.Name 
                : "ERR: Cannot determine property bound to editor";

            Debug.Print("PropertyValueEditorEntityBinding.Commit(): Property=\"{0}\" Value to Commit=\"{1}\"", editorPropertyName, editorValueStringDiagnostic);

            // STEP 1: FLAG that a display value change is taking place
                this.IsDisplayValueChanging = true;

            // STEP 2: RAISE Preview event and provide opportunity for listeners to cancel operation
                PreviewOperationArgs previewArgs = new PreviewOperationArgs(false);
                    OnPreviewCommit(previewArgs);

                // Abort if requested
                if (previewArgs.CancelOperation)
                {
                    Debug.Print("PropertyValueEditorEntityBinding.Commit(): ABORTING (Cancelled by preview event handler)");
                    this.IsDisplayValueChanging = false;

                    return new PropertySetResult((OperationResult.Success | OperationResult.Cancelled), this.PropertyValue);
                }

            // STEP 3: Perform actual commit and prepare event args for next step
                PropertySetResult commitResult = DoCommit();
                CompletedOperationArgs operationArgs = new CompletedOperationArgs(commitResult.Status, commitResult.Messages);
                OperationArgs = operationArgs;
                Debug.Print("PropertyValueEditorEntityBinding.Commit(): Commit Result={0}", commitResult.Status);

            // STEP 4: If operation successful, raise Committed event
                if (operationArgs.Result.IsSuccess())
                {
                    PropertyValue currentPropertyValue = (editor != null && editor.DataSource != null)
                        ? editor.DataSource.PropertyValue
                        : null;

                    Debug.Print(
                        "PropertyValueEditorEntityBinding.Commit(): Committed Successfully. RAISING OnCommitted. Property Value=\"{0}\"", 
                        (currentPropertyValue != null) ? currentPropertyValue.ToString() : "ERR: Could not get DataSource Property Value"
                        );
                    OnCommitted(operationArgs);    
                }
                else if (operationArgs.Result.IsValidResult())
                {
                    Debug.Print("PropertyValueEditorEntityBinding.Commit(): Commit FAILED!!!. RAISING OnCommitFailed");
                    OnCommitFailed(operationArgs);
                } 
                else
                {
                    throw new Exception("Unexpected result from property value commit operation");
                }

            // STEP 5: FLAG that display value change is no longer occurring
                this.IsDisplayValueChanging = false;

            // RETURN: Result of operation
            Debug.Print("PropertyValueEditorEntityBinding.Commit(): Done");
            return new PropertySetResult(operationArgs.Result, commitResult.PreviousValue, operationArgs.Messages);
        }


        public OperationResult Revert()
        {
            // STEP 1: FLAG that a display value change is taking place
                this.IsDisplayValueChanging = true;

            // STEP 2: RAISE Preview event and provide opportunity for listeners to cancel operation
                PreviewOperationArgs previewArgs = new PreviewOperationArgs(false);
                OnPreviewRevert(previewArgs);

                // Abort if requested
                if (previewArgs.CancelOperation)
                {
                    this.IsDisplayValueChanging = false;
                    return (OperationResult.Success | OperationResult.Cancelled);
                }

            // STEP 3: RAISE DoRevert event and request that a listener 
            //         do the work
                OperationResult revertResult = DoRevert();
                CompletedOperationArgs operationArgs = new CompletedOperationArgs(revertResult, null);
                OperationArgs = operationArgs;

            // STEP 4: If operation successful, raise Reverted event
                if (operationArgs.Result.IsSuccess())
                {
                    // OPTION 3a: Success! RAISE Reverted event if the revert was not cancelled
                    if (!operationArgs.Result.IsCancelled())
                    {
                        OnReverted(operationArgs);                            
                    }
                }
                else if (operationArgs.Result.IsValidResult())
                {
                    // OPTION 3b: Failure! RAISE RevertFailed event
                    OnRevertFailed(operationArgs);
                }
                else
                {
                    // TODO: Determine whether there should be a third "Aborted" result for OperationResult. Probably makes sense?
                    throw new Exception("Unexpected result from PerformRevert()");
                }

            // STEP 5: FLAG that display value change is no longer happening
                this.IsDisplayValueChanging = false;

            // RETURN: Result of revert
            return revertResult;
        }

        #endregion



        protected virtual void OnPreviewCommit(PreviewOperationArgs e)
        {
            // STEP 1: RAISE PreviewCommit event and allow listeners to 
            //         "cancel" Commit operation
            if (this.PreviewCommit != null)
                this.PreviewCommit(this, e);
        }

        protected virtual void OnCommitted(CompletedOperationArgs e)
        {
            bool previousFlagValue;
            this.FlagDisplayValueChanging(out previousFlagValue);

            if (this.Committed != null)
                this.Committed(this, e);

            this.IsDisplayValueChanging = previousFlagValue;
        }

        protected virtual void OnCommitFailed(CompletedOperationArgs e)
        {
            if (this.CommitFailed != null)
                this.CommitFailed(this, e);
        }

        protected virtual void OnPreviewRevert(PreviewOperationArgs e)
        {
            // STEP 1: RAISE PreviewCommit event and allow listeners to 
            //         "cancel" Commit operation
            if (this.PreviewRevert != null)
                this.PreviewRevert(this, e);
        }
        
        protected virtual void OnReverted(CompletedOperationArgs e)
        {
            bool previousFlagValue;
            this.FlagDisplayValueChanging(out previousFlagValue);

            if (this.Reverted != null)
                this.Reverted(this, e);

            this.IsDisplayValueChanging = previousFlagValue;
        }

        protected virtual void OnRevertFailed(CompletedOperationArgs e)
        {
            if (this.RevertFailed != null)
                this.RevertFailed(this, e);
        }

        protected virtual void OnEntitiesChanged(NotifyCollectionChangedEventArgs e)
        {
            bool previousFlagValue;
            this.FlagDisplayValueChanging(out previousFlagValue);

            if (this.EntitiesChanged != null)
                this.EntitiesChanged(this, e);

            this.IsDisplayValueChanging = previousFlagValue;
        }

        protected virtual void OnPropertyValueChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            bool previousFlagValue;
            this.FlagDisplayValueChanging(out previousFlagValue);

            if (this.PropertyValueChanged != null)
                this.PropertyValueChanged(sender, e);

            this.IsDisplayValueChanging = previousFlagValue;
        }

        protected void OnPropertyValuePolicyChanged(EntityPropertyValuePolicyChangedArgs e)
        {
            if (this.PropertyValuePolicyChanged != null)
                this.PropertyValuePolicyChanged(this, e);
        }

        protected void OnPropertyDefinitionChanged(EventArgs e)
        {
            if (this.PropertyDefinitionChanged != null)
                this.PropertyDefinitionChanged(this, e);
        }

        protected void OnLinkedPropertyDefinitionChanged(EventArgs e)
        {
            if (this.LinkedPropertyDefinitionChanged != null)
                this.LinkedPropertyDefinitionChanged(this, e);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        protected virtual void OnEditorValueChanged(object sender, PVEValueChangedArgs args)
        {
            // Do nothing
        }

        protected virtual void BindEditorControl(IPropertyValueEditor editor)
        {
            if (editor == null)
                return;

            editor.ValueChanged += new ValueChangedEventHandler(OnEditorValueChanged);

            editor.DataSource = this;
        }

        protected virtual void UnbindEditorControl(IPropertyValueEditor editor)
        {
            if (editor == null)
                return;

            editor.ValueChanged -= new ValueChangedEventHandler(OnEditorValueChanged);

            if (editor.DataSource == this)
                editor.DataSource = null;
        }

        protected virtual PropertySetResult DoCommit()
        {
            // STEP 1: Check input and init vars
            IPropertyValueEditor editor = this.EditorControl;
            if (editor == null)
                return new PropertySetResult(
                    (OperationResult.Failure | OperationResult.SystemError),
                    this.PropertyValue,
                    MessageType.SystemError,
                    "Cannot commit changes due to misconfiguration",
                    "The PropertyValueEditorEntityBinding has not been correctly initialised with a reference to a PropertyValueEditor control",
                    "ERR_NOPVE"
                );

            // STEP 2: Abort if nothing to do
                if (!editor.IsValueChanged)
                    return new PropertySetResult((OperationResult.Success | OperationResult.Cancelled), this.PropertyValue);

            // STEP 3: If value has changed, attempt to parse user input as new Property Value
                PropertySetResult result;
                if (editor.IsValueValid)
                {
                    // OPTION 3a: Working value of editor is valid. Attempt to perform set
                    result = this.DoSetPropertyValue(editor.Value, PropertySetArgs.UserSpecifiedValue);

                    // Merge in any (warning) messages from editor parsing/validation (editor.ValidationMessages) 
                    // ahead of any messages from PerformSetPropertyValue
                    if ((editor.ValidationMessages != null) && (editor.ValidationMessages.Count > 0))
                    {
                        var messages = new MessageCollection(editor.ValidationMessages);
                        messages.Add(result.Messages);

                        result = new PropertySetResult( result.Status, result.PreviousValue, messages );
                    }
                }
                else
                {
                    // OPTION 3b: Working value of editor is NOT valid. Return failure and include validation messages
                    result = new PropertySetResult(
                        (OperationResult.Failure | OperationResult.ValidationError),
                        this.PropertyValue,
                        editor.ValidationMessages
                    );
                }

            // RETURN: Result
            return result;

        }

        protected virtual OperationResult DoRevert()
        {
            // STEP 1: Check input and abort if we cannot continue
                IPropertyValueEditor editor = this.EditorControl;
                if (editor == null)
                    return (OperationResult.Failure | OperationResult.SystemError);

            // STEP 2: Revert editor's working value to current property value
                editor.Value = this.PropertyValue;

            // RETURN: Information about Revert
            return(OperationResult.Success | OperationResult.DataChanged);
        }

        protected virtual PropertySetResult DoSetPropertyValue(PropertyValue value, PropertySetArgs setArgs)
        {
            // STEP 1: Check state and abort if we cannot continue
            if (_property == null)
                throw new InvalidOperationException("Cannot perform property assignment with PropertyValueEditorEntityBinding until .Property reference is set");

            // STEP 2: Initialise variables
                // 2a) Store current value so that it can be added to the final result as the "previous value"
                var previousValue = this.PropertyValue.ShallowCopy();

                // 2b) Get property title for use in messages
                string propertyTitle = _propertySettings != null ? _propertySettings.Title : _property.Name;

                // 2c) Init flags
                bool isManualBatch = false;
                OperationResult result = OperationResult.UNINITIALIZED;
                MessageCollection messages = new MessageCollection();

            // STEP 3: Generate sequence command if necessary
                SequenceCommand sequenceCommand = null;

                if (Environment != null)
                {
                    if (UseCommands)
                    {
                        sequenceCommand = new SequenceCommand(
                            String.Format("Set {0}", propertyTitle),
                            String.Format("Changed the \"{0}\" property", propertyTitle),
                            Environment,
                            true
                        );
                    }
                    else
                    {
                        isManualBatch = !Environment.IsBatchEditInProgress;
                        if (isManualBatch)
                            Environment.BatchEditBegin();
                    }
                }

            // STEP 4: Perform property assignments
                foreach (Entity entity in this.Entities)
                {
                    //YingZ: I think this was a serious bug? So far the property value
                    //has not yet been associated with an entity, so if we set the value right now
                    //we will be setting an 'incomplete' value and this will come to bite us later
                    //when we attempt to save
                    
                    // D.S. TODO: Move this code into the Entity SetPropertyValue method to achieve true "value semantics"
                    PropertyValue valueForSaving = value.ShallowCopy(entity.ToEntitySelection());


                    if (sequenceCommand != null)
                    {
                        // Add command to sequence
                        sequenceCommand.AddCommand(
                            GetNewValueSetCommand(
                                String.Format("Set {0} property", _property.Name),
                                "",
                                _property,
                                valueForSaving,
                                entity,
                                setArgs
                            )
                        );
                    }
                    else
                    {
                        // Perform direct set
                        PropertySetResult setResult = entity.SetPropertyValue(_property, valueForSaving, setArgs);

                        // TODO: Provide a method in PropertySetResult to merge PropertySetResults
                        // TEMP CODE
                        result = result | setResult.Status;
                        if (setResult.MessageCount > 0)
                            messages.Add(setResult.Messages);
                    }
                }

            // STEP 5: Complete batch
                if (Environment != null)
                {
                    if (sequenceCommand != null)
                    {
                        // OPTION 5a: We prepared a sequence of commands. Execute 
                        //            it and get results
                            result = sequenceCommand.Execute();

                            if (sequenceCommand.ResultMessagesCount > 0)
                                messages.Add(sequenceCommand.ResultMessages);

                            // Append (executed) sequence command to command history
                            Environment.CommandQueue.AddCommand(sequenceCommand);
                    }
                    else if (isManualBatch)
                    {
                        // We did not use commands. End the batch manually
                            Environment.BatchEditFinish();
                    }
                }

            // RETURN: Property Set Result
            return new PropertySetResult(result, previousValue, messages);
        }

        protected abstract Command GetNewValueSetCommand(string label, string description, Property property, PropertyValue value, Entity entity, PropertySetArgs args);


        /// <summary>
        /// Overridable method called when entity selection is changed
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected virtual void OnEntitiesCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // RAISE: Selection Changed Event
            OnEntitiesChanged(e);
        }

        /// <summary>
        /// Overrideable method called when property value changed in bound entities
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        protected virtual void OnEntitiesPropertyValueChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Check state and abort if nothing to do.
                if (_property == null)
                    return;     // Without property we don't know whether to bother 
                                // refreshing our editor or not

                if (this.Entities == null)
                    return;     // If our entities collection has been emptied then we won't 
                                // know whether to refresh or not

            // STEP 2: Check to see if the property that has changed is the one we are 
            //         interested in
                if (!e.Property.Equals(_property))
                    return;

            // STEP 3: Check to ensure that the property change has come from one of our selected entities
                if (!this.Entities.Contains(e.Entity))
                    return;

            // STEP 3: Invalidate stored value
                InvalidateCachedValues();

            // STEP 4: Raise event to notify editor control (if it's listening)
                OnPropertyValueChanged(sender, e);
        }


        protected virtual void OnEntitiesPropertyValuePolicyChanged(object sender, EntityPropertyValuePolicyChangedArgs e)
        {
            // STEP 1: Check state and abort if nothing to do.
                if (_property == null)
                    return;     // Without property we don't know whether to bother 
                                // refreshing our editor or not

            // STEP 2: Check to see if the property that has changed is the one we are 
            //         interested in
                if (!e.Property.Equals(_property))
                    return;

            // STEP 3: Check to ensure that the property change has come from one of our selected entities
                if (e.Entity != null && !this.Entities.Contains(e.Entity))
                    return;

            // STEP 4: Refresh property value policy
                this.PropertyValuePolicy = this.Entities.GetPropertyValuePolicy(_property);
        }

        protected virtual void OnIsDisplayValueChangingFlagChanged()
        {
            EventHandler handler = this.IsDisplayValueChangingFlagChanged;
            if (handler != null)
            {
                handler.Invoke(this, EventArgs.Empty);    
            }
        }
    }
}
