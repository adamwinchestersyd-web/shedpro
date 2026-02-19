using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;

using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Tools;


namespace ForeSite.Designer.Drawing
{
    public class ViewDirectionChangedArgs : EventArgs
    {
        public ViewDirectionChangedArgs(ModelAxisDirection direction)
            : base()
        {
            Direction = direction;
        }

        public ModelAxisDirection Direction
        {
            get;
            set;
        }

        public bool Handled
        {
            get;
            set;
        }
    }

    public delegate void ViewDirectionChangedEventHandler(Object sender, ViewDirectionChangedArgs e);

    public class OrthographicDrawingController : DrawingController
    {
        #region Events

        public event ViewDirectionChangedEventHandler ViewDirectionChanged;

        protected void OnViewDirectionChanged(ViewDirectionChangedArgs e)
        {
            if (ViewDirectionChanged != null)
                ViewDirectionChanged(this, e);
        }

        #endregion

        #region Field Declarations

        // Specifies the direction to generate the view looking towards (e.g. Front would 
        // specify a view looking *at* the front of the building).
        private ModelAxisDirection _drawingViewDirection;
        
        // Contains a collection of 3D planes that make up the building model
        private ModelPlaneCollection _buildingViewModel = null;

        private bool _buildingModelBuildInProgress;
        protected bool BuildingModelBuildInProgress
        {
            get { return _buildingModelBuildInProgress; }
            set { _buildingModelBuildInProgress = value; }
        }

        #endregion

        #region Constructors

        public OrthographicDrawingController()
            : base()
        {
            this.DrawingViewDirection = ModelAxisDirection.Front;
        }

        #endregion




        #region Public Properties

        /// <summary>
        /// Specifies which direction the building is being viewed from
        /// </summary>
        public override ModelAxisDirection DrawingViewDirection
        {
            get { return _drawingViewDirection; }
            set 
            {
                if (value == _drawingViewDirection) 
                    return;

                _drawingViewDirection = value;

                // Force re-build of dimensions
                BuildDimensions();
                    
                Refresh();


                switch (this._drawingViewDirection)
                {
                    case ModelAxisDirection.Top:
                    case ModelAxisDirection.Bottom:
                        this.DrawingTitleDefault = String.Format("{0} View", this._drawingViewDirection);
                        break;

                    case ModelAxisDirection.Front:
                    case ModelAxisDirection.Rear:
                    case ModelAxisDirection.Left:
                    case ModelAxisDirection.Right:
                        this.DrawingTitleDefault = String.Format("{0} Elevation", this._drawingViewDirection);
                        break;

                    default:
                        this.DrawingTitleDefault = "Orthographic View";
                        break;
                }


                OnViewDirectionChanged(new ViewDirectionChangedArgs(_drawingViewDirection));
                OnPropertyChanged("DrawingViewDirection");
            }
        }

        public override bool DrawingViewDirectionIsFixed
        {
            get { return false; }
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


        #endregion  // Public Properties



        #region Public Methods


        protected void ClearBuildingViewModel()
        {
            this._buildingViewModel = null;
        }

        


        /// <summary>
        /// Build 3D representation of building geometry + Dimensions
        /// </summary>
        protected virtual void BuildViewModel()
        {
            // STEP 1: Check State and ABORT if nothing to do
                if ((Environment == null) || (Environment.Building == null))
                {
                    this._buildingViewModel = null;
                    return;
                }

                if (this.BuildingModelBuildInProgress)
                {
                    // Do not re-enter build process
                    Debug.Print("OrthographicDrawingController.BuildViewModel(): ABORTING DUE TO REENTRY");
                    return;
                }

            // FLAG Build in Progress
                this.BuildingModelBuildInProgress = true;

            // STEP 2: Initialise empty ViewModel
                var buildingViewModel = new ModelPlaneCollection();

            // STEP 3: Recursively generate planes for each component in the building - starting 
            //         with the top level building object
                BuildViewModel_AppendComponent(Environment.Building, buildingViewModel, 0);

            // STEP 4: Update building view model
                this.BuildingViewModel = buildingViewModel;

            // FLAG Build Complete
                this.BuildingModelBuildInProgress = false;
        }

        protected ModelPlaneCollection BuildingViewModel
        {
            get { return this._buildingViewModel; }
            set { this._buildingViewModel = value; }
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

            // STEP 2: Append planes and dimensions for specified component
                component.AppendModelPlanesForOrtho(viewModel, this);

            // STEP 3: Recurse into Children
                for (int i = 0; i < component.GetChildCount(); i++)
                {
                    Component child = component.GetChild(i);
                    BuildViewModel_AppendComponent(child, viewModel, RecurseCount + 1);
                }
        }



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
            Debug.Print("OrthographicDrawingController.BuildDrawing() Start");
            Debug.Indent();
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();

            // STEP 6: Clear current dimensions and planes from the DrawingCanvas
                //ClearDrawingElements();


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
                if (this.Annotations != null)
                {
                    Annotations.RefreshPosition();    
                }
            
            // STEP 4: Translate 3D planes to 2D projected planes
                PlaneStack planes = new PlaneStack(_buildingViewModel.Count / 3);

                foreach (ModelPlane modelPlane in _buildingViewModel) 
                {
                    planes.AddPlane( modelPlane.MapToPlane2D(this) );
                    // NOTE: The MapToPlane2D method will return NULL if the ModelPlane is not 
                    //       visible from the current direction. However, the AddPlane method 
                    //       silently exits when passed a null Plane, so all is well.
                }

            // STEP 5: Calculate clipping geometry for each plane
                // 5a) Get plane depths and sort in reverse order
                    List<int> planesKeys = new List<int>(planes.Keys);
                    planesKeys.Reverse();

                // 5b) Initialise collections
                    PathGeometry obscuredGeometry = null;   // Combination of all planes in higher tier(s)
                    PathGeometry tierGeometry = null;       // Combination of all planes in current tier

                // 5c) Iterate over depth tiers
                    foreach (int tierKey in planesKeys) 
                    {
                        // Initialise iteration-local variables
                        tierGeometry = null;

                        // Process each plane in the current tier
                        foreach (Plane plane in planes[tierKey])
                        {
                            plane.AddToDrawing = true;

                            if (obscuredGeometry != null)
                                plane.ObscuredGeometry = obscuredGeometry;

                            if (obscuredGeometry != null)
                            {
                                if (obscuredGeometry.FillContains(plane.PlaneGeometry))
                                {
                                    plane.AddToDrawing = false;
                                }
                            }

                            if (plane.ObscuresPlanesBeneath)
                            {
                                if (tierGeometry == null)
                                    tierGeometry = plane.PlaneGeometry;
                                else
                                    tierGeometry = Geometry.Combine(tierGeometry, plane.PlaneGeometry, GeometryCombineMode.Union, null);
                            }
                        }

                        // Build compounding "obscuredGeometry" geometry
                        if (obscuredGeometry == null)
                            obscuredGeometry = tierGeometry;
                        else if (tierGeometry != null)
                            obscuredGeometry = Geometry.Combine(obscuredGeometry, tierGeometry, GeometryCombineMode.Union, null);

                    }

            // STEP 7: Add planes to canvas
                planes.AppendAllPlanesToDrawing(this);

            // STEP 8: Add dimensions to drawing
                if (this.Annotations != null)
                {
                    Annotations.AppendAllElementsToDrawing(this);    
                }

            // STEP 9: Resize Canvas to suit drawing
                DrawingCanvas.InvalidateMeasure();

            // DEBUG CODE:
            stopwatch.Stop();
            Debug.Unindent();
            Debug.Print("OrthographicDrawingController.BuildDrawing(): FINISHED (in {2}) - {0} planes in stack. {1} child elements in total added to canvas. {3} ModelPlanes in Building Model.", planes.PlaneCount, _drawingCanvas.Children.Count, stopwatch.Elapsed, _buildingViewModel.Count);
            Debug.Print("- - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - ");
        }



        public override Point ToDrawingPoint(ModelPoint modelPoint, out double modelDepth)
        {
            /* Origin in model is left end of shed centreline at ground 
             * height. (i.e. for front/rear views, origin will be at one 
             * end of the shed, and for end views, origin will be in the 
             * centre of the shed).
             */

            double oX = 0;  // X Offset
            double oY = 0;

            // Translate coordinates to scale offsets
            switch (DrawingViewDirection)
            {
                case ModelAxisDirection.Front:
                    oX = (double)modelPoint.X;
                    oY = (double)-modelPoint.Y;
                    modelDepth = modelPoint.Z;
                    break;

                case ModelAxisDirection.Rear:
                    oX = (double)-modelPoint.X;
                    oY = (double)-modelPoint.Y;
                    modelDepth = -modelPoint.Z;
                    break;

                case ModelAxisDirection.Left:
                    oX = (double)modelPoint.Z;
                    oY = (double)-modelPoint.Y;
                    modelDepth = -modelPoint.X;
                    break;

                case ModelAxisDirection.Right:
                    oX = (double)-modelPoint.Z;
                    oY = (double)-modelPoint.Y;
                    modelDepth = modelPoint.X;
                    break;

                case ModelAxisDirection.Top:
                    oX = (double)modelPoint.X;
                    oY = (double)modelPoint.Z;
                    modelDepth = modelPoint.Y;
                    break;

                case ModelAxisDirection.Bottom:
                    oX = (double)modelPoint.X;
                    oY = (double)-modelPoint.Z;
                    modelDepth = -modelPoint.Y;
                    break;

                default:
                    throw new Exception("Drawing direction not supported");

            }

            // RETURN: Point with scaled coordinates, offset by the origin point
            return new Point(
                this.DrawingOrigin.X + (oX * this.DrawingScalingFactor),
                this.DrawingOrigin.Y + (oY * this.DrawingScalingFactor)
                );
        }


        //public override Point ToDrawingCoordinate(double coord, ModelAxis axis, DrawingAxis drawingAxis)
        //{
        //    double oX = 0, oY = 0;
        //    double pX = 0, pY = 0, pZ = 0;

        //    switch (axis)
        //    {
        //        case ModelAxis.X:
        //            pX = coord;
        //            break;

        //        case ModelAxis.Y:
        //            pY = coord;
        //            break;

        //        case ModelAxis.Z:
        //            pZ = coord;
        //            break;
        //    }

        //    switch (DrawingViewDirection)
        //    {
        //        case ModelAxisDirection.Front:
        //            oX = pX;
        //            oY = -pY;
        //            break;

        //        case ModelAxisDirection.Rear:
        //            oX = -pX;
        //            oY = -pY;
        //            break;

        //        case ModelAxisDirection.Left:
        //            oX = pZ;
        //            oY = -pY;
        //            break;

        //        case ModelAxisDirection.Right:
        //            oX = -pZ;
        //            oY = -pY;
        //            break;

        //        case ModelAxisDirection.Top:
        //            oX = pX;
        //            oY = pZ;
        //            break;

        //        case ModelAxisDirection.Bottom:
        //            oX = pX;
        //            oY = -pZ;
        //            break;

        //        default:
        //            throw new Exception("Drawing direction not supported");

        //    }

        //    // RETURN: Point with scaled coordinates, offset by the origin point
        //    return new Point(
        //        DrawingOrigin.X + (oX * DrawingScalingFactor),
        //        DrawingOrigin.Y + (oY * DrawingScalingFactor)
        //        );
        //}

        public override ModelPoint ToModelPoint(Point Point, out bool IsXDeterminable, out bool IsYDeterminable, out bool IsZDeterminable)
        {
            double mX = 0;
            double mY = 0;
            double mZ = 0;
            IsXDeterminable = true;
            IsYDeterminable = true;
            IsZDeterminable = true;

            switch (DrawingViewDirection)
            {
                case ModelAxisDirection.Front:
                    mX = (Point.X - DrawingOrigin.X) / DrawingScalingFactor;
                    mY = -((Point.Y - DrawingOrigin.Y) / DrawingScalingFactor);
                    IsZDeterminable = false;
                    break;

                case ModelAxisDirection.Rear:
                    mX = -((Point.X - DrawingOrigin.X) / DrawingScalingFactor);
                    mY = -((Point.Y - DrawingOrigin.Y) / DrawingScalingFactor);
                    IsZDeterminable = false;
                    break;

                case ModelAxisDirection.Left:
                    mZ = (Point.X - DrawingOrigin.X) / DrawingScalingFactor;
                    mY = -((Point.Y - DrawingOrigin.Y) / DrawingScalingFactor);
                    IsXDeterminable = false;
                    break;

                case ModelAxisDirection.Right:
                    mZ = -((Point.X - DrawingOrigin.X) / DrawingScalingFactor);
                    mY = -((Point.Y - DrawingOrigin.Y) / DrawingScalingFactor);
                    IsXDeterminable = false;
                    break;

                case ModelAxisDirection.Top:
                    mX = (Point.X - DrawingOrigin.X) / DrawingScalingFactor;
                    mZ = (Point.Y - DrawingOrigin.Y) / DrawingScalingFactor;
                    IsYDeterminable = false;
                    break;

                case ModelAxisDirection.Bottom:
                    mX = (Point.X - DrawingOrigin.X) / DrawingScalingFactor;
                    mZ = -((Point.Y - DrawingOrigin.Y) / DrawingScalingFactor);
                    IsYDeterminable = false;
                    break;

                default:
                    throw new Exception("Drawing direction not supported");
            }

            return new ModelPoint(mX, mY, mZ);

        }


        public override void DrawPlane(Plane plane)
        {
            // STEP 1: Apply clipping geometry if we want to respect 
            //         planes in front and not "peek through" behind them.
                try
                {
                    if (this.DrawingMode != DrawingMode.Wireframe)
                        plane.ApplyClippingGeometry(this);                    
                }
                catch
                {
                    // TODO: Determine whether we should raise some sort of error here if anything goes wrong
                    return;
                }


            // STEP 2: Render the plane
                // TODO: Determine whether we should raise some sort of error here if anything goes wrong
                DrawingContext dc = null;
                try 
                {
                    // Open Drawing Context for render operation
                    dc = plane.RenderOpen();

                    // 2a) Determine whether to use solid colour fill or not
                        Brush fillBrush = this.GetPlaneFill(plane);

                    // 2b) Draw Plane
                        dc.DrawGeometry(fillBrush, null, plane.PlaneGeometry);

                    // 2c) Draw lines associated with plane
                        for (int i = 0; i < plane.GetLineCount(); i++)
                        {
                            dc.DrawGeometry(null, this.GetPlaneLinePen(plane, i), plane.GetLineGeometry(i));
                        }
                }
                finally {
                    if (dc != null) dc.Close();
                }
        }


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
                //System.Diagnostics.Debug.Print("[OrthographicDrawingController].CalculateDrawingBounds(): Getting Tiers Thickness ...");
                Thickness tiersThickness = this.AnnotationsTiersThickness;
                //System.Diagnostics.Debug.Print("[OrthographicDrawingController].CalculateDrawingBounds(): Got Tiers Thicknesses (Left={0}, Top={1}, Right={2}, Bottom={3}", new object[] { tiersThickness.Left, tiersThickness.Top, tiersThickness.Right, tiersThickness.Bottom });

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

            double requiredSize = 0;
            switch (DrawingViewDirection)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Top:
                case ModelAxisDirection.Bottom:
                    requiredSize = (_buildingViewModel.BoundsMaxPoint.X - _buildingViewModel.BoundsMinPoint.X);
                    break;

                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    requiredSize = (_buildingViewModel.BoundsMaxPoint.Z - _buildingViewModel.BoundsMinPoint.Z);
                    break;

                default:
                    throw new Exception("Drawing direction not supported");
            }

            return (availableSize / requiredSize);

        }

        public override Double GetMaxScalingFactorForHeight(double availableHeight)
        {
            Thickness tiersThickness = this.AnnotationsTiersThickness;

            double availableSize = availableHeight - (DrawingPadding.Top + tiersThickness.Top + DrawingPadding.Bottom + tiersThickness.Bottom);

            double requiredSize = 0;
            switch (DrawingViewDirection)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    requiredSize = (_buildingViewModel.BoundsMaxPoint.Y - _buildingViewModel.BoundsMinPoint.Y);
                    break;

                case ModelAxisDirection.Top:
                case ModelAxisDirection.Bottom:
                    requiredSize = (_buildingViewModel.BoundsMaxPoint.Z - _buildingViewModel.BoundsMinPoint.Z);
                    break;

                default:
                    throw new Exception("Drawing direction not supported");
            }

            return (availableSize / requiredSize);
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
            }

            if (_buildingViewModel == null || _buildingViewModel.Count == 0)
            {
                DrawingOrigin = ptOrigin;
                return;
            }

            // STEP 2: Calculate X Origin, based on view direction
            switch (this.DrawingViewDirection)
                {
                    case ModelAxisDirection.Left:
                        ptOrigin.X = -(_buildingViewModel.BoundsMinPoint.Z * DrawingScalingFactor);
                        break;

                    case ModelAxisDirection.Right:
                        ptOrigin.X = _buildingViewModel.BoundsMaxPoint.Z * DrawingScalingFactor;
                        break;

                    case ModelAxisDirection.Rear:
                        ptOrigin.X = (_buildingViewModel.BoundsMaxPoint.X * DrawingScalingFactor);
                        break;

                    case ModelAxisDirection.Front:
                    case ModelAxisDirection.Top:
                    case ModelAxisDirection.Bottom:
                        ptOrigin.X = -(_buildingViewModel.BoundsMinPoint.X * DrawingScalingFactor);
                        break;

                    default:
                        throw new Exception("View direction not supported");

                }

            // STEP 3: Set Y origin, (same for all elevations)
                switch (this.DrawingViewDirection)
                {
                    case ModelAxisDirection.Left:
                    case ModelAxisDirection.Right:
                    case ModelAxisDirection.Rear:
                    case ModelAxisDirection.Front:
                        ptOrigin.Y = _buildingViewModel.BoundsMaxPoint.Y * DrawingScalingFactor;

                        break;

                    case ModelAxisDirection.Top:
                        ptOrigin.Y = (_buildingViewModel.BoundsMinPoint.Z * -1) * DrawingScalingFactor;
                        break;

                    case ModelAxisDirection.Bottom:
                        //ptOrigin.Y = (_buildingViewModel.BoundsMaxPoint.Z - _buildingViewModel.BoundsMinPoint.Z) / 2 * DrawingScalingFactor;
                        //ptOrigin.Y = Math.Abs(_buildingViewModel.BoundsMaxPoint.Z) * DrawingScalingFactor;    // This is likely wrong - not sure why the Math.Abs is in here
                        ptOrigin.Y = _buildingViewModel.BoundsMaxPoint.Z * DrawingScalingFactor;
                        break;

                }

            // STEP 4: Adjust Origin Point to accomodate desired padding
                ptOrigin.X += DrawingPadding.Left;
                ptOrigin.Y += DrawingPadding.Top;

            // STEP 5: Adjust Origin Point to accomodate dimensions (if supplied)
                ptOrigin.X += this.AnnotationsTiersThickness.Left;
                ptOrigin.Y += this.AnnotationsTiersThickness.Top;

            // STEP 5: Store calculated origin
                DrawingOrigin = ptOrigin;
        }

        public override bool IsModelPlaneVisible(ModelPlane ModelPlane)
        {
            return ((ModelPlane.VisibleDirections & this.DrawingViewDirection) == this.DrawingViewDirection);
        }

        protected override void OnBuildingChange(Building previousBuilding, Building newBuilding)
        {
            // STEP 1: Perform common actions
                base.OnBuildingChange(previousBuilding, newBuilding);

            // STEP 2: Rebuild drawing model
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
                    (e.Serial.Value <= this.LastRefreshedSerial)
                    )
                {
                    //Debug.Print("OrthographicDrawingController.OnBuildingPropertyChanged(): ABORTING REFRESH!!! (Got old event. No need to redraw)");
                    return;
                }
                    

            // STEP 3: Rebuild drawing model and refresh drawing
                if (this.BuildingModelBuildInProgress)
                {
                    //Debug.Print("OrthographicDrawingController.BuildViewModel(): ABORTING DUE TO REENTRY");
                    return;
                }

                //Debug.Print("OrthographicDrawingController.OnBuildingPropertyChanged(): ---------- REFRESHING (Elevations) --------------------------------");

                // Invalidate building view model and annotations so that they will be rebuilt on call to refresh
                this.ClearBuildingViewModel();
                this.ClearAnnotations();

                // Call refresh to re-build building view model, drawing and dimensions. Refresh will 
                // also flag the current serial as the refresh time, preventing further refreshes.
                Refresh();

                //Debug.Print("OrthographicDrawingController.OnBuildingPropertyChanged(): -------------------- END REFRESH (Elevations) ---------------------");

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

        #endregion

    }
}
