using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Controls;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;


namespace Resolv.CMF.UI.WPF
{
    public class EntityReferenceComboBox : ComboBox, IPropertyValueEditor, IValueEditorErrorDisplay
    {
        #region Field Declarations

        private PropertyValueEditorEntityBinding _dataSource = null;

        private MessageCollection _valueParsingMessages;
        private OperationResult _valueParsingResult;

        private PropertyValue _value;
        private Entity _valueEntity;
        private bool _valueIsValid;

        private string _targetClassName;
        private Guid _targetDomainEID;
        private string _labelPropertyName;

        #endregion // Field Declarations



        #region Constructors

        public EntityReferenceComboBox() 
            : base()
        {
        }

        #endregion // Constructors



        #region Properties

        public string TargetClassName
        {
            get { return _targetClassName; }
            set
            {
                if (_targetClassName != value)
                {
                    _targetClassName = value;
                    RefreshItemsList();
                }
            }
        }

        [TypeConverter(typeof(GuidConverter))]
        public Guid TargetDomainEID
        {
            get { return _targetDomainEID; }
            set
            {
                if (_targetDomainEID != value)
                {
                    _targetDomainEID = value;
                    RefreshItemsList();
                }
            }
        }

        public string LabelPropertyName
        {
            get { return _labelPropertyName; }
            set
            {
                if (_labelPropertyName != value)
                {
                    _labelPropertyName = value;
                    RefreshItemsList();
                }
            }
        }

        public CMFSystem System
        {
            get 
            { 
                var env = this.Environment;
                return (env != null) ? env.System : null;
            }
        }

        public CMFEnvironment Environment
        {
            get
            {
                if (DataSource == null || DataSource.Entities == null)
                    return null;
                else
                    return DataSource.Entities.Environment;                
            }
        }

        #endregion



        public void RefreshItemsList()
        {
            this.Items.Clear();

            if (this.Environment == null || this.TargetClassName == null || TargetDomainEID == Guid.Empty || LabelPropertyName == null) 
                return;

            var environment = this.Environment;
            var domain = this.Environment.GetEntity(TargetDomainEID, ObjectDetailLevel.Summary) as Domain;
            if (domain == null) return;


            Class targetClass = environment.Classes.GetItem(domain.Id, TargetClassName);
            IList<Entity> list = environment.Entities.GetEntities(
                targetDomain:domain, 
                targetClass:targetClass, 
                subDomainLevels:0,          // Do not allow selection of objects in a lower domain than the referencing entity
                args:new EntityInitArgs(ObjectInitState.Existing) { Detail = ObjectDetailLevel.ALL }
            );

            // PropertyValue object will be placed into this ItemsControl's ItemsSource 
            // collection. Each property value contains a reference to the entity it came 
            // from in a property named Entity. The selection path ensures that this control's 
            // SelectedValue will reflect the entity associated with the chosen value. The label 
            // will be the string representation of the value (provided by its .ToString() method)
            this.SelectedValuePath = "Entity";

            //int idx;
            foreach (Entity entity in list)
            {
                PropertyValue value = entity.GetPropertyValue(LabelPropertyName, loadUnloaded:true, resolveInheritedValues:true);
                this.Items.Add(value);

                if (Entity.EntityReferencesAreEqual(entity, this.ValueEntity))
                {
                    this.SelectedValue = _valueEntity;
                }
            }
        }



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

                RefreshItemsList();
            }
        }

        private void UnbindDataSource(PropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            if (datasource.EditorControl == this)
                datasource.EditorControl = null;

            datasource.EntitiesChanged -= new EntitiesChangedEventHandler(OnDatasourceEntityChanged);
            datasource.PropertyValueChanged -= new Entities.EntityPropertyChangedEventHandler(OnDatasourcePropertyChanged);
        }

        private void BindDataSource(PropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            datasource.EditorControl = this;

            datasource.EntitiesChanged += new EntitiesChangedEventHandler(OnDatasourceEntityChanged);
            datasource.PropertyValueChanged += new Entities.EntityPropertyChangedEventHandler(OnDatasourcePropertyChanged);
        }

        void OnDatasourcePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            _value = this.DataSource.PropertyValue.ShallowCopy();
            _valueIsValid = true;

            var value = _value as SimplePropertyValue;
            if (value != null)
            {
                this.ValueEntity = value.Value as Entity;
            }
            else
            {
                this.ValueEntity = null;
            }

            this.RefreshItemsList();

        }

        protected void OnDatasourceEntityChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            //Now that we have an EntityCollection, we have access to Environment and CMFSystem
            //And can fetch an item list for the combo box
            RefreshItemsList();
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

        public Entity ValueEntity
        {
            get { return _valueEntity; }
            protected set
            {
                if (_valueEntity == value)
                    return;

                if (_valueEntity != null)
                    _valueEntity.EntityPropertyChanged -= new Entities.EntityPropertyChangedEventHandler(_valueEntity_PropertyChanged);

                _valueEntity = value;

                if (_valueEntity != null)
                    _valueEntity.EntityPropertyChanged +=new Entities.EntityPropertyChangedEventHandler(_valueEntity_PropertyChanged);
            }
        }

        void _valueEntity_PropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if ((e == null) || (e.Property == null))
                return;

            if (e.Property.Name == this.LabelPropertyName)
                this.RefreshItemsList();
        }

        public PropertyValue Value
        {
            get
            {
                return _value;
            }
            set
            {
                // STEP 1: Check Input
                    if ((value != null) && !(value is SimplePropertyValue) && !(value.IsIndeterminate))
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
                        //Wire up to change notifications
                        this.ValueEntity = ((SimplePropertyValue)_value).Value as Entity;                        
                        _valueIsValid = true;
                    }
                    else
                    {
                        //Detach from any previous value change handlers
                        this.ValueEntity = null;
                        _valueIsValid = false;
                    }

                //STEP 5: DISPLAY Value in combo box
                    this.SelectedValue = ValueEntity;

                // STEP 6: RAISE a ValueChanged event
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
                if (this.SelectedValue == this.ValueEntity || this.SelectedValue == null)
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

    public class GuidConverter : TypeConverter
    {
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            return sourceType == typeof(string);
        }

        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            return destinationType == typeof(string);
        }

        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            return new Guid((string)value);
        }

        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            return ((Guid)value).ToString("", culture);
        }

    }
}
