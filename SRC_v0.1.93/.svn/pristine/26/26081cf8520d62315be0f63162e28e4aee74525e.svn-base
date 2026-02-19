using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingModel.CMFSchema;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.WPF;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public sealed class FootingsFloorSupplierPart : FloorSupplierPart
    {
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
        public FootingsFloorSupplierPart(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors



        #region Rendering Methods

        protected override string DoGetFloorTypeLabel(FloorSection floorSection)
        {
            return "Footings";
        }

        public override ModelPlane[] GetModelPlanesForPlan(FloorSection floorSection, DrawingLayer layer, DrawingController drawingController)
        {
            //if (drawingController.DrawingLayers.CurrentLayer != layer)
            //    return null;

            // STEP 1: Generate overall rectangle for floor section
                // Calculate positions of opposite corner points
                ModelPoint ptRL = floorSection.RearLeftPoint;
                ModelPoint ptFR = floorSection.FrontRightPoint;

                DrawingLineStyle sectionBoundaryOutlineStyle = DrawingLineStyle.NONE;
                if ((drawingController.DrawingLayers.CurrentLayer == layer) && (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModeInteractive))
                {
                    sectionBoundaryOutlineStyle = DrawingLineStyle.SectionBoundary;
                }

                // Append Plane for Ortho
                ModelPlane regionPlane =
                    new ModelPlane(
                        new ModelPoint[] {
                            new ModelPoint(ptRL.X, FloorSection.C_PLAN_Y_ORIGIN, ptRL.Z),
                            new ModelPoint(ptFR.X, FloorSection.C_PLAN_Y_ORIGIN, ptRL.Z),
                            new ModelPoint(ptFR.X, FloorSection.C_PLAN_Y_ORIGIN, ptFR.Z),
                            new ModelPoint(ptRL.X, FloorSection.C_PLAN_Y_ORIGIN, ptFR.Z)
                        },
                        ModelAxisDirection.Top, ModelPlaneVisibility.SingleSided,
                        floorSection, layer, false,
                        Color.FromArgb(0x00, 0xFF, 0xFF, 0xFF),
                        DrawingLineStyle.NONE
                    );

            // STEP 2: Render section boundary
                if (sectionBoundaryOutlineStyle != DrawingLineStyle.NONE)
                {
                    floorSection.AppendSectionOutlinesForPlan(regionPlane, sectionBoundaryOutlineStyle, sectionBoundaryOutlineStyle, DrawingLineStyle.NONE, sectionBoundaryOutlineStyle);                    
                }

            // STEP 3: Generate rectangles for footings
                IFootingSpecification footingSpecification;
                List<ModelRect> footingRectangles;
                this.GetFootingInformation(floorSection, out footingRectangles, out footingSpecification, FloorSection.C_PLAN_Y_ORIGIN);

                Color? shadingColor = (footingSpecification != null) 
                    ? (Color?)null 
                    : Color.FromArgb(0xA0, 0xFF, 0xC0, 0x80);

                DrawingLineStyle outlineStyle = (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModeInteractive) ? DrawingLineStyle.Outline : DrawingLineStyle.FineDetail;
                List<ModelPlane> planes = new List<ModelPlane>(footingRectangles.Count + 1);

                // Add transparent target plane to plan if layer is selected
                if (drawingController.DrawingLayers.CurrentLayer == layer)
                {
                    planes.Add(regionPlane);
                }
                    
                foreach (ModelRect footingRect in footingRectangles)
                {
                    var footingPlane = new ModelPlane(
                        footingRect.GetModelPoints(),
                        ModelAxisDirection.Top, ModelPlaneVisibility.SingleSided,
                        floorSection, layer, false,
                        Color.FromRgb(225, 225, 225),
                        outlineStyle
                    );
                    footingPlane.ShadedColor = shadingColor;
                    footingPlane.ShadedIntensity = 0.025 + (.02 * (floorSection.TopYOffset / 50.0));

                    planes.Add(footingPlane);
                }
                

            return planes.ToArray();
        }

        public override ModelPlane[] GetModelPlanesForOrtho(FloorSection floorSection, DrawingLayer layer, DrawingController drawingController)
        {
            // STEP 2: Generate rectangles for footings
            IFootingSpecification footingSpecification;
            List<ModelRect> footingRectangles;
            GetFootingInformation(floorSection, out footingRectangles, out footingSpecification);

            List<ModelPlane> planes = new List<ModelPlane>(footingRectangles.Count + 1);

            var topCoordinate = floorSection.TopYCoordinate;
            var bottomCoordinate = topCoordinate - floorSection.VisibleThickness;

            foreach (var footingRect in footingRectangles)
            {
                var box = ModelShapes.BuildBox(
                    floorSection,
                    layer,
                    new ModelPoint(footingRect.LowerPoint.X, bottomCoordinate, footingRect.LowerPoint.Z),
                    new ModelPoint(footingRect.UpperPoint.X, topCoordinate, footingRect.UpperPoint.Z),
                    ObscuresPlanesBehind: true,
                    FillColor: Color.FromRgb(0xF3, 0xEE, 0xEE),
                    OutlineStyle: DrawingLineStyle.Outline
                );

                planes.AddRange(box);
            }

            return planes.ToArray();
        }


        private void GetFootingInformation(FloorSection floorSection, out List<ModelRect> footingRectangles, out IFootingSpecification footingSpecification, double yOffset = 0.0)
        {
            // STEP 1: Get information about footings
                double footingWidth;
                double footingLength;

                if (floorSection.Building.Validator.TryGetFootingSpecification(floorSection.GetRegionSource<FloorSection>(), FloorFootingType.NoSlab, out footingSpecification))
                {
                    footingWidth = footingSpecification.FootingWidth;
                    footingLength = footingSpecification.FootingLength;
                } 
                else
                {
                    footingWidth = 400.0;
                    footingLength = 400.0;
                }

            // STEP 2: Get information about floor section parent
                var floorSectionParent = floorSection.GetRegionSource<FloorSection>();
                if (floorSectionParent == null)
                {
                    throw new Exception("GetFootingInformation: Cannot get information about floor section parent");
                }

            // STEP 3: Enumerate all supports (columns / mullions etc) in the floor section and 
            //         create a footing "pad" for each one
                
                var floorRect = new ModelRect(floorSection.RearLeftPoint, floorSection.FrontRightPoint);

                var linkedSupports = floorSection.SupportsAbove;
                footingRectangles = new List<ModelRect>(linkedSupports.Count);


                foreach (var linkedSupport in linkedSupports)
                {
                    //ModelPoint supportCenter = new ModelPoint(double.NaN, double.NaN, double.NaN);
                    //try
                    //{
                        //supportCenter = new ModelPoint(
                        //    linkedSupport.GetAxisCoordinate(ModelAxis.X),
                        //    linkedSupport.SupportBottomYCoordinate,
                        //    linkedSupport.GetAxisCoordinate(ModelAxis.Z)
                        //);                        
                    //}
                    //catch (Exception ex)
                    //{
                    //    Debug.Print("WARNING: Invalid Linked Support found in Footings Floor Section");
                    //}

                    if (!linkedSupport.IsRenderable)
                        continue;

                    if (!linkedSupport.SupportRequiresFooting)
                        continue;

                    ModelPoint supportCenter = new ModelPoint(
                            linkedSupport.GetAxisCoordinate(ModelAxis.X),
                            linkedSupport.SupportBottomYCoordinate,
                            linkedSupport.GetAxisCoordinate(ModelAxis.Z)
                        );
                    if (!supportCenter.IsValid)
                        continue;

                    ModelRect footingRect = new ModelRect(
                        new ModelPoint(
                            supportCenter.X - (footingLength / 2.0), 
                            yOffset,
                            supportCenter.Z - (footingWidth / 2.0)
                        ),
                        new ModelPoint(
                            supportCenter.X + (footingLength / 2.0),
                            yOffset,
                            supportCenter.Z + (footingWidth / 2.0)
                        )
                    );


                    // Determine which edges of the section component's region 
                    // parent (building, awning etc) the linked component borders
                    ModelAxisDirection supportOnFloorSectionBorders = ModelAxisDirection.NONE;
                    ModelAxisDirection supportOnFloorSectionParentRegionBorders = ModelAxisDirection.NONE;
                    var floorSectionType = typeof(FloorSection);
                    foreach (var direction in new[] { ModelAxisDirection.Left, ModelAxisDirection.Right, ModelAxisDirection.Rear, ModelAxisDirection.Front })
                    {
                        var linkedSupportGridline = (direction.GetAxis() == ModelAxis.X)
                                                        ? linkedSupport.SupportOriginXGridline
                                                        : linkedSupport.SupportOriginZGridline;

                        if (linkedSupportGridline == floorSectionParent.GetSectionComponentRegionSourceBoundingGridline(direction, floorSectionType))
                            supportOnFloorSectionParentRegionBorders |= direction;

                        if (linkedSupportGridline == floorSection.GetAnchorGridline(direction))
                            supportOnFloorSectionBorders |= direction;
                    }

                    // Determine whether *NOT* to constrain footing to section

                    double floorSectionTopY = floorSection.TopYCoordinate;
                    FloorPart floorSectionPart = floorSection.DefinitionMasterPart;
                    ModelAxis constraintAxes = ModelAxis.X | ModelAxis.Z;

                    if (
                        GetFootingInformation_CanCancelFootingAxisConstraint(floorSection, ModelAxisDirection.Left, footingRect, supportOnFloorSectionBorders, supportOnFloorSectionParentRegionBorders)
                        && GetFootingInformation_CanCancelFootingAxisConstraint(floorSection, ModelAxisDirection.Right, footingRect, supportOnFloorSectionBorders, supportOnFloorSectionParentRegionBorders)
                    )
                    {
                        constraintAxes &= (~ModelAxis.X);
                    }

                    if (
                        GetFootingInformation_CanCancelFootingAxisConstraint(floorSection, ModelAxisDirection.Rear, footingRect, supportOnFloorSectionBorders, supportOnFloorSectionParentRegionBorders)
                        && GetFootingInformation_CanCancelFootingAxisConstraint(floorSection, ModelAxisDirection.Front, footingRect, supportOnFloorSectionBorders, supportOnFloorSectionParentRegionBorders)
                    )
                    {
                        constraintAxes &= (~ModelAxis.Z);
                    }
                        
                    footingRectangles.Add(ModelRect.MoveRectIntoBounds(floorRect, footingRect, constraintAxes));
                }

        }


        private bool GetFootingInformation_CanCancelFootingAxisConstraint(FloorSection floorSection, ModelAxisDirection direction, ModelRect supportFootingRect, ModelAxisDirection supportOnFloorSectionBorders, ModelAxisDirection supportOnFloorSectionRegionParentBorders)
        {
            // STEP 1: Easy Tests
                if (supportOnFloorSectionRegionParentBorders.HasFlag(direction))
                    return false;

                if (!supportOnFloorSectionBorders.HasFlag(direction))
                    return true;

            // STEP 2: Init vars
                var perpendicularAxis = direction.AtHorizontalAngle(90).GetAxis();
                var linkedSpanSide = supportFootingRect.GetSpan(perpendicularAxis);
                double floorSectionTopY = floorSection.TopYCoordinate;
                FloorPart floorSectionPart = floorSection.DefinitionMasterPart;

            // STEP 3: If we have a neighbour next to the support of the same type/height 
            //         then we can cancel the axis constraint
                bool result = false;
                var neighbors = floorSection.GetJoinedNeighbors(direction);
                for (int index = 0; index < neighbors.Count; index++)
                {
                    var neighbor = neighbors[index] as FloorSection;
                    if (neighbor == null)
                        continue;

                    ModelSpan neighborSide = neighbor.GetSpan(perpendicularAxis);
                    if (neighborSide.Overlaps(linkedSpanSide))
                    {
                        if (neighbor.DefinitionMasterPart == floorSectionPart && neighbor.TopYCoordinate.IsEqualToModelDimension(floorSectionTopY))
                        {
                            result = true;
                        }
                        else
                        {
                            result = false;
                            break;
                        }
                    }
                }

            // STEP 4: If there is a wall along the edge of the floor section then do not 
            //         cancel the axis constraint
                result = (result && !floorSection.IsWallAtEdge(direction));

            // RETURN: TRUE if the floor section does not need to be constrained on the specified direction/axis
            return result;
        }

        #endregion Rendering Methods




        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("5D7464F3-EA57-4C47-8FCD-8F99AAE42500");

            public const string CMF_CLASSNAME = "FootingsFloorSupplierPart";

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new FootingsFloorSupplierPart(environment, args);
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
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    BaseId = FloorSupplierPart.EntityType.CMF_CLASSID,

                    Title = "Footings",
                    Description = "Supplier-specific concrete footings (no floor)",
                    EntityTypeClass = typeof(EntityType),

                    IsAbstract = false,
                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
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

            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                //    FootingsFloorSupplierPart windowDef;

                //    windowDef = new FootingsFloorSupplierPart(environment);
                //    windowDef.InitialState = ObjectInitState.New;
                //    windowDef.Width = 1800.0;
                //    windowDef.Height = 1200.0;
                //    windowDef.PartNumber = "S1218";
                //    windowDef.PartTitle = "Sliding Glass Window: 1200h x 1800w";
                //    windowDef.Save();


                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation
        }

    }
}
