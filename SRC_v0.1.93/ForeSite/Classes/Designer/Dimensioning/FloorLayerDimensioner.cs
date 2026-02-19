using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;

namespace ForeSite.Designer.Dimensioning
{
    public class FloorLayerDimensioner : Dimensioner
    {
        public FloorLayerDimensioner()
        {
            this.FloorLabelType = FloorLabelType.ShortLabel;
        }

        #region Public Properties: Dimensioner Configuration

        public FloorLabelType FloorLabelType { get; set; }

        #endregion // Public Properties: Dimensioner Configuration


        protected override void DimensionComponent(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            // STEP 1: Check Input
                if (component == null)
                    throw new ArgumentNullException("component");

                var building = component as Building;
                if (building == null)
                    throw new ArgumentException("This dimensioner only accepts components of type \"Building\"", "component");


            // STEP 2: Create Tiers / Specify Tier Order
                if (e.Pass == DimensionBuildPass.Building)
                {
                    //var dimensions = e.DimensionSet;

                    //dimensions.AddTier(TierName_OpeningsRearX, ModelAxis.X, 5010, (ModelAxisDirection.Rear | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Rear));
                    //dimensions.AddTier(TierName_OpeningsFrontX, ModelAxis.X, 5010, (ModelAxisDirection.Front | ModelAxisDirection.Bottom), (ModelAxisDirection.Top | ModelAxisDirection.Bottom | ModelAxisDirection.Front));
                }

            // STEP 3: Dimension all openings in all walls in the building
                building.AppendDimensions(this, e);

        }


        public override void DimensionBuilding(Building target, DimensionBuildEventArgs e)
        {
            foreach (var floorSection in target.FloorSections.GetValuesAs<FloorSection>())
            {
                floorSection.AppendDimensions(this, e);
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


        private void DimensionAwning(Awning target, DimensionBuildEventArgs e)
        {
            //Do nothing.
        }



        public override void DimensionBarnAwning(BarnAwning target, DimensionBuildEventArgs e)
        {
            //Do nothing.
        }

        public override void DimensionStandardAwning(StandardAwning target, DimensionBuildEventArgs e)
        {
            //Do nothing.
        }

        public override void DimensionPortalFrame(PortalFrame target, DimensionBuildEventArgs e)
        {
            //Do nothing.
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
            //Do nothing.
        }

        public override void DimensionSideWall(SideWall target, DimensionBuildEventArgs e)
        {
            //Do nothing.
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

        public override void DimensionOpeningWindow(Window target, DimensionBuildEventArgs e)
        {
            // Do nothing
        }

        public override void DimensionFloorSection(FloorSection target, DimensionBuildEventArgs e)
        {
            // Initialise working variables
            var dimensions = e.DimensionSet;
            var controller = e.DrawingController;
            var layer = controller.DrawingLayers["floor"];

            // Add label in plan view
            if (!(controller is PlanDrawingController))
                return;

            if (target.Definition == null)
                return;

            // Prepare a footnote
                Footnote footnote = null;
                if (this.FloorLabelType == FloorLabelType.ShortLabelWithFootnote && target.TopYOffset > 0)
                {
                    // This procedure produced a seprate footnote for each step down amount
                    //string footnoteKey = String.Concat("FloorSectionStepDown_", ((int)target.TopYOffset).ToString(CultureInfo.InvariantCulture));
                    //footnote = e.DimensionSet.Footnotes.EnsureFootnote(
                    //    footnoteKey,
                    //    String.Format("Columns and/or sheeting to \"{0:G}mm stepped-down\" areas are supplied {0:G} mm longer than in the main building. Allow adequate fall to column locations in any open areas for water drainage.", target.TopYOffset)
                    //    );

                    footnote = e.DimensionSet.Footnotes.EnsureFootnote(
                        "FloorSectionStepDown",
                        String.Format("Columns and/or sheeting to \"step and fall\" areas are supplied longer than in the main building (e.g. columns in a 50mm step and fall area are 50mm longer than the main building). Allow adequate fall to column locations in any open areas for water drainage.", target.TopYOffset)
                        );
                }

            // Prepare label
                var label = new Label
                {
                    Text = target.Definition.GetLabel(target, this.FloorLabelType, footnote),
                    ModelOrigin = target.CenterPoint,
                    DrawingLayer = layer,
                    LinkedComponent = target,
                    Alignment = DrawingViewAlignment.HorizontalCenter | DrawingViewAlignment.VerticalCenter,
                    //FontSize = 10,        // use default annotation font size from drawing styles
                };

            dimensions.AddAnnotation(label);
        }

    }
}
