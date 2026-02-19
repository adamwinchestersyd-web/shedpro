using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Window = ForeSite.Designer.BuildingModel.Window;

namespace ForeSite.Designer.Dimensioning
{

    /// <summary>
    /// Dimensioner that adds all dimensions required for output drawings
    /// </summary>
    public class OutputDimensioner : Dimensioner
    {
        private PresentationKeyDimensioner _keyDimensioner = new PresentationKeyDimensioner();
        private WallsLayerDimensioner _wallsDimensioner = new WallsLayerDimensioner();
        private OpeningsLayerDimensioner _openingsDimensioner = new OpeningsLayerDimensioner();
        private FloorLayerDimensioner _floorDimensioner = new FloorLayerDimensioner() { FloorLabelType = FloorLabelType.ShortLabelWithFootnote };


        public OutputDimensioner()
            : base()
        {
        }

        protected override void DimensionComponent(DimensionedComponent component, DimensionBuildEventArgs e)
        {
            switch (e.Pass)
            {
                case DimensionBuildPass.Building:
                    if (e.DrawingController is PlanDrawingController)
                    {
                        _openingsDimensioner.OnDimensionsBuilding(component, e);
                        _wallsDimensioner.OnDimensionsBuilding(component, e);                        
                        _floorDimensioner.OnDimensionsBuilding(component, e);
                    }
                    _keyDimensioner.OnDimensionsBuilding(component, e);
                    break;

                case DimensionBuildPass.Built:
                    if (e.DrawingController is PlanDrawingController)
                    {
                        _keyDimensioner.OnDimensionsBuilt(component, e);
                        _wallsDimensioner.OnDimensionsBuilt(component, e);
                    }
                    _openingsDimensioner.OnDimensionsBuilt(component, e);
                    break;
            }

            var buildingComponent = component as Building;
            if (buildingComponent != null)
            {
                this.DimensionBuilding(buildingComponent, e);
            }


            // Prune out all zero-length dimensions
            List<DimensionBase> dimensionsToRemove = new List<DimensionBase>();
            foreach (var dimension in e.DimensionSet.Dimensions)
            {
                if (dimension.DisplayLength <= 0)
                    dimensionsToRemove.Add(dimension);
            }

            foreach (var dimension in dimensionsToRemove)
            {
                e.DimensionSet.RemoveDimension(dimension);
            }
            

        }




        public override void DimensionGrid(Grid target, DimensionBuildEventArgs e)
        {
        }


        public override void DimensionGridline(Gridline target, DimensionBuildEventArgs e)
        {
        }

        public override void DimensionBuilding(Building target, DimensionBuildEventArgs e)
        {
            const string C_SEPARATOR = "   |   ";

            if (e.Pass != DimensionBuildPass.Building)
                return;

            // Initialise working variables
            var dimensions = e.DimensionSet;
            var controller = e.DrawingController;
            //var layer = controller.DrawingLayers["floor"];

            if (!(controller is OrthographicDrawingController))
                return;


            StringBuilder footnoteText = new StringBuilder();

            footnoteText.AppendFormat(
                "Roof Sheeting: {0} / {1}",
                NamedCMFObject.GetTitleOrName(target.RoofSheetingProfile),
                NamedCMFObject.GetTitleOrName(target.RoofSheetingFinish)
            );

            footnoteText.Append(C_SEPARATOR);
            footnoteText.AppendFormat(
                "Wall Sheeting: {0} / {1}",
                NamedCMFObject.GetTitleOrName(target.WallSheetingProfile),
                NamedCMFObject.GetTitleOrName(target.WallSheetingFinish)
            );

            footnoteText.Append(C_SEPARATOR);
            footnoteText.AppendFormat(
                "Gutters: {0} / {1}",
                NamedCMFObject.GetTitleOrName(target.GutterProfile),
                NamedCMFObject.GetTitleOrName(target.GutterFinish)
            );

            if (target.BargeCapFinish != null)
            {
                footnoteText.Append(C_SEPARATOR);
                footnoteText.AppendFormat(
                    "Barge Caps: {0}",
                    NamedCMFObject.GetTitleOrName(target.BargeCapFinish)
                );                
            }

            if (target.DownpipeProfile != null)
            {
                footnoteText.Append(C_SEPARATOR);
                footnoteText.AppendFormat(
                    "Downpipes: {0} / {1}",
                    NamedCMFObject.GetTitleOrName(target.DownpipeProfile),
                    NamedCMFObject.GetTitleOrName(target.DownpipeFinishEffective)
                );                
            }

            dimensions.Footnotes.EnsureFootnote(
                "BuildingParameters",
                footnoteText.ToString()
                );
        }

        private void DimensionAwning(Awning target, DimensionBuildEventArgs e)
        {
        }

        public override void DimensionBarnAwning(BarnAwning target, DimensionBuildEventArgs e)
        {
        }

        public override void DimensionStandardAwning(StandardAwning target, DimensionBuildEventArgs e)
        {
        }

        public override void DimensionPortalFrame(PortalFrame target, DimensionBuildEventArgs e)
        {
        }

        public override void DimensionAwningFrame(AwningFrame target, DimensionBuildEventArgs e)
        {
        }

        public override void DimensionColumn(Column target, DimensionBuildEventArgs e)
        {
        }

        public override void DimensionRakingBeam(RakingBeam target, DimensionBuildEventArgs e)
        {
        }

        public override void DimensionMullion(Mullion target, DimensionBuildEventArgs e)
        {
        }

        public override void DimensionEndWall(EndWall target, DimensionBuildEventArgs e)
        {
        }

        public override void DimensionSideWall(SideWall target, DimensionBuildEventArgs e)
        {
            //Do nothing.
        }

        public override void DimensionOpening(Opening target, DimensionBuildEventArgs e)
        {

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
            // Do nothing
        }
    }
}
