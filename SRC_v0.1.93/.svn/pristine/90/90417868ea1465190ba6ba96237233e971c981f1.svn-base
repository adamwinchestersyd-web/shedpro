using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using ForeSite.CMF.AccessControl;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Entities.Projects;
using ForeSite.CMF.Entities.Quotations;
using ForeSite.Designer.BuildingModel.CMFSchema;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.MaterialList.CMFSchema;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.CMF.Schema;

using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;

using ForeSite.CMF.Entities;
using Resolv.Extensions.System;
using Attribute = ForeSite.CMF.Entities.Inventory.Attributes.Attribute;

// Disable Obselete Warnings - this file is full of obsolute method usages for schema initialisation
// (612: Obsolete without message, 618: Obsolete with message)
#pragma warning disable 612, 618

namespace ForeSite.CMF.Storage
{
    public sealed class FSBuildingModelSchemaV1 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier(FSBuildingModelSchema.SchemaName, 1, 1);


        #region Constructor

        public FSBuildingModelSchemaV1(bool isActiveVersion)
            : base(Identifier, StorageSchemaIdentifier.Empty, isActiveVersion)
        {

        }

        #endregion


        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any additional tables
            return OperationResult.Success;
        }


        protected override OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Call on default initialiser (to initialise tables / indexes etc)
                OperationResult resultBase = base.DoInitialize(environment, status);
                if (!resultBase.IsSuccess())
                    return resultBase;


            // STEP 2: Initialise shared schemata
                InitializeSchema(WallSupportSchema.Initializer, status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                InitializeSchema(EnclosableWallSupportSchema.Initializer, status, environment);

            // STEP 3: Create CMF Entity Schema for ForeSite Entities
                // 3a) Common Objects
                InitializeEntityClass_DimensionLock(status, environment);
                InitializeEntityClass_GirtPosition(status, environment);

                // 3b) Quotation
                InitializeEntityType<QuotationLineItem.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                InitializeEntityType<Quotation.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);

                // 3c) Building Model Classes
                InitializeEntityClass_Component(status, environment);
                    InitializeEntityClass_DimensionedComponent(status, environment);

                    InitializeEntityClass_GridAxis(status, environment);

                    InitializeEntityClass_Gridline(status, environment);
                        InitializeEntityClass_BoundGridline(status, environment);
                        InitializeEntityClass_SimpleGridline(status, environment);

                        InitializeEntityClass_Building(status, environment);

                        InitializeEntityClass_SectionComponent(status, environment);
                            InitializeEntityClass_FloorSection(status, environment);

                        // Complete shared schema initialisation for WallSupport Schema (relies on FloorSection class existing)
                        InitializeSchema(WallSupportSchema.Initializer, status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);

                        InitializeEntityType<LinearRunComponent.EntityType>(status, environment, StorageSchemaInitializeArgs.ALL);

                        InitializeEntityClass_Girt(status, environment);

                        InitializeEntityType<WallSheet.EntityType>(status, environment, StorageSchemaInitializeArgs.ALL);
                        InitializeEntityType<Gutter.EntityType>(status, environment, StorageSchemaInitializeArgs.ALL);

                        InitializeEntityClass_Grid(status, environment);

                        InitializeEntityClass_Mullion(status, environment);

                        InitializeEntityClass_Opening(status, environment);
                            InitializeEntityType<OpeningResizable.EntityType>(status, environment, StorageSchemaInitializeArgs.ALL);
                                InitializeEntityClass_Opening_RAD(status, environment);
                                InitializeEntityClass_Opening_ClearOpening(status, environment);
                            InitializeEntityClass_Opening_FixedOpening(status, environment);
                                InitializeEntityType<Window.EntityType>(status, environment, StorageSchemaInitializeArgs.ALL);
                                InitializeEntityClass_Opening_PADoor(status, environment);
                                InitializeEntityType<SlidingGlassDoor.EntityType>(status, environment, StorageSchemaInitializeArgs.ALL);

                        InitializeEntityClass_OpeningMullion(status, environment);

                        InitializeEntityClass_PortalFrame(status, environment);

                        InitializeEntityClass_Purlin(status, environment);

                        InitializeEntityClass_WallCorner(status, environment);
                    
                        InitializeEntityClass_Awning(status, environment);
                            InitializeEntityClass_BarnAwning(status, environment);
                            InitializeEntityClass_StandardAwning(status, environment);

                        InitializeEntityClass_AwningFrame(status, environment);
                            InitializeEntityClass_BarnAwningFrame(status, environment);
                            InitializeEntityClass_StandardAwningFrame(status, environment);

                        InitializeEntityClass_AwningSupport(status, environment);
                        InitializeEntityClass_AwningColumn(status, environment);                
                            InitializeEntityClass_AwningRakingBeam(status, environment);                   

                        InitializeEntityClass_Support(status, environment);
                            InitializeEntityType<Column.EntityType>(status, environment);
                            InitializeEntityClass_RakingBeam(status, environment);

                        InitializeEntityClass_Wall(status, environment);
                            InitializeEntityClass_EndWall(status, environment);
                                InitializeEntityClass_GableInfill(status, environment);
                            InitializeEntityClass_SideWall(status, environment);
                                InitializeEntityClass_TopSideWall(status, environment);

                        InitializeEntityClass_WallSpan(status, environment);
                            InitializeEntityClass_SideWallSpan(status, environment);
                            InitializeEntityClass_EndWallSpan(status, environment);



                        InitializeEntityClass_AnchorLink(status, environment);

                // 3d) Building Design Resource (link between Project and Building Model)
                    InitializeEntityType<BuildingDesignResource.EntityType>(status, environment, StorageSchemaInitializeArgs.ALL);

                // 3e) Complete Quotation initialisation (circular dependencies on BuildingDesignResource)
                    InitializeEntityType<QuotationLineItem.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                    InitializeEntityType<Quotation.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);

                // 3e) Materials List
                    InitializeEntityType<MaterialList.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);

                    InitializeSchema(OptionsSchema.PartUsageMetalFinish, status, environment);
                    InitializeSchema(OptionsSchema.PartUsageOpeningSize, status, environment);
                    //InitializeEntityType<PartUsageOption.EntityType>(environment);
                    InitializeEntityType<PartUsage.EntityType>(status, environment);
                        InitializeEntityType<OpeningPartUsage.EntityType>(status, environment);
                            InitializeEntityType<RadPartUsage.EntityType>(status, environment);
                        InitializeEntityType<GenericPartUsage.EntityType>(status, environment);
                        InitializeEntityType<FlashingPartUsage.EntityType>(status, environment);
                        InitializeEntityType<FixingPartUsage.EntityType>(status, environment);
                        InitializeEntityType<SheetMetalPartUsage.EntityType>(status, environment);

                    InitializeEntityType<MaterialList.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);

            // STEP 5: Create base data

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;

        }

        private void InitializeEntityClass_OpeningMullion(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property openingEndProperty = Property.NewProperty(
                  environment,
                  OpeningMullion.EntityType.PROPID_OpeningEnd,
                  environment.Root, OpeningMullion.EntityType.PROPNAME_OpeningEnd,
                  SimplePropertyType.Instance, EnumValueType.Instance,
                  PropertyScope.Entity, PropertyStorageType.CLRStorage, "OpeningEnd",
                  new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Opening End",
                        Description = "Specifies which end of the parent opening this opening mullion is associated with",
                        IsUserVisible = false,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsOptional = false,
                        IsGroupSettable = false,
                        ValueSettings = new EnumValueSettings(environment, typeof(WallEnd)),
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                    },
                  true
            );

            Property materialProperty = Property.NewProperty(
                  environment,
                  OpeningMullion.EntityType.PROPID_Profile,
                  environment.Root, OpeningMullion.EntityType.PROPNAME_Profile,
                  SimplePropertyType.Instance, EntityLinkValueType.Instance,
                  PropertyScope.Entity, PropertyStorageType.CLRStorage, "Profile",
                  new SimplePropertySettings(environment)
                  {
                      InitialState = ObjectInitState.New,
                      Title = "Material",
                      Description = "Specifies the metal profile used to construct this mullion",
                      IsUserVisible = true,
                      IsUserEditable = false,
                      IsReadOnly = false,
                      IsOptional = false,
                      IsGroupSettable = false,
                      ValueSettings = new EntityValueSettings(environment) { InitialState = ObjectInitState.New, AllowedClassName = ZSectionSteel.EntityType.CMF_ClassName, IsOptional = true },
                      DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                  },
                  true
            );

            Schema openingMullionSchema = Schema.NewSchema(
                environment,
                OpeningMullion.EntityType.CMF_SCHEMAID,
                environment.Root, OpeningMullion.EntityType.CMF_CLASSNAME,
                "Opening Mullion", "Opening Mullion",
                new Property[]
                    {
                        openingEndProperty,
                        materialProperty
                    },
                true
                );


            // STEP 1: Initialise class
            Class baseClass = environment.Classes[Component.EntityType.CMF_CLASSID];
            Class.NewClass(
                OpeningMullion.EntityType.CMF_CLASSID,
                environment.Root, OpeningMullion.EntityType.CMF_CLASSNAME,
                "Opening Mullion", "Base class for mullions (usually jambs) used to support either side of an opening",
                baseClass, typeof(OpeningMullion.EntityType),
                new Schema[]
                    {
                        openingMullionSchema,
                        environment.Schemata[WallSupportSchema.CMF_SchemaId]
                    },
                true
                );
        }


        private void InitializeEntityClass_Awning(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property indexProperty = Property.NewProperty(
                environment,
                Awning.EntityType.PROPID_Index,
                environment.Root, Awning.EntityType.PROPNAME_Index,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Index",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Index", "", false, false, false, false, false, null),
                true
                );

            Property leftFrameProperty = Property.NewProperty(
                environment,
                Awning.EntityType.PROPID_LeftFrame,
                environment.Root, Awning.EntityType.PROPNAME_LeftFrame,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "LeftFrame",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Left Portal Frame", "", true, false, false, false, false, null),
                true
                );

            Property rightFrameProperty = Property.NewProperty(
                environment,
                Awning.EntityType.PROPID_RightFrame,
                environment.Root, Awning.EntityType.PROPNAME_RightFrame,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "RightFrame",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Right Portal Frame", "", true, false, false, false, false, null),
                true
                );

            Property widthProperty = Property.NewProperty(
                environment,
                Awning.EntityType.PROPID_Width,
                environment.Root, Awning.EntityType.PROPNAME_Width,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Width",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Awning Width", "", true, true, false, true, false, null),
                true
                );

            Property orientationProperty = Property.NewProperty(
                environment,
                Awning.EntityType.PROPID_Orientation,
                environment.Root, Awning.EntityType.PROPNAME_Orientation,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Orientation",
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Orientation",
                    Description = "Specifies which side of the shed the awning is attached to",
                    IsUserEditable = false,
                    IsUserVisible = false,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    IsOptional = false,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        ValuesList = new NamedValue<int>[]
                                    {
                                        new NamedValue<int>((int)ModelAxisDirection.Front, ModelAxisDirection.Front.ToString(), ""), 
                                        new NamedValue<int>((int)ModelAxisDirection.Rear, ModelAxisDirection.Rear.ToString(), ""), 
                                    },
                        DefaultValueNative = (int)ModelAxisDirection.Front,
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                },
                true
                );

            Property gridlineInnerProperty = Property.NewProperty(
                environment,
                Awning.EntityType.PROPID_GridlineInner,
                environment.Root, Awning.EntityType.PROPNAME_GridlineInner,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineInner",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Inner Gridline", "Depends on the awning's orientation, this will be the same as either the building's Rear or Front Gridline", false, false, false, false, true, null),
                true
                );

            Property gridlineOuterProperty = Property.NewProperty(
                environment,
                Awning.EntityType.PROPID_GridlineOuter,
                environment.Root, Awning.EntityType.PROPNAME_GridlineOuter,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,          // This gridline may be shared between multiple awnings
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineOuter",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Outer Gridline", "Defines the 'outside' edge of the awning on Z axis", true, false, false, false, true, null),
                true
                );

            Property gridlineLeftProperty = Property.NewProperty(
                environment,
                Awning.EntityType.PROPID_GridlineLeft,
                environment.Root, Awning.EntityType.PROPNAME_GridlineLeft,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineLeft",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Left Gridline", "Defines the left edge of the awning on X axis. Also the awning's left portal frame's X Gridline", true, false, false, false, true, null),
                true
                );

            Property gridlineRightProperty = Property.NewProperty(
                environment,
                Awning.EntityType.PROPID_GridlineRight,
                environment.Root, Awning.EntityType.PROPNAME_GridlineRight,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineRight",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Right Gridline", "Defines the right edge of the awning. Also the awning's right portal frame's X Gridline", true, false, false, false, true, null),
                true
                );

            Property gridlineBottomProperty = Property.NewProperty(
                environment,
                Awning.EntityType.PROPID_GridlineBottom,
                environment.Root, Awning.EntityType.PROPNAME_GridlineBottom,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineBottom",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Bottom Gridline", "This is the same gridline as main building's Bottom Gridline", false, false, false, false, true, null),
                true
                );

            Property gridlineEaveProperty = Property.NewProperty(
                environment,
                Awning.EntityType.PROPID_GridlineEave,
                environment.Root, Awning.EntityType.PROPNAME_GridlineEave,          
                SimplePropertyType.Instance, EntityChildValueType.Instance,         // This is not a shared gridline
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineEave", 
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Eave Gridline", "Defines the height of the roof at outside edge of the awning", false, false, false, false, true, null),
                true
                );

            Property gridlineApexProperty = Property.NewProperty(
                environment,
                Awning.EntityType.PROPID_GridlineApex,
                environment.Root, Awning.EntityType.PROPNAME_GridlineApex,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,          // This may be a shared gridline
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineApex",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Apex Gridline", "Defines the height of the roof at outside edge of the awning", false, false, false, false, true, null),
                true
                );

            Schema awningSchema = Schema.NewSchema(
                environment,
                Awning.EntityType.CMF_SCHEMAID,
                environment.Root, Awning.EntityType.CMF_CLASSNAME,
                "Awning", "Awning properties",
                new Property[]
                    {
                        indexProperty,
                        leftFrameProperty,
                        rightFrameProperty,
                        widthProperty,
                        orientationProperty,
                        gridlineInnerProperty,
                        gridlineOuterProperty,
                        gridlineLeftProperty,
                        gridlineRightProperty,
                        gridlineBottomProperty,
                        gridlineEaveProperty,
                        gridlineApexProperty
                    },
                true
            );

            Class dimentionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                Awning.EntityType.CMF_CLASSID,
                environment.Root, Awning.EntityType.CMF_CLASSNAME,
                "Awning", "Awning",
                dimentionedComponentClass, typeof(Awning.EntityType),
                new Schema[]
                    {
                        awningSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_AwningColumn(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Class awningSupportClass = environment.Classes[AwningSupport.EntityType.CMF_CLASSID];
            Class.NewClass(
                AwningColumn.EntityType.CMF_CLASSID,
                environment.Root, AwningColumn.EntityType.CMF_CLASSNAME,
                "Awning Column", "An Awning Column is a single support at the end of an awning frame. Each awning contains two or more frames, located in line with the building's portal frames",
                awningSupportClass, typeof(AwningColumn.EntityType),
                new Schema[]
                    {
                        environment.Schemata[WallSupportSchema.CMF_SchemaId],
                        environment.Schemata[EnclosableWallSupportSchema.CMF_SchemaId]
                    }, 
                true
                );

            var settings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, AwningColumn.EntityType.CMF_CLASSID, EnclosableWallSupportSchema.PROPID_CapType);
            settings.ValueSettings.DefaultValue = WallSupportCapType.Capped;
            settings.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllChildren});
        }


        private void InitializeEntityClass_AwningFrame(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property columnOpenFaceDirectionProperty = Property.NewProperty(
                environment,
                AwningFrame.EntityType.PROPID_ColumnOpenFaceDirection,
                environment.Root, AwningFrame.EntityType.PROPNAME_ColumnOpenFaceDirection,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "ColumnOpenFaceDirection",
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Column Open Face Direction",
                    Description = "Specifies which direction the open face of the awning frame column faces. Use this option to turn the column around to face towards the shed, or at 90 degrees to the shed facing left or right",
                    IsUserEditable = true,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    IsOptional = false,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        DefaultValueNative = (int)ModelAxisDirection.Rear,
                        ValuesList = new NamedValue<int>[]
                        {
                            new NamedValue<int>((int)ModelAxisDirection.Front, ModelAxisDirection.Front.ToString(), ""), 
                            new NamedValue<int>((int)ModelAxisDirection.Rear, ModelAxisDirection.Rear.ToString(), ""), 
                            new NamedValue<int>((int)ModelAxisDirection.Left, ModelAxisDirection.Left.ToString(), ""), 
                            new NamedValue<int>((int)ModelAxisDirection.Right, ModelAxisDirection.Right.ToString(), ""), 
                        },
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                },
                true
                );

            // How to initialise options based on all values in an Enum
            //ValueSettings = new EnumValueSettings(environment, typeof(ModelAxisDirection))
            //{
            //    IsOptional = false,
            //    DefaultValueNative = (int)ModelAxisDirection.Rear,
            //},

            Property rafterOpenFaceDirectionProperty = Property.NewProperty(
                environment,
                AwningFrame.EntityType.PROPID_RafterOpenFaceDirection,
                environment.Root, AwningFrame.EntityType.PROPNAME_RafterOpenFaceDirection,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "RafterOpenFaceDirection",
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Rafter Open Face Direction",
                    Description = "Specifies the direction that the open face of the rafter C-section faces. Use this option to \"turn\" the awning frame around.",
                    IsUserEditable = true,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    IsOptional = false,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        ValuesList = new NamedValue<int>[]
                                    {
                                        new NamedValue<int>((int)ModelAxisDirection.Left, ModelAxisDirection.Left.ToString(), ""), 
                                        new NamedValue<int>((int)ModelAxisDirection.Right, ModelAxisDirection.Right.ToString(), ""), 
                                    },
                        DefaultValueNative = (int)ModelAxisDirection.Right,
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                },
                true
                );

            Property parentAwningProperty = Property.NewProperty(
                environment,
                AwningFrame.EntityType.PROPID_ParentAwning,
                environment.Root, AwningFrame.EntityType.PROPNAME_ParentAwning,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "ParentAwning",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Parent Awning", "", false, false, false, false, true, null),
                true
                );

            Property supportProperty = Property.NewProperty(
                environment,
                AwningFrame.EntityType.PROPID_Support,
                environment.Root, AwningFrame.EntityType.PROPNAME_Support,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Support",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Awning Support", "A reference to the column, or raking beam that supports the awning frame at the outside end", false, false, false, false, true, null),
                true
                );

            Property columnIsRemovedProperty = Property.NewProperty(
                environment,
                AwningFrame.EntityType.PROPID_ColumnIsRemoved,
                environment.Root, AwningFrame.EntityType.PROPNAME_ColumnIsRemoved,
                SimplePropertyType.Instance, BooleanValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "ColumnIsRemoved",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Column Is Removed", "Specifies whether the column should be removed and a raking beam used to support the awning frame instead", true, true, false, true, false, null),
                true
                );

            Property mullionsProperty = Property.NewProperty(
                environment,
                AwningFrame.EntityType.PROPID_Mullions,
                environment.Root, AwningFrame.EntityType.PROPNAME_Mullions,
                OrderedChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Mullions",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Mullions", "", false, false, false, false, false, null),
                true
                );

            Schema awningFrameSchema = Schema.NewSchema(
                environment,
                AwningFrame.EntityType.CMF_SCHEMAID,
                environment.Root, AwningFrame.EntityType.CMF_CLASSNAME,
                "AwningFrame", "AwningFrame properties",
                new Property[]
                    {
                        columnOpenFaceDirectionProperty,
                        rafterOpenFaceDirectionProperty,
                        parentAwningProperty,
                        supportProperty,
                        columnIsRemovedProperty,
                        mullionsProperty
                    },
                true
            );

            Class dimentionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                AwningFrame.EntityType.CMF_CLASSID,
                environment.Root, AwningFrame.EntityType.CMF_CLASSNAME,
                "AwningFrame", "AwningFrame",
                dimentionedComponentClass, typeof(AwningFrame.EntityType),
                new Schema[]
                    {
                        awningFrameSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_AwningRakingBeam(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            //Place holder as this class currently has no exposed properties.
            /*Schema awningRakingBeamSchema = Schema.NewSchema(
                environment,
                AwningRakingBeam.EntityType.CMF_SCHEMAID,
                environment.Root, AwningRakingBeam.EntityType.CMF_CLASSNAME,
                "AwningRakingBeam", "AwningRakingBeam properties",
                new Property[]
                    {
                    },
                true
            );*/

            Class awningSupportClass = environment.Classes[AwningSupport.EntityType.CMF_CLASSID];
            Class.NewClass(
                AwningRakingBeam.EntityType.CMF_CLASSID,
                environment.Root, AwningRakingBeam.EntityType.CMF_CLASSNAME,
                "AwningRakingBeam", "AwningRakingBeam",
                awningSupportClass, typeof(AwningRakingBeam.EntityType),
                null,
                true
                );
        }

        private void InitializeEntityClass_AwningSupport(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            //Place holder as this class currently has no exposed properties.
            /*Schema awningSupportSchema = Schema.NewSchema(
                environment,
                AwningSupport.EntityType.CMF_SCHEMAID,
                environment.Root, AwningSupport.EntityType.CMF_CLASSNAME,
                "AwningSupport", "AwningSupport properties",
                new Property[]
                    {
                    },
                true
            );*/

            Class dimentionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                AwningSupport.EntityType.CMF_CLASSID,
                environment.Root, AwningSupport.EntityType.CMF_CLASSNAME,
                "AwningSupport", "AwningSupport",
                dimentionedComponentClass, typeof(AwningSupport.EntityType),
                null,
                true
                );
        }

        private void InitializeEntityClass_BarnAwning(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property roofBaseHeightProperty = Property.NewProperty(
                environment,
                BarnAwning.EntityType.PROPID_RoofBaseHeight,
                environment.Root, BarnAwning.EntityType.PROPNAME_RoofBaseHeight,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "RoofBaseHeight",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Awning Height", "", true, true, false, false, false, null),
                true
                );

            Property topSideWallProperty = Property.NewProperty(
                environment,
                BarnAwning.EntityType.PROPID_TopSideWall,
                environment.Root, BarnAwning.EntityType.PROPNAME_TopSideWall,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "TopSideWall",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "TopSideWall", "", false, false, false, false, false, null),
                true
                );

            Schema barnAwningSchema = Schema.NewSchema(
                environment,
                BarnAwning.EntityType.CMF_SCHEMAID,
                environment.Root, BarnAwning.EntityType.CMF_CLASSNAME,
                "BarnAwning", "BarnAwning properties",
                new Property[]
                    {
                        roofBaseHeightProperty,
                        topSideWallProperty
                    },
                true
            );

            Class awningClass = environment.Classes[Awning.EntityType.CMF_CLASSID];
            Class.NewClass(
                BarnAwning.EntityType.CMF_CLASSID,
                environment.Root, BarnAwning.EntityType.CMF_CLASSNAME,
                "BarnAwning", "BarnAwning",
                awningClass, typeof(BarnAwning.EntityType),
                new Schema[]
                    {
                        barnAwningSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_BarnAwningFrame(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            //Place holder as this class currently has no exposed properties.
            /*Schema barnAwningFrameSchema = Schema.NewSchema(
                environment,
                BarnAwningFrame.EntityType.CMF_SCHEMAID,
                environment.Root, BarnAwningFrame.EntityType.CMF_CLASSNAME,
                "BarnAwningFrame", "BarnAwningFrame properties",
                new Property[]
                    {
                    },
                true
            );*/

            Class awningFrameClass = environment.Classes[AwningFrame.EntityType.CMF_CLASSID];
            Class.NewClass(
                BarnAwningFrame.EntityType.CMF_CLASSID,
                environment.Root, BarnAwningFrame.EntityType.CMF_CLASSNAME,
                "BarnAwningFrame", "BarnAwningFrame",
                awningFrameClass, typeof(BarnAwningFrame.EntityType),
                null,
                true
                );
        }

        private void InitializeEntityClass_BoundGridline(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property coordinateSourceEntityProperty = Property.NewProperty(
                environment,
                BoundGridline.EntityType.PROPID_CoordinateSourceEntity,
                environment.Root, BoundGridline.EntityType.PROPNAME_CoordinateSourceEntity,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "CoordinateSourceEntity",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Coordinate Source Entity", "Specifies which entity provides the coordinate for this gridline", false, false, false, false, false, null),
                true
                );

            Schema boundGridlineSchema = Schema.NewSchema(
                environment,
                BoundGridline.EntityType.CMF_SCHEMAID,
                environment.Root, BoundGridline.EntityType.CMF_CLASSNAME,
                "BoundGridline", "BoundGridline properties",
                new Property[]
                    {
                        coordinateSourceEntityProperty
                    },
                true
            );

            Class gridlineClass = environment.Classes[Gridline.EntityType.CMF_CLASSID];
            Class.NewClass(
                BoundGridline.EntityType.CMF_CLASSID,
                environment.Root, BoundGridline.EntityType.CMF_CLASSNAME,
                "BoundGridline", "BoundGridline",
                gridlineClass, typeof(BoundGridline.EntityType),
                new Schema[]
                    {
                        boundGridlineSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_Building(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            new Property(environment)
            {
                Id = Building.EntityType.PROPID_WindCode,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_WindCode,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,
            }.Save();

                PropertySettings.SetDefaultPropertySettings(
                    Building.EntityType.PROPID_WindCode,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Wind Code",
                        Description = "Select which Wind Code the building should be engineered to comply with. See descriptions for each Wind Code, which explain which code should be used in the area in which the Shed will be built.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    Building.EntityType.PROPID_WindCode,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = WindCode.EntityType.CMF_CLASSNAME,
                        IsOptional = false
                    }
                );


            Property lengthProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_Length,
                environment.Root, Building.EntityType.PROPNAME_Length,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Length",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Overall Length", "Sets the overall length of the building", true, true, false, false, false, null),
                true
                );

            Property widthProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_Width,
                environment.Root, Building.EntityType.PROPNAME_Width,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Width",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Overall Width", "Sets the overall width of the main building (not including any awnings)", true, true, false, false, false, null),
                true
                );

            Property heightProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_Height,
                environment.Root, Building.EntityType.PROPNAME_Height,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Height",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Overall Height", "Sets the overall height of the building, from the ground up to the eave", true, true, false, false, false, null),
                true
                );


            Property roofPitchDegreesProperty = Property.NewProperty(
                environment: environment,
                id: Building.EntityType.PROPID_RoofPitchDegrees,
                domain:environment.Root, 
                name:Building.EntityType.PROPNAME_RoofPitchDegrees,

                propertyType:SimplePropertyType.Instance, 
                propertyValueType:IntegerValueType.Instance,

                propertyClassifier:PropertyScope.Entity, 
                propertyStorageType:PropertyStorageType.CLRStorage, 
                propertyCLRname: "RoofPitchDegrees",

                propertySettings: new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Roof Pitch",
                    Description = "Specifies the degree of slope in the main building roof",
                    IsUserEditable = true,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    IsOptional = false,
                    ValueSettings = new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        //AllowedRangesList = new NumericRange[]
                        //{
                        //    new NumericRange(10, "10 Degrees"),
                        //    new NumericRange(15, "15 Degrees"),
                        //    new NumericRange(20, "20 Degrees"),
                        //    new NumericRange(25, "25 Degrees"),
                        //    new NumericRange(30, "30 Degrees"),
                        //}
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                },

                saveImmediately:true
                );

            Property awningRoofPitchDegreesProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_AwningRoofPitchDegrees,
                environment.Root, Building.EntityType.PROPNAME_AwningRoofPitchDegrees,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "AwningRoofPitchDegrees",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "AwningRoof Pitch", "Sets the roof pitch of all attached awnings", false, false, false, false, false, null),
                true
                );

            Property framesProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_Frames,
                environment.Root, Building.EntityType.PROPNAME_Frames,
                OrderedChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Frames",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Frames", "Collection of child portal frames", false, false, false, false, false, null),
                true
                );

            Property awningsProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_Awnings,
                environment.Root, Building.EntityType.PROPNAME_Awnings,
                OrderedChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Awnings",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Awnings", "", false, false, false, false, false, null),
                true
                );

            Property floorSectionsProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_FloorSections,
                environment.Root, Building.EntityType.PROPNAME_FloorSections,
                OrderedChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "FloorSections",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Floor Sections", "Collection of child floor sections", false, false, false, false, false, null),
                true
                );

            Property wallsProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_Walls,
                environment.Root, Building.EntityType.PROPNAME_Walls,
                OrderedChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Walls",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Walls", "Collection of child walls", false, false, false, false, false, null),
                true
                );

            Property wallSpansProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_WallSpans,
                environment.Root, Building.EntityType.PROPNAME_WallSpans,
                AssociativeChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "WallSpans",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "WallSpans", "Collection of contiguous, spanned walls.", false, false, false, false, false, null),
                true
                );

            Property wallCornersProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_WallCorners,
                environment.Root, Building.EntityType.PROPNAME_WallCorners,
                AssociativeChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "WallCorners",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Wall Corners", "", false, false, false, false, false, null),
                true
                );

            //Property endWallOpeningsProperty = Property.NewProperty(
            //    environment,
            //    Building.EntityType.PROPID_EndWallOpenings,
            //    environment.Root, Building.EntityType.PROPNAME_EndWallOpenings,
            //    AssociativeChildEntityPropertyType.Instance, EntityChildValueType.Instance,
            //    PropertyScope.Entity, PropertyStorageType.CLRStorage, "EndWallOpenings",
            //    FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "EndWall Openings", "", false, false, false, false, false, null),
            //    true
            //    );

            //Property sideWallOpeningsProperty = Property.NewProperty(
            //    environment,
            //    Building.EntityType.PROPID_SideWallOpenings,
            //    environment.Root, Building.EntityType.PROPNAME_SideWallOpenings,
            //    AssociativeChildEntityPropertyType.Instance, EntityChildValueType.Instance,
            //    PropertyScope.Entity, PropertyStorageType.CLRStorage, "SideWallOpenings",
            //    FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "SideWall Openings", "", false, false, false, false, false, null),
            //    true
            //    );

            Property girtPositionsProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_GirtPositions,
                environment.Root, Building.EntityType.PROPNAME_GirtPositions,
                OrderedChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GirtPositions",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Girt Positions", "", false, false, false, false, false, null),
                true
                );

            Property leftGableInfillProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_LeftGableInfill,
                environment.Root, Building.EntityType.PROPNAME_LeftGableInfill,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "LeftGableInfill",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Left Gable Infill", "", false, false, false, false, false, null),
                true
                );

            Property rightGableInfillProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_RightGableInfill,
                environment.Root, Building.EntityType.PROPNAME_RightGableInfill,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "RightGableInfill",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Right Gable Infill", "", false, false, false, false, false, null),
                true
                );

            Property gridlineRearProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_GridlineRear,
                environment.Root, Building.EntityType.PROPNAME_GridlineRear,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineRear",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Rear Gridline", "Defines the rear coordinate of the shed's main structure on Z Axis", false, false, false, false, true, null),
                true
                );

            Property gridlineCenterProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_GridlineCenter,
                environment.Root, Building.EntityType.PROPNAME_GridlineCenter,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineCenter",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Center Gridline", "Always at coordinate 0 on Z Axis", false, false, false, false, true, null),
                true
                );

            Property gridlineFrontProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_GridlineFront,
                environment.Root, Building.EntityType.PROPNAME_GridlineFront,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineFront",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Front Gridline", "Defines the front coordinate of the shed's main structure on Z Axis", false, false, false, false, true, null),
                true
                );

            Property gridlineLeftProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_GridlineLeft,
                environment.Root, Building.EntityType.PROPNAME_GridlineLeft,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineLeft",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Left Gridline", "Defines the left edge of the shed on X axis", false, false, false, false, true, null),
                true
                );

            Property gridlineRightProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_GridlineRight,
                environment.Root, Building.EntityType.PROPNAME_GridlineRight,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineRight",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Right Gridline", "Defines the right edge of the building on X Axis", false, false, false, false, true, null),
                true
                );

            Property gridlineBottomProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_GridlineBottom,
                environment.Root, Building.EntityType.PROPNAME_GridlineBottom,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineBottom",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Bottom Gridline", "Defines the bottom of the Shed on Y Axis", false, false, false, false, true, null),
                true
                );

            Property gridlineEaveProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_GridlineEave,
                environment.Root, Building.EntityType.PROPNAME_GridlineEave,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineEave",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Eave Gridline", "Defines the height of the side wall/ bottom of the roof", false, false, false, false, true, null),
                true
                );

            Property gridlineApexProperty = Property.NewProperty(
                environment,
                Building.EntityType.PROPID_GridlineApex,
                environment.Root, Building.EntityType.PROPNAME_GridlineApex,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineApex",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Apex Gridline", "Defines the top height of the roof at apex", false, false, false, false, true, null),
                true
                );

            Property gridProperty = Property.NewProperty(
                environment: environment,
                id:Building.EntityType.PROPID_Grid,
                domain:environment.Root, name:Building.EntityType.PROPNAME_Grid,
                propertyType:SimplePropertyType.Instance, propertyValueType:EntityChildValueType.Instance,
                propertyClassifier:PropertyScope.Entity, propertyStorageType:PropertyStorageType.CLRStorage, propertyCLRname:"Grid",
                propertySettings:FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Grid", "The grid contains a series of guidelines that many components are positioned relative to", false, false, false, false, false, null),
                saveImmediately:true
                );



            new Property(environment)
            {
                Id = Building.EntityType.PROPID_ColumnMaterial,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_ColumnMaterial,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Main Building Column Material",
                    Description = "Type of steel used for main building columns",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                                {
                                    LinearMetal.EntityType.CMF_CLASSNAME
                                }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced});


            new Property(environment)
            {
                Id = Building.EntityType.PROPID_GroundPlaneMinY,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_GroundPlaneMinY,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Float,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Ground Plane Minimum Height",
                    Description = "Minimum height coordinate of all ground levels",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedRange = new NumericRange(ComparisonOperator.NONE, 0.0, ComparisonOperator.LTE, 0.0)
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            new Property(environment)
            {
                Id = Building.EntityType.PROPID_RafterMaterial,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_RafterMaterial,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Main Building Rafter Material",
                    Description = "Type of steel used for main building rafters",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                                {
                                    LinearMetal.EntityType.CMF_CLASSNAME
                                }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            new Property(environment)
            {
                Id = Building.EntityType.PROPID_RakingBeamMaterial,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_RakingBeamMaterial,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Main Building Raking Beam Material",
                    Description = "Type of steel used for raking beams in main building",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                                {
                                    CSectionSteel.EntityType.CMF_ClassName
                                }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            new Property(environment)
            {
                Id = Building.EntityType.PROPID_MullionMaterial,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_MullionMaterial,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Mullion Material",
                    Description = "Type of steel used for mullions throughout the entire building",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                                {
                                    CSectionSteel.EntityType.CMF_ClassName
                                }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });



            new Property(environment)
            {
                Id = Building.EntityType.PROPID_AwningColumnMaterial,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_AwningColumnMaterial,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Awning Column Material",
                    Description = "Type of steel used for columns in awnings throughout the entire building",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                                {
                                    CSectionSteel.EntityType.CMF_ClassName
                                }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            new Property(environment)
            {
                Id = Building.EntityType.PROPID_AwningRafterMaterial,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_AwningRafterMaterial,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Awning Rafter Material",
                    Description = "Type of steel used for rafters in awnings throughout the entire building",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                                {
                                    CSectionSteel.EntityType.CMF_ClassName
                                }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            new Property(environment)
            {
                Id = Building.EntityType.PROPID_AwningPurlinMaterial,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_AwningPurlinMaterial,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Awning Purlin Material",
                    Description = "Type of steel used for purlins in awnings throughout the entire building",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                                {
                                    CSectionSteel.EntityType.CMF_ClassName
                                }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });



            /* Apex Tie and Knee Brace Material */

            new Property(environment)
            {
                Id = Building.EntityType.PROPID_ApexTieMaterial,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_ApexTieMaterial,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Main Building Apex Tie Material",
                    Description = "Type of steel used for main building apex ties",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = ZSectionSteel.EntityType.CMF_ClassName,
                        IsOptional = true
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            new Property(environment)
            {
                Id = Building.EntityType.PROPID_KneeBraceMaterial,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_KneeBraceMaterial,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Main Building Knee Brace Material",
                    Description = "Type of steel used for main building knee braces",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = ZSectionSteel.EntityType.CMF_ClassName,
                        IsOptional = true
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });




            new Property(environment)
            {
                Id = Building.EntityType.PROPID_RoofProfile,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_RoofProfile,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Roof Profile",
                    Description = "Type of sheet metal steel used for the main building roof and the roof of all awnings throughout the entire building",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                                {
                                    SheetMetal.EntityType.CMF_CLASSNAME
                                }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });
            new Property(environment)
            {
                Id = Building.EntityType.PROPID_RoofFinish,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_RoofFinish,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Roof Finish",
                    Description = "Sheet metal surface treatment used in all roof surfaces throughout the building",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                        {
                            MetalFinish.EntityType.CMF_CLASSNAME
                        }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });



            new Property(environment)
            {
                Id = Building.EntityType.PROPID_WallProfile,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_WallProfile,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Default Wall Profile",
                    Description = "Type of sheet metal steel used for walls throughout the entire building, unless overridden in a specific wall",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                                {
                                    SheetMetal.EntityType.CMF_CLASSNAME
                                }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            new Property(environment)
            {
                Id = Building.EntityType.PROPID_WallFinish,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_WallFinish,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Default Wall Finish",
                    Description = "Sheet metal surface treatment used in all walls throughout the building, unless overriden in a specific wall",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                        {
                            MetalFinish.EntityType.CMF_CLASSNAME
                        }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            new Property(environment)
            {
                Id = Building.EntityType.PROPID_ColumnCapFinish,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_ColumnCapFinish,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Default Column Cap Finish",
                    Description = "Sheet metal surface treatment used in all column caps throughout the building. This can be overridden for a specific column if desired. Leave this blank to use the same finish as selected for walls",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        EmptyLabel = "Same as Wall",
                        AllowedClassNamesList = new[]
                        {
                            MetalFinish.EntityType.CMF_CLASSNAME
                        },
                        DefaultValueNative = environment.GetEntityAs<MetalFinish>(MetalFinishIds.Zincalume)
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            new Property(environment)
            {
                Id = Building.EntityType.PROPID_FlashingFinish,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_FlashingFinish,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Default Window/Door Flashing Finish",
                    Description = "Sheet metal surface treatment used in all window and door flashings throughout the building - unless overridden for a specific wall, corner or opening.",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        EmptyLabel = "Same as Wall",
                        AllowedClassNamesList = new[]
                        {
                            MetalFinish.EntityType.CMF_CLASSNAME
                        }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            new Property(environment)
            {
                Id = Building.EntityType.PROPID_OpeningFinish,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_OpeningFinish,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Default Window/Door Finish",
                    Description = "Metal surface finish used by default for personal access doors, roll-a-doors and window frames throughout the building",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        EmptyLabel = "Same as Wall",
                        AllowedClassNamesList = new[]
                        {
                            MetalFinish.EntityType.CMF_CLASSNAME
                        }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            new Property(environment)
            {
                Id = Building.EntityType.PROPID_GutterProfile,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_GutterProfile,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Gutter Type",
                    Description = "Specifies the type of guttering to use throughout the building",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        EmptyLabel = "Gutter Not Fitted",
                        AllowedClassNamesList = new[]
                        {
                            Guttering.EntityType.CMF_ClassName
                        }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            new Property(environment)
            {
                Id = Building.EntityType.PROPID_GutterFinish,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_GutterFinish,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Gutter Finish",
                    Description = "Sheet metal surface treatment used in guttering attached to main building and awnings.",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                        {
                            MetalFinish.EntityType.CMF_CLASSNAME
                        }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });



            new Property(environment)
            {
                Id = Building.EntityType.PROPID_BargeCapFinish,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_BargeCapFinish,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Barge Cap Finish",
                    Description = "Sheet metal surface treatment used in barge caps at end of main building and awnings. Leave this empty to use the same finish as selected for gutters.",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        EmptyLabel = "Same as Gutter",
                        AllowedClassNamesList = new[]
                        {
                            MetalFinish.EntityType.CMF_CLASSNAME
                        }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });



            new Property(environment)
            {
                Id = Building.EntityType.PROPID_DownpipeProfile,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_DownpipeProfile,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Downpipe Type",
                    Description = "Specifies the type of downpipes to use throughout the building",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        EmptyLabel = "Downpipe Not Fitted",
                        AllowedClassNamesList = new[]
                        {
                            Downpipe.EntityType.CMF_ClassName
                        }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            new Property(environment)
            {
                Id = Building.EntityType.PROPID_DownpipeFinish,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_DownpipeFinish,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Downpipe Finish",
                    Description = "Sheet metal surface treatment used in all down pipes throughout the building. Leave this empty to use the same finish as selected for gutters.",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        EmptyLabel = "Same as Wall",
                        AllowedClassNamesList = new[]
                        {
                            MetalFinish.EntityType.CMF_CLASSNAME
                        }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });



            new Property(environment)
            {
                Id = Building.EntityType.PROPID_GirtMaterial,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_GirtMaterial,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Girt Material",
                    Description = "Type of steel used for girts throughout the building",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                                {
                                    LinearMetal.EntityType.CMF_CLASSNAME
                                }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            new Property(environment)
            {
                Id = Building.EntityType.PROPID_PurlinMaterial,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_PurlinMaterial,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Main Building Purlin Material",
                    Description = "Type of steel used for purlins in the main building roof",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                                {
                                    LinearMetal.EntityType.CMF_CLASSNAME
                                }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });




            new Property(environment)
            {
                Id = Building.EntityType.PROPID_RadDefaultHeight,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_RadDefaultHeight,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Float,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "RAD Default Head Height",
                    Description = "Specifies the height that will be used for all doors set to \"default\" height.",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    ValueSettings = new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 15000.0),
                        IsOptional = false
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            new Property(environment)
            {
                Id = Building.EntityType.PROPID_RadDefaultHeightMode,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_RadDefaultHeightMode,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Enum,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "RAD Default Height Mode",
                    Description = "\"Automatic\" will adjust the default door head height with the height of the shed, to allow equal height doors all around the building (approximately 500mm below building eave height). \"Specified size\" will allow you to enter a specific height into the RAD Default Head Height property and will not adjust your value.",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        ValuesList = new NamedValue<int>[]
                        {
                            new NamedValue<int>(
                                    (int)BuildingRadDefaultHeightMode.AutomaticSize, 
                                    "Automatic", 
                                    "Default door head height will be adjusted with the height of the shed to allow equal height doors all around the building (approximately 500mm below building eave height)"
                            ), 
                            new NamedValue<int>(
                                    (int)BuildingRadDefaultHeightMode.SpecifiedSize, 
                                    "Specified Size", 
                                    "Size specified in \"RAD Default Head Height\" property will not be automatically adjusted"
                            ), 
                        },
                        DefaultValueNative = (int)BuildingRadDefaultHeightMode.AutomaticSize
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });




            new Property(environment)
            {
                Id = Building.EntityType.PROPID_WindowDefaultHeadHeightMax,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_WindowDefaultHeadHeightMax,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Float,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Window Default Head Height Maximum",
                    Description = "Specifies the maximum allowable head height for automatically positioned windows",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    ValueSettings = new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 15000.0),
                        DefaultValueNative = 2500.0,
                        IsOptional = false
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            new Property(environment)
            {
                Id = Building.EntityType.PROPID_WindowDefaultHeadHeightMin,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_WindowDefaultHeadHeightMin,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Float,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Window Default Head Height Minimum",
                    Description = "Specifies the minimum allowable head height for automatically positioned windows",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    ValueSettings = new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 15000.0),
                        DefaultValueNative = 2100.0,
                        IsOptional = false
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });



            new Property(environment)
            {
                Id = Building.EntityType.PROPID_EngineeringClass,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_EngineeringClass,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Enum,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Engineering Class",
                    Description = "Specifies the height that will be used for all doors set to \"default\" height.",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EnumValueSettings(environment, typeof(BuildingEngineeringClass))
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });



            Schema buildingSchema = Schema.NewSchema(
                environment,
                Building.EntityType.CMF_SCHEMAID,
                environment.Root, Building.EntityType.CMF_CLASSNAME,
                "Building", "Building properties",
                new Property[]
                    {
                        environment.Properties[Building.EntityType.PROPID_WindCode],
                        
                        // User Properties (Visible + Editable)
                            lengthProperty,
                            widthProperty,
                            heightProperty,
                            roofPitchDegreesProperty,

                            // Hidden Property
                            awningRoofPitchDegreesProperty,
                        
                            environment.Properties[Building.EntityType.PROPID_RoofProfile],
                            environment.Properties[Building.EntityType.PROPID_RoofFinish],

                            environment.Properties[Building.EntityType.PROPID_GutterProfile],
                            environment.Properties[Building.EntityType.PROPID_GutterFinish],
                            environment.Properties[Building.EntityType.PROPID_BargeCapFinish],

                            environment.Properties[Building.EntityType.PROPID_DownpipeProfile],
                            environment.Properties[Building.EntityType.PROPID_DownpipeFinish],

                            environment.Properties[Building.EntityType.PROPID_WallProfile],
                            environment.Properties[Building.EntityType.PROPID_WallFinish],

                            environment.Properties[Building.EntityType.PROPID_FlashingFinish],

                            environment.Properties[Building.EntityType.PROPID_OpeningFinish],

                            environment.Properties[Building.EntityType.PROPID_ColumnCapFinish],


                        // Model Properties (hidden)
                            gridProperty,

                            gridlineRearProperty,
                            gridlineCenterProperty,
                            gridlineFrontProperty,
                            gridlineLeftProperty,
                            gridlineRightProperty,
                            gridlineBottomProperty,
                            gridlineEaveProperty,
                            gridlineApexProperty,

                            framesProperty,
                            awningsProperty,
                            floorSectionsProperty,

                            girtPositionsProperty,

                            wallCornersProperty,
                            wallsProperty,
                            wallSpansProperty,

                            //endWallOpeningsProperty,
                            //sideWallOpeningsProperty,

                            leftGableInfillProperty,
                            rightGableInfillProperty,

                            environment.Properties[Building.EntityType.PROPID_RadDefaultHeight],
                            environment.Properties[Building.EntityType.PROPID_RadDefaultHeightMode],

                            environment.Properties[Building.EntityType.PROPID_WindowDefaultHeadHeightMin],
                            environment.Properties[Building.EntityType.PROPID_WindowDefaultHeadHeightMax],


                        // WindCode Maintained Properties (Visible, but not editable)
                            environment.Properties[Building.EntityType.PROPID_ColumnMaterial],
                            environment.Properties[Building.EntityType.PROPID_RafterMaterial],
                            environment.Properties[Building.EntityType.PROPID_RakingBeamMaterial],
                            environment.Properties[Building.EntityType.PROPID_MullionMaterial],

                            environment.Properties[Building.EntityType.PROPID_PurlinMaterial],
                            environment.Properties[Building.EntityType.PROPID_GirtMaterial],

                            environment.Properties[Building.EntityType.PROPID_AwningColumnMaterial],
                            environment.Properties[Building.EntityType.PROPID_AwningRafterMaterial],
                            environment.Properties[Building.EntityType.PROPID_AwningPurlinMaterial],

                            environment.Properties[Building.EntityType.PROPID_ApexTieMaterial],
                            environment.Properties[Building.EntityType.PROPID_KneeBraceMaterial],

                            environment.Properties[Building.EntityType.PROPID_GroundPlaneMinY],

                            environment.Properties[Building.EntityType.PROPID_EngineeringClass],

                    },
                true
            );


            Class dimentionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                Building.EntityType.CMF_CLASSID,
                environment.Root, Building.EntityType.CMF_CLASSNAME,
                "Building", "Building",
                dimentionedComponentClass, typeof(Building.EntityType),
                new Schema[]
                    {
                        buildingSchema
                    },
                true
                );
        }


        private void InitializeEntityClass_Component(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            var recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced};

            // Property: Component.Parent
                Property parentProperty = Property.NewProperty(
                    environment,
                    Component.EntityType.PROPID_Parent,
                    environment.Root, Component.EntityType.PROPNAME_Parent,
                    SimplePropertyType.Instance, EntityBackpointerValueType.Instance,
                    PropertyScope.Entity, PropertyStorageType.CLRStorage, "Parent",
                    FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Parent", "", false, false, false, false, true, null),
                    true
                );

            // Schema: Component
                Schema componentSchema = Schema.NewSchema(
                    environment,
                    Component.EntityType.CMF_SCHEMAID,
                    environment.Root, Component.EntityType.CMF_CLASSNAME,
                    "Component", "Base properties used by all components of a ForeSite building",
                    new Property[]
                        {
                            parentProperty,
                            environment.Properties[TitledEntity.EntityType.PROPID_Title]
                        },
                    true
                );

            // Class: Component
                // Class Definition
                Class entityClass = environment.Classes[Entity.EntityType.CMF_CLASSID];
                Class componentClass = Class.NewClass(
                    Component.EntityType.CMF_CLASSID,
                    environment.Root, Component.EntityType.CMF_CLASSNAME,
                    "Component", "Base class for all components of a ForeSite building",
                    entityClass, typeof(Component.EntityType),
                    new Schema[]
                        {
                            componentSchema
                        },
                    true
                    );

                // PropertySettings Overrides
                Property nameProp;
                nameProp = entityClass.GetProperty(Entity.EntityType.PROPNAME_Name);
                componentClass.RegisterPropertySettings(
                    nameProp,
                    FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Component Name", "", false, true, false, false, false, null)
                );
                componentClass.Save(recursiveSaveArgs);


                var titlePropertySettings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, Component.EntityType.CMF_CLASSID, TitledEntity.EntityType.PROPID_Title);
                titlePropertySettings.Title = "Component Title";
                titlePropertySettings.IsUserEditable = false;
                titlePropertySettings.Save(recursiveSaveArgs);        
        }

        private void InitializeEntityClass_DimensionedComponent(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property dimensionsLockedProperty = Property.NewProperty(
                environment,
                DimensionedComponent.EntityType.PROPID_DimensionsLocked,
                environment.Root, DimensionedComponent.EntityType.PROPNAME_DimensionsLocked,
                AssociativeCollectionPropertyType.Instance, BooleanValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "DimensionsLocked",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Locked Dimensions", "List of locked dimension names", false, false, false, false, true, null),
                true
                );

            Schema dimensionedComponentSchema = Schema.NewSchema(
                environment,
                DimensionedComponent.EntityType.CMF_SCHEMAID,
                environment.Root, DimensionedComponent.EntityType.CMF_CLASSNAME,
                "DimensionedComponent", "DimensionedComponent properties",
                new Property[]
                    {
                        dimensionsLockedProperty
                    },
                true
            );

            Class componentClass = environment.Classes[Component.EntityType.CMF_CLASSID];
            Class.NewClass(
                DimensionedComponent.EntityType.CMF_CLASSID,
                environment.Root, DimensionedComponent.EntityType.CMF_CLASSNAME,
                "DimensionedComponent", "DimensionedComponent",
                componentClass, typeof(DimensionedComponent.EntityType),
                new Schema[]
                    {
                        dimensionedComponentSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_DimensionLock(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property end1GridlineProperty = Property.NewProperty(
                environment,
                DimensionLock.EntityType.PROPID_End1Gridline,
                environment.Root, DimensionLock.EntityType.PROPNAME_End1Gridline,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "End1Gridline",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "End 1 Gridline", "", false, false, false, false, false, null),
                true
                );

            Property end2GridlineProperty = Property.NewProperty(
               environment,
               DimensionLock.EntityType.PROPID_End2Gridline,
               environment.Root, DimensionLock.EntityType.PROPNAME_End2Gridline,
               SimplePropertyType.Instance, EntityLinkValueType.Instance,
               PropertyScope.Entity, PropertyStorageType.CLRStorage, "End2Gridline",
               FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "End 2 Gridline", "", false, false, false, false, false, null),
               true
               );

            Schema dimensionLockSchema = Schema.NewSchema(
                environment,
                DimensionLock.EntityType.CMF_SCHEMAID,
                environment.Root, DimensionLock.EntityType.CMF_CLASSNAME,
                "DimensionLock", "DimensionLock properties",
                new Property[]
                    {
                        end1GridlineProperty,
                        end2GridlineProperty
                    },
                true
            );

            Class entityClass = environment.Classes[Entity.EntityType.CMF_CLASSID];
            Class.NewClass(
                DimensionLock.EntityType.CMF_CLASSID,
                environment.Root, DimensionLock.EntityType.CMF_CLASSNAME,
                "DimensionLock", "DimensionLock",
                entityClass, typeof(DimensionLock.EntityType),
                new Schema[]
                    {
                        dimensionLockSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_EndWall(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property topProfileOffsetProperty = Property.NewProperty(
                environment,
                EndWall.EntityType.PROPID_TopProfileOffset,
                environment.Root, EndWall.EntityType.PROPNAME_TopProfileOffset,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "TopProfileOffset",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Top Profile Offset", "", true, true, false, true, false, null),
                true
                );

            /*Property PortalFrameProperty = Property.NewProperty(
                environment,
                EndWall.EntityType.PROPID_PortalFrame,
                environment.Root, EndWall.EntityType.PROPNAME_PortalFrame,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "PortalFrame",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "PortalFrame the wall is attached to", "", true, false, false, false, false, null),
                true
                );

            Property GridlineXProperty = Property.NewProperty(
                environment,
                EndWall.EntityType.PROPID_GridlineX,
                environment.Root, EndWall.EntityType.PROPNAME_GridlineX,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "GridlineX",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Gridline X", "Defines the center X coordinate for this end wall", false, false, false, false, true, null),
                true
                );

            Property GridlineEnd1ZProperty = Property.NewProperty(
                environment,
                EndWall.EntityType.PROPID_GridlineEnd1Z,
                environment.Root, EndWall.EntityType.PROPNAME_GridlineEnd1Z,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "GridlineEnd1Z",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "End1 Gridline", "Defines the rear edge of the end wall on Z axis.", false, false, false, false, true, null),
                true
                );

            Property GridlineEnd2ZProperty = Property.NewProperty(
                environment,
                EndWall.EntityType.PROPID_GridlineEnd2Z,
                environment.Root, EndWall.EntityType.PROPNAME_GridlineEnd2Z,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CMFStorage, "GridlineEnd2Z",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "End2 Gridline", "Defines the front edge of the end wall on Z axis.", false, false, false, false, true, null),
                true
                );*/

            
            Schema endWallSchema = Schema.NewSchema(
                environment,
                EndWall.EntityType.CMF_SCHEMAID,
                environment.Root, EndWall.EntityType.CMF_CLASSNAME,
                "EndWall", "EndWall properties",
                new Property[]
                    {
                        topProfileOffsetProperty
                        /*PortalFrameProperty,
                        GridlineXProperty, 
                        GridlineEnd1ZProperty,
                        GridlineEnd2ZProperty*/
                    },
                true
            );

            Class wallClass = environment.Classes[Wall.EntityType.CMF_CLASSID];
            Class endWallClass = Class.NewClass(
                EndWall.EntityType.CMF_CLASSID,
                environment.Root, EndWall.EntityType.CMF_CLASSNAME,
                "EndWall", "EndWall",
                wallClass, typeof(EndWall.EntityType),
                new Schema[]
                    {
                        endWallSchema
                    },
                false
                );

            // PropertySettings Overrides

            // STEP 2: Settings overrides for inherited virtual properties
                var wallFaceDirectionProperty = environment.Properties[Wall.EntityType.PROPID_WallFaceDirection];
                var wallFaceDirectionSettings = wallFaceDirectionProperty.Settings;

                endWallClass.RegisterPropertySettings(
                        wallFaceDirectionProperty,
                        new SimplePropertySettings(environment)
                        {
                            Id = new Guid("3CDDF6D7-9293-4525-A178-3B015980AA18"),
                            InitialState = ObjectInitState.New,
                            Title = wallFaceDirectionSettings.Title,
                            Description = wallFaceDirectionSettings.Description,

                            IsUserVisible = wallFaceDirectionSettings.IsUserVisible,
                            IsUserEditable = wallFaceDirectionSettings.IsUserEditable,
                            IsOptional = wallFaceDirectionSettings.IsOptional,
                            IsReadOnly = wallFaceDirectionSettings.IsReadOnly,
                            IsGroupSettable = wallFaceDirectionSettings.IsGroupSettable,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            ValueSettings = new EnumValueSettings(environment)
                            {
                                Id = new Guid("7C88349D-6D68-425B-9975-B9D993CAE6CF"),
                                InitialState = ObjectInitState.New,
                                ValuesList = new NamedValue<int>[]
                                        {
                                            new NamedValue<int>((int)ModelAxisDirection.Left, ModelAxisDirection.Left.ToString(), ""), 
                                            new NamedValue<int>((int)ModelAxisDirection.Right, ModelAxisDirection.Right.ToString(), ""), 
                                        },
                                DefaultValueNative = (int)ModelAxisDirection.Right,
                            },
                        }

                );

            endWallClass.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced }); 
        }

        private void InitializeEntityClass_FloorSection(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property indexProperty = Property.NewProperty(
                environment,
                FloorSection.EntityType.PROPID_Index,
                environment.Root, FloorSection.EntityType.PROPNAME_Index,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CustomStorage, "",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Index", "", false, true, false, false, false, null),
                true
                );


            new Property(environment)
            {
                Id = FloorSection.EntityType.PROPID_TopYOffset,
                Domain = environment.Root,
                Name = FloorSection.EntityType.PROPNAME_TopYOffset,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Integer,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Step Down",
                    Description = "Specifies the distance to step down below the highest section of floor.",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        EmptyLabel = "Default",
                        DefaultValueNative = null,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 100.0)
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });



            new Property(environment)
            {
                Id = FloorSection.EntityType.PROPID_GroundYOffset,
                Domain = environment.Root,
                Name = FloorSection.EntityType.PROPNAME_GroundYOffset,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Float,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Floor thickness above ground",
                    Description = "Specifies the thickness of the floor exposed above ground. Leave this property blank to use the default. This affects the drawing only",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        EmptyLabel = "Default",
                        DefaultValueNative = null,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            new Property(environment)
            {
                Id = FloorSection.EntityType.PROPID_Definition,
                Domain = environment.Root,
                Name = FloorSection.EntityType.PROPNAME_Definition,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Floor Type",
                    Description = "Specifies the type of floor to use in this section",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                        {
                            FloorSupplierPart.EntityType.CMF_CLASSNAME
                        }
                    }
                }
            }.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            //new Property(environment)
            //{
            //    Id = FloorSection.EntityType.PROPID_Supports,
            //    Domain = environment.Root,
            //    Name = FloorSection.EntityType.PROPNAME_Supports,
            //    InitialState = ObjectInitState.New,

            //    Type = PropertyTypes.OrderedCollection,
            //    ValueType = ValueTypes.Float,
            //    StorageType = PropertyStorageType.CustomStorage,

            //    Settings = new CollectionPropertySettings(environment)
            //    {
            //        InitialState = ObjectInitState.New,
            //        Title = "Supports",
            //        Description = "Specifies the supports that are attached to this floor section",
            //        IsUserVisible = false,
            //        IsUserEditable = false,
            //        IsReadOnly = false,
            //        IsGroupSettable = false,
            //        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
            //        MinimumItems = 0,
            //        MaximumItems = -1,
            //        ItemValueSettings = new EntityValueSettings(environment)
            //        {
            //            InitialState = ObjectInitState.New,
            //            IsOptional = false,
            //            AllowedClassNamesList = new[]
            //            {
            //                Mullion.EntityType.CMF_CLASSNAME,
            //                OpeningMullion.EntityType.CMF_CLASSNAME,
            //                Column.EntityType.CMF_CLASSNAME,
            //                AwningColumn.EntityType.CMF_CLASSNAME,
            //            }
            //        }
            //    }
            //}.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            Schema floorSectionSchema = Schema.NewSchema(
                environment,
                FloorSection.EntityType.CMF_SCHEMAID,
                environment.Root, FloorSection.EntityType.CMF_CLASSNAME,
                "FloorSection", "FloorSection properties",
                new Property[]
                    {
                        indexProperty,
                        environment.Properties[FloorSection.EntityType.PROPID_TopYOffset],
                        environment.Properties[FloorSection.EntityType.PROPID_GroundYOffset],
                        environment.Properties[FloorSection.EntityType.PROPID_Definition],
                    },
                true
            );


            Class sectionComponentClass = environment.Classes[SectionComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                FloorSection.EntityType.CMF_CLASSID,
                environment.Root, FloorSection.EntityType.CMF_CLASSNAME,
                "FloorSection", "FloorSection",
                sectionComponentClass, typeof(FloorSection.EntityType),
                new Schema[]
                    {
                        floorSectionSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_GableInfill(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property positionProperty = Property.NewProperty(
                environment,
                GableInfill.EntityType.PROPID_Position,
                environment.Root, GableInfill.EntityType.PROPNAME_Position,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Position",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Position", "", false, false, false, false, false, null),
                true
                );

            Property bottomHeightOffsetProperty = Property.NewProperty(
                environment,
                GableInfill.EntityType.PROPID_BottomHeightOffset,
                environment.Root, GableInfill.EntityType.PROPNAME_BottomHeightOffset,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "BottomHeightOffset",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Bottom Height Offset", "", true, true, false, false, false, null),
                true
                );

            ValueSettings.SetDefaultValueSettings(GableInfill.EntityType.PROPID_BottomHeightOffset, new NumericValueSettings(environment)
            {
                InitialState = ObjectInitState.New,
                IsOptional = true,
                AllowedRange = new NumericRange(ComparisonOperator.GTE, -5000.0, ComparisonOperator.LTE, 5000.0)
            });

            Schema gableInfillSchema = Schema.NewSchema(
                environment,
                GableInfill.EntityType.CMF_SCHEMAID,
                environment.Root, GableInfill.EntityType.CMF_CLASSNAME,
                "GableInfill", "GableInfill properties",
                new Property[]
                    {
                        positionProperty,
                        bottomHeightOffsetProperty
                    },
                true
            );

            Class endWallClass = environment.Classes[EndWall.EntityType.CMF_CLASSID];
            Class.NewClass(
                GableInfill.EntityType.CMF_CLASSID,
                environment.Root, GableInfill.EntityType.CMF_CLASSNAME,
                "GableInfill", "GableInfill",
                endWallClass, typeof(GableInfill.EntityType),
                new Schema[]
                    {
                        gableInfillSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_GirtPosition(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property positionYProperty = Property.NewProperty(
                environment,
                GirtPosition.EntityType.PROPID_Y,
                environment.Root, GirtPosition.EntityType.PROPNAME_Y,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "CenterYCoordinate",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Center Coordinate", "", true, false, false, false, false, null),
                true
            );

            Schema girtPositionSchema = Schema.NewSchema(
                environment,
                GirtPosition.EntityType.CMF_SCHEMAID,
                environment.Root, GirtPosition.EntityType.CMF_CLASSNAME,
                "GirtPosition", "Y Axis cooridinate position information for placement of Girts",
                new Property[]
                        {
                            positionYProperty
                        },
                true
            );

            Class entityClass = environment.Classes[Entity.EntityType.CMF_CLASSID];
            Class.NewClass(
                GirtPosition.EntityType.CMF_CLASSID,
                environment.Root, GirtPosition.EntityType.CMF_CLASSNAME,
                "GirtPosition", "Y Axis cooridinate position information for placement of Girts",
                entityClass, typeof(GirtPosition.EntityType),
                new Schema[]
                    {
                        girtPositionSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_Girt(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property girtPositionProperty = Property.NewProperty(
                environment,
                Girt.EntityType.PROPID_GirtPosition,
                environment.Root, Girt.EntityType.PROPNAME_GirtPosition,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GirtPosition",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Girt Position", "Reference to global building GirtPosition that the girt is linked to", false, false, false, false, true, null),
                true
                );

            Schema girtSchema = Schema.NewSchema(
                environment,
                Girt.EntityType.CMF_SCHEMAID,
                environment.Root, Girt.EntityType.CMF_CLASSNAME,
                "Girt", "Girt properties",
                new Property[]
                    {
                        girtPositionProperty,
                    },
                true
            );

            Class baseClass = environment.Classes[LinearRunComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                Girt.EntityType.CMF_CLASSID,
                environment.Root, Girt.EntityType.CMF_CLASSNAME,
                "Girt", "Girt",
                baseClass, typeof(Girt.EntityType),
                new Schema[]
                    {
                        girtSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_Grid(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property axisXProperty = Property.NewProperty(
                environment,
                Grid.EntityType.PROPID_AxisX,
                environment.Root, Grid.EntityType.PROPNAME_AxisX,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "AxisX",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "GridAxis X", "GridAxis X", false, false, false, false, false, null),
                true
            );

            Property axisYProperty = Property.NewProperty(
                environment,
                Grid.EntityType.PROPID_AxisY,
                environment.Root, Grid.EntityType.PROPNAME_AxisY,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "AxisY",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "GridAxis Y", "GridAxis Y", false, false, false, false, false, null),
                true
            );

            Property axisZProperty = Property.NewProperty(
                environment,
                Grid.EntityType.PROPID_AxisZ,
                environment.Root, Grid.EntityType.PROPNAME_AxisZ,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "AxisZ",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "GridAxis Z", "GridAxis Z", false, false, false, false, false, null),
                true
            );


            //Place holder as this class currently has no exposed properties.
            Schema gridSchema = Schema.NewSchema(
                environment,
                Grid.EntityType.CMF_SCHEMAID,
                environment.Root, Grid.EntityType.CMF_CLASSNAME,
                "Grid", "Grid properties",
                new Property[]
                    {
                        axisXProperty,
                        axisYProperty,
                        axisZProperty
                    },
                true
            );

            Class dimensionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                Grid.EntityType.CMF_CLASSID,
                environment.Root, Grid.EntityType.CMF_CLASSNAME,
                "Grid", "Grid",
                dimensionedComponentClass, typeof(Grid.EntityType),
                new Schema[]
                    {
                        gridSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_GridAxis(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property gridlinesProperty = Property.NewProperty(
                environment,
                GridAxis.EntityType.PROPID_Gridlines,
                environment.Root, GridAxis.EntityType.PROPNAME_Gridlines,
                OrderedChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Gridlines",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Gridlines", "Collection of Gridlines for this Axis", false, false, false, false, false, null),
                true
                );

            Property dimensionsLockedProperty = Property.NewProperty(
                environment,
                GridAxis.EntityType.PROPID_DimensionsLocked,
                environment.Root, GridAxis.EntityType.PROPNAME_DimensionsLocked,
                AssociativeCollectionPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "DimensionsLocked",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Locked Dimensions", "List of locked dimensions", false, false, false, false, false, null),
                true
                );



            Schema gridAxisSchema = Schema.NewSchema(
                environment,
                GridAxis.EntityType.CMF_SCHEMAID,
                environment.Root, GridAxis.EntityType.CMF_CLASSNAME,
                "GridAxis", "GridAxis properties",
                new Property[]
                    {
                        gridlinesProperty,
                        dimensionsLockedProperty
                    },
                true
            );

            Class componentClass = environment.Classes[Component.EntityType.CMF_CLASSID];
            Class.NewClass(
                GridAxis.EntityType.CMF_CLASSID,
                environment.Root, GridAxis.EntityType.CMF_CLASSNAME,
                "GridAxis", "GridAxis",
                componentClass, typeof(GridAxis.EntityType),
                new Schema[]
                    {
                        gridAxisSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_Gridline(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property indexProperty = Property.NewProperty(
                environment,
                Gridline.EntityType.PROPID_Index,
                environment.Root, Gridline.EntityType.PROPNAME_Index,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Index",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Index", "", false, false, false, false, false, null),
                true
                );

            Property axisProperty = Property.NewProperty(
                environment,
                Gridline.EntityType.PROPID_Axis,
                environment.Root, Gridline.EntityType.PROPNAME_Axis,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Axis",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Axis", "", false, false, false, false, false, null),
                true
                );

            Property positionModeProperty = Property.NewProperty(
                environment,
                Gridline.EntityType.PROPID_PositionMode,
                environment.Root, Gridline.EntityType.PROPNAME_PositionMode,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "PositionMode",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Position Mode", "", false, false, false, false, false, null),
                true
                );

            Property coordinateProperty = Property.NewProperty(
                environment,
                Gridline.EntityType.PROPID_Coordinate,
                environment.Root, Gridline.EntityType.PROPNAME_Coordinate,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Coordinate",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Coordinate", "", false, false, true, false, false, null),
                true
                );

            Property relativeSourceProperty = Property.NewProperty(
                environment,
                Gridline.EntityType.PROPID_RelativeSource,
                environment.Root, Gridline.EntityType.PROPNAME_RelativeSource,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "RelativeSource",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Relative Source", "Specifies another gridline that this gridline is positioned relative to", true, true, false, false, true, null),
                true
                );

            Property primaryWallDirectionProperty = Property.NewProperty(
                environment,
                Gridline.EntityType.PROPID_PrimaryWallDirection,
                environment.Root, Gridline.EntityType.PROPNAME_PrimaryWallDirection,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "PrimaryWallDirection",

                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Primary Wall Direction",
                    Description = "",
                    IsUserEditable = true,
                    IsUserVisible = false,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    IsOptional = false,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        ValuesList = new List<NamedValue<int>>()
                        {
                            new NamedValue<int>((int)ModelAxisDirection.NONE, ModelAxisDirection.NONE.ToString(), ""),
                            new NamedValue<int>((int)ModelAxisDirection.Rear, ModelAxisDirection.Rear.ToString(), ""),
                            new NamedValue<int>((int)ModelAxisDirection.Front, ModelAxisDirection.Front.ToString(), ""),
                        }
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                },
                true
                );


            Schema gridlineSchema = Schema.NewSchema(
                environment,
                Gridline.EntityType.CMF_SCHEMAID,
                environment.Root, Gridline.EntityType.CMF_CLASSNAME,
                "Gridline", "Gridline properties",
                new Property[]
                    {
                        indexProperty,
                        axisProperty,
                        positionModeProperty,
                        coordinateProperty,
                        relativeSourceProperty,
                        primaryWallDirectionProperty
                    },
                true
            );

            Class componentClass = environment.Classes[Component.EntityType.CMF_CLASSID];
            Class.NewClass(
                Gridline.EntityType.CMF_CLASSID,
                environment.Root, Gridline.EntityType.CMF_CLASSNAME,
                "Gridline", "Gridline",
                componentClass, typeof(Gridline.EntityType),
                new Schema[]
                    {
                        gridlineSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_Mullion(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property indexProperty = Property.NewProperty(
                environment,
                Mullion.EntityType.PROPID_Index,
                environment.Root, Mullion.EntityType.PROPNAME_Index,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Index",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Index", "", false, true, false, false, false, null),
                true
                );

            Property gridlineZProperty = Property.NewProperty(
                   environment,
                   Mullion.EntityType.PROPID_GridlineZ,
                   environment.Root, Mullion.EntityType.PROPNAME_GridlineZ,
                   SimplePropertyType.Instance, EntityLinkValueType.Instance,
                   PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineZ",
                   FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "GridlineZ", "", false, false, false, false, false, null),
                   true
                   );

            Property gridlineXProperty = Property.NewProperty(
                   environment,
                   Mullion.EntityType.PROPID_GridlineX,
                   environment.Root, Mullion.EntityType.PROPNAME_GridlineX,
                   SimplePropertyType.Instance, EntityLinkValueType.Instance,
                   PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineX",
                   FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "GridlineX", "", false, false, false, false, false, null),
                   true
                   );

            Property xOffsetProperty = Property.NewProperty(
                   environment,
                   Mullion.EntityType.PROPID_XOffset,
                   environment.Root, Mullion.EntityType.PROPNAME_XOffset,
                   SimplePropertyType.Instance, FloatValueType.Instance,
                   PropertyScope.Entity, PropertyStorageType.CLRStorage, "XOffset",
                   FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "XOffset", "", false, false, false, false, false, null),
                   true
                   );

            Property zOffsetProperty = Property.NewProperty(
                   environment,
                   Mullion.EntityType.PROPID_ZOffset,
                   environment.Root, Mullion.EntityType.PROPNAME_ZOffset,
                   SimplePropertyType.Instance, FloatValueType.Instance,
                   PropertyScope.Entity, PropertyStorageType.CLRStorage, "ZOffset",
                   FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "ZOffset", "Specifies the offset along the Z axis (along the parent portal or awning frame) from the origin gridline to the rear of the mullion", false, false, false, false, false, null),
                   true
                   );

            Property rearZCoordinateProperty = Property.NewProperty(
                   environment,
                   Mullion.EntityType.PROPID_RearZCoordinate,
                   environment.Root, Mullion.EntityType.PROPNAME_RearZCoordinate,
                   SimplePropertyType.Instance, FloatValueType.Instance,
                   PropertyScope.Entity, PropertyStorageType.CLRStorage, "RearZCoordinate",
                   FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Rear Z Coordinate", "", false, false, false, false, false, null),
                   true
                   );

            Property openFaceDirectionProperty = Property.NewProperty(
                   environment,
                   Mullion.EntityType.PROPID_OpenFaceDirection,
                   environment.Root, Mullion.EntityType.PROPNAME_OpenFaceDirection,
                   SimplePropertyType.Instance, EnumValueType.Instance,
                   PropertyScope.Entity, PropertyStorageType.CLRStorage, "OpenFaceDirection",
                   FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Open Face Direction", "", true, true, false, false, false, null),
                   true
                   );

            Property ownerComponentProperty = Property.NewProperty(
                   environment,
                   Mullion.EntityType.PROPID_OwnerComponent,
                   environment.Root, Mullion.EntityType.PROPNAME_OwnerComponent,
                   SimplePropertyType.Instance, EntityLinkValueType.Instance,
                   PropertyScope.Entity, PropertyStorageType.CLRStorage, "OwnerComponent",
                   FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Owner Component", "", false, false, false, false, false, null),
                   true
                   );


            var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };
            Property zOffsetModeProperty = new Property(environment)
            {
                Id = Mullion.EntityType.PROPID_ZOffsetMode,
                Domain = environment.Root,
                Name = Mullion.EntityType.PROPNAME_ZOffsetMode,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Enum,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "ZOffsetMode",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Mullion Position Mode",
                    Description = "Specifies whether this mullion's position along the parent portal or awning frame is controlled by the system, or manually positioned by the user.",
                    IsUserEditable = true,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,

                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,

                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        ValuesList = new[]
                            {
                                new NamedValue<int>((int)ComponentPositionMode.Automatic, "Automatically Positioned", "The mullion is positioned automatically by the system and may be removed at any time"), 
                                new NamedValue<int>((int)ComponentPositionMode.Specified, "User-Specified Position", "The mullion is fixed in the position you specify. The system will not remove the mullion automatically if it is no longer required."), 
                            }
                    },
                },
            };
            zOffsetModeProperty.Save(recursiveSaveArgs);


            //Property yBaseProperty = new Property(environment)
            //{
            //    Id = Mullion.EntityType.PROPID_YBaseMode,
            //    Domain = environment.Root,
            //    Name = Mullion.EntityType.PROPNAME_YBaseMode,
            //    InitialState = ObjectInitState.New,

            //    Type = PropertyTypes.Simple,
            //    ValueType = ValueTypes.Enum,
            //    StorageType = PropertyStorageType.CLRStorage,
            //    ClrPropertyName = "YBase",

            //    Settings = new SimplePropertySettings(environment)
            //    {
            //        InitialState = ObjectInitState.New,
            //        Title = "Mullion Base Height",
            //        Description = "Specifies the height at the mullion base.",
            //        IsUserEditable = false,
            //        IsUserVisible = true,
            //        IsReadOnly = false,
            //        IsGroupSettable = true,

            //        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,

            //        ValueSettings = new NumericValueSettings(environment)
            //        {
            //            InitialState = ObjectInitState.New,
            //            IsOptional = true,
            //            DefaultValueNative = null
            //        },
            //    },
            //};
            //yBaseProperty.Save(recursiveSaveArgs);





            Schema mullionSchema = Schema.NewSchema(
                environment,
                Mullion.EntityType.CMF_SCHEMAID,
                environment.Root, Mullion.EntityType.CMF_CLASSNAME,
                "Mullion", "Mullion properties",
                new Property[]
                    {
                        indexProperty,
                        gridlineXProperty,
                        xOffsetProperty,

                        gridlineZProperty,
                        zOffsetModeProperty,
                        zOffsetProperty,
                        rearZCoordinateProperty,            // TODO: See if this property can be removed

                        // Bottom Height property is in WallSupportSchema

                        openFaceDirectionProperty,
                        ownerComponentProperty
                    },
                true
            );

            Class dimensionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                Mullion.EntityType.CMF_CLASSID,
                environment.Root, Mullion.EntityType.CMF_CLASSNAME,
                "Mullion", "Mullion",
                dimensionedComponentClass, typeof(Mullion.EntityType),
                new Schema[]
                    {
                        mullionSchema,
                        environment.Schemata[WallSupportSchema.CMF_SchemaId],
                        environment.Schemata[EnclosableWallSupportSchema.CMF_SchemaId],
                    },
                true
                );
        }

        private void InitializeEntityClass_Opening(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property previousOpeningOffsetProperty = Property.NewProperty(
                environment,
                Opening.EntityType.PROPID_PreviousOpeningOffset,
                environment.Root, Opening.EntityType.PROPNAME_PreviousOpeningOffset,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "PreviousOpeningOffset",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Previous Opening Offset", "", false, false, false, false, false, null),
                true
                );


            Property hCoordinateProperty = Property.NewProperty(
                environment,
                Opening.EntityType.PROPID_HCoordinate,
                environment.Root, Opening.EntityType.PROPNAME_HCoordinate,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "HCoordinate",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Horizontal Coordinate", "", false, false, false, false, false, null),
                true
                );

            var hCoordinateOffsetProperty = new Property(environment)
            {
                Id = Opening.EntityType.PROPID_HCoordinateOffset,
                Domain = environment.Root,
                Name = Opening.EntityType.PROPNAME_HCoordinateOffset,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Float,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "HCoordinateOffset",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Horizontal Coordinate Offset",
                    Description = "Shifts the opening \"left\" or \"right\" by the specified amount of millimetres",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    ValueSettings = new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                    }
                }
            };
            hCoordinateOffsetProperty.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            Property yModeProperty = new Property(environment)
            {
                Id = Opening.EntityType.PROPID_YMode,
                Domain = environment.Root,
                Name = Opening.EntityType.PROPNAME_YMode,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Enum,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Head Height Mode",
                    Description = "\"Automatic\" will adjust the opening head height so that the base of the opening matches the floor height behind the wall.",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        ValuesList = new NamedValue<int>[]
                            {
                                new NamedValue<int>(
                                        (int)OpeningPositionMode.Automatic, 
                                        "Automatic", 
                                        "Opening will be automatically moved up or down to suit the height of the floor behind the wall."
                                ), 
                                new NamedValue<int>(
                                        (int)OpeningPositionMode.SpecifiedPosition, 
                                        "Specified Height", 
                                        "Base, or Head of opening will be set at the height specified."
                                ), 
                            },
                        DefaultValueNative = (int)OpeningPositionMode.Automatic
                    }
                }
            };
            yModeProperty.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            var includeOpeningInPartsListProperty = new Property(environment)
            {
                Id = Opening.EntityType.PROPID_IncludeOpeningInPartsList,
                Domain = environment.Root,
                Name = Opening.EntityType.PROPNAME_IncludeOpeningInPartsList,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Boolean,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "IncludeOpeningInPartsList",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Include Opening in Parts List",
                    Description = "Include the central door/roll-a-door/window part in the building materials list. This option can be set to \"no\" in cases where a customer already has a roll-a-door, aluminium framed window, or personal access door that they wish to fit to the building.",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    ValueSettings = new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        DefaultValue = true,
                    }
                }
            };
            includeOpeningInPartsListProperty.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            Property previousOpeningProperty = Property.NewProperty(
                  environment,
                  Opening.EntityType.PROPID_PreviousOpening,
                  environment.Root, Opening.EntityType.PROPNAME_PreviousOpening,
                  SimplePropertyType.Instance, EntityLinkValueType.Instance,
                  PropertyScope.Entity, PropertyStorageType.CLRStorage, "PreviousOpening",
                  FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Previous Opening", "", false, false, false, false, false, null),
                  true
                  );

            Property nextOpeningProperty = Property.NewProperty(
                  environment,
                  Opening.EntityType.PROPID_NextOpening,
                  environment.Root, Opening.EntityType.PROPNAME_NextOpening,
                  SimplePropertyType.Instance, EntityLinkValueType.Instance,
                  PropertyScope.Entity, PropertyStorageType.CLRStorage, "NextOpening",
                  FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Next Opening", "", false, false, false, false, false, null),
                  true
                  );


            Property end1AnchorLinksProperty = Property.NewProperty(
                  environment,
                  Opening.EntityType.PROPID_End1AnchorLinks,
                  environment.Root, Opening.EntityType.PROPNAME_End1AnchorLinks,
                  OrderedChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                  PropertyScope.Entity, PropertyStorageType.CLRStorage, "End1AnchorLinks",
                  FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "End 1 Anchor Links", "", false, false, false, false, false, null),
                  true
                  );


            Property end2AnchorLinksProperty = Property.NewProperty(
                  environment,
                  Opening.EntityType.PROPID_End2AnchorLinks,
                  environment.Root, Opening.EntityType.PROPNAME_End2AnchorLinks,
                  OrderedChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                  PropertyScope.Entity, PropertyStorageType.CLRStorage, "End2AnchorLinks",
                  FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "End 2 Anchor Links", "", false, false, false, false, false, null),
                  true
                  );



            Property yProperty = Property.NewProperty(
                environment,
                Opening.EntityType.PROPID_Y,
                environment.Root, Opening.EntityType.PROPNAME_Y,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Y",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Base Height", "", true, true, false, true, false, null),
                true
                );

            Property widthProperty = Property.NewProperty(
                environment,
                Opening.EntityType.PROPID_Width,
                environment.Root, Opening.EntityType.PROPNAME_Width,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Width",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Width", "", true, true, false, true, false, null),
                true
                );

            Property heightProperty = Property.NewProperty(
                environment,
                Opening.EntityType.PROPID_Height,
                environment.Root, Opening.EntityType.PROPNAME_Height,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Height",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Height", "", true, true, false, true, false, null),
                true
                );

            Property definitionProperty = Property.NewProperty(
                  environment,
                  Opening.EntityType.PROPID_Definition,
                  environment.Root, Opening.EntityType.PROPNAME_Definition,
                  SimplePropertyType.Instance, EntityLinkValueType.Instance,
                  PropertyScope.Entity, PropertyStorageType.CLRStorage, "Definition",
                  FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Opening Definition", "Provides information about the opening, such as width / height and design", false, true, false, false, true, null),
                  true
                  );

            Property end1OpeningMullionProperty = Property.NewProperty(
                  environment,
                  Opening.EntityType.PROPID_End1OpeningMullion,
                  environment.Root, Opening.EntityType.PROPNAME_End1OpeningMullion,
                  SimplePropertyType.Instance, EntityChildValueType.Instance,
                  PropertyScope.Entity, PropertyStorageType.CLRStorage, "End1OpeningMullion",
                  FSStorageCompatibility.InitNewSimplePropertySettings( 
                        domain:environment.Root, 
                        label:"End 1 Opening Mullion", 
                        description:"A child mullion that supports the opening at End 1",
                        isUserEditable:false, 
                        isUserVisible:false, 
                        isReadOnly:false, 
                        isGroupSettable:false, 
                        isOptional:true, 
                        defaultValue:null
                    ),
                  true
            );

            Property end2OpeningMullionProperty = Property.NewProperty(
                  environment,
                  Opening.EntityType.PROPID_End2OpeningMullion,
                  environment.Root, Opening.EntityType.PROPNAME_End2OpeningMullion,
                  SimplePropertyType.Instance, EntityChildValueType.Instance,
                  PropertyScope.Entity, PropertyStorageType.CLRStorage, "End2OpeningMullion",
                  FSStorageCompatibility.InitNewSimplePropertySettings(
                        domain: environment.Root,
                        label: "End 2 Opening Mullion",
                        description: "A child mullion that supports the opening at End 2",
                        isUserEditable: false,
                        isUserVisible: false,
                        isReadOnly: false,
                        isGroupSettable: false,
                        isOptional: true,
                        defaultValue: null
                    ),
                  true
            );


            //Property end1LinkedMullionProperty = Property.NewProperty(
            //      environment,
            //      Opening.EntityType.PROPID_End1LinkedMullion,
            //      environment.Root, Opening.EntityType.PROPNAME_End1LinkedMullion,
            //      SimplePropertyType.Instance, EntityLinkValueType.Instance,
            //      PropertyScope.Entity, PropertyStorageType.CLRStorage, "End1LinkedMullion",
            //      FSStorageCompatibility.InitNewSimplePropertySettings(
            //            domain: environment.Root,
            //            label: "End 1 Linked Mullion",
            //            description: "An optional linked mullion that moves with End 1",
            //            isUserEditable: false,
            //            isUserVisible: false,
            //            isReadOnly: false,
            //            isGroupSettable: false,
            //            isOptional: true,
            //            defaultValue: null
            //        ),
            //      true
            //);

            //Property end2LinkedMullionProperty = Property.NewProperty(
            //      environment,
            //      Opening.EntityType.PROPID_End2LinkedMullion,
            //      environment.Root, Opening.EntityType.PROPNAME_End2LinkedMullion,
            //      SimplePropertyType.Instance, EntityLinkValueType.Instance,
            //      PropertyScope.Entity, PropertyStorageType.CLRStorage, "End2LinkedMullion",
            //      FSStorageCompatibility.InitNewSimplePropertySettings(
            //            domain: environment.Root,
            //            label: "End 2 Linked Mullion",
            //            description: "An optional linked mullion that moves with End 2",
            //            isUserEditable: false,
            //            isUserVisible: false,
            //            isReadOnly: false,
            //            isGroupSettable: false,
            //            isOptional: true,
            //            defaultValue: null
            //        ),
            //      true
            //);

            Property isSupportBisectableProperty = Property.NewProperty(
                environment,
                Opening.EntityType.PROPID_IsSupportBisectable,
                environment.Root, Opening.EntityType.PROPNAME_IsSupportBisectable,
                SimplePropertyType.Instance, BooleanValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "IsSupportBisectable",
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Can be Placed in Front of Wall Frame?",
                    Description = "Specifies whether wall framing will be automatically arranged around this opening. If this property is set to Yes then framing will ignore the opening. If set to No then framing will be moved to avoid the opening.",
                    IsUserEditable = true,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    IsOptional = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                },
                true
            );


            var headFlashingIsFittedProperty = new Property(environment)
            {
                Id = Opening.EntityType.PROPID_HeadFlashingIsFitted,
                Domain = environment.Root,
                Name = Opening.EntityType.PROPNAME_HeadFlashingIsFitted,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Boolean,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "HeadFlashingIsFitted",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Head Flashing Is Fitted?",
                    Description = "Specifies whether a head flashing is fitted to this opening",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    ValueSettings = new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        DefaultValueNative = true
                    }
                }
            };
            headFlashingIsFittedProperty.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            var headFlashingPartProperty = new Property(environment)
            {
                Id = Opening.EntityType.PROPID_HeadFlashingPart,
                Domain = environment.Root,
                Name = Opening.EntityType.PROPNAME_HeadFlashingPart,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "HeadFlashingPart",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Head Flashing Type",
                    Description = "Sets the type of head flashing used for this opening",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AllowedClassName = Flashing.EntityType.CMF_ClassName
                    }
                }
            };
            headFlashingPartProperty.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });



            var end1SideFlashingIsFittedProperty = new Property(environment)
            {
                Id = Opening.EntityType.PROPID_End1SideFlashingIsFitted,
                Domain = environment.Root,
                Name = Opening.EntityType.PROPNAME_End1SideFlashingIsFitted,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Boolean,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "End1SideFlashingIsFitted",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "End 1 Side Flashing Is Fitted?",
                    Description = "Specifies whether a side flashing is fitted to this opening",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    ValueSettings = new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        DefaultValueNative = true
                    }
                }
            };
            end1SideFlashingIsFittedProperty.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            var end2SideFlashingIsFittedProperty = new Property(environment)
            {
                Id = Opening.EntityType.PROPID_End2SideFlashingIsFitted,
                Domain = environment.Root,
                Name = Opening.EntityType.PROPNAME_End2SideFlashingIsFitted,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Boolean,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "End2SideFlashingIsFitted",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "End 2 Side Flashing Is Fitted?",
                    Description = "Specifies whether a side flashing is fitted to this opening",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    ValueSettings = new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        DefaultValueNative = true
                    }
                }
            };
            end2SideFlashingIsFittedProperty.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


            var end1SideFlashingPartProperty = new Property(environment)
            {
                Id = Opening.EntityType.PROPID_End1SideFlashingPart,
                Domain = environment.Root,
                Name = Opening.EntityType.PROPNAME_End1SideFlashingPart,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "End1SideFlashingPart",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "End 1 Side Flashing Type",
                    Description = "Sets the type of side flashing used for this opening",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AllowedClassName = Flashing.EntityType.CMF_ClassName
                    }
                }
            };
            end1SideFlashingPartProperty.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            var end2SideFlashingPartProperty = new Property(environment)
            {
                Id = Opening.EntityType.PROPID_End2SideFlashingPart,
                Domain = environment.Root,
                Name = Opening.EntityType.PROPNAME_End2SideFlashingPart,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "End2SideFlashingPart",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "End 2 Side Flashing Type",
                    Description = "Sets the type of side flashing used for this opening",
                    IsUserVisible = true,
                    IsUserEditable = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AllowedClassName = Flashing.EntityType.CMF_ClassName
                    }
                }
            };
            end2SideFlashingPartProperty.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });



            var flashingFinishProperty = environment.Properties[Building.EntityType.PROPID_FlashingFinish];
            var openingFinishProperty = environment.Properties[Building.EntityType.PROPID_OpeningFinish];


            Schema openingSchema = Schema.NewSchema(
                environment,
                Opening.EntityType.CMF_SCHEMAID,
                environment.Root, Opening.EntityType.CMF_CLASSNAME,
                "Opening", "Opening properties",
                new Property[]
                    {
                        definitionProperty,
                        isSupportBisectableProperty,

                        end1AnchorLinksProperty,
                        end2AnchorLinksProperty,

                        end1OpeningMullionProperty,
                        end2OpeningMullionProperty,

                        //end1LinkedMullionProperty,
                        //end2LinkedMullionProperty,

                        hCoordinateProperty,
                        hCoordinateOffsetProperty,

                        yModeProperty,
                        yProperty,

                        previousOpeningOffsetProperty,

                        previousOpeningProperty,
                        nextOpeningProperty,

                        widthProperty,
                        heightProperty,

                        flashingFinishProperty,
                        openingFinishProperty,

                        includeOpeningInPartsListProperty,

                        headFlashingIsFittedProperty,
                        headFlashingPartProperty,
                        end1SideFlashingIsFittedProperty,
                        end1SideFlashingPartProperty,
                        end2SideFlashingIsFittedProperty,
                        end2SideFlashingPartProperty,
                    },
                true
                );

            Class dimensionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class openingClass = Class.NewClass(
                Opening.EntityType.CMF_CLASSID,
                environment.Root, Opening.EntityType.CMF_CLASSNAME,
                "Opening", "Opening",
                dimensionedComponentClass, typeof(Opening.EntityType),
                new Schema[]
                    {
                        openingSchema
                    },
                true
                );


            openingClass.RegisterPropertySettings(
                flashingFinishProperty,
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Flashing Finish",
                    Description = "Sheet metal surface treatment used in flashings around this opening.",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = false, 
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,

                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new[]
                        {
                            MetalFinish.EntityType.CMF_CLASSNAME
                        }
                    }
                }
            );

            var openingFinishSettings = (SimplePropertySettings)openingFinishProperty.Settings.Duplicate();
            openingFinishSettings.Title = "Opening Finish";
            openingFinishSettings.Description = "Sheet metal surface treatment used in the actual opening or its frame (e.g. Window Frame or PA Door surface).";

            openingClass.RegisterPropertySettings(
                openingFinishProperty,
                openingFinishSettings
            );

            openingClass.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced});

        }



        private void InitializeEntityClass_Opening_ClearOpening(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };

            Class openingResizableClass = environment.Classes[OpeningResizable.EntityType.CMF_CLASSID];
            var openingClass = Class.NewClass(
                ClearOpening.EntityType.CMF_CLASSID,
                environment.Root, ClearOpening.EntityType.CMF_CLASSNAME,
                "Clear Opening", "A Clear Opening is a hole in a wall, finished with flashing on three sides.",
                openingResizableClass, typeof(ClearOpening.EntityType),
                new Schema[] { },
                true
            );


            var openingFinishProperty = environment.Properties[Building.EntityType.PROPID_OpeningFinish];
            var openingFinishSettings = (SimplePropertySettings)openingFinishProperty.Settings.Duplicate();

            openingFinishSettings.IsUserEditable = false;
            openingFinishSettings.IsUserVisible = false;

            openingClass.RegisterPropertySettings(
                openingFinishProperty,
                openingFinishSettings
            );


            // Override Property Settings for "Include Opening In Parts List" property
            var includeOpeningInPartsListPropertySettings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(
                environment,
                ClearOpening.EntityType.CMF_CLASSID,
                Opening.EntityType.PROPID_IncludeOpeningInPartsList
            );
            includeOpeningInPartsListPropertySettings.IsUserEditable = false;
            includeOpeningInPartsListPropertySettings.IsUserVisible = false;
            ((BooleanValueSettings)includeOpeningInPartsListPropertySettings.ValueSettings).DefaultValue = false;

            openingClass.Save(recursiveSaveArgs);

        }

        private void InitializeEntityClass_Opening_RAD(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            var recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced};



            Property isWindlockedProperty = new Property(environment)
            {
                Id = RAD.EntityType.PROPID_WindlockIsFitted,
                Domain = environment.Root,
                Name = RAD.EntityType.PROPNAME_WindlockIsFitted,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Boolean,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "IsWindlocked",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Windlocks Are Fitted?",
                    Description = "Specifies whether the Roll-a-Door will use Wind Locked tracks, or standard tracks. This property can only be changed if the door type is set to \"select automatically\"",
                    IsUserEditable = true,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,

                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,

                    ValueSettings = new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false
                    },
                },
            };
            isWindlockedProperty.Save(recursiveSaveArgs);


            Property driveTypeProperty = new Property(environment)
            {
                Id = RAD.EntityType.PROPID_DriveType,
                Domain = environment.Root,
                Name = RAD.EntityType.PROPNAME_DriveType,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "DriveType",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Drive Type Supplied",
                    Description = "Specifies a type of mechanism to raise and lower the roller door. Doors over a certain size will require either a chain drive or motor drive as they will be too heavy and/or high to raise and lower by hand.",
                    IsUserEditable = false,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,

                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,

                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                        {
                            RadDrivePart.EntityType.CMF_ClassName,
                            RadDriveSupplierPart.EntityType.CMF_CLASSNAME,
                        }
                    },
                },
            };
            driveTypeProperty.Save(recursiveSaveArgs);

            Property drivePreferenceProperty = new Property(environment)
            {
                Id = RAD.EntityType.PROPID_DrivePreference,
                Domain = environment.Root,
                Name = RAD.EntityType.PROPNAME_DrivePreference,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "DrivePreference",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Drive Preference",
                    Description = "Specifies a preferred type of mechanism to raise and lower the roller door. If the preferred drive type is not compatible with the size and type of door selected then the system will override the preference automatically. If this property is left on the default, then the drive type specified by the door manufacturer will be used wherever the door would be supplied with a mechanical drive.",
                    IsUserEditable = true,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,

                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,

                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,

                        IsOptional = true,
                        EmptyLabel = "Use drive supplied with door",

                        AllowedClassNamesList = new[]
                        {
                            RadDrivePart.EntityType.CMF_ClassName,
                            RadDriveSupplierPart.EntityType.CMF_CLASSNAME,
                        }
                    },
                },
            };
            driveTypeProperty.Save(recursiveSaveArgs);


            Property driveSideProperty = new Property(environment)
            {
                Id = RAD.EntityType.PROPID_DriveSide,
                Domain = environment.Root,
                Name = RAD.EntityType.PROPNAME_DriveSide,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.Enum,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "DriveSide",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Drive Location",
                    Description = "Selects whether the drive (if fitted) will be mounted at the left, or the right side of the door (when viewed from the outside looking in)",
                    IsUserEditable = true,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,

                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,

                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        ValuesList = new[]
                            {
                                new NamedValue<int>((int)OpeningSide.Left, "Left Side", "Motor or chain drive (if fitted) will be located at the left side of the roller door (as viewed from the outside looking in)"), 
                                new NamedValue<int>((int)OpeningSide.Right, "Right Side", "Motor or chain drive (if fitted) will be located at the right side of the roller door (as viewed from the outside looking in)"), 
                            }
                    },
                },
            };
            driveSideProperty.Save(recursiveSaveArgs);

            Property radDefinitionProperty = new Property(environment)
            {
                Id = RAD.EntityType.PROPID_RadDefinition,
                Domain = environment.Root,
                Name = RAD.EntityType.PROPNAME_RadDefinition,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "RadDefinition",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Roll-a-Door Type",
                    Description = "Specifies which type of roll-a-door to fit",
                    IsUserEditable = true,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,

                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,

                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AllowedClassName = RadSupplierPart.EntityType.CMF_CLASSNAME,
                        EmptyLabel = "Select Automatically ..."
                    },
                },
            };
            radDefinitionProperty.Save(recursiveSaveArgs);



            var radSchema = new Resolv.CMF.Schema.Schema(environment)
            {
                Id = RAD.EntityType.CMF_SCHEMAID,
                Domain = environment.Root,
                Name = RAD.EntityType.CMF_SCHEMANAME,
                InitialState = ObjectInitState.New,

                Title = "Roll-a-Door",
                Description = "Properties specific to Roll-a-Door openings",

                PropertiesList = new[] 
                {
                    driveTypeProperty,

                    drivePreferenceProperty,
                    driveSideProperty,
                    isWindlockedProperty,
                    radDefinitionProperty,
                }
            };
            radSchema.Save(recursiveSaveArgs);


            Class openingResizableClass = environment.Classes[OpeningResizable.EntityType.CMF_CLASSID];
            var radClass = Class.NewClass(
                RAD.EntityType.CMF_CLASSID,
                environment.Root, RAD.EntityType.CMF_CLASSNAME,
                "Roll-a-Door", "A Roll-a-Door is a large door, suitable for allowing vehicles to enter and exit a building",
                openingResizableClass, typeof(RAD.EntityType),
                new Schema[] { radSchema },
                true
            );


            // Override Property Settings
                // Opening Finish (Rename)
                var openingFinishProperty = environment.Properties[Building.EntityType.PROPID_OpeningFinish];
                var openingFinishSettings = (SimplePropertySettings)openingFinishProperty.Settings.Duplicate();
                openingFinishSettings.Title = "Door Finish";
                openingFinishSettings.Description = "Sheet metal surface treatment used on the roll-a-door curtain";

                radClass.RegisterPropertySettings(
                    openingFinishProperty,
                    openingFinishSettings
                );


                // Override Property Settings for "Include Opening In Parts List" property
                var includeOpeningInPartsListPropertySettings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(
                    environment,
                    RAD.EntityType.CMF_CLASSID,
                    Opening.EntityType.PROPID_IncludeOpeningInPartsList
                );
                includeOpeningInPartsListPropertySettings.Title = "Include Roll-a-Door in Parts List";
                includeOpeningInPartsListPropertySettings.Description = "Include the roll-a-door, drive and tracks in the building materials list. This option can be set to \"no\" in cases where a customer already has a roll-a-door that they wish to fit to the building. Only the jambs and supporting framework will be supplied.";


                radClass.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

        }


        private void InitializeEntityClass_Opening_FixedOpening(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Class openingClass = environment.Classes[Opening.EntityType.CMF_CLASSID];
            Class.NewClass(
                OpeningFixed.EntityType.CMF_CLASSID,
                environment.Root, OpeningFixed.EntityType.CMF_CLASSNAME,
                "Fixed-Size Opening", "Fixed-Size openings, such as windows and personal access doors, have their size determined by the type of component placed in the wall.",
                openingClass, typeof(OpeningFixed.EntityType),
                new Schema[]
                    {
                    },
                true
            );
        }


        private void InitializeEntityClass_Opening_PADoor(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };

            Property hingeSideProperty = Property.NewProperty(
                  environment,
                  PADoor.EntityType.PROPID_HingeSide,
                  environment.Root, PADoor.EntityType.PROPNAME_HingeSide,
                  SimplePropertyType.Instance, EnumValueType.Instance,
                  PropertyScope.Entity, PropertyStorageType.CLRStorage, "HingeSide",
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Hinge Side",
                        Description = "Selects whether this will be a left, or right hinged door.",
                        IsUserEditable = true,
                        IsUserVisible = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        IsOptional = true,
                        ValueSettings = new EnumValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            ValuesList = new []
                            {
                                new NamedValue<int>((int)OpeningSide.Left, "Left Hinged", "Hinges will be placed on the left side of the door, as viewed from the sheeted side of the wall"), 
                                new NamedValue<int>((int)OpeningSide.Right, "Right Hinged", "Hinges will be placed on the right side of the door, as viewed from the sheeted side of the wall"), 
                            }
                        },
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                    },
                  true
            );

            Schema paDoorSchema = Schema.NewSchema(
                environment,
                PADoor.EntityType.CMF_SCHEMAID,
                environment.Root, PADoor.EntityType.CMF_CLASSNAME,
                "PA Door", "PA Door Properties",
                new Property[]
                    {
                        hingeSideProperty
                    },
                true
                );


            Class openingFixedClass = environment.Classes[OpeningFixed.EntityType.CMF_CLASSID];
            var openingClass = Class.NewClass(
                PADoor.EntityType.CMF_CLASSID,
                environment.Root, PADoor.EntityType.CMF_CLASSNAME,
                "Personal Access Door", "A personal access foor is a small, fixed-size, hinged door designed to allow people to enter or exit a building.",
                openingFixedClass, typeof(PADoor.EntityType),
                new Schema[]
                    {
                        paDoorSchema
                    },
                true
            );


            var openingFinishProperty = environment.Properties[Building.EntityType.PROPID_OpeningFinish];
            var openingFinishSettings = (SimplePropertySettings)openingFinishProperty.Settings.Duplicate();

            openingFinishSettings.Title = "Door Finish";
            openingFinishSettings.Description = "Specifies the type/colour of metal finish to be used in the roller door itself";

            openingClass.RegisterPropertySettings(
                openingFinishProperty,
                openingFinishSettings
            );

            openingClass.Save(recursiveSaveArgs);
        }


        private void InitializeEntityClass_PortalFrame(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property indexProperty = Property.NewProperty(
                environment,
                PortalFrame.EntityType.PROPID_Index,
                environment.Root, PortalFrame.EntityType.PROPNAME_Index,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Index",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Index", "", false, false, false, false, false, null),
                true
                );


            new Property(environment)
            {
                Id = PortalFrame.EntityType.PROPID_IsApexTieFitted,
                Domain = environment.Root,
                Name = PortalFrame.EntityType.PROPNAME_IsApexTieFitted,
                InitialState = ObjectInitState.New,

                Type = SimplePropertyType.Instance,
                ValueType = ValueTypes.Boolean,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "IsApexTieFitted",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Apex Tie is Fitted",
                    Description = "Specifies whether the portal frame has an apex tie fitted. This property is managed automatically by the system.",
                    IsUserEditable = false,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    IsOptional = false,
                    ValueSettings = new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        NullValueIsAllowed = false,
                        DefaultValueNative = false
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                }
            }.Save();
            Property isApexTieFittedProperty = environment.Properties[PortalFrame.EntityType.PROPID_IsApexTieFitted];



            new Property(environment)
            {
                Id = PortalFrame.EntityType.PROPID_IsKBraceFitted,
                Domain = environment.Root,
                Name = PortalFrame.EntityType.PROPNAME_IsKBraceFitted,
                InitialState = ObjectInitState.New,

                Type = SimplePropertyType.Instance,
                ValueType = ValueTypes.Boolean,
                StorageType = PropertyStorageType.CLRStorage,
                ClrPropertyName = "IsKBraceFitted",

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Cross Brace is Fitted",
                    Description = "Specifies whether the bay to the left of the portal frame has diagonal cross bracing fitted",
                    IsUserEditable = false,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    IsOptional = false,
                    ValueSettings = new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        NullValueIsAllowed = false,
                        DefaultValueNative = false
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                }
            }.Save();
            Property isKBraceFittedProperty = environment.Properties[PortalFrame.EntityType.PROPID_IsKBraceFitted];


            Property wallAlignmentProperty = Property.NewProperty(
               environment,
               PortalFrame.EntityType.PROPID_WallAlignment,
               environment.Root, PortalFrame.EntityType.PROPNAME_WallAlignment,
               SimplePropertyType.Instance, EnumValueType.Instance,
               PropertyScope.Entity, PropertyStorageType.CLRStorage, "WallAlignment",
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "End Wall Alignment",
                    Description = "Specifies whether end walls on this portal frame should be mounted Flush, or to the outside of the frame",
                    IsUserEditable = true,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    IsOptional = false,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        ValuesList = new[]
                        {
                            new NamedValue<int>((int)WallAlignment.Outside, "Outside Aligned", "Girts are mounted on the outside face of columns, placing the sheeting approximately 60mm out from the outside face of the column (depending on the material used for girts)"), 
                            new NamedValue<int>((int)WallAlignment.Flush, "Flush Aligned", "Girts are cut and mounted flush between columns so that the wall sheeting may be screwed directly to the face of columns. This also creates slightly more head-room for roller doors in end walls."), 
                        },
                        DefaultValue = (int)WallAlignment.Outside
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                },
               true
               );

            Property frontSupportProperty = Property.NewProperty(
                environment,
                PortalFrame.EntityType.PROPID_FrontSupport,
                environment.Root, PortalFrame.EntityType.PROPNAME_FrontSupport,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "FrontSupport",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Front Support", "", false, false, false, false, true, null),
                true
                );

            Property frontAwningFrameProperty = Property.NewProperty(
                environment,
                PortalFrame.EntityType.PROPID_FrontAwningFrame,
                environment.Root, PortalFrame.EntityType.PROPNAME_FrontAwningFrame,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "FrontAwningFrame",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Front AwningFrame", "", false, false, false, false, true, null),
                true
                );

            Property rearAwningFrameProperty = Property.NewProperty(
                environment,
                PortalFrame.EntityType.PROPID_RearAwningFrame,
                environment.Root, PortalFrame.EntityType.PROPNAME_RearAwningFrame,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "RearAwningFrame",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Rear AwningFrame", "", false, false, false, false, true, null),
                true
                );

            Property rearSupportProperty = Property.NewProperty(
                environment,
                PortalFrame.EntityType.PROPID_RearSupport,
                environment.Root, PortalFrame.EntityType.PROPNAME_RearSupport,
                SimplePropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "RearSupport",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Rear Support", "", false, false, false, false, true, null),
                true
                );

            // These two properties are just "wrappers" for a test of whether the front/rear support is a column or raking beam. They have been made virtual
            //Property FrontColumnIsRemovedProperty = Property.NewProperty(
            //   environment,
            //   PortalFrame.EntityType.PROPID_FrontColumnIsRemoved,
            //   environment.Root, PortalFrame.EntityType.PROPNAME_FrontColumnIsRemoved,
            //   SimplePropertyType.Instance, BooleanValueType.Instance,
            //   PropertyScope.Entity, PropertyStorageType.CLRStorage, "FrontColumnIsRemoved",
            //   FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Front Column is Removed", "", true, true, false, true, false, null),
            //   true
            //   );

            //Property RearColumnIsRemovedProperty = Property.NewProperty(
            //   environment,
            //   PortalFrame.EntityType.PROPID_RearColumnIsRemoved,
            //   environment.Root, PortalFrame.EntityType.PROPNAME_RearColumnIsRemoved,
            //   SimplePropertyType.Instance, BooleanValueType.Instance,
            //   PropertyScope.Entity, PropertyStorageType.CLRStorage, "RearColumnIsRemoved",
            //   FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Rear Column is Removed", "", true, true, false, true, false, null),
            //   true
            //   );

            Property offsetProperty = Property.NewProperty(
               environment,
               PortalFrame.EntityType.PROPID_Offset,
               environment.Root, PortalFrame.EntityType.PROPNAME_Offset,
               SimplePropertyType.Instance, IntegerValueType.Instance,
               PropertyScope.Entity, PropertyStorageType.CLRStorage, "Offset",
               FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Offset", "", true, true, false, false, false, null),
               true
               );

            Property mullionsProperty = Property.NewProperty(
               environment,
               PortalFrame.EntityType.PROPID_Mullions,
               environment.Root, PortalFrame.EntityType.PROPNAME_Mullions,
               OrderedChildEntityPropertyType.Instance, EntityChildValueType.Instance,
               PropertyScope.Entity, PropertyStorageType.CLRStorage, "Mullions",
               FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Mullions", "", false, false, false, false, false, null),
               true
               );
            //MullionsProperty.CollectionIndexLinkedPropertyName = Mullion.EntityType.PROPNAME_Index;
            //MullionsProperty.CollectionParentLinkedPropertyName = Component.EntityType.PROPNAME_Parent;

            Property openFaceDirectionProperty = Property.NewProperty(
               environment,
               PortalFrame.EntityType.PROPID_OpenFaceDirection,
               environment.Root, PortalFrame.EntityType.PROPNAME_OpenFaceDirection,
               SimplePropertyType.Instance, EnumValueType.Instance,
               PropertyScope.Entity, PropertyStorageType.CLRStorage, "OpenFaceDirection",
                    new SimplePropertySettings(environment)
                    {
                        Id = new Guid("2A167A32-5316-4235-B375-59A8A0854285"),
                        InitialState = ObjectInitState.New,
                        Title = "Open Face Direction",
                        Description = "Sets the direction (left or right) that the open face of the portal frame rafters and column(s) c-section points",
                        IsUserEditable = true,
                        IsUserVisible = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        IsOptional = false,
                        ValueSettings = new EnumValueSettings(environment)
                        {
                            Id = new Guid("4D58D036-8324-4F9B-9C74-179955A340B7"),
                            InitialState = ObjectInitState.New,
                            ValuesList = new[]
                            {
                                new NamedValue<int>((int)ModelAxisDirection.Left, "Left", ""), 
                                new NamedValue<int>((int)ModelAxisDirection.Right, "Right", ""),
                            },
                            DefaultValueNative = (int)ModelAxisDirection.Right,
                        },
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    },
               true
               );

            Property gridlineXProperty = Property.NewProperty(
               environment,
               PortalFrame.EntityType.PROPID_GridlineX,
               environment.Root, PortalFrame.EntityType.PROPNAME_GridlineX,
               SimplePropertyType.Instance, EntityChildValueType.Instance,
               PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineX",
               FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "X Gridline", "Gridline that determines the portal frame position along the length of the shed", false, false, false, false, true, null),
               true
               );


            Schema portalFrameSchema = Schema.NewSchema(
                environment,
                PortalFrame.EntityType.CMF_SCHEMAID,
                environment.Root, PortalFrame.EntityType.CMF_CLASSNAME,
                "PortalFrame", "PortalFrame properties",
                new Property[]
                    {
                        indexProperty,
                        offsetProperty,
                        wallAlignmentProperty,
                        frontSupportProperty,
                        rearSupportProperty,

                        frontAwningFrameProperty,
                        rearAwningFrameProperty,

                        mullionsProperty,

                        openFaceDirectionProperty,

                        gridlineXProperty,

                        isApexTieFittedProperty,
                        isKBraceFittedProperty
                    },
                true
            );

            Class dimensionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                PortalFrame.EntityType.CMF_CLASSID,
                environment.Root, PortalFrame.EntityType.CMF_CLASSNAME,
                "PortalFrame", "PortalFrame",
                dimensionedComponentClass, typeof(PortalFrame.EntityType),
                new Schema[]
                    {
                        portalFrameSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_Purlin(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            //Place holder as this class currently has no exposed properties.
            /*Schema purlinSchema = Schema.NewSchema(
                environment,
                Purlin.EntityType.CMF_SCHEMAID,
                environment.Root, Purlin.EntityType.CMF_CLASSNAME,
                "Purlin", "Purlin properties",
                new Property[]
                    {
                    },
                true
            );*/

            Class baseClass = environment.Classes[LinearRunComponent.EntityType.CMF_CLASSID];

            Class.NewClass(
                BuildingPurlin.EntityType.CMF_CLASSID,
                environment.Root, BuildingPurlin.EntityType.CMF_CLASSNAME,
                "Main Building Purlin", "Purlin (tophat) in the main building roof",
                baseClass, typeof(BuildingPurlin.EntityType),
                null,
                true
                );

            Class.NewClass(
                AwningPurlin.EntityType.CMF_CLASSID,
                environment.Root, AwningPurlin.EntityType.CMF_CLASSNAME,
                "Awning Purlin", "Purlin (C-Section) located in an awning",
                baseClass, typeof(AwningPurlin.EntityType),
                null,
                true
                );

            Class.NewClass(
                BuildingEavePurlin.EntityType.CMF_CLASSID,
                environment.Root, BuildingEavePurlin.EntityType.CMF_CLASSNAME,
                "Main Building Eave Purlin", "Purlin (C-Section) at the top of the main building columns / perimeter of the roof",
                baseClass, typeof(BuildingEavePurlin.EntityType),
                null,
                true
                );
        }

        private void InitializeEntityClass_RakingBeam(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            //Place holder as this class currently has no exposed properties.
            /*Schema rakingBeamSchema = Schema.NewSchema(
                environment,
                RakingBeam.EntityType.CMF_SCHEMAID,
                environment.Root, RakingBeam.EntityType.CMF_CLASSNAME,
                "RakingBeam", "RakingBeam properties",
                new Property[]
                    {
                    },
                true
            );*/

            Class supportClass = environment.Classes[PortalFrameSupport.EntityType.CMF_CLASSID];
            Class.NewClass(
                RakingBeam.EntityType.CMF_CLASSID,
                environment.Root, RakingBeam.EntityType.CMF_CLASSNAME,
                "RakingBeam", "RakingBeam",
                supportClass, typeof(RakingBeam.EntityType),
                null,
                true
                );
        }

        private void InitializeEntityClass_SectionComponent(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property leftAnchorProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_LeftAnchorComponent,
                environment.Root, SectionComponent.EntityType.PROPNAME_LeftAnchorComponent,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_LeftAnchorComponent,
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Left Anchor Component", "", false, false, false, false, true, null),
                true
                );

            Property rightAnchorProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_RightAnchorComponent,
                environment.Root, SectionComponent.EntityType.PROPNAME_RightAnchorComponent,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_RightAnchorComponent,
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Right Anchor Component", "", false, false, false, false, true, null),
                true
                );

            Property frontAnchorProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_FrontAnchorComponent,
                environment.Root, SectionComponent.EntityType.PROPNAME_FrontAnchorComponent,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_FrontAnchorComponent,
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Front Anchor Component", "", false, false, false, false, true, null),
                true
                );

            Property rearAnchorProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_RearAnchorComponent,
                environment.Root, SectionComponent.EntityType.PROPNAME_RearAnchorComponent,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_RearAnchorComponent,
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Rear Anchor Component", "", false, false, false, false, true, null),
                true
                );

            Property bottomAnchorProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_BottomAnchorComponent,
                environment.Root, SectionComponent.EntityType.PROPNAME_BottomAnchorComponent,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_BottomAnchorComponent,
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Bottom Anchor Component", "", false, false, false, false, true, null),
                true
                );

            Property topAnchorProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_TopAnchorComponent,
                environment.Root, SectionComponent.EntityType.PROPNAME_TopAnchorComponent,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_TopAnchorComponent,
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Top Anchor Component", "", false, false, false, false, true, null),
                true
                );


            Property leftAlignmentProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_LeftAnchorAlignment,
                environment.Root, SectionComponent.EntityType.PROPNAME_LeftAnchorAlignment,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_LeftAnchorAlignment,
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Left Anchor Alignment",
                    Description = "",
                    IsUserEditable = false,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        ValuesList = new NamedValue<int>[]
                                                {
                                                    new NamedValue<int>((int)ModelAxisDirection.Left, "Left", ""), 
                                                    new NamedValue<int>((int)ModelAxisDirection.Right, "Right", ""), 
                                                },
                        DefaultValueNative = (int)ModelAxisDirection.Right
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                },
                true
                );

            Property rightAlignmentProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_RightAnchorAlignment,
                environment.Root, SectionComponent.EntityType.PROPNAME_RightAnchorAlignment,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_RightAnchorAlignment,
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Right Anchor Alignment",
                    Description = "",
                    IsUserEditable = false,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        ValuesList = new NamedValue<int>[]
                                                {
                                                    new NamedValue<int>((int)ModelAxisDirection.Left, "Left", ""), 
                                                    new NamedValue<int>((int)ModelAxisDirection.Right, "Right", ""), 
                                                },
                        DefaultValueNative = (int)ModelAxisDirection.Left
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                },
                true
                );

            Property frontAlignmentProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_FrontAnchorAlignment,
                environment.Root, SectionComponent.EntityType.PROPNAME_FrontAnchorAlignment,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_FrontAnchorAlignment,
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Rear Anchor Alignment",
                    Description = "",
                    IsUserEditable = false,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        ValuesList = new NamedValue<int>[]
                                                {
                                                    new NamedValue<int>((int)ModelAxisDirection.Rear, "Rear", ""), 
                                                    new NamedValue<int>((int)ModelAxisDirection.Front, "Front", ""), 
                                                },
                        DefaultValueNative = (int)ModelAxisDirection.Rear
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                },
                true
                );

            Property rearAlignmentProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_RearAnchorAlignment,
                environment.Root, SectionComponent.EntityType.PROPNAME_RearAnchorAlignment,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_RearAnchorAlignment,
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Rear Anchor Alignment",
                    Description = "",
                    IsUserEditable = false,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        ValuesList = new NamedValue<int>[]
                                                {
                                                    new NamedValue<int>((int)ModelAxisDirection.Rear, "Rear", ""), 
                                                    new NamedValue<int>((int)ModelAxisDirection.Front, "Front", ""), 
                                                },
                        DefaultValueNative = (int)ModelAxisDirection.Front
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                },
                true
                );



            Property bottomAlignmentProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_BottomAnchorAlignment,
                environment.Root, SectionComponent.EntityType.PROPNAME_BottomAnchorAlignment,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_BottomAnchorAlignment,
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Bottom Anchor Alignment",
                    Description = "",
                    IsUserEditable = false,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        ValuesList = new NamedValue<int>[]
                        {
                            new NamedValue<int>((int)ModelAxisDirection.Bottom, "Bottom", ""), 
                            new NamedValue<int>((int)ModelAxisDirection.Top, "Top", ""), 
                        },
                        DefaultValueNative = (int)ModelAxisDirection.Top
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                },
                true
                );

            Property topAlignmentProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_TopAnchorAlignment,
                environment.Root, SectionComponent.EntityType.PROPNAME_TopAnchorAlignment,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_TopAnchorAlignment,
                new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Top Anchor Alignment",
                    Description = "",
                    IsUserEditable = false,
                    IsUserVisible = true,
                    IsReadOnly = false,
                    IsGroupSettable = false,
                    ValueSettings = new EnumValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        ValuesList = new NamedValue<int>[]
                        {
                            new NamedValue<int>((int)ModelAxisDirection.Bottom, "Bottom", ""), 
                            new NamedValue<int>((int)ModelAxisDirection.Top, "Top", ""), 
                        },
                        DefaultValueNative = (int)ModelAxisDirection.Bottom
                    },
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                },
                true
                );



            Property leftOffsetProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_LeftAnchorOffset,
                environment.Root, SectionComponent.EntityType.PROPNAME_LeftAnchorOffset,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_LeftAnchorOffset,
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Left Offset", "", true, true, false, true, false, null),
                true
                );

            Property rightOffsetProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_RightAnchorOffset,
                environment.Root, SectionComponent.EntityType.PROPNAME_RightAnchorOffset,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_RightAnchorOffset,
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Right Offset", "", true, true, false, true, false, null),
                true
                );

            Property frontOffsetProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_FrontAnchorOffset,
                environment.Root, SectionComponent.EntityType.PROPNAME_FrontAnchorOffset,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_FrontAnchorOffset,
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Front Offset", "", true, true, false, true, false, null),
                true
                );

            Property rearOffsetProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_RearAnchorOffset,
                environment.Root, SectionComponent.EntityType.PROPNAME_RearAnchorOffset,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_RearAnchorOffset,
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Rear Offset", "", true, true, false, true, false, null),
                true
                );

            Property bottomOffsetProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_BottomAnchorOffset,
                environment.Root, SectionComponent.EntityType.PROPNAME_BottomAnchorOffset,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_BottomAnchorOffset,
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Bottom Offset", "", true, true, false, true, false, null),
                true
                );

            Property topOffsetProperty = Property.NewProperty(
                environment,
                SectionComponent.EntityType.PROPID_TopAnchorOffset,
                environment.Root, SectionComponent.EntityType.PROPNAME_TopAnchorOffset,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, SectionComponent.C_CLRPROPNAME_TopAnchorOffset,
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Top Offset", "", true, true, false, true, false, null),
                true
                );


            Schema sectionComponentSchema = Schema.NewSchema(
                environment,
                SectionComponent.EntityType.CMF_SCHEMAID,
                environment.Root, SectionComponent.EntityType.CMF_CLASSNAME,
                "SectionComponent", "Properties common to all types of section component (floor sections and mezzanine sections)",
                new Property[]
                    {
                        leftAnchorProperty,
                        rightAnchorProperty,
                        rearAnchorProperty,
                        frontAnchorProperty,
                        bottomAnchorProperty,
                        topAnchorProperty,

                        leftAlignmentProperty,
                        rightAlignmentProperty,
                        rearAlignmentProperty,
                        frontAlignmentProperty,
                        bottomAlignmentProperty,
                        topAlignmentProperty,

                        leftOffsetProperty,
                        rightOffsetProperty,
                        rearOffsetProperty,
                        frontOffsetProperty,
                        bottomOffsetProperty,
                        topOffsetProperty
                    },
                true
            );

            Class dimensionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                SectionComponent.EntityType.CMF_CLASSID,
                environment.Root, SectionComponent.EntityType.CMF_CLASSNAME,
                "SectionComponent", "Parent type of components aligned between walls: such as floor sections and mezannine sections",
                dimensionedComponentClass, typeof(SectionComponent.EntityType),
                new Schema[]
                    {
                        sectionComponentSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_SideWall(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Class wallClass = environment.Classes[Wall.EntityType.CMF_CLASSID];
            var sideWallClass = Class.NewClass(
                SideWall.EntityType.CMF_CLASSID,
                environment.Root, SideWall.EntityType.CMF_CLASSNAME,
                "SideWall", "SideWall",
                wallClass, typeof(SideWall.EntityType),
                //new Schema[]
                //    {
                //        sideWallSchema
                //    },
                null,
                true
                );

            // STEP 2: Settings overrides for inherited virtual properties
                var wallFaceDirectionProperty = environment.Properties[Wall.EntityType.PROPID_WallFaceDirection];
                var wallFaceDirectionSettings = wallFaceDirectionProperty.Settings;

                sideWallClass.RegisterPropertySettings(
                    wallFaceDirectionProperty,
                    new SimplePropertySettings(environment)
                    {
                        Id = new Guid("BAFC57F1-CAF0-45E9-86BA-C7776E730FCA"),
                        InitialState = ObjectInitState.New,
                        Title = wallFaceDirectionSettings.Title,
                        Description = wallFaceDirectionSettings.Description,

                        IsUserVisible = wallFaceDirectionSettings.IsUserVisible,
                        IsUserEditable = wallFaceDirectionSettings.IsUserEditable,
                        IsOptional = wallFaceDirectionSettings.IsOptional,
                        IsReadOnly = wallFaceDirectionSettings.IsReadOnly,
                        IsGroupSettable = wallFaceDirectionSettings.IsGroupSettable,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ValueSettings = new EnumValueSettings(environment)
                        {
                            Id = new Guid("619A83BC-2B73-4C55-A3C4-422285F9E99C"),
                            InitialState = ObjectInitState.New,
                            ValuesList = new NamedValue<int>[]
                                    {
                                        new NamedValue<int>((int)ModelAxisDirection.Front, ModelAxisDirection.Front.ToString(), ""), 
                                        new NamedValue<int>((int)ModelAxisDirection.Rear, ModelAxisDirection.Rear.ToString(), ""), 
                                    },
                            DefaultValueNative = (int)ModelAxisDirection.Front,
                        },
                    }
                );

            // Save modified entity class
            sideWallClass.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

        }

        private void InitializeEntityClass_TopSideWall(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property barnAwningProperty = Property.NewProperty(
                environment,
                TopSideWall.EntityType.PROPID_BarnAwning,
                environment.Root, TopSideWall.EntityType.PROPNAME_BarnAwning,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "BarnAwning",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "BarnAwning", "", false, false, false, false, false, null),
                true
                );

            Schema topSideWallSchema = Schema.NewSchema(
                environment,
                TopSideWall.EntityType.CMF_SCHEMAID,
                environment.Root, TopSideWall.EntityType.CMF_CLASSNAME,
                "TopSideWall", "TopSideWall properties",
                new Property[]
                    {
                        barnAwningProperty
                    },
                true
            );

            Class sidewallClass = environment.Classes[SideWall.EntityType.CMF_CLASSID];
            var topSideWallClass = Class.NewClass(
                TopSideWall.EntityType.CMF_CLASSID,
                environment.Root, TopSideWall.EntityType.CMF_CLASSNAME,
                "TopSideWall", "TopSideWall",
                sidewallClass, typeof(TopSideWall.EntityType),
                new Schema[]
                    {
                        topSideWallSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_SimpleGridline(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property relativeOffsetProperty = Property.NewProperty(
                environment,
                SimpleGridline.EntityType.PROPID_RelativeOffset,
                environment.Root, SimpleGridline.EntityType.PROPNAME_RelativeOffset,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "RelativeOffset",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Offset from Relative Source", "", true, true, false, false, true, null),
                true
                );

            // Made this a virtual property - no need to save
            //Property NativeCoordinateProperty = Property.NewProperty(
            //    environment,
            //    SimpleGridline.EntityType.PROPID_NativeCoordinate,
            //    environment.Root, SimpleGridline.EntityType.PROPNAME_NativeCoordinate,
            //    SimplePropertyType.Instance, IntegerValueType.Instance,
            //    PropertyScope.Entity, PropertyStorageType.CLRStorage, "NativeCoordinate",
            //    FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Native Coordinate", "", true, false, false, false, true, null),
            //    true
            //    );

          
            Schema simpleGridlineSchema= Schema.NewSchema(
                environment,
                SimpleGridline.EntityType.CMF_SCHEMAID,
                environment.Root, SimpleGridline.EntityType.CMF_CLASSNAME,
                "SimpleGridline", "SimpleGridline properties",
                new Property[]
                    {
                        relativeOffsetProperty
                        //NativeCoordinateProperty
                    },
                true
            );

            Class gridlineClass = environment.Classes[Gridline.EntityType.CMF_CLASSID];
            Class.NewClass(
                SimpleGridline.EntityType.CMF_CLASSID,
                environment.Root, SimpleGridline.EntityType.CMF_CLASSNAME,
                "SimpleGridline", "SimpleGridline",
                gridlineClass, typeof(SimpleGridline.EntityType),
                new Schema[]
                    {
                        simpleGridlineSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_StandardAwning(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            //Place holder as this class currently has no exposed properties.
            /*Schema standardAwningSchema = Schema.NewSchema(
                environment,
                StandardAwning.EntityType.CMF_SCHEMAID,
                environment.Root, StandardAwning.EntityType.CMF_CLASSNAME,
                "StandardAwning", "StandardAwning properties",
                new Property[]
                    {
                    },
                true
            );*/

            Class awningClass = environment.Classes[Awning.EntityType.CMF_CLASSID];
            Class.NewClass(
                StandardAwning.EntityType.CMF_CLASSID,
                environment.Root, StandardAwning.EntityType.CMF_CLASSNAME,
                "StandardAwning", "StandardAwning",
                awningClass, typeof(StandardAwning.EntityType),
                null,
                true
                );
        }

        private void InitializeEntityClass_StandardAwningFrame(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            //Place holder as this class currently has no exposed properties.
            /*Schema standardAwningFrameSchema = Schema.NewSchema(
                environment,
                StandardAwningFrame.EntityType.CMF_SCHEMAID,
                environment.Root, StandardAwningFrame.EntityType.CMF_CLASSNAME,
                "StandardAwningFrame", "StandardAwningFrame properties",
                new Property[]
                    {
                    },
                true
            );*/

            Class awningFrameClass = environment.Classes[AwningFrame.EntityType.CMF_CLASSID];
            Class.NewClass(
                StandardAwningFrame.EntityType.CMF_CLASSID,
                environment.Root, StandardAwningFrame.EntityType.CMF_CLASSNAME,
                "StandardAwningFrame", "StandardAwningFrame",
                awningFrameClass, typeof(StandardAwningFrame.EntityType),
                null,
                true
                );
        }

        private void InitializeEntityClass_Support(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property supportPositionProperty = Property.NewProperty(
                environment,
                PortalFrameSupport.EntityType.PROPID_SupportPosition,
                environment.Root, PortalFrameSupport.EntityType.PROPNAME_SupportPosition,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "SupportPosition",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Support Position", "", false, false, false, false, false, null),
                true
                );


            Schema supportSchema = Schema.NewSchema(
                environment,
                PortalFrameSupport.EntityType.CMF_SCHEMAID,
                environment.Root, PortalFrameSupport.EntityType.CMF_CLASSNAME,
                "Support", "Support properties",
                new Property[]
                    {
                        supportPositionProperty
                    },
                true
            );

            Class dimensionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                PortalFrameSupport.EntityType.CMF_CLASSID,
                environment.Root, PortalFrameSupport.EntityType.CMF_CLASSNAME,
                "Support", "Support",
                dimensionedComponentClass, typeof(PortalFrameSupport.EntityType),
                new Schema[]
                    {
                        supportSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_WallSpan(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property girtsProperty = Property.NewProperty(
                environment,
                WallSpan.EntityType.PROPID_Girts,
                environment.Root, WallSpan.EntityType.PROPNAME_Girts,
                OrderedChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Girts",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Girts", "", false, false, false, false, false, null),
                true
                );

            Property girtPositionsOffsetProperty = Property.NewProperty(
                environment,
                WallSpan.EntityType.PROPID_GirtPositionsOffset,
                environment.Root, WallSpan.EntityType.PROPNAME_GirtPositionsOffset,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GirtPositionsOffset",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Girt Positions Offset", "", true, true, false, true, false, null),
                true
                );

            Property openingsProperty = Property.NewProperty(
                environment,
                WallSpan.EntityType.PROPID_Openings,
                environment.Root, WallSpan.EntityType.PROPNAME_Openings,
                AssociativeCollectionPropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Openings",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Openings", "", false, false, false, false, false, null),
                true
                );

            Property wallsProperty = Property.NewProperty(
                environment,
                WallSpan.EntityType.PROPID_Walls,
                environment.Root, WallSpan.EntityType.PROPNAME_Walls,
                AssociativeCollectionPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Walls",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Walls", "", false, false, false, false, false, null),
                true
                );

            Property fixedSupportsProperty = Property.NewProperty(
                environment,
                WallSpan.EntityType.PROPID_FixedSupports,
                environment.Root, WallSpan.EntityType.PROPNAME_FixedSupports,
                AssociativeCollectionPropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "FixedSupports",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Fixed Supports", "", false, false, false, false, false, null),
                true
                );

            Property intermediateSupportsProperty = Property.NewProperty(
                environment,
                WallSpan.EntityType.PROPID_IntermediateSupports,
                environment.Root, WallSpan.EntityType.PROPNAME_IntermediateSupports,
                AssociativeCollectionPropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "IntermediateSupports",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Intermediate Supports", "", false, false, false, false, false, null),
                true
                );

            Property wallFaceDirectionProperty = environment.Properties[Wall.EntityType.PROPID_WallFaceDirection];


            Schema wallSpanSchema = Schema.NewSchema(
               environment,
               WallSpan.EntityType.CMF_SCHEMAID,
               environment.Root, WallSpan.EntityType.CMF_CLASSNAME,
               "WallSpan", "WallSpan properties",
               new Property[]
                    {
                        girtsProperty,
                        girtPositionsOffsetProperty,
                        openingsProperty,
                        wallsProperty,
                        fixedSupportsProperty,
                        intermediateSupportsProperty,
                        wallFaceDirectionProperty
                    },
               true
            );

            Class dimensionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                WallSpan.EntityType.CMF_CLASSID,
                environment.Root, WallSpan.EntityType.CMF_CLASSNAME,
                "WallSpan", "WallSpan",
                dimensionedComponentClass, typeof(WallSpan.EntityType),
                new Schema[]
                    {
                        wallSpanSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_EndWallSpan(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Class wallSpanClass = environment.Classes[WallSpan.EntityType.CMF_CLASSID];
            Class.NewClass(
                EndWallSpan.EntityType.CMF_CLASSID,
                environment.Root, EndWallSpan.EntityType.CMF_CLASSNAME,
                "EndWallSpan", "EndWallSpan",
                wallSpanClass, typeof(EndWallSpan.EntityType),
                null,
                true
                );
        }

        private void InitializeEntityClass_SideWallSpan(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Class wallSpanClass = environment.Classes[WallSpan.EntityType.CMF_CLASSID];
            Class.NewClass(
                SideWallSpan.EntityType.CMF_CLASSID,
                environment.Root, SideWallSpan.EntityType.CMF_CLASSNAME,
                "SideWallSpan", "SideWallSpan",
                wallSpanClass, typeof(SideWallSpan.EntityType),
                null,
                true
                );
        }

        private void InitializeEntityClass_Wall(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property indexProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_Index,
                environment.Root, Wall.EntityType.PROPNAME_Index,
                SimplePropertyType.Instance, IntegerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Index",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Index", "", true, false, false, false, false, null),
                true
                );

            Property wallFaceDirectionProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_WallFaceDirection,
                environment.Root, Wall.EntityType.PROPNAME_WallFaceDirection,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "WallFaceDirection",
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Face Direction",
                        Description = "Indicates which direction the outside of the wall sheeting faces",
                        IsUserEditable = true,
                        IsUserVisible = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        IsOptional = false,
                        ValueSettings = new EnumValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            ValuesList = new[]
                            {
                                new NamedValue<int>((int)ModelAxisDirection.Left, ModelAxisDirection.Left.ToString(), ""), 
                                new NamedValue<int>((int)ModelAxisDirection.Right, ModelAxisDirection.Right.ToString(), ""), 
                                new NamedValue<int>((int)ModelAxisDirection.Front, ModelAxisDirection.Front.ToString(), ""), 
                                new NamedValue<int>((int)ModelAxisDirection.Rear, ModelAxisDirection.Rear.ToString(), ""), 
                            }
                        },
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                    },
                true
                );

            // TODO: Determinw if it's possible to set this to non user editable
            Property end1CornerProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_End1Corner,
                environment.Root, Wall.EntityType.PROPNAME_End1Corner,
                SimplePropertyType.Instance, EntityLinkValueType.Instance, 
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "End1WallCorner",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "End 1 Corner", "", true, false, false, false, true, null),
                true
                );

            // TODO: Determinw if it's possible to set this to non user editable
            Property end2CornerProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_End2Corner,
                environment.Root, Wall.EntityType.PROPNAME_End2Corner,
                SimplePropertyType.Instance, EntityLinkValueType.Instance, 
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "End2WallCorner",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "End 2 Corner", "", true, false, false, false, true, null),
                true
                );

            Property end1SheetOffsetProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_End1SheetOffset,
                environment.Root, Wall.EntityType.PROPNAME_End1SheetOffset,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "End1SheetOffset",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "End1 Sheet Offset", "", false, false, false, true, false, null),
                true
                );

            Property end2SheetOffsetProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_End2SheetOffset,
                environment.Root, Wall.EntityType.PROPNAME_End2SheetOffset,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "End2SheetOffset",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "End2 Sheet Offset", "", false, false, false, true, false, null),
                true
                );

            Property end1GirtOffsetProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_End1GirtOffset,
                environment.Root, Wall.EntityType.PROPNAME_End1GirtOffset,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "End1GirtOffset",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "End1 Girt Offset", "", false, false, false, true, false, null),
                true
                );

            Property end2GirtOffsetProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_End2GirtOffset,
                environment.Root, Wall.EntityType.PROPNAME_End2GirtOffset,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "End2GirtOffset",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "End2 Girt Offset", "", false, false, false, true, false, null),
                true
                );


            Property topHeightProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_TopHeight,
                environment.Root, Wall.EntityType.PROPNAME_TopHeight,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "TopHeight",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Top Height", "Height of the top edge of the wall. Enter 0 for auto in order to extend wall to full available height (to the ceiling).", true, true, false, true, false, null),
                true
                );
            ValueSettings.SetDefaultValueSettings(Wall.EntityType.PROPID_TopHeight, new NumericValueSettings(environment)
            {
                InitialState = ObjectInitState.New,
                IsOptional = true,
                AllowedRange = new NumericRange(ComparisonOperator.GTE, -5000.0, ComparisonOperator.LTE, 10000.0),
                DefaultValue = null
            });



            Property bottomHeightProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_BottomHeight,
                environment.Root, Wall.EntityType.PROPNAME_BottomHeight,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "BottomHeight",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Bottom Height", "Height of the bottom edge of the wall. Enter 0 for auto in order to extend wall as far down as possible (to the floor).", true, true, false, true, false, null),
                true
                );
            ValueSettings.SetDefaultValueSettings(Wall.EntityType.PROPID_BottomHeight, new NumericValueSettings(environment)
            {
                InitialState = ObjectInitState.New,
                IsOptional = true,
                AllowedRange = new NumericRange(ComparisonOperator.GTE, -5000.0, ComparisonOperator.LTE, 10000.0),
                DefaultValue = null
            });


            Property parentStructuresProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_ParentStructures,
                environment.Root, Wall.EntityType.PROPNAME_ParentStructures,
                OrderedCollectionPropertyType.Instance, EntityBackpointerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "ParentStructures",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Parent Structures", "", false, false, false, false, false, null),
                true
                );

            Property wallSpanProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_WallSpan,
                environment.Root, Wall.EntityType.PROPNAME_WallSpan,
                SimplePropertyType.Instance, EntityBackpointerValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "WallSpan",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Wall Span", "", false, false, false, false, false, null),
                true
                );



            Property openingsProperty = Property.NewProperty(
                environment,
                Wall.EntityType.PROPID_Openings,
                environment.Root, Wall.EntityType.PROPNAME_Openings,
                AssociativeChildEntityPropertyType.Instance, EntityChildValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Openings",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Openings", "", true, false, false, false, false, null),
                true
                );


            Schema wallSchema = Schema.NewSchema(
                environment,
                Wall.EntityType.CMF_SCHEMAID,
                environment.Root, Wall.EntityType.CMF_CLASSNAME,
                "Wall", "Wall properties",
                new Property[]
                    {
                        indexProperty,
                        wallFaceDirectionProperty,

                        end1CornerProperty,
                        end2CornerProperty,

                        end1SheetOffsetProperty,
                        end2SheetOffsetProperty,

                        end1GirtOffsetProperty,
                        end2GirtOffsetProperty,

                        topHeightProperty,
                        bottomHeightProperty,
                        parentStructuresProperty,
                        wallSpanProperty,

                        openingsProperty
                    },
                true
            );

            Class dimensionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                Wall.EntityType.CMF_CLASSID,
                environment.Root, Wall.EntityType.CMF_CLASSNAME,
                "Wall", "Wall",
                dimensionedComponentClass, typeof(Wall.EntityType),
                new Schema[]
                    {
                        wallSchema
                    },
                true
                );
        }

        private void InitializeEntityClass_WallCorner(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property gridlineXProperty = Property.NewProperty(
                environment,
                WallCorner.EntityType.PROPID_GridlineX,
                environment.Root, WallCorner.EntityType.PROPNAME_GridlineX,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineX",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "X Gridline", "", false, false, false, false, false, null),
                true
                );

            Property gridlineZProperty = Property.NewProperty(
                environment,
                WallCorner.EntityType.PROPID_GridlineZ,
                environment.Root, WallCorner.EntityType.PROPNAME_GridlineZ,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "GridlineZ",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Z Gridline", "", false, false, false, false, false, null),
                true
                );

            Property isMergableProperty = Property.NewProperty(
                environment,
                WallCorner.EntityType.PROPID_IsMergable,
                environment.Root, WallCorner.EntityType.PROPNAME_IsMergable,
                SimplePropertyType.Instance, BooleanValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "IsMergable",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "IsMergable", "", false, false, false, false, false, null),
                true
                );

            Property supportProperty = Property.NewProperty(
                environment,
                WallCorner.EntityType.PROPID_Support,
                environment.Root, WallCorner.EntityType.PROPNAME_Support,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Support",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Support", "", true, false, false, false, false, null),
                true
                );

            Property flashingFinishProperty = Property.NewProperty(
                environment,
                WallCorner.EntityType.PROPID_FlashingFinish,
                environment.Root, WallCorner.EntityType.PROPNAME_FlashingFinish,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "FlashingFinish",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Flashing Finish", "", true, true, false, true, false, null),
                true
                );

            Property leftWallsProperty = Property.NewProperty(
                environment,
                WallCorner.EntityType.PROPID_LeftWalls,
                environment.Root, WallCorner.EntityType.PROPNAME_LeftWalls,
                AssociativeCollectionPropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "LeftWalls",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Left Walls", "", false, false, true, false, false, null),
                true
                );

            Property rightWallsProperty = Property.NewProperty(
                environment,
                WallCorner.EntityType.PROPID_RightWalls,
                environment.Root, WallCorner.EntityType.PROPNAME_RightWalls,
                AssociativeCollectionPropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "RightWalls",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Right Wall", "", false, false, true, false, false, null),
                true
                );

            Property frontWallsProperty = Property.NewProperty(
                environment,
                WallCorner.EntityType.PROPID_FrontWalls,
                environment.Root, WallCorner.EntityType.PROPNAME_FrontWalls,
                AssociativeCollectionPropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "FrontWalls",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Front Wall", "", false, false, true, false, false, null),
                true
                );

            Property rearWallsProperty = Property.NewProperty(
                environment,
                WallCorner.EntityType.PROPID_RearWalls,
                environment.Root, WallCorner.EntityType.PROPNAME_RearWalls,
                AssociativeCollectionPropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "RearWalls",
                FSStorageCompatibility.InitNewCollectionPropertySettings(environment.Root, "Rear Wall", "", false, false, true, false, false, null),
                true
                );


            Schema wallCornerSchema = Schema.NewSchema(
                environment,
                WallCorner.EntityType.CMF_SCHEMAID,
                environment.Root, WallCorner.EntityType.CMF_CLASSNAME,
                "WallCorner", "WallCorner properties",
                new Property[]
                    {
                        gridlineXProperty,
                        gridlineZProperty,
                        supportProperty,
                        flashingFinishProperty,
                        isMergableProperty,
                        leftWallsProperty,
                        rightWallsProperty,
                        frontWallsProperty,
                        rearWallsProperty
                    },
                true
            );

            Class dimensionedComponentClass = environment.Classes[DimensionedComponent.EntityType.CMF_CLASSID];
            Class.NewClass(
                WallCorner.EntityType.CMF_CLASSID,
                environment.Root, WallCorner.EntityType.CMF_CLASSNAME,
                "WallCorner", "WallCorner",
                dimensionedComponentClass, typeof(WallCorner.EntityType),
                new Schema[]
                    {
                        wallCornerSchema
                    },
                true
                );
        }


        private void InitializeEntityClass_AnchorLink(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            Property sourceAnchorProperty = Property.NewProperty(
                environment,
                AnchorLink.EntityType.PROPID_SourceAnchor,
                environment.Root, AnchorLink.EntityType.PROPNAME_SourceAnchor,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "SourceAnchor",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Source Anchor", "", true, false, false, false, false, null),
                true
                );

            Property targetAnchorProperty = Property.NewProperty(
                environment,
                AnchorLink.EntityType.PROPID_TargetAnchor,
                environment.Root, AnchorLink.EntityType.PROPNAME_TargetAnchor,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "TargetAnchor",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Target Anchor", "", true, false, false, false, false, null),
                true
                );

            Property offsetProperty = Property.NewProperty(
                environment,
                AnchorLink.EntityType.PROPID_Offset,
                environment.Root, AnchorLink.EntityType.PROPNAME_Offset,
                SimplePropertyType.Instance, FloatValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Offset",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Offset", "", true, true, false, false, false, null),
                true
                );

            Property offsetIsLockedProperty = Property.NewProperty(
                environment,
                AnchorLink.EntityType.PROPID_OffsetIsLocked,
                environment.Root, AnchorLink.EntityType.PROPNAME_OffsetIsLocked,
                SimplePropertyType.Instance, BooleanValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "OffsetIsLocked",
                FSStorageCompatibility.InitNewSimplePropertySettings(environment.Root, "Offset is Locked", "", true, true, false, false, false, null),
                true
                );




            Property targetAnchorEdgeProperty = Property.NewProperty(
                environment,
                AnchorLink.EntityType.PROPID_TargetAnchorEdge,
                environment.Root, AnchorLink.EntityType.PROPNAME_TargetAnchorEdge,
                SimplePropertyType.Instance, EnumValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "TargetAnchorEdge",
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Target Anchor Edge",
                        Description = "",
                        IsUserEditable = true,
                        IsUserVisible = true,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        IsOptional = false,
                        ValueSettings = new EnumValueSettings(environment, typeof(ModelAxisDirection)),
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                    },
                true
                );

            Schema anchorLinkSchema = Schema.NewSchema(
                environment,
                AnchorLink.EntityType.CMF_SCHEMAID,
                environment.Root, AnchorLink.EntityType.CMF_CLASSNAME,
                "Anchor Link", "Anchor Link Properties",
                new Property[]
                    {
                        sourceAnchorProperty,

                        targetAnchorProperty,
                        targetAnchorEdgeProperty,

                        offsetProperty,
                        offsetIsLockedProperty,
                    },
                true
            );

            Class baseClass = environment.Classes[Entity.EntityType.CMF_CLASSID];
            Class.NewClass(
                AnchorLink.EntityType.CMF_CLASSID,
                environment.Root, AnchorLink.EntityType.CMF_CLASSNAME,
                "Anchor Link", "Describes a link between two components that implement the anchor interface, along with a configurable/lockable offset.",
                baseClass, typeof(AnchorLink.EntityType),
                new Schema[]
                    {
                        anchorLinkSchema
                    },
                true
                );
        }




    }
}

// Restore Obsolete Warnings
// (612: Obsolete without message, 618: Obsolete with message)
#pragma warning restore 612, 618 