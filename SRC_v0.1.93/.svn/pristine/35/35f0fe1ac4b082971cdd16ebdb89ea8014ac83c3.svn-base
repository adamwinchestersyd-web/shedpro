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
    public sealed class FSBuildingModelSchemaV3 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier(FSBuildingModelSchema.SchemaName, 3, 3);

        #region Constructor

        public FSBuildingModelSchemaV3(bool isActiveVersion)
            : base(Identifier, FSBuildingModelSchemaV2.Identifier, isActiveVersion)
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
                    Id = LinearRunComponent.EntityType.PROPID_RunsMaterialOverride,
                    Domain = environment.Root,
                    Name = LinearRunComponent.EntityType.PROPNAME_RunsMaterialOverride,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.AssociativeCollection,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CustomStorage,

                    Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Material Override",
                        Description = "Allows override of the default material for the run",
                        IsUserVisible = false,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ItemValueSettings = new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassNamesList = new[]
                            {
                                LinearMetal.EntityType.CMF_CLASSNAME
                            }
                        }
                    }
                }.Save(recursiveSaveArgs);

                new Property(environment)
                {
                    Id = LinearRunComponent.EntityType.PROPID_RunsIsFixedFramingOverride,
                    Domain = environment.Root,
                    Name = LinearRunComponent.EntityType.PROPNAME_RunsIsFixedFramingOverride,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.AssociativeCollection,
                    ValueType = ValueTypes.Boolean,
                    StorageType = PropertyStorageType.CustomStorage,

                    Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Is Fixed Framing Override",
                        Description = "Allows override of the default 'is fixed framing' value for the run",
                        IsUserVisible = false,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ItemValueSettings = new BooleanValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            NullValueIsAllowed = true,
                            TrueValueIsAllowed = true,
                            FalseValueIsAllowed = true
                        }
                    }
                }.Save(recursiveSaveArgs);

                new Property(environment)
                {
                    Id = LinearRunComponent.EntityType.PROPID_RunsAdditionalInformation,
                    Domain = environment.Root,
                    Name = LinearRunComponent.EntityType.PROPNAME_RunsAdditionalInformation,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.AssociativeCollection,
                    ValueType = ValueTypes.String,
                    StorageType = PropertyStorageType.CustomStorage,

                    Settings = new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Additional Information",
                        Description = "Allows additional data to be attached to invdividual runs in this linear run collection",
                        IsUserVisible = false,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        ItemValueSettings = new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = true,
                        }
                    }
                }.Save(recursiveSaveArgs);

            // 1b) Schema for Additional Properties
            var schema = new Schema(environment)
                {
                    Id = LinearRunComponent.EntityType.CMF_SCHEMAID_MaterialOverride,
                    Domain = environment.Root,
                    Name = LinearRunComponent.EntityType.CMF_SCHEMANAME_MaterialOverride,
                    InitialState = ObjectInitState.New,

                    Title = "Linear Run Component: Material Override",
                    Description = "",

                    PropertiesList = new[]
                    {
                        environment.Properties[LinearRunComponent.EntityType.PROPID_RunsMaterialOverride],
                        environment.Properties[LinearRunComponent.EntityType.PROPID_RunsIsFixedFramingOverride],
                        environment.Properties[LinearRunComponent.EntityType.PROPID_RunsAdditionalInformation],
                    }
                };
                schema.Save(recursiveSaveArgs);

            // 1c) Add additional schema to linear run component
                Class cmfClass = environment.Classes[LinearRunComponent.EntityType.CMF_CLASSID];
                cmfClass.Schemata.Insert(1, schema);
                cmfClass.Save(recursiveSaveArgs);

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion
    }
}
