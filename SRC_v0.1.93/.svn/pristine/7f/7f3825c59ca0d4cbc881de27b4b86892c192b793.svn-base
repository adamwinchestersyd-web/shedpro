using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel.CMFSchema;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;

using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
    #region Supporting Types
        #region Comparers

        /// <summary>
        /// Sorts floor sections into descending priority (i.e. higher priority floor sections first)
        /// </summary>
        public sealed class FloorSectionReversePriorityComparer : IComparer<FloorSection>
        {
            /// <summary>
            /// Compares two objects and returns a value indicating whether one is less than, equal to, or greater than the other.
            /// </summary>
            /// <returns>
            /// A signed integer that indicates the relative values of <paramref name="x"/> and <paramref name="y"/>, as shown in the following table.
            /// Value Meaning Less than zero<paramref name="x"/> is less than <paramref name="y"/>.
            /// Zero<paramref name="x"/> equals <paramref name="y"/>.
            /// Greater than zero<paramref name="x"/> is greater than <paramref name="y"/>.
            /// </returns>
            /// <param name="x">The first object to compare.</param><param name="y">The second object to compare.</param>
            public int Compare(FloorSection x, FloorSection y)
            {
                // TEST 1: Null vs not null
                    if (x == null && y == null)
                        return 0;

                    if (x == null)
                        return 1;       // X should occur later in the sequence (i.e. lower priority)

                    if (y == null)
                        return -1;      // X should occur earlier in the sequence (i.e. higher priority)

                // TEST 2: Floor section height
                    // Greater Y offsets mean lower floors. We can use this already-reversed 
                    // CompareTo result as-is to get higher floors earlier in the sequence.
                    int result = x.TopYOffset.CompareTo(y.TopYOffset);
                    if (result != 0)
                    {
                        return result;
                    }
                    
                // TEST 3: Floor section material priority
                    if (x.DefinitionMasterPart == null && y.DefinitionMasterPart == null)
                        return 0;

                    if (x.DefinitionMasterPart == null)
                        return 1;       // X should occur later in the sequence (i.e. lower priority)

                    if (y.DefinitionMasterPart == null)
                        return -1;      // X should occur earlier in the sequence (i.e. higher priority)

                    // We want higher priorities earlier in the sequence, so multiply result by -1
                    return x.DefinitionMasterPart.FloorTypePriority.CompareTo(y.DefinitionMasterPart.FloorTypePriority) * -1;
            }
        }

        #endregion

    #endregion // Supporting Types

    public sealed class FloorSection : SectionComponent
    {
        internal const double C_PLAN_Y_ORIGIN = -2000.0;


        internal const string C_PROPNAME_Index = "FloorSection.Index";
        internal const string C_PROPNAME_TopYOffset = "FloorSection.TopYOffset";
        internal const string C_PROPNAME_GroundYOffset = "FloorSection.GroundYOffset";
        //internal const string C_PROPNAME_Supports = "FloorSection.Supports";
        internal const string C_PROPNAME_Definition = "FloorSection.Definition";

        public static double AutomaticVisibleThickness = 30.0;     // Maximum "visible thickness" that will be shown out of the ground automatically (without ground plane being manually specified)
        public static double AutomaticVisibleThicknessMaximum = 130.0;     // Maximum "visible thickness" that will be shown out of the ground automatically (without ground plane being manually specified)
        public static double WallFloorSectionOverlap = 20.0;  // 20mm overlap at floor to slab boundaries

        #region Field Declarations        

        private EntityPropertyValueStatus _indexStatus;
        private int _index;
        //private int _thickness;

        private EntityPropertyValueStatus _topYOffsetStatus;
        private double _topYOffset;          // Distance to step-down from reference height to top of floor (top of slab, or top of footings)

        private EntityPropertyValueStatus _groundYOffsetStatus;
        private double? _groundYOffset;          // yOffset to ground level.

        //private EntityPropertyValueStatus _supportsStatus;
        //private OrderedCollectionPropertyValue _supports;       // List of supports above this floor section

        private EntityPropertyValueStatus _definitionStatus;
        private FloorSupplierPart _definition;

        #endregion


        #region Comparer Instances

        private static FloorSectionReversePriorityComparer _reversePriorityComparer;
        public static FloorSectionReversePriorityComparer ReversePriorityComparer
        {
            get
            {
                return _reversePriorityComparer ?? (_reversePriorityComparer = new FloorSectionReversePriorityComparer());
            }
        }

        #endregion Comparer Instances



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
        public FloorSection(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors



        #region CMF Properties

        /// <summary>
        /// Floor Section Number. 0-based index that corresponds to index in 
        /// building's FloorSections collection
        /// </summary>
        public int Index
        {
            get { return GetValue(C_PROPNAME_Index, _indexStatus, ref _index); }
            set { SetSimplePropertyValue(C_PROPNAME_Index, value); }
        }

        /// <summary>
        /// Updates the name property, based on the current index value
        /// </summary>
        /*public override void RefreshName()
        {
            SetSimplePropertyValue(Entity.EntityType.PROPNAME_Name, "Floor-Section-" + _index.ToString(), PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
        }*/

        /// <summary>
        /// Vertical dimension (height) of the slab. Base height of the slab 
        /// is always 0.
        /// </summary>
        public double VisibleThickness
        {
            get
            {
                double desiredThickness = this.VisibleThicknessDesired;

                double maxThickness = -this.Building.GroundPlaneMinY - this.TopYOffset;

                return Math.Max(desiredThickness, maxThickness);
            }
        }

        public double VisibleThicknessDesired
        {
            get
            {
                if (this.GroundYOffset != null)
                    return Math.Abs(this.GroundYOffset.Value);

                if (this.Building == null)
                    return 0.0;

                var groundOffsetDesired = this.TopYOffset + FloorSection.AutomaticVisibleThickness;

                return Math.Min(groundOffsetDesired, FloorSection.AutomaticVisibleThicknessMaximum) - this.TopYOffset;
            }
        }

        /// <summary>
        /// Specifies a "step down" from zero where the top of this floor section 
        /// will reside. This may be the top of the footings, or the top of the slab or pavement.
        /// </summary>
        public double TopYOffset
        {
            get { return GetValue(C_PROPNAME_TopYOffset, _topYOffsetStatus, ref _topYOffset); }
            set { SetSimplePropertyValue(C_PROPNAME_TopYOffset, value); }
        }

        /// <summary>
        /// Specifies a "step down" from the top of the floor section to the nominal 
        /// ground level around the floor section. This determines how much of the 
        /// slab or footings is visible above ground. A null value means "determine automatically", based on largest difference in top coordinate (i.e. buildings with everything on one level, or 
        /// </summary>
        public double? GroundYOffset
        {
            get { return GetValue(C_PROPNAME_GroundYOffset, _groundYOffsetStatus, ref _groundYOffset); }
            set { SetSimplePropertyValue(C_PROPNAME_GroundYOffset, value); }
        }


        /// <summary>
        /// Link to a material (e.g. Concrete, or Paving) entity.
        /// </summary>
        public FloorSupplierPart Definition
        {
            get { return GetValue(C_PROPNAME_Definition, _definitionStatus, ref _definition); }
            set { SetSimplePropertyValue(C_PROPNAME_Definition, value); }
        }

        public FloorPart DefinitionMasterPart
        {
            get
            {
                var supplierPart = this.Definition;
                return (supplierPart != null) 
                    ? Converters.CastTo<FloorPart>(supplierPart.Part, ensureNonNull: false) 
                    : null;
            }
        }

        #endregion  // CMF Properties




        #region Derived Properties

        

        public IList<IWallSupport> SupportsAbove
        {
            get
            {
                this.EnsureSupportsAbove();
                return _supportsAbove ?? (_supportsAbove = new List<IWallSupport>());
            }
            protected set { _supportsAbove = value; }
        }

        public void InvalidateSupportsAbove()
        {
            this._supportsAbove = null;
        }


        private IList<IWallSupport> _supportsAbove;


        /// <summary>
        /// Returns a list of supports that are located on the floor section. Some of these supports 
        /// may intersect with other floor sections, but all will be considered "primary" to this 
        /// floor section (i.e. this floor section will determine their bottom height)
        /// </summary>
        /// <returns></returns>
        public bool EnsureSupportsAbove(bool forceRefresh = false)
        {
            // STEP 1: ABORT if nothing to do
                if (!forceRefresh && this._supportsAbove != null)
                {
                    return false;
                }

                if (!this.IsRenderable)
                {
                    return false;
                }

            // STEP 2: Query back-references to find any supports that use this floor 
            //         section as their "bottom"
                // 2a) Get a list of all Wall Supports in the building
                var wallSupports = WallSupportSchema.GetBuildingWallSupports(this.Building);

                var result = new List<IWallSupport>((wallSupports.Count / this.Building.FloorSections.Count) + 5);
                foreach (var support in WallSupportSchema.GetBuildingWallSupports(this.Building))
                {
                    if (support.BottomFloorSection == this)
                    {
                        result.Add(support);
                    }
                }

            this._supportsAbove = result;

            return true;
        } 

        public override double TopYCoordinate
        {
            get
            {
                return -this.TopYOffset;
            }
        }

        public override double BottomYCoordinate
        {
            get
            {
                return (this.TopYCoordinate - this.VisibleThickness);
            }
        }


        public int LeftAnchorIndex
        {
            get
            {
                if (LeftAnchorComponent is PortalFrame)
                    return (LeftAnchorComponent as PortalFrame).Index;
                else if (LeftAnchorComponent is AwningFrame)
                    return (LeftAnchorComponent as AwningFrame).ParentFrame.Index;
                else
                    throw new Exception("LeftAnchorComponent must be PortalFrame or AwningFrame(Check!)");
            }
        }

        public int RightAnchorIndex
        {
            get
            {
                if (RightAnchorComponent is PortalFrame)
                    return (RightAnchorComponent as PortalFrame).Index;
                else if (RightAnchorComponent is AwningFrame)
                    return (RightAnchorComponent as AwningFrame).ParentFrame.Index;
                else
                    throw new Exception("RightAnchorComponent must be PortalFrame or AwningFrame(Check!)");
            }
        }

        #endregion



        #region Neighbour Semantics Implementation

        protected override ComponentInterferenceTestMethod DoGetNeighborsTestMethod(ModelAxisDirection direction)
        {
            return ComponentInterferenceTestMethod.ByBoundingGridlines;
        }

        protected override ModelAxis DoGetNeighborsOverlapTestAxes(ModelAxisDirection direction, ComponentInterferenceTestMethod testMethod)
        {
            // Horizontal neighbours will disregard Y axis gridlines
            if (testMethod == ComponentInterferenceTestMethod.ByBoundingGridlines)
            {
                switch (direction.GetAxis())
                {
                    case ModelAxis.X:
                        return ModelAxis.Z;

                    case ModelAxis.Z:
                        return ModelAxis.X;

                    case ModelAxis.Y:
                        return ModelAxis.X | ModelAxis.Z;
                }
            }

            return base.DoGetNeighborsOverlapTestAxes(direction, testMethod);
        }

        #endregion // Neighbour Semantics Implementation




        protected override string DoGetTitle()
        {
            if (!this.IsRenderable)
                return "Untitled Floor Section";

            string bayName;
            if (this.LeftAnchorComponent == null || this.RightAnchorComponent == null)
            {
                bayName = "";
            }
            else
            {
                int leftIndex = this.LeftAnchorIndex;
                int rightIndex = this.RightAnchorIndex;

                bayName = (rightIndex > leftIndex + 1)
                                     ? String.Format("Bays {0} to {1} ", leftIndex + 1, rightIndex)
                                     : String.Format("Bay {0} ", leftIndex + 1);
            }

            string floorSectionNumber = this.RearJoinedNeighbors != null
                ? String.Concat(" #", (this.RearJoinedNeighbors.Count + 1).ToString(CultureInfo.InvariantCulture))
                : "";

            string floorType = this.DefinitionMasterPart != null ? this.DefinitionMasterPart.Title : "Floor";

            return string.Concat(
                bayName,
                floorType,
                " Section",
                floorSectionNumber
            );
        }



        #region Region/Parent Relationship Implementation

        protected override ISectionComponentRegionSource<TSectionComponent> DoGetRegionSource<TSectionComponent>()
        {
            if (!this.IsRenderable)
                return null;

            // STEP 1: Check to see if floor section is within main building
                if (this.Building.InterferesWithComponent(this, ModelAxis.X | ModelAxis.Z, ComponentInterferenceTestType.EnclosesComponent, ComponentInterferenceTestMethod.ByBoundingGridlines))
                {
                    return Converters.CastTo<ISectionComponentRegionSource<TSectionComponent>>(this.Building, ensureNonNull: true);
                }

            // STEP 2: Check to see if floor section is within awning
                foreach (var awning in this.Building.Awnings.GetValuesAs<Awning>())
                {
                    if (!awning.InterferesWithComponent(this, ModelAxis.X | ModelAxis.Z, ComponentInterferenceTestType.EnclosesComponent, ComponentInterferenceTestMethod.ByBoundingGridlines))
                        continue;

                    return Converters.CastTo<ISectionComponentRegionSource<TSectionComponent>>(awning, ensureNonNull: true);
                }

            throw new InvalidOperationException("Floor Section is not initialised correctly. Could not determine Region Source");
        }

        #endregion // Region/Parent Relationship Implementation


        #region ViewModel Generation






        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            if (this.Definition != null)
            {
                planes.Add(this.Definition.GetModelPlanesForOrtho(this, drawingController.DrawingLayers["floor"], drawingController));
            }
        }

        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            if (this.Definition != null)
            {
                planes.Add(this.Definition.GetModelPlanesForPlan(this, drawingController.DrawingLayers["floor"], drawingController));
            }
        }

        public void AppendSectionOutlinesForPlan(ModelPlane plane, DrawingLineStyle likeNeighborDifferentHeightOutline = DrawingLineStyle.SectionBoundary, DrawingLineStyle likeNeighborSameHeightOutline = DrawingLineStyle.SectionBoundary, DrawingLineStyle unlikeNeighborOutline = DrawingLineStyle.Outline, DrawingLineStyle noNeighborOutline = DrawingLineStyle.Outline)
        {
            foreach (ModelAxisDirection direction in new[] { ModelAxisDirection.Left, ModelAxisDirection.Right, ModelAxisDirection.Front, ModelAxisDirection.Rear })
            {
                List<SectionOverlapDetail> overlaps;
                List<ModelSpan> solidEdges;

                var edgeAxis = direction.AtHorizontalAngle(90).GetAxis();
                var edgeCoordinate = this.GetCoordinate(direction);

                double y = plane.GetPoint(0).Y;

                // Get coordinate-pairs for intersection lines and solid outlines
                this.GetEdgeIntersectionDetails(direction, out overlaps, out solidEdges, edgeAxis);

                // Render intersections (either dotted section boundary for interface between same-height sections, or solid line for step)
                foreach (var overlap in overlaps)
                {
                    var overlapSpan = overlap.Intersection.GetSpan(edgeAxis);
                    var point1 = new ModelPoint(edgeAxis, overlapSpan.Min, y, edgeCoordinate);
                    var point2 = new ModelPoint(edgeAxis, overlapSpan.Max, y, edgeCoordinate);
                    var overlapFloor = (FloorSection)overlap.Section;


                    if (
                        (direction == ModelAxisDirection.Front || direction == ModelAxisDirection.Right) 
                        && (overlapFloor.DefinitionMasterPart == this.DefinitionMasterPart)
                        )
                    {
                        // Like Neighbour
                        var outlineStyle = (overlap.Section.TopYCoordinate.IsEqualToModelDimension(this.TopYCoordinate))
                                                ? likeNeighborSameHeightOutline
                                                : likeNeighborDifferentHeightOutline;

                        if (outlineStyle != DrawingLineStyle.NONE)
                        {
                            plane.AddLine(new [] {point1, point2 }, outlineStyle, false);
                        }
                    }
                    else if (overlapFloor.DefinitionMasterPart != this.DefinitionMasterPart)
                    {
                        // Unlike Neighbour
                        if (unlikeNeighborOutline != DrawingLineStyle.NONE)
                        {
                            plane.AddLine(new ModelPoint[] { point1, point2 }, unlikeNeighborOutline, false);    
                        }
                    }
                }

                if (noNeighborOutline != DrawingLineStyle.NONE)
                {
                    foreach (var span in solidEdges)
                    {
                        var point1 = new ModelPoint(edgeAxis, span.Min, y, edgeCoordinate);
                        var point2 = new ModelPoint(edgeAxis, span.Max, y, edgeCoordinate);
                        plane.AddLine(new ModelPoint[] { point1, point2 }, noNeighborOutline, false);
                    }                    
                }

            }
        }


        #endregion



        #region Dimensioning Methods


        public override string[] GetAvailableDimensionNames()
        {
            return new string[] { "Width", "Length", "Thickness" /*, "OffsetLeft", "OffsetRight", "OffsetRear", "OffsetFront"*/ };
        }

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {

            DimensionBase dim;
            double firstFrameCenter = ((PortalFrame)Building.Frames[Building.Frames.FirstIndex]).CenterXCoordinate;
            double lastFrameCenter = ((PortalFrame)Building.Frames[Building.Frames.LastIndex]).CenterXCoordinate;
            ModelPoint ptFR = FrontRightPoint;
            ModelPoint ptRL = RearLeftPoint;

            switch (name.ToLower())
            {
                case "topyoffset":
                    dim = new Dimension(0, this.TopYCoordinate, ModelAxis.Y, "TopYOffset", this);
                    dim.LengthMaximum = 5000;
                    dim.LengthMinimum = 0;
                    dim.SizingMode = DimensionSizingMode.FullyFlexible;
                    return dim;

                
                /*case "offsetrear":
                    dim = new Dimension(
                        new ModelPoint(ptRL.X, 0, (bld.Width / -2)),
                        ptRL,
                        ModelAxis.Z,
                        "OffsetRear",
                        this
                        );

                    dim.LengthMaximum = bld.Width - 500;
                    dim.LengthMinimum = 0;
                    dim.SizingMode = DimensionSizingMode.Draggable | DimensionSizingMode.FullyFlexible;

                    return dim;

                case "offsetfront":

                    dim = new Dimension(
                        new ModelPoint(ptRL.X, 0, (bld.Width / 2)),
                        new ModelPoint(ptRL.X, 0, ptFR.Z),
                        ModelAxis.Z,
                        "OffsetFront",
                        this
                        );

                    dim.LengthMaximum = bld.Width - 500;
                    dim.LengthMinimum = 0;
                    dim.SizingMode = DimensionSizingMode.Draggable | DimensionSizingMode.FullyFlexible;

                    return dim;

                case "offsetleft":
                    {
                        dim = new Dimension(
                            new ModelPoint(firstFrameCenter, 0, ptRL.Z),
                            new ModelPoint(ptRL.X, 0, ptRL.Z),
                            ModelAxis.X,
                            "OffsetLeft",
                            this
                            );

                        dim.LengthMaximum = bld.Length; // TODO: Calculate length of shed minus last bay
                        dim.LengthMinimum = 0;

                        FloorSection nextLeft = GetNextFloorSectionLeft(true);
                        int minPossibleLeft = 0;
                        if (nextLeft != null)
                            minPossibleLeft = nextLeft.RightPortalFrameIndex;
                        
                        List<double> lengthStops = new List<double>();
                        for (int i = minPossibleLeft; i < RightFrame.Index; i++)
                            lengthStops.Add(((PortalFrame)bld.Frames[i]).CenterXCoordinate);
                        if (lengthStops.Count > 1)
                        {
                            dim.SizingMode = DimensionSizingMode.LengthStopsOnly | DimensionSizingMode.Draggable;
                            dim.LengthStops = lengthStops;
                        }
                        else
                            dim.SizingMode = DimensionSizingMode.NONE;
                        return dim;
                    }

                case "offsetright":
                    {
                        dim = new Dimension(
                            new ModelPoint(lastFrameCenter, 0, ptRL.Z),
                            new ModelPoint(ptFR.X, 0, ptRL.Z),
                            ModelAxis.X,
                            "OffsetRight",
                            this
                            );

                        dim.LengthMaximum = bld.Length; // TODO: Calculate length of shed minus first bay
                        dim.LengthMinimum = 0;
                        dim.SizingMode = DimensionSizingMode.LengthStopsOnly | DimensionSizingMode.Draggable;

                        FloorSection nextRight = GetNextFloorSectionRight(true);
                        int maxPossibleRight = bld.Frames.Count;
                        if (nextRight != null)
                            maxPossibleRight = nextRight.LeftPortalFrameIndex + 1;

                        List<double> lengthStops = new List<double>();
                        for (int i = LeftFrame.Index + 1; i < maxPossibleRight; i++)
                            lengthStops.Add(((PortalFrame)bld.Frames[i]).CenterXCoordinate);

                        if (lengthStops.Count > 1)
                        {
                            dim.SizingMode = DimensionSizingMode.LengthStopsOnly | DimensionSizingMode.Draggable;
                            dim.LengthStops = lengthStops;
                        }
                        else
                            dim.SizingMode = DimensionSizingMode.NONE;
                        return dim;
                    }*/

                default:
                    throw new ArgumentException(String.Format("No such dimension name '{0}'", name), "name");
            }
        }

        public override string[] GetLinkedDimensionIds(string name)
        {
            return base.GetLinkedDimensionIds(name);
        }

        public override PropertySetResult SetDimensionLength(string name, double length, PropertySetArgs propertySetArgs)
        {
            PropertySetResult propSetResult;
            switch (name.ToLower())
            {
                case "topyoffset":
                    propSetResult = SetSimplePropertyValue(EntityType.PROPNAME_TopYOffset, (int)length, propertySetArgs);
                    break;

                /*case "offsetleft":
                    {
                        propertySetArgs = (propertySetArgs | PropertySetArgs.SystemSpecifiedValue) & ~(PropertySetArgs.UserSpecifiedValue);
                        double newOffset = Math.Round(length, 4) + ((PortalFrame)bld.Frames[0]).CenterXCoordinate;
                        bool success = false;
                        foreach (PortalFrame frame in bld.Frames.GetValuesEntitiesAs<PortalFrame>())
                        {
                            if (frame.CenterXCoordinate == newOffset)
                            {
                                propSetResult = SetSimplePropertyValue(EntityType.PROPNAME_LeftFrame, frame, propertySetArgs);
                                success = true;
                                break;
                            }
                        }
                        if (!success)
                            throw new Exception("Error! FloorSection:: SetDimensionLength - new OffsetLeft does not align with an existing portal frame!");
                    }
                    break;

                case "offsetright":
                    {
                        propertySetArgs = (propertySetArgs | PropertySetArgs.SystemSpecifiedValue) & ~(PropertySetArgs.UserSpecifiedValue);
                        double newOffset = ((PortalFrame)bld.Frames[bld.Frames.Count - 1]).CenterXCoordinate - Math.Round(Math.Abs(length), 4);
                        bool success = false;
                        foreach (PortalFrame frame in bld.Frames.GetValuesEntitiesAs<PortalFrame>())
                        {
                            if (frame.CenterXCoordinate == newOffset)
                            {
                                propSetResult = SetSimplePropertyValue(EntityType.PROPNAME_RightFrame, frame, propertySetArgs);
                                success = true;
                                break;
                            }
                        }
                        if (!success)
                            throw new Exception("Error! FloorSection:: SetDimensionLength - new Offsetright does not align with an exsisting portal frame!");
                    }
                    break;

                case "offsetrear":
                    //RearOffset = (int)length;
                    propSetResult = SetSimplePropertyValue(EntityType.PROPNAME_RearOffset, (int)length, propertySetArgs);
                    break;

                case "offsetfront":
                    //FrontOffset = (int)length;
                    propSetResult = SetSimplePropertyValue(EntityType.PROPNAME_FrontOffset, (int)length, propertySetArgs);
                    break;*/

                default:
                    throw new ArgumentException(String.Format("No such dimension name '{0}'", name), "name");
            }

            return propSetResult;
        }

        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            dimensioner.DimensionFloorSection(this, e);
        }

        #endregion



        #region Component Deletion

        protected override bool DoGetIsThisRemovable()
        {
            return true;
        }

        protected override Command DoGetThisRemovalCommand()
        {
            return new FloorSectionRemoveCommand("Remove Floor Section", "", this.Building, this);
        }

        #endregion // Component Deletion



        protected override OrderedChildEntityPropertyValue GetBuildingCollection()
        {
            return Building.FloorSections;
        }




        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidateFloorSection(this, Messages);
        }

        #endregion



        #region Helper Methods

        public delegate SectionComponentAnchor SectionComponentRegionAnchorGetter(ISectionComponentRegionSource<FloorSection> parentComponent, int frameIndex, ModelAxisDirection direction);

        public static void AppendSectionComponentRegions(List<SectionComponentRegion<FloorSection>> regions, ISectionComponentRegionSource<FloorSection> parentComponent, SectionComponentRegionAnchorGetter anchorGetter, PortalFrame startFrame, PortalFrame endFrame)
        {
            if (anchorGetter == null)
                throw new ArgumentNullException("anchorGetter");

            if (startFrame == null)
                throw new ArgumentNullException("startFrame");

            if (endFrame == null)
                throw new ArgumentNullException("endFrame");


            // STEP 1: Get a reference to parent building
                var building = parentComponent.Building;
                if (building == null)
                {
                    building = parentComponent as Building;
                    if (building == null)
                        throw new InvalidOperationException("Cannot call FloorSection.AppendSectionComponentRegions on a parentComponent that has not been initialised with a building reference");
                }

            // STEP 2: Establish Z bounds of parent component
                int rearGridlineIndex = parentComponent.GetBoundingGridline(ModelAxisDirection.Rear).Index;
                int frontGridlineIndex = parentComponent.GetBoundingGridline(ModelAxisDirection.Front).Index;

            // STEP 3: Iterate "left to right" over portal frames
            for (int i = startFrame.Index; i < endFrame.Index; i++)
            {
                SectionComponentAnchor leftAnchor = anchorGetter(parentComponent, i, ModelAxisDirection.Left);
                SectionComponentAnchor rightAnchor = anchorGetter(parentComponent, i + 1, ModelAxisDirection.Right);
                SectionComponentAnchor bottomAnchor = anchorGetter(parentComponent, i + 1, ModelAxisDirection.Bottom);
                SectionComponentAnchor topAnchor = anchorGetter(parentComponent, i + 1, ModelAxisDirection.Top);

                Dictionary<int, Gridline> zGridlines = new Dictionary<int, Gridline>(frontGridlineIndex - rearGridlineIndex);
                foreach (Wall wall in building.Walls.GetValuesEntitiesAs<Wall>())
                {
                    // Ignore end walls
                    if (wall.Axis != ModelAxis.X)
                        continue;

                    // Ignore side walls outside of the main building
                    int idx = wall.AxisGridline.Index;
                    if (!idx.IsBetween(rearGridlineIndex, frontGridlineIndex, ToleranceMode.Inclusive))
                        continue;

                    // Any wall that either: touches the edge of the bay, or is contained within the bay, 
                    // or passes through the bay, will cause a section boundary to be created
                    if ((wall.End2Gridline.Index >= leftAnchor.GetGridline().Index)
                        && (wall.End1Gridline.Index <= rightAnchor.GetGridline().Index))
                    {
                        zGridlines[idx] = wall.AxisGridline;
                    }
                }


                // Iterate over identified gridlines in index order (from rear to front)
                Component rearComponent = (Component)parentComponent;
                ModelAxisDirection rearComponentAlignment = ModelAxisDirection.Rear;
                var gridlineIndexes = zGridlines.Keys.ToList();
                gridlineIndexes.Sort();
                foreach (int idx in gridlineIndexes)
                {
                    // We don't want to create "zero width" floor sections between the 
                    // edge of the parent and its own bounding gridline.
                    if (idx == frontGridlineIndex || idx == rearGridlineIndex)
                        continue;

                    // Create floor section from last "rear" anchor to the gridline of interest
                    var frontComponent = zGridlines[idx];
                    AppendSectionComponentRegions_AppendFloorRegion(
                        regions,
                        building,
                        new SectionComponentAnchors(
                            leftAnchor,
                            rightAnchor,
                            new SectionComponentAnchor(frontComponent, ModelAxisDirection.Rear, 0, false),
                            new SectionComponentAnchor(rearComponent, rearComponentAlignment, 0, false),
                            topAnchor,
                            bottomAnchor
                        )
                    );

                    // Use most recent front component (a gridline) as the new rear anchor
                    rearComponent = frontComponent;
                    rearComponentAlignment = ModelAxisDirection.Front;
                }

                // Append final floor section from last component to front of building
                AppendSectionComponentRegions_AppendFloorRegion(
                    regions,
                    building,
                    new SectionComponentAnchors(
                        leftAnchor,
                        rightAnchor,
                        new SectionComponentAnchor((Component)parentComponent, ModelAxisDirection.Front, 0, false),
                        new SectionComponentAnchor(rearComponent, rearComponentAlignment, 0, false),
                        topAnchor,
                        bottomAnchor
                    )
                );
            }
        }

        private static void AppendSectionComponentRegions_AppendFloorRegion(List<SectionComponentRegion<FloorSection>> regions, Building building, SectionComponentAnchors anchors)
        {
            List<FloorSection> floorSections;
            building.FloorSectionsByAnchors.TryGetValue(anchors, out floorSections);

            regions.Add(new SectionComponentRegion<FloorSection>(anchors, floorSections));
        }

        #endregion



        #region CMF Methods


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Delegate to base functionality
                base.OnEntityPropertyChanged(e);

            // STEP 2: Refresh title on certain property changes
                switch (e.Property.Name)
                {
                    case C_PROPNAME_Definition:
                    case C_PROPNAME_BottomAnchorComponent:
                    case C_PROPNAME_TopAnchorComponent:
                    case C_PROPNAME_LeftAnchorComponent:
                    case C_PROPNAME_RightAnchorComponent:
                    case C_PROPNAME_RearAnchorComponent:
                    case C_PROPNAME_FrontAnchorComponent:
                        this.RefreshTitle();
                        break;
                }
        }

        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case C_PROPNAME_Index:
                    return SetSimpleValue(ref this._index, property, propertyValue, previousPropertyValue, -1);

                case C_PROPNAME_TopYOffset:
                    return SetSimpleValue(ref this._topYOffset, property, propertyValue, previousPropertyValue, 0);

                case C_PROPNAME_GroundYOffset:
                    return SetSimpleValue(ref this._groundYOffset, property, propertyValue, previousPropertyValue);

                case C_PROPNAME_Definition:
                    return SetSimpleValue(ref this._definition, property, propertyValue, previousPropertyValue);

                //case C_PROPNAME_Supports:
                //    return SetCollectionValue(ref this._supports, property, propertyValue, previousPropertyValue);

                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            // Properties from this assembly
            switch (property.Name)
            {
                case C_PROPNAME_Index:
                    return new SimplePropertyValue(this, property, this._index);

                case C_PROPNAME_TopYOffset:
                    return new SimplePropertyValue(this, property, this._topYOffset);

                case C_PROPNAME_GroundYOffset:
                    return new SimplePropertyValue(this, property, this._groundYOffset);

                case C_PROPNAME_Definition:
                    return new SimplePropertyValue(this, property, this._definition);

                //case C_PROPNAME_Supports:
                //    return this._supports;

                default:
                    // DEFAULT
                    return base.DoGetCustomPropertyValue(property);
            }
        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case C_PROPNAME_Index:
                    return this._indexStatus;

                case C_PROPNAME_TopYOffset:
                    return this._topYOffsetStatus;

                case C_PROPNAME_GroundYOffset:
                    return this._groundYOffsetStatus;

                case C_PROPNAME_Definition:
                    return this._definitionStatus;

                //case C_PROPNAME_Supports:
                //    return this._supportsStatus;

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }

        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case C_PROPNAME_Index:
                    this._indexStatus = status;
                    return true;

                case C_PROPNAME_TopYOffset:
                    this._topYOffsetStatus = status;
                    return true;

                case C_PROPNAME_GroundYOffset:
                    this._groundYOffsetStatus = status;
                    return true;

                case C_PROPNAME_Definition:
                    this._definitionStatus = status;
                    return true;

                //case C_PROPNAME_Supports:
                //    this._supportsStatus = status;
                //    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }


        #endregion

        #endregion



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("CA8D6304-3D90-4CD0-A781-145E96A8E804");
            public static readonly Guid CMF_SCHEMAID = new Guid("22AB71DC-F8F4-46B9-807A-BC32A5975A8D");

            public const string CMF_CLASSNAME = "FloorSection"; //"DimensionedComponent.FloorSection"

            public const string PROPNAME_Index = C_PROPNAME_Index;
            public const string PROPNAME_TopYOffset = C_PROPNAME_TopYOffset;
            public const string PROPNAME_GroundYOffset = C_PROPNAME_GroundYOffset;
            public const string PROPNAME_Definition = C_PROPNAME_Definition;


            public static readonly Guid PROPID_Index = new Guid("4723C2A3-E02A-40E6-8724-12F1059D6438");
            public static readonly Guid PROPID_TopYOffset = new Guid("E3C28652-79A9-4DE4-9826-0E4585113494");
            public static readonly Guid PROPID_GroundYOffset = new Guid("B5515956-8593-459C-904E-DDBC73CAE855");
            public static readonly Guid PROPID_Definition = new Guid("411C392C-F1D3-4986-A6AF-E63FFFEAAC82");
            
        
            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }



			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new FloorSection(environment, args);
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



        #region Discards
        #endregion // Discards

        public double AreaSquareMeters
        {
            get { return (this.Width*this.Length) / 1000000; }
        }
    }
}



