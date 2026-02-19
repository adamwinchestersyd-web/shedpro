using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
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
    public class AwningSpanCondition : Condition, ITitledObject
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
        public AwningSpanCondition(CMFEnvironment environment, EntityInitArgs args = null)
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
        protected AwningSpanCondition(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public NumericRange SpanCondition //Convenience wrapper
        {
            get { return GetSimplePropertyValue(CMFSchema.AwningSpanCondition.C_PROPNAME_SpanCondition, new NumericRange()); }
            set { SetSimplePropertyValue(CMFSchema.AwningSpanCondition.C_PROPNAME_SpanCondition, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public bool? AwningIsEnclosedCondition
        {
            get { return GetSimplePropertyValue(CMFSchema.AwningSpanCondition.C_PROPNAME_AwningIsEnclosedCondition, (bool?)null); }
            set { SetSimplePropertyValue(CMFSchema.AwningSpanCondition.C_PROPNAME_AwningIsEnclosedCondition, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion


        #region Implementation of ITitledObject

        protected override void DoFillConditionTitle(StringBuilder result)
        {
            base.DoFillConditionTitle(result);

            result.Append("Awning Span is ");
            var range = this.SpanCondition;

            result.Append(range.ToString());
        }

        #endregion


        #region Condition Implementation

        public override bool ContextIsValid(object context, bool raiseExceptions = false)
        {
            if (context is AwningFrame)
                return true;

            if (context is AwningSupport)
                return true;

            return base.ContextIsValid(context, raiseExceptions);
        }

        public override Type ContextType
        {
            get { return typeof(Awning); }
        }

        protected override bool DoEvaluate(object context, bool raiseExceptions)
        {
            Awning awning = null;

            // STEP 1: Attempt to get reference to awning
                AwningSupport awningSupport = context as AwningSupport;
                if (awningSupport != null)
                {
                    awning = awningSupport.ParentAwning;
                }

                if (awning == null)
                {
                    AwningFrame awningFrame = context as AwningFrame;
                    if (awningFrame != null)
                        awning = awningFrame.ParentAwning;
                }

                if (awning == null)
                {
                    awning = Converters.CastTo<Awning>(context, ensureNonNull: true);        
                }

            // STEP 2: If the awning is enclosed condition is supplied, check it
                bool? awningIsEnclosedCondition = this.AwningIsEnclosedCondition;
                if (awningIsEnclosedCondition != null && awning.Building != null && awningIsEnclosedCondition != awning.Building.ContainsEnclosedAwning)
                {
                    return false;
                }

            // STEP 3: Test span condition
            return this.SpanCondition.Contains(awning.Width);
        }


        #endregion // Condition Implementation


        #region CMF Events

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on inherited functionality
            base.OnEntityPropertyChanged(e);

            // STEP 2: RAISE PropertyChanged events for properties with CLR wrappers
            switch (e.Property.Name)
            {
                case CMFSchema.AwningSpanCondition.C_PROPNAME_SpanCondition:
                    OnPropertyChanged("Title");
                    break;
            }
        }

        #endregion



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("5E0E8EB3-ECA6-4678-AC75-1C2E6CF0B8C8");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.WindCode.AwningSpanCondition";


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new AwningSpanCondition(environment, args);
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
                    var schema = environment.Schemata[CMFSchema.AwningSpanCondition.CMF_SchemaId];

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

        public static bool TryGetConditionBySpan<TCondition>(IEnumerable<TCondition> items, double awningWidth, bool awningIsEnclosed, out TCondition result, bool useClosestNonMatch = false)
                    where TCondition : AwningSpanCondition
        {
            // TODO: Consider ways to refactor this into shared library. It is identical to same method in BuildingSpanConditionalPart
            double rangeDifference = double.MaxValue;
            result = null;

            foreach (TCondition item in items)
            {
                bool isExactMatch = false;
                bool isClosestNonMatch = false;


                if (item.AwningIsEnclosedCondition != null && item.AwningIsEnclosedCondition.Value != awningIsEnclosed)
                {
                    // Definite non-match
                    continue;
                }


                if (item.SpanCondition.Contains(awningWidth))
                {
                    isExactMatch = true;
                }
                else if (useClosestNonMatch)
                {
                    double thisRangeDifference = Math.Min(
                        Math.Abs(awningWidth - item.SpanCondition.LowerBound.ValueEffective(-1)),
                        Math.Abs(awningWidth - item.SpanCondition.UpperBound.ValueEffective(1))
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

        public static bool TryGetGetValueBySpan<TResult, TCondition>(IEnumerable<TCondition> items, double awningWidth, bool awningIsEnclosed, string valuePropertyName, out TResult result, TResult defaultResult = default(TResult), bool useClosestNonMatch = false)
            where TCondition : AwningSpanCondition
        {
            TCondition resultCondition;
            if (TryGetConditionBySpan(items, awningWidth, awningIsEnclosed, out resultCondition, useClosestNonMatch))
            {
                var resultObject = resultCondition.GetSimplePropertyValue(valuePropertyName).Value;
                result = (TResult)resultObject;
                return true;
            }

            result = defaultResult;
            return false;
        }


        public static TResult GetValueBySpan<TResult, TCondition>(IEnumerable<TCondition> items, double awningWidth, bool awningIsEnclosed, string valuePropertyName, string indexOutOfRangeExceptionMessage = null)
            where TCondition : AwningSpanCondition
        {
            TResult result;
            if (!TryGetGetValueBySpan(items, awningWidth, awningIsEnclosed, valuePropertyName, out result))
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
