using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Schema.DataTypes;
using Window = ForeSite.Designer.BuildingModel.Window;

namespace ForeSite.Designer.Dimensioning
{
    /// <summary>
    /// Dimensioner that Labels Wall Sheets
    /// </summary>
    public class WallSheetingDiagramDimensioner : Dimensioner
    {
        public WallSheetingDiagramDimensioner()
            : base()
        {
        }



        protected override void DimensionComponent(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            // STEP 1: Check Input
            if (component == null)
                throw new ArgumentNullException("component");

            WallSheetingDrawingController drawingController = e.DrawingController as WallSheetingDrawingController;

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
                var dimensions = e.DimensionSet;
                dimensions.AddTier("WallSheeting", wallSpan.Axis, 6000, ModelAxisDirection.Bottom, e.DrawingController.DrawingViewDirection);
            }

            // STEP 3: Dimension specified wall span
                this.DimensionWallSpan(wallSpan, e);

        }


        public void DimensionWallSpan(WallSpan target, DimensionBuildEventArgs e)
        {
            if (e.Pass != DimensionBuildPass.Building)
                return;

            if (!target.IsRenderable)
                return;

            double y = target.GetBoundingCoordinate(ModelAxisDirection.Bottom, ComponentBoundsType.OverallBounds);

            DrawingLayer layer = e.DrawingController.DrawingLayers.CurrentLayer;

            DrawingAxis hCoordinateAxis;
            double hCoordinateDirection;
            if (!e.DrawingController.GetModelAxisMappingInfo(target.Axis, out hCoordinateAxis, out hCoordinateDirection))
                return;

            if (hCoordinateAxis != DrawingAxis.X)
                return;


            // Apply labels to each wall sheet
            foreach (var wallSheet in target.Sheeting.GetValuesAs<WallSheet>())
            {
                var label = new Label
                {
                    BorderThickness = new Thickness(1, 0, 0, 0),
                    BorderBrush = System.Windows.Media.Brushes.Black,
                    Padding = new Thickness(3),
                    ModelOrigin = (
                        (hCoordinateDirection > 0.0) 
                            ? new ModelPoint(target.Axis, wallSheet.PositionMinCoordinate, y, target.SheetingOuterCoordinate)
                            : new ModelPoint(target.Axis, wallSheet.PositionMaxCoordinate, y, target.SheetingOuterCoordinate)
                    ),
                    YOffset = 50.0,
                    Text = LinearRunComponent.GetDetailsFormatted(wallSheet, includeUnits:false),
                    DrawingLayer = layer,
                    Alignment = DrawingViewAlignment.Top | DrawingViewAlignment.Left
                };

                e.DimensionSet.AddAnnotation(label);
            }




        }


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

    }
}
