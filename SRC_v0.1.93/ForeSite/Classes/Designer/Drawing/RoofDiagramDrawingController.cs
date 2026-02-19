using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;

namespace ForeSite.Designer.Drawing
{
    [Flags]
    public enum RoofPlaneId : int
    {
        NONE = 0,

        [Description("Front Main Roof")]
        FrontMain = 1,

        [Description("Rear Main Roof")]
        RearMain = 2,

        [Description("Front Awning Roof")]
        FrontAwning = 4,

        [Description("Rear Awning Roof")]
        RearAwning = 8,

        [Description("Complete Roof")]
        ALL = 15
    }


    public sealed class RoofDiagramDrawingController : OrthographicDrawingController
    {
        private const double C_ROOF_SHEET_BOUNDS_OFFSET = -2000;

        public static readonly string ActiveLayerName = "active";

        private RoofPlaneId _roofPlaneId;
        private GeometryType _geometryType;


        #region Constructors

        public RoofDiagramDrawingController()
        {
            this.DepthStackingOffset = 1.0;
            this.RoofPlaneExpodeOffset = 1000.0;

            this.RoofPlaneId = RoofPlaneId.ALL;
            this.GeometryType = GeometryType.AsConstructed;
            this.Identifier = "RoofDiagram";
            this.DrawingViewDirection = ModelAxisDirection.Top;
            this.DrawingMode = DrawingMode.LineDrawingWithShading;

            this.DrawingPadding = new Thickness(30, 120, 220, 120);

            DrawingLayer layer = new DrawingLayer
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

            this.KeyDimensioner = new RoofPlanesDiagramDimensioner(this);
        }

        #endregion // Constructors


        #region Public Properties

        public double DepthStackingOffset { get; set; }
        public double RoofPlaneExpodeOffset { get; set; }

        public RoofPlaneId RoofPlaneId
        {
            get { return _roofPlaneId; }
            set
            {
                if (_roofPlaneId == value)
                    return;

                _roofPlaneId = value;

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

        #endregion // Public Properties

        public double GetPurlinAxisIncrement(RoofPlaneId roofPlaneId)
        {
            switch (roofPlaneId)
            {
                case RoofPlaneId.FrontMain:
                case RoofPlaneId.FrontAwning:
                    return 1.0;

                case RoofPlaneId.RearMain:
                case RoofPlaneId.RearAwning:
                    return -1.0;

                default:
                    throw new ArgumentOutOfRangeException("roofPlaneId");
            }
        }

        public double GetPurlinOriginZCoordinate(RoofPlaneId roofPlaneId)
        {
            switch (roofPlaneId)
            {
                case RoofPlaneId.FrontMain:
                case RoofPlaneId.RearMain:
                    return (this.RoofPlaneExpodeOffset / 2.0) * this.GetPurlinAxisIncrement(roofPlaneId);

                case RoofPlaneId.FrontAwning:
                case RoofPlaneId.RearAwning:
                    var building = this.Environment.Building;
                    return ((this.RoofPlaneExpodeOffset * 1.5) + building.RafterLength) * this.GetPurlinAxisIncrement(roofPlaneId);

                default:
                    throw new ArgumentOutOfRangeException("roofPlaneId");
            }
        }


        protected override void OnBuildingPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Abort if change is not interesting
                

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

                //Debug.Print("RoofDiagramDrawingController.OnBuildingPropertyChanged(): ---------- REFRESHING ---------------------------------------------");

                // Invalidate building view model and annotations so that they will be rebuilt on call to refresh
                this.ClearBuildingViewModel();
                this.ClearAnnotations();

                // Call refresh to re-build building view model, drawing and dimensions. Refresh will 
                // also flag the current serial as the refresh time, preventing further refreshes.
                this.Refresh();

                //Debug.Print("RoofDiagramDrawingController.OnBuildingPropertyChanged(): ------------------------------ END REFRESH ------------------------");
        }




        //public override void Refresh(bool forceRefresh)
        //{
        //    // STEP 1: Call on inherited functionality
        //        base.Refresh(forceRefresh);

        //    // STEP 2: Determine zoom factor and drawing position
        //        if (this.RoofPlaneId != RoofPlaneId.NONE && this.BuildingViewModel != null)
        //        {
        //            this.DrawingViewDirection = this.WallSpan.WallFaceDirection;
        //            //this.GetMaxScalingFactor(new Size(this.DrawingCanvas.ActualWidth, this.DrawingCanvas.ActualHeight));
        //        }
        //}

        public bool IsRenderable
        {
            get
            {
                switch (this.RoofPlaneId)
                {
                    case RoofPlaneId.ALL:
                        // TODO: Check awning(s) renderable status
                        return this.Environment != null && this.Environment.Building != null && this.Environment.Building.IsRenderable;

                    case RoofPlaneId.FrontMain:
                    case RoofPlaneId.RearMain:
                        return this.Environment != null && this.Environment.Building != null && this.Environment.Building.IsRenderable;

                    case RoofPlaneId.FrontAwning:
                    case RoofPlaneId.RearAwning:
                        // TODO: Check awning(s) renderable status
                        return this.Environment != null && this.Environment.Building != null && this.Environment.Building.IsRenderable;

                    default:
                        return false;
                }
            }
        }


        protected override void BuildViewModel()
        {
            if (this.BuildingModelBuildInProgress)
                return;

            // FLAG Build in Progress
            this.BuildingModelBuildInProgress = true;

            ModelPlaneCollection result = new ModelPlaneCollection();
            DrawingLayer activeLayer = this.DrawingLayers[ActiveLayerName];

            if (this.IsRenderable)
            {
                var building = this.Environment != null ? this.Environment.Building : null;
                if (this.RoofPlaneId.HasFlag(RoofPlaneId.FrontMain))
                {
                    BuildViewModel_AppendModelPlanesForMainRoof(building, result, ModelAxisDirection.Front, activeLayer);
                }

                if (this.RoofPlaneId.HasFlag(RoofPlaneId.RearMain))
                {
                    BuildViewModel_AppendModelPlanesForMainRoof(building, result, ModelAxisDirection.Rear, activeLayer);
                }

                if (this.RoofPlaneId.HasFlag(RoofPlaneId.FrontAwning))
                {
                    BuildViewModel_AppendModelPlanesForAwningRoof(building, result, ModelAxisDirection.Front, activeLayer);
                }

                if (this.RoofPlaneId.HasFlag(RoofPlaneId.RearAwning))
                {
                    BuildViewModel_AppendModelPlanesForAwningRoof(building, result, ModelAxisDirection.Rear, activeLayer);
                }
            }


            this.BuildingViewModel = result;

            // FLAG Build Complete
            this.BuildingModelBuildInProgress = false;
        }


        private void BuildViewModel_AppendModelPlanesForAwningRoof(Building building, ModelPlaneCollection model, ModelAxisDirection direction, DrawingLayer layer)
        {
            // STEP 1: Determine building properties
                RoofPlaneId roofPlaneId;
                switch (direction)
                {
                    case ModelAxisDirection.Front:
                        roofPlaneId = RoofPlaneId.FrontAwning;
                        break;

                    case ModelAxisDirection.Rear:
                        roofPlaneId = RoofPlaneId.RearAwning;
                        break;

                    default:
                        throw new ArgumentOutOfRangeException("direction");
                }

                double directionMultiplier = (double)direction.GetAxisIncrement();
                double roofPlaneOriginZ = this.GetPurlinOriginZCoordinate(roofPlaneId);

                double rafterPlanRotation = (direction == ModelAxisDirection.Rear) ? 180 : 0;

                Color frameColor = Color.FromRgb(240, 240, 240);

                List<Awning> awnings = new List<Awning>(building.Awnings.Count);
                Awning currentAwning = null;

            // STEP 2: Append Rafters
            foreach (PortalFrame frame in building.Frames.GetValuesAs<PortalFrame>())
            {
                var awningFrame = frame.GetAwningFrame(direction);
                if (awningFrame == null)
                    continue;

                if (awningFrame.ParentAwning != currentAwning)
                {
                    currentAwning = awningFrame.ParentAwning;
                    awnings.Add(currentAwning);
                }

                double rafterLength = currentAwning.RafterLength;

                var rafterOrigin = new ModelPoint(
                    awningFrame.RafterCenterXCoordinate,
                    (-building.AwningRafterProfileDepth/2.0) - DepthStackingOffset,
                    roofPlaneOriginZ
                );

                var rafterPlanes = ModelShapes.BuildCSection(
                    component: frame,
                    drawingLayer: layer,
                    origin: rafterOrigin,
                    length: rafterLength,
                    profileDepth: building.AwningRafterProfileDepth,
                    profileBreadth: building.AwningRafterProfileBreadth,
                    profileLip: building.AwningRafterProfileLip,
                    fillColor: frameColor
                );

                ModelPlane.RotateOnAxis(rafterPlanes, rafterOrigin, ModelAxis.Y, rafterPlanRotation);

                model.Add(rafterPlanes);
            }

            // ABORT: If nothing further to do
            if (awnings.Count == 0)
                return;

            // STEP 3: Append Purlins
            var purlins = building.GetAwningPurlins(direction);
            if (purlins != null && purlins.Count > 0 && building.AwningPurlinMaterial != null)
            {
                double purlinOriginY = (-building.AwningPurlinMaterial.ProfileDepth / 2.0);

                foreach (var purlin in purlins)
                {
                    double purlinOriginZ = roofPlaneOriginZ + (purlin.PositionCenterOffset.Value * directionMultiplier);

                    for (int i = 0; i < purlin.Runs.Count; i++)
                    {
                        NumericRange run = purlin.Runs.GetValueAs<NumericRange>(i);
                        NumericBounds runValues = run.ToNumericBounds(0.5);
                        ModelPoint purlinOrigin = new ModelPoint(runValues.LowerValue, purlinOriginY, purlinOriginZ);
                        ModelPlane[] purlinPlanes = ModelShapes.BuildCSection(
                            component: building,
                            drawingLayer: layer,
                            origin: purlinOrigin,
                            length: runValues.Range,
                            profileDepth: building.AwningPurlinMaterial.ProfileDepth,
                            profileBreadth: building.AwningPurlinMaterial.ProfileBreadth,
                            profileLip: building.AwningPurlinMaterial.ProfileLip,
                            fillColor: frameColor
                        );
                        ModelPlane.RotateOnAxis(purlinPlanes, purlinOrigin, ModelAxis.Y, -90);

                        model.Add(purlinPlanes);
                    }
                }
            }

            // STEP 7: Append Roof Sheet
            WallSectionCollection awningRoofs = new WallSectionCollection(ModelAxis.X, roofPlaneOriginZ, direction);
            double roofPlaneOriginY = 1000 * DepthStackingOffset;
            foreach (Awning awning in awnings)
            {
                RoofPlaneInfo roofPlane = awning.GetRoofPlaneInfo(direction, WallBoundsType.Sheeting, GeometryType.AsConstructed);
                awningRoofs.Add(
                    new WallSection(
                        axis:ModelAxis.X, 

                        end1AxisCoordinate: roofPlane.EavePoint1.X,
                        end1LowerYCoordinate: roofPlaneOriginY - roofPlane.SheetingLength,
                        end1UpperYCoordinate: roofPlaneOriginY,

                        end2AxisCoordinate: roofPlane.EavePoint2.X,
                        end2LowerYCoordinate: roofPlaneOriginY - roofPlane.SheetingLength,
                        end2UpperYCoordinate: roofPlaneOriginY
                    )
                );
            }

            // Rib lines only shown in interactive views
            //bool includeProfileLines = this.DrawingOutputMode == DrawingOutputMode.OutputModeInteractive;
            //double panWidth = (includeProfileLines) ? building.RoofSheetingProfile.PanWidth : 0.0;
            //double ribWidth = (includeProfileLines) ? building.RoofSheetingProfile.RibWidth : 0.0;
            //ModelPlaneCollection roofSheetPlanes = awningRoofs.GetModelPlanes(this.DrawingLayers[DrawingLayer.BuildingLayerName], panWidth, ribWidth, planeComponent: building, sheetFinish: building.RoofSheetingFinish);

            ModelPlaneCollection roofSheetPlanes = awningRoofs.GetModelPlanes(
                layer:this.DrawingLayers[DrawingLayer.BuildingLayerName], 
                sheetProfilePanWidth: 0.0, 
                sheetProfileRibWidth:0.0, 
                planeComponent: building, 
                sheetFinish: building.RoofSheetingFinish
            );

            ModelPlane.RotateOnAxis(roofSheetPlanes, new ModelPoint(0.0, roofPlaneOriginY, roofPlaneOriginZ), ModelAxis.X, 90 * directionMultiplier);
            foreach (ModelPlane modelPlane in roofSheetPlanes)
            {
                modelPlane.ShadedIntensity = 0.1;
                modelPlane.ObscuresPlanesBehind = false;
            }

            // Move roof planes down below framing
            ModelPlane.Move(roofSheetPlanes, 0, C_ROOF_SHEET_BOUNDS_OFFSET, 0);


            model.Add(roofSheetPlanes);
        }



        private void BuildViewModel_AppendModelPlanesForMainRoof(Building building, ModelPlaneCollection model, ModelAxisDirection direction, DrawingLayer layer)
        {
            // STEP 1: Determine rafter properties
                RoofPlaneId roofPlaneId;
                switch (direction)
                {
                    case ModelAxisDirection.Front:
                        roofPlaneId = RoofPlaneId.FrontMain;
                        break;

                    case ModelAxisDirection.Rear:
                        roofPlaneId = RoofPlaneId.RearMain;
                        break;

                    default:
                        throw new ArgumentOutOfRangeException("direction");
                }

                double rafterLength = building.RafterLength;
                double purlinsOriginZ = this.GetPurlinOriginZCoordinate(roofPlaneId);
                double rafterRearZ = (direction == ModelAxisDirection.Front)
                    ? purlinsOriginZ
                    : purlinsOriginZ - rafterLength;

                // Project column width onto angled plane
                double columnZ = Math.Cos(building.RoofPitchRadians) * building.ColumnMaterial.ProfileDepth;

                // Project Eave purlin width onto angled plane
                double eavePurlinCenterZOffset = Math.Cos(building.RoofPitchRadians) * building.EavePurlinMaterial.ProfileBreadth / 2.0;
                double eavePurlinCenterZOffsetYCenter = Math.Sin(building.RoofPitchRadians) * building.EavePurlinMaterial.ProfileDepth / 2.0;       // additional distance on inclined Z axis to account for "depth" of member

                // Project Raking Beam width onto angled plane
                double rakingBeamCenterZOffset = Math.Cos(building.RoofPitchRadians) * (building.EavePurlinMaterial.ProfileBreadth - (building.RakingBeamMaterial.ProfileBreadth / 2.0));
                double rakingBeamCenterZOffsetYCenter = Math.Sin(building.RoofPitchRadians) * building.RakingBeamMaterial.ProfileDepth / 2.0;       // additional distance on inclined Z axis to account for "depth" of member

                double directionMultiplier   = (double) direction.GetAxisIncrement();
                //double purlinsOriginZ = (RoofPlaneExpodeOffset / 2.0) * directionMultiplier;

                Color frameColor = Color.FromRgb(240, 240, 240);

            // STEP 2: Append Rafters
                //double rafterProfileB = building.RafterProfileBreadth;
                foreach (PortalFrame frame in building.Frames.GetValuesAs<PortalFrame>())
                {
                    model.Add(
                        ModelShapes.BuildCSection(
                            component: frame,
                            drawingLayer: layer,
                            origin: new ModelPoint(
                                frame.CenterXCoordinate,
                                (-building.RafterProfileDepth / 2.0) - DepthStackingOffset,
                                rafterRearZ
                                ), 
                            length:rafterLength, 
                            profileDepth:building.RafterProfileDepth, 
                            profileBreadth:building.RafterProfileBreadth, 
                            profileLip:building.RafterProfileLip, 
                            fillColor: frameColor
                        )
                    );
                }

            // STEP 3: Append Purlins
                double purlinMinZ = double.NaN;
                double purlinMaxZ = double.NaN;

                var purlins = building.FrontMainRoofPurlins;
                double purlinY = (building.PurlinDepth / 2.0);
                for (int index = 0; index < purlins.Count; index++)
                {
                    // Get current purlin
                    var purlin = purlins[index];
                    double purlinZ = purlinsOriginZ + (purlin.PositionCenterOffset.Value*directionMultiplier);

                    // Establish first and last purlin Z position
                    if (index == 0)
                    {
                        purlinMinZ = purlinZ;
                    }

                    if (purlin.Runs.Count < 1)
                        continue;

                    purlinMaxZ = purlinZ;

                    // Add TopHat runs for each purlin overlap
                    double hMin = purlin.Runs.GetValueAs<NumericRange>(0).ToNumericBounds(0.5).LowerValue;
                    double hMax = purlin.Runs.GetValueAs<NumericRange>(purlin.Runs.Count - 1).ToNumericBounds(0.5).UpperValue;

                    var purlinOverallY = purlinY - (building.PurlinDepth/2.0) - DepthStackingOffset;

                    ModelRect purlinOverallRect = new ModelRect(
                        new ModelPoint(hMin, purlinOverallY, purlinZ - (building.PurlinBreadth / 2.0)),
                        new ModelPoint(hMax, purlinOverallY, purlinZ + (building.PurlinBreadth / 2.0))
                        );

                    var purlinOverallPlane = purlinOverallRect.GetModelPlane(building, layer, ModelAxisIncrement.Up, ModelPlaneVisibility.SingleSided, 
                        obscuresPlanesBehind: true, 
                        fillColor: frameColor, 
                        outlineStyle: DrawingLineStyle.NONE
                    );
                    model.Add(purlinOverallPlane);

                    for (int i = 0; i < purlin.Runs.Count; i++)
                    {
                        NumericRange run = purlin.Runs.GetValueAs<NumericRange>(i);
                        NumericBounds runValues = run.ToNumericBounds(0.5);

                        ModelPoint origin = new ModelPoint(
                            runValues.LowerValue,
                            purlinY + (i * purlinY * 2) + DepthStackingOffset,
                            purlinZ
                            );

                        ModelPlane[] purlinPlanes = ModelShapes.BuildTopHatSection(
                            component: building,
                            drawingLayer: layer,
                            origin: origin,
                            length: runValues.Range,
                            profile: building.PurlinMaterial,
                            fillColor: frameColor
                            );
                        ModelPlane.RotateOnAxis(purlinPlanes, origin, ModelAxis.Y, -90);
                        ModelPlane.RotateOnAxis(purlinPlanes, origin, ModelAxis.X, 90);

                        //foreach (var purlinPlane in purlinPlanes)
                        //{
                        //    purlinPlane.ShadedIntensity = 0.25;
                        //    purlinPlane.ObscuresPlanesBehind = false;
                        //}

                        model.Add(purlinPlanes);
                    }
                }

            // STEP 4: Append Eave Purlin
                if (building.EavePurlinMaterial != null)
                {
                    double eavePurlinZ = (Math.Abs(purlinsOriginZ) + rafterLength + columnZ + eavePurlinCenterZOffset + eavePurlinCenterZOffsetYCenter) * directionMultiplier;
                    //double eavePurlinY = -building.EavePurlinMaterial.ProfileDepth / 2.0;
                    double eavePurlinY = -(Math.Cos(building.RoofPitchRadians) * building.EavePurlinMaterial.ProfileDepth / 2.0);

                    var eavePurlinPlanes = building.GetEavePurlinModelPlanes(direction, layer, originOverride: new ModelPoint(0.0, eavePurlinY, eavePurlinZ));
                    ModelPlane.RotateOnAxis(
                        eavePurlinPlanes,
                        new ModelPoint(0.0, eavePurlinY, eavePurlinZ),
                        ModelAxis.X, 
                        building.RoofPitchDegrees * directionMultiplier
                        );

                    model.Add(eavePurlinPlanes);
                }
                
            // STEP 5: Append K-Brace
                if (!double.IsNaN(purlinMinZ) && !double.IsNaN(purlinMaxZ))
                {
                    for (int i = 1; i < building.Frames.Count; i++)
                    {
                        var portalFrame = building.Frames.GetValueAs<PortalFrame>(i);
                        if (portalFrame == null || !portalFrame.IsKBraceFitted)
                            continue;

                        var leftFrame = portalFrame.LeftNeighbourFrame;
                        if (leftFrame == null)
                            continue;

                        // Establish left and right coordinates
                        var leftX = leftFrame.RightXCoordinate + (building.GirtBreadth / 2.0);
                        var rightX = portalFrame.LeftXCoordinate - (building.GirtBreadth / 2.0);

                        // Establish angle of rotation
                        var zOffset = Math.Abs(purlinMaxZ - purlinMinZ);
                        var xOffset = rightX - leftX;
                        
                        var braceLength = Math.Sqrt(Math.Pow(zOffset, 2) + Math.Pow(xOffset, 2));

                        // Determine origin point

                        bool isReversed = (i % 2) != 0;

                        var origin = (direction == ModelAxisDirection.Front)
                                         ? (isReversed)
                                            ? new ModelPoint(rightX, -(building.GirtDepth / 2.0) - DepthStackingOffset, purlinMinZ)
                                            : new ModelPoint(leftX, -(building.GirtDepth / 2.0) - DepthStackingOffset, purlinMinZ)
                                         : (isReversed)
                                            ? new ModelPoint(leftX, -(building.GirtDepth / 2.0) - DepthStackingOffset, purlinMaxZ)
                                            : new ModelPoint(rightX, -(building.GirtDepth / 2.0) - DepthStackingOffset, purlinMaxZ);

                        var rotationAngle = 
                            (direction == ModelAxisDirection.Front && !isReversed)
                            || (direction == ModelAxisDirection.Rear && isReversed)
                            ? -Math.Atan2(xOffset, zOffset)
                            : Math.Atan2(xOffset, zOffset);

                        //var origin = (direction == ModelAxisDirection.Front)
                        //                 ? new ModelPoint(leftX, -(building.GirtDepth / 2.0) - C_Y_STACK_OFFSET, purlinMinZ)
                        //                 : new ModelPoint(rightX, -(building.GirtDepth / 2.0) - C_Y_STACK_OFFSET, purlinMaxZ);

                        //var rotationAngle = (direction == ModelAxisDirection.Front)
                        //    ? -Math.Atan2(xOffset, zOffset)
                        //    : Math.Atan2(xOffset, zOffset);


                        var bracePlanes = ModelShapes.BuildTopHatSection(building, layer, origin, braceLength, building.GirtMaterial, frameColor);
                        ModelPlane.RotateOnAxis(bracePlanes, origin, ModelAxis.Z, 90);
                        ModelPlane.RotateOnAxisByRadians(bracePlanes, origin, ModelAxis.Y, rotationAngle);

                        model.Add(bracePlanes);
                    }                    
                }

            // STEP 6: Append raking beams
                for (int i = 1; i < building.Frames.Count; i++)
                {
                    var portalFrame = building.Frames.GetValueAs<PortalFrame>(i);
                    var rakingBeam = portalFrame.GetSupport(direction) as RakingBeam;

                    if (rakingBeam == null)
                        continue;

                    ModelPoint rakingBeamOrigin = new ModelPoint(
                        rakingBeam.SupportLeftXCoordinate, 
                        -(Math.Cos(building.RoofPitchRadians) * (building.RakingBeamMaterial.ProfileDepth / 2.0)),
                        (Math.Abs(purlinsOriginZ) + rafterLength + columnZ + rakingBeamCenterZOffset + rakingBeamCenterZOffsetYCenter) * directionMultiplier
                    );

                    ModelPoint rakingBeamRotationOrigin = new ModelPoint(0.0, 0.0, (Math.Abs(purlinsOriginZ) + rafterLength) * directionMultiplier);


                    var rakingBeamPlanes = ModelShapes.BuildCSection(building, layer, rakingBeamOrigin, rakingBeam.SupportRightXCoordinate - rakingBeam.SupportLeftXCoordinate, building.RakingBeamMaterial.ProfileDepth, building.RakingBeamMaterial.ProfileBreadth, building.RakingBeamMaterial.ProfileLip, frameColor);
                    ModelPlane.RotateOnAxis(
                        rakingBeamPlanes,
                        rakingBeamOrigin,
                        ModelAxis.Y,
                        -90
                    );

                    if (direction == ModelAxisDirection.Rear)
                    {
                        ModelPlane.RotateOnAxis(
                            rakingBeamPlanes,
                            rakingBeamOrigin,
                            ModelAxis.X,
                            180
                        );
                    }


                    ModelPlane.RotateOnAxis(
                        rakingBeamPlanes,
                        rakingBeamOrigin,
                        ModelAxis.X,
                        building.RoofPitchDegrees * directionMultiplier
                        );

                    model.Add(rakingBeamPlanes);

                }

            // STEP 7: Append Roof Sheet
            RoofPlaneInfo roofPlane = building.GetRoofPlaneInfo(direction, WallBoundsType.Sheeting, GeometryType.AsConstructed);
            double sheetZOrigin = (RoofPlaneExpodeOffset / 2.0) * directionMultiplier;
            double sheetYOrigin = 1000 * DepthStackingOffset;

            var roofSheetCollection = new WallSectionCollection(ModelAxis.X, sheetZOrigin, direction)
                                          {
                                              new WallSection(
                                                  axis:ModelAxis.X, 

                                                  end1AxisCoordinate:0.0, 
                                                  end1LowerYCoordinate:sheetYOrigin -roofPlane.SheetingLength,
                                                  end1UpperYCoordinate:sheetYOrigin,

                                                  end2AxisCoordinate:building.Length, 
                                                  end2LowerYCoordinate:sheetYOrigin -roofPlane.SheetingLength,
                                                  end2UpperYCoordinate:sheetYOrigin
                                                )
                                          };

            bool includeProfileLines = this.DrawingOutputMode == DrawingOutputMode.OutputModeInteractive;
            double panWidth = (includeProfileLines) ? roofPlane.SheetingProfile.PanWidth : 0.0;
            double ribWidth = (includeProfileLines) ? roofPlane.SheetingProfile.RibWidth : 0.0;

            ModelPlaneCollection roofSheetPlanes = roofSheetCollection.GetModelPlanes(this.DrawingLayers[DrawingLayer.BuildingLayerName], panWidth, ribWidth, planeComponent: building, sheetFinish: building.RoofSheetingFinish);
            ModelPlane.RotateOnAxis(roofSheetPlanes, new ModelPoint(0.0, sheetYOrigin, sheetZOrigin), ModelAxis.X, 90 * directionMultiplier);
            foreach (var modelPlane in roofSheetPlanes)
            {
                modelPlane.ShadedIntensity = 0.1;
                modelPlane.ObscuresPlanesBehind = false;
            }

            // Move roof planes down below framing
            ModelPlane.Move(roofSheetPlanes, 0, C_ROOF_SHEET_BOUNDS_OFFSET, 0);

            model.Add(roofSheetPlanes);
        }

    }
}