using System;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Location;

// Disable Obselete Warnings - this file is full of obsolute method usages for schema initialisation
// (612: Obsolete without message, 618: Obsolete with message)
#pragma warning disable 612, 618

namespace Resolv.CMF.Storage
{
    /// <summary>
    /// Defines CMF properties, schema and classes relating to location data (street addresses)
    /// </summary>
    public class RSCMFLocationSchemaV1 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("RSCMFLocation", 1, 1);

        public RSCMFLocationSchemaV1(bool isActiveVersion)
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
                InitializeEntityClass_Country(environment, status);
                InitializeEntityClass_Address(environment, status);

            // STEP 3: Initialise permissions
                DoInitializeSecurity(environment, status);

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }




        private void DoInitializeSecurity(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Initialise working variables
                ISecurableObject target; Acl targetAcl;
                var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };

            // STEP 2: Assign Permissions
                #region Default Enum Permissions (world readable)

                // ENUM 1: Countries
                    target = environment.Classes[Country.EntityType.CMF_CLASSID];
                    targetAcl = Acl.GetOrCreateAcl(target);

                    targetAcl.GrantPermissions(
                        Role.EveryoneRoleId,
                        new[]
                        {
                            CMFPermissions.Traverse,
                            CMFPermissions.Read,
                        },
                        AclPath.CMFType.AclPathIdValue_EntityClassInstances
                    );

                    targetAcl.Save(recursiveSaveArgs);
                #endregion // Default Enum Permissions (world readable)

        }




        protected void InitializeEntityClass_Address(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            var system = environment.System;

            Property Street1Property = Property.NewProperty(
                environment,
                Address.EntityType.PROPID_Street1,
                environment.Root, Address.EntityType.PROPNAME_Street1,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Street1",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Street - Line 1",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                },
                true
                );

            Property Street2Property = Property.NewProperty(
                environment,
                Address.EntityType.PROPID_Street2,
                environment.Root, Address.EntityType.PROPNAME_Street2,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Street2",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Street - Line 2",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                },
                true
                );

            Property CityProperty = Property.NewProperty(
                environment,
                Address.EntityType.PROPID_City,
                environment.Root, Address.EntityType.PROPNAME_City,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "City",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "City",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                },
                true
                );

            Property RegionLevel2Property = Property.NewProperty(
                environment,
                Address.EntityType.PROPID_RegionLevel2,
                environment.Root, Address.EntityType.PROPNAME_RegionLevel2,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "RegionLevel2",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "County / Municipality",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                },
                true
                );

            Property RegionLevel1Property = Property.NewProperty(
                environment,
                Address.EntityType.PROPID_RegionLevel1,
                environment.Root, Address.EntityType.PROPNAME_RegionLevel1,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "RegionLevel1",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "State",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                },
                true
                );

            Property PostalCodeProperty = Property.NewProperty(
                environment,
                Address.EntityType.PROPID_PostalCode,
                environment.Root, Address.EntityType.PROPNAME_PostalCode,
                SimplePropertyType.Instance, ValueTypes.String,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "PostalCode",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Postcode",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox
                },
                true
                );

            Property CountryProperty = Property.NewProperty(
                environment,
                Address.EntityType.PROPID_Country,
                environment.Root, Address.EntityType.PROPNAME_Country,
                SimplePropertyType.Instance, EntityLinkValueType.Instance,
                PropertyScope.Entity, PropertyStorageType.CLRStorage, "Country",
                new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                {
                    Title = "Country",
                    Description = "",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsOptional = false,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    ValueSettings = new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = Country.EntityType.CMF_CLASSNAME
                    }
                },
                true
                );


            Schema.Schema addressSchema = Schema.Schema.NewSchema(
                environment,
                Address.EntityType.CMF_SCHEMAID_Address,
                environment.Root, Address.EntityType.CMF_CLASSNAME,
                "Address", "Address properties",
                new Property[]
                    {
                        Street1Property,
                        Street2Property,
                        CityProperty,
                        RegionLevel2Property,
                        RegionLevel1Property,
                        PostalCodeProperty,
                        CountryProperty
                    },
                true
            );

            Class entityClass = environment.Classes.GetItem(environment.Root.Id, Entity.EntityType.CMF_CLASSNAME);
            Class.NewClass(
                Address.EntityType.CMF_CLASSID,
                environment.Root, Address.EntityType.CMF_CLASSNAME,
                "Address", "Address",
                entityClass, typeof(Address.EntityType),
                new Schema.Schema[]
                    {
                        addressSchema
                    },
                true
                );
        }



        protected void InitializeEntityClass_Country(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            //YingZ: The schema creation here *may* not be necessary but I don't know what properties will eventually
            //end up in the class we want to set up here, so this is just a place holder for easy expansion.
            /*Schema.Schema countrySchema = Schema.Schema.NewSchema(
                system,
                Country.EntityType.CMF_SCHEMAID,
                system.Root, Country.EntityType.CMF_CLASSNAME,
                "Country", "Country properties",
                new Property[]
                    {
                    },
                true
            );*/

            InitializeEntityType<Country.EntityType>(status, environment);
        }
    }
}

// Restore Obsolete Warnings
// (612: Obsolete without message, 618: Obsolete with message)
#pragma warning restore 612, 618 