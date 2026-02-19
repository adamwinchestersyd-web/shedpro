using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.UI;
using Resolv.CMF.UI.WPF;
using Resolv.CMF.UI.WPF.AccessControl;
using Resolv.CMF.UI.WPF.Diagnostic;
using Resolv.CMF.UI.WPF.EntityEditors;

namespace ForeSite.UI.SupplierPartsUI
{
    /// <summary>
    /// Interaction logic for InventoryEditor.xaml
    /// </summary>
    public partial class SupplierPartsInventoryEditor : UserControl, ICMFViewer, INotifyPropertyChanged
    {
        private const string C_TargetTypeLabel_DomainPartsCatalog = "master parts catalogue";
        private const string C_TargetTypeLabel_SupplierPartsCatalog = "supplier parts catalogue";
        private const string C_TargetTypeLabel_Supplier = "supplier";


        private CMFEnvironment _environment;

        public SupplierPartsInventoryEditor()
        {
            InitializeComponent();
        }

        #region Implementation of ICMFViewer

        public CMFEnvironment Environment
        {
            get { return this._environment; }
            set 
            {
                if (this._environment == value)
                    return;

                this._environment = value;

                this.tvwDomain.Environment = this._environment;
                this.lstSupplierCatalogs.Environment = this._environment;
                this.lstDomainCatalogs.Environment = this._environment;
                this.lstSuppliers.Environment = this._environment;

                // Select root domain
                this.tvwDomain.SelectedCMFObject = (this._environment != null) ? this._environment.Root : null;

                OnPropertyChanged("Environment");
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
            //this.CSectionDirectory.CMFViewerClose(forceClose);

            // RETURN: Success
            return true;
        }

        #endregion



        #region INotifyPropertyChanged Implementation

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        protected void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = this.PropertyChanged;
            if (handler != null)
                handler(this, e);
        }

        #endregion // INotifyPropertyChanged Implementation




        #region System TreeView SelectedObject

        /// <summary>
        /// Returns the system used with an environment. Note: A property 
        /// named "System" cannot be defined on a UserControl as it 
        /// interferes with code generation - hence this method name.
        /// </summary>
        /// <returns></returns>
        public CMFSystem GetSystem()
        {
            CMFEnvironment env = this.Environment;
            return (env != null) ? env.System : null;
        }

        public Supplier SelectedSupplier
        {
            get { return this.lstSuppliers.SelectedEntity as Supplier; }
        }

        public SupplierPartsCatalog SelectedSupplierPartsCatalog
        {
            get { return this.lstSupplierCatalogs.SelectedEntity as SupplierPartsCatalog; }
        }

        public DomainPartsCatalog SelectedDomainPartsCatalog
        {
            get { return this.lstDomainCatalogs.SelectedEntity as DomainPartsCatalog; }
        }


        public Domain SelectedDomain
        {
            get { return this.SelectedDomainObject as Domain; }
        }


        public CMFObject SelectedDomainObject
        {
            get
            {
                // STEP 1: deal with empty selection
                    if (this.tvwDomain.SelectedItem == null)
                        return null;

                // STEP 2: Determine if the current TreeViewItemModel relates to a specific object
                    NamedCMFObjectTreeViewItemModel namedObjectTreeItem = this.tvwDomain.SelectedItem as Resolv.CMF.UI.WPF.Diagnostic.NamedCMFObjectTreeViewItemModel;
                    if (namedObjectTreeItem == null)
                        return null;

                return namedObjectTreeItem.Source;
            }
        }


        public void OnSelectedDomainChanged()
        {
            Domain selectedDomain = this.SelectedDomain;
            Guid selectedDomainId = (selectedDomain != null) ? selectedDomain.Id : Guid.Empty;

            this.lstSupplierCatalogs.FilterDomainId = selectedDomainId;
            this.lstDomainCatalogs.FilterDomainId = selectedDomainId;
            this.lstSuppliers.FilterDomainId = selectedDomainId;

            // Update Action Buttons
            btSupplierCatalogAdd.IsEnabled = (selectedDomain != null);
            btDomainCatalogAdd.IsEnabled = (selectedDomain != null);
            btSupplierAdd.IsEnabled = (selectedDomain != null);

            this.OnSelectedSupplierPartsCatalogChanged();
            this.OnSelectedDomainPartsCatalogChanged();
            this.OnSelectedSupplierChanged();
        }

        private void OnSelectedSupplierPartsCatalogChanged()
        {
            SupplierPartsCatalog selectedCatalog = this.SelectedSupplierPartsCatalog;

            btSupplierCatalogPermissions.IsEnabled = (selectedCatalog != null);
            btSupplierCatalogEdit.IsEnabled = (selectedCatalog != null);
            btSupplierCatalogDelete.IsEnabled = (selectedCatalog != null);
            btSupplierCatalogDuplicate.IsEnabled = (selectedCatalog != null);

            btSupplierCatalogPricingUpdate.IsEnabled = (selectedCatalog != null);
        }

        private void OnSelectedDomainPartsCatalogChanged()
        {
            DomainPartsCatalog selectedCatalog = this.SelectedDomainPartsCatalog;

            btDomainCatalogPermissions.IsEnabled = (selectedCatalog != null);
            btDomainCatalogEdit.IsEnabled = (selectedCatalog != null);
            btDomainCatalogDelete.IsEnabled = (selectedCatalog != null);
            btDomainCatalogDuplicate.IsEnabled = (selectedCatalog != null);
        }

        private void OnSelectedSupplierChanged()
        {
            Supplier selectedSupplier = this.SelectedSupplier;

            btSupplierPermissions.IsEnabled = (selectedSupplier != null);
            btSupplierEdit.IsEnabled = (selectedSupplier != null);
            btSupplierDelete.IsEnabled = (selectedSupplier != null);
            btSupplierDuplicate.IsEnabled = (selectedSupplier != null);
        }

        #endregion // System TreeView SelectedObject





        #region Event Handlers

        private void tvwDomain_SelectedItemChanged(object sender, System.Windows.RoutedPropertyChangedEventArgs<object> e)
        {
            this.OnSelectedDomainChanged();
        }


        private void lstSupplierCatalogs_SelectedEntityChanged(object sender, EventArgs e)
        {
            this.OnSelectedSupplierPartsCatalogChanged();
        }

        private void lstDomainCatalogs_SelectedEntityChanged(object sender, EventArgs e)
        {
            this.OnSelectedDomainPartsCatalogChanged();
        }

        private void lstSuppliers_SelectedEntityChanged(object sender, EventArgs e)
        {
            this.OnSelectedSupplierChanged();
        }




        private void btSupplierEdit_Click(object sender, RoutedEventArgs e)
        {
            this.EditEntity(this.SelectedSupplier, C_TargetTypeLabel_Supplier);
        }

        private void btSupplierDuplicate_Click(object sender, RoutedEventArgs e)
        {
            this.DuplicateAndEditItem(this.SelectedSupplier, C_TargetTypeLabel_Supplier, null, null, btSupplierDuplicate_InitializeDuplicate);
        }
        private void btSupplierDuplicate_InitializeDuplicate(Entity target, Entity source, string sourceTypeName)
        {
            Supplier targetNative = target as Supplier;
            if (targetNative != null)
            {
                // Clear Dates
                targetNative.Title = String.Concat(targetNative.Title, " (Copy)");
            }
        }

        private void btSupplierDelete_Click(object sender, RoutedEventArgs e)
        {
            this.DuplicateAndEditItem(this.SelectedSupplier, C_TargetTypeLabel_Supplier, null, null, null);
        }

        private void btSupplierPermissions_Click(object sender, RoutedEventArgs e)
        {
            this.ShowPermissionsEditor(this.SelectedSupplier, C_TargetTypeLabel_Supplier);
        }

        private void btSupplierAdd_Click(object sender, RoutedEventArgs e)
        {
            Domain domain = this.SelectedDomain ?? (this.Environment != null ? this.Environment.Root : null);
            CreateAndEditItem(Supplier.EntityType.CMF_CLASSID, domain);
        }







        private void btSupplierCatalogAdd_Click(object sender, RoutedEventArgs e)
        {
            Domain domain = this.SelectedDomain ?? (this.Environment != null ? this.Environment.Root : null);
            CreateAndEditItem(SupplierPartsCatalog.EntityType.CMF_CLASSID, domain);
        }


        private void btSupplierCatalogEdit_Click(object sender, RoutedEventArgs e)
        {
            this.EditEntity(this.SelectedSupplierPartsCatalog, C_TargetTypeLabel_SupplierPartsCatalog);
        }

        private void btSupplierCatalogPermissions_Click(object sender, RoutedEventArgs e)
        {
            this.ShowPermissionsEditor(this.SelectedSupplierPartsCatalog, C_TargetTypeLabel_SupplierPartsCatalog);
        }


        private void btSupplierCatalogDuplicate_Click(object sender, RoutedEventArgs e)
        {
            this.DuplicateAndEditItem(this.SelectedSupplierPartsCatalog, C_TargetTypeLabel_SupplierPartsCatalog, null, null, btSupplierCatalogDuplicate_InitializeDuplicate);
        }
        private void btSupplierCatalogDuplicate_InitializeDuplicate(Entity target, Entity source, string sourceTypeName)
        {
            SupplierPartsCatalog catalog = target as SupplierPartsCatalog;
            if (catalog != null)
            {
                // Clear Dates
                catalog.Title = String.Concat(catalog.Title, " (Copy)");
            }
        }

        private void btSupplierCatalogDelete_Click(object sender, RoutedEventArgs e)
        {
            this.DeleteEntity(this.SelectedSupplierPartsCatalog, C_TargetTypeLabel_SupplierPartsCatalog);
        }


        private void btDomainCatalogAdd_Click(object sender, RoutedEventArgs e)
        {
            Domain domain = this.SelectedDomain ?? (this.Environment != null ? this.Environment.Root : null);
            CreateAndEditItem(DomainPartsCatalog.EntityType.CMF_CLASSID, domain);
        }

        private void btDomainCatalogPermissions_Click(object sender, RoutedEventArgs e)
        {
            this.ShowPermissionsEditor(this.SelectedDomainPartsCatalog, C_TargetTypeLabel_DomainPartsCatalog);
        }

        private void btDomainCatalogEdit_Click(object sender, RoutedEventArgs e)
        {
            this.EditEntity(this.SelectedDomainPartsCatalog, C_TargetTypeLabel_DomainPartsCatalog);
        }

        private void btDomainCatalogDuplicate_Click(object sender, RoutedEventArgs e)
        {
            this.DuplicateAndEditItem(this.SelectedDomainPartsCatalog, C_TargetTypeLabel_DomainPartsCatalog, null, null, btDomainCatalogDuplicate_InitializeDuplicate);
        }

        private void btDomainCatalogDuplicate_InitializeDuplicate(Entity target, Entity source, string sourceTypeName)
        {
            DomainPartsCatalog catalog = target as DomainPartsCatalog;
            if (catalog != null)
            {
                // Clear Dates
                catalog.EffectiveDate = null;
                catalog.ExpiryDate = null;
            }
        }


        private void btDomainCatalogDelete_Click(object sender, RoutedEventArgs e)
        {
            this.DeleteEntity(this.SelectedDomainPartsCatalog, C_TargetTypeLabel_DomainPartsCatalog);
        }

        

        #endregion // Event Handlers

        private bool ValidateSelection(CMFObject target, string targetTypeName)
        {
            if (target == null)
            {
                MessageBox.Show(
                    messageBoxText: String.Format("You must select a {0} from the list above", targetTypeName),
                    caption: "Please Select an Item",
                    button: MessageBoxButton.OK,
                    icon: MessageBoxImage.Exclamation
                );
                return false;
            }

            return true;
        }


        private void ImportCatalogPricing(Entity target)
        {
            // STEP 1: Ensure the user has made a selection
                if (!ValidateSelection(target, C_TargetTypeLabel_SupplierPartsCatalog))
                {
                    return;
                }

            // STEP 2: Ensure we have a catalog
                SupplierPartsCatalog catalog = target as SupplierPartsCatalog;
                if (catalog == null)
                {
                    MessageBox.Show(
                        messageBoxText: "The highlighted item is not a Supplier Parts Catalogue",
                        caption: "Internal Error",
                        button: MessageBoxButton.OK,
                        icon: MessageBoxImage.Error
                    );
                    return;
                }

            // STEP 3: New document
                ((App) Application.Current).NewDocument_SupplierPricingImport(catalog);
        }


        private void EditEntity(Entity target, string targetTypeName)
        {
            // STEP 1: Ensure the user has made a selection
                if (!ValidateSelection(target, targetTypeName))
                {
                    return;
                }

            // STEP 2: Edit the item
            EntityEditorWindow.Show(this.Environment.CurrentUserSession, target.Id, singleInstanceOnly: true);
        }


        private void DeleteEntity(Entity target, string targetTypeName)
        {
            // STEP 1: Ensure the user has made a selection
                if (!ValidateSelection(target, targetTypeName))
                {
                    return;
                }

            // STEP 2: Request Confirmation
                MessageBoxResult confirmationResult = MessageBox.Show(
                    messageBoxText: String.Format("Are you sure you wish to delete the item \"{0}\"?", NamedCMFObject.GetTitleOrName(target, "(Untitled)")), 
                    caption: "Confirm Delete", 
                    button: MessageBoxButton.YesNo, 
                    icon: MessageBoxImage.Question, 
                    defaultResult: MessageBoxResult.No
                    );
                if (confirmationResult == MessageBoxResult.No)
                {
                    return;
                }

            // STEP 3: Delete item
                OperationResult result = target.Delete(true);
                if (!result.IsSuccess())
                {
                    MessageBox.Show("There was an error deleting the selected object", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
        }


        private void ShowPermissionsEditor(ISecurableObject target, string targetTypeName)
        {
            if (!ValidateSelection(target as CMFObject, targetTypeName))
            {
                return;
            }

            CMFObject obj = target as CMFObject;
            if (obj == null)
            {
                throw new ArgumentException("Specified target object was not a CMF Object", "target");
            }

            CMFEnvironment env = target.Environment.CurrentUserSession.NewEnvironment();
            if (env == null)
            {
                throw new Exception("Internal error. Could not instantiate new environment to perform ACL edit within");
            }
            
            target = env.GetLocalObjectInstance(obj) as ISecurableObject;
            if (target == null)
            {
                throw new Exception("Internal error. Could not get a local instance of the specified target object in a new environment for ACL editing");
            }

            AclEditorWindow.Show(target, singleInstanceOnly: true, environmentDisposeOnClose: true);
        }

        private void CreateAndEditItem(Guid entityClassId, Domain entityDomain = null, Type editorControl = null)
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
                if (entityDomain != null)
                {
                    item.DomainId = entityDomain.Id;
                }

                item.Initialize(new EntityInitArgs(ObjectInitState.New));


            // STEP 3: Show the new entity in an editor window, and dispose of the 
            //         environment when the user closes the window
                editorControl = editorControl ?? typeof(EntityEditorControl);
                EntityEditorWindow.Show(item, editorControl, singleInstanceOnly: true, environmentDisposeOnClose: true);
        }


        protected delegate void DuplicateInitializer(Entity target, Entity source, string sourceTypeName);

        private void DuplicateAndEditItem(Entity source, string sourceTypeName, Domain entityDomain = null, Type editorControl = null, DuplicateInitializer duplicateInitializer = null )
        {
            // STEP 1: Get working references / Validate state
                if (!ValidateSelection(source, sourceTypeName))
                {
                    return;
                }


            // STEP 2: Get working environment and duplicate new entity into working environment
                CMFEnvironment environment = this.Environment.CurrentUserSession.NewEnvironment();
                Entity sourceLocal = environment.GetLocalObjectInstance(source);

                Entity target = sourceLocal.Duplicate(ObjectInitState.New);

            // STEP 3: Perform custom initialisation of duplicate
                if (entityDomain != null)
                {
                    target.DomainId = entityDomain.Id;
                }
                if (duplicateInitializer != null)
                {
                    duplicateInitializer(target, source, sourceTypeName);
                }

            // STEP 4: Show the new entity in an editor window, and dispose of the 
            //         environment when the user closes the window
            editorControl = editorControl ?? typeof(EntityEditorControl);
            EntityEditorWindow.Show(target, editorControl, singleInstanceOnly: true, environmentDisposeOnClose: true);
        }

        private void btSupplierCatalogPricingUpdate_Click(object sender, RoutedEventArgs e)
        {
            this.ImportCatalogPricing(this.SelectedSupplierPartsCatalog);
        }
    }
}
