using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Schema;
using Resolv.CMF.UI;

namespace Resolv.CMF.UI.WPF
{
    /// <summary>
    /// Interaction logic for SelectContactModal.xaml
    /// </summary>
    public partial class ValueEditorContactSelector : UserControl, IPropertyValueEditor, INotifyPropertyChanged, ILinkedPropertyValueDisplay
    {
        #region Field Declarations

        private PropertyValueEditorEntityBinding _datasource = null;

        private MessageCollection _valueParsingMessages;
        private OperationResult _valueParsingResult;

        private PropertyValue _value;
        private Contact _valueObject;
        private bool _valueIsValid;


        #endregion // Field Declarations



        #region Constructors

        public ValueEditorContactSelector() 
            : base()
        {
            InitializeComponent();

            popSelect.ContactSelector = this;
            popSelect.PreviewMouseLeftButtonUp += new MouseButtonEventHandler(popSelect_PreviewMouseLeftButtonUp);
        }

        #endregion // Constructors



        #region properties

        private CMFEnvironment _environment;
        public CMFEnvironment Environment
        {
            get { return _environment; }
            set
            {
                if (_environment == value)
                    return;

                _environment = value;
                OnPropertyChanged("Environment");

                popSelect.Environment = _environment;
            }
        }

        private string _linkedContactLabel;
        public string LinkedContactLabel
        {
            get { return _linkedContactLabel; }
            protected set
            {
                if (_linkedContactLabel == value)
                    return;

                _linkedContactLabel = value;
                OnPropertyChanged("LinkedContactLabel");
            }
        }

        private Contact _linkedContact;
        public Contact LinkedContact
        {
            get { return _linkedContact; }
            protected set
            {
                if (_linkedContact == value)
                    return;

                _linkedContact = value;
                OnPropertyChanged("LinkedContact");
            }
        }


        public Guid FilterDomainId
        {
            get { return this.popSelect.FilterDomainId; }
            set { this.popSelect.FilterDomainId = value; }
        }

        public string FilterContactCategoryNames
        {
            get { return this.popSelect.FilterContactCategoryNames; }
            set { this.popSelect.FilterContactCategoryNames = value; }
        }

        //private string _filtercontactCategoryNames;
        //public string FilterContactCategoryNames
        //{
        //    get { return _filtercontactCategoryNames; }
        //    set
        //    {
        //        if (_filtercontactCategoryNames == value)
        //            return;

        //        _filtercontactCategoryNames = value;
        //        OnPropertyChanged("FilterContactCategoryNames");

        //        popSelect.FilterContactCategoryNames = _filtercontactCategoryNames;
        //    }
        //}

        private ContactOption _contactOption = ContactOption.Existing; //Default to 'Select a different contact'
        public ContactOption ContactOption
        {
            get { return _contactOption; }
            set
            {
                // Radio buttons bindings will cause attempted updates from deselected radiobuttons. These will attempt to set UNSPECIFIED as a value. Ignore this!
                if (value == ContactOption.UNSPECIFIED) return;     
                if (_contactOption == value) return;

                _contactOption = value;
                OnPropertyChanged("ContactOption");

                if (_contactOption == ContactOption.Linked)
                {
                    if (popSelect.SelectedEntity != LinkedContact)
                        popSelect.SelectedEntity = LinkedContact;
                }
            }
        }

        #endregion



        #region events

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

        private void btlauncher_Click(object sender, RoutedEventArgs e)
        {
            popSelect.IsOpen = true;
        }

        private void popSelect_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (popSelect.btSelect.IsPressed == true)
            {
                Property property = this.DataSource != null ? this.DataSource.Property : null;
                if (property == null)
                    return;

                PropertyValue value = property.Type.NewPropertyValue(this.DataSource.Entities, property);
                _valueParsingMessages = new MessageCollection();

                if (value is SimplePropertyValue)
                {
                    ((SimplePropertyValue)value).Value = popSelect.SelectedEntity as Contact;
                    _valueParsingResult = OperationResult.Success | OperationResult.DataChanged;
                }
                else
                {
                    _valueParsingMessages.Add(MessageType.SystemError, "Incompatible Property", "This control cannot be used to edit this property as it is not of the expected type (SimplePropertyValue)", "");
                    _valueParsingResult = OperationResult.Failure | OperationResult.SystemError;
                }

                this.Value = value;
                this.DataSource.Commit();
            }
        }

        #endregion



        public string LinkedPropertyName
        {
            // TODO: Try to remember what LinkedPropertyName is for???
            get 
            { 
                object linkedPropertyName = this.GetValue(ValueEditorController.LinkedPropertyNameProperty);
                return linkedPropertyName != null ? linkedPropertyName.ToString() : null;
            }
            set
            {
                this.SetValue(ValueEditorController.LinkedPropertyNameProperty, value);
            }
        }


        #region IPropertyValueEditor Members

        public PropertyValueEditorEntityBinding DataSource
        {
            get
            {
                // Initialise fresh data source if necessary
                if (_datasource == null)
                {
                    if (!String.IsNullOrEmpty(this.LinkedPropertyName))
                        this.DataSource = new LinkedSimplePropertyValueEditorEntityBinding();   // Causes binding to be refreshed
                    else
                        this.DataSource = new SimplePropertyValueEditorEntityBinding();   // Causes binding to be refreshed
                }

                return _datasource;
            }
            set
            {
                if (_datasource == value)
                    return;

                // STEP 2: Unsubscribe from previous data source events
                    if (_datasource != null) 
                    {
                        _datasource.EntitiesChanged -= new EntitiesChangedEventHandler(OnDataSourceEntitiesChanged);
                        _datasource.PropertyValueChanged -= new Entities.EntityPropertyChangedEventHandler(OnDataSourcePropertyChanged);

                        var linkedPropDataSource = _datasource as LinkedSimplePropertyValueEditorEntityBinding;
                        if (linkedPropDataSource != null)
                        {
                            linkedPropDataSource.LinkedPropertyChanged += new Entities.EntityPropertyChangedEventHandler(OnDataSourceLinkedPropertyChanged);
                        }
                    }

                // STEP 3: Store reference to new Data Source
                    _datasource = value;
                    _datasource.EditorControl = this;

                // STEP 4: Subscribe to new data source events
                    if (_datasource != null)
                    {
                        _datasource.EntitiesChanged += new EntitiesChangedEventHandler(OnDataSourceEntitiesChanged);
                        _datasource.PropertyValueChanged += new Entities.EntityPropertyChangedEventHandler(OnDataSourcePropertyChanged);

                        var linkedPropDataSource = _datasource as LinkedSimplePropertyValueEditorEntityBinding;
                        if (linkedPropDataSource != null)
                            linkedPropDataSource.LinkedPropertyChanged += new Entities.EntityPropertyChangedEventHandler(OnDataSourceLinkedPropertyChanged);
                    }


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
                        //TODO: Check the value is part of the list? WHAT happens if say, we delete a contact from the database but the 
                        //a saved project still has that deleted contact as one of it's fields?
                        _valueObject = ((SimplePropertyValue)_value).Value as Contact;
                        _valueIsValid = true;
                    }
                    else
                    {
                        _valueObject = null;
                        _valueIsValid = false;
                    }

                    this.btlauncher.Content = _valueObject;
                    popSelect.SelectedEntity = _valueObject;

                // STEP 5: RAISE a ValueChanged event
                    Property property = this.DataSource != null ? this.DataSource.Property : null;
                    if (property == null)
                        _valueIsValid = false;
                    else
                        _valueIsValid = true;
                    OnValueChanged(new PVEValueChangedArgs(property, valuePrevious, _value));

                // STEP 6: Raise INotifyPropertyChanged.PropertyChanged Event
                    OnPropertyChanged("Value");
            }
        }

        #endregion



        #region ILinkedPropertyValueDisplay Members

        private PropertyValue _linkedPropertyValue;
        public PropertyValue LinkedPropertyValue
        {
            get
            {
                return _linkedPropertyValue;
            }
            set
            {
                // STEP 1: Check Input
                    if (!(value is SimplePropertyValue) && !(value is IndeterminatePropertyValue))
                        throw new ArgumentException("Linked Property Value must be a SimplePropertyValue or IndeterminatePropertyValue");

                    var dataSourceNative = this.DataSource as LinkedSimplePropertyValueEditorEntityBinding;
                    if (dataSourceNative == null)
                        throw new InvalidOperationException("The LinkedPropertyName setting has not been set for this control");

                // STEP 2: Abort if nothing to do
                    if (PropertyValue.ValueEquals(_linkedPropertyValue, value))
                        return;

                // STEP 3: Record previous value
                    PropertyValue valuePrevious = (_linkedPropertyValue != null) ? _linkedPropertyValue.ShallowCopy() : null;

                // STEP 4: Store new property value
                    _linkedPropertyValue = value;    // Cached value
                    if (_linkedPropertyValue is SimplePropertyValue)
                    {
                        LinkedContact = ((SimplePropertyValue)_linkedPropertyValue).Value as Contact;                    
                    }
                    else
                    {
                        LinkedContact = null;                    
                    }

                Property property = this.DataSource != null ? dataSourceNative.LinkedProperty : null;
                LinkedContactLabel = property == null ? null : "Same as " + property.Settings.Title;

                // STEP 5: Raise INotifyPropertyChanged.PropertyChanged Event
                    OnPropertyChanged("LinkedPropertyValue");
            }
        }

        #endregion



        protected virtual void OnValueChanged(PVEValueChangedArgs e)
        {
            if (this.ValueChanged != null)
                this.ValueChanged(this, e);
        }

        protected void OnDataSourceEntitiesChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            PropertyValueEditorEntityBinding dataSource = sender as PropertyValueEditorEntityBinding;
            if (dataSource.Entities.Count > 1)
                throw new Exception("This value editor can only edit a single entity.");
        }

        protected void OnDataSourcePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            this.Value = this.DataSource.PropertyValue;
        }

        protected void OnDataSourceLinkedPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            var linkedDataSource = this.DataSource as LinkedSimplePropertyValueEditorEntityBinding;
            if (linkedDataSource == null)
                return;

            this.LinkedPropertyValue = linkedDataSource.LinkedPropertyValue;
        }
    }
}
