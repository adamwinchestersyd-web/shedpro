using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;


namespace Resolv.CMF.UI.WPF
{
    public class CheckableItemWrapper<T> : INotifyPropertyChanged
    {
        #region Fields

        private readonly CheckableObservableCollection<T> _parent;
        private T _value;
        private string _label;
        private bool _isChecked;

        #endregion


        #region Constructor

        public CheckableItemWrapper(CheckableObservableCollection<T> parent)
        {
            _parent = parent;
        }

        #endregion


        #region Properties

        public T Value
        {
            get { return _value; }
            set
            {
                _value = value;
                OnPropertyChanged("Value");
            }
        }

        public string Label
        {
            get { return _label; }
            set
            {
                _label = value;
                OnPropertyChanged("Label");
            }
        }    

        public bool IsChecked
        {
            get { return _isChecked; }
            set
            {
                if(_isChecked != value)
                {
                    _isChecked = value;
                    CheckChanged();
                    OnPropertyChanged("IsChecked");
                }
            }
        }

        #endregion


        #region Events

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            System.ComponentModel.PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

        private void CheckChanged()
        {
            _parent.Refresh();
        }

        #endregion
    }



    public class CheckableObservableCollection<T> : ObservableCollection<CheckableItemWrapper<T>>
    {
        private ListCollectionView _selected;

        
        #region Constructor

        public CheckableObservableCollection()
        {
            _selected = new ListCollectionView(this);
            _selected.Filter = delegate(object checkObject)
            {
                return ((CheckableItemWrapper<T>)checkObject).IsChecked;
            };
        }

        #endregion


        public void Add(T item)
        {
            this.Add(new CheckableItemWrapper<T>(this) { Value = item });
        }

        public void Add(T item, string label)
        {
            this.Add(new CheckableItemWrapper<T>(this) { Value = item, Label = label });
        }

        public void Add(T item, string label, bool isChecked)
        {
            this.Add(new CheckableItemWrapper<T>(this) { Value = item, Label = label, IsChecked = isChecked });
        }

        public ICollectionView CheckedItems
        {
            get { return _selected; }
        }

        internal void Refresh()
        {
            _selected.Refresh();
        }
    }



    public class EntityReferenceListBox : ListBox, INotifyPropertyChanged, IPropertyValueEditor, IValueEditorErrorDisplay
    {
        #region Field Declarations

        private ResourceDictionary resDict = new ResourceDictionary(); //YingZ: How to optimise this?

        private PropertyValueEditorEntityBinding _dataSource = null;

        private MessageCollection _valueParsingMessages;
        private OperationResult _valueParsingResult;

        private PropertyValue _value;
        private bool _valueIsValid;

        private string _targetClassName;
        private Guid _targetDomainEID;
        private string _labelPropertyName;

        private CheckableObservableCollection<Entity> _items;

        private bool _notifyAdapterOfChange;
        private bool _ignoreAdapterChange;

        #endregion // Field Declarations



        #region Constructors

        public EntityReferenceListBox()
            : base()
        {
            resDict.Source = new Uri("pack://application:,,,/ResolvCMF.UI.WPF;component/Resources/ListBoxWithCheckBoxTemplate.xaml", UriKind.RelativeOrAbsolute);
            this.ItemTemplate = resDict["ListBoxWithCheckBoxDataTemplate"] as DataTemplate;
            this.ItemContainerStyle = resDict["ListBoxWithCheckBoxDataStyle"] as Style;

            this.DataContext = this;
            this.SetBinding(ItemsSourceProperty, new Binding("CheckableItems"));
        }

        #endregion // Constructors



        #region Events

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            System.ComponentModel.PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(name));
        }

        #endregion



        #region Properties

        public string TargetClassName
        {
            get { return _targetClassName; }
            set
            {
                if (_targetClassName == value) 
                    return;

                _targetClassName = value;
                RefreshItemsList();
            }
        }

        [TypeConverter(typeof(GuidConverter))]
        public Guid TargetDomainEID
        {
            get { return _targetDomainEID; }
            set
            {
                if (_targetDomainEID == value) 
                    return;

                _targetDomainEID = value;
                RefreshItemsList();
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

        public CheckableObservableCollection<Entity> CheckableItems
        {
            get { return _items; }
            set
            {
                _items = value;
                OnPropertyChanged("CheckableItems");
            }
        }

        private CMFSystem System
        {
            get
            {
                var env = this.Environment;
                return (env != null) ? env.System : null;
            }
        }


        private CMFEnvironment Environment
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
            // STEP 1: Turn OFF change notifications to adapter
                bool notifyAdapterOfChangePrev = this._notifyAdapterOfChange;
                this._notifyAdapterOfChange = false;

            // STEP 2: Get environment reference
                CMFEnvironment environment = (this.DataSource != null) 
                    ? this.DataSource.Environment 
                    : null;
                if (environment == null)
                    return;

            // STEP 3: Build list of items
                var items = new CheckableObservableCollection<Entity>();

                // Refresh list of available entities (list items)
                if (this.System != null && this.TargetClassName != null && TargetDomainEID != Guid.Empty && LabelPropertyName != null)
                {
                    Domain domain = environment.GetEntity(TargetDomainEID, ObjectDetailLevel.AllProperties) as Domain;
                    if (domain != null)
                    {
                        Class targetClass = environment.Classes.GetItem(domain.Id, TargetClassName);
                        IList<Entity> list = environment.Entities.GetEntities(domain, targetClass);

                        //this.SelectedValuePath = "Entity";

                        foreach (Entity entity in list)
                        {
                            var labelVal = entity.GetPropertyValue(LabelPropertyName) as SimplePropertyValue;
                            string label = labelVal == null ? null : labelVal.Value as String;
                            items.Add(entity, label);
                        }

                        //TODO: 'Check' the values that are already set

                        //Deprecated because we databind ItemSource to CheckableItems in the constructor now
                        //this.ItemsSource = CheckableItems;                    
                    }
                }

            // STEP 4: Apply generated list of options to control
                this.CheckableItems = items;

            // STEP 5: FLAG that we can begin responding to events again
                this._notifyAdapterOfChange = notifyAdapterOfChangePrev;
        }

        public void RefreshItemsCheckedState()
        {
            // STEP 1: Turn OFF change notifications to adapter
                bool notifyAdapterOfChangePrev = this._notifyAdapterOfChange;
                this._notifyAdapterOfChange = false;

            // STEP 2: Find Unique Entity IDs from collection
                var entitiesSelected = new Dictionary<Guid, Entity>();
                var propertyValueStored = this.DataSource.PropertyValue as CollectionPropertyValue;
                if (propertyValueStored != null)
                {
                    foreach (object item in propertyValueStored.Values)
                    {
                        var entity = item as Entity;
                        if (entity != null)
                            entitiesSelected[entity.Id] = entity;
                    }
                }

            // STEP 3: Update CheckableItems collection
                foreach (CheckableItemWrapper<Entity> item in this.CheckableItems)
                {
                    item.IsChecked = entitiesSelected.ContainsKey(item.Value.Id);
                }

            // STEP 5: FLAG that we can begin responding to events again
                this._notifyAdapterOfChange = notifyAdapterOfChangePrev;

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

                this._notifyAdapterOfChange = this._dataSource != null;

                this.RefreshItemsList();
                this.RefreshItemsCheckedState();
            }
        }

        private void UnbindDataSource(PropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            if (datasource.EditorControl == this)
                datasource.EditorControl = null;

            datasource.EntitiesChanged -= new EntitiesChangedEventHandler(OnDatasourceEntityChanged);
            datasource.PropertyValueChanged -= new Entities.EntityPropertyChangedEventHandler(OnDatasourcePropertyValueChanged);
        }

        private void BindDataSource(PropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            datasource.EditorControl = this;

            datasource.EntitiesChanged += new EntitiesChangedEventHandler(OnDatasourceEntityChanged);
            datasource.PropertyValueChanged += new Entities.EntityPropertyChangedEventHandler(OnDatasourcePropertyValueChanged);
        }

        void OnDatasourcePropertyValueChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            //this.DataSourceEntity.Revert();
            _value = this.DataSource.PropertyValue.ShallowCopy();
            _valueIsValid = true;

            if (this._ignoreAdapterChange)
                return;

            //var value = _value as CollectionPropertyValue;
            //if (value != null)
            //    this.Values = value.Values; //TODO
            //else
            //    this.Values = null;
            
            //this.RefreshItemsList();
            this.RefreshItemsCheckedState();
        }

        protected void OnDatasourceEntityChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            //Now that we have an EntityCollection, we have access to Environment and CMFSystem
            //And can fetch an item list for the control
            this.RefreshItemsList();
            this.RefreshItemsCheckedState();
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

        //public IEnumerable<object> Values
        //{
        //    get { return _values; }
        //    protected set
        //    {
        //        if (_values == value)
        //            return;

        //        //TODO Detach events
        //        /*if (_values != null)
        //            _values.PropertyChanged -= new Entities.PropertyChangedEventHandler(_valueEntity_PropertyChanged);*/

        //        _values = value;
        //        this.SelectedValue = _values;

        //        //TODO: Attach events
        //        /*
        //        if (_values != null)
        //            _values.PropertyChanged +=new Entities.PropertyChangedEventHandler(_valueEntity_PropertyChanged);*/
        //    }
        //}

        //void _valueEntity_PropertyChanged(Entity sender, PropertyChangedArgs e)
        //{
        //    if ((e == null) || (e.Property == null))
        //        return;

        //    if (e.Property.Name == this.LabelPropertyName)
        //        this.RefreshItemsList();
        //}

        public PropertyValue Value
        {
            get
            {
                return _value;
            }
            set
            {
                // STEP 1: Check Input
                    if ((value != null) && !(value is CollectionPropertyValue) && !(value is IndeterminatePropertyValue))
                        throw new ArgumentException("Property Value must be a CollectionPropertyValue or IndeterminatePropertyValue");

                // STEP 2: Abort if nothing to do
                    if (PropertyValue.ValueEquals(_value, value))
                        return;

                // STEP 3: Record previous value
                    PropertyValue valuePrevious = (_value != null) ? _value.ShallowCopy() : null;

                // STEP 4: Store new property value
                    _value = value;    // Cached value

                    if (_value is CollectionPropertyValue)
                    {
                        // DISPLAY Value + Wire up to change notifications
                        //this.Values = ((SimplePropertyValue)_value).Value as Entity;   //TODO: Change to a collection
                        _valueIsValid = true;
                    }
                    else
                    {
                        // detatch from any previous value change handlers
                        //this.Values = null;        //TODO: Change to a collection
                        _valueIsValid = false;
                    }

                // STEP 6: RAISE a ValueChanged event
                    if (this._notifyAdapterOfChange)
                    {
                        Property property = this.DataSource != null
                            ? this.DataSource.Property
                            : null;

                        OnValueChanged(
                            new PVEValueChangedArgs(property, valuePrevious, _value)
                        );
                    }
            }
        }


        protected virtual void OnValueChanged(PVEValueChangedArgs e)
        {
            bool ignoreAdapterChangePrev = this._ignoreAdapterChange;
            this._ignoreAdapterChange = true;

            if (this.ValueChanged != null)
                this.ValueChanged(this, e);

            // Commit value immediately if it is valid
            if ((this.IsValueValid) && (this.DataSource != null))
            {
                this.DataSource.Commit();
            }

            this._ignoreAdapterChange = ignoreAdapterChangePrev;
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

            // ABORT if nothing to do
            if (!this._notifyAdapterOfChange)
                return;

            // STEP 1: Get reference to property (needed to parse string)
                Property property = this.DataSource != null ? this.DataSource.Property : null;
                if (property == null)
                    return;

            // STEP 3: Attempt to parse value
                var value = property.Type.NewPropertyValue(this.DataSource.Entities, property) as CollectionPropertyValue;
                _valueParsingMessages = new MessageCollection();

                if (value != null)
                {
                    //foreach (CheckableItemWrapper<Entity> item in this.SelectedItems)
                    //{
                    //    var valueEntity = item.Value as Entity;
                    //    if (valueEntity != null)
                    //    {
                    //        object key = ((CollectionPropertyValue)value).RequestNewKey();
                    //        object dummy;
                    //        ((CollectionPropertyValue)value).SetValue(key, valueEntity, PropertySetArgs.UserSpecifiedValue, out dummy);
                    //    }
                    //}

                    bool ignoreAdapterChangePrev = this._ignoreAdapterChange;
                    this._ignoreAdapterChange = true;

                    foreach (CheckableItemWrapper<Entity> item in this.CheckableItems)
                    {
                        if (item.IsChecked)
                        {
                            object dummy;
                            value.SetValue(value.RequestNewKey(), item.Value, PropertySetArgs.UserSpecifiedValue, out dummy);
                        }
                    }
                    _valueParsingResult = OperationResult.Success | OperationResult.DataChanged;

                    this._ignoreAdapterChange = ignoreAdapterChangePrev;
                }
                else
                {
                    _valueParsingMessages.Add(MessageType.SystemError, "Incompatible Property", "This control cannot be used to edit this property as it is not of the expected type (CollectionPropertyValue)", "");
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

                        if (this._notifyAdapterOfChange)
                        {
                            // RAISE ValueChanged event manually
                            OnValueChanged(
                                new PVEValueChangedArgs(property, _value, null)
                            );
                        }
                }
        }
        #endregion  // Event Handlers
    }
}
