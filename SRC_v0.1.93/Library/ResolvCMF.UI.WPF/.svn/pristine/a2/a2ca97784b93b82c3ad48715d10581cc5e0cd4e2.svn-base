using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Windows.Data;
using Resolv.CMF.AccessControl;
using Resolv.Extensions.System;
using Resolv.WPF.MVVM;

namespace Resolv.CMF.MVVM.ViewModels.AccessControl
{
    public class AclViewModelEntriesCollection : CMFUnorderedCollectionViewModel<AclEntry, AclEntryViewModel>
    {
        public AclViewModelEntriesCollection(INotifyUnorderedCollectionChanged sourceCollection) 
            : base(sourceCollection)
        {
            
        }

        #region Overrides of CMFUnorderedCollectionViewModel<AclEntry,AclEntryViewModel>

        protected override AclEntryViewModel NewItemViewModel(AclEntry modelItem)
        {
            return new AclEntryViewModel(modelItem);
        }

        #endregion
    }


    public class AclViewModel : ViewModel<Acl>
    {
        private const string PROPERTYNAME_Entries = "Entries";
        private const string PROPERTYNAME_InheritedPaths = "InheritedPaths";

        #region Field Declarations

        private AclViewModelEntriesCollection _entries;
        private CheckableObservableCollection<AclPath> _inheritedPaths;
        
        #endregion


        public AclViewModel(Acl acl) 
            : base(acl)
        {
        }

        protected override void OnModelSet(Acl model)
        {
            // STEP 1: Call on base functionality
                base.OnModelSet(model);

            // STEP 2: Refresh binding-wrapper properties
                // 2a) ACL Entries
                    this.Entries = (this.ModelNative != null)
                        ? new AclViewModelEntriesCollection(this.ModelNative.Entries)
                        : null;

                // 2b) Inherited Paths
                    RefreshInheritedPaths();
        }


        
        #region Public Properties (ModelView Properties)

        /*
         * These properties are used to supply values to data bound fields
         */

        public override string[] ViewModelPropertyNames
        {
            get { return new string[] { PROPERTYNAME_InheritedPaths, PROPERTYNAME_Entries }; }
        }


        public AclViewModelEntriesCollection Entries
        {
            get { return _entries; }
            protected set
            {
                if (_entries == value)
                    return;

                _entries = value;

                OnPropertyChanged(PROPERTYNAME_Entries);
            }
        }

        // public ObservableCollection<AclEntryViewModel> Entries { get; protected set; }

        // Typical property pattern
        //public string OpeningWidth
        //{
        //    get { return GetPropertyDisplayValue(_openingWidthDisplay, this.Tool.OpeningWidth.ToString("N0", this.Culture)); }
        //    set { AssignPropertyValue("OpeningWidth", value, ref _openingWidthDisplay, this.OpeningWidth); }
        //}

        #endregion


        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            switch (propertyName)
            {
                case PROPERTYNAME_Entries:
                    propertyIsValid = true;
                    return true;

                case PROPERTYNAME_InheritedPaths:
                    propertyIsValid = true;
                    return true;

                default:
                    propertyIsValid = false;
                    return false;
            }
        }


        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            return false;
        }



        protected override void OnModelPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e)
        {
            // STEP 1: Call on base functionality
                base.OnModelPropertyChanged(e);

            // STEP 2: Carry out actions on change of interesting properties
                switch (e.PropertyName)
                {
                    case PROPERTYNAME_InheritedPaths:
                        ReconcileInheritedPaths();
                        break;

                    case PROPERTYNAME_Entries:
                        this.Entries = (this.ModelNative.Entries != null) 
                            ? new AclViewModelEntriesCollection(this.ModelNative.Entries)
                            : null;                    
                        break;

                    default:
                        // Ignore other properties
                        return;
                }
        }



        #region InheritedPaths Binding Support

        public CheckableObservableCollection<AclPath> InheritedPaths
        {
            get { return _inheritedPaths; }
            private set
            {
                if (_inheritedPaths == value)
                    return;

                if (_inheritedPaths != null)
                {
                    _inheritedPaths.CheckedValues.CollectionChanged -= OnInheritedPathsCheckedItemsCollectionChanged;
                }

                _inheritedPaths = value;

                if (_inheritedPaths != null)
                {
                    _inheritedPaths.CheckedValues.CollectionChanged += OnInheritedPathsCheckedItemsCollectionChanged;
                }

                OnPropertyChanged("InheritedPaths");
            }
        }


        private void OnInheritedPathsCheckedItemsCollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            // Refresh pathIds
            int pathIds = 0;
            foreach (var item in this.InheritedPaths.CheckedValues)
            {
                pathIds |= item.Id;
            }

            this.ModelNative.InheritedPathIds = pathIds;
        }


        /// <summary>
        /// Refresh paths available/selected using AclEntry data
        /// </summary>
        private void RefreshInheritedPaths()
        {
            if (this.ModelNative == null)
            {
                this.InheritedPaths = null;
                return;
            }

            var pathsAvailable = this.ModelNative.ParentPathsSupported;
            int pathIds = (this.ModelNative != null) ? this.ModelNative.InheritedPathIds : 0;

            var pathsSelected = new CheckableObservableCollection<AclPath>();
            foreach (var path in pathsAvailable)
            {
                pathsSelected.Add(
                    item: path,
                    label: path.LabelUp,
                    isChecked: ((path.Id & pathIds) == path.Id)
                );
            }

            this.InheritedPaths = pathsSelected;
        }

        private void ReconcileInheritedPaths()
        {
            if (this.ModelNative == null)
                return;

            int pathIds = this.ModelNative.InheritedPathIds;
            foreach (var pathItem in this.InheritedPaths)
            {
                pathItem.IsChecked = pathItem.Value.IsSetInMask(pathIds);
            }
        }

        #endregion // InheritedPaths Binding Support

    }
}
