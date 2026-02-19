using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;

namespace Resolv.CMF.UI.WPF.ValueEditors
{
    public class ValueEditorRadioButtonGroup : ContentControl, IPropertyValueEditor, IValueEditorErrorDisplay, INotifyPropertyChanged

    {
        #region Field Declarations

        private PropertyValueEditorEntityBinding _dataSource = null;

        private StackPanel _panel = new StackPanel();
        private List<RadioButton> _radioButtonList = new List<RadioButton>();
        private Orientation _radioButtonOrientation;
        private Thickness _radioButtonMargin;

        private MessageCollection _valueParsingMessages;
        private OperationResult _valueParsingResult;

        private PropertyValue _value;
        private object _valueObject;
        private bool _valueIsValid;

        #endregion // Field Declarations



        #region Constructors

        public ValueEditorRadioButtonGroup() 
            : base()
        {
            this.Content = _panel;
        }

        #endregion // Constructors



        #region Properties

        public Orientation RadioButtonOrientation
        {
            get { return _panel.Orientation; }
            set { _panel.Orientation = value; }
        }

        public Thickness RadioButtonMargin //Haven't quite figure out how to place this in XAML yet
        {
            get { return _radioButtonMargin; }
            set
            {
                if (_radioButtonMargin == value)
                    return;

                _radioButtonMargin = value;
            }
        }

        #endregion



        private void RefreshRadioButtonList()
        {
            // STEP 1: Clear the radio buttons
                foreach(RadioButton btn in _radioButtonList)
                    btn.Checked -= new RoutedEventHandler(OnRadioButtonChecked);

                _radioButtonList.Clear();
                _panel.Children.Clear();

            // STEP 2: Abort if the bound property does not expose a list of fixed 
            //         options
                var policy = DataSource.PropertyValuePolicy as SimplePropertyValuePolicy;
                if (policy == null || policy.ValuePolicy == null)
                    return;

                var options = policy.ValuePolicy as IValueOptionsList;
                if (options == null)
                    return;

            // STEP 3: set up new list of radio buttons
                foreach (INamedValue value in options.ValueOptions)
                {
                    var btn = new RadioButton
                    {
                        Content = value.Label,
                        Tag = value.Value,
                        IsChecked = (value.Value.Equals(_valueObject)), // Ensure correct item is set
                        Margin = _radioButtonMargin
                    };
                    btn.Checked += new RoutedEventHandler(OnRadioButtonChecked);

                    _radioButtonList.Add(btn);
                    _panel.Children.Add(btn);
                }
        }


        #region INotifyPropertyChanged Members

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        #endregion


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
            RefreshRadioButtonList();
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
                else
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

                // STEP 5: Convert to radio button checked statues
                    //this.SelectedValue = _valueObject;
                    foreach (RadioButton btn in _radioButtonList)
                    {
                        if (btn.Tag.Equals(_valueObject))
                            btn.IsChecked = true;
                    }

                // STEP 5: RAISE a ValueChanged event
                    Property property = this.DataSource != null ? this.DataSource.Property : null;
                    OnValueChanged(
                        new PVEValueChangedArgs(property, valuePrevious, _value)
                    );
            }
        }


        protected virtual void OnValueChanged(PVEValueChangedArgs e)
        {
            // STEP 1: Raise ValueChanged event
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);

            // STEP 2: Commit value immediately if it is valid
                if ((this.IsValueValid) && (this.DataSource != null))
                {
                    this.DataSource.Commit();
                }

            // STEP 3: Raise PropertyChanged event (to notify bindings that value has changed)
            if (this.PropertyChanged != null)
                this.PropertyChanged(this, new PropertyChangedEventArgs("Value"));
        }

        #endregion



        #region Event Handlers

        private void OnRadioButtonChecked(object sender, RoutedEventArgs e)
        {

            // STEP 1: ABORT if nothing to do
            RadioButton btn = sender as RadioButton;
            if (btn.Tag == this._valueObject || btn.Tag == null)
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
                ((SimplePropertyValue)value).Value = btn.Tag;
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
