using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.CMF.Text;
using Resolv.Extensions.System;

namespace ForeSite.Designer.WindCode
{
    public sealed class BuildingMullionSchedule : BuildingMullionHeightMaxCondition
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
        public BuildingMullionSchedule(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region Public Properties

        protected override void DoFillTitle(StringBuilder result)
        {
            DoFillConditionTitle(result);

            var value = this.Part;

            if (value != null)
                result.AppendFormat(SummaryDisplayObjectFormatter.Instance, ", then use {0:DS}", value);
            else
                result.Append(", then use (NONE!)");
        }

        #region Properties

        public Entity Part //Convenience wrapper   
        {
            get { return GetSimplePropertyValue(CMFSchema.ConditionalPart.PROPNAME_Part, (Entity)null); }
            set { SetSimplePropertyValue(CMFSchema.ConditionalPart.PROPNAME_Part, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion

        //protected override void DoFillConditionTitle(StringBuilder result)
        //{
        //    //base.DoFillConditionTitle(result);

        //    var range = this.SpanCondition;
        //    var value = this.Part;

        //    result.Append("If width is ");
        //    if (range.LowerBoundOperator != ComparisonOperator.NONE)
        //    {
        //        result.Append(range.LowerBound.ToString());
        //    }

        //    if (range.UpperBoundOperator != ComparisonOperator.NONE)
        //    {
        //        if (range.LowerBoundOperator != ComparisonOperator.NONE)
        //            result.Append(" and ");

        //        result.Append(range.UpperBound.ToString());
        //    }

        //    if (value != null)
        //        result.AppendFormat(SummaryDisplayObjectFormatter.Instance, ", then use {0:DS}", value);
        //    else
        //        result.Append(", then use (NONE!)");

        //}

        #endregion


        #region Static Helper Methods

        // TODO: This code an almost exact duplicate of code in BuildingSpanConditionalPart. Consider how to refactor using interfaces

        public static bool TryGetSteelProfileByMaxHeight(IEnumerable<BuildingMullionSchedule> items, double buildingMaxHeight, out CSectionSteel result, CSectionSteel defaultResult = null, bool useClosestNonMatch = false){
            double rangeDifference = double.MaxValue;
            result = defaultResult;

            foreach (var item in items)
            {
                if (item.MullionHeightMaxCondition.Contains(buildingMaxHeight))
                {
                    result = Converters.CastTo<CSectionSteel>(item.Part, ensureNonNull: false);
                    return true;
                }

                if (useClosestNonMatch)
                {
                    double thisRangeDifference = Math.Min(
                        Math.Abs(buildingMaxHeight - item.MullionHeightMaxCondition.LowerBound.ValueEffective(-1)),
                        Math.Abs(buildingMaxHeight - item.MullionHeightMaxCondition.UpperBound.ValueEffective(1))
                        );

                    if (thisRangeDifference < rangeDifference)
                    {
                        rangeDifference = thisRangeDifference;
                        result = Converters.CastTo<CSectionSteel>(item.Part, ensureNonNull: false);
                    }
                }
            }

            return false;
        }


        public static CSectionSteel GetSteelProfileByMaxHeight(IEnumerable<BuildingMullionSchedule> items, double buildingWidth, string indexOutOfRangeExceptionMessage = null)
        {
            CSectionSteel result;
            if (!TryGetSteelProfileByMaxHeight(items, buildingWidth, out result))
            {
                if (String.IsNullOrEmpty(indexOutOfRangeExceptionMessage))
                    indexOutOfRangeExceptionMessage = "Could not get mullion c-section profile for given maximum building mullion height";

                throw new IndexOutOfRangeException(indexOutOfRangeExceptionMessage);
            }

            return result;
        }

        #endregion // Static Helper Methods



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("6F862648-B394-42A8-97D9-05717029C175");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.BuildingMullionSchedule";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingMullionSchedule(environment, args);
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

                        BaseId = BuildingMullionHeightMaxCondition.EntityType.CMF_CLASSID,

                        Title = "Building Mullion Schedule",
                        Description = "A conditional list of mullion member sizes, depending on the height of the tallest mullion in the building",
                        EntityTypeClass = typeof(EntityType),

                        SchemataList = new Schema[]
                        {
                            environment.Schemata[CMFSchema.ConditionalPart.CMF_SchemaId]
                        }

                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Register class-specific property settings overrides
                    SetClassPropertySettings(
                        environment:    environment,
                        entityClassId:  CMF_CLASSID,
                        propertyId:     CMFSchema.ConditionalPart.PROPID_Part,
                        settings:       new SimplePropertySettings(environment)
                                        {
                                            InitialState = ObjectInitState.New,
                                            Title = "Mullion Size",
                                            Description = "Steel type that will be used for all mullions in the building",
                                            IsUserVisible = true,
                                            IsUserEditable = true,
                                            IsReadOnly = false,
                                            IsGroupSettable = false,
                                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                                            //DefaultValue = null,
                                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create / Save ValueSettings
                    ValueSettings.SetClassValueSettings(
                        environment:    environment,
                        entityClassId:  CMF_CLASSID,
                        propertyId:     CMFSchema.ConditionalPart.PROPID_Part,
                        settings:       new EntityValueSettings(environment)
                                        {
                                            InitialState = ObjectInitState.New,
                                            AllowedClassName = LinearMetal.EntityType.CMF_CLASSNAME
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
