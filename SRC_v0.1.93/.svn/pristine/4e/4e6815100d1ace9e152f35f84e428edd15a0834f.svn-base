using System;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.WindCode.CMFSchema;
using Resolv.CMF;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.WindCode
{

    namespace CMFSchema
    {
        public class SheetMetalEngineering : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.SheetMetalEngineering";
            public static readonly Guid CMF_SchemaId = new Guid("BA501394-CEE0-4F0D-BA18-62D83FAABBB7");

            internal const string C_PROPNAME_EndSpanSpacingMax = "SheetMetalEngineering.EndSpanSpacingMax";
            internal const string C_PROPNAME_EndSpanSpacingPreferred = "SheetMetalEngineering.EndSpanSpacingPreferred";

            internal const string C_PROPNAME_IntermediateSpanSpacingMax = "SheetMetalEngineering.IntermediateSpanSpacingMax";
            internal const string C_PROPNAME_IntermediateSpanSpacingPreferred = "SheetMetalEngineering.IntermediateSpanSpacingPreferred";

            internal const string C_PROPNAME_OverhangMax = "SheetMetalEngineering.OverhangMaxMax";
            internal const string C_PROPNAME_OverhangPreferred = "SheetMetalEngineering.OverhangMaxPreferred";


            internal const string C_PROPNAME_ScrewsPerRow = "SheetMetalEngineering.ScrewsPerRow";
            internal const string C_PROPNAME_ScrewType = "SheetMetalEngineering.ScrewType";


            public static readonly string PROPNAME_EndSpanSpacingMax = C_PROPNAME_EndSpanSpacingMax;
            public static readonly Guid PROPID_EndSpanSpacingMax = new Guid("4C8BB5B7-E22B-45D7-B0C8-BA8FAD9169D3");

            public static readonly string PROPNAME_EndSpanSpacingPreferred = C_PROPNAME_EndSpanSpacingPreferred;
            public static readonly Guid PROPID_EndSpanSpacingPreferred = new Guid("3626D92E-774A-4331-A1A3-FFB7D41AF69D");

            public static readonly string PROPNAME_IntermediateSpanSpacingMax = C_PROPNAME_IntermediateSpanSpacingMax;
            public static readonly Guid PROPID_IntermediateSpanSpacingMax = new Guid("270AC477-DC47-4210-98F5-2D6633E8F823");

            public static readonly string PROPNAME_IntermediateSpanSpacingPreferred = C_PROPNAME_IntermediateSpanSpacingPreferred;
            public static readonly Guid PROPID_IntermediateSpanSpacingPreferred = new Guid("B2EEBACC-38CE-4989-A2C9-A1A1565B38D8");

            public static readonly string PROPNAME_OverhangMax = C_PROPNAME_OverhangMax;
            public static readonly Guid PROPID_OverhangMax = new Guid("FCAE63A1-41DB-4B03-BC84-466EC2451693");

            public static readonly string PROPNAME_OverhangPreferred = C_PROPNAME_OverhangPreferred;
            public static readonly Guid PROPID_OverhangPreferred = new Guid("56E21A1A-A355-43A0-86AC-2F9B5DACEB96");

            public static readonly string PROPNAME_ScrewsPerRow = C_PROPNAME_ScrewsPerRow;
            public static readonly Guid PROPID_ScrewsPerRow = new Guid("7C3682AD-09E5-42AE-BDEC-5348DD6B0851");

            public static readonly string PROPNAME_ScrewType = C_PROPNAME_ScrewType;
            public static readonly Guid PROPID_ScrewType = new Guid("3CBD888D-9474-4FBE-895F-002BB5EF80CD");


            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };

                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_EndSpanSpacingMax,
                        Domain = environment.Root,
                        Name = PROPNAME_EndSpanSpacingMax,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Maximum End Span Spacing",
                            Description = "The maximum allowable spacing between the first pair of girts/purlins from the edge of a sheet. The maximium used will be the lesser of the spacing specified with the sheet metal part, and the amount specified (for that part) in the active wind code.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,

                            ValueSettings = new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        }

                    }.Save(recursiveSaveArgs);

                    new Property(environment)
                    {
                        Id = PROPID_EndSpanSpacingPreferred,
                        Domain = environment.Root,
                        Name = PROPNAME_EndSpanSpacingPreferred,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Preferred End Span Spacing",
                            Description = "The preferred spacing between the first pair of girts/purlins from the edge of a sheet. This should be less than the maximum.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,

                            ValueSettings = new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        }

                    }.Save(recursiveSaveArgs);


                    new Property(environment)
                    {
                        Id = PROPID_IntermediateSpanSpacingMax,
                        Domain = environment.Root,
                        Name = PROPNAME_IntermediateSpanSpacingMax,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Maximum Intermediate Span Spacing",
                            Description = "The maximum allowable spacing between the pairs of girts/purlins (other than the edgemost pair). This should be less than the maximum. The maximium used will be the lesser of the spacing specified with the sheet metal part, and the amount specified (for that part) in the active wind code.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,

                            ValueSettings = new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        }

                    }.Save(recursiveSaveArgs); 


                    new Property(environment)
                    {
                        Id = PROPID_IntermediateSpanSpacingPreferred,
                        Domain = environment.Root,
                        Name = PROPNAME_IntermediateSpanSpacingPreferred,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Preferred Intermediate Span Spacing",
                            Description = "The preferred spacing between the pairs of girts/purlins (other than the edgemost pair). This should be less than the maximum.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,

                            ValueSettings = new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        }

                    }.Save(recursiveSaveArgs);


                    new Property(environment)
                    {
                        Id = PROPID_OverhangMax,
                        Domain = environment.Root,
                        Name = PROPNAME_OverhangMax,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Maximum Overhang",
                            Description = "The maximum allowable overhang from the edge of a sheet to the first girt/purlin",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,

                            ValueSettings = new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        }

                    }.Save(recursiveSaveArgs); 


                    new Property(environment)
                    {
                        Id = PROPID_OverhangPreferred,
                        Domain = environment.Root,
                        Name = PROPNAME_OverhangPreferred,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Preferred Overhang",
                            Description = "The preferred overhang from the edge of a sheet to the first girt/purlin",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,

                            ValueSettings = new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        }

                    }.Save(recursiveSaveArgs);



                    new Property(environment)
                    {
                        Id = PROPID_ScrewsPerRow,
                        Domain = environment.Root,
                        Name = PROPNAME_ScrewsPerRow,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Integer,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Screws Per Row",
                            Description = "Specifies the number of screws to allow for each \"row\" across a single sheet. A row of screws occurs at every girt or purlin that the sheet is attached to.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,

                            ValueSettings = new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        }

                    }.Save(recursiveSaveArgs);

                    new Property(environment)
                    {
                        Id = PROPID_ScrewType,
                        Domain = environment.Root,
                        Name = PROPNAME_ScrewType,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Screw Type",
                            Description = "Specifies the type of screws to use for fixing the sheet to girts or purlins. Screw types should be set in sheetmetal engineering profiles at the wind code level, which are available separately for walls and roof sheets.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,

                            ValueSettings = new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = Fixing.EntityType.CMF_ClassName
                            }
                        }

                    }.Save(recursiveSaveArgs);



                    // STEP 2: Schemata
                        new Schema(environment)
                        {
                            Id = CMF_SchemaId,
                            Domain = environment.Root,
                            Name = CMF_SchemaName,
                            InitialState = ObjectInitState.New,

                            Title = "Sheet Metal Engineering",
                            Description = "Specifies framing parameters relating to the support of sheet metal cladding.",

                            PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_EndSpanSpacingMax],
                                environment.Properties[PROPID_EndSpanSpacingPreferred],

                                environment.Properties[PROPID_IntermediateSpanSpacingMax],
                                environment.Properties[PROPID_IntermediateSpanSpacingPreferred],

                                environment.Properties[PROPID_OverhangMax],
                                environment.Properties[PROPID_OverhangPreferred],

                                environment.Properties[PROPID_ScrewsPerRow],
                                environment.Properties[PROPID_ScrewType],
                            }
                        }.Save(recursiveSaveArgs);


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion



        }

        public class ConditionalPart : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.ConditionalPart";
            public static readonly Guid CMF_SchemaId = new Guid("50C54A42-64CE-4AD7-990F-C285B20299EE");
            
            internal const string C_PROPNAME_Part = "ConditionalPart.Part";

            public static readonly string PROPNAME_Part = C_PROPNAME_Part;
            public static readonly Guid PROPID_Part = new Guid("A5D23A3E-6C95-4F1D-A4B8-76EFE26ED507");



            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                    var recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced};


                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_Part,
                        Domain = environment.Root,
                        Name = PROPNAME_Part,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Part",
                            Description = "Select a Part to be used",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,

                            ValueSettings = new EntityValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedClassName = Part.EntityType.CMF_CLASSNAME
                            }
                        }

                    }.Save(recursiveSaveArgs);   
 


                // STEP 2: Schemata
                    new Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Conditional Part",
                        Description = "Provides a part reference to be used in conjunction with one or more conditions",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Part],
                        }
                    }.Save(recursiveSaveArgs);



                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }

        public class ConditionalBoolean : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.ConditionalBoolean";
            public static readonly Guid CMF_SchemaId = new Guid("D5D1FD01-99ED-4326-95E9-28BB5A2A24C4");
            
            internal const string C_PROPNAME_Value = "ConditionalBoolean.Value";

            public static readonly string PROPNAME_Value = C_PROPNAME_Value;
            public static readonly Guid PROPID_Value = new Guid("B95470E3-39D4-4E01-8579-C048E5A17A29");



            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                    var recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced};


                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_Value,
                        Domain = environment.Root,
                        Name = PROPNAME_Value,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Value",
                            Description = "The value that should be applied if the condition(s) are met",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                        }

                    }.Save(recursiveSaveArgs);   
 


                // STEP 2: Schemata
                    new Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Conditional Boolean",
                        Description = "Provides a yes/no value that may be used in conjunction with one or more conditions",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Value],
                        }
                    }.Save(recursiveSaveArgs);



                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }

        public class ConditionalFloat : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.ConditionalFloat";
            public static readonly Guid CMF_SchemaId = new Guid("E9E294DE-32AC-4774-890C-1374AFE7D87B");
            
            internal const string C_PROPNAME_Value = "ConditionalFloat.Value";

            public static readonly string PROPNAME_Value = C_PROPNAME_Value;
            public static readonly Guid PROPID_Value = new Guid("032E6D65-986B-41B7-8EDE-D4E437FD77C8");



            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                    var recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced};


                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_Value,
                        Domain = environment.Root,
                        Name = PROPNAME_Value,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Value",
                            Description = "The value that should be applied if the condition(s) are met",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                        }

                    }.Save(recursiveSaveArgs);   
 


                // STEP 2: Schemata
                    new Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Conditional Number",
                        Description = "Provides a numeric value that may be used in conjunction with one or more conditions",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Value],
                        }
                    }.Save(recursiveSaveArgs);



                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class ConditionalInteger : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.ConditionalInteger";
            public static readonly Guid CMF_SchemaId = new Guid("624F1159-0ACD-46EA-8E24-7D4E34E16D12");
            
            internal const string C_PROPNAME_Value = "ConditionalInteger.Value";
            public static readonly string PROPNAME_Value = C_PROPNAME_Value;
            public static readonly Guid PROPID_Value = new Guid("8E633B6B-DA0C-4DF8-9EF6-8FDE2F4AF1A0");



            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                    var recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced};


                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_Value,
                        Domain = environment.Root,
                        Name = PROPNAME_Value,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Value",
                            Description = "The value that should be applied if the condition(s) are met",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                        }

                    }.Save(recursiveSaveArgs);   

                // STEP 2: Schemata
                    new Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Conditional Number",
                        Description = "Provides a numeric value (whole numbers only) that may be used in conjunction with one or more conditions",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Value],
                        }
                    }.Save(recursiveSaveArgs);



                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class BuildingHeightCondition : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.BuildingHeightCondition";
            public static readonly Guid CMF_SchemaId = new Guid("E0A59A0A-2124-42EA-AF0B-23C6EE408B44");

            internal const string C_PROPNAME_HeightCondition = "BuildingHeightCondition.HeightCondition";
            public static readonly string PROPNAME_HeightCondition = C_PROPNAME_HeightCondition;
            public static readonly Guid PROPID_HeightCondition = new Guid("A88D3EE1-F332-44CF-992E-EB0D1E56249C");



            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_HeightCondition,
                        Domain = environment.Root,
                        Name = PROPNAME_HeightCondition,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Building Height",
                            Description = "Specifies a range of values to be compared with the main building's height (to main building eave).",

                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //ValueSettings = new NumericValueSettings(environment)
                            //                    {
                            //                        InitialState = ObjectInitState.New,
                            //                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 8000)
                            //                    }
                        }

                    }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                    new Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Building Height Condition",
                        Description = "Provides a building height condition, for use with conditional values",

                        PropertiesList = new[] 
                                {
                                    environment.Properties[PROPID_HeightCondition],
                                }
                    }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class BuildingSpanCondition : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.BuildingSpanCondition";
            public static readonly Guid CMF_SchemaId = new Guid("CCD9442C-D818-4FFF-8A6E-77E470BC378E");

            public const string C_PROPNAME_SpanCondition = "BuildingSpanCondition.SpanCondition";
            public static readonly string PROPNAME_SpanCondition = C_PROPNAME_SpanCondition;
            public static readonly Guid PROPID_SpanCondition = new Guid("6E0C4BE9-739B-4817-82F1-F41DEFEF4115");

            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_SpanCondition,
                        Domain = environment.Root,
                        Name = PROPNAME_SpanCondition,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Width of Main Building",
                            Description = "The range of building widths, for which the specified member size will be used. " +
                                          "Widths refer to the overall width of the main building (excluding any awnings)",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //ValueSettings = new NumericValueSettings(environment)
                            //                    {
                            //                        InitialState = ObjectInitState.New,
                            //                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 8000)
                            //                    }
                        }

                    }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                    new Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Building Span Condition",
                        Description = "Provides a range of values to be compared with the main building's overall width (excluding awnings)",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_SpanCondition],
                            }
                    }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }

        /*
        public class BuildingVolumeCondition : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.BuildingVolumeCondition";
            public static readonly Guid CMF_SchemaId = new Guid("75F6BADE-69EB-4424-8B28-36FF88BCA957");

            public const string C_PROPNAME_VolumeCondition = "BuildingVolumeCondition.VolumeCondition";
            public static readonly string PROPNAME_VolumeCondition = C_PROPNAME_VolumeCondition;
            public static readonly Guid PROPID_VolumeCondition = new Guid("E4D9B428-988A-49A2-BD74-3BD5AF94C337");

            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                new Property(environment)
                {
                    Id = PROPID_VolumeCondition,
                    Domain = environment.Root,
                    Name = PROPNAME_VolumeCondition,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,

                    Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,

                        Title = "Volume of Main Building",
                        Description = "A range of volumes (in cubic metres) that will be matched against the actual volume of the main building (without awnings)",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //ValueSettings = new NumericValueSettings(environment)
                        //                    {
                        //                        InitialState = ObjectInitState.New,
                        //                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 8000)
                        //                    }
                    }

                }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                new Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Building Volume Condition",
                    Description = "Provides a range of values to be compared with the main building's volume (in cubic metres)",

                    PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_VolumeCondition],
                            }
                }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class BuildingAreaCondition : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.BuildingAreaCondition";
            public static readonly Guid CMF_SchemaId = new Guid("8D445932-82F0-411F-933F-EC6958098FF7");

            public const string C_PROPNAME_AreaCondition = "BuildingAreaCondition.AreaCondition";
            public static readonly string PROPNAME_AreaCondition = C_PROPNAME_AreaCondition;
            public static readonly Guid PROPID_AreaCondition = new Guid("F5E58FDB-0D50-4175-B450-AA56EAC31C91");

            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                new Property(environment)
                {
                    Id = PROPID_AreaCondition,
                    Domain = environment.Root,
                    Name = PROPNAME_AreaCondition,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,

                    Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,

                        Title = "Floor Area of Main Building",
                        Description = "A range of areas (in square metres) that will be matched against the actual floor area of the main building (without awnings)",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //ValueSettings = new NumericValueSettings(environment)
                        //                    {
                        //                        InitialState = ObjectInitState.New,
                        //                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 8000)
                        //                    }
                    }

                }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                new Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Building Floor Area Condition",
                    Description = "Provides a range of values to be compared with the main building's floor area (in square metres)",

                    PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_AreaCondition],
                            }
                }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }
        */

        public class BuildingRoofPitchCondition : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.BuildingRoofPitchCondition";
            public static readonly Guid CMF_SchemaId = new Guid("156B4553-AC8A-48E4-9037-91FD6CF1956B");

            internal const string C_PROPNAME_RoofPitchCondition = "BuildingRoofPitchCondition.RoofPitchCondition";
            public static readonly string PROPNAME_RoofPitchCondition = C_PROPNAME_RoofPitchCondition;
            public static readonly Guid PROPID_RoofPitchCondition = new Guid("3E4A238A-7473-4985-BD24-41509CCACB63");

            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                new Property(environment)
                {
                    Id = PROPID_RoofPitchCondition,
                    Domain = environment.Root,
                    Name = PROPNAME_RoofPitchCondition,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,

                    Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,

                        Title = "Main Building Roof Pitch",
                        Description = "The roof pitch of the main building (in degrees)",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //ValueSettings = new NumericValueSettings(environment)
                        //                    {
                        //                        InitialState = ObjectInitState.New,
                        //                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 8000)
                        //                    }
                    }

                }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                new Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Building Roof Pitch Condition",
                    Description = "Provides a range of values to be compared with the main building's roof pitch",

                    PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_RoofPitchCondition],
                            }
                }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class BuildingBaySizeCondition : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.BuildingBaySizeCondition";
            public static readonly Guid CMF_SchemaId = new Guid("8BB404D9-1BB0-4C7F-894B-8B84FACF692A");

            internal const string C_PROPNAME_BaySizeCondition = "BuildingBaySizeCondition.BaySizeCondition";
            public static readonly string PROPNAME_BaySizeCondition = C_PROPNAME_BaySizeCondition;
            public static readonly Guid PROPID_BaySizeCondition = new Guid("1B62BC0E-3EC6-402F-B04E-205843ACBE8A");



            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_BaySizeCondition,
                        Domain = environment.Root,
                        Name = PROPNAME_BaySizeCondition,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Largest Bay Size",
                            Description = "Specifies a range of values to be compared with the main building's largest bay(s).",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //ValueSettings = new NumericValueSettings(environment)
                            //                    {
                            //                        InitialState = ObjectInitState.New,
                            //                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 8000)
                            //                    }
                        }

                    }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                    new Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Building Bay Size Condition",
                        Description = "Provides a bay size condition, for use with conditional values",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_BaySizeCondition],
                            }
                    }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class LinearMetalProfileCondition : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.LinearMetalProfileCondition";
            public static readonly Guid CMF_SchemaId = new Guid("31328BFF-FA3C-4450-945D-8C536D3A8DD2");

            public const string C_PROPNAME_ProfileCondition = "LinearMetalProfileCondition.ProfileCondition";
            public static readonly string PROPNAME_ProfileCondition = C_PROPNAME_ProfileCondition;
            public static readonly Guid PROPID_ProfileCondition = new Guid("73BC4C5C-E55B-4CEB-96D1-7F1F112B1BEF");

            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                new Property(environment)
                {
                    Id = PROPID_ProfileCondition,
                    Domain = environment.Root,
                    Name = PROPNAME_ProfileCondition,
                    InitialState = ObjectInitState.New,

                    Type = OrderedCollectionPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,

                    Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,

                        Title = "Profile Size(s)",
                        Description = "A list of profile sizes to be compared with the profile in use",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        ItemValueSettings = new EntityValueSettings(environment)
                                            {
                                                InitialState = ObjectInitState.New,
                                                AllowedClassName = LinearMetal.EntityType.CMF_CLASSNAME
                                            }
                    }

                }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                new Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Linear Metal Profile Condition",
                    Description = "Provides a range of linear metal profiles to be used with conditional values",

                    PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_ProfileCondition],
                            }
                }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class LinearMetalProfileDepthCondition : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.LinearMetalProfileDepthCondition";
            public static readonly Guid CMF_SchemaId = new Guid("800D736B-932A-4B9A-8DE8-28D745197938");

            public const string C_PROPNAME_ProfileDepthCondition = "LinearMetalProfileDepthCondition.ProfileDepthCondition";
            public static readonly string PROPNAME_ProfileDepthCondition = C_PROPNAME_ProfileDepthCondition;
            public static readonly Guid PROPID_ProfileDepthCondition = new Guid("9A816EB1-C5E0-4C37-9B4E-C107884A50A7");

            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };

                // STEP 1: Properties
                new Property(environment)
                {
                    Id = PROPID_ProfileDepthCondition,
                    Domain = environment.Root,
                    Name = PROPNAME_ProfileDepthCondition,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,

                    Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,

                        Title = "Profile Depth",
                        Description = "Specify the range of profile depths to include. The \"depth\" of a profile (e.g. Z or C section) is the long side of the profile. For Tophat steel the Depth is the distance from the \"crown\" of the top-hat to the flanged \"base\".",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        //ItemValueSettings = new EntityValueSettings(environment)
                        //{
                        //    InitialState = ObjectInitState.New,
                        //    AllowedClassName = LinearMetal.EntityType.CMF_CLASSNAME
                        //}
                    }

                }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                new Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Linear Metal Profile Depth Condition",
                    Description = "Provides a size range to be matched against the depth dimension of a linear metal profile",

                    PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_ProfileDepthCondition],
                            }
                }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }



        public class AwningSpanCondition : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.AwningSpanCondition";
            public static readonly Guid CMF_SchemaId = new Guid("2840DB9D-8122-4CA5-B267-E050B7AE51EC");

            internal const string C_PROPNAME_SpanCondition = "AwningSpanCondition.SpanCondition";
            public static readonly string PROPNAME_SpanCondition = C_PROPNAME_SpanCondition;
            public static readonly Guid PROPID_SpanCondition = new Guid("9C52CB1A-AAEA-48EA-AB37-ECC1A1144248");

            internal const string C_PROPNAME_AwningIsEnclosedCondition = "AwningSpanCondition.AwningIsEnclosedCondition";
            public static readonly string PROPNAME_AwningIsEnclosedCondition = C_PROPNAME_AwningIsEnclosedCondition;
            public static readonly Guid PROPID_AwningIsEnclosedCondition = new Guid("3EC0FBF6-1C01-4478-B6DA-55F9845C259E");

            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };

                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_SpanCondition,
                        Domain = environment.Root,
                        Name = PROPNAME_SpanCondition,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Width of Awning",
                            Description = "The range of awning widths, for which the specified member size will be used. " +
                                          "Widths refer to the overall width of the awning only.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            //ValueSettings = new NumericValueSettings(environment)
                            //                    {
                            //                        InitialState = ObjectInitState.New,
                            //                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 8000)
                            //                    }
                        }

                    }.Save(recursiveSaveArgs);

                    var awningIsEnclosedValueSettings = new BooleanValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,

                        FalseValueIsAllowed = true,
                        TrueValueIsAllowed = true,
                        NullValueIsAllowed = true,

                        IsOptional = true,
                        DefaultValueNative = (bool?) null
                    };

                    new Property(environment)
                    {
                        Id = PROPID_AwningIsEnclosedCondition,
                        Domain = environment.Root,
                        Name = PROPNAME_AwningIsEnclosedCondition,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Boolean,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Awning is Enclosed?",
                            Description = "Limit this condition to whether or not the awning is enclosed. If the condition should apply regardless, then leave this value empty",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,

                            ValueSettings = awningIsEnclosedValueSettings,
                        }

                    }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                    new Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Awning Span Condition",
                        Description = "Provides a range of values to be compared with an awning's overall width.",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_SpanCondition],
                                environment.Properties[PROPID_AwningIsEnclosedCondition],
                            }
                    }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class WallAlignmentCondition : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.WallAlignmentCondition";
            public static readonly Guid CMF_SchemaId = new Guid("1025F408-0DF1-4F04-940D-FD64C812ADA4");

            public const string C_PROPNAME_AlignmentCondition = "WallAlignmentCondition.AlignmentCondition";
            public static readonly string PROPNAME_AlignmentCondition = C_PROPNAME_AlignmentCondition;
            public static readonly Guid PROPID_AlignmentCondition = new Guid("E13F0BED-AA38-419C-B37B-4FBBB2926878");

            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                new Property(environment)
                {
                    Id = PROPID_AlignmentCondition,
                    Domain = environment.Root,
                    Name = PROPNAME_AlignmentCondition,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Enum,
                    StorageType = PropertyStorageType.CMFStorage,

                    Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,

                        Title = "Mullion Wall Alignment",
                        Description = "The alignment of the context's wall and girt(s).",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        ValueSettings = new EnumValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            ValuesList = new NamedValue<int>[] 
                                {
                                    new NamedValue<int>(
                                        (int)WallAlignment.Outside, 
                                        "Outside Wall",
                                        "The wall girts are fixed to the outside of its supporting columns and/or mullions. "
                                    ), 
                                    new NamedValue<int>(
                                        (int)WallAlignment.Flush, 
                                        "Flush Wall",
                                        "The wall girts are fixed between the supporting columns and/or mullions using angle " +
                                        "connectors so that the outside edge of the girts are flush with the sides of the columns/mullions. "
                                    ), 
                                }
                        }
                    }

                }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                new Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Wall Alignment Condition",
                    Description = "Specifies a wall alignment (outside or flush) for the wall or girts in the condition context",

                    PropertiesList = new[] 
                                {
                                    environment.Properties[PROPID_AlignmentCondition],
                                }
                }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class MullionAlignmentCondition : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.MullionAlignmentCondition";
            public static readonly Guid CMF_SchemaId = new Guid("DD803805-44B8-4DDD-9D80-B2DC8F40AC1C");

            public const string C_PROPNAME_AlignmentCondition = "MullionAlignmentCondition.AlignmentCondition";
            public static readonly string PROPNAME_AlignmentCondition = C_PROPNAME_AlignmentCondition;
            public static readonly Guid PROPID_AlignmentCondition = new Guid("DC981268-5F40-4E76-B492-9375AEBABA07");

            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_AlignmentCondition,
                        Domain = environment.Root,
                        Name = PROPNAME_AlignmentCondition,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Enum,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Mullion Wall Alignment",
                            Description = "The wall alignment of the context's mullion. Note that a flush aligned wall actually has mullions that are offset to the portal frame.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            ValueSettings = new EnumValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                ValuesList = new NamedValue<int>[] 
                                {
                                    new NamedValue<int>(
                                        (int)WallAlignment.Outside, 
                                        "Outside Wall",
                                        "The wall girts are fixed to the outside of its supporting columns and/or mullions. " +
                                        "Mullions are fixed underneath rafters."
                                    ), 
                                    new NamedValue<int>(
                                        (int)WallAlignment.Flush, 
                                        "Flush Wall",
                                        "The wall girts are fixed between the supporting columns and/or mullions using angle " +
                                        "connectors so that the outside edge of the girts are flush with the sides of the columns/mullions. " +
                                        "Mullions are fixed offset to rafters."
                                    ), 
                                }
                            }
                        }

                    }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                    new Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Mullion Alignment Condition",
                        Description = "Specifies a mullion alignment (relative to the portal frame it is attached to)",

                        PropertiesList = new[] 
                                {
                                    environment.Properties[PROPID_AlignmentCondition],
                                }
                    }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class LateralBracingSpecification : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.LateralBracingSpecification";
            public static readonly Guid CMF_SchemaId = new Guid("29E6D988-3FF1-4260-93E6-9D438A7A7CB2");

            internal const string C_PROPNAME_Count = "LateralBracingSpecification.Count";
            public static readonly string PROPNAME_Count = C_PROPNAME_Count;
            public static readonly Guid PROPID_Count = new Guid("F0B7DC4E-9A39-4244-8D3A-5281470A5432");



            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_Count,
                        Domain = environment.Root,
                        Name = PROPNAME_Count,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Integer,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Lateral Bracing Count",
                            Description = "Specifies the number of lateral braces to supply per member (e.g. per column, or per mullion or per rafter) depending on the intended use of the schedule.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            ValueSettings = new NumericValueSettings(environment)
                                                {
                                                    InitialState = ObjectInitState.New,
                                                    AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                                                }
                        }

                    }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                    new Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Building Bay Size Condition",
                        Description = "Provides a bay size condition, for use with conditional values",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_Count],
                            }
                    }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class FootingSpecificationBaseProperties : IStorageInitializer
        {
            //public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.FootingSpecification";
            //public static readonly Guid CMF_SchemaId = new Guid("AA8208F2-7332-4DD7-A113-D9618D24A01C");

            internal const string C_PROPNAME_Depth = "FootingSpecification.Depth";
            public static readonly string PROPNAME_Depth = C_PROPNAME_Depth;
            public static readonly Guid PROPID_Depth = new Guid("BCA5D7F1-5492-469B-B6F3-282FF5551271");


            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };

                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_Depth,
                        Domain = environment.Root,
                        Name = PROPNAME_Depth,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Footing Depth (Min)",
                            Description = "Specifies the minimum allowable footing depth",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            ValueSettings = new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        }

                    }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                    //new Schema(environment)
                    //{
                    //    Id = CMF_SchemaId,
                    //    Domain = environment.Root,
                    //    Name = CMF_SchemaName,
                    //    InitialState = ObjectInitState.New,

                    //    Title = "Footing Specification (Common)",
                    //    Description = "Provides properties common to all types of footing",

                    //    PropertiesList = new[] 
                    //            {
                    //                environment.Properties[PROPID_Depth],
                    //            }
                    //}.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class BoredPierFootingSpecification : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.BoredPierFootingSpecification";
            public static readonly Guid CMF_SchemaId = new Guid("EEBB7E0B-0326-46A6-AAE5-135F2C247597");

            internal const string C_PROPNAME_Diameter = "BoredPierFootingSpecification.Diameter";
            public static readonly string PROPNAME_Diameter = C_PROPNAME_Diameter;
            public static readonly Guid PROPID_Diameter = new Guid("39690572-7D82-4661-839C-F4DB5FBFD53E");


            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_Diameter,
                        Domain = environment.Root,
                        Name = PROPNAME_Diameter,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Integer,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Footing Diameter",
                            Description = "Specifies the diameter of the 'round' bored pier footing.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            ValueSettings = new NumericValueSettings(environment)
                                                {
                                                    InitialState = ObjectInitState.New,
                                                    AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                                                }
                        }

                    }.Save(recursiveSaveArgs);

                // STEP 2: Schemata
                    new Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Bored Pier Footing Specification",
                        Description = "Provides properties used to specify a bored pier footing.",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_Diameter],
                                environment.Properties[FootingSpecificationBaseProperties.PROPID_Depth],
                            }
                    }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class MassFootingSpecification : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "ForeSite.Designer.WindCode.MassFootingSpecification";
            public static readonly Guid CMF_SchemaId = new Guid("03072164-38A3-4745-B5FE-89C210E8FA89");

            internal const string C_PROPNAME_Width = "MassFootingSpecification.Width";
            public static readonly string PROPNAME_Width = C_PROPNAME_Width;
            public static readonly Guid PROPID_Width = new Guid("31FCA739-3EC9-4AF5-997F-994105483508");

            internal const string C_PROPNAME_Length = "MassFootingSpecification.Length";
            public static readonly string PROPNAME_Length = C_PROPNAME_Length;
            public static readonly Guid PROPID_Length = new Guid("BEBB0AA8-DCC5-47EF-B150-9484C0DF8845");


            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_Length,
                        Domain = environment.Root,
                        Name = PROPNAME_Length,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Footing Length",
                            Description = "One of two horizontal measurements of the 'square' footing. Measurement is aligned along the building length (parallel to side wall).",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            ValueSettings = new NumericValueSettings(environment)
                                                {
                                                    InitialState = ObjectInitState.New,
                                                    AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                                                }
                        }

                    }.Save(recursiveSaveArgs);

                    new Property(environment)
                    {
                        Id = PROPID_Width,
                        Domain = environment.Root,
                        Name = PROPNAME_Width,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Footing Width",
                            Description = "One of two horizontal measurements of the 'square' footing. Measurement is aligned along the building width (parallel to end wall).",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            ValueSettings = new NumericValueSettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0)
                            }
                        }

                    }.Save(recursiveSaveArgs);



                // STEP 2: Schemata
                    new Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Mass Footing Specification",
                        Description = "Provides properties used to specify a mass footing (when combined with the common footing specification properties)",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_Length],
                                environment.Properties[PROPID_Width],
                                environment.Properties[FootingSpecificationBaseProperties.PROPID_Depth],
                            }
                    }.Save(recursiveSaveArgs);

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }

    }


    public static class SchemaObjects
    {
        private static ConditionalPart _conditionalPart;
        public static ConditionalPart ConditionalPart
        {
            get { return _conditionalPart ?? (_conditionalPart = new ConditionalPart()); }
        }

        private static ConditionalBoolean _conditionalBoolean;
        public static ConditionalBoolean ConditionalBoolean
        {
            get { return _conditionalBoolean ?? (_conditionalBoolean = new ConditionalBoolean()); }
        }

        private static ConditionalFloat _conditionalFloat;
        public static ConditionalFloat ConditionalFloat
        {
            get { return _conditionalFloat ?? (_conditionalFloat = new ConditionalFloat()); }
        }

        private static ConditionalInteger _conditionalInteger;
        public static ConditionalInteger ConditionalInteger
        {
            get { return _conditionalInteger ?? (_conditionalInteger = new ConditionalInteger()); }
        }

        private static SheetMetalEngineering _sheetMetalEngineering;
        public static SheetMetalEngineering SheetMetalEngineering
        {
            get { return _sheetMetalEngineering ?? (_sheetMetalEngineering = new SheetMetalEngineering()); }
        }

        private static BuildingBaySizeCondition _buildingBaySizeCondition;
        public static BuildingBaySizeCondition BuildingBaySizeCondition
        {
            get { return _buildingBaySizeCondition ?? (_buildingBaySizeCondition = new BuildingBaySizeCondition()); }
        }

        private static CMFSchema.BuildingHeightCondition _buildingHeightCondition;
        public static CMFSchema.BuildingHeightCondition BuildingHeightCondition
        {
            get { return _buildingHeightCondition ?? (_buildingHeightCondition = new CMFSchema.BuildingHeightCondition()); }
        }

        private static CMFSchema.BuildingSpanCondition _buildingSpanCondition;
        public static CMFSchema.BuildingSpanCondition BuildingSpanCondition
        {
            get { return _buildingSpanCondition ?? (_buildingSpanCondition = new CMFSchema.BuildingSpanCondition()); }
        }

        private static CMFSchema.LinearMetalProfileCondition _linearMetalProfileCondition;
        public static CMFSchema.LinearMetalProfileCondition LinearMetalProfileCondition
        {
            get { return _linearMetalProfileCondition ?? (_linearMetalProfileCondition = new CMFSchema.LinearMetalProfileCondition()); }
        }

        private static CMFSchema.AwningSpanCondition _awningSpanCondition;
        public static CMFSchema.AwningSpanCondition AwningSpanCondition
        {
            get { return _awningSpanCondition ?? (_awningSpanCondition = new CMFSchema.AwningSpanCondition()); }
        }


        private static LateralBracingSpecification _lateralBracingSpecification;
        public static LateralBracingSpecification LateralBracingSpecification
        {
            get { return _lateralBracingSpecification ?? (_lateralBracingSpecification = new LateralBracingSpecification()); }
        }

        private static CMFSchema.BuildingRoofPitchCondition _buildingRoofPitchCondition;
        public static CMFSchema.BuildingRoofPitchCondition BuildingRoofPitchCondition
        {
            get { return _buildingRoofPitchCondition ?? (_buildingRoofPitchCondition = new CMFSchema.BuildingRoofPitchCondition()); }
        }

        private static FootingSpecificationBaseProperties _footingSpecificationBaseProperties;
        public static FootingSpecificationBaseProperties FootingSpecificationBaseProperties
        {
            get { return _footingSpecificationBaseProperties ?? (_footingSpecificationBaseProperties = new FootingSpecificationBaseProperties()); }
        }

        private static BoredPierFootingSpecification _boredPierFootingSpecification;
        public static BoredPierFootingSpecification BoredPierFootingSpecification
        {
            get { return _boredPierFootingSpecification ?? (_boredPierFootingSpecification = new BoredPierFootingSpecification()); }
        }

        private static MassFootingSpecification _massFootingSpecification;
        public static MassFootingSpecification MassFootingSpecification
        {
            get { return _massFootingSpecification ?? (_massFootingSpecification = new MassFootingSpecification()); }
        }
        
    }

}
