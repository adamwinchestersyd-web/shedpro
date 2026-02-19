using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.CMF.Text;
using Resolv.Extensions.System;

namespace ForeSite.Designer.WindCode
{
    public class AwningSpanConditionalPart : AwningSpanCondition, ITitledObject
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
        public AwningSpanConditionalPart(CMFEnvironment environment, EntityInitArgs args = null)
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
        protected AwningSpanConditionalPart(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public Entity Part //Convenience wrapper   
        {
            get { return GetSimplePropertyValue(CMFSchema.ConditionalPart.PROPNAME_Part, (Entity)null); }
            set { SetSimplePropertyValue(CMFSchema.ConditionalPart.PROPNAME_Part, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion



        #region Implementation of ITitledObject

        protected override void DoFillTitle(StringBuilder result)
        {
            DoFillConditionTitle(result);

            result.Append(" -> ");

            var part = this.Part;
            result.Append(
                (part != null)
                    ? part.GetTitleOrName()
                    : "(NONE)"
                );
        }

        #endregion



        //#region Implementation of ITitledObject

        //protected string SpanConditionToString()
        //{
        //    var result = new StringBuilder();

        //    var baseTitle = base.Title;
        //    if (!String.IsNullOrEmpty(baseTitle))
        //    {
        //        result.Append("Awning Width ");
        //        result.Append(base.Title);
        //    }

        //    return result.ToString();
        //}

        //public override string Title
        //{
        //    get
        //    {
        //        var range = this.SpanCondition;
        //        var value = this.Part;

        //        var result = new StringBuilder("If awning width is ");
        //        if (range.LowerBoundOperator != ComparisonOperator.NONE)
        //        {
        //            result.Append(range.LowerBound.ToString());
        //        }

        //        if (range.UpperBoundOperator != ComparisonOperator.NONE)
        //        {
        //            if (range.LowerBoundOperator != ComparisonOperator.NONE)
        //                result.Append(" and ");

        //            result.Append(range.UpperBound.ToString());
        //        }

        //        if (value != null)
        //            result.AppendFormat(SummaryDisplayObjectFormatter.Instance, ", then use {0:DS}", value);
        //        else
        //            result.Append(", then use (NONE!)");

        //        return result.ToString();
        //    }
        //    set
        //    {
        //        base.Title = value;
        //    }
        //}

        //#endregion



        #region CMF Events

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on inherited functionality
            base.OnEntityPropertyChanged(e);

            // STEP 2: RAISE PropertyChanged events for properties with CLR wrappers
            switch (e.Property.Name)
            {
                case CMFSchema.ConditionalPart.C_PROPNAME_Part:
                    OnPropertyChanged("Title");
                    break;
            }
        }

        #endregion




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("044D23B2-F67D-4F3A-B02A-C1FB0757741D");

            public static readonly Guid CMF_CLASSID = new Guid("CBADB8D5-936F-4BA0-8488-56686D1ABC1A");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.AwningSpanConditionalPart";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new AwningSpanConditionalPart(environment, args);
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
                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    BaseId = AwningSpanCondition.EntityType.CMF_CLASSID,

                    Title = "Awning Span Conditional Part",
                    Description = "Represents a conditional inventory part that will be used if the building span is within a specified range",
                    EntityTypeClass = typeof(AwningSpanConditionalPart.EntityType),

                    SchemataList = new[]
                        {
                            environment.Schemata[CMFSchema.ConditionalPart.CMF_SchemaId],
                        }
                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                // Override default property settings


                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects




                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition






        #region Static Helper Methods

        public static bool TryGetPartBySpan<TResult, TConditionalPart>(IEnumerable<TConditionalPart> items, double awningWidth, bool awningIsEnclosed, out TResult result, TResult defaultResult = null, bool useClosestNonMatch = false)
            where TConditionalPart : AwningSpanConditionalPart
            where TResult : Part
        {
            return TryGetGetValueBySpan(items, awningWidth, awningIsEnclosed, CMFSchema.ConditionalPart.PROPNAME_Part, out result, defaultResult, useClosestNonMatch);
        }


        public static TResult GetPartBySpan<TResult, TConditionalPart>(IEnumerable<TConditionalPart> items, double awningWidth, bool awningIsEnclosed, string indexOutOfRangeExceptionMessage = null)
            where TConditionalPart : AwningSpanConditionalPart
            where TResult : Part
        {
            TResult result;
            if (!TryGetPartBySpan(items, awningWidth, awningIsEnclosed, out result))
            {
                if (String.IsNullOrEmpty(indexOutOfRangeExceptionMessage))
                    indexOutOfRangeExceptionMessage = "Could not get conditional part for given awning width";

                throw new IndexOutOfRangeException(indexOutOfRangeExceptionMessage);
            }

            return result;
        }

        #endregion // Static Helper Methods


    }
}
