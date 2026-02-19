using System;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public class PADoorSupplierPart : FixedOpeningSupplierPart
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
        public PADoorSupplierPart(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        public override bool IsFixedSize
        {
            get { return true; }
        }


        #region Rendering Methods

        private const double DOOR_FRAME_DEPTH = 50.0;
        private const double DOOR_DEPTH = 30.0;
        private const double DOOR_CLEARANCE = 5.0;

        private const double DOOR_INSIDE_LIP = 30.0;
        private const double DOOR_INSIDE_CROSSBRACE = 150.0;

        private const double DOOR_HANDLE_CENTER_Y = 935.0;
        private const double DOOR_HANDLE_HEIGHT = 25.0;

        private const double DOOR_BRACING_HEIGHT = DOOR_HANDLE_CENTER_Y - DOOR_INSIDE_LIP - (DOOR_INSIDE_CROSSBRACE * 2.0);

        public override ModelPlane[] GetModelPlanesForOrtho(Opening opening, DrawingLayer layer, DrawingController drawingController)
        {
            // STEP 1: Check state
                var openingDoor = opening as PADoor;
                if (openingDoor == null)
                    return null;

            // STEP 2: Initialise Result
                var result = new ModelPlane[19];

            // STEP 3: Initialise working variables
                // 3a) Attempt to determine user-specified door colour
                    Color doorColor = MetalFinish.GetDisplayColor(openingDoor.OpeningFinishEffective);
                    Color handleColor = Colors.Silver;

                // 3b) Points of interest
                    double outsideZ = -DOOR_FRAME_DEPTH + DOOR_DEPTH;
                    double insideZ = outsideZ - DOOR_DEPTH;

                    ModelPoint ptDoorTopRightInside = new ModelPoint(this.Width - (2 * DOOR_CLEARANCE), this.Height - (2 * DOOR_CLEARANCE), insideZ);
                    ModelPoint ptDoorBottomLeftOutside = new ModelPoint(DOOR_CLEARANCE, DOOR_CLEARANCE, outsideZ);

            // STEP 4: Build Door
                // 4a) Start with a box (for door)
                    var doorBox = ModelShapes.BuildBox(
                        opening,
                        layer,
                        ptDoorBottomLeftOutside,
                        ptDoorTopRightInside,
                        ObscuresPlanesBehind: true,
                        FillColor: doorColor,
                        OutlineStyle: DrawingLineStyle.Outline
                    );

                    doorBox[(int)ModelShapes.BoxFaceIndex.Rear].AddHole(new ModelPoint[]
                        {
                            new ModelPoint(ptDoorBottomLeftOutside.X + DOOR_INSIDE_LIP, ptDoorTopRightInside.Y - (2.0 * DOOR_INSIDE_CROSSBRACE), insideZ), 
                            new ModelPoint(ptDoorBottomLeftOutside.X + DOOR_INSIDE_LIP, ptDoorTopRightInside.Y - DOOR_INSIDE_LIP, insideZ), 
                            new ModelPoint(ptDoorTopRightInside.X - DOOR_INSIDE_LIP, ptDoorTopRightInside.Y - DOOR_INSIDE_LIP, insideZ), 
                            new ModelPoint(ptDoorTopRightInside.X - DOOR_INSIDE_LIP, ptDoorTopRightInside.Y - (2.0 * DOOR_INSIDE_CROSSBRACE), insideZ), 
                        },
                        DrawingLineStyle.Outline
                    );
                    doorBox[(int)ModelShapes.BoxFaceIndex.Rear].AddHole(new ModelPoint[]
                        {
                            new ModelPoint(ptDoorBottomLeftOutside.X + DOOR_INSIDE_LIP, ptDoorBottomLeftOutside.Y + DOOR_INSIDE_CROSSBRACE, insideZ), 
                            new ModelPoint(ptDoorBottomLeftOutside.X + DOOR_INSIDE_LIP, ptDoorBottomLeftOutside.Y + DOOR_INSIDE_LIP, insideZ), 
                            new ModelPoint(ptDoorTopRightInside.X - DOOR_INSIDE_LIP, ptDoorBottomLeftOutside.Y + DOOR_INSIDE_LIP, insideZ), 
                            new ModelPoint(ptDoorTopRightInside.X - DOOR_INSIDE_LIP, ptDoorBottomLeftOutside.Y + DOOR_INSIDE_CROSSBRACE, insideZ), 
                        },
                        DrawingLineStyle.Outline
                    );
                    doorBox[(int)ModelShapes.BoxFaceIndex.Rear].AddHole(new ModelPoint[]
                        {
                            new ModelPoint(ptDoorBottomLeftOutside.X + DOOR_INSIDE_LIP, ptDoorTopRightInside.Y - (3.0 * DOOR_INSIDE_CROSSBRACE), insideZ), 
                            new ModelPoint(ptDoorBottomLeftOutside.X + DOOR_INSIDE_LIP, DOOR_HANDLE_CENTER_Y + (DOOR_INSIDE_CROSSBRACE / 2.0), insideZ), 
                            new ModelPoint(ptDoorTopRightInside.X - DOOR_INSIDE_LIP, DOOR_HANDLE_CENTER_Y + (DOOR_INSIDE_CROSSBRACE / 2.0), insideZ), 
                            new ModelPoint(ptDoorTopRightInside.X - DOOR_INSIDE_LIP, ptDoorTopRightInside.Y - (3.0 * DOOR_INSIDE_CROSSBRACE), insideZ), 
                        },
                        DrawingLineStyle.Outline
                    );
                    doorBox[(int)ModelShapes.BoxFaceIndex.Rear].AddHole(new ModelPoint[]
                        {
                            new ModelPoint(ptDoorBottomLeftOutside.X + DOOR_INSIDE_LIP, ptDoorBottomLeftOutside.Y + (2.0 * DOOR_INSIDE_CROSSBRACE), insideZ), 
                            new ModelPoint(ptDoorBottomLeftOutside.X + DOOR_INSIDE_LIP, DOOR_HANDLE_CENTER_Y - (DOOR_INSIDE_CROSSBRACE / 2.0), insideZ), 
                            new ModelPoint(ptDoorTopRightInside.X - DOOR_INSIDE_LIP, DOOR_HANDLE_CENTER_Y - (DOOR_INSIDE_CROSSBRACE / 2.0), insideZ), 
                            new ModelPoint(ptDoorTopRightInside.X - DOOR_INSIDE_LIP, ptDoorBottomLeftOutside.Y + (2.0 * DOOR_INSIDE_CROSSBRACE), insideZ), 
                        },
                        DrawingLineStyle.Outline
                    );
                    //doorBox[(int)ModelShapes.BoxFaceIndex.Front].VisibilityOptions = ModelPlaneVisibility.DoubleSided;
                    Array.Copy(doorBox, result, doorBox.Length);

                // 4b) Outside Handle
                    var handleX = (openingDoor.HingeSide == OpeningSide.Right)
                                        ? this.Width - DOOR_CLEARANCE - 160.0
                                        : DOOR_CLEARANCE + 60.0;

                    var handleBox = ModelShapes.BuildBox(
                        opening,
                        layer,
                        new ModelPoint(handleX, DOOR_HANDLE_CENTER_Y + (DOOR_HANDLE_HEIGHT / 2.0), outsideZ),
                        new ModelPoint(handleX + 100.0, DOOR_HANDLE_CENTER_Y - (DOOR_HANDLE_HEIGHT / 2.0), outsideZ + 50.0),
                        ObscuresPlanesBehind: true,
                        FillColor: handleColor,
                        OutlineStyle: DrawingLineStyle.Outline
                    );
                    Array.Copy(handleBox, 0, result, doorBox.Length, handleBox.Length);

                // 4c) Inside Handle
                    var insidehandleBox = ModelShapes.BuildBox(
                        opening,
                        layer,
                        new ModelPoint(handleX, DOOR_HANDLE_CENTER_Y + (DOOR_HANDLE_HEIGHT / 2.0), insideZ),
                        new ModelPoint(handleX + 100.0, DOOR_HANDLE_CENTER_Y - (DOOR_HANDLE_HEIGHT / 2.0), insideZ - 50.0),
                        ObscuresPlanesBehind: true,
                        FillColor: handleColor,
                        OutlineStyle: DrawingLineStyle.Outline
                    );
                    Array.Copy(insidehandleBox, 0, result, doorBox.Length + handleBox.Length, insidehandleBox.Length);

                // 3c) Inside face of door (raw sheetmetal)
                result[18] = new ModelPlane(
                    new ModelPoint[]
                        {
                            new ModelPoint(ptDoorTopRightInside.X, ptDoorTopRightInside.Y, outsideZ - 1.0), 
                            new ModelPoint(ptDoorBottomLeftOutside.X, ptDoorTopRightInside.Y, outsideZ - 1.0), 
                            new ModelPoint(ptDoorBottomLeftOutside.X, ptDoorBottomLeftOutside.Y, outsideZ - 1.0), 
                            new ModelPoint(ptDoorTopRightInside.X, ptDoorBottomLeftOutside.Y, outsideZ - 1.0), 
                        }, 
                        ModelAxisDirection.Rear, 
                        ModelPlaneVisibility.SingleSided, 
                        opening, 
                        layer, 
                        true, 
                        Colors.LightGray
                    );



            // RETURN: Planes to represent specified size of window, facing front, at 0,0,0.
            return result;
        }

        public override ModelPlane[] GetModelPlanesForPlan(Opening opening, DrawingLayer layer, DrawingController drawingController)
        {
            // STEP 1: Initialise working variables. 
                var openingDoor = opening as PADoor;
                if (openingDoor == null)
                    return null;

                double outsideZ = -DOOR_FRAME_DEPTH / 4.0;
                double insideZ = outsideZ - DOOR_DEPTH;

                double stackOrder = 1000.0;

                var result = new ModelPlane[1];



            // STEP 2: Build basic window outline
                result[0] = new ModelPlane(
                                new ModelPoint[]
                                {
                                    new ModelPoint(0.0, stackOrder, insideZ),
                                    new ModelPoint(0.0, stackOrder, outsideZ),
                                    new ModelPoint(this.Width, stackOrder, outsideZ),
                                    new ModelPoint(this.Width, stackOrder, insideZ),
                                },
                                faceDirection: ModelAxisDirection.Top,
                                visibilityOptions: ModelPlaneVisibility.SingleSided,
                                component: opening,
                                drawingLayer: layer,
                                obscuresPlanesBehind: true,
                                fillColor:Colors.White,
                                outlineStyle:DrawingLineStyle.Outline
                            );

            // STEP 3: Determine hinge point and rotation angle to show door 45 degrees ajar
                double hingeX = (openingDoor.HingeSide == OpeningSide.Right) ? 0.0 : this.Width;
                double rotationAngle = (openingDoor.HingeSide == OpeningSide.Right) ? 45.0 : -45.0;

            // STEP 3: Rotate door
                ModelPlane.Rotate(result, new ModelPoint(hingeX, stackOrder, outsideZ), 0.0, rotationAngle, 0.0);

            return result;
        }


        #endregion Rendering Methods



        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("51170420-148C-43C4-B65B-805EA4B3CBFC");

            public const string CMF_CLASSNAME = "OpeningDefinition.PADoorSupplierPart";

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new PADoorSupplierPart(environment, args);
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

                        BaseId = FixedOpeningSupplierPart.EntityType.CMF_CLASSID,

                        Title = "PA Door Part",
                        Description = "Supplier-specific personal access door definition",
                        EntityTypeClass = typeof(EntityType),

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

			#endregion // Entity Storage Initialisation
        }

    }
}
