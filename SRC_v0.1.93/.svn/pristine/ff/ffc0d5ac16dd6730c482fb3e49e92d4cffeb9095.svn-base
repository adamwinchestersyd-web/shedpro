using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
    public sealed class BuildingColumnAndRafterSchedule : BuildingSpanConditionalPart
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
        public BuildingColumnAndRafterSchedule(CMFEnvironment environment, EntityInitArgs args = null)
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


        public CSectionSteel PartNative
        {
            get { return Converters.CastTo<CSectionSteel>(this.Part, ensureNonNull:false); }
            set { this.Part = value; }
        }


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

        public static bool TryGetSteelProfileBySpan(IEnumerable<BuildingColumnAndRafterSchedule> items, double buildingWidth, CMFEnvironment environment, out CSectionSteel result)
        {
            bool returnValue = TryGetPartBySpan(items, buildingWidth, out result, null, useClosestNonMatch: true);
            if (result == null)
            {
                result = environment.GetEntityAs<CSectionSteel>(CSectionSteel.EntityType.ENTITYID_C10010);
            }

            return returnValue;
        }

        public static CSectionSteel GetMaximumBaySizeBySpan(IEnumerable<BuildingColumnAndRafterSchedule> items, double buildingWidth)
        {
            return GetPartBySpan<CSectionSteel, BuildingColumnAndRafterSchedule>(
                items, 
                buildingWidth,
                "Could not get column or rafter size for specified building width"
            );
        }

        #endregion // Static Helper Methods




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("AB8944E9-3155-47A1-A8FD-25019A77A807");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.BuildingColumnAndRafterSchedule";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingColumnAndRafterSchedule(environment, args);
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

                        BaseId = BuildingSpanConditionalPart.EntityType.CMF_CLASSID,

                        Title = "Wind Code Rafter Schedule",
                        Description = "A conditional list of column (and optionally rafter) member sizes, depending on the overall width of the main building (excluding awnings)",
                        EntityTypeClass = typeof(EntityType),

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
                                            Title = "Column (and/or) Rafter Size",
                                            Description = "Steel type that will be used for columns (and/or) rafters for buildings between the specified range of widths",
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
                                            AllowedClassName = CSectionSteel.EntityType.CMF_ClassName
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
