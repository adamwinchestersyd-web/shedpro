using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.UI.WPF.ValueEditors;
using Resolv.Extensions.System;

namespace Resolv.CMF.UI.WPF.PropertyValueEditors
{
    public class SimplePropertyValueEditor : Control, IPropertyValueEditor, IValueEditorErrorDisplay, IValueEditorCollection
    {
        public const string PART_EditorControl = "PART_EditorControl";


        #region Field Declarations

        private IValueEditorSelector _valueEditorSelector;

        private ValueEditorInputHandlerBase _inputHandler;

        private SimplePropertyValueEditorEntityBinding _dataSource = null;

        private ContentPresenter _editorControlPresenter;

        private MessageCollection _valueParsingMessages;
        private OperationResult _valueParsingResult;

        private PropertyValue _value;
        private bool _valueIsValid;
        private bool _valueIsChanged;

        private bool _ignoreEditorControlChanges;

        private IValueEditor _valueEditorControl;

        #endregion // Field Declarations

        

        //#region Dependency Properties

        //public static readonly DependencyProperty ValueProperty =
        //    DependencyProperty.Register(
        //        "Value",
        //        typeof(object),
        //        typeof(SimplePropertyValueEditor),
        //        new FrameworkPropertyMetadata(ValuePropertyChangedCallback)
        //    );


        //protected static void ValuePropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        //{
        //    var control = d as SimplePropertyValueEditor;
        //    Debug.Print("ValuePropertyChangedCallback: {0} ({1}) [{2} -> {3}]", new object[] { d, control, e.OldValue, e.NewValue });

        //    if ((control == null) || (control.EditorControl == null) || (control.EditorControl.Adapter == null))
        //    {
        //        Debug.Print("ValuePropertyChangedCallback: ABORTING due to no EditorControl, or no EditorControl Adapter");
        //        return;
        //    }

        //    control.EditorControl.Adapter.ValueCommitted = e.NewValue;
        //}

        //#endregion


        #region Constructors

        static SimplePropertyValueEditor()
        {
            // Specify CLR type for WPF ControlTemplate
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(SimplePropertyValueEditor),
                new FrameworkPropertyMetadata(typeof(SimplePropertyValueEditor))
            );
        }

        public SimplePropertyValueEditor()
        {
        }

        #endregion  // Constructors



        #region Public Properties

        
        public IValueEditorSelector ValueEditorSelector
        {
            get { return _valueEditorSelector ?? (_valueEditorSelector = DefaultValueEditorSelector.Instance); }
            set { _valueEditorSelector = value; }
        }

        public ValueEditorInputHandlerBase InputHandler
        {
            get { return _inputHandler; }
            set
            {
                if (_inputHandler == value)
                    return;

                // Unlink previous input handler
                if (_inputHandler != null)
                    _inputHandler.Control = null;

                // Store current input handler
                _inputHandler = value;

                // Link current input handler
                if (_inputHandler != null)
                    _inputHandler.Control = this;
            }
        }


        
        public IValueEditor ValueEditorControl
        {
            get { return _valueEditorControl; }
            set
            {
                // STEP 1: ABORT if nothing to do
                    if (_valueEditorControl == value)
                        return;

                // STEP 2: Unsubscribe from events raised by previous editor control
                    if ((_valueEditorControl != null) && (_valueEditorControl.Adapter != null))
                    {
                        _valueEditorControl.Adapter.ValueWorkingChanged -= new EventHandler(HandleEditorControlValueWorkingChanged);
                    }

                // STEP 3: Store reference to editor control
                    var editorControlPrevious = _valueEditorControl;
                    _valueEditorControl = value;

                // STEP 4: Initialise new editor control / set up binding
                    if (_valueEditorControl != null)
                    {
                        //var property = _value.Property;
                        //var propertySettings = _value.PropertySettings;
                        var propertyValuePolicy = this.DataSource.Entities.GetPropertyValuePolicy(_value.Property) as SimplePropertyValuePolicy;
                        var valuePolicy = (propertyValuePolicy != null)
                            ? propertyValuePolicy.ValuePolicy
                            : null;

                        var valueNative = this._value as SimplePropertyValue;
                        object itemValue = (valueNative != null) ? valueNative.Value : null;

                        // Initialise value adapter
                        _valueEditorControl.Adapter = new ValueEditorAdapter(this._value, valuePolicy);
                        _valueEditorControl.Adapter.ValueWorkingChanged += new EventHandler(HandleEditorControlValueWorkingChanged);
                        _valueEditorControl.Adapter.ValueCommitted = itemValue;  // Set this after wiring events
                    }

                // STEP 5: RAISE an event to say that the control has been added/changed
                    ValueEditorCollectionChangeType changeType = ValueEditorCollectionChangeType.ItemChanged;
                    if (_valueEditorControl != null && editorControlPrevious == null)
                        changeType = ValueEditorCollectionChangeType.ItemAdded;
                    else if (_valueEditorControl == null && editorControlPrevious != null)
                        changeType = ValueEditorCollectionChangeType.ItemRemoved;

                    OnValueEditorCollectionChanged(new ValueEditorCollectionItemEventArgs(null, changeType, this._valueEditorControl, editorControlPrevious));

                // STEP 6: Display the control
                    if (_editorControlPresenter != null)
                    {
                        _editorControlPresenter.Content = _valueEditorControl;
                    }
            }
        }


        public bool RefreshEditorControl()
        {
            // STEP 1: Check state / ABORT if nothing to do
                if (this._dataSource == null)
                    return false;

                if (_editorControlPresenter == null)
                    return false;

                if (_editorControlPresenter.Content != null)
                    return false;

            // STEP 2: Determine type of editor to use
                var propertyValueNative = this._value as SimplePropertyValue;
                object value = null;

                if (propertyValueNative != null)
                    value = propertyValueNative.Value;
                else if (this._value is IndeterminatePropertyValue)
                    value = ((IndeterminatePropertyValue)this._value).Label;

                

                var propertyValuePolicy = this._dataSource.Entities.GetPropertyValuePolicy(_value.Property) as SimplePropertyValuePolicy;
                var valuePolicy = (propertyValuePolicy != null)
                    ? propertyValuePolicy.ValuePolicy
                    : null;

                IValueEditor editor = this.ValueEditorSelector.GetValueEditor(_value, value, valuePolicy);

            // STEP 4: Store references to the active editor control and its adapter
                this.ValueEditorControl = editor;

            // RETURN: Success
            return true;
        }

        #endregion // Public Properties




        #region IValueEditorErrorDisplay Members

        public void ShowErrorDisplay(CompletedOperationArgs args)
        {
            ErrorDisplayHelper.ShowErrorDisplay(args, this);
        }

        public void ClearErrorDisplay()
        {
            ErrorDisplayHelper.ClearErrorDisplay(this);
        }

        #endregion



        #region IPropertyValueEditor Members

        public event ValueChangedEventHandler ValueChanged;

        protected virtual void OnValueChanged(PVEValueChangedArgs e)
        {
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }



        public PropertyValueEditorEntityBinding DataSource
        {
            get { return _dataSource; }
            set
            {
                var valueNative = Converters.CastTo<SimplePropertyValueEditorEntityBinding>(
                    value,
                    ensureNonNull: false,
                    exceptionTemplate: "Invalid PropertyValueEditorEntityBinding. SimplePropertyValueEditoor expects a binding of type SimplePropertyValueEditorEntityBinding"
                );

                if (_dataSource == value)
                    return;

                var dataSourcePrevious = _dataSource;
                _dataSource = valueNative;

                UnbindDataSource(dataSourcePrevious);
                BindDataSource(_dataSource);

                // Refresh value/binding
                this.Value = (_dataSource != null)
                                ? _dataSource.PropertyValue
                                : null;
            }
        }


        /// <summary>
        /// Returns TRUE if the display value is being changed by the system. This 
        /// will return TRUE if the binding has flagged a change in progress, or 
        /// if the control's code has flagged a change in progress.
        /// </summary>
        public bool IsDisplayValueChanging
        {
            get
            {
                var dataSource = this.DataSource;
                if (dataSource != null && dataSource.IsDisplayValueChanging)
                {
                    return true;
                }

                return this._isDisplayValueChanging;
            }
            protected set { this._isDisplayValueChanging = value; }
        }
        private bool _isDisplayValueChanging;


        public bool IsValueChanged
        {
            get
            {
                return _valueIsChanged;

                //if (this.DataSource != null)
                //    return !Entities.PropertyValue.ValueEquals(this.Value, this.DataSource.PropertyValue);

                //return false;
            }
        }

        public bool IsValueValid
        {
            get { return _valueIsValid; }
            protected set
            {
                //if (_valueIsValid == value)
                //    return;
                
                _valueIsValid = value;

                if (_valueIsValid)
                    ClearErrorDisplay();
                else
                    ShowErrorDisplay(new CompletedOperationArgs(this._valueParsingResult, this._valueParsingMessages));
            }
        }

        public MessageCollection ValidationMessages
        {
            get
            {
                return _valueParsingMessages;
            }
        }


        #region IPropertyValueDisplay Implementation

        public PropertyValue Value
        {
            get
            {
                return _value;
            }
            set
            {
                // STEP 1: Check Input
                    var valueSimple = value as SimplePropertyValue;
                    if ((valueSimple == null && value != null) && !(value.IsIndeterminate))
                        throw new ArgumentException("Property Value must be a SimplePropertyValue or Indeterminate Property Value");

                    // Value will not be null as previous test excludes the possibility of null values

                // STEP 2: ABORT if nothing to do
                    if (PropertyValue.ValueEquals(_value, value))
                        return;

                // STEP 3: Record previous value
                    PropertyValue valuePrevious = (_value != null) ? _value.ShallowCopy() : null;

                // STEP 4: Store new property value
                    _value = value;    // Cached value
                    _valueParsingResult = OperationResult.Success;
                    _valueParsingMessages = null;
                    this.IsValueValid = true;

                // STEP 5: DISPLAY value in editor control
                    // Display value (this will result in a call to this setter again, 
                    // but with an equal value)
                    if (this.ValueEditorControl != null && this.ValueEditorControl.Adapter != null)
                    {
                        try
                        {
                            _ignoreEditorControlChanges = true;
                            this.ValueEditorControl.Adapter.ValueWorking = (valueSimple != null) ? valueSimple.Value : null;    
                        }
                        finally
                        {
                            _ignoreEditorControlChanges = false;    
                        }
                    }

                // STEP 5: RAISE a ValueChanged event
                    Property property = this.DataSource != null ? this.DataSource.Property : null;
                    OnValueChanged(
                        new PVEValueChangedArgs(property, valuePrevious, _value)
                    );
            }
        }

        #endregion // IPropertyValueDisplay Implementation


        #endregion // IPropertyValueEditor Members




        #region Event Handlers

        /// <summary>
        /// Get references to named parts of control template on application
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _editorControlPresenter = GetTemplateChild(PART_EditorControl) as ContentPresenter;

            if (_editorControlPresenter == null)
                throw new InvalidOperationException(String.Format("Control Template for Property Sheet is missing required Panel {0}", PART_EditorControl));

            RefreshEditorControl();
        }


        void HandleEditorControlValueWorkingChanged(object sender, EventArgs e)
        {
            // Handle user changes to working value in editor control and apply them to the collection. Committing immediately

            // STEP 1: ABORT if nothing to do
                if (this._ignoreEditorControlChanges)
                    return;

            // STEP 2: Get reference to property (needed to parse string)
                Property property = this.DataSource != null ? this.DataSource.Property : null;
                if (property == null)
                    return;

                var adapter = sender as ValueEditorAdapter;
                if (adapter == null)
                    return;

            // STEP 4: Update Value (if valid) -or- RAISE ValueChanged event manually
                if (adapter.ValueWorkingIsValid)
                {
                    // OPTION 4a: Value is Valid - use property setter to update members
                    this.Value = new SimplePropertyValue(new EntitySelection(property.Domain), property, adapter.ValueWorking);
                }
                else
                {
                    // OPTION 4b: Value is NOT valid. Update members manually
                    // FLAG: Current Value not valid
                    _value = new IndeterminatePropertyValue(this.DataSource.Entities, property, "(invalid value)"); // TODO: Consider implementing InvalidPropertyValue() class

                    _valueParsingMessages = adapter.ValidationMessages;
                    _valueParsingResult = OperationResult.Failure | OperationResult.ValidationError;
                    this.IsValueValid = false;

                    // RAISE ValueChanged event manually
                    OnValueChanged(
                        new PVEValueChangedArgs(property, _value, null)
                    );
                }

            // STEP 5: FLAG that value is changed
            _valueIsChanged = true;
        }



        private void UnbindDataSource(PropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            if (datasource.EditorControl == this)
            {
                datasource.EditorControl = null;
            }

            datasource.EntitiesChanged -= new EntitiesChangedEventHandler(OnDatasourceEntitiesChanged);
            datasource.PropertyValueChanged -= new Entities.EntityPropertyChangedEventHandler(OnDatasourcePropertyChanged);
            datasource.PropertyValuePolicyChanged -= new EntityPropertyValuePolicyChangedEventHandler(OnPropertyValuePolicyChanged);
            datasource.Reverted -= new PVECompletedOperationEventHandler(OnDataSourceReverted);
            datasource.Committed -= new PVECompletedOperationEventHandler(OnDataSourceCommitted);

        }

        private void BindDataSource(PropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            datasource.EditorControl = this;

            datasource.EntitiesChanged += new EntitiesChangedEventHandler(OnDatasourceEntitiesChanged);
            datasource.PropertyValueChanged += new Entities.EntityPropertyChangedEventHandler(OnDatasourcePropertyChanged);
            datasource.PropertyValuePolicyChanged += new EntityPropertyValuePolicyChangedEventHandler(OnPropertyValuePolicyChanged);
            datasource.Reverted += new PVECompletedOperationEventHandler(OnDataSourceReverted);
            datasource.Committed += new PVECompletedOperationEventHandler(OnDataSourceCommitted);
        }

        void OnDatasourceEntitiesChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
			// TODO: Consider whether any action is needed here
            // Get value from Binding
            //this.Value = this.DataSource.PropertyValue.ShallowCopy();

            // Revert
            //this.DataSource.Revert();
        }

        void OnPropertyValuePolicyChanged(object sender, EventArgs e)
        {
            if (this.ValueEditorControl != null && this.ValueEditorControl.Adapter != null)
            {
                this.ValueEditorControl.Adapter.ValuePolicy = this.DataSource.PropertyValuePolicy.GetValuePolicy();
            }
        }

        private void OnDataSourceCommitted(object sender, CompletedOperationArgs args)
        {
            // FLAG: Displayed property value synchronised with Entity property value
            _valueIsChanged = false;
        }

        void OnDataSourceReverted(object sender, CompletedOperationArgs args)
        {
            // FLAG: Displayed property value synchronised with Entity property value
            _valueIsChanged = false;

            var value = this.DataSource.PropertyValue;
            var valueNative = value as SimplePropertyValue;
            var valueIndeterminate = (valueNative == null && value != null && value.IsIndeterminate) ? value.ToString() : null;
            
            // Record committed value
            if (this.ValueEditorControl != null && this.ValueEditorControl.Adapter != null)
            {
                this.ValueEditorControl.Adapter.ValueCommitted = valueNative != null ? valueNative.Value : valueIndeterminate;                
            }

            // Update working value to match committed value
            this.Value = valueNative;
        }

        /// <summary>
        /// Called when the underlying (committed) property value changes
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void OnDatasourcePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // Do not refresh (and lose user's changes) if an uncommitted edit is in progress.
            if (this.IsValueChanged)
                return;

            // Record committed value
            var valueNative = (SimplePropertyValue)this.DataSource.PropertyValue;

            if (this.ValueEditorControl != null && this.ValueEditorControl.Adapter != null)
            {
                this.ValueEditorControl.Adapter.ValueCommitted = valueNative.Value;
            }
        }

        protected override void OnGotKeyboardFocus(System.Windows.Input.KeyboardFocusChangedEventArgs e)
        {
            base.OnGotKeyboardFocus(e);

            IInputElement valueControl = this.ValueEditorControl as IInputElement;
            if (valueControl != null)
            {
                Keyboard.Focus(valueControl);
            }
        }

        #endregion // Event Handlers

        #region Implementation of IValueEditorCollection

        private bool ValidateValueEditorFieldKey(string fieldKey, bool raiseExceptions = true)
        {
            if (!String.IsNullOrEmpty(fieldKey))
            {
                if (raiseExceptions)
                    throw new ArgumentOutOfRangeException("fieldKey");
                return false;
            }

            return true;
        }

        public IValueEditor GetValueEditor(string fieldKey = null)
        {
            ValidateValueEditorFieldKey(fieldKey, raiseExceptions: true);
            return this.ValueEditorControl;
        }

        /// <summary>
        /// Returns all defined value editors
        /// </summary>
        /// <returns></returns>
        public IList<string> GetValueEditorKeys()
        {
            return (this.ValueEditorControl != null)
                ? new string[] { null }
                : new string[0];
        }

        public event ValueEditorCollectionItemEventHandler ValueEditorCollectionChanged;

        protected void OnValueEditorCollectionChanged(ValueEditorCollectionItemEventArgs e)
        {
            ValueEditorCollectionItemEventHandler handler = ValueEditorCollectionChanged;
            if (handler != null) handler(this, e);
        }

        #endregion

        #region Implementation of IStylableValueEditorCollection

        ///// <summary>
        ///// Gets the control template associated with the specified field index. To 
        ///// set a default control template to be applied to ValueEditors if no 
        ///// field-specific template is specified, pass in a null fieldkey
        ///// </summary>
        ///// <param name="fieldKey"></param>
        ///// <returns></returns>
        //public Style GetValueEditorControlStyle(string fieldKey = null)
        //{
        //    ValidateValueEditorFieldKey(fieldKey, raiseExceptions: true);

        //    var control = this.EditorControl as Control;
        //    return (control != null) ? control.Style : null;
        //}

        ///// <summary>
        ///// Sets or clears a value editor control template
        ///// </summary>
        ///// <param name="style"></param>
        ///// <param name="fieldKey"></param>
        //public void SetValueEditorControlStyle(Style style, string fieldKey = null)
        //{
        //    ValidateValueEditorFieldKey(fieldKey, raiseExceptions: true);

        //    var control = this.EditorControl as Control;
        //    if (control == null)
        //    {
        //        throw new InvalidOperationException("Cannot apply Editor Control Style because this SimplePropertyValueEditor does not currently contain a value editor");
        //    }

        //    control.Style = style;
        //}

        ///// <summary>
        ///// Returns all defined control templates. This may not necessarily match the defined value editors (as often there will only be a single, default, template)
        ///// </summary>
        ///// <returns></returns>
        //public IList<string> GetValueEditorControlStyleKeys()
        //{
        //    var control = this.EditorControl as Control;
        //    var style = (control != null) ? control.Style : null;

        //    return (style != null)
        //        ? new string[] {null}
        //        : new string[0];
        //}

        #endregion
    }
}
