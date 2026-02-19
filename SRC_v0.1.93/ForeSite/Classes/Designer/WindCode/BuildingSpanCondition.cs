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
    public class BuildingSpanCondition : Condition, ITitledObject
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
        public BuildingSpanCondition(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected BuildingSpanCondition(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public NumericRange SpanCondition //Convenience wrapper
        {
            get { return GetSimplePropertyValue(CMFSchema.BuildingSpanCondition.C_PROPNAME_SpanCondition, new NumericRange()); }
            set { SetSimplePropertyValue(CMFSchema.BuildingSpanCondition.C_PROPNAME_SpanCondition, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion


        #region Condition Implementation

        public override Type ContextType
        {
            get { return typeof(ForeSite.Designer.BuildingModel.Building); }
        }

        protected override bool DoEvaluate(object context, bool raiseExceptions)
        {
            Building contextNative = Converters.CastTo<Building>(context, ensureNonNull: true);
            return this.SpanCondition.Contains(contextNative.Width);
        }

        #endregion // Condition Implementation


        #region Implementation of ITitledObject

        protected override void DoFillConditionTitle(StringBuilder result)
        {
            base.DoFillConditionTitle(result);

            result.Append("Building Span is ");
            var range = this.SpanCondition;

            result.Append(range.ToString());
        }

        #endregion



        #region CMF Events

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on inherited functionality
            base.OnEntityPropertyChanged(e);

            // STEP 2: RAISE PropertyChanged events for properties with CLR wrappers
            switch (e.Property.Name)
            {
                case CMFSchema.BuildingSpanCondition.C_PROPNAME_SpanCondition:
                    OnPropertyChanged("Title");
                    break;
            }
        }

        #endregion




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("AD0001D4-0F55-41FD-B5DC-E67FC9DE20F2");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.WindCode.BuildingSpanCondition";


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingSpanCondition(environment, args);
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
                    var schema = environment.Schemata[CMFSchema.BuildingSpanCondition.CMF_SchemaId];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = Condition.EntityType.CMF_CLASSID,

                        Title = schema.Title,
                        Description = schema.Description,
                        EntityTypeClass = typeof(EntityType),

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
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition



        #region Static Helper Methods

        public static bool TryGetConditionBySpan<TCondition>(IEnumerable<TCondition> items, double buildingWidth, out TCondition result, bool useClosestNonMatch = false)
                    where TCondition : BuildingSpanCondition
        {
            double rangeDifference = double.MaxValue;
            result = null;

            foreach (var item in items)
            {
                bool isExactMatch = false;
                bool isClosestNonMatch = false;

                if (item.SpanCondition.Contains(buildingWidth))
                {
                    isExactMatch = true;
                }
                else if (useClosestNonMatch)
                {
                    double thisRangeDifference = Math.Min(
                        Math.Abs(buildingWidth - item.SpanCondition.LowerBound.ValueEffective(-1)),
                        Math.Abs(buildingWidth - item.SpanCondition.UpperBound.ValueEffective(1))
                        );

                    if (thisRangeDifference < rangeDifference)
                    {
                        rangeDifference = thisRangeDifference;
                        isClosestNonMatch = true;
                    }
                }

                if (isExactMatch || isClosestNonMatch)
                {
                    result = item;

                    if (isExactMatch)
                    {
                        return true;
                    }
                    // Continue searching for valid value
                }
            }

            return false;
        }

        public static bool TryGetGetValueBySpan<TResult, TCondition>(IEnumerable<TCondition> items, double buildingWidth, string valuePropertyName, out TResult result, TResult defaultResult = default(TResult), bool useClosestNonMatch = false)
            where TCondition : BuildingSpanCondition
        {
            TCondition resultCondition;
            if (TryGetConditionBySpan(items, buildingWidth, out resultCondition, useClosestNonMatch ))
            {
                var resultObject = resultCondition.GetSimplePropertyValue(valuePropertyName).Value;
                result = (TResult)resultObject;
                return true;
            }

            result = defaultResult;
            return false;
        }


        public static TResult GetValueBySpan<TResult, TCondition>(IEnumerable<TCondition> items, double buildingWidth, string valuePropertyName, string indexOutOfRangeExceptionMessage = null)
            where TCondition : BuildingSpanCondition
        {
            TResult result;
            if (!TryGetGetValueBySpan(items, buildingWidth, valuePropertyName, out result))
            {
                if (String.IsNullOrEmpty(indexOutOfRangeExceptionMessage))
                    indexOutOfRangeExceptionMessage = "Could not get conditional value for given building width";

                throw new IndexOutOfRangeException(indexOutOfRangeExceptionMessage);
            }

            return result;
        }

        #endregion // Static Helper Methods

    }
}
