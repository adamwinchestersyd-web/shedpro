using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.UI.WPF.ValueEditors;

namespace Resolv.CMF.UI.WPF.PropertyValueEditors
{
    [TemplatePart(Name = CollectionPropertyValueEditorRow.PART_EditorControl, Type = typeof(ContentPresenter))]
    public class CollectionPropertyValueEditorRow : Control
    {
        #region Constants

        public const string PART_EditorControl = "PART_EditorControl";
        public const string PART_DeleteButton = "PART_DeleteButton";

        public const string PART_MenuButton = "PART_MenuButton";
        public const string PART_MenuButtonMenu = "PART_MenuButtonMenu";

        public const string MENUITEM_Delete = "MENUITEM_Delete";
        public const string MENUITEM_InsertBefore = "MENUITEM_InsertBefore";
        public const string MENUITEM_InsertAfter = "MENUITEM_InsertAfter";

        #endregion // Constants



        #region Field Declarations

        private CollectionPropertyValue _collection;

        private ContentPresenter _editorControlPresenter;
        private IValueEditorSelector _valueEditorSelector;

        private bool _ignoreEditorControlChanges;

        #endregion // Field Declarations


        #region Dependency Properties

        public static readonly DependencyProperty KeyProperty =
            DependencyProperty.Register(
                "Key",
                typeof(object),
                typeof(CollectionPropertyValueEditorRow),
                new FrameworkPropertyMetadata()
            );

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                "Value",
                typeof(object),
                typeof(CollectionPropertyValueEditorRow),
                new FrameworkPropertyMetadata(ValuePropertyChangedCallback)
            );


        #endregion

        protected static void ValuePropertyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var row = d as CollectionPropertyValueEditorRow;
            
            // DEBUG CODE:
            //Debug.Print("CollectionPropertyValueEditorRow: ValuePropertyChangedCallback: {0} ({1}) [{2} -> {3}]", new object[] { d, row, e.OldValue, e.NewValue });

            if ((row == null) || (row.EditorControl == null) || (row.EditorControl.Adapter == null))
            {
                // DEBUG CODE:
                Debug.Print("ValuePropertyChangedCallback: ABORTING due to no EditorControl, or no EditorControl Adapter");
                return;
            }

            row.EditorControl.Adapter.ValueCommitted = e.NewValue;
        }

        #region Constructors

        static CollectionPropertyValueEditorRow()
        {
            // Specify CLR type for WPF ControlTemplate
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CollectionPropertyValueEditorRow),
                new FrameworkPropertyMetadata(typeof(CollectionPropertyValueEditorRow))
            );
        }

        public CollectionPropertyValueEditorRow()
        {
        }

        #endregion  // Constructors



        #region Public Properties

        public IValueEditorSelector ValueEditorSelector
        {
            get { return _valueEditorSelector ?? (_valueEditorSelector = DefaultValueEditorSelector.Instance); }
            set { _valueEditorSelector = value; }
        }

        public CollectionPropertyValue Collection
        {
            get { return _collection; }
            private set
            {
                if (_collection == value)
                    return;

                if (_collection != null)
                {
                    _collection.CollectionPropertyChanged -= new CollectionPropertyChangedEventHandler(HandleCollectionPropertyChanged);    
                }

                _collection = value;

                if (_collection != null)
                {
                    _collection.CollectionPropertyChanged += new CollectionPropertyChangedEventHandler(HandleCollectionPropertyChanged);
                }
            }
        }

       
        public object Key
        {
            get { return GetValue(CollectionPropertyValueEditorRow.KeyProperty); }
            private set { SetValue(CollectionPropertyValueEditorRow.KeyProperty, value); }
        }

        
        public object Value
        {
            get { return GetValue(CollectionPropertyValueEditorRow.ValueProperty); }
            private set { SetValue(CollectionPropertyValueEditorRow.ValueProperty, value); }
        }

        public IValueEditor EditorControl { get; set; }



        public void SetCollectionItem(CollectionPropertyValue value, object elementKey)
        {
            this.Collection = value;

            if (this.Collection == null)
                return;


            this.Key = elementKey;

            this.Value = this.Collection.GetValue(elementKey);

            RefreshEditorControl();
        }


        public void DeleteCollectionItem()
        {
            if (this.Collection == null || this.Key == null) return;

            //Debug.Print(
            //    "COLLECTION PROPERTY EDITOR - ITEM >> Deleting Item with Key=\"{0}\" + Value=\"{1}\"",
            //    new object[] { this.Key, this.Value }
            //);

            this.Collection.DeleteValue(this.Key);

            //Debug.Print(
            //    "COLLECTION PROPERTY EDITOR - ITEM >> Item Deleted. This item now (Key=\"{0}\" + Value=\"{1}\")",
            //    new object[] { this.Key, this.Value }
            //);
        }


        public bool RefreshValue()
        {
            if (this.Collection == null || this.Key == null)
                return false;

            _ignoreEditorControlChanges = true;
            this.Value = this.Collection.GetValue(this.Key);
            _ignoreEditorControlChanges = false;

            return true;
        }


        public bool RefreshEditorControl()
        {
            // STEP 1: Check state / ABORT if nothing to do
                if (_editorControlPresenter == null)
                    return false;

                if (_editorControlPresenter.Content != null)
                    return false;

            // STEP 2: Determine type of editor to use
                var propertyValuePolicy = _collection.Entity.GetPropertyValuePolicy(_collection.Property) as CollectionPropertyValuePolicy;
                ValuePolicy valuePolicy = (propertyValuePolicy != null) 
                    ? propertyValuePolicy.GetValuePolicy((this.Key.ToString())) 
                    : null;

                IValueEditor editor = this.ValueEditorSelector.GetValueEditor(_collection, this.Value, valuePolicy);

            // STEP 3: Initialise value adapter
                // Initialise value adapter
                editor.Adapter = new ValueEditorAdapter(_collection, valuePolicy);
                editor.Adapter.ValueWorkingChanged += new EventHandler(HandleEditorControlValueWorkingChanged);
                editor.Adapter.ValueCommitted = this.Value;  // Set this after wiring events

            // STEP 4: Store references to the active editor control and its adapter
                this.EditorControl = editor;

            // STEP 5: Display the control
                _editorControlPresenter.Content = editor;

            return true;
        }

        #endregion // Public Properties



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

            this.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(HandleButtonClick));

            var contextMenu = GetTemplateChild(PART_MenuButtonMenu) as ContextMenu;
            if (contextMenu != null)
                contextMenu.AddHandler(MenuItem.ClickEvent, new RoutedEventHandler(HandleMenuClick));

            RefreshEditorControl();
        }




        void HandleButtonClick(object sender, RoutedEventArgs e)
        {
            var senderButton = e.OriginalSource as ButtonBase;
            if (senderButton == null) return;

            switch (senderButton.Name)
            {
                case PART_DeleteButton:
                    this.DeleteCollectionItem();
                    break;

                case PART_MenuButton:
                    var menu = senderButton.FindName(PART_MenuButtonMenu);
                    var menuNative = menu as ContextMenu;
                    if (menuNative != null)
                    {
                        menuNative.Placement = PlacementMode.Bottom;
                        menuNative.PlacementTarget = senderButton;
                        menuNative.IsOpen = true;
                    }

                    break;
            }
        }

        void HandleMenuClick(object sender, RoutedEventArgs e)
        {
            MenuItem senderMenuItem = e.OriginalSource as MenuItem;
            if (senderMenuItem == null) return;

            var collectionOrdered = this.Collection as IOrderedCollectionPropertyValue;

            // Get default value policy
            var valuePolicy = this.Collection.PropertyValuePolicy.GetValuePolicy();


            switch (senderMenuItem.Name)
            {
                case MENUITEM_Delete:
                    this.DeleteCollectionItem();
                    break;

                case MENUITEM_InsertBefore:
                    if (collectionOrdered != null)
                    {
                        collectionOrdered.InsertValue((int)this.Key, valuePolicy.DefaultValue, PropertySetArgs.UserSpecifiedValue);
                    }
                    break;

                case MENUITEM_InsertAfter:
                    if (collectionOrdered != null)
                    {
                        int newKey = ((int)this.Key) + 1;
                        collectionOrdered.InsertValue(newKey, valuePolicy.DefaultValue, PropertySetArgs.UserSpecifiedValue);
                    }
                    break;

            }
        }

        void HandleCollectionPropertyChanged(PropertyValue sender, CollectionPropertyChangedArgs e)
        {
            // Handle changes to the underlying property value
            if (e.ChangeType != EntityPropertyChangeType.ItemValueChanged && e.ChangeType != EntityPropertyChangeType.ItemKeyChanged )
                return;

            if (e.PreviousKey != this.Key)
                return;

            if ((this.EditorControl == null) || (this.EditorControl.Adapter == null))
                return;

            // DEBUG CODE:
            //Debug.Print("COLLECTION PROPERTY EDITOR - ITEM >> Updating Display of Item with Key=\"{0}\" + Value=\"{1}\" to ( Key=\"{2}\" + Value=\"{3}\" )", new object[] { this.Key, this.Value, e.NewKey, e.NewValue });

            this.Key = e.NewKey;
            this.Value = e.NewValue;
        }


        void HandleEditorControlValueWorkingChanged(object sender, EventArgs e)
        {
            // Handle user changes to working value in editor control and apply them to the collection. Committing immediately

            if (_ignoreEditorControlChanges)
                return;

            var adapter = sender as ValueEditorAdapter;
            if (adapter == null)
                return;

            if (this.Collection == null)
                return;

            if (!adapter.ValueWorkingIsValid)
                return;

            if (this.Key == null)
                return;

            // DEBUG CODE:
            // Debug.Print("COLLECTION PROPERTY EDITOR - ITEM >> Applying new User value for Item with Key=\"{0}\" + Value=\"{1}\" to ( New Value=\"{2}\" )", new object[] { this.Key, this.Value, adapter.ValueWorking });

            this.Collection.SetValue(this.Key, adapter.ValueWorking);
            adapter.Commit();
        }

        #endregion // Event Handlers

    }

    /// <summary>
    /// Listbox for editing multiple values
    /// </summary>
    [TemplatePart(Name = CollectionPropertyValueEditor.PART_Items, Type = typeof(Panel))]
    public class CollectionPropertyValueEditor : Control, IPropertyValueEditor, IValueEditorErrorDisplay
    {
        public const string PART_Items = "PART_Items";
        public const string PART_AddButton = "PART_AddButton";


        #region Field Declarations

        private CollectionPropertyValueEditorEntityBinding _dataSource = null;

        private MessageCollection _valueParsingMessages;
        private OperationResult _valueParsingResult;

        private PropertyValue _value;
        private bool _valueIsValid;
        private Panel _itemsPanel;

        #endregion // Field Declarations

        

        #region Constructors

        static CollectionPropertyValueEditor()
        {
            // Specify CLR type for WPF ControlTemplate
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(CollectionPropertyValueEditor),
                new FrameworkPropertyMetadata(typeof(CollectionPropertyValueEditor))
            );
        }

        public CollectionPropertyValueEditor() 
            : base()
        {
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
                var valueNative = value as CollectionPropertyValueEditorEntityBinding;
                if (valueNative == null && value != null)
                    throw new ArgumentException("Invalid PropertyValueEditorEntityBinding. ValueEditorCollectionPropertyEditor expects a binding of type CollectionPropertyValueEditorEntityBinding");

                if (_dataSource == value)
                    return;

                var dataSourcePrevious = _dataSource;
                _dataSource = valueNative;

                UnbindDataSource(dataSourcePrevious);
                BindDataSource(_dataSource);

                // Refresh value/binding
                this.Value = _dataSource != null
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
            get
            {
                // TODO: Implement this
                return new MessageCollection(0);
            }
        }

        public event ValueChangedEventHandler ValueChanged;

        public Entities.PropertyValue Value
        {
            get
            {
                return _value;
            }
            set
            {
                // STEP 1: Check Input
                    //if (value == null)
                    //    throw new ArgumentNullException("value");

                    var valueNative = value as CollectionPropertyValue;
                    if (value != null && valueNative == null && value != null && !(value is IndeterminatePropertyValue))
                        throw new ArgumentException("Property Value must be a CollectionPropertyValue or IndeterminatePropertyValue");

                // STEP 2: Abort if nothing to do
                    if (PropertyValue.ValueEquals(_value, value))
                        return;

                // STEP 3: Record previous value
                    PropertyValue valuePrevious = (_value != null) ? _value.ShallowCopy() : null;

                // STEP 4: Store new property value
                    var valuePreviousNative = _value as CollectionPropertyValue;
                    if (valuePreviousNative != null)
                    {
                        valuePreviousNative.CollectionPropertyChanged -= this.HandleCollectionPropertyChanged;
                    }

                    _value = value;    // Cached value

                    if (valueNative != null)
                    {
                        valueNative.CollectionPropertyChanged += this.HandleCollectionPropertyChanged;
                    }

                // STEP 5: FLAG whether value is valid
                    if (_value is CollectionPropertyValue)
                    {
                        _valueIsValid = true;
                    }
                    else
                    {
                        _valueIsValid = false;
                    }

                // Update items
                this.RefreshItems();

                // STEP 5: RAISE a ValueChanged event
                Property property = this.DataSource != null ? this.DataSource.Property : null;
                OnValueChanged(
                    new PVEValueChangedArgs(property, valuePrevious, _value)
                );
            }
        }

        void HandleCollectionPropertyChanged(PropertyValue sender, CollectionPropertyChangedArgs e)
        {
            this.RefreshItems();
        }


        #endregion // IPropertyValueEditor Members



        private void UnbindDataSource(CollectionPropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            if (datasource.EditorControl == this)
                datasource.EditorControl = null;

            //datasource.PropertyValuePolicyChanged -= new EventHandler(OnDatasourcePropertyValuePolicyChanged);
            //datasource.PropertyDefinitionChanged -= new EventHandler(OnDatasourcePropertyDefinitionChanged);
            datasource.PropertyValueChanged -= new Entities.EntityPropertyChangedEventHandler(OnDatasourcePropertyChanged);
        }

        private void OnDatasourcePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // Get value from Binding
            this.Value = this.DataSource.PropertyValue.ShallowCopy();
        }


        private void BindDataSource(CollectionPropertyValueEditorEntityBinding datasource)
        {
            if (datasource == null)
                return;

            datasource.EditorControl = this;

            //datasource.PropertyValuePolicyChanged += new EventHandler(OnDatasourcePropertyValuePolicyChanged);
            //datasource.PropertyDefinitionChanged += new EventHandler(OnDatasourcePropertyDefinitionChanged);
        }


        //protected void OnDatasourcePropertyDefinitionChanged(object sender, EventArgs e)
        //{
        //    // STEP 1: Ensure that combo box items are refreshed
        //    OnDatasourcePropertyValuePolicyChanged(sender, e);
        //}

        //protected void OnDatasourcePropertyValuePolicyChanged(object sender, EventArgs e)
        //{
        //}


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



        public void RefreshItems()
        {
            // Reconcile items in stackpanel
            if (_itemsPanel == null)
                return;

            var valueNative = (this.Value as CollectionPropertyValue) 
                              ??
                              new OrderedCollectionPropertyValue(this.DataSource.Entities, this.DataSource.Property);


            // Prune existing child rows that are no longer in the collection, plus 
            // identify existing child rows associated with current items in the collection
            Dictionary<object, CollectionPropertyValueEditorRow> childRowsByKey = new Dictionary<object, CollectionPropertyValueEditorRow>(_itemsPanel.Children.Count);
            int i = 0;
            while (i < _itemsPanel.Children.Count)
            {
                var childRow = _itemsPanel.Children[i] as CollectionPropertyValueEditorRow;
                if ((childRow == null) || !valueNative.ContainsKey(childRow.Key))
                {
                    // DEBUG CODE:
                    // Debug.Print("COLLECTION PROPERTY EDITOR > Refresh() > Removing Item at index: {0} with key {1}", new object[] { i, childRow.Key });

                    _itemsPanel.Children.RemoveAt(i);
                    continue;
                }
                    
                childRowsByKey.Add(childRow.Key, childRow);
                i++;
            }


            int previousRowIndex = -1;
            foreach (object key in valueNative.Keys)
            {
                CollectionPropertyValueEditorRow row;
                if (childRowsByKey.TryGetValue(key, out row))
                {
                    // DEBUG CODE:
                    // Debug.Print("COLLECTION PROPERTY EDITOR > Refresh() > Refreshing Item Value with key {0}", new object[] { row.Key });

                    row.RefreshValue();
                    previousRowIndex = _itemsPanel.Children.IndexOf(row);
                } 
                else
                {
                    row = new CollectionPropertyValueEditorRow();
                    row.SetCollectionItem(valueNative, key);

                    // DEBUG CODE:
                    // Debug.Print("COLLECTION PROPERTY EDITOR > Refresh() > INSERTING Item with key {0} at index {1}", new object[] { row.Key, previousRowIndex + 1 });
                    _itemsPanel.Children.Insert(previousRowIndex + 1, row);

                    previousRowIndex++;
                }
            }
        }



        /// <summary>
        /// Get references to named parts of control template on application
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _itemsPanel = GetTemplateChild(PART_Items) as Panel;

            if (_itemsPanel == null)
                throw new InvalidOperationException(String.Format("Control Template for Property Sheet is missing required Panel {0}", PART_Items));

            // Bind event listeners to child control
            this.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(HandleButtonClick));

            this.RefreshItems();

        }



        void HandleButtonClick(object sender, RoutedEventArgs e)
        {
            var senderButton = e.OriginalSource as ButtonBase;
            if (senderButton == null)
                return;

            switch (senderButton.Name)
            {
                case PART_AddButton:
                    var valueNative = this.Value as CollectionPropertyValue;
                    if (valueNative != null)
                    {
                        object newKey = valueNative.RequestNewKey();
                        valueNative.SetValue(newKey, valueNative.PropertyValuePolicy.GetValuePolicy().DefaultValue, PropertySetArgs.UserSpecifiedValue);

                        // DEBUG CODE:
                        // Debug.Print("COLLECTION PROPERTY EDITOR >> Adding new Item with Key=\"{0}\"", new object[] {newKey});
                    }
                    break;
            }

        }

    }
}
