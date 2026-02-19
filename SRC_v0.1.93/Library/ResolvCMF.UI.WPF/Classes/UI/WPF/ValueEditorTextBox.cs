using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace Resolv.CMF.UI.WPF
{
    public class ValueEditorTextBox : TextBox, IPropertyValueEditor, IValueEditorErrorDisplay
    {
        #region Field and Constant Declarations

        private ValueEditorInputHandlerBase _inputHandler;
        private PropertyValueEditorEntityBinding _dataSource;

        private MessageCollection _valueParsingMessages;
        private OperationResult _valueParsingResult;
        private PropertyValue _value;
        private string _valueString;
        private bool _valueIsValid;
        private bool _valueIsChanged;

        #endregion // Field and Constant Declarations



        #region Event Handlers

        protected override void OnTextChanged(TextChangedEventArgs e)
        {
           base.OnTextChanged(e);

            Debug.Print("ValueEditorTextBox.OnTextChanged()");

            // STEP 1: ABORT if nothing to do
                if (this.IsDisplayValueChanging)
                {
                    Debug.Print("ValueEditorTextBox.OnTextChanged(): Display Value is updating. No need to handle text change.");
                    return;
                }
                if (this.Text == this._valueString)
                {
                    Debug.Print("ValueEditorTextBox.OnTextChanged(): Text is current. Aborting");
                    return;
                }
                    

            // STEP 2: Get reference to property (needed to parse string)
                Property property = this.DataSource != null ? this.DataSource.Property : null;
                if (property == null)
                    return;

            // STEP 3: Attempt to parse value
                PropertyValue value = null;
                _valueParsingMessages = new MessageCollection();
                _valueParsingResult = property.TryParseValue(this.Text, this.DataSource.PropertyValuePolicy, out value, _valueParsingMessages);

            // STEP 4: Update Value (if valid) -or- RAISE ValueChanged event manually
                if (_valueParsingResult.IsSuccess())
                    {
                        // OPTION 4a: Value is Valid - use property setter to update members
                            this.Value = value;
                            _valueIsValid = true;
                            _valueIsChanged = true;
                    }
                    else
                    {
                        // OPTION 4b: Value is NOT valid. Update members manually
                            // FLAG: Current Value not valid
                            _valueIsValid = false;
                            _valueString = this.Text;
                            _value = new IndeterminatePropertyValue(this.DataSource.Entities, property, this.Text); // TODO: Consider implementing InvalidPropertyValue() class
                            _valueIsChanged = true;

                            // RAISE ValueChanged event manually
                            OnValueChanged(
                                new PVEValueChangedArgs(property, _value, null)
                            );
                    }
                
        }

        protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
        {
            base.OnGotKeyboardFocus(e);
            this.SelectAll();
        }

        protected virtual void OnValueChanged(PVEValueChangedArgs e)
        {
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }


        #endregion // Event Handlers



        #region Public Properties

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
        

        public bool IsValueValid
        {
            get { return _valueIsValid; }
        }

        public bool IsValueChanged
        {
            get
            {
                return _valueIsChanged;
            }
        }

        public MessageCollection ValidationMessages 
        {
            get { return _valueParsingMessages; }
        }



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

                // Refresh value/binding
                this.Value = _dataSource != null
                                ? _dataSource.PropertyValue
                                : null;
            }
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
                Debug.Print("ValueEditorTextBox.Value{set}");

                // STEP 1: Check Input
                    if ((value != null) && !(value is SimplePropertyValue) && !(value.IsIndeterminate))
                        throw new ArgumentException("Property Value must be a SimplePropertyValue or IndeterminatePropertyValue");

                    // Value will not be null as previous test excludes the possibility of null values
                
                // STEP 2: Abort if nothing to do
                    if (PropertyValue.ValueEquals(_value, value))
                    {
                        Debug.Print("ValueEditorTextBox.Value{set}: Aborting (Value Not Changed)");
                        return;
                    }

                // STEP 3: Record previous value
                    PropertyValue valuePrevious = (_value != null) ? _value.ShallowCopy() : null ;

                // STEP 4: Store new property value
                    _value = value;    // Cached value
                    _valueString = ((_value != null) && !(value is IndeterminatePropertyValue)) ? _value.ToString() : "";
                    _valueIsValid = true;

                // STEP 5: DISPLAY value in text box
                    // Display value (this will result in a call to this setter again, 
                    // but with an equal value)
                    this.IsDisplayValueChanging = true;
                    this.Text = _valueString;
                    this.IsDisplayValueChanging = false;

                // STEP 5: RAISE a ValueChanged event
                    Debug.Print("ValueEditorTextBox.Value{set}: RAISING ValueChange Event");
                    Property property = this.DataSource != null ? this.DataSource.Property : null;
                    OnValueChanged(
                        new PVEValueChangedArgs(property, valuePrevious, _value)
                    );
            }
        }

        #endregion


        private void UnbindDataSource(PropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            if (datasource.EditorControl == this)
                datasource.EditorControl = null;


            datasource.PropertyValueChanged -= new Entities.EntityPropertyChangedEventHandler(OnDatasourcePropertyChanged);
            
        }

        private void BindDataSource(PropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            datasource.EditorControl = this;

            datasource.PropertyValueChanged += new Entities.EntityPropertyChangedEventHandler(OnDatasourcePropertyChanged);
            datasource.Reverted += new PVECompletedOperationEventHandler(OnDataSourceReverted);
            datasource.Committed += new PVECompletedOperationEventHandler(OnDataSourceCommitted);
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
        }

        void OnDatasourcePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // Do not refresh (and lose user's changes) if an uncommitted edit is in progress.
                if (this.IsValueChanged)
                    return;

            // Get value from Binding
                this.Value = this.DataSource.PropertyValue.ShallowCopy();
        }
    }
}

