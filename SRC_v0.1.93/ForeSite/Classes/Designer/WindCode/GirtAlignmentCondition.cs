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
using Resolv.CMF.Text;
using Resolv.Extensions.System;

namespace ForeSite.Designer.WindCode
{
    public class GirtAlignmentCondition : Condition, ITitledObject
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
        public GirtAlignmentCondition(CMFEnvironment environment, EntityInitArgs args = null)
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
        protected GirtAlignmentCondition(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public WallAlignment AlignmentCondition //Convenience wrapper
        {
            get { return GetSimplePropertyValue(CMFSchema.WallAlignmentCondition.C_PROPNAME_AlignmentCondition, WallAlignment.UNSPECIFIED); }
            set { SetSimplePropertyValue(CMFSchema.WallAlignmentCondition.C_PROPNAME_AlignmentCondition, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion


        #region Condition Implementation

        public override Type ContextType
        {
            get { return typeof(WallSpan); }
        }

        protected override bool DoEvaluate(object context, bool raiseExceptions)
        {
            //WallSpan contextNative = Converters.CastTo<WallSpan>(context, ensureNonNull: true);
            //WallAlignment contextAlignment = contextNative.ParentWallSpan != null ? contextNative.ParentWallSpan.WallAlignment : WallAlignment.UNSPECIFIED;
            WallAlignment contextAlignment = Converters.CastTo<WallSpan>(context, ensureNonNull: true).WallAlignment;

            if (contextAlignment != WallAlignment.Outside && contextAlignment != WallAlignment.Flush)
                return false;

            return this.AlignmentCondition == contextAlignment;
        }

        #endregion // Condition Implementation


        #region Implementation of ITitledObject

        protected override void DoFillConditionTitle(StringBuilder result)
        {
            base.DoFillConditionTitle(result);

            var alignmentValue = GetPropertyValue(CMFSchema.WallAlignmentCondition.C_PROPNAME_AlignmentCondition);


            //String.Format(SummaryDisplayObjectFormatter.Instance, "{0:DS}", alignmentValue);
            //var alignmentLabel = alignmentValue != null
            //                         ? alignmentValue.ToString(GetPropertyValuePolicy(alignmentValue.Property))
            //                         : "(UNKNOWN)";

            result.Append("Wall/Girt Alignment is ");
            result.AppendFormat(SummaryDisplayObjectFormatter.Instance, "{0:DS}", alignmentValue);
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
                case CMFSchema.WallAlignmentCondition.C_PROPNAME_AlignmentCondition:
                    OnPropertyChanged("Title");
                    break;
            }
        }

        #endregion





        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("E2D654A7-2E85-4C0C-99D3-E72AA63D8966");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.WindCode.GirtAlignmentCondition";


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new GirtAlignmentCondition(environment, args);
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
                    var schema = environment.Schemata[CMFSchema.WallAlignmentCondition.CMF_SchemaId];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Wall Girt Alignment Condition",
                        Description = "Specifies conditions for the alignment of the context's wall and girt(s).",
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
    }
}
