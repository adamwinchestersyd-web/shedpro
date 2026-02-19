using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resolv.Extensions.System.Collections
{
    #region Supporting Types

    public enum UniqueListDuplicateAction : int
    {
        /// <summary>
        /// An exception will be raised on any attempt to add a new item to the collection 
        /// with the same value as an existing item. This is the default mode.
        /// </summary>
        RaiseException = 1,

        // TODO: Implement this mode if it's needed at some point ...
        //       it would require some careful checking of indexes when removing existing items

        /// <summary>
        /// If an attempt is made to insert of append a duplicate item, the existing 
        /// item will be removed from the list in order to allow addition of the new 
        /// item (which may change the order of unique items in the list)
        /// </summary>
        //RemoveExisting = 2,

        /// <summary>
        /// If an attempt is made to insert or append a duplicate item, the new item will 
        /// not be added and the existing item will be untouched
        /// </summary>
        BlockAddition = 3
    }

    #endregion // Supporting Types


    /// <summary>
    /// Provides an ordered collection that will only accept unique values. Uniqueness is 
    /// ensured by a hashed index of values, which is built automatically (whenever 
    /// needed) provided that the number of items in the list is large enough to benefit 
    /// from it. .IndexOf() and .Contains() are also sped up by the index.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class UniqueList<T> : Collection<T>
    {
        private const int C_DEFAULT_IndexItemsThreshold = 5;

        public static readonly int DefaultIndexItemsThreshold = C_DEFAULT_IndexItemsThreshold;


        private Dictionary<T, int> _index;
        private int _indexItemsThreshold;
        private UniqueListDuplicateAction _actionOnDuplicateItem;


        #region Constructors

        public UniqueList(UniqueListDuplicateAction actionOnDuplicateItem, int indexItemsThreshold = C_DEFAULT_IndexItemsThreshold)
        {
            this.IndexItemsThreshold = indexItemsThreshold;
            this.ActionOnDuplicateItem = actionOnDuplicateItem;
        }


        public UniqueList() 
            : this(UniqueListDuplicateAction.RaiseException)
        {
        }


        public UniqueList(IEnumerable<T> items, UniqueListDuplicateAction actionOnDuplicateItem = UniqueListDuplicateAction.RaiseException, int indexItemsThreshold = C_DEFAULT_IndexItemsThreshold)
            : this(actionOnDuplicateItem, indexItemsThreshold)
        {
            if (items == null)
            {
                return;
            }

            foreach (T item in items)
            {
                this.Add(item);
            }
        }

        #endregion // Constructors


        #region Configuration Options

        /// <summary>
        /// Specifies a point at which an internal index will be built in order to 
        /// perform .Contains(...) lookups, and to ensure uniqueness of the list. 
        /// If there are fewer items in the list than this threshold then an 
        /// index will not be automatically built.
        /// </summary>
        public int IndexItemsThreshold
        {
            get => _indexItemsThreshold;
            set
            {
                _indexItemsThreshold = Math.Max(value, 0);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public UniqueListDuplicateAction ActionOnDuplicateItem
        {
            get { return this._actionOnDuplicateItem; }
            set
            {
                switch (value)
                {
                    case UniqueListDuplicateAction.RaiseException:
                    case UniqueListDuplicateAction.BlockAddition:
                        this._actionOnDuplicateItem = value;
                        return;

                    default:
                        throw new ArgumentException("ActionOnDuplicateItem must be a valid UniqueListDuplicateAction value (e.g. RaiseException or BlockAddition)", nameof(this.ActionOnDuplicateItem));
                }
            }
        }

        #endregion // Configuration Options


        #region Value Lookup Methods


        public new int IndexOf(T item)
        {
            // NOTE: While this method hides the inherited .IndexOf() method, it performs 
            //       the same action (but in a more efficient way), so it is safe to hide.

            // Don't trigger a build of the index until there are a worthwhile number of 
            // items. Hashed lookups begin to outperform iterating over a list quite 
            // quickly.
            if (!this.IndexIsPopulated && this.Count < this.IndexItemsThreshold)
            {
                return base.IndexOf(item);
            }

            // Consult the index in order to perform the operation (building an index 
            // if necessary)
            int result;
            return (this.Index.TryGetValue(item, out result)) ? result : -1;
        }

        public new bool Contains(T item)
        {
            // NOTE: While this method hides the inherited .Contains() method, it performs 
            //       the same action (but in a more efficient way), so it is safe to hide.

            // Don't trigger a build of the index until there are a worthwhile number of 
            // items. Hashed lookups begin to outperform iterating over a list quite 
            // quickly.
            if (!this.IndexIsPopulated && this.Count < this.IndexItemsThreshold)
            {
                return base.Contains(item);
            }

            // Consult the index in order to perform the operation (building an index 
            // if necessary)
            return this.Index.ContainsKey(item);
        }


        #endregion // Value Lookup Methods


        protected override void SetItem(int index, T item)
        {
            if (!this.DoValidateNewItem(index, item, isInsert: false))
            {
                return;
            }

            base.SetItem(index, item);

            this.DoUpdateIndexOnNewItem(index, item);
        }


        protected override void InsertItem(int index, T item)
        {
            if (!this.DoValidateNewItem(index, item, isInsert: true))
            {
                return;
            }

            base.InsertItem(index, item);

            this.DoUpdateIndexOnNewItem(index, item);
        }


        protected override void RemoveItem(int index)
        {
            base.RemoveItem(index);
            this.DoInvalidateIndex();
        }



        private bool DoValidateNewItem(int index, T item, bool isInsert)
        {
            int existingItemIndex = this.IndexOf(item);
            if (existingItemIndex == -1)
            {
                // RETURN: OK to Proceed
                return true;
            }

            if ((existingItemIndex == index) && !isInsert)
            {
                // RETURN: Cancel operation silently (a caller is trying to put the same 
                //         value back in the same place, so we can ignore that)
                return false;
            }

            // There is a conflict. Decide what to do
            switch (this.ActionOnDuplicateItem)
            {
                case UniqueListDuplicateAction.BlockAddition:
                    return false;

                //case UniqueListDuplicateAction.RaiseException:
                default:
                    throw new InvalidOperationException(
                        String.Format(
                            "Cannot add the item {0} to the UniqueList at position {1} because that value already exists at position {2}",
                            index,
                            existingItemIndex
                        )
                    );
            }

        }


        private void DoUpdateIndexOnNewItem(int index, T item)
        {
            if (index == (this.Count - 1))
            {
                // An item has been added to the end of the list. It is safe to append to the current 
                // index rather than re-building (since no other indexed items will have changed).
                if (this.IndexIsPopulated || this.Count >= this.IndexItemsThreshold)
                {
                    // Either the index has been created below the threshold manually (in which 
                    // case we should ensure it is current), or we are above the threshold and 
                    // should maintain an index in order to speed up lookups. If the index is 
                    // not currently populated, one will be created via the call to the Index 
                    // property getter.

                    this.Index.Add(item, index);
                }
            } else
            {
                // An item was overwritten or inserted, which will cause the index of list 
                // positions to be stale.
                this.DoInvalidateIndex();
            }
        }









        #region Index Maintenance

        /// <summary>
        /// Build the unique values index if it is not already built. 
        /// <para>This method bypasses the Items threshold used for automatic index population. 
        /// Normally it is not necessary to call this method, but if an index may benefit an 
        /// established list (after populating) in order to perform a large number of lookups, 
        /// then it may make sense to set the threshold as normal, and manually call this 
        /// method before performing the large number of lookups.
        /// </para>
        /// </summary>
        public void EnsureIndex()
        {
            var dummy = this.Index;
        }


        protected bool IndexIsPopulated
        {
            get { return this._index != null; }
        }

        protected Dictionary<T, int> Index
        {
            get { return this._index ?? (this._index = this.DoBuildIndex()); }
        }

        protected Dictionary<T, int> DoBuildIndex()
        {
            Dictionary<T, int> result = new Dictionary<T, int>(this.Count + 5);

            for (int i = 0; i < this.Count; i++)
            {
                T item = this[i];
                result.Add(item, i);
            }

            return result;
        }

        protected void DoInvalidateIndex()
        {
            this._index = null;
        }

        #endregion // Index Maintenance
    }
}
