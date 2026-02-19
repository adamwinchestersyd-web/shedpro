using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;

namespace ForeSite.Designer.Drawing
{
    public class WallFramingDrawingController : WallDiagramDrawingController
    {
        private const double C_WALL_BOUNDS_OFFSET = -1000;


        public WallFramingDrawingController() 
            : base()
        {
            // Default paddings
            this.DrawingPadding = new Thickness(80, 30, 30, 120);
            this.DrawingStyles.DimensionTierPadding = 30;
        }


        protected bool TryGetWallSpanAndBuilding(out WallSpan wallSpan, out Building building)
        {
            wallSpan = this.WallSpan;
            if (wallSpan == null)
            {
                building = null;
                return false;
            }

            building = wallSpan.Building;
            return (building != null);
        }





        //public bool WallSpanTopHorizontalSupportIsFixedFraming
        //{
        //    get
        //    {
        //        //if (this.WallSpanIsExternalBuildingSideWall)
        //        //    return true;

        //        WallSpan wallSpan; Building building;
        //        if (!TryGetWallSpanAndBuilding(out wallSpan, out building))
        //            return false;

                
        //    }
        //}



        public ModelPlaneCollection GetWallSpanTopHorizontalSupportPlanes(Dictionary<Guid, Component> componentsAppended = null)
        {
            // STEP 1: Check state and ABORT if we cannot continue
                WallSpan wallSpan; Building building;
                if (!TryGetWallSpanAndBuilding(out wallSpan, out building))
                    return null;

                if (!wallSpan.IsExternalBuildingSideWall)
                    return null;

            // STEP 2: Initialise working variables
                var result = new ModelPlaneCollection();
                PortalFrame startFrame = PortalFrame.FindPortalFrameUsingGridlineX(wallSpan.End1Gridline, raiseExceptions: false);
                PortalFrame endFrame = PortalFrame.FindPortalFrameUsingGridlineX(wallSpan.End2Gridline, raiseExceptions: false);

            // STEP 3: Get planes (if appropriate)]\
            // OPTION 3a) Eave Purlin
                LinearRunComponent eavePurlin = wallSpan.Girts.GetValuesAs<LinearRunComponent>().FirstOrDefault(item => item.IsFixedFraming);
                if (eavePurlin != null)
                {
                    result.Add(
                        building.GetEavePurlinModelPlanes(
                            eavePurlin: eavePurlin, 
                            side: wallSpan.WallFaceDirection, 
                            layer: this.DrawingLayers[DrawingLayer.BuildingLayerName]
                            )
                        );
                }


            // Get start and end portal frame indexes
                if (startFrame != null && endFrame != null)
                {
                    //result.Add(
                    //    building.GetEavePurlinModelPlanes(
                    //        side: wallSpan.WallFaceDirection, 
                    //        layer: this.DrawingLayers[DrawingLayer.BuildingLayerName], 
                    //        startFrameIdx: startFrame.Index, 
                    //        endFrameIdx: endFrame.Index
                    //    )
                    //);'

                    // Append non wall-supports in column locations (i.e. raking beams) if any.
                    for (int i = startFrame.Index; i <= endFrame.Index; i++)
                    {
                        var frame = building.Frames.GetValueAs<PortalFrame>(i);

                        // Skip supports that cannot be referenced, and supports that have already had their planes added
                        Component support = frame.GetSupport(wallSpan.WallFaceDirection) as Component;
                        if (support == null || (componentsAppended != null && componentsAppended.ContainsKey(support.Id)))
                        {
                            continue;
                        }

                        support.AppendModelPlanesForOrtho(result, this);
                    }
                }

            // RETURN: Model planes
            return result;
        }




        protected override Dimensioner GetDefaultKeyDimensioner()
        {
            return new WallFramingDiagramDimensioner(this);
        }

        protected override void BuildViewModel()
        {
            if (this.BuildingModelBuildInProgress)
                return;

            // FLAG Build in Progress
            this.BuildingModelBuildInProgress = true;


            this.BuildingViewModel = this.DoGetViewModel();

            // FLAG Build Complete
            this.BuildingModelBuildInProgress = false;
        }

        protected ModelPlaneCollection DoGetViewModel()
        {
            // STEP 1: Initialise result
                ModelPlaneCollection result = new ModelPlaneCollection();

            // STEP 2: ABORT if we cannot continue
                if (this.WallSpan == null || !this.WallSpan.IsRenderable)
                {
                    return result;
                }
                
            // STEP 3: Initialise working vars
                DrawingLayer activeLayer = this.DrawingLayers[ActiveLayerName];
                Dictionary<Guid, Component> supportsRendered;

            // STEP 4: Append Watermark Framing (under sheeting)
                AppendWallSpanFramingModelPlanes(result, this.WallSpan, this.GeometryType, out supportsRendered);

                // Move all planes to the active layer
                for (int i = 0; i < result.Count; i++)
                {
                    ModelPlane plane = result[i];
                    plane.DrawingLayer = activeLayer;
                    plane.FillColor = Colors.Transparent;
                }

            // STEP 5: Append Rafters for End Walls
                DrawingLayer buildingLayer = this.DrawingLayers[DrawingLayer.BuildingLayerName];
                AppendEndWallRafters(result, this.WallSpan, this.GeometryType, buildingLayer);

            // STEP 6: Get model planes from wallspan (actual sheeting outline)
                result.Add(this.GetWallBoundsPlanes(C_WALL_BOUNDS_OFFSET));

            // RETURN: ModelPlaneCollection containing view model
            return result;
        }


        private void AppendEndWallRafters(ModelPlaneCollection modelPlanes, WallSpan wallSpan, GeometryType geometryType, DrawingLayer layer)
        {
            const double C_RAFTER_OVERLAP_THRESHOLD = 250.0;

            // STEP 1: ABORT if not appropriate to continue
                if (wallSpan == null || wallSpan.Axis != ModelAxis.Z)
                {
                    return;
                }   

            // STEP 2: Get Horizontal Bounds of Wall
                var axisGridline = wallSpan.AxisGridline;
                if (axisGridline == null || axisGridline.Axis != ModelAxis.X)
                    return;
                
                var portalFrame = PortalFrame.FindPortalFrameUsingGridlineX(axisGridline, raiseExceptions: false);
                if (portalFrame == null)
                    return;

                var building = wallSpan.Building;
                if (building == null)
                    return;

                var wallBounds = wallSpan.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);
                var wallHSpan = new ModelSpan(ModelAxis.Z, wallBounds.HMin, wallBounds.HMax);

            // STEP 3: Append Main Building Rafters
                // 3a) Rear Rafter
                    var apexBracketGeometry = new ApexBracketGeometry(portalFrame);
                    var rearRafterHSpan = new ModelSpan(ModelAxis.Z, -building.RafterZOffset, apexBracketGeometry.BracketBottomRear.Z);
                    if (wallHSpan.Intersect(rearRafterHSpan).Length >= C_RAFTER_OVERLAP_THRESHOLD)
                    {
                        modelPlanes.Add(portalFrame.GetRafterPlanes(ModelAxisDirection.Rear, layer));
                    }

                // 3b) Front Rafter
                    var frontRafterHSpan = new ModelSpan(ModelAxis.Z, apexBracketGeometry.BracketBottomFront.Z, building.RafterZOffset);
                    if (wallHSpan.Intersect(frontRafterHSpan).Length >= C_RAFTER_OVERLAP_THRESHOLD)
                    {
                        modelPlanes.Add(portalFrame.GetRafterPlanes(ModelAxisDirection.Front, layer));
                    }

            // STEP 4: Append Awning Rafters
                foreach (var direction in new ModelAxisDirection[] { ModelAxisDirection.Front, ModelAxisDirection.Rear })
                {
                    var awningFrame = portalFrame.GetAwningFrame(direction);
                    if (awningFrame == null)
                        continue;

                    ModelSpan awningFrameHSpan = new ModelSpan(
                        ModelAxis.Z, 
                        awningFrame.GetBoundingCoordinate(ModelAxisDirection.Rear, ComponentBoundsType.OverallBounds),
                        awningFrame.GetBoundingCoordinate(ModelAxisDirection.Front, ComponentBoundsType.OverallBounds)
                    );

                    if (awningFrameHSpan.Intersect(wallHSpan).Length >= C_RAFTER_OVERLAP_THRESHOLD)
                    {
                        modelPlanes.Add(awningFrame.GetRafterPlanes(layer));
                    }
                }
        }


        private void AppendWallSpanFramingModelPlanes(ModelPlaneCollection modelPlanes, WallSpan wallSpan, GeometryType geometryType, out Dictionary<Guid, Component> framingMembersAppended)
        {
            // STEP 1: Get sheeting runs
                Girt[] girts = wallSpan.GetGirts(geometryType).ToArray<Girt>();

            // STEP 2: Add Girts
                framingMembersAppended = new Dictionary<Guid, Component>();

                foreach (var girt in girts)
                {
                    if (girt.IsFixedFraming)
                        continue;

                    girt.AppendModelPlanesForOrtho(modelPlanes, this);
                    framingMembersAppended[girt.Id] = girt;
                }

            // STEP 3: Add Columns / Mullions
                IWallSupport[] supports = wallSpan.AllSupportsSorted;

                // Fixed supports
                foreach (IWallSupport support in supports)
                {
                    var supportComponent = support as Component;
                    if (supportComponent == null)
                        continue;

                    supportComponent.AppendModelPlanesForOrtho(modelPlanes, this);

                    framingMembersAppended[support.Id] = supportComponent;
                }

                //Component end2Support = wallSpan.End1WallCorner != null ? wallSpan.End2WallCorner.Support as Component : null;
                //if (end2Support != null)
                //    end2Support.AppendModelPlanesForOrtho(ref modelPlanes, drawingController);

            // STEP 4: Include eave purlin for building side walls
                modelPlanes.Add(this.GetWallSpanTopHorizontalSupportPlanes(framingMembersAppended));

            // STEP 5: Shade Girts and Columns
                //for (int idx = startIdx; idx < modelPlanes.Count; idx++)
                //{
                //    modelPlanes[idx].ShadedColor = Colors.White;
                //    modelPlanes[idx].ShadedIntensity = 1.0;
                //}


            // STEP 6: Add fixed opening jambs and door headers etc (as determined by 
            //         opening implementation)
                var layer = this.DrawingLayers.CurrentLayer;
                foreach (var opening in wallSpan.Openings.GetValuesAs<Opening>())
                {
                    opening.AppendModelPlanesForOrtho(
                        group: Opening.OpeningModelPlanesGroup.SupportHorizontalFraming | Opening.OpeningModelPlanesGroup.SupportVerticalFraming, 
                        geometryType: geometryType, 
                        planes: modelPlanes, 
                        drawingController: this, 
                        layer: layer
                    );
                }


        }
    }
}
