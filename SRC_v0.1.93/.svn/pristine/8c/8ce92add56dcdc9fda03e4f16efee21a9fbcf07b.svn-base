using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ForeSite.Designer.ViewModel;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel
{
    public abstract class PositionCandidateCollection<T> 
        : IList<T> where T : PositionCandidate
    {
        private List<T> _items;
        private Building _building;
        private bool _itemsSorted;

        private ModelSpanCollection _positionRangesExcluded;

        #region Constructors

        protected PositionCandidateCollection(Building building)
        {
            this._items = new List<T>();
            this.Building = building;
        }

        protected PositionCandidateCollection(Building building, int initialCapacity)
        {
            this._items = new List<T>(initialCapacity);
            this.Building = building;
        }

        #endregion // Constructors



        /// <summary>
        /// Attempts to move two candidates closer, or further from one another. By default the method 
        /// will attempt to split the movement 50/50, but if constraints on either candidate prevent an 
        /// even distribution of movement, then each candidate will be moved within its possible 
        /// constraints. (e.g. if the first candidate cannot be moved, then all of the required 
        /// movement will be applied to the second candidate).
        /// </summary>
        /// <returns></returns>
        public bool SetCandidatesDistance(T lowerCandidate, T upperCandidate, double distance, double lowerCandidateMovementDistribution = 0.5)
        {
            // STEP 1: Initialise variables
                // Determine length change
                double currentDistance = upperCandidate.PositionCoordinate - lowerCandidate.PositionCoordinate;
                double lengthDiff = Math.Abs(distance - currentDistance);

            // STEP 2: Determine whether there is any change to be applied
                if (lengthDiff.IsEqualToModelDimension(0.0))
                    return true;


            // STEP 3: Determine directions that each item must move
                ModelAxisIncrement end1Increment = ModelAxisIncrement.Down;
                ModelAxisIncrement end2Increment = ModelAxisIncrement.Up;
                if (distance < currentDistance)
                {
                    end1Increment = ModelAxisIncrement.Up;
                    end2Increment = ModelAxisIncrement.Down;
                }

            // STEP 4: Determine desired movements for end 1 and end 2
                // 4a) Determine movement for end 1
                double end1OffsetUnapplied;
                double end1OffsetLimitRemaining;
                double end1DesiredOffset = lengthDiff * (lowerCandidateMovementDistribution);
                var end1PositionsAllowable = this.GetPositionRangesAllowableFor(lowerCandidate);

                // 4b) Determine movement for end 2
                double end2OffsetUnapplied;
                double end2OffsetLimitRemaining;
                double end2DesiredOffset = lengthDiff * (1.0 - lowerCandidateMovementDistribution);
                var end2PositionsAllowable = this.GetPositionRangesAllowableFor(upperCandidate);

            // STEP 5: Attempt to apply desired movement to each end, and get the remaining unapplied amount / amount available at either end
                double end1Coord = GetPositionCoordinate(lowerCandidate, end1Increment, end1DesiredOffset, out end1OffsetUnapplied, out end1OffsetLimitRemaining, end1PositionsAllowable);
                double end2Coord = GetPositionCoordinate(lowerCandidate, end2Increment, end2DesiredOffset, out end2OffsetUnapplied, out end2OffsetLimitRemaining, end2PositionsAllowable);

            // STEP 6: Attempt to apply unapplied amount from either end to the opposite end
                if (!double.IsNaN(end1Coord) && end1OffsetUnapplied > 0)
                {
                    double offset = Math.Min(end2OffsetLimitRemaining, end1OffsetUnapplied);
                    end2Coord = GetPositionCoordinate(upperCandidate, end2Increment, offset, out end2OffsetUnapplied, out end2OffsetLimitRemaining, end2PositionsAllowable);
                }

                if (!double.IsNaN(end2Coord) && end2OffsetUnapplied > 0)
                {
                    double offset = Math.Min(end1OffsetLimitRemaining, end2OffsetUnapplied);
                    end1Coord = GetPositionCoordinate(lowerCandidate, end1Increment, offset, out end1OffsetUnapplied, out end1OffsetLimitRemaining, end1PositionsAllowable);
                }

            // STEP 7: Apply final achieved coordinates to each end 
                if (!double.IsNaN(end1Coord) && !double.IsNaN(end2Coord))
                {
                    // Only make changes if both end of the allowable range were able to be determined
                    if (!double.IsNaN(end1Coord))
                    {
                        lowerCandidate.PositionCoordinate = end1Coord;
                    }

                    if (!double.IsNaN(end2Coord))
                    {
                        upperCandidate.PositionCoordinate = end2Coord;
                    }
                }


            // RETURN: TRUE if entire desired movement was possible
            return !double.IsNaN(end1Coord) && !double.IsNaN(end2Coord) && end1OffsetLimitRemaining.IsEqualToModelDimension(0.0) && end2OffsetLimitRemaining.IsEqualToModelDimension(0.0);
        }


        private double GetPositionCoordinate(T positionCandidate, ModelAxisIncrement desiredOffsetDirection, double desiredOffset, out double offsetUnapplied, out double offsetRemainderAvailable, ModelSpanCollection positionRangesAllowable = null)
        {
            // STEP 1: Check Input
                if (positionCandidate == null)
                    throw new ArgumentNullException("positionCandidate");

            // STEP 2: Determine desired location after application of offset
                double direction = (double)desiredOffsetDirection;
                double targetCoordinate = positionCandidate.PositionCoordinate + (desiredOffset * direction);

                if (positionRangesAllowable == null)
                {
                    positionRangesAllowable = this.GetPositionRangesAllowableFor(positionCandidate);
                }

            // STEP 3: Get closest "near-side" coordinate to the target 
            //         coordinate (so as not to overshoot the desired offset)
                double targetCoordinateAchievable;
                ModelSpan targetRangeAchievable;
                positionRangesAllowable.FindNearestContainedCoordinate(targetCoordinate, out targetCoordinateAchievable, out targetRangeAchievable, desiredOffsetDirection.ToInverse());

                // If a position could not be found within the allowed range, then RETURN NaN
                if (targetCoordinateAchievable == double.MinValue || targetCoordinateAchievable == double.MaxValue)
                {
                    offsetUnapplied = 0.0;
                    offsetRemainderAvailable = 0.0;

                return double.NaN;
                }

            // STEP 4: If position could be found in the allowed range, then compute unapplied offset
                offsetUnapplied = (targetCoordinate - targetCoordinateAchievable) * direction;
                if (offsetUnapplied < 0.0)
                {
                    throw new Exception("Unexpected unapplied offset amount in GetPositionCandidate");
                }

                offsetRemainderAvailable = (desiredOffsetDirection == ModelAxisIncrement.Down)
                    ? targetCoordinateAchievable - targetRangeAchievable.Min
                    : targetRangeAchievable.Max - targetCoordinateAchievable;

            // RETURN: Coordinate reached
            return targetCoordinateAchievable;
        }




        /// <summary>
        /// Returns a version of the Position Rangesxcluded property, which has been 
        /// adjusted to fit the padding of the specified item
        /// </summary>
        /// <param name="candidate"></param>
        /// <returns></returns>
        public virtual ModelSpanCollection GetPositionRangesExcludedFor(PositionCandidate candidate)
        {
            // STEP 1: Determine padding for position span span
            var itemLowerPadding = candidate.PositionSpanLowerPadding;
            var itemUpperPadding = candidate.PositionSpanUpperPadding;

            // STEP 2: Initialise result
            var result = this.PositionRangesExcluded;

            // STEP 3: If ranges excluded is set, and the current item has some 
            //         padding, then prepare an adjusted version of the 
            if (result != null && (!itemLowerPadding.IsEqualToModelDimension(0.0) || !itemUpperPadding.IsEqualToModelDimension(0.0)))
            {
                // Upper and Lower paddings are switched because exclusion ranges are the inverse to allowed ranges
                result = result.CopyWithPadding(itemUpperPadding, itemLowerPadding);
            }

            // RETURN 
            return result;
        }

        /// <summary>
        /// Returns a verion of the position ranges allowable for a candidate, based 
        /// on its padding and the ranges excluded. Unlike PositionRangesAllowed, this 
        /// does not take into account maximum spacing between candidates.
        /// </summary>
        /// <returns></returns>
        public virtual ModelSpanCollection GetPositionRangesAllowableFor(PositionCandidate candidate, ModelSpan? rangeOverall = null)
        {
            if (this.Count == 0)
                return new ModelSpanCollection(this.PositionAxis);

            double min;
            double max;
            if (rangeOverall != null && !rangeOverall.Value.IsEmpty)
            {
                min = rangeOverall.Value.Min;
                max = rangeOverall.Value.Max;
            }
            else
            {
                var firstItem = this[0];
                var lastItem = this[this.Count - 1];

                min = firstItem.PositionRangeConstraint.IsEmpty ? firstItem.PositionSpan.Max : firstItem.PositionRangeConstraint.Min + lastItem.PositionSpanUpperPadding;
                max = lastItem.PositionRangeConstraint.IsEmpty? lastItem.PositionSpan.Min : lastItem.PositionRangeConstraint.Max - lastItem.PositionSpanLowerPadding;                
            }


            if (double.IsNaN(min))
                min = double.MinValue;

            if (double.IsNaN(max))
                min = double.MaxValue;

            min += candidate.PositionSpanLowerPadding;
            max -= candidate.PositionSpanUpperPadding;

            if (!candidate.PositionRangeConstraint.IsEmpty)
            {
                var rangeProcessed = new ModelSpan(this.PositionAxis, min, max);
                rangeProcessed = rangeProcessed.Intersect(candidate.PositionRangeConstraint);

                if (rangeProcessed.IsEmpty)
                {
                    // No range of movement is possible
                    return new ModelSpanCollection(this.PositionAxis);
                }

                min = rangeProcessed.Min;
                max = rangeProcessed.Max;
            }

            var result = new ModelSpanCollection(this.PositionAxis, min, max);
            var disallowedRanges = this.GetPositionRangesExcludedFor(candidate);
            result.Subtract(disallowedRanges);

            return result;
        }


        public virtual ModelSpanCollection PositionRangesExcluded
        {
            get { return _positionRangesExcluded; }
            set
            {
                if (_positionRangesExcluded == value)
                    return;
                
                _positionRangesExcluded = value;

                if (this.Count > 0)
                {
                    // TODO: Implement call to invalidate PositionRangesAvailable in all child items. Likewise this call should be made on modification of this ModelSpanCollection
                    //throw new InvalidOperationException("Cannot modify position ranges excluded after adding items to a PositionCandidateCollection. Clear the collection before modifying PositionRangesExcluded.");  
                }
                  
            }
        }


        public abstract ModelAxis PositionAxis { get; protected set; }

        public Building Building
        {
            get { return _building; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "PositionCandidateCollection.Building must not be null");
                _building = value;
            }
        }


        /// <summary>
        /// Gets the index of the next candidate in the given direction. Returns -1 if there are no 
        /// candidates in the given direction
        /// </summary>
        /// <param name="positionCoordinate"></param>
        /// <param name="searchDirection"></param>
        /// <returns></returns>
        public int FindNextCandidate(double positionCoordinate, ModelAxisIncrement searchDirection)
        {
            T dummy;
            return this.FindNextCandidate(positionCoordinate, searchDirection, out dummy);
        }


        /// <summary>
        /// Gets the index of the next candidate in the given direction. Returns -1 if there are no 
        /// candidates in the given direction
        /// </summary>
        /// <param name="positionCoordinate"></param>
        /// <param name="searchDirection"></param>
        /// <param name="candidate"> </param>
        /// <returns></returns>
        public int FindNextCandidate(double positionCoordinate, ModelAxisIncrement searchDirection, out T candidate)
        {
            if (searchDirection != ModelAxisIncrement.Down && searchDirection != ModelAxisIncrement.Up)
                throw new ArgumentOutOfRangeException("searchDirection");

            // STEP 1: Ensure all candidates are in the correct order
                this.EnsureSorted();

            // STEP 2: Iterate over list until match is found
                int uBound = this.Count - 1;
                for (int i = 0; i < this.Count; i++)
                {
                    if (searchDirection == ModelAxisIncrement.Up)
                    {
                        candidate = this[i];
                        if (candidate.PositionCoordinate >= positionCoordinate)
                        {
                            return (uBound - i);
                        }
                    } 
                    else
                    {
                        candidate = this[uBound - i];
                        if (candidate.PositionCoordinate <= positionCoordinate)
                        {
                            return (uBound - i);
                        }
                    }
                }

            candidate = null;
            return -1;
        }


        private void InvalidateCachedData()
        {
            this._itemsSorted = false;

        }

        private void EnsureSorted(bool forceSort = false)
        {
            if (!forceSort && this._itemsSorted)
                return;

            this._items.Sort();

            //T prevFixedItem = null;
            //int prevFixedIdx = -1;
            //for (int index = 0; index < this._items.Count; index++)
            //{
            //    var item = this._items[index];
            //    item.PreviousFixedCandidate = prevFixedItem;

            //    if (item.PositionIsMovable)
            //    {
            //        continue;
            //    }
                    

                
            //    if (prevFixedItem != null)
            //    {
            //        prevFixedItem.NextFixedCandidate = item;
            //    }

            //    prevFixedItem = item;
            //    // TODO: Use prevFixedIdx to iterate over items since last fixed item and set NextFixedCandidate accordingly.
            //}


            // FLAG: Sorted
            this._itemsSorted = true;
        }

        /// <summary>
        /// Finds the first (bottom most) position candidate within the range
        /// </summary>
        /// <param name="range"></param>
        /// <returns></returns>
        public T FindFirst(ModelSpan range)
        {
            this.EnsureSorted();
            for (int i = 0; i < this._items.Count; i++)
            {
                T item = this._items[i];
                if (range.Contains(item.PositionCoordinate))
                    return item;

                // Items are always sorted, so if we have passed the upper 
                // bound of the range then there is no point in continuing.
                if (item.PositionCoordinate > range.Max)
                    break;
            }

            return null;
        }


        //public void RefreshPositionRangesAllowable(double endSpacingMax, double intermediateSpacingMax, int startIdx = 0, int endIdx = -1)
        //{
        //    if (endIdx < 0)
        //        endIdx = this.Count - 1;

        //    if (startIdx < 0 || startIdx > this.Count - 1)
        //        throw new ArgumentOutOfRangeException("startIdx");

        //    if (endIdx < 0 || endIdx > this.Count - 1)
        //        throw new ArgumentOutOfRangeException("endIdx");


        //    for (int idx = startIdx; idx <= endIdx; idx++)
        //    {
        //        var positionCandidate = this[idx];

        //        // SKIP Non-movable items
        //        if (!positionCandidate.PositionIsMovable)
        //            continue;

        //        // Establish allowed range of movement for girt position
        //        double upperBound;
        //        double lowerBound;

        //        if (idx == 0)
        //        {
        //            upperBound = Math.Min(positionCandidate.PositionRangeConstraint.Max, positionCandidate.PositionRangeConstraint.Min + endSpacingMax);
        //            lowerBound = positionCandidate.PositionRangeConstraint.Min;
        //        }
        //        else if (idx == this.Count)
        //        {
        //            upperBound = positionCandidate.PositionRangeConstraint.Max;
        //            lowerBound = Math.Max(positionCandidate.PositionRangeConstraint.Min, positionCandidate.PositionRangeConstraint.Max - endSpacingMax);
        //        }
        //        else
        //        {
        //            upperBound = Math.Min(this[idx - 1].PositionCoordinate + intermediateSpacingMax, positionCandidate.PositionRangeConstraint.Max);
        //            lowerBound = Math.Max(this[idx + 1].PositionCoordinate - intermediateSpacingMax, positionCandidate.PositionRangeConstraint.Min);
        //        }


        //        upperBound = Math.Max(positionCandidate.PositionCoordinate, upperBound);
        //        lowerBound = Math.Min(positionCandidate.PositionCoordinate, lowerBound);

        //        positionCandidate.PositionRangeAllowable = new ModelSpan(ModelAxis.Y, lowerBound, upperBound);
        //    }
        //}


        public void RefreshPositionRangesAllowable(double maximumIntermediateSpacing, double minimumIntermediateSpacing = double.NaN, double maximumEndSpacing = double.NaN, double minimumEndSpacing = double.NaN)
        {
            // STEP 1: Establish min/max range of movement for spacing upwards along axis
                // 1a) Resulting ranges (starting as allowable ranges, tracing upward from lowest-coordinate candidate)
                var resultRanges = this.DoGetPositionRangesAllowableFromDirection(ModelAxisIncrement.Up, maximumIntermediateSpacing, minimumIntermediateSpacing, maximumEndSpacing, minimumEndSpacing);

                // 1b) Allowable ranges tracing downward from highest coordinate candidate
                var downwardRanges = this.DoGetPositionRangesAllowableFromDirection(ModelAxisIncrement.Down, maximumIntermediateSpacing, minimumIntermediateSpacing, maximumEndSpacing, minimumEndSpacing);

            // STEP 2: Intersect upward and downward range limits to establish allowable 
            //         range of movement for every movable position candidate without 
            //         adding additional candidates
                for (int index = 0; index < resultRanges.Length; index++)
                {
                    var item = this[index];
                    var range = resultRanges[index];
                    var downwardRange = downwardRanges[index];

                    // 2a) Intersect upward range with downward range
                    range.Intersect(downwardRange);

                    // 2b) If the item is constrained by a position 
                    //     range constraint then intersect hard constraint 
                    //     with allowable ranges.
                    if (!item.PositionRangeConstraint.IsEmpty)
                    {
                        range.Intersect(item.PositionRangeConstraint);
                    }

                    // 2c) Assign result range to candidate
                    item.PositionRangesAllowable = range;
                }
        }



        private ModelSpanCollection[] DoGetPositionRangesAllowableFromDirection(ModelAxisIncrement direction, double maximumIntermediateSpacing, double minimumIntermediateSpacing, double maximumEndSpacing = double.NaN, double minimumEndSpacing = double.NaN)
        {
            ModelAxisIncrement inverseDirection = direction.ToInverse(raiseExceptionOnInvalidIncrement:true);
            int increment = (int) direction;
            int startIdx = direction == ModelAxisIncrement.Up ? 0 : this.Count - 1;

            ModelSpanCollection[] result = new ModelSpanCollection[this.Count];


            if (double.IsNaN(minimumEndSpacing))
            {
                minimumEndSpacing = minimumIntermediateSpacing;
            }

            if (double.IsNaN(maximumEndSpacing))
            {
                maximumEndSpacing = maximumIntermediateSpacing;
            }


            int idx = startIdx;
            for (int i = 0; i < this.Count; i++)
            {
                bool isEndNeighbor = ((idx == startIdx - 1) || i == 1);

                var item = this[idx];
                var prevItemIdx = (idx != startIdx) && (i != this.Count - 1) ? idx - increment : -1;
                var prevItem = prevItemIdx > -1 ? this[prevItemIdx] : null;

                // Apply padding to match this item to the excluded ranges
                var rangesExcluded = this.GetPositionRangesExcludedFor(item);

                if (!item.PositionIsMovable || prevItem == null)
                {
                    // This position cannot be moved, or the range of possible movement cannot be 
                    // determined (as it is at either end of the chain of position candidates - which 
                    // are usually fixed positions anyway)
                    result[idx] = new ModelSpanCollection(this.PositionAxis, item.PositionCoordinate, item.PositionCoordinate);
                    result[idx].Subtract(rangesExcluded);      // ToDo: Need to be able to specify padding for each range top/bottom   
                }
                else
                {
                    double minSpacingEffective = (isEndNeighbor) ? minimumEndSpacing : minimumIntermediateSpacing;
                    double maxSpacingEffective = (isEndNeighbor) ? maximumEndSpacing : maximumIntermediateSpacing;

                    var prevItemRangeAllowable = result[prevItemIdx];
                    double minSpacingPhysical = prevItem.GetPositionSpanPadding(direction) + item.GetPositionSpanPadding(inverseDirection);
                    minSpacingEffective = double.IsNaN(minSpacingEffective)
                        ? minSpacingPhysical
                        : Math.Max(minSpacingPhysical, minSpacingEffective);

                    result[idx] = new ModelSpanCollection(
                        this.PositionAxis,
                        prevItemRangeAllowable.GetBound(inverseDirection) + (minSpacingEffective * increment),       // Far side of previous bound, plus the minimum spacing
                        prevItemRangeAllowable.GetBound(direction) + (maxSpacingEffective * increment)                  // Near side of pervioud bound, plus the maximum spacing
                    );
                    result[idx].Subtract(rangesExcluded);          // ToDo: Need to be able to specify padding for each range top/bottom
                }

                idx += increment;
            }

            // RETURN: Allowable Ranges for each position candidate in the collection, based 
            //         on proximity to previous items in the direction specified (up or down the axis)
            return result;
        }


        /// <summary>
        /// Gets the required number of intermediate candidates in order to satisfy the specified 
        /// maximum spacing constraint.
        /// </summary>
        /// <param name="coordinate1"></param>
        /// <param name="coordinate2"></param>
        /// <param name="maximumSpacing"></param>
        /// <returns></returns>
        public static int GetIntermediateCount(double coordinate1, double coordinate2, double maximumSpacing)
        {
            int result;
            double spacingDummy;
            var distance = coordinate2 - coordinate1;       // Can be negative
            GetIntermediateSpacing(distance, maximumSpacing, out spacingDummy, out result);

            return result;
        }

        /// <summary>
        /// Gets the required number of intermediate candidates in order to satisfy the specified 
        /// maximum spacing constraint.
        /// </summary>
        /// <param name="distance">Distance to fill with intermediate candidates</param>
        /// <param name="maximumSpacing"></param>
        /// <returns></returns>
        public static int GetIntermediateCount(double distance, double maximumSpacing)
        {
            int result;
            double spacingDummy;
            GetIntermediateSpacing(distance, maximumSpacing, out spacingDummy, out result);

            return result;
        }


        public static bool GetIntermediateSpacing(double coordinate1, double coordinate2, double maximumSpacing, out double intermediateSpacing, out int intermediateCount)
        {
            var distance = coordinate2 - coordinate1;       // Can be negative
            return GetIntermediateSpacing(distance, maximumSpacing, out intermediateSpacing, out intermediateCount);
        }

        public static bool GetIntermediateSpacing(double distance, double maximumSpacing, out double intermediateSpacing, out int intermediateCount)
        {
            intermediateCount = (int)Math.Ceiling(Math.Abs(distance) / maximumSpacing) - 1;

            if (intermediateCount <= 0)
            {
                intermediateSpacing = 0.0;
                return false;
            }

            intermediateSpacing = Math.Abs(distance) / (double)(intermediateCount + 1);

            return !intermediateSpacing.IsEqualToModelDimension(0.0);
        }


        public int FillIntermediatePositions(PositionCandidate fixedPosition1, PositionCandidate fixedPosition2, double maxIntermediateSpacing, double minIntermediateSpacing, ModelSpan rangeConstraint, List<T> intermediatePositionsAdded = null, double preferedIntermediateSpacing = double.NaN)
        {
            // STEP 1: Validate Arguments
                if (fixedPosition1 == null)
                    throw new ArgumentNullException("fixedPosition1");
                if (fixedPosition2 == null)
                    throw new ArgumentNullException("fixedPosition2");

                if (double.IsNaN(preferedIntermediateSpacing))
                {
                    preferedIntermediateSpacing = maxIntermediateSpacing;
                }

                if (rangeConstraint.IsEmpty)
                {
                    rangeConstraint = new ModelSpan(
                        this.PositionAxis, 
                        fixedPosition1.PositionCoordinate + fixedPosition1.PositionSpanUpperPadding + minIntermediateSpacing,
                        fixedPosition2.PositionCoordinate - fixedPosition2.PositionSpanLowerPadding - minIntermediateSpacing
                    );
                }

                var defaultIntermediateItem = this.DoNewIntermediatePosition(fixedPosition1.PositionSpan.Max, rangeConstraint);

            // STEP 3: Initialise working variables
                // 3a) Determine whether excluded ranges intersect range constraint at all
                    ModelSpanCollection allowedRanges = (this.PositionRangesExcluded != null)
                        ? this.GetPositionRangesAllowableFor(defaultIntermediateItem, rangeConstraint)
                        : new ModelSpanCollection(rangeConstraint);

           
                    if (allowedRanges.IsEmpty)
                    {
                        return 0;
                    }

                    bool isConstrained = 
                        allowedRanges.Count > 1 
                        || allowedRanges.Min > fixedPosition1.PositionCoordinate 
                        || allowedRanges.Max < fixedPosition2.PositionCoordinate;

                // 3b) Initialise spacing
                    double spacing;
                    int intermediateCount;
                    if (!GetIntermediateSpacing(fixedPosition1.PositionCoordinate, fixedPosition2.PositionCoordinate, preferedIntermediateSpacing, out spacing, out intermediateCount))
                    {
                        return 0;
                    }

            // STEP 4: Attempt to place position candidates at regular intervals between the two fixed 
            //         positions. However, if an excluded region is encountered, then the code must 
            //         make a decision about where to move the position candidate (or whether to skip 
            //         it entirely)
                double previousPositionCoordinate = fixedPosition1.PositionCoordinate;

                double spacingReferenceCoordinate = fixedPosition1.PositionCoordinate;
                int totalIntermediateCount = 0;
                int i = 1;
                while (i <= intermediateCount)
                {
                    bool candidatePositionMoved = false;
                    double positionCoordinate = spacingReferenceCoordinate + (i * spacing);


                    if (isConstrained)
                    {
                        // Determine whether position can be placed
                        double nearestCoordinateUp;
                        double nearestCoordinateDown;
                        ModelSpan nearestSpanUp;
                        ModelSpan nearestSpanDown;

                        if (!allowedRanges.FindNearestContainedCoordinate(positionCoordinate, out nearestCoordinateUp, out nearestCoordinateDown, out nearestSpanUp, out nearestSpanDown, ModelAxisIncrement.UNKNOWN, ModelPoint.Precision, ToleranceMode.Inclusive))
                        {
                            // Allowed Ranges did not contain an exact match for the preferred coordinate. Attempt 
                            // to move the range either side of the excuded area

                            // Determine allowed spans within the range of allowable movement
                            ModelSpan allowedSpacingRange = new ModelSpan(
                                this.PositionAxis,
                                previousPositionCoordinate + minIntermediateSpacing,
                                previousPositionCoordinate + maxIntermediateSpacing
                            );
                            allowedSpacingRange = allowedSpacingRange.Intersect(rangeConstraint);
                            ModelSpanCollection allowedRangesConstrained = allowedRanges.Copy();
                            allowedRangesConstrained.Intersect(allowedSpacingRange);


                            if (!allowedRangesConstrained.IsEmpty)
                            {
                                // There were some allowable ranges in the range of allowable movement. Find the furthest one
                                positionCoordinate = allowedRangesConstrained[allowedRangesConstrained.Count - 1].Max;
                                candidatePositionMoved = true;
                                // TODO: Consider whether to accept a parameter specifying how alignment should be done - furthest spacing, or centered in available range
                                //positionRangeConstraint = allowedRangesConstrained[allowedRangesConstrained.Count - 1];       // This is allowed movement, not constraint
                                //positionRangeConstraint = allowedRanges.FindSpanAt(positionCoordinate);
                            }
                            //else if (!nearestSpanUp.IsEmpty)
                            //{
                            //    // It was not possible to place the position candidate within the maximum spacing. Put it as close as possible.
                            //        positionCoordinate = nearestSpanUp.Min;
                            //        //positionRangeConstraint = new ModelSpan(this.PositionAxis, positionCoordinate, positionCoordinate);       // This is allowed movement, not constraint
                            //        positionRangeConstraint = allowedRanges.FindSpanAt(positionCoordinate);
                            //}
                            //else if (!nearestSpanDown.IsEmpty)
                            //{
                            //    // Skip the position
                            //    continue;

                            //    // It was not possible to place the position candidate within the maximum spacing. Put it as close as possible.
                            //    positionCoordinate = nearestSpanDown.Max;
                            //    positionRangeConstraint = allowedRanges.FindSpanAt(positionCoordinate);
                            //}
                            else
                            {
                                // Skip the position
                                previousPositionCoordinate = positionCoordinate;
                                i++;            // Added 17-Nov-2015 to prevent infinite loop
                                continue;
                            }
                        }
                        //else
                        //{
                        //    positionRangeConstraint = nearestSpanUp;
                        //}
                    }
                    //else
                    //{
                    //    positionRangeConstraint = rangeConstraint;
                    //}

                    T candidate = this.DoNewIntermediatePosition(
                        positionCoordinate: positionCoordinate, 
                        positionRangeConstraint: rangeConstraint
                    ); 

                    if (intermediatePositionsAdded != null)
                    {
                        intermediatePositionsAdded.Add(candidate);
                    }

                    this.Add(candidate);
                    totalIntermediateCount++;
                    previousPositionCoordinate = positionCoordinate;
                    i++;


                    if (candidatePositionMoved)
                    {
                        if (!GetIntermediateSpacing(positionCoordinate, fixedPosition2.PositionCoordinate, preferedIntermediateSpacing, out spacing, out intermediateCount))
                        {
                            return totalIntermediateCount;
                        }

                        // Reset intermediate counter
                        spacingReferenceCoordinate = positionCoordinate;
                        i = 1;
                    }

                    // DEBUG CODE:
                    if (this.Count > 20)
                    {
                        Debug.Print("WARNING: Excess Mullion Creation");
                    }
                }

            return totalIntermediateCount;
        }
        
        public void OptimizePositions(double maxIntermediateSpacing, double minIntermediateSpacing)
        {
            // STEP 1: Ensure optimal ranges are fresh
                this.RefreshPositionRangesOptimal(maxIntermediateSpacing, minIntermediateSpacing);

            // STEP 2: Move candidates to highest location within optimal range
                for (int index = 0; index < this.Count; index++)
                {
                    var candidate = this[index];
                    if (!candidate.PositionIsMovable)
                        continue;

                    var allowedRanges = this.GetPositionRangesAllowableFor(candidate);
                    allowedRanges.Intersect(candidate.PositionRangeOptimal);

                    if (!allowedRanges.IsEmpty)
                    {
                        candidate.PositionCoordinate = allowedRanges.Max;
                    }
                }
        }


        /// <summary>
        /// Arranges movable candidates to "snap" to preferred positions within their 
        /// allowed ranges of movement.
        /// </summary>
        /// <param name="preferredPositions"></param>
        /// <param name="fixArrangedCandidates">If TRUE, then any candidates that are "snapped" to preferred positions will be marked non-movable to prevent further adjustments to their position</param>
        public void ArrangePositions(IEnumerable<double> preferredPositions, bool enforceOptimalRanges, bool fixArrangedCandidates)
        {
            // TODO: Test this method

            // Validate Arguments
                if (preferredPositions == null)
                    return;

            // STEP 1: Create working list from provided positions
                List<double> preferredPositionsList = new List<double>(preferredPositions);

                if (preferredPositionsList.Count == 0)
                    return;

            // STEP 2: Ensure preferred positions are sorted
                preferredPositionsList.Sort();

            // STEP 3: Iterate over items, moving them to preferred positions if possible
                foreach (var candidate in this)
                {
                    if (!candidate.PositionIsMovable)
                        continue;

                        bool enforceCandidateOptimalRange = enforceOptimalRanges && !candidate.PositionRangeOptimal.IsEmpty;

                    // 3a) Establish allowed range
                        ModelSpanCollection rangesAllowable;
                        if (candidate.PositionRangesAllowable != null)
                        {
                            rangesAllowable = (enforceCandidateOptimalRange) ? candidate.PositionRangesAllowable.Copy() : candidate.PositionRangesAllowable;
                        }
                        else if (!candidate.PositionRangeConstraint.IsEmpty)
                        {
                            rangesAllowable = new ModelSpanCollection(candidate.PositionRangeConstraint);
                        }
                        else
                        {
                            continue;
                        }

                        if (enforceCandidateOptimalRange)
                        {
                            rangesAllowable.Intersect(candidate.PositionRangeOptimal);
                        }

                    // 3b) Find nearest coordinate, matching from the bottom first
                        int preferredPositionMatchedIdx = -1;
                        double preferredPositionMatched = double.NaN;
                        for (int i = 0; i < preferredPositionsList.Count; i++)
                        {
                            double preferredCoordinate = preferredPositionsList[i];

                            // ABORT search if we have passed the end of the candidate's 
                            // allowable range (preferred coordinates are guaranteed ascending order)
                            if (preferredCoordinate > rangesAllowable.Max)
                            {
                                break;
                            }

                            // Look for closest preferred position to candidate
                            double nearestAllowedCoordinate;
                            ModelSpan nearestAllowedRange;
                            if (rangesAllowable.FindNearestContainedCoordinate(preferredCoordinate, out nearestAllowedCoordinate, out nearestAllowedRange))
                            {
                                if (
                                    preferredPositionMatchedIdx == -1 
                                    || Math.Abs(preferredCoordinate - candidate.PositionCoordinate) < Math.Abs(preferredPositionMatched - candidate.PositionCoordinate)
                                    )
                                {
                                    preferredPositionMatchedIdx = i;
                                    preferredPositionMatched = preferredCoordinate;
                                }
                                continue;
                            }
                        }

                        if (preferredPositionMatchedIdx > -1 && !double.IsNaN(preferredPositionMatched))
                        {
                            candidate.PositionCoordinate = preferredPositionMatched;
                            if (fixArrangedCandidates)
                            {
                                candidate.PositionIsMovable = false;
                            }
                            preferredPositionsList.RemoveAt(preferredPositionMatchedIdx);
                        }

                }
        }


        public void RefreshPositionRangesOptimal(double maxIntermediateSpacing, double minIntermediateSpacing = double.NaN)
        {
            // TODO: Determine whether it is necessary to refresh optimal ranges like allowable ranges (and calculate in two directions and then intersect)

            // STEP 1: Establish optimal ranges 
                // 1a) Calculate upwards
                var resultRanges = this.DoGetPositionRangesOptimalFromDirection(ModelAxisIncrement.Up, maxIntermediateSpacing, minIntermediateSpacing);

            // STEP 2: Apply ranges to position candidates
                for (int index = 0; index < resultRanges.Length; index++)
                {
                    var item = this[index];
                    item.PositionRangeOptimal = resultRanges[index];
                }
        }

        private ModelSpan[] DoGetPositionRangesOptimalFromDirection(ModelAxisIncrement direction, double maximumIntermediateSpacing, double minimumIntermediateSpacing)
        {
            // TODO: Expand this method to handle breaks in allowable range (hence optimal range might be split)

            // STEP 1: Initialise working variables
                ModelAxisIncrement inverseDirection = direction.ToInverse(raiseExceptionOnInvalidIncrement:true);
                int increment = (int) direction;
                ModelSpan[] result = new ModelSpan[this.Count];
                

            // STEP 2: Iterate over items, calculating optimum distances
                int startIdx = direction == ModelAxisIncrement.Up ? 1 : this.Count - 2;
                result[startIdx - increment] = GetAllowedOverallRange(this[startIdx - increment]);

                int idx = startIdx;
                for (int i = 1; i < this.Count; i++)
                {
                    var item = this[idx];
                    var prevItemIdx = idx - increment;
                    var prevItem = this[prevItemIdx];

                    ModelSpan prevItemRange = result[prevItemIdx];      // Refer to optimal range from previous item
                    ModelSpan itemRange = GetAllowedOverallRange(item);

                    double maxDistance = Math.Abs(itemRange.GetBound(direction) - prevItemRange.GetBound(inverseDirection));
                    //int maxDistanceIntermediatesRequired = GetIntermediateCount(maxDistance, maximumIntermediateSpacing);

                    double rangeDifference = Math.Abs(itemRange.GetBound(direction) - prevItemRange.GetBound(direction));

                    double minDistance = Math.Abs(itemRange.GetBound(inverseDirection) - prevItemRange.GetBound(direction));
                    int minDistanceIntermediatesRequired = GetIntermediateCount(minDistance, maximumIntermediateSpacing);
                    double maxOptimumDistance = minDistanceIntermediatesRequired * maximumIntermediateSpacing;

                    var prevItemNearBound = prevItemRange.GetBound(direction);
                    if (maxOptimumDistance > rangeDifference)
                    {
                        // Use item range as-is / reduce previous range
                        result[idx] = itemRange;

                        // Constrain previous range to keep within max spacing of full span of current item range
                        result[prevItemIdx] = new ModelSpan(this.PositionAxis, prevItemNearBound, prevItemNearBound - (Math.Abs(maxOptimumDistance - rangeDifference) * increment));
                    }
                    else
                    {
                        // Reduce previous range to single coordinate only / reduce item range

                        // Constrain current item range
                        result[idx] = new ModelSpan(this.PositionAxis, itemRange.GetBound(inverseDirection), itemRange.GetBound(inverseDirection) + (Math.Abs(maxOptimumDistance - rangeDifference) * increment));

                        result[prevItemIdx] = new ModelSpan(this.PositionAxis, prevItemNearBound, prevItemNearBound);
                    }
                }

            return result;
        }


        


        private ModelSpan GetAllowedOverallRange(T candidate)
        {
            if (candidate.PositionIsMovable)
            {
                if (candidate.PositionRangesAllowable != null && !candidate.PositionRangesAllowable.IsEmpty)
                {
                    return new ModelSpan(this.PositionAxis, candidate.PositionRangesAllowable.Min, candidate.PositionRangesAllowable.Max);
                }

                if (!candidate.PositionRangeConstraint.IsEmpty)
                {
                    return candidate.PositionRangeConstraint;
                }                
            }

            return new ModelSpan(this.PositionAxis, candidate.PositionCoordinate, candidate.PositionCoordinate);
        }


        public void TidyIntermediatePositions(double maxIntermediateSpacing, double minIntermediateSpacing = double.NaN, bool addAdditionalIntermediates = true)
        {
            if (this.Count == 0)
                return;

            // TODO: Consider implementing formatter that will center position candidates within allowed ranges

            // STEP 1: Prune candidates who cannot be placed in their proposed positions and 
            //         move candidates with invalid positions (but valid possible positions)
                int i = 0;
                bool itemCountModified = false;
                bool itemsMoved = false;
                while (i < this.Count)
                {
                    var candidate = this[i];
                    var positionRangesAllowable = candidate.PositionRangesAllowable;

                    // 1a) Determine whether position can be placed
                        if (positionRangesAllowable.IsEmpty)
                        {
                            if (!candidate.PositionIsFixedFraming)
                            {
                                // There is nowhere valid that the position can be placed. Skip (remove) it!
                                this.RemoveAt(i);
                                itemCountModified = true;
                            }
                            else
                            {
                                i++;
                            }
                            continue;
                        }

                    // 1b) Determine whether current position coordinate is valid
                        double nearestCoordinateUp;
                        double nearestCoordinateDown;
                        ModelSpan nearestSpanUp;
                        ModelSpan nearestSpanDown;
                        if (positionRangesAllowable.FindNearestContainedCoordinate(
                            candidate.PositionCoordinate,
                            out nearestCoordinateUp,
                            out nearestCoordinateDown,
                            out nearestSpanUp,
                            out nearestSpanDown,
                            ModelAxisIncrement.UNKNOWN,
                            ModelPoint.Precision,
                            ToleranceMode.Inclusive)
                        )
                        {
                            // Current position is OK. Continue to next position
                            i++;
                            continue;
                        }

                    // 1c) Handle invalid fixed items
                        if (!candidate.PositionIsMovable)
                        {
                            if (candidate.PositionIsOptional && !candidate.PositionIsFixedFraming)
                            {
                                // There is nowhere valid that the position can be placed. Skip (remove) it!
                                this.RemoveAt(i);
                                itemCountModified = true;
                            } 
                            else
                            {
                                // Skip the position (leave as-is). There is no way 
                                // that we can modify it.
                                i++;    
                            }
                        
                            continue;
                        }


                    // 1d) Attempt to move the position to a valid range
                        if (!nearestSpanUp.IsEmpty)
                        {
                            // It was not possible to place the position candidate within the maximum spacing. Put it as close as possible.
                            itemsMoved = true;
                            candidate.PositionCoordinate = nearestSpanUp.Min;
                        }
                        else if (!nearestSpanDown.IsEmpty)
                        {
                            // It was not possible to place the position candidate within the maximum spacing. Put it as close as possible.
                            itemsMoved = true;
                            candidate.PositionCoordinate = nearestSpanDown.Max;
                        }
                        else if (candidate.PositionIsOptional)
                        {
                            // There is nowhere the position candidate can be moved to. Remove it and, if additional intermediates are to 
                            // be created then they will be placed in allowable locations.
                            this.RemoveAt(i);
                            itemCountModified = true;
                            continue;
                        } 

                    // Advance to next candidate
                    i++;
                }

            // STEP 2: Remove any candidates that are too close to other candidates
                // 2a) Refresh sorting and position ranges allowable if necessary
                    if (itemsMoved)
                    {
                        this.EnsureSorted(forceSort: true);    
                    }
                    if (itemCountModified)
                    {
                        this.RefreshPositionRangesAllowable(maxIntermediateSpacing, minIntermediateSpacing);    
                    }

                // 2b) Perform removals and re-positionings
                // TODO: There could be a bug here - if adjusted positions put candidates out of order, then our second pass here will iterate over the wrong candidates after sort
                i = 0;
                T prevCandidate = null;
                itemsMoved = false;
                itemCountModified = false;
                while (i < this.Count)
                {
                    T candidate = this[i];
                    if (prevCandidate != null)
                    {
                        double minSpacing = double.IsNaN(minIntermediateSpacing) 
                            ? candidate.PositionSpanLowerPadding + prevCandidate.PositionSpanUpperPadding
                            : minIntermediateSpacing;

                        // OPERATION 1: Remove candidates that are too close to their previous candidates
                            if ((candidate.PositionCoordinate - prevCandidate.PositionCoordinate) < minSpacing)
                            {
                                if (candidate.PositionIsOptional)
                                {
                                    this.RemoveAt(i);
                                    this.RefreshPositionRangesAllowable(maxIntermediateSpacing, minIntermediateSpacing);
                                    continue;
                                }
                            
                                if (prevCandidate.PositionIsOptional)
                                {
                                    this.RemoveAt(i-1);
                                    this.RefreshPositionRangesAllowable(maxIntermediateSpacing, minIntermediateSpacing);
                                    continue;
                                }

                                // Neither candidate can be removed. Carry on
                            }

                        // OPERATION 2: Move candidates that are too widely spaced
                        if ((candidate.PositionCoordinate - prevCandidate.PositionCoordinate) > maxIntermediateSpacing)
                        {
                            // TODO: Implement method capable of finding optimal position for the two candidates.
                            // Method will need to to iterate over allowable ranges and attempt to move prev candidate forward more than move current candidate back.

                            if ((candidate.PositionCoordinate - prevCandidate.PositionRangesAllowable.Max) <= maxIntermediateSpacing)
                            {
                                // Preferred option: move prev candidate forward
                                prevCandidate.PositionCoordinate = prevCandidate.PositionRangesAllowable.Max;
                                itemsMoved = true;
                            }
                            else if ((candidate.PositionRangesAllowable.Min - prevCandidate.PositionCoordinate) <= maxIntermediateSpacing)
                            {
                                // Alternative option: move current candidate backward only
                                candidate.PositionCoordinate = candidate.PositionRangesAllowable.Min;
                                itemsMoved = true;
                            }
                            else if (candidate.PositionRangesAllowable.Min - prevCandidate.PositionRangesAllowable.Max <= maxIntermediateSpacing)
                            {
                                // Final option: move both candidates closer together
                                candidate.PositionCoordinate = candidate.PositionRangesAllowable.Min;
                                prevCandidate.PositionCoordinate = prevCandidate.PositionRangesAllowable.Max;
                                itemsMoved = true;
                            }
                            this.RefreshPositionRangesAllowable(maxIntermediateSpacing, minIntermediateSpacing);
                        }
                    }

                    prevCandidate = candidate;
                    i++;
                }


                if (itemsMoved)
                {
                    this.EnsureSorted(forceSort: true);
                }

                //this.RefreshPositionRangesAllowable(maxIntermediateSpacing, minIntermediateSpacing);

                
            // STEP 3: Remove unneccesary items
                i = 1;
                itemsMoved = false;
                itemCountModified = false;
                while (i < this.Count - 1)
                {
                    prevCandidate = this[i-1];
                    T candidate = this[i];
                    T nextCandidate = this[i + 1];

                    if (Math.Abs(nextCandidate.PositionCoordinate - prevCandidate.PositionCoordinate) <= maxIntermediateSpacing)
                    {
                        if (candidate.PositionIsOptional)
                        {
                            this.RemoveAt(i);
                            itemCountModified = true;
                            continue;
                        }
                    }


                    i++;
                }
                if (itemCountModified)
                {
                    this.RefreshPositionRangesAllowable(maxIntermediateSpacing, minIntermediateSpacing);
                }



            // STEP 3: Arrange candidates
                T firstCandidate = this[0];
                T lastCandidate = this[this.Count - 1];

                var rangesIncluded = new ModelSpanCollection(this.PositionAxis, firstCandidate.PositionRangesAllowable.Min, lastCandidate.PositionRangesAllowable.Max);
                rangesIncluded.Subtract(this.PositionRangesExcluded);

                foreach (ModelSpan range in rangesIncluded)
                {
                    // TODO: Place code here to arrange candidates in asthetically pleasing ways (centred in ranges, distributed in ranges, at ends of ranges)
                }

            // STEP 3: Add additional intermediate positions if required
            //if (addAdditionalIntermediates)
            //{
            //    ModelSpanCollection allowedRanges = new ModelSpanCollection(this.PositionAxis, this[0].PositionRangesAllowable.Min, this[this.Count - 1].PositionRangesAllowable.Max);
            //    allowedRanges.Subtract(this.PositionRangesExcluded);

            //    i = 0;
            //    while (i < (this.Count - 1))
            //    {
            //        var candidate = this[i];
            //        var nextCandidate = this[i + 1];


            //        // Determine whether position can be placed
            //        double nearestCoordinateUp;
            //        double nearestCoordinateDown;
            //        ModelSpan nearestSpanUp;
            //        ModelSpan nearestSpanDown;

            //        if (!allowedRanges.FindNearestContainedCoordinate(positionCoordinate, out nearestCoordinateUp, out nearestCoordinateDown, out nearestSpanUp, out nearestSpanDown, ModelAxisIncrement.UNKNOWN, ModelPoint.Tolerance, ToleranceMode.Inclusive))
            //        {
            //            // Allowed Ranges did not contain an exact match for the preferred coordinate. Attempt 
            //            // to move the range either side of the excuded area

            //            // Determine allowed spans within the range of allowable movement
            //            ModelSpan allowedRange = new ModelSpan(
            //                this.PositionAxis,
            //                previousPositionCoordinate + minIntermediateSpacing,
            //                previousPositionCoordinate + maxIntermediateSpacing
            //            );
            //            ModelSpanCollection allowedRangesConstrained = allowedRanges.Copy();
            //            allowedRangesConstrained.Intersect(allowedRange);


            //            if (!allowedRangesConstrained.IsEmpty)
            //            {
            //                // There were some allowable ranges in the range of allowable movement. Find the furthest one
            //                positionCoordinate = allowedRangesConstrained[allowedRangesConstrained.Count - 1].Max;
            //                // TODO: Consider whether to accept a parameter specifying how alignment should be done - furthest spacing, or centered in available range

            //                //positionRangeConstraint = allowedRangesConstrained[allowedRangesConstrained.Count - 1];       // This is allowed movement, not constraint
            //                positionRangeConstraint = allowedRanges.FindSpanAt(positionCoordinate);
            //            }
            //            //else if (!nearestSpanUp.IsEmpty)
            //            //{
            //            //    // It was not possible to place the position candidate within the maximum spacing. Put it as close as possible.
            //            //        positionCoordinate = nearestSpanUp.Min;
            //            //        //positionRangeConstraint = new ModelSpan(this.PositionAxis, positionCoordinate, positionCoordinate);       // This is allowed movement, not constraint
            //            //        positionRangeConstraint = allowedRanges.FindSpanAt(positionCoordinate);
            //            //}
            //            //else if (!nearestSpanDown.IsEmpty)
            //            //{
            //            //    // Skip the position
            //            //    continue;

            //            //    // It was not possible to place the position candidate within the maximum spacing. Put it as close as possible.
            //            //    positionCoordinate = nearestSpanDown.Max;
            //            //    positionRangeConstraint = allowedRanges.FindSpanAt(positionCoordinate);
            //            //}
            //            else
            //            {
            //                // Skip the position
            //                previousPositionCoordinate = positionCoordinate;
            //                continue;
            //            }
            //        }
            //        else
            //        {
            //            positionRangeConstraint = nearestSpanUp;
            //        }

            //        i++;
            //    }
            //}


        }



        //public int FillIntermediatePositions(PositionCandidate fixedPosition1, PositionCandidate fixedPosition2, double maxIntermediateSpacing, double minIntermediateSpacing, ModelSpan rangeConstraint )
        //{
            
        //}





        protected abstract T DoNewIntermediatePosition(double positionCoordinate, ModelSpan positionRangeConstraint);


        #region Implementation of IEnumerable

        /// <summary>
        /// Returns an enumerator that iterates through the collection.
        /// </summary>
        /// <returns>
        /// A <see cref="T:System.Collections.Generic.IEnumerator`1"/> that can be used to iterate through the collection.
        /// </returns>
        /// <filterpriority>1</filterpriority>
        public IEnumerator<T> GetEnumerator()
        {
            this.EnsureSorted();
            return this._items.GetEnumerator();
        }

        /// <summary>
        /// Returns an enumerator that iterates through a collection.
        /// </summary>
        /// <returns>
        /// An <see cref="T:System.Collections.IEnumerator"/> object that can be used to iterate through the collection.
        /// </returns>
        /// <filterpriority>2</filterpriority>
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion


        #region Implementation of ICollection<T>

        /// <summary>
        /// Adds an item to the <see cref="T:System.Collections.Generic.ICollection`1"/>.
        /// </summary>
        /// <param name="item">The object to add to the <see cref="T:System.Collections.Generic.ICollection`1"/>.</param><exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1"/> is read-only.</exception>
        public void Add(T item)
        {
            this._items.Add(item);
            this.InvalidateCachedData();
        }

        /// <summary>
        /// Removes all items from the <see cref="T:System.Collections.Generic.ICollection`1"/>.
        /// </summary>
        /// <exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1"/> is read-only. </exception>
        public void Clear()
        {
            this._items.Clear();
            this.InvalidateCachedData();
        }

        /// <summary>
        /// Determines whether the <see cref="T:System.Collections.Generic.ICollection`1"/> contains a specific value.
        /// </summary>
        /// <returns>
        /// true if <paramref name="item"/> is found in the <see cref="T:System.Collections.Generic.ICollection`1"/>; otherwise, false.
        /// </returns>
        /// <param name="item">The object to locate in the <see cref="T:System.Collections.Generic.ICollection`1"/>.</param>
        public bool Contains(T item)
        {
            return this._items.Contains(item);
        }

        /// <summary>
        /// Copies the elements of the <see cref="T:System.Collections.Generic.ICollection`1"/> to an <see cref="T:System.Array"/>, starting at a particular <see cref="T:System.Array"/> index.
        /// </summary>
        /// <param name="array">The one-dimensional <see cref="T:System.Array"/> that is the destination of the elements copied from <see cref="T:System.Collections.Generic.ICollection`1"/>. The <see cref="T:System.Array"/> must have zero-based indexing.</param><param name="arrayIndex">The zero-based index in <paramref name="array"/> at which copying begins.</param><exception cref="T:System.ArgumentNullException"><paramref name="array"/> is null.</exception><exception cref="T:System.ArgumentOutOfRangeException"><paramref name="arrayIndex"/> is less than 0.</exception><exception cref="T:System.ArgumentException"><paramref name="array"/> is multidimensional.-or-The number of elements in the source <see cref="T:System.Collections.Generic.ICollection`1"/> is greater than the available space from <paramref name="arrayIndex"/> to the end of the destination <paramref name="array"/>.-or-Type <paramref name="T"/> cannot be cast automatically to the type of the destination <paramref name="array"/>.</exception>
        public void CopyTo(T[] array, int arrayIndex)
        {
            this.EnsureSorted();
            this._items.CopyTo(array, arrayIndex);
        }

        /// <summary>
        /// Removes the first occurrence of a specific object from the <see cref="T:System.Collections.Generic.ICollection`1"/>.
        /// </summary>
        /// <returns>
        /// true if <paramref name="item"/> was successfully removed from the <see cref="T:System.Collections.Generic.ICollection`1"/>; otherwise, false. This method also returns false if <paramref name="item"/> is not found in the original <see cref="T:System.Collections.Generic.ICollection`1"/>.
        /// </returns>
        /// <param name="item">The object to remove from the <see cref="T:System.Collections.Generic.ICollection`1"/>.</param><exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.ICollection`1"/> is read-only.</exception>
        public bool Remove(T item)
        {
            if (!this._items.Remove(item))
                return false;

            this.InvalidateCachedData();
            return true;
        }

        /// <summary>
        /// Gets the number of elements contained in the <see cref="T:System.Collections.Generic.ICollection`1"/>.
        /// </summary>
        /// <returns>
        /// The number of elements contained in the <see cref="T:System.Collections.Generic.ICollection`1"/>.
        /// </returns>
        public int Count
        {
            get { return this._items.Count; }
        }

        /// <summary>
        /// Gets a value indicating whether the <see cref="T:System.Collections.Generic.ICollection`1"/> is read-only.
        /// </summary>
        /// <returns>
        /// true if the <see cref="T:System.Collections.Generic.ICollection`1"/> is read-only; otherwise, false.
        /// </returns>
        public bool IsReadOnly
        {
            get { return false; }
        }

        #endregion


        #region Implementation of IList<T>

        /// <summary>
        /// Determines the index of a specific item in the <see cref="T:System.Collections.Generic.IList`1"/>.
        /// </summary>
        /// <returns>
        /// The index of <paramref name="item"/> if found in the list; otherwise, -1.
        /// </returns>
        /// <param name="item">The object to locate in the <see cref="T:System.Collections.Generic.IList`1"/>.</param>
        public int IndexOf(T item)
        {
            this.EnsureSorted();
            return this._items.IndexOf(item);
        }

        /// <summary>
        /// Inserts an item to the <see cref="T:System.Collections.Generic.IList`1"/> at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index at which <paramref name="item"/> should be inserted.</param><param name="item">The object to insert into the <see cref="T:System.Collections.Generic.IList`1"/>.</param><exception cref="T:System.ArgumentOutOfRangeException"><paramref name="index"/> is not a valid index in the <see cref="T:System.Collections.Generic.IList`1"/>.</exception><exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.IList`1"/> is read-only.</exception>
        public void Insert(int index, T item)
        {
            this.EnsureSorted();
            this._items.Insert(index, item);
            this.InvalidateCachedData();
        }

        /// <summary>
        /// Removes the <see cref="T:System.Collections.Generic.IList`1"/> item at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the item to remove.</param><exception cref="T:System.ArgumentOutOfRangeException"><paramref name="index"/> is not a valid index in the <see cref="T:System.Collections.Generic.IList`1"/>.</exception><exception cref="T:System.NotSupportedException">The <see cref="T:System.Collections.Generic.IList`1"/> is read-only.</exception>
        public void RemoveAt(int index)
        {
            this.EnsureSorted();
            this._items.RemoveAt(index);
            this.InvalidateCachedData();
        }

        /// <summary>
        /// Gets or sets the element at the specified index.
        /// </summary>
        /// <returns>
        /// The element at the specified index.
        /// </returns>
        /// <param name="index">The zero-based index of the element to get or set.</param><exception cref="T:System.ArgumentOutOfRangeException"><paramref name="index"/> is not a valid index in the <see cref="T:System.Collections.Generic.IList`1"/>.</exception><exception cref="T:System.NotSupportedException">The property is set and the <see cref="T:System.Collections.Generic.IList`1"/> is read-only.</exception>
        public T this[int index]
        {
            get
            {
                this.EnsureSorted();
                return this._items[index];
            }
            set
            {
                if (value == this._items[index])
                    return;

                this._items[index] = value;
                this.InvalidateCachedData();
            }
        }

        #endregion
    }
}
