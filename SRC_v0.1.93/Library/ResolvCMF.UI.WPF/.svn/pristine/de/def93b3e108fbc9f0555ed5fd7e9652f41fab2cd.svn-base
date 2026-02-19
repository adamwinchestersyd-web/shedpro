using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace Resolv.CMF.UI.WPF
{
    // TODO: Refactor this and EntitySelectorBasic, moving shared functionality into an EntitySelectorItemsControlController class. Code is almost 100% identical between these two controls

    public class EntitySelectorComboBox : ComboBox, ICMFViewer
    {
        private CMFEnvironment _environment;

        private bool _environmentDisposeOnClose;

        private int _filterIncludeSubDomainLevels;
        private Guid _filterDomainEID;

        private int _filterSubClassLevels;
        private string _filterClassName;

        private Entity _filterReferencedEntity;
        private Entity _selectedEntity;


        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        public event EventHandler SelectedEntityChanged;


        public EntitySelectorComboBox()
        {
            this._filterSubClassLevels = -1;
            this.DisplayMemberPath = "Title";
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

                if (this.FilterDomainEID == Guid.Empty)
                    return null;

                return this.Environment.GetEntity(this.FilterDomainEID, ObjectDetailLevel.Summary) as Domain;
            }
        }
        
        public Guid FilterDomainEID
        {
            get
            {
                if ((_filterDomainEID == Guid.Empty) && (this.Environment != null))
                {
                    Domain root = this.Environment.Root;
                    _filterDomainEID = root.Id;
                }

                return _filterDomainEID;
            }
            set
            {
                if (this.FilterDomainEID == value)
                    return;

                _filterDomainEID = value;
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

                return this.Environment.Classes.GetItem(this.FilterDomainEID, this.FilterClassName);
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
                this.SelectedValue = selectedEntity; // Attempt to apply selected value

                //TODO: Any error/ warning to be thrown here?
                // If previous step failed to find a match (i.e. the selected entity is not in the list) 
                // then clear the selection as it is no longer valid. 
                if (this.SelectedValue == null)
                    this._selectedEntity = null;
            }
        }

        public void Refresh()
        {
            // STEP 1: Check state and abort if not possible to fetch a list of entities, or if 
            //         required parameters missing
                if (!this.IsInitialized)
                    return;

                if ((this.Environment == null) || String.IsNullOrEmpty(this.FilterClassName))
                {
                    this.ItemsSource = null;
                    return;
                }

            // STEP 2: If necessary references and filter values are set, fetch items from storage
                IList<Entity> items = null;
                CMFEnvironment environment = this.Environment;
                if ((environment != null) && (environment.System != null) && !String.IsNullOrEmpty(this.FilterClassName))
                {
                    var sys = this.Environment.System;
                    var domain = this.FilterDomain; // Defaults to root domain

                    Class itemClass;
                    if (environment.Classes.TryGetItem(domain.Id, this.FilterClassName, out itemClass))
                    {
                        items = environment.Entities.GetEntities(environment.Root, itemClass, this.FilterIncludeSubClassLevels);
                    }
                }

            // STEP 3: Display resulting items
                Entity selectedEntity = this.SelectedEntity;
                this.ItemsSource = items;

                this.SelectedValue = selectedEntity; // Re-apply selected value after refresh

                // If previous step failed to find a match (i.e. the selected entity is not in the list) 
                // then clear the selection as it is no longer valid.
                if (this.SelectedValue == null)
                    this.SelectedEntity = null;
                    
        }

        protected override void OnSelectionChanged(SelectionChangedEventArgs e)
        {
            //YingZ (from EntitySelectorBasic): Listbox.SelectionChanged event is fired when SelectedItem changes, it does not guarantee SelectedValue has been
            //set at the time of event firing. And since WPF Listbox does not provide a SelectedValueChanged event, we have to
            //use SelectedItem here. Otherwise our newly set-by-code-behind value will simply be overwritten by the old value held in SelectedValue

            // STEP 1: RAISE SelectedEntityChanged event
            this.SelectedEntity = this.SelectedItem as Entity;

            // STEP 2: Call base functionality
            base.OnSelectionChanged(e);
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
    }
}
