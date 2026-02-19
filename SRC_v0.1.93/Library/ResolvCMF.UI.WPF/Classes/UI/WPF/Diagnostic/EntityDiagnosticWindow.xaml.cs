using System;
using System.Collections.Generic;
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
using Resolv.CMF.Entities;
using Resolv.CMF.UI.WPF.AccessControl;
using Resolv.CMF.UI.WPF.Diagnostic.EntityTreeViewModel;

namespace Resolv.CMF.UI.WPF.Diagnostic
{
    /// <summary>
    /// Interaction logic for EntityDiagnosticWindow.xaml
    /// </summary>
    public partial class EntityDiagnosticWindow : Window
    {
        // TODO: Implement IEntityEditor

        public EntityDiagnosticWindow()
        {
            InitializeComponent();
        }

        public EntityDiagnosticWindow(Entity dataSource) 
            : this()
        {
            this.DataSource = dataSource;
        }



        protected override void OnClosed(EventArgs e)
        {
            // STEP 1: Delegate to base functionality
                base.OnClosed(e);

            // STEP 2: Dispose of tree view model data
                this.EntityTreeView.DataSource = null;
                this.EntityPropertySheet.CMFViewerClose(true);
        }


        public Entity DataSource
        {
            get { return this.EntityTreeView.DataSource; }
            set { this.EntityTreeView.DataSource = value; }
        }

        private void btClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        public static EntityDiagnosticWindow Show(Entity entity)
        {
            var win = new EntityDiagnosticWindow(entity);

            win.Title = (entity != null) ? "Entity Diagnostic: " + entity.ToString() : "Entity Diagnostic (No Entity Selected)";
            win.Show();

            return win;
        }

        private void btEditToggle_Click(object sender, RoutedEventArgs e)
        {
            bool editorVisible = (GetPropertySheetVisibility() != Visibility.Visible);      // Use != to toggle current interpretation of "visible"

            // Show the property sheet if required
            if (editorVisible)
            {
                SyncPropertySheetSelection();
                SetPropertySheetVisibility(Visibility.Visible);                
            } 
            else
            {
                SetPropertySheetVisibility(Visibility.Hidden);
            }

            // Update label on button
            btEditToggle.Content = (editorVisible) ? "Hide Editor" : "Show Editor";

        }


        public Visibility GetPropertySheetVisibility()
        {
            return (gridMain.ColumnDefinitions[1].Width != new GridLength(0))
                    ? Visibility.Visible
                    : Visibility.Hidden;
        }


        private void SetPropertySheetVisibility(Visibility visibility)
        {
            switch (visibility)
            {
                case Visibility.Visible:
                    gridMain.ColumnDefinitions[0].Width = new GridLength(60, GridUnitType.Star);
                    gridMain.ColumnDefinitions[1].Width = new GridLength(40, GridUnitType.Star);
                    break;
                case Visibility.Hidden:
                case Visibility.Collapsed:
                    gridMain.ColumnDefinitions[0].Width = new GridLength(100, GridUnitType.Star);
                    gridMain.ColumnDefinitions[1].Width = new GridLength(0, GridUnitType.Pixel);
                    break;
            }
        }
        

        private void EntityTreeView_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
        {
            if (GetPropertySheetVisibility() == Visibility.Visible)
                SyncPropertySheetSelection();

            SyncActionButtons();
        }


        private void SyncActionButtons()
        {
            var selectedEntity = this.SelectedEntity;
            this.btAclEdit.IsEnabled = (selectedEntity != null);
        }

        /// <summary>
        /// Ensures that the Property Sheet is attached to the selected entity
        /// </summary>
        private void SyncPropertySheetSelection()
        {
            var selectedEntity = this.SelectedEntity;
            this.EntityPropertySheet.Entities = (selectedEntity != null) 
                ? new[] { selectedEntity } 
                : null;
        }


        protected Entity SelectedEntity
        {
            get
            {
                var selectedEntityModel = this.EntityTreeView.SelectedValue as EntityTreeViewModel.EntityTreeViewItemModel;
                var selectedPropertyModel = this.EntityTreeView.SelectedValue as EntityTreeViewModel.PropertyTreeViewItemModel;

                if (selectedEntityModel != null)
                    return selectedEntityModel.Source;

                if (selectedPropertyModel != null)
                    return selectedPropertyModel.SourceEntity;

                return null;
            }
        }

        protected PropertyValue SelectedPropertyValue
        {
            get
            {
                var selectedPropertyModel = this.EntityTreeView.SelectedValue as PropertyTreeViewItemModel;
                return (selectedPropertyModel != null)
                           ? selectedPropertyModel.Source
                           : null;
            }
        }


        private void btAclEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedEntity = this.SelectedEntity;
            if (selectedEntity == null)
                return;

            AclEditorWindow.Show(selectedEntity, singleInstanceOnly:true, environmentDisposeOnClose:false);
        }

    }
}
