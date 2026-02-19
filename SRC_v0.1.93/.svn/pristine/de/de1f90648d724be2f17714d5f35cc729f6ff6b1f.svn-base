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
    public class BuildingColumnProfileCondition : Condition, ITitledObject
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
        public BuildingColumnProfileCondition(CMFEnvironment environment, EntityInitArgs args = null)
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
        protected BuildingColumnProfileCondition(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public IList<LinearMetal> ProfileConditionList
        {
            set
            {
                SetCollectionPropertyValue(CMFSchema.LinearMetalProfileCondition.C_PROPNAME_ProfileCondition, value);
            }
        }

        public OrderedCollectionPropertyValue ProfileCondition //Convenience wrapper
        {
            get { return GetPropertyValue(CMFSchema.LinearMetalProfileCondition.C_PROPNAME_ProfileCondition) as OrderedCollectionPropertyValue; }
            set { SetPropertyValue(CMFSchema.LinearMetalProfileCondition.C_PROPNAME_ProfileCondition, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion


        #region Condition Implementation

        public override Type ContextType
        {
            get { return typeof(BuildingModel.Building); }
        }

        protected override bool DoEvaluate(object context, bool raiseExceptions)
        {
            var contextNative = Converters.CastTo<Building>(context, ensureNonNull: true);
            var contextProfile = contextNative.ColumnMaterial;

            if (contextProfile == null)
                return false;

            return this.ProfileCondition.GetValuesAs<LinearMetal>().Any(profile => Entity.EntityReferencesAreEqual(profile, contextProfile));
        }

        #endregion // Condition Implementation


        #region Implementation of ITitledObject

        protected override void DoFillConditionTitle(StringBuilder result)
        {
            base.DoFillConditionTitle(result);

            result.Append("Building Columns are: ");
            
            var parts = this.ProfileCondition;
            int partCount = 0;
            foreach (LinearMetal columnPart in parts.GetValuesAs<LinearMetal>())
            {
                if (partCount > 0)
                    result.Append(" or ");

                result.Append(columnPart.Title);
                partCount++;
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
                case CMFSchema.LinearMetalProfileCondition.C_PROPNAME_ProfileCondition:
                    OnPropertyChanged("Title");
                    break;
            }
        }

        #endregion




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("BE7AC465-648D-4298-A53E-09C639876F3A");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.WindCode.BuildingColumnProfileCondition";


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingColumnProfileCondition(environment, args);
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
                    var schema = environment.Schemata[CMFSchema.LinearMetalProfileCondition.CMF_SchemaId];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = Condition.EntityType.CMF_CLASSID,

                        Title = "Main Building Column Profile Condition",
                        Description = "Matches the rolled steel profile used for all (portal frame) columns throughout the building",
                        EntityTypeClass = typeof(BuildingColumnProfileCondition.EntityType),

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
