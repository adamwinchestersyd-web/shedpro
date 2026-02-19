using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Collections.ObjectModel;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Schema;
using Resolv.CMF.Commanding;

using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Commanding;

using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
    public class GridAxis : Component
    {
        #region Static Helper Methods



        #endregion



        #region Field and Constant Declaration

        private OrderedChildEntityPropertyValue _gridlines;
        private AssociativeCollectionPropertyValue _dimensionsLocked;
        private Dictionary<string, bool> _dimensionsLockedImplicitly = new Dictionary<string, bool>();
        private bool _dimensionsLockedImplicitlyCacheCurrent;



        //private List<linkedGridlineHelper> _helpers = new List<linkedGridlineHelper>();

        #endregion


        #region Constructors

        /// <summary>
        /// Instantiate a new instance of this Entity type, using the default Entity class (if no other class 
        /// is specified within the args argument)
        /// </summary>
        /// <param name="environment">
        /// Reference to the environment that will contain the entity instance
        /// </param>
        /// <param name="args">
        /// Optional entity initialisation args. This can be used to initialise an 
        /// existing object from storage, or specify whether a new object should be virtual. The 
        /// CMF class associated with the entity can also be overriden using the .Class property.
        /// </param>
        public GridAxis(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
            this.ChildAdded += new ComponentChildrenChangedEventHandler(this.HandleComponentAdded);
            this.ChildRemoved += new ComponentChildrenChangedEventHandler(this.HandleComponentRemoved);
            this.EntityPropertyChanged += this.HandleGridlinePropertyChanged;

            InvalidateCachedData();
        }

        #endregion // Constructors


        #region Building Validation

        public override void Validate(Validator validator, ValidationMessageCollection messages)
        {
            // Do nothing
        }

        #endregion // Building Validation


        #region Bounding Coordinate Implementation

        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            switch (direction)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                case ModelAxisDirection.Bottom:
                case ModelAxisDirection.Top:
                    if (direction.GetAxis() == this.Axis)
                    {
                        if (this.Gridlines == null || this.Gridlines.Count == 0)
                            return double.NaN;

                        int idx = (direction.GetAxisIncrement() == ModelAxisIncrement.Up)
                                      ? this.Gridlines.Count - 1
                                      : 0;

                        return this.Gridlines.GetValueAs<Gridline>(idx).Coordinate;
                    }

                    if (direction.GetAxisIncrement() == ModelAxisIncrement.Up)
                    {
                        return double.MaxValue;
                    }

                    if (direction.GetAxisIncrement() == ModelAxisIncrement.Down)
                    {
                        return double.MinValue;
                    }

                    return double.NaN;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        #endregion // Bounding Coordinate Implementation


        #region Bounding Gridline Properties

        public override bool DoGetHasBoundingXGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }

        public override bool DoGetHasBoundingZGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }

        public override bool DoGetHasBoundingYGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }

        #endregion


        #region Properties

        public Grid Grid
        {
            get
            {
                var grid = this.Parent as Grid;
                if ((grid == null) && (this.Parent != null))
                    throw new InvalidOperationException("Cannot get reference to parent Grid from GridAxis in GetDimensionLocksSorted()");

                return grid;
            }
        }

        public ModelAxis Axis { get; set; }

        public OrderedChildEntityPropertyValue Gridlines
        {
            get { return _gridlines; }
        }

        public AssociativeCollectionPropertyValue DimensionsLocked
        {
            get 
            {
                return _dimensionsLocked; 
            }

            set { _dimensionsLocked = value; }
        }
      

        #endregion


        #region Event Handlers

        private void HandleComponentAdded(Component sender, ChildrenChangedArgs e)
        {
            if (e.Child == null || !(e.Child is Gridline))
                return;

            //UpdateGridlines();
            InvalidateCachedData();
        }

        private void HandleComponentRemoved(Component sender, ChildrenChangedArgs e)
        {
            if (e.Child == null || !(e.Child is Gridline))
                return;

            processGridlineRemoved(e.Child as Gridline);
        }

        protected void HandleGridlinePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (!(e.Entity is Gridline)) return;

            if (e.Property.Name == Gridline.EntityType.PROPNAME_PositionMode)
                InvalidateCachedData();
        }

        private void processGridlineRemoved(Gridline removedGridline)
        {
            List<string> toRemove = new List<string>();

            foreach (KeyValuePair<string, object> dimItem in this.DimensionsLocked)
            {
                if (dimItem.Key.Contains(removedGridline.Id.ToString()))
                    toRemove.Add(dimItem.Key);
            }

            foreach (string dimName in toRemove)
                DimensionsLocked.DeleteValue(dimName, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);

            InvalidateCachedData();
        }

        #endregion // Event Handlers


        #region Public Utility Methods

        /// <summary>
        /// Gets the gridline (if any) at the specified coordinate - provided it matches the specified type of gridline
        /// </summary>
        /// <param name="coordinate"></param>
        /// <param name="typeFilter">Optional condition for a specific type of gridline only</param>
        /// <returns></returns>
        public Gridline FindGridlineByCoordinate(double coordinate, Class typeFilter = null)
        {
            Gridline result = null;
            foreach (Gridline gridline in _gridlines.GetValuesEntitiesAs<Gridline>())
            {
                if (gridline.Coordinate.IsEqualToModelDimension(coordinate) && ((typeFilter == null) || (typeFilter == gridline.Class)))
                {
                    // Matching gridline found
                    result = gridline;
                    break;
                }
            }

            return result;
        }


        /// <summary>
        /// Gets the nearest gridline to the specified coordinate, picking either in a specific 
        /// direction (nearest gridline "under" or "over", or the nearest in any direction).
        /// </summary>
        /// <param name="coordinate"></param>
        /// <param name="direction"></param>
        /// <param name="maxDistance"></param>
        /// <returns></returns>
        public Gridline FindNearestGridline(double coordinate, ModelAxisIncrement direction = ModelAxisIncrement.UNKNOWN, double maxDistance = -1.0)
        {
            double distance;
            return GetNearestGridlineAndDistance(coordinate, out distance, direction, maxDistance);
        }

        /// <summary>
        /// Gets the nearest gridline to the specified coordinate, picking either in a specific 
        /// direction (nearest gridline "under" or "over", or the nearest in any direction).
        /// </summary>
        /// <param name="coordinate"></param>
        /// <param name="distance">RETURNS: The distance (absolute value) from the specified coordinated to the nearest gridline found</param>
        /// <param name="direction">
        /// Specifies the direction from the coordinate that will be searched for gridlines. If the 
        /// direction is "down" then the gridline returned will be the nearest gridline "below" 
        /// the specified coordinate. If "UNKNOWN" is specified then the closest gridline in any 
        /// direction will be found</param>
        /// <param name="maxDistance">Specifies the maximum distance from the specified coordinate that will be searched for a gridline. Use this for "snapping" behaviour (finding nearest close gridline). If a value less than zero is specified then there is no limit.</param>
        /// <returns></returns>
        public Gridline GetNearestGridlineAndDistance(double coordinate, out double distance, ModelAxisIncrement direction = ModelAxisIncrement.UNKNOWN, double maxDistance = -1.0)
        {
            Gridline result = null;
            distance = double.MaxValue;
            for (int i = 0; i < this.Gridlines.Count; i++)
            {
                var gridline = this.Gridlines.GetValueAs<Gridline>(i);
                if (gridline == null)
                    continue;

                double gridlineOffset = coordinate - gridline.Coordinate;
                if (gridlineOffset.IsEqualToModelDimension(0.0))
                {
                    // Coordinate is directly at gridline. This satisfies any condition
                    distance = 0.0;
                    return gridline;
                }

                if (gridlineOffset > 0.0 && direction == ModelAxisIncrement.Up)
                {
                    // Gridline is "below" coordinate and we are only searching for gridlines "above" the coordinate
                    continue;
                }
                
                if (gridlineOffset < 0.0 && direction == ModelAxisIncrement.Down)
                {
                    // Gridline is "above" coordinate and we are only searching for gridlines "below" the coordinate
                    continue;                    
                }

                // Gridline is in the correct direction from the coordinate, or we don't care about direction
                double gridlineDistance = Math.Abs(gridlineOffset);
                if ((gridlineDistance < distance) && (maxDistance < 0.0 || distance < maxDistance))
                {
                    // This is a candidate for closest gridline
                    result = gridline;
                    distance = gridlineDistance;
                }
            }

            if (result == null)
            {
                distance = double.NaN;
            }
            return result;
        }


        public void InvalidateCachedData()
        {
            // STEP 1: Invalidate gridline cached data
                if (this._gridlines != null)
                {
                    foreach (var gridline in this._gridlines.GetValuesEntitiesAs<Gridline>())
                    {
                        gridline.InvalidateCachedData();
                    }                
                }

            // STEP 2: Invalidate local cached data
                _dimensionsLockedImplicitlyCacheCurrent = false;
        }

        public void RegisterGridline(Gridline gridline)
        {
            if (_gridlines.Contains(gridline))
                throw new Exception("Attempting to insert a gridline already existing in the collection.");

            int index = _gridlines.Count;
            double gridlineCoordinate = gridline.Coordinate;

            for (int i = 0; i < _gridlines.Count; i++)
            {
                var item = (Gridline)_gridlines[i];
                if (gridlineCoordinate < item.Coordinate)
                {
                    index = i;
                    break;
                }
            }

            _gridlines.InsertValue(index, gridline, PropertySetArgs.UserSpecifiedValue);
        }

        public Gridline DeleteGridline(int index)
        {
            Entity deleted;
            _gridlines.DeleteValue(index, PropertySetArgs.SystemSpecifiedValue, out deleted);
            return deleted as Gridline;
        }

        public Gridline GetGridline(Guid eid)
        {
            foreach (Gridline gridline in _gridlines.GetValuesEntitiesAs<Gridline>())
            {
                if (gridline.Id == eid)
                    return gridline;
            }

            throw new ArgumentException(String.Format("Can not find gridline with the EID: '{0}'", eid), "eid");
        }

        public Gridline GetGridline(string eid)
        {
            return GetGridline(Guid.Parse(eid));
        }

        #endregion // Public Utility Methods


        public bool IsDimensionLocked(string axisKey)
        {
            return this.DimensionsLocked.ContainsKey(axisKey);
        }
        public bool IsDimensionLocked(GridDimension dimension)
        {
            if (dimension == null)
                throw new ArgumentNullException("dimension");

            if (dimension.LinkedGridAxis != this)
                throw new ArgumentException("Dimension is not on this axis!", "dimension");

            return this.DimensionsLocked.ContainsKey(dimension.AxisKey);
        }

        /// <summary>
        /// Returns a sorted list of the locked dimensions on any given axis.
        /// If there are multiple dimensions that uses the same gridlines (eg, with different ends),
        /// then whichever was first found will be included and the rest ignored.
        /// The sorting order is that dims with the smallest gap (end2 gridline index - end 1 gridline index) first.
        /// If multiples exisit with the same gap, then the one with a smaller end 1 girdline index goes first.
        /// </summary>
        /// <returns>A list of dimension lock objects, sorted in order of narrowest to widest and (where two dimension locks span the same number of gridlines) in order of "left" to "right" (i.e. lowest end1 index to highest)</returns>
        public List<GridDimension> GetDimensionLocksSorted()
        {
            // STEP 1: Get refernence to parent grid
                var grid = this.Parent as Grid;
                if (grid == null)
                    throw new InvalidOperationException("Cannot get reference to parent Grid from GridAxis in GetDimensionLocksSorted()");

            // STEP 2: Initialise working variables
                var axisDimensionsLocked = new Dictionary<string, GridDimension>();

                foreach (var lockItem in this.DimensionsLocked)
                {
                    axisDimensionsLocked[lockItem.Key] = grid.GetDimensionInstance(this, lockItem.Key);
                }

            // STEP 3: Perform sort
                // TODO: Review this code (written by Ying)
                var listByDimGap = new List<GridDimension>();
                foreach (KeyValuePair<string, GridDimension> entry in axisDimensionsLocked)
                {
                    GridDimension dim = entry.Value;
                    int gap = dim.Gap;
                    int insertAt = 0;

                    for (int i = 0; i < listByDimGap.Count; i++)
                    {
                        GridDimension dimAtIndexi = listByDimGap[i];
                        if (dimAtIndexi.Gap < gap)
                        {
                            insertAt = i + 1;
                        }
                        else if (dimAtIndexi.Gap > gap)
                        {
                            insertAt = i;
                            break;
                        }
                        else //equal
                        {
                            for (int j = i; j < listByDimGap.Count; j++)
                            {
                                GridDimension dimAtIndexj = listByDimGap[j];
                                if (dimAtIndexj.Gap < gap)
                                    throw new Exception("The list is out of order!!");
                                else if (dimAtIndexj.Gap > gap)
                                {
                                    insertAt = j;
                                    break;
                                }
                                else
                                {
                                    if (dim.End1Gridline.Index == dimAtIndexj.End1Gridline.Index)
                                        throw new Exception("Dupilicate entry.");
                                    else if (dim.End1Gridline.Index < dimAtIndexj.End1Gridline.Index)
                                    {
                                        insertAt = j;
                                        break;
                                    }
                                    else //>
                                        insertAt = j + 1;
                                }
                            }
                            break;
                        }
                    }

                    if (insertAt == listByDimGap.Count)
                        listByDimGap.Add(dim);
                    else
                        listByDimGap.Insert(insertAt, dim);
                }

            // RETURN: Sorted result
            return listByDimGap;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="axisKey"></param>
        /// <param name="isLocked"> </param>
        /// <returns></returns>
        public OperationResult SetDimensionLocked(string axisKey, bool isLocked, PropertySetArgs args = PropertySetArgs.UserSpecifiedValue)
        {
            // STEP 1: Initialise vars
                OperationResult result = OperationResult.Success;
                DimensionLock currentLock;
                bool isCurrentlyLocked = DimensionsLocked.TryGetValueAs(axisKey, out currentLock);

            // STEP 2: Abort if nothing to do
                if (isLocked == isCurrentlyLocked) return OperationResult.Success | OperationResult.Cancelled;

            // STEP 3: Fluish cached data
                //YingZ: Flag data no longer current BEFORE we actually add or remove a lock.
                //this is because as soon as we do the operation on add or remove, event will be raised
                //which will eventually result in building formatting. And in order to calculate the
                //formatting correctly, the previous cached data must be thrown away.
                this.InvalidateCachedData();

            // STEP 4: Modify DimensionsLocked collection if necessary
                if (isLocked)
                {
                    // We are setting locked, where the dimension is currently unlocked
                    Gridline end1, end2;
                    this.ParseDimensionAxisKey(axisKey, out end1, out end2);
                    var dimLock = new DimensionLock(this.Environment);
                    dimLock.InitialState = ObjectInitState.New;
                    dimLock.End1Gridline = end1;
                    dimLock.End2Gridline = end2;

                    // Change 
                    DimensionsLocked.AppendValue(axisKey, dimLock, args);

                    this.OnDimensionLocked(axisKey, dimLock, args);

                    result |= OperationResult.DataChanged;
                }
                else
                {
                    // We are unsetting locked, where the dimension is currently locked
                    DimensionsLocked.DeleteValue(axisKey, args);

                    this.OnDimensionUnlocked(axisKey, currentLock, args);

                    result |= OperationResult.DataChanged;
                }

            // RETURN: SUCCESS (and optionally, DataChanged)
            return result;
        }


        protected virtual void OnDimensionLocked(string dimensionName, DimensionLock dimensionLockInfo, PropertySetArgs args)
        {
            if (this.Axis == ModelAxis.Z)
                this.DoBuildingWidthLockActions(dimensionLockInfo, true, args);
        }
        protected virtual void OnDimensionUnlocked(string dimensionName, DimensionLock dimensionLockInfo, PropertySetArgs args)
        {
            if (this.Axis == ModelAxis.Z)
                this.DoBuildingWidthLockActions(dimensionLockInfo, false, args);
        }

        private void DoBuildingWidthLockActions(DimensionLock dimensionLockInfo, bool isLocked, PropertySetArgs args)
        {
            // STEP 1: Check state / ensure we are dealing with the correct axis
                if (this.Axis != ModelAxis.Z) return;

                var building = this.Building;
                if (building == null) return;

            // STEP 2: Determine whether the dimension that has been locked/unlocked is the building width dimension
                if (dimensionLockInfo.End1Gridline != building.GridlineRear) return;
                if (dimensionLockInfo.End2Gridline != building.GridlineFront) return;

            // STEP 3: We are dealing with the building width dimension. Add or remove two locks (from the 
            //         centreline to the front and rear)
                var positionMode = isLocked ? GridlinePositionMode.Fixed : GridlinePositionMode.Absolute;
                building.GridlineRear.PositionMode = positionMode;
                building.GridlineFront.PositionMode = positionMode;
        }



        internal void ParseDimensionAxisKey(string axisKey, out Gridline end1Gridline, out Gridline end2Gridline)
        {
            ParseDimensionAxisKey(axisKey.Split('_'), out end1Gridline, out end2Gridline);
        }

        internal void ParseDimensionAxisKey(string[] axisKeyParts, out Gridline end1Gridline, out Gridline end2Gridline)
        {
            if (axisKeyParts.Length != 2)
                throw new ArgumentException("Invalid axis key. Does not contain two parts");

            end1Gridline = this.GetGridline(axisKeyParts[0]);
            end2Gridline = this.GetGridline(axisKeyParts[1]);
        }


        private class EqualizationCandidate
        {
            private EqualizationSet _equalizationSet;
            private GridDimension _targetDimension;

            public EqualizationCandidate(GridDimension targetDimension)
            {
                this.TargetDimension = targetDimension;
            }

            /// <summary>
            /// The target dimension, which is to be equalised with other 
            /// dimensions in the Equalisation Set.
            /// </summary>
            public GridDimension TargetDimension
            {
                get { return _targetDimension; }
                set { _targetDimension = value; }
            }

            public int Priority { get; set; }

            /// <summary>
            /// A parent set (of candidate dimensions) that will be 
            /// equalised together
            /// </summary>
            public EqualizationSet EqualizationSet
            {
                get { return _equalizationSet; }
                set
                {
                    if (_equalizationSet == value)
                        return;

                    if (_equalizationSet != null)
                    {
                        _equalizationSet.EqualizationCandidates.Remove(this);
                        _equalizationSet.InvalidateCachedData();
                    }

                    _equalizationSet = value;

                    if (_equalizationSet != null)
                    {
                        _equalizationSet.EqualizationCandidates.Add(this);                        
                        _equalizationSet.InvalidateCachedData();
                    }

                }
            }

            public override string ToString()
            {
                string gridlineIds;
                if (this.TargetDimension != null)
                {
                    gridlineIds = String.Concat(
                        new string[]
                            {
                                this.TargetDimension.Axis.ToString(),
                                ":",
                                ((this.TargetDimension.End1Gridline != null) ? this.TargetDimension.End1Gridline.Index.ToString() : "(NULL)"),
                                " - ",
                                ((this.TargetDimension.End2Gridline != null) ? this.TargetDimension.End2Gridline.Index.ToString() : "(NULL)")
                            }
                        );
                }
                else
                {
                    gridlineIds = "(NULL)";
                }

                return String.Concat("{EqualizeDimensionCandidate ", gridlineIds, "}");
            }
        }

        private class EqualizationSet
        {
            private double? _candidatesLength;

            public EqualizationSet()
            {
                this.EqualizationCandidates = new List<EqualizationCandidate>();
            }

            public EqualizationSet(GridDimension span)
                : this()
            {
                this.Span = span;
            }

            public GridDimension Span { get; set; }

            /// <summary>
            /// List of individual candidate dimensions for equalisation, within this set
            /// </summary>
            public List<EqualizationCandidate> EqualizationCandidates { get; private set; }

            public void AddCandidate(EqualizationCandidate candidate)
            {
                if (candidate.EqualizationSet == this)
                    throw new ArgumentException(String.Concat("Candidate {0} already contained in Equalisation Set", candidate));

                candidate.EqualizationSet = this;
            }

            public void RemoveCandidate(EqualizationCandidate candidate)
            {
                if (candidate.EqualizationSet != this)
                    throw new ArgumentException(String.Format("Candidate {0} not contained in Equalisation Set", candidate));

                candidate.EqualizationSet = null;
            }

            public double EqualizationCandidatesLength
            {
                get 
                { 
                    if (_candidatesLength == null)
                    {
                        _candidatesLength = 0.0;
                        foreach (var candidate in this.EqualizationCandidates)
                        {
                            _candidatesLength += candidate.TargetDimension.Length;
                        }
                    }

                    return _candidatesLength.Value;
                }
            }

            /// <summary>
            /// Gets the target length for a single candidate after equalisation
            /// </summary>
            public double EqualizedCandidateLength
            {
                get { return this.EqualizationCandidatesLength / this.EqualizationCandidates.Count; }
            }

            public void InvalidateCachedData()
            {
                _candidatesLength = null;
            }
        }



        /// <summary>
        /// Change dimension end(s) to fixed if the end is locked in some way to specified gridlines 
        /// that should remain fixed in place during equalisation (even if the gridlines are not locked)
        /// </summary>
        /// <param name="dimension"></param>
        /// <param name="fixedEnd1Gridline"></param>
        /// <param name="fixedEnd2Gridline"></param>
        private void EqualizeGridDimensions_FixDimensionEnds(GridDimension dimension, Gridline fixedEnd1Gridline, Gridline fixedEnd2Gridline)
        {
            // STEP 1: Lock End1 if it is at the specified "fixed" gridline - or if it is locked 
            //         to that gridline
                if (dimension.End1Type == DimensionEndType.Movable)
                {
                    if (
                        (dimension.End1Gridline == fixedEnd1Gridline) ||
                        dimension.End1Gridline.RelatedGridlines.GetRelationshipType(fixedEnd1Gridline).HasFlag(GridlineRelationshipType.Locked)
                        )
                        dimension.End1Type = DimensionEndType.Fixed;
                }

            // STEP 2: Lock End2 if it is at the specified "fixed" gridline - or if it is locked 
            //         to that gridline
                if (dimension.End2Type == DimensionEndType.Movable) 
                {
                    if (
                        (dimension.End2Gridline == fixedEnd2Gridline) || 
                        dimension.End2Gridline.RelatedGridlines.GetRelationshipType(fixedEnd2Gridline).HasFlag(GridlineRelationshipType.Locked)
                       )
                        dimension.End2Type = DimensionEndType.Fixed;
                }
        }


        private void EqualizeGridDimensions_FixDimensionEndInConflict(EqualizationCandidate candidate, DimensionEnd end, IEnumerable<EqualizationCandidate> candidates)
        {
            // STEP 1: Check input / abort if nothing to do
                var dim = candidate.TargetDimension;
                if (dim.GetEndType(end) == DimensionEndType.Fixed) return;

            // STEP 2: Trace all locked gridlines
                var dimEndGridline = dim.GetEndGridline(end);

                foreach (var otherCandidate in candidates)
                {
                    // Skip source candidate
                    if (otherCandidate == candidate) 
                        continue;

                    // NOTE: This seems to work quite well - except that if the shed length is unlocked, certain combinations of 
                    //       overlapping locked dimensions end up in a push/pull scenario.
                    // TODO: Look at refactoring all gridline and dimension locking into a "Context", so that equalisation can be done by setting a pretend dimension lock across the entire span 
                    //       (will save lots of this sort of "test" code too).
                    // TODO: Alternatively have equalize dimension code set a real lock between the two extreme gridlines
                    bool conflict = (
                        dimEndGridline.RelatedGridlines.GetRelationshipType(otherCandidate.TargetDimension.End1Gridline).HasFlag(GridlineRelationshipType.Locked)
                        && otherCandidate.EqualizationSet != candidate.EqualizationSet
                        );

                    conflict |= (
                        dimEndGridline.RelatedGridlines.GetRelationshipType(otherCandidate.TargetDimension.End2Gridline).HasFlag(GridlineRelationshipType.Locked)
                        && otherCandidate.EqualizationSet != candidate.EqualizationSet
                        );


                    // The dimension end being tested is locked to either of the ends of another 
                    // dimension equalisation candidate. This is a conflict! It should be 
                    // resolved in favour of the candidate with the "greater" priority (lower 
                    // priority number) (i.e. the "leftmost" candidate)
                    if ((conflict) && (otherCandidate.Priority < candidate.Priority))
                    {
                        dim.SetEndType(end, DimensionEndType.Fixed);
                        return;                            
                    }
                }
        }


        public virtual void EqualizeGridDimensions(GridDimension[] targets, BuildingDesignEnvironment environment = null)
        {
            // STEP 1: Check arguments and state / abort if nothing to do
                // 1a) Abort if nothing to do
                    if (targets == null || targets.Length < 2)
                        return;

                // 1b) Get refernence to parent grid
                    var grid = this.Parent as Grid;
                    if (grid == null)
                        throw new InvalidOperationException("Cannot get reference to parent Grid from GridAxis in GetDimensionLocksSorted()");

                // 1c) Check targets input / determine total range of dimensions
                    int minIndex = Int32.MaxValue;
                    int maxIndex = Int32.MinValue;
                    foreach (var target in targets)
                    {
                        minIndex = Math.Min(minIndex, target.End1Gridline.Index);
                        maxIndex = Math.Max(maxIndex, target.End2Gridline.Index);

                        if (target.LinkedGridAxis != this)
                            throw new ArgumentException("Specified target dimension (for equalisation) is not on the correct grid axis");
                    }

                // 1d) Begin batch edit if necessary
                    bool manageBatch = (environment != null) && environment.TryBatchEditBegin();

                // 1e) Get dimension covering overall span that equalisation will take place within
                    var spanDim = grid.GetDimensionInstance(this.Gridlines.GetValueAs<Gridline>(minIndex), this.Gridlines.GetValueAs<Gridline>(maxIndex));

            // STEP 2: Filter out candidates that are locked
                var candidates = new List<EqualizationCandidate>();
                foreach (var target in targets)
                {
                    if (target.IsDimensionLockedEffectively) continue;

                    candidates.Add(new EqualizationCandidate(target));
                }

            // STEP 3: Get list of dimension locks, sorted in order of narrowest span to widest 
            //         span (i.e. number of gridlines spanned) and filter out any locks that are 
            //         outside the range of dimensions being equalised
                var candidateSets = new List<EqualizationSet>();

                var dimLocksSorted = this.GetDimensionLocksSorted();
                bool addOverallSet = true;
                foreach (var dimLock in dimLocksSorted)
                {
                    // Skip dimension locks that fall outside of the range we are interested in
                    if (dimLock.End1Gridline.Index >= maxIndex || dimLock.End2Gridline.Index <= minIndex) continue;

                    candidateSets.Add(new EqualizationSet(grid.GetDimensionInstance(dimLock.End1Gridline, dimLock.End2Gridline)));

                    // If there happens to be a locked dimension across the total span we are equalising in then 
                    // FLAG that we do not need to generate an "overall" candidate set
                    if (dimLock.End1Gridline.Index == minIndex && dimLock.End2Gridline.Index == maxIndex)
                        addOverallSet = false;
                }

                // Add candidate entry for overall "span" of all target (candidate) dimensions
                if (addOverallSet)
                    candidateSets.Add(new EqualizationSet(spanDim));

            // STEP 4: Group candidate dimensions into "sets" of dimensions that must (together) 
            //         add up to a fixed length (due to another dimension lock that spans the 
            //         various candidate dimensions)
                foreach (var candidate in candidates)
                {
                    var dim = candidate.TargetDimension;

                    // Match candidates to sets
                    foreach (var set in candidateSets)
                    {
                        if (dim.End1Gridline.Index >= set.Span.End1Gridline.Index &&
                            dim.End2Gridline.Index <= set.Span.End2Gridline.Index)
                        {
                            candidate.EqualizationSet = set;
                            break;
                        }
                    }

                    if (candidate.EqualizationSet == null)
                        throw new Exception("Internal Error: Unable to match equalisation candidate (dimension) with an equalisation set!");
                }


            // STEP 5: Prioritise all candidate dimensions in order of candidate set 
            //         (narrowest to widest) and left-to-right within candidate sets. 
            //         Candidate sets are already sorted in order of narrowest to 
            //         widest, and candidates have been added in order of left to right 
            //         (assuming source collection specified them this way)
                // TODO: Perform sorting of input to ensure candidate dimensions have been specified in order of left-to-right
                int candidateCount = 0;
                foreach (var candidateSet in candidateSets)
                {
                    foreach (var candidate in candidateSet.EqualizationCandidates)
                    {
                        candidate.Priority = candidateCount;
                        candidateCount++;
                    }
                }

            // STEP 6: Perform checks on candidates to refine end treatments (fixed vs movable) and remove 
            //         any candidates that are effectively locked due to links to either end of the total 
            //         equalisation span, or candidates that conflict with each other.
                var overallEnd1Gridline = this.Gridlines.GetValueAs<Gridline>(minIndex);
                var overallEnd2Gridline = this.Gridlines.GetValueAs<Gridline>(maxIndex);

                for (int idx = 0; idx < candidates.Count; idx++ )
                {
                    var candidate = candidates[idx];
                    var dim = candidate.TargetDimension;

                    //Debug.Print(String.Format("Dim Gridline:{0}-{1} Ends 1:{2} 2:{3} (Before Update)", new object[] { dim.End1Gridline.Index, dim.End2Gridline.Index, dim.End1Type, dim.End2Type}));

                    // Ensure that ends of equalisation range will not be moved. This is done by checking 
                    // whether the end1 / end2 gridline for the entire range is "locked" to the end1 / end2 
                    // gridline of the candidate dimension. If they are, then that dimension end is changed 
                    // to a "fixed" end
                    EqualizeGridDimensions_FixDimensionEnds(
                        dim, 
                        overallEnd1Gridline, 
                        overallEnd2Gridline
                    );

                    // Ensure that ends of equalisation sets will not be moved (as they are defined by a 
                    // locked dimension)
                    // This is likely not necessary, since built-in rules will ensure that distance between 
                    // locked gridlines remains fixed!
                    EqualizeGridDimensions_FixDimensionEnds(
                        dim,
                        candidate.EqualizationSet.Span.End1Gridline,
                        candidate.EqualizationSet.Span.End2Gridline
                    );

                    // Locked dimensions can "join" the ends of candidate dimensions with other candidate 
                    // dimensions. This can create a push-me/pull-me scenario where equalising the second 
                    // dimension upsets the length of the first dimension. This can create an endless cycle 
                    // of trying to fix non-equal dimensions on repeated calls to the validator. 
                    // The two method calls here sort out priorities between joined candidates, ensuring 
                    // only one of the "joined" candidates will attempt to equalise
                    EqualizeGridDimensions_FixDimensionEndInConflict(candidate, DimensionEnd.End1, candidates); // Sets end1 to Fixed if it is joined to another candidate with a lower priority number
                    EqualizeGridDimensions_FixDimensionEndInConflict(candidate, DimensionEnd.End2, candidates); // Sets end2 to Fixed if it is joined to another candidate with a lower priority number

                    //Debug.Print(String.Format("Dim Gridline:{0}-{1} Ends 1:{2} 2:{3} (Updated)", new object[] { dim.End1Gridline.Index, dim.End2Gridline.Index, dim.End1Type, dim.End2Type }));

                    // If the total span is not locked, then it is possible that a candidate dimension will 
                    // be effectively locked for our purposes here (both ends will have been set to fixed in 
                    // the previous step). Remove such dimensions from consideration.
                    if (dim.End1Type == DimensionEndType.Fixed && dim.End2Type == DimensionEndType.Fixed)
                    {
                        candidate.EqualizationSet = null;       // Remove from parent Equalisation Set
                        candidates.RemoveAt(idx);               // Remove from overall collection of candidates
                        idx--;  // ensure we repeat at this index on the next loop

                        //Debug.Print(String.Format("Dim Gridline:{0}-{1} REMOVED!", new object[] { dim.End1Gridline.Index, dim.End2Gridline.Index}));
                    }
                }

            // STEP 5: Equalise dimensions
                var sequence = new SequenceCommand("Equalise Dimensions", "", environment, true);

                //Debug.Print("{Equalizing Dimensions}------------------------------------------");

                foreach (var candidate in candidates)
                {
                    var dim = candidate.TargetDimension;
                    var dimEqualizedLength = candidate.EqualizationSet.EqualizedCandidateLength;

                    //Debug.Print("Candidate {{Dimension:{0}{1}-{2} / Length:{3} --> New Length:{4}}}", new object[] { candidate.TargetDimension.Axis, candidate.TargetDimension.End1Gridline.Index, candidate.TargetDimension.End2Gridline.Index, candidate.TargetDimension.Length, dimEqualizedLength });

                    if (dim.Length.IsEQ(dimEqualizedLength, 2.0)) 
                        continue;    // Skip dimension set command if length already matches, or is within one millimetre of the existing length

                    var dimSetCommand = new GridDimensionLengthSetCommand("Equalise Dimension", "", dim, dimEqualizedLength, false, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation, environment, true);
                    sequence.AddCommand(dimSetCommand);
                }

                //Debug.Print("{Dimensions Equalised}-------------------------------------------");

                if (sequence.CommandsCount > 0)
                {
                    sequence.Execute();
                }

                //if (environment != null)
                //{
                //    environment.CommandQueue.AddCommand(sequence);
                //}


            // Exit batch mode if required
            if (manageBatch)
                environment.BatchEditFinish();

        }




        protected override void OnDuplicated()
        {
            //On Duplication, the GridAxis need to re-construct the DimensionsLocked dictionary as 
            //all the keys would be out of date

            if (DimensionsLocked.Count > 0)
            {
                List<DimensionLock> locks = new List<DimensionLock>();
                foreach (Object dimLock in DimensionsLocked.Values)
                {
                    locks.Add(dimLock as DimensionLock);
                }

                DimensionsLocked.Clear(PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                foreach (DimensionLock dimLock in locks)
                {
                    DimensionsLocked.AppendValue(dimLock.LockName, dimLock, PropertySetArgs.SystemSpecifiedValue);
                }
            }
        }

        //private void debugPrintGridlineStatues()
        //{
        //    //DEBUG PRINT
        //    Debug.Print("========================================================");
        //    switch ((_gridlines[0] as Gridline).Axis)
        //    {
        //        case ModelAxis.X:
        //            Debug.Print("Grid Axis X:");
        //            break;
        //        case ModelAxis.Y:
        //            Debug.Print("Grid Axis Y:");
        //            break;
        //        case ModelAxis.Z:
        //            Debug.Print("Grid Axis Z:");
        //            break;
        //    }
        //    Debug.Print("Total number of Gridlines = " + _gridlines.Count);

        //    foreach (linkedGridlineHelper helper in _helpers)
        //    {
        //        Debug.Print("Gridlines " + helper.Gridline.Index + " number of linked gridlines = " + helper.Linked.Count);
        //        foreach (linkedGridlineHelper linked in helper.Linked)
        //            Debug.Print("  - Linked with: " + linked.Gridline.Index);
        //    }

        //    Debug.Print("========================================================");
        //    foreach (linkedGridlineHelper helper in _helpers)
        //        Debug.Print("Gridlines " + helper.Gridline.Index + " locked statues is " + helper.Locked);
        //}

        /// <summary>
        /// This method can be called to update the actual linked gridlines, or used for a temp linked gridline check for finding out
        /// implicit lock statues of a GridDimension. 
        /// In order to do the temp check for the GridDimension, we need to temp disclude the actual dimension (implicit lock means
        /// a locking statues caused by ANYTHING ELSE BUT the dimension itself.
        /// I don't want to destroy the actual linked gridline list for this calculation (which would mean we need to re-calculate all over
        /// again after the temp check operation, hence an extra set of storage properties are used.
        /// </summary>
        /// <param name="level"></param>
        /// <param name="gridline"></param>
        /// <param name="linkBackDim"></param>
        /// <param name="initialGridline"></param>
        /// <param name="ignoredDimsForImplicitLock"></param>
        /*private void updateLinkedGridlines(int level, Gridline gridline, string linkBackDim, Gridline initialGridline, List<string> ignoredDimsForImplicitLock)
        {
            if (level >= 255)
                throw new Exception("Recursed too many times");
            level++;

            foreach (String lockedDim in _lockedDimNames)
            {
                //if (lockedDim != linkBackDim && lockedDim != ignoredDimsForImplicitLock)
                {
                    String[] subStrs = lockedDim.Split('_');
                    Gridline lockedDimEnd1 = FindGridLineViaEID(subStrs[3]);  //Possible optimisation by changing _gridlines into a dictionary
                    Gridline lockedDimEnd2 = FindGridLineViaEID(subStrs[4]);

                    if (linkBackDim != null)
                    {
                        String[] ignorStrs = linkBackDim.Split('_');
                        if ((subStrs[3] == ignorStrs[3] && subStrs[4] == ignorStrs[4]) ||
                            (subStrs[4] == ignorStrs[3] && subStrs[3] == ignorStrs[4]))
                            continue;
                    }

                    if (ignoredDimsForImplicitLock != null)
                    {
                        foreach (String ignorDim in ignoredDimsForImplicitLock)
                        {
                            String[] ignorStrs = ignorDim.Split('_');
                            if ((subStrs[3] == ignorStrs[3] && subStrs[4] == ignorStrs[4]) ||
                                (subStrs[4] == ignorStrs[3] && subStrs[3] == ignorStrs[4]))
                                continue;
                        }
                    }

                    Gridline otherEndGridline = null;
                    if (lockedDimEnd1 == gridline)
                        otherEndGridline = lockedDimEnd2;
                    else if (lockedDimEnd2 == gridline)
                        otherEndGridline = lockedDimEnd1;

                    if (otherEndGridline != null && otherEndGridline != initialGridline)
                    {
                        if (ignoredDimsForImplicitLock == null) //"normal" refreshing of linked gridlines - storage property used is VolatileLinkedGridlinesForImplicitLock
                        {
                            if (!gridline.ContainsLinkedGridline(otherEndGridline))
                            {
                                updateLinkedGridlines(level, otherEndGridline, lockedDim, initialGridline, ignoredDimsForImplicitLock);

                                foreach (Gridline otherLinked in otherEndGridline.GetLinkedGridlinesDisregardCacheStatues())
                                {
                                    if (otherLinked != gridline && !gridline.ContainsLinkedGridline(otherLinked))
                                        gridline.GetLinkedGridlinesDisregardCacheStatues().Add(otherLinked);
                                }

                                if (otherEndGridline != gridline && !gridline.ContainsLinkedGridline(otherEndGridline))
                                    gridline.GetLinkedGridlinesDisregardCacheStatues().Add(otherEndGridline);
                            }
                        }
                        else  //refreshing of linked gridlines for implicit lock check usage - storage property used is LinkedGridlines
                        {
                            if (!gridline.LinkedGridlinesForImplicitLock_Volatile.Contains(otherEndGridline))
                            {
                                updateLinkedGridlines(level, otherEndGridline, lockedDim, initialGridline, ignoredDimsForImplicitLock);

                                foreach (Gridline otherLinked in otherEndGridline.LinkedGridlinesForImplicitLock_Volatile)
                                {
                                    if (otherLinked != gridline && !gridline.LinkedGridlinesForImplicitLock_Volatile.Contains(otherLinked))
                                        gridline.LinkedGridlinesForImplicitLock_Volatile.Add(otherLinked);
                                }

                                if (otherEndGridline != gridline && !gridline.LinkedGridlinesForImplicitLock_Volatile.Contains(otherEndGridline))
                                    gridline.LinkedGridlinesForImplicitLock_Volatile.Add(otherEndGridline);
                            }
                        }
                    }
                }
            }
        }*/


        //private class linkedGridlineHelper
        //{
        //    private string _name;
        //    private List<linkedGridlineHelper> _linked = new List<linkedGridlineHelper>();

        //    public Gridline Gridline
        //    {
        //        get;
        //        set;
        //    }

        //    public bool Locked
        //    {
        //        get;
        //        set;
        //    }
 
        //    public String Name
        //    {
        //        get { return _name; }
        //    }

        //    public GridlinePositionMode PositionMode
        //    {
        //        get { return Gridline.PositionMode; }
        //    }

        //    public List<linkedGridlineHelper> Linked
        //    {
        //        get { return _linked; }
        //        set { _linked = value; }
        //    }

        //    public linkedGridlineHelper(Gridline gridline)
        //    {
        //        Gridline = gridline;
        //        _name = gridline.Id.ToString();
        //    }
        //}

        //private linkedGridlineHelper findHelper(string eidStr)
        //{
        //    foreach (linkedGridlineHelper helper in _helpers)
        //    {
        //        if (helper.Name == eidStr)
        //            return helper;
        //    }

        //    throw new ArgumentException(String.Format("Can not find gridline with the EID: '{0}'", eidStr), "EID");
        //}

        //private void updateLinkedGridlinesHelper(int level, IEnumerable<string> lockedDimNames, linkedGridlineHelper helper, string linkBackDimName, linkedGridlineHelper initialHelper)
        //{
        //    if (level >= 255)
        //        throw new Exception("Recursed too many times");
        //    level++;

        //    foreach (String lockedDimName in lockedDimNames)
        //    {
        //        if (lockedDimName != linkBackDimName)
        //        {
        //            String[] subStrs = lockedDimName.Split('_');    //Optimise by parsing in a List<List<string>> for pre-generated substrings?
        //            if (linkBackDimName != null)
        //            {
        //                String[] ignorStrs = linkBackDimName.Split('_');
        //                if ((subStrs[0] == ignorStrs[0] && subStrs[1] == ignorStrs[1]) ||
        //                    (subStrs[1] == ignorStrs[0] && subStrs[0] == ignorStrs[1]))
        //                    continue;
        //            }

        //            linkedGridlineHelper lockedEnd1 = findHelper(subStrs[0]);   //Possible optimisation by changing _helpers into a dictionary
        //            linkedGridlineHelper lockedEnd2 = findHelper(subStrs[1]);

        //            linkedGridlineHelper otherEnd = null;
        //            if (lockedEnd1 == helper)
        //                otherEnd = lockedEnd2;
        //            else if (lockedEnd2 == helper)
        //                otherEnd = lockedEnd1;

        //            if (otherEnd != null && otherEnd != initialHelper)
        //            {
        //                if (!helper.Linked.Contains(otherEnd))
        //                {
        //                    if (otherEnd != helper && !helper.Linked.Contains(otherEnd))
        //                        helper.Linked.Add(otherEnd);

        //                    updateLinkedGridlinesHelper(level, lockedDimNames, otherEnd, lockedDimName, initialHelper);

        //                    foreach (linkedGridlineHelper otherLinked in otherEnd.Linked)
        //                    {
        //                        if (otherLinked != helper && !helper.Linked.Contains(otherLinked))
        //                            helper.Linked.Add(otherLinked);
        //                    }

                            
        //                }
        //            }
        //        }
        //    }
        //}


        //private void updateHelperLock(linkedGridlineHelper helper)
        //{
        //    bool gridlineLocked = false;
        //    if (helper.PositionMode == GridlinePositionMode.Fixed)
        //        gridlineLocked = true;

        //    if (!gridlineLocked)
        //    {
        //        foreach (linkedGridlineHelper linked in helper.Linked)
        //        {
        //            if (linked.PositionMode == GridlinePositionMode.Fixed)
        //            {
        //                gridlineLocked = true;
        //                break;
        //            }
        //        }
        //    }

        //    helper.Locked = gridlineLocked;
        //}

        /*private bool updateGridlineLock(Gridline gridline, bool updateForImplicitLock)
        {
            bool gridlineLocked = false;
            if (gridline.PositionMode == GridlinePositionMode.Fixed)
                gridlineLocked = true;

            if (!gridlineLocked)
            {
                List<Gridline> gridlines = updateForImplicitLock ? gridline.LinkedGridlinesForImplicitLock_Volatile : gridline.GetLinkedGridlinesDisregardCacheStatues();
                foreach (Gridline linked in gridlines)
                {
                    if (linked.PositionMode == GridlinePositionMode.Fixed)
                    {
                        gridlineLocked = true;
                        break;
                    }
                }
            }

            return gridlineLocked;
        }*/

        /*public void UpdateGridlines()
        {
            foreach (Gridline gridline in _gridlines.GetValuesEntitiesAs<Gridline>())
                gridline.ClearLinkedGridlines();

            foreach (Gridline gridline in _gridlines.GetValuesEntitiesAs<Gridline>())
            {
                int level = 0;
                updateLinkedGridlines(level, gridline, null, gridline, null);
            }

            foreach (Gridline gridline in _gridlines.GetValuesEntitiesAs<Gridline>())
                gridline.Locked = updateGridlineLock(gridline, false);

            CachedDataCurrent = true;

            debugPrintGridlineStatues(false);
        }*/

        private void RefreshGridlines_AppendIndirectLinks(Gridline targetGridline, Gridline workingGridline, int recurseDepth = 0)
        {
            if (recurseDepth > 255)
                throw new Exception("Recursed too many times in UpdateGridlines_AppendIndirectLinks()");

            // STEP 1: Determine what the "maximum" link type between the target gridline 
            //         and any of the working gridline's links can be. In cases where the 
            //         target is linked to the working gridline only via a link (rather 
            //         than a lock) then any gridlines that are locked to the working 
            //         gridline would not be considered locked to the target (source) gridline.
                var relationshipTypeMask = (targetGridline == workingGridline)
                                               ? GridlineRelationshipType.Locked | GridlineRelationshipType.Linked
                                               : targetGridline.RelatedGridlines.GetRelationshipType(workingGridline);

            // STEP 2: Iterate over working gridline's direct links/locks, adding them to the 
            //         "recursive" collection for the original ("target") gridline
            foreach (var relationship in workingGridline.RelatedGridlinesDirect)
            {
                // 2a) Break infinite recursion around circular references
                    if (relationship.Gridline == targetGridline) 
                        continue;

                // 2b) Determine whether the target relationship is already contained in the "flat" 
                //     collection and break infinite recursion if the relationship is already listed.
                    var effectiveRelationshipType = relationship.RelationshipType & relationshipTypeMask;
                    var currentRelationshipType = targetGridline.RelatedGridlines.GetRelationshipType(relationship.Gridline);

                    if ((currentRelationshipType & effectiveRelationshipType) == effectiveRelationshipType)
                        continue;

                // 2c) Break chains of locks/links when a piece of the chain is missing
                    var targetGridlineRelationship = new RelatedGridline(relationship.Gridline, effectiveRelationshipType);

                // 2d) Add linked gridline to target gridline's LinkedGridlines collection
                    targetGridline.RelatedGridlines.Add(targetGridlineRelationship);
               
                // 2e) Recurse
                    RefreshGridlines_AppendIndirectLinks(targetGridline, relationship.Gridline, recurseDepth + 1);
            }
        }


        public void RefreshGridlines()
        {
            // STEP 1: Clear existing linked gridlines
                // 1a) Clear linked gridlines (reset collections). This needs to be done 
                //     for all gridlines on the axis first as Null collections will 
                //     trigger refreshes (causing infinte recursion at this step)
                foreach (var gridline in _gridlines.GetValuesEntitiesAs<Gridline>())
                {
                    // Clear LinkedGridlinesDirect & LinkedGridlines collections
                    gridline.ClearLinkedGridlines();
                }

            // STEP 2: Re-add RelativeSource/Target relationships and inter-gridline locks

                // 2a) Re-add links from relative sources to targets (ensuring that targets 
                //     will move with the source)
                foreach (var gridline in _gridlines.GetValuesEntitiesAs<Gridline>())
                {
                    // Add direct link from relativesource to target(s)
                    if ((gridline.PositionMode == GridlinePositionMode.Relative) && (gridline.RelativeSource != null))
                        gridline.RelativeSource.RelatedGridlinesDirect.Add(gridline, GridlineRelationshipType.Linked);                    
                }

                // 2b) Add information about (two-way) locks between gridlines due to 
                //     locked dimensions
                foreach (var dimLock in this.DimensionsLocked.GetValuesAs<DimensionLock>())
                {
                    dimLock.End1Gridline.RelatedGridlinesDirect.Add(dimLock.End2Gridline, GridlineRelationshipType.Locked);
                    dimLock.End2Gridline.RelatedGridlinesDirect.Add(dimLock.End1Gridline, GridlineRelationshipType.Locked);
                }

            // STEP 3: Recursively add indirect links and refresh Gridline.IsLocked property 
            //         for each Gridline
                foreach (var gridline in _gridlines.GetValuesEntitiesAs<Gridline>())
                {
                    // Populate gridline's .LinkedGridlines property and calculate gridlineIsLocked value
                    RefreshGridlines_AppendIndirectLinks(gridline, gridline);
                }

            // STEP 4: Refresh "IsLocked" property of each gridline
                foreach (var gridline in _gridlines.GetValuesEntitiesAs<Gridline>())
                {
                    // Initialise IsLocked working value
                    bool gridlineIsLocked = (gridline.PositionMode == GridlinePositionMode.Fixed);

                    // Determine whether movable gridline is locked due to a relationship (direct 
                    // or indirect) with a Fixed gridline
                    if (!gridlineIsLocked)
                    {
                        // If any of the other gridlines that the current gridline is "locked" to 
                        // is a fixed gridline then the current gridline will be considered 
                        // "fixed" too
                        foreach (var lockedGridline in gridline.RelatedGridlines.GetGridlines(GridlineRelationshipType.Locked))
                        {
                            if (lockedGridline.PositionMode == GridlinePositionMode.Fixed)
                            {
                                gridlineIsLocked = true;
                                break;
                            }
                        }                        
                    }

                    // Apply calculated gridline "IsLocked" value
                    gridline.IsLocked = gridlineIsLocked;
                }


            // DEBUG CODE: Output list of gridlines
            //#if DEBUG
            //    Debug.Print("Gridlines Refreshed----------------------------------------------");
            //    foreach (var gridline in _gridlines.GetValuesEntitiesAs<Gridline>())
            //    {
            //        Debug.Print("{0}: Locked={1}, PositionMode={2}, RelativeSource={3}", new object[] {gridline, gridline.IsLocked, gridline.PositionMode, gridline.RelativeSource});
            //    }
            //    Debug.Print("-----------------------------------------------------------------");
            //#endif
        }

        //private bool isEndMovableForImplicitLock(GridDimension dimension, DimensionEnd end, linkedGridlineHelper helper)
        //{
        //    return IsEndMovableForImplicitLock(dimension.GetEndType(end), helper);
        //}

        //private static bool IsEndMovableForImplicitLock(DimensionEndType endType, linkedGridlineHelper helper)
        //{
        //    if (endType == DimensionEndType.Fixed)
        //        return false;
        //    else if (helper.Locked)
        //        return false;
        //    else
        //        return true;
        //}

        /// <summary>
        /// Recursive method that determines whether the specified gridline is "locked" due to either: 
        /// being a fixed position gridline, or connected via a chain of linked/locked gridlines back 
        /// to a fixed position gridline. Unlike the calculation of the gridlines' IsLocked 
        /// property, the lock associated with the specified dimension is ignored.
        /// </summary>
        /// <param name="gridline"></param>
        /// <param name="dimension"></param>
        /// <param name="recurseDepth"></param>
        /// <returns></returns>
        private bool IsDimensionLockedImplicitly_IsLockedGridline(Gridline gridline, GridDimension dimension, LinkedGridlineCollection gridlinesExamined = null, int recurseDepth = 0)
        {
            // STEP 1: If the specified gridline is a fixed position gridline, then return TRUE
                if (gridline.PositionMode == GridlinePositionMode.Fixed)
                    return true;

            // STEP 2: Initialise working variables
                // Initialise "stack" dictionary
                if (gridlinesExamined == null)
                    gridlinesExamined = new LinkedGridlineCollection();

                // FLAG the specified gridline as having been processed (or in the process of processing) 
                //      to avoid infinite recursion around circular chains of locked dimensions/gridline 
                //         pairs
                gridlinesExamined.Add(gridline);

            // STEP 3: Iterate over direct linked gridlines to determine if the specified gridline is 
            //         "Locked" a fixed distance from a fixed gridline. Recurse into further linked 
            //         gridlines if needed.
            foreach (var relationship in gridline.RelatedGridlinesDirect)
            {
                var relatedGridline = relationship.Gridline;

                // Ignore relationships across the specified dimension
                    if (
                        (relatedGridline == dimension.End1Gridline && gridline == dimension.End2Gridline) ||
                        (relatedGridline == dimension.End2Gridline && gridline == dimension.End1Gridline)
                        )
                        continue;

                // Break infinite recursion around circular references
                    if (gridlinesExamined.Contains(relatedGridline)) 
                        continue;

                // We are only interested in related gridlines that are "locked" to this one. Ignore 
                // "linked" gridlines (as the distance between the base gridline and the related linked 
                // gridline is subject to change).
                    if (!relationship.RelationshipType.HasFlag(GridlineRelationshipType.Locked)) 
                        continue;

                // If any of the gridlines linked to directly or indirectly is a fixed gridline then the target gridline is considered "Locked"
                if (relatedGridline.PositionMode == GridlinePositionMode.Fixed)
                    return true;

                // Recurse into next locked gridline
                if (IsDimensionLockedImplicitly_IsLockedGridline(relatedGridline, dimension, gridlinesExamined, recurseDepth + 1))
                    return true;
            }

            // We could not find any path (of "linked/locked" gridlines) from the 
            // specified gridline to a fixed gridline. The gridline is free to move
            return false;
        }


        /// <summary>
        /// Recursive method that follows chains of Locked gridlines to determine whether a path 
        /// can be found between both ends of a specified dimension. 
        /// 
        /// If the two ends can be connected with a string of linked/locked gridlines then the 
        /// dimension is implicitly locked.
        /// </summary>
        /// <param name="dimension"></param>
        /// <param name="gridline"></param>
        /// <param name="recurseDepth"></param>
        /// <returns></returns>
        private bool IsDimensionLockedImplicitly_TraceRelatedGridlines(GridDimension dimension, Gridline gridline = null, LinkedGridlineCollection gridlinesExamined = null, int recurseDepth = 0)
        {
            // We start at the first end of the dimension
            if (gridline == null)
                gridline = dimension.End1Gridline;

            // Initialise "stack" dictionary
            if (gridlinesExamined == null)
                gridlinesExamined = new LinkedGridlineCollection();

            if (recurseDepth > 128)
                throw new Exception("Recursed too many times while tracing related gridlines");

            // FLAG the specified gridline as having been processed (or in the process of processing) 
            //      to avoid infinite recursion around circular chains of locked dimensions/gridline 
            //         pairs
            gridlinesExamined.Add(gridline);

            // Follow direct (first level) locked relationships, trying to trace a path of 
            // locked dimensions to the second end of the specified dimension.
            foreach (var lockedGridline in gridline.RelatedGridlinesDirect.GetGridlines(GridlineRelationshipType.Locked))
            {
                if (gridlinesExamined.Contains(lockedGridline))
                    continue;       // Prevent infinite recursion around in a circle on tracing a path back to a previously examined gridline

                if (lockedGridline == dimension.End2Gridline)
                {
                    // We have traced a path from the first end of the dimension to the second end of the dimension
                    if (gridline == dimension.End1Gridline)
                        continue;       // Ignore locks directly between dimension ends (i.e. the source dimension's own lock)

                    // We have found a path from the first end of the dimension through to the second end of the dimension
                    return true;
                }

                // Follow locked gridlines recursively
                if (IsDimensionLockedImplicitly_TraceRelatedGridlines(dimension, lockedGridline, gridlinesExamined, recurseDepth + 1))
                    return true;
            }

            // We were unable to trace any paths to the second end of the dimension, it is not locked implicitly
            return false;
        }



        public bool IsDimensionLockedImplicitly(GridDimension dimension)
        {
            // STEP 1: Attempt to fetch cached result / invalidate cache if necessary
                if (_dimensionsLockedImplicitly == null || !this._dimensionsLockedImplicitlyCacheCurrent)
                    _dimensionsLockedImplicitly = new Dictionary<string, bool>();

                if (_dimensionsLockedImplicitly.ContainsKey(dimension.AxisKey))
                    return _dimensionsLockedImplicitly[dimension.AxisKey];

            // STEP 2: Perform tests to determine whether the grid dimension is implicitly locked
                // TEST 1: Ensure at least one end's gridline is movable
                    bool result =
                        IsDimensionLockedImplicitly_IsLockedGridline(dimension.End1Gridline, dimension) &&
                        IsDimensionLockedImplicitly_IsLockedGridline(dimension.End2Gridline, dimension);

                // TEST 2: Determine whether the two ends can be moved relative to each other (if a path 
                //         of locked dimensions connects the two gridlines then they cannot be moved 
                //         closer or further from each other). This test is skipped if Test 1 returned TRUE
                    if (!result && IsDimensionLockedImplicitly_TraceRelatedGridlines(dimension))
                        result = true;

            // STEP 3: Cache result for future use
                _dimensionsLockedImplicitly.Add(dimension.AxisKey, result);

            // RETURN: TRUE if the dimension is implicitly locked (by other dimensions / fixed 
            //         gridlines etc). This disregards the lock status of the target dimension.
            return result;
        }

        //public Dictionary<GridDimension,bool> GetLockedImplicitlyAgainstIgnorDimension(GridDimension ignorDimension, List<GridDimension> dimesnionsToTest)
        //{
        //    Dictionary<GridDimension,bool> rtnList = new Dictionary<GridDimension,bool>();

        //    updateHelperForImplicitLock(ignorDimension);

        //    foreach (GridDimension dim in dimesnionsToTest)
        //    {
        //        bool implicitlyLocked = false;

        //        linkedGridlineHelper end1Helper = findHelper(dim.End1Gridline.Id.ToString());
        //        linkedGridlineHelper end2Helper = findHelper(dim.End2Gridline.Id.ToString());

        //        // TEST 1: Ensure at least one end's gridline is movable
        //        if (!isEndMovableForImplicitLock(dim, DimensionEnd.End1, end1Helper) && !isEndMovableForImplicitLock(dim, DimensionEnd.End2, end2Helper))
        //            implicitlyLocked = true;

        //        // TEST 2: Determine whether the two ends can be moved relative to each other (if a path 
        //        //         of locked dimensions connects the two gridlines then they cannot be moved 
        //        //         closer or further from each other)
        //        if (implicitlyLocked == false)
        //        {
        //            foreach (linkedGridlineHelper linked in end2Helper.Linked)
        //            {
        //                if (linked == end1Helper)
        //                {
        //                    implicitlyLocked = true;
        //                    break;
        //                }
        //            }
        //        }
        //        rtnList.Add(dim, implicitlyLocked);
        //    }

        //    return rtnList;
        //}

        //private void updateHelperForImplicitLock(GridDimension ignoreDimension)
        //{
        //    _helpers.Clear();
        //    foreach (Gridline gridline in _gridlines.GetValuesEntitiesAs<Gridline>())
        //        _helpers.Add(new linkedGridlineHelper(gridline));

        //    String ignorLockedName = ignoreDimension.AxisKey;
        //    String[] ignorStrs = ignorLockedName.Split('_');

        //    var lockedDimNames = new List<string>();

        //    //This is Expensive! How to optimise?
        //    foreach(KeyValuePair<string, object> lockItem in this.DimensionsLocked)
        //    {
        //        String[] lockItemParts = lockItem.Key.Split('_');
        //        if ((lockItemParts[0] == ignorStrs[0] && lockItemParts[1] == ignorStrs[1]) ||
        //            (lockItemParts[1] == ignorStrs[0] && lockItemParts[0] == ignorStrs[1]))
        //            continue;
        //        else
        //            lockedDimNames.Add(lockItem.Key);
        //    }

        //    foreach (linkedGridlineHelper helper in _helpers)
        //    {
        //        int level = 0;
        //        updateLinkedGridlinesHelper(level, lockedDimNames, helper, null, helper);
        //    }

        //    foreach (linkedGridlineHelper helper in _helpers)
        //        updateHelperLock(helper);

        //    ImplicitLockCachedDataCurrent = true;

        //    Debug.Print("Implicit lock update:");
        //    debugPrintGridlineStatues();
        //}



        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "Gridlines":
                    value = this.Gridlines;
                    return true;

                case "DimensionsLocked":
                    value = this.DimensionsLocked;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "Gridlines":
                    if (!this.IsReading)
                        throw new Exception("Read only");

                    this._gridlines = (OrderedChildEntityPropertyValue)value;
                    return true;

                case "DimensionsLocked":
                    var valueNative = value as AssociativeCollectionPropertyValue;
                    if ((valueNative == null) && (value != null))
                        throw new ArgumentException("Type Mismatch: DimensionsLocked property must be an AssociativeCollectionPropertyValue", "value");

                    this.DimensionsLocked = valueNative;
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
			// STEP 1: Delegate to base functionality and ABORT if unsuccessful
				var result = base.DoInitializeNew(args);
				if (!result.IsSuccess())
					return result;

            // STEP 2: Initialise properties
                _gridlines = new OrderedChildEntityPropertyValue(this, Class.GetProperty(EntityType.PROPNAME_Gridlines));
                _dimensionsLocked = new AssociativeCollectionPropertyValue(this, Class.GetProperty(EntityType.PROPNAME_DimensionsLocked));

            // RETURN: Union of base result and this result
            return result | OperationResult.DataChanged;
        }

        #endregion


        #region Hierarchy Navigation

        public override Component GetChild(int Index)
        {
            return (Gridline)_gridlines[Index];

            //throw new ArgumentOutOfRangeException("Index");
        }

        public override int GetChildCount()
        {
            return (_gridlines != null) ? _gridlines.Count : 0;
        }

        #endregion



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("294A5DE3-B437-46AC-A79A-424A7D5FA9DF");
            public static readonly Guid CMF_SCHEMAID = new Guid("2FB131F0-35BE-49A4-87CA-277EA2382F79");

            public const string CMF_CLASSNAME = "GridAxis"; //"Component.GridAxis"

            public const string PROPNAME_Gridlines = "GridAxis.Gridlines";
            public static readonly Guid PROPID_Gridlines = new Guid("DD43601E-E069-4B81-88AB-A0CD1A8EE509");

            public const string PROPNAME_DimensionsLocked = "GridAxis.DimensionsLocked";
            public static readonly Guid PROPID_DimensionsLocked = new Guid("19FDAD3C-E3CE-43A9-8473-7E381C2A36FC");
        
            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }


            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                // TODO: Remove these when CollectionPropertySettings has these properties!
                Property gridlinesProp = entityClass.Environment.Properties[PROPID_Gridlines];
                //gridlinesProp.Settings = CollectionPropertySettings.InitNew(Environment.Root, "Gridlines", "", false, false, false, false, false, null);
                gridlinesProp.CollectionIndexLinkedPropertyName = Gridline.EntityType.PROPNAME_Index;
                gridlinesProp.CollectionParentLinkedPropertyName = Component.EntityType.PROPNAME_Parent;
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new GridAxis(environment, args);
			}

			protected override string DoGetDefaultClassName()
			{
				return CMF_CLASSNAME;
			}


			#region Entity Storage Initialisation

			protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Property(environment)
					//{
					//    Id = PROPID_MyFloatProperty,
					//    Domain = environment.Root,
					//    Name = PROPNAME_MyFloatProperty,
					//    InitialState = ObjectInitState.New,

					//    Type = SimplePropertyType.Instance,
					//    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
					//    StorageType = PropertyStorageType.CMFStorage,
					//}.Save();

					//new Property(environment)
					//{
					//    Id = PROPID_MyEntityProperty,
					//    Domain = environment.Root,
					//    Name = PROPNAME_MyEntityProperty,
					//    InitialState = ObjectInitState.New,

					//    Type = OrderedChildEntityPropertyType.Instance,
					//    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
					//    StorageType = PropertyStorageType.CMFStorage,
					//}.Save();

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Resolv.CMF.Schema.Schema(environment)
					//{
					//    Id = CMF_SchemaId,
					//    Domain = environment.Root,
					//    Name = CMF_SchemaName,
					//    InitialState = ObjectInitState.New,

					//    Title = "xxx_Title_xxx",
					//    Description = "",

					//    PropertiesList = new[] 
					//                    {
					//                        environment.Properties[PROPID_MyFloatProperty],
					//                        environment.Properties[PROPID_MyEntityProperty],
					//                    }
					//}.Save();

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Class(environment)
					//{
					//    Id = CMF_ClassId,
					//    Domain = environment.Root,
					//    Name = CMF_ClassName,
					//    InitialState = ObjectInitState.New,

					//    BaseId = Entity.EntityType.CMF_CLASSID,

					//    Title = schema.Title,
					//    Description = schema.Description,
					//    EntityTypeClass = typeof(MyEntity.EntityType),

					//    SchemataList = new[]
					//                    {
					//                        environment.Schemata[CMF_SchemaId],
					//                    }
					//}.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//PropertySettings.SetDefaultPropertySettings(
					//    PROPID_MyFloatProperty,
					//    new SimplePropertySettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        Title = "xxx_Title_xxx",
					//        Description = "xxx_Description_xxx",
					//        IsUserVisible = true,
					//        IsUserEditable = true,
					//        IsReadOnly = false,
					//        IsGroupSettable = true,
					//        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
					//        //DefaultValue = null,
					//    }
					//);

					//PropertySettings.SetDefaultPropertySettings(
					//    PROPID_MyEntityProperty,
					//    new CollectionPropertySettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        Title = "xxx_Title_xxx",
					//        Description = "xxx_Description_xxx",
					//        IsUserVisible = true,
					//        IsUserEditable = true,
					//        IsReadOnly = false,
					//        IsGroupSettable = false,
					//        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
					//        MinimumItems = 1,
					//        MaximumItems = 10,
					//        //DefaultValue = null,
					//    }
					//);

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//ValueSettings.SetDefaultValueSettings(
					//    PROPID_MyEntityProperty,
					//    new NumericValueSettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 100000, "xxx_Label_OPTIONAL_xxx")
					//    }
					//);

					//ValueSettings.SetDefaultValueSettings(
					//    PROPID_MyEntityProperty,
					//    new EntityValueSettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        AllowedClassNamesList = new[]
					//                {
					//                    MyOtherEntity.EntityType.CMF_CLASSNAME
					//                }
					//    }
					//);

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			#endregion // Entity Storage Initialisation


        }

        #endregion

        public static string GetDimensionAxisKey(Gridline end1, Gridline end2)
        {
            return String.Concat(end1.Id.ToString(), "_", end2.Id.ToString());
        }
    }
}
