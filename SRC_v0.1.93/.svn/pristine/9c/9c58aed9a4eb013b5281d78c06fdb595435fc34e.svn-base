using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.CMF.Text;

namespace ForeSite.Designer.WindCode
{
    public sealed class AwningRakingBeamSchedule : AwningSpanConditionalPart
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
        public AwningRakingBeamSchedule(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region Public Properties

        public NumericRange BaySizeCondition //Convenience wrapper
        {
            get { return GetSimplePropertyValue(CMFSchema.BuildingBaySizeCondition.C_PROPNAME_BaySizeCondition, new NumericRange()); }
            set { SetSimplePropertyValue(CMFSchema.BuildingBaySizeCondition.C_PROPNAME_BaySizeCondition, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion



        #region Implementation of ITitledObject

        protected override void DoFillConditionTitle(StringBuilder result)
        {
            base.DoFillConditionTitle(result);

            var range = this.BaySizeCondition;
            if (!range.IsOpenRange)
            {
                if (result.Length > 0)
                    result.Append(" and ");

                result.Append("Two-Bay Span is ");
                result.Append(range.ToString());
            }
        }

        #endregion



        //public override string Title
        //{
        //    get
        //    {
        //        var result = new StringBuilder();

        //        var baseTitle = SpanConditionToString();
        //        if (!String.IsNullOrEmpty(baseTitle))
        //        {
        //            result.Append(baseTitle);
        //        }

        //        var range = this.BaySizeCondition;
        //        if (!range.IsOpenRange)
        //        {
        //            if (result.Length > 0)
        //                result.Append(" and ");

        //            result.Append("Two-Bay Span is ");
        //            result.Append(range.ToString());
        //        }

        //        var value = this.Part;
        //        if (value != null)
        //            result.AppendFormat(SummaryDisplayObjectFormatter.Instance, ", then use {0:DS}", value);
        //        else
        //            result.Append(", then use (NONE!)");

        //        return result.ToString();
        //    }
        //    set { base.Title = value; }
        //}


        #region Static Helper Methods

        public static bool TryGetSteelProfileBySpan(IEnumerable<AwningRakingBeamSchedule> items, double awningWidth, bool awningIsEnclosed, CMFEnvironment environment, out CSectionSteel result)
        {
            bool returnValue = TryGetPartBySpan(items, awningWidth, awningIsEnclosed, out result, null, useClosestNonMatch: true);
            if (result == null)
            {
                result = environment.GetEntityAs<CSectionSteel>(CSectionSteel.EntityType.ENTITYID_C10010);
            }

            return returnValue;
        }

        public static CSectionSteel GetSteelProfileBySpan(IEnumerable<AwningRakingBeamSchedule> items, double awningWidth, bool awningIsEnclosed)
        {
            return GetPartBySpan<CSectionSteel, AwningRakingBeamSchedule>(
                items,
                awningWidth,
                awningIsEnclosed,
                "Could not get awning raking beam size for specified awning width"
            );
        }

        #endregion // Static Helper Methods


        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("6868FB93-5A95-4E3C-87DC-BC6D33046750");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.AwningRakingBeamSchedule";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new AwningRakingBeamSchedule(environment, args);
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

                    BaseId = AwningSpanConditionalPart.EntityType.CMF_CLASSID,

                    Title = "Wind Code Awning Raking Beam Schedule",
                    Description = "A conditional list of awning raking beam sizes, depending on the width of the awning and the size of the two-bay span",
                    EntityTypeClass = typeof(EntityType),

                    SchemataList = new[]
                    {
                        environment.Schemata[CMFSchema.BuildingBaySizeCondition.CMF_SchemaId]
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
                        environment: environment,
                        entityClassId: CMF_CLASSID,
                        propertyId: CMFSchema.ConditionalPart.PROPID_Part,
                        settings: new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Raking Beam Size",
                            Description = "Steel type that will be used for raking beams in awnings that are between the specified range of widths",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }
                    );

                    SetClassPropertySettings(
                        environment: environment,
                        entityClassId: CMF_CLASSID,
                        propertyId: CMFSchema.BuildingBaySizeCondition.PROPID_BaySizeCondition,
                        settings: new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Two-Bay Size",
                            Description = "Specifies a range of values to be compared with the size of the two spanned (awning) bays for which a raking beam is being added.",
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
                    environment: environment,
                    entityClassId: CMF_CLASSID,
                    propertyId: CMFSchema.ConditionalPart.PROPID_Part,
                    settings: new EntityValueSettings(environment)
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
