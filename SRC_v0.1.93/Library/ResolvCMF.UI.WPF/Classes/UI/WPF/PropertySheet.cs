using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Threading;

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
using System.Windows.Threading;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Text;
using Resolv.CMF.UI.WPF.PropertyValueEditors;
using Resolv.CMF.UI.WPF.ValueEditors;
using PropertyChangedEventHandler = Resolv.CMF.Entities.EntityPropertyChangedEventHandler;
using ValueType = Resolv.CMF.Schema.ValueTypes.ValueType;


namespace Resolv.CMF.UI.WPF
{
    public static class FocusHelper
    {
        // TODO: Move this class to Resolv.WPF

        public static void Focus(UIElement element)
        {
            element.Dispatcher.BeginInvoke(DispatcherPriority.Input, new ThreadStart(delegate()
            {
                element.Focus();
            }));
        }

        public static void DisableFocus(UIElement element)
        {
            element.Dispatcher.BeginInvoke(DispatcherPriority.Background, new ThreadStart(delegate()
            {
                element.Focusable = false;
            }));
        }
    }



    public enum PropertySheetItemMode : int
    {
        UNDEFINED = 0,
        Display = 1,
        Edit = 2
    }

    [TemplatePart(Name = PropertySheet.PART_MainGrid, Type = typeof(Grid))]
    [TemplatePart(Name = PropertySheet.PART_PropertyList, Type = typeof(ListView))]
    [TemplatePart(Name = PropertySheet.PART_NameColumn, Type = typeof(GridViewColumn))]
    [TemplatePart(Name = PropertySheet.PART_ValueColumn, Type = typeof(GridViewColumn))]
    [TemplatePart(Name = PropertySheet.PART_DescriptionBox, Type = typeof(TextBlock))]
    public class PropertySheet : Control, IEntityEditor, ICMFObjectEditorController
    {

        #region Dependency Properties

        public static readonly DependencyProperty EditorControlSelectorProperty =
            DependencyProperty.Register(
                "EditorControlSelector",
                typeof(PropertySheetEditorControlSelector),
                typeof(PropertySheet),
                new FrameworkPropertyMetadata(null)
            );

        public static readonly DependencyProperty PropertyColumnWidthProperty =
            DependencyProperty.Register(
                "PropertyColumnWidth",
                typeof(double),
                typeof(PropertySheet),
                new FrameworkPropertyMetadata(Double.NaN, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender)
            );

        public static readonly DependencyProperty ContentBackgroundProperty =
            DependencyProperty.Register(
                "ContentBackground",
                typeof(Brush),
                typeof(PropertySheet),
                new FrameworkPropertyMetadata(Brushes.White, FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender)
            );

        public static readonly DependencyProperty ContentDividerBrushProperty =
            DependencyProperty.Register(
                "ContentDividerBrush",
                typeof(Brush),
                typeof(PropertySheet),
                new FrameworkPropertyMetadata(new SolidColorBrush(Color.FromRgb(0xDE,0xDE,0xDE)), FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsArrange | FrameworkPropertyMetadataOptions.AffectsRender)
            );

        public static readonly DependencyProperty SelectedItemDescriptionProperty =
            DependencyProperty.Register(
                "SelectedItemDescription",
                typeof(string),
                typeof(PropertySheet)
            );
        #endregion // Dependency Properties


        #region Constants

        public const string PART_MainGrid = "PART_MainGrid";
        public const string PART_PropertyList = "PART_PropertyList";
        public const string PART_NameColumn = "PART_NameColumn";
        public const string PART_ValueColumn = "PART_ValueColumn";
        public const string PART_DescriptionBox = "PART_DescriptionBox";

        public const string PART_DisplayContainer = "PART_DisplayContainer";
        public const string PART_DisplayControl = "PART_DisplayControl";
        public const string PART_EditorContainer = "PART_EditorContainer";
        public const string PART_EditorControl = "PART_EditorControl";

        #endregion // Constants


        #region Field Declarations

        protected static ControlTemplate EditorErrorAdornerTemplate;

        private Grid _mainGrid;
        private ListView _propertyList;
        private GridViewColumn _colProperty;
        private GridViewColumn _colValue;
        private TextBlock _descriptionBox;

        private bool _environmentDisposeOnClose;

        // Collection to which the property list is data bound
        private ObservableCollection<Item> _propertyListItems;
        private Item _previousFocusedItem;
        private Item _currentFocusedtem;

        private EntitySelection _entities;
        private EntitySelection _entitiesSource;

        private CMFEnvironment _environment;
        private bool _useCommands = true;

        #endregion // Field Declarations


        #region Constructors

        static PropertySheet()
        {
            // Specify CLR type for WPF ControlTemplate
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(PropertySheet),
                new FrameworkPropertyMetadata(typeof(PropertySheet))
            );

            // Get a reference to the property sheet error adorner template
            EditorErrorAdornerTemplate = Application.Current.TryFindResource(new ComponentResourceKey(typeof(PropertySheet), "PropertySheetErrorAdornerTemplate")) as ControlTemplate;
        }

        public PropertySheet()
        {
        }


        #endregion  // Constructors


        #region Public Properties


        #region Implementation of IEntityEditor

        public CMFEnvironment Environment
        {
            get { return _environment; }
            set { _environment = value; }
        }

        public bool EnvironmentDisposeOnClose
        {
            get { return this._environmentDisposeOnClose; }
            set { _environmentDisposeOnClose = value; }
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return true; }
        }


        public EntitySelectionType EntityEditorSelectionTypesAllowed
        {
            get { return EntitySelectionType.MultipleSelection; }
        }


        /// <summary>
        /// Gets or sets a reference to an external EntitySelection collection, which 
        /// will be monitored for changes
        /// </summary>
        public EntitySelection EntityEditorTarget
        {
            get { return _entitiesSource; }
            set 
            {
                // Abort if nothing to do
                if (_entitiesSource == value)
                    return;

                // Record that we have a "live" binding
                _entitiesSource = value;

                // Store working reference to entities collection
                SetEntitySelection(value);
            }
        }

        public OperationResult CMFObjectSave()
        {
            // STEP 1: Ensure all in-progress edits are committed to the entity(ies)
                var result = this.CMFObjectEditorCommit();
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Save the target entity(ies)
                var entities = this.EntityEditorTarget;
                if (entities != null)
                    result = result.CombineLinked(entities.SaveItems());

            // RETURN: Combined result of commit and save operations
            return result;
        }

        public OperationResult CMFObjectEditorCommit()
        {
            // STEP 1: ABORT if nothing to do
                if (this._propertyList == null || this._propertyList.SelectedItems == null)
                {
                    return OperationResult.Success | OperationResult.Cancelled;
                }

            // STEP 2: Commit every selected item
                OperationResult result = OperationResult.Success;
                foreach (Item item in this._propertyList.SelectedItems.OfType<Item>())
                {
                    result = result.CombineLinked(this.CommitItem(item));
                }

            // RETURN: Combined result of commit
            return result;
        }

        public OperationResult CMFObjectEditorRollback()
        {
            // STEP 1: ABORT if nothing to do
                if (this._propertyList == null || this._propertyList.SelectedItems == null)
                {
                    return OperationResult.Success | OperationResult.Cancelled;
                }

            // STEP 2: Revert every selected item
                OperationResult result = OperationResult.Success;
                foreach (Item item in this._propertyList.SelectedItems.OfType<Item>())
                {
                    result = result.CombineLinked(this.RollbackItem(item));
                }

            // RETURN: Combined result of commit
            return result;
        }

        public bool CMFViewerClose(bool forceClose)
        {
            // STEP 1: Dispose of entities collection and disconnect event listeners
                if (this._entities != null)
                {
                    this._entities.Dispose();
                    this.SetEntitySelection(null);
                }

            // STEP 2: Dipose of environment (if requested)
                if (this.EnvironmentDisposeOnClose)
                {
                    var environment = this.Environment;
                    if (environment != null)
                        environment.Dispose();
                }

            // RETURN: Success
            return true;
        }

        public event EntityEditorTargetChangedEventHandler EntityEditorTargetChanged;

        #endregion



        public PropertySheetEditorControlSelector EditorControlSelector
        {
            get { return (PropertySheetEditorControlSelector)GetValue(EditorControlSelectorProperty); }
            set { SetValue(EditorControlSelectorProperty, value); }
        }




        public bool UseCommands
        {
            get { return _useCommands; }
            set { _useCommands = value; }
        }


        public EntitySelectionType EntitiesSelectionType
        {
            get 
            {
                return (_entities == null) 
                    ? EntitySelectionType.NONE 
                    : _entities.SelectionType;
            }
        }




        /// <summary>
        /// Gets the current selection, or sets the selection using value semantics 
        /// (i.e. there will not be a reference to any outside collection)
        /// </summary>
        public IEnumerable<Entity> Entities
        {
            get { return new List<Entity>(_entities); }
            set
            {
                // ABORT if nothing to do
                if ((_entities != null) && (value != null) && _entities.SequenceEqual<Entity>(value))
                {
                    if (_entitiesSource == null)
                    {
                        // Do not quit if entitiesSource is set as setting Entities is meant to 
                        // clear the "link" to an outside collection (creating a fresh copy of 
                        // the collection)
                        return;
                    }
                }

                // Clear ObservableCollection version of the entities collection (this 
                // will also clear _entities)
                _entitiesSource = null;

                // Update stored collection and REFRESH display
                var selection = (value != null) ? new EntitySelection(value) : null;
                SetEntitySelection(selection);
            }
        }

        public double PropertyColumnWidth
        {
            get { return (double) GetValue(PropertySheet.PropertyColumnWidthProperty); }
            set { SetValue(PropertySheet.PropertyColumnWidthProperty, value); }
        }

        public Brush ContentBackground
        {
            get { return GetValue(PropertySheet.ContentBackgroundProperty) as Brush; }
            set { SetValue(PropertySheet.ContentBackgroundProperty, value); }
        }

        public Brush ContentDividerBrush
        {
            get { return GetValue(PropertySheet.ContentDividerBrushProperty) as Brush; }
            set { SetValue(PropertySheet.ContentDividerBrushProperty, value); }
        }

        public string SelectedItemDescription {
            get { return GetValue(PropertySheet.SelectedItemDescriptionProperty) as string; }
            set { SetValue(PropertySheet.SelectedItemDescriptionProperty, value); }
        }


        #endregion // Public Properties



        #region Public Methods

        public void SelectNone()
        {
            if (this._propertyList == null)
                return;

            this._propertyList.SelectedIndex = -1;            
        }


        public void MoveSelectionUp()
        {
            if (this._propertyList == null)
                return;

            if (this._propertyList.SelectedIndex > 0)
                this._propertyList.SelectedIndex -= 1;

        }

        public void MoveSelectionDown()
        {
            if (this._propertyList == null)
                return;

            if (this._propertyList.SelectedIndex < this._propertyList.Items.Count)
                this._propertyList.SelectedIndex += 1;
        }



        /// <summary>
        /// Refreshes the display of properties / values. Use this method after setting 
        /// the Entities property. If the EntitiesSource property is used, then there 
        /// is no need to manually refresh when the collection is changed
        /// </summary>
        public void Refresh(bool clearAll = false)
        {
            // STEP 1: Check state and abort if nothing to do
                // Do nothing if we are not correctly initialised (_propertyList is set 
                // when the ControlTemplate is applied)
                if (_propertyList == null)
                    return;

                EntitySelectionType entitiesSelectionType = this.EntitiesSelectionType;
                if (entitiesSelectionType == EntitySelectionType.NONE)
                {
                    _propertyListItems = null;
                    _propertyList.ItemsSource = _propertyListItems;
                    return;
                }

            // STEP 2: (Re)initialise property list items observable collection
                if (clearAll || _propertyListItems == null)
                    _propertyListItems = new ObservableCollection<Item>();

            // STEP 3: Get Enumerable list of Classes used in the selection
                IList<Class> selectionClasses = _entities.SelectionClasses;

            // STEP 4: Get first class in list (this will be used for property labels etc)
                Class cmfClass = selectionClasses.FirstOrDefault();
                if (cmfClass == null)
                    return;

            // STEP 5: Get list of common properties, specifying group settable only when we 
            //         are in MultipleSelection mode
                Dictionary<string, Property> properties = Class.GetCommonProperties(
                    selectionClasses,
                    (entitiesSelectionType == EntitySelectionType.MultipleSelection),
                    true
                );


            // STEP 6: Prune existing rows that are no longer in the properties collection, plus 
            //         identify existing rows associated with properties the collection
                Dictionary<string, Item> itemsByKey = new Dictionary<string, Item>(properties.Count);
                int i = 0;
                while (i < _propertyListItems.Count)
                {
                    var item = _propertyListItems[i];
                    if (!properties.ContainsKey(item.Property.Name))
                        _propertyListItems.RemoveAt(i); // Remove unneeded row

                    // Store information about the existing row
                    itemsByKey.Add(item.Property.Name, item);
                    i++;
                }


            // STEP 7: Insert / Append current propereties

                int previousRowIndex = -1;
                foreach (Property property in properties.Values)
                {
                    // Get Property Value
                    PropertyValue value = (_entities != null)
                        ? _entities.GetPropertyValue(property)
                        : null;

                    // Get existing row, or create new row
                    Item row;
                    if (!itemsByKey.TryGetValue(property.Name, out row))
                    {
                        // Row doesn't exist
                        row = new Item(
                            this,
                            property,
                            cmfClass.GetPropertySettings(property.Name),
                            value
                        );

                        _propertyListItems.Insert(previousRowIndex + 1, row);

                        // Increment previous row index for next iteration
                        previousRowIndex++;
                    }
                    else
                    {
                        row.Value = value;

                        // Record existing row index for next iteration
                        previousRowIndex = _propertyListItems.IndexOf(row);
                    }
                }



            //// STEP 6: Build list of property/value pairs
            //foreach (Property property in properties.Values)
            //{
            //    PropertyValue value = null;

            //    // Get Property Value
            //    if (_entities != null)
            //        value = _entities.GetPropertyValue(property);

            //    // Add "item" to property sheet
            //    Item item = new Item(
            //            this,
            //            property,
            //            cmfClass.GetPropertySettings(property.Name),
            //            value
            //        );

            //    _propertyListItems.Add(item);

            //    // TEST CODE: Init all edit controls
            //    //_setPropertySheetItemMode(item, PropertySheetItemMode.Edit, false);
            //    //_setPropertySheetItemMode(item, PropertySheetItemMode.Display, false);

            //}

            // STEP 7: Update ListView Items Source (for display)
            _propertyList.ItemsSource = _propertyListItems;

        }

        #endregion // Public Methods





        #region Event Handlers


        //protected override void OnLostFocus(RoutedEventArgs e)
        //{
        //    base.OnLostFocus(e);

        //    if (e.Source != this)
        //        return;

        //    this.SelectNone();
        //}

        protected override void OnLostKeyboardFocus(KeyboardFocusChangedEventArgs e)
        {
            base.OnLostKeyboardFocus(e);

            if (this.IsKeyboardFocusWithin)
            {
                return;
            }

			// Ensure that we haven't lost focus because the user has clicked out 
			// of the application (onto another application).
            var focusedElement = Keyboard.FocusedElement;

            // DEBUG CODE:
            //Debug.Print("PropertySheet.OnLostKeyboardFocus(): Keyboard.FocusedElement = {0}", focusedElement);

            if (focusedElement == null)
                return;

            if (focusedElement is ContextMenu)
                return;

            // DEBUG CODE:
            //Debug.Print("PropertySheet.OnLostKeyboardFocus(): Clearing Selection / Committing Edits");

            this.SelectNone();
        }


        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            base.OnPreviewKeyDown(e);

            // Block KeyDown events for keys that move the selection up and down whenever 
            // the previously focused item does not need the keyup event.
            switch (e.Key)
            {
                case Key.Up:
                    e.Handled = true;
                    this.MoveSelectionUp();
                    break;

                case Key.Down:
                    e.Handled = true;
                    this.MoveSelectionDown();
                    break;
            }
        }

        protected override void OnPreviewKeyUp(KeyEventArgs e)
        {
            base.OnPreviewKeyUp(e);

            // Block KeyUp events for keys that move the selection up and down whenever 
            // the previously focused item does not need the keyup event.
            switch (e.Key)
            {
                case Key.Up:
                    e.Handled = true;       // prevent further processing
                    break;

                case Key.Down:
                    e.Handled = true;       // prevent further processing
                    break;
            }
        }



        /// <summary>
        /// Get references to named parts of control template on application
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            _mainGrid = GetTemplateChild(PART_MainGrid) as Grid;
            _propertyList = GetTemplateChild(PART_PropertyList) as ListView;
            _colProperty = GetTemplateChild(PART_NameColumn) as GridViewColumn;
            _colValue = GetTemplateChild(PART_ValueColumn) as GridViewColumn;
            _descriptionBox = GetTemplateChild(PART_DescriptionBox) as TextBlock;

            if (_propertyList == null)
                throw new InvalidOperationException(String.Format("Control Template for Property Sheet is missing required ListView {0}", PART_PropertyList));

            // Force single selection only
            _propertyList.SelectionMode = SelectionMode.Single;

            // Bind event listeners to child control
            _propertyList.SelectionChanged += new SelectionChangedEventHandler(_propertyList_SelectionChanged);

            _descriptionBox.MouseLeftButtonDown += _descriptionBox_MouseLeftButtonDown;

            Refresh();
        }

        private void _descriptionBox_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ClickCount > 1) _mainGrid.RowDefinitions[1].Height = new GridLength(10.0);
        }

        void _propertyList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_propertyList == null || e.OriginalSource != _propertyList)
                return;

            SelectedItemDescription = string.Empty;

            // STEP 1: RECORD Previously focused item
            _previousFocusedItem = _currentFocusedtem;

            // STEP 2: Set all items being "unselected" back to Display mode
                foreach (object obj in e.RemovedItems)
                {
                    // _setPropertySheetItemMode will gracefully exit if handed null 
                    // reference for property sheet item
                    bool setResult = SetItemMode(
                        item:obj as Item, 
                        mode:PropertySheetItemMode.Display, 
                        setFocus:false
                    );

                    // TODO: Consider implementing multiple selection if needed 
                    //       (e.g. to select multiple properties and perform some action on them)
                    if (!setResult)
                    {
                        this._propertyList.SelectedItem = obj;
                        return;
                    }
                }

            // STEP 3: Set all items being "selected" to edit mode.
            // TODO: Consider the possibility of multiple selection here and don't 
            //       show multiple edit controls if more than one property item is 
            //       selected. For now ListView is set to single select only so 
            //       this is not a problem.
                foreach (object obj in e.AddedItems)
                {
                    Item item = obj as Item;

                    if (_isItemEditable(item))
                    {
                        // _setPropertySheetItemMode will gracefully exit if handed null  
                        // reference for property sheet item
                        SetItemMode(
                            item:item, 
                            mode:PropertySheetItemMode.Edit, 
                            setFocus:true
                        );
                    }

                    _currentFocusedtem = item;
                    SelectedItemDescription = item.PropertyDescription;
                }
        }


        private bool _isItemEditable(Item item)
        {
            if (item == null)
                return false;

            if (item.PropertySettings != null)
            {
                if (item.PropertySettings.IsReadOnly || (item.PropertySettings.IsUserEditable == false))
                {
                    return false;
                }
            }

            return true;
        }


        private bool TryGetItemListViewItem(Item item, out ListViewItem listViewItem)
        {
            // STEP 1: ABORT if we cannot proceed
                if (_propertyList == null)
                {
                    listViewItem = null;
                    return false;
                }

            // STEP 2: Get a reference to the (visual) container associated with the 
            //         specified item
                listViewItem = _propertyList.ItemContainerGenerator.ContainerFromItem(item) as ListViewItem;
                return listViewItem != null;
        }


        private bool TryGetItemEditControls(Item item, out UIElement editorContainer, out ContentControl editorControl)
        {
            ListViewItem listItem;
            if (!TryGetItemListViewItem(item, out listItem))
            {
                editorContainer = null;
                editorControl = null;
                return false;
            }

            return TryGetItemEditControls(listItem, out editorContainer, out editorControl);
        }

        private bool TryGetItemEditControls(ListViewItem listItem, out UIElement editorContainer, out ContentControl editorControl)
        {
            // STEP 1: ABORT if not possible to continue
                if (_propertyList == null)
                {
                    editorContainer = null;
                    editorControl = null;
                    return false;
                }

            // STEP 2: Get references to the container and the control (if available) 
            //         used for editing the item
                editorContainer = ListViewHelper.GetElementFromCellTemplate(_propertyList, 1, listItem, PART_EditorContainer);
                editorControl = ListViewHelper.GetElementFromCellTemplate(_propertyList, 1, listItem, PART_EditorControl) as ContentControl;

            // RETURN: TRUE if we could get both references
            return (editorContainer != null && editorControl != null);
        }



        private bool TryGetItemDisplayControls(Item item, out UIElement displayContainer, out UIElement displayControl)
        {
            ListViewItem listItem;
            if (!TryGetItemListViewItem(item, out listItem))
            {
                displayContainer = null;
                displayControl = null;
                return false;
            }

            return TryGetItemDisplayControls(listItem, out displayContainer, out displayControl);
        }

        private bool TryGetItemDisplayControls(ListViewItem listItem, out UIElement displayContainer, out UIElement displayControl)
        {
            // STEP 1: ABORT if not possible to continue
                if (_propertyList == null)
                {
                    displayContainer = null;
                    displayControl = null;
                    return false;
                }

            // STEP 2: Get references to the container and the control (if available) 
            //         used for displaying the item
                displayContainer = ListViewHelper.GetElementFromCellTemplate(_propertyList, 1, listItem, PART_DisplayContainer);
                displayControl = (displayContainer == null)
                    ? ListViewHelper.GetElementFromCellTemplate(_propertyList, 1, listItem, PART_DisplayControl)
                    : null;

            // RETURN: TRUE if we could get one of the references
            return (displayContainer != null || displayControl != null);
        }

        /// <summary>
        /// Request that the specified item commit any in-progress edits. If the item is 
        /// not in "edit mode" then success will be returned along with 
        /// OperationCancelled.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private OperationResult CommitItem(Item item)
        {
            // STEP 1: Attempt to get a reference to edit control
                UIElement ctlEditorContainer;
                ContentControl ctlEditorControl;

                TryGetItemEditControls(item, out ctlEditorContainer, out ctlEditorControl);

                if ((ctlEditorControl == null) || (ctlEditorControl.Visibility == Visibility.Visible))
                {
                    // Cannot get reference to edit controls, therefore we are 
                    return OperationResult.Success | OperationResult.Cancelled;
                }

            // STEP 2: Delegate to CommitItem method, passing it a reference to the edit control
                return this.CommitItem(ctlEditorControl.Content as IPropertyValueEditor);
                    
        }

        /// <summary>
        /// Request that the specified editor commit any in-progress edits
        /// </summary>
        /// <param name="itemEditor"></param>
        /// <returns></returns>
        private OperationResult CommitItem(IPropertyValueEditor itemEditor)
        {
            if (itemEditor == null)
                return OperationResult.Failure | OperationResult.Cancelled;

            var commitResult = itemEditor.DataSource.Commit();
            return commitResult.Status;
        }




        /// <summary>
        /// Request that the specified item commit any in-progress edits. If the item is 
        /// not in "edit mode" then success will be returned along with 
        /// OperationCancelled.
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private OperationResult RollbackItem(Item item)
        {
            // STEP 1: Attempt to get a reference to edit control
                UIElement ctlEditorContainer;
                ContentControl ctlEditorControl;

                TryGetItemEditControls(item, out ctlEditorContainer, out ctlEditorControl);

                if ((ctlEditorControl == null) || (ctlEditorControl.Visibility == Visibility.Visible))
                {
                    // Cannot get reference to edit controls, therefore we are 
                    return OperationResult.Success | OperationResult.Cancelled;
                }

            // STEP 2: Delegate to RollbackItem method, passing it a reference to the edit control
            return this.RollbackItem(ctlEditorControl.Content as IPropertyValueEditor);

        }

        /// <summary>
        /// Request that the specified editor commit any in-progress edits
        /// </summary>
        /// <param name="itemEditor"></param>
        /// <returns></returns>
        private OperationResult RollbackItem(IPropertyValueEditor itemEditor)
        {
            if (itemEditor == null)
                return OperationResult.Failure | OperationResult.Cancelled;

            return itemEditor.DataSource.Revert();
        }





        private bool SetItemMode(Item item, PropertySheetItemMode mode, bool setFocus)
        {
            // STEP 1: ABORT if nothing to do
                if (item == null)
                    return false;

            // STEP 2: Get a reference to the (visual) container associated with the 
            //         specified item
                ListViewItem listItem;
                if (!TryGetItemListViewItem(item, out listItem))
                    return false;

            // STEP 3: Get references to the container and the control (if available) 
            //         used for displaying the item
                UIElement ctlDisplayContainer;
                UIElement ctlDisplayControl;
                TryGetItemDisplayControls(listItem, out ctlDisplayContainer, out ctlDisplayControl);

            // STEP 4: Get references to the container and the control (if available) 
            //         used for editing the item
                UIElement ctlEditorContainer;
                ContentControl ctlEditorControl;
                TryGetItemEditControls(listItem, out ctlEditorContainer, out ctlEditorControl);


            // STEP 5: Handle commit for hosted edit controls, and ABORT if not successful
                if ((ctlEditorControl != null) && (ctlEditorControl.Visibility == Visibility.Visible) && (mode == PropertySheetItemMode.Display))
                {
                    // We will be hiding the edit control. Attempt to commit any unsaved changes. ABORT if changes could not be saved.
                    var commitResult = this.CommitItem(ctlEditorControl.Content as IPropertyValueEditor);
                    if (!commitResult.IsSuccess())
                        return false;
                }

            // STEP 6: Set visibility of display controls. If there is a container control, we'll handle visibility 
            // at that level. If no container control then we'll set visibility at the display control level
                if (ctlDisplayContainer != null)
                    ctlDisplayContainer.Visibility = (mode == PropertySheetItemMode.Display) ? Visibility.Visible : Visibility.Collapsed;

                if ((ctlDisplayControl != null) && (ctlDisplayContainer == null))
                    ctlDisplayControl.Visibility = (mode == PropertySheetItemMode.Display) ? Visibility.Visible : Visibility.Collapsed;

            // STEP 7: Initialise Editor control (if not already initialised)
                if ((mode == PropertySheetItemMode.Edit) && (ctlEditorControl != null))
                {
                    if (ctlEditorControl.Content == null)
                    {
                        if (this.EditorControlSelector != null)
                        {
                            Control editor = this.EditorControlSelector.SelectEditorControl(item, mode);

                            // Attempt to set style on editor
                            if (editor != null)
                            {
                                // 1) Style for Property Value Editor
                                ComponentResourceKey propertyValueEditorStyleKey = new ComponentResourceKey(editor.GetType(), "PropertySheetPropertyValueEditorStyle");
                                Style propertyValueEditorStyle = this.TryFindResource(propertyValueEditorStyleKey) as Style;
                                if (propertyValueEditorStyle != null)
                                    editor.Style = propertyValueEditorStyle;

                                // 2) Add event listener that will set default ValueEditor style for ValueEditor(s) contained 
                                //    in the PropertyValueEditor
                                var valueEditorCollection = editor as IValueEditorCollection;
                                if (valueEditorCollection != null)
                                {
                                    valueEditorCollection.ValueEditorCollectionChanged += this.HandleItemValueEditorCollectionChanged;
                                }

                                //var valueEditorCollection = editor as IStylableValueEditorCollection;
                                //if (valueEditorCollection != null)
                                //{
                                //    var valueEditorKeys = valueEditorCollection.GetValueEditorKeys();
                                //    if (valueEditorKeys.Count > 0)
                                //    {
                                //        var firstValueEditor = valueEditorCollection.GetValueEditor(valueEditorKeys[0]);
                                //        var firstValueEditorType = (firstValueEditor != null)
                                //                                       ? firstValueEditor.GetType()
                                //                                       : null;

                                //        if (firstValueEditorType != null)
                                //        {
                                //            ComponentResourceKey valueEditorStyleKey = new ComponentResourceKey(firstValueEditorType, "PropertySheetValueEditorStyle");
                                //            Style valueEditorStyle = this.TryFindResource(valueEditorStyleKey) as Style;
                                //            if (valueEditorStyle != null)
                                //            {
                                //                // Set default Style
                                //                valueEditorCollection.SetValueEditorControlStyle(valueEditorStyle);
                                //            }

                                //        }
                                //    }
                                //}

                                // 3) Set Error Adorner Template for overall PropertyValueEditor
                                if (EditorErrorAdornerTemplate != null)
                                {
                                    Adorners.SetTemplate(editor, EditorErrorAdornerTemplate);
                                }
                            }


                            if (ctlEditorControl is PropertySheetValueEditorPresenter)
                            {
                                ((PropertySheetValueEditorPresenter)ctlEditorControl).PropertySheetItem = item;
                            }

                            ctlEditorControl.Content = editor;
                        }
                    }
                    else
                    {
                        // Refresh property value policy
                        var editor = ctlEditorControl.Content as IPropertyValueEditor;
                        if (editor != null && editor.DataSource != null)
                        {
                            item.RefreshPropertyValuePolicy();
                            editor.DataSource.PropertyValuePolicy = item.PropertyValuePolicy;
                        }
                    }

                    // Revert to stored value when "entering" edit control
                    var propertyValueEditor = ctlEditorControl.Content as IPropertyValueEditor;
                    if (propertyValueEditor != null)
                    {
                        propertyValueEditor.DataSource.Revert();
                    }
                    
                }

            // STEP 8: Set visibility of edit controls: If there is a container control we'll set its 
            //         visibility. If there is no container then we'll set visibility of the actual 
            //         ContentControl that hosts the editor
                if (ctlEditorContainer != null)
                    ctlEditorContainer.Visibility = mode == PropertySheetItemMode.Edit ? Visibility.Visible : Visibility.Collapsed;

                if ((ctlEditorControl != null) && (ctlEditorContainer == null))
                    ctlEditorControl.Visibility = (mode == PropertySheetItemMode.Edit) ? Visibility.Visible : Visibility.Collapsed;

            // STEP 9: Set focus to editor control if we have just entered edit mode
                if (setFocus && (mode == PropertySheetItemMode.Edit) && (ctlEditorControl != null))
                {
                    ctlEditorControl.Focusable = true;
                    ctlEditorControl.Focus();

                    /*
                    if ((ctlEditorControl.Content != null) && (ctlEditorControl.Content is UIElement))
                    {
                        UIElement ctl = ((UIElement)ctlEditorControl.Content);
                        ctl.Focusable = true;
                        //FocusHelper.Focus(ctl);
                        ctl.Focus();
                    }
                    else 
                    {
                        //FocusHelper.Focus(ctlEditorControl);
                        ctlEditorControl.Focus();
                    }
                        */
                }

            // RETURN: Success
            return true;
        }

        void HandleItemValueEditorCollectionChanged(IValueEditorCollection sender, ValueEditorCollectionItemEventArgs e)
        {
            if (e.ChangeType == ValueEditorCollectionChangeType.ItemRemoved)
                return;

            if (e.Item == null)
                return;

            var control = e.Item as Control;
            if (control == null)
                return;

            Style valueEditorStyle = this.TryFindResource(new ComponentResourceKey(e.Item.GetType(), "PropertySheetValueEditorStyle")) as Style;
            if (valueEditorStyle != null)
            {
                // Set default Style
                control.Style = valueEditorStyle;
            }
        }




        /// <summary>
        /// Refreshes display in response to change in Observable EntitiesSource collection
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void _entities_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            // STEP 1: Refresh display
            Refresh(clearAll: true);
        }

        void _entities_EntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // TODO: Perform test to see if changed property is one we are interested in

            // TODO: Attempt to be more graceful and only refresh necessary item

            // TODO: Perform "Last Refreshed Serial" check and avoid repeat refreshes when replaying queued events

            // STEP 1: Refresh display
            Refresh();
        }

        #endregion // Event Handlers




        #region Protected Methods

        private void SetEntitySelection(EntitySelection selection)
        {
            // Abort if nothing to do
            if (_entities == selection)
                return;

            // Detatch listeners
            if (_entities != null)
            {
                // Detach Collection event handlers
                _entities.CollectionChanged -= new NotifyCollectionChangedEventHandler(_entities_CollectionChanged);
                _entities.EntityPropertyChanged -= new PropertyChangedEventHandler(_entities_EntityPropertyChanged);
            }

            // Replace entities selection reference
            _entities = selection;

            // Attach listener
            if (_entities != null)
            {
                // Attach collection event handlers
                _entities.CollectionChanged += new NotifyCollectionChangedEventHandler(_entities_CollectionChanged);
                _entities.EntityPropertyChanged += new PropertyChangedEventHandler(_entities_EntityPropertyChanged);
            }

            // REFRESH display
            Refresh(clearAll:true);
        }




        #endregion // Protected Methods


        /*
        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            base.OnRenderSizeChanged(sizeInfo);

            // Resize Columns
            ResizeColumns(sizeInfo.NewSize);
        }


        protected void ResizeColumns(Size size)
        {
            if ((_colProperty == null) || (_colValue == null))
                return;

            double newWidth = this.ActualWidth * (50.0 / 100.0);
            newWidth = (newWidth > 0.0) ? newWidth : 0.0;
            
            _colProperty.Width = (newWidth > 0.0) ? newWidth : 0.0;
            _colValue.Width = (newWidth > 0.0) ? newWidth : 0.0;
        }
         */


        /// <summary>
        /// Represents a single row in the property sheet.
        /// </summary>
        public class Item : INotifyPropertyChanged
        {
            private PropertyValuePolicy _propertyValuePolicy;
            private Property _property;
            private PropertySettings _propertySettings;
            private PropertyValue _value;
            private string _valueText;


            public Item(PropertySheet parent, Property property, PropertySettings propertySettings, PropertyValue propertyValue)
            {
                this.ParentPropertySheet = parent;
                this._property = property;
                this._propertySettings = propertySettings;
                this.Value = propertyValue;
            }


            public PropertySheet ParentPropertySheet
            {
                get;
                private set;
            }


            public EntitySelection Entities
            {
                get {
                    return (ParentPropertySheet != null) 
                        ? ParentPropertySheet._entities
                        : null;
                }
            }

            public bool UseCommands
            {
                get
                {
                    return (ParentPropertySheet != null) && ParentPropertySheet.UseCommands;
                }
            }


            

            public Property Property
            {
                get { return _property; }
                set
                {
                    if (_property == value)
                        return;

                    _property = value;

                    OnPropertyChanged("Property");
                }
            }

            

            public PropertySettings PropertySettings
            {
                get { return _propertySettings; }
                set
                {
                    if (_propertySettings == value)
                        return;

                    _propertySettings = value;

                    OnPropertyChanged("PropertySettings");
                    OnPropertyChanged("PropertyLabel");
                    OnPropertyChanged("PropertyDescription");
                }
            }

            

            public PropertyValue Value
            {
                get { return _value; }
                set
                {
                    // STEP 1: Generate text representation of property
                        // TODO: Implement a property within PropertySettings class (accessible via PropertyValuePolicy) that controls which formatter to use
                        string valueText = String.Format(ExpandedDisplayObjectFormatter.Instance, "{0:DE}", value);

                    // STEP 2: Compare property value and last text representation of property
                        bool valueChanged = !PropertyValue.ValueEquals(_value, value);
                        bool textChanged = String.Compare(_valueText, valueText, StringComparison.CurrentCulture) != 0;

                    // STEP 3: Store property and text representation
                        _value = value;
                        _valueText = valueText;

                    // STEP 4: RAISE property changed events
                        if (valueChanged)
                        {
                            OnPropertyChanged("Value");
                        }

                        if (textChanged) 
                        {
                            OnPropertyChanged("ValueText");
                        }                        
                }
            }

            public void RefreshPropertyValuePolicy()
            {
                if (this.Entities != null)
                {
                    _propertyValuePolicy = this.Entities.GetPropertyValuePolicy(this.Property);
                }
            }

            public PropertyValuePolicy PropertyValuePolicy
            {
                get
                {
                    if (_propertyValuePolicy == null)
                    {
                        this.RefreshPropertyValuePolicy();
                    }

                    return _propertyValuePolicy;
                }
            }

            public bool PropertyValueIsReadOnly
            {
                get
                {
                    var settings = this.PropertySettings;
                    if (settings == null)
                        return false;

                    return settings.IsReadOnly || !settings.IsUserEditable;
                }
            }


            public string ValueText
            {
                get {
                    return _valueText;
                }
            }

            public string PropertyLabel
            {
                get
                {
                    if (this.PropertySettings != null)
                        return this.PropertySettings.Title;
                    else if (this.Property != null)
                        return this.Property.Name;
                    else
                        return "(Null Property!)";
                }
            }

            public string PropertyDescription
            {
                get
                {
                    if (this.PropertySettings != null)
                        return this.PropertySettings.Description;
                    else if ((this.Property != null) && (this.Property.Settings != null))
                        return this.Property.Settings.Description;
                    else
                        return "";
                }
            }


            #region INotifyPropertyChanged

            public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;


            protected void OnPropertyChanged(string propertyName)
            {
                this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
            }
            protected void OnPropertyChanged(PropertyChangedEventArgs e)
            {
                var handler = this.PropertyChanged;
                if (handler != null)
                    handler(this, e);
            }

            #endregion INotifyPropertyChanged
        }

        
    }   // End PropertySheet



    /// <summary>
    /// ContentPresenter that provides a place-holder for an individual property 
    /// sheet item (value)'s editor control
    /// </summary>
    public sealed class PropertySheetValueEditorPresenter : ContentControl
    {
        #region Field Declarations

        private PropertySheet.Item _propertySheetItem;

        #endregion // Field Declarations


        #region Constructors

        static PropertySheetValueEditorPresenter()
        {
            // Specify CLR type for WPF ControlTemplate
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(PropertySheetValueEditorPresenter),
                new FrameworkPropertyMetadata(typeof(PropertySheetValueEditorPresenter))
            );
        }

        public PropertySheetValueEditorPresenter()
        {
            this.Focusable = true;
        }

        #endregion



        #region Public Properties

        /// <summary>
        /// Binding 
        /// </summary>
        public PropertySheet.Item PropertySheetItem
        {
            get { return _propertySheetItem; }
            set
            {
                if (_propertySheetItem != value)
                {
                    _propertySheetItem = value;
                    BindContent(this.Editor);
                }

            }
        }


        public IPropertyValueEditor Editor
        {
            get { return this.Content as IPropertyValueEditor; }
        }

        #endregion // Public Properties


        #region Public Methods


        public PropertySetResult Commit()
        {
            IPropertyValueEditor editor = this.Editor;
            if ((editor != null) && (editor.DataSource != null))
                return editor.DataSource.Commit();
            else
                return new PropertySetResult(OperationResult.Cancelled, null);
        }

        public OperationResult Revert()
        {
            IPropertyValueEditor editor = this.Editor;
            if ((editor != null) && (editor.DataSource != null))
                return editor.DataSource.Revert();
            else
                return OperationResult.Cancelled;
        }

        public void MoveSelectionUp()
        {
            if ((this.PropertySheetItem == null) || (this.PropertySheetItem.ParentPropertySheet == null))
                return;

            this.PropertySheetItem.ParentPropertySheet.MoveSelectionUp();
        }

        public void MoveSelectionDown()
        {
            if ((this.PropertySheetItem == null) || (this.PropertySheetItem.ParentPropertySheet == null))
                return;

            this.PropertySheetItem.ParentPropertySheet.MoveSelectionDown();
        }



        #endregion // Public Methods



        #region Event Handlers

        protected override void OnGotFocus(RoutedEventArgs e)
        {
            base.OnGotFocus(e);

            if ((Content != null) && (this.Content is UIElement))
                FocusHelper.Focus(this.Content as UIElement);
        }


        private void OnEditorCommitFailed(object sender, CompletedOperationArgs args)
        {
            var editorControl = this.Editor as UIElement;
            if ((editorControl != null) && (Adorners.GetTemplate(editorControl) != null))
            {
                return;                
            }

            if ((args.Messages != null) && (args.Messages.Count > 0))
            {
                foreach (Message msg in args.Messages)
                {
                    // TODO: Need helper class to show messages in MessageBoxes with 
                    //       appropriate icons etc
                    MessageBox.Show(
                        String.Concat(msg.Title, "\n\n", msg.Description),
                        "Whoops!",
                        MessageBoxButton.OK,
                        MessageBoxImage.Exclamation
                    );
                }
            }
            else
            {
                MessageBox.Show("There was an error applying your changes. Please make sure the value you have entered is valid", "Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
            }
        }


        protected override void OnContentChanged(object oldContent, object newContent)
        {
            base.OnContentChanged(oldContent, newContent);

            // If newContent is not IPropertyEditor, null will be passed to BindContent and that 
            // method will abort gracefully
            BindContent(newContent as IPropertyValueEditor);
        }


        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);

            if (e.Handled)
                return;

            switch (e.Key)
            {
                case Key.Enter:
                    e.Handled = true;
                    Commit();
                    MoveSelectionDown();
                    break;

                case Key.Escape:
                    e.Handled = true;
                    Revert();
                    break;
            }

        }

        #endregion // Event Handlers



        #region Private Methods

        protected void BindContent(IPropertyValueEditor content)
        {
            // STEP 1: Check state and abort if there is nothing we can do
                var propertySheetItem = this.PropertySheetItem;
                if (content == null || propertySheetItem == null)
                    return;

            // STEP 2: Initialise values
                var property = propertySheetItem.Property;
                var entities = propertySheetItem.Entities;
                if (content.DataSource == null)
                {
                    content.DataSource = property.System.NewPropertyValueEditorEntityBinding(entities, property);
                }

            // STEP 3: Initialise editor control (content)
                PropertyValueEditorEntityBinding binding = content.DataSource;
                if (binding != null)
                {
                    // Configure PropertyValueEditorBinding
                    //binding.Entities = _propertySheetItem.Entities;
                    binding.UseCommands = _propertySheetItem.UseCommands;

                    //binding.Property = _propertySheetItem.Property;
                    binding.PropertyValuePolicy = _propertySheetItem.PropertyValuePolicy;

                    content.Value = _propertySheetItem.Value;

                    // Attach event listeners
                    binding.CommitFailed += new PVECompletedOperationEventHandler(OnEditorCommitFailed);
                }
        }


        protected void UnbindContent(IPropertyValueEditor content)
        {
            // STEP 1: Check state and abort if there is nothing we can do
            if (content == null)
                return;

            // STEP 2: Clear PropertyValueEditorBinding values and detach 
            //         event listeners
            PropertyValueEditorEntityBinding binding = content.DataSource;
            if (binding != null)
            {
                // Un-configure PropertyValueEditorBinding
                binding.Entities = null;
                binding.Property = null;
                binding.PropertyValuePolicy = null;

                content.Value = null;

                // Detach event listeners
                binding.CommitFailed -= new PVECompletedOperationEventHandler(OnEditorCommitFailed);
            }

        }

        #endregion // Private Methods
    }


    // Code from http://social.msdn.microsoft.com/forums/en-US/wpf/thread/0b7e4575-39d4-4e35-a3c5-bda4458fa11e/
    public static class ListViewHelper
    {
        /// <summary>
        /// Gets the DataTemplate and ContentPresenter associated with a specific GridView cell
        /// </summary>
        /// <param name="listview"></param>
        /// <param name="column"></param>
        /// <param name="row"></param>
        /// <param name="template"></param>
        /// <param name="presenter"></param>
        /// <returns></returns>
        public static bool GetCellTemplateAndPresenter(ListView listview, Int32 column, ListViewItem row, out DataTemplate template, out ContentPresenter presenter)
        {
            // STEP 1: Check Input
            if (listview == null)
                throw new ArgumentNullException("listview");

            if (row == null)
                throw new ArgumentNullException("row");

            GridView gridview = listview.View as GridView;
            if (gridview == null)
                throw new InvalidOperationException("Specified ListView does not use a GridView view");

            if (column >= gridview.Columns.Count || column < 0)
                throw new ArgumentOutOfRangeException("column");

            // STEP 2: Initialise results
            presenter = null;
            template = null;

            // STEP 3: Get Cell Content Presenter
            GridViewRowPresenter rowPresenter = GetFrameworkElementByName<GridViewRowPresenter>(row);
            if (rowPresenter != null)
                presenter = VisualTreeHelper.GetChild(rowPresenter, column) as ContentPresenter;

            // STEP 4: Get Data Template
            if (gridview.Columns[column].CellTemplateSelector != null)
            {
                // We are using a CellTemplateSelector. Assuming we have a valid ContentPresenter 
                // reference, we can call the templateselector to find out which template it would 
                // have handed back. There doesn't seem to be any way to get the "active" data 
                // template from the listview itself
                if (presenter != null)
                {
                    // Get data template returned by cell template selector
                    DataTemplateSelector selector = gridview.Columns[column].CellTemplateSelector;
                    template = selector.SelectTemplate(listview.ItemContainerGenerator.ItemFromContainer(row), presenter);
                }
            }

            if (template == null)
            {
                // Either we are not using a Cell Template Selector, or we failed to get a data 
                // template from the selector. Try getting the CellTemplate instead.
                template = gridview.Columns[column].CellTemplate;
            }

            // RETURN: TRUE if we were able to get a reference to *both* the Cell's Template 
            //         and Content Presenter
            return ((presenter != null) && (template != null));
        }


        public static FrameworkElement GetElementFromCellTemplate(DataTemplate cellTemplate, ContentPresenter cellPresenter, string elementName)
        {
            if (cellTemplate == null)
                throw new ArgumentException("cellTemplate");

            if (cellPresenter == null)
                throw new ArgumentException("cellPresenter");

            return cellTemplate.FindName(elementName, cellPresenter) as FrameworkElement;
        }


        public static FrameworkElement GetElementFromCellTemplate(ListView listview, Int32 column, ListViewItem row, String elementName)
        {
            DataTemplate dataTemplate;
            ContentPresenter templatedParent;

            if (GetCellTemplateAndPresenter(listview, column, row, out dataTemplate, out templatedParent))
            {
                return dataTemplate.FindName(elementName, templatedParent) as FrameworkElement;
            }
            else
            {
                return null;
            }
        }


        public static FrameworkElement GetElementFromCellTemplate(ListView listView, Int32 column, Int32 row, String elementName)
        {
            if (row >= listView.Items.Count || row < 0)
            {
                throw new ArgumentOutOfRangeException("row");
            }
            ListViewItem listItem = listView.ItemContainerGenerator.ContainerFromItem(listView.Items[row]) as ListViewItem;

            return GetElementFromCellTemplate(listView, column, listItem, elementName);
        }

        private static T GetFrameworkElementByName<T>(FrameworkElement referenceElement) where T : FrameworkElement
        {
            FrameworkElement child = null;
            for (Int32 i = 0; i < VisualTreeHelper.GetChildrenCount(referenceElement); i++)
            {
                child = VisualTreeHelper.GetChild(referenceElement, i) as FrameworkElement;
                
                // DEBUG CODE: Display information about every child encountered
                //Debug.WriteLine(child);

                if (child != null && child.GetType() == typeof(T))
                {
                    break;
                }

                if (child != null)
                {
                    child = GetFrameworkElementByName<T>(child);
                    if (child != null && child.GetType() == typeof(T))
                    {
                        break;
                    }
                }
            }
            return child as T;
        }
    }


    public abstract class PropertySheetEditorControlSelector : DependencyObject
    {
        protected PropertySheetEditorControlSelector()
        {
        }

        public Control SelectEditorControl(PropertySheet.Item item, PropertySheetItemMode mode)
        {
            if (item.Property == null)
                return null;

            return GetEditorControl(item, mode);
        }

        /// <summary>
        /// Returns a new editor control for the specified property sheet item
        /// </summary>
        /// <param name="item"></param>
        /// <param name="mode"></param>
        /// <returns></returns>
        protected virtual Control GetEditorControl(PropertySheet.Item item, PropertySheetItemMode mode)
        {
            PropertyType type = item.Property.Type;
            ValueType valueType = item.Property.ValueType;

            if (type == SimplePropertyType.Instance)
            {
                return new SimplePropertyValueEditor();
            }
            
            if
            (
                (type == OrderedChildEntityPropertyType.Instance) ||
                (type == OrderedCollectionPropertyType.Instance) ||
                (type == AssociativeCollectionPropertyType.Instance) ||
                (type == AssociativeChildEntityPropertyType.Instance)
            )
            {
                return new CollectionPropertyValueEditor();
            }

            // RETURN: Default (null)
            return null;

        }


        protected bool IsPropertyValueFromFixedList(PropertySheet.Item item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            if ((item.PropertyValuePolicy != null) && (item.PropertyValuePolicy is IValueOptionsList))
            {
                return ((IValueOptionsList)item.PropertyValuePolicy).IsLimitedToList;
            }
            return false;
        }

    }

    public sealed class DefaultPropertySheetEditorControlSelector : PropertySheetEditorControlSelector
    {
        public DefaultPropertySheetEditorControlSelector()
        {
        }
    }




    // TODO: Implement controller for "proportional" columns that can be resized by the user
    /*
    public class GridViewVariableWidthColumnController
    {


        public GridViewVariableWidthColumnController(ListView listView)
        {
            if (!(listView.View is GridView))
                throw new InvalidOperationException("Bound ListView must use a GridView view");


        }
    }
     */
}



/*

    /// <summary>
    /// Data template selector for the property value column
    /// </summary>
    public class PropertySheetValueDataTemplateSelector : DataTemplateSelector
    {
        private Dictionary<string, DataTemplate> _templates;

        public PropertySheetValueDataTemplateSelector()
        {
            _templates = new Dictionary<string, DataTemplate>();
        }



        public Dictionary<string, DataTemplate> Templates
        {
            get { return _templates; }
        }

        public override DataTemplate SelectTemplate(object item, DependencyObject container)
        {
            PropertySheet.Item psItem = item as PropertySheet.Item;

            DataTemplate result = null;

            // TEST CODE: Just return first item in dictionary
            foreach (DataTemplate template in _templates.Values) 
            {
                result = template;
                break;
            }

            // RETURN: Data Template to suit specific property type
            return result;
        }
    }

*/