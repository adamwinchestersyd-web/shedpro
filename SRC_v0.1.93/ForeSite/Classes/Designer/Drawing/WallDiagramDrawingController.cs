using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Media.Media3D;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;

namespace ForeSite.Designer.Drawing
{
    public abstract class WallDiagramDrawingController : OrthographicDrawingController
    {
        public static readonly string ActiveLayerName = "active";

        private WallSpan _wallSpan;
        private GeometryType _geometryType;


        #region Constructors

        protected WallDiagramDrawingController()
        {
            this.GeometryType = GeometryType.AsSupplied;
            this.KeyDimensioner = this.GetDefaultKeyDimensioner();

            var layer = new DrawingLayer
                            {
                                Name = ActiveLayerName,
                                Label = "Active",
                                Description = "Active elements",
                                RebuildBuildingViewModelOnEnter = true,
                                RebuildBuildingViewModelOnExit = true,
                                SupportsDeleteCommand = false,
                            };

            this.DrawingLayers.Add(layer.Name, layer);
            this.DrawingLayers.CurrentLayer = layer;
        }

        #endregion // Constructors


        #region Public Properties

        public WallSpan WallSpan
        {
            get { return _wallSpan; }
            set
            {
                if (_wallSpan == value)
                    return;

                _wallSpan = value;

                this.BuildingViewModel = null;

                this.Refresh(forceRefresh: true);
            }
        }

        public GeometryType GeometryType
        {
            get { return _geometryType; }
            set
            {
                if (_geometryType == value)
                    return;

                _geometryType = value;

                this.BuildingViewModel = null;
                this.Refresh(forceRefresh: true);
            }
        }

        public bool IsRenderable
        {
            get { return this.WallSpan != null && this.WallSpan.IsRenderable && this.GeometryType != GeometryType.UNSPECIFIED; }
        }


        #endregion // Public Properties




        protected abstract Dimensioner GetDefaultKeyDimensioner();


        protected override void OnBuildingPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Abort if change is not interesting
                var wallEntity = e.Entity as Wall;
                var girtEntity = e.Entity as Girt;
                if (!(
                        e.Entity == this.WallSpan 
                        || sender == this.WallSpan 
                        || (wallEntity != null && wallEntity.WallSpan == this.WallSpan)
                        || (girtEntity != null && girtEntity.ParentWallSpan == this.WallSpan)
                     )
                    )
                {
                    //Debug.Print("{0}.OnBuildingPropertyChanged(): ABORTING REFRESH!!! (Got event for component we do not follow)", this.GetType().Name);
                    return;
                }


                // TODO: Call on Base function here - DUPLICATE CODE BELOW

            // STEP 2: Avoid unnecessary refreshes by aborting if the event's time was *before* 
            //         the most recent refresh
                if (
                    (e.Serial != null) &&
                    (e.Serial.Value <= this.LastRefreshedSerial)
                    )
                {
                    //Debug.Print("WallFramingDrawingController.OnBuildingPropertyChanged(): ABORTING REFRESH!!! (Got old event. No need to redraw)");
                    return;
                }

            // STEP 3: Rebuild drawing model and refresh drawing
                if (this.BuildingModelBuildInProgress)
                    return;

                //Debug.Print("WallFramingDrawingController.OnBuildingPropertyChanged(): ---------- REFRESHING ---------------------------------------------");

                // Invalidate building view model and annotations so that they will be rebuilt on call to refresh
                this.ClearBuildingViewModel();
                this.ClearAnnotations();

                // Call refresh to re-build building view model, drawing and dimensions. Refresh will 
                // also flag the current serial as the refresh time, preventing further refreshes.
                this.Refresh();

                //Debug.Print("WallFramingDrawingController.OnBuildingPropertyChanged(): ------------------------------ END REFRESH ------------------------");
        }




        public override void Refresh(bool forceRefresh)
        {
            // STEP 1: Call on inherited functionality
                base.Refresh(forceRefresh);

            // STEP 2: Determine zoom factor and drawing position
                if (this.WallSpan != null && this.BuildingViewModel != null)
                {
                    this.DrawingViewDirection = this.WallSpan.WallFaceDirection;
                    //this.GetMaxScalingFactor(new Size(this.DrawingCanvas.ActualWidth, this.DrawingCanvas.ActualHeight));
                }
        }


        protected IList<ModelPlane> GetWallBoundsPlanes(double orderOffset, double shadedIntensity = 0.1)
        {
            // STEP 1: Get model planes in wall location
                //bool includeSheetingRibs = (this.DrawingOutputMode == DrawingOutputMode.OutputModeInteractive);
                IList<ModelPlane> wallSpanPlanes = this.WallSpan.GetModelPlanesForOrtho(
                    drawingController: this,
                    geometryType: GeometryType.AsConstructed,
                    includeSheetingRibs: false
                );

            // STEP 2: Lighten wall colour
                if (!double.IsNaN(shadedIntensity))
                {
                    foreach (ModelPlane plane in wallSpanPlanes)
                    {
                        plane.ShadedIntensity = shadedIntensity;
                    }
                }

            // STEP 3: Offset wall bounds backwards
            Vector3D wallFaceOffsets = this.WallSpan.WallFaceDirection.ToVector3D();
            ModelPlane.Move(
                planes: wallSpanPlanes,
                xOffset: wallFaceOffsets.X * orderOffset,
                yOffset: wallFaceOffsets.Y,
                zOffset: wallFaceOffsets.Z * orderOffset
            );

            // RETURN: Wall 
            return wallSpanPlanes;
        }

    }
}
