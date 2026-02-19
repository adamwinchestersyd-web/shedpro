using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory;
using ForeSite.CMF.Entities.Inventory.Parts;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.MaterialList
{
    public sealed class PartUsageOption : Entity, ITitledObject
    {
        #region Constants

        protected const string PROPNAME_OptionName = "MaterialList.Item.OptionName";
        protected const string PROPNAME_OptionValue = "MaterialList.Item.OptionValue";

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
        public PartUsageOption(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, PartQuantity.EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors


        #region Properties

        public string OptionName //Convenience wrapper
        {
            get { return GetSimplePropertyValue(PROPNAME_OptionName, ""); }
            set { SetSimplePropertyValue(PROPNAME_OptionName, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public string OptionValue //Convenience wrapper   
        {
            get { return GetSimplePropertyValue(PROPNAME_OptionValue, ""); }
            set { SetSimplePropertyValue(PROPNAME_OptionValue, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion



        #region Implementation of ITitledObject

        public string Title
        {
            get { return String.Concat(this.OptionName, ": ", this.OptionValue); }
            set { throw new ReadOnlyException(); }
        }

        public bool TitleIsEditable
        {
            get { return false; }
        }

        public string Description
        {
            get { return ""; }
            set { throw new ReadOnlyException(); }
        }

        public bool DescriptionIsEditable
        {
            get { return false; }
        }

        #endregion



        #region CMF Events

        //protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        //{
        //    // STEP 1: Call on inherited functionality
        //    base.OnEntityPropertyChanged(e);

        //    // STEP 2: RAISE PropertyChanged events for properties with CLR wrappers
        //    switch (e.Property.Name)
        //    {
        //        case PROPNAME_Part:
        //        case PROPNAME_Quantity:
        //            OnPropertyChanged("Title");
        //            break;
        //    }
        //}

        #endregion


        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("E24EABCD-3A00-4A20-A490-0EE83ADCC394");

            public static readonly Guid CMF_CLASSID = new Guid("FD555D85-EF85-4DFC-AA04-92092DE51626");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.MaterialList.PartUsageOption";

            public static readonly Guid PROPID_OptionName = new Guid("B074FD05-B399-4C61-8EEC-28013A96B4B8");
            public static readonly string PROPNAME_OptionName = PartUsageOption.PROPNAME_OptionName;

            public static readonly Guid PROPID_OptionValue = new Guid("8810271E-1782-43D7-9ED6-6FE3FD930BFF");
            public static readonly string PROPNAME_OptionValue = PartUsageOption.PROPNAME_OptionValue;


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new PartUsageOption(environment, args);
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
                    Id = PROPID_OptionName,
                    Domain = environment.Root,
                    Name = PROPNAME_OptionName,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = ValueTypes.String,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_OptionValue,
                    Domain = environment.Root,
                    Name = PROPNAME_OptionValue,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = ValueTypes.String,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Material List Part Entry Option",
                        Description = "Specifies an optional attribute selection for a part in the material list (e.g. choice of colour)",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_OptionName],
                                environment.Properties[PROPID_OptionValue]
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

                        BaseId = Entity.EntityType.CMF_CLASSID,

                        Title = schema.Title,
                        Description = schema.Description,

                        EntityTypeClass = typeof(PartUsageOption.EntityType),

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
                var partProperty = environment.Properties[PROPID_OptionName];
                var quantityProperty = environment.Properties[PROPID_OptionValue];

                // STEP 2: Create new objects
                partProperty.Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Option Name",
                    Description = "Specifies the name of the part's option (e.g. Finish, or Width)",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    //DefaultValue = null,
                };
                partProperty.Save();

                quantityProperty.Settings = new SimplePropertySettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "Option Value",
                    Description = "Specifies the value of the option",
                    IsUserVisible = true,
                    IsUserEditable = true,
                    IsReadOnly = false,
                    IsGroupSettable = true,
                    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    //DefaultValue = null,
                };
                quantityProperty.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                ValueSettings.SetDefaultValueSettings(
                    PROPID_OptionName,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_OptionValue,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Implementation

    }

}
