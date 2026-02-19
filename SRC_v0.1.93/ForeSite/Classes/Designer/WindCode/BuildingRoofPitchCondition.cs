using System;
using System.Collections.Generic;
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
    public sealed class BuildingRoofPitchCondition : Condition
    {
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
        public BuildingRoofPitchCondition(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region Condition Implementation

        public override Type ContextType
        {
            get { return typeof(Building); }
        }

        protected override bool DoEvaluate(object context, bool raiseExceptions)
        {
            Building contextNative = Converters.CastTo<Building>(context, ensureNonNull: true);
            return this.RoofPitchCondition.Contains(contextNative.RoofPitchDegrees);
        }

        protected override void DoFillConditionTitle(StringBuilder result)
        {
            var roofPitch = this.RoofPitchCondition;

            if (!roofPitch.IsOpenRange)
            {
                base.DoFillConditionTitle(result);
                result.Append("Roof Pitch is ");
                result.Append(roofPitch.ToString());
            }
            else
            {
                result.Append("Any Roof Pitch");
            }
        }

        #endregion // Condition Implementation






        public NumericRange RoofPitchCondition
        {
            set { SetSimplePropertyValue(CMFSchema.BuildingRoofPitchCondition.PROPNAME_RoofPitchCondition, value, PropertySetArgs.SystemSpecifiedValue); }
            get { return this.GetSimplePropertyValue<NumericRange>(CMFSchema.BuildingRoofPitchCondition.PROPNAME_RoofPitchCondition, new NumericRange()); }
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on inherited functionality
                base.OnEntityPropertyChanged(e);

            // STEP 2: RAISE PropertyChanged events for properties with CLR wrappers
                switch (e.Property.Name)
                {
                    case CMFSchema.BuildingRoofPitchCondition.C_PROPNAME_RoofPitchCondition:
                        OnPropertyChanged("Title");
                        break;
                }
        }


        // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("C79ECE42-F48C-4521-950B-6DA5F5A69074");

            public static readonly Guid CMF_CLASSID = new Guid("90361C1F-172B-4194-BE0E-63C28B8DF55A");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.BuildingRoofPitchCondition";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingRoofPitchCondition(environment, args);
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
                    var schema = environment.Schemata[CMFSchema.BuildingRoofPitchCondition.CMF_SchemaId];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = Condition.EntityType.CMF_CLASSID,

                        SchemataList = new[]
                        {
                            environment.Schemata[CMFSchema.BuildingRoofPitchCondition.CMF_SchemaId]
                        },

                        Title = schema.Title,
                        Description = schema.Description,

                        EntityTypeClass = typeof(EntityType),

                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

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
        // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
    }
}
