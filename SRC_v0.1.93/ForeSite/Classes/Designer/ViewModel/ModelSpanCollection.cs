using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;

namespace ForeSite.Designer.ViewModel
{
    /// <summary>
    /// A sorted collection of model spans, with methods for manipulation / transformation.
    /// </summary>
    public class ModelSpanCollection : IList<ModelSpan>
    {
        private readonly List<ModelSpan> _items;
        private bool _isSorted = false;
        private ModelAxis _axis;

        private double _max;
        private bool _maxIsSet;

        private double _min;
        private bool _minIsSet;

        #region Constructors

        public ModelSpanCollection(ModelAxis axis)
        {
            ModelSpan.ValidateAxis(axis);
            this._axis = axis;
            this._items = new List<ModelSpan>();
        }

        public ModelSpanCollection(ModelAxis axis, int initialCapacity)
        {
            ModelSpan.ValidateAxis(axis);
            this._axis = axis;
            this._items = new List<ModelSpan>(initialCapacity);
        }

        public ModelSpanCollection(ModelSpan item0)
            : this(item0.Axis)
        {
            _items.Add(item0);
        }

        public ModelSpanCollection(ModelAxis axis, double coordinate1, double coordinate2)
            : this(new ModelSpan(axis, coordinate1, coordinate2))
        {
        }

        public ModelSpanCollection(ModelAxis axis, IEnumerable<ModelSpan> items) 
            : this(axis)
        {
            foreach (ModelSpan item in items)
            {
                this._items.Add(item);
            }

            // isSorted will be in default "false" state
        }

        /// <summary>
        /// Instantiate a new ModelSpanCollection based on an existing collection. Note 
        /// that this constructor offers slightly improved performance over using 
        /// IEnumerable due to the lack of a need to perform a sort after copying items.
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="items"></param>
        private ModelSpanCollection(ModelAxis axis, ModelSpanCollection items) 
            : this(axis)
        {
            foreach (ModelSpan item in items)      // Source collection will be sorted due to call to GetEnumerator
            {
                this._items.Add(item);
            }

            // We have copied a pre-sorted collection exactly. We are also sorted!
            this._isSorted = true;
        }

        /// <summary>
        /// Instantiate a new ModelSpanCollection based on an existing collection. Note 
        /// that this constructor offers slightly improved performance over using 
        /// IEnumerable due to the lack of a need to perform a sort after copying items.
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="items"></param>
        private ModelSpanCollection(ModelAxis axis, ModelSpanCollection items, double end1Padding, double end2Padding)
            : this(axis)
        {
            foreach (ModelSpan item in items)      // Source collection will be sorted due to call to GetEnumerator
            {
                this._items.Add(
                    new ModelSpan(item.Axis, item.Min - end1Padding, item.Max + end2Padding)
                );
            }

            // We have copied a pre-sorted collection exactly. We are also sorted!
            this._isSorted = true;
        }

        #endregion // Constructors


        #region Public Properties

        public bool IsEmpty
        {
            get 
            { 
                return 
                    (_items.Count == 0) 
                    || (double.IsNaN(this.Min) && double.IsNaN(this.Max)); 
            }
        }

        /// <summary>
        /// Returns TRUE if this collection is empty within the specified tolerance
        /// </summary>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        public bool GetIsEmpty(double tolerance = ModelPoint.C_PRECISION)
        {
            return this.IsEmpty || (this.Max - this.Min) < tolerance;
        }


        public ModelAxis Axis
        {
            get { return _axis; }
            set
            {
                ModelSpan.ValidateAxis(value);

                this._axis = value;
            }
        }


        public double Max
        {
            get
            {
                if (!_maxIsSet)
                {
                    _max = (this.Count > 0) ? double.MinValue : double.NaN;
                    foreach (var item in _items)
                    {
                        _max = Math.Max(item.Max, _max);
                    }
                    _maxIsSet = true;
                }

                return _max;
            }
        }


        public double Min
        {
            get
            {
                if (!_minIsSet)
                {
                    _min = (this.Count > 0) ? double.MaxValue : double.NaN;
                    foreach (var item in _items)
                    {
                        _min = Math.Min(item.Min, _min);
                    }
                    _minIsSet = true;
                }

                return _min;
            }
        }


        /// <summary>
        /// Gets the minimum or maximum coordinate in the entire collection, based on the specified 
        /// direction along the span's axis.
        /// </summary>
        /// <param name="increment"></param>
        /// <returns></returns>
        public double GetBound(ModelAxisIncrement increment)
        {
            switch (increment)
            {
                case ModelAxisIncrement.Up:
                    return this.Max;
                case ModelAxisIncrement.Down:
                    return this.Min;

                default:
                    throw new ArgumentOutOfRangeException("increment");
            }
        }

        #endregion // Public Properties


        #region Public Methods

        public NumericBounds[] ToNumericRangeValues()
        {
            if (this.Count == 0)
                return new NumericBounds[0];

            NumericBounds[] result = new NumericBounds[this.Count];

            for (int i = 0; i < this.Count; i++)
            {
                var item = this[i];
                result[i] = new NumericBounds(item.Min, item.Max, ModelPoint.Precision);
            }

            return result;
        }

        public NumericRange[] ToNumericRanges()
        {
            if (this.Count == 0)
                return new NumericRange[0];

            NumericRange[] result = new NumericRange[this.Count];

            for (int i = 0; i < this.Count; i++)
            {
                var item = this[i];
                result[i] = new NumericRange(ComparisonOperator.GTE, item.Min, ComparisonOperator.LTE, item.Max);
            }

            return result;
        }


        /// <summary>
        /// Returns TRUE if any part of this collection overlaps the specified span
        /// </summary>
        /// <param name="span">A ModelSpan to test against this collection</param>
        /// <param name="tolerance">The tolerance for bounds testing (to counter rounding errors in 
        /// floating point numbers)</param>
        /// <param name="toleranceMode">Whether the overlap testing procedure will err on the side of 
        /// returning TRUE or FALSE. Inclusive mode also means that two spans that just touch will 
        /// be considered overlapped.</param>
        /// <returns></returns>
        public bool Overlaps(ModelSpan span, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            if (span.IsEmpty) 
                return false;

            // TODO: Could improve performance here by operating in a "shell sort" way
            // This would work by homing in on the likely location of an intersecting span, thereby 
            // saving time scanning the entire collection. Low priority due to low numbers of 
            // collection contents generally (for wall flashings at any rate)

            foreach (var item in this._items)
            {
                if (item.Overlaps(span, tolerance, toleranceMode))
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Returns TRUE if any part of this collection overlaps any part of 
        /// the other collection
        /// </summary>
        /// <param name="spans">The other collection to test</param>
        /// <param name="tolerance">The tolerance for bounds testing (to counter rounding errors in 
        /// floating point numbers)</param>
        /// <param name="toleranceMode">Whether the overlap testing procedure will err on the side of 
        /// returning TRUE or FALSE. Inclusive mode also means that two spans that just touch will 
        /// be considered overlapped.</param>
        /// <returns></returns>
        public bool Overlaps(ModelSpanCollection spans, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            if (spans == null)
                return false;

            foreach (var span in spans)
            {
                if (this.Overlaps(span, tolerance, toleranceMode))
                    return true;
            }

            return false;
        }


        /// <summary>
        /// Provides a copy of the collection. The copy is fully separate from the 
        /// original (as the members are all reference types)
        /// </summary>
        public ModelSpanCollection Copy()
        {
            return new ModelSpanCollection(this.Axis, this);
        }


        /// <summary>
        /// Provides a copy of the collection, modified so that every item is enlarged 
        /// by the amounts specified.
        /// </summary>
        /// <param name="end1Padding"></param>
        /// <param name="end2Padding"></param>
        /// <returns></returns>
        public ModelSpanCollection CopyWithPadding(double end1Padding, double end2Padding)
        {
            return new ModelSpanCollection(this.Axis, this, end1Padding, end2Padding);
        }



        /// <summary>
        /// Performs a union of this and another ModelSpanCollection, merging items into larger 
        /// spans where applicable
        /// </summary>
        /// <param name="collection">Collection to be merged with this collection. The 
        /// collection passed in will not be modified - its items will be copied and 
        /// merged into this collection.</param>
        public void Union(ModelSpanCollection collection)
        {
            foreach (ModelSpan span in collection)
            {
                this.Union(span);
            }
        }


        /// <summary>
        /// Performs a union of this and another ModelSpan, merging items into larger spans 
        /// where applicable
        /// </summary>
        /// <param name="span"></param>
        public void Union(ModelSpan span)
        {
            if (span.IsEmpty)
                return;

            int curr = 0;
            int unionedIndex = -1;
            bool overlapped = false;

            if (_items.Count > 0)
            {
                do
                {
                    var item = _items[curr];
                    if (item.Overlaps(span))
                    {
                        overlapped = true;

                        _items[curr] = item.Union(span);
                        span = _items[curr];

                        if (unionedIndex > -1)
                        {
                            if (span.Encloses(_items[unionedIndex]))
                            {
                                _items.RemoveAt(unionedIndex);
                                curr--;
                            }
                        }

                        unionedIndex = curr;
                    }
                    curr++;

                } while (curr < _items.Count);
            }

            //The new span did not overlap with any existing ones, So just add it to the list
            if(!overlapped)
                _items.Add(span);
        }


        /// <summary>
        /// Intersects this collection with another collection, updating this collection so that 
        /// it contains only the common "area" between the two collections.
        /// </summary>
        /// <param name="spans"></param>
        public void Intersect(ModelSpanCollection spans, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            // STEP 1: Abort if nothing to do
                if (spans == null)
                    throw new ArgumentNullException("spans");

            // STEP 2: Return empty collection if intersecting with empty collection
                if (spans.Count == 0)
                {
                    this.Clear();
                    return;
                }
                
            // STEP 3: Ensure RHS collection is sorted
                spans.EnsureSorted();
                
            // STEP 4: Delegate to work method
                this.DoIntersect(spans, tolerance, toleranceMode);

        }


        /// <summary>
        /// Intersects this collection with a single span, updating this collection so that 
        /// it contains only the common "area" between the two collections.
        /// </summary>
        /// <param name="span"></param>
        public void Intersect(ModelSpan span, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            // STEP 1: Abort if nothing to do
                if (this.Count == 0) 
                    return;

            // STEP 2: Return empty collection if intersecting with empty span
                if (span.IsEmpty)
                {
                    this.Clear();
                    return;
                }

            // STEP 3: Delegate to work method
                this.DoIntersect(new ModelSpan[] { span }, tolerance, toleranceMode);

        }


        private void DoIntersect(IList<ModelSpan> spans, double tolerance, ToleranceMode toleranceMode)
        {
            // STEP 1: Abort if nothing to do
                if (this.Count == 0) 
                    return;

            // STEP 2: Ensure this collection is pre-sorted. We'll be 
            //         accessing contents via the private collection, so 
            //         sorting will not be performed automatically.
                this.EnsureSorted();

            // STEP 3: Look for intersecting areas in each of the spans in this 
            //         collection.
                int spansStartIndex = 0;
                var isIntersected = new bool[this.Count];
                for (int i = 0; i < this._items.Count; i++)
                {
                    var item = this._items[i];

                    for (int j = spansStartIndex; j < spans.Count; j++)
                    {
                        var span = spans[j];            // This will trigger a sort of the other collection (if it is a ModelSpanCollection)

                        if (span.Overlaps(item, tolerance, toleranceMode))
                        {
                            this._items[i] = span.Intersect(item, tolerance, toleranceMode);
                            isIntersected[i] = true;
                        }

                        if (span.Min > item.Max)
                        {
                            // No further spans will possibly intersect. Update start point for successive 
                            // runs of this inner loop, so that spans (from the RHS spans collection) 
                            // below the LHS span won't be needlessly searched
                            spansStartIndex = Math.Max(j - 1, 0);
                            break;
                        }
                    }
                }

            // STEP 4: Remove any spans that were not identified as intersecting 
            //         with the other (RHS) collection in Step 3
                int ri = 0;
                for (int i = 0; i < isIntersected.Length; i++)
                {
                    if (isIntersected[i])
                    {
                        ri++;
                        continue;
                    }
                        
                    this._items.RemoveAt(ri);
                }

            // STEP 5: Clear cached data
                this.InvalidateCachedData(invalidateSorting:false);
        }


        /// <summary>
        /// Subtracts the specified modelspans from this collection, modifying the collection
        /// </summary>
        /// <param name="spans"></param>
        public void Subtract(ModelSpanCollection spans)
        {
            if (spans == null || spans.Count == 0)
                return;

            for (int index = 0; index < spans.Count; index++)
            {
                this.Subtract(spans[index]);
            }
        }


        /// <summary>
        /// Subtracts the specified ModelSpan from this collection, modifying the collection.
        /// </summary>
        /// <param name="span"></param>
        public void Subtract(ModelSpan span)
        {
            int i = 0;
            bool invalidateCache = false;
            while (i < _items.Count)
            {
                var item = _items[i];

                // Skip to next item 
                if (!item.Overlaps(span))
                {
                    i++;
                    continue;
                }

                // span overlaps the current item. Perform subtraction
                ModelSpan[] subtractResult = item.Subtract(span);

                // If subtraction left no remainder then remove the item and 
                // continue from the current index (which will then contain 
                // the next item)
                if (subtractResult == null)
                {
                    _items.RemoveAt(i);
                    invalidateCache = true;
                    continue;
                }

                // Subtraction left one or more remainder items. Add them to the collection 
                // and continue from the next item.
                for (int j = 0; j < subtractResult.Length; j++)
                {
                    if (j == 0)
                    {
                        _items[i] = subtractResult[j];      // Replace source item with first result
                    }
                    else
                    {
                        _items.Add(subtractResult[j]);      // Append subsequent results
                    }
                    invalidateCache = true;                        
                }

                i++;
            }

            // Flag invalid cache only at the end, just incase flagging unsorted will 
            // cause a problem when stepping over items in the collection.
            if (invalidateCache)
            {
                this.InvalidateCachedData();
            }
            
        }



        /// <summary>
        /// Returns TRUE if this model span collection contains the specified 
        /// coordinate within any of the child spans.
        /// </summary>
        /// <param name="coordinate"></param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode"></param>
        /// <returns></returns>
        public bool Contains(double coordinate, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            ModelSpan matchingSpan;
            return this.Contains(coordinate, out matchingSpan, tolerance, toleranceMode);
        }


        /// <summary>
        /// Returns TRUE if this model span collection contains the specified 
        /// coordinate within any of the child spans. Also returns the matching 
        /// span that encloses the coordinate.
        /// </summary>
        /// <param name="coordinate"></param>
        /// <param name="matchingSpan"></param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode"></param>
        /// <returns></returns>
        public bool Contains(double coordinate, out ModelSpan matchingSpan, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            // TODO: Optimise implementation by zeroing in on matching span
            foreach(var span in this._items)
            {
                if (span.Contains(coordinate, tolerance, toleranceMode))
                {
                    matchingSpan = span;
                    return true;
                }
            }


            matchingSpan = new ModelSpan();
            return false;
        }


        /// <summary>
        /// Gets the child span that encloses the specified coordinate. If the 
        /// coordinate is outside the bounds of every span in the collection, then 
        /// an empty span will be returned.
        /// </summary>
        /// <param name="coordinate"></param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode"></param>
        /// <returns></returns>
        public ModelSpan FindSpanAt(double coordinate, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            ModelSpan result;
            this.Contains(coordinate, out result, tolerance, toleranceMode);

            return result;
        }


        /// <summary>
        /// Locates the coordinate(s) nearest to the input coordinate that is within range of this 
        /// collection. 
        /// </summary>
        /// <param name="coordinate"></param>
        /// <param name="nearestCoordinate"></param>
        /// <param name="nearestSpan"></param>
        /// <param name="direction">The direction to search. If it is desired to only find the nearest coordinate below the specified coordinate than specify ModelAxisIncrement.Down. If the nearest coordinate in any direction is required, then specify ModelAxisIncrement.UNKNOWN</param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode"></param>
        /// <returns>TRUE if the specified coordinate is contained within the collection. False if the specified coordinate is outside the collection</returns>
        public bool FindNearestContainedCoordinate(double coordinate, out double nearestCoordinate, out ModelSpan nearestSpan, ModelAxisIncrement direction = ModelAxisIncrement.UNKNOWN, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            ModelSpan nearestSpanUp;
            ModelSpan nearestSpanDown;
            double nearestCoordinateDown;
            double nearestCoordinateUp;

            bool result = this.FindNearestContainedCoordinate(coordinate, out nearestCoordinateUp, out nearestCoordinateDown, out nearestSpanUp, out nearestSpanDown, direction, tolerance, toleranceMode);
            
            if (result || (nearestCoordinateUp - coordinate) < (coordinate - nearestCoordinateDown))
            {
                nearestCoordinate = nearestCoordinateUp;
                nearestSpan = nearestSpanUp;
            }
            else
            {
                nearestCoordinate = nearestCoordinateDown;
                nearestSpan = nearestSpanDown;                
            }

            return result;            
        }



        /// <summary>
        /// Locates the coordinate(s) nearest to the input coordinate that is within range of this 
        /// collection. 
        /// </summary>
        /// <param name="coordinate"></param>
        /// <param name="nearestCoordinateUp"></param>
        /// <param name="nearestCoordinateDown"></param>
        /// <param name="nearestSpanUp"></param>
        /// <param name="nearestSpanDown"></param>
        /// <param name="direction">If the nearest coordinate in both directions is desired then specify 
        /// UNKNOWN. Otherwise, specify a direction to populate only one set of return values</param>
        /// <param name="tolerance"></param>
        /// <param name="toleranceMode"></param>
        /// <returns>TRUE if the specified coordinate is contained within the collection. False if the specified coordinate is outside the collection</returns>
        public bool FindNearestContainedCoordinate(double coordinate, out double nearestCoordinateUp, out double nearestCoordinateDown, out ModelSpan nearestSpanUp, out ModelSpan nearestSpanDown, ModelAxisIncrement direction = ModelAxisIncrement.UNKNOWN, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            nearestSpanUp = new ModelSpan();
            nearestSpanDown = new ModelSpan();
            nearestCoordinateDown = double.MinValue;
            nearestCoordinateUp = double.MaxValue;

            // TODO: Optimise implementation by zeroing in on matching span
            foreach (var span in this._items)
            {
                // Test for span containing specified coordinate
                if (span.Contains(coordinate, tolerance, toleranceMode))
                {
                    // Span contains specified coordinate.
                    nearestSpanDown = span;
                    nearestSpanUp = span;
                    nearestCoordinateDown = coordinate;
                    nearestCoordinateUp = coordinate;
                    return true;
                }


                if (
                    (direction == ModelAxisIncrement.UNKNOWN || direction == ModelAxisIncrement.Up) 
                    && (span.Min > coordinate)
                    )
                {
                    if (span.Min < nearestCoordinateUp)
                    {
                        nearestCoordinateUp = span.Min;
                        nearestSpanUp = span;
                    }

                    // The span cannot satisfy the condition for the nearest "downward" coordinate
                    continue;
                }


                if (
                    (direction == ModelAxisIncrement.UNKNOWN || direction == ModelAxisIncrement.Down)
                    && (span.Max < coordinate)
                    )
                {
                    if (span.Max > nearestCoordinateDown)
                    {
                        nearestCoordinateDown = span.Max;
                        nearestSpanDown = span;
                    }
                }
            }

            // RETURN: Coordinate is outside of collection spans. Calling code should look at 
            //         the "nearestCoordinate{up|down}" values.
            return false;
        }


        public void EnsureSorted()
        {
            if (!this._isSorted)
                this.Sort();
        }


        public void Sort()
        {
            this._items.Sort(
                delegate(ModelSpan item1, ModelSpan item2) { return item1.CompareTo(item2); }
            );

            this._isSorted = true;
        }

        #endregion // Public Methods


        #region IList<ModelSpan> Members

        public IEnumerator<ModelSpan> GetEnumerator()
        {
            this.EnsureSorted();
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(ModelSpan item)
        {
            // STEP 1: Ensure item is valid. Exceptions will be thrown if not
                ValidateItem(item);

            // STEP 2: If item being appended to collection is "less" than last item 
            //         then FLAG UNSORTED
                bool invalidateSort = (this.Count > 0) && (item.CompareTo(_items[this.Count - 1]) < 0);
                this.InvalidateCachedData(invalidateSorting:invalidateSort);

            // STEP 3: Append the item
                this._items.Add(item);
        }


        public void Clear()
        {
            _items.Clear();
            this.InvalidateCachedData();
        }

        public bool Contains(ModelSpan item)
        {
            return _items.Contains(item);
        }

        public void CopyTo(ModelSpan[] array, int arrayIndex)
        {
            _items.CopyTo(array, arrayIndex);
        }

        public bool Remove(ModelSpan item)
        {
            bool result = _items.Remove(item);
            if (result)
            {
                this.InvalidateCachedData(invalidateSorting:false);
            }
            return result;
        }

        public int Count
        {
            get { return _items.Count; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public int IndexOf(ModelSpan item)
        {
            return _items.IndexOf(item);
        }

        public void Insert(int index, ModelSpan item)
        {
            // STEP 1: Ensure item is valid. Exceptions will be thrown if not
                ValidateItem(item);

            // STEP 2: If the insertion throws out the pre-sorted arrangement of 
            //         items, then FLAG UNSORTED
                if (
                    ((index < this.Count) && (item.CompareTo(this._items[index]) > 0))  // Check item after
                    ||
                    ((index > 0) && (item.CompareTo(this._items[index - 1]) < 0))       // Check item before
                    )
                {
                    this.InvalidateCachedData();
                }

            // STEP 3: Insert item at specified index
                _items.Insert(index, item);
        }

        public void RemoveAt(int index)
        {
            _items.RemoveAt(index);
            this.InvalidateCachedData(invalidateSorting:false);
        }

        public ModelSpan this[int index]
        {
            get
            {
                this.EnsureSorted();
                return _items[index];
            }
            set
            {
                // STEP 1: Ensure item is valid. Exceptions will be thrown if not
                    ValidateItem(value);

                // STEP 2: Set the item
                    // TODO: Check for overlapping spans
                    // TODO: FLAG unsorted if appropriate
                    _items[index] = value;
            }
        }

        #endregion // IList<ModelYSpan> Members




        #region Private Methods

        private void ValidateItem(ModelSpan item)
        {
            if (item.Axis == ModelAxis.NONE)
                throw new ArgumentException("ModelSpan.Axis cannot be set to NONE", "value");

            if (item.Axis != this.Axis)
                throw new ArgumentException(String.Format("Item Axis ({0}) does not match the axis of the collection it is being added to ({1})", item.Axis, this.Axis));
        }

        private void InvalidateCachedData(bool invalidateSorting = true)
        {
            if (invalidateSorting)
            {
                this._isSorted = false;    
            }

            this._maxIsSet = false;
            this._minIsSet = false;
        }

        #endregion // Private Methods
    }
}
