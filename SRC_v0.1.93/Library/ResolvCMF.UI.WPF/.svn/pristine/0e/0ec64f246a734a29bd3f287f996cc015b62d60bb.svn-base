using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.WPF.MVVM;

namespace Resolv.CMF.MVVM.ViewModels.AccessControl
{
    public class AclEntryViewModel : ViewModel<AclEntry>
    {
        #region Field Declarations

        private CheckableObservableCollection<AclPath> _paths;

        #endregion


        public AclEntryViewModel(AclEntry aclEntry) 
            : base(aclEntry)
        {
        }


        public Acl Acl
        {
            get { return (this.ModelNative != null) ? this.ModelNative.Acl : null; }
        }


        public Entity Subject
        {
            get { return this.ModelNative != null ? this.ModelNative.Subject : null; }
        }

        public string SubjectLabel
        {
            get { return this.ModelNative != null ? this.ModelNative.SubjectLabel : ""; }
        }


        public IList<Permission> PermissionsGranted
        {
            get
            {
                return this.ModelNative != null ? this.ModelNative.PermissionsGranted : null;
            }
        }

        public IList<Permission> PermissionsDenied
        {
            get
            {
                return this.ModelNative != null ? this.ModelNative.PermissionsDenied : null;
            }
        }


        /// <summary>
        ///  Cannot change paths after entry is saved
        /// </summary>
        public bool PathsIsEditable
        {
            get { return !this.ModelNative.IsExisting; }
        }

       

        public CheckableObservableCollection<AclPath> Paths
        {
            get { return _paths; }
            private set
            {
                if (_paths == value)
                    return;

                if (_paths != null)
                {
                    _paths.CheckedValues.CollectionChanged -= OnPathsCheckedItemsCollectionChanged;
                }

                _paths = value;

                if (_paths != null)
                {
                    _paths.CheckedValues.CollectionChanged += OnPathsCheckedItemsCollectionChanged;    
                }

                OnPropertyChanged("Paths");
            }
        }

        public string PathLabels
        {
            get { return this.ModelNative != null ? this.ModelNative.PathLabels : ""; }
        }




        #region Event Handlers

        void OnPathsCheckedItemsCollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            // Refresh pathIds
            int pathIds = 0;
            foreach (var item in this.Paths.CheckedValues)
            {
                pathIds |= item.Id;
            }

            this.ModelNative.PathIds = pathIds;
        }

        protected override void OnModelPropertyChanged(System.ComponentModel.PropertyChangedEventArgs e)
        {
            // STEP 1: Call on base functionality
                base.OnModelPropertyChanged(e);

            // STEP 2: Carry out actions on change of interesting properties
                switch (e.PropertyName)
                {
                    case "PathIds":
                        ReconcilePaths();
                        break;

                    case "Subject":
                        OnPropertyChanged("Subject");
                        OnPropertyChanged("SubjectLabel");
                        break;

                    case "PermissionsGranted":
                        OnPropertyChanged("PermissionsGranted");
                        break;

                    case "PermissionsDenied":
                        OnPropertyChanged("PermissionsDenied");
                        break;
                }
        }

        #endregion // Event Handlers


        #region ViewModel Implementation

        public override string[] ViewModelPropertyNames
        {
            get { return new[] { "Paths", "" }; }
        }

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            switch (propertyName)
            {
                case "Paths":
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

        #endregion // ViewModel Implementation


        protected override void OnModelSet(AclEntry model)
        {
            base.OnModelSet(model);

            // Refresh binding-wrapper properties
            RefreshPaths();
        }



        /// <summary>
        /// Refresh paths available/selected using AclEntry data
        /// </summary>
        private void RefreshPaths()
        {
            if (this.Acl == null)
            {
                this.Paths = null;
                return;
            }

            var pathsAvailable = this.Acl.EntryPathsSupported;
            int pathIds = (this.ModelNative != null) ? this.ModelNative.PathIds : 0;

            CheckableObservableCollection<AclPath> pathsSelected = new CheckableObservableCollection<AclPath>();
            foreach (var path in pathsAvailable)
            {
                pathsSelected.Add(
                    item: path,
                    label: path.LabelDown,
                    isChecked: ((path.Id & pathIds) == path.Id)
                );
            }

            this.Paths = pathsSelected;
        }

        private void ReconcilePaths()
        {
            if (this.ModelNative == null)
                return;

            int pathIds = this.ModelNative.PathIds;
            foreach (var pathItem in this.Paths)
            {
                pathItem.IsChecked = pathItem.Value.IsSetInMask(pathIds);
            }
        }


    }
}
