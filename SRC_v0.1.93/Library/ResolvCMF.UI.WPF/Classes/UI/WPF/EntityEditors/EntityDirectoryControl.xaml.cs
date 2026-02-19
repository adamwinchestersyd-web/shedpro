using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using Resolv.Extensions.System;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.UI.WPF;
using Resolv.CMF.UI.WPF.Diagnostic;

namespace Resolv.CMF.UI.WPF.EntityEditors
{
    /// <summary>
    /// Interaction logic for EntityDirectoryControl.xaml
    /// </summary>
    public partial class EntityDirectoryControl : UserControl, ICMFViewer, INotifyPropertyChanged
    {
        #region Field Declarations
        #endregion // Field Declarations


        #region Constructors

        public EntityDirectoryControl()
        {
            this.EntityEditorControlType = typeof(EntityEditorControl);

            InitializeComponent();
        }

        #endregion // Constructors


        #region Public Properties

        /// <summary>
        /// Returns the system used with an environment. Note: A property 
        /// named "System" cannot be defined on a UserControl as it 
        /// interferes with code generation - hence this method name.
        /// </summary>
        /// <returns></returns>
        public CMFSystem GetSystem()
        {
            var env = this.Environment;
            return (env != null) ? env.System : null;
        }

        public CMFEnvironment Environment
        {
            get 
            {
                return (this.ctlEntitySelector != null)
                    ? this.ctlEntitySelector.Environment
                    : null;
            }
            set
            {
                if (this.Environment == value)
                    return;

                this.ctlEntitySelector.Environment = value;
            }
        }


        public int FilterIncludeSubClassLevels
        {
            get
            {
                return (this.ctlEntitySelector != null)
                    ? this.ctlEntitySelector.FilterIncludeSubClassLevels
                    : -1;
            }
            set { this.ctlEntitySelector.FilterIncludeSubClassLevels = value; }
        }

        public string FilterClassName
        {
            get
            {
                return (this.ctlEntitySelector != null)
                    ? this.ctlEntitySelector.FilterClassName
                    : null;
            }
            set { this.ctlEntitySelector.FilterClassName = value; }
        }

        public Class FilterClass
        {
            get
            {
                return (this.ctlEntitySelector != null)
                    ? this.ctlEntitySelector.FilterClass
                    : null;
            }
            set { this.ctlEntitySelector.FilterClass = value; }
        }

        public Domain FilterDomain
        {
            get
            {
                return (this.ctlEntitySelector != null)
                    ? this.ctlEntitySelector.FilterDomain
                    : null;
            }
        }

        public Guid FilterDomainId
        {
            get
            {
                return (this.ctlEntitySelector != null)
                    ? this.ctlEntitySelector.FilterDomainId
                    : Guid.Empty;
            }
            set { this.ctlEntitySelector.FilterDomainId = value; }
        }



        public Type EntityEditorControlType { get; set; }

        public string EntityEditorControlTypeName
        {
            get { return this.EntityEditorControlType.FullName; }
            set { this.EntityEditorControlType = Type.GetType(value); }
        }



        /// <summary>
        /// Returns a list of the entities currently listed in the selector
        /// </summary>
        public ReadOnlyCollection<Entity> Items
        {
            get
            {
                return this.ctlEntitySelector.Entities;
            }
        }


        public Entity ItemSelected
        {
            get
            {
                return (this.ctlEntitySelector) != null
                    ? this.ctlEntitySelector.SelectedEntity
                    : null;
            }
        }

        public bool ItemSelectedIsValid
        {
            get { return this.ItemSelected != null; }
        }


        public IList<Class> FilterClasses
        {
            get 
            {
                return (this.ctlEntitySelector == null) 
                    ? new Class[0] 
                    : this.ctlEntitySelector.FilterClasses;
            }
        }


        public IList<Class> FilterClassesCreatable
        {
            get
            {
                var filterClasses = this.ctlEntitySelector.FilterClasses;
                var result = new List<Class>(filterClasses.Count);

                foreach (var entityClass in filterClasses)
                {
                    if (!entityClass.IsAbstract)
                        result.Add(entityClass);
                }

                return result;
            }
        }


        #endregion



        private bool TryGetItemSelected(out Entity result, string buttonCaption = "Edit")
        {
            result = this.ItemSelected;

            if (result == null)
            {
                MessageBox.Show(String.Format("You must select an item before clicking \"{0}\"", buttonCaption), "Oops!",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }


        public bool OpenItemSelected()
        {
            // STEP 1: Ensure we have a valid system reference
                var system = this.GetSystem();
                if (system == null)
                {
                    MessageBox.Show("This Entity Directory control is not configured with an environment / system reference. Items cannot be edited", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Stop);
                    return false;
                }

            // STEP 2: Attempt to get a selected item
                Entity entity;
                if (!TryGetItemSelected(out entity, "Edit"))
                {
                    // TryGetItemSelected will display an error message to the user if it fails
                    return false;
                }

            // STEP 3: Open item in a new environment (if an editor window is not already open)
                EntityEditorWindow.Show(new CMFUserSession(system, this.Environment.CurrentUserId), entity.Id, this.EntityEditorControlType, singleInstanceOnly: true);

            // RETURN: Success
            return true;
        }

        private void btItemCreate_Click(object sender, RoutedEventArgs e)
        {
            // STEP 1: Ensure we have a valid system reference
                var system = this.GetSystem();
                if (system == null)
                {
                    MessageBox.Show("This Entity Directory control is not configured with an environment / system reference. New items cannot be created", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

            // STEP 2: Ensure we have a valid class reference for creating new items
                var classFilter = this.FilterClass;
                if (classFilter == null)
                {
                    MessageBox.Show("This Entity Directory control is not configured with a filter class. New items cannot be created", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

            // STEP 3: Show context menu if multiple classes are creatable
                // 3a) If context menu is already initialised, then display it
                if (btItemCreate.ContextMenu != null)
                {
                    btItemCreate.ContextMenu.IsOpen = true;
                    return;
                }

                // 3b) Determine whether to show context menu, or directly create entity
                var classesCreatable = this.FilterClassesCreatable;
                if (classesCreatable.Count > 1)
                {
                    // Populate menu
                    btItemCreate.ContextMenu = new ContextMenu();
                    

                    foreach (var entityClass in classesCreatable)
                    {
                        var menuItem = new MenuItem();
                        menuItem.Click += new RoutedEventHandler(btItemCreate_ContextMenuClick);

                        menuItem.Header = entityClass.Title;
                        menuItem.Tag = entityClass;

                        btItemCreate.ContextMenu.Items.Add(menuItem);
                    }

                    btItemCreate.ContextMenu.IsOpen = true;
                    return;
                }

            // STEP 4: Create and open new item for editing if only one class is creatable
                if (classesCreatable.Count > 0)
                {
                    CreateAndEditItem(classesCreatable[0]);
                    return;
                }

            // STEP 5: Show warning
                MessageBox.Show(
                    "There are no user-creatable entity types in this view. Either the entities in this view are creatable only by the system, or you do not have permission to create entities of this type.",
                    "You cannot create new entities", 
                    MessageBoxButton.OK, 
                    MessageBoxImage.Exclamation
                );

        }

        void btItemCreate_ContextMenuClick(object sender, RoutedEventArgs e)
        {
            // STEP 1: Get a reference to the selected entity Class
                var menuItem = e.OriginalSource as MenuItem;
                if (menuItem == null)
                {
                    MessageBox.Show("Could not get a reference to the menu item clicked. New items of the selected type cannot be created", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

                var entityClass = menuItem.Tag as Class;
                if (entityClass == null)
                {
                    MessageBox.Show("Could not get a reference to the entity class associated with the menu item clicked. New items of the selected type cannot be created", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

            // STEP 2: Create a new entity and open it for editing
                CreateAndEditItem(entityClass);
        }


        private void CreateAndEditItem(Class entityClass)
        {
            // STEP 1: Get working references / Validate state
                var system = this.GetSystem();
                if (system == null)
                {
                    MessageBox.Show("This Entity Directory control is not configured with an environment / system reference. New items cannot be created", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

                var environment = this.Environment.CurrentUserSession.NewEnvironment();
                var classLocal = environment.GetLocalObjectInstance(entityClass);

            // STEP 2: Instantiate / Initialise new entity
                var item = classLocal.NewEntity();
                item.Initialize(new EntityInitArgs(ObjectInitState.New));

            // STEP 3: Show the new entity in an editor window, and dispose of the 
            //         environment when the user closes the window
                EntityEditorWindow.Show(item, this.EntityEditorControlType, singleInstanceOnly: true, environmentDisposeOnClose: true);
        }


        private void btItemDiagnostic_Click(object sender, RoutedEventArgs e)
        {
            Entity result;
            if (!TryGetItemSelected(out result, "Inspect"))
                return;

            EntityDiagnosticWindow.Show(result);
        }

        private void btItemDelete_Click(object sender, RoutedEventArgs e)
        {
            Entity entity;
            if (!TryGetItemSelected(out entity, "Delete"))
                return;

            string entityTitle = entity.GetTitleOrName();

            var userChoice =
                MessageBox.Show(
                    String.Format(
                        "Are you sure you wish to delete the item \"{0}\". This action cannot be undone.",
                        entityTitle
                    ), 
                    "Confirm Delete", 
                    MessageBoxButton.YesNo, 
                    MessageBoxImage.Question,
                    MessageBoxResult.Yes
                );

            if (userChoice != MessageBoxResult.Yes)
                return;

            // TODO: Ensure that the delete operation is recursive
            entity.Delete(true);
        }

        private void btItemEdit_Click(object sender, RoutedEventArgs e)
        {
            OpenItemSelected();
        }

        private void ctlEntitySelector_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OpenItemSelected();
        }

        private void ctlEntitySelector_SelectedEntityChanged(object sender, EventArgs e)
        {
            // Do nothing
            OnPropertyChanged("ItemSelectedIsValid");
            OnPropertyChanged("ItemSelected");
        }



        #region INotifyPropertyChanged Implementation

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

        #endregion // INotifyPropertyChanged Implementation


        public bool EnvironmentDisposeOnClose
        {
            get { return this.ctlEntitySelector.EnvironmentDisposeOnClose; }
            set { this.ctlEntitySelector.EnvironmentDisposeOnClose = value; }
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return this.ctlEntitySelector.EnvironmentDisposeOnCloseIsSupported; }
        }

        public bool CMFViewerClose(bool forceClose)
        {
            this.ctlEntitySelector.CMFViewerClose(forceClose);
            return true;
        }

        private void btItemDuplicate_Click(object sender, RoutedEventArgs e)
        {
            // STEP 1: Ensure we have a valid system reference
                var system = this.GetSystem();
                if (system == null)
                {
                    MessageBox.Show("This Entity Directory control is not configured with an environment / system reference. New items cannot be created", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

            // STEP 2: Get reference to selected item
                Entity item;
                if (!this.TryGetItemSelected(out item, "Duplicate"))
                    return;

            // STEP 3: Abort if item is not an existing item (TEMP CODE - not an issue once full cloning support is implemented)
                if (!item.IsExisting)
                {
                    MessageBox.Show("The item cannot be duplicated as it is not saved yet. Please save the item and try again.", "Cannot duplicate unsaved item", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

            // STEP 4: Initialise new environment for editing
                var environment = this.Environment.CurrentUserSession.NewEnvironment();

            // STEP 5: Load source entity in new environment
                Entity itemSource;
                if (!environment.TryGetLocalObjectInstance(item, out itemSource, loadObjectsInAuthorativeLibraries:true, loadAllObjects:true))
                {
                    MessageBox.Show("Could not open existing item in new editing environment.", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

            Entity itemDuplicate = itemSource.Duplicate();
            var titledDuplicate = itemDuplicate as ITitledObject;
            if (titledDuplicate != null && titledDuplicate.TitleIsEditable)
            {
                titledDuplicate.Title += " (Copy)";
            }

            // STEP 4: Show the new entity in an editor window, and dispose of the 
            //         environment when the user closes the window
            EntityEditorWindow.Show(itemDuplicate, this.EntityEditorControlType, singleInstanceOnly: true, environmentDisposeOnClose: true);
        }

        private void btItemPermissions_Click(object sender, RoutedEventArgs e)
        {
            // STEP 1: Ensure we have a valid system reference
                var system = this.GetSystem();
                if (system == null)
                {
                    MessageBox.Show("This Entity Directory control is not configured with an environment / system reference. Items cannot be edited", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

            // STEP 2: Attempt to get a selected item
                Entity entity;
                if (!TryGetItemSelected(out entity, "Item Permissions"))
                {
                    // TryGetItemSelected will display an error message to the user if it fails
                    return;
                }

            // STEP 3: Open item in a new environment (if an editor window is not already open)
                CMFEnvironment environment = this.Environment.CurrentUserSession.NewEnvironment();
                entity = environment.GetLocalObjectInstance(entity);

                Resolv.CMF.UI.WPF.AccessControl.AclEditorWindow.Show(entity, singleInstanceOnly:true, environmentDisposeOnClose:true);

        }
    }
}
