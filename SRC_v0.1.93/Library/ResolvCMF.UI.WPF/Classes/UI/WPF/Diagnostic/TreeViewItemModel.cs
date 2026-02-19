using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Resolv.CMF.UI.WPF.Diagnostic
{
    /// <summary>
    /// Base class for hierarchial models
    /// </summary>
    public class TreeViewItemModel : INotifyPropertyChanged, IDisposable
    {
        protected static readonly TreeViewItemModel DummyChildTreeViewItem = new TreeViewItemModel();

        private bool _isExpanded;
        private bool _isSelected;

        private bool _hasChildren;
        private bool _childrenToLoad;

        private object _header;

        private TreeViewItemModel _parent;

        protected bool IsDisposed;


        protected TreeViewItemModel(TreeViewItemModel parent, bool hasChildren, bool lazyLoadChildren) 
            : this(parent)
        {
            this.InitChildren(hasChildren, lazyLoadChildren);
        }

        protected TreeViewItemModel(TreeViewItemModel parent)
        {
            this.Parent = parent;
            this.Children = new ObservableCollection<TreeViewItemModel>();
        }

        // This is used to create the DummyChild instance.
        private TreeViewItemModel()
        {
        }


        protected void InitChildren(bool hasChildren, bool lazyLoadChildren)
        {
            this.HasChildren = hasChildren;

            this.Children.Clear();

            if (lazyLoadChildren && this.HasChildren)
            {
                this.ChildrenToLoad = true;
                this.Children.Add(DummyChildTreeViewItem); // Populate the child collection with at least one node
            } else
            {
                this.ChildrenToLoad = false;
            }      
        }

        public bool HasChildren
        {
            get { return _hasChildren; }
            protected set
            {
                if (_hasChildren == value)
                    return;

                _hasChildren = value;

                OnPropertyChanged("HasChildren");
            }
        }

        /// <summary>
        /// Returns TRUE if the children collection is flagged for lazy-loading
        /// </summary>
        public bool ChildrenToLoad
        {
            get { return _childrenToLoad; }
            protected set
            {
                if (_childrenToLoad == value)
                    return;

                _childrenToLoad = value;

                OnPropertyChanged("ChildrenToLoad");
            }
        }


        public virtual object Header
        {
            get { return _header; }
            set
            {
                if (_header == value)
                    return;

                _header = value;

                this.OnPropertyChanged("Header");
            }
        }


        public TreeViewItemModel Parent
        {
            get { return _parent; }
            set
            {
                if (value != _parent)
                {
                    _parent = value;
                    this.OnPropertyChanged("Parent");
                }
            }
        }

        /// <summary>
        /// Gets/sets whether the TreeViewItem 
        /// associated with this object is expanded.
        /// </summary>
        public bool IsExpanded
        {
            get { return _isExpanded; }
            set
            {
                if (value != _isExpanded)
                {
                    _isExpanded = value;
                    this.OnPropertyChanged("IsExpanded");
                }

                // Expand all the way up to the root.
                if (_isExpanded && _parent != null)
                    _parent.IsExpanded = true;

                // Lazy load children if necessary
                if (this.ChildrenToLoad && this.IsExpanded)
                {
                    // Fill children collection
                    this.FillChildren();
                }
            }
        }

        /// <summary>
        /// Gets/sets whether the TreeViewItem 
        /// associated with this object is selected.
        /// </summary>
        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                if (value != _isSelected)
                {
                    _isSelected = value;
                    this.OnPropertyChanged("IsSelected");
                }
            }
        }


        public ObservableCollection<TreeViewItemModel> Children { get; protected set; }


        protected void FillChildren()
        {
            if (!this.ChildrenToLoad) 
                return;

            // Ensure dummy item (used to ensure treeview shows node as expandable) has been removed.
            this.Children.Remove(DummyChildTreeViewItem);

            // Fill children collection
            this.DoFillChildren();

            // FLAG: Children loaded
            this.ChildrenToLoad = false;
        }

        /// <summary>
        /// Lazy "loads" children
        /// </summary>
        protected virtual void DoFillChildren()
        {
        }

        #region INotifyPropertyChanged Implementation

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        protected void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, e);
        }

        #endregion // INotifyPropertyChanged Implementation


        #region IDisposable and Finalizer

        public void Dispose()
        {
            this.Dispose(true);

            // This object will be cleaned up by the Dispose method. 
            // Therefore, GC.SupressFinalize will be called to 
            // take this object off the finalization queue 
            // and prevent finalization code for this object 
            // from executing a second time.
            GC.SuppressFinalize(this);
        }

        protected void Dispose(bool disposing)
        {
            if (this.IsDisposed)
                return;

            // Dispose this node
            this.DoDispose(disposing);

            // Recurse into child nodes
            if (this.Children != null)
            {
                foreach (var child in this.Children)
                {
                    child.Dispose(disposing);
                }
            }
            this.Children = null;

            this.IsDisposed = true;
        }


        // DoDispose(bool disposing) executes in two distinct scenarios. 
        // If disposing equals true, the method has been called directly 
        // or indirectly by a user's code. Managed and unmanaged resources 
        // can be disposed. 
        // If disposing equals false, the method has been called by the 
        // runtime from inside the finalizer and you should not reference 
        // other objects. Only unmanaged resources can be disposed. 
        protected virtual void DoDispose(bool disposing)
        {
            // Default Implementation: Do nothing
        }

        ~TreeViewItemModel()
        {
            this.Dispose(false);
        }

        #endregion // IDisposable and Finalizer


    }
}
