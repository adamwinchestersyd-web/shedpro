using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.UI.WPF.Diagnostic
{
    /// <summary>
    /// Base class for Tree View Item Models that use data from a CMF Environment
    /// </summary>
    public abstract class CMFTreeViewItemModel : TreeViewItemModel
    {
        //private bool _enforcePermissions;
        private CMFEnvironment _environment;


        #region Constructors

        protected CMFTreeViewItemModel(TreeViewItemModel parent, CMFEnvironment environment) 
            : base(parent)
        {
            this.Environment = environment;
            //this.EnforcePermissions = enforcePermissions;
        }

        protected CMFTreeViewItemModel(TreeViewItemModel parent, CMFEnvironment environment, bool hasChildren, bool lazyLoadChildren)
            : base(parent, hasChildren, lazyLoadChildren)
        {
            this.Environment = environment;
            //this.EnforcePermissions = enforcePermissions;
        }

        #endregion // Constructors


        #region Public Properties

        //public bool EnforcePermissions
        //{
        //    get { return _enforcePermissions; }
        //    set
        //    {
        //        if (_enforcePermissions == value)
        //            return;

        //        _enforcePermissions = value;

        //        OnEnforcePermissionsChanged();
        //    }
        //}


        public CMFEnvironment Environment
        {
            get { return _environment; }
            set
            {
                if (_environment == value)
                    return;

                var oldEnvironment = _environment;
                _environment = value;

                OnEnvironmentChanged(oldEnvironment, _environment);
            }
        }

        #endregion // Public Properties





        protected virtual void OnEnforcePermissionsChanged()
        {
            this.OnPropertyChanged("EnforcePermissions");
        }

        protected virtual void OnEnvironmentChanged(CMFEnvironment previousEnvironment, CMFEnvironment currentEnvironment)
        {
            this.OnPropertyChanged("Environment");
        }

    }
}
