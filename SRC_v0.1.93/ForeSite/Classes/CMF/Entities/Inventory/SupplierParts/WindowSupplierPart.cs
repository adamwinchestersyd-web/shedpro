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
using Resolv.WPF;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public sealed class WindowSupplierPart : FixedOpeningSupplierPart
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
        public WindowSupplierPart(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        public override bool IsFixedSize
        {
            get { return true; }
        }


        #region Rendering Methods

        private const double WINDOW_FRAME_THICKNESS = 25.0;
        private const double WINDOW_FRAME_DEPTH = 50.0;

        public override ModelPlane[] GetModelPlanesForOrtho(Opening opening, DrawingLayer layer, DrawingController drawingController)
        {
            // TODO: Set up WindowPart class, to capture pricing and available colours from different suppliers.
            
            // STEP 1: Initialise Result
                var result = new ModelPlane[20];

            // STEP 2: Attempt to get properties of opening
                var windowOpening = opening as Window;
                Color frameColor = (windowOpening != null)
                                       ? MetalFinish.GetDisplayColor(windowOpening.OpeningFinishEffective)
                                       : MetalFinish.ErrorColor;

            // STEP 3: Initialise working variables
                Color handleColor = Colors.DimGray;
                Color glassColor = Colors.LightBlue.AdjustLightnessByFactor(1.1);

                double outsideZ = WINDOW_FRAME_DEPTH/4.0;
                double insideZ = outsideZ - WINDOW_FRAME_DEPTH;

                // Calculate "inner" rectangle coordinates
                ModelPoint innerBL = new ModelPoint(WINDOW_FRAME_THICKNESS, WINDOW_FRAME_THICKNESS, outsideZ);
                ModelPoint innerTL = new ModelPoint(WINDOW_FRAME_THICKNESS, this.Height - WINDOW_FRAME_THICKNESS, outsideZ);

                ModelPoint innerTR = new ModelPoint(this.Width - WINDOW_FRAME_THICKNESS, this.Height - WINDOW_FRAME_THICKNESS, outsideZ);
                ModelPoint innerBR = new ModelPoint(this.Width - WINDOW_FRAME_THICKNESS, WINDOW_FRAME_THICKNESS, outsideZ);

            // STEP 4: Build basic window frame
                // 4a) Start with a box
                    var windowBox = ModelShapes.BuildBox(
                        opening,
                        layer,
                        new ModelPoint(0.0, 0.0, outsideZ),
                        new ModelPoint(this.Width, this.Height, insideZ),
                        ObscuresPlanesBehind: true,
                        FillColor: frameColor,
                        OutlineStyle: DrawingLineStyle.Outline
                    );

                // 4b) Punch hole in front
                    windowBox[(int)ModelShapes.BoxFaceIndex.Front].AddHole(
                        new ModelPoint[]
                        {
                            innerBL,
                            innerTL,
                            innerTR,
                            innerBR
                        }, 
                        DrawingLineStyle.Outline
                        );

                // 4c) Punch Rear
                    windowBox[(int)ModelShapes.BoxFaceIndex.Rear].AddHole(
                        new ModelPoint[]
                        {
                            new ModelPoint(innerBL.X, innerBL.Y, insideZ),
                            new ModelPoint(innerTL.X, innerTL.Y, insideZ),
                            new ModelPoint(innerTR.X, innerTR.Y, insideZ),
                            new ModelPoint(innerBR.X, innerBR.Y, insideZ)
                        },
                        DrawingLineStyle.Outline
                        );

                // 4d) Append basic window frame to result
                    Array.Copy(windowBox, result, windowBox.Length);

            // STEP 5: Add center frame
                // 5a) Generate planes for window divider (center frame)
                    var windowDivider = ModelShapes.BuildBox(
                        opening,
                        layer,
                        new ModelPoint((this.Width - WINDOW_FRAME_THICKNESS) / 2.0, WINDOW_FRAME_THICKNESS, outsideZ + 10.0),
                        new ModelPoint((this.Width + WINDOW_FRAME_THICKNESS) / 2.0, this.Height - WINDOW_FRAME_THICKNESS, insideZ),
                        ObscuresPlanesBehind: true,
                        FillColor: frameColor,
                        OutlineStyle: DrawingLineStyle.Outline
                    );

                // 5b) Append window divider (centre frame) to result
                    Array.Copy(windowDivider, 0, result, windowBox.Length, windowDivider.Length);

            // STEP 6: Append window glass
                double leftPaneRightCoord = (this.Width - WINDOW_FRAME_THICKNESS) / 2.0;
                double leftPaneTopCoord = this.Height - (2 * WINDOW_FRAME_THICKNESS);
                double leftPaneBotCoord = (2 * WINDOW_FRAME_THICKNESS);
                double paneZ = (outsideZ + insideZ) / 2.0;

                // Sliding window has smaller left pane
                result[12] = new ModelPlane(
                    new ModelPoint[]
                        {
                            new ModelPoint(innerBL.X, leftPaneBotCoord, paneZ),
                            new ModelPoint(innerTL.X, leftPaneTopCoord, paneZ),
                            new ModelPoint(leftPaneRightCoord, leftPaneTopCoord, paneZ),
                            new ModelPoint(leftPaneRightCoord, leftPaneBotCoord, paneZ)
                        },
                    faceDirection: ModelAxisDirection.Front,
                    visibilityOptions: ModelPlaneVisibility.DoubleSided,
                    component: opening,
                    drawingLayer: layer,
                    obscuresPlanesBehind: true,
                    fillColor: glassColor
                ); 


                double rightPaneLeftCoord = (this.Width - WINDOW_FRAME_THICKNESS) / 2.0;
                result[13] = new ModelPlane(
                    new ModelPoint[]
                    {
                        new ModelPoint(innerTR.X, innerTR.Y, paneZ),
                        new ModelPoint(innerBR.X, innerBR.Y, paneZ),
                        new ModelPoint(rightPaneLeftCoord, innerBR.Y, paneZ),
                        new ModelPoint(rightPaneLeftCoord, innerTR.Y, paneZ)
                    },
                    faceDirection: ModelAxisDirection.Front,
                    visibilityOptions: ModelPlaneVisibility.DoubleSided,
                    component: opening,
                    drawingLayer: layer,
                    obscuresPlanesBehind: true,
                    fillColor: glassColor
                );

            // STEP 7: Append subclass-specific items
                Color innerFrameColor = frameColor.AdjustLightnessByFactor(0.8);

                double innerFrameOutsideZ = outsideZ - 10.0;
                double innerFrameInsideZ = insideZ + 10.0;

                // 7a) Top Inner Frame (inside and outside)
                    result[14] = new ModelPlane(
                        new ModelPoint[]
                        {
                            new ModelPoint(innerTL.X, innerTL.Y, innerFrameInsideZ),
                            new ModelPoint(leftPaneRightCoord, innerTL.Y, innerFrameInsideZ),
                            new ModelPoint(leftPaneRightCoord, leftPaneTopCoord, innerFrameInsideZ),
                            new ModelPoint(innerTL.X, leftPaneTopCoord, innerFrameInsideZ)
                        },
                        faceDirection: ModelAxisDirection.Rear,
                        visibilityOptions: ModelPlaneVisibility.SingleSided,
                        component: opening,
                        drawingLayer: layer,
                        obscuresPlanesBehind: true,
                        fillColor: innerFrameColor,
                        outlineStyle: DrawingLineStyle.Outline
                    );

                    result[15] = new ModelPlane(
                        new ModelPoint[]
                        {
                            new ModelPoint(innerTL.X, innerTL.Y, innerFrameOutsideZ),
                            new ModelPoint(leftPaneRightCoord, innerTL.Y, innerFrameOutsideZ),
                            new ModelPoint(leftPaneRightCoord, leftPaneTopCoord, innerFrameOutsideZ),
                            new ModelPoint(innerTL.X, leftPaneTopCoord, innerFrameOutsideZ)
                        },
                        faceDirection: ModelAxisDirection.Front,
                        visibilityOptions: ModelPlaneVisibility.SingleSided,
                        component: opening,
                        drawingLayer: layer,
                        obscuresPlanesBehind: true,
                        fillColor: innerFrameColor,
                        outlineStyle: DrawingLineStyle.Outline
                    );

                // 7b) Bottom Inner Frame (inside and outside)
                    result[16] = new ModelPlane(
                        new ModelPoint[]
                        {
                            new ModelPoint(innerBL.X, innerBL.Y, innerFrameInsideZ),
                            new ModelPoint(leftPaneRightCoord, innerBL.Y, innerFrameInsideZ),
                            new ModelPoint(leftPaneRightCoord, leftPaneBotCoord, innerFrameInsideZ),
                            new ModelPoint(innerTL.X, leftPaneBotCoord, innerFrameInsideZ)
                        },
                        faceDirection: ModelAxisDirection.Rear,
                        visibilityOptions: ModelPlaneVisibility.SingleSided,
                        component: opening,
                        drawingLayer: layer,
                        obscuresPlanesBehind: true,
                        fillColor: innerFrameColor,
                        outlineStyle: DrawingLineStyle.Outline
                    );

                    result[17] = new ModelPlane(
                        new ModelPoint[]
                        {
                            new ModelPoint(innerBL.X, innerBL.Y, innerFrameOutsideZ),
                            new ModelPoint(leftPaneRightCoord, innerBL.Y, innerFrameOutsideZ),
                            new ModelPoint(leftPaneRightCoord, leftPaneBotCoord, innerFrameOutsideZ),
                            new ModelPoint(innerTL.X, leftPaneBotCoord, innerFrameOutsideZ)
                        },
                        faceDirection: ModelAxisDirection.Front,
                        visibilityOptions: ModelPlaneVisibility.SingleSided,
                        component: opening,
                        drawingLayer: layer,
                        obscuresPlanesBehind: true,
                        fillColor: innerFrameColor,
                        outlineStyle: DrawingLineStyle.Outline
                    );

            // RETURN: Planes to represent specified size of window, facing front, at 0,0,0.
            return result;
        }

        public override ModelPlane[] GetModelPlanesForPlan(Opening opening, DrawingLayer layer, DrawingController drawingController)
        {
            // STEP 1: Initialise working variables. 
                // Exagerate thickness of window by a factor of two
                double outsideZ = WINDOW_FRAME_DEPTH / 4.0 * 2.0;
                double insideZ = outsideZ - (WINDOW_FRAME_DEPTH * 2.0);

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

                double paneZ = (outsideZ + insideZ) / 2.0;
                //double paneZOutside = (outsideZ + paneZ) / 2.0;
                //double paneZInside = (insideZ + paneZ) / 2.0;
                double paneZOutside = paneZ + 15.0;
                double paneZInside = paneZ - 15.0;


                // Central Divider
                result[0].AddLine(
                    new ModelPoint[]
                    {
                        new ModelPoint(this.Width / 2.0, stackOrder, insideZ),
                        new ModelPoint(this.Width / 2.0, stackOrder, outsideZ)
                    },
                    lineStyle: DrawingLineStyle.Outline,
                    closePath: false
                );

                // Window Glass
                result[0].AddLine(
                    new ModelPoint[]
                    {
                        new ModelPoint(0.0, stackOrder, paneZInside),
                        new ModelPoint(this.Width / 2.0, stackOrder, paneZInside)
                    },
                    lineStyle: DrawingLineStyle.FineDetail,
                    closePath: false
                );

                result[0].AddLine(
                    new ModelPoint[]
                    {
                        new ModelPoint(this.Width, stackOrder, paneZOutside),
                        new ModelPoint(this.Width / 2.0, stackOrder, paneZOutside)
                    },
                    lineStyle: DrawingLineStyle.FineDetail,
                    closePath: false
                );

                result[0].AddLine(
                    new ModelPoint[]
                    {
                        new ModelPoint(0.0, stackOrder, paneZ),
                        new ModelPoint(this.Width, stackOrder, paneZ)
                    },
                    lineStyle: DrawingLineStyle.FineDetail,
                    closePath: false
                );


            return result;            
        }


        //public override void AppendModelPlanesForOrtho(Opening opening, ModelPlaneCollection planes, DrawingController drawingController)
        //{

        //}

        //public override void AppendModelPlanesForPlan(Opening opening, ModelPlaneCollection planes, DrawingController drawingController)
        //{
        //    ModelPlane.RotateOnAxis();
        //}

        //public override bool IsRenderable
        //{
        //    get { return true; }
        //}

        #endregion Rendering Methods



        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("BBD42367-0CCF-4620-8A6B-C8B5D71DD37D");

            public const string CMF_CLASSNAME = "OpeningDefinition.WindowSupplierPart";

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new WindowSupplierPart(environment, args);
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

                        Title = "Window Part",
                        Description = "Supplier-specific window part definition",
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

            //protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier version, CMFEnvironment environment)
            //{
            //    WindowSupplierPart windowDef;

            //    windowDef = new WindowSupplierPart(environment);
            //    windowDef.InitialState = ObjectInitState.New;
            //    windowDef.Width = 900.0;
            //    windowDef.Height = 600.0;
            //    windowDef.PartNumber = "S0609";
            //    windowDef.PartTitle = "Sliding Glass Window: 600h x 900w";
            //    windowDef.Save();

            //    windowDef = new WindowSupplierPart(environment);
            //    windowDef.InitialState = ObjectInitState.New;
            //    windowDef.Width = 1200.0;
            //    windowDef.Height = 600.0;
            //    windowDef.PartNumber = "S0612";
            //    windowDef.PartTitle = "Sliding Glass Window: 600h x 1200w";
            //    windowDef.Save();

            //    windowDef = new WindowSupplierPart(environment);
            //    windowDef.InitialState = ObjectInitState.New;
            //    windowDef.Width = 1500.0;
            //    windowDef.Height = 600.0;
            //    windowDef.PartNumber = "S0615";
            //    windowDef.PartTitle = "Sliding Glass Window: 600h x 1500w";
            //    windowDef.Save();

            //    windowDef = new WindowSupplierPart(environment);
            //    windowDef.InitialState = ObjectInitState.New;
            //    windowDef.Width = 1800.0;
            //    windowDef.Height = 600.0;
            //    windowDef.PartNumber = "S0618";
            //    windowDef.PartTitle = "Sliding Glass Window: 600h x 1800w";
            //    windowDef.Save();


            //    windowDef = new WindowSupplierPart(environment);
            //    windowDef.InitialState = ObjectInitState.New;
            //    windowDef.Width = 900.0;
            //    windowDef.Height = 900.0;
            //    windowDef.PartNumber = "S0909";
            //    windowDef.PartTitle = "Sliding Glass Window: 900h x 900w";
            //    windowDef.Save();

            //    windowDef = new WindowSupplierPart(environment);
            //    windowDef.InitialState = ObjectInitState.New;
            //    windowDef.Width = 1200.0;
            //    windowDef.Height = 900.0;
            //    windowDef.PartNumber = "S0912";
            //    windowDef.PartTitle = "Sliding Glass Window: 900h x 1200w";
            //    windowDef.Save();

            //    windowDef = new WindowSupplierPart(environment);
            //    windowDef.InitialState = ObjectInitState.New;
            //    windowDef.Width = 1500.0;
            //    windowDef.Height = 900.0;
            //    windowDef.PartNumber = "S0915";
            //    windowDef.PartTitle = "Sliding Glass Window: 900h x 1500w";
            //    windowDef.Save();

            //    windowDef = new WindowSupplierPart(environment);
            //    windowDef.InitialState = ObjectInitState.New;
            //    windowDef.Width = 1800.0;
            //    windowDef.Height = 900.0;
            //    windowDef.PartNumber = "S0918";
            //    windowDef.PartTitle = "Sliding Glass Window: 900h x 1800w";
            //    windowDef.Save();


            //    windowDef = new WindowSupplierPart(environment);
            //    windowDef.InitialState = ObjectInitState.New;
            //    windowDef.Width = 900.0;
            //    windowDef.Height = 1200.0;
            //    windowDef.PartNumber = "S12909";
            //    windowDef.PartTitle = "Sliding Glass Window: 1200h x 900w";
            //    windowDef.Save();

            //    windowDef = new WindowSupplierPart(environment);
            //    windowDef.InitialState = ObjectInitState.New;
            //    windowDef.Width = 1200.0;
            //    windowDef.Height = 1200.0;
            //    windowDef.PartNumber = "S12912";
            //    windowDef.PartTitle = "Sliding Glass Window: 1200h x 1200w";
            //    windowDef.Save();

            //    windowDef = new WindowSupplierPart(environment);
            //    windowDef.InitialState = ObjectInitState.New;
            //    windowDef.Width = 1500.0;
            //    windowDef.Height = 1200.0;
            //    windowDef.PartNumber = "S1215";
            //    windowDef.PartTitle = "Sliding Glass Window: 1200h x 1500w";
            //    windowDef.Save();

            //    windowDef = new WindowSupplierPart(environment);
            //    windowDef.InitialState = ObjectInitState.New;
            //    windowDef.Width = 1800.0;
            //    windowDef.Height = 1200.0;
            //    windowDef.PartNumber = "S1218";
            //    windowDef.PartTitle = "Sliding Glass Window: 1200h x 1800w";
            //    windowDef.Save();


            //    return OperationResult.Success | OperationResult.DataChanged;
            //}

            #endregion // Entity Storage Initialisation
        }

    }
}
