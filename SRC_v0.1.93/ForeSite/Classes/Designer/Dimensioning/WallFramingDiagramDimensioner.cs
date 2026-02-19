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
    /// <summary>
    /// Dimensioner that Labels Wall Sheets
    /// </summary>
    public class WallFramingDiagramDimensioner : FramingDiagramDimensioner
    {
        private const string C_TIERNAME_SupportPositions = "SupportPositions";
        private const string C_TIERNAME_GirtPositions = "GirtPositions";
        private const string C_TIERNAME_GirtCenterPositions = "GirtCenterPositions";


        private const string C_TIERNAME_GirtLengths = "GirtLengths";
        private const string C_TIERNAMEBASE_GirtLengths = "GirtLengths_";
        private const int C_TIERCOUNT_GirtLengths = 10;
        private const int C_TIERWEIGHT_GirtLengths = 7000;
        private const int C_TIERWEIGHTINCREMENT_GirtLengths = 10;
        
        

        public WallFramingDiagramDimensioner(WallFramingDrawingController drawingController)
            : base(drawingController)
        {
            this.LinearRunsLengthsTierAlignment = DrawingAxisDirection.Top;
        }


        public override bool IsRenderable
        {
            get { return (this.DrawingControllerNative != null) && this.DrawingControllerNative.IsRenderable; }
        }


        protected override void DimensionComponent(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            // STEP 1: Check Input
                if (component == null)
                    throw new ArgumentNullException("component");

                WallFramingDrawingController drawingController = e.DrawingController as WallFramingDrawingController;

                var wallSpan = component as WallSpan;
                if ((wallSpan == null) && (drawingController != null))
                {
                    wallSpan = drawingController.WallSpan;
                }
                if (wallSpan == null)
                {
                    return;
                }

                if (!e.DrawingController.DrawingViewDirection.IsSingleHorizontalDirection())
                    return;

            // STEP 2: Create Tiers / Specify Tier Order
                if (e.Pass == DimensionBuildPass.Building)
                {
                    this.DoInitializeTiers(e);
                }

            // STEP 3: Dimension specified wall span
                this.DimensionWallSpan(wallSpan, e);

        }


        public void DimensionWallSpan(WallSpan target, DimensionBuildEventArgs e)
        {
            if (e.Pass != DimensionBuildPass.Building)
                return;

            // STEP 1: Add dimensions for girts and supports
                this.AppendFramingDimensions(e);


            // STEP 2: Annotate Windows and Sliding Glass Doors
                bool includeCutGirtNote = false;
                bool includeGirtDoorHeadNote = false;
                foreach (var opening in target.Openings.GetValuesAs<Opening>())
                {
                    if (!opening.ExcludesSheeting)
                        includeCutGirtNote = true;

                    if (opening.Definition != null && opening.Definition.Class.Id == SlidingGlassDoorSupplierPart.EntityType.CMF_CLASSID)
                    {
                        includeGirtDoorHeadNote = true;
                    }

                    // if all flags are set, then abort
                    if (includeCutGirtNote && includeGirtDoorHeadNote)
                        break;
                }

                if (includeCutGirtNote)
                {
                    e.DimensionSet.Footnotes.EnsureFootnote(
                        "WallFramingCutGirts",
                        "Smaller openings, such as personal access doors and windows, may be re-positioned during construction. Sheeting and girts must be cut on-site at the desired position for installation."
                    );
                }

                if (includeGirtDoorHeadNote)
                {
                    e.DimensionSet.Footnotes.EnsureFootnote(
                        "WallFramingSGDHeader",
                        "Top-Hat steel to form a 'door header' above sliding glass doors is to be taken from one of the girts cut to make room for the door."
                    );                
                }
                
        }



        public WallFramingDrawingController DrawingControllerNative
        {
            get { return Converters.CastTo<WallFramingDrawingController>(this.DrawingController, ensureNonNull: true); }
        }


        public WallSpan TargetWallSpan
        {
            get { return this.DrawingControllerNative.WallSpan; }
        }




        #region Overrides of FramingDiagramDimensioner

        public override string UprightPositionsTierName
        {
            get { return C_TIERNAME_SupportPositions; }
        }

        public override string LinearRunsOffsetsTierName
        {
            get { return C_TIERNAME_GirtPositions; }
        }

        public override string LinearRunsCenterOffsetsTierName
        {
            get { return C_TIERNAME_GirtCenterPositions; }
        }


        public override string LinearRunsLengthsTierNameBase
        {
            get { return C_TIERNAMEBASE_GirtLengths; }
        }


        public override ModelAxis LinearRunsOffsetsAxis
        {
            get { return ModelAxis.Y; }
        }

        public override ModelAxis LinearRunsLengthsAxis
        {
            get { return this.TargetWallSpan.Axis; }
        }


        protected override Component DoGetLinearRunLengthDimensionComponent(LinearRunComponent linearRun, int runIdx)
        {
            return this.TargetWallSpan;
        }

        protected override double DoGetDiagramPlaneDepthCoordinate(DimensionBuildEventArgs e)
        {
            return (this.TargetWallSpan != null) ? this.TargetWallSpan.SheetingOuterCoordinate : 0.0;
        }

        protected override ModelPoint DoGetLinearRunOffsetLabelOrigin(DimensionBuildEventArgs e, LinearRunComponent run, ModelPoint labelsOrigin)
        {
            return new ModelPoint(
                hAxis: this.LinearRunsLengthsAxis, 
                h: labelsOrigin.GetCoordinate(this.LinearRunsLengthsAxis), 
                y: run.PositionMaxCoordinate, 
                hDepth: this.DoGetDiagramPlaneDepthCoordinate(e)
            );
        }


        protected override ModelPoint DoGetLinearRunOffsetLabelsOriginCoordinate(DimensionBuildEventArgs e)
        {
            WallFramingDrawingController drawingController = (WallFramingDrawingController)e.DrawingController;
            WallSpan target = drawingController.WallSpan;

            DrawingAxis hCoordinateAxis;
            double hCoordinateDirection;
            if (!e.DrawingController.GetModelAxisMappingInfo(target.Axis, out hCoordinateAxis, out hCoordinateDirection))
            {
                return new ModelPoint(0.0, 0.0, 0.0);
            }

            ModelAxisIncrement hCoordinateAxisIncrement = (hCoordinateDirection > 0.0) ? ModelAxisIncrement.Up : ModelAxisIncrement.Down;


            ModelBox drawingBounds = drawingController.ViewModelBounds;
            ModelAxisDirection labelDirection = target.Axis.GetDirection(hCoordinateAxisIncrement.ToInverse());



            WallSectionCollection bounds = drawingController.WallSpan.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);
            return new ModelPoint(
                hAxis: target.Axis, 
                h: drawingBounds.GetCoordinate(labelDirection),
                y: 0.0, 
                hDepth: 0.0
            );
        }

        protected override DimensionBase DoGetLinearRunOffsetDimensionInstance(LinearRunComponent run, string dimensionTierName, DimensionBuildEventArgs e, FramingDiagramLinearRunDimensionType dimensionType)
        {
            // STEP 1: Get appropriate dimension
                DimensionBase dimension = (dimensionType == FramingDiagramLinearRunDimensionType.LastRun)
                    ? run.GetDimensionInstance(Girt.C_DIMENSIONNAME_OffsetToWallTop, e.DrawingController)
                    : run.GetDimensionInstance(Girt.C_DIMENSIONNAME_OffsetToPreviousGirt, e.DrawingController);

            // STEP 2: Initialise dimension properties
                dimension.DrawingRegions = DimensionRegion.DimensionText | DimensionRegion.DimensionBody;

                if (dimensionTierName.Equals(this.LinearRunsCenterOffsetsTierName))
                {
                    dimension.End1Offset = 0.0;
                    dimension.End2Offset = 0.0;
                }

            // RETURN: Configured dimension
            return dimension;
        }




        protected override IList<LinearRunComponent> DoGetLinearRuns()
        {
            return this.TargetWallSpan.GetGirts(this.DrawingControllerNative.GeometryType).ToArray<LinearRunComponent>();
        }

        protected override Component[] DoGetUprightComponents()
        {
            IWallSupport[] supports = this.TargetWallSpan.AllSupportsSorted;
            Component[] result = new Component[supports.Length];

            for (int index = 0; index < supports.Length; index++)
            {
                result[index] = supports[index] as Component;
            }

            return result;
        }

        protected override ModelSpan DoGetUprightPositionsRange()
        {
            var wallBounds = this.TargetWallSpan.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);
            return new ModelSpan(this.TargetWallSpan.Axis, wallBounds.HMin, wallBounds.HMax);
        }

        #endregion
    }
}
