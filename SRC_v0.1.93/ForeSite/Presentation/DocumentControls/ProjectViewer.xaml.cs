using System;
using System.Collections.Generic;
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
using ForeSite.CMF.AccessControl;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.UI;
using Resolv.CMF.Schema;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.UI.WPF;
using Resolv.CMF.UI.WPF.Diagnostic;


namespace ForeSite.Presentation.DocumentControls
{
    /// <summary>
    /// Interaction logic for ProjectViewer.xaml
    /// </summary>
    public partial class ProjectViewer : UserControl, INotifyPropertyChanged
    {
        #region Field Declarations

        private CMFEnvironment _environment;
        private Project _dataSource;

        #endregion //Field Declarations

        public ProjectViewer()
        {
            InitializeComponent();            
        }



        #region INotifyPropertyChanged events

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            System.ComponentModel.PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion



        #region Properties

        public CMFEnvironment Environment
        {
            get { return _environment; }
            set
            {
                if (_environment == value)
                    return;

                _environment = value;

                var activeDomainId = this.ActiveDomainId;


                customerSelector.Environment = value;
                liaisonSelector.Environment = value;
                staffSelector.Environment = value;

                ctlResources.Environment = value;

                //if (_environment != null && _environment.CurrentUserSession != null && _environment.CurrentUserSession.User != null)
                //{
                //    var domain = _environment.CurrentUserSession.User.Domain;
                //    if (domain.Domain != null)
                //        domain = domain.Domain;

                //    cboDomain.TargetDomainEID = domain.Id;
                //}
                //else
                //{
                //    cboDomain.TargetDomainEID = Domain.RootDomainId;
                //}

                
                
                staffSelector.FilterDomainId = activeDomainId;

                // TODO: Ensure new contacts are created in the user's domain
                //customerSelector.FilterDomainId = activeDomainId;
                //liaisonSelector.FilterDomainId = activeDomainId;

                // TEMP CODE: This could be put into XAML
                staffSelector.FilterContactCategoryNames = ContactCategories.StaffCategoryName;
                customerSelector.FilterContactCategoryNames = ContactCategories.CustomersCategoryName;
                liaisonSelector.FilterContactCategoryNames = ContactCategories.CustomersCategoryName;

                // TEMP CODE: List of visible domains should be filtered by user permission
                cboDomain.TargetDomainEID = activeDomainId;

                // Set filter expressions on resources list
                //ctlResources.FilterClassName = ProjectResource.EntityType.CMF_CLASSNAME;
                //ctlResources.FilterIncludeSubClassLevels = -1;
                //ctlResources.FilterReferencedEntity = 

            }
        }


        public void RefreshResources()
        {
            // STEP 1: Refresh list of project resources
                List<Entity> resources = null;

                if ((this.DataSource != null)  && (this.DataSource.Resources != null))
                {
                    resources = new List<Entity>(this.DataSource.Resources.Count);
                    foreach (Entity item in this.DataSource.Resources.ValuesEntities)
                    {
                        resources.Add(item);
                    }
                }
            
                //this.lstResources.ItemsSource = resources;
                this.ctlResources.FilterEntities = resources;
        }

        public Project DataSource
        {
            get { return _dataSource; }
            set
            {
                // STEP 1: Check input / abort if nothing to do
                    if (_dataSource == value)
                        return;

                // STEP 2: Unbind from previous data source's events
                    if (_dataSource != null)
                    {
                        _dataSource.EntityPropertyChanged -= _dataSource_PropertyChanged;
                    }

                // STEP 3: Store reference(s) to new data source
                    _dataSource = value;

                    var source = new EntitySelection(new Entity[] { value });
                    controller.Source = source;


                    Guid filterDomainId = this.ActiveDomainId;

                    //// TEMP CODE: This could be put into XAML
                    //staffSelector.FilterDomainId = filterDomainId;
                    //staffSelector.FilterContactCategoryNames = ContactCategories.StaffCategoryName;

                    //// TEMP CODE: List of visible domains should be filtered by user permission
                    //cboDomain.TargetDomainEID = filterDomainId;


                // STEP 4: Bind to new data source's events
                    if (_dataSource != null)
                    {
                        _dataSource.EntityPropertyChanged += _dataSource_PropertyChanged;
                    }

                // STEP 5: Refresh Display
                    this.RefreshResources();

                OnPropertyChanged("DataSource");
            }
        }

        void _dataSource_PropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Property.Name == Project.EntityType.PROPNAME_Resources)
                this.RefreshResources();

            OnPropertyChanged("DataSource");
        }

        #endregion


        private void btNewCustomer_Click(object sender, RoutedEventArgs e)
        {
            ContactCreate(this.customerSelector.DataSource.Property.Name);
        }

        private void btNewLiaison_Click(object sender, RoutedEventArgs e)
        {
            ContactCreate(this.liaisonSelector.DataSource.Property.Name);
        }

        private void btNewStaff_Click(object sender, RoutedEventArgs e)
        {
            ContactCreate(this.staffSelector.DataSource.Property.Name);
        }

        private void ContactCreate(string propertyName)
        {
            // Create contact and assign it to property value
            Contact contact = new Contact(this.Environment)
                                  {
                                      InitialState = ObjectInitState.New,
                                      NameFirst = "Unnamed",
                                      NameLast = "Contact",
                                      ContactType = ContactType.Individual
                                  };
            contact.Save();

            // TODO: Investigate and fix this
            // Reload new instance from disk (into cache) (TEMP CODE: Fix this nasty hack for "live updates")
            contact = this.Environment.GetEntityAs<Contact>(contact.Id);

            this.DataSource.SetSimplePropertyValue(propertyName, contact, PropertySetArgs.UserSpecifiedValue);
            
            // Open contact for editing
            if (contact != null)  
                ((App)App.Current).NewDocument_Contact(contact);
        }

        private void btNewShedDesign_Click(object sender, RoutedEventArgs e)
        {
            /*Project project = this.DataSource;

            Building bld = new Building(project.Environment.Root);
            bld.InitialState = ObjectInitState.New;
            bld.Length = 14000;
            bld.Width = 6000;
            bld.Height = 3000;
            bld.RoofPitchDegrees = 15;
            bld.FramesInitialize(5);
            bld.Title = "Design " + (lstResources.Items.Count + 1).ToString();

            project.Resources.AppendValue(bld, PropertySetArgs.UserSpecifiedValue);

            ((ForeSite.App)App.Current).NewDocument_BuildingDesign(bld);*/

            Project project = this.DataSource;
            ((ForeSite.App)App.Current).NewDocument_BuildingWizard(project);
        }

        private void btOpen_Click(object sender, RoutedEventArgs e)
        {
            //Entity entity = lstResources.SelectedItem as Entity;
            Entity entity = ctlResources.SelectedEntity;
            if (entity == null)
            {
                MessageBox.Show("Please select an item before clicking Open", "Whoops!", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            ((ForeSite.App)Application.Current).NewDocument(entity, openNewEnvironment:true);
        }

        private void btDiag_Click(object sender, RoutedEventArgs e)
        {
            //Entity entity = lstResources.SelectedItem as Entity;
            Entity entity = ctlResources.SelectedEntity;
            if (entity == null)
            {
                MessageBox.Show("Please select an item before clicking Open", "Whoops!", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            entity.RefreshAllProperties(true);

            EntityDiagnosticWindow.Show(entity);
        }



        private void ctlResources_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            btOpen_Click(this, null);
        }




        /// <summary>
        /// Gets the domain within which the current user may operate
        /// </summary>
        public Guid ActiveDomainId
        {
            get
            {
                var environment = this.Environment;
                return (environment != null && environment.CurrentUserSession != null)
                    ? environment.CurrentUserSession.DomainId
                    : Domain.RootDomainId;
            }
        }



    }

    #region Discards

        //private void lstResources_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        //{
        //    btOpen_Click(this, null);
        //}

        //private void cboCustomer_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    ComboBox cbo = sender as ComboBox;
        //    if (cbo == null)
        //        return;
        //}

        //private void cboLiaison_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    ComboBox cbo = sender as ComboBox;
        //    if (cbo == null)
        //        return;
        //}

        //private void cboStaff_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    ComboBox cbo = sender as ComboBox;
        //    if (cbo == null)
        //        return;
        //}

    #endregion // Discards
}
