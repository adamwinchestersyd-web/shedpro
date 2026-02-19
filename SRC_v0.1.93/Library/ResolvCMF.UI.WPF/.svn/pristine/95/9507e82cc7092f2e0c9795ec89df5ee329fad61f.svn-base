using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.Extensions.System;

namespace Resolv.CMF.UI.WPF.Diagnostic
{
    public class EntitiesTreeViewItemModel : DomainLibraryTreeViewItemModel<Entity>
    {
        private Class _targetClass;
        private int _subClassLevels;

        private int _childrenSubClassLevels;
        private Class _childrenTargetClass;
        private INamedCMFObjectLibrary<Entity> _childrenLibrary;
        private Domain _childrenParentDomain;


        public EntitiesTreeViewItemModel(TreeViewItemModel parent, Domain parentDomain, Class targetClass, int subClassLevels = -1, string label = null) 
            : base(parent, parentDomain.Environment, label)
        {
            if (parentDomain == null)
                throw new ArgumentNullException("parentDomain");

            if (targetClass == null)
                throw new ArgumentNullException("targetClass");



            this.Library = parentDomain.Environment.Entities;
            this.TargetClass = targetClass;
            this.ParentDomain = parentDomain;
            this.SubClassLevels = subClassLevels;
        }

        protected int SubClassLevels
        {
            get { return this._subClassLevels; }
            set
            {
                if (this._subClassLevels == value)
                    return;

                var previousSubClassLevels = this._subClassLevels;
                this._subClassLevels = value;

                OnSubClassLevelsChanged(previousSubClassLevels, this._subClassLevels);
            }
        }


        public Class TargetClass
        {
            get { return _targetClass; }
            private set
            {
                if (_targetClass == value)
                    return;

                var previousTargetClass = _targetClass;
                _targetClass = value;

                OnTargetClassChanged(previousTargetClass, _targetClass);
            }
        }


        protected virtual void OnTargetClassChanged(Class oldTargetClass, Class currentTargetClass)
        {
            OnPropertyChanged("TargetClass");

            this.RefreshEnvironmentEventHandlers(this.Environment, oldTargetClass, this.Environment, currentTargetClass);

            RefreshChildren();
        }

        protected virtual void OnSubClassLevelsChanged(int oldSubClassLevels, int currentSubClassLevels)
        {
            OnPropertyChanged("SubClassLevels");

            RefreshChildren();
        }

        protected override void OnParentDomainChanged(Domain oldParentDomain, Domain parentDomain)
        {
            // STEP 1: RAISE property changed event
            OnPropertyChanged("ParentDomain");

            // STEP 2: Refresh Children
            RefreshChildren();

        }

        protected override void OnEnvironmentChanged(CMFEnvironment previousEnvironment, CMFEnvironment currentEnvironment)
        {
            // STEP 1: Subscribe/unsubscribe to events
                var targetClass = this.TargetClass;
                this.RefreshEnvironmentEventHandlers(previousEnvironment, targetClass, currentEnvironment, targetClass);

            // STEP 2: Call on base functionality (raise PropertyChanged event)
                base.OnEnvironmentChanged(previousEnvironment, currentEnvironment);
        }


        private void RefreshEnvironmentEventHandlers(CMFEnvironment previousEnvironment, Class previousClass, CMFEnvironment currentEnvironment, Class currentClass)
        {
            if (previousEnvironment != null)
            {
                previousEnvironment.RemoveEntitiesWriteHandler(OnEntitiesSave);
            }


            if (currentEnvironment != null && currentClass != null)
            {
                currentEnvironment.AddEntitiesWriteHandler(OnEntitiesSave, currentClass.EntityType);
            }
        }



        private void OnEntitiesSave(CMFObject sender, CMFObjectWriteArgs cmfObjectWriteArgs)
        {
            // This method is only called for entities that share the same EntityType
            this.RefreshChildren(forceRefresh:true);
        }


        protected void RefreshChildren(bool forceRefresh = false)
        {
            // STEP 1: ABORT if nothing to do
                if (this.TargetClass == null)
                    return;

                if (this.ParentDomain == null)
                    return;

                if (this.Library == null)
                    return;

                if (
                    !forceRefresh && 
                    (this.SubClassLevels == this._childrenSubClassLevels) &&
                    (this.TargetClass == this._childrenTargetClass) &&
                    (this.Library == this._childrenLibrary) && 
                    (this.ParentDomain == this._childrenParentDomain)
                    )
                {
                    return;
                }
                    
            // STEP 2: FLAG arguments used to populate children
                this._childrenLibrary = this.Library;
                this._childrenSubClassLevels = this.SubClassLevels;
                this._childrenTargetClass = this.TargetClass;
                this._childrenParentDomain = this.ParentDomain;

            // STEP 3: Get matching entities

                var entityLibrary = Converters.CastTo<EntityLibrary>(this.Library, ensureNonNull: true);
                var childEntities = entityLibrary.GetEntities(this._childrenParentDomain, this._childrenTargetClass,0, 0, this._childrenSubClassLevels);

                bool hasChildren = (childEntities != null && childEntities.Count > 0);
                this.InitChildren(hasChildren, false);  // Clears Children collection and sets HasChildren property

            // STEP 4: Populate Children collection (since establishing whether there are *any* children loads all children anyway)
                if (hasChildren)
                {
                    foreach (var entity in childEntities)
                    {
                        this.Children.Add(DoGetNewChildItemModel(entity));
                    }
                }

        }





        #region Overrides of DomainLibraryTreeViewItemModel<Entity>

        protected override TreeViewItemModel DoGetNewChildItemModel(Entity target)
        {
            return new SystemTreeViewModel.EntityTreeViewItemModel(this, target);
        }

        #endregion
    }
}
