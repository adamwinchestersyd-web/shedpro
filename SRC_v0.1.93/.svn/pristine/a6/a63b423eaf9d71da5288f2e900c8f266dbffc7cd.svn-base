using System;
using System.Linq;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Conditions;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel.Conditions
{
    public sealed class MetalFinishTypeCondition : EntityCondition
    {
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
        public MetalFinishTypeCondition(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors



        #region Overrides of Condition

        /// <summary>
        /// Gets the Type of the class that provides context for matching 
        /// this condition
        /// </summary>
        public override Type ContextType
        {
            get { return typeof(IMetalPartWithFinish); }
        }

        protected override bool DoEvaluate(object context, bool raiseExceptions)
        {
            var contextNative = Converters.CastTo<IMetalPartWithFinish>(context, ensureNonNull: true);

            var contextFinish = contextNative.Finish;
            if (contextFinish == null)
                return false;

            MetalFinishType contextFinishType = contextFinish.MetalFinishType;
            if (contextFinishType == null)
                return false;

            return this.Conditions.GetValuesAs<MetalFinishType>().Any(profile => Entity.EntityReferencesAreEqual(profile, contextFinishType));
        }

        #endregion



        #region Overrides of EntityCondition

        /// <summary>
        /// Gets the title of the condition field in the derived class (e.g. "opening Finish")
        /// </summary>
        /// <returns></returns>
        protected override string DoGetConditionFieldTitle()
        {
            return "Opening Finish Type";
        }

        #endregion



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("9A23942C-F2EE-4936-9EE0-E30E26FA6BA1");
            public static readonly string CMF_CLASSNAME = "ForeSite.BuildingModel.MetalFinishTypeCondition";


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new MetalFinishTypeCondition(environment, args);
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

                    BaseId = EntityCondition.EntityType.CMF_CLASSID,

                    Title = "Metal Finish Type Condition",
                    Description = "Specifies a condition that must be met by the target's finish type (e.g. \"is colorbond\")",
                    EntityTypeClass = typeof(EntityType),

                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                PropertySettings.SetClassPropertySettings(
                    environment,
                    CMF_CLASSID,
                    RSCMFConditionsSchemaV1.EntityConditionSchema.PROPID_Condition,
                    new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Metal Finish Type",
                        Description = "Specify broad categories of finish the part variation may have (e.g. Colorbond vs Zincalume)",

                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                ValueSettings.SetClassValueSettings(
                    environment,
                    CMF_CLASSID,
                    RSCMFConditionsSchemaV1.EntityConditionSchema.PROPID_Condition,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = MetalFinishType.EntityType.CMF_CLASSNAME
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition

    }
}
