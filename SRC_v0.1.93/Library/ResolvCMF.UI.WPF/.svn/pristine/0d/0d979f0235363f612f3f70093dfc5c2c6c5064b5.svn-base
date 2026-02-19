using System.Windows;
using System.Windows.Controls;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.UI.WPF.AccessControl;

namespace Resolv.CMF.UI.WPF.Diagnostic
{
    /// <summary>
    /// Interaction logic for SystemEditor.xaml
    /// </summary>
    public partial class SystemEditor : UserControl, ICMFViewer
    {
        public SystemEditor()
        {
            InitializeComponent();
        }



        protected override void OnInitialized(System.EventArgs e)
        {
            base.OnInitialized(e);

            this.RefreshSelectedObject();
        }


        public Entity SelectedEntity
        {
            get { return this.SelectedObject as Entity; }
        }


        public CMFObject SelectedObject
        {
            get
            {
                // STEP 1: deal with empty selection
                    if (this.tvwSystem.SelectedItem == null)
                        return null;

                // STEP 2: Determine if the current TreeViewItemModel relates to a specific object
                    var namedObjectTreeItem = this.tvwSystem.SelectedItem as Diagnostic.NamedCMFObjectTreeViewItemModel;
                    if (namedObjectTreeItem == null)
                        return null;

                    return namedObjectTreeItem.Source;
            }
        }


        public void RefreshSelectedObject()
        {
            var selectedEntity = this.SelectedEntity;
            var selectedObject = this.SelectedObject;
            var selectedAclTarget = selectedObject as ISecurableObject;

            // Update Object Info
                this.ctlObjectDetails.Target = selectedObject;

            // Update Action Buttons
                btEdit.IsEnabled = (selectedEntity != null);
                btDelete.IsEnabled = (selectedObject != null);
                btPermissions.IsEnabled = (selectedAclTarget != null);
        }



        #region Implementation of ICMFViewer

        public CMFEnvironment Environment
        {
            get { return this.tvwSystem.Environment; }
            set { this.tvwSystem.Environment = value; }
        }



        public bool EnvironmentDisposeOnClose
        {
            get { return this.tvwSystem.EnvironmentDisposeOnClose; }
            set { this.tvwSystem.EnvironmentDisposeOnClose = value; }
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return this.tvwSystem.EnvironmentDisposeOnCloseIsSupported; }
        }

        public bool CMFViewerClose(bool forceClose)
        {
            return this.tvwSystem.CMFViewerClose(forceClose);
        }

        #endregion

        private void tvwSystem_SelectedItemChanged(object sender, System.Windows.RoutedPropertyChangedEventArgs<object> e)
        {
            this.RefreshSelectedObject();
        }

        private void tvwSystem_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            // Do Nothing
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
                MessageBox.Show("You must select an object from the tree to delete. Some items in the tree are not objects, but collections.", "Please Select an Object to Delete", MessageBoxButton.OK, MessageBoxImage.Exclamation);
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
                MessageBox.Show("You must select an entity (e.g. a Domain, User, Role or Property Settings / Value Settings) from the tree. At present, property definitions, schemata and classes cannot be edited.", "Please Select an Object to Edit", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return false;
            }

            EntityEditorWindow.Show(this.Environment.CurrentUserSession, entity.Id, singleInstanceOnly: true);
            return true;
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
    }
}
