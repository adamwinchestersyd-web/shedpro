using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;

namespace Resolv.CMF.UI.WPF.Diagnostic
{
        public abstract class DomainLibraryTreeViewItemModelBase : CMFTreeViewItemModel
        {
            private string _label;

            protected DomainLibraryTreeViewItemModelBase(TreeViewItemModel parent, CMFEnvironment environment, string label)
                : base(parent, environment)
            {
                this.Label = label;
            }

            public string Label
            {
                get { return _label; }
                set
                {
                    if (_label == value)
                        return;

                    var syncHeader = this.Header == null || this.Header.Equals(_label);

                    _label = value;

                    OnPropertyChanged("Label");

                    if (syncHeader)
                    {
                        this.Header = value;
                    }
                }
            }


        }

        /// <summary>
        /// Base class for a node representing a domain's segment of a library
        /// </summary>
        /// <typeparam name="TCmfObject"></typeparam>
        public abstract class DomainLibraryTreeViewItemModel<TCmfObject>
            : DomainLibraryTreeViewItemModelBase
            where TCmfObject : NamedCMFObject
        {
            
            private Domain _parentDomain;
            private INamedCMFObjectLibrary<TCmfObject> _library;


            #region Constructors

            protected DomainLibraryTreeViewItemModel(TreeViewItemModel parent, CMFEnvironment environment, string label) 
                : base(parent, environment, label)
            {
            }

            protected DomainLibraryTreeViewItemModel(TreeViewItemModel parent, INamedCMFObjectLibrary<TCmfObject> library, Domain parentDomain, string label)
                : this(parent, parentDomain.Environment, label)
            {
                if (library == null)
                    throw new ArgumentNullException("library");

                if (parentDomain == null)
                    throw new ArgumentNullException("parentDomain");

                this.Library = library;

                this.ParentDomain = parentDomain;
            }

            #endregion Constructors


            public INamedCMFObjectLibrary<TCmfObject> Library
            {
                get { return _library; }
                protected set
                {
                    if (_library == value)
                        return;

                    _library = value;

                    if (String.IsNullOrEmpty(this.Label))
                    {
                        this.Label = this.Library.GetType().Name;
                    }
                }
            }


            public Domain ParentDomain
            {
                get { return _parentDomain; }
                protected set
                {
                    // STEP 1: Update reference
                    var oldParentDomain = this._parentDomain;
                    this._parentDomain = value;

                    // STEP 3: Perform custom actions
                    this.OnParentDomainChanged(oldParentDomain, this._parentDomain);

                }
            }

            protected virtual void OnParentDomainChanged(Domain oldParentDomain, Domain parentDomain)
            {
                // STEP 1: RAISE property changed event
                    OnPropertyChanged("ParentDomain");

                // STEP 2: Refresh Children
                    var childObjects = this.Library.GetItems(targetDomain:this.ParentDomain, parentDomainLevels:0, subDomainLevels:0);

                    bool hasChildren = (childObjects != null && childObjects.Count > 0);

                    this.InitChildren(hasChildren, false);  // Clears Children collection and sets HasChildren property

                    // Populate Children collection (since establishing whether there are *any* children loads all children anyway)
                    if (hasChildren)
                    {
                        foreach (var childObject in childObjects)
                        {
                            this.Children.Add(DoGetNewChildItemModel(childObject));
                        }                        
                    }
            }


            protected abstract TreeViewItemModel DoGetNewChildItemModel(TCmfObject target);


            protected virtual bool DoGetHasChildren()
            {
                return this.Children.Count > 0;
            }




        }
}
