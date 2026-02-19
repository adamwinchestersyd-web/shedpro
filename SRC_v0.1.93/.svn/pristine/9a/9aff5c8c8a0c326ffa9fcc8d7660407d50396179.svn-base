using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.Commanding;

namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// Represents a group of openings, between a pair of anchors which are 
    /// distributed evenly between the anchors. OpeningSets are used within OpeningGroups. 
    /// 
    /// Typically an openingGroup will contain all openings between two building 
    /// components (such as a pair of portal frames, or a pair of columns or 
    /// column/mullion pair etc)
    /// </summary>
    public sealed class OpeningSet : IList<OpeningArgs>
    {

        #region Field Declarations

        private OpeningArgs[] _members;
        private Dictionary<Guid, int> _memberIndexes;

        #endregion // Field Declarations



        #region Constructors

        /// <summary>
        /// Returns an opening group containing all members between an anchor
        /// </summary>
        /// <param name="referenceMember"></param>
        /// <returns></returns>
        public static OpeningSet GetCompleteGroupFromOpening(Opening referenceMember) 
        {
            var referenceMemberArgs = referenceMember.ToOpeningCreateCommandArgs();
            return new OpeningSet(referenceMemberArgs);
        }



        public OpeningSet(IList<OpeningArgs> groupMembers, int startindex, int endIndex)
        {
            // STEP 1: Validate Arguments
                if (groupMembers == null)
                {
                    throw new ArgumentNullException("groupMembers");
                }

            // STEP 2: Initialise and populate this collection
                this.DoInitializeCollection(endIndex - startindex + 1);
                int idx = 0;
                for (int index = startindex; index <= endIndex; index++)
                {
                    this.AppendOpeningCreateArgs(groupMembers[index], idx);
                    idx++;
                }

            // STEP 3: Set End anchors for this OpeningSet
                this.End1Anchor = (startindex > 0) 
                    ? groupMembers[startindex - 1]                          // Use previous neighbour opening as end anchor
                    : groupMembers[0].GetEndAnchor(WallEnd.End1);           // Use first opening inner end anchor as end anchor

                this.End2Anchor = (endIndex < groupMembers.Count - 1)
                    ? groupMembers[endIndex + 1]                                            // Use next neighbour opening as end anchor
                    : groupMembers[groupMembers.Count - 1].GetEndAnchor(WallEnd.End2);      // Use last opening inner end anchor as end anchor

        }

        public OpeningSet(IList<OpeningArgs> members) 
            : this(members, 0, members.Count - 1)
        {
        }


        /// <summary>
        /// Initialises an empty OpeningGroup of the specified size
        /// </summary>
        /// <param name="capacity"></param>
        private OpeningSet(int capacity)
        {
            this.DoInitializeCollection(capacity);
        }

        /// <summary>
        /// Initialises a basic opening group containing all 
        /// </summary>
        /// <param name="referenceMember"></param>
        private OpeningSet(OpeningArgs referenceMember)
        {
            // Validate Arguments
                if (referenceMember == null)
                    throw new ArgumentNullException("referenceMember");

            // STEP 2: Begin by initialising end1/end2 to the anchors used by the reference member
                this.End1Anchor = Opening.GetEndAnchor(referenceMember, WallEnd.End1);
                this.End2Anchor = Opening.GetEndAnchor(referenceMember, WallEnd.End2);

            // STEP 3: Get list of openings in the group to the "left" of this one
                List<Opening> openingsBefore = Opening.GetAdjacentOpenings(WallEnd.End1, referenceMember.PreviousOpening, breakAtLockedOpenings:false, includeOpeningInResult:true);

            // STEP 4: Get list of openings in the group to the "right" of this one
                List<Opening> openingsAfter = Opening.GetAdjacentOpenings(WallEnd.End2, referenceMember.NextOpening, breakAtLockedOpenings: false, includeOpeningInResult: true);

            // STEP 5: Combine results
                this.DoInitializeCollection(openingsBefore.Count + openingsAfter.Count + 1);
                int idx = 0;

                // 5a) Append openings "under" the specified reference opening
                openingsBefore.Reverse();
                idx = this.AppendOpeningCreateArgs(openingsBefore, idx);

                // 5b) Append the specified reference opening
                idx = this.AppendOpeningCreateArgs(referenceMember, idx);

                // 5c) Append openings "above" the specified reference member
                idx = this.AppendOpeningCreateArgs(openingsAfter, idx);
        }


        //public OpeningGroup(OpeningCreateCommandArgs referenceMember, bool breakAtLockedOpenings = true)
        //{
        //    // Validate Arguments
        //        if (referenceMember == null)
        //            throw new ArgumentNullException("referenceMember");

        //    // STEP 1: If reference member is locked, then it is in a group alone
        //        if (breakAtLockedOpenings)
        //        {
        //            if (Opening.GetPositionIsLocked(referenceMember))
        //            {
        //                this.DoInitializeCollection(1);
        //                this.AppendOpeningCreateArgs(referenceMember, 0);
        //                return;
        //            }
        //        }

        //    // STEP 2: Begin by initialising end1/end2 to the anchors used by the reference member
        //        this.End1Anchor = Opening.GetEndAnchor(referenceMember, WallEnd.End1);
        //        this.End2Anchor = Opening.GetEndAnchor(referenceMember, WallEnd.End2);


        //    // STEP 3: Get list of openings in the group to the "left" of this one
        //        List<Opening> openingsBefore = Opening.GetAdjacentOpenings(WallEnd.End1, referenceMember.PreviousOpening, breakAtLockedOpenings:breakAtLockedOpenings, includeOpeningInResult:true);
        //        if (breakAtLockedOpenings)
        //        {
        //            Opening lastNeighbor = GetLastOpeningNeighbor(referenceMember, openingsBefore, WallEnd.End1);
        //            if (lastNeighbor != null && Opening.GetPositionIsLocked(lastNeighbor))
        //            {
        //                this.End1Anchor = lastNeighbor;
        //            }
        //        }

        //    // STEP 4: Get list of openings in the group to the "right" of this one
        //        List<Opening> openingsAfter = Opening.GetAdjacentOpenings(WallEnd.End2, referenceMember.NextOpening, breakAtLockedOpenings: breakAtLockedOpenings, includeOpeningInResult: true);
        //        if (breakAtLockedOpenings)
        //        {
        //            Opening lastNeighbor = GetLastOpeningNeighbor(referenceMember, openingsAfter, WallEnd.End2);
        //            if (lastNeighbor != null && Opening.GetPositionIsLocked(lastNeighbor))
        //            {
        //                this.End2Anchor = lastNeighbor;
        //            }
        //        }

        //    // STEP 5: Combine results
        //        this.DoInitializeCollection(openingsBefore.Count + openingsAfter.Count + 1);
        //        int idx = 0;

        //        // 5a) Append openings "under" the specified reference opening
        //        openingsBefore.Reverse();
        //        idx = this.AppendOpeningCreateArgs(openingsBefore, idx);

        //        // 5b) Append the specified reference opening
        //        idx = this.AppendOpeningCreateArgs(referenceMember, idx);

        //        // 5c) Append openings "above" the specified reference member
        //        idx = this.AppendOpeningCreateArgs(openingsAfter, idx);
        //}


        #endregion // Constructors
       







        private void DoInitializeCollection(int size)
        {
            this._members = new OpeningArgs[size];
            this._memberIndexes = new Dictionary<Guid, int>(size);
        }


        private int AppendOpeningCreateArgs(IList<Opening> items, int startIndex)
        {
            if (items == null)
                return startIndex;

            int index = startIndex;
            for (int i = 0; i < items.Count; i++)
            {
                index = this.AppendOpeningCreateArgs(items[i].ToOpeningCreateCommandArgs(), index);
            }

            return index;
        }


        private int AppendOpeningCreateArgs(OpeningArgs itemArgs, int index)
        {
            _members[index] = itemArgs;
            _memberIndexes[itemArgs.Id] = index;
            itemArgs.ParentSet = this;

            if (index > 0)
            {
                _members[index - 1].NextOpeningArgs = _members[index];
                _members[index].PreviousOpeningArgs = _members[index - 1];
            }

            return index + 1;
        }




        #region Public Properties

        public ModelAxis Axis
        {
            get { return this._members.Length > 0 ? this._members[0].Wall.Axis : ModelAxis.NONE; }
        }


        public double AnchorsDistance
        {
            get { return Math.Abs(this.End2AnchorCoordinate - this.End1AnchorCoordinate); }
        }

        public IAnchor End1Anchor { 
            get;
            private set;
        }

        public double End1AnchorCoordinate
        {
            get
            {
                if (this.End1Anchor == null)
                    return double.NaN;

                return (this.Axis == ModelAxis.X)
                           ? this.End1Anchor.GetAnchorCoordinate(ModelAxisDirection.Right)
                           : this.End1Anchor.GetAnchorCoordinate(ModelAxisDirection.Front);
            }
        }

        public IAnchor End2Anchor
        {
            get;
            private set;
        }

        public double End2AnchorCoordinate
        {
            get
            {
                if (this.End2Anchor == null)
                    return double.NaN;

                return (this.Axis == ModelAxis.X)
                           ? this.End2Anchor.GetAnchorCoordinate(ModelAxisDirection.Left)
                           : this.End2Anchor.GetAnchorCoordinate(ModelAxisDirection.Rear);
            }
        }

        #endregion // Public Properties


        #region Public Methods

        //public double GetHCoordinateFor(OpeningCreateCommandArgs openingArgs)
        //{
        //    // STEP 1: Check Arguments
        //        if (!this.Contains(openingArgs))
        //            throw new ArgumentOutOfRangeException("opening", "This Opening Group does not contain the specified opening!");

        //    // STEP 2: Check State
        //        double end1AnchorCoord = this.End1AnchorCoordinate;
        //        if (double.IsNaN(end1AnchorCoord))
        //            return double.NaN;

        //    // STEP 3: Count "left" from the specified opening, totalling up any fixed and variable gaps encountered
        //        int openingIdx = this.IndexOf(openingArgs);
        //        double distributedGap = this.OpeningSetsFreeSpace / (this.OpeningSetsCount + 1);

        //        double hCoordOffset = 0.0;
        //        for (int idx = openingIdx; idx >= 0; idx--)
        //        {
        //            var currentOpening = this._members[idx];

        //            hCoordOffset += currentOpening.Width;
        //            hCoordOffset += (currentOpening.PreviousOpeningOffsetIsLocked)
        //                                ? currentOpening.PreviousOpeningOffset
        //                                : distributedGap;
        //        }

        //    // STEP 4: The full width of the reference opening will have been included. As the 
        //    //         result is meant to be a coordinate at the centre of the reference 
        //    //         opening we will conclude by subtracting half its width.
        //        hCoordOffset -= openingArgs.Width / 2.0;

        //    // RETURN: The calculated HCoordinate for the specified opening
        //    return end1AnchorCoord + hCoordOffset;
        //}

        //public void RefreshPositions(Dictionary<Guid, OpeningCreateCommandArgs> openingArgsProcessed)
        //{
        //    Dictionary<Guid, OpeningCreateCommandArgs> openingArgsProcessed = new Dictionary<Guid, OpeningCreateCommandArgs>(this.Count);

        //    foreach (var openingArgs in this)
        //    {
        //        this.DoRefreshPosition(openingArgs, openingArgsProcessed);
        //    }
        //}

        public void RefreshHPositions(Dictionary<Guid,OpeningArgs> openingArgsProcessed)
        {
            // STEP 1: Ensure that spacing information is current
                this.DoRefreshOpeningSetInformation();

            // STEP 2: Iterate over opening args
                foreach (OpeningArgs openingArgs in this)
                {
                    this.RefreshHPosition(openingArgs, openingArgsProcessed);
                }

            // STEP 3: Adjust H Position Offsets if necessary
                //double freeSpace = this.OpeningSetsFreeSpace;
                
        }


        /// <summary>
        /// Re-calculate the HCoordinate (position) for this opening
        /// </summary>
        /// <param name="openingArgs"></param>
        /// <param name="openingArgsProcessed"> </param>
        public bool RefreshHPosition(OpeningArgs openingArgs, Dictionary<Guid,OpeningArgs> openingArgsProcessed)
        {
            // STEP 1: Check Arguments
                //if (!this.Contains(openingArgs))
                //    throw new ArgumentOutOfRangeException("openingArgs", "This Opening Group does not contain the specified opening!");

                // 1a) ABORT if opening has already been processed
                    if (openingArgsProcessed.ContainsKey(openingArgs.Id))
                    {
                        return true;
                    }
                    
                // 1b) FLAG opening as processed
                    openingArgsProcessed.Add(openingArgs.Id, openingArgs);

            // STEP 2: Delegate to work method
                return this.DoRefreshHPosition(openingArgs, openingArgsProcessed);
        }


        private bool DoRefreshHPosition(OpeningArgs openingArgs, Dictionary<Guid, OpeningArgs> openingArgsProcessed) 
        {
            // STEP 2: Handle "Fixed" positions
                // 2a) Locked to Anchor
                    if (DoRefreshPositionFromLockedEndAnchor(openingArgs, WallEnd.End1))
                    {
                        // RETURN: Success
                        return true;
                    }
                    if (DoRefreshPositionFromLockedEndAnchor(openingArgs, WallEnd.End2))
                    {
                        // RETURN: Success
                        return true;
                    }

                // 2b) Locked to previous opening
                    if ((openingArgs.PreviousOpeningOffsetIsLocked) && (openingArgs.PreviousOpening != null))
                    {
                        // Ensure that the previous opening has a current position
                        if (openingArgs.PreviousOpeningArgs != null)
                        {
                            this.RefreshHPosition(openingArgs.PreviousOpeningArgs, openingArgsProcessed);
                        }

                        // This is needed, because if the OpeningGroup is created with the breakAtLockedOpenings 
                        // argument set to TRUE, then the first opening in the group may have a PreviousOpening != null 
                        // and a PreviousOpeningArgs that is null (as the previous opening is excluded from the group).
                        double previousOpeningEnd2H = openingArgs.PreviousOpeningArgs != null
                            ? openingArgs.PreviousOpeningArgs.End2HCoordinate
                            : openingArgs.PreviousOpening.HCoordinateEffective + (openingArgs.PreviousOpening.Width / 2.0);

                        //var previousOpeningBounds = openingArgs.PreviousOpening.GetBounds(WallBoundsType.Sheeting);
                        //openingArgs.HCoordinateEffective = previousOpeningBounds.HMax + openingArgs.PreviousOpeningOffset + (openingArgs.Width / 2.0);
                        openingArgs.HCoordinateEffective = previousOpeningEnd2H + openingArgs.PreviousOpeningOffset + (openingArgs.Width / 2.0);

                        // RETURN: Success
                        return true;
                    }

                // 2c) Locked to next opening, where next opening is locked to an anchor
                    // We likely need to trace along openings and determine whether they are implicitly locked
                    var nextOpeningArgs = openingArgs.NextOpeningArgs;
                    if (
                            (nextOpeningArgs != null) &&
                            (nextOpeningArgs.PreviousOpeningOffsetIsLocked) &&
                            openingArgs.GetLinkedSetNeighborsLock(WallEnd.End2)
                       )
                    {
                        // Ensure that the next opening has a current position
                        this.RefreshHPosition(nextOpeningArgs, openingArgsProcessed);

                        // This is a special case scenario to handle a case where the next adjacent 
                        // opening is "fixed" (in relation to the anchors) and its PreviousOpeningOffsetIsLocked 
                        // property is true. 
                        // This opening will be in a different group to the next adjacent opening and will thus 
                        // (otherwise) ignore the lock from that opening - as it is in a different group. 
                        // This allows some "forward looking" to override normal in-group behaviour.

                        openingArgs.HCoordinateEffective = nextOpeningArgs.End1HCoordinate - nextOpeningArgs.PreviousOpeningOffset - (openingArgs.Width / 2.0);

                        //var nextOpeningBounds = this.NextOpening.GetBounds(WallBoundsType.Sheeting);
                        //this.HCoordinateEffective = nextOpeningBounds.HMin - this.NextOpening.PreviousOpeningOffset - (this.Width / 2.0);

                        // RETURN: Success
                        return true;
                    }

                
            // STEP 3: Perform automatic positioning (in the absence of locked dimensions)
                // 3a) Check State
                    double end1AnchorCoord = this.End1AnchorCoordinate;
                    if (double.IsNaN(end1AnchorCoord))
                    {
                        // RETURN: Unable to update coordinate
                        return false;
                    }

                // 3b) Count "left" from the specified opening, totalling up any fixed and variable gaps encountered
                    int openingIdx = this.IndexOf(openingArgs);
                    double distributedGap = this.OpeningSetsFreeSpace / (this.OpeningSetsCount + 1);

                    double hCoordOffset = 0.0;
                    for (int idx = openingIdx; idx >= 0; idx--)
                    {
                        var currentOpening = this._members[idx];

                        hCoordOffset += currentOpening.Width;
                        hCoordOffset += (currentOpening.PreviousOpeningOffsetIsLocked)
                                            ? currentOpening.PreviousOpeningOffset
                                            : distributedGap;
                    }

                // 3c) The full width of the reference opening will have been included. As the 
                //     result is meant to be a coordinate at the centre of the reference 
                //     opening we will conclude by subtracting half its width.
                    hCoordOffset -= openingArgs.Width / 2.0;

                // 3d) Set calculated HCoordinate for the specified opening
                    openingArgs.HCoordinate = end1AnchorCoord + hCoordOffset;

            // STEP 4: Adjust Horizontal Offset if necessary
                if (openingArgs.End1JambHSize != openingArgs.End2JambHSize)
                {
                    double hMin = openingArgs.End1HCoordinate - openingArgs.End1JambHSize;
                    double hMax = openingArgs.End2HCoordinate + openingArgs.End2JambHSize;

                    if (hMin < this.End1AnchorCoordinate)
                    {
                        openingArgs.HCoordinateOffset = Math.Min(
                            Math.Abs(openingArgs.End1JambHSize - openingArgs.End2JambHSize) / 2.0,
                            this.End1AnchorCoordinate - hMin
                        );
                    }
                    else if (hMax > this.End2AnchorCoordinate)
                    {
                        openingArgs.HCoordinateOffset = Math.Min(
                            Math.Abs(openingArgs.End2JambHSize - openingArgs.End1JambHSize) / -2.0,
                            this.End2AnchorCoordinate - hMax // Negative offset
                        );
                    }
                    else
                    {
                        //openingArgs.HCoordinateOffset = 0;
                    }
                }


            // RETURN: Success
            return true;
        }


        private bool DoRefreshPositionFromLockedEndAnchor(OpeningArgs openingArgs, WallEnd openingEnd)
        {
            double hCoordinateEffective;
            if (OpeningArgs.TryGetPositionFromLockedEndAnchor(openingArgs, openingEnd, openingArgs.Width, out hCoordinateEffective))
            {
                openingArgs.HCoordinateEffective = hCoordinateEffective;
                return true;
            }

            // RETURN: No locked anchors
            return false;
        }

        #endregion // Public Methods


        #region Private Methods


        private static Opening GetLastOpeningNeighbor(OpeningArgs referenceMember, List<Opening> groupNeighborOpenings, WallEnd neighborEnd)
        {
            // STEP 1: If there are no group members neighbouring the reference 
            //         member, then return the immediate neighbour of the 
            //         reference member (which may be outside the group)
            if (groupNeighborOpenings == null || groupNeighborOpenings.Count == 0)
            {
                return referenceMember.GetAdjacentOpening(neighborEnd);
            }

            // STEP 2: Take the furthest group neighbour and return its immediate 
            //         neighbour (if it has one)
                Opening lastOpening = groupNeighborOpenings[groupNeighborOpenings.Count - 1];
                return (lastOpening != null) 
                    ? lastOpening.GetAdjacentOpening(neighborEnd) 
                    : null;
        }

        #endregion // Private Methods



        /// <summary>
        /// Returns the total number of opening "sets". An opening set is one or more 
        /// openings that must move together as a single "unit" (e.g. a pair of openings 
        /// with a locked dimension between them, a single opening with no locked 
        /// dimensions either side of it, or a trio of openings each with locked 
        /// dimensions between them).
        /// </summary>
        public int OpeningSetsCount
        {
            get
            {
                EnsureOpeningSubsets();
                return _subsetsCount;
            }
        }

        public double OpeningSetsTotalWidth
        {
            get
            {
                EnsureOpeningSubsets();
                return _subsetsTotalWidth;
            }
        }

        public double OpeningSetsFreeSpace
        {
            get
            {
                double widthAvailable = this.AnchorsDistance;
                if (double.IsNaN(widthAvailable))
                    return double.NaN;

                EnsureOpeningSubsets();

                return widthAvailable - _subsetsTotalWidth;
            }
        }


        private bool _subsetsInformationIsSet = false;
        private double _subsetsTotalWidth;
        private int _subsetsCount;

        public void EnsureOpeningSubsets(bool forceRefresh = false)
        {
            if (!forceRefresh && this._subsetsInformationIsSet) 
                return;

            this.DoRefreshOpeningSetInformation();
        }




        private void DoRefreshOpeningSetInformation()
        {
            // STEP 1: Initialise results
                _subsetsTotalWidth = 0.0;
                _subsetsCount = 0;

            // STEP 2: Determine total combined width of all openings, and sets of 
            //         openings (i.e. openings that have a locked dimension between 
            //         them, forcing them to move as one)
                double currentOpeningSetWidth = 0.0;
                for (int idx = this.Count - 1; idx >= 0; idx--)
                {
                    var currentOpening = this._members[idx];

                    // Include width of current opening in the current set.
                    currentOpeningSetWidth += currentOpening.Width;

                    // If gap between this and "next" opening (previous member/member to 
                    // the "left") is fixed then we include the gap and accumulate the 
                    // width of the "next" opening into the current set - thereby treating 
                    // the openings and gap(s) as a single fixed-size unit.
                    if (currentOpening.PreviousOpeningOffsetIsLocked)
                    {
                        currentOpeningSetWidth += currentOpening.PreviousOpeningOffset;
                        continue;
                    }

                    // We can only get here if the distance to the "next" (previous) 
                    // member is "free space"
                    _subsetsTotalWidth += currentOpeningSetWidth;

                    // Reset current set.
                    currentOpeningSetWidth = 0.0;
                    _subsetsCount++;
                }

                if (currentOpeningSetWidth > 0.0)
                {
                    _subsetsTotalWidth += currentOpeningSetWidth;
                    //_setsCount++;
                }

            // FLAG: Opening Sets data generated
            _subsetsInformationIsSet = true;
        }




        public int IndexOf(OpeningArgs item)
        {
            if (item == null)
                throw new ArgumentNullException("item");

            return this._memberIndexes[item.Id];
        }

        public void Insert(int index, OpeningArgs item)
        {
            throw new NotSupportedException();
        }

        public void RemoveAt(int index)
        {
            throw new NotSupportedException();
        }

        public OpeningArgs this[int index]
        {
            get { return this._members[index]; }
            set
            {
                throw new NotSupportedException();
            }
        }

        public void Add(OpeningArgs item)
        {
            throw new NotSupportedException();
        }

        public void Clear()
        {
            throw new NotSupportedException();
        }

        public bool Contains(Opening existingItem)
        {
            return this._memberIndexes.ContainsKey(existingItem.Id);
        }

        public bool Contains(OpeningArgs item)
        {
            return this._memberIndexes.ContainsKey(item.Id);
        }

        public void CopyTo(OpeningArgs[] array, int arrayIndex)
        {
            Array.Copy(this._members, arrayIndex, array, 0, _members.Length - arrayIndex);
        }

        public int Count
        {
            get { return this._members.Length; }
        }

        public bool IsReadOnly
        {
            get { return true; }
        }

        public bool Remove(OpeningArgs item)
        {
            throw new NotSupportedException();
        }

        public IEnumerator<OpeningArgs> GetEnumerator()
        {
            return ((IEnumerable<OpeningArgs>)this._members).GetEnumerator();
            //foreach (OpeningCreateCommandArgs item in this._members)
            //{
            //    yield return item;
            //}
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return this._members.GetEnumerator();
        }
    }
}
