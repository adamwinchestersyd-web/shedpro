using System;
using System.Collections.Generic;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.WPF;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public sealed class SlabFloorSupplierPart : FloorSupplierPart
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
        public SlabFloorSupplierPart(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors

        public double Thickness
        {
            get { return this.GetSimplePropertyValue(EntityType.PROPNAME_Thickness, 0.0, loadUnloaded: true, resolveInheritedValues: true); }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_Thickness, value); }
        }


        #region CMF Properties



        #endregion // CMF PRoperties


        #region Rendering Methods

        protected override string DoGetFloorTypeLabel(FloorSection floorSection)
        {
            return String.Format("{0}mm Concrete Slab", this.Thickness);
        }

        public override ModelPlane[] GetModelPlanesForPlan(FloorSection floorSection, DrawingLayer layer, DrawingController drawingController)
        {
            // Calculate positions of opposite corner points
            ModelPoint ptRL = floorSection.RearLeftPoint;
            ModelPoint ptFR = floorSection.FrontRightPoint;

            // Append Plane for Ortho
            ModelPlane plane =
                new ModelPlane(
                    new ModelPoint[] {
                        new ModelPoint(ptRL.X, FloorSection.C_PLAN_Y_ORIGIN, ptRL.Z),
                        new ModelPoint(ptFR.X, FloorSection.C_PLAN_Y_ORIGIN, ptRL.Z),
                        new ModelPoint(ptFR.X, FloorSection.C_PLAN_Y_ORIGIN, ptFR.Z),
                        new ModelPoint(ptRL.X, FloorSection.C_PLAN_Y_ORIGIN, ptFR.Z)
                    },
                    ModelAxisDirection.Top, ModelPlaneVisibility.SingleSided,
                    floorSection, layer, false,
                    Color.FromRgb(225, 225, 225),
                    DrawingLineStyle.NONE
                );
            plane.ShadedIntensity = 0.05 + (.025 * (floorSection.TopYOffset / 50.0));


            bool renderSectionBoundaries =
                (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModeInteractive)
                && (drawingController.DrawingLayers.CurrentLayer == layer);

            DrawingLineStyle outlineStyle = (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModeInteractive) ? DrawingLineStyle.Outline : DrawingLineStyle.FineDetail;
            DrawingLineStyle sectionBoundaryOutlineStyle = renderSectionBoundaries ? DrawingLineStyle.SectionBoundary : DrawingLineStyle.NONE;

            floorSection.AppendSectionOutlinesForPlan(plane, outlineStyle, sectionBoundaryOutlineStyle, outlineStyle, outlineStyle);

            return new ModelPlane[] { plane };
        }

        public override ModelPlane[] GetModelPlanesForOrtho(FloorSection floorSection, DrawingLayer layer, DrawingController drawingController)
        {
            // STEP 1: Calculate positions of opposite corner points
                ModelPoint ptRL = floorSection.RearLeftPoint;
                ptRL.Y = floorSection.BottomYCoordinate;

                ModelPoint ptFR = floorSection.FrontRightPoint;
                ptFR.Y = floorSection.TopYCoordinate;

            // STEP 2: Build box for ortho view, with no outlines
                ModelPlane[] boxPlanes = ModelShapes.BuildBox(
                    floorSection,
                    layer,
                    ptRL,
                    ptFR,
                    true, Color.FromRgb(0xF3, 0xEE, 0xEE), DrawingLineStyle.NONE
                );

            // STEP 3: Decorate box with outlines where required (at edges which do not join other neighbours)
                //YingZ: ModelShapes.BuildBox uilds a box with plane index X facing as such
                //0 - Rear, 1 - Front, 2 - Left, 3 - Right.
                //I'm going to rely on floorSection convension for now - but think about having the planes build 
                //manually here to improve integrity?

                ModelPoint ptRLB = floorSection.RearLeftPoint;
                ModelPoint ptRRB = floorSection.RearRightPoint;
                ModelPoint ptFLB = floorSection.FrontLeftPoint;
                ModelPoint ptFRB = floorSection.FrontRightPoint;
                ptRLB.Y = floorSection.BottomYCoordinate;
                ptRRB.Y = floorSection.BottomYCoordinate;
                ptFLB.Y = floorSection.BottomYCoordinate;
                ptFRB.Y = floorSection.BottomYCoordinate;

                ModelPoint ptRLT = floorSection.RearLeftPoint;
                ModelPoint ptRRT = floorSection.RearRightPoint;
                ModelPoint ptFLT = floorSection.FrontLeftPoint;
                ModelPoint ptFRT = floorSection.FrontRightPoint;

                ptRLT.Y = floorSection.TopYCoordinate;
                ptRRT.Y = floorSection.TopYCoordinate;
                ptFLT.Y = floorSection.TopYCoordinate;
                ptFRT.Y = floorSection.TopYCoordinate;

                //First of all, the horizontal top and bottom lines for all sides
                boxPlanes[0].AddLine(new ModelPoint[] { ptRLB, ptRRB }, DrawingLineStyle.Outline, false);
                boxPlanes[0].AddLine(new ModelPoint[] { ptRLT, ptRRT }, DrawingLineStyle.Outline, false);

                boxPlanes[1].AddLine(new ModelPoint[] { ptFLB, ptFRB }, DrawingLineStyle.Outline, false);
                boxPlanes[1].AddLine(new ModelPoint[] { ptFLT, ptFRT }, DrawingLineStyle.Outline, false);

                boxPlanes[2].AddLine(new ModelPoint[] { ptRLB, ptFLB }, DrawingLineStyle.Outline, false);
                boxPlanes[2].AddLine(new ModelPoint[] { ptRLT, ptFLT }, DrawingLineStyle.Outline, false);

                boxPlanes[3].AddLine(new ModelPoint[] { ptRRB, ptFRB }, DrawingLineStyle.Outline, false);
                boxPlanes[3].AddLine(new ModelPoint[] { ptRRT, ptFRT }, DrawingLineStyle.Outline, false);

                //Vertical lines
                ModelPoint jointFront;
                ModelPoint jointRear;
                ModelPoint jointLeft;
                ModelPoint jointRight;


                // 3a) Left
                    jointFront = ptFLB;
                    jointRear = ptRLB;
                    if (floorSection.LeftJoinedNeighbors != null)
                    {
                        foreach (SectionComponent neighbour in floorSection.LeftJoinedNeighbors)
                        {
                            var neighborFloor = neighbour as FloorSection;
                            if (neighborFloor == null)
                                continue;

                            if (neighborFloor.DefinitionMasterPart != floorSection.DefinitionMasterPart)
                                continue;

                            jointFront.Y = neighbour.TopYCoordinate;
                            jointRear.Y = neighbour.TopYCoordinate;
                        }
                    }
                    boxPlanes[0].AddLine(new ModelPoint[] { ptRLT, jointRear }, DrawingLineStyle.Outline, false);
                    boxPlanes[1].AddLine(new ModelPoint[] { ptFLT, jointFront }, DrawingLineStyle.Outline, false);


                // 3b) Right
                    jointFront = ptFRB;
                    jointRear = ptRRB;
                    if (floorSection.RightJoinedNeighbors != null)
                    {
                        //jointFront.Y = (RightNeighbours[0] as FloorSection).Thickness;
                        //jointRear.Y = (RightNeighbours[0] as FloorSection).Thickness;
                        foreach (SectionComponent neighbour in floorSection.RightJoinedNeighbors)
                        {
                            var neighborFloor = neighbour as FloorSection;
                            if (neighborFloor == null)
                                continue;

                            if (neighborFloor.DefinitionMasterPart != floorSection.DefinitionMasterPart)
                                continue;

                            //jointFront.Y = (neighbour as FloorSection).Thickness;
                            //jointRear.Y = (neighbour as FloorSection).Thickness;
                            jointFront.Y = neighbour.TopYCoordinate;
                            jointRear.Y = neighbour.TopYCoordinate;
                        }
                    }
                    boxPlanes[0].AddLine(new ModelPoint[] { ptRRT, jointRear }, DrawingLineStyle.Outline, false);
                    boxPlanes[1].AddLine(new ModelPoint[] { ptFRT, jointFront }, DrawingLineStyle.Outline, false);

                // 3c) Front
                    jointLeft = ptFLB;
                    jointRight = ptFRB;
                    if (floorSection.FrontJoinedNeighbors != null)
                    {
                        //jointFront.Y = (FrontNeighbours[0] as FloorSection).Thickness;
                        //jointRear.Y = (FrontNeighbours[0] as FloorSection).Thickness;
                        foreach (SectionComponent neighbour in floorSection.FrontJoinedNeighbors)
                        {
                            var neighborFloor = neighbour as FloorSection;
                            if (neighborFloor == null)
                                continue;

                            if (neighborFloor.DefinitionMasterPart != floorSection.DefinitionMasterPart)
                                continue;

                            jointLeft.Y = neighbour.TopYCoordinate;
                            jointRight.Y = neighbour.TopYCoordinate;
                        }
                    }
                    boxPlanes[2].AddLine(new ModelPoint[] { ptFLT, jointLeft }, DrawingLineStyle.Outline, false);
                    boxPlanes[3].AddLine(new ModelPoint[] { ptFRT, jointRight }, DrawingLineStyle.Outline, false);

                // 3d) Rear
                    jointLeft = ptRLB;
                    jointRight = ptRRB;
                    if (floorSection.RearJoinedNeighbors != null)
                    {
                        //jointFront.Y = (RearNeighbours[0] as FloorSection).Thickness;
                        //jointRear.Y = (RearNeighbours[0] as FloorSection).Thickness;
                        foreach (SectionComponent neighbour in floorSection.RearJoinedNeighbors)
                        {
                            var neighborFloor = neighbour as FloorSection;
                            if (neighborFloor == null)
                                continue;

                            if (neighborFloor.DefinitionMasterPart != floorSection.DefinitionMasterPart)
                                continue;

                            jointLeft.Y = neighbour.TopYCoordinate;
                            jointRight.Y = neighbour.TopYCoordinate;
                        }
                    }
                    boxPlanes[2].AddLine(new ModelPoint[] { ptRLT, jointLeft }, DrawingLineStyle.Outline, false);
                    boxPlanes[3].AddLine(new ModelPoint[] { ptRRT, jointRight }, DrawingLineStyle.Outline, false);

            // RETURN: Array of box planes
            return boxPlanes;
        }

        #endregion Rendering Methods



        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_SchemaId = new Guid("0A462D6D-0C92-4A88-BCDD-9F2D9183613C");
            public const string CMF_SchemaName = "ForeSite.Inventory.SlabFloorSupplierPart";


            public static readonly Guid CMF_CLASSID = new Guid("FB54A672-E2C4-4D83-9D26-5CA90DEBA4A1");
            public const string CMF_CLASSNAME = "ForeSite.Inventory.SlabFloorSupplierPart";


            public static readonly Guid PROPID_Thickness = new Guid("D0A9D811-59D1-4BEC-BBA1-A401EE67C409");
            public static readonly string PROPNAME_Thickness = "SlabFloorSupplierPart.Thickness";

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new SlabFloorSupplierPart(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }


            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_Thickness,
                        Domain = environment.Root,
                        Name = PROPNAME_Thickness,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,
                    }.Save();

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
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                    new Resolv.CMF.Schema.Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Slab Floor",
                        Description = "Properties specific to slab floors",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_Thickness],
                            }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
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

                    SchemataList = new[]
                    {
                        environment.Schemata[CMF_SchemaId],
                    },

                    Title = "Concrete Slab Floor",
                    Description = "Supplier-specific concrete slab definition",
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
                //    SlabFloorSupplierPart windowDef;

                //    windowDef = new SlabFloorSupplierPart(environment);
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
