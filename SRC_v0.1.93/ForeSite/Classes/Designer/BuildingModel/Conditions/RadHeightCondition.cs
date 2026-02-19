using System;
using System.Linq;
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
    public sealed class RadHeightCondition : NumericCondition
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
        public RadHeightCondition(CMFEnvironment environment, EntityInitArgs args = null)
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
            get { return typeof(RAD); }
        }

        protected override bool DoEvaluate(object context, bool raiseExceptions)
        {
            var contextNative = Converters.CastTo<RAD>(context, ensureNonNull: true);
            var radDefinition = contextNative.RadDefinitionEffective;

            if (radDefinition == null)
                return false;

            var contextHeight = radDefinition.OpeningHeightToDoorHeight(contextNative.Height);
            return (this.ConditionList.Any(condition => condition.Contains(contextHeight)));
        }

        #endregion



        #region Overrides of NumericCondition

        /// <summary>
        /// Gets the title of the condition field in the derived class (e.g. "opening width")
        /// </summary>
        /// <returns></returns>
        protected override string DoGetConditionFieldTitle()
        {
            return "Door Curtain Height";
        }

        #endregion



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("5D73BE8E-075E-4462-AC59-18E3C5F35A59");
            public static readonly string CMF_CLASSNAME = "ForeSite.BuildingModel.OpeningHeightCondition";


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new RadHeightCondition(environment, args);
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

                    Title = "Roller Door Height Condition",
                    Description = "Specifies a condition that must be met by the target door's curtain height.",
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
                    RSCMFConditionsSchemaV1.NumericConditionSchema.PROPID_Condition,
                    new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Door Curtain Height",
                        Description = "Specify a range, or ranges of values that the door's curtain height must fall within",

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
                    RSCMFConditionsSchemaV1.NumericConditionSchema.PROPID_Condition,
                    new NumericRangeValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        LowerBoundAllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.NONE, 0),
                        UpperBoundAllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.NONE, 0),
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
