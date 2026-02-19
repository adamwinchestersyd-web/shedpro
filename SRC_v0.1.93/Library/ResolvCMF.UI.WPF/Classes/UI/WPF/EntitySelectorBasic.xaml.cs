using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace Resolv.CMF.UI.WPF
{
    public class EntitySelectorEntityWrapper : EntityOptionWrapper<Entity>
    {
        public EntitySelectorEntityWrapper(Entity entity, string title, string description)
            : base(entity, title)
        {
            this.Description = description;
        }

        public EntitySelectorEntityWrapper(Entity entity) 
            : base(entity, null)
        {
        }

        private string _description;
        public string Description
        {
            get
            {
                if (_description != null)
                    return _description;

                var titledEntity = this.Value as ITitledObject;
                if (titledEntity != null)
                    return titledEntity.Description;

                return "";
            }
            set { _description = value; }
        }

        public Visibility DescriptionVisibility
        {
            get
            {
                if (String.IsNullOrEmpty(this.Description))
                    return Visibility.Collapsed;

                return Visibility.Visible;
            }
        }

        public static IList<EntitySelectorEntityWrapper> GetEntityOptions(IList<Entity> entities, bool includeDefaultOption, Entity defaultValue = null, string defaultTitle = "", string defaultDescription ="")
        {
            int offset = includeDefaultOption ? 1 : 0;
            var result = new EntitySelectorEntityWrapper[entities.Count + offset];

            if (includeDefaultOption)
            {
                result[0] = new EntitySelectorEntityWrapper(defaultValue, defaultTitle, defaultDescription);
            }

            for (int i = 0; i < entities.Count; i++)
            {
                result[i + offset] = new EntitySelectorEntityWrapper(entities[i]);
            }

            return result;
        }
    }



    /// <summary>
    /// Interaction logic for EntityList.xaml
    /// </summary>
    public partial class EntitySelectorBasic : UserControl, ICMFViewer
    {
        private CMFEnvironment _environment;

        private bool _environmentDisposeOnClose;

        private int _filterIncludeSubDomainLevels;
        private int _filterIncludeParentDomainLevels;
        private Guid _filterDomainId;

        private int _filterSubClassLevels;
        private string _filterClassName;

        private Entity _filterReferencedEntity;
        private Entity _selectedEntity;

        private IEntityFilterExpression _filterExpression;

        private EntityPropertySortArgumentCollection _sortArguments;

        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler SelectedEntityChanged;

        private IList<Entity> _entities;


        public EntitySelectorBasic()
        {
            this._filterSubClassLevels = -1;
            this._filterIncludeSubDomainLevels = 0;
            this._filterIncludeParentDomainLevels = -1;

            InitializeComponent();
        }


        public CMFEnvironment Environment
        {
            get { return _environment; }
            set
            {
                if (_environment == value)
                    return;

                DetachEntityWriteHandlers();

                this._environment = value;
                OnPropertyChanged("Environment");

                AttachEntityWriteHandlers();

                // Set default domain filter
                if (_environment != null && _environment.CurrentUserSessionDomain != null)
                {
                    this._filterDomainId = _environment.CurrentUserSessionDomain.Id;
                }
                else
                {
                    this._filterDomainId = Domain.RootDomainId;
                }

                // Refresh list of entities
                this.Refresh();
            }
        }

        private void AttachEntityWriteHandlers()
        {
            if (_environment == null)
                return;

            if (this.FilterClass == null)
            {
                _environment.AddEntitiesWriteHandler(OnEnvironmentEntityWrite);   
            }
            else
            {
                var entityClasses = this.FilterClasses;
                foreach (var entityClass in entityClasses)
                {
                    // Multiple classes may use the same entity type, so ensure we are only registering a single handler
                    _environment.RemoveEntitiesWriteHandler(OnEnvironmentEntityWrite, entityClass.EntityType);
                    _environment.AddEntitiesWriteHandler(OnEnvironmentEntityWrite, entityClass.EntityType);
                }
            }
        }

        private void DetachEntityWriteHandlers()
        {
            if (_environment == null)
                return;

            if (this.FilterClass == null)
            {
                _environment.RemoveEntitiesWriteHandler(OnEnvironmentEntityWrite);
            }
            else
            {
                var entityClasses = this.FilterClasses;
                foreach (var entityClass in entityClasses)
                {
                    _environment.RemoveEntitiesWriteHandler(OnEnvironmentEntityWrite, entityClass.EntityType);
                }
            }
        }


        void OnEnvironmentEntityWrite(CMFObject sender, CMFObjectWriteArgs e)
        {
            this.Refresh();
        }

        public Domain FilterDomain
        {
            get
            {
                if (this.Environment == null)
                    return null;

                if (this.FilterDomainId == Guid.Empty)
                    return null;

                return this.Environment.GetEntity(this.FilterDomainId, ObjectDetailLevel.Summary) as Domain;
            }
        }
        
        public Guid FilterDomainId
        {
            get
            {
                if ((_filterDomainId == Guid.Empty) && (this.Environment != null))
                {
                    Domain root = this.Environment.Root;
                    _filterDomainId = root.Id;
                }

                return _filterDomainId;
            }
            set
            {
                if (this.FilterDomainId == value)
                    return;

                _filterDomainId = value;
                OnPropertyChanged("FilterDomainEID");

                // Refresh list of entities
                this.Refresh();
            }
        }

        /// <summary>
        /// Specifies how many levels of sub-domain to include
        /// </summary>
        public int FilterIncludeSubDomainLevels
        {
            get { return _filterIncludeSubDomainLevels; }
            set
            {
                if (_filterIncludeSubDomainLevels == value)
                    return;

                _filterIncludeSubDomainLevels = value;

                this.Refresh();
            }
        }

        /// <summary>
        /// Specifies how many levels of parent domain to include
        /// </summary>
        public int FilterIncludeParentDomainLevels
        {
            get { return this._filterIncludeParentDomainLevels; }
            set
            {
                if (this._filterIncludeParentDomainLevels == value)
                    return;

                this._filterIncludeParentDomainLevels = value;

                this.Refresh();
            }
        }


        /// <summary>
        /// Specifies the number of levels of sub-classes to include in the list. -1 means "all levels". 
        /// 0 means only entities of the specified class will be included
        /// </summary>
        public int FilterIncludeSubClassLevels
        {
            get { return _filterSubClassLevels; }
            set
            {
                if (_filterSubClassLevels == value)
                    return;

                _filterSubClassLevels = value;

                this.Refresh();
            }
        }

        /// <summary>
        /// Gets the classes included in the filter condition (accounting for sub-classes)
        /// </summary>
        public IList<Class> FilterClasses
        {
            get
            {
                if (this.FilterClass == null)
                    return new Class[0];

                if (this.FilterIncludeSubClassLevels == 0)
                    return new Class[1] { this.FilterClass };

                return this.FilterClass.GetSubclasses(this.FilterIncludeSubClassLevels, includeThisClass:true);    // GetSubClasses includes the root class
            }
        }


        public Class FilterClass
        {
            get
            {
                if ((this.Environment == null) || (String.IsNullOrEmpty(this.FilterClassName)))
                    return null;

                return this.Environment.Classes.GetItem(this.FilterDomainId, this.FilterClassName);
            }
            set { this.FilterClassName = (value != null) ? value.Name : ""; }
        }



        public string FilterClassName
        {
            get { return _filterClassName; }
            set
            {
                if (_filterClassName == value)
                    return;

                DetachEntityWriteHandlers();

                _filterClassName = value;
                OnPropertyChanged("FilterClassName");

                AttachEntityWriteHandlers();

                // Refresh list of entities
                this.Refresh();
            }
        }

        public Entity FilterReferencedEntity
        {
            get { return _filterReferencedEntity; }
            set
            {
                if (_filterReferencedEntity == value)
                    return;

                _filterReferencedEntity = value;
                OnPropertyChanged("FilterReferencedEntity");

                // Refresh list of entities
                this.Refresh();
            }
        }

        public IEntityFilterExpression FilterExpression
        {
            get { return _filterExpression; }
            set
            {
                if (_filterExpression == value)
                    return;

                _filterExpression = value;
                OnPropertyChanged("FilterExpression");

                // Refresh list of entities
                this.Refresh();
            }
        }

        private IList<Entity> _filterEntities;

        /// <summary>
        /// To specify a specific list of entities to display in the control, set 
        /// this property. To populate the entity list based on other criteria, set 
        /// this property to NULL.
        /// </summary>
        public IList<Entity> FilterEntities
        {
            private get { return _filterEntities; }
            set
            {
                if (_filterEntities == value)
                    return;

                _filterEntities = value;

                this.Refresh();
            }
        }


        private string _sortPropertyNames;
        public string SortPropertyNames
        {
            get { return _sortPropertyNames; }
            set
            {
                if (!SetSortPropertyNames(value))
                    return;

                // Clear cached sort arguments
                this._sortArguments = null;

                // Refresh list of entities
                this.Refresh();
            }
        }

        private bool SetSortPropertyNames(string value)
        {
            if (_sortPropertyNames == value)
                return false;

            _sortPropertyNames = value;
            OnPropertyChanged("SortPropertyNames");

            return true;
        }
        // TODO: Implement SortDirections property


        public EntityPropertySortArgumentCollection SortArguments
        {
            get
            {
                if (_sortArguments == null)
                {
                    var sortPropertiesString = this.SortPropertyNames;
                    if (!String.IsNullOrEmpty(sortPropertiesString))
                    {
                        var sortPropertyNames = sortPropertiesString.Split(',');
                        this._sortArguments = new EntityPropertySortArgumentCollection(sortPropertyNames.Length);

                        foreach (var propertyName in sortPropertyNames)
                        {
                            var property = this.Environment.Properties.GetItem(this.ActiveDomain.Id, propertyName);
                            this._sortArguments.Add(new EntityPropertySortArgument(property));
                        }
                    }
                }
                
                return _sortArguments;
            }
            set
            {
                if (_sortArguments == value)
                    return;

                if (value == null)
                {
                    this.SetSortPropertyNames("");
                }
                else
                {
                    this.SetSortPropertyNames(value.SortPropertyNames);
                }

                _sortArguments = value;
            }
        }

        /// <summary>
        /// Returns a list of the entities currently listed in the selector
        /// </summary>
        public ReadOnlyCollection<Entity> Entities
        {
            get
            {
                return new ReadOnlyCollection<Entity>(this._entities);
            }
        }

        public Entity SelectedEntity
        {
            get { return _selectedEntity; }
            set
            {
                if (_selectedEntity == value)
                    return;

                _selectedEntity = value;
                OnPropertyChanged("SelectedEntity");
                OnSelectedEntityChanged(new EventArgs());

                //YingZ: Added this code - it seems previously when we set the SelectedEntity we would rely on 
                //a Refresh being called sometimes later to set the actual listview's SelectedValue
                Entity selectedEntity = _selectedEntity;
                this.lstResults.SelectedValue = selectedEntity; // Attempt to apply selected value

                //TODO: Any error/ warning to be thrown here?
                // If previous step failed to find a match (i.e. the selected entity is not in the list) 
                // then clear the selection as it is no longer valid. 
                if (this.lstResults.SelectedValue == null)
                    this._selectedEntity = null;
            }
        }

        public void Refresh()
        {
            // STEP 1: Check state and abort if not possible to fetch a list of entities, or if 
            //         required parameters missing
                if (!this.IsInitialized)
                    return;

                CMFEnvironment environment = this.Environment;
                if ((environment == null) || (String.IsNullOrEmpty(this.FilterClassName) && this.FilterEntities == null))
                {
                    this.lstResults.ItemsSource = null;
                    return;
                }

            // STEP 2: If necessary references and filter values are set, fetch items from storage
                IList<Entity> items = null;

                if (this.FilterEntities == null)
                {
                    // OPTION 2a: Get matching entities using filter criteria (domain, class, expression etc)
                    if ((environment.System != null) && !String.IsNullOrEmpty(this.FilterClassName))
                    {
                        var domain = this.FilterDomain; // Defaults to root domain

                        Class itemClass;
                        if (environment.Classes.TryGetItem(domain.Id, this.FilterClassName, out itemClass))
                        {
                            items = environment.Entities.GetEntities(domain, itemClass, this.FilterIncludeSubDomainLevels, this.FilterIncludeParentDomainLevels, this.FilterIncludeSubClassLevels, this.FilterExpression, this.SortArguments);
                        }
                    }            
                }
                else
                {
                    // OPTION 2b: Use specified entities list
                    items = this.FilterEntities.ToArray();
                }


            // STEP 3: Display resulting items
                Entity selectedEntity = this.SelectedEntity;
                this.lstResults.ItemsSource = EntitySelectorEntityWrapper.GetEntityOptions(items, includeDefaultOption:false, defaultValue:null, defaultTitle:null, defaultDescription:null);

                this.lstResults.SelectedValue = selectedEntity; // Re-apply selected value after refresh

                // If previous step failed to find a match (i.e. the selected entity is not in the list) 
                // then clear the selection as it is no longer valid.
                if (this.lstResults.SelectedValue == null)
                    this.SelectedEntity = null;


            // STEP 4: Keep a list of entities being displayed in list
                this._entities = items;
        }



        private void lstResults_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //YingZ: Listbox.SelectionChanged event is fired when SelectedItem changes, it does not guarantee SelectedValue has been
            //set at the time of event firing. And since WPF Listbox does not provide a SelectedValueChanged event, we have to
            //use SelectedItem here. Otherwise our newly set-by-code-behind value will simply be overwritten by the old value held in SelectedValue
            this.SelectedEntity = lstResults.SelectedValue as Entity;
        }


        protected void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs args) 
        {
            if (this.PropertyChanged != null)
                this.PropertyChanged(this, args);
        }

        protected virtual void OnSelectedEntityChanged(EventArgs args)
        {
            if (this.SelectedEntityChanged != null)
                this.SelectedEntityChanged(this, args);
        }





        public bool EnvironmentDisposeOnClose
        {
            get { return this._environmentDisposeOnClose; }
            set { this._environmentDisposeOnClose = value; }
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return true; }
        }

        public bool CMFViewerClose(bool forceClose)
        {
            // STEP 1: Detach event listeners
                this.Environment = null;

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

        /// <summary>
        /// Gets the domain within which the results are constrained.
        /// </summary>
        public Domain ActiveDomain 
        { 
            get
            {
                return this.FilterDomain ?? this.Environment.Root;
            } 
        }
    }
}
