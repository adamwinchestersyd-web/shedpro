using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;

namespace ForeSite.Designer.Drawing
{
    /// <summary>
    /// Sorted collection of dimension tiers
    /// </summary>
    public sealed class DimensionTierCollection : IList<DimensionTier>
    {
        #region Field Declarations


        private bool _layoutIsValid;

        private bool _itemsAreSorted;
        private readonly List<DimensionTier> _items = new List<DimensionTier>();

        #endregion // Field Declarations



        public DimensionTierCollection(AnnotationCollection parent, DrawingAxis drawingAxis)
        {
            this.Parent = parent;
            this.DrawingAxis = drawingAxis;
        }




        #region Public Members

        public DrawingController DrawingController
        {
            get { return this.Parent != null ? this.Parent.DrawingController : null; }
        }

        public DrawingAxis DrawingAxis
        {
            get;
            private set;
        }

        public AnnotationCollection Parent { get; private set; }

        public void EnsureSorted()
        {
            if (this._itemsAreSorted) 
                return;

            this._items.Sort(new DimensionTierComparer());
            this._itemsAreSorted = true;
        }

        /// <summary>
        /// Flags cached data as invalid
        /// </summary>
        internal void FlagLayoutInvalid()
        {
            this._itemsAreSorted = false;
            _layoutIsValid = false;
            this.Parent.FlagLayoutInvalid();
        }


        public double Thickness { get; private set; }
        public double End1DrawingCoordinate { get; private set; }
        public double End2DrawingCoordinate { get; private set; }

        #endregion // Public Members


        #region Implementation of IEnumerable

        public IEnumerator<DimensionTier> GetEnumerator()
        {
            this.EnsureSorted();

            foreach (var item in this._items)
            {
                yield return item;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion


        #region Implementation of ICollection<DimensionTier>

        public void Add(DimensionTier item)
        {
            this._items.Add(item);
            this._itemsAreSorted = false;       // FLAG: Unsorted
        }

        public void Clear()
        {
            this._items.Clear();
        }

        public bool Contains(DimensionTier item)
        {
            return this._items.Contains(item);
        }

        public void CopyTo(DimensionTier[] array, int arrayIndex)
        {
            this._items.CopyTo(array, arrayIndex);
        }

        public bool Remove(DimensionTier item)
        {
            return this._items.Remove(item);
            // Operation does not affect sorted status
        }

        public int Count
        {
            get { return this._items.Count; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        #endregion


        #region Implementation of IList<DimensionTier>

        public int IndexOf(DimensionTier item)
        {
            return this._items.IndexOf(item);
        }

        public void Insert(int index, DimensionTier item)
        {
            this._items.Insert(index, item);
            this._itemsAreSorted = false;       // FLAG: Unsorted
        }

        public void RemoveAt(int index)
        {
            this._items.RemoveAt(index);
            // change does not affect sorted status
        }

        public DimensionTier this[int index]
        {
            get { return this._items[index]; }
            set 
            {
                this._items[index] = value;
                this._itemsAreSorted = false;   // FLAG: Unsorted
            }
        }

        #endregion



        #region Private Types

        private class DimensionTierComparer : IComparer<DimensionTier>
        {
            #region Implementation of IComparer<in DimensionTier>

            public int Compare(DimensionTier x, DimensionTier y)
            {
                if (x.Weight < y.Weight)
                    return -1;

                if (x.Weight > y.Weight)
                    return 1;

                // Weights are equal. Return order based on string name (so that order will always be predictable)
                return String.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
            }

            #endregion
        }

        #endregion // Private Types
    }
}
