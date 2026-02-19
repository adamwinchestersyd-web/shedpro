using System;
using System.Collections.Generic;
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
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.MVVM.ViewModels.AccessControl;
using Resolv.WPF;

namespace Resolv.CMF.UI.WPF.AccessControl
{
    /// <summary>
    /// Interaction logic for AclEditor.xaml
    /// </summary>
    public partial class AclEditor : UserControl
    {
        //private Acl _acl;
        private AclViewModel _aclViewModel;
        private bool _btParentContextMenuIsValid;


        public AclEditor()
        {
            InitializeComponent();
        }

        
        public CMFEnvironment Environment { get; set; }


        private ISecurableObject _target;
        public ISecurableObject Target
        {
            get { return _target; }
            set
            {
                if (_target == value)
                    return;

                _target = value;

                this.Acl = (_target != null) ? _target.Acl : null;
                this.Environment = (_target != null) ? _target.Environment : null;

                //var targetObject = _target as CMFObject;
            }
        }


        
        public Acl Acl
        {
            get { return _aclViewModel != null ? _aclViewModel.ModelNative : null; }
            set
            {
                if (this.Acl == value)
                    return;

                this.ViewModel = new AclViewModel(value);
            }
        }

        public AclViewModel ViewModel
        {
            get { return this._aclViewModel; }
            set
            {
                if (this._aclViewModel == value)
                    return;

                if (this._aclViewModel != null)
                {
                    _aclViewModel.ModelPropertyChanged -= _aclViewModel_ModelPropertyChanged;
                }

                this._aclViewModel = value;
                this.DataContext = value;

                if (this._aclViewModel != null)
                {
                    _aclViewModel.ModelPropertyChanged += _aclViewModel_ModelPropertyChanged;
                }

                //lvwGrants.ItemsSource = (_aclViewModel != null) ? _aclViewModel.Entries : null;
            }
        }

        void _aclViewModel_ModelPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            // Perform actions on change of interesting properties
            switch (e.PropertyName)
            {
                case "InheritedPaths":
                    this._btParentContextMenuIsValid = false;
                    break;
            }
        }


        private void AddEntryButton_Click(object sender, RoutedEventArgs e)
        {
            var win = new EntitySelectorWindow(this.Environment)
                          {
                              FilterClassName = Subject.EntityType.CMF_ClassName,
                              FilterDomainEID = this.Environment.Root.Id,
                          };

            win.ShowDialog();

            Subject selectedSubject = (win.SelectedEntity != null)
                ? win.SelectedEntity as Subject 
                : null;

            if (selectedSubject == null)
                return;

            var acl = GetOrCreateAcl();
            if (acl != null)
            {
                var aclEntry = new AclEntry(this.Environment)
                                   {
                                       AclId = acl.Id,
                                       SubjectEid = selectedSubject.Id,
                                       PathIds = AclPath.GetAssignablePathIds(this.Target),
                                       InitialState = ObjectInitState.New
                                   };

                // Check whether item already exists. if so, highlight the existing item
                AclEntry aclEntryExisting;
                if (acl.Entries.TryGetItem((AclEntryId)aclEntry.Identifier, out aclEntryExisting))
                {
                    // Highlight existing Acl entry
                    lvwGrants.SelectedValue = aclEntryExisting;
                    lvwGrants.Focus();
                    return;
                }

                // Add new Acl Entry
                acl.Entries.Add(aclEntry);    
            }
            


            //MessageBox.Show(win.SelectedEntity != null ? ((User) win.SelectedEntity).Title : "Nothing Selected");
        }


        private Acl GetOrCreateAcl()
        {
            // STEP 1: Validate state
            if (this._target == null)
            {
                MessageBox.Show(
                    "Cannot create Access Control List  without target object. AclEditor not correctly initialised", 
                    "Internal Error", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Error
                );
                return null;
            }

            // STEP 2: Call on core functionality to get or create ACL
                Acl acl;
                var result = Acl.TryGetOrCreateAcl(this._target, out acl);

            // STEP 3: If successful, update Acl property. If not successful 
            //         then display error(s)
                if (result.IsSuccess())
                {
                    this.Acl = acl;
                } 
                else if (result.MessageCount > 0)
                {
                    var message = result.Messages[0];
                    MessageBox.Show(
                        message.Description,
                        message.Title,
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                } 
                else
                {
                    MessageBox.Show(
                        "An unknown error has prevented access to the target's Access Control List. Cannot read or set permissions.", 
                        "Cannot access ACL", 
                        MessageBoxButton.OK, 
                        MessageBoxImage.Error
                    );
                    return null;
                }

            // RETURN: Reference to ACL
            return this.Acl;
        }




        private void DeleteEntryButton_Click(object sender, RoutedEventArgs e)
        {
            if (lvwGrants.SelectedValue == null)
                return;

            var aclEntry = lvwGrants.SelectedValue as AclEntry;
            if (aclEntry == null)
            {
                MessageBox.Show("Internal Error: Cannot remove entry from ACL. Cannot get reference to Acl Entry to be removed", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;                
            }

            this.Acl.Entries.Remove(aclEntry);
        }

        private void DeletePermissionButton_Click(object sender, RoutedEventArgs e)
        {
            Button deleteButton = e.OriginalSource as Button;
            if (deleteButton == null)
            {
                MessageBox.Show("Internal Error: Cannot remove permission. Cannot get reference to \"Remove Permission\" button", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Permission permission = deleteButton.DataContext as Permission;
            if (permission == null)
            {
                MessageBox.Show("Internal Error: Cannot remove permission. Cannot get reference to permission", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }


            ItemsControl deleteButtonContainer = deleteButton.TryFindVisualParent<ItemsControl>();
            if (deleteButtonContainer == null)
            {
                MessageBox.Show("Internal Error: Cannot remove permission. Cannot get reference to parent Permissions List ItemsControl", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var aclEntryViewModel = deleteButtonContainer.DataContext as AclEntryViewModel;
            if (aclEntryViewModel == null)
            {
                MessageBox.Show("Internal Error: Cannot remove permission. Cannot get reference to underlying ACL Entry", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            aclEntryViewModel.ModelNative.UnGrantPermissions(new Permission[] { permission });

        }

        private void AddPermissionButton_Click(object sender, RoutedEventArgs e)
        {
            var addButton = e.OriginalSource as Button;
            if (addButton == null)
            {
                MessageBox.Show("Internal Error: Cannot show available permissions. Cannot get reference to \"Add Permissions\" button", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var aclEntryViewModel = addButton.DataContext as AclEntryViewModel;
            var aclEntry = aclEntryViewModel != null ? aclEntryViewModel.ModelNative : null;
            
            var contextMenu = addButton.ContextMenu;
            if (contextMenu == null)
            {
                MessageBox.Show("Internal Error: Cannot show available permissions. Cannot get reference to \"Add Permissions\" button's Context Menu", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }




            if (aclEntry != null)
            {
                bool generateMenuItems = true;
                int paths;
                if (Resolv.Extensions.System.Converters.TryToInt32(addButton.Tag, out paths) && aclEntry.PathIds == paths)
                    generateMenuItems = false;

                if (generateMenuItems)
                {
                    contextMenu.Items.Clear();

                    var permissions = Acl.GetPermissionsAvailable(this.Target, aclEntry.PathIds);
                    foreach (var permission in permissions)
                    {
                        MenuItem item = new MenuItem()
                        {
                            Header = permission.Title,
                            Tag = permission.Identifier,
                            DataContext = aclEntryViewModel
                        };
                        contextMenu.Items.Add(item);
                    }

                    addButton.Tag = aclEntry.PathIds;
                }
            }
            contextMenu.IsOpen = true;
            //contextMenu.AddHandler(MenuItem.ClickEvent, new RoutedEventHandler(AddButtonMenu_Click));

        }

        private void AddButtonMenu_Click(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            var menuItem = e.OriginalSource as MenuItem;
            if (menuItem == null)
            {
                MessageBox.Show("Internal Error: Cannot add permission. Cannot get reference to menu item", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var aclEntryViewModel = menuItem.DataContext as AclEntryViewModel;
            //var aclEntry = menuItem.DataContext as AclEntry;
            if (aclEntryViewModel == null)
            {
                MessageBox.Show("Internal Error: Cannot add permission. Cannot get reference to Acl Entry", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
                
            aclEntryViewModel.ModelNative.GrantPermissions(new PermissionId[] { menuItem.Tag as PermissionId });

        }



        private void btParents_Click(object sender, RoutedEventArgs e)
        {
            var button = e.OriginalSource as Button;
            if (button == null)
            {
                MessageBox.Show("Internal Error: Cannot show available parents. Cannot get reference to \"Parent Permissions\" button", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (this.Target == null)
            {
                MessageBox.Show("Internal Error: Cannot show available permissions. Cannot get reference to ACL being edited", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            //contextMenu.Items.Clear();
            var contextMenu = button.ContextMenu;
            if (contextMenu == null)
            {
                contextMenu = button.ContextMenu = new ContextMenu();
                contextMenu.AddHandler(MenuItem.ClickEvent, new RoutedEventHandler(btParents_ContextMenuClick));
                contextMenu.PlacementTarget = button;
                contextMenu.Placement = PlacementMode.Bottom;
            }
            else if (!_btParentContextMenuIsValid)
            {
                contextMenu.Items.Clear();
            }


            if ((this.Target != null) && (contextMenu.Items.Count == 0))
            {
                var parents = Acl.GetParents(this.Target, true);
                foreach (var parent in parents)
                {
                    //var parentTitledObject = parent as ITitledObject;
                    //string parentTitle = (parentTitledObject != null)
                    //                         ? parentTitledObject.Title
                    //                         : parent.Identifier.ToString();

                    //string parentObjectTypeLabel;
                    //var parentEntity = parent as Entity;
                    //if (parentEntity != null && parentEntity.Class != null)
                    //{
                    //    parentObjectTypeLabel = parentEntity.Class.Title;
                    //} else
                    //{
                    //    var parentObjectType = parent.GetCMFType<CMFType>() as ITitledObject;
                    //    parentObjectTypeLabel = (parentObjectType != null) ? parentObjectType.Title : "(Unknown)";
                    //}

                    //parentTitle = String.Concat(parentObjectTypeLabel, ": ", parentTitle);


                    MenuItem item = new MenuItem()
                    {
                        Header = parent.AclTargetTitle,
                        Tag = parent,
                        //DataContext = aclViewModel
                    };
                    contextMenu.Items.Add(item);
                }

                this._btParentContextMenuIsValid = true;
            }
            contextMenu.IsOpen = true;

        }

        private void btParents_ContextMenuClick(object sender, RoutedEventArgs e)
        {
            e.Handled = true;

            var menuItem = e.OriginalSource as MenuItem;
            if (menuItem == null)
            {
                MessageBox.Show("Internal Error: Cannot open parent Acl for editing. Cannot get reference to menu item", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var parent = menuItem.Tag as ISecurableObject;
            if (parent == null)
            {
                MessageBox.Show("Internal Error: Cannot open parent Acl for editing. Cannot get reference parent object from menu item", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Open the parent for Acl Editing in a new window
            AclEditorWindow.Show(parent, singleInstanceOnly: true, environmentDisposeOnClose: false);
        }

    }
}
