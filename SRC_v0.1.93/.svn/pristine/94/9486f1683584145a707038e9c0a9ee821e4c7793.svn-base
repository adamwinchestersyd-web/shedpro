using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList.CMFSchema;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.MaterialList
{
    public sealed class FlashingPartUsage : PartUsage, IMetalPartWithFinish
    {
        #region Constants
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
        public FlashingPartUsage(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors

        #region CMF Properties

        public MetalFinish Finish
        {
            get { return GetSimplePropertyValue(PartUsageMetalFinishSchema.PROPNAME_MetalFinish, (MetalFinish)null); }
            set { SetSimplePropertyValue(PartUsageMetalFinishSchema.PROPNAME_MetalFinish, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // CMF Properties



        #region PartUsage Implementation

        protected override int DoGetOptionsCount()
        {
            return 1;
        }

        protected override void DoAppendOptions(List<KeyValuePair<string, string>> options)
        {
            options.Add(new KeyValuePair<string, string>("Finish", Entity.GetTitleOrName(this.Finish, "(Not Specified)")));
        }

        #endregion // PartUsage Implementation







        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("1B994FDA-FBF6-4CD9-9557-B8F0E6BAD76B");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.MaterialList.FlashingPartUsage";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new FlashingPartUsage(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // Nothing to do
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // Nothing to do
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = PartUsage.EntityType.CMF_CLASSID,

                        Title = "Flashing Part Usage",
                        Description = "Part usage information for a length of flashing",

                        EntityTypeClass = typeof(EntityType),

                        SchemataList = new Schema[]
                        {
                            environment.Schemata[PartUsageMetalFinishSchema.CMF_SchemaId]
                        }

                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Override default settings for shared schema properties
                    var settingsOverride = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_CLASSID, PartUsageMetalFinishSchema.PROPID_MetalFinish);
                    settingsOverride.Title = "Flashing Finish";
                    settingsOverride.Description = "Surface treatment of flashing";
                    settingsOverride.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllChildren});

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // Nothing to do
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Storage Initialisation
        }

        #endregion // Entity Type Implementation

    }
}
