using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.WindCode
{
    public class BuildingSpanAndHeightCondition : BuildingSpanCondition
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
        public BuildingSpanAndHeightCondition(CMFEnvironment environment, EntityInitArgs args = null)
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
        protected BuildingSpanAndHeightCondition(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public NumericRange HeightCondition //Convenience wrapper
        {
            get { return GetSimplePropertyValue(CMFSchema.BuildingHeightCondition.C_PROPNAME_HeightCondition, new NumericRange()); }
            set { SetSimplePropertyValue(CMFSchema.BuildingHeightCondition.C_PROPNAME_HeightCondition, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion



        #region Implementation of ITitledObject

        protected override void DoFillConditionTitle(StringBuilder result)
        {
            base.DoFillConditionTitle(result);

            var range = this.HeightCondition;
            if (!range.IsOpenRange)
            {
                if (result.Length > 0)
                    result.Append(" and ");

                result.Append("Building Height is ");
                result.Append(range.ToString());
            }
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
                    case CMFSchema.BuildingHeightCondition.C_PROPNAME_HeightCondition:
                        OnPropertyChanged("Title");
                        break;
                }
        }

        #endregion




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("A3F2DE99-623C-49A0-A10E-A741B90F49A1");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.BuildingSpanAndHeightCondition";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingSpanAndHeightCondition(environment, args);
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

                        BaseId = BuildingSpanCondition.EntityType.CMF_CLASSID,

                        Title = "Building Span and Height Condition",
                        Description = "Provides numeric ranges to be compared with the main building's overall width (span) and height.",
                        EntityTypeClass = typeof(BuildingSpanAndHeightCondition.EntityType),

                        SchemataList = new[]
                            {
                                environment.Schemata[CMFSchema.BuildingHeightCondition.CMF_SchemaId],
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

        public static bool TryGetConditionBySpanAndHeight<TCondition>(IEnumerable<TCondition> items, double buildingWidth, double buildingHeight, out TCondition result, bool useClosestNonMatch = false)
                    where TCondition : BuildingSpanAndHeightCondition
        {
            double rangeDifference = double.MaxValue;
            result = null;

            foreach (var item in items)
            {
                bool isExactMatch = false;
                bool isExactSpanMatch = false;
                bool isExactHeightMatch = false;
                bool isClosestNonMatch = false;

                isExactHeightMatch = item.HeightCondition.Contains(buildingHeight);
                isExactSpanMatch = item.SpanCondition.Contains(buildingWidth);

                if (isExactHeightMatch && isExactSpanMatch)
                {
                    isExactMatch = true;
                }
                else if (useClosestNonMatch)
                {
                    double thisSpanRangeDifference = isExactSpanMatch 
                        ?   0.0 
                        :   Math.Min(
                                Math.Abs(buildingWidth - item.SpanCondition.LowerBound.ValueEffective(-1)),
                                Math.Abs(buildingWidth - item.SpanCondition.UpperBound.ValueEffective(1))
                            );

                    double thisHeightRangeDifference = isExactHeightMatch
                        ? 0.0
                        : Math.Min(
                                Math.Abs(buildingHeight - item.HeightCondition.LowerBound.ValueEffective(-1)),
                                Math.Abs(buildingHeight - item.HeightCondition.UpperBound.ValueEffective(1))
                            );

                    double thisRangeDifference = Math.Sqrt(Math.Pow(thisSpanRangeDifference,2) + Math.Pow(thisHeightRangeDifference,2)) ;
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

        public static bool TryGetGetValueBySpanAndHeight<TResult, TCondition>(IEnumerable<TCondition> items, double buildingWidth, double buildingHeight, string valuePropertyName, out TResult result, TResult defaultResult = default(TResult), bool useClosestNonMatch = false)
            where TCondition : BuildingSpanAndHeightCondition
        {
            TCondition resultCondition;
            if (TryGetConditionBySpanAndHeight(items, buildingWidth, buildingHeight, out resultCondition, useClosestNonMatch))
            {
                var resultObject = resultCondition.GetSimplePropertyValue(valuePropertyName).Value;
                result = (TResult)resultObject;
                return true;
            }

            result = defaultResult;
            return false;
        }


        public static TResult GetValueBySpanAndHeight<TResult, TCondition>(IEnumerable<TCondition> items, double buildingWidth, double buildingHeight, string valuePropertyName, string indexOutOfRangeExceptionMessage = null)
            where TCondition : BuildingSpanAndHeightCondition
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
