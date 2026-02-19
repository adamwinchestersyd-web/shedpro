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
using Resolv.Extensions.System;

namespace ForeSite.Designer.WindCode
{
    public class BuildingSpanConditionalPart : BuildingSpanCondition, ITitledObject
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
        public BuildingSpanConditionalPart(CMFEnvironment environment, EntityInitArgs args = null)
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
        protected BuildingSpanConditionalPart(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null) 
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

            public static readonly Guid CMF_SCHEMAID = new Guid("85777CEC-592F-40DF-B2CD-245FF2A540E1");

            public static readonly Guid CMF_CLASSID = new Guid("5A687140-4386-4425-BC42-5003168D86AF");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.BuildingSpanConditionalPart";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingSpanConditionalPart(environment, args);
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

                        BaseId = BuildingSpanCondition.EntityType.CMF_CLASSID,

                        Title = "Building Span Conditional Part",
                        Description = "Represents a conditional inventory part that will be used if the building span is within a specified range",
                        EntityTypeClass = typeof(BuildingSpanConditionalPart.EntityType),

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

        public static bool TryGetPartBySpan<TResult, TConditionalPart>(IEnumerable<TConditionalPart> items, double buildingWidth, out TResult result, TResult defaultResult = null, bool useClosestNonMatch = false)
            where TConditionalPart : BuildingSpanConditionalPart
            where TResult : Part
        {
            return BuildingSpanCondition.TryGetGetValueBySpan(items, buildingWidth, CMFSchema.ConditionalPart.PROPNAME_Part, out result, defaultResult, useClosestNonMatch);


            double rangeDifference = double.MaxValue;
            result = defaultResult;

            //foreach (var item in items)
            //{
            //    if (item.SpanCondition.Contains(buildingWidth))
            //    {
            //        result = Converters.CastTo<TResult>(item.Part, ensureNonNull: false);
            //        return true;
            //    } 
                
            //    if (useClosestNonMatch)
            //    {
            //        double thisRangeDifference = Math.Min(
            //            Math.Abs(buildingWidth - item.SpanCondition.LowerBound.ValueEffective(-1)),
            //            Math.Abs(buildingWidth - item.SpanCondition.UpperBound.ValueEffective(1))
            //            );

            //        if (thisRangeDifference < rangeDifference)
            //        {
            //            rangeDifference = thisRangeDifference;
            //            result = Converters.CastTo<TResult>(item.Part, ensureNonNull: false);
            //        }
            //    }
            //}
            
            return false;
        }


        public static TResult GetPartBySpan<TResult, TConditionalPart>(IEnumerable<TConditionalPart> items, double buildingWidth, string indexOutOfRangeExceptionMessage = null)
            where TConditionalPart : BuildingSpanConditionalPart
            where TResult : Part
        {
            TResult result;
            if (!TryGetPartBySpan(items, buildingWidth, out result))
            {
                if (String.IsNullOrEmpty(indexOutOfRangeExceptionMessage))
                    indexOutOfRangeExceptionMessage = "Could not get conditional part for given building width";

                throw new IndexOutOfRangeException(indexOutOfRangeExceptionMessage);
            }

            return result;
        }

        #endregion // Static Helper Methods

    }
}
