using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Storage
{
    public sealed class FSBuildingModelSchemaV2 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier(FSBuildingModelSchema.SchemaName, 2, 2);

        #region Constructor

        public FSBuildingModelSchemaV2(bool isActiveVersion)
            : base(Identifier, FSBuildingModelSchemaV1.Identifier, isActiveVersion)
        {
        }

        #endregion



        #region StorageSchemaInfo Implementation

        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any additional tables
            return OperationResult.Success;
        }

        protected override OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            CMFObjectSaveArgs recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };

            // STEP 1: Add additional properties to building model
            // 1a) Additional Properties
            new Property(environment)
            {
                Id = Building.EntityType.PROPID_AwningRakingBeamMaterial,
                Domain = environment.Root,
                Name = Building.EntityType.PROPNAME_AwningRakingBeamMaterial,
                InitialState = ObjectInitState.New,

                Type = PropertyTypes.Simple,
                ValueType = ValueTypes.EntityLink,
                StorageType = PropertyStorageType.CustomStorage,

                Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Awning Raking Beam Material",
                    Description = "Type of steel used for raking beams in awnings throughout the entire building",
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
            }.Save(recursiveSaveArgs);

            // 1b) Schema for Additional Properties
            var schema = new Schema(environment)
            {
                Id = Building.EntityType.CMF_SCHEMAID_V2,
                Domain = environment.Root,
                Name = String.Concat(Building.EntityType.CMF_CLASSNAME, ".V2"),
                InitialState = ObjectInitState.New,

                Title = "Building: Additional Properties V2",
                Description = "",

                PropertiesList = new[]
                {
                            environment.Properties[Building.EntityType.PROPID_AwningRakingBeamMaterial],
                    }
            };
            schema.Save(recursiveSaveArgs);

            // 1c) Add additional schema to building
            Class cmfClass = environment.Classes[Building.EntityType.CMF_CLASSID];
            cmfClass.Schemata.Insert(1, schema);
            cmfClass.Save(recursiveSaveArgs);

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
}
