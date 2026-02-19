using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using ForeSite.Designer.Commanding;

namespace ForeSite.Designer.BuildingModel
{
    public sealed class OpeningGroupCollection : Collection<OpeningGroup>
    {
        private Dictionary<Guid, OpeningGroup> _openingGroupsByOpeningId;

        public OpeningGroupCollection()
        {
        }

        protected override void InsertItem(int index, OpeningGroup item)
        {
            base.InsertItem(index, item);
            this.InvalidateCachedData();
        }

        protected override void SetItem(int index, OpeningGroup item)
        {
            base.SetItem(index, item);
            this.InvalidateCachedData();
        }

        protected override void RemoveItem(int index)
        {
            base.RemoveItem(index);
            this.InvalidateCachedData();
        }


        public IDictionary<Guid, OpeningGroup> OpeningGroupsByOpeningId
        {
            get
            {
                if (this._openingGroupsByOpeningId == null)
                {
                    this.DoRefreshOpeningGroupsByOpeningId();
                }

                return this._openingGroupsByOpeningId;
            }
        }

        private void InvalidateCachedData()
        {
            this._openingGroupsByOpeningId = null;
        }


        private void DoRefreshOpeningGroupsByOpeningId()
        {
            this._openingGroupsByOpeningId = new Dictionary<Guid, OpeningGroup>();

            foreach (OpeningGroup group in this)
            {
                foreach (OpeningArgs openingArgs in group.OpeningsByOrder)
                {
                    this._openingGroupsByOpeningId[openingArgs.Id] = group;
                }
            }
        }

    }


    /// <summary>
    /// An OpeningGroup is a collection of openings (represented by OpeningCreateCommandArgs), 
    /// which occurs between two building components, such as a pair of portal frames, or a 
    /// pair of columns or a column/mullion pair etc.
    /// 
    /// Each OpeningGroup may contain a number of OpeningSets, which are openings that are 
    /// either: to be evenly spaced between two points, or that are locked in a 
    /// fixed position
    /// </summary>
    public sealed class OpeningGroup : Collection<OpeningSet>
    {
        #region Static Helper Methods


        /// <summary>
        /// Returns a list of OpeningGroups containing all of the specified openings.
        /// </summary>
        /// <param name="openings"></param>
        /// <returns></returns>
        public static OpeningGroupCollection GetOpeningGroups(IEnumerable<Opening> openings)
        {
            OpeningGroupCollection result = new OpeningGroupCollection();

            foreach (Opening opening in openings)
            {
                if (result.OpeningGroupsByOpeningId.ContainsKey(opening.Id))
                    continue;

                result.Add(new OpeningGroup(opening));
            }

            return result;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="referenceOpening"></param>
        /// <returns></returns>
        public static OpeningArgs[] GetGroupOpeningArgs(Opening referenceOpening)
        {
            OpeningArgs[] result;
            Dictionary<Guid, OpeningArgs> openingArgsById;

            GetGroupOpeningArgs(referenceOpening, out result, out openingArgsById);

            return result;
        }


        public static int GetGroupOpeningArgs(Opening referenceOpening, out OpeningArgs[] openingArgsByOrder, out Dictionary<Guid,OpeningArgs> openingArgsById)
        {
            // STEP 1: Get list of openings in the group to the "left" and "right" of the reference opening
                List<Opening> openingsBefore = Opening.GetAdjacentOpenings(WallEnd.End1, referenceOpening.PreviousOpening, breakAtLockedOpenings: false, includeOpeningInResult: true);
                List<Opening> openingsAfter = Opening.GetAdjacentOpenings(WallEnd.End2, referenceOpening.NextOpening, breakAtLockedOpenings: false, includeOpeningInResult: true);

            // STEP 2: Prepare result
                int memberCount = openingsBefore.Count + openingsAfter.Count + 1;
                openingArgsByOrder = new OpeningArgs[memberCount];
                openingArgsById = new Dictionary<Guid, OpeningArgs>(memberCount);

            // STEP 3: Append openings before, reference member, and openings after
                int idx = 0;

                // 3a) Append openings before (in reverse of list order as the openings are 
                //     ordered downwards "away" from the reference member and we want them in 
                //     ascending coordinate order)
                    for (int index = openingsBefore.Count - 1; index >= 0; index--)
                    {
                        Opening opening = openingsBefore[index];
                        OpeningArgs openingArgs = opening.ToOpeningCreateCommandArgs();
                        openingArgsByOrder[idx] = openingArgs;
                        openingArgsById[opening.Id] = openingArgs;
                        idx++;
                    }

                // 3b) Append Reference Member
                    openingArgsByOrder[idx] = referenceOpening.ToOpeningCreateCommandArgs();
                    openingArgsById[referenceOpening.Id] = openingArgsByOrder[idx];
                    idx++;

                // 3c) Append openings after
                    foreach (var opening in openingsAfter)
                    {
                        OpeningArgs openingArgs = opening.ToOpeningCreateCommandArgs();
                        openingArgsByOrder[idx] = openingArgs;
                        openingArgsById[opening.Id] = openingArgs;
                        idx++;
                    }
                
            // STEP 4: Create links between OpeningArgs
                for (int index = 0; index < openingArgsByOrder.Length; index++)
                {
                    OpeningArgs member = openingArgsByOrder[index];
                    member.PreviousOpeningArgs = GetCachedOpeningArgs(member.PreviousOpening, openingArgsById);
                    member.NextOpeningArgs = GetCachedOpeningArgs(member.NextOpening, openingArgsById);
                }

            // RETURN: Number of openings in group
            return memberCount;
        }

        private static OpeningArgs GetCachedOpeningArgs(Opening opening, Dictionary<Guid, OpeningArgs> openingArgsById, bool raiseNotFoundErrors = true)
        {
            if (opening == null)
            {
                // RETURN: NO OPENING
                return null;
            }

            OpeningArgs result;
            if (!openingArgsById.TryGetValue(opening.Id, out result))
            {
                if (raiseNotFoundErrors)
                {
                    throw new Exception("Internal Error. Opening passed to GetCachedOpeningArgs() has not been converted into OpeningCreateCommandArgs ans cached");
                }

                // RETURN: NOT FOUND
                return null;
            }

            // RETURN: Cached args
            return result;
        }

        #endregion // Static Helper Methods


        #region Instance Members

        #region Fields

        private Dictionary<Guid, OpeningArgs> _openingsById;
        private List<OpeningArgs> _openingsByOrder;

        private int? _openingsCount;

        #endregion // Fields


        #region Constructors

        public OpeningGroup()
        {
        }

        public OpeningGroup(Opening referenceOpening)
        {
            // Validate Arguments
                if (referenceOpening == null)
                    throw new ArgumentNullException("referenceOpening");

            // STEP 2: Begin by initialising end1/end2 to the anchors used by the reference member
                //IAnchor globalEnd1Anchor = Opening.GetEndAnchor(referenceOpening, WallEnd.End1);
                //IAnchor globalEnd2Anchor = Opening.GetEndAnchor(referenceOpening, WallEnd.End2);

            // STEP 3: Get all OpeningArgs in "run" of openings
                OpeningArgs[] membersByOrder;
                Dictionary<Guid, OpeningArgs> membersById;

                int memberCount = GetGroupOpeningArgs(referenceOpening, out membersByOrder, out membersById);

            // STEP 4: Split members into sets
                int setStartIndex = 0;
                int index = 0;

                while (index < membersByOrder.Length)
                {
                    OpeningArgs member = membersByOrder[index];

                    if (member.HCoordinateMode == OpeningPositionMode.SpecifiedPosition)
                    {
                        // This opening, or one that it is locked to, has a locked position. We will create an 
                        // OpeningSet around this group of openings

                        // Get other members "linked" to the current member. These should only be on the "right" of the member
                        OpeningArgs[] memberLinkedGroup = member.LinkedSet;
                        if (memberLinkedGroup.Length < 1 || memberLinkedGroup[0] != member)
                        {
                            throw new Exception("Unexpected OpeningCreateCommandArgs.LinkedSet during Opening Group population. Expected only linked members to the right of the target opening");
                        }

                        // Close off the previous set first
                        if (index > setStartIndex)
                        {
                            this.AppendSet(membersByOrder, setStartIndex, index - 1);
                        }

                        // Append a set containing the locked opening and any openings directly linked to it
                        setStartIndex = index;
                        index = setStartIndex + memberLinkedGroup.Length - 1;
                        this.AppendSet(membersByOrder, setStartIndex, index);
                        
                        index++;
                        setStartIndex = index;
                        continue;
                    }

                    index++;
                }

                // Close off any open set
                if (index > setStartIndex)
                {
                    this.AppendSet(membersByOrder, setStartIndex, index - 1);
                }
        }


        public void AppendSet(IList<OpeningArgs> openings, int startIndex, int endIndex)
        {
            var set = new OpeningSet(openings, startIndex, endIndex);
            foreach (OpeningArgs opening in set)
            {
                opening.ParentGroup = this;
            }

            this.Add(set);
        }

        #endregion // Constructors


        #region Public methods


        /// <summary>
        /// Refreshes width/height and horizontal (and soon vertical) positions of openings
        /// </summary>
        public void RefreshPositions()
        {
            /*
             * PASS 1: Calculate width available
             * PASS 2: Calculate max width possible (with existing drive type)
             * PASS 3: Calculate H position
             * 
             * PASS 4: Calculate max height possible
             * PASS 5: Update Drive type					* FLAG changed / need for recalculate?
             * PASS 6: Recalculate width available
             * PASS 7: Recalculate max width possible
             * 
             * PASS 8: Recalculate H position
             * PASS 9: Recalculate max height possible
             */

            // STEP 1: Get basic width for all openings
                // Pass 1: Fixed Width
                foreach (OpeningArgs openingArgs in this.OpeningsByOrder)
                {
                    if (!openingArgs.IsDynamicWidth)
                    {
                        openingArgs.RefreshWidth();
                    }
                }

                // Pass 2: Dynamic Width
                foreach (OpeningArgs openingArgs in this.OpeningsByOrder)
                {
                    if (openingArgs.IsDynamicWidth)
                    {
                        openingArgs.RefreshWidth();
                    }
                }

            // STEP 2: Set initial H position for every opening
                this.DoRefreshHPositions();

            // STEP 3: Refresh Height (which may trigger width and/or clearance refresh in some openings)
                foreach (OpeningArgs openingArgs in this.OpeningsByOrder)
                {
                    openingArgs.RefreshHeight();        // This may refresh the width (depending on the door series that ends up in use after height is refreshed)
                    //openingArgs.RefreshYPosition();
                }

            // STEP 4: Revisit openings to ensure any changes relating to the established 
            //         height can take effect (these may influence choice of RAD drive etc, which may 
            //         in turn influence required clearance either side, which may influence maximum 
            //         width for auto width openings)
                foreach (OpeningArgs openingArgs in this.OpeningsByOrder)
                {
                    openingArgs.RefreshWidth();
                }

            // STEP 5: Refresh horizontal positions again (in case width of any dynamic openings changed)
            this.DoRefreshHPositions();

        }


        #endregion // Public Methods


        #region Openings Indexes

        public bool ContainsOpening(Opening opening)
        {
            if (opening == null)
                throw new ArgumentNullException("opening");

            if (opening.Id == Guid.Empty)
                return false;

            return this.ContainsOpening(opening.Id);
        }

        public bool ContainsOpening(OpeningArgs openingArgs)
        {
            if (openingArgs == null)
                throw new ArgumentNullException("openingArgs");

            if (openingArgs.Id == Guid.Empty)
                return false;

            return this.ContainsOpening(openingArgs.Id);
        }

        public bool ContainsOpening(Guid openingId)
        {
            return this._openingsById.ContainsKey(openingId);
        }

        public int OpeningsCount
        {
            get
            {
                if (this._openingsCount == null)
                {
                    this._openingsCount = this.OpeningsByOrder.Count;
                }

                return this._openingsCount.Value;
            }
        }

        public IList<OpeningArgs> OpeningsByOrder
        {
            get
            {
                if (this._openingsByOrder == null)
                {
                    this._openingsByOrder = new List<OpeningArgs>();
                    foreach (OpeningSet group in this)
                    {
                        foreach (OpeningArgs member in group)
                        {
                            this._openingsByOrder.Add(member);
                        }
                    }
                }
                return this._openingsByOrder;
            }
        }
        public IDictionary<Guid, OpeningArgs> OpeningsById
        {
            get
            {
                if (this._openingsById == null)
                {
                    this._openingsById = new Dictionary<Guid, OpeningArgs>(this.OpeningsCount);
                    foreach (OpeningArgs member in this.OpeningsByOrder)
                    {
                        if (member.Id == Guid.Empty)
                            continue;

                        this._openingsById[member.Id] = member;
                    }
                }

                return this._openingsById;
            }
        }


        public void InvalidateOpeningsIndexes()
        {
            this._openingsById = null;
            this._openingsByOrder = null;
            this._openingsCount = null;
        }

        #endregion // Openings Indexes


        #region Collection Hooks

        protected override void InsertItem(int index, OpeningSet item)
        {
            base.InsertItem(index, item);
            this.InvalidateOpeningsIndexes();
        }

        protected override void SetItem(int index, OpeningSet item)
        {
            base.SetItem(index, item);
            this.InvalidateOpeningsIndexes();
        }

        protected override void RemoveItem(int index)
        {
            base.RemoveItem(index);
            this.InvalidateOpeningsIndexes();
        }

        protected override void ClearItems()
        {
            base.ClearItems();
            this.InvalidateOpeningsIndexes();
        }

        #endregion // Collection Hooks


        #region Private Methods

        private void DoRefreshHPositions()
        {
            // Pass 1: All fixed position openings
            Dictionary<Guid, OpeningArgs> openingsProcessed = new Dictionary<Guid, OpeningArgs>();
            foreach (OpeningArgs openingArgs in this.OpeningsByOrder)
            {
                if (!openingArgs.AnchorLinksContainsLock) 
                    continue;

                var openingSet = openingArgs.ParentSet;
                if (openingSet == null) 
                    continue;

                openingSet.RefreshHPosition(openingArgs, openingsProcessed);

                //openingArgs.RefreshHPosition();
                //openingsProcessed[openingArgs.Id] = openingArgs;
            }

            // Pass 2: Intermediate openings
            // Ensure that spacing information is up to date for each opening
            foreach (OpeningSet openingSet in this)
            {
                openingSet.EnsureOpeningSubsets(forceRefresh: true);
            }

            // Refresh Horizontal positions
            foreach (OpeningSet openingSet in this)
            {
                openingSet.RefreshHPositions(openingsProcessed);
            }

        }

        #endregion // Private Methods


        #endregion // Instance Members


        #region DISCARDS

        //private static bool DoTryAppendOpeningSet(IList<OpeningCreateCommandArgs> allMembers, IList<OpeningCreateCommandArgs> linkedMembers)
        //{

        //}


        //private static void GetSetsFromOpeningStartGroup(OpeningGroupCollection result, ref List<OpeningCreateCommandArgs> groupMembersWorking, OpeningCreateCommandArgs currentMember)
        //{
        //    if (groupMembersWorking != null && groupMembersWorking.Count > 0)
        //    {
        //        result.Add(new OpeningGroup(groupMembersWorking));
        //    }

        //    groupMembersWorking = new List<OpeningCreateCommandArgs>();
        //    groupMembersWorking.Add(currentMember);
        //}




        //public OpeningGroupCollection(IEnumerable<Opening> openings, bool breakAtLockedMembers = false)
        //{
        //    if (openings == null)
        //        throw new ArgumentNullException("openings");

        //    // STEP 1: Initialise working variables
        //        this._openingsById = new Dictionary<Guid, OpeningCreateCommandArgs>();
        //        this._openingsByOrder = new List<OpeningCreateCommandArgs>();

        //    // STEP 2: Iterate over openings and instantiate groups accordingly
        //        int openingsCount = 0;
        //        foreach (var opening in openings)
        //        {
        //            openingsCount++;

        //            // SKIP: If this opening is a member of a group that has already been initialised
        //            if (this._openingsById.ContainsKey(opening.Id))
        //                continue;

        //            // Create opening group
        //            var openingGroup = new OpeningGroup(opening, breakAtLockedMembers);

        //            // Record all members of group so that we do not create duplicate groups
        //            foreach (OpeningCreateCommandArgs groupedOpening in openingGroup)
        //            {
        //                this._openingsById.Add(groupedOpening.Id, groupedOpening);
        //                this._openingsByOrder.Add(groupedOpening);
        //            }

        //            // APPEND: new group to result
        //            this.Add(openingGroup);
        //        }

        //    // STEP 3: Where groups are broken due to locked openings, add references between groups
        //        if (breakAtLockedMembers)   // We can skip this step if BreakAtLockedMembers is false, since there would never be previous/next opening references between groups (unless BreakAtLockedMembers is true)
        //        {
        //            WallEnd[] wallEnds = new WallEnd[] { WallEnd.End1, WallEnd.End2 };
        //            foreach (var openingGroup in this)
        //            {
        //                foreach (var openingArgs in openingGroup)
        //                {
        //                    foreach (var wallEnd in wallEnds)
        //                    {
        //                        if (openingArgs.GetAdjacentOpeningArgs(wallEnd) != null)
        //                            continue;

        //                        var adjacentOpening = openingArgs.GetAdjacentOpening(wallEnd);
        //                        if (adjacentOpening == null)
        //                            continue;

        //                        OpeningCreateCommandArgs adjacentOpeningArgs;
        //                        if (this._openingsById.TryGetValue(adjacentOpening.Id, out adjacentOpeningArgs))
        //                        {
        //                            openingArgs.SetAdjacentOpeningArgs(wallEnd, adjacentOpeningArgs);
        //                        }
        //                    }
        //                }
        //            }
        //        }


        //    // DEBUG CODE: Check that all openings have found their way to a group
        //        Debug.Assert(this._openingsById.Count == openingsCount, "Some Openings have not been grouped in OpeningGroup.GetOpeningGroups(IEnumerable<Opening>)");
        //}

        //public void FormatOpenings()
        //{
        //    // STEP 1: Refresh width of all openings (ensuring that dynamic width 
        //    //         openings are calculated)
        //        foreach (OpeningCreateCommandArgs openingArgs in this._openingsByOrder)
        //        {
        //            openingArgs.RefreshWidth();
        //        }


        //    // STEP 2: Refresh Horizontal positions
        //        Dictionary<Guid, OpeningCreateCommandArgs> openingsPositioned = new Dictionary<Guid, OpeningCreateCommandArgs>(this._openingsByOrder.Count);

        //        // Pass 1: Position locked openings
        //        foreach (OpeningCreateCommandArgs openingArgs in this._openingsByOrder)
        //        {
        //            if (openingArgs.AnchorLinksContainsLock)
        //            {

        //            }
        //            openingArgs.RefreshHPosition();
        //        }
        //}

        #endregion // DISCARDS
    }
}
