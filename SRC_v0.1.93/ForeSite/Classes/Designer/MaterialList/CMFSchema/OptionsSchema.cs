using System;
using ForeSite.CMF.Entities.Inventory.Attributes;
using Resolv.CMF;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.MaterialList.CMFSchema
{

    public class PartUsageMetalFinishSchema : IStorageInitializer
    {
        public static readonly string CMF_SchemaName = "ForeSite.Designer.MaterialListOptions.MetalFinish";
        public static readonly Guid CMF_SchemaId = new Guid("10BFE3D3-B641-4EFC-B098-8B980A736A78");

        internal const string C_PROPNAME_MetalFinish = "MaterialListOption.MetalFinish";

        public static readonly Guid PROPID_MetalFinish = new Guid("41AEA6A7-29BD-48E7-8153-5A608EDCF52C");
        public static readonly string PROPNAME_MetalFinish = C_PROPNAME_MetalFinish;


        #region Implementation of IStorageInitializer

        public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
        {
            // Initialise working variables
            var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


            // STEP 1: Properties
                new Property(environment)
                {
                    Id = PROPID_MetalFinish,
                    Domain = environment.Root,
                    Name = PROPNAME_MetalFinish,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_MetalFinish,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Finish",
                        Description = "Surface treatment of metal part",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_MetalFinish,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassName = MetalFinish.EntityType.CMF_CLASSNAME,
                    }
                );


            // STEP 2: Schemata
                new Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Part Usage Metal Finish Options",
                    Description = "Provides options for specifying metal finish for material list parts",

                    PropertiesList = new[] 
                    {
                        environment.Properties[PROPID_MetalFinish],
                    }
                }.Save(recursiveSaveArgs);

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }


    public class PartUsageOpeningSizeSchema : IStorageInitializer
    {
        public static readonly string CMF_SchemaName = "ForeSite.Designer.MaterialListOptions.OpeningSize";
        public static readonly Guid CMF_SchemaId = new Guid("FCC0DAF9-3979-4277-B902-39219FD4DA60");

        internal const string C_PROPNAME_OpeningPartWidth = "MaterialListOption.OpeningPartWidth";
        internal const string C_PROPNAME_OpeningPartHeight = "MaterialListOption.OpeningPartHeight";

        public static readonly Guid PROPID_OpeningPartWidth = new Guid("95656F28-F529-4A83-8920-EA6838B8F216");
        public static readonly string PROPNAME_OpeningPartWidth = C_PROPNAME_OpeningPartWidth;

        public static readonly Guid PROPID_OpeningPartHeight = new Guid("D6BBF64B-ED66-45E2-B24A-3A60D2B850C9");
        public static readonly string PROPNAME_OpeningPartHeight = C_PROPNAME_OpeningPartHeight;


        #region Implementation of IStorageInitializer

        public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
        {
            // Initialise working variables
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };

            // STEP 1: Properties
                new Property(environment)
                {
                    Id = PROPID_OpeningPartWidth,
                    Domain = environment.Root,
                    Name = PROPNAME_OpeningPartWidth,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Integer,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_OpeningPartHeight,
                    Domain = environment.Root,
                    Name = PROPNAME_OpeningPartHeight,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Integer,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

            // STEP 2: Property Settings
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_OpeningPartWidth,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Opening Part Width",
                        Description = "Width of opening part (i.e. the door or window itself). This may differ from the width of the opening in the wall",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                        ValueSettings = new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = true,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 100000.0)
                        }
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_OpeningPartHeight,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Opening Part Height",
                        Description = "Height of opening part (i.e. the door or window itself). This may differ from the width of the opening in the wall",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                        ValueSettings = new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = true,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 100000.0)
                        }
                    }
                );

            // STEP 3: Schemata
                new Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Opening Part Size Options",
                    Description = "Provides options for specifying the size of variable-size openings (such as RADs)",

                    PropertiesList = new[] 
                    {
                        environment.Properties[PROPID_OpeningPartWidth],
                        environment.Properties[PROPID_OpeningPartHeight],
                    }
                }.Save(recursiveSaveArgs);

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
    
       
    public static class OptionsSchema
    {
        private static PartUsageMetalFinishSchema _partUsageMetalFinishSchema;
        public static PartUsageMetalFinishSchema PartUsageMetalFinish
        {
            get { return _partUsageMetalFinishSchema ?? (_partUsageMetalFinishSchema = new PartUsageMetalFinishSchema()); }
        }

        private static PartUsageOpeningSizeSchema _partUsageOpeningSize;
        public static PartUsageOpeningSizeSchema PartUsageOpeningSize
        {
            get { return _partUsageOpeningSize ?? (_partUsageOpeningSize = new PartUsageOpeningSizeSchema()); }
        }
    }
}
