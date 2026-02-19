using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Conditions;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel.Conditions
{
    public sealed class OpeningPartIncludedCondition : BooleanCondition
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
        public OpeningPartIncludedCondition(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, OpeningPartIncludedCondition.EntityType.CMF_CLASSNAME, args)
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
            get { return typeof(Opening); }
        }

        protected override bool DoEvaluate(object context, bool raiseExceptions)
        {
            var contextNative = Converters.CastTo<Opening>(context, ensureNonNull: true);
            return this.ConditionMatches(contextNative.IncludeOpeningInPartsList);
        }

        #endregion



        #region Overrides of NumericCondition

        /// <summary>
        /// Gets the title of the condition field in the derived class (e.g. "opening width")
        /// </summary>
        /// <returns></returns>
        protected override string DoGetConditionFieldTitle()
        {
            return "Opening Part(s) Included";
        }

        #endregion



        #region Entity Type Definition

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("8EEA8B7C-3AF7-48E7-8BB9-3F599F95C467");
            public static readonly string CMF_CLASSNAME = "ForeSite.BuildingModel.OpeningPartIncludedCondition";


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new OpeningPartIncludedCondition(environment, args);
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

                    BaseId = BooleanCondition.EntityType.CMF_CLASSID,

                    Title = "Opening Part(s) Are Included Condition",
                    Description = "Matches whether or not opening part(s) (e.g. door or window) are included in the shed parts list (false indicates that the customer will supply their own)",
                    EntityTypeClass = typeof(OpeningPartIncludedCondition.EntityType),

                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                var settings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_CLASSID, RSCMFConditionsSchemaV1.BooleanConditionSchema.PROPID_Condition);
                settings.Title = "Opening Part(s) Included";
                settings.Description = "True indicates that the part(s) (e.g. door and lockset, or window) will be supplied with the shed. False indicates that parts will not be included. Null matches either scenario.";
                settings.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren });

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
