using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
   #region Supporting Types

    public class GirtCandidateCollection : PositionCandidateCollection<GirtCandidate>
    {
        #region Constructors

        public GirtCandidateCollection(WallSpan wallSpan)
            : base(wallSpan.Building, 10)
        {
            this.WallSpan = wallSpan;
        }

        #endregion // Constructors


        protected override GirtCandidate DoNewIntermediatePosition(double positionCoordinate, ModelSpan positionRangeConstraint)
        {
            return new GirtCandidate(this.WallSpan)
                       {
                           PositionCoordinate = positionCoordinate,
                           PositionIsMovable = true,
                           PositionIsOptional = false,
                           PositionRangeConstraint = positionRangeConstraint
                       };
        }


        #region Public Methods


        public WallSpan WallSpan { get; private set; }

        //public ModelAxis RunsAxis
        //{
        //    get { return _runsAxis; }
        //    protected set
        //    {
        //        if (!value.IsSingleHorizontalAxis())
        //            throw new ArgumentOutOfRangeException("GirtCandidateCollection Runs axis must be a single horizontal axis");

        //        _runsAxis = value;
        //    }
        //}
        //private ModelAxis _runsAxis;

        public override ModelAxis PositionAxis
        {
            get { return ModelAxis.Y; }
            protected set
            {
                throw new NotSupportedException("GirtPositionCandidateCollection.PositionAxis is read only");
            }
        }

        public void RefreshPositionRangesAllowable(SheetMetalEngineeringProfile sheetMetalEngineering)
        {
            this.RefreshPositionRangesAllowable(
                maximumIntermediateSpacing:sheetMetalEngineering.IntermediateSpanSpacingMax, 
                minimumIntermediateSpacing: double.NaN,
                maximumEndSpacing:sheetMetalEngineering.EndSpanSpacingMax,
                minimumEndSpacing:double.NaN
            );
        }

        /// <summary>
        /// Add fixed girts for wall top and bottom edges
        /// </summary>
        /// <param name="edgeYcoordinates"></param>
        /// <param name="girtOverhangPreferred"></param>
        /// <param name="girtOverhangMax"></param>
        /// <param name="girtProfileBreadth"></param>
        /// <param name="edgeDirection"></param>
        /// <param name="requiredOverlap"></param>
        public void AddWallEdgeGirts(IEnumerable<KeyValuePair<int, List<WallSection>>> edgeYcoordinates, double girtOverhangPreferred, double girtOverhangMax, double girtProfileBreadth, ModelAxisDirection edgeDirection, double requiredOverlap = 30.0)
        {
            // STEP 1: Validate arguments
                if (edgeDirection != ModelAxisDirection.Top && edgeDirection != ModelAxisDirection.Bottom)
                    throw new ArgumentOutOfRangeException("edgeDirection");


            // STEP 2: Initialise working values
                WallSpan wallSpan = this.WallSpan;
                double edgeIncrement = (double)edgeDirection.GetAxisIncrement();
                double girtHalfHeight = girtProfileBreadth / 2.0;

                //WallSectionCollection bounds = wallSpan.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);


            // STEP 3: Add fixed framing, or non-optional girt candidates at top and bottom edges of wall 
                foreach (KeyValuePair<int, List<WallSection>> edge in edgeYcoordinates)
                {
                    int y = edge.Key;

                    // 3a) If there is some fixed framing supporting the span at the specified 
                    //     yCoordinate, then there is no need to add a girt. We'll add some fixed 
                    //     framing instead
                        if (edgeDirection == ModelAxisDirection.Top)
                        {
                            bool allSupported = true;
                            GirtCandidate fixedFramingCandidate = null;
                            foreach (WallSection section in edge.Value)
                            {
                                // Get fixed framing candidate at either end of wall section
                                GirtCandidate end1FixedFramingCandidate = wallSpan.GetTopEdgeFixedFramingAt(section.End1AxisCoordinate, section.End1UpperYCoordinate, requiredOverlap);
                                GirtCandidate end2FixedFramingCandidate = wallSpan.GetTopEdgeFixedFramingAt(section.End2AxisCoordinate, section.End2UpperYCoordinate, requiredOverlap);

                                // FLAG whether there are any breaks in the support of the top edge
                                if (end1FixedFramingCandidate == null || end2FixedFramingCandidate == null)
                                {
                                    allSupported = false;
                                }

                                // Establish highest fixed framing candidate for this iteration
                                    GirtCandidate highestEndFixedFraming = end1FixedFramingCandidate ?? end2FixedFramingCandidate;
                                    if (highestEndFixedFraming == null)
                                        continue;

                                    if (end2FixedFramingCandidate != null && highestEndFixedFraming.PositionCoordinate < end2FixedFramingCandidate.PositionCoordinate)
                                    {
                                        highestEndFixedFraming = end2FixedFramingCandidate;
                                    }

                                // Establish highest fixed framing candidate for all iterations
                                    if (
                                        fixedFramingCandidate == null
                                        || (fixedFramingCandidate.PositionCoordinate < highestEndFixedFraming.PositionCoordinate)
                                        )
                                    {
                                        fixedFramingCandidate = highestEndFixedFraming;
                                    }
                            }


                            // Add a "fixed framing" position if we are at the very top of the wall span - otherwise 
                            // simply skip the girt position (if the mid-point is supported)
                            if (allSupported && fixedFramingCandidate != null)
                            {
                                this.Add(fixedFramingCandidate);
                                continue;
                            }
                        }

                    // 3b) If we have not aborted this iteration (due to finding fixed framing), then 
                    //     check existing girt candidates to see if one is within an allowable distance 
                    //     of the edge. If it is, then FLAG it non-optional.
                        // Get YRange that girt must fall within
                        ModelSpan yRange = new ModelSpan(ModelAxis.Y, y - (girtOverhangMax * edgeIncrement), y - (girtHalfHeight * edgeIncrement));

                        // Determine whether any girt candidate already in the collection falls within the range
                        GirtCandidate existingGirt = this.FindFirst(yRange);

                        // If a girt satisfied out needs, then FLAG it non-optional and limit its movement
                        if (existingGirt != null)
                        {
                            // The girt position is no longer optional, as it is required for the top or bottom edge
                            //existingGirt.PositionType = GirtPositionType.MovableGirt;
                            existingGirt.PositionIsOptional = false;        // NOTE: Added after testing. This should work, but look here if there is any strangeness with additional girts 
                            existingGirt.PositionIsMovable = true;
                            existingGirt.PositionRangeConstraint = yRange;
                            continue;       // Skip adding a top/bottom 
                        }

                    // 3c) There are no girts within the required range of the edge. Add one.
                        this.Add(
                            new GirtCandidate(wallSpan)
                            {
                                PositionCoordinate = y - (girtOverhangPreferred * edgeIncrement),
                                PositionIsMovable = true,
                                PositionIsOptional = false,             // NOTE: Added after testing. This should work, but look here if there is any strangeness with additional girts
                                PositionRangeConstraint = yRange
                            }
                        );
                }
        }

        #endregion // Public Methods
    }

    public class GirtCandidate : PositionCandidate
    {

        #region Constructors


        /// <summary>
        /// Initialises a virtual "girt" (as Fixed Framing) to represent the building eave purlin
        /// </summary>
        /// <param name="parentWallSpan"></param>
        /// <returns></returns>
        public static GirtCandidate FromBuildingEavePurlin(BuildingEavePurlin eavePurlin, WallSpan parentWallSpan)
        {
            var result = new GirtCandidate(parentWallSpan)
            {
                PositionCoordinate = eavePurlin.PositionCenterCoordinate,
                Material = eavePurlin.Material,
                PositionIsFixedFraming = true,
                PositionIsDimensionable = true
            };

            var runs = eavePurlin.Runs.ToArray<NumericRange>();
            result.SetSpans(runs);
            result.SetRuns(runs);

            return result;
        }

        /// <summary>
        /// Initialises a virtual "girt" (as Fixed Framing) to represent the raking beams along a wall
        /// </summary>
        /// <param name="parentWallSpan"></param>
        /// <returns></returns>
        public static GirtCandidate FromBuildingRakingBeams(Building building, ModelAxisDirection side, WallSpan parentWallSpan)
        {
            List<RakingBeam> rakingBeams = new List<RakingBeam>();
            foreach (var frame in building.Frames.GetValuesAs<PortalFrame>())
            {
                var rakingBeam = frame.GetSupport(side) as RakingBeam;
                if (rakingBeam != null)
                {
                    rakingBeams.Add(rakingBeam);    
                }
            }

            if (rakingBeams.Count == 0)
                return null;

            var result = new GirtCandidate(parentWallSpan)
            {
                PositionCoordinate = rakingBeams[0].SupportOriginYCoordinate,
                Material = building.RakingBeamMaterial,
                PositionIsFixedFraming = true,
                PositionIsDimensionable = true
            };

            // TODO: Initialise runs. Not required at present

            return result;
        }


        public GirtCandidate(WallSpan wallSpan)
            : base(wallSpan.Building, ModelAxis.Y)
        {
            // Default candidate span values
            double halfGirtBreadth = wallSpan.Building.GirtBreadth / 2.0;
            this.PositionSpanLowerPadding = halfGirtBreadth;
            this.PositionSpanUpperPadding = halfGirtBreadth;

            this.WallSpan = wallSpan;
        }

        #endregion // Constructors


        #region Instance Members

        private WallSpan _wallSpan;
        public WallSpan WallSpan
        {
            get { return _wallSpan; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "GirtCandidate.WallSpan must not be null");

                _wallSpan = value;
            }
        }

        ///// <summary>
        ///// Gets or sets a coordinate on the axis perpendicular to the RunsAxis which 
        ///// specifies where the girts plane is. This coordinate is located at the 
        ///// "rear" of the girts (i.e. the "inside" of the girts, back from the rear 
        ///// of the wall sheeting)
        ///// </summary>
        //public double RunsPlaneCoordinate { get; set; }

        //public ModelAxis RunsAxis
        //{
        //    get { return _runsAxis; }
        //    protected set
        //    {
        //        if (!value.IsSingleHorizontalAxis())
        //            throw new ArgumentOutOfRangeException("GirtCandidateCollection Runs axis must be a single horizontal axis");

        //        _runsAxis = value;
        //    }
        //}
        //private ModelAxis _runsAxis;


        /// <summary>
        /// Gets or sets a reference to an existing Girt object that this candidate represents
        /// </summary>
        public Girt ExistingGirt { get; set; }


        /// <summary>
        /// This property is set where a GirtPositionCandidate is being used to model 
        /// proposed girt locations in an individual wall. It specifies that the girt 
        /// is linked to one of the default (building-wide) girt positions.
        /// </summary>
        public GirtPosition GirtPosition { get; set; }


        
        public Part Material
        {
            get
            {
                if (_material != null)
                    return _material;

                if (this.Building != null) 
                    return this.Building.GirtMaterial;

                return null;
            }
            set { _material = value; }
        }
        private Part _material;


        /// <summary>
        /// A collection of girt runs
        /// </summary>
        public List<NumericRange> Runs
        {
            get
            {
                if (_runs == null)
                    this.InitializeRuns();

                return _runs;
            }
        }
        private List<NumericRange> _runs;
        private void InitializeRuns()
        {
            this._runs = new List<NumericRange>();
        }
        public void SetRuns(IEnumerable<NumericRange> items)
        {
            if (items == null)
            {
                this.InitializeRuns();
                return;
            }

            this._runs = new List<NumericRange>(items);
        }


        /// <summary>
        /// A collection of girt runs
        /// </summary>
        public ModelSpanCollection Spans
        {
            get
            {
                if (_spans == null)
                    this.InitializeSpans();

                return _spans;
            }
        }
        private ModelSpanCollection _spans;

        private void InitializeSpans()
        {
            this._spans = new ModelSpanCollection(this.WallSpan.Axis);
        }
        public void SetSpans(IEnumerable<ModelSpan> items)
        {
            if (items == null)
            {
                this.InitializeSpans();
                return;
            }

            this._spans = new ModelSpanCollection(this.WallSpan.Axis, items);
        }
        public void SetSpans(IEnumerable<NumericRange> items)
        {
            if (items == null)
            {
                this.InitializeSpans();
                return;
            }

            var axis = this.WallSpan.Axis;
            this._spans = new ModelSpanCollection(axis);
            
            foreach (var item in items)
            {
                var itemValues = item.ToNumericBounds();
                var targetItem = new ModelSpan(axis, itemValues.LowerValue, itemValues.UpperValue);
                this._spans.Add(targetItem);
            }
        }


        /// <summary>
        /// Trims Spans and Runs, removing any that do not enter the min/max range by at 
        /// least the "overlap allowance".
        /// </summary>
        /// <param name="minCoordinate"></param>
        /// <param name="maxCoordinate"></param>
        /// <param name="overlapAllowance"></param>
        /// <param name="wholeRuns">TRUE if matching runs should be un-modified (and not trimmed to fit the allowable range)</param>
        public void Trim(double minCoordinate, double maxCoordinate, double overlapAllowance, bool wholeRuns)
        {
            // STEP 1: Build allowable range
                NumericBounds range = new NumericBounds(minCoordinate, maxCoordinate, ModelPoint.Precision);

            // STEP 2: Iterate over collections, trimming or removing items that do not match the range constraint
                DoTrimSpans(this._spans, range, overlapAllowance, wholeRuns);
                DoTrimRuns(this._runs, range, overlapAllowance, wholeRuns);
        }

        private void DoTrimSpans(ModelSpanCollection spans, NumericBounds range, double overlapAllowance, bool wholeRuns)
        {
            if (spans == null)
                return;

            int idx = 0;
            while (idx < spans.Count)
            {
                NumericBounds spanBounds = spans[idx].ToNumericBounds();
                NumericBounds spanBoundsModified;
                switch (DoTrimSpan(spanBounds, range, overlapAllowance, wholeRuns, out spanBoundsModified))
                {
                    case TrimSpanResult.Exclude:
                        spans.RemoveAt(idx); // Remove Item and remain at current index
                        break;

                    case TrimSpanResult.Include:
                        idx++; // Move to next item
                        break;

                    case TrimSpanResult.Trim:
                        spans[idx] = new ModelSpan(spans.Axis, spanBoundsModified.LowerValue, spanBoundsModified.UpperValue);
                        idx++; // Move to next item
                        break;

                    default:
                        throw new Exception("Internal Error: Unexpected Result from Girt.DoTrimSpan()");
                }
            }
        }

        private void DoTrimRuns(List<NumericRange> runs, NumericBounds range, double overlapAllowance, bool wholeRuns)
        {
            if (runs == null)
                return;

            int idx = 0;
            while (idx < runs.Count)
            {
                // TODO: Runs are converted from NumericRange values to NumericBounds. A new CMF property type for min/max values would be best - eliminating the need for conversion
                NumericBounds spanRangeModified;
                switch (DoTrimSpan(runs[idx].ToNumericBounds(), range, overlapAllowance, wholeRuns, out spanRangeModified))
                {
                    case TrimSpanResult.Exclude:
                        runs.RemoveAt(idx); // Remove Item and remain at current index
                        break;

                    case TrimSpanResult.Include:
                        idx++; // Move to next item
                        break;

                    case TrimSpanResult.Trim:
                        runs[idx] = spanRangeModified.ToNumericRange(); 
                        idx++; // Move to next item
                        break;

                    default:
                        throw new Exception("Internal Error: Unexpected Result from Girt.DoTrimSpan()");
                }
            }
        }


        private enum TrimSpanResult : int
        {
            UNKNOWN = 0,
            Exclude = 1,
            Include = 2,
            Trim = 3
        }

        private TrimSpanResult DoTrimSpan(NumericBounds span, NumericBounds range, double overlapAllowance, bool wholeRuns, out NumericBounds result)
        {
            // STEP 1: Determine how much the span sits within the allowable overall range
                NumericBounds rangeOverlap = span.Intersect(range);

            // STEP 2: If the span does not intersect by enough, or does not intersect 
            //         at all, then exclude it.
                if (
                    rangeOverlap.IsNullRange 
                    || rangeOverlap.IsZeroRange
                    || (rangeOverlap.Range.IsLT(overlapAllowance, 0.5) && span.Range.IsGTE(overlapAllowance, 0.5))
                    )
                {
                    result = rangeOverlap;
                    return TrimSpanResult.Exclude;
                }

            // RETURN: Resulting span
                // OPTION 1: Entire span is contained in allowable range -or- we have been asked to return un-modifed spans
                    if (rangeOverlap.Equals(span) || wholeRuns)
                    {
                        result = span;
                        return TrimSpanResult.Include;
                    }

                // OPTION 2: Span is only part contained, and we have been asked to trim            
                    result = rangeOverlap;
                    return TrimSpanResult.Trim;

        }




        public OperationResult ReconcileGirt(out Girt resultGirt)
        {
            // OPTION 1: Reconcile existing Mullion
            if (this.ExistingGirt != null)
            {
                resultGirt = this.ExistingGirt;
                return this.FillGirt(resultGirt);
            }

            // OPTION 2: Create new mullion using arguments
            return this.CreateGirt(out resultGirt);
        }


        /// <summary>
        /// Creates and initialises a new mullion based on this arguments object.
        /// </summary>
        /// <param name="resultGirt"></param>
        /// <returns></returns>
        public OperationResult CreateGirt(out Girt resultGirt, ObjectInitState initialState = ObjectInitState.New)
        {
            if (this.Building == null)
                throw new InvalidOperationException("Cannot create girt from GirtCandidate if there is no valid Building reference set");

            // STEP 1: Create new girt and link this candidate to it
                resultGirt = new Girt(this.Building.Environment, new EntityInitArgs(initialState));
                this.ExistingGirt = resultGirt;

            // STEP 2: FILL new girt with state from this candidate
            return this.FillGirt(resultGirt);
        }


        public OperationResult FillGirt(Girt girt, PropertySetArgs args = PropertySetArgs.SystemLoadedValue)
        {
            // STEP 1: Fill GirtPosition and Offset reference
                // 1a) Calculate offset and girt position reference
                    var girtPosition = this.GirtPosition;
                    double? offset;

                    if (girtPosition != null)
                    {
                        offset = (!double.IsNaN(this.PositionCoordinate) && this.PositionCoordinate != girtPosition.CenterYCoordinate)
                                             ? this.PositionCoordinate - girtPosition.CenterYCoordinate
                                             : (double?)null;
                    }
                    else
                    {
                        offset = this.PositionCoordinate;
                    }

                // 1b) Apply property values
                    girt.SetSimplePropertyValue(
                        propertyName: Girt.EntityType.PROPNAME_GirtPosition, 
                        value: girtPosition, 
                        args: args
                    );
                    girt.SetSimplePropertyValue(
                        propertyName: LinearRunComponent.EntityType.PROPNAME_PositionCenterOffset, 
                        value: offset, 
                        args: args
                    );

                    girt.SetSimplePropertyValue(
                        propertyName: LinearRunComponent.EntityType.PROPNAME_IsFixedFraming,
                        value: this.PositionIsFixedFraming,
                        args: args
                    );

                    girt.SetSimplePropertyValue(
                        propertyName: LinearRunComponent.EntityType.PROPNAME_Material,
                        value: this.Material,
                        args: args
                    );


            // STEP 2: Synchronise girt runs
                // 2a) Update existing girt positions / add required extra positions
                for (int i = 0; i < this.Runs.Count; i++)
                {
                    girt.Runs.SetValue(i, this.Runs[i], args);
                }

                // 2b) Remove excess girt positions
                for (int i = girt.Runs.Count; i > this.Runs.Count; i--)
                {
                    girt.Runs.DeleteValue(i - 1, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                }

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }

        /// <summary>
        /// Fill the Runs collection, which calculates all of the required pieces of topspan metal, with 
        /// overlaps, required to build the girt. calling this method will populate the Spans 
        /// collection if required, before calculating overlaps.
        /// </summary>
        /// <param name="geometryType"></param>
        /// <param name="framingSections"></param>
        /// <param name="openingsBounds"></param>
        /// <param name="verticalFramingBreaks"></param>
        /// <param name="overlapCandidatesBounds"></param>
        /// <param name="forceSpansRefresh"></param>
        /// <param name="overlapPreferredPercent"></param>
        /// <param name="overlapMinimumLength"></param>
        /// <param name="maximumRunLength"></param>
        /// <param name="minimumSpanLength"></param>
        /// <param name="mandatoryLapSpanLengthThreshold"></param>
        /// <param name="mandatoryLapOvershootAllowance"> </param>
        /// <returns></returns>
        public bool FillRuns(GeometryType geometryType, WallSectionCollection framingSections = null, IList<ModelVerticalRect> openingsBounds = null, IList<ModelVerticalRect> verticalFramingBreaks = null, IList<ModelVerticalRect> overlapCandidatesBounds = null, bool forceSpansRefresh = false, double overlapPreferredPercent = Girt.C_GIRT_OVERLAP_PERCENT, double overlapMinimumLength = Girt.C_GIRT_OVERLAP_MINIMUM, double maximumRunLength = Girt.C_GIRT_LENGTH_MAXIMUM, double minimumSpanLength = Girt.C_GIRT_LENGTH_MINIMUM, double mandatoryLapSpanLengthThreshold = Girt.C_MANDATORYLAP_THRESHOLD, double mandatoryLapOvershootAllowance = Girt.C_MANDATORYLAP_OVERSHOOTALLOWANCE)
        {
            // STEP 1: Refresh Spans if forced, or if required
                if (forceSpansRefresh || this.Spans.Count == 0)
                {
                    this.DoFillSpans(geometryType, ref framingSections, ref openingsBounds, ref verticalFramingBreaks);
                }

            // STEP 2: Fill runs ands RETURN TRUE if there is at least one run
            return this.DoFillRuns(
                geometryType: geometryType, 

                framingSections: ref framingSections, 
                overlapCandidatesBounds: ref overlapCandidatesBounds, 

                overlapPreferredPercent: overlapPreferredPercent, 
                overlapMinimumLength: overlapMinimumLength, 
                maximumRunLength: maximumRunLength, 
                minimumSpanLength: minimumSpanLength, 
                mandatoryLapSpanLengthThreshold: mandatoryLapSpanLengthThreshold
            );
        }



        /// <summary>
        /// Populate the Spans collection automatically, based on the WallSpan 
        /// geometry. For added performance when calculating multiple girt candidates, the 
        /// optional inputs to this method can be calculated once and then fed into each girt.
        /// </summary>
        /// <param name="geometryType"></param>
        /// <param name="framingSections"></param>
        /// <param name="openingsBounds"></param>
        /// <param name="verticalFramingBreaks"></param>
        /// <returns></returns>
        public bool FillSpans(GeometryType geometryType, WallSectionCollection framingSections = null, IList<ModelVerticalRect> openingsBounds = null, IList<ModelVerticalRect> verticalFramingBreaks = null)
        {
            return this.DoFillSpans(geometryType, ref framingSections, ref openingsBounds, ref verticalFramingBreaks);
        }








        private bool TryGetGirtOverallRect(GeometryType geometryType, WallSectionCollection framingSections, double girtBreadth, out double yCoordinate, out ModelSpanCollection girtLengthBounds, out ModelVerticalRect girtFaceVerticalBounds)
        {
            // STEP 1: Get/return framing sections if not supplied
                var wallSpan = this.WallSpan;

                if (framingSections == null)
                    throw new ArgumentNullException("framingSections");
            
            // STEP 2: Determine whether the girt is within the specified wall span
                double customY = this.PositionCoordinate;
                if (this.GirtPosition != null)
                {
                    yCoordinate = this.GirtPosition.GetCenterYCoordinate(wallSpan);
                }
                else if (!double.IsNaN(customY) && (customY >= framingSections.YMin) && (customY <= framingSections.YMax))
                {
                    yCoordinate = this.PositionCoordinate;
                }
                else
                {
                    yCoordinate = double.NaN;
                    girtLengthBounds = null;
                    girtFaceVerticalBounds = new ModelVerticalRect();
                    return false;
                }

            // STEP 3: Calculate girt overall bounds
                // Ensure girts all use the "longest" dimension
                if (geometryType == GeometryType.AsSupplied)
                {
                    // TODO: Implement a method for comparing multiple slices and taking the larger of the two. 
                    // However, for our purposes currently, where the only sloping intersections are "over" the girts, 
                    // we can simply take our slice from the bottom and know that we will yield the longest slices

                    // Take a slice through the wall at the base of the girt
                    girtLengthBounds = framingSections.GetHorizontalSlice(yCoordinate - (girtBreadth / 2.0));    
                }
                else
                {
                    // Take a slice through the wall at the centreline of the girt
                    girtLengthBounds = framingSections.GetHorizontalSlice(yCoordinate);
                }

                girtFaceVerticalBounds = new ModelVerticalRect(girtLengthBounds.Min, girtLengthBounds.Max, yCoordinate - (girtBreadth / 2.0), yCoordinate + (girtBreadth / 2.0), wallSpan.Axis);

            // RETURN: Girt is within wall span bounds
            return true;
        }


        private bool DoFillSpans(GeometryType geometryType, ref WallSectionCollection framingSections, ref IList<ModelVerticalRect> openingsBounds, ref IList<ModelVerticalRect> verticalFramingBreaks)
        {
            // STEP 1: Flush existing girt spans
                this._spans = null;

            // STEP 2: Initialise working variables / ABORT if not possible to continue
                // 2a) Initialise working variables
                    var wallSpan = this.WallSpan;

                // 2b) Get wall framing sections if not supplied
                    if (framingSections == null)
                    {
                        framingSections = wallSpan.GetWallBounds(WallBoundsType.FramingInline, geometryType);
                    }

            // STEP 3: Calculate spans (without overlaps) based on location of required 
            //         breaks (openings and inline vertical framing)
                // 3a) Fetch the overall 'run' from WallSectionCollection and calculate a rectangle representing 
                //     its 2-dimensional bounds.
                    ModelSpanCollection girtSpans;
                    ModelVerticalRect girtRect;
                    double girtY;
                    if (!this.TryGetGirtOverallRect(geometryType, framingSections, this.Building.GirtBreadth, out girtY, out girtSpans, out girtRect))
                    {
                        return false;
                    }

                // 3b) Subtract openings from run
                    if (openingsBounds == null)
                    {
                        openingsBounds = wallSpan.GetOpeningsBounds(WallBoundsType.FramingInline, geometryType);
                    }
                    DoFillSpansExludeAreas(girtSpans, girtRect, openingsBounds);

                // 3c) Subtract vertical framing breaks
                    if (verticalFramingBreaks == null)
                    {
                        verticalFramingBreaks = wallSpan.GetGirtVerticalFramingBreaksBounds(geometryType);
                    }
                    DoFillSpansExludeAreas(girtSpans, girtRect, verticalFramingBreaks);

            // STEP 4: Store spans
                this._spans = girtSpans;

            // RETURN: TRUE if there are any spans left after subtracting no-go regions
            return girtSpans.Count > 0;
        }


        private static void DoFillSpansExludeAreas(ModelSpanCollection runs, ModelVerticalRect girtRect, IList<ModelVerticalRect> exclusionAreas)
        {
            if (exclusionAreas == null || exclusionAreas.Count == 0)
                return;

            for (int index = 0; index < exclusionAreas.Count; index++)
            {
                var exclusionArea = exclusionAreas[index];

                var excludedArea = girtRect.Intersect(exclusionArea);
                if (excludedArea.IsEmpty)
                    continue;

                runs.Subtract(new ModelSpan(runs.Axis, exclusionArea.HMin, exclusionArea.HMax));
            }
        }


        private bool DoFillRuns(GeometryType geometryType, ref WallSectionCollection framingSections, ref IList<ModelVerticalRect> overlapCandidatesBounds, double overlapPreferredPercent = Girt.C_GIRT_OVERLAP_PERCENT, double overlapMinimumLength = Girt.C_GIRT_OVERLAP_MINIMUM, double maximumRunLength = Girt.C_GIRT_LENGTH_MAXIMUM, double minimumSpanLength = Girt.C_GIRT_LENGTH_MINIMUM, double mandatoryLapSpanLengthThreshold = Girt.C_MANDATORYLAP_THRESHOLD, double mandatoryLapOvershootAllowance = Girt.C_MANDATORYLAP_OVERSHOOTALLOWANCE)
        {
            // STEP 1: Flush existing girt runs
                this._runs = null;

            // STEP 2: Initialise working variables / ABORT if not possible to continue
                // 2a) Initialise working variables
                    var wallSpan = this.WallSpan;

                // 2b) Get wall framing sections if not supplied
                    if (framingSections == null)
                    {
                        framingSections = wallSpan.GetWallBounds(WallBoundsType.FramingInline, geometryType);
                    }
   
            // STEP 3: Calculate join candidate locations and required overlap sizes
                ModelSpanCollection girtSpansDummy;
                ModelVerticalRect girtRect;
                double girtY;
                if (!this.TryGetGirtOverallRect(geometryType, framingSections, this.Building.GirtBreadth, out girtY, out girtSpansDummy, out girtRect))
                {
                    return false;
                }

                List<NumericBounds> joinCandidates = DoFillRunsGetOverlapCandidates(girtRect, overlapCandidatesBounds);
                IList<double> joinCandidatesOverlapLengths = LinearRunComponent.GetJoinCandidatesOverlaps(joinCandidates, overlapPreferredPercent / 100.0, overlapMinimumLength);

            // STEP 4: Prepare spans collection
                var spans = this.Spans;
                NumericBounds[] spansValues = new NumericBounds[spans.Count];
                for (int index = 0; index < spans.Count; index++)
                {
                    var span = spans[index];
                    spansValues[index] = new NumericBounds(span.Min, span.Max, ModelPoint.Precision);
                }

            // STEP 5: Calculate runs (spans with overlaps)
                if (joinCandidates == null)
                {
                    mandatoryLapSpanLengthThreshold = double.PositiveInfinity;
                    mandatoryLapOvershootAllowance = 0.0;
                }

                this._runs = LinearRunComponent.GetRuns(
                    spansSorted: spansValues,

                    maxMemberLength: maximumRunLength,

                    mandatoryLapSpanLengthThreshold: mandatoryLapSpanLengthThreshold,
                    mandatoryLapOvershootAllowance: mandatoryLapOvershootAllowance,

                    minOverlap: overlapMinimumLength,
                    joinCandidates: joinCandidates,
                    joinCandidatesOverlaps: joinCandidatesOverlapLengths,

                    minLength: minimumSpanLength
                );

            // RETURN: TRUE if there are any runs
            return this._runs.Count > 0;
        }


        private static List<NumericBounds> DoFillRunsGetOverlapCandidates(ModelVerticalRect girtRect, IList<ModelVerticalRect> overlapCandidates)
        {
            // STEP 1: ABORT if nothing to do
            if (overlapCandidates == null || overlapCandidates.Count == 0)
                return null;

            // STEP 2: Find centre points
            List<NumericBounds> result = null;
            for (int index = 0; index < overlapCandidates.Count; index++)
            {
                var overlapCandidate = overlapCandidates[index];

                var intersectArea = girtRect.Intersect(overlapCandidate);
                if (intersectArea.IsEmpty)
                    continue;

                if (result == null)
                {
                    result = new List<NumericBounds>(overlapCandidates.Count);
                }

                double joinCandidate = (intersectArea.HMin + intersectArea.HMax) / 2.0;

                result.Add(new NumericBounds(joinCandidate, joinCandidate, ModelPoint.Precision));
            }

            // RETURN: Collection of join candidates, or NULL
            return result;
        }


        #endregion // Instance Members
    }

    #endregion // Supporting Types



    public sealed class Girt : LinearRunComponent
    {
        internal const double C_GIRT_LENGTH_MINIMUM = 100.0;
        internal const double C_GIRT_LENGTH_MAXIMUM = 8000.0;

        internal const double C_MANDATORYLAP_THRESHOLD = 3500.0;
        internal const double C_MANDATORYLAP_OVERSHOOTALLOWANCE = 1000.0;

        internal const double C_GIRT_OVERLAP_MINIMUM = 600.0;
        internal const double C_GIRT_OVERLAP_PERCENT = 20.0;


        #region Static Helper Methods


        /// <summary>
        /// Returns a vertical rectangle representing the 2d bounds of 
        /// the specified girt run within a proposed girt.
        /// </summary>
        /// <param name="building"> </param>
        /// <param name="girtY">Y coordinate of girt (i.e. centre coordinate)</param>
        /// <param name="axis">Axis of the horizontal coordinates along the girt (i.e. X axis for side wall girt, or Z axis for end wall girt)</param>
        /// <param name="run">A numeric range describing the Horizontal range of coordinates for the girt run (within the hypothetical girt)</param>
        /// <returns></returns>
        public static ModelVerticalRect GetRunBounds(Building building, double girtY, ModelAxis axis, NumericRange run)
        {
            return new ModelVerticalRect(
                axis, 
                run.LowerBoundValue, 
                girtY - building.GirtBreadth / 2.0, 
                run.UpperBoundValue - run.LowerBoundValue, 
                building.GirtBreadth
            );
        }

        #endregion // Static Helper Methods

        private GirtPosition _girtPosition;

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
        public Girt(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region LinearRunComponent Implementation

        public override ModelAxis RunsAxis
        {
            get 
            {
                var parentWallSpan = this.ParentWallSpan;
                return (parentWallSpan != null)
                           ? parentWallSpan.Axis
                           : ModelAxis.NONE;
            }
        }


        public override ModelAxis PositionAxis
        {
            get { return ModelAxis.Y; }
        }

        public override double  PositionMaxCoordinate
        {
            get { return this.PositionCenterCoordinate + (this.MaterialBreadth / 2.0); }
        }

        public override double PositionMinCoordinate
        {
            get { return this.PositionCenterCoordinate - (this.MaterialBreadth / 2.0); }
        }


        public override ModelAxis FaceAxis
        {
            get
            {
                var parentWallSpan = this.ParentWallSpan;
                return (parentWallSpan != null)
                           ? parentWallSpan.WallFaceDirection.GetAxis()
                           : ModelAxis.NONE;
            }
        }

        public override double FaceMinCoordinate
        {
            get
            {
                var parentWallSpan = this.ParentWallSpan;
                return (parentWallSpan != null)
                    ? (parentWallSpan.WallFaceDirection.GetAxisIncrement() == ModelAxisIncrement.Down) ? parentWallSpan.OuterCoordinate : parentWallSpan.InnerCoordinate
                    : double.NaN;
            }
        }

        public override double FaceMaxCoordinate
        {
            get
            {
                var parentWallSpan = this.ParentWallSpan;
                return (parentWallSpan != null)
                    ? (parentWallSpan.WallFaceDirection.GetAxisIncrement() == ModelAxisIncrement.Up) ? parentWallSpan.OuterCoordinate : parentWallSpan.InnerCoordinate
                    : double.NaN;
            }
        }

        #endregion // LinearRunComponent Implementation




        #region CMF Properties

        /// <summary>
        /// Referende to global building "GirtPosition" that the girt is linked to.
        /// </summary>
        public GirtPosition GirtPosition
        {
            get { return _girtPosition; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_GirtPosition, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        private void SetGirtPosition(ref GirtPosition field, GirtPosition value)
        {
            if (field == value) return;

            if (field != null)
                field.EntityPropertyChanged -= OnGirtPositionPropertyChanged;

            field = value;

            if (field != null)
                field.EntityPropertyChanged += OnGirtPositionPropertyChanged;

            //TODO: assorted refresh of position etc here
            
        }

        #endregion


        public override double MaterialBreadth
        {
            get
            {
                var tophat = this.Material as TopHatSteel;
                if (tophat != null)
                    return tophat.ProfileBreadthBase;

                var cSection = this.Material as CSectionSteel;
                if (cSection != null)
                    return cSection.ProfileDepth;

                var zSection = this.Material as ZSectionSteel;
                if (zSection != null)
                    return zSection.ProfileDepth;

                var linearMetal = this.Material as LinearMetal;
                return (linearMetal != null && linearMetal.ProfileOverallDepth != null) 
                    ? linearMetal.ProfileOverallDepth.Value
                    : 0.0;
            }
        }


        public override Part Material
        {
            get
            {
                var result = base.Material;
                if (result != null)
                    return result;

                return (this.Building != null) 
                    ? this.Building.GirtMaterial
                    : null; 
            }
        }


        private void OnGirtPositionPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Check source
                if ((e.Entity == null) || !(e.Entity is GirtPosition)) return;
                if (this.IsReading || e.Entity.IsReading) return;
                if (e.Property == null) return;

            // STEP 2: Perform format on certain, interesting, property changes
                switch (e.Property.Name)
                {
                    case GirtPosition.EntityType.PROPNAME_Y:
                        if (this.PositionCenterOffset == null)
                        {
                            var eNative = e as SimplePropertyChangedArgs;
                            double yValuePrevious = (eNative != null) ? GirtPosition.GetCenterYCoordinate(eNative.PreviousValue, this.ParentWallSpan) : 0.0;
                            var coordinateProperty = GetProperty(LinearRunComponent.EntityType.PROPNAME_PositionCenterCoordinate);

                            // RAISE: PropertyChange event for virtual property
                            OnEntityPropertyChanged(new SimplePropertyChangedArgs(
                                this,
                                coordinateProperty,
                                new SimplePropertyValue(this, coordinateProperty, yValuePrevious),
                                new SimplePropertyValue(this, coordinateProperty, this.PositionCenterCoordinate),
                                EntityPropertyChangeType.ItemValueChanged,
                                e.Flags
                            ));                        
                        }

                        break;
                }
        }


        #region Derived Properties

        public WallSpan ParentWallSpan
        {
            get 
            { 
                var result = this.Parent as WallSpan;
                if ((result == null) && (this.Parent != null))
                    throw new Exception("Cannot get parent wall span. Wall Girt not initialised correctly. Girt parent is a component other than a Wall Span!");

                return result;
            }
        }


        /// <summary>
        /// Gets the Y coordinate at the centre of the Girt.
        /// </summary>
        public override double PositionCenterCoordinate
        {
            get
            {
                if (this.GirtPosition == null)
                {
                    if (this.PositionCenterOffset == null || double.IsNaN(this.PositionCenterOffset.Value))
                    {
                        throw new InvalidOperationException("Cannot get Y coordinate for Girt because there is no custom Y position, and no reference to a default Girt position");    
                    }

                    return this.PositionCenterOffset.Value;
                }

                double result = (this.PositionCenterOffset != null) ? this.PositionCenterOffset.Value : 0.0;
                result += this.GirtPosition.GetCenterYCoordinate(this.ParentWallSpan);

                return result;
            }
        }


        /// <summary>
        /// Returns a vertical rectangle representing the 2d bounds of 
        /// the specified girt run within this girt.
        /// </summary>
        /// <param name="run"></param>
        /// <returns></returns>
        public ModelVerticalRect GetBounds(NumericRange run)
        {
            if ((this.Building == null) || (this.ParentWallSpan == null))
                throw new InvalidOperationException("Cannot get girt run bounds until girt is joined to building");

            return GetRunBounds(this.Building, this.PositionCenterCoordinate, this.RunsAxis, run);
        }

        #endregion



        #region Helper methods

        /*protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Refresh name when parent changes
            if ((e.Entity == this) && (String.Compare(e.Property.Name, Component.PROP_Parent, true) == 0))
                RefreshName();

            // STEP 2: Call base method to raise events
            base.OnEntityPropertyChanged(e);
        }

        /// <summary>
        /// Updates the name property, based on the current index value
        /// </summary>
        public override void RefreshName()
        {
            SetSimplePropertyValue(Entity.EntityType.PROPNAME_Name, GetNameForIndex(Parent, _index), PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
        }

        public static string GetNameForIndex(Component parent, int index)
        {
            // STEP 1: Generate a name
            string name = "NEW";

            if (parent != null)
                name = parent.Name;

            name += "_Girt";
            name += index.ToString();

            return name;
        }*/

        #endregion



        #region ViewModel Generation

        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            if (!this.IsRenderable)
                return;

            if (this.IsFixedFraming)
                return;     // This is a "virtual" girt. Fixed Framing is rendered by whatever component 
                            // owns it - there is no need to render a girt representing fixed framing.

            // STEP 1: Initialise variables
                // Drawing Layer
                DrawingLayer layer = drawingController.DrawingLayers["walls"];

                var wallSpan = this.Parent as WallSpan;
                if (wallSpan == null) 
                    return;

                var wall = wallSpan.SelectableWall;

            // STEP 2: Add a tophat section for each run
                foreach (var run in this.Runs.GetValuesAs<NumericRange>())
                {
                    planes.Add(GetModelPlanesForGirtRun(run, wallSpan, layer, drawingController, wall));    
                }
        }


        private ModelPlane[] GetModelPlanesForGirtRun(NumericRange run, WallSpan parent, DrawingLayer layer, DrawingController drawingController, Component planeComponent = null)
        {
            // ABORT if we cannot continue
                if (!parent.IsRenderable)
                {
                    return new ModelPlane[0];
                }
                

            //// Framing Steel Properties
            double girtProfileDepth = Building.GirtDepth;

            // Origin Point
            var origin = new ModelPoint(0.0, this.PositionCenterCoordinate, 0.0);

            bool isMirrored = false;

            if (parent.Axis == ModelAxis.X)
            {
                double dir = (parent.WallFaceDirection == ModelAxisDirection.Front) ? -1 : 1;

                origin.X = run.LowerBoundValue;
                origin.Z = parent.OuterCoordinate + ((girtProfileDepth / 2 - 1) * dir);

                isMirrored = (parent.WallFaceDirection == ModelAxisDirection.Rear);
            }
            else if (parent.Axis == ModelAxis.Z)
            {
                double dir = (parent.WallFaceDirection == ModelAxisDirection.Right) ? -1 : 1;

                origin.Z = run.LowerBoundValue;
                origin.X = parent.OuterCoordinate + ((girtProfileDepth / 2 - 1) * dir);

                isMirrored = (parent.WallFaceDirection == ModelAxisDirection.Right);
            }

            double length = run.UpperBoundValue - run.LowerBoundValue;

            ModelPlane[] girtPlanes = ModelShapes.BuildTopHatSection(planeComponent, layer, origin, length, this.Building.GirtMaterial, Colors.LightGray);

            if (isMirrored)
                ModelPlane.Rotate(girtPlanes, origin, 180, 0, 0);

            if (parent.Axis == ModelAxis.X)
                ModelPlane.Rotate(girtPlanes, origin, 0, 270, 0);

            return girtPlanes;
        }

        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            //TODO: - Don't think we actually need to draw this in the plan view...
        }

        #endregion



        #region Dimensioning Methods

        public override string[] GetAvailableDimensionNames()
        {
            throw new NotImplementedException();
        }


        internal const string C_DIMENSIONNAME_OffsetToPreviousGirt = "OffsetToPreviousGirt";
        internal const string C_DIMENSIONNAME_OffsetToWallBottom = "OffsetToWallBottom";
        internal const string C_DIMENSIONNAME_OffsetToWallTop = "OffsetToWallTop";
        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            var halfBreadth = this.MaterialBreadth / 2.0;
            var previousGirt = this.PreviousItem as Girt;
            var nextGirt = this.NextItem as Girt;


            switch (name)
            {
                case C_DIMENSIONNAME_OffsetToPreviousGirt:
                    {
                        if (this.Index == 0 || previousGirt == null)
                        {
                            return this.GetDimensionInstance(C_DIMENSIONNAME_OffsetToWallBottom, controller);
                        }

                        GetDimensionInstance_ValidateState(name, controller);

                        var end2MaxCoordinate = (nextGirt != null)
                            ? nextGirt.PositionCenterCoordinate - this.MaterialBreadth
                            : this.ParentWallSpan.GetBoundingCoordinate(ModelAxisDirection.Top, ComponentBoundsType.OverallBounds) - halfBreadth;

                        var dim = new Dimension(previousGirt.PositionCenterCoordinate, this.PositionCenterCoordinate, ModelAxis.Y, name, this)
                        {
                            End1Offset = halfBreadth,
                            End2Offset = -halfBreadth,
                            LengthMaximum = end2MaxCoordinate - previousGirt.PositionCenterCoordinate,
                            LengthMinimum = this.MaterialBreadth,
                            SizingMode = DimensionSizingMode.FullyFlexible
                        };
                        return dim;
                    }


                case C_DIMENSIONNAME_OffsetToWallBottom:
                    {
                        GetDimensionInstance_ValidateState(name, controller);    

                        var end2MaxCoordinate = (nextGirt != null)
                            ? nextGirt.PositionCenterCoordinate - this.MaterialBreadth
                            : this.ParentWallSpan.GetBoundingCoordinate(ModelAxisDirection.Top, ComponentBoundsType.OverallBounds) - halfBreadth;

                        double bottomY = this.ParentWallSpan.GetBoundingCoordinate(ModelAxisDirection.Bottom, ComponentBoundsType.OverallBounds);
                        var dim = new Dimension(bottomY, this.PositionCenterCoordinate, ModelAxis.Y, name, this)
                        {
                            End1Offset = 0.0,
                            End2Offset = -halfBreadth,
                            LengthMaximum = end2MaxCoordinate - bottomY,
                            LengthMinimum = halfBreadth,
                            SizingMode = DimensionSizingMode.FullyFlexible
                        };
                        return dim;
                    }

                case C_DIMENSIONNAME_OffsetToWallTop:
                    {
                        GetDimensionInstance_ValidateState(name, controller);

                        double topY = this.ParentWallSpan.GetBoundingCoordinate(ModelAxisDirection.Top, ComponentBoundsType.OverallBounds);

                        var end1MinCoordinate = (previousGirt != null)
                            ? previousGirt.PositionCenterCoordinate - this.MaterialBreadth
                            : this.ParentWallSpan.GetBoundingCoordinate(ModelAxisDirection.Bottom, ComponentBoundsType.OverallBounds) - halfBreadth;

                        var dim = new Dimension(this.PositionCenterCoordinate, topY, ModelAxis.Y, name, this)
                        {
                            End1Offset = halfBreadth,
                            End2Offset = 0.0,
                            LengthMaximum = topY - end1MinCoordinate,
                            LengthMinimum = halfBreadth,
                            SizingMode = DimensionSizingMode.FullyFlexible
                        };
                        return dim;
                    }

                default:
                    return base.GetDimensionInstance(name, controller);
            }
        }

        private void GetDimensionInstance_ValidateState(string name, DrawingController controller)
        {
            if (this.ParentWallSpan == null)
                throw new InvalidOperationException("Cannot get {0} dimension instance for Girt that is not joined to a Wall Section");
        }

        public override string[] GetLinkedDimensionIds(string name)
        {
            return base.GetLinkedDimensionIds(name);
        }

        /*public override PropertySetResult SetDimensionLength(string name, double length, PropertySetArgs propertySetArgs)
        {
            throw new NotImplementedException();
        }*/

        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            // TODO: Implement This
        }

        #endregion



        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidateGirt(this, Messages);
        }

        #endregion


        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "GirtPosition":
                    value = this.GirtPosition;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "GirtPosition":
                    this.SetGirtPosition(ref _girtPosition, (GirtPosition)value);
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }


        //protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        //{
        //    // STEP 1: Delegate to base functionality and ABORT if unsuccessful
        //        var result = base.DoInitializeNew(args);
        //        if (!result.IsSuccess())
        //            return result;

        //    // STEP 2: Perform class-specific initialisation
        //        //this.Runs = new OrderedCollectionPropertyValue(this, this.GetProperty(EntityType.PROPNAME_Runs));

        //    // RETURN: Union of base result and this result
        //    return result | OperationResult.DataChanged;
        //}

        #endregion



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("EC583553-64FC-4538-9CC7-9DDC892B2A6F");
            public static readonly Guid CMF_SCHEMAID = new Guid("D7E092FB-AC82-4B3F-83EE-5944D03BD226");

            public const string CMF_CLASSNAME = "Girt"; //"DimensionedComponent.Girt"
           
            public const string PROPNAME_GirtPosition = "Girt.GirtPosition";
            public static readonly Guid PROPID_GirtPosition = new Guid("FEEE7821-31BD-400D-B018-3715D7ABE9F0");

        
            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }



           

			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new Girt(environment, args);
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
