using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Conditions;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.WindCode
{
    public sealed class DesignSlabAreaCondition : NumericCondition, ITitledObject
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
        public DesignSlabAreaCondition(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors


        #region Condition Implementation

        public override Type ContextType
        {
            get { return typeof(ForeSite.Designer.BuildingModel.Building); }
        }

        protected override bool DoEvaluate(object context, bool raiseExceptions)
        {
            Building contextNative = Converters.CastTo<Building>(context, ensureNonNull: true);
            return this.Condition.Contains(contextNative.TotalSlabAreaSquareMeters);
        }

        protected override string DoGetConditionFieldTitle()
        {
            return "Total Slab Area (m2)";
        }

        #endregion // Condition Implementation




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("BA72E672-ACEE-4AE8-9B74-1CF82271785C");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.WindCode.DesignSlabAreaCondition";


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new DesignSlabAreaCondition(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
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

                        BaseId = NumericCondition.EntityType.CMF_CLASSID,

                        Title = "Total Slab Area Condition",
                        Description = "Provides a range of values to be compared with the total area of concrete slab in the building and awnings (in square metres)",
                        EntityTypeClass = typeof(EntityType),

                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get Class Reference
                var entityClass = environment.Classes[CMF_CLASSID];

                // STEP 2: Override and customise property settings
                    var settings = PropertySettings.SetClassPropertySettingsOverrideAs<CollectionPropertySettings>(environment, entityClass.Id, RSCMFConditionsSchemaV1.NumericConditionSchema.PROPID_Condition);
                    settings.Title = "Total Slab Area (m2)";
                    settings.Description = "A range of areas (in square metres) that will be matched against the total area of concrete slab in the building and awnings.";

                // STEP 3: Save class
                entityClass.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllChildren});

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition

    }
}
