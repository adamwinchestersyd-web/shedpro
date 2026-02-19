using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;

namespace ForeSite.Designer.Drawing
{
    public class WallSheetingDrawingController : WallDiagramDrawingController
    {
        public WallSheetingDrawingController() 
            : base()
        {
            
        }

        protected override Dimensioner GetDefaultKeyDimensioner()
        {
            return new WallSheetingDiagramDimensioner();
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


        private const double C_WALL_BOUNDS_OFFSET = -1000;
        private const double C_SHEET_BOUNDS_OFFSET = -2000;



        protected ModelPlaneCollection DoGetViewModel()
        {
            // STEP 1: Initialise result
                ModelPlaneCollection result = new ModelPlaneCollection();

            // STEP 2: ABORT if we cannot continue
                if (this.WallSpan == null || !this.WallSpan.IsRenderable)
                {
                    return result;
                }

            // STEP 3: Get model planes from wallspan (actual sheeting outline)
                result.Add(this.GetWallBoundsPlanes(C_WALL_BOUNDS_OFFSET));

            // STEP 4: Get planes for overlay sheeting
                AppendWallSpanSheetingModelPlanes(this, result, this.WallSpan, GeometryType.AsSupplied);

            // RETURN: ModelPlaneCollection containing view model
            return result;
        }





        


        private static void AppendWallSpanSheetingModelPlanes(DrawingController drawingController, ModelPlaneCollection modelPlanes, WallSpan wallSpan, GeometryType geometryType)
        {
            // STEP 1: Get sheeting runs
                var sheeting = wallSpan.GetSheeting(geometryType).ToArray<WallSheet>();

            // STEP 2: Calculate face coordinate
                double faceCoordinateIncrement = (double) wallSpan.WallFaceDirection.GetAxisIncrement();
                double faceCoordinate = wallSpan.SheetingOuterCoordinate + (10.0 * faceCoordinateIncrement);
                var layer = drawingController.DrawingLayers[ActiveLayerName];

                Vector3D wallFaceOffsets = wallSpan.WallFaceDirection.ToVector3D();

            // STEP 3: Append model planes for sheeting runs
                foreach (var sheet in sheeting)
                {
                    ModelVerticalRect[] runs = sheet.RunsRectangles;

                    foreach (ModelVerticalRect run in runs)
                    {
                        // Get points for sheet
                        ModelPoint[] points = run.GetModelPoints(faceCoordinate);


                        // Generate plane (set behind wall bounds) for sheet fill
                        ModelPlane fillPlane = new ModelPlane(
                            points: points,
                            faceDirection: wallSpan.WallFaceDirection,
                            visibilityOptions: ModelPlaneVisibility.SingleSided,
                            component: sheet,
                            drawingLayer: layer,
                            obscuresPlanesBehind: false,
                            fillColor: MetalFinish.GetDisplayColor(wallSpan.SheetFinish),
                            outlineStyle: DrawingLineStyle.NONE
                        );
                        fillPlane.ShadedIntensity = 0.05;
                        fillPlane.Move(
                            xOffset: wallFaceOffsets.X*C_SHEET_BOUNDS_OFFSET,
                            yOffset: wallFaceOffsets.Y,
                            zOffset: wallFaceOffsets.Z*C_SHEET_BOUNDS_OFFSET
                        );
                        modelPlanes.Add(fillPlane);


                        // Generate Plane (at wall coordinates) for sheet
                        ModelPlane outlinePlane = new ModelPlane(
                            points: points,
                            faceDirection: wallSpan.WallFaceDirection,
                            visibilityOptions: ModelPlaneVisibility.SingleSided,
                            component: sheet,
                            drawingLayer: layer,
                            obscuresPlanesBehind: false,
                            fillColor: Colors.Transparent,
                            outlineStyle: DrawingLineStyle.Outline
                        );
                        modelPlanes.Add(outlinePlane);


                        // Move "forward" towards camera for next sheet
                        faceCoordinate += faceCoordinateIncrement;
                    }
                }

        }
    }
}
