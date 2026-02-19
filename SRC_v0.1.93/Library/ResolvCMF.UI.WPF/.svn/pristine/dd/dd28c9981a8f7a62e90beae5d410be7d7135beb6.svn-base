using System;
using System.Windows.Controls;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;

namespace Resolv.CMF.UI.WPF
{
    public class ValueEditorComboBox : ComboBox, IPropertyValueEditor, IValueEditorErrorDisplay
    {
        #region Field Declarations

        private PropertyValueEditorEntityBinding _dataSource;

        private MessageCollection _valueParsingMessages;
        private OperationResult _valueParsingResult;

        private PropertyValue _value;
        private object _valueObject;
        private bool _valueIsValid;

        #endregion // Field Declarations



        #region Constructors

        public ValueEditorComboBox() 
            : base()
        {
            this.SelectedValuePath = "Tag";
        }


        #endregion // Constructors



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

        public PropertyValueEditorEntityBinding DataSource
        {
            get { return _dataSource; }
            set
            {
                if (_dataSource == value)
                    return;

                var dataSourcePrevious = _dataSource;
                _dataSource = value;

                UnbindDataSource(dataSourcePrevious);
                BindDataSource(_dataSource);

                // TODO: Refresh Binding (display value)
            }
        }


        private void UnbindDataSource(PropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            if (datasource.EditorControl == this)
                datasource.EditorControl = null;

            datasource.PropertyValuePolicyChanged -= new EntityPropertyValuePolicyChangedEventHandler(OnDatasourcePropertyValuePolicyChanged);
            datasource.PropertyDefinitionChanged -= new EventHandler(OnDatasourcePropertyDefinitionChanged);
        }

        private void BindDataSource(PropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            datasource.EditorControl = this;

            datasource.PropertyValuePolicyChanged += new EntityPropertyValuePolicyChangedEventHandler(OnDatasourcePropertyValuePolicyChanged);
            datasource.PropertyDefinitionChanged += new EventHandler(OnDatasourcePropertyDefinitionChanged);
        }


        protected void OnDatasourcePropertyDefinitionChanged(object sender, EventArgs e)
        {
            // STEP 1: Ensure that combo box items are refreshed
            OnDatasourcePropertyValuePolicyChanged(sender, e);
        }

        protected void OnDatasourcePropertyValuePolicyChanged(object sender, EventArgs e)
        {
            // STEP 1: Clear the combo box of items
                this.Items.Clear();

            // STEP 2: Abort if the bound property does not expose a list of fixed 
            //         options
                IValueOptionsList options = DataSource.PropertyValuePolicy as IValueOptionsList;
                if (options == null)
                    return;

            // STEP 3: Fill combo box with fixed options
                foreach (INamedValue value in options.ValueOptions)
                {
                    ComboBoxItem cboItem = new ComboBoxItem();
                    cboItem.Content = value.Label;
                    cboItem.Tag = value.Value;

                    this.Items.Add(cboItem);
                }

            // STEP 4: Ensure that correct item is set
                this.SelectedValue = _valueObject;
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
                if (this.DataSource != null)
                    return !PropertyValue.ValueEquals(this.Value, this.DataSource.PropertyValue);
                
                return false;
            }
        }

        public bool IsValueValid
        {
            get { return _valueIsValid; }
        }

        public MessageCollection ValidationMessages
        {
            get { return _valueParsingMessages; }
        }

        public event ValueChangedEventHandler ValueChanged;

        #endregion





        #region IPropertyValueDisplay Members

        public PropertyValue Value
        {
            get
            {
                return _value;
            }
            set
            {
                // STEP 1: Check Input
                    if ((value != null) && !(value is SimplePropertyValue) && !(value is IndeterminatePropertyValue))
                        throw new ArgumentException("Property Value must be a SimplePropertyValue or IndeterminatePropertyValue");

                // STEP 2: Abort if nothing to do
                    if (PropertyValue.ValueEquals(_value, value))
                        return;

                // STEP 3: Record previous value
                    PropertyValue valuePrevious = (_value != null) ? _value.ShallowCopy() : null;

                // STEP 4: Store new property value
                    _value = value;    // Cached value

                    if (_value is SimplePropertyValue)
                    {
                        _valueObject = ((SimplePropertyValue)_value).Value;
                        _valueIsValid = true;
                    }
                    else
                    {
                        _valueObject = null;
                        _valueIsValid = false;
                    }

                // STEP 5: DISPLAY value in combo box
                    this.SelectedValue = _valueObject;

                // STEP 5: RAISE a ValueChanged event
                    Property property = this.DataSource != null ? this.DataSource.Property : null;
                    OnValueChanged(
                        new PVEValueChangedArgs(property, valuePrevious, _value)
                    );
            }
        }


        protected virtual void OnValueChanged(PVEValueChangedArgs e)
        {
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);

            // Commit value immediately if it is valid
            if ((this.IsValueValid) && (this.DataSource != null))
            {
                this.DataSource.Commit();
            }
        }

        #endregion



        #region Event Handlers

        protected override void OnSelectionChanged(SelectionChangedEventArgs e)
        {
            // TODO: This code is nearly identical to code in the ValueEditorTextBox. This should be 
            //       refactored into the SimplePropertyValueEditorBinding class (or some "controller" 
            //       class for SimplePropertyValue editors).

            // Call base class functionality
            base.OnSelectionChanged(e);

            // STEP 1: ABORT if nothing to do
                //YingZ: Are we ever allowed to set a combobox SelectedValue to null? 
                //because if we don't exclude null for SelectedValue here, the first time
                //we set SelectedValue, ie, reverting to the stored value, it will trigger the 
                //SelectionChanged event and arrive here, where, because the uninitialised 
                //SelectedValue is null, the code will then disgard the value we want to set in
                //code. Thus the SelectedValue was never set properly.
                //if (this.SelectedValue == this._valueObject )
                if (this.SelectedValue == this._valueObject || this.SelectedValue == null)
                    return;

            // STEP 2: Get reference to property (needed to parse string)
                Property property = this.DataSource != null ? this.DataSource.Property : null;
                if (property == null)
                    return;

            // STEP 3: Attempt to parse value
                PropertyValue value = property.Type.NewPropertyValue(this.DataSource.Entities, property);
                _valueParsingMessages = new MessageCollection();

                if (value is SimplePropertyValue)
                {
                    ((SimplePropertyValue)value).Value = this.SelectedValue;
                    _valueParsingResult = OperationResult.Success | OperationResult.DataChanged;
                }
                else 
                {
                    _valueParsingMessages.Add(MessageType.SystemError, "Incompatible Property", "This control cannot be used to edit this property as it is not of the expected type (SimplePropertyValue)", "");
                    _valueParsingResult = OperationResult.Failure | OperationResult.SystemError;
                }

            // STEP 4: Update Value (if valid) -or- RAISE ValueChanged event manually
                if (_valueParsingResult.IsSuccess())
                {
                    // OPTION 4a: Value is Valid - use property setter to update members
                        this.Value = value;
                }
                else
                {
                    // OPTION 4b: Value is NOT valid. Update members manually
                        // FLAG: Current Value not valid
                        _valueIsValid = false;
                        _value = new IndeterminatePropertyValue(null, property, "(invalid value)"); // TODO: Consider implementing InvalidPropertyValue() class

                        // RAISE ValueChanged event manually
                        OnValueChanged(
                            new PVEValueChangedArgs(property, _value, null)
                        );
                }

        }


        #endregion  // Event Handlers
    }
}
