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
    public struct GridlineRegisterArgs
    {
        public GridlineRegisterArgs(Gridline gridline, ChildOperationType operationType) : this()
        {
            this.Gridline = gridline;
            this.OperationType = operationType;
        }


        public Gridline Gridline
        {
            get;
            private set;
        }

        public ChildOperationType OperationType
        {
            get;
            private set;
        }
    }


    public sealed class Grid : DimensionedComponent
    {
        #region Field and Constant Declarations

        public const double GRIDLINE_MIN_GAP = 100;

        private GridAxis _axisX;
        private GridAxis _axisY;
        private GridAxis _axisZ;

        private List<GridlineRegisterArgs> _gridlineRegisterEventQueue = new List<GridlineRegisterArgs>();

        public const string STR_GRIDDIM_ENDTYPE_FIXED = "FIXED";
        public const string STR_GRIDDIM_ENDTYPE_MOVABLE = "MOVABLE";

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
        public Grid(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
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
                    return (this.GridlinesZ != null && this.GridlinesZ.Count > 0)
                        ? this.GridlinesZ.GetValueAs<Gridline>(0).Coordinate
                        : double.NaN;

                case ModelAxisDirection.Rear:
                    return (this.GridlinesZ != null && this.GridlinesZ.Count > 0)
                        ? this.GridlinesZ.GetValueAs<Gridline>(this.GridlinesZ.Count - 1).Coordinate
                        : double.NaN;

                case ModelAxisDirection.Left:
                    return (this.GridlinesX != null && this.GridlinesX.Count > 0)
                        ? this.GridlinesX.GetValueAs<Gridline>(0).Coordinate
                        : double.NaN;

                case ModelAxisDirection.Right:
                    return (this.GridlinesX != null && this.GridlinesX.Count > 0)
                        ? this.GridlinesX.GetValueAs<Gridline>(this.GridlinesX.Count - 1).Coordinate
                        : double.NaN;

                case ModelAxisDirection.Bottom:
                    return (this.GridlinesY != null && this.GridlinesY.Count > 0)
                        ? this.GridlinesY.GetValueAs<Gridline>(0).Coordinate
                        : double.NaN;

                case ModelAxisDirection.Top:
                    return (this.GridlinesY != null && this.GridlinesY.Count > 0)
                        ? this.GridlinesY.GetValueAs<Gridline>(this.GridlinesY.Count - 1).Coordinate
                        : double.NaN;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        #endregion // Bounding Coordinate Implementation



        #region Bounding Gridline Properties

        public override bool DoGetHasBoundingXGridlines(ComponentBoundsType boundsType)
        {
            return this.GridlinesX.Count > 0;
        }

        public override bool DoGetHasBoundingZGridlines(ComponentBoundsType boundsType)
        {
            return this.GridlinesZ.Count > 0;
        }

        public override bool DoGetHasBoundingYGridlines(ComponentBoundsType boundsType)
        {
            return this.GridlinesY.Count > 0;
        }


        protected override Gridline DoGetLeftBoundingGridline(ComponentBoundsType boundsType)
        {
            return (this.GridlinesX.Count != 0) 
                ? this.GridlinesX.GetValueAs<Gridline>(0) 
                : null;
        }

        protected override Gridline DoGetRightBoundingGridline(ComponentBoundsType boundsType)
        {
            return (this.GridlinesX.Count != 0)
                ? this.GridlinesX.GetValueAs<Gridline>(this.GridlinesX.Count - 1)
                : null;
        }

        protected override Gridline DoGetRearBoundingGridline(ComponentBoundsType boundsType)
        {
            return (this.GridlinesZ.Count != 0)
                ? this.GridlinesZ.GetValueAs<Gridline>(0)
                : null;
        }
        protected override Gridline DoGetFrontBoundingGridline(ComponentBoundsType boundsType)
        {
            return (this.GridlinesZ.Count != 0)
                ? this.GridlinesZ.GetValueAs<Gridline>(this.GridlinesZ.Count - 1)
                : null;
        }

        protected override Gridline DoGetBottomBoundingGridline(ComponentBoundsType boundsType)
        {
            return (this.GridlinesY.Count != 0)
                ? this.GridlinesY.GetValueAs<Gridline>(0)
                : null;
        }
        protected override Gridline DoGetTopBoundingGridline(ComponentBoundsType boundsType)
        {
            return (this.GridlinesY.Count != 0)
                ? this.GridlinesY.GetValueAs<Gridline>(this.GridlinesY.Count - 1)
                : null;
        }

        #endregion


        #region Public Methods


        public Gridline GetGridline(ModelAxis axis, int index)
        {
            GridAxis gridAxis = GetGridAxis(axis);
            return gridAxis.Gridlines[index] as Gridline;
        }

        public Gridline GetGridline(ModelAxis axis, string eid)
        {
            GridAxis gridAxis = GetGridAxis(axis);
            return gridAxis.GetGridline(eid);
        }


        public GridAxis GetGridAxis(ModelAxis axis)
        {
            switch (axis)
            {
                case ModelAxis.X:
                    return _axisX;

                case ModelAxis.Y:
                    return _axisY;

                case ModelAxis.Z:
                    return _axisZ;

                default:
                    throw new ArgumentException("Invalid girdline direction.");
            }
        }


        public void SetGridAxis(ModelAxis axis, GridAxis value)
        {
            switch (axis)
            {
                case ModelAxis.X:
                    _assignGridAxis(axis, ref _axisX, value);
                    return;

                case ModelAxis.Y:
                    _assignGridAxis(axis, ref _axisY, value);
                    return;

                case ModelAxis.Z:
                    _assignGridAxis(axis, ref _axisZ, value);
                    return;

                default:
                    throw new ArgumentException("Invalid girdline direction.");
            }
        }

        public GridAxis GetGridAxis(string axisName)
        {
            ModelAxis axis;
            if (!Enum.TryParse(axisName, true, out axis))
                throw new ArgumentOutOfRangeException("axisName", "Unrecognised Axis Name");

            return GetGridAxis(axis);
        }


        public void Cleanup(Gridline gridline)
        {
            bool removeGridline = false;

            GridAxis gridAxis = GetGridAxis(gridline.Axis);

            if (gridline.References.Count == 0)
                removeGridline = true;
            else if (gridline.References.Count == 1 && gridline.References.IsReferencedBy(gridAxis))
                removeGridline = true;

            //TODO: DO this with commands so we can recreate the gridline if needed.
            if (removeGridline)
            {
                gridline.Delete(false);
                //UnregisterGridline(gridline);
            }
                
        }

        #endregion // Public Methods


        #region Public Properties

        public OrderedChildEntityPropertyValue GridlinesX
        {
            get { return _axisX.Gridlines; }
        }

        public OrderedChildEntityPropertyValue GridlinesY
        {
            get { return _axisY.Gridlines; }
        }

        public OrderedChildEntityPropertyValue GridlinesZ
        {
            get { return _axisZ.Gridlines; }
        }

        #endregion



        public SimpleGridline RegisterNewSimpleGridline(ModelAxis axis, double coordinate, GridlinePositionMode positionMode = GridlinePositionMode.Absolute, Gridline relativeSource = null)
        {
            // STEP 1: Instantiate new Gridline
                var result = new SimpleGridline(this.Environment.Root, axis, positionMode, relativeSource, coordinate);

            // STEP 2: Add gridline to Grid
                this.RegisterGridline(result);

            // RETURN: Reference to new gridline
            return result;
        }

        public SimpleGridline RegisterNewSimpleGridlineWithOffset(ModelAxis axis, Gridline relativeSource, double offset)
        {
            // STEP 1: Check input
                if (relativeSource == null)
                    throw new ArgumentNullException("relativeSource");

            // STEP 2: Instantiate new Gridline
                double coord = relativeSource.Coordinate + offset;
                var result = new SimpleGridline(this.Environment.Root, axis, GridlinePositionMode.Relative, relativeSource, coord);

            // STEP 3: Add gridline to Grid
                this.RegisterGridline(result);

            // RETURN: Reference to new gridline
            return result;
        }

        public void RegisterNewSimpleGridlineWithOffset(SimpleGridline gridline, ModelAxis axis, Gridline relativeSource, double offset)
        {
            // STEP 1: Check input
                if (relativeSource == null)
                    throw new ArgumentNullException("relativeSource");

            // STEP 2: Update gridline properties
                gridline.Axis = axis;
                gridline.PositionMode = GridlinePositionMode.Relative;      // Since we have specified a relative source, we must ensure the gridline is set to use relative positioning.
                gridline.RelativeSource = relativeSource;
                gridline.RelativeOffset = offset;

            // STEP 3: Add gridline to Grid
                this.RegisterGridline(gridline);
        }

        public SimpleGridline RegisterNewSimpleGridlineWithCoord(ModelAxis axis, Gridline relativeSource, double coordinate)
        {
            // STEP 1: Check input
            if (relativeSource == null)
                throw new ArgumentNullException("relativeSource");

            // STEP 2: Instantiate new Gridline
            var result = new SimpleGridline(this.Environment.Root, axis, GridlinePositionMode.Relative, relativeSource, coordinate);

            // STEP 3: Add gridline to Grid
            this.RegisterGridline(result);

            // RETURN: Reference to new gridline
            return result;
        }


        public void RegisterGridline(Gridline gridline)
        {
            if (this.IsReading)
            {
                _gridlineRegisterEventQueue.Add(new GridlineRegisterArgs(gridline, ChildOperationType.Added));
                return;
            }

            GridAxis gridAxis = GetGridAxis(gridline.Axis);
            gridAxis.RegisterGridline(gridline);
        }

        public Gridline UnregisterGridline(Gridline gridline)
        {
            if (this.IsReading)
            {
                _gridlineRegisterEventQueue.Add(new GridlineRegisterArgs(gridline, ChildOperationType.Removed));
                return gridline;
            }

            GridAxis gridAxis = GetGridAxis(gridline.Axis);
            Gridline deleted = gridAxis.DeleteGridline(gridline.Index);
            return deleted;
        }



        /// <summary>
        /// Gets the nearest gridline to the specified coordinate, picking either in a specific 
        /// direction (nearest gridline "under" or "over", or the nearest in any direction).
        /// </summary>
        /// <param name="axis">Specifies the grid axis to query (X, Z or Y)</param>
        /// <param name="coordinate"></param>
        /// <param name="direction"></param>
        /// <param name="maxDistance"></param>
        /// <returns></returns>
        public Gridline FindNearestGridline(ModelAxis axis, double coordinate, ModelAxisIncrement direction = ModelAxisIncrement.UNKNOWN, double maxDistance = -1.0)
        {
            double distance;
            return FindNearestGridlineAndDistance(axis, coordinate, out distance, direction, maxDistance);
        }

        /// <summary>
        /// Gets the nearest gridline to the specified coordinate, picking either in a specific 
        /// direction (nearest gridline "under" or "over", or the nearest in any direction).
        /// </summary>
        /// <param name="axis">Specifies the grid axis to query (X, Z or Y)</param>
        /// <param name="coordinate"></param>
        /// <param name="distance">RETURNS: The distance (absolute value) from the specified coordinated to the nearest gridline found</param>
        /// <param name="direction">
        /// Specifies the direction from the coordinate that will be searched for gridlines. If the 
        /// direction is "down" then the gridline returned will be the nearest gridline "below" 
        /// the specified coordinate. If "UNKNOWN" is specified then the closest gridline in any 
        /// direction will be found</param>
        /// <param name="maxDistance">Specifies the maximum distance from the specified coordinate that will be searched for a gridline. Use this for "snapping" behaviour (finding nearest close gridline). If a value less than zero is specified then there is no limit.</param>
        /// <returns></returns>
        public Gridline FindNearestGridlineAndDistance(ModelAxis axis, double coordinate, out double distance, ModelAxisIncrement direction = ModelAxisIncrement.UNKNOWN, double maxDistance = -1.0)
        {
            var gridAxis = this.GetGridAxis(axis);
            if (gridAxis == null)
                throw new Exception(String.Format("Internal Error: Unable to get {0} Grid Axis. Is it initialised?", axis));

            return gridAxis.GetNearestGridlineAndDistance(coordinate, out distance, direction, maxDistance);
        }




        ////TODO: we should add some kind of tolerance, so any gridlines that comes within the dampened area should be considered as the one to find
        /// <summary>
        /// Searches the specified axis for a gridline at a given coordinate and returns the matching 
        /// gridline (if it exists). If no gridline is found then NULL is returned.
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="coordinate"></param>
        /// <param name="typeFilter">If only gridlines of a specific type are desired, set this parameter to the CMF type to filter on</param>
        /// <returns></returns>
        public Gridline FindGridlineByCoordinate(ModelAxis axis, double coordinate, Class typeFilter)
        {
            GridAxis gridAxis = GetGridAxis(axis);
            return gridAxis.FindGridlineByCoordinate(coordinate, typeFilter);
        }


        /// <summary>
        /// Searches the specified axis for a gridline at a given coordinate and returns the matching 
        /// gridline (if it exists). If no gridline is found then NULL is returned.
        /// </summary>
        /// <param name="relativeSource">The existing gridline to search relative to</param>
        /// <param name="offset">The offset to apply to the reference gridline's coordinate</param>
        /// <param name="typeFilter">If only gridlines of a specific type are desired, set this parameter to the CMF type to filter on</param>
        /// <returns></returns>
        public Gridline FindGridlineByCoordinate(Gridline relativeSource, double offset, Class typeFilter)
        {
            double coordinate = relativeSource.Coordinate + offset;
            return FindGridlineByCoordinate(relativeSource.Axis, coordinate, typeFilter);
        }



        /// <summary>
        /// Takes two gridline references and determines which refers to an X-axis gridline 
        /// and which refers to a Z-axis gridline. An exception is thrown if the two gridlines 
        /// are not an X/Z pair (i.e. if both are Z axis gridlines, or either is a Y axis gridline)
        /// </summary>
        /// <param name="gridline1"></param>
        /// <param name="gridline2"></param>
        /// <param name="xGridline"></param>
        /// <param name="zGridline"></param>
        static public void DetermineXandZGridline(Gridline gridline1, Gridline gridline2, out Gridline xGridline, out Gridline zGridline)
        {
            if (gridline1.Axis == gridline2.Axis)
                throw new Exception("The gridlines must have axis at 90 degrees to each other");

            if (gridline1.Axis == ModelAxis.Y || gridline2.Axis == ModelAxis.Y)
                throw new Exception("Gridline Axis can only be X or Z");

            xGridline = gridline1.Axis == ModelAxis.X ? gridline1 : gridline2;
            zGridline = gridline1.Axis == ModelAxis.Z ? gridline1 : gridline2;
        }


        #region CMF Methods

        protected override void OnReadFinished()
        {
            base.OnReadFinished();

            GridlineRegisterArgs[] eventQueue = _gridlineRegisterEventQueue.ToArray();
            _gridlineRegisterEventQueue.Clear();

            foreach (var eventItem in eventQueue)
            {
                if (eventItem.OperationType == ChildOperationType.Added)
                    RegisterGridline(eventItem.Gridline);
                else if (eventItem.OperationType == ChildOperationType.Removed)
                    UnregisterGridline(eventItem.Gridline);
            }

        }

        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
            // STEP 1: Delegate to base functionality and ABORT if unsuccessful
                var result = base.DoInitializeNew(args);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Initialise properties
                var axisX = new GridAxis(this.Environment);
                axisX.InitialState = ObjectInitState.New;
                SetGridAxis(ModelAxis.X, axisX);

                var axisY = new GridAxis(this.Environment);
                axisY.InitialState = ObjectInitState.New;
                SetGridAxis(ModelAxis.Y, axisY);

                var axisZ = new GridAxis(this.Environment);
                axisZ.InitialState = ObjectInitState.New;
                SetGridAxis(ModelAxis.Z, axisZ);

            // RETURN: Union of base result and this result
            return result | OperationResult.DataChanged;
        }

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "AxisX":
                    value = this._axisX;
                    return true;

                case "AxisY":
                    value = this._axisY;
                    return true;

                case "AxisZ":
                    value = this._axisZ;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "AxisX":
                    if (!this.IsReading)
                        throw new InvalidOperationException("Read Only");

                    this.SetGridAxis(ModelAxis.X, (GridAxis)value);
                    return true;

                case "AxisY":
                    if (!this.IsReading)
                        throw new InvalidOperationException("Read Only");

                    this.SetGridAxis(ModelAxis.Y, (GridAxis)value);
                    return true;

                case "AxisZ":
                    if (!this.IsReading)
                        throw new InvalidOperationException("Read Only");

                    this.SetGridAxis(ModelAxis.Z, (GridAxis)value);
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion



        #region Dimensioning Methods

        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            dimensioner.DimensionGrid(this, e);
        }

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            if (String.IsNullOrEmpty(name))
                throw new ArgumentNullException("name");

            Gridline end1, end2;
            GridAxis axis;
            ParseDimensionName(name, out axis, out end1, out end2);

            return GetDimensionInstance(end1, end2, DimensionEndType.Movable, DimensionEndType.Movable, controller);
        }

        public GridDimension GetDimensionInstance(Gridline end1, Gridline end2, DimensionEndType end1Type = DimensionEndType.Movable, DimensionEndType end2Type = DimensionEndType.Movable, DrawingController controller = null)
        {
            if (end1.Axis != end2.Axis)
                throw new Exception("End 1 and End 2 Gridlines are not on the same axis!");

            var dim = new GridDimension(end1, end2, end1Type, end2Type, end1.Axis, this);
            dim.DrawingController = controller;

            return dim; 
        }

        public GridDimension GetDimensionInstance(GridAxis gridAxis, string axisKey, DimensionEndType end1Type = DimensionEndType.Movable, DimensionEndType end2Type = DimensionEndType.Movable, DrawingController controller = null)
        {
            if (gridAxis == null)
                throw new ArgumentNullException("gridAxis");

            Gridline end1, end2;
            gridAxis.ParseDimensionAxisKey(axisKey, out end1, out end2);

            return GetDimensionInstance(end1, end2, end1Type, end2Type, controller);
        }
     

        public override PropertySetResult SetDimensionLength(DimensionBase dimension, double length, PropertySetArgs propertySetArgs)
        {
            var gridDimension = Converters.CastTo<GridDimension>(dimension, ensureNonNull: true);

            return SetGridDimensionLength(gridDimension, length, propertySetArgs, true);
        }


        public PropertySetResult SetGridDimensionLength(GridDimension dimension, double length, PropertySetArgs propertySetArgs, bool requireWholeLengthChange)
        {
            // STEP 1: Check Input
                if (dimension == null)
                    throw new Exception("Dimension is not a GridDimension!");

                if (dimension.LengthMode != DimensionLengthMode.LengthOnly)
                    throw new Exception("Directional Grid Dimensions not supported");

                if (dimension.IsDimensionLockedImplicitly)
                    throw new InvalidOperationException("This dimension is implicitly locked due to other, linked dimensions. Please unlock linked dimensions and try again.");


            // STEP 2: Initialise variables
                // Determine length change
                double currentLength = dimension.Length;
                double lengthDiff = length - currentLength;

                // Quick little hack to allow for directionless dimensions that have their end1 and end2 
                // "backwards" (i.e. end1 at a higher coordinate than end2).
                if ((dimension.GetLengthSigned() < 0) && (dimension.LengthMode == DimensionLengthMode.LengthOnly))
                    lengthDiff = lengthDiff * -1;


            // STEP 3: Determine whether there is any change to be applied
                if (lengthDiff.IsEqualToModelDimension(0.0))
                    return new PropertySetResult(OperationResult.Success | OperationResult.Cancelled, null);


            // STEP 4: Determine how to (ideally) apply the specified length change
                // Take suggested length distribution to start
                double lengthDistribution = dimension.LengthDistribution;

                // Override length distribution if either end of the dimension is locked
                bool end1Movable = dimension.IsEndMovable(DimensionEnd.End1);
                bool end2Movable = dimension.IsEndMovable(DimensionEnd.End2);

                if ((!end1Movable) && end2Movable)
                    lengthDistribution = 0.0;
                else if ((!end2Movable) && end1Movable)
                    lengthDistribution = 1.0;


            // STEP 5: Calculate Coordinates for each end of the dimension
                //OrderedChildEntityPropertyValue gridlineCollection = findCollectionViaAxis(dim.Axis);
                GridAxis gridAxis = GetGridAxis(dimension.Axis);
                OrderedChildEntityPropertyValue gridlineCollection = gridAxis.Gridlines;

                // 5a) Determine movement for end 1
                    double end1OffsetUnapplied;
                    double end1OffsetLimitRemaining;
                    double end1DesiredOffset = lengthDiff * (lengthDistribution);
                    double end1Coord = GetGridDimensionEndCoordinate(dimension, gridlineCollection, DimensionEnd.End1, end1DesiredOffset, out end1OffsetUnapplied, out end1OffsetLimitRemaining);

                // 5b) Determine movement for end 2
                    double end2OffsetUnapplied;
                    double end2OffsetLimitRemaining;
                    double end2DesiredOffset = lengthDiff * (1.0 - lengthDistribution);
                    double end2Coord = GetGridDimensionEndCoordinate(dimension, gridlineCollection, DimensionEnd.End2, end2DesiredOffset, out end2OffsetUnapplied, out end2OffsetLimitRemaining);

                // 5c) Attempt to apply unapplied amount from either end to the opposite end
                    if (end1OffsetUnapplied > 0)
                    {
                        if (end2OffsetLimitRemaining >= end1OffsetUnapplied)
                            end2Coord = GetGridDimensionEndCoordinate(dimension, gridlineCollection, DimensionEnd.End2, end2DesiredOffset + end1OffsetUnapplied, out end2OffsetUnapplied, out end2OffsetLimitRemaining);
                        else if (requireWholeLengthChange)
                            // We cannot complete the dimension set!
                            throw new InvalidOperationException("Cannot set the dimension to the requested size, as other (locked) dimensions prevent the change");
                    }

                    if (end2OffsetUnapplied > 0)
                    {
                        if (end1OffsetLimitRemaining >= end2OffsetUnapplied)
                            end1Coord = GetGridDimensionEndCoordinate(dimension, gridlineCollection, DimensionEnd.End1, end1DesiredOffset + end2OffsetUnapplied, out end1OffsetUnapplied, out end1OffsetLimitRemaining);
                        else if (requireWholeLengthChange)
                            // We cannot complete the dimension set!
                            throw new InvalidOperationException("Cannot set the dimension to the requested size, as other (locked) dimensions prevent the change");
                    }


            // STEP 6: Apply changes to axis gridlines
                    PropertySetResult result;
                    result = dimension.End1Gridline.SetCoordinate(end1Coord, propertySetArgs);
                    result.Merge(dimension.End2Gridline.SetCoordinate(end2Coord, propertySetArgs));

                    //propSetResult = dim.End1Gridline.SetCoordinate(end1Coord, dim.End1Gridline.Coordinate, propertySetArgs);
                    //propSetResult = dim.End2Gridline.SetCoordinate(end2Coord, dim.End2Gridline.Coordinate, propertySetArgs);
            
            // RETURN: Result code / messages indicating result of operation
            return result;
        }


        public override bool IsGridDimensionLocked(string name)
        {
            string lockKey;
            GridAxis gridAxis;
            ParseDimensionName(name, out gridAxis, out lockKey);

            return gridAxis.DimensionsLocked.ContainsKey(lockKey);
        }

        public override void SetGridDimensionLocked(string name, bool locked, PropertySetArgs propSetArgs)
        {
            GridAxis gridAxis; string axisKey;
            ParseDimensionName(name, out gridAxis, out axisKey);

            // Update dimension lock info in GridAxis
            gridAxis.SetDimensionLocked(axisKey, locked, propSetArgs);
        }

        #endregion // Dimensioning Methods



        #region Dimensioning Utility Methods

        /// <summary>
        /// returns true if the queryed dimenson is either actually locked or implicitly locked.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool IsDimensonEffectivelyLocked(GridDimension dimension)
        {
            return IsDimensionLocked(dimension) || dimension.IsDimensionLockedImplicitly;
        }

        /// <summary>
        /// returns true if the queryed dimenson is either actually locked or implicitly locked.
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public bool IsDimensonEffectivelyLockedDisregard(GridDimension dimension)
        {
            return IsDimensionLocked(dimension) || dimension.IsDimensionLockedImplicitly;
        }


        /// <summary>
        /// Returns if a GridDimension is locked due to ONLY other, interlocking dimensions.
        /// The test dimension itself is treated as if it's unlocked.
        /// </summary>
        /// <param name="dimension"></param>
        /// <returns></returns>
        public bool GetIsDimensionLockedImplicitly(GridDimension dimension)
        {
            return this.GetGridAxis(dimension.Axis).IsDimensionLockedImplicitly(dimension);
        }

        ///// <summary>
        ///// Returns the locked statues for the dimesnions in the list, calculated based on as if the ignorDimension is unlocked
        ///// </summary>
        ///// <param name="keyDimension"></param>
        ///// <param name="dims"></param>
        ///// <returns></returns>
        //public Dictionary<GridDimension, bool> GetLockedImplicitlyAgainstIgnorDimension(GridDimension ignorDimension, List<GridDimension> dimesnionsToTest)
        //{
        //    Dictionary<GridDimension, bool> rtnList = new Dictionary<GridDimension, bool>();
        //    if (!ignorDimension.IsLocked)   //If the ignor dim is already unlocked, then simply return implicit lock statues as is.
        //    {
        //        foreach (GridDimension dim in dimesnionsToTest)
        //            rtnList.Add(dim, GetIsDimensionLockedImplicitly(dim));
        //    }
        //    else
        //    {
        //        Gridline end1 = ignorDimension.End1Gridline;
        //        GridAxis gridAxis = end1.Parent as GridAxis;
        //        if (gridAxis == null)
        //            throw new Exception("Can not get valid reference to GridAxis");

        //        rtnList = gridAxis.GetLockedImplicitlyAgainstIgnorDimension(ignorDimension, dimesnionsToTest);
        //    }

        //    return rtnList;
        //}


        /// <summary>
        /// Returns a sorted list of the locked dimensions on any given axis.
        /// If there are multiple dimensions that uses the same gridlines (eg, with different ends),
        /// then whichever was first found will be included and the rest ignored.
        /// The sorting order is that dims with the smallest gap (end2 gridline index - end 1 gridline index) first.
        /// If multiples exisit with the same gap, then the one with a smaller end 1 girdline index goes first.
        /// </summary>
        /// <param name="axis"></param>
        /// <returns></returns>
        public List<GridDimension> GetDimensionLocksSorted(ModelAxis axis)
        {
            return GetGridAxis(axis).GetDimensionLocksSorted();
        }


        /// <summary>
        /// Returns the axis and gridlines associated with the specified dimension name
        /// </summary>
        /// <param name="dimensionName"></param>
        /// <param name="dimensionGridAxis"></param>
        /// <param name="end1Gridline"></param>
        /// <param name="end2Gridline"></param>
        public void ParseDimensionName(string dimensionName, out GridAxis dimensionGridAxis, out Gridline end1Gridline, out Gridline end2Gridline)
        {
            string axisKey;
            ParseDimensionName(dimensionName, out dimensionGridAxis, out axisKey);

            dimensionGridAxis.ParseDimensionAxisKey(axisKey, out end1Gridline, out end2Gridline);
        }


        /// <summary>
        /// Returns the axis and axis key associated with the specified dimension name
        /// </summary>
        /// <param name="dimensionName"></param>
        /// <param name="dimensionGridAxis"></param>
        /// <param name="dimensionAxisKey"></param>
        public void ParseDimensionName(string dimensionName, out GridAxis dimensionGridAxis, out string dimensionAxisKey)
        {
            String[] nameParts = dimensionName.Split('_');
            if (nameParts.Length != 3)
                throw new ArgumentException(String.Format("Invalid Grid Dimension Name: '{0}'", dimensionName), "dimensionName");

            dimensionGridAxis = this.GetGridAxis(nameParts[0]);
            dimensionAxisKey = String.Concat(nameParts[1], "_", nameParts[2]);
        }


        #endregion // Dimensioning Utility Methods



        #region Private Methods

        private void _assignGridAxis(ModelAxis axis, ref GridAxis field, GridAxis value)
        {
            if (field == value) return;

            field = value;
            field.Axis = axis;
            field.Parent = this;
        }

        #endregion // Private Methods



        #region Hierarchy Navigation

        public override Component GetChild(int Index)
        {
            if (Index == 0)
                return this._axisX;

            if (Index == 1)
                return this._axisX;

            if (Index == 2)
                return this._axisZ;

            throw new ArgumentOutOfRangeException("Index");
        }

        public override int GetChildCount()
        {
            return 3;
        }

        #endregion


        #region Static Helper Methods

        /// <summary>
        /// We can not move any gridline past a "Fixed" or "absolute" gridline.
        /// Because we have "linked" gridlines, intension to move one gridline ma result in multiple ones being moved.
        /// This method test all gridlines that will move and determing the max allowed movement for the collective.
        /// </summary>
        public static double GetMovementLimit(Gridline gridline, OrderedChildEntityPropertyValue gridlineCollection, DimensionEnd end)
        {
            Gridline nonRelative = null;
            Gridline gridlineCurrent;

            int step = (end == DimensionEnd.End1) ? -1 : 1;
            int limit = (end == DimensionEnd.End1) ? -1 : gridlineCollection.Count;

            // Search forward or back from specified gridline, looking for the next non-relative 
            // positioned gridline.
            for (int i = gridline.Index + step; i != limit; i += step)
            {
                gridlineCurrent = gridlineCollection[i] as Gridline;
                if (gridlineCurrent == null) continue;

                if (gridline.PositionMode != GridlinePositionMode.Fixed)
                {
                    var relationship = gridline.RelatedGridlines.GetRelationshipType(gridlineCurrent);
                    if (relationship.HasFlag(GridlineRelationshipType.Locked))
                        continue;   // Current gridline will move with specified gridline

                    if (relationship.HasFlag(GridlineRelationshipType.Linked) && gridlineCurrent.PositionMode == GridlinePositionMode.Relative)
                        continue;   // Current gridline will move with specified gridline                    
                }

                // If we reach here then the gridline is a fixed, an absolute positioned 
                // gridline, or a relative positioned gridline that is not linked to the 
                // specified source gridline
                nonRelative = gridlineCurrent;
                break;
            }

            // RETURN: The limit of movement in the specified direction (as a positive value), or 
            //         "unlimited" movement (if there were no "fixed" gridlines in the way)
            return (nonRelative != null)
                    ? Math.Abs(gridline.Coordinate - nonRelative.Coordinate) - GRIDLINE_MIN_GAP
                    : Double.MaxValue;
        }

        public static double GetOverallMovementLimit(Gridline gridline, OrderedChildEntityPropertyValue gridlineCollection, DimensionEnd end)
        {
            // STEP 1: Check the target gridline's range of movement
                double limit = GetMovementLimit(gridline, gridlineCollection, end);

            // STEP 2: If the target dimension is linked to other gridlines (that must move directly with it), then 
            //         the limit of movement will be the smallest range of movement allowed by any of the linked 
            //         gridlines.
                var lockedGridlines = gridline.RelatedGridlines.GetGridlines(GridlineRelationshipType.Locked);
                foreach (Gridline linked in lockedGridlines)
                {
                    // TODO: Ensure that the use of Locked gridlines now (rather than related gridlines) doesn't have an unintentional effect where relative positioned gridlines could be pushed into strange places
                    limit = Math.Min(GetMovementLimit(linked, gridlineCollection, end), limit);
                }

            return limit;
        }

        private static double GetGridDimensionEndCoordinate(GridDimension dimension, OrderedChildEntityPropertyValue gridlineCollection, DimensionEnd dimensionEnd, double desiredOffset, out double offsetUnapplied, out double offsetRemainderAvailable)
        {
            // STEP 1: Check Input
                if (!GridDimension.IsDimensionEndValid(dimensionEnd))
                    throw new ArgumentException("Invalid Dimension End Specified - must be End1 or End2", "dimensionEnd");

            // STEP 2: Get a positive number indicating how far we can move in the given end's outward direction
                double direction = (dimensionEnd == DimensionEnd.End1) ? -1 : 1;
                Gridline dimensionEndGridline = dimension.GetEndGridline(dimensionEnd);

                // Determine range of movement
                double offsetLimit = (dimension.IsEndMovable(dimensionEnd)) ?
                    GetOverallMovementLimit(dimensionEndGridline, gridlineCollection, dimensionEnd) :
                    0.0;

            // STEP 3: Calculate how much of the desired offset can be applied, and how much remains
                double offsetApplied;

                if (desiredOffset > offsetLimit)
                {
                    offsetUnapplied = desiredOffset - offsetLimit;
                    offsetApplied = offsetLimit;
                }
                else
                {
                    offsetUnapplied = 0;
                    offsetApplied = desiredOffset;
                }

                offsetRemainderAvailable = Math.Max((offsetLimit - offsetApplied), 0);

            // RETURN: A coordinate for the dimension end
            return dimensionEndGridline.Coordinate + (offsetApplied * direction);
        }

        public static string GetDimensionName(Gridline end1, Gridline end2)
        {
            if (end1.Axis != end2.Axis)
                throw new Exception("End 1 and End 2 Gridlines are not on the same axis!");

            if (end1.Axis == ModelAxis.NONE)
                throw new ArgumentOutOfRangeException("end1", "Gridlines must have a valid axis specified");

            return String.Concat(new[] { end1.Axis.ToString(), "_", GridAxis.GetDimensionAxisKey(end1, end2)});
        }


        public static string GetEndTypeString(DimensionEndType endType)
        {
            switch (endType)
            {
                case DimensionEndType.Fixed:
                    return STR_GRIDDIM_ENDTYPE_FIXED;

                case DimensionEndType.Movable:
                    return STR_GRIDDIM_ENDTYPE_MOVABLE;

                default:
                    throw new ArgumentException("Invalid GridDimensionEndType");
            }

        }

        #endregion // Static Helper Methods


        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("D7966B35-976D-4990-B65B-5AB98337DB38");
            public static readonly Guid CMF_SCHEMAID = new Guid("54589389-AC02-4302-96C1-893AE0C4548D");

            public const string CMF_CLASSNAME = "Grid"; //"DimensionedComponent.Grid"


            public const string PROPNAME_AxisX = "Grid.AxisX";
            public const string PROPNAME_AxisY = "Grid.AxisY";
            public const string PROPNAME_AxisZ = "Grid.AxisZ";

            public static readonly Guid PROPID_AxisX = new Guid("0C6A4C70-71CF-4F51-8E62-632D15ECC6D2");
            public static readonly Guid PROPID_AxisY = new Guid("2FB3248D-61E7-4DA7-B81A-DB764544E9D9");
            public static readonly Guid PROPID_AxisZ = new Guid("BA7C33C3-F5F6-48B8-AE90-CDBC76C1AF0D");


            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new Grid(environment, args);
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

    }
}
