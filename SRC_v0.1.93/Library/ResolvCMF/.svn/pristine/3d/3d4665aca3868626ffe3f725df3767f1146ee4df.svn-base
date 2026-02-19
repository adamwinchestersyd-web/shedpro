using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace Resolv.CMF.AccessControl.Schema
{
    public class SubjectParentsSchema : IStorageInitializer
    {
        internal const string C_PROPNAME_Parents = "Subject.Parents";

        public static readonly string PROPNAME_Parents = C_PROPNAME_Parents;
        public static readonly Guid PROPID_Parents = new Guid("EA21179A-F4D0-4EEB-A246-0A95D1003766");

        public static readonly string CMF_SchemaName = "Subject.Parents";
        public static readonly Guid CMF_SchemaId = new Guid("4A24A5B9-3769-49C2-9E2E-4B38F23DDD7C");




        public SubjectParentsSchema()
        {
        }

        public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
        {
            bool hasChanged = false;

            if (args.HasFlag(StorageSchemaInitializeArgs.Properties))
            {
                new Property(environment)
                {
                    Id = PROPID_Parents,
                    Domain = environment.Root,
                    Name = PROPNAME_Parents,
                    InitialState = ObjectInitState.New,

                    Type = OrderedCollectionPropertyType.Instance,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage

                }.Save();
                hasChanged = true;
            }


            if (args.HasFlag(StorageSchemaInitializeArgs.Schemata))
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                new Resolv.CMF.Schema.Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Subject Parent",
                    Description = "Properties that allow a subject to be made a child/member of other subject(s) (e.g. a user a member of a role)",

                    PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_Parents],
                        }
                }.Save();
                hasChanged = true;
            }

            if (args.HasFlag(StorageSchemaInitializeArgs.PropertySettings))
            {
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_Parents,
                    new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Member Of",
                        Description = "Selects the groups and/or roles this user is a member of",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        //DefaultValue = null,
                    }
                );
                hasChanged = true;
            }

            if (args.HasFlag(StorageSchemaInitializeArgs.ValueSettings))
            {
                ValueSettings.SetDefaultValueSettings(
                    PROPID_Parents,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassNamesList = new string[]
                        {
                            Role.EntityType.CMF_ClassName,  
                        } 
                    }
                );
                hasChanged = true;
            }


            return (hasChanged) 
                ? OperationResult.Success 
                : OperationResult.Success | OperationResult.DataChanged;
        }
    }
}
