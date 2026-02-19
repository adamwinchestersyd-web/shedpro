using System;
using System.Collections.Generic;
using System.Text;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;

namespace Resolv.CMF.Entities.Conditions
{
    public abstract class NumericCondition : Condition
    {
        #region Constants

        #endregion


        #region Constructors

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected NumericCondition(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public OrderedCollectionPropertyValue Conditions //Convenience wrapper
        {
            get { return (OrderedCollectionPropertyValue)GetPropertyValue(RSCMFConditionsSchemaV1.NumericConditionSchema.C_PROPNAME_Condition); }
            set { SetPropertyValue(RSCMFConditionsSchemaV1.NumericConditionSchema.C_PROPNAME_Condition, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public NumericRange[] ConditionList
        {
            get { return this.Conditions.ToArray<NumericRange>(); }
            set
            {
                this.Conditions.Clear(PropertySetArgs.SystemSpecifiedValue);

                if (value == null)
                    return;

                foreach (var item in value)
                {
                    this.Conditions.AppendValue(item, PropertySetArgs.SystemSpecifiedValue);
                }
            }
        }

        public NumericRange Condition
        {
            get { return this.Conditions.GetValueAs<NumericRange>(0); }
            set
            {
                this.Conditions.Clear(PropertySetArgs.SystemSpecifiedValue);
                this.Conditions.AppendValue(value, PropertySetArgs.SystemSpecifiedValue);
            }
        }

        /// <summary>
        /// Native implementation of condition matching
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool ConditionMatches(double value)
        {
            if (this.Conditions != null)
            {
                foreach (var item in this.Conditions.GetValuesAs<NumericRange>())
                {
                    if (item.Contains(value))
                        return true;
                }
            }

            return false;
        }

        #endregion


        #region Implementation of ITitledObject

        /// <summary>
        /// Gets the title of the condition field in the derived class (e.g. "opening width")
        /// </summary>
        /// <returns></returns>
        protected abstract string DoGetConditionFieldTitle();

        /// <summary>
        /// Builds a string representation of the condition
        /// </summary>
        /// <param name="result"></param>
        protected override void DoFillConditionTitle(StringBuilder result)
        {
            base.DoFillConditionTitle(result);

            result.Append(this.DoGetConditionFieldTitle());

            result.Append(" is ");

            var range = this.Conditions;
            result.Append(range.ToString());
        }

        #endregion


        #region Condition Implementation

        // Implement in concrete class(es)
        //public override Type ContextClass
        //{
        //    get { return typeof(ForeSite.Designer.BuildingModel.Building); }
        //}

        #endregion // Condition Implementation


        #region CMF Events

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on inherited functionality
            base.OnEntityPropertyChanged(e);

            // STEP 2: RAISE PropertyChanged events for properties with CLR wrappers
            switch (e.Property.Name)
            {
                case RSCMFConditionsSchemaV1.NumericConditionSchema.C_PROPNAME_Condition:
                    OnPropertyChanged("Title");
                    break;
            }
        }

        #endregion



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("F5B0461F-2D15-40B6-B178-AB11433754C6");
            public static readonly string CMF_CLASSNAME = "CMF.NumericCondition";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                throw new Exception("Cannot create instance of abstract entity class");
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
                    var schema = environment.Schemata[RSCMFConditionsSchemaV1.NumericConditionSchema.CMF_SchemaId];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = Entities.Conditions.Condition.EntityType.CMF_CLASSID,

                        Title = schema.Title,
                        Description = schema.Description,
                        EntityTypeClass = typeof(EntityType),
                        IsAbstract = true,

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

        public static bool TryGetConditionByValue<TCondition>(IEnumerable<TCondition> items, double value, out TCondition result, bool useClosestNonMatch = false)
                    where TCondition : NumericCondition
        {
            double rangeDifference = double.MaxValue;
            result = null;

            foreach (var item in items)
            {
                bool isExactMatch = false;
                bool isClosestNonMatch = false;

                if (item.Condition.Contains(value))
                {
                    isExactMatch = true;
                }
                else if (useClosestNonMatch)
                {
                    double thisRangeDifference = Math.Min(
                        Math.Abs(value - item.Condition.LowerBound.ValueEffective(-1)),
                        Math.Abs(value - item.Condition.UpperBound.ValueEffective(1))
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

        public static bool TryGetConditionPropertyValueByValue<TResult, TCondition>(IEnumerable<TCondition> items, double value, string valuePropertyName, out TResult result, TResult defaultResult = default(TResult), bool useClosestNonMatch = false)
            where TCondition : NumericCondition
        {
            TCondition resultCondition;
            if (TryGetConditionByValue(items, value, out resultCondition, useClosestNonMatch))
            {
                var resultObject = resultCondition.GetSimplePropertyValue(valuePropertyName).Value;
                result = (TResult)resultObject;
                return true;
            }

            result = defaultResult;
            return false;
        }


        public static TResult GetConditionPropertyValueByValue<TResult, TCondition>(IEnumerable<TCondition> items, double value, string valuePropertyName, string indexOutOfRangeExceptionMessage = null)
            where TCondition : NumericCondition
        {
            TResult result;
            if (!TryGetConditionPropertyValueByValue(items, value, valuePropertyName, out result))
            {
                if (String.IsNullOrEmpty(indexOutOfRangeExceptionMessage))
                    indexOutOfRangeExceptionMessage = String.Format("Could not get conditional value for given criteria ({0})", value);

                throw new IndexOutOfRangeException(indexOutOfRangeExceptionMessage);
            }

            return result;
        }

        #endregion // Static Helper Methods
    }
}
