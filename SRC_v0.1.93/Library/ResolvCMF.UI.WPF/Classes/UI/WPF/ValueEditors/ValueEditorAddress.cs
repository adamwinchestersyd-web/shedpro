using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.UI;
using Resolv.CMF.UI.WPF;
using Resolv.CMF.UI.WPF.EntityEditors;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.Entities.Contact;


namespace Resolv.CMF.UI.WPF.ValueEditors
{
    /// <summary>
    /// Wrapper/ Logic for AddressEditorControl
    /// </summary>
    public class ValueEditorAddress : UserControl, IPropertyValueEditor, IValueEditorErrorDisplay
    {
        #region Field and Constant Declarations

        private AddressEditorControl _innerControl;
        
        private PropertyValueEditorEntityBinding _dataSource;
        private Address _address;

        private MessageCollection _valueParsingMessages;
        private OperationResult _valueParsingResult;
        private PropertyValue _value;
        private Address _valueObject;   //deprecate?
        private string _valueString;
        private bool _valueIsValid;
        
        private bool _addressChanged;

        #endregion // Field and Constant Declarations


        
        #region Constructor

        public ValueEditorAddress()
        {
            _innerControl = new AddressEditorControl();
            Content = _innerControl;

            _innerControl.addressEditorController.EditorCommitted += new PVECompletedOperationEventHandler(HandleAddressFieldValueCommited);
        }

        #endregion



        #region Event handlers

        private void HandleEntitiesChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            SetInnerContollerSource();
        }

        private void SetInnerContollerSource()
        {
            //Check the bound property (one of the Address property) of the DataSourceEntity, and
            //feed the property to the inner controller's DataSourceEntity as Source.
            //If the property value is null, then create a new Address Entity and bind to
            //inner controller.
            if (DataSource == null || DataSource.Entities == null)
                return;

            CMFEnvironment env = DataSource.Entities.Environment;

            string boundPropertyName = ValueEditorController.GetBoundPropertyName(this as DependencyObject);
            if (boundPropertyName == null)
                throw new Exception("boundPropertyName not specified for this adress value editor as dependency property");

            //TODO: This set up can ONLY EDIT a single address right now. Need to re-factor if we want to edit multiple values in the future
            //var addressValue = DataSource.Entities[0].GetPropertyValue(boundPropertyName, loadUnloaded:true, resolveInheritedValues:false) as SimplePropertyValue;
            var addressValue = DataSource.Entities[0].GetPropertyValue(boundPropertyName, loadUnloaded:true, resolveInheritedValues:true) as SimplePropertyValue;
            if (addressValue == null || addressValue.Value == null)
            {
                // TEMPORARY CHANGE FOR COMPATIBILITY WITH TRUNK. Re-enstate this line once development changes for init args are merged back to trunk
                //this._address = new Address(env, env.Root.EID, new EntityInitArgs(ObjectInitState.New)); ;
                
                var address = new Address(
                    env,
                    new EntityInitArgs { State = ObjectInitState.New }
                    );

                this._address = new Address(env, new EntityInitArgs(ObjectInitState.New));

                // D.Scott: Removed this because names are optional, and it is not the responsibility of the Address Editor control to impose a naming scheme for new addresses. Check that removal doesn't break anything.
                _address = address;
            }
            else
            {
                this._address = addressValue.Value as Address;
            }

            this._addressChanged = false;

            //_address.PropertyChanged += new PropertyChangedEventHandler(Address_PropertyChanged); //do event bubbling here???

            EntitySelection source = new EntitySelection(new Entity[] { _address });
            _innerControl.addressEditorController.Source = source;
        }

        /*private void Address_PropertyChanged(Entity sender, PropertyChangedArgs e)
        {
            _addressChanged = true;
            //DataSource.PropertyChanged 
            //Can;t figure out how to bubble the event
        }*/

        #endregion



        #region IPropertyValueEditor Members

        public bool IsValueValid
        {
            get { return _valueIsValid; }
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
            }
        }


        private void UnbindDataSource(PropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            if (datasource.EditorControl == this)
                datasource.EditorControl = null;

            //datasource.PropertyValuePolicyChanged -= new EventHandler(OnDatasourcePropertyValuePolicyChanged);
            //datasource.PropertyDefinitionChanged -= new EventHandler(OnDatasourcePropertyDefinitionChanged);
            datasource.EntitiesChanged -= this.HandleEntitiesChanged;    
        }

        private void BindDataSource(PropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            datasource.EditorControl = this;

            //datasource.PropertyValuePolicyChanged -= new EventHandler(OnDatasourcePropertyValuePolicyChanged);
            //datasource.PropertyDefinitionChanged -= new EventHandler(OnDatasourcePropertyDefinitionChanged);
            datasource.EntitiesChanged += this.HandleEntitiesChanged;

            SetInnerContollerSource();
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
                if ((value != null) && !(value is SimplePropertyValue) && !(value is IndeterminatePropertyValue)) //TODO: Check if we should allow null value here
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
                    _valueObject = ((SimplePropertyValue)_value).Value as Address;
                    _valueIsValid = true;
                }
                else
                {
                    _valueObject = null;
                    _valueIsValid = false;
                }

                // STEP 5: RAISE a ValueChanged event
                Property property = this.DataSource != null ? this.DataSource.Property : null;
                if(property == null)
                    _valueIsValid = false;
                else
                    _valueIsValid = true;
                OnValueChanged(new PVEValueChangedArgs(property, valuePrevious, _value));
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

        /*protected void HandleAddressFieldValueChanged(object o, PVEValueChangedArgs e)
        {

        }*/

        private void HandleAddressFieldValueCommited(object sender, CompletedOperationArgs args)
        {
            if ((args.Result & OperationResult.DataChanged) != OperationResult.DataChanged)
                return;

            Property property = this.DataSource != null ? this.DataSource.Property : null;
            if (property == null)
                return;

            PropertyValue value = property.Type.NewPropertyValue(this.DataSource.Entities, property);
            _valueParsingMessages = new MessageCollection();

            if (value is SimplePropertyValue)
            {
                ((SimplePropertyValue)value).Value = _address;
                _valueParsingResult = OperationResult.Success | OperationResult.DataChanged;
            }
            else
            {
                _valueParsingMessages.Add(MessageType.SystemError, "Incompatible Property", "This control cannot be used to edit this property as it is not of the expected type (SimplePropertyValue)", "");
                _valueParsingResult = OperationResult.Failure | OperationResult.SystemError;
            }

            this.Value = value;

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
    }
}
