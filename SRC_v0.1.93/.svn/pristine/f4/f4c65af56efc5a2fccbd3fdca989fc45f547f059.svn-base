using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Text;

using System.Windows;
using System.Windows.Media;

using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Tools;


namespace ForeSite.Designer.Drawing
{
    public sealed class PlanDrawingController : DrawingController
    {
        #region Field Declarations

        // Contains a collection of 3D planes that make up the building model
        private ModelPlaneCollection _buildingViewModel;

        private bool _buildingModelBuildInProgress;

        #endregion



        #region Constructors

        public PlanDrawingController()
            : base()
        {
            this.DrawingMode = DrawingMode.LineDrawingWithShading;
            this.DrawingTitleDefault = "Plan View";
        }

        #endregion



        protected override void BuildDrawing()
        {
            // STEP 1: Check state
                if (DrawingCanvas == null)
                {
                    Debug.Print("ABORTING (Nothing to do): DrawingCanvas is NULL");
                    return;
                }

                if ((Environment == null) || (Environment.Building == null))
                {
                    Debug.Print("ABORTING (Nothing to do): Environment or Building is NULL");
                    return;
                }

            // DEBUG CODE:
            Debug.Print("- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - ");
            Debug.Print("PlanDrawingController.BuildDrawing() Start");
            Debug.Indent();
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();


            if (_buildingModelBuildInProgress)
                return;

            // STEP 2: Ensure that the 3D "View Model" has been generated
                if (_buildingViewModel == null)
                    BuildViewModel();

                if (_annotations == null)
                    BuildDimensions();

            // STEP 3: Use bounds of "View Model" to determine how much space 
            //         the drawing will require, and where the Model Point (0,0,0) 
            //         will be displayed on the Canvas.
                CalculateDrawingOrigin();
                CalculateDrawingBounds();

                // Calculate X / Y positions of dimension tiers (can only be called 
                // after drawing bounds are known).
                if (this.Annotations != null)
                {
                    Annotations.RefreshPosition();    
                }

            // STEP 4: Translate 3D planes to 2D projected planes
                PlaneStack planes = new PlaneStack(_buildingViewModel.Count / 3);

                foreach (ModelPlane modelPlane in _buildingViewModel)
                {
                    Plane plane = modelPlane.MapToPlane2D(this);
                    if (plane == null) 
                        continue;

                    // NOTE: The MapToPlane2D method will return NULL if the ModelPlane is not 
                    //       visible from the current direction. However, the AddPlane method 
                    //       silently exits when passed a null Plane, so all is well.
                    plane.AddToDrawing = true;
                    planes.AddPlane(plane);
                }

            // STEP 5: Add planes to canvas
                planes.AppendAllPlanesToDrawing(this);

            // STEP 6: Add dimensions to canvas
                if (this.Annotations != null)
                {
                    Annotations.AppendAllElementsToDrawing(this);    
                }

            // STEP 6: Set Canvas Size
                DrawingCanvas.InvalidateMeasure();

            // DEBUG CODE:
            stopwatch.Stop();
            Debug.Unindent();
            Debug.Print("PlanDrawingController.BuildDrawing(): FINISHED (in {2}) - {0} planes in stack. {1} child elements in total added to canvas. {3} ModelPlanes in Building Model.", planes.PlaneCount, _drawingCanvas.Children.Count, stopwatch.Elapsed, _buildingViewModel.Count);
            Debug.Print("- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - ");
        }


        private void ClearBuildingViewModel()
        {
            this._buildingViewModel = null;
        }

        private void BuildViewModel()
        {
            // STEP 1: Check State and ABORT if nothing to do
                if ((Environment == null) || (Environment.Building == null))
                {
                    this._buildingViewModel = null;
                    return;
                }

                if (_buildingModelBuildInProgress)
                {
                    // Do not re-enter build process
                    return;
                }

            // FLAG Build in Progress
            _buildingModelBuildInProgress = true;

            // STEP 2: Initialise empty ViewModel
                var buildingViewModel = new ModelPlaneCollection();

            // STEP 3: Recursively generate planes for each component in the building - starting 
            //         with the top level building object
                BuildViewModel_AppendComponent(Environment.Building, buildingViewModel, 0);

            // STEP 4: Update building view model
                this._buildingViewModel = buildingViewModel;


            // FLAG Build Complete
            _buildingModelBuildInProgress = false;
        }

        private void BuildViewModel_AppendComponent(Component component, ModelPlaneCollection viewModel, int RecurseCount)
        {
            if (component == null)
                return;

            if (!component.IsRenderable)
                return;

            // STEP 1: Check Input
                if (RecurseCount > 255)
                    throw new Exception("Recursed too many levels");

            // STEP 2: Append specified component
                component.AppendModelPlanesForPlan(viewModel, this);

            // STEP 3: Recurse into Children
                for (int i = 0; i < component.GetChildCount(); i++)
                {
                    Component child = component.GetChild(i);
                    BuildViewModel_AppendComponent(child, viewModel, RecurseCount + 1);
                }
        }

        public override Point ToDrawingPoint(ModelPoint modelPoint, out double modelDepth)
        {
            /* Origin in model is left end of shed centreline at ground 
             * height. (i.e. for front/rear views, origin will be at one 
             * end of the shed, and for end views, origin will be in the 
             * centre of the shed).
             */

            // STEP 1: Map X / Y / Z Coords to appropriate axes
                double oX = (double)modelPoint.X;
                double oY = (double)modelPoint.Z;

            // STEP 2: Map Y coordinate to "depth"
                modelDepth = modelPoint.Y;

            // RETURN: Point with scaled coordinates, offset by the origin point
            return new Point(
                DrawingOrigin.X + (oX * DrawingScalingFactor),
                DrawingOrigin.Y + (oY * DrawingScalingFactor)
                );

        }


        public override ModelPoint ToModelPoint(Point Point, out bool IsXDeterminable, out bool IsYDeterminable, out bool IsZDeterminable)
        {
            IsXDeterminable = true;
            IsYDeterminable = false;
            IsZDeterminable = true;
            return new ModelPoint((Point.X - DrawingOrigin.X) / DrawingScalingFactor,
                                  0,
                                  (Point.Y - DrawingOrigin.Y) / DrawingScalingFactor);

        }


        public override ModelAxisDirection DrawingViewDirection
        {
            get { return ModelAxisDirection.Top; }
            set { throw new ReadOnlyException("PlanDrawingController View Direction Property cannot be set"); }
        }

        public override bool DrawingViewDirectionIsFixed
        {
            get { return true; }
        }


        public override ModelBox ViewModelBounds
        {
            get
            {
                return (_buildingViewModel != null) ?
                    _buildingViewModel.Bounds :
                    new ModelBox();
            }
        }



        public override void DrawPlane(Plane plane)
        {
            DrawingContext dc = null;

            // STEP 1: Render the plane
                // TODO: Determine whether we should raise some sort of error 
                //       here if anything goes wrong
                try
                {
                    // Open Drawing Context for render operation
                    dc = plane.RenderOpen();

                    // 2a) Determine whether to use solid colour fill or not
                    Brush fillBrush = this.GetPlaneFill(plane);
                    
                    // Draw transparent plane to serve as hit target
                    dc.DrawGeometry(fillBrush, null, plane.PlaneGeometry);

                    // Draw lines associated with plane
                    for (int i = 0; i < plane.GetLineCount(); i++)
                    {
                        dc.DrawGeometry(null, this.GetPlaneLinePen(plane, i), plane.GetLineGeometry(i));
                    }
                }
                finally
                {
                    if (dc != null)
                    {
                        dc.Close();
                    }
                }
        }

        // TODO: Consider re-factoring this and putting it in the base class. It is now 
        //       identical for both view controllers
        protected override void CalculateDrawingBounds()
        {
            // STEP 1: Ensure that Building View Model has been generated, and if 
            //         there is no building then set the drawing Bounds to a zero 
            //         rectangle.
                if (_buildingViewModel == null)
                {
                    BuildViewModel();

                    if (_buildingViewModel == null)
                    {
                        DrawingBounds = new Rect(0,0,0,0);
                        return;
                    }
                }

            // STEP 2: Map Min and Max ViewModel bounds to 2D points
                Point ptBoundsMin = ToDrawingPoint(_buildingViewModel.BoundsMinPoint);
                Point ptBoundsMax = ToDrawingPoint(_buildingViewModel.BoundsMaxPoint);

            // STEP 3: Get thickness of dimension tiers on all four sides of the drawing
                Thickness tiersThickness = this.AnnotationsTiersThickness;

            // STEP 4: Establish properties of rectangle based on the two points
                Point tl = new Point(
                        Math.Min(ptBoundsMin.X, ptBoundsMax.X) - tiersThickness.Left,
                        Math.Min(ptBoundsMin.Y, ptBoundsMax.Y) - tiersThickness.Top
                    );

                Point br = new Point(
                         Math.Max(ptBoundsMin.X, ptBoundsMax.X) + tiersThickness.Right,
                         Math.Max(ptBoundsMin.Y, ptBoundsMax.Y) + tiersThickness.Bottom
                    );

            // STEP 5: Store new bounds
                DrawingBounds = new Rect(tl, br);

        }

        public override Double GetMaxScalingFactorForWidth(double availableWidth)
        {
            Thickness tiersThickness = this.AnnotationsTiersThickness;
            double availableSize = availableWidth - (DrawingPadding.Left + tiersThickness.Left + DrawingPadding.Right + tiersThickness.Right);
            double requiredSize = _buildingViewModel.BoundsMaxPoint.X - _buildingViewModel.BoundsMinPoint.X;

            return availableSize / requiredSize;
        }

        public override Double GetMaxScalingFactorForHeight(double availableHeight)
        {
            Thickness tiersThickness = this.AnnotationsTiersThickness;

            double availableSize = availableHeight - (DrawingPadding.Top + tiersThickness.Top + DrawingPadding.Bottom + tiersThickness.Bottom);
            double requiredSize = (_buildingViewModel.BoundsMaxPoint.Z - _buildingViewModel.BoundsMinPoint.Z);

            return availableSize / requiredSize;
        }

        protected override void CalculateDrawingOrigin()
        {
            Point ptOrigin = new Point(0, 0);

            // STEP 1: Ensure that Building View Model has been generated, and if 
            //         there is no building then set the drawing Bounds to a zero 
            //         rectangle.
            if (_buildingViewModel == null)
            {
                BuildViewModel();

                if (_buildingViewModel == null)
                {
                    DrawingOrigin = ptOrigin;
                    return;
                }
            }

            // STEP 2: Calculate X Origin
                ptOrigin.X = -(_buildingViewModel.BoundsMinPoint.X * DrawingScalingFactor);

            // STEP 3: Set Y origin
                // We need the distance from the "rearmost" point of the shed to the centreline (which is 
                // where 0,0 in building coordinate space) is located
                ptOrigin.Y = (_buildingViewModel.BoundsMinPoint.Z * -1) * DrawingScalingFactor;

            // STEP 4: Adjust Origin Point to accomodate desired padding
                ptOrigin.X += DrawingPadding.Left;
                ptOrigin.Y += DrawingPadding.Top;

            // STEP 5: Adjust Origin Point to accomodate dimensions (if supplied)
                ptOrigin.X += this.AnnotationsTiersThickness.Left;
                ptOrigin.Y += this.AnnotationsTiersThickness.Top;

            // STEP 6: Store calculated origin
                DrawingOrigin = ptOrigin;
        }

        public override bool IsModelPlaneVisible(ModelPlane ModelPlane)
        {
            return true;
        }




        protected override void OnBuildingChange(Building previousBuilding, Building newBuilding)
        {
            // STEP 1: Run common actions
                base.OnBuildingChange(previousBuilding, newBuilding);

            // STEP 2: Rebuild view model and refresh drawing
                if (this._buildingModelBuildInProgress)
                    return;

                ClearAnnotations();
                BuildViewModel();
                Refresh();

        }

        protected override void OnBuildingPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Perform common actions
                base.OnBuildingPropertyChanged(sender, e);

            // STEP 2: Avoid unnecessary refreshes by aborting if the event's time was *before* 
            //         the most recent refresh
                if (
                    (e.Serial != null) &&
                    (e.Serial.Value < LastRefreshedSerial)
                    )
                {
                    //Debug.Print("PlanDrawingController.OnBuildingPropertyChanged(): ABORTING REFRESH!!! (Got old event. No need to redraw)");
                    return;
                }

            // STEP 3: Rebuild view model and refresh drawing
                //Debug.Print("PlanDrawingController.OnBuildingPropertyChanged(): ---------- REFRESHING (Plan) ------------------------------------");

                // Invalidate building view model and annotations so that they will be rebuilt on call to refresh
                this.ClearBuildingViewModel();
                this.ClearAnnotations();

                // Call refresh to re-build building view model, drawing and dimensions. Refresh will 
                // also flag the current serial as the refresh time, preventing further refreshes.
                Refresh();

                //Debug.Print("PlanDrawingController.OnBuildingPropertyChanged(): --------------------- END REFRESH (Plan) ------------------------");
        }


        protected override void OnCurrentLayerChanged(CurrentLayerChangedArgs args)
        {
            // STEP 1: Clear building view model prior to refreshing drawing if 
            //         layer change requires it
                if (
                    ((args.PreviousCurrentLayer != null) && args.PreviousCurrentLayer.RebuildBuildingViewModelOnExit)
                    || ((this.DrawingLayers.CurrentLayer != null) && this.DrawingLayers.CurrentLayer.RebuildBuildingViewModelOnEnter)
                    )
                {
                    this.ClearBuildingViewModel();
                }

            // STEP 2: Call on base functionality to refresh drawing
                base.OnCurrentLayerChanged(args);
        }


    }
}



/*
protected override void OnBuildingSet()
{
    base.OnBuildingSet();

    BuildViewModel();
    Refresh();
}

protected override void OnBuildingPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
{
    BuildViewModel();
    Refresh();
}
*/