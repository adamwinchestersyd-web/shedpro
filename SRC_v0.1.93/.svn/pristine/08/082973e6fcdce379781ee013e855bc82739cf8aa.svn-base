using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel
{
    public enum WallSheetingErectDirection : int
    {
        UNSPECIFIED = 0,
        RightToLeft = 1,
        LeftToRight = 2
    }


    public static class WallSheetingErectDirectionExtensions
    {
        public static bool IsValid(this WallSheetingErectDirection input)
        {
            return (input == WallSheetingErectDirection.RightToLeft || input == WallSheetingErectDirection.LeftToRight);
        }

        public static ModelAxisDirection ToModelAxisDirection(this WallSheetingErectDirection input, WallSpan wallSpan)
        {
            if (wallSpan == null)
                throw new ArgumentNullException("wallSpan");

            if (!input.IsValid())
                throw new ArgumentException("WallSpan does not have a valid face direction", "wallSpan");


            switch (wallSpan.WallFaceDirection)
            {
                case ModelAxisDirection.Left:
                    return (input == WallSheetingErectDirection.LeftToRight)
                               ? ModelAxisDirection.Front
                               : ModelAxisDirection.Rear;

                case ModelAxisDirection.Front:
                    return (input == WallSheetingErectDirection.LeftToRight)
                               ? ModelAxisDirection.Right
                               : ModelAxisDirection.Left;

                case ModelAxisDirection.Right:
                    return (input == WallSheetingErectDirection.LeftToRight)
                               ? ModelAxisDirection.Rear
                               : ModelAxisDirection.Front;

                case ModelAxisDirection.Rear:
                    return (input == WallSheetingErectDirection.LeftToRight)
                               ? ModelAxisDirection.Left
                               : ModelAxisDirection.Right;

                default:
                    throw new ArgumentOutOfRangeException("input", String.Format("Cannot convert WallSheetingErectDirection of \"{0}\" to a model axis direction", input));
            }
        }
    }


    /// <summary>
    /// A WallSpan is a single, un-broken length of wall, which may be comprised of the union of 
    /// multiple user-selectable Walls. A WallSpan is closest to what would be truely considered 
    /// a wall by a builder constructing the physical building.
    /// </summary>
    public abstract class WallSpan : DimensionedComponent, IMetalPartWithFinish
    {
        private const double C_SQMM_PER_SQM = 1000000;
        internal const double C_SHEETINGTOLERANCE = 3.0;

        internal const string C_PROPNAME_Openings = "WallSpan.Openings";
        internal const string C_PROPNAME_Girts = "WallSpan.Girts";
        internal const string C_PROPNAME_Walls = "WallSpan.Walls";

        internal const string C_PROPNAME_FixedSupports = "WallSpan.FixedSupports";
        internal const string C_PROPNAME_IntermediateSupports = "WallSpan.IntermediateSupports";

        internal const string C_PROPNAME_GirtPositionsOffset = "WallSpan.GirtPositionsOffset";

        internal const string C_PROPNAME_GirtsAsSupplied = "WallSpan.GirtsAsSupplied";

        internal const string C_PROPNAME_Sheeting = "WallSpan.Sheeting";
        internal const string C_PROPNAME_SheetingAsSupplied = "WallSpan.SheetingAsSupplied";



        #region Static Helper Methods




        


        #endregion // Static Helper Methods


        /// <summary>
        /// Gets the (unique) wall spans referenced by a specified set of walls
        /// </summary>
        /// <param name="walls"></param>
        /// <returns></returns>
        public static WallSpan[] GetWallSpans(IEnumerable<Wall> walls)
        {
            Dictionary<Guid, WallSpan> wallSpansFound = new Dictionary<Guid, WallSpan>();

            foreach (Wall wall in walls)
            {
                if (!wall.IsInitialized)
                    continue;

                if (wall.WallSpan == null)
                    continue;

                wallSpansFound[wall.WallSpan.Id] = wall.WallSpan;
            }

            return wallSpansFound.Values.ToArray();
        }


        /// <summary>
        /// Returns a collection of walls that run along a particular axis gridline. One or two intersecting 
        /// gridlines can be specified as bounds to the query, thereby restricting the results to only those 
        /// walls that fit entirely within the bounds.
        /// </summary>
        /// <param name="building"> </param>
        /// <param name="axisGridline"></param>
        /// <param name="gridline1"></param>
        /// <param name="gridline2"></param>
        /// <param name="testType">
        /// Type of test operation to perform. EnclosesComponent means that returned walls must fit entirely within the specified gridlines (NOT SUPPORTED YET). 
        /// IntersectsComponent requires that the matching walls enter into the space between the two gridlines and 
        /// IntersectsOrAbutsComponent will also return walls that touch one of the two gridlines (but are otherwise outside of the gridline range) </param>
        /// <returns></returns>
        public static WallSpan[] GetWallSpansAlongAxis(Building building, Gridline axisGridline, Gridline gridline1 = null, Gridline gridline2 = null, ComponentInterferenceTestType testType = ComponentInterferenceTestType.IntersectsComponent, ModelAxisDirection wallFaceDirection = ModelAxisDirection.NONE)
        {
            // STEP 1: Validate arguments
                if (testType == ComponentInterferenceTestType.EnclosesComponent)
                {
                    throw new NotImplementedException("EnclosesComponent test type is not supported yet by WallSpan.GetWallSpansAlongAxis()");
                }

            // STEP 2: Get walls along axis
                List<Wall> walls = Wall.GetWallsAlongAxis(building, axisGridline, gridline1, gridline2, testType, wallFaceDirection);

            // RETURN: Unique wallspans in walls
            return GetWallSpans(walls);
        }


        public static ModelSpanCollection GetHorizontalSliceAlongAxis(Building building, double y, Gridline axisGridline, Gridline gridline1 = null, Gridline gridline2 = null, ComponentInterferenceTestType testType = ComponentInterferenceTestType.IntersectsComponent, ModelAxisDirection wallFaceDirection = ModelAxisDirection.NONE, WallBoundsType wallBoundsType = WallBoundsType.Sheeting, GeometryType geometryType = GeometryType.AsConstructed)
        {
            // STEP 1: Get all wallspans along axis between specified gridlines (gridline1 & gridline2)
                WallSpan[] wallSpans = GetWallSpansAlongAxis(building, axisGridline, gridline1, gridline2, testType, wallFaceDirection);

            // STEP 2: Build modelspan collection to receive horizontal spans along slice
                ModelSpanCollection result = null;
                foreach (WallSpan wallSpan in wallSpans)
                {
                    WallSectionCollection bounds = wallSpan.GetWallBounds(wallBoundsType, geometryType);
                    //WallSectionCollection boundsIntersected = bounds.Intersect(new ModelVerticalRect(bounds.HMin - 10.0, bounds.HMax + 10.0, y, y2, bounds.HAxis), 0.0);
                    //result.Union(boundsIntersected.GetHorizontalSlice(1000.0));

                    ModelSpanCollection wallSpanSlice = bounds.GetHorizontalSlice(y);

                    if (result == null)
                    {
                        result = wallSpanSlice;
                    } 
                    else
                    {
                        result.Union(wallSpanSlice);    
                    }
                }

            // STEP 3: Initialise empty result if we did not find any walls
                if (result == null)
                {
                    ModelAxis resultAxis = (gridline1 != null) ? gridline1.Axis : axisGridline.Axis.ToComplementaryHorizontalAxis();
                    result = new ModelSpanCollection(resultAxis);
                }

            return result;
        }


        #region Fields and Constants

        private AssociativeCollectionPropertyValue _walls;
        private Gridline _end1Gridline;
        private Gridline _end2Gridline;

        private double _girtPositionsOffset = 0;

        //private WallSectionCollection _wallSectionsSheeting;
        //private WallSectionCollection _wallSectionsSheetingNoHoles;
        //private WallSectionCollection _wallSectionsFraming;

        //private WallSectionCollection _wallSectionsSheetingAsSupplied;
        //private WallSectionCollection _wallSectionsFramingAsSupplied;

        private WallSectionCollectionCache _wallBounds;
        private WallSectionCollectionCache _wallBoundsWithHoles;


        private AssociativeCollectionPropertyValue _openings;


        private bool _sheetingIsCurrent;
        private OrderedChildEntityPropertyValue _sheeting;

        private bool _sheetingAsSuppliedIsCurrent;
        private OrderedChildEntityPropertyValue _sheetingAsSupplied;


        private bool _girtsIsCurrent;
        private OrderedChildEntityPropertyValue _girts;

        private bool _girtsAsSuppliedIsCurrent;
        private OrderedChildEntityPropertyValue _girtsAsSupplied;

        // FLAG: When fixedSupports and IntermediateSupports collections require refresh
        private bool _supportsNeedsRefresh;


        #endregion


        #region Constructors

        protected WallSpan(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
        }

        #endregion // Constructors


        #region Derived Properties

        public bool IsExternalBuildingSideWall
        {
            get
            {
                var building = this.Building;
                if (building == null)
                    return false;

                return
                    (this.WallFaceDirection == ModelAxisDirection.Front && this.AxisGridline == building.GridlineFront)
                    || (this.WallFaceDirection == ModelAxisDirection.Rear && this.AxisGridline == building.GridlineRear);
            }
        }

        public double SurfaceAreaSquareMeters
        {
            get
            {
                var sheetingAsConstructed = this.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);
                return sheetingAsConstructed.SurfaceArea / C_SQMM_PER_SQM;
            }
        }

        #endregion // Derived Properties


        public Gridline GetEndGridline(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.End1Gridline;
                case WallEnd.End2:
                    return this.End2Gridline;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }



        #region IMetalPartWithFinish

        MetalFinish IMetalPartWithFinish.Finish
        {
            get
            {
                if (this.Building == null)
                    return null;

                return this.Building.WallSheetingFinish;
            }
        }

        #endregion


        #region Bounding Gridline Properties

        public override bool DoGetHasBoundingXGridlines(ComponentBoundsType boundsType)
        {
            return true;
        }

        public override bool DoGetHasBoundingZGridlines(ComponentBoundsType boundsType)
        {
            return true;
        }

        public override bool DoGetHasBoundingYGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }


        protected override Gridline DoGetLeftBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Axis == ModelAxis.X ? this.End1Gridline : this.AxisGridline;
        }
        protected override Gridline DoGetRightBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Axis == ModelAxis.X ? this.End2Gridline : this.AxisGridline;
        }

        protected override Gridline DoGetRearBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Axis == ModelAxis.Z ? this.End1Gridline : this.AxisGridline;
        }
        protected override Gridline DoGetFrontBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Axis == ModelAxis.Z ? this.End2Gridline : this.AxisGridline;
        }


        #endregion


        #region Bounding Coordinate Implementation

        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            var bounds = this.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);

            switch (direction)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    if (direction.GetAxis() == this.Axis)
                    {
                        return (direction.GetAxisIncrement() == ModelAxisIncrement.Up)
                                   ? bounds.HMin
                                   : bounds.HMax;
                    }
                    else
                    {
                        return (direction == this.WallFaceDirection)
                            ? this.OuterCoordinate
                            : this.InnerCoordinate;
                    }

                case ModelAxisDirection.Bottom:
                    return bounds.YMin;

                case ModelAxisDirection.Top:
                    return bounds.YMax;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        #endregion // Bounding Coordinate Implementation


        #region Component Implementation

        public abstract string TitlePrefix { get;  }

        protected override string DoGetTitle()
        {
            var end1Corner = this.End1WallCorner;
            var end2Corner = this.End2WallCorner;

            string end1Code = end1Corner != null ? end1Corner.GetCode() : "(?)";
            string end2Code = end2Corner != null ? end2Corner.GetCode() : "(?)";

            string titleBase = String.Format("{0} {1}-{2}", TitlePrefix, end1Code, end2Code);


            int index = 1;
            var wallSpans = this.Building.WallSpans.ToArray<WallSpan>();
            string title = titleBase;
            while (true)
            {
                bool matched = false;
                foreach (var wall in wallSpans)
                {
                    if (wall.Title == title)
                    {
                        if (wall == this)
                        {
                            return title;
                        }

                        index++;
                        title = String.Concat(titleBase, " #", index.ToString(CultureInfo.InvariantCulture));
                        matched = true;
                        break;
                    }
                }

                if (!matched)
                {
                    return title;
                }
            }

        }

        #endregion // Component Implementation


        #region CMF Properties

        public OrderedChildEntityPropertyValue GetSheeting(GeometryType geometryType)
        {
            switch (geometryType)
            {
                case GeometryType.AsConstructed:
                    return this.Sheeting;

                case GeometryType.AsSupplied:
                    return this.SheetingAsSupplied;

                default:
                    throw new ArgumentOutOfRangeException("geometryType");
            }
        }


        public OrderedChildEntityPropertyValue Sheeting
        {
            get
            {
                if (!this._sheetingIsCurrent)
                {
                    this.RefreshSheeting(this._sheeting, ref this._sheetingIsCurrent, GeometryType.AsConstructed);
                }
                
                return _sheeting;
            }
            protected set { _sheeting = value; }
        }

        public OrderedChildEntityPropertyValue SheetingAsSupplied
        {
            get
            {
                if (!this._sheetingAsSuppliedIsCurrent)
                {
                    this.RefreshSheeting(this._sheetingAsSupplied, ref this._sheetingAsSuppliedIsCurrent, GeometryType.AsSupplied);
                }

                return _sheetingAsSupplied;
            }
            protected set { _sheetingAsSupplied = value; }
        }

        /// <summary>
        /// Clears and replaces specified Sheeting collection with freshly 
        /// calculated wall sheet objects
        /// </summary>
        private void RefreshSheeting(OrderedChildEntityPropertyValue sheetingCollection, ref bool sheetingCollectionIsCurrentFlag, GeometryType geometryType)
        {
            if (sheetingCollection == null)
                return;

            // STEP 1: Build fresh collection of sheeting
                var sheets = this.DoGetSheeting(geometryType);
                if (sheets == null)
                    return;

            // STEP 2: Update Wall Sheeting
                bool manageBatch = this.Environment.TryBatchEditBegin();

                // 2a) Clear current wall sheeting
                    sheetingCollection.Clear(PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);

                // 2b) Append new wall sheeting
                    foreach (WallSheet sheet in sheets)
                    {
                        sheetingCollection.AppendValue(sheet, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.SuppressChangeNotifications);
                    }

                // 2c) Filter wall sheeting (now that it is properly joined to the building)
                    this.RefreshSheetingFilterSheets(sheetingCollection, geometryType);

                if (manageBatch)
                {
                    this.Environment.BatchEditFinish();
                }

            // STEP 3: FLAG collection up to date
                sheetingCollectionIsCurrentFlag = true;
        }

        private List<WallSheet> DoGetSheeting(GeometryType geometryType)
        {
            // STEP 1: Determine sheeting material
                SheetMetal sheetingMaterial = this.SheetProfile;
                if (sheetingMaterial == null)
                {
                    return null;
                }

            // STEP 2: Determine sheeting direction
                ModelAxisIncrement sheetErectIncrement = WallSheetingErectDirection.LeftToRight.ToModelAxisDirection(this).GetAxisIncrement();

            // STEP 3: Convert sheeting bounds into linear runs from left to right
                List<WallSheet> result = null;
                bool manageBatch = this.Environment.TryBatchEditBegin();
                try
                {
                    result = DoGetWallSheetingInitializeSheets(geometryType, sheetingMaterial, sheetErectIncrement);
                }
                finally
                {
                    if (manageBatch)
                    {
                        this.Environment.BatchEditFinish();
                    }
                }

            // RETURN: List of wallsheet objects
            return result;
        }


        /// <summary>
        /// Adjust sheeting lengths for convenience of construction. Applies to end walls that pass through 
        /// the centreline of the shed. The sheets either side of the apex are made symmetrical
        /// </summary>
        /// <param name="sheetingCollection"></param>
        /// <param name="geometryType"></param>
        private void RefreshSheetingFilterSheets(OrderedChildEntityPropertyValue sheetingCollection, GeometryType geometryType)
        {
            const double SHEETING_TOP_COORDINATE_TOLERANCE = 150.0;

            // STEP 1: ABORT if filtering should not apply
                if (this.Axis != ModelAxis.Z)
                    return;     // We only need to process end walls

            // STEP 2: Identify "middle" sheet(s)
                // It is possible that the apex point may be at the overlap of two 
                // sheets, in which case the "stepped" sheeting would begin either 
                // side of a pair of sheets. the lower and upper indices allow for this.
                int middleIndexLower = -1; 
                int middleIndexUpper = -1; 
                double middleCoordinate = 0.0;
                for (int index = 0; index < sheetingCollection.Count; index++)
                {
                    WallSheet sheet = sheetingCollection.GetValueAs<WallSheet>(index);
                    if (sheet.PositionMaxCoordinate >= middleCoordinate &&
                        sheet.PositionMinCoordinate <= middleCoordinate)
                    {
                        if (middleIndexLower == -1)
                        {
                            // Only assign the "lower" index on the first sheet we find enclosing the apex
                            middleIndexLower = index;
                        }
                        // Keep assigning upper index until we stop finding sheets that enclose the apex
                        middleIndexUpper = index;
                    }
                }

            // STEP 3: ABORT if the wall span does not cross the apex
                if (middleIndexLower == -1)
                {
                    Debug.Print("WallSpan.DoGetWallSheetingFilterSheets(): WallSpan \"{0}\" does not cross apex. Nothing to do", this.Title);
                    return;
                }

            // STEP 4: Establish overall bounds available to wall
                WallSectionCollection boundsAvailable = this.GetBoundsAvailable(WallBoundsType.Sheeting, geometryType);


            // STEP 5: Where the number of sheets in the end wall is even, we will ensure that the maximum 
            //         "apex height is applied to the middle two sheets" 
                if ((sheetingCollection.Count % 2 == 0) && (middleIndexLower == middleIndexUpper) && (middleIndexUpper < sheetingCollection.Count - 1) && (middleIndexUpper > 0))
                {
                    double previousSheetHeight = (middleIndexLower - 1 >= 0) ? sheetingCollection.GetValueAs<WallSheet>(middleIndexLower - 1).RunsMaxCoordinate : double.MinValue;
                    double nextSheetHeight = (middleIndexLower + 1 < sheetingCollection.Count) ? sheetingCollection.GetValueAs<WallSheet>(middleIndexLower + 1).RunsMaxCoordinate : double.MinValue;

                    // Make the upper/lower sheet indexes back to front so that the next step 
                    // (incrementing the range) will select the middle two sheets for the first 
                    // iteration and equalise them
                    if (previousSheetHeight > nextSheetHeight)
                    {
                        middleIndexUpper -= 1;
                    }
                    else
                    {
                        middleIndexLower += 1;
                    }
                }

            // STEP 6: Adjust sheeting lengths as necessary
                int lowerIndex = middleIndexLower - 1;
                int upperIndex = middleIndexUpper + 1;

                // Tolerance for detecting when the top coordinate of a sheet is "close" to the 
                // top bound of the wall profile is the rise over half a roof sheet, plus the 
                // tolerance factor. Rise is important because sheets will be set to sheet a 
                // sloping roof based on the highest height over the sheet's width, but the 
                // sheet coordinate is in the centre of the sheet.
                double tolerance = Math.Tan(this.Building.RoofPitchRadians)*(this.SheetProfile.SheetWidth / 2.0) + SHEETING_TOP_COORDINATE_TOLERANCE;

                while (lowerIndex >= 0 && upperIndex < sheetingCollection.Count)
                {
                    // Determine maximum heights of each sheet, and whether those maximum heights are near the upper bounds of the wall 
                    var lowerSheet = sheetingCollection.GetValueAs<WallSheet>(lowerIndex);
                    var lowerSheetBoundsTop = boundsAvailable.GetYSpanAt(lowerSheet.PositionCenterCoordinate).Max;
                    bool lowerSheetIsAdjustable = lowerSheet.RunsMaxCoordinate.IsEQ(lowerSheetBoundsTop, tolerance);

                    var upperSheet = sheetingCollection.GetValueAs<WallSheet>(upperIndex);
                    var upperSheetBoundsTop = boundsAvailable.GetYSpanAt(lowerSheet.PositionCenterCoordinate).Max;
                    bool upperSheetIsAdjustable = upperSheet.RunsMaxCoordinate.IsEQ(upperSheetBoundsTop, tolerance);

                    if (lowerSheetIsAdjustable && lowerSheet.RunsMaxCoordinate < upperSheet.RunsMaxCoordinate)
                    {
                        lowerSheet.SetRunUpperCoordinate(lowerSheet.Runs.Count -1, upperSheet.RunsMaxCoordinate);
                    }

                    if (upperSheetIsAdjustable && upperSheet.RunsMaxCoordinate < lowerSheet.RunsMaxCoordinate)
                    {
                        upperSheet.SetRunUpperCoordinate(upperSheet.Runs.Count - 1, lowerSheet.RunsMaxCoordinate);
                    }

                    // Prepare for next iteration
                    lowerIndex--;
                    upperIndex++;
                }
        }

        private List<WallSheet> DoGetWallSheetingInitializeSheets(GeometryType geometryType, SheetMetal sheetingMaterial, ModelAxisIncrement sheetErectIncrement)
        {
            // STEP 1: Get sheeting bounds
            WallSectionCollection sheetingBounds = this.GetWallBounds(WallBoundsType.Sheeting, geometryType);

            // STEP 2: Determine holes that affect sheeting
            ModelVerticalRect[] holes = this.GetOpeningsBoundsFiltered(WallBoundsType.Sheeting, nonSupportBisectableOnly: false, sheetingExcludedOnly: true);

            // STEP 3: Initialise working variables
                double sheetWidth = sheetingMaterial.SheetWidth;
                double sheetHStep = sheetingMaterial.SheetWidth - sheetingMaterial.SheetOverlap;
                if (sheetHStep <= 0.0)
                    return null;

                double sheetHMin = (sheetErectIncrement == ModelAxisIncrement.Up)
                    ? sheetingBounds.HMin
                    : sheetingBounds.HMax - sheetWidth;

                sheetHStep *= (double)sheetErectIncrement; // Downward increment will turn sheet hStep negative


                double targetWallLength = Math.Abs(sheetingBounds.HMin - sheetingBounds.HMax);
                double sheetedWallStart = (sheetErectIncrement == ModelAxisIncrement.Up)
                                          ? sheetingBounds.HMin
                                          : sheetingBounds.HMax;

                double sheetedWallEnd = sheetedWallStart;

            // STEP 4: Iterate along WallSpan length, initialising WallSheet objects
                List<WallSheet> result = new List<WallSheet>();
                while (Math.Abs(sheetedWallEnd - sheetedWallStart) < targetWallLength)
                {
                    // 4a) Identify sheet
                        var sheetHMax = sheetHMin + sheetWidth;

                        var sheetTopProfile = sheetingBounds.TopProfile.Slice(sheetHMin, sheetHMax);
                        var sheetBottomProfile = sheetingBounds.BottomProfile.Slice(sheetHMin, sheetHMax);

                        // TODO: Add a check here for whether the sheeting bounds are within "tolerance" of the end of the wall bounds. If not (and there will be at least one more sheet "overlapping" the current sheet) then adjust the intersect coordinate to the edge of the next overlapped sheet - to prevent full sheets being supplied when the next overlapped sheet would provide coverage)

                        ModelVerticalRect sheetBounds = new ModelVerticalRect(
                            sheetHMin, sheetHMax,
                            WallSectionLine.GetYMin(sheetBottomProfile),
                            WallSectionLine.GetYMax(sheetTopProfile),
                            this.Axis
                        );

                        List<ModelSpan> excludedYSpans = null;
                        int i;

                    // 4b) Determine whether sheet is broken by any holes
                        double sheetHMinIntersect = Math.Max(sheetingBounds.HMin, sheetHMin);
                        double sheetHMaxIntersect = Math.Min(sheetingBounds.HMax, sheetHMax);

                        foreach (var hole in holes)
                        {
                            var intersection = (sheetBounds.Intersect(hole));
                            if (!intersection.IsEmpty && (intersection.HMin <= (sheetHMinIntersect + C_SHEETINGTOLERANCE)) && (intersection.HMax >= (sheetHMaxIntersect - C_SHEETINGTOLERANCE)))
                            {
                                if (excludedYSpans == null)
                                {
                                    excludedYSpans = new List<ModelSpan>();
                                }

                                excludedYSpans.Add(new ModelSpan(ModelAxis.Y, intersection.YMin, intersection.YMax));
                            }
                        }

                        if (excludedYSpans != null)
                        {
                            excludedYSpans.Sort();
                            i = 0;
                            while (i < excludedYSpans.Count - 1)
                            {
                                if (!excludedYSpans[i].Overlaps(excludedYSpans[i + 1]))
                                {
                                    i++;
                                    continue;
                                }

                                excludedYSpans[i] = excludedYSpans[i].Union(excludedYSpans[i + 1]);
                                excludedYSpans.RemoveAt(i + 1);
                            }
                        }

                    // 4c) Create sheet
                        // Create new Sheet
                            var sheet = new WallSheet(this.Environment, new EntityInitArgs(ObjectInitState.Virtual));
                            sheet.PositionCenterOffset = (sheetHMin + sheetHMax) / 2.0;

                        // Populate sheet runs (allowing gaps for wall openings)
                        double y = sheetBounds.YMin;
                        i = 0;
                        while (y < sheetBounds.YMax)
                        {
                            if (excludedYSpans != null && i < excludedYSpans.Count)
                            {
                                if (Math.Abs(excludedYSpans[i].Min - y) > 10.0)
                                {
                                    sheet.SetRunCoordinates(sheet.Runs.Count, y, excludedYSpans[i].Min);
                                }

                                y = excludedYSpans[i].Max;
                                i++;
                            }
                            else
                            {
                                sheet.SetRunCoordinates(sheet.Runs.Count, y, sheetBounds.YMax);
                                y = sheetBounds.YMax;
                            }
                        }

                    // 4d) Append sheet to model
                        result.Add(sheet);

                    // 4e) Move to next sheet
                        sheetedWallEnd = (sheetErectIncrement == ModelAxisIncrement.Up) ? sheetHMax : sheetHMin;
                        sheetHMin += sheetHStep;
                }

            // RETURN: Collection of WallSheet objects
            return result;
        }



        public IWallParentStructure[] ParentStructures
        {
            get
            {
                Dictionary<Guid, IWallParentStructure> result = new Dictionary<Guid, IWallParentStructure>();

                foreach (Wall wall in this.Walls.GetValuesAs<Wall>())
                {
                    foreach (var parentStructure in wall.ParentStructures.GetValuesAs<IWallParentStructure>())
                    {
                        result[parentStructure.Id] = parentStructure;
                    }
                }

                return result.Values.ToArray();
            }
        }

        public WallSectionCollection GetBoundsAvailable(WallBoundsType wallBoundsType, GeometryType geometryType)
        {
            double planeCoord = GetPlaneCoordinate(wallBoundsType);
            double axisGridlineOffset = planeCoord - this.AxisGridline.Coordinate;

            WallSectionCollection rawWallSections = new WallSectionCollection(Axis, planeCoord, this.WallFaceDirection);
            foreach (IWallParentStructure parentStruct in this.ParentStructures)
            {
                rawWallSections.Append(parentStruct.GetWallBoundsAvailable(wallBoundsType, geometryType, Axis, this.AxisGridline, axisGridlineOffset, this.WallFaceDirection));
            }

            return rawWallSections;
        }


        public double GetPlaneCoordinate(WallBoundsType wallBoundsType)
        {
            var wall = this.Walls.GetValueAs<Wall>(0);
            return wall.GetPlaneCoordinate(wallBoundsType);
        }



        public AssociativeCollectionPropertyValue Walls
        {
            get { return _walls; }
            protected set
            {
                // STEP 1: Assign value and detach / attach registration & unregistration handlers
                    if (!
                        CollectionPropertyValue.AssignCollectionPropertyValueWithEvents(
                            ref _walls,
                            value,
                            changeHandler: null,
                            registrationHandler: OnWallsItemRegistered,
                            unregistrationHandler: OnWallsItemUnregistered,
                            broadcastEventsOnCollectionChange: true
                        )
                    )
                    {
                        // Value has not changed. No further processing needed
                        return;
                    }

                // STEP 2: Value has changed! Flush cached data / recalculate dependent data
                    // 2a) Remove this wall span if there are no walls contained within the Walls collection
                    WallSpan.RemoveEmptyWallSpan(this);
            }
        }

        public double GirtPositionsOffset
        {
            get { return _girtPositionsOffset; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_GirtPositionsOffset, value, PropertySetArgs.UserSpecifiedValue); }
        }


        protected virtual void OnWallsItemUnregistered(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            Wall wall = e.Value as Wall;
            if (wall != null)
            {
                wall.EntityPropertyChanged -= OnWallPropertyChanged;
                wall.CachedDataInvalidated -= _handleWallCachedDataInvalidated;
            }

            if (!WallSpan.RemoveEmptyWallSpan(this))
            {
                // RemoveEmptyWallSpan has returned FALSE (i.e. this wall span has not been removed)
                this.InvalidateCachedData();        // Refreshes Supports and other data
                this.RefreshOpenings();
            }
        }

        protected virtual void OnWallsItemRegistered(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            var wall = e.Value as Wall;
            if (wall == null) return;

            wall.EntityPropertyChanged += OnWallPropertyChanged;
            wall.CachedDataInvalidated += _handleWallCachedDataInvalidated;

            this.InvalidateCachedData();
            //this.RefreshSupports();       //This is within InvalidateCachedData
            this.RefreshOpenings();
        }


        //void _openings_ItemUnregistered(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        //{
        //    var opening = e.Value as Opening;
        //    if (opening == null) return;

        //    opening.EntityPropertyChanged -= _handleOpeningPropertyChanged;
        //}

        //void _openings_ItemRegistered(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        //{
        //    var opening = e.Value as Opening;
        //    if (opening == null) return;

        //    opening.EntityPropertyChanged += _handleOpeningPropertyChanged;
        //}


        /// <summary>
        /// Checks to see whether this wall span should be removed from the building 
        /// model (because it has no walls remaining in its collection). Returns TRUE 
        /// if this wall span was removed from the building, or FALSE if it was not.
        /// </summary>
        /// <returns></returns>
        public static bool RemoveEmptyWallSpan(WallSpan target)
        {
            if (target == null)
                return false;

            if (target.IsReading)
                return false;

            Building building = target.Building;
            if (building == null)
                return false;

            if (target.Walls.Count == 0)
            {
                building.WallSpans.DeleteValue(target.Id.ToString(), PropertySetArgs.SystemSpecifiedValue);
                return true;
            }
                
            // RETURN: Wall Span not removed
            return false;
        }


        /// <summary>
        /// Removes all empty wall spans from a building
        /// </summary>
        /// <param name="target"></param>
        /// <returns></returns>
        public static int RemoveEmptyWallSpans(Building target)
        {
            int result = 0;
            IList<string> wallSpanIds = target.WallSpans.KeysNative;
            foreach (string wallSpanId in wallSpanIds)
            {
                WallSpan wallSpan = target.WallSpans.GetValueAs<WallSpan>(wallSpanId);
                if (WallSpan.RemoveEmptyWallSpan(wallSpan))
                {
                    result++;
                }
            }

            return result;
        }



        public void RefreshGirtPositionOffset()
        {
            // TODO: Move this to wall corner

            // ABORT if not possible to continue
                if (Building == null) 
                    return;

                if (this.IsReading || this.Building.IsReading) 
                    return;

            var processedWallSpans = new Dictionary<Guid, WallSpan>();

            foreach (var wall in this.Walls.GetValuesAs<Wall>())
            {
                List<WallCorner> wallCorners = wall.FindAllWallCorners(true, this.Building);
                foreach (var corner in wallCorners)
                {
                    // Attempt to get wall intersection info with the current wall
                    WallIntersectionInfo intersectingInfo = corner.GetWallIntersectionInfo(wall);
                    if (intersectingInfo == null) continue;

                    if (Axis == ModelAxis.X)
                    {
                        // This wall span is a side wall span. Convention is that only end wall spans 
                        // will have their girts "offset" in order to inter-mesh. We should refresh the 
                        // Girt position offsets of any wall spans that meet us at 90 degrees.

                        //TODO: Is there any way to optimise this further?
                        //eg, use "WallIntersectionInfo.IsInsideCorner" method to do a first pass
                        //againt intersecting walls, if they form an inside corner, then we just
                        //adjust the intersecting wall span girt offset, and continue, no need to  
                        //run the full RefreshGirtPositionOffset on it (only reason to have a full
                        //run is to determne there ain't ANY intersecting walls on it so it can
                        //set the girt offset to 0).
                        RefereshIntersectingWallSpanPositionOffset(intersectingInfo.GetIntersectingWalls(90), processedWallSpans);

                        RefereshIntersectingWallSpanPositionOffset(intersectingInfo.GetIntersectingWalls(270), processedWallSpans);
                    }
                    else
                    {
                        // This wall span is an end wall span. It should have offset girts if 
                        // there is any side wall span forming an inside corner with it.
                        if (intersectingInfo.ContainsInsideCorner())
                        {
                            this.GirtPositionsOffset = -Building.GirtBreadth;
                            return;
                        }
                    }
                }
            }

            // There are no intersecting walls at 90 degrees forming inside corners, or 
            // the WallSpan is not an endWallSpan
            this.GirtPositionsOffset = 0;

        }


        private void RefereshIntersectingWallSpanPositionOffset(IEnumerable<Wall> intersectingWalls, Dictionary<Guid, WallSpan> processedWallSpans)
        {
            foreach (var wall in intersectingWalls)
            {
                if (wall.WallSpan == null) continue;
                Guid key = wall.WallSpan.Id;

                if (processedWallSpans.ContainsKey(key)) continue;

                wall.WallSpan.RefreshGirtPositionOffset();
                processedWallSpans.Add(key, wall.WallSpan);
            }
        }



        /// <summary>
        /// Gets a collection of fixed supports along the length of the wall, in the order 
        /// they occur along the wall's axis (from low to high coordinate)
        /// </summary>
        public IWallSupport[] FixedSupportsSorted
        {
            get
            {
                if (_fixedSupportsSorted == null || _supportsNeedsRefresh)
                {
                    _fixedSupportsSorted = this.FixedSupports.ToArray<IWallSupport>();
                    Array.Sort(this._fixedSupportsSorted, new WallSupportAxisComparer(this.Axis));
                }

                return _fixedSupportsSorted;
            }
        }
        private IWallSupport[] _fixedSupportsSorted;




        /// <summary>
        /// A collection of fixed supports along the length of the wall (such as mullions at 
        /// wall intersections, or columns)
        /// </summary>
        public AssociativeCollectionPropertyValue FixedSupports
        {
            get
            {
                if (_supportsNeedsRefresh && _fixedSupports != null)
                {
                    this.RefreshSupports();
                }

                return _fixedSupports;
            }
            protected set { CollectionPropertyValue.AssignCollectionPropertyValueWithEvents(ref _fixedSupports, value, changeHandler:OnFixedSupportsChanged); }
        }
        private AssociativeCollectionPropertyValue _fixedSupports;
        



        private void OnFixedSupportsChanged(PropertyValue sender, CollectionPropertyChangedArgs collectionPropertyChangedArgs)
        {
            this._fixedSupportsSorted = null;
            this._allSupportsSorted = null;
        }




        /// <summary>
        /// Gets a collection of fixed supports along the length of the wall, in the order 
        /// they occur along the wall's axis (from low to high coordinate)
        /// </summary>
        public IWallSupport[] IntermediateSupportsSorted
        {
            get
            {
                if (_intermediateSupportsSorted == null || _supportsNeedsRefresh)
                {
                    _intermediateSupportsSorted = this.IntermediateSupports.ToArray<IWallSupport>();
                    Array.Sort(this._intermediateSupportsSorted, new WallSupportAxisComparer(this.Axis));
                }

                return _intermediateSupportsSorted;
            }
        }
        private IWallSupport[] _intermediateSupportsSorted;

        /// <summary>
        /// A collection of intermediate supports along the length of the wall, which have the 
        /// sole purpose of supporting the wall. Supports that perform other functions (such 
        /// as serving as wall corner junctions, or columns supporting the roof) are in the 
        /// FixedSupports collection.
        /// </summary>
        public AssociativeCollectionPropertyValue IntermediateSupports
        {
            get
            {
                if (_supportsNeedsRefresh && _intermediateSupports != null)
                {
                    this.RefreshSupports();
                }

                return _intermediateSupports;
            }
            protected set
            {
                CollectionPropertyValue.AssignCollectionPropertyValueWithEvents(ref _intermediateSupports, value, changeHandler: OnIntermediateSupportsChanged, registrationHandler: OnIntermediateSupportsItemAdded, unregistrationHandler: OnIntermediateSupportsItemRemoved);
            }
        }
        private AssociativeCollectionPropertyValue _intermediateSupports;

        private void OnIntermediateSupportsChanged(PropertyValue sender, CollectionPropertyChangedArgs collectionPropertyChangedArgs)
        {
            this._intermediateSupportsSorted = null;
            this._allSupportsSorted = null;
        }

        private void OnIntermediateSupportsItemAdded(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs collectionPropertyItemRegistrationArgs)
        {
            var support = collectionPropertyItemRegistrationArgs.Value as IWallSupport;
            if (support == null)
                return;

            if (support.OwnerComponent == null)
                support.OwnerComponent = this;

            if (support.OwnerComponent != this)
            {
                throw new InvalidOperationException(
                    String.Format(
                        "Supports added to the IntermediateSupports collection of a WallSpan cannot be owned by another component. Error adding support {0} to WallSpan {1}. It is owned by {2}",
                        support,
                        NamedCMFObject.GetTitleAndIdentity(this),
                        NamedCMFObject.GetTitleAndIdentity(support.OwnerComponent)
                    )
                );                
            }
        }

        private void OnIntermediateSupportsItemRemoved(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs collectionPropertyItemRegistrationArgs)
        {
            var support = collectionPropertyItemRegistrationArgs.Value as IWallSupport;
            if (support == null)
                return;

            if (object.Equals(support.OwnerComponent, this))
                support.OwnerComponent = null;
        }


        public IWallSupport[] AllSupportsSorted
        {
            get
            {
                if (_allSupportsSorted == null || _supportsNeedsRefresh)
                {
                    // STEP 1: Get separate supports collections
                        var fixedSupports = this.FixedSupportsSorted;
                        var intermediateSupports = this.IntermediateSupportsSorted;

                    // STEP 2: Combine separate supports collections into result
                        _allSupportsSorted = ArrayExtensions.Combine(fixedSupports, intermediateSupports);

                    // STEP 3: Sort supports by physical position
                        Array.Sort(_allSupportsSorted, new WallSupportAxisComparer(this.Axis));
                }

                return _allSupportsSorted;
            }
        }
        private IWallSupport[] _allSupportsSorted;


        //public IList<IWallSupport> GetSupports(bool sortResult)
        //{
        //    // STEP 1: Get separate supports collections
        //        var fixedSupports = this.FixedSupports.ToArray<IWallSupport>();
        //        var intermediateSupports = this.IntermediateSupports.ToArray<IWallSupport>();

        //    // STEP 2: Combine separate supports collections into result
        //        var result = new IWallSupport[this.FixedSupports.Count + this.IntermediateSupports.Count];
        //        Array.Copy(fixedSupports, result, fixedSupports.Length);
        //        Array.Copy(intermediateSupports, 0, result, fixedSupports.Length, intermediateSupports.Length);

        //    // STEP 3: Sort supports by physical position
        //        if (sortResult)
        //        {
        //            Array.Sort(result, new WallSupportAxisComparer(this.Axis));
        //        }

        //    return result;
        //}



        public OrderedChildEntityPropertyValue GetGirts(GeometryType geometryType)
        {
            switch (geometryType)
            {
                case GeometryType.AsConstructed:
                    return this.Girts;

                case GeometryType.AsSupplied:
                    return this.GirtsAsSupplied;

                default:
                    throw new ArgumentOutOfRangeException("geometryType");
            }
        }


        public bool RefreshGirts(bool forceRefresh = false)
        {
            if (forceRefresh || !this._girtsIsCurrent)
            {
                this.DoRefreshGirts(this._girts, ref this._girtsIsCurrent, GeometryType.AsConstructed, ObjectInitState.New);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Collection of child Girts, each with a height and a start / end offset along 
        /// the wall's length
        /// </summary>
        public OrderedChildEntityPropertyValue Girts
        {
            get
            {
                return this.GetValueCLR(C_PROPNAME_Girts, ref this._girts);
            }
            protected set
            {
                this._girts = value;
            }
        }

        /// <summary>
        /// Girts as supplied. This collection is not persistent and is only generated on demand.
        /// </summary>
        public OrderedChildEntityPropertyValue GirtsAsSupplied
        {
            get
            {
                if (!this._girtsAsSuppliedIsCurrent)
                {
                    this.DoRefreshGirts(this._girtsAsSupplied, ref this._girtsAsSuppliedIsCurrent, GeometryType.AsSupplied, ObjectInitState.Virtual);
                }

                return this._girtsAsSupplied;
            }
            protected set
            {
                this._girtsAsSupplied = value;
            }
        }


        /// <summary>
        /// Collection of child wall openings (doors, windows, RADs etc)
        /// </summary>
        public AssociativeCollectionPropertyValue Openings
        {
            get { return _openings; }
            protected set
            {
                this._openings = value;
                //// STEP 1: Assign value and detach / attach registration & unregistration handlers
                //    CollectionPropertyValue.AssignCollectionPropertyValueWithEvents(
                //        ref this._openings,
                //        value,
                //        changeHandler: null,
                //        registrationHandler: _openings_ItemRegistered,
                //        unregistrationHandler: _openings_ItemUnregistered,
                //        broadcastEventsOnCollectionChange: true
                //    );
            }
        }

        /// <summary>
        /// Gets the axis that this wall span runs "along" (which determines which coordinate represents 
        /// the H value). For a side wall this is the X axis, for an end wall it is the Z axis.
        /// </summary>
        public abstract ModelAxis Axis { get; }


        /// <summary>
        /// Gets or sets the "face" direction of the wall span. This will be a direction perpendicular 
        /// to the axis.
        /// </summary>
        public ModelAxisDirection WallFaceDirection
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the "alignment" direction of the wall span. 
        /// to the axis.
        /// </summary>
        public WallAlignment WallAlignment
        {
            get
            {
                if (this.Axis == ModelAxis.X)
                    return WallAlignment.Outside;

                if (this.Building == null || this.AxisGridline == null)
                    return WallAlignment.UNSPECIFIED;

                var portalFrame = PortalFrame.FindPortalFrameUsingGridlineX(this.AxisGridline);
                return (portalFrame == null) 
                    ? WallAlignment.UNSPECIFIED 
                    : portalFrame.WallAlignment;
            }
        }


        public double OuterCoordinate
        {
            get
            {
                if (this.Walls == null || this.Walls.Count == 0)
                    return double.NaN;

                return ((Wall) this.Walls.GetValue(this.Walls.FirstKey)).OuterCoordinate;
            }
        }

        public double InnerCoordinate
        {
            get
            {
                if (this.Walls == null || this.Walls.Count == 0)
                    return double.NaN;

                return ((Wall)this.Walls.GetValue(this.Walls.FirstKey)).InnerCoordinate;
            }
        }

        public double SheetingOuterCoordinate
        {
            get
            {
                if (this.Walls == null || this.Walls.Count == 0)
                    return double.NaN;

                return ((Wall)this.Walls.GetValue(this.Walls.FirstKey)).SheetingOuterCoordinate;
            }
        }

        #endregion



        #region Derived Properties

        public bool EnclosesSupport(Entity support)
        {
            // STEP 1: Ensure support is a component
                Component supportComponent = support as Component;
                if (supportComponent == null)
                {
                    throw new ArgumentException("Supports passed to WallSpan.EnclosesSupport must also be building components");
                }

            // STEP 2: Delegate to type-safe method
                return this.EnclosesSupport(supportComponent);
        }

        public bool EnclosesSupport(Component support)
        {
            if (support == null)
            {
                throw new ArgumentNullException("support");
            }

            // STEP 1: Ensure that wall contains support by gridlines
                if (!this.EnclosesComponent(support, ModelAxis.X | ModelAxis.Z, ComponentInterferenceTestMethod.ByBoundingGridlines))
                {
                    return false;
                }

            // STEP 2: Ensure that wall bounds contain the support along the axis
                var supportBounds = support.GetVerticalFaceBounds(this.Axis);
                //var wallBounds = new ModelSpan(this.Axis, this.GetHMin(WallBoundsType.Sheeting), this.GetHMax(WallBoundsType.Sheeting));
                var wallBounds = new ModelSpan(this.Axis, this.End1Gridline.Coordinate, this.End2Gridline.Coordinate);

            return wallBounds.Overlaps(supportBounds.HRange);
        }



        // TODO: Provide ability to override this for individual walls. This should be derived from walls in collection
        public MetalFinish SheetFinish
        {
            get { return (this.Building != null) ? this.Building.WallSheetingFinish : null; }
        }

        public SheetMetal SheetProfile
        {
           get { return (this.Building != null) ? this.Building.WallSheetingProfile : null; }
        }


        public double SheetProfilePanWidth
        {
            get { return this.Building != null ? this.Building.WallSheetingProfilePanWidth : double.NaN; }
        }

        public double SheetProfileCapWidth
        {
            get { return this.Building != null ? this.Building.WallSheetingProfileRibWidth : double.NaN; }
        }

        private void refreshEndGridlines()
        {
            int idxEnd1 = int.MaxValue;
            int idxEnd2 = int.MinValue;
            foreach (Wall item in this.Walls.GetValuesAs<Wall>())
            {
                // TODO: This is a hack to handle walls that have not properly been removed from a wall span. Remove it
                //if (item.IsDeleted || !item.IsRenderable)
                //    continue;

                if (item.End1Gridline != null && item.End1Gridline.Index < idxEnd1)
                {
                    _end1Gridline = item.End1Gridline;
                    idxEnd1 = item.End1Gridline.Index;
                }

                if (item.End2Gridline != null && item.End2Gridline.Index > idxEnd2)
                {
                    _end2Gridline = item.End2Gridline;
                    idxEnd2 = item.End2Gridline.Index;
                }
            }

        }


        public WallCorner End1WallCorner
        {
            get
            {
                if (this.Building == null || this.End1Gridline == null || this.AxisGridline == null)
                {
                    return null;
                }

                return WallCorner.GetWallCornerAt(this.Building, this.End1Gridline, this.AxisGridline);
            }
        }


        public Gridline End1Gridline
        {
            get
            {
                if (_end1Gridline == null)
                    refreshEndGridlines();

                return _end1Gridline;
            }
        }

        public WallCorner End2WallCorner
        {
            get
            {
                if (this.Building == null || this.End1Gridline == null || this.AxisGridline == null)
                {
                    return null;
                }

                return WallCorner.GetWallCornerAt(this.Building, this.End2Gridline, this.AxisGridline);
            }
        }

        public Gridline End2Gridline
        {
            get
            {
                if (_end2Gridline == null)
                    refreshEndGridlines();

                return _end2Gridline;
            }
        }

        public Gridline AxisGridline
        {
            get
            {
                if (this.Walls == null || this.Walls.Count == 0)
                    return null;

                return ((Wall)this.Walls.GetValue(this.Walls.FirstKey)).AxisGridline;
            }
        }

        #endregion


        public override string ToString()
        {
            if (!this.IsRenderable)
                return base.ToString();

            var result = new StringBuilder("{");
            result.Append(this.Class.Title);
            result.Append(": ");

            result.Append("Axis=");
            result.Append(this.Axis);
            result.Append(", ");

            result.Append("AxisGridline=");
            var axisGridline = this.AxisGridline;
            result.Append(axisGridline != null ? axisGridline.ToString() : "[NULL]");
            result.Append(", ");

            result.Append("Id=");
            result.Append(this.Id.ToString());


            result.Append("}");

            return result.ToString();
        }

        /// <summary>
        /// Returns walls at the specified horizontal position
        /// </summary>
        /// <param name="hCoordinate"></param>
        /// <returns></returns>
        public IList<Wall> GetWallsAt(double hCoordinate, WallBoundsType boundsType, double tolerance = ModelPoint.C_PRECISION)
        {
            List<Wall> result = new List<Wall>(this.Walls.Count);
            foreach (var wall in this.Walls.GetValuesAs<Wall>())
            {
                double h1 = wall.GetHCoordinate(WallEnd.End1, boundsType);
                double h2 = wall.GetHCoordinate(WallEnd.End2, boundsType);

                if (hCoordinate.IsBetween(h1, h2, tolerance, ToleranceMode.Inclusive))
                    result.Add(wall);
            }

            return result;
        }


        protected override void OnComponentAdded(Building building)
        {
            base.OnComponentAdded(building);
            
            if (this.IsNew)
            {
                this.InvalidateCachedData();
            }
        }

        #region CMF Methods

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on base functionality
                base.OnEntityPropertyChanged(e);

            // STEP 2: Respond to selected property changes
                switch (e.Property.Name)
                {
                    case C_PROPNAME_GirtPositionsOffset:
                        this.InvalidateCachedData();
                        break;
                }
        }

        protected override OperationResult DoInitializeExisting(CMFObjectInitArgs args)
        {
            var result = base.DoInitializeExisting(args);
            if (!result.IsSuccess())
                return result;

            // STEP 2: Initialise collection properties
                this.DoInitializeCommon(args);

            // FLAG: Loaded data current
                this._girtsIsCurrent = true;    // Persistent property

                this._girtsAsSuppliedIsCurrent = false;         // Virtual Property
                this._sheetingIsCurrent = false;                 // Virtual Property
                this._sheetingAsSuppliedIsCurrent = false;      // Virtual Property

            return result | OperationResult.DataChanged;
        }

        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
            var result = base.DoInitializeNew(args);
            if (!result.IsSuccess())
                return result;

            // STEP 2: Initialise collection properties
                this.DoInitializeCommon(args);

            return result | OperationResult.DataChanged;
        }

        private void DoInitializeCommon(CMFObjectInitArgs args)
        {
            // TODO: Review property initialisation for virtual properties to ensure this is done by the framework
            this._sheeting = new OrderedChildEntityPropertyValue(this, Class.GetProperty(EntityType.PROPNAME_Sheeting));
            this._sheetingIsCurrent = false;

            this._sheetingAsSupplied = new OrderedChildEntityPropertyValue(this, Class.GetProperty(EntityType.PROPNAME_SheetingAsSupplied));
            this._sheetingAsSuppliedIsCurrent = false;

            this._girtsAsSupplied = new OrderedChildEntityPropertyValue(this, Class.GetProperty(EntityType.PROPNAME_GirtsAsSupplied));
            this._girtsAsSuppliedIsCurrent = false;
        }


        void _handleWallCachedDataInvalidated(object sender, EventArgs e)
        {
            if (this.IsReading) 
                return;

            var senderEntity = sender as Entity;
            if (senderEntity != null && senderEntity.IsReading)
                return;

            this.InvalidateCachedData();
        }


        //protected void _handleOpeningPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        //{
        //    if (this.IsReading || (sender != null && sender.IsReading)) 
        //        return;

        //    if (e.Entity != null && e.Entity.IsReading)
        //        return;

        //    switch (e.Property.Name)
        //    {
        //        // Unsure why these properties were not included. Possibly changes to these 
        //        // properties set off invalidation of wall cached data
        //        case Opening.C_PROPNAME_Height:
        //        case Opening.C_PROPNAME_Width:
        //        case Opening.C_PROPNAME_Y:
        //        case Opening.C_PROPNAME_HCoordinate:
        //        case Opening.C_PROPNAME_IsSupportBisectable:

        //        case Opening.C_PROPNAME_End2OpeningMullion:
        //        case Opening.C_PROPNAME_End2LinkedMullion:
        //        case Opening.C_PROPNAME_End2AnchorLinks:
        //        case Opening.C_PROPNAME_End1OpeningMullion:
        //        case Opening.C_PROPNAME_End1LinkedMullion:
        //        case Opening.C_PROPNAME_End1AnchorLinks:

        //            break;
        //    }
        //}


        protected void OnWallPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: ABORT if nothing to do
                if (this.IsReading || (sender != null && sender.IsReading))
                    return;

                // D.Scott: Changed 27-Jan-2015 - see if this cuts load time (was after Step 2)
                if (e.Entity != null && e.Entity.IsReading)
                    return;


            // STEP 2: React to changes in wall objects
                if (e.Entity is Wall)
                {
                    switch (e.Property.Name)
                    {
                        case Wall.EntityType.PROPNAME_WallFaceDirection:
                            if (this.Walls.Count == 1)
                            {
                                // TODO: Consider removing this test and allowing wallspans containing a single wall to be removed and re-created when their child wall is flipped (more consistent with behaviour of wallspans containing multiple walls)
                                this.WallFaceDirection = this.Walls.GetValueAs<Wall>(Walls.FirstKey).WallFaceDirection;
                            }

                            this.RefreshGirtPositionOffset();
                            break;

                        case Wall.EntityType.PROPNAME_Openings:
                            this.RefreshOpenings();
                            this.InvalidateCachedData();
                            break;

                        //case Wall.EntityType.PROPNAME_End1Corner:
                        //case Wall.EntityType.PROPNAME_End2Corner:
                        //    this.RefreshSupports();
                        //    break;
                        default:
                            // Ignore other properties
                            return;
                    }                
                }
                else if (e.Entity is Opening)
                {
                    // Openings are [primarily] children of walls. Any changes to openings 
                    // will be bubbled through the parent wall.
                    switch (e.Property.Name)
                    {
                        case Opening.C_PROPNAME_Height:
                        case Opening.C_PROPNAME_Width:
                        case Opening.C_PROPNAME_Y:
                        case Opening.C_PROPNAME_HCoordinate:
                        case Opening.C_PROPNAME_IsSupportBisectable:

                        case Opening.C_PROPNAME_End2OpeningMullion:
                        case Opening.C_PROPNAME_End2LinkedMullion:
                        case Opening.C_PROPNAME_End2AnchorLinks:
                        case Opening.C_PROPNAME_End1OpeningMullion:
                        case Opening.C_PROPNAME_End1LinkedMullion:
                        case Opening.C_PROPNAME_End1AnchorLinks:
                            this.InvalidateCachedData();
                            break;

                        default:
                            // Ignore other properties
                            return;

                    }
                }
                else
                {
                    // Ignore other child changes
                    return;
                }

            // STEP 3: Invalidate cached data and recalculate Girt positions
                this.InvalidateCachedData();
        }


        /// <summary>
        /// Invalidates cached data and re-calculates items such as girt positions when external factors change. 
        /// 
        /// Currently called on: 
        /// 
        /// * Add/Remove of wall to WallSpan (_walls_ItemRegistered / _walls_ItemUnregistered)
        /// * Join of this wall span to a building model (OnComponentAdded)
        /// * Child wall Cached Data invalidated (_handleWallCachedDataInvalidated)
        /// * Child Opening Property Changes (_handleOpeningPropertyChanged)
        /// * Addition or removal of an Opening ( _handleWallPropertyChanged )
        /// * 
        /// </summary>
        public void InvalidateCachedData()
        {
            this._wallBounds = null;
            this._wallBoundsWithHoles = null;

            if (this.Building == null) 
                return;

            if (this.IsReading || this.Building.IsReading) 
                return;

            this._girtsIsCurrent = false;
            this._girtsAsSuppliedIsCurrent = false;

            this._sheetingAsSuppliedIsCurrent = false;
            this._sheetingIsCurrent = false;

            // Seems to cause endless loop. Invalidation of girt positions is done on change of opening, wall and wallspan properties now
            //this.Building.InvalidateGirtPositions();

            //TODO: TEMP PLACEMENT!!!
            _end1Gridline = null;
            _end2Gridline = null;
            
            // Invalidate supports collection(s)
            this.InvalidateSupports();

            // Update title
            this.RefreshTitle();
        }

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "Girts":
                    value = this._girts;
                    return true;

                case "GirtPositionsOffset":
                    value = this.GirtPositionsOffset;
                    return true;

                case "Openings":
                    value = this.Openings;
                    return true;

                case "Walls":
                    value = this.Walls;
                    return true;

                case "FixedSupports":
                    value = this.FixedSupports;
                    return true;

                case "IntermediateSupports":
                    value = this.IntermediateSupports;
                    return true;

                case "WallFaceDirection":
                    value = this.WallFaceDirection;
                    return true;

                case "WallAlignment":
                    value = this.WallAlignment;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "Girts":
                    if (!this.IsReading)
                        throw new Exception("Read only");

                    this.Girts = (OrderedChildEntityPropertyValue)value;
                    return true;

                case "GirtPositionsOffset":
                    this._girtPositionsOffset = (double) value;
                    return true;

                case "Openings":
                    if (!this.IsReading)
                        throw new Exception("Read only");

                    this.Openings = (AssociativeCollectionPropertyValue)value;
                    return true;

                case "Walls":
                    if (!this.IsReading)
                        throw new Exception("Read only");

                    this.Walls = (AssociativeCollectionPropertyValue)value;
                    return true;

                case "FixedSupports":
                    if (!this.IsReading)
                        throw new Exception("Read only");

                    this.FixedSupports = (AssociativeCollectionPropertyValue)value;
                    return true;

                case "IntermediateSupports":
                    if (!this.IsReading)
                        throw new Exception("Read only");

                    this.IntermediateSupports = (AssociativeCollectionPropertyValue)value;
                    return true;

                case "WallFaceDirection":
                    if (!this.IsReading)
                        throw new Exception("Read only");

                    this.WallFaceDirection = (ModelAxisDirection)value;
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }


        #endregion


        #region Component Methods

        public override bool IsRenderable
        {
            get
            {
                if (!base.IsRenderable) 
                    return false;

                if (this.Walls == null || this.Walls.Count == 0) 
                    return false;

                foreach (var wall in this.Walls.GetValuesAs<Wall>())
                {
                    if (!wall.IsRenderable)
                        return false;
                }

                return true;
            }
        }


        #endregion


        /// <summary>
        /// Gets the bounds of this wall, without geometry for holes (such as doors/windows etc). 
        /// </summary>
        public WallSectionCollection GetWallBounds(WallBoundsType wallBoundsType, GeometryType geometryType)
        {
            // Calculating the position of doors/windows relies on these bounds, 
            // so attempting to include doors/windows here would cause infinite recursion
            return WallSectionCollectionCache.GetWallBounds(ref this._wallBounds, wallBoundsType, geometryType, this.DoGetWallBoundsNoHoles);
        }


        /// <summary>
        /// Get the bounds of this wall, with geometry for holes (such as doors/windows) included. 
        /// 
        /// Generating the opening holes requires bounds for this wall span (which would cause 
        /// infinite recursion, were it not for no-holes versions of all of these bounds being 
        /// available)
        /// </summary>
        /// <param name="wallBoundsType"></param>
        /// <param name="geometryType"></param>
        /// <returns></returns>
        public WallSectionCollection GetWallBoundsWithHoles(WallBoundsType wallBoundsType, GeometryType geometryType)
        {
            return WallSectionCollectionCache.GetWallBounds(ref this._wallBoundsWithHoles, wallBoundsType, geometryType, this.DoGetWallBoundsWithHoles);
        }
        

        private WallSectionCollection DoGetWallBoundsWithHoles(WallBoundsType wallBoundsType, GeometryType geometryType)
        {
            // STEP 1: Save some time and try to begin with the corresponding "no-holes" version. If 
            //         the "no holes" version has been cached already then we'll save 
            //         re-calculating it.
                WallSectionCollection noHolesBounds = GetWallBounds(wallBoundsType, geometryType);

            // STEP 2: Clone the original collection (quicker than re-doing all calculations)
                WallSectionCollection result = new WallSectionCollection(noHolesBounds);

            // STEP 3: Add holes to the new result
                result.AddHoles(this.GetOpeningsBounds(wallBoundsType, geometryType));  

            // RETURN: Specified wall bounds with holes "punched"
            return result;
        }


        /// <summary>
        /// Rebuilds the WallSections collection, ready for rendering
        /// </summary>
        private WallSectionCollection DoGetWallBoundsNoHoles(WallBoundsType wallBoundsType, GeometryType geometryType)
        {
            // STEP 1: ABORT if not possible to continue
                if (this.Building == null)
                    return null;

            // STEP 2: Get wall bounds for each wall in the wall span
                var wallSectionsSources = new List<WallSectionCollection>(this.Walls.Count);
                foreach (Wall wall in Walls.GetValuesAs<Wall>())
                {
                    var wallSections = wall.GetWallBounds(wallBoundsType, geometryType);

                    if (wallSections != null)
                    {
                        wallSectionsSources.Add(wallSections);
                    }
                }

            // RETURN: Merged wall sections - or empty wall sections collection
            return (wallSectionsSources.Count > 0) 
                ? WallSectionCollection.Merge(wallSectionsSources)
                : new WallSectionCollection(this.Axis, 0.0, this.WallFaceDirection);
        }



        /// <summary>
        /// Gets or sets a value that indicates whether the wall will be visible, or can be interacted with by the user.
        /// </summary>
        public PlanDisplayMode PlanDisplayMode
        {
            get;
            set;
        }

        public void AddWall(Wall wall, PropertySetArgs propertySetArgs = PropertySetArgs.UserSpecifiedValue)
        {
            if (wall == null)
                throw new ArgumentNullException("wall");

            if (wall.Axis != this.Axis)
                throw new ArgumentOutOfRangeException("wall", "Wall not on same axis as WallSpan.");

            if (wall.WallFaceDirection != this.WallFaceDirection)
                throw new ArgumentOutOfRangeException("wall", "Wall face direction not the same as WallSpan");

            string key = wall.Id.ToString();
            wall.WallSpan = this;   // This may need to come after the addition to the Walls collection
            if (!this.Walls.ContainsKey(key))
            {
                this.Walls.AppendValue(wall.Id.ToString(), wall, propertySetArgs);
            }
            
        }

        public bool RemoveWall(Wall wall, PropertySetArgs propertySetArgs = PropertySetArgs.UserSpecifiedValue)
        {
            if (wall == null)
                return false;

            string key = wall.Id.ToString();
            if (!this.Walls.ContainsKey(key))
            {
                if (wall.WallSpan == this)
                    throw new Exception("Warning! Wall contains back-pointer to WallSpan which it does not belong to");

                return false;
            }

            this.Walls.DeleteValue(key, propertySetArgs);
            wall.WallSpan = null;            

            return true;
        }


        #region Girt Collection Maintenance


        /// <summary>
        /// Maintain a list of all openings in this wall span (based on openings attached permanently to child walls)
        /// </summary>
        protected void RefreshOpenings()
        {
            // STEP 1: Check state and abort if not possible to continue
                if (Building == null) return;
                if (this.IsReading || this.Building.IsReading) return;
                if (!this.IsRenderable) return;     // WallSpan is not in a valid state yet

            // STEP 2: Ensure all current openings are added + compile a list of 
            //         openings that are "currently" valid for this wallspan
                var openingsCurrent = new Dictionary<string, Opening>();
                foreach (var wall in this.Walls.GetValuesAs<Wall>())
                {
                    foreach (var opening in wall.Openings.GetValuesAs<Opening>())
                    {
                        var openingKey = opening.Id.ToString();

                        openingsCurrent.Add(openingKey, opening);

                        if (!this.Openings.ContainsKey(openingKey))
                            this.Openings.AppendValue(openingKey, opening, PropertySetArgs.SystemSpecifiedValue);
                    }
                }

            // STEP 3: Ensure all (leftover) "non-current" openings are deleted
                foreach (var openingKey in this.Openings.KeysNative)
                {
                    if (!openingsCurrent.ContainsKey(openingKey))
                        this.Openings.DeleteValue(openingKey, PropertySetArgs.SystemSpecifiedValue);                    
                }
        }



        public void InvalidateSupports()
        {
            this._supportsNeedsRefresh = true;

            // CLEAR: Cached data
            this._fixedSupportsSorted = null;
            this._intermediateSupportsSorted = null;
            this._allSupportsSorted = null;
        }

        /// <summary>
        /// Detect and link mullions and other supports to this wall span
        /// </summary>
        protected void RefreshSupports()
        {
            // STEP 1: Check state and abort if not possible to continue
                if (Building == null) return;
                if (this.IsReading || this.Building.IsReading) return;
                if (!this.IsRenderable) return;     // WallSpan is not in a valid state yet
                if (Building.Grid == null) return;

            // STEP 2: Initialise working variables
                var fixedSupportsDictionary = new Dictionary<Guid, IWallSupport>();
                var intermediateMullionsDictionary = new Dictionary<Guid, Mullion>();
                GridAxis gridAxis = Building.Grid.GetGridAxis(this.Axis);

                var end1GridlineIndex = this.End1Gridline.Index;
                var end2GridlineIndex = this.End2Gridline.Index;
                int i;

            //STEP 3: Find Fixed Supports along the axis of the wall span
                // 3a) Find Columns, Awning Columns, Mullions for wall corners "pre"fixed 
                //     supports
                for (i = end1GridlineIndex; i <= end2GridlineIndex; i++)
                {
                    var gridline = gridAxis.Gridlines[i] as Gridline;
                    IWallSupport support = Wall.GetFixedWallSupport(gridline, AxisGridline);
                    if(support != null && support.IsRenderable)
                    {
                        fixedSupportsDictionary[((Entity)support).Id] = support;
                    }
                }

                // 3b) Add Opening Mullions for each opening in the wall span that has one
                foreach (var opening in this.Openings.GetValuesAs<Opening>())
                {
                    if (opening.End1OpeningMullion != null && opening.End1OpeningMullion.IsRenderable)
                        fixedSupportsDictionary[opening.End1OpeningMullion.Id] = opening.End1OpeningMullion;

                    if (opening.End2OpeningMullion != null && opening.End2OpeningMullion.IsRenderable)
                        fixedSupportsDictionary[opening.End2OpeningMullion.Id] = opening.End2OpeningMullion;
                }

                // 3c) Find Intermediate Mullions that were created and managed by other wall 
                //     spans, thus considered as 'fixed' to this wall span
                IList<EntityReferenceInfo> refs = AxisGridline.References.GetReferencesByType(Building.Environment.Classes[Mullion.EntityType.CMF_CLASSID]);
                foreach (var entityReference in refs)
                {
                    var mullion = (Mullion)entityReference.SourceEntity;
                    if (mullion.IsDeleted || mullion.IsDeleting || mullion.State.HasFlag(ObjectState.Deleted))
                    {
                        continue;
                    }

                    // Get intersecting gridline
                    var mullionGridline90 = (this.Axis == ModelAxis.X) ? mullion.SupportOriginXGridline : mullion.SupportOriginZGridline;

                    // Ignore supports outside of this wall span's range
                    if (mullionGridline90.Index > end2GridlineIndex || mullionGridline90.Index < end1GridlineIndex)
                    {
                        continue;
                    }

                    // For side walls, where mullions well away from the wall can be associated with the 
                    // axis gridline, ignore mullions that are not within the wall's bounds.
                        if (this.Axis == ModelAxis.X)
                        {
                            double rearCoordinate = this.GetBoundingCoordinate(ModelAxisDirection.Rear, ComponentBoundsType.OverallBounds);
                            double frontCoordinate = this.GetBoundingCoordinate(ModelAxisDirection.Front, ComponentBoundsType.OverallBounds);
                            double tolerance = this.Building.MullionProfileDepth / 2.0;

                            if (
                                (mullion.SupportFrontZCoordinate < rearCoordinate - tolerance)
                                ||
                                (mullion.SupportRearZCoordinate > frontCoordinate + tolerance)
                                )
                            {
                                continue;
                            }
                        }


                    // "Free" mullions are not fixed supports and Mullions belonging to this wallspan 
                    // are "intermediate" (and are therefore not fixed)
                    if (mullion.OwnerComponent == this)
                    {
                        intermediateMullionsDictionary[mullion.Id] = mullion;
                    }
                    else if (mullion.OwnerComponent != null && mullion.IsRenderable)
                    {
                        // The mullion is an "interesting" mullion. Add it to our list
                        fixedSupportsDictionary[mullion.Id] = mullion;
                    }

                    // Center and Building edge gridlines are a special case. Intermediate mullions on end 
                    // walls will reference these gridlines and then apply a manual offset from them. We need 
                    // to check that an intermediate mullion's owner component is not a wallspan at 90 degrees to us
                    //var ownerWallSpan = mullion.OwnerComponent as WallSpan;
                    //if ((ownerWallSpan != null) && (ownerWallSpan.Axis != this.Axis)) continue;       // D.Scott: NOT SURE WHY THIS IS HERE. There was some issue with intersecting walls (possibly "straight through" intersections?)
                }


                // Synchronise collections. This will un-link any existing supports that were 
                // not detected by this method
                if (this._fixedSupports != null)
                {
                    this._fixedSupports.SynchronizeItems(fixedSupportsDictionary, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                }
                
                if (this._intermediateSupports != null)
                {
                    var removedItems = this._intermediateSupports.SynchronizeItemsWithReport(intermediateMullionsDictionary, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                    foreach (var mullionObject in removedItems.Values)
                    {
                        var mullion = mullionObject as Mullion;
                        if (mullion == null)
                            continue;

                        if (mullion.OwnerComponent == this)
                        {
                            mullion.OwnerComponent = null;
                        }
                    }
                }

                // Leave "needs refresh" flag set if either collection is null - otherwise, CLEAR FLAG
                this._supportsNeedsRefresh = (this._fixedSupports == null) || (this._intermediateSupports == null);



            //// 3d) Pick up any linked mullions or fixed mullions already associated with wall span
            //foreach (var mullion in this.Supports.GetValuesAs<Mullion>())
            //{
            //    // "Free" mullions are not fixed supports and Mullions belonging to this wallspan 
            //    // are "intermediate" (and are therefore not fixed)
            //    if ((mullion.OwnerComponent == null) || (mullion.OwnerComponent == this))
            //    {
            //        intermediateMullionsDictionary[mullion.Id] = mullion;
            //        continue;
            //    }

            //    fixedSupportsDictionary[mullion.Id] = mullion;
            //}

            // STEP 4: ABORT if nothing to do
            // Y.Zhang: This is here so we don't process further when we are in the middle of 
            //          moving, say a side wall in the Z axis - and when one of the wall 
            //          corner hasn't updated it's support just yet!
            //if (fixedSupportsDictionary.Count < 2)
            //    return;

            // STEP 5: Sort fixed and intermediate supports according to occurance along the axis
            //var fixedSupports = new List<IWallSupport>(fixedSupportsDictionary.Values);
            //fixedSupports.Sort(new WallSupportAxisComparer(this.Axis));

            //var intermediateMullions = new List<Mullion>(intermediateMullionsDictionary.Values);
            //intermediateMullions.Sort(new WallSupportAxisComparer(this.Axis));

            // STEP 6: Reconcile all intermediate mullions - moving those already declared into 
            //         position, creating new ones as necessary and removing unnecessary ones.
            //RefreshSupports_ReconcileIntermediateMullions(
            //    fixedSupports,
            //    intermediateMullions,
            //    this.GetOpeningsBoundsFiltered(WallBoundsType.Framing, nonSupportBisectableOnly: true)
            //);

            // STEP 7: Remove any supports no longer on the same gridline as this wall
            //i = 0;
            //while (i < this.Supports.Count)
            //{
            //    IWallSupport support = this.Supports.GetValueAs<IWallSupport>(i);

            //    Gridline supportAxisGridline = (this.Axis == ModelAxis.X)
            //                                       ? support.SupportOriginZGridline
            //                                       : support.SupportOriginXGridline;

            //    Gridline supportGridline90 = (this.Axis == ModelAxis.X)
            //                                       ? support.SupportOriginXGridline
            //                                       : support.SupportOriginZGridline;

            //    if (supportAxisGridline != this.AxisGridline || supportGridline90.Index < end1GridlineAxis || supportGridline90.Index > end2GridlineAxis)
            //    {
            //        // Support is no longer relevent to our collection
            //        RemoveSupport(support);
            //        continue;   // Stay at this index and investigate the new member at this position on the next iteration
            //    }

            //    // Move to the next collection item
            //    i++;
            //}
        }


        public bool IsWallSupportGirtBreak(IWallSupport support)
        {
            // STEP 1: RETURN "No Break" for outside aligned walls
                if (this.WallAlignment == WallAlignment.Outside)
                    return false;

            // STEP 2: RETURN "No girt break" if the support is not located on the axis gridline of the wallSpan
                if (support.SupportOriginZGridline != this.AxisGridline && support.SupportOriginXGridline != this.AxisGridline)
                    return false;

            // STEP 3: Perform interference test to determine whether columns or mullions intersect girts
                var perpendicularAxis = this.WallFaceDirection.GetAxis();

                var supportSection = new ModelSpan(
                    perpendicularAxis,
                    support.GetBoundingCoordinate(perpendicularAxis.GetDirection(ModelAxisIncrement.Down), ComponentBoundsType.OverallBounds),
                    support.GetBoundingCoordinate(perpendicularAxis.GetDirection(ModelAxisIncrement.Up), ComponentBoundsType.OverallBounds)
                );

                var wallSection = new ModelSpan(perpendicularAxis, this.InnerCoordinate, this.OuterCoordinate);

            // RETURN: TRUE if interference test returns positive
            return wallSection.Overlaps(supportSection, 1.0, ToleranceMode.Exclusive);

        }


        public ModelVerticalRect GetWallSupportGirtBreak(IWallSupport support)
        {
            // STEP 1: RETURN "No Break" for non-intersecting supports
                if (!this.IsWallSupportGirtBreak(support))
                    return new ModelVerticalRect();

            // RETURN: Wall Section Vertical Break
            return support.GetVerticalFaceBounds(this.Axis, ComponentBoundsType.OverallBounds);
        }



        /// <summary>
        /// Clears and replaces specified Girts collection with 
        /// newly calculated girts
        /// </summary>
        private void DoRefreshGirts(OrderedChildEntityPropertyValue girtsCollection, ref bool girtsCollectionIsCurrentFlag, GeometryType geometryType, ObjectInitState newGirtsState = ObjectInitState.New, PropertySetArgs propertySetArgs = PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation)
        {
            if (girtsCollection == null)
                return;

            // STEP 1: Build fresh collection of girts
                GirtCandidateCollection girtCandidates = this.DoGetGirtCandidates(geometryType);
                if (girtCandidates == null)
                {
                    return;
                }

                if (girtCandidates.Count == 0 && girtsCollection.Count == 0)
                    return;

            // STEP 2: Begin batch edit if we are not inside a batch already
                 bool manageBatch = this.Environment.TryBatchEditBegin();

            // STEP 3: Clear current girts and Append new girts
                // TODO: Refactor this into a "sync" utility method that can apply properties to CMF objects in a collection - or if that is too generic/difficult, at least a method to update GirtPositions. This same code is used in Building.RefreshGirtPositions

                 // 3a) Update existing girts / add required extra positions
                 int girtsNewCount = 0;
                 for (int i = 0; i < girtCandidates.Count; i++)
                 {
                     var candidate = girtCandidates[i];
                     if (candidate.PositionIsFixedFraming && !candidate.PositionIsDimensionable)
                     {
                         continue;
                     }

                     if (i < girtsCollection.Count)
                     {
                         candidate.FillGirt(girtsCollection.GetValueAs<Girt>(i));
                     }
                     else
                     {
                         Girt newGirt;
                         if (candidate.CreateGirt(out newGirt, newGirtsState).IsSuccess())
                         {
                             girtsCollection.AppendValue(newGirt, propertySetArgs);    
                         }
                     }

                     girtsNewCount++;
                 }

                 // 3b) Remove excess girt positions
                 for (int i = girtsCollection.Count; i > girtsNewCount; i--)
                 {
                     girtsCollection.DeleteValue(i - 1, propertySetArgs);
                 }

            // STEP 4: FLAG that girt collection is current
                girtsCollectionIsCurrentFlag = true;

            // STEP 5: End batch edit if we began it
                if (manageBatch)
                {
                    this.Environment.BatchEditFinish();
                }
        }




        private GirtCandidateCollection DoGetGirtCandidates(GeometryType geometryType)
        {
            // STEP 1: Validate arguments
                if (!geometryType.IsValid())
                {
                    throw new ArgumentOutOfRangeException("geometryType");
                }


            // STEP 2: ABORT if nothing to do
                var building = this.Building;
                if (building == null) 
                    return null;

                if (this.IsReading || this.Building.IsReading) 
                    return null;

            // STEP 3: Initialise working data
                GirtCandidateCollection girtCandidates = new GirtCandidateCollection(this);

                // 3a) Fetch the framing sections collection for the WallSpan
                    //var sections = this.WallSectionsSheeting;       // This used to be WallSectionsFraming ... why??
                    var framingSections = this.GetWallBounds(WallBoundsType.FramingInline, geometryType);       // This used to be WallSectionsFraming ... why??
                    if (framingSections == null || (framingSections.Count == 0))
                    {
                        return girtCandidates;
                    }

                // 3b) Determine various heights at which we will need supporting girts (top and bottom of 
                //     various sections along the wall, which may be stepped)
                    var topEdgeHeights = new SortedList<Int32, List<WallSection>>();
                    var bottomEdgeHeights = new SortedList<Int32, List<WallSection>>();

                    //var sheetingSections = this.WallSectionsSheeting;
                    var sheetingSections = this.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);
                    ModelSpan wallSpanYRange = sheetingSections.YRange;

                    foreach (var section in sheetingSections)
                    {
                        var topHeight = Convert.ToInt32(section.YMax);
                        var bottomHeight = Convert.ToInt32(section.YMin);

                        if (!topEdgeHeights.ContainsKey(topHeight))
                            topEdgeHeights.Add(topHeight, new List<WallSection>());

                        if (!bottomEdgeHeights.ContainsKey(bottomHeight))
                            bottomEdgeHeights.Add(bottomHeight, new List<WallSection>());

                        topEdgeHeights[topHeight].Add(section);
                        bottomEdgeHeights[bottomHeight].Add(section);
                    }


            // STEP 4: Iterate over the offsets in the building's GirtPositions collection
                SheetMetalEngineeringProfile wallEngineering;
                if (!this.Building.Validator.TryGetSheetingEngineeringProfile(this.Building, SheetMetalEngineeringSource.WallSheeting, out wallEngineering))
                {
                    return girtCandidates;  // ABORT if we cannot get wall engineering profile
                }

                double girtSpacingMax = wallEngineering.IntermediateSpanSpacingMax;
                double girtSpacingPreferred = wallEngineering.IntermediateSpanSpacingPreferred;
                double girtOverhangPreferred = wallEngineering.OverhangPreferred;
                double girtOverhangMax = wallEngineering.OverhangMax;
                double girtHeight = this.Building.GirtBreadth;
                double girtHalfHeight = this.Building.GirtBreadth / 2.0;

                foreach (var girtPosition in this.Building.GirtPositions.GetValuesAs<GirtPosition>())
                {
                    // Ignore girt positions out of range
                    if (!wallSpanYRange.Encloses(girtPosition.GetYSpan(this, girtHeight)))
                        continue;

                    // Force eave-line girt to be included for outside aligned end-walls (as sheets 
                    // cannot be fixed to rafters and need extra support)
                    bool isRequiredGirt = (this.Axis == ModelAxis.Z && this.WallAlignment == WallAlignment.Outside && girtPosition.CenterYCoordinate.IsBetween(building.Height - girtHeight, building.Height, ModelPoint.EqualityTolerance));

                    // Force girts in "apex triangle" to be included for all end walls
                    isRequiredGirt |= (this.Axis == ModelAxis.Z && girtPosition.CenterYCoordinate.IsBetween(building.Height, building.RoofApexHeight, ModelPoint.EqualityTolerance));


                    // Add default girt positions
                    girtCandidates.Add(
                        new GirtCandidate(this)
                        {
                            GirtPosition = girtPosition,
                            PositionCoordinate = girtPosition.CenterYCoordinate,
                            PositionIsMovable = false,
                            PositionIsOptional = !isRequiredGirt,
                            PositionRangeConstraint = wallSpanYRange
                        }
                    );
                }

                // Iterate over top/bottom offsets, adding additional girts wherever there is 
                // no default girt within an acceptable distance of the top/bottom edge. These 
                // two method calls will also add "fixedFraming" girt positions to account for 
                // where the top edge of a wall is supported by a rafter or eave purlin.
                girtCandidates.AddWallEdgeGirts(topEdgeHeights, girtOverhangPreferred, girtOverhangMax, girtHeight, ModelAxisDirection.Top);
                girtCandidates.AddWallEdgeGirts(bottomEdgeHeights, girtOverhangPreferred, girtOverhangMax, girtHeight, ModelAxisDirection.Bottom);

            // TODO: Add "opening" rectangle for awning rafters that will cause girts in the vertical range of an awning rafter to stop short of the rafter


            // STEP 5: Refine the girt Candidates - removing unnecessary girts and repositioning girts as necessary
                #region Disabled Code
                // Reposition required-but-movable girts to allow removal of optional neighbours where repositioning can achieve this
                //for (int index = 0; index < girtCandidates.Count; index++)
                //{
                //    GirtPositionCandidate candidate = girtCandidates[index];
                //    if (candidate.PositionType != GirtPositionType.MovableGirt)
                //        continue;

                //    GirtPositionCandidate candidatePrevNeighbor = (index > 0) ? girtCandidates[index - 1] : null;
                //    GirtPositionCandidate candidatePrevNeighbor2 = (index > 1) ? girtCandidates[index - 2] : null;
                //    GirtPositionCandidate candidateNextNeighbor = (index < girtCandidates.Count - 1) ? girtCandidates[index + 1] : null;
                //    GirtPositionCandidate candidateNextNeighbor2 = (index < girtCandidates.Count - 2) ? girtCandidates[index + 2] : null;

                //    double y;
                //    // Try to relocate girt to eliminate both immediate neighbours
                //    if (RefreshGirts_TryFindOptimumGirtPosition(candidate, candidatePrevNeighbor2, candidateNextNeighbor2, girtSpacingPreferred, girtSpacingMax, out y))
                //    {
                //        candidate.Position = y;
                //        break;
                //    }
                //    // Try to relocate girt to eliminate previous neighbour
                //    if (RefreshGirts_TryFindOptimumGirtPosition(candidate, candidatePrevNeighbor2, candidateNextNeighbor, girtSpacingPreferred, girtSpacingMax, out y))
                //    {
                //        candidate.Position = y;
                //        break;
                //    }
                //    // Try to relocate girt to eliminate next neighbour
                //    if (RefreshGirts_TryFindOptimumGirtPosition(candidate, candidatePrevNeighbor, candidateNextNeighbor2, girtSpacingPreferred, girtSpacingMax, out y))
                //    {
                //        candidate.Position = y;
                //        break;
                //    }
                //}
                #endregion

            // STEP 6: Eliminate unnecessary girts
                int idx = 0;
                while (idx < girtCandidates.Count)
                {
                    GirtCandidate candidate = girtCandidates[idx];
                    if (!candidate.PositionIsOptional)
                    {
                        idx++;
                        continue;
                    }

                    GirtCandidate candidatePrevNeighbor = (idx > 0) ? girtCandidates[idx - 1] : null;
                    GirtCandidate candidatePrevNeighbor2 = (idx > 1) ? girtCandidates[idx - 2] : null;
                    GirtCandidate candidateNextNeighbor = (idx < girtCandidates.Count - 1) ? girtCandidates[idx + 1] : null;
                    //GirtPositionCandidate candidateNextNeighbor2 = (idx < girtCandidates.Count - 2) ? girtCandidates[idx + 2] : null;

                    if (candidatePrevNeighbor != null && candidateNextNeighbor != null)
                    {
                        if (candidateNextNeighbor.PositionCoordinate - candidatePrevNeighbor.PositionCoordinate <= girtSpacingPreferred)
                        {
                            girtCandidates.RemoveAt(idx);
                            continue;
                        }

                        if (candidateNextNeighbor.PositionCoordinate - candidatePrevNeighbor.PositionCoordinate <= girtSpacingMax)
                        {
                            // Ensure that gap between previous neighbour and it's previous neighbour isn't 
                            // more than the preferred spacing (don't allow two "max" spans side by side)
                            if (candidatePrevNeighbor2 == null || (candidatePrevNeighbor.PositionCoordinate - candidatePrevNeighbor2.PositionCoordinate <= girtSpacingPreferred))
                            {
                                girtCandidates.RemoveAt(idx);
                                continue;
                            }
                        }
                    }

                    idx++;
                }

            // STEP 7: Calculate spans and runs for each girt
                // 7a) Get bounds of all openings and supports in this wall span, which are used 
                //     to calculate horizontal gaps in individual girt runs
                    var openingsBounds = this.GetOpeningsBounds(WallBoundsType.FramingInline, geometryType);

                // 7b) Get bounds of vertical supports inline and behind. Vertical framing behind will be used 
                //     for overlap candidates, while vertical framing inline will cause breaks in the girt runs.
                        List<ModelVerticalRect> verticalFramingBreaksBounds;
                    List<ModelVerticalRect> overlapCandidatesBounds;
                    this.GetGirtBreaksAndOverlapCandidatesBounds(geometryType, out verticalFramingBreaksBounds, out overlapCandidatesBounds);

                // 7c) Fill girt runs for each candidate
                    for (int index = 0; index < girtCandidates.Count; index++)
                    {
                        var candidate = girtCandidates[index];

                        // OPTION 1: Initialise runs for fixed framing candidates
                            if (candidate.PositionIsFixedFraming)
                            {
                                continue; // Skip fixed framing entries. These will already have runs populated where appropriate
                            }

                        // OPTION 2: Initialise runs for proposed girts
                        candidate.FillRuns(
                            geometryType: geometryType,
                            framingSections: framingSections,
                            openingsBounds: openingsBounds,
                            verticalFramingBreaks: verticalFramingBreaksBounds,
                            overlapCandidatesBounds: overlapCandidatesBounds
                            );
                    }

            // RETURN: Collection of girt candidates
            return girtCandidates;
        }



        public List<ModelVerticalRect> GetGirtOverlapCandidatesBounds(GeometryType geometryType)
        {
            List<ModelVerticalRect> verticalFramingBreaksBounds;
            List<ModelVerticalRect> overlapCandidatesBounds;
            this.GetGirtBreaksAndOverlapCandidatesBounds(geometryType, out verticalFramingBreaksBounds, out overlapCandidatesBounds);
            return verticalFramingBreaksBounds;
        }

        public List<ModelVerticalRect> GetGirtVerticalFramingBreaksBounds(GeometryType geometryType)
        {
            List<ModelVerticalRect> verticalFramingBreaksBounds;
            List<ModelVerticalRect> overlapCandidatesBounds;
            this.GetGirtBreaksAndOverlapCandidatesBounds(geometryType, out verticalFramingBreaksBounds, out overlapCandidatesBounds);
            return verticalFramingBreaksBounds;
        }


        public void GetGirtBreaksAndOverlapCandidatesBounds(GeometryType geometryType, out List<ModelVerticalRect> verticalFramingBreaksBounds, out List<ModelVerticalRect> overlapCandidatesBounds)
        {
            // STEP 1: Establish a collection of all vertical framing members.
                var verticalFraming = this.AllSupportsSorted;

            // STEP 2: Initialise Vertical support bounds. Used to calculate horizontal breaks 
            //         in girts that are aligned "flush" with certain supports. When a wall is flush aligned, 
            //         certain framing members (such as columns) will require fixing with angle brackets
                verticalFramingBreaksBounds = new List<ModelVerticalRect>(verticalFraming.Length);

            // STEP 3: Initialise Vertical support bounds for vertical supports that are offset to the girts 
            //         (irrespective of girt alignment). These can be used as overlap points for 
            //         girt runs
                overlapCandidatesBounds = new List<ModelVerticalRect>(verticalFraming.Length);

            // STEP 4: Iterate over vertical framing members, sorting them into inline and behind collections
                foreach (var support in verticalFraming)
                {
                    if (!support.IsRenderable)
                        continue;

                    ModelVerticalRect girtBreakBounds = support.GetWallSupportGirtBreak(this, WallBoundsType.FramingInline, geometryType);
                    if (!girtBreakBounds.IsEmpty)
                    {
                        // Support extends into the "inline" framing plane
                        verticalFramingBreaksBounds.Add(girtBreakBounds);
                    }
                    else
                    {
                        // Support is located behind the wall. Use its default bounds to 
                        // calculate an overlap candidate
                        overlapCandidatesBounds.Add(support.GetVerticalFaceBounds(this.Axis, ComponentBoundsType.OverallBounds));
                    }
                }

            // STEP 5: Sort collections of bounds
                // NOT NECESSARY: Since source collection (verticalframing) is already sorted
                //verticalFramingBreaksBounds.Sort(ModelVerticalRectHorizontalComparer.Instance);
                //verticalFramingOverlapCandidatesBounds.Sort(ModelVerticalRectHorizontalComparer.Instance);
        }


        /// <summary>
        /// Gets a GirtCandidate representing fixed framing at the top edge of this wall (at the 
        /// specified location along the wall)
        /// </summary>
        /// <param name="axisCoordinate">[Horizontal] point along the wall length where the fixed framing should be found</param>
        /// <param name="topEdgeY">Vertical position of the top edge being tested at the horizontal location</param>
        /// <param name="requiredOverlap">Distance that top edge of wall sheeting is required to overlap the fixed framing by</param>
        /// <returns></returns>
        public GirtCandidate GetTopEdgeFixedFramingAt(double axisCoordinate, double topEdgeY, double requiredOverlap = 30.0)
        {
            // TODO: Enhance the intelligence of this method
            GirtCandidate result;

            switch (this.Axis)
            {
                case ModelAxis.X:
                    // Side Wall
                        // TEST 1: Check for front-rear sidewall of building
                            if (this.DoTryGetTopEdgeFixedFramingForBuildingEdgeSideWall(axisCoordinate, topEdgeY, out result, requiredOverlap))
                            {
                                return result;      // May be null if top coordinate is not within range of fixed framing
                            }

                        // TEST 2: Check for wall under awning eave
                            // TODO: Take into account walls that may be partially supported (supported only in some sections)
                            // This could happen with an "L" shaped awning where a wall runs along the awning eave of the shorter part of the awning, but under the roof of the wider section
                            if (this.DoTryGetTopEdgeFixedFramingForAwningEdgeSideWall(axisCoordinate, topEdgeY, out result, requiredOverlap))
                            {
                                return result;      // May be null if top coordinate is not within range of fixed framing   
                            }

                        // RETURN: No fixed framing
                        return null;

                case ModelAxis.Z:
                    // End Wall
                        if (this.DoTryGetTopEdgeFixedFramingForEndWall(axisCoordinate, topEdgeY, out result, requiredOverlap))
                        {
                            return result;          // May be null if top coordinate is not within range of fixed framing
                        }

                    // RETURN: No fixed framing
                    return null;

                default:
                    throw new Exception("GetTopEdgeFixedFramingAt() invoked on invalid WallSpan without an Axis value");
            }
        }

        /// <summary>
        /// Gets fixed framing object (virtual representation of rafter) for end wall
        /// </summary>
        /// <param name="axisCoordinate"></param>
        /// <param name="topEdgeY"></param>
        /// <param name="resultCandidate"></param>
        /// <param name="requiredOverlap"></param>
        /// <returns></returns>
        private bool DoTryGetTopEdgeFixedFramingForEndWall(double axisCoordinate, double topEdgeY, out GirtCandidate resultCandidate, double requiredOverlap = 0.0)
        {
            Building building = this.Building;
            resultCandidate = null;

            // STEP 1: ABORT if wall is on wrong axis
                if (this.Axis != ModelAxis.Z)
                {
                    return false;
                }

            // STEP 2: Determine whether specified point joins with building or awning rafter
                double rafterBottomHeight = this.Building.GetHeightAtRafterBottom(axisCoordinate);
                if (topEdgeY >= (rafterBottomHeight + requiredOverlap))
                {
                    resultCandidate = new GirtCandidate(this)
                    {
                        Material = building.RafterMaterial,
                        PositionCoordinate = rafterBottomHeight + (building.RafterMaterial.ProfileDepth / 2.0),
                        PositionIsFixedFraming = true,
                        PositionIsDimensionable = false
                    };
                }

            // RETURN: Wall is Building End Wall / Building End Partition Wall
            return true;
        }

        /// <summary>
        /// Gets fixed framing object (Eave purlin) for side wall on edge of main building
        /// </summary>
        /// <param name="axisCoordinate"></param>
        /// <param name="topEdgeY"></param>
        /// <param name="resultCandidate"></param>
        /// <param name="requiredOverlap"></param>
        /// <returns></returns>
        private bool DoTryGetTopEdgeFixedFramingForBuildingEdgeSideWall(double axisCoordinate, double topEdgeY, out GirtCandidate resultCandidate, double requiredOverlap = 0.0)
        {
            Building building = this.Building;
            resultCandidate = null;

            // STEP 1: ABORT if wall is on wrong axis
                if (this.Axis != ModelAxis.X)
                {
                    return false;
                }

            // STEP 2: ABORT if wall is not at edge of building
                if (
                    !(this.AxisGridline == building.GridlineFront && this.WallFaceDirection == ModelAxisDirection.Front)
                    &&
                    !(this.AxisGridline == building.GridlineRear && this.WallFaceDirection == ModelAxisDirection.Rear)
                    )
                {
                    // RETURN: Wall is NOT building edge side wall
                    return false;
                }

            // STEP 3: Determine whether specified coordinate joins with building eave purlin
                if ((topEdgeY >= (building.GridlineEave.Coordinate - building.EavePurlinMaterial.ProfileDepth + requiredOverlap - ModelPoint.Precision)))
                {
                    if (this.IsExternalBuildingSideWall)
                    {
                        BuildingEavePurlin eavePurlin = building.GetEavePurlin(this.WallFaceDirection);

                        // TODO: Implement method in IWallParentStructure for returning GirtCandidates initialised from fixed framing, with correct materials and bounds
                        resultCandidate = (eavePurlin.Runs.Count > 0)
                            ? GirtCandidate.FromBuildingEavePurlin(eavePurlin, this)
                            : GirtCandidate.FromBuildingRakingBeams(building, this.WallFaceDirection, this);        // There are only raking beams on this side of the shed.

                        var wallBounds = this.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);
                        resultCandidate.Trim(wallBounds.HMin, wallBounds.HMax, 350, true);
                    }
                }

            // RETURN: Wall is Building Edge Side Wall
            return true;
        }

        /// <summary>
        /// Gets fixed framing object (awning eave purlin) for awning side wall at edge of awning
        /// </summary>
        /// <param name="axisCoordinate"></param>
        /// <param name="topEdgeY"></param>
        /// <param name="resultCandidate"></param>
        /// <param name="requiredOverlap"></param>
        /// <returns></returns>
        private bool DoTryGetTopEdgeFixedFramingForAwningEdgeSideWall(double axisCoordinate, double topEdgeY, out GirtCandidate resultCandidate, double requiredOverlap = 0.0)
        {
            Building building = this.Building;
            resultCandidate = null;

            // STEP 1: Determine whether wall is on an awning edge gridline
                IList<Awning> awnings = Awning.GetAwningsWithOuterGridline(this.AxisGridline);
                if (awnings == null)
                {
                    return false;
                }
                
            // STEP 2: Determine whether topEdgeY coordinate is within acceptable range of awning 
            //         eave (for wall to affix to awning eave purlin)
                double eaveHeight = double.MinValue;
                foreach (Awning awning in awnings)
                {
                    eaveHeight = Math.Max(awning.GridlineEave.Coordinate, eaveHeight);
                }

                if (!eaveHeight.IsEqualToModelDimension(double.MinValue) && (topEdgeY >= (eaveHeight - building.AwningPurlinMaterial.ProfileDepth + requiredOverlap - ModelPoint.Precision)))
                {
                    resultCandidate = new GirtCandidate(this)
                    {
                        Material = building.AwningPurlinMaterial,
                        PositionCoordinate = eaveHeight - (building.AwningPurlinMaterial.ProfileDepth / 2.0),
                        PositionIsFixedFraming = true,
                        PositionIsDimensionable = true
                    };
                }

            // RETURN: Wall is Awning Edge Side Wall
            return true;
        }

        /// <summary>
        /// Returns a collection of all wall opening bounds in this wallspan.
        /// </summary>
        /// <param name="boundsType"></param>
        /// <param name="geometryType">Specifies what type of geometry to get. If the geometry is 
        /// "as supplied" then certain opening types will be excluded as they do not have any 
        /// effect on framing or sheeting as supplied (only as constructed)</param>
        /// <returns></returns>
        public ModelVerticalRect[] GetOpeningsBounds(WallBoundsType boundsType, GeometryType geometryType)
        {
            ModelVerticalRect[] result;
            switch (geometryType)
            {
                case GeometryType.AsConstructed:
                    // Include all openings bounds (this method for extra speed)
                    result = new ModelVerticalRect[this.Openings.Count];
                    for (int idx = 0; idx < this.Openings.Count; idx++ )
                    {
                        result[idx] = this.Openings.GetValueAs<Opening>(idx).GetBounds(boundsType);
                    }
                    break;

                case GeometryType.AsSupplied:
                    // Delegate to filtered method
                    result = this.GetOpeningsBoundsFiltered(boundsType, nonSupportBisectableOnly: false, sheetingExcludedOnly: true).ToArray();
                    break;

                default:
                    throw new ArgumentOutOfRangeException("geometryType");
            }


            return result;
        }

        /// <summary>
        /// Returns a collection of all wall opening bounds in this wallspan.
        /// </summary>
        /// <param name="boundsType"></param>
        /// <param name="nonSupportBisectableOnly">Returns only openings that are not bisectable by a support</param>
        /// <param name="sheetingExcludedOnly">Set to TRUE to only include openings if they exclude sheeting </param>
        /// <returns></returns>
        public ModelVerticalRect[] GetOpeningsBoundsFiltered(WallBoundsType boundsType = WallBoundsType.Sheeting, bool nonSupportBisectableOnly = true, bool sheetingExcludedOnly = false)
        {
            var result = new List<ModelVerticalRect>(this.Openings.Count);
            foreach (var item in this.Openings.GetValuesAs<Opening>())
            {
                if (nonSupportBisectableOnly && item.IsSupportBisectable)
                    continue;

                if (sheetingExcludedOnly && !item.ExcludesSheeting)
                    continue;

                result.Add(item.GetBounds(boundsType));
            }

            return result.ToArray();
        }

        #endregion // Girt Collecion


        #region ViewModel Generation

        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            this.AppendModelPlanesForOrtho(planes, drawingController, GeometryType.AsConstructed);
        }

        public void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController, GeometryType geometryType, bool includeSheetingRibs = true)
        {
            this.FillModelPlanesForOrtho(planes, drawingController, geometryType, includeSheetingRibs);
        }


        public IList<ModelPlane> GetModelPlanesForOrtho(DrawingController drawingController, GeometryType geometryType, bool includeSheetingRibs = true)
        {
            List<ModelPlane> planes = new List<ModelPlane>();
            this.FillModelPlanesForOrtho(planes, drawingController, geometryType, includeSheetingRibs);
            return planes;
        }

        protected int FillModelPlanesForOrtho(IList<ModelPlane> planes, DrawingController drawingController, GeometryType geometryType, bool includeSheetingRibs = true)
        {
            // STEP 1: Abort if nothing to do
            if (!this.IsRenderable)
                return 0;

            // STEP 2: Determine which layer to render wall into
            DrawingLayer layer = drawingController.DrawingLayers["walls"];

            // STEP 3: Determine which wall to associate all planes with
            var wall = this.SelectableWall;

            // STEP 4: Append plane(s) for the wall span, with holes
            double sheetProfilePanWidth = (includeSheetingRibs) ? this.SheetProfilePanWidth : 0.0;
            double sheetProfileCapWidth = (includeSheetingRibs) ? this.SheetProfileCapWidth : 0.0;


            WallSectionCollection wallSections = this.GetWallBoundsWithHoles(WallBoundsType.Sheeting, geometryType);
            return (wallSections != null) 
                ? wallSections.FillModelPlanes(planes, layer, sheetProfilePanWidth, sheetProfileCapWidth, 2, wall, this.SheetFinish)
                : 0;

        }


        /// <summary>
        /// Returns a favouired child wall that can be used as the associated component 
        /// for planes rendered from this Wall Span.
        /// </summary>
        public Wall SelectableWall
        {
            get
            {
                Wall wall = null;
                if (this.Walls != null)
                {
                    Wall reservePickWall = null;
                    foreach (var wallSpanWall in this.Walls.GetValuesAs<Wall>())
                    {
                        if (wallSpanWall.IsUserRelocatable)
                        {
                            wall = wallSpanWall;
                        }
                        else
                        {
                            reservePickWall = wallSpanWall;
                        }
                    }

                    if (wall == null)
                        wall = reservePickWall;
                }

                return wall;
            }
        }


        #endregion // ViewModel Generation


        #region Building Validation

        public override void Validate(Validator validator, ValidationMessageCollection messages)
        {
            // Do nothing
        }

        #endregion // Building Validation



        #region Dimensioning


        public override DimensionBase  GetDimensionInstance(string name, DrawingController controller)
        {
            var grid = this.Building.Grid;
            GridDimension gridDimension;

            switch (name.ToLower())
            {
                case "length":
                    var sheeting = this.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);

                    gridDimension = grid.GetDimensionInstance(this.End1Gridline, this.End2Gridline, DimensionEndType.Movable, DimensionEndType.Movable, null);
                    gridDimension.SizingMode = DimensionSizingMode.FullyFlexible;

                    gridDimension.End1Offset = sheeting.HMin - this.End1Gridline.Coordinate;
                    gridDimension.End2Offset = sheeting.HMax - this.End2Gridline.Coordinate;
                    
                    return gridDimension;


                default:
                    return base.GetDimensionInstance(name, controller);
            }
        }





        #endregion // Dimensioning


        public override int GetChildCount()
        {
            int result = 0;

            if (this.Girts != null)
                result += this.Girts.Count;

            return result;
        }

        public override Component GetChild(int index)
        {
            return this.Girts[index] as Component;
        }


        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public const string CMF_CLASSNAME = "WallSpan";
            public static readonly Guid CMF_CLASSID = new Guid("CD05681D-FA94-447E-8C5B-ACBC69DE7700");
            public static readonly Guid CMF_SCHEMAID = new Guid("19562E75-157F-4ABD-B105-F17416E6BB84");


            public const string PROPNAME_Openings = C_PROPNAME_Openings;
            public const string PROPNAME_Girts = C_PROPNAME_Girts;
            public const string PROPNAME_Walls = C_PROPNAME_Walls;
            public const string PROPNAME_FixedSupports = C_PROPNAME_FixedSupports;
            public const string PROPNAME_IntermediateSupports = C_PROPNAME_IntermediateSupports;

            public const string PROPNAME_GirtPositionsOffset = C_PROPNAME_GirtPositionsOffset;

            public const string PROPNAME_GirtsAsSupplied = C_PROPNAME_GirtsAsSupplied;

            public const string PROPNAME_Sheeting = C_PROPNAME_Sheeting;
            public const string PROPNAME_SheetingAsSupplied = C_PROPNAME_SheetingAsSupplied;


            public static readonly Guid PROPID_Openings = new Guid("3CC4F035-3006-4D3C-B471-B7794AA50439");
            public static readonly Guid PROPID_Girts = new Guid("CE0C697E-26AF-4AAF-86A9-D1A015C914E7");
            public static readonly Guid PROPID_Walls = new Guid("EB4A812D-4C0F-47F7-A913-82D35336B705");
            
            public static readonly Guid PROPID_FixedSupports = new Guid("B94AEAA9-1FC1-422F-98AE-C41435D01AAC");
            public static readonly Guid PROPID_IntermediateSupports = new Guid("4972A2F4-4EB2-48F5-8C94-509EC885EB88");
            
            public static readonly Guid PROPID_GirtPositionsOffset = new Guid("E34F66BC-7831-4C18-B769-A7F2278E7A05");

            public static readonly Guid PROPID_GirtsAsSupplied = new Guid("BAE610B0-B19D-4ED3-ACC7-542FEFDEAF1E");

            public static readonly Guid PROPID_Sheeting = new Guid("23BDA6ED-51E1-41AF-8B44-307E7C857882");
            public static readonly Guid PROPID_SheetingAsSupplied = new Guid("44ADC74F-FBF9-48F8-BAFC-92456AA20B6E");

            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }


            protected override void DoRegisterVirtualProperties(Class entityClass)
            {
                var environment = entityClass.Environment;

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_Sheeting,
                        Domain = environment.Root,
                        Name = PROPNAME_Sheeting,
                        InitialState = ObjectInitState.Virtual,

                        IsPersistable = false,

                        Type = OrderedChildEntityPropertyType.Instance,
                        ValueType = ValueTypes.EntityChild,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "Sheeting"
                    }
                );

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_SheetingAsSupplied,
                        Domain = environment.Root,
                        Name = PROPNAME_SheetingAsSupplied,
                        InitialState = ObjectInitState.Virtual,

                        IsPersistable = false,

                        Type = OrderedChildEntityPropertyType.Instance,
                        ValueType = ValueTypes.EntityChild,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "SheetingAsSupplied"
                    }
                );

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_GirtsAsSupplied,
                        Domain = environment.Root,
                        Name = PROPNAME_GirtsAsSupplied,
                        InitialState = ObjectInitState.Virtual,

                        IsPersistable = false,

                        Type = OrderedChildEntityPropertyType.Instance,
                        ValueType = ValueTypes.EntityChild,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "GirtsAsSupplied"
                    }
                );


            }

            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                // TODO: Remove these when CollectionPropertySettings has these properties!
                Property girtsProp = entityClass.Environment.Properties[PROPID_Girts];
                girtsProp.CollectionIndexLinkedPropertyName = LinearRunComponent.EntityType.PROPNAME_Index;
                girtsProp.CollectionParentLinkedPropertyName = Component.EntityType.PROPNAME_Parent;
                girtsProp.CollectionItemPreviousSiblingLinkedPropertyName = LinearRunComponent.EntityType.PROPNAME_PreviousItem;
                girtsProp.CollectionItemNextSiblingLinkedPropertyName = LinearRunComponent.EntityType.PROPNAME_NextItem;

                Property girtsAsSuppliedProp = entityClass.Environment.Properties[PROPID_GirtsAsSupplied];
                girtsAsSuppliedProp.CollectionIndexLinkedPropertyName = LinearRunComponent.EntityType.PROPNAME_Index;
                girtsAsSuppliedProp.CollectionParentLinkedPropertyName = Component.EntityType.PROPNAME_Parent;
                girtsAsSuppliedProp.CollectionItemPreviousSiblingLinkedPropertyName = LinearRunComponent.EntityType.PROPNAME_PreviousItem;
                girtsAsSuppliedProp.CollectionItemNextSiblingLinkedPropertyName = LinearRunComponent.EntityType.PROPNAME_NextItem;

                Property sheetingProp = entityClass.Environment.Properties[PROPID_Sheeting];
                sheetingProp.CollectionIndexLinkedPropertyName = LinearRunComponent.EntityType.PROPNAME_Index;
                sheetingProp.CollectionParentLinkedPropertyName = Component.EntityType.PROPNAME_Parent;
                sheetingProp.CollectionItemPreviousSiblingLinkedPropertyName = LinearRunComponent.EntityType.PROPNAME_PreviousItem;
                sheetingProp.CollectionItemNextSiblingLinkedPropertyName = LinearRunComponent.EntityType.PROPNAME_NextItem;

                Property sheetingAsSuppliedProp = entityClass.Environment.Properties[PROPID_SheetingAsSupplied];
                sheetingAsSuppliedProp.CollectionIndexLinkedPropertyName = LinearRunComponent.EntityType.PROPNAME_Index;
                sheetingAsSuppliedProp.CollectionParentLinkedPropertyName = Component.EntityType.PROPNAME_Parent;
                sheetingAsSuppliedProp.CollectionItemPreviousSiblingLinkedPropertyName = LinearRunComponent.EntityType.PROPNAME_PreviousItem;
                sheetingAsSuppliedProp.CollectionItemNextSiblingLinkedPropertyName = LinearRunComponent.EntityType.PROPNAME_NextItem;


                var environment = entityClass.Environment;

                entityClass.GetProperty(PROPNAME_Sheeting).Settings =
                    new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.Virtual,
                        Title = "Wall Sheeting: As Constructed",
                        Description = "Describes position and length of wall sheets as constructed (and as drawn)",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    };

                entityClass.GetProperty(PROPNAME_SheetingAsSupplied).Settings =
                    new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.Virtual,
                        Title = "Wall Sheeting: As Supplied",
                        Description = "Describes position and length of wall sheets as cut and supplied by the factory",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    };

                entityClass.GetProperty(PROPNAME_GirtsAsSupplied).Settings =
                    new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.Virtual,
                        Title = "Wall Girts: As Supplied",
                        Description = "Describes position and length of wall girts as cut and supplied by the factory",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    };

            }


            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                string className = (args != null && args.Class != null) ? args.Class.Name : CMF_CLASSNAME;
                throw new InvalidOperationException(String.Format("Cannot create a new entity of the type \"{0}\", because the class is abstract!", className));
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



        #region DISCARDS


        //private Girt DoGetGirts_AddGirt(List<Girt> result, double customY, GirtPosition position, WallSectionCollection framingSections, IList<ModelVerticalRect> openingsBounds, IList<ModelVerticalRect> verticalFramingBreaks, IList<ModelVerticalRect> verticalFramingOverlapCandidates )
        //{
        //    const double C_GIRT_LENGTH_MINIMUM = 100.0;
        //    const double C_GIRT_LENGTH_MAXIMUM = 8000.0;

        //    const double C_GIRT_MAX_SPAN = 3500.0;

        //    const double C_GIRT_OVERLAP_MINIMUM = 600.0;
        //    const double C_GIRT_OVERLAP_PERCENT = 20.0;

        //    // STEP 1: Determine actual Y location of new Girt
        //        double girtY;
        //        if (position != null)
        //            girtY = position.GetCenterYCoordinate(this);
        //        else if (!double.IsNaN(customY) && (customY >= framingSections.YMin) && (customY <= framingSections.YMax))
        //            girtY = customY;
        //        else
        //            return null;
        //            //throw new InvalidOperationException("Could not add girt at the specified position. GirtPosition was null and CustomY was outside the vertical range of the WallSpan");

        //    // STEP 2: Fetch the 'run' from WallSectionCollection
        //        // 2a) Get runs across wall sections
        //        var runs = framingSections.GetHorizontalSlice(girtY);

        //        var girtHalfBreadth = this.Building.GirtBreadth / 2.0;
        //        var girtRect = new ModelVerticalRect(runs.Min, runs.Max, girtY - girtHalfBreadth, girtY + girtHalfBreadth, this.Axis);

        //        // 2b) Subtract openings
        //        this.DoGetGirts_AddGirt_ExludeAreas(girtRect, runs, openingsBounds);

        //        // 2c) Subtract vertical framing breaks
        //        this.DoGetGirts_AddGirt_ExludeAreas(girtRect, runs, verticalFramingBreaks);

        //        // 2d) Get overlap candidates
        //        var joinCandidates = this.DoGetGirts_AddGirt_GetOverlapCandidates(girtRect, verticalFramingOverlapCandidates);
        //        var joinCandidatesOverlaps = LinearRunComponent.GetJoinCandidatesOverlaps(joinCandidates, C_GIRT_OVERLAP_PERCENT / 100.0, C_GIRT_OVERLAP_MINIMUM);

        //        if (runs.Count <= 0) 
        //            return null;   // Nothing to do

        //    // STEP 3: Initialise new Girt
        //        var girt = new Girt(this.Environment)
        //        {
        //            Domain = this.Domain, 
        //            InitialState = ObjectInitState.New
        //        };

        //        if (position != null)
        //        {
        //            girt.GirtPosition = position;
        //            girt.PositionCenterOffset = null;
        //        }
        //        else
        //        {
        //            girt.PositionCenterOffset = customY;
        //            girt.GirtPosition = null;
        //        }


        //    ModelSpanCollection excludedAreas = new ModelSpanCollection(this.Axis, runs.Min, runs.Max);
        //    excludedAreas.Subtract(runs);
        //    excludedAreas.Sort();

        //    NumericBounds[] excludedSpans = (excludedAreas.Count > 0) 
        //        ? excludedAreas.ToNumericRangeValues() 
        //        : null;


        //    var girtRuns = LinearRunComponent.GetRuns(
        //        overallSpan: new NumericBounds(runs.Min, runs.Max),
        //        maxMemberLength: C_GIRT_LENGTH_MAXIMUM,
        //        mandatoryLapSpanLengthThreshold: C_GIRT_MAX_SPAN,
        //        minOverlap: C_GIRT_OVERLAP_MINIMUM,
        //        joinCandidates: joinCandidates,
        //        joinCandidatesOverlaps: joinCandidatesOverlaps,
        //        excludedSpans: excludedSpans,
        //        minLength: C_GIRT_LENGTH_MINIMUM
        //    );

        //    girt.Runs.AppendValues(girtRuns, PropertySetArgs.SystemSpecifiedValue);


        //    //// STEP 4: Split runs, where necessary, for openings and supports (for flush walls)
        //    //    // 4a) Split for openings
        //    //        this.RefreshGirtsAddGirtSplitRuns(girt, runs, openingsBounds);

        //    //    // 4b) Split for vertical framing
        //    //        this.RefreshGirtsAddGirtSplitRuns(girt, runs, verticalFramingBreaks);

        //    //// STEP 5: Append all runs to the girt
        //    //    foreach (var run in runs)
        //    //    {
        //    //        if (run.GetRange(ModelPoint.C_TOLERANCE) >= C_GIRT_LENGTH_MINIMUM)
        //    //        {
        //    //            girt.Runs.AppendValue(run, PropertySetArgs.SystemSpecifiedValue);    
        //    //        }
        //    //    }

        //    // STEP 6: Append Girt
        //        result.Add(girt);

        //    // RETURN: Created Girt
        //    return girt;
        //}

        //private List<NumericBounds> DoGetGirts_AddGirt_GetOverlapCandidates(ModelVerticalRect girtRect, IList<ModelVerticalRect> overlapCandidates)
        //{
        //    List<NumericBounds> result = null;

        //    if (overlapCandidates == null || overlapCandidates.Count == 0)
        //        return result;



        //    for (int index = 0; index < overlapCandidates.Count; index++)
        //    {
        //        var overlapCandidate = overlapCandidates[index];

        //        var intersectArea = girtRect.Intersect(overlapCandidate);
        //        if (intersectArea.IsEmpty)
        //            continue;

        //        if (result == null)
        //        {
        //            result = new List<NumericBounds>(overlapCandidates.Count);
        //        }

        //        double joinCandidate = (intersectArea.HMin + intersectArea.HMax) / 2.0;

        //        result.Add(new NumericBounds(joinCandidate, joinCandidate));
        //    }

        //    return result;
        //}

        //private void DoGetGirts_AddGirt_ExludeAreas(ModelVerticalRect girtRect, ModelSpanCollection runs, IList<ModelVerticalRect> exclusionAreas)
        //{
        //    if (exclusionAreas == null || exclusionAreas.Count == 0)
        //        return;

        //    for (int index = 0; index < exclusionAreas.Count; index++)
        //    {
        //        var exclusionArea = exclusionAreas[index];

        //        var excludedArea = girtRect.Intersect(exclusionArea);
        //        if (excludedArea.IsEmpty)
        //            continue;

        //        runs.Subtract(new ModelSpan(this.Axis, exclusionArea.HMin, exclusionArea.HMax));
        //    }
        //}


        //private List<Girt> DoGetGirts(GeometryType geometryType)
        //{
        //    var building = this.Building;
        //    if (building == null) 
        //        return null;

        //    if (this.IsReading || this.Building.IsReading) 
        //        return null;

        //    if (!geometryType.IsValid())
        //    {
        //        throw new ArgumentOutOfRangeException("geometryType");
        //    }

        //    // STEP 1: Fetch the sheeting sections collection for the WallSpan
        //        //var sections = this.WallSectionsSheeting;       // This used to be WallSectionsFraming ... why??
        //        var framingSections = this.GetWallBounds(WallBoundsType.FramingInline, geometryType);       // This used to be WallSectionsFraming ... why??
        //        if (framingSections == null || (framingSections.Count == 0))
        //        {
        //            return null;
        //        }

        //    // STEP 2: Determine various heights at which we will need supporting girts (top and bottom of 
        //    //         various sections along the wall, which may be stepped)
        //        var topEdgeHeights = new SortedList<Int32, List<WallSection>>();
        //        var bottomEdgeHeights = new SortedList<Int32, List<WallSection>>();

        //        //var sheetingSections = this.WallSectionsSheeting;
        //        var sheetingSections = this.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);
        //        ModelSpan wallSpanYRange = sheetingSections.YRange;

        //        foreach (var section in sheetingSections)
        //        {
        //            var topHeight = Convert.ToInt32(section.YMax);
        //            var bottomHeight = Convert.ToInt32(section.YMin);

        //            //if (!topEdgeHeights.ContainsKey(topHeight))
        //            //{
        //            //    if (
        //            //        !this.GetIsTopEdgeSupportedAt(section.End1AxisCoordinate, section.End1UpperYCoordinate)
        //            //        && !this.GetIsTopEdgeSupportedAt(section.End2AxisCoordinate, section.End2UpperYCoordinate))
        //            //    {
        //            //        topEdgeHeights.Add(topHeight, new List<WallSection>());
        //            //    }
        //            //    else if (wallSpanTop.IsEqualToModelDimension((double)topHeight))
        //            //    {

        //            //    }

        //            //}

        //            if (!topEdgeHeights.ContainsKey(topHeight))
        //                topEdgeHeights.Add(topHeight, new List<WallSection>());

        //            if (!bottomEdgeHeights.ContainsKey(bottomHeight))
        //                bottomEdgeHeights.Add(bottomHeight, new List<WallSection>());

        //            topEdgeHeights[topHeight].Add(section);
        //            bottomEdgeHeights[bottomHeight].Add(section);
        //        }



        //    // STEP 3: Get bounds of all openings and supports in this wall span
        //        // 3a) Opening Bounds (used to calculate horizontal gaps in individual girt runs)
        //        var openingsBounds = this.GetOpeningsBounds(WallBoundsType.FramingInline, geometryType);

        //        var verticalFraming = this.AllSupportsSorted;

        //        // Vertical support bounds. Used to calculate horizontal breaks 
        //        // in girts that are aligned "flush" with certain supports. When a wall is flush aligned, 
        //        // certain framing members (such as columns) will require fixing with angle brackets
        //        List<ModelVerticalRect> verticalFramingBreaksBounds = new List<ModelVerticalRect>(verticalFraming.Length);

        //        // Vertical support bounds for vertical supports that are offset to the girts 
        //        // (irrespective of girt alignment). These can be used as overlap points for 
        //        // girt runs
        //        List<ModelVerticalRect> verticalFramingOverlapCandidatesBounds = new List<ModelVerticalRect>(verticalFraming.Length);

            
        //        foreach (var support in verticalFraming)
        //        {
        //            ModelVerticalRect girtBreakBounds = support.GetWallSupportGirtBreak(this, WallBoundsType.FramingInline, geometryType);
        //            if (!girtBreakBounds.IsEmpty)
        //            {
        //                verticalFramingBreaksBounds.Add(girtBreakBounds);
        //            }
        //            else if (support.IsRenderable)
        //            {
        //                verticalFramingOverlapCandidatesBounds.Add(support.GetVerticalFaceBounds(this.Axis, ComponentBoundsType.OverallBounds));
        //            }
        //        }
        //        // Sort collections of bounds
        //        verticalFramingBreaksBounds.Sort(ModelVerticalRectHorizontalComparer.Instance);
        //        verticalFramingOverlapCandidatesBounds.Sort(ModelVerticalRectHorizontalComparer.Instance);



        //    // STEP 4: Iterate over the offsets in the building's GirtPositions collection
        //        SheetMetalEngineeringProfile wallEngineering;
        //        if (!this.Building.Validator.TryGetSheetingEngineeringProfile(this.Building, SheetMetalEngineeringSource.WallSheeting, out wallEngineering))
        //            return null;     // ABORT if we cannot get wall engineering profile


        //        double girtSpacingMax = wallEngineering.IntermediateSpanSpacingMax;
        //        double girtSpacingPreferred = wallEngineering.IntermediateSpanSpacingPreferred;
        //        double girtOverhangPreferred = wallEngineering.OverhangPreferred;
        //        double girtOverhangMax = wallEngineering.OverhangMax;
        //        double girtHeight = this.Building.GirtBreadth;
        //        double girtHalfHeight = this.Building.GirtBreadth / 2.0;

        //        GirtCandidateCollection girtCandidates = new GirtCandidateCollection(this);
        //        foreach (var girtPosition in this.Building.GirtPositions.GetValuesAs<GirtPosition>())
        //        {
        //            // Ignore girt positions out of range
        //            if (!wallSpanYRange.Encloses(girtPosition.GetYSpan(this, girtHeight)))
        //                continue;

        //            // Force eave-line girt to be included for outside aligned end-walls (as sheets 
        //            // cannot be fixed to rafters and need extra support)
        //            bool isOptionalFixedGirt = !(this.Axis == ModelAxis.Z && this.WallAlignment == WallAlignment.Outside && girtPosition.CenterYCoordinate.IsBetween(building.Height - girtHeight, building.Height));


        //            // Add default girt positions
        //            girtCandidates.Add(
        //                new GirtCandidate(this)
        //                {
        //                    GirtPosition = girtPosition,
        //                    PositionCoordinate = girtPosition.CenterYCoordinate,
        //                    PositionIsMovable = false,
        //                    PositionIsOptional = isOptionalFixedGirt,
        //                    PositionRangeConstraint = wallSpanYRange
        //                }
        //            );
        //        }

        //        // Iterate over top/bottom offsets, adding additional girts wherever there is 
        //        // no default girt within an acceptable distance of the top/bottom edge. These 
        //        // two method calls will also add "fixedFraming" girt positions to account for 
        //        // where the top edge of a wall is supported by a rafter or eave purlin.
        //        girtCandidates.AddWallEdgeGirts(topEdgeHeights, girtOverhangPreferred, girtOverhangMax, girtHeight, ModelAxisDirection.Top);
        //        girtCandidates.AddWallEdgeGirts(bottomEdgeHeights, girtOverhangPreferred, girtOverhangMax, girtHeight, ModelAxisDirection.Bottom);

        //    // TODO: Add "opening" rectangle for awning rafters that will cause girts in the vertical range of an awning rafter to stop short of the rafter


        //    // STEP 5: Refine the girt Candidates - removing unnecessary girts and repositioning girts as necessary
        //        // Reposition required-but-movable girts to allow removal of optional neighbours where repositioning can achieve this
        //        //for (int index = 0; index < girtCandidates.Count; index++)
        //        //{
        //        //    GirtPositionCandidate candidate = girtCandidates[index];
        //        //    if (candidate.PositionType != GirtPositionType.MovableGirt)
        //        //        continue;

        //        //    GirtPositionCandidate candidatePrevNeighbor = (index > 0) ? girtCandidates[index - 1] : null;
        //        //    GirtPositionCandidate candidatePrevNeighbor2 = (index > 1) ? girtCandidates[index - 2] : null;
        //        //    GirtPositionCandidate candidateNextNeighbor = (index < girtCandidates.Count - 1) ? girtCandidates[index + 1] : null;
        //        //    GirtPositionCandidate candidateNextNeighbor2 = (index < girtCandidates.Count - 2) ? girtCandidates[index + 2] : null;

        //        //    double y;
        //        //    // Try to relocate girt to eliminate both immediate neighbours
        //        //    if (RefreshGirts_TryFindOptimumGirtPosition(candidate, candidatePrevNeighbor2, candidateNextNeighbor2, girtSpacingPreferred, girtSpacingMax, out y))
        //        //    {
        //        //        candidate.Position = y;
        //        //        break;
        //        //    }
        //        //    // Try to relocate girt to eliminate previous neighbour
        //        //    if (RefreshGirts_TryFindOptimumGirtPosition(candidate, candidatePrevNeighbor2, candidateNextNeighbor, girtSpacingPreferred, girtSpacingMax, out y))
        //        //    {
        //        //        candidate.Position = y;
        //        //        break;
        //        //    }
        //        //    // Try to relocate girt to eliminate next neighbour
        //        //    if (RefreshGirts_TryFindOptimumGirtPosition(candidate, candidatePrevNeighbor, candidateNextNeighbor2, girtSpacingPreferred, girtSpacingMax, out y))
        //        //    {
        //        //        candidate.Position = y;
        //        //        break;
        //        //    }
        //        //}


        //    // STEP 6: Eliminate unnecessary girts
        //        int idx = 0;
        //        while (idx < girtCandidates.Count)
        //        {
        //            GirtCandidate candidate = girtCandidates[idx];
        //            if (!candidate.PositionIsOptional)
        //            {
        //                idx++;
        //                continue;
        //            }

        //            GirtCandidate candidatePrevNeighbor = (idx > 0) ? girtCandidates[idx - 1] : null;
        //            GirtCandidate candidatePrevNeighbor2 = (idx > 1) ? girtCandidates[idx - 2] : null;
        //            GirtCandidate candidateNextNeighbor = (idx < girtCandidates.Count - 1) ? girtCandidates[idx + 1] : null;
        //            //GirtPositionCandidate candidateNextNeighbor2 = (idx < girtCandidates.Count - 2) ? girtCandidates[idx + 2] : null;

        //            if (candidatePrevNeighbor != null && candidateNextNeighbor != null)
        //            {
        //                if (candidateNextNeighbor.PositionCoordinate - candidatePrevNeighbor.PositionCoordinate <= girtSpacingPreferred)
        //                {
        //                    girtCandidates.RemoveAt(idx);
        //                    continue;
        //                }

        //                if (candidateNextNeighbor.PositionCoordinate - candidatePrevNeighbor.PositionCoordinate <= girtSpacingMax)
        //                {
        //                    // Ensure that gap between previous neighbour and it's previous neighbour isn't 
        //                    // more than the preferred spacing (don't allow two "max" spans side by side)
        //                    if (candidatePrevNeighbor2 == null || (candidatePrevNeighbor.PositionCoordinate - candidatePrevNeighbor2.PositionCoordinate <= girtSpacingPreferred))
        //                    {
        //                        girtCandidates.RemoveAt(idx);
        //                        continue;
        //                    }
        //                }
        //            }

        //            idx++;
        //        }


        //    List<Girt> result = new List<Girt>(this.Building.GirtPositions.Count);
        //    for (int index = 0; index < girtCandidates.Count; index++)
        //    {
        //        GirtCandidate candidate = girtCandidates[index];
        //        if (candidate.PositionIsFixedFraming)
        //        {
        //            if (this.IsExternalBuildingSideWall)
        //            {
        //                var eavePurlinGirt = Girt.FromEavePurlin(building.GetEavePurlin(this.WallFaceDirection));
        //                if (eavePurlinGirt.Runs.Count > 0)
        //                {
        //                    result.Add(eavePurlinGirt);    
        //                }
        //                else
        //                {
        //                    // TODO: Add girt initialised to raking beam properties
        //                }
                        
        //            }
        //            continue;
        //        }

        //        double candidatePositionCoordinate = (candidate.GirtPosition != null)
        //                                                 ? double.NaN
        //                                                 : candidate.PositionCoordinate;

        //        DoGetGirts_AddGirt(
        //            result: result, 
        //            customY: candidatePositionCoordinate, 
        //            position: candidate.GirtPosition, 
        //            framingSections: framingSections, 
        //            openingsBounds: openingsBounds, 
        //            verticalFramingBreaks: verticalFramingBreaksBounds, 
        //            verticalFramingOverlapCandidates: verticalFramingOverlapCandidatesBounds
        //        );
        //    }

        //    return result;
        //}


        //private bool BuildGirts_TryFindOptimumGirtPosition(GirtPositionCandidate candidate, GirtPositionCandidate prevNeighbor, GirtPositionCandidate nextNeighbor, double girtSpacingPreferred, double girtSpacingMax, out double yCoordinate)
        //{
        //    double maxTwoSpanSpacing = girtSpacingPreferred + girtSpacingMax;   // Don't allow two "max spans" next to each other
        //    yCoordinate = candidate.PositionCoordinate;

        //    // CHECK 1: If both neighbours are null, then there is nothing we can do to optimise the position
        //        if (prevNeighbor == null && nextNeighbor == null)
        //        {
        //            return false;
        //        }

        //    // CHECK 2: If there are two neighbours, and they are close enough together, try 
        //    //          moving the candidate (in the middle) to a position where it is within 
        //    //          the preferred spacing of one neighbour and the max spacing of the other. 
        //    //          If the current position satisfies this condition then it will not be 
        //    //          moved.
        //        if (prevNeighbor != null && nextNeighbor != null)
        //        {
        //            if (nextNeighbor.PositionCoordinate - prevNeighbor.PositionCoordinate > maxTwoSpanSpacing)
        //            {
        //                // there is nothing that can be done to improve the spacing.
        //                return false;
        //            }

        //            if (candidate.PositionCoordinate - prevNeighbor.PositionCoordinate > girtSpacingMax)
        //            {
        //                yCoordinate = prevNeighbor.PositionCoordinate + girtSpacingMax;
        //                return candidate.PositionRangesAllowable.Contains(yCoordinate); // RETURN: FALSE if we cannot improve the position
        //            }

        //            if (nextNeighbor.PositionCoordinate - candidate.PositionCoordinate > girtSpacingMax)
        //            {
        //                yCoordinate = nextNeighbor.PositionCoordinate - girtSpacingMax;
        //                if (candidate.PositionRangesAllowable.Contains(yCoordinate))
        //                    return true;
        //            }

        //            return false;
        //        }

        //    // CHECK 3: One of the neighbours only is not null. Try to move the candidate 
        //    //          within the max allowed spacing
        //        // Get non-null neighbour
        //            double direction;
        //            GirtPositionCandidate neighbor;
        //            if (prevNeighbor != null)
        //            {
        //                neighbor = prevNeighbor;
        //                direction = 1.0;
        //            } else
        //            {
        //                neighbor = nextNeighbor;
        //                direction = -1.0;                
        //            }

        //        // Perform check
        //            if (Math.Abs(neighbor.PositionCoordinate - candidate.PositionCoordinate) > girtSpacingMax)
        //            {
        //                yCoordinate = neighbor.PositionCoordinate + (girtSpacingMax * direction);
        //                return candidate.PositionRangesAllowable.Contains(yCoordinate); // RETURN: FALSE if we cannot improve the position
        //            }

        //    // RETURN: FALSE - We cannot improve on the existing position
        //    return false;
        //}

        //private void RefreshGirtsAddGirtSplitRuns(Girt girt, List<NumericRange> runs, ModelVerticalRect[] exclusionAreas)
        //{
        //    if (exclusionAreas == null || exclusionAreas.Length == 0)
        //        return;

        //    var building = this.Building;
        //    int idx = 0;

        //    // 4a) Split for openings
        //    while (idx < runs.Count)
        //    {
        //        var run = runs[idx];
        //        var runRect = Girt.GetRunBounds(building, girt.PositionCenterCoordinate, this.Axis, run);

        //        // Test this run against every specified exclusion area, checking to see if the run 
        //        // intersects the area. If it does, then we remove, truncate, or split 
        //        // it as appropriate and then process again from the beginnning of the runs 
        //        // list (as the list contents will have changed)
        //        foreach (var bounds in exclusionAreas)
        //        {
        //            var intersectRect = runRect.Intersect(bounds);
        //            if (intersectRect.IsEmpty) 
        //                continue;

        //            // The girt intersects the area
        //            runs.RemoveAt(idx);

        //            if (run.LowerBoundValue.IsLessThanCoordinate(intersectRect.HMin, ModelPoint.Tolerance, ToleranceMode.Exclusive))
        //            {
        //                runs.Insert(idx, new NumericRange(ComparisonOperator.GTE, run.LowerBoundValue, ComparisonOperator.LTE, intersectRect.HMin));
        //                idx++;
        //            }

        //            if (run.UpperBoundValue.IsGreaterThanCoordinate(intersectRect.HMax, ModelPoint.Tolerance, ToleranceMode.Exclusive))
        //            {
        //                runs.Insert(idx, new NumericRange(ComparisonOperator.GTE, intersectRect.HMax, ComparisonOperator.LTE, run.UpperBoundValue));
        //                idx++;
        //            }

        //            // In case other openings might intersect with the new run(s) we should go back to the beginning of the list and start again
        //            idx = -1;
        //            break;
        //        }

        //        // Move to next run
        //        idx++;
        //    }
        //}

        #region To Consider Deleting


        /// <summary>
        /// Reconcile all intermediate mullions - moving those already declared into 
        /// position, creating new ones as necessary and removing unnecessary ones.
        /// </summary>
        /// <param name="fixedSupports"></param>
        /// <param name="fixedOpeningsBounds"></param>
        /// <returns></returns>
        protected virtual int RefreshSupports_ReconcileIntermediateMullions(List<IWallSupport> fixedSupports, List<Mullion> intermediateMullions, ModelVerticalRect[] fixedOpeningsBounds)
        {
            int intermediateCount = 0;

            // STEP 1: Identify pairs of fixed supports and place intermediate 
            //         mullions between them as required.
            for (int i = 0; i < fixedSupports.Count - 1; i++)
            {
                // Get pair of supports
                IWallSupport support1 = fixedSupports[i];
                IWallSupport support2 = fixedSupports[i + 1];

                var support1OpeningMullion = support1 as OpeningMullion;
                var support2OpeningMullion = support2 as OpeningMullion;

                // Skip pairs of supports that are at opposite ends of an opening
                if (support1OpeningMullion != null && support2OpeningMullion != null && support1OpeningMullion.ParentOpening == support2OpeningMullion.ParentOpening)
                    continue;

                RefreshSupports_ReconcileIntermediateMullions_BetweenFixedSupports(support1, support2, fixedOpeningsBounds, intermediateMullions, ref intermediateCount);
            }

            // STEP 2: Clean up unused intermediate mullions
            for (int i = intermediateCount; i < intermediateMullions.Count; i++)
            {
                RemoveSupport(intermediateMullions[i], deleteSupport: true);
            }

            return intermediateCount;
        }







        /// <summary>
        /// Reconciles intermediate mullions between a single pair of fixed supports. This method is 
        /// called as part of RefreshSupports_ReconcileIntermediateMullions()
        /// </summary>
        /// <param name="fixedSupport1"></param>
        /// <param name="fixedSupport2"></param>
        /// <param name="fixedOpeningsBounds"></param>
        /// <param name="intermediateMullions"></param>
        /// <param name="intermediateMullionCount"></param>
        protected abstract void RefreshSupports_ReconcileIntermediateMullions_BetweenFixedSupports(IWallSupport fixedSupport1, IWallSupport fixedSupport2, ModelVerticalRect[] fixedOpeningsBounds, List<Mullion> intermediateMullions, ref int intermediateMullionCount);



        /// <summary>
        /// Creates or updates an existing intermediate mullion to match the specified Z coordinate 
        /// and reference gridline.
        /// </summary>
        /// <param name="intermediateMullions"></param>
        /// <param name="intermediateMullionCount"></param>
        /// <param name="portalFrame"></param>
        /// <param name="zCoordinate"></param>
        /// <param name="zGridline"></param>
        /// <param name="mullionParent"></param>
        /// <param name="openFaceDirection"></param>
        protected virtual void ReconcileIntermediateMullion(List<Mullion> intermediateMullions, ref int intermediateMullionCount, PortalFrame portalFrame, double zCoordinate, Gridline zGridline = null, IMullionParent mullionParent = null, ModelAxisDirection openFaceDirection = ModelAxisDirection.NONE)
        {
            //// STEP 1: Check arguments
            //// 1a) Ensure we are either replacing or appending a support (not attempting to modify past the end of the collection)
            //if (intermediateMullionCount > intermediateMullions.Count)
            //    throw new ArgumentOutOfRangeException("intermediateMullionCount", "Index out of range adding new Support to wall span");

            //// 1b) Automatically determine mullion open face direction
            //if (openFaceDirection == ModelAxisDirection.NONE)
            //{
            //    switch (this.Axis)
            //    {
            //        case ModelAxis.X:   // Side Wall Span
            //            openFaceDirection = (portalFrame.Index == 0) ? ModelAxisDirection.Left : ModelAxisDirection.Right;
            //            break;

            //        case ModelAxis.Z: // End wall span
            //            openFaceDirection = (zCoordinate <= 0) ? ModelAxisDirection.Front : ModelAxisDirection.Rear;
            //            break;

            //        default:
            //            throw new Exception("Internal Error: Unexpected Wall Span Axis in ReconcileIntermediateMullion()");
            //    }
            //}

            //// 1c) Automatically determine zGridline and mullion parent
            //if (mullionParent == null)
            //{
            //    mullionParent = (zGridline != null)
            //        ? this.Building.FindMullionParent(portalFrame, zGridline, true)
            //        : this.Building.FindMullionParent(portalFrame, zCoordinate, out zGridline, true);
            //}

            //if (mullionParent == null)
            //    throw new ArgumentNullException("mullionParent", "Mullion parent was not supplied and could not be determined in ReconcileIntermediateMullion");

            //if (zGridline == null)
            //    throw new ArgumentNullException("gridlineZ", "Z Gridline was not supplied and could not be determined in ReconcileIntermediateMullion");

            //// 1d) Determine X gridline
            //var gridlineX = portalFrame.GridlineX;
            //if (gridlineX == null)
            //    throw new ArgumentException("Specified Portal Frame is not associated with an X gridline", "portalFrame");


            //// STEP 2: ADD or UPDATE mullion
            //Mullion mullion = null;
            //if (intermediateMullionCount == intermediateMullions.Count)
            //{
            //    // OPTION 2a: Create new intermediate Mullion
            //    //TODO: Turn into a Command!!!
            //    mullion = new Mullion(this.Environment);
            //    mullion.Domain = this.Domain;
            //    mullion.InitialState = ObjectInitState.New;
            //    mullion.OwnerComponent = this;
            //    mullionParent.Mullions.AppendValue(mullion, PropertySetArgs.SystemSpecifiedValue);

            //    this.Supports.AppendValue(mullion, PropertySetArgs.SystemSpecifiedValue);

            //    intermediateMullions.Add(mullion);
            //}
            //else
            //{
            //    // OPTION 2b: Adjust the existing one at index
            //    mullion = intermediateMullions[intermediateMullionCount];
            //    if (mullion.Parent != mullionParent)
            //    {
            //        //Remove the mullion from the current parent and add to the new one - this 2 step process is
            //        //required because simply re-assign the Parent Property for mullion will NOT insert the mullion
            //        //at the correct index for new parent and thus causing problems later.

            //        if (mullion.Parent != null)
            //        {
            //            ((IMullionParent)mullion.Parent).Mullions.RemoveValue(mullion.Index, PropertySetArgs.SystemSpecifiedValue);
            //        }
            //        mullionParent.Mullions.AppendValue(mullion, PropertySetArgs.SystemSpecifiedValue);
            //    }
            //}

            //// STEP 3: Update mullion properties
            //mullion.SupportOriginXGridline = gridlineX;
            //mullion.SupportOriginZGridline = zGridline;
            //mullion.OpenFaceDirection = openFaceDirection;

            //UpdateIntermediateMullionOffset(mullion, zCoordinate - zGridline.Coordinate);

            //// STEP 4: Advance to next intermediate mullion "slot"
            //intermediateMullionCount++;
        }

        /// <summary>
        /// Returns supports linked directly to this wallspan via their OwnerComponent
        /// </summary>
        /// <returns></returns>
        public ISupport[] GetLinkedSupports()
        {
            throw new NotImplementedException();
        }


        //private Dictionary<Guid, ISupport> GetSupports(bool includeInBoundsMullionsOnly = true)
        //{
        //    var building = this.Building;
        //    if (building == null)
        //        return null;

        //    Dictionary<Guid, ISupport> supports = new Dictionary<Guid, ISupport>();

        //    Gridline gridlineX = (this.Axis == ModelAxis.X) ? this.End1Gridline : this.AxisGridline;
        //    Gridline gridlineZ = (this.Axis == ModelAxis.Z) ? this.End1Gridline : this.AxisGridline;
        //    GridAxis hAxis = building.Grid.GetGridAxis(this.Axis);


        //    // Mullions and columns located on gridlines in this wall span's range
        //    for (int h = this.End1Gridline.Index; h <= this.End2Gridline.Index; h++)
        //    {
        //        if (this.Axis == ModelAxis.X)
        //            gridlineX = hAxis.Gridlines.GetValueAs<Gridline>(h);
        //        else
        //            gridlineZ = hAxis.Gridlines.GetValueAs<Gridline>(h);

        //        var support = building.FindWallCornerSupport(gridlineX, gridlineZ, raiseExceptions: false) as ISupport;
        //        if (support != null)
        //        {
        //            supports[support.Id] = support;
        //        }
        //    }

        //    // These are now considered "vertical framing" for an opening
        //    //// Opening mullions
        //    //foreach (var opening in this.Openings.GetValuesAs<Opening>())
        //    //{
        //    //    if (opening.End1OpeningMullion != null)
        //    //        supports[opening.End1OpeningMullion.Id] = opening.End1OpeningMullion;

        //    //    if (opening.End2OpeningMullion != null)
        //    //        supports[opening.End2OpeningMullion.Id] = opening.End2OpeningMullion;
        //    //}


        //    // End supports (columns etc)
        //    ISupport end1Support = this.End1WallCorner != null ? this.End1WallCorner.Support : null;
        //    if (end1Support != null)
        //    {
        //        supports[end1Support.Id] = end1Support;
        //    }
        //    ISupport end2Support = this.End2WallCorner != null ? this.End2WallCorner.Support : null;
        //    if (end2Support != null)
        //    {
        //        supports[end2Support.Id] = end2Support;
        //    }


        //    // Get linked supports
        //    this.FillLinkedMullions(supports, includeInBoundsMullionsOnly);

        //    // RETURN: All unique supports
        //    return supports;
        //}


        ///// <summary>
        ///// Gets a "list" of unique linked mullions
        ///// </summary>
        ///// <param name="includeInBoundsMullionsOnly"></param>
        ///// <returns></returns>
        //public Mullion[] GetLinkedMullions(bool includeInBoundsMullionsOnly)
        //{
        //    Dictionary<Guid, ISupport> supports = new Dictionary<Guid, ISupport>();
        //    FillLinkedMullions(supports, includeInBoundsMullionsOnly);

        //    Mullion[] result = new Mullion[supports.Count];
        //    int i = 0;
        //    foreach (var supportItem in supports)
        //    {
        //        result[i] = (Mullion)supportItem.Value;
        //        i++;
        //    }

        //    return result;
        //}


        ///// <summary>
        ///// Gets a "list" of unique linked mullions, appending the items to 
        ///// the specified dictionary.
        ///// </summary>
        ///// <param name="supports"></param>
        ///// <param name="includeInBoundsMullionsOnly"></param>
        ///// <returns></returns>
        //private int FillLinkedMullions(Dictionary<Guid, ISupport> supports, bool includeInBoundsMullionsOnly)
        //{
        //    int resultCount = 0;

        //    var linkedSupportEntities = this.References.GetReferencesByProperty(this.Environment.Properties[Mullion.EntityType.PROPID_OwnerComponent]);

        //    foreach (var linkedSupport in linkedSupportEntities)
        //    {
        //        if (!includeInBoundsMullionsOnly || this.EnclosesSupport(linkedSupport.SourceEntity))
        //        {
        //            var support = linkedSupport.SourceEntity as Mullion;
        //            if (support != null)
        //            {
        //                resultCount++;
        //                supports[support.Id] = support;
        //            }
        //        }
        //    }

        //    return resultCount;
        //}

        #endregion // To Consider Deleting


        // TODO: DELETE ALL OF THESE MEMBERS

        protected void RemoveSupport(IWallSupport support, bool deleteSupport = false)
        {
            //// STEP 1: Remove the support from our Supports collection
            //int supportIndex = this.Supports.IndexOf(support);
            //if (supportIndex != -1)
            //    Supports.DeleteValue(supportIndex, PropertySetArgs.SystemSpecifiedValue);

            //// STEP 2: Delete the support (if it is deletable)
            //if (deleteSupport)
            //{
            //    var mullion = support as Mullion;
            //    if (mullion != null)
            //    {
            //        var mullionParent = mullion.Parent as IMullionParent;
            //        if (mullionParent != null)
            //            mullionParent.Mullions.DeleteValue(mullion.Index, PropertySetArgs.SystemSpecifiedValue);
            //    }
            //}
        }


        ///// <summary>
        ///// Detect and link mullions and other supports to this wall span
        ///// </summary>
        //protected void RefreshSupports()
        //{
        //    // STEP 1: Check state and abort if not possible to continue
        //    if (Building == null) return;
        //    if (this.IsReading || this.Building.IsReading) return;
        //    if (!this.IsRenderable) return;     // WallSpan is not in a valid state yet
        //    if (Building.Grid == null) return;

        //    // STEP 2: Initialise working variables
        //    var fixedSupportsDictionary = new Dictionary<Guid, IWallSupport>();
        //    var intermediateMullionsDictionary = new Dictionary<Guid, Mullion>();
        //    GridAxis gridAxis = Building.Grid.GetGridAxis(this.Axis);

        //    var end1GridlineAxis = this.End1Gridline.Index;
        //    var end2GridlineAxis = this.End2Gridline.Index;
        //    int i;

        //    //STEP 3: Find Fixed Supports along the axis of the wall span
        //    // 3a) Find Columns, Awning Columns, Mullions for wall corners "pre"fixed 
        //    //     supports
        //    for (i = end1GridlineAxis; i <= end2GridlineAxis; i++)
        //    {
        //        var gridline = gridAxis.Gridlines[i] as Gridline;
        //        IWallSupport support = Wall.GetFixedWallSupport(gridline, AxisGridline);
        //        if (support != null)
        //            fixedSupportsDictionary[((Entity)support).Id] = support;
        //    }

        //    // 3b) Add Opening Mullions for each opening in the wall span that has one
        //    foreach (var opening in this.Openings.GetValuesAs<Opening>())
        //    {
        //        opening.RefreshLinkedSupports();
        //        OpeningMullion openingMullion;

        //        openingMullion = opening.GetEndOpeningMullion(WallEnd.End1);
        //        if (openingMullion != null)
        //            fixedSupportsDictionary[openingMullion.Id] = openingMullion;

        //        openingMullion = opening.GetEndOpeningMullion(WallEnd.End2);
        //        if (openingMullion != null)
        //            fixedSupportsDictionary[openingMullion.Id] = openingMullion;
        //    }

        //    // 3c) Find Intermediate Mullions that were created and managed by other wall 
        //    //     spans, thus considered as 'fixed' to this wall span
        //    IList<EntityReferenceInfo> refs = AxisGridline.References.GetReferencesByType(Building.Environment.Classes[Mullion.EntityType.CMF_CLASSID]);
        //    foreach (var entityReference in refs)
        //    {
        //        var mullion = (Mullion)entityReference.SourceEntity;

        //        // Get intersecting gridline
        //        var mullionGridline90 = (this.Axis == ModelAxis.X) ? mullion.SupportOriginXGridline : mullion.SupportOriginZGridline;

        //        // Ignore supports outside of this wall span's range
        //        if (mullionGridline90.Index > end2GridlineAxis || mullionGridline90.Index < end1GridlineAxis) continue;

        //        // "Free" mullions are not fixed supports and Mullions belonging to this wallspan 
        //        // are "intermediate" (and are therefore not fixed)
        //        if ((mullion.OwnerComponent == null) || (mullion.OwnerComponent == this))
        //        {
        //            intermediateMullionsDictionary[mullion.Id] = mullion;
        //            continue;
        //        }

        //        // Center and Building edge gridlines are a special case. Intermediate mullions on end 
        //        // walls will reference these gridlines and then apply a manual offset from them. We need 
        //        // to check that an intermediate mullion's owner component is not a wallspan at 90 degrees to us
        //        //var ownerWallSpan = mullion.OwnerComponent as WallSpan;
        //        //if ((ownerWallSpan != null) && (ownerWallSpan.Axis != this.Axis)) continue;       // D.Scott: NOT SURE WHY THIS IS HERE. There was some issue with intersecting walls (possibly "straight through" intersections?)

        //        // The mullion is an "interesting" mullion. Add it to our list
        //        fixedSupportsDictionary[mullion.Id] = mullion;
        //    }

        //    //// 3d) Pick up any linked mullions or fixed mullions already associated with wall span
        //    //foreach (var mullion in this.Supports.GetValuesAs<Mullion>())
        //    //{
        //    //    // "Free" mullions are not fixed supports and Mullions belonging to this wallspan 
        //    //    // are "intermediate" (and are therefore not fixed)
        //    //    if ((mullion.OwnerComponent == null) || (mullion.OwnerComponent == this))
        //    //    {
        //    //        intermediateMullionsDictionary[mullion.Id] = mullion;
        //    //        continue;
        //    //    }

        //    //    fixedSupportsDictionary[mullion.Id] = mullion;
        //    //}

        //    // STEP 4: ABORT if nothing to do
        //    // Y.Zhang: This is here so we don't process further when we are in the middle of 
        //    //          moving, say a side wall in the Z axis - and when one of the wall 
        //    //          corner hasn't updated it's support just yet!
        //    if (fixedSupportsDictionary.Count < 2)
        //        return;

        //    // STEP 5: Sort fixed and intermediate supports according to occurance along the axis
        //    var fixedSupports = new List<IWallSupport>(fixedSupportsDictionary.Values);
        //    fixedSupports.Sort(new WallSupportAxisComparer(this.Axis));

        //    var intermediateMullions = new List<Mullion>(intermediateMullionsDictionary.Values);
        //    intermediateMullions.Sort(new WallSupportAxisComparer(this.Axis));

        //    // STEP 6: Reconcile all intermediate mullions - moving those already declared into 
        //    //         position, creating new ones as necessary and removing unnecessary ones.
        //    RefreshSupports_ReconcileIntermediateMullions(
        //        fixedSupports,
        //        intermediateMullions,
        //        this.GetOpeningsBoundsFiltered(WallBoundsType.Framing, nonSupportBisectableOnly: true)
        //    );

        //    // STEP 7: Remove any supports no longer on the same gridline as this wall
        //    i = 0;
        //    while (i < this.Supports.Count)
        //    {
        //        IWallSupport support = this.Supports.GetValueAs<IWallSupport>(i);

        //        Gridline supportAxisGridline = (this.Axis == ModelAxis.X)
        //                                           ? support.SupportOriginZGridline
        //                                           : support.SupportOriginXGridline;

        //        Gridline supportGridline90 = (this.Axis == ModelAxis.X)
        //                                           ? support.SupportOriginXGridline
        //                                           : support.SupportOriginZGridline;

        //        if (supportAxisGridline != this.AxisGridline || supportGridline90.Index < end1GridlineAxis || supportGridline90.Index > end2GridlineAxis)
        //        {
        //            // Support is no longer relevent to our collection
        //            RemoveSupport(support);
        //            continue;   // Stay at this index and investigate the new member at this position on the next iteration
        //        }

        //        // Move to the next collection item
        //        i++;
        //    }
        //}


        #endregion // DISCARDS
    }
}

