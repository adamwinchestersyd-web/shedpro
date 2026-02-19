using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities.Conditions;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;

namespace Resolv.CMF.Storage
{
    public class RSCMFConditionsSchemaV1 : StorageSchemaInfo
    {
       #region Constants

        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("RSCMFConditions", 1, 1);

        #endregion


        public RSCMFConditionsSchemaV1(bool isActiveVersion)
            : base(Identifier, StorageSchemaIdentifier.Empty, isActiveVersion)
        {
        }


        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any custom storage tables
            return OperationResult.Success;
        }


        protected override OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Create tables and indexes, aborting on failure
                OperationResult result = base.DoInitialize(environment, status);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Initialise Properties, Schemata, and Classes
                InitializeSchema(new EntityConditionSchema(), status, environment);
                InitializeSchema(new BooleanConditionSchema(), status, environment);
                InitializeSchema(new NumericConditionSchema(), status, environment);
                InitializeSchema(new EnumConditionSchema(), status, environment);

                InitializeEntityType<Condition.EntityType>(status, environment);
                    InitializeEntityType<BooleanCondition.EntityType>(status, environment);
                    InitializeEntityType<NumericCondition.EntityType>(status, environment);
                    InitializeEntityType<EntityCondition.EntityType>(status, environment);
                    InitializeEntityType<EnumCondition.EntityType>(status, environment);


                //InitializeEntityClass_Contact(environment);
                //InitializeEntityClass_Category(environment);

            // STEP 3: Initialise permissions
                //DoInitializeSecurity(environment);

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }



        #region Schema Classes


        public class EnumConditionSchema : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "Conditions.EnumCondition";
            public static readonly Guid CMF_SchemaId = new Guid("87332647-3946-481B-AF47-B44C5C4428D3");

            internal const string C_PROPNAME_Condition = "EnumCondition.Condition";

            public static readonly string PROPNAME_Condition = C_PROPNAME_Condition;
            public static readonly Guid PROPID_Condition = new Guid("69621169-BFD4-4665-938B-B92B572F4673");



            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                new Property(environment)
                {
                    Id = PROPID_Condition,
                    Domain = environment.Root,
                    Name = PROPNAME_Condition,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.OrderedCollection,
                    ValueType = ValueTypes.Enum,
                    StorageType = PropertyStorageType.CMFStorage,

                    Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,

                        Title = "Condition(s)",
                        Description = "One or more alternative values to be matched",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,

                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                    }

                }.Save(recursiveSaveArgs);



                // STEP 2: Schemata
                new Schema.Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Enum Condition",
                    Description = "Selection of alternative values to be used as criteria for a conditional expression",

                    PropertiesList = new[]
                    {
                        environment.Properties[PROPID_Condition],
                    }
                }.Save(recursiveSaveArgs);

                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class EntityConditionSchema : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "Conditions.EntityCondition";
            public static readonly Guid CMF_SchemaId = new Guid("8F20F1B7-F488-4CAF-8764-407EAD74185B");

            internal const string C_PROPNAME_Condition = "EntityCondition.Condition";

            public static readonly string PROPNAME_Condition = C_PROPNAME_Condition;
            public static readonly Guid PROPID_Condition = new Guid("9C19005A-FAA3-4B89-B6F8-49F3C8D85B4E");



            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced};


                // STEP 1: Properties
                new Property(environment)
                    {
                        Id = PROPID_Condition,
                        Domain = environment.Root,
                        Name = PROPNAME_Condition,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.OrderedCollection,
                        ValueType = ValueTypes.EntityLink,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Condition(s)",
                            Description = "One or more alternative entity values to be matched",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                        }

                    }.Save(recursiveSaveArgs);



                // STEP 2: Schemata
                new Schema.Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Entity Condition",
                        Description = "Selection of alternative entity values to be used as criteria for a conditional expression",

                        PropertiesList = new[]
                                             {
                                                 environment.Properties[PROPID_Condition],
                                             }
                    }.Save(recursiveSaveArgs);

                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class NumericConditionSchema : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "Conditions.NumericCondition";
            public static readonly Guid CMF_SchemaId = new Guid("7067EC77-01EE-403F-8ED0-664DF929D5F9");

            internal const string C_PROPNAME_Condition = "NumericCondition.Condition";

            public static readonly string PROPNAME_Condition = C_PROPNAME_Condition;
            public static readonly Guid PROPID_Condition = new Guid("1A5DBA9B-F5AC-4899-8CDB-CA20F43FC661");



            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                    var recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced};


                // STEP 1: Properties
                    new Property(environment)
                    {
                        Id = PROPID_Condition,
                        Domain = environment.Root,
                        Name = PROPNAME_Condition,
                        InitialState = ObjectInitState.New,

                        Type = PropertyTypes.OrderedCollection,
                        ValueType = ValueTypes.NumericRange,
                        StorageType = PropertyStorageType.CMFStorage,

                        Settings = new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,

                            Title = "Condition(s)",
                            Description = "One or more numeric ranges to be matched in the conditional expression",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                        }

                    }.Save(recursiveSaveArgs);   
 


                // STEP 2: Schemata
                    new Schema.Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_SchemaName,
                        InitialState = ObjectInitState.New,

                        Title = "Numeric Condition",
                        Description = "Selection of alternative values to be used as criteria for a conditional expression",

                        PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Condition],
                        }
                    }.Save(recursiveSaveArgs);

                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }


        public class BooleanConditionSchema : IStorageInitializer
        {
            public static readonly string CMF_SchemaName = "Conditions.BooleanCondition";
            public static readonly Guid CMF_SchemaId = new Guid("CC194A30-4B82-4CAE-8791-B662844CF29D");

            internal const string C_PROPNAME_Condition = "BooleanCondition.Condition";

            public static readonly string PROPNAME_Condition = C_PROPNAME_Condition;
            public static readonly Guid PROPID_Condition = new Guid("437BB2CC-06EB-4DE6-BEF9-215C6919171D");



            #region Implementation of IStorageInitializer

            public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
            {
                // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


                // STEP 1: Properties
                new Property(environment)
                {
                    Id = PROPID_Condition,
                    Domain = environment.Root,
                    Name = PROPNAME_Condition,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Boolean,
                    StorageType = PropertyStorageType.CMFStorage,

                    Settings = new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,

                        Title = "Condition",
                        Description = "True or False value to be matched. Setting this value to null matches any value",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,

                        ValueSettings = new BooleanValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = true,
                            NullValueIsAllowed = true,
                            TrueValueIsAllowed = true,
                            FalseValueIsAllowed = true
                        }
                    }

                }.Save(recursiveSaveArgs);



                // STEP 2: Schemata
                new Schema.Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Boolean Condition",
                    Description = "Matches a true/false value",

                    PropertiesList = new[]
                                             {
                                                 environment.Properties[PROPID_Condition],
                                             }
                }.Save(recursiveSaveArgs);

                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion
        }

        #endregion // Schema Classes

    }
}
