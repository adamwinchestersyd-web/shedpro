using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList.PartUsageQuantities;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Conditions;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.MaterialList
{
    public sealed class PartSchedule : TitledEntity
    {
        #region Constants

        private const string PROPNAME_Schedule = "PartSchedule.Schedule";

        #endregion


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
        public PartSchedule(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, PartSchedule.EntityType.CMF_CLASSNAME, args)
        {

        }

        ///// <summary>
        ///// Constructor available to subclasses for instantiation using default entity class
        ///// </summary>
        ///// <param name="environment"></param>
        ///// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        ///// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        ///// <param name="args"></param>
        //protected PartSchedule(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
        //    : base(environment, defaultDomainId, defaultClassName, args)
        //{
        //}

        #endregion // Constructors


        #region Properties

        public IList<ConditionalPartQuantity> ScheduleList
        {
            set
            {
                SetCollectionPropertyValue(PROPNAME_Schedule, value);
            }
        }

        public OrderedChildEntityPropertyValue Schedule //Convenience wrapper
        {
            get { return GetPropertyValue(PROPNAME_Schedule) as OrderedChildEntityPropertyValue; }
            set { SetPropertyValue(PROPNAME_Schedule, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion







        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("BC332657-6862-4329-96CA-8D710C01A3FC");

            public static readonly Guid CMF_CLASSID = new Guid("36C7291B-C53E-473B-B9A5-0CD7C25F56F1");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.MaterialList.PartSchedule";

            public static readonly Guid PROPID_Schedule = new Guid("69DB69B2-3FBD-40EA-A4FA-73DE21E1B0A4");
            public static readonly string PROPNAME_Schedule = PartSchedule.PROPNAME_Schedule;



            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new PartSchedule(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                new Property(environment)
                {
                    Id = PROPID_Schedule,
                    Domain = environment.Root,
                    Name = PROPNAME_Schedule,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                var partProperty = environment.Properties[PROPID_Schedule];

                // STEP 2: Create new objects
                new Schema(environment)
                {
                    Id = CMF_SCHEMAID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    Title = "Parts Schedule",
                    Description = "Specifies a list of parts to be applied under certain conditions",

                    PropertiesList = new[] 
                    {
                        partProperty
                    }
                }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                var schema = environment.Schemata[CMF_SCHEMAID];

                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    BaseId = TitledEntity.EntityType.CMF_CLASSID,

                    Title = schema.Title,
                    Description = schema.Description,

                    EntityTypeClass = typeof(EntityType),

                    SchemataList = new[]
                        {
                            schema,
                        }
                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Schedule,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Parts Schedule",
                            Description = "Specifies parts and quantities to be added to the building's materials list",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_Schedule,
                        new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassName = ForeSite.Designer.MaterialList.ConditionalPartQuantity.EntityType.CMF_CLASSNAME
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation



            #region Base Data

            public static readonly Guid ENTITYID_ColumnBaseJointStandard = new Guid("A606B287-BD58-42EE-A6C7-61143E7D71D9");
            public static readonly Guid ENTITYID_ColumnBaseJointStandardHighWind = new Guid("ECDDC6BB-14DD-49A5-B90E-9979D08BF86F");
            public static readonly Guid ENTITYID_ColumnBaseJointCastIn = new Guid("41673438-E126-4247-8572-D8A6716F5621");
            public static readonly Guid ENTITYID_ColumnBaseJointLegInGround = new Guid("44343A6B-C62B-4866-8E43-84162FA50004");

            public static readonly Guid ENTITYID_ApexJoint = new Guid("2F719ECF-4DEE-4E5F-8C9D-FB5DD2570896");

            public static readonly Guid ENTITYID_KneeJointRed = new Guid("17EEA8BF-C439-4888-BC6D-789482AEACCA");
            public static readonly Guid ENTITYID_KneeJointGreen = new Guid("2207CF6D-C0AC-4F68-97BC-F4A3AA736E03");

            public static readonly Guid ENTITYID_ApexTieToRafterJoint = new Guid("F1030E7C-F5CD-42C1-993E-6D5BC01C5B2B");

            public static readonly Guid ENTITYID_KneeBraceToRafterJoint = new Guid("F9C2A510-ECFB-4E81-810C-95141516D766");
            public static readonly Guid ENTITYID_KneeBraceToColumnJoint = new Guid("FDACCD16-D516-4480-B0D6-4DB7146858FD");

            public static readonly Guid ENTITYID_MullionBaseJointStandard = new Guid("981FE2A6-BAFB-4A61-A102-3E8A6B502B69");
            public static readonly Guid ENTITYID_MullionBaseJointLegInGround = new Guid("CFE4E73B-06B6-443B-AF1F-499245BE5803");

            public static readonly Guid ENTITYID_MullionToRafterJoint = new Guid("4B29E61B-3C0F-4979-A00D-98313F2C52C1");

            
            public static readonly Guid ENTITYID_RakingBeamToRafterJointRed = new Guid("0AF71F18-BDB8-42F0-9F3C-D7D86687BB3C");
            public static readonly Guid ENTITYID_RakingBeamToRafterJointGreen = new Guid("9B2CDFD5-88C9-48BF-98A8-208750047667");
            public static readonly Guid ENTITYID_RakingBeamToColumnJointRed = new Guid("774D6BBA-CB43-4069-BEB0-9D08F5468A1C");
            public static readonly Guid ENTITYID_RakingBeamToColumnJointGreen = new Guid("DC5FFD47-7BAB-4CA0-AA2C-8666671CD208");



            public static readonly Guid ENTITYID_AwningColumnBaseJointStandard = new Guid("5DD0F035-BA3B-4811-96ED-87A63038B37D");
            public static readonly Guid ENTITYID_AwningColumnBaseJointLegInGround = new Guid("F3B57397-720C-4280-8E6F-74E2E5560F2F");
            public static readonly Guid ENTITYID_AwningColumnBaseJointStandardHighWind = new Guid("1D181A29-A2A5-44A8-9F08-6A3FB07CBBB1");


            public static readonly Guid ENTITYID_AwningColumnToRafterJoint = new Guid("2426C909-5203-4A86-9C72-14572585211B");
            public static readonly Guid ENTITYID_AwningEndRafterToPurlinJoint = new Guid("CC8F03AB-73AB-480B-B172-6F0878A19A87");
            public static readonly Guid ENTITYID_AwningIntermediateRafterToPurlinJoint = new Guid("F527C0B6-CD3B-473C-AF07-AE8E430C39D0");

            public static readonly Guid ENTITYID_AwningRafterToBuildingJoint = new Guid("1BF40558-C730-4F41-B060-67DAA570EEE3");

            public static readonly Guid ENTITYID_RADMullionBaseJointStandard = new Guid("4E09C27A-9987-4EF8-B94B-FB9D1789A96F");
            public static readonly Guid ENTITYID_RADMullionBaseJointLegInGround = new Guid("D1AC23F4-13BA-4D2E-94A7-030A55C31FF4");

            public static readonly Guid ENTITYID_RADMullionToRafterJoint = new Guid("8F921022-9AF5-4107-9E8F-A29C2947421A");
            //public static readonly Guid ENTITYID_RADMullionToRafterJointEndWall = new Guid("5FFEF311-95DA-4378-BBCD-893D460D59E9");

            public static readonly Guid ENTITYID_PADoorMullionTopJoint = new Guid("5B2B080A-8ABC-4A1E-987A-547A97B0172E");
            public static readonly Guid ENTITYID_PADoorMullionBaseJointStandard = new Guid("90943E00-C531-4F06-A90D-C0485E67F503");
            public static readonly Guid ENTITYID_PADoorMullionBaseJointLegInGround = new Guid("4886406B-B0D7-432F-B7D3-3621DF45A6AE");


            public static readonly Guid ENTITYID_EavePurlinToColumnJointNoJoin = new Guid("43581E28-B655-4473-BB67-B34A3067AE94");
            public static readonly Guid ENTITYID_EavePurlinToColumnJointWithJoin = new Guid("6F18AD76-8026-4D51-A4C6-4341B094F55C");

            public static readonly Guid ENTITYID_BuildingRafterToPurlinJoint = new Guid("54825C7E-0245-4B77-A45A-4B8176A82A8D");
            public static readonly Guid ENTITYID_BuildingRafterToPurlinJointHighWind = new Guid("65ADC561-A1DA-4118-A01B-0923CEA7CA07");

            public static readonly Guid ENTITYID_MullionToGirtJoint = new Guid("C7705F39-8051-4613-906E-FD4624FA3967");             
            public static readonly Guid ENTITYID_MullionToGirtJointHighWind = new Guid("2B6DC232-B046-4F7A-ABEC-792410323F0B");

            public static readonly Guid ENTITYID_RADMullionToGirtJoint = new Guid("543B83F3-6BB2-4FB9-BD0A-C5A95C031479"); 

            public static readonly Guid ENTITYID_InPlaneUprightToGirtJoint = new Guid("B9B8F5D9-F812-4881-B1F9-F21EA3E7122F"); 

            public static readonly Guid ENTITYID_FixedUprightToGirtJoint = new Guid("5754AA8B-8736-4177-ABC3-375860666FFE");
            public static readonly Guid ENTITYID_FixedUprightToGirtJointHighWind = new Guid("5492B481-42E4-413E-A5A4-E01ADEDE496C");

            public static readonly Guid ENTITYID_StubBraceToPurlinJoint = new Guid("72EEA1BE-8667-4372-96DA-30C2545BEBA0");
            public static readonly Guid ENTITYID_StubBraceToMullionJoint = new Guid("7007D206-5631-450F-B13B-91B837E83C7B");          

            public static readonly Guid ENTITYID_BuildingComponent = new Guid("FC61BBF5-0DC0-4ACF-AB86-BFF675306E46");

            public static readonly Guid ENTITYID_WallSpanComponent = new Guid("223F2732-011E-4DB4-BE14-2C615BF748F5");
            public static readonly Guid ENTITYID_EndWallSpanComponent = new Guid("2CAC967B-7708-4386-BF79-605E4E61F6BA");
            public static readonly Guid ENTITYID_SideWallSpanComponent = new Guid("929573B2-DABE-49DE-8981-3A1551BFBE53");

            public static readonly Guid ENTITYID_PortalFrameComponent = new Guid("EB72AD3D-3626-43E4-ACFB-706511FFBB91");
            public static readonly Guid ENTITYID_PortalFrameRakingBeamComponent = new Guid("272D1665-E403-4B07-964E-A51387CA008A");
            public static readonly Guid ENTITYID_PortalFrameColumnComponent = new Guid("0E5964DD-6490-47DA-8906-6A7B3BDA7DDF");

            public static readonly Guid ENTITYID_AwningComponent = new Guid("076954C0-01D9-4694-BC55-C84BCF6516A9");
            public static readonly Guid ENTITYID_BarnAwningComponent = new Guid("3B3C7DBA-6E12-4634-B3A1-B2CB4A558EA6");
            public static readonly Guid ENTITYID_StandardAwningComponent = new Guid("9056E457-A538-4D78-8896-5B2A54A83001");

            public static readonly Guid ENTITYID_AwningFrameComponent = new Guid("8D007B46-40D2-475D-9887-F1168DBEB818");
            public static readonly Guid ENTITYID_BarnAwningFrameComponent = new Guid("B1D46D19-4E6B-448F-9184-149F46E57FBD");
            public static readonly Guid ENTITYID_StandardAwningFrameComponent = new Guid("93335F07-3C52-41BB-BD1E-3159222DD703");

            public static readonly Guid ENTITYID_OpeningComponent = new Guid("60DC92D0-0B06-4678-AE4A-94F8125A344E");
            public static readonly Guid ENTITYID_RADComponent = new Guid("F92BDEC9-59B6-45BB-BCED-8FD5A17D40EB");
            public static readonly Guid ENTITYID_ClearOpeningComponent = new Guid("717D9413-9ABD-465C-898E-E0A5EBE66E4E");
            public static readonly Guid ENTITYID_WindowComponent = new Guid("DE2A341A-E574-4A2B-B036-7BD7323417BC");
            public static readonly Guid ENTITYID_PADoorComponent = new Guid("8B916E76-31B0-4FF1-AC5B-B6F6B909A626");

            public static readonly Guid ENTITYID_MullionComponent = new Guid("5B8B858C-70AC-453F-A100-8DB20001FAC8");

            public static readonly Guid ENTITYID_FloorSectionComponent = new Guid("5BD23A1B-8486-491C-AB52-7A1FBF90AC17");

            public static readonly Guid ENTITYID_FootingComponent = new Guid("4E52F8BE-F39D-40B4-9412-676D5A54F639");



            public static void CreateBaseData(StorageSchemaStatusInfo status, CMFEnvironment environment)
            {
                var recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced};
                PartSchedule item;

                #region TEMPLATE

                #region NameGoesHere

                //item = new PartSchedule(environment)
                //{
                //    Id = ENTITYID_ColumnBaseJointCastIn,
                //    InitialState = ObjectInitState.New,

                //    Title = "Column Base Joint: Cast In Base (Standard)",
                //    Description = "Standard parts schedule for column using cast-in base fixing.",

                //    ScheduleList = new ConditionalPartQuantity[]
                //    {
                //        new ConditionalPartQuantity(environment)
                //        {
                //            InitialState = ObjectInitState.New,
                //            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_CBP150),
                //            Quantity = 1,
                //            ConditionList = new Condition[]
                //            {
                //                new BuildingColumnProfileDepthCondition(environment)
                //                    {
                //                        InitialState = ObjectInitState.New,
                //                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                //                    }, 
                //            }
                //        },
                //        new ConditionalPartQuantity(environment)
                //        {
                //            InitialState = ObjectInitState.New,
                //            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                //            Quantity = 4,
                //        },
                //    }
                //};
                //item.Save(recursiveSaveArgs);

                #endregion // NameGoesHere

                //new PartSchedule(environment)
                //{
                //    Id = ENTITYID_BaseJointStandard,
                //    InitialState = ObjectInitState.New,

                //    Title = "Upright Base Joint: Standard Base (Standard)",
                //    Description = "Standard parts schedule for column/mullion using standard base fixing.",

                //    ScheduleList = new ConditionalPartQuantity[]
                //    {
                //        new ConditionalPartQuantity(environment)
                //        {
                //            InitialState = ObjectInitState.New,
                //            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP150),
                //            Quantity = 1,
                //            ConditionList = new Condition[]
                //            {
                //                new BuildingColumnProfileCondition(environment)
                //                    {
                //                        InitialState = ObjectInitState.New,
                //                        ProfileConditionList = new LinearMetal[]
                //                        {
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15012),
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15015),
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15019),
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15024),
                //                        }
                //                    }, 
                //            }
                //        },
                //        new ConditionalPartQuantity(environment)
                //        {
                //            InitialState = ObjectInitState.New,
                //            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP200),
                //            Quantity = 1,
                //            ConditionList = new Condition[]
                //            {
                //                new BuildingColumnProfileCondition(environment)
                //                    {
                //                        InitialState = ObjectInitState.New,
                //                        ProfileConditionList = new LinearMetal[]
                //                        {
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20015),
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20019),
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20024),
                //                        }
                //                    }, 
                //            }
                //        },
                //        new ConditionalPartQuantity(environment)
                //        {
                //            InitialState = ObjectInitState.New,
                //            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP250),
                //            Quantity = 1,
                //            ConditionList = new Condition[]
                //            {
                //                new BuildingColumnProfileCondition(environment)
                //                    {
                //                        InitialState = ObjectInitState.New,
                //                        ProfileConditionList = new LinearMetal[]
                //                        {
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C25015),
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C25019),
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C25024),
                //                        }
                //                    }, 
                //            }
                //        },
                //        new ConditionalPartQuantity(environment)
                //        {
                //            InitialState = ObjectInitState.New,
                //            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP300),
                //            Quantity = 1,
                //            ConditionList = new Condition[]
                //            {
                //                new BuildingColumnProfileCondition(environment)
                //                    {
                //                        InitialState = ObjectInitState.New,
                //                        ProfileConditionList = new LinearMetal[]
                //                        {
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C30024),
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C30030),
                //                        }
                //                    }, 
                //            }
                //        },
                //        new ConditionalPartQuantity(environment)
                //        {
                //            InitialState = ObjectInitState.New,
                //            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP350),
                //            Quantity = 1,
                //            ConditionList = new Condition[]
                //            {
                //                new BuildingColumnProfileCondition(environment)
                //                    {
                //                        InitialState = ObjectInitState.New,
                //                        ProfileConditionList = new LinearMetal[]
                //                        {
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C35030),
                //                        }
                //                    }, 
                //            }
                //        },
                //        new ConditionalPartQuantity(environment)
                //        {
                //            InitialState = ObjectInitState.New,
                //            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                //            Quantity = 2,
                //        },
                //        new ConditionalPartQuantity(environment)
                //        {
                //            InitialState = ObjectInitState.New,
                //            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x100),
                //            Quantity = 2,
                //        },
                        //new ConditionalPartQuantity(environment)
                        //{
                        //    InitialState = ObjectInitState.New,
                        //    Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_WasherPW12),
                        //    Quantity = 2,
                        //},
                //        new ConditionalPartQuantity(environment)
                //        {
                //            InitialState = ObjectInitState.New,
                //            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x100),
                //            Quantity = 2,
                //            ConditionList = new Condition[]
                //            {
                //                new BuildingColumnProfileCondition(environment)
                //                    {
                //                        InitialState = ObjectInitState.New,
                //                        ProfileConditionList = new LinearMetal[]
                //                        {
                //                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C35030),
                //                        }
                //                    }, 
                //            }
                //        },
                //    }
                //}.Save(recursiveSaveArgs);

                #endregion // TEMPLATE


                #region ColumnBaseJointStandard

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_ColumnBaseJointStandard,
                    InitialState = ObjectInitState.New,

                    Title = "Column Base Joint: Standard Base (Standard)",
                    Description = "Standard parts schedule for column using standard base fixing.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP250),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                    },  
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP300),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.LT, 350.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP350),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.LT, 400.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP400),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 2,
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x100),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new BuildingSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 7600.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x100),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new BuildingSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 7600.0)
                                    }, 
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x130),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new BuildingSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GT, 7600.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x130),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new BuildingSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GT, 7600.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },

                        // Dynabolt Washers
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_WasherPW12),
                            Quantity = 2,
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_WasherPW12),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new BuildingSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GT, 7600.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // ColumnBaseJointStandard


                #region ColumnBaseJointStandard (High Wind)

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_ColumnBaseJointStandardHighWind,
                    InitialState = ObjectInitState.New,

                    Title = "Column Base Joint: Standard Base (High Wind)",
                    Description = "Standard parts schedule for column using standard base fixing, for use in high wind codes.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP250),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                    },  
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP300),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.LT, 350.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP350),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.LT, 400.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PBP400),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },

                        // Purlin Bolts (base plate and AC bracket to column join)
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 4,
                        },

                        // Base plate and AC bracket to slab dynabolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x100),
                            Quantity = 4,
                            ConditionList = new Condition[]
                            {
                                new BuildingSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 7600.0)
                                    }, 
                            }
                        },

                        // Base plate to slab additional dynabolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x100),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new BuildingSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 7600.0)
                                    }, 
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },

                        // Base plate and AC bracket to slab dynabolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x130),
                            Quantity = 4,
                            ConditionList = new Condition[]
                            {
                                new BuildingSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GT, 7600.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },

                        // Base plate to slab additional dynabolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x130),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new BuildingSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GT, 7600.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },

                        // Dynabolt Washers
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_WasherPW12),
                            Quantity = 4,
                        },

                        // Additional Dynabolt Washers
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_WasherPW12),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new BuildingSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GT, 7600.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },

                        // AC Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB250),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                    },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB300),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.LT, 350.0)
                                    },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB350),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.LT, 400.0)
                                    },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB400),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                    },
                            }
                        },
                        
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // ColumnBaseJointStandard (High Wind)


                #region ColumnBaseJointCastIn   
                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_ColumnBaseJointCastIn,
                    InitialState = ObjectInitState.New,

                    Title = "Column Base Joint: Cast In Base (Standard)",
                    Description = "Standard parts schedule for column using cast-in base fixing.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_CBP150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_CBP200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_CBP250),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_CBP300),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.LT, 350.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_CBP350),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.LT, 400.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_CBP400),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 4,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // ColumnBaseJointCastIn


                #region ColumnBaseJointLegInGround

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_ColumnBaseJointLegInGround,
                    InitialState = ObjectInitState.New,

                    Title = "Column Base Joint: Leg in Ground (Standard)",
                    Description = "Standard parts schedule for column using a \"leg in ground\" base fixing.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C10012),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15012)
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C10015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15015)
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C10019),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15019),
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15024)
                                        }
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C15015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20015)
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C15019),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20019)
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C15024),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20024)
                                        }
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C20015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C25015),
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C15019),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20019)
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C15024),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20024),
                                        }
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C20015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C25015),
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C20019),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C25019)
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C20024),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C25024),
                                        }
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C25019),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_SC30019),
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C25024),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C30024),
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_SC30024),
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C30030),
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_SC30030),
                                        }
                                    }, 
                            }
                        },


                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C30024),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_SC35024),
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C30030),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_SC35030),
                                        }
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C35030),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },


                        // Trim Angle
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 500.0,
                        },

                        // Minimum 2 Purlin Bolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 2,
                        },

                        // Additional 2 Purlin Bolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.NONE, 0.0)
                                    },               
                            }
                        },

                        // Tek Screws
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 10,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // ColumnBaseJointLegInGround


                #region Apex Joint Schedule

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_ApexJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Apex Joint (Standard)",
                    Description = "Standard parts schedule apex joint.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        #region 150mm Apex Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP15010),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP15015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP15020),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP15025),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP15030),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 150mm Apex Brackets

                        #region 200mm Apex Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP20010),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP20015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP20020),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP20025),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP20030),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 200mm Apex Brackets

                        #region 250mm Apex Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP25010),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP25015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP25020),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP25025),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP25030),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 250mm Apex Brackets

                        #region 300mm Apex Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP30010),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.LT, 350.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 300mm Apex Brackets

                        #region 350mm Apex Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP35010),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.LT, 400.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 350mm Apex Brackets

                        #region 400mm Apex Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PAP40010),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 400mm Apex Brackets


                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 8,
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 20,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // Apex Joint Schedule


                #region KneeJointRed

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_KneeJointRed,
                    InitialState = ObjectInitState.New,

                    Title = "Knee Joint: \"Red\" Orientation (Standard)",
                    Description = "Standard parts schedule for Knee joint at \"Red\" end of portal frame.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        #region 150mm Knee Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP15010R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP15015R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP15020R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP15025R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP15030R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 150mm Knee Brackets

                        #region 200mm Knee Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP20010R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP20015R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP20020R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP20025R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP20030R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 200mm Knee Brackets

                        #region 250mm Knee Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP25010R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP25015R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP25020R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP25025R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP25030R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 250mm Knee Brackets

                        #region 300mm Knee Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP30010R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.LT, 350.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 300mm Knee Brackets

                        #region 350mm Knee Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP35010R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.LT, 400.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 350mm Knee Brackets

                        #region 400mm Knee Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP40010R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 400mm Knee Brackets


                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 8,
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 20,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // KneeJointRed

                #region KneeJointGreen

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_KneeJointGreen,
                    InitialState = ObjectInitState.New,

                    Title = "Knee Joint: \"Green\" Orientation (Standard)",
                    Description = "Standard parts schedule for Knee joint at \"Green\" end of portal frame.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        #region 150mm Knee Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP15010G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP15015G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP15020G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP15025G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP15030G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 150mm Knee Brackets

                        #region 200mm Knee Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP20010G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP20015G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP20020G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP20025G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP20030G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 200mm Knee Brackets

                        #region 250mm Knee Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP25010G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP25015G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP25020G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP25025G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP25030G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 250mm Knee Brackets

                        #region 300mm Knee Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP30010G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.LT, 350.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 300mm Knee Brackets

                        #region 350mm Knee Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP35010G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.LT, 400.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 350mm Knee Brackets

                        #region 400mm Knee Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PKP40010G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 400mm Knee Brackets


                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 8,
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 20,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // KneeJointGreen


                #region ApexTieToRafterJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_ApexTieToRafterJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Apex Tie To Rafter Joint (Standard)",
                    Description = "Standard parts schedule for apex tie to rafter joint (quantities per one end of the apex tie).",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 10,
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 3,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // ApexTieToRafterJoint


                #region KneeBraceToRafterJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_KneeBraceToRafterJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Knee Brace To Rafter Joint (Standard)",
                    Description = "Standard parts schedule for knee brace to rafter joint (quantities per one end of the knee brace).",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 10,
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 3,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // KneeBraceToColumnJoint

                #region KneeBraceToColumnJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_KneeBraceToColumnJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Knee Brace To Column Joint (Standard)",
                    Description = "Standard parts schedule for knee brace to column joint (quantities per one end of the knee brace).",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 10,
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 3,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // KneeBraceToColumnJoint


                #region RakingBeamToRafterJointRed

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_RakingBeamToRafterJointRed,
                    InitialState = ObjectInitState.New,

                    Title = "Raking Beam to Rafter Joint: \"Red\" Orientation (Standard)",
                    Description = "Standard parts schedule for Raking Beam to Rafter joint at \"Red\" end of rafters.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        #region 150mm Raking Beam Rafter Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP15010R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP15015R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP15020R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP15025R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP15030R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 150mm Raking Beam Rafter Brackets

                        #region 200mm Raking Beam Rafter Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP20010R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP20015R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP20020R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP20025R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP20030R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 200mm Raking Beam Rafter Brackets

                        #region 250mm Raking Beam Rafter Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP25010R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP25015R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP25020R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP25025R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP25030R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 250mm Raking Beam Rafter Brackets

                        #region 300mm Raking Beam Rafter Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP30010R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.LT, 350.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 300mm Raking Beam Rafter Brackets

                        #region 350mm Raking Beam Rafter Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP35010R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.LT, 400.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 350mm Raking Beam Rafter Brackets

                        #region 400mm Raking Beam Rafter Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP40010R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 400mm Raking Beam Rafter Brackets


                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 6,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // RakingBeamToRafterJointRed

                #region RakingBeamToRafterJointGreen

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_RakingBeamToRafterJointGreen,
                    InitialState = ObjectInitState.New,

                    Title = "Raking Beam to Rafter Joint: \"Green\" Orientation (Standard)",
                    Description = "Standard parts schedule for Raking Beam to Rafter joint at \"Green\" end of rafters.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        #region 150mm Raking Beam Rafter Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP15010G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP15015G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP15020G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP15025G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP15030G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 150mm Raking Beam Rafter Brackets

                        #region 200mm Raking Beam Rafter Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP20010G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP20015G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP20020G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP20025G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP20030G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 200mm Raking Beam Rafter Brackets

                        #region 250mm Raking Beam Rafter Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP25010G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP25015G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 15.0, ComparisonOperator.LTE, 15.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP25020G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.LTE, 20.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP25025G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 25.0, ComparisonOperator.LTE, 25.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP25030G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 30.0, ComparisonOperator.LTE, 30.0)
                                },
                            }
                        },
                        #endregion // 250mm Raking Beam Rafter Brackets

                        #region 300mm Raking Beam Rafter Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP30010G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.LT, 350.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 300mm Raking Beam Rafter Brackets

                        #region 350mm Raking Beam Rafter Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP35010G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.LT, 400.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 350mm Raking Beam Rafter Brackets

                        #region 400mm Raking Beam Rafter Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBRP40010G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingRafterProfileDepthCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                }, 
                                new BuildingRoofPitchCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,                                                 
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 10.0, ComparisonOperator.LTE, 10.0)
                                },
                            }
                        },
                        #endregion // 400mm Raking Beam Rafter Brackets


                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 6,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // RakingBeamToRafterJointGreen


                #region RakingBeamToColumnJointRed

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_RakingBeamToColumnJointRed,
                    InitialState = ObjectInitState.New,

                    Title = "Raking Beam to Column Joint: \"Red\" Orientation (Standard)",
                    Description = "Standard parts schedule for Raking Beam to Column joint at \"Red\" end of raking beam.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBCP150R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBCP200R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBCP250R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBCP300R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.LT, 350.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBCP350R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.LT, 400.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBCP400R),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },

                        // Additional bolts for beam. Bracket to column re-uses Knee plate bolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 2,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // RakingBeamToColumnJointRed

                #region RakingBeamToColumnJointGreen

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_RakingBeamToColumnJointGreen,
                    InitialState = ObjectInitState.New,

                    Title = "Raking Beam to Column Joint: \"Green\" Orientation (Standard)",
                    Description = "Standard parts schedule for Raking Beam to Column joint at \"Green\" end of raking beam.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBCP150G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBCP200G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBCP250G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBCP300G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300.0, ComparisonOperator.LT, 350.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBCP350G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 350.0, ComparisonOperator.LT, 400.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PRBCP400G),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },

                        // Additional bolts for beam. Bracket to column re-uses Knee plate bolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 2,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // RakingBeamToColumnJointGreen


                #region MullionBaseJointStandard

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_MullionBaseJointStandard,
                    InitialState = ObjectInitState.New,

                    Title = "Mullion Base Joint: Standard Base (Standard)",
                    Description = "Standard parts schedule for a mullion using standard base fixing.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        // GPB of appopriate size
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingMullionProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.NONE, 0.0, ComparisonOperator.LT, 150.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingMullionProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingMullionProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB250),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingMullionProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB300),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingMullionProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },


                        // Purlin Bolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 2,
                        },

                        // Dynabolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x60),
                            Quantity = 2,
                        },
                        // Dynabolt Washers
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_WasherPW12),
                            Quantity = 2,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // MullionBaseJointStandard

                #region MullionBaseJointLegInGround

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_MullionBaseJointLegInGround,
                    InitialState = ObjectInitState.New,

                    Title = "Mullion Base Joint: Leg in Ground (Standard)",
                    Description = "Standard parts schedule for a mullion using a \"leg in ground\" base fixing.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C10015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingMullionProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15015)
                                        }
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C15015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingMullionProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20015)
                                        }
                                    }, 
                            }
                        },


                        // Trim Angle
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 500.0,
                        },

                        // Minimum 2 Purlin Bolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 2,
                        },

                        // Tek Screws
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 10,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // MullionBaseJointLegInGround


                #region MullionToRafterJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_MullionToRafterJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Mullion to Rafter Joint (Standard)",
                    Description = "Standard parts schedule for mullion to rafter joint.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        // GPB of appopriate size
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingMullionProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.NONE, 0.0, ComparisonOperator.LT, 150.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingMullionProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingMullionProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB250),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingMullionProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB300),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingMullionProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 300, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },


                        // Purlin Bolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 4,
                        },

                        #region Mullion Stiffener Parts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            //Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 20,
                            ConditionList = new Condition[]
                            {
                                //new MullionAlignmentCondition(environment)
                                //    {
                                //        InitialState = ObjectInitState.New,
                                //        AlignmentCondition = WallAlignment.Flush,
                                //    }, 
                                //new BuildingMullionProfileDepthCondition(environment)
                                //    {
                                //        InitialState = ObjectInitState.New,
                                //        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                //    }, 
                                //new BuildingSpanCondition(environment)
                                //    {
                                //        InitialState = ObjectInitState.New,
                                //        SpanCondition = new NumericRange(ComparisonOperator.GTE, 10000.0, ComparisonOperator.NONE, 0.0)
                                //    }, 
                                new BuildingRafterProfileDepthCondition(environment)
                                    {
                                           InitialState = ObjectInitState.New,
                                           ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.NONE, 0.0)
                                    }
                            }

                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C10010),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                //new MullionAlignmentCondition(environment)
                                //    {
                                //        InitialState = ObjectInitState.New,
                                //        AlignmentCondition = WallAlignment.Flush,
                                //    }, 
                                //new BuildingMullionProfileDepthCondition(environment)
                                //    {
                                //        InitialState = ObjectInitState.New,
                                //        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                //    }, 
                                //new BuildingSpanCondition(environment)
                                //    {
                                //        InitialState = ObjectInitState.New,
                                //        SpanCondition = new NumericRange(ComparisonOperator.GTE, 10000.0, ComparisonOperator.NONE, 0.0)
                                //    }, 
                                new BuildingRafterProfileDepthCondition(environment)
                                    {
                                           InitialState = ObjectInitState.New,
                                            ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.NONE, 0.0)
                                    }
                            }

                        },
                        #endregion // Mullion Stiffener Parts
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // MullionToRafterJoint


                #region AwningColumnBaseJointStandard

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_AwningColumnBaseJointStandard,
                    InitialState = ObjectInitState.New,

                    Title = "Awning Base Joint: Standard Base (Standard)",
                    Description = "Standard parts schedule for awning column using standard base fixing.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 100.0, ComparisonOperator.LT, 150.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 2,
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x100),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new AwningSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 4500.0)
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x130),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new AwningSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GT, 4500.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_WasherPW12),
                            Quantity = 2,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // AwningColumnBaseJointStandard

                #region AwningColumnBaseJointStandard (High Wind)

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_AwningColumnBaseJointStandardHighWind,
                    InitialState = ObjectInitState.New,

                    Title = "Awning Base Joint: Standard Base (High Wind)",
                    Description = "Standard parts schedule for awning column using standard base fixing. For use with high wind codes (e.g. Cyclonic areas)",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 100.0, ComparisonOperator.LT, 150.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 4,
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x100),
                            Quantity = 4,
                            ConditionList = new Condition[]
                            {
                                new AwningSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 4500.0)
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x130),
                            Quantity = 4,
                            ConditionList = new Condition[]
                            {
                                new AwningSpanCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        SpanCondition = new NumericRange(ComparisonOperator.GT, 4500.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_WasherPW12),
                            Quantity = 4,
                        },


                        // AC Brackets
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 100.0, ComparisonOperator.LT, 150.0)
                                    },
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    },
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    },
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB250),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.LT, 300.0)
                                    },
                            }
                        },

                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // AwningColumnBaseJointStandard (High Wind)

                #region AwningColumnBaseJointLegInGround

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_AwningColumnBaseJointLegInGround,
                    InitialState = ObjectInitState.New,

                    Title = "Awning Base Joint: Leg-in-Ground Base (Standard)",
                    Description = "Standard parts schedule for awning column using \"Leg in Ground\" base fixing.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C10015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C15015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },

                        // Trim Angle
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 500.0,
                        },

                        // Minimum 2 Purlin Bolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 2,
                        },

                        // Additional 2 Purlin Bolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.NONE, 0.0)
                                    },               
                            }
                        },

                        // Tek Screws
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 10,
                        },


                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // AwningColumnBaseJointLegInGround


                #region AwningColumnToRafterJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_AwningColumnToRafterJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Awning Column to Rafter Joint (Standard)",
                    Description = "Standard parts schedule for awning column to rafter joint.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 100.0, ComparisonOperator.LT, 150.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB250),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 4,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // AwningColumnToRafterJoint

                #region AwningEndRafterToPurlinJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_AwningEndRafterToPurlinJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Awning End Rafter to Purlin Joint (Standard)",
                    Description = "Standard parts schedule for end awning rafter to purlin joint.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 100.0, ComparisonOperator.LT, 150.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB250),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 4,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // AwningEndRafterToPurlinJoint

                #region AwningIntermediateRafterToPurlinJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_AwningIntermediateRafterToPurlinJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Awning Intermediate Rafter to Purlin Joint (Standard)",
                    Description = "Standard parts schedule for intermediate awning rafter to purlin joint.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        #region Angle Connector for Flat Side
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 100.0, ComparisonOperator.LT, 150.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB250),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                        #endregion // Angle Connector for Flat Side

                        #region GPB Connector for Open Side
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 100.0, ComparisonOperator.LT, 150.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_GPB250),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                        #endregion // GPB Connector for Open Side

                        // Always include bolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 6,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // AwningIntermediateRafterToPurlinJoint

                #region AwningRafterToBuildingJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_AwningRafterToBuildingJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Awning Rafter to Main Building Joint (Standard)",
                    Description = "Standard parts schedule for awning rafter to main building joint - suitable for Barn and Standard awnings.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 100.0, ComparisonOperator.LT, 150.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 200.0, ComparisonOperator.LT, 250.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB250),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new AwningColumnAndRafterProfileDepthCondition(environment) 
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 4,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // AwningRafterToBuildingJoint



                #region RADMullionBaseJointStandard

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_RADMullionBaseJointStandard,
                    InitialState = ObjectInitState.New,

                    Title = "RAD Mullion Base Joint: Standard Base (Standard)",
                    Description = "Standard parts schedule for RAD mullion using standard base fixing.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.NONE, 0, ComparisonOperator.LT, 150.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB150),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.LT, 200.0)
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_ACB200),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },


                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x60),
                            Quantity = 1,
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_WasherPW12),
                            Quantity = 1,
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 1,
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 150.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // RADMullionBaseJointStandard

                #region RADMullionBaseJointLegInGround

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_RADMullionBaseJointLegInGround,
                    InitialState = ObjectInitState.New,

                    Title = "RAD Mullion Base Joint: Leg in Ground (Standard)",
                    Description = "Standard parts schedule for RAD mullion using a \"leg in ground\" base fixing. Differs from column and mullion leg-in-ground fixing in that there is no Trim Angle \"anchor\".",
                   

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C10012),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15012)
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C10015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15015)
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C10019),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15019),
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C15024)
                                        }
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C15015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20015)
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C15019),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20019)
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C15024),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20024)
                                        }
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C20015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C25015),
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C15019),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20019)
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C15024),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C20024),
                                        }
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C20015),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C25015),
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C20019),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C25019)
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C20024),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C25024),
                                        }
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C25019),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_SC30019),
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C25024),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C30024),
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_SC30024),
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_C30030),
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_SC30030),
                                        }
                                    }, 
                            }
                        },


                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C30024),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_SC35024),
                                        }
                                    }, 
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C30030),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new UprightProfileCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileConditionList = new LinearMetal[] 
                                        {
                                            environment.GetEntityAs<LinearMetal>(CSectionSteel.EntityType.ENTITYID_SC35030),
                                        }
                                    }, 
                            }
                        },

                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(CSectionSteel.EntityType.ENTITYID_C35030),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 400.0, ComparisonOperator.NONE, 0.0)
                                    }, 
                            }
                        },


                        // Minimum 2 Purlin Bolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 2,
                        },

                        // Additional 2 Purlin Bolts
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_PurlinBoltM12x30),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new BuildingColumnProfileDepthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        ProfileDepthCondition = new NumericRange(ComparisonOperator.GTE, 250.0, ComparisonOperator.NONE, 0.0)
                                    },               
                            }
                        },

                        // Tek Screws
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 10,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // RADMullionBaseJointLegInGround

                #region RADMullionToRafterJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_RADMullionToRafterJoint,
                    InitialState = ObjectInitState.New,

                    Title = "RAD Mullion To Rafter Joint (Standard)",
                    Description = "Standard parts schedule for RAD mullion To rafter joint",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 10,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // RADMullionToRafterJoint



                #region PADoorMullionTopJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_PADoorMullionTopJoint,
                    InitialState = ObjectInitState.New,

                    Title = "PA Door Mullion Top Joint (Standard)",
                    Description = "Standard parts schedule for PA door mullion fixing at top of mullion.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 2,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // RADMullionToRafterJoint

                #region PADoorMullionBaseJointStandard

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_PADoorMullionBaseJointStandard,
                    InitialState = ObjectInitState.New,

                    Title = "PA Door Mullion Base Joint: Standard Base (Standard)",
                    Description = "Standard parts schedule for PA door mullion fixing at base of mullion using standard base fixing.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_DynaboltM12x60),
                            Quantity = 1,
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_WasherPW12),
                            Quantity = 1,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // PADoorMullionBaseJointStandard

                #region PADoorMullionBaseJointLegInGround

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_PADoorMullionBaseJointLegInGround,
                    InitialState = ObjectInitState.New,

                    Title = "PA Door Mullion Base Joint: Leg in Ground (Standard)",
                    Description = "Standard parts schedule for PA door mullion fixing at base of mullion using \"leg in ground\" base fixing.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 500.0,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // PADoorMullionBaseJointLegInGround


                #region EavePurlinToColumnJointNoJoin

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_EavePurlinToColumnJointNoJoin,
                    InitialState = ObjectInitState.New,

                    Title = "Eave Purlin to Column Joint: No Join (Standard)",
                    Description = "Standard parts schedule for eave purlin to column join at a column where there is no join between eave purlin lengths (including the ends of the building).",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PFPP100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingEngineeringClassCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = (int)BuildingEngineeringClass.EnclosedBuilding
                                    }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 6,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // EavePurlinToColumnJointNoJoin

                #region EavePurlinToColumnJointWithJoin

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_EavePurlinToColumnJointWithJoin,
                    InitialState = ObjectInitState.New,

                    Title = "Eave Purlin to Column Joint: At Purlin Join (Standard)",
                    Description = "Standard parts schedule for eave purlin to column join at a column where two lengths of eave purlin are joined.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Bracket.EntityType.ENTITYID_PFPP100),
                            Quantity = 1,
                            ConditionList = new Condition[]
                            {
                                new BuildingEngineeringClassCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = (int)BuildingEngineeringClass.EnclosedBuilding
                                    }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 10,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // EavePurlinToColumnJointWithJoin


                #region BuildingRafterToPurlinJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_BuildingRafterToPurlinJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Main Building Rafter to Purlin Joint (Standard)",
                    Description = "Standard parts schedule for main building rafter to purlin joint.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 2,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // BuildingRafterToPurlinJoint

                #region BuildingRafterToPurlinJointHighWind

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_BuildingRafterToPurlinJointHighWind,
                    InitialState = ObjectInitState.New,

                    Title = "Main Building Rafter to Purlin Joint (High Wind)",
                    Description = "High Wind parts schedule for main building rafter to purlin joint.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 4,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // BuildingRafterToPurlinJointHighWind



                #region MullionToGirtJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_MullionToGirtJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Intermediate Mullion / RAD Mullion to Girt Joint (Standard)",
                    Description = "Standard parts schedule for intermediate mullion or RAD mullion to wall girt joint.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 2,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // MullionToGirtJoint

                #region MullionToGirtJointHighWind

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_MullionToGirtJointHighWind,
                    InitialState = ObjectInitState.New,

                    Title = "Intermediate Mullion / RAD Mullion to Girt Joint (High Wind)",
                    Description = "High Wind parts schedule for intermediate mullion or RAD mullion to wall girt joint.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 4,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // MullionToGirtJointHighWind


                #region RadMullionToGirtJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_RADMullionToGirtJoint,
                    InitialState = ObjectInitState.New,

                    Title = "RAD Mullion to Girt Joint (Standard)",
                    Description = "Standard parts schedule for \"in-plane\" uprights along a wall (such PA Door mullions and the inside of RAD mullions) which must always align with the back of a wall sheet.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 75.0,
                            ConditionList = new Condition[]
                            {
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TS4055_unused),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TS4075_unused),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 103.0,
                            ConditionList = new Condition[]
                            {
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TS6160_unused),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH64075),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH64100),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH64120),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 117.0,
                            ConditionList = new Condition[]
                            {
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH96075),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH96100),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH96120),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 169.0,
                            ConditionList = new Condition[]
                            {
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH12070),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH12090),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH120120),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 6,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // InPlaneUprightToGirtJoint


                #region InPlaneUprightToGirtJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_InPlaneUprightToGirtJoint,
                    InitialState = ObjectInitState.New,

                    Title = "In-Plane Upright to Girt Joint (Standard)",
                    Description = "Standard parts schedule for \"in-plane\" uprights along a wall (such PA Door mullions and the inside of RAD mullions) which must always align with the back of a wall sheet.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 75.0,
                            ConditionList = new Condition[]
                            {
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TS4055_unused),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TS4075_unused),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 103.0,
                            ConditionList = new Condition[]
                            {
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TS6160_unused),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH64075),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH64100),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH64120),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 117.0,
                            ConditionList = new Condition[]
                            {
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH96075),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH96100),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH96120),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 169.0,
                            ConditionList = new Condition[]
                            {
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH12070),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH12090),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH120120),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 4,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // InPlaneUprightToGirtJoint


                #region FixedUprightToGirtJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_FixedUprightToGirtJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Fixed Upright to Girt Joint (Standard)",
                    Description = "Standard parts schedule for \"fixed\" uprights along a wall (such as Columns and Awning Columns) which will align with the back of a wall sheet when the wall is \"flush\" aligned, but otherwise align to the back of the wall girt.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 75.0,
                            ConditionList = new Condition[]
                            {
                                new GirtAlignmentCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    AlignmentCondition = WallAlignment.Flush
                                },
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TS4055_unused),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TS4075_unused),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 103.0,
                            ConditionList = new Condition[]
                            {
                                new GirtAlignmentCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    AlignmentCondition = WallAlignment.Flush
                                },
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TS6160_unused),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH64075),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH64100),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH64120),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 117.0,
                            ConditionList = new Condition[]
                            {
                                new GirtAlignmentCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    AlignmentCondition = WallAlignment.Flush
                                },
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH96075),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH96100),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH96120),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 169.0,
                            ConditionList = new Condition[]
                            {
                                new GirtAlignmentCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    AlignmentCondition = WallAlignment.Flush
                                },
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH12070),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH12090),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH120120),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 2,
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 2,
                            ConditionList = new Condition[]
                            {
                                new GirtAlignmentCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    AlignmentCondition = WallAlignment.Flush
                                },
                            }
                        },



                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // FixedUprightToGirtJoint


                #region FixedUprightToGirtJointHighWind

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_FixedUprightToGirtJointHighWind,
                    InitialState = ObjectInitState.New,

                    Title = "Fixed Upright to Girt Joint (High Wind)",
                    Description = "Standard parts schedule for \"fixed\" uprights along a wall (such as Columns and Awning Columns) which will align with the back of a wall sheet when the wall is \"flush\" aligned, but otherwise align to the back of the wall girt.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 75.0,
                            ConditionList = new Condition[]
                            {
                                new GirtAlignmentCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    AlignmentCondition = WallAlignment.Flush
                                },
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TS4055_unused),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TS4075_unused),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 103.0,
                            ConditionList = new Condition[]
                            {
                                new GirtAlignmentCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    AlignmentCondition = WallAlignment.Flush
                                },
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TS6160_unused),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH64075),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH64100),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH64120),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 117.0,
                            ConditionList = new Condition[]
                            {
                                new GirtAlignmentCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    AlignmentCondition = WallAlignment.Flush
                                },
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH96075),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH96100),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH96120),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LFlashing.EntityType.ENTITYID_TrimAngle),
                            Quantity = 169.0,
                            ConditionList = new Condition[]
                            {
                                new GirtAlignmentCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    AlignmentCondition = WallAlignment.Flush
                                },
                                new BuildingGirtProfileCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    ProfileConditionList = new LinearMetal[]
                                    {
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH12070),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH12090),
                                        environment.GetEntityAs<LinearMetal>(TopHatSteel.EntityType.ENTITYID_TH120120),
                                    }
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 4,
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 4,
                            ConditionList = new Condition[]
                            {
                                new GirtAlignmentCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    AlignmentCondition = WallAlignment.Flush
                                },
                            }
                        },



                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // FixedUprightToGirtJointHighWind



                #region StubBraceToPurlinJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_StubBraceToPurlinJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Stub Brace to Purlin Joint",
                    Description = "Standard parts schedule for joining diagonal \"stub mullion braces\" to a purlin in the main roof or an awning.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 5,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // StubBraceToPurlinJoint

                #region StubBraceToMullionJoint

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_StubBraceToMullionJoint,
                    InitialState = ObjectInitState.New,

                    Title = "Stub Brace to Mullion Joint",
                    Description = "Standard parts schedule for joining diagonal \"stub mullion braces\" to the mullion that they brace.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(Fixing.EntityType.ENTITYID_TekScrewM12x20),
                            Quantity = 5,
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // StubBraceToMullionJoint


                #region Component Part Schedules

                #region BuildingComponent

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_BuildingComponent,
                    InitialState = ObjectInitState.New,

                    Title = "Main Building Component Basic Parts and Labour",
                    Description = "Includes common parts with every building in the quantities specified. This schedule is included once per building.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_BuildingErectMinimum),
                            Quantity = 1.0,
                            ConditionList = new Condition[]
                            {
                                new BuildingVolumeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = new NumericRange(ComparisonOperator.NONE, 0.0, ComparisonOperator.LTE, 96.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_BuildingErectTier1),
                            Quantity = 0.0,
                            QuantityExpression = new BuildingVolumeQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            },
                            ConditionList = new Condition[]
                            {
                                new BuildingVolumeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = new NumericRange(ComparisonOperator.GT, 96.0, ComparisonOperator.LTE, 120.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_BuildingErectTier2),
                            Quantity = 0.0,
                            QuantityExpression = new BuildingVolumeQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            },
                            ConditionList = new Condition[]
                            {
                                new BuildingVolumeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = new NumericRange(ComparisonOperator.GT, 120.0, ComparisonOperator.LTE, 200.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_BuildingErectTier3),
                            Quantity = 0.0,
                            QuantityExpression = new BuildingVolumeQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            },
                            ConditionList = new Condition[]
                            {
                                new BuildingVolumeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = new NumericRange(ComparisonOperator.GT, 200.0, ComparisonOperator.LTE, 280.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_BuildingErectTier4),
                            Quantity = 0.0,
                            QuantityExpression = new BuildingVolumeQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            },
                            ConditionList = new Condition[]
                            {
                                new BuildingVolumeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = new NumericRange(ComparisonOperator.GT, 280.0, ComparisonOperator.LTE, 450.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_BuildingErectTier5),
                            Quantity = 0.0,
                            QuantityExpression = new BuildingVolumeQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            },
                            ConditionList = new Condition[]
                            {
                                new BuildingVolumeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = new NumericRange(ComparisonOperator.GT, 450.0, ComparisonOperator.NONE, 0.0)
                                },
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_HighRoofPitchErect),
                            Quantity = 0.0,
                            QuantityExpression = new BuildingAreaQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            },
                            ConditionList = new Condition[]
                            {
                                new BuildingRoofPitchCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    RoofPitchCondition = new NumericRange(ComparisonOperator.GTE, 20.0, ComparisonOperator.NONE, 0.0)
                                },
                            }
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // BuildingComponent


                #region PortalFrameRakingBeamComponent

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_PortalFrameRakingBeamComponent,
                    InitialState = ObjectInitState.New,

                    Title = "Raking Beam Parts and Labour",
                    Description = "Includes common parts with every raking beam in the quantities specified. This schedule is included once per raking beam.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_RakingBeamErect),
                            Quantity = 0.0,
                            QuantityExpression = new RakingBeamLengthQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            }
                        }
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // PortalFrameRakingBeamComponent


                #region WallSpanComponent

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_WallSpanComponent,
                    InitialState = ObjectInitState.New,

                    Title = "Wall Component Basic Parts and Labour",
                    Description = "Includes common parts with every wall in the quantities specified. This schedule is included once per continuous wall.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_WallErect),
                            Quantity = 0.0,
                            QuantityExpression = new WallSpanAreaQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            },
                        },
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // WallSpanComponent



                #region PADoorComponent

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_PADoorComponent,
                    InitialState = ObjectInitState.New,

                    Title = "PA Door Component Basic Parts and Labour",
                    Description = "Includes common parts with every personal access door in the quantities specified. This schedule is included once per PA door.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_PADoorErect),
                            Quantity = 1.0
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(GenericPart.EntityType.ENTITYID_PADoorLockset),
                            Quantity = 1.0,
                            ConditionList = new[]
                            {
                                new OpeningPartIncludedCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = true
                                    }
                            }
                        }
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // PADoorComponent


                #region WindowComponent

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_WindowComponent,
                    InitialState = ObjectInitState.New,

                    Title = "Window Component Basic Parts and Labour",
                    Description = "Includes common parts with every window in the quantities specified. This schedule is included once per window.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_WindowErect),
                            Quantity = 1.0
                        }
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // WindowComponent



                #region RADComponent

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_RADComponent,
                    InitialState = ObjectInitState.New,

                    Title = "RAD Component Basic Parts and Labour",
                    Description = "Includes common parts with every RAD in the quantities specified. This schedule is included once per Roll-a-Door.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_RADErectTier1),
                            Quantity = 1.0,
                            ConditionList = new Condition[]
                            {
                                new RadHeightCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = new NumericRange(ComparisonOperator.NONE, 0.0, ComparisonOperator.LTE, 3000.0)
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_RADErectTier2),
                            Quantity = 1.0,
                            ConditionList = new Condition[]
                            {
                                new RadHeightCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.NONE, 0.0)
                                }
                            }
                        }
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // RADComponent


                #region AwningComponent

                item = new PartSchedule(environment)
                {
                    Id = ENTITYID_AwningComponent,
                    InitialState = ObjectInitState.New,

                    Title = "Awning Component Basic Parts and Labour",
                    Description = "Includes common parts with every awning in the quantities specified. This schedule is included once per awning.",

                    ScheduleList = new ConditionalPartQuantity[]
                    {
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_AwningErectTier1),
                            Quantity = 0.0,
                            QuantityExpression = new AwningLengthQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            },
                            ConditionList = new Condition[]
                            {
                                new AwningSpanCondition(environment) 
                                {
                                    InitialState = ObjectInitState.New,
                                    SpanCondition = new NumericRange(ComparisonOperator.NONE, 0.0, ComparisonOperator.LTE, 3000.0)
                                }
                            },
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_AwningErectTier2),
                            Quantity = 0.0,
                            QuantityExpression = new AwningLengthQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            },
                            ConditionList = new Condition[]
                            {
                                new AwningSpanCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    SpanCondition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 4500.0)
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_AwningErectTier3),
                            Quantity = 0.0,
                            QuantityExpression = new AwningLengthQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            },
                            ConditionList = new Condition[]
                            {
                                new AwningSpanCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    SpanCondition = new NumericRange(ComparisonOperator.GT, 4500.0, ComparisonOperator.LTE, 6000.0)
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_AwningErectTier4),
                            Quantity = 0.0,
                            QuantityExpression = new AwningLengthQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            },
                            ConditionList = new Condition[]
                            {
                                new AwningSpanCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    SpanCondition = new NumericRange(ComparisonOperator.GT, 6000.0, ComparisonOperator.LTE, 7500.0)
                                }
                            }
                        },
                        new ConditionalPartQuantity(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Part = environment.GetEntityAs<Part>(LaborPart.EntityType.ENTITYID_AwningErectTier5),
                            Quantity = 0.0,
                            QuantityExpression = new AwningLengthQuantity(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Multiplier = 1.0
                            },
                            ConditionList = new Condition[]
                            {
                                new AwningSpanCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    SpanCondition = new NumericRange(ComparisonOperator.GT, 7500.0, ComparisonOperator.NONE, 0.0)
                                }
                            }
                        }
                    }
                };
                item.Save(recursiveSaveArgs);

                #endregion // AwningComponent


                //#region SlabFoorComponent

                //item = new PartSchedule(environment)
                //{
                //    Id = ENTITYID_WallSpanComponent,
                //    InitialState = ObjectInitState.New,

                //    Title = "Default Slab Floor Section Inclusions",
                //    Description = "Includes common parts with every slab floor section",

                //    ScheduleList = new ConditionalPartQuantity[]
                //    {
                //        new ConditionalPartQuantity(environment)
                //        {
                //            InitialState = ObjectInitState.New,
                //            Part = environment.GetEntityAs<Part>(ServicePart.EntityType.ENTITYID_Concrete100SlabTier1),
                //            Quantity = 0.0,
                //            QuantityExpression = new FloorSectionAreaQuantity(environment)
                //            {
                //                InitialState = ObjectInitState.New,
                //                Multiplier = 1.0
                //            },
                //            ConditionList = new Condition[]
                //            {
                                
                //            }
                //        },
                //    }
                //};
                //item.Save(recursiveSaveArgs);

                //#endregion // SlabFoorComponent


                #endregion // Component Part Schedules


            }

            #endregion


            

        }

        #endregion // Entity Type Implementation

    }
}
