using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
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
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.UI;
using Resolv.CMF.UI.WPF;
using Resolv.CMF.UI.WPF.AccessControl;
using Resolv.CMF.UI.WPF.Diagnostic;
using Resolv.CMF.UI.WPF.EntityEditors;

namespace ForeSite.UI.UserUI
{
    /// <summary>
    /// Interaction logic for UserManagerViewer.xaml
    /// </summary>
    public partial class UserManagerViewer : UserControl, ICMFViewer
    {
        public UserManagerViewer()
        {
            InitializeComponent();
        }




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


        public NamedCMFObject SelectedObject
        {
            get
            {
                return GetSelectedObjectFor(this.tvwSystem.SelectedItem, 0, 0); // Do not recurse up into parent nodes
            }
        }

        public Entity SelectedEntity
        {
            get { return this.SelectedObject as Entity; }
        }


        /// <summary>
        /// Returns the object that can be considered effectively 
        /// selected. If the tree view contains nodes that do not 
        /// represent CMF objects (virtual "folders" for example), then 
        /// this will return the CMF object nearest up the tree heirarchy.
        /// </summary>
        public NamedCMFObject EffectiveObject
        {
            get
            {
                return GetSelectedObjectFor(this.tvwSystem.SelectedItem, 0, 0); // Allow recursion up into parent nodes in search of a CMF object with a domain reference
            }
        }

        /// <summary>
        /// Returns the domain that can be considered effectively selected. As with 
        /// EffectiveObject, this may not be the CMF domain associated with the 
        /// highlighted node in the tree, but it's nearest parent (with a link to 
        /// a CMF object). 
        /// 
        /// If a CMF object is found to be associated with the highlighted node or 
        /// any of its parents then it's domain will be returned (unless the object 
        /// is itself a domain, in which case the object will be returned).
        /// </summary>
        public Domain EffectiveDomain
        {
            get
            {
                // STEP 1: deal with empty selection
                    NamedCMFObject effectiveObject = this.EffectiveObject;

                // STEP 2: Determine whether selected object is a domain
                    Domain selectedDomain = effectiveObject as Domain            // Selected object is a domain
                                                ?? effectiveObject.Domain;       // Selected object is a namedCMFObject, with a parent domain reference

                // RETURN: Selected object, or its parent domain
                return selectedDomain;
            }
        }

        protected static NamedCMFObject GetSelectedObjectFor(object selectedItem, int recurseCount = 0, int maxRecursion = 64)
        {
            // STEP 1: Check Args
                // 1a) Recurse Check
                    if (recurseCount > maxRecursion)
                    {
                        // We have recursed too many times
                        return null;
                    }

                // 1b) Determine whether the argument represents a known tree view model node at all
                    TreeViewItemModel node = selectedItem as Resolv.CMF.UI.WPF.Diagnostic.TreeViewItemModel;
                    if (node == null)
                        return null;

            // STEP 2: Determine if the current TreeViewItemModel relates to a known CMF object
                var namedObjectTreeItem = node as Resolv.CMF.UI.WPF.Diagnostic.NamedCMFObjectTreeViewItemModel;
                if (namedObjectTreeItem != null)
                    return namedObjectTreeItem.Source;

            // RETURN: Result of parent node
            return GetSelectedObjectFor(node.Parent, recurseCount + 1);
        }







        protected void OnSelectedObjectChanged()
        {
            var selectedEntity = this.SelectedEntity;
            var selectedObject = this.SelectedObject;
            var selectedAclTarget = selectedObject as ISecurableObject;

            // Update Object Info
            //this.ctlObjectDetails.Target = selectedObject;

            // Update Action Buttons
            btEdit.IsEnabled = (selectedEntity != null);
            btDelete.IsEnabled = (selectedObject != null);
            btPermissions.IsEnabled = (selectedAclTarget != null);
        }

        public bool ShowObjectPermissions(CMFObject obj)
        {
            var aclTarget = obj as ISecurableObject;
            if (aclTarget == null)
            {
                MessageBox.Show("You must select an object from the tree to view/edit permissions. Some items in the tree are not objects, but collections.", "Please Select an Object to View", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return false;
            }

            var env = obj.Environment.CurrentUserSession.NewEnvironment();
            obj = env.GetLocalObjectInstance(obj);
            aclTarget = obj as ISecurableObject;

            AclEditorWindow.Show(aclTarget, singleInstanceOnly: true, environmentDisposeOnClose: true);

            return true;
        }


        public bool DeleteObject(CMFObject obj)
        {
            if (obj == null)
            {
                MessageBox.Show("You must select an organisation or user from the tree to delete.", "Please Select an Item to Delete", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return false;
            }

            var titledObject = obj as ITitledObject;
            string objectLabel = titledObject != null ? titledObject.Title : obj.ToString();

            var response =
                MessageBox.Show(
                    string.Format("Are you sure you wish to delete the object \"{0}\". This action cannot be undone!", objectLabel),
                    "Confirm Deletion",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question,
                    MessageBoxResult.No
                );
            if (response != MessageBoxResult.Yes)
                return false;


            obj.Delete(true);
            return true;
        }


        public bool EditEntity(Entity entity)
        {
            if (entity == null)
            {
                MessageBox.Show("You must select an organisation or user from the tree.", "Please Select an Item to Edit", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return false;
            }

            EntityEditorWindow.Show(this.Environment.CurrentUserSession, entity.Id, singleInstanceOnly: true);
            return true;
        }


        private void CreateAndEditItem(Guid entityClassId, Type editorControl = null, Domain domain = null)
        {
            // STEP 1: Get working references / Validate state
                CMFSystem system = this.GetSystem();
                if (system == null)
                {
                    MessageBox.Show("This Entity Directory control is not configured with an environment / system reference. New items cannot be created", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Stop);
                    return;
                }

                CMFEnvironment environment = this.Environment.CurrentUserSession.NewEnvironment();
                Class classLocal = environment.Classes[entityClassId];

            // STEP 2: Instantiate / Initialise new entity
                Entity item = classLocal.NewEntity();
                item.Initialize(new EntityInitArgs(ObjectInitState.New));
                if (domain != null)
                {
                    item.Domain = environment.GetLocalObjectInstance(domain);
                }

            // STEP 3: Show the new entity in an editor window, and dispose of the 
            //         environment when the user closes the window
                editorControl = editorControl ?? typeof (EntityEditorControl);
                EntityEditorWindow.Show(item, editorControl, singleInstanceOnly: true, environmentDisposeOnClose: true);
        }



        #region Event Handlers

        private void tvwSystem_SelectedItemChanged(object sender, System.Windows.RoutedPropertyChangedEventArgs<object> e)
        {
            this.OnSelectedObjectChanged();
        }

        private void tvwSystem_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Do Nothing
        }

        private void btEdit_Click(object sender, RoutedEventArgs e)
        {
            this.EditEntity(this.SelectedEntity);
        }

        private void btPermissions_Click(object sender, RoutedEventArgs e)
        {
            this.ShowObjectPermissions(this.SelectedObject);
        }

        private void btDelete_Click(object sender, RoutedEventArgs e)
        {
            this.DeleteObject(this.SelectedObject);
        }


        private void btAddDomain_Click(object sender, RoutedEventArgs e)
        {
            this.CreateAndEditItem(ForeSite.CMF.Entities.Organization.EntityType.CMF_ClassId, domain:this.EffectiveDomain);
        }

        private void btAddUser_Click(object sender, RoutedEventArgs e)
        {
            this.CreateAndEditItem(User.EntityType.CMF_ClassId, domain: this.EffectiveDomain);
        }

        #endregion // Event Handlers




        #region Implementation of ICMFViewer

        public CMFEnvironment Environment
        {
            get
            {
                return (this.tvwSystem != null) ? tvwSystem.Environment : null;
            }
            set
            {
                this.tvwSystem.Environment = value;
            }
        }

        public bool EnvironmentDisposeOnClose
        {
            get { return false; }
            set { throw new ReadOnlyException(); }
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return false; }
        }

        public bool CMFViewerClose(bool forceClose)
        {
            bool result = true;

            result &= (this.tvwSystem == null) || this.tvwSystem.CMFViewerClose(forceClose);

            return result;
        }

        #endregion

    }
}
