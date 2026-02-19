using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;
using Window = ForeSite.Designer.BuildingModel.Window;

namespace ForeSite.Designer.Dimensioning
{
    public class RoofPlanesDiagramDimensioner : Dimensioner
    {
        #region Field Declarations

        private RoofDiagramDrawingController _drawingController;

        #endregion



        public RoofPlanesDiagramDimensioner(RoofDiagramDrawingController drawingController)
            : base()
        {
            this.DrawingController = drawingController;
            this.RoofPlaneDimensioners = new Dictionary<RoofPlaneId, RoofPlaneDiagramDimensioner>();
        }

        protected RoofDiagramDrawingController DrawingController
        {
            get { return this._drawingController; }
            private set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value", "RoofPlanesDiagramDimensioner.DrawingController can not be null");
                }

                this._drawingController = value;
            }
        }

        protected RoofPlaneId[] RoofPlaneIdsAvailable
        {
            get
            {
                return new RoofPlaneId[]
                           {
                               RoofPlaneId.RearMain, 
                               RoofPlaneId.FrontMain,
                               RoofPlaneId.RearAwning, 
                               RoofPlaneId.FrontAwning,
                           };
            }
        }



        protected Dictionary<RoofPlaneId, RoofPlaneDiagramDimensioner> RoofPlaneDimensioners
        {
            get; 
            private set;
        }


        protected void RefreshRoofPlaneDimensioners()
        {
            foreach (RoofPlaneId roofPlaneId in this.RoofPlaneIdsAvailable)
            {
                bool hasRoofPlane = this.DrawingController.RoofPlaneId.HasFlag(roofPlaneId);

                if (hasRoofPlane)
                {
                    if (!this.RoofPlaneDimensioners.ContainsKey(roofPlaneId))
                    {
                        RoofPlaneDiagramDimensioner dimensioner = new RoofPlaneDiagramDimensioner(this.DrawingController, roofPlaneId);
                        switch (roofPlaneId)
                        {
                            case RoofPlaneId.FrontMain:
                            case RoofPlaneId.RearMain:
                                dimensioner.UprightPositionsTierWeight = 6000;
                                dimensioner.LinearRunLengthsTierWeightBase = 7000;
                                break;

                            case RoofPlaneId.FrontAwning:
                            case RoofPlaneId.RearAwning:
                                dimensioner.LinearRunLengthsTierWeightBase = 9000;
                                dimensioner.UprightPositionsTierWeight = 8000;
                                break;
                        }

                        RoofPlaneDimensioners[roofPlaneId] = dimensioner;
                    }
                }
                else
                {
                    this.RoofPlaneDimensioners.Remove(roofPlaneId);
                }
            }
        }



        protected override void DimensionComponent(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            // STEP 1: Check Input
                if (component == null)
                    throw new ArgumentNullException("component");

                Building building = component as Building;
                if (building == null)
                {
                    return;
                }

                if (e.DrawingController.DrawingViewDirection != ModelAxisDirection.Top)
                    return;

            // STEP 2: Initialise roof plane dimensioners
                this.RefreshRoofPlaneDimensioners();


            // STEP 3: Delegate to roof plane dimensioners
                foreach (var dimensioner in this.RoofPlaneDimensioners.Values)
                {
                    switch (e.Pass)
                    {
                        case DimensionBuildPass.Building:
                            dimensioner.OnDimensionsBuilding(building, e);
                            break;

                        case DimensionBuildPass.Built:
                            dimensioner.OnDimensionsBuilt(building, e);
                            break;
                    }
                }
        }


        #region Unused Implementation

        public override void DimensionGrid(Grid target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionGridline(Gridline target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionBuilding(Building target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionBarnAwning(BarnAwning target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionStandardAwning(StandardAwning target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionPortalFrame(PortalFrame target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionAwningFrame(AwningFrame target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionColumn(Column target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionRakingBeam(RakingBeam target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionMullion(Mullion target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionEndWall(EndWall target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionSideWall(SideWall target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpening(Opening target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpeningClearOpening(ClearOpening target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpeningPADoor(PADoor target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpeningRAD(RAD target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionOpeningWindow(Window Target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionFloorSection(FloorSection Target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        #endregion // Unused Implementation
    }


    /// <summary>
    /// Dimensioner that Labels Wall Sheets
    /// </summary>
    public class RoofPlaneDiagramDimensioner : FramingDiagramDimensioner
    {
        private const string C_TIERNAMEBASE_RafterPositions = "RafterPositions_";
        private const string C_TIERNAME_PurlinPositions = "PurlinPositions";
        private const string C_TIERNAME_PurlinCenterPositions = "PurlinCenterPositions";

        private const string C_TIERNAMEBASE_PurlinLengths = "PurlinLengths_";



        public RoofPlaneDiagramDimensioner(RoofDiagramDrawingController drawingController, RoofPlaneId roofPlaneId)
            : base(drawingController)
        {
            this.RoofPlaneId = roofPlaneId;
            this.LinearRunsLengthsTierAlignment = this.GetLinearRunLengthsTierAlignmentDefault();
            this.UprightPositionsTierAlignment = this.GetLinearRunLengthsTierAlignmentDefault();
        }

        public RoofPlaneId RoofPlaneId { get; private set; }



        public override bool IsRenderable
        {
            get
            {
                return (this.DrawingControllerNative != null) && this.DrawingControllerNative.IsRenderable;
            }
        }


        public DrawingAxisDirection GetLinearRunLengthsTierAlignmentDefault()
        {
            switch (this.RoofPlaneId)
            {
                    case RoofPlaneId.FrontAwning:
                    case RoofPlaneId.FrontMain:
                        return DrawingAxisDirection.Bottom;

                    case RoofPlaneId.RearMain:
                    case RoofPlaneId.RearAwning:
                        return DrawingAxisDirection.Top;
            }

            // Default
            return DrawingAxisDirection.Top;
        }


        protected override void DimensionComponent(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            // STEP 1: Check Input
                if (component == null)
                    throw new ArgumentNullException("component");

                Building building = component as Building;
                if (building == null)
                    return;

                if (e.Pass != DimensionBuildPass.Building)
                    return;

                // STEP 1: Initialise tiers
                    this.DoInitializeTiers(e);

                // STEP 2: Add dimensions for purlins and rafters
                    this.AppendFramingDimensions(e);
        }


        public RoofDiagramDrawingController DrawingControllerNative
        {
            get { return Converters.CastTo<RoofDiagramDrawingController>(this.DrawingController, ensureNonNull:true); }
        }

        public Building Building
        {
            get { return this.DrawingController.Environment.Building; }
        }




        #region Overrides of FramingDiagramDimensioner

        public override string UprightPositionsTierName
        {
            get { return String.Concat(C_TIERNAMEBASE_RafterPositions, this.RoofPlaneId.ToString()); }
        }

        public override string LinearRunsOffsetsTierName
        {
            get
            {
                return C_TIERNAME_PurlinPositions;
                //return String.Concat(this.RoofPlaneId.ToString(), "_PurlinOffsets"); 
            }
        }

        public override string LinearRunsCenterOffsetsTierName
        {
            get
            {
                return C_TIERNAME_PurlinCenterPositions;
                //return String.Concat(this.RoofPlaneId.ToString(), "_PurlinCenterOffsets");
            }
        }


        public override string LinearRunsLengthsTierNameBase
        {
            get { return String.Concat(C_TIERNAMEBASE_PurlinLengths, this.RoofPlaneId.ToString(), "_"); }
        }


        public override ModelAxis LinearRunsOffsetsAxis
        {
            get { return ModelAxis.Z; }
        }

        public override ModelAxis LinearRunsLengthsAxis
        {
            get { return ModelAxis.X; }
        }


        protected override Component DoGetLinearRunLengthDimensionComponent(LinearRunComponent linearRun, int runIdx)
        {
            return this.Building;
        }

        protected override double DoGetDiagramPlaneDepthCoordinate(DimensionBuildEventArgs e)
        {
            return 0.0;
        }

        protected override ModelPoint DoGetLinearRunOffsetLabelOrigin(DimensionBuildEventArgs e, LinearRunComponent run, ModelPoint labelsOrigin)
        {
            double purlinsOriginZ = this.DrawingControllerNative.GetPurlinOriginZCoordinate(this.RoofPlaneId);
            double purlinsIncrement = this.DrawingControllerNative.GetPurlinAxisIncrement(this.RoofPlaneId);

            double purlinZCoordinate = (purlinsIncrement < 0)
                                ? purlinsOriginZ + (run.PositionMaxOffset * purlinsIncrement)
                                : purlinsOriginZ + (run.PositionMinOffset * purlinsIncrement);


            return new ModelPoint(
                hAxis: this.LinearRunsLengthsAxis, 
                h: labelsOrigin.GetCoordinate(this.LinearRunsLengthsAxis), 
                
                y: this.DoGetDiagramPlaneDepthCoordinate(e),
                hDepth: purlinZCoordinate
            );
        }


        protected override ModelPoint DoGetLinearRunOffsetLabelsOriginCoordinate(DimensionBuildEventArgs e)
        {
            RoofDiagramDrawingController drawingController = (RoofDiagramDrawingController)e.DrawingController;
            Building target = this.Building;

            DrawingAxis hCoordinateAxis;
            double hCoordinateDirection;
            if (!drawingController.GetModelAxisMappingInfo(this.LinearRunsLengthsAxis, out hCoordinateAxis, out hCoordinateDirection))
            {
                return new ModelPoint(0.0, 0.0, 0.0);
            }

            return new ModelPoint(
                hAxis: this.LinearRunsLengthsAxis,
                h: (hCoordinateDirection > 0.0)
                    ? target.GetBoundingCoordinate(ModelAxisDirection.Left, ComponentBoundsType.OverallBounds)
                    : target.GetBoundingCoordinate(ModelAxisDirection.Right, ComponentBoundsType.OverallBounds),
                y: 0.0,
                hDepth: 0.0
            );
        }



        protected override DimensionBase DoGetLinearRunOffsetDimensionInstance(LinearRunComponent run, string dimensionTierName, DimensionBuildEventArgs e, FramingDiagramLinearRunDimensionType dimensionType)
        {
            // STEP 1: Check Arguments
                if (run == null || run.PositionCenterOffset == null)
                {
                    return null;
                }

            // STEP 2: Initialise working variables
                double purlinsOriginZ = this.DrawingControllerNative.GetPurlinOriginZCoordinate(this.RoofPlaneId);
                double purlinsIncrement = this.DrawingControllerNative.GetPurlinAxisIncrement(this.RoofPlaneId);


            // STEP 3: Get previous offset details
                LinearRunComponent previousPurlin = run.PreviousItem;
                double previousOffsetMaterialBreadth = 0.0;
                double previousOffset = 0.0;

                string offsetDimensionText = null;

                if (dimensionType != FramingDiagramLinearRunDimensionType.FirstRun)
                {
                    if (previousPurlin == null || previousPurlin.PositionCenterOffset == null)
                    {
                        // ERROR
                        return null;
                    }
                    previousOffset = previousPurlin.PositionCenterOffset.Value;
                    previousOffsetMaterialBreadth = previousPurlin.MaterialBreadth;

                }
                else if (this.RoofPlaneId == RoofPlaneId.RearMain || this.RoofPlaneId == RoofPlaneId.FrontMain)
                {
                    // Purlin is "top" purlin in one of the main roof planes. Do not display specific offset.
                    if (!dimensionTierName.Equals(this.LinearRunsCenterOffsetsTierName))
                    {
                        return null;
                    }

                    Footnote note = e.DimensionSet.Footnotes.EnsureFootnote(
                        "FirstMainPurlinOffsetFormula",
                        "Refer to errect manual for position of topmost purlin in main building roof, which varies depending on ridge cap profile and roof pitch."
                    );
                    //offsetDimensionText = "See Note #" + note.Number;
                    //offsetDimensionText = "Note #" + note.Number;
                    offsetDimensionText = "* Note " + note.Number;
                }


                

            // STEP 4: Get Dimension
                // 4a) Create Dimension
                    string dimName = dimensionTierName.Equals(this.LinearRunsCenterOffsetsTierName)
                                         ? String.Concat("PreviousPurlinCenter_", this.RoofPlaneId.ToString())
                                         : String.Concat("PreviousPurlinEdge", this.RoofPlaneId.ToString());

                    DimensionBase dimension;
                    if (string.IsNullOrEmpty(offsetDimensionText))
                    {
                        dimension = new Dimension(
                            end1Coord: purlinsOriginZ + (previousOffset*purlinsIncrement),
                            end2Coord: purlinsOriginZ + (run.PositionCenterOffset.Value*purlinsIncrement),
                            direction: this.LinearRunsOffsetsAxis,
                            name: dimName,
                            component: run
                        );
                    }
                    else
                    {
                        dimension = new LabelDimension(
                                    end1Coord: purlinsOriginZ + (previousOffset * purlinsIncrement),
                                    end2Coord: purlinsOriginZ + (run.PositionCenterOffset.Value * purlinsIncrement),
                                    direction: this.LinearRunsOffsetsAxis,
                                    name: dimName,
                                    component: run,
                                    text: offsetDimensionText
                                );
                    }

                // 4b) Initialise dimension properties
                    dimension.DrawingRegions = DimensionRegion.DimensionText | DimensionRegion.DimensionBody;

                    if (dimensionTierName.Equals(this.LinearRunsOffsetsTierName))
                    {
                        dimension.End1Offset = (previousOffsetMaterialBreadth / 2.0) * purlinsIncrement;
                        dimension.End2Offset = (run.MaterialBreadth / 2.0) * -purlinsIncrement;
                    }

            // RETURN: Configured dimension
            return dimension;
        }



        protected ModelAxisDirection DoGetLinearRunsOffsetDirection()
        {
            switch (this.RoofPlaneId)
            {
                case RoofPlaneId.RearMain:
                case RoofPlaneId.RearAwning:
                    return ModelAxisDirection.Rear;

                case RoofPlaneId.FrontMain:
                case RoofPlaneId.FrontAwning:
                    return ModelAxisDirection.Front;

                default:
                    return ModelAxisDirection.NONE;
            }
        }


        protected override IList<LinearRunComponent> DoGetLinearRuns()
        {
            if (this.Building == null)
            {
                return null;
            }

            switch (this.RoofPlaneId)
            {
                case RoofPlaneId.RearMain:
                case RoofPlaneId.FrontMain:
                    return this.Building.FrontMainRoofPurlins;
                    break;

                case RoofPlaneId.FrontAwning:
                    return this.Building.FrontAwningPurlins;
                    break;

                case RoofPlaneId.RearAwning:
                    return this.Building.RearAwningPurlins;
                    break;

                default:
                    return null;
            }
        }

        protected override ComponentBoundsType DoGetUprightComponentsBoundsType()
        {
            return ComponentBoundsType.FramingBounds;
        }


        /// <summary>
        /// Get rafters
        /// </summary>
        /// <returns></returns>
        protected override Component[] DoGetUprightComponents()
        {
            switch (this.RoofPlaneId)
            {
                case RoofPlaneId.RearMain:
                case RoofPlaneId.FrontMain:
                    return this.Building.Frames.ToArray<Component>();
                    break;

                case RoofPlaneId.FrontAwning:
                case RoofPlaneId.RearAwning:
                    ModelAxisDirection awningDirection = (this.RoofPlaneId == RoofPlaneId.FrontAwning)
                                                       ? ModelAxisDirection.Front
                                                       : ModelAxisDirection.Rear;


                    IList<AwningFrame> frames = this.Building.GetAwningFrames(ModelAxisDirection.Front);
                    Component[] result = new Component[frames.Count];
                    for (int index = 0; index < frames.Count; index++)
                    {
                        AwningFrame frame = frames[index];
                        result[index] = frame;
                    }
                    return result;

                default:
                    return null;
            }
        }


        protected override ModelSpan DoGetUprightPositionsRange()
        {
            ModelAxisDirection lowerDirection = this.LinearRunsLengthsAxis.GetDirection(ModelAxisIncrement.Down);
            ModelAxisDirection upperDirection = this.LinearRunsLengthsAxis.GetDirection(ModelAxisIncrement.Up);

            switch (this.RoofPlaneId)
            {
                case RoofPlaneId.RearMain:
                case RoofPlaneId.FrontMain:
                    return new ModelSpan(
                        axis: this.LinearRunsLengthsAxis, 
                        coordinate1: this.Building.GetBoundingCoordinate(lowerDirection, ComponentBoundsType.OverallBounds), 
                        coordinate2: this.Building.GetBoundingCoordinate(upperDirection, ComponentBoundsType.OverallBounds)
                    );
                case RoofPlaneId.FrontAwning:
                case RoofPlaneId.RearAwning:
                    ModelAxisDirection awningDirection = (this.RoofPlaneId == RoofPlaneId.FrontAwning)
                                                       ? ModelAxisDirection.Front
                                                       : ModelAxisDirection.Rear;
                    return this.DoGetAwningUprightPositionsRange(awningDirection);

                default:
                    return new ModelSpan();
            }
        }

        protected ModelSpan DoGetAwningUprightPositionsRange(ModelAxisDirection awningDirection)
        {
            IList<Awning> awnings = this.Building.GetAwnings(awningDirection);
            if (awnings.Count == 0)
            {
                return new ModelSpan();
            }

            ModelAxisDirection lowerDirection = this.LinearRunsLengthsAxis.GetDirection(ModelAxisIncrement.Down);
            ModelAxisDirection upperDirection = this.LinearRunsLengthsAxis.GetDirection(ModelAxisIncrement.Up);

            return new ModelSpan(
                axis: this.LinearRunsLengthsAxis,
                coordinate1: awnings[0].GetBoundingCoordinate(lowerDirection, ComponentBoundsType.OverallBounds),
                coordinate2: awnings[awnings.Count - 1].GetBoundingCoordinate(upperDirection, ComponentBoundsType.OverallBounds)
            );
        }

        #endregion
    }
}
