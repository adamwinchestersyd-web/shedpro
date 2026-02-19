using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.UI.WPF.Diagnostic;
using Resolv.CMF.UI.WPF.EntityEditors;

namespace Resolv.CMF.UI.WPF.ValueEditors
{
    public sealed class EntityChildValueEditor : Button, IValueEditor
    {
        private ValueEditorAdapter _adapter;
        private Entity _valueDisplay;

        #region Implementation of IValueEditor

        public ValueEditorAdapter Adapter
        {
            get { return _adapter; }
            set
            {
                // STEP 1: ABORT if no change
                if (value == _adapter)
                    return;

                // STEP 2: UNSUBSCRIBE from events from previous adapter
                if (_adapter != null)
                {
                    _adapter.ValueDisplayChanged -= new EventHandler(OnValueDisplayChanged);
                    _adapter.Committed -= new EventHandler(OnValueCommitted);
                }

                // STEP 3: Store reference
                _adapter = value;

                // STEP 4: Subscribe to events from new adapter
                if (_adapter != null)
                {
                    _adapter.ValueDisplayChanged += new EventHandler(OnValueDisplayChanged);
                    _adapter.Committed += new EventHandler(OnValueCommitted);
                }

                this.Refresh();
            }
        }

        #endregion


        private void OnValueCommitted(object sender, EventArgs e)
        {
            // DEBUG CODE:
            Debug.Print("EntityChildValueEditor._adapter_Committed()");

            // Refresh the display (will need to remove modified indicator)
            this.Refresh();
        }

        private void OnValueDisplayChanged(object sender, EventArgs e)
        {
            // STEP 1: Get current display value
                var entity = _adapter.ValueDisplay as Entity;

            // STEP 2: ABORT if nothing to do
                if (entity == _valueDisplay)
                    return;

            // STEP 3: Unsubscribe from previous entity events
                ITitledObject displayObject = _valueDisplay as ITitledObject;
                if (displayObject != null)
                {
                    displayObject.PropertyChanged -= _valueDisplay_PropertyChanged;
                }

            // STEP 4: Store current display value (for comparison next time)
                _valueDisplay = entity;

            // STEP 5: Subscribe to new entity events
                displayObject = _valueDisplay as ITitledObject;
                if (displayObject != null)
                {
                    displayObject.PropertyChanged += new PropertyChangedEventHandler(_valueDisplay_PropertyChanged);
                }
            
            // STEP 6: REFRESH display
                this.Refresh();
        }


        public void Refresh()
        {
            // DEBUG CODE:
            Debug.Print("EntityChildValueEditor.Refresh(): Reverting for EntityChildValueEditor {0}. Current Content value: \"{1}\"", new object[] { this.Name, this.Content });

            // STEP 1: ABORT if we cannot continue
                if (_adapter == null)
                {
                    this.Content = "";
                    return;                
                }

            // STEP 2: Get appropriate label
                var entity = _adapter.ValueDisplay as Entity;
                string label;
                if (entity == null)
                {
                    label = "Add New Value ...";
                }
                else if (_adapter.ValuePolicy != null && _adapter.PropertyValue != null && _adapter.PropertyValue.Property != null)
                {
                    label = _adapter.PropertyValue.Property.ValueType.ValueToString(entity, _adapter.ValuePolicy);
                }
                else
                {
                    label = entity.GetTitleOrName();
                }

            // STEP 3: Add a "modified" indicator to show working (un-committed) value
                if (entity != null && this.Adapter.ValueIsChanged)
                    label += " *";

            // STEP 4: Display appropriate text
            this.Content = label;
        }

        void _valueDisplay_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName.ToLower() == "title")
            {
                // Refresh the display
                this.Refresh();                
            }
        }


        //public Entity ValueCommitted
        //{
        //    get { return _adapter != null ? _adapter.ValueCommitted as Entity : null; }
        //    set
        //    {
        //        if (_adapter == null)
        //            throw new InvalidOperationException();

        //        _adapter.ValueCommitted = value;
        //    }
        //}

        //public Entity ValueWorking
        //{
        //    get { return _adapter != null ? _adapter.ValueWorking as Entity : null; }
        //    set
        //    {
        //        if (_adapter == null)
        //            throw new InvalidOperationException();

        //        _adapter.ValueWorking = value;
        //    }
        //}


        protected override void OnClick()
        {
            base.OnClick();

            if (_adapter == null)
                return;

            // STEP 1: Get current value (either "working" value, or committed value)
                Entity value = _adapter.ValueDisplay as Entity;

            // STEP 2: Create a child entity if one is not already created
                if (value == null)
                {
                    // Create a new value
                    var policy = _adapter.ValuePolicy as EntityValuePolicy;
                    if (policy == null)
                    {
                        MessageBox.Show("Internal Error: Cannot add a new value for this property. There is no Value Policy to define which type of value should be added.", "Cannot Add new Value", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    if (policy.AllowedEntities.Count > 0)
                    {
                        MessageBox.Show("Internal Error: Cannot add a new value for this property. This property is limited to a range of existing items only", "Cannot Add new Value", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;                        
                    }

                    var allowedClasses = policy.AllowedClasses;
                    if (allowedClasses.Count == 0)
                    {
                        MessageBox.Show("Internal Error: Cannot add a new value for this property. The value policy does not specify which types of value are allowable.", "Cannot Add new Value", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }
                    else if (allowedClasses.Count == 1)
                    {
                        // TEMP CODE: Create an entity using the first allowable class
                        value = allowedClasses[0].NewEntity();
                        value.Initialize(new EntityInitArgs(ObjectInitState.New));

                        _adapter.ValueWorking = value;                        
                    }
                    else
                    {
                        // There are multiple classes that can be created
                        this.ContextMenu = new ContextMenu();
                        this.ContextMenu.AddHandler(MenuItem.ClickEvent, new RoutedEventHandler(OnCreateItemMenuClick));

                        this.ContextMenu.Items.Clear();
                        foreach (Class cmfClass in allowedClasses)
                        {
                            var menuItem = new MenuItem {Header = cmfClass.Title, Tag = cmfClass};
                            this.ContextMenu.Items.Add(menuItem);
                        }
                        this.ContextMenu.IsOpen = true;
                        return;
                    }


                }

            // STEP 3: Open the entity for editing
                OpenWorkingValueInEditor(showErrorMessages: true);
        }

        void OnCreateItemMenuClick(object sender, RoutedEventArgs e)
        {
            // STEP 1: Get reference to CMF class to create
                var menuItem = e.OriginalSource as MenuItem;
                if (menuItem == null)
                {
                    MessageBox.Show("Internal Error: Cannot add a new value for this property. Could not get a reference to the clicked context menu item", "Cannot Add new Value", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;             
                }

                var cmfClass = menuItem.Tag as Class;
                if (cmfClass == null)
                {
                    MessageBox.Show("Internal Error: Cannot add a new value for this property. Could not get a reference to the selected CMF class from the context menu click", "Cannot Add new Value", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;                             
                }

            // STEP 2: Create new entity
                Entity value = cmfClass.NewEntity();
                value.Initialize(new EntityInitArgs(ObjectInitState.New));

            // STEP 3: Apply new entity to property value
                _adapter.ValueWorking = value;

            // STEP 4: Open new entity in editor
                OpenWorkingValueInEditor(showErrorMessages: true);
        }


        public void OpenWorkingValueInEditor(bool showErrorMessages = true)
        {
            Entity value = _adapter.ValueDisplay as Entity;
            if (value == null)
            {
                if (showErrorMessages)
                {
                    MessageBox.Show("Internal Error: Cannot open selected Entity in editor. Current working Entity value is NULL", "Cannot Open Selected Entity", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                return;
            }

            var childWindow = EntityEditorWindow.Show(value, typeof(EntityEditorControl), singleInstanceOnly: true);
            childWindow.EntityEditMode = EntityEditMode.ChildEntity;                    
        }
    }
}
