using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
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
    public class WallsKeyDiagramDimensioner : Dimensioner
    {
        public WallsKeyDiagramDimensioner()
            : base()
        {
        }


        protected override void DimensionComponent(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            // STEP 1: Check Input
                if (component == null)
                    throw new ArgumentNullException("component");


            WallFramingDrawingController drawingController = e.DrawingController as WallFramingDrawingController;

            var building = component as Building;
            if (building == null)
            {
                return;
            }

            // STEP 3: Dimension specified wall span
            this.DimensionBuilding(building, e);

        }




        public void DimensionWallSpan(WallSpan target, DimensionBuildEventArgs e)
        {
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
            if (e.Pass != DimensionBuildPass.Built)
                return;

            HashSet<Guid> wallCornersLabelled = new HashSet<Guid>();
            foreach (WallSpan wallSpan in target.WallSpans.GetValuesAs<WallSpan>())
            {
                if (!wallSpan.IsRenderable)
                    continue;

                WallCorner corner;

                corner = wallSpan.End1WallCorner;
                if (corner != null && !wallCornersLabelled.Contains(corner.Id))
                {
                    DimensionWallCorner(corner, e);
                    wallCornersLabelled.Add(corner.Id);
                }

                corner = wallSpan.End2WallCorner;
                if (corner != null && !wallCornersLabelled.Contains(corner.Id))
                {
                    DimensionWallCorner(corner, e);
                    wallCornersLabelled.Add(corner.Id);
                }
            }
        }

        public void DimensionWallCorner(WallCorner target, DimensionBuildEventArgs e)
        {
            var label = new Label
            {
                BorderThickness = new Thickness(1),
                BorderBrush = Brushes.Black,
                Padding = new Thickness(5, 3, 5, 3),
                FillBrush = Brushes.White,
                TextBrush = Brushes.Black,

                ModelOrigin = new ModelPoint(target.GridlineX.Coordinate, 20.0, target.GridlineZ.Coordinate),
                Text = target.GetCode(),
                DrawingLayer = e.DrawingController.DrawingLayers[DrawingLayer.WallsLayerName],
                Alignment = DrawingViewAlignment.VerticalCenter | DrawingViewAlignment.HorizontalCenter,
            };

            e.DimensionSet.AddAnnotation(label);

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
