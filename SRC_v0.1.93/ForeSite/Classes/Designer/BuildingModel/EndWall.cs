using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;

using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.ViewModel;

using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
    public class EndWall : Wall
    {
        private PortalFrame _portalFrame;

        #region Constructors

        /// <summary>
        /// Instantiate a new instance of this Entity type, using the default Entity class (if no other class 
        /// is specified within the args argument)
        /// </summary>
        /// <param name="environment">
        /// Reference to the environment that will contain the entity instance
        /// </param>
        /// <param name="args">
        /// Optional entity initialisation args. This can be used to initialise an 
        /// existing object from storage, or specify whether a new object should be virtual. The 
        /// CMF class associated with the entity can also be overriden using the .Class property.
        /// </param>
        public EndWall(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }


        /// <summary>
        /// Constructor for use by sub-classes. Sub-classes must specify a 
        /// default domain and CMF Entity Class name for use if no class is 
        /// specified (via the args) by the caller.
        /// </summary>
        /// <param name="environment">Environment to instantiate the new Entity within</param>
        /// <param name="defaultDomainId">Domain element of the class name, for use if no other class is named in the InitArgs (or they are absent)</param>
        /// <param name="defaultClassName">Name element of the class name, for use if no other class is named in the InitArgs (or they are absent)</param>
        /// <param name="args">Optional EntityInitArgs containing specific initialisation instructions</param>
        protected EndWall(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors



        #region Virtual Property

        public override WallAlignment WallAlignment //VIRTUAL PROPERTY
        {
            get
            {
                if (PortalFrame == null)        //TODO or return a NONE type?
                    throw new Exception("Wall Not initialised yet");

                return PortalFrame.WallAlignment;
            }

            set
            {
                if (PortalFrame == null)
                    throw new Exception("Wall Not initialised yet");

                PortalFrame.WallAlignment = value;
            }
        }

        #endregion




        #region Derived Properties

        public override Gridline AxisGridline
        {
            get { return End1WallCorner != null? End1WallCorner.GridlineX : null; }
        }

        public override Gridline End1Gridline
        {
            get { return End1WallCorner != null? End1WallCorner.GridlineZ : null; }
        }

        public override Gridline End2Gridline
        {
            get { return End2WallCorner != null? End2WallCorner.GridlineZ : null; }
        }

        public PortalFrame PortalFrame
        {
            get
            {
                if (_portalFrame == null)
                    _refreshPortalFrame();
                
                return _portalFrame;
            }
            private set
            {
                if (_portalFrame == value) return;

                if (_portalFrame != null)
                    _portalFrame.EntityPropertyChanged -= _handlePortalFramePropertyChanged;

                _portalFrame = value;

                if (_portalFrame != null)
                    _portalFrame.EntityPropertyChanged += _handlePortalFramePropertyChanged;
            }
        }

        public override string TitlePrefix
        {
            get { return "EndWall Section"; }
        }

        public override ModelAxis Axis
        {
            get { return ModelAxis.Z; }
        }

        public override double End1HCoordinate
        {
            get { return DoGetEndHCoordinate(this.End1WallCorner, ModelAxisDirection.Rear); }
        }

        public override double End2HCoordinate
        {
            get { return DoGetEndHCoordinate(this.End2WallCorner, ModelAxisDirection.Front); }
        }

        private double DoGetEndHCoordinate(WallCorner endWallCorner, ModelAxisDirection direction)
        {
            if (endWallCorner != null)
            {
                if (endWallCorner.Support != null)
                {
                    return endWallCorner.Support.GetBoundingCoordinate(direction);
                }

                if (endWallCorner.GridlineZ != null)
                {
                    return endWallCorner.GridlineZ.Coordinate;
                }
            }

            return double.NaN;
        }

        public override double InnerCoordinate
        {
            get
            {
                switch (WallFaceDirection)
                {
                    case ModelAxisDirection.Left:
                    {
                        return WallAlignment == WallAlignment.Outside
                                   ? PortalFrame.LeftXCoordinate
                                   : PortalFrame.LeftXCoordinate + Building.WallThickness;
                    }

                    case ModelAxisDirection.Right:
                    {
                        return WallAlignment == WallAlignment.Outside
                                   ? PortalFrame.RightXCoordinate
                                   : PortalFrame.RightXCoordinate - Building.WallThickness;
                    }

                    default:
                        throw new Exception("EndWall Wall Face Direction is Invalid! Should be either Left or Right");
                }
            }
        }

        public override double OuterCoordinate
        {
            get
            {
                switch (WallFaceDirection)
                {
                    case ModelAxisDirection.Left:
                        return InnerCoordinate - Building.WallThickness;

                    case ModelAxisDirection.Right:
                        return InnerCoordinate + Building.WallThickness;

                    default:
                        throw new Exception("EndWall Wall Face Direction is Invalid! Should be either Left or Right");
                }
            }
        }

        public override double SheetingOuterCoordinate
        {
            get
            {
                switch (WallFaceDirection)
                {
                    case ModelAxisDirection.Left:
                        return OuterCoordinate - Building.WallSheetingProfileRibDepth;

                    case ModelAxisDirection.Right:
                        return OuterCoordinate + Building.WallSheetingProfileRibDepth;

                    default:
                        throw new Exception("WallFaceDirection is Invalid! Should be either Front or Rear");
                }
            }
        }


        public bool IsExtendedToRearAwningEdge
        {
            get
            {
                var endZGridline = this.End1WallCorner != null ? this.End1WallCorner.GridlineZ : null;
                if (endZGridline == null) return false;

                var awningFrame = this.PortalFrame.GetAwningFrame(ModelAxisDirection.Rear);
                return (awningFrame != null) && (awningFrame.EaveZGridline.Index == endZGridline.Index);
            }
        }

        public bool IsExtendedToRearAwning
        {
            get
            {
                var zGridline = this.End1WallCorner.GridlineZ;
                return zGridline.Index < this.Building.GridlineRear.Index;
            }
        }
        /// <summary>
        /// Returns TRUE if the wall is contained wholy within the front awning (and does not 
        /// extend into the main building)
        /// </summary>
        public bool IsContainedWithinRearAwning
        {
            get
            {
                var zGridline = this.End2WallCorner.GridlineZ;
                return this.IsExtendedToRearAwning && zGridline.Index <= this.Building.GridlineRear.Index;
            }
        }


        public bool IsExtendedToFrontAwningEdge
        {
            get
            {
                var endZGridline = this.End2WallCorner != null ? this.End2WallCorner.GridlineZ : null;
                if (endZGridline == null) return false;

                var awningFrame = this.PortalFrame.GetAwningFrame(ModelAxisDirection.Front);
                return (awningFrame != null) && (awningFrame.EaveZGridline.Index == endZGridline.Index);
            }
        }

        /// <summary>
        /// Returns TRUE if the front corner of the wall is located in the front awning
        /// </summary>
        public bool IsExtendedToFrontAwning
        {
            get
            {
                var zGridline = this.End2WallCorner.GridlineZ;
                return zGridline.Index > this.Building.GridlineFront.Index;
            }
        }

        /// <summary>
        /// Returns TRUE if the wall is contained wholy within the front awning (and does not 
        /// extend into the main building)
        /// </summary>
        public bool IsContainedWithinFrontAwning
        {
            get
            {
                var zGridline = this.End1WallCorner.GridlineZ;
                return this.IsExtendedToFrontAwning && zGridline.Index >= this.Building.GridlineFront.Index;
            }
        }

        #endregion


        private void _handlePortalFramePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Entity != this.PortalFrame) 
                return;

            if (e.Property.Name == PortalFrame.EntityType.PROPNAME_WallAlignment)
            {
                var property = this.Class.GetProperty(Wall.EntityType.PROPNAME_WallAlignment);
                var eNative = (SimplePropertyChangedArgs) e;
                OnEntityPropertyChanged(
                    new SimplePropertyChangedArgs(
                        this,
                        property,
                        new SimplePropertyValue(this, property, eNative.PreviousValue.Value),
                        new SimplePropertyValue(this, property, eNative.NewValue.Value),
                        EntityPropertyChangeType.ItemValueChanged,
                        e.Flags
                    )
                );                  
            }
        }

        private void _refreshPortalFrame()
        {
            if (!IsWallInitialized)
                return;

            if (End1WallCorner.PortalFrame != End2WallCorner.PortalFrame) //In-between wall grapple movements between portal frames?
                return;

            PortalFrame = End1WallCorner.PortalFrame;
        }

        protected override void OnComponentAdded(Building building)
        {
            this._refreshPortalFrame(); //Must be done before the next step as it relies on valid reference to Portal Frame
            base.OnComponentAdded(building);
        }

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            if (e.Property != null && !this.IsReading)
            {
                switch(e.Property.Name)
                {
                    case Wall.EntityType.PROPNAME_End1Corner:
                    case Wall.EntityType.PROPNAME_End2Corner:
                        _refreshPortalFrame();
                        break;

                    case EntityType.PROPNAME_TopProfileOffset:
                        if (!this.IsReading)
                        {
                            this.InvalidateCachedData();
                        }
                        break;
                }
            }

            base.OnEntityPropertyChanged(e);
        }

        protected override void OnWallCornerPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (sender != e.Entity) return;     // Event that has bubbled up
            if ((this.IsReading) || (e.Entity == null) || e.Entity.IsReading) return;
            if (sender != this.End1WallCorner && sender != this.End2WallCorner) return;

            switch (e.Property.Name)
            {
                case WallCorner.EntityType.PROPNAME_GridlineX:
                    {
                        _refreshPortalFrame();

                        var property = this.Class.GetProperty(EntityType.PROPNAME_AxisGridline);
                        OnEntityPropertyChanged(
                            new SimplePropertyChangedArgs(
                                this,
                                property,
                                new SimplePropertyValue(this, property,
                                                        ((SimplePropertyChangedArgs) e).PreviousValue),
                                new SimplePropertyValue(this, property, ((SimplePropertyChangedArgs) e).NewValue),
                                EntityPropertyChangeType.ItemValueChanged,
                                e.Flags
                                )
                            );
                    }
                    break;

                case WallCorner.EntityType.PROPNAME_GridlineZ:
                    if(sender == this.End1WallCorner)
                    {
                        var property = this.Class.GetProperty(EntityType.PROPNAME_End1Gridline);
                        OnEntityPropertyChanged(
                            new SimplePropertyChangedArgs(
                                this,
                                property,
                                new SimplePropertyValue(this, property, ((SimplePropertyChangedArgs)e).PreviousValue),
                                new SimplePropertyValue(this, property, ((SimplePropertyChangedArgs)e).NewValue),
                                EntityPropertyChangeType.ItemValueChanged,
                                e.Flags
                            )
                        );
                    }
                    else
                    {
                        var property = this.Class.GetProperty(EntityType.PROPNAME_End2Gridline);
                        OnEntityPropertyChanged(
                            new SimplePropertyChangedArgs(
                                this,
                                property,
                                new SimplePropertyValue(this, property, ((SimplePropertyChangedArgs)e).PreviousValue),
                                new SimplePropertyValue(this, property, ((SimplePropertyChangedArgs)e).NewValue),
                                EntityPropertyChangeType.ItemValueChanged,
                                e.Flags
                            )
                        );
                    }
                    break;

            }

            base.OnWallCornerPropertyChanged(sender, e);
        }



        #region Wall Implementation

        protected override List<IWallParentStructure> GetParentStructures()
        {
            var portalFrame = this.PortalFrame;
            if (portalFrame == null)
                return null;

            var result = new List<IWallParentStructure>();

            // NOTE: End1 will always be at the "smaller" end of the Z axis (the rear-most end), while End2 
            //       will always be at the "front" end of the wall.

            // STEP 1: Test for end in rear awning
            if (this.End1Gridline.Index < this.Building.GridlineRear.Index)
            {
                if ((portalFrame.RearAwningFrame != null) && (portalFrame.RearAwningFrame.ParentAwning != null))
                    result.Add(portalFrame.RearAwningFrame.ParentAwning);
            }

            // STEP 2: Test for end(s) in main shed, or passing through main building
            if (End1Gridline.Index <= this.Building.GridlineFront.Index &&
                    End2Gridline.Index >= this.Building.GridlineRear.Index
                )
            {
                // This will test true if the wall exists entirely in the main shed, or has one end 
                // "sticking into" the main shed
                result.Add(this.Building);
            }

            // STEP 3: Test for end in front awning
            if (this.End2Gridline.Index > this.Building.GridlineFront.Index)
            {
                if ((portalFrame.FrontAwningFrame != null) && (portalFrame.FrontAwningFrame.ParentAwning != null))
                    result.Add(portalFrame.FrontAwningFrame.ParentAwning);
            }


            return result;
        }

        public override bool IsUserRelocatable
        {
            get { return true; }
        }

        public override bool IsSplittable
        {
            get { return true; }
        }

        #endregion // Wall Implementation



        #region Dimensioning Methods

        public override string[] GetAvailableDimensionNames()
        {
            return new string[] { "Length", "OffsetFront", "OffsetRear", "OffsetLeft", "OffsetRight" };
        }

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            GridDimension dimGrid;
            switch (name.ToLower())
            {
                case "offsetfront":
                    {
                        Gridline frontMost = Building.Grid.GridlinesZ[Building.Grid.GridlinesZ.Count - 1] as Gridline;
                        dimGrid = Building.Grid.GetDimensionInstance(End2Gridline, frontMost, DimensionEndType.Movable, DimensionEndType.Fixed, controller);
                        dimGrid.SizingMode = DimensionSizingMode.FullyFlexible;
                        dimGrid.LengthDistribution = 1.0;

                        return dimGrid;
                    }


                case "offsetrear":
                    {
                        Gridline rearMost = Building.Grid.GridlinesZ[0] as Gridline;
                        dimGrid = Building.Grid.GetDimensionInstance(rearMost, End1Gridline, DimensionEndType.Fixed, DimensionEndType.Movable, controller);
                        dimGrid.SizingMode = DimensionSizingMode.FullyFlexible;
                        dimGrid.LengthDistribution = 0.0;

                        return dimGrid;
                    }

                default:
                    return base.GetDimensionInstance(name, controller);
            }
        }

        public override string[] GetLinkedDimensionIds(string name)
        {
            return base.GetLinkedDimensionIds(name);
        }


        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            dimensioner.DimensionEndWall(this, e);
        }

        //private double FindDimSetterFrontZClamp()
        //{
        //    double zClamp;
        //    if (PortalFrame.FrontAwningFrame != null)
        //        zClamp = PortalFrame.FrontAwningFrame.ParentAwning.OuterZCoordinate - Building.GirtHeight;
        //    else
        //        zClamp = Building.FrontZCoordinate - Building.GirtHeight;

        //    foreach (Wall wall in Building.Walls.GetValuesEntitiesAs<Wall>())
        //    {
        //        if (wall is EndWall && ((EndWall)wall).PortalFrame == this.PortalFrame)
        //        {
        //            if (Math.Round(wall.End1Coordinate, 2) >= Math.Round(this.End2Coordinate, 2) &&
        //                Math.Round(wall.End1Coordinate, 2) < Math.Round(zClamp, 2))
        //                zClamp = wall.End1Coordinate;
        //        }
        //    }

        //    return zClamp;
        //}

        //private double FindDimSetterRearZClamp()
        //{
        //    double zClamp;
        //    if (PortalFrame.RearAwningFrame != null)
        //        zClamp = PortalFrame.RearAwningFrame.ParentAwning.OuterZCoordinate - Building.GirtHeight;
        //    else
        //        zClamp = Building.RearZCoordinate + Building.GirtHeight;

        //    foreach (Wall wall in Building.Walls.GetValuesEntitiesAs<Wall>())
        //    {
        //        if (wall is EndWall && ((EndWall)wall).PortalFrame == this.PortalFrame)
        //        {
        //            if (Math.Round(wall.End2Coordinate, 2) <= Math.Round(this.End1Coordinate, 2) &&
        //                Math.Round(wall.End2Coordinate, 2) > Math.Round(zClamp, 2))
        //                zClamp = wall.End2Coordinate;
        //        }
        //    }

        //    return zClamp;
        //}


        //private int FindMinPossibleIndexForAwningBoundary(double coordToTest, ModelAxisDirection direction)
        //{
        //    if (coordToTest < Building.RearZCoordinate || coordToTest > Building.FrontZCoordinate) //Check in the awnings for boundary
        //    {
        //        Awning awningContainingEnd = GetAwningEndIsIn(coordToTest);
        //        if (awningContainingEnd == null)
        //            throw new Exception("Can not find valid Awning for Endwall.");

        //        Awning awningToTest = awningContainingEnd;
        //        int minPossibleFrameIndexForEndBoundary = awningToTest.LeftFrameIndex;

        //        while (awningToTest.GetNeighbourAwningLeft() != null)
        //        {
        //            bool awningCanAccomondateWallEnd = false;
        //            if(direction == ModelAxisDirection.Rear)
        //                awningCanAccomondateWallEnd = awningToTest.GetNeighbourAwningLeft().RearZCoordinate <= coordToTest;
        //            else if(direction == ModelAxisDirection.Front)
        //                awningCanAccomondateWallEnd = awningToTest.GetNeighbourAwningLeft().FrontZCoordinate >= coordToTest;
        //            else
        //                throw new Exception("Invalid direction. Front or Rear only.");

        //            if (!awningCanAccomondateWallEnd)
        //                break;

        //            awningToTest = awningToTest.GetNeighbourAwningLeft();
        //            minPossibleFrameIndexForEndBoundary = awningToTest.LeftFrameIndex;
        //        }
        //        return minPossibleFrameIndexForEndBoundary;
        //    }
        //    else
        //        return 0;
        //}

        //private int FindMaxPossibleIndexForAwningBoundary(double coordToTest, ModelAxisDirection direction)
        //{
        //    if (coordToTest < Building.RearZCoordinate || coordToTest > Building.FrontZCoordinate) //Check in the awnings for boundary
        //    {
        //        Awning awningContainingEnd = GetAwningEndIsIn(coordToTest);
        //        if (awningContainingEnd == null)
        //            throw new Exception("Can not find valid Awning for Endwall.");

        //        Awning awningToTest = awningContainingEnd;
        //        int maxPossibleFrameIndexForEndBoundary = awningToTest.RightFrameIndex;

        //        while (awningToTest.GetNeighbourAwningRight() != null)
        //        {
        //            bool awningCanAccomondateWallEnd = false;
        //            if (direction == ModelAxisDirection.Rear)
        //                awningCanAccomondateWallEnd = awningToTest.GetNeighbourAwningRight().RearZCoordinate <= coordToTest;
        //            else if (direction == ModelAxisDirection.Front)
        //                awningCanAccomondateWallEnd = awningToTest.GetNeighbourAwningRight().FrontZCoordinate >= coordToTest;
        //            else
        //                throw new Exception("Invalid direction. Front or Rear only.");

        //            if (!awningCanAccomondateWallEnd)
        //                break;

        //            awningToTest = awningToTest.GetNeighbourAwningRight();
        //            maxPossibleFrameIndexForEndBoundary = awningToTest.RightFrameIndex;
        //        }
        //        return maxPossibleFrameIndexForEndBoundary;
        //    }
        //    else
        //        return Building.Frames.Count - 1;
        //}

        //private Awning GetAwningEndIsIn(double endCoord)
        //{
        //    Awning awningContainingEnd = null;
        //    if (endCoord < Building.RearZCoordinate)
        //        awningContainingEnd = RearAwning;
        //    else if (endCoord > Building.FrontZCoordinate)
        //        awningContainingEnd = FrontAwning;

        //    return awningContainingEnd;
        //}

        #endregion



        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidateEndWall(this, Messages);
        }

        #endregion



        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "WallFaceDirection":
                    value = this.WallFaceDirection;
                    return true;

                case "TopProfileOffset":
                    value = this.TopProfileOffset;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "WallFaceDirection":
                    this.WallFaceDirection = (ModelAxisDirection)value;
                    return true;

                case "TopProfileOffset":
                    this.TopProfileOffset = Converters.ToDouble(value);
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion 


        #region IAnchor Implementation

        public override double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    return (this.WallFaceDirection == edge)
                               ? this.OuterCoordinate
                               : this.InnerCoordinate;

                case ModelAxisDirection.Front:
                    return this.End2SheetingHCoordinate;

                case ModelAxisDirection.Rear:
                    return this.End1SheetingHCoordinate;

                case ModelAxisDirection.Top:
                    return this.ActualTopHeight;

                case ModelAxisDirection.Bottom:
                    return this.BottomHeightCoordinate;

                default:
                    throw new ArgumentOutOfRangeException("edge", "Unrecognised edge value. Must be Top, Bottom, Right, Left, Front or Rear only");
            }
        }

        public override Gridline GetAnchorGridline(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    return this.AxisGridline;

                case ModelAxisDirection.Rear:
                    return this.End1Gridline;

                case ModelAxisDirection.Front:
                    return this.End2Gridline;

                case ModelAxisDirection.Top:
                    return (this.Building != null)
                               ? this.Building.GridlineApex
                               : null;

                case ModelAxisDirection.Bottom:
                    return (this.Building != null)
                               ? this.Building.GridlineBottom
                               : null;

                default:
                    return null;
            }
        }
        
        #endregion // IAnchor Implementation


        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("C06201DC-0B37-4AE3-A89F-B63A89C19DBA");
            public static readonly Guid CMF_SCHEMAID = new Guid("27E56096-1678-4351-BEFC-498A45A8614D");

            public const string CMF_CLASSNAME = "EndWall";

            public const string PROPNAME_TopProfileOffset = "EndWall.TopProfileOffset";
            public static readonly Guid PROPID_TopProfileOffset = new Guid("A00A2498-546B-4403-BE6D-225B5BE067A7");

            //Virtual
            public const string PROPNAME_AxisGridline = "EndWall.AxisGridline";
            public static readonly Guid PROPID_AxisGridline = new Guid("5A62F449-7883-46CC-B595-0B4BD40C8961");

            public const string PROPNAME_End1Gridline = "EndWall.End1Gridline";
            public static readonly Guid PROPID_End1Gridline = new Guid("2F1ECEB6-121D-4B2C-AAB4-B165A74C1C64");

            public const string PROPNAME_End2Gridline = "EndWall.End2Gridline";
            public static readonly Guid PROPID_End2Gridline = new Guid("EDF9CB5B-377A-49AD-800B-68B256279FE0");

            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }



            protected override void DoRegisterVirtualProperties(Class entityClass)
            {
                var environment = entityClass.Environment;
                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_AxisGridline,
                        Name = PROPNAME_AxisGridline,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "AxisGridline"
                    }
                );

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_End1Gridline,
                        Name = PROPNAME_End1Gridline,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "End1Gridline"
                    }
                );


                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_End2Gridline,
                        Name = PROPNAME_End2Gridline,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "End2Gridline"
                    }
                );

            }


            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                var environment = entityClass.Environment;

                // STEP 1: Default settings for virtual properties
                    entityClass.GetProperty(PROPNAME_AxisGridline).Settings =
                        new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                        {
                            Domain = entityClass.Domain,
                            Title = "Axis Gridline",
                            Description = "",
                            IsUserVisible = false,
                            IsUserEditable = true,
                            IsOptional = false,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                        };

                    entityClass.GetProperty(PROPNAME_End1Gridline).Settings =
                        new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                        {
                            Domain = entityClass.Domain,
                            Title = "End 1 Gridline",
                            Description = "",
                            IsUserVisible = false,
                            IsUserEditable = true,
                            IsOptional = false,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                        };

                    entityClass.GetProperty(PROPNAME_End2Gridline).Settings =
                        new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.Virtual))
                        {
                            Domain = entityClass.Domain,
                            Title = "End 2 Gridline",
                            Description = "",
                            IsUserVisible = false,
                            IsUserEditable = true,
                            IsOptional = false,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                        };

            }



            //public override void RegisterVirtualProperties(Class entityClass)
            //{
            //    entityClass.RegisterVirtualProperty(
            //       new Property(
            //           System,
            //           PROPID_AxisGridline,
            //           PROPNAME_AxisGridline, Environment.Root,
            //           SimplePropertyType.Instance, EntityLinkValueType.Instance,
            //           PropertyClassifier.Entity, PropertyStorageType.CLRStorage, "AxisGridline"
            //           )
            //       );

            //    entityClass.RegisterVirtualProperty(
            //       new Property(
            //           System,
            //           PROPID_End1Gridline,
            //           PROPNAME_End1Gridline, Environment.Root,
            //           SimplePropertyType.Instance, EntityLinkValueType.Instance,
            //           PropertyClassifier.Entity, PropertyStorageType.CLRStorage, "End1Gridline"
            //           )
            //       );

            //    entityClass.RegisterVirtualProperty(
            //       new Property(
            //           System,
            //           PROPID_End2Gridline,
            //           PROPNAME_End2Gridline, Environment.Root,
            //           SimplePropertyType.Instance, EntityLinkValueType.Instance,
            //           PropertyClassifier.Entity, PropertyStorageType.CLRStorage, "End2Gridline"
            //           )
            //       );
            //}

            //public override void RegisterVirtualPropertiesSettings(Class entityClass)
            //{
            //    Property wallFaceDirectionProp = entityClass.GetProperty(Wall.EntityType.PROPNAME_WallFaceDirection);
            //    entityClass.RegisterPropertySettings(
            //        wallFaceDirectionProp,
            //        SimplePropertySettings.InitNew(
            //            Environment.Root,
            //            Wall.EntityType.PROPNAME_WallFaceDirection,
            //            "",
            //            "Face Direction",
            //            null,
            //            true, true, false, true, false,
            //            new Entity[]
            //            {
            //                PropertySettingsNamedValue.InitNewValue(System, ((int)ModelAxisDirection.Left).ToString(), ModelAxisDirection.Left.ToString(), ""),
            //                PropertySettingsNamedValue.InitNewValue(System, ((int)ModelAxisDirection.Right).ToString(), ModelAxisDirection.Right.ToString(), ""),
            //            },
            //            null,
            //            PropertyDisplaySuggestion.ComboBox,
            //            null)
            //    );


            //    entityClass.GetProperty(PROPNAME_AxisGridline).Settings =
            //       SimplePropertySettings.InitNew(
            //           Environment.Root,
            //           WallCorner.EntityType.PROPNAME_GridlineX, "",
            //           "Axis Gridline",
            //           null,
            //           false, true, false, false, false,
            //           null,
            //           null,
            //           PropertyDisplaySuggestion.UNSPECIFIED,
            //           null
            //           );

            //    entityClass.GetProperty(PROPNAME_End1Gridline).Settings =
            //       SimplePropertySettings.InitNew(
            //           Environment.Root,
            //           WallCorner.EntityType.PROPNAME_GridlineZ, "",
            //           "End1 Gridline",
            //           null,
            //           false, true, false, false, false,
            //           null,
            //           null,
            //           PropertyDisplaySuggestion.UNSPECIFIED,
            //           null
            //           );

            //    entityClass.GetProperty(PROPNAME_End2Gridline).Settings =
            //       SimplePropertySettings.InitNew(
            //           Environment.Root,
            //           WallCorner.EntityType.PROPNAME_GridlineZ, "",
            //           "End2 Gridline",
            //           null,
            //           false, true, false, false, false,
            //           null,
            //           null,
            //           PropertyDisplaySuggestion.UNSPECIFIED,
            //           null
            //           );
            //}


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new EndWall(environment, args);
			}

			protected override string DoGetDefaultClassName()
			{
				return CMF_CLASSNAME;
			}


			#region Entity Storage Initialisation

			protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Property(environment)
					//{
					//    Id = PROPID_MyFloatProperty,
					//    Domain = environment.Root,
					//    Name = PROPNAME_MyFloatProperty,
					//    InitialState = ObjectInitState.New,

					//    Type = SimplePropertyType.Instance,
					//    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
					//    StorageType = PropertyStorageType.CMFStorage,
					//}.Save();

					//new Property(environment)
					//{
					//    Id = PROPID_MyEntityProperty,
					//    Domain = environment.Root,
					//    Name = PROPNAME_MyEntityProperty,
					//    InitialState = ObjectInitState.New,

					//    Type = OrderedChildEntityPropertyType.Instance,
					//    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
					//    StorageType = PropertyStorageType.CMFStorage,
					//}.Save();

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Resolv.CMF.Schema.Schema(environment)
					//{
					//    Id = CMF_SchemaId,
					//    Domain = environment.Root,
					//    Name = CMF_SchemaName,
					//    InitialState = ObjectInitState.New,

					//    Title = "xxx_Title_xxx",
					//    Description = "",

					//    PropertiesList = new[] 
					//                    {
					//                        environment.Properties[PROPID_MyFloatProperty],
					//                        environment.Properties[PROPID_MyEntityProperty],
					//                    }
					//}.Save();

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Class(environment)
					//{
					//    Id = CMF_ClassId,
					//    Domain = environment.Root,
					//    Name = CMF_ClassName,
					//    InitialState = ObjectInitState.New,

					//    BaseId = Entity.EntityType.CMF_CLASSID,

					//    Title = schema.Title,
					//    Description = schema.Description,
					//    EntityTypeClass = typeof(MyEntity.EntityType),

					//    SchemataList = new[]
					//                    {
					//                        environment.Schemata[CMF_SchemaId],
					//                    }
					//}.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//PropertySettings.SetDefaultPropertySettings(
					//    PROPID_MyFloatProperty,
					//    new SimplePropertySettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        Title = "xxx_Title_xxx",
					//        Description = "xxx_Description_xxx",
					//        IsUserVisible = true,
					//        IsUserEditable = true,
					//        IsReadOnly = false,
					//        IsGroupSettable = true,
					//        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
					//        //DefaultValue = null,
					//    }
					//);

					//PropertySettings.SetDefaultPropertySettings(
					//    PROPID_MyEntityProperty,
					//    new CollectionPropertySettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        Title = "xxx_Title_xxx",
					//        Description = "xxx_Description_xxx",
					//        IsUserVisible = true,
					//        IsUserEditable = true,
					//        IsReadOnly = false,
					//        IsGroupSettable = false,
					//        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
					//        MinimumItems = 1,
					//        MaximumItems = 10,
					//        //DefaultValue = null,
					//    }
					//);

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//ValueSettings.SetDefaultValueSettings(
					//    PROPID_MyEntityProperty,
					//    new NumericValueSettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 100000, "xxx_Label_OPTIONAL_xxx")
					//    }
					//);

					//ValueSettings.SetDefaultValueSettings(
					//    PROPID_MyEntityProperty,
					//    new EntityValueSettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        AllowedClassNamesList = new[]
					//                {
					//                    MyOtherEntity.EntityType.CMF_CLASSNAME
					//                }
					//    }
					//);

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			#endregion // Entity Storage Initialisation

        }

        #endregion


    }
}
