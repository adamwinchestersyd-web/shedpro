using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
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
    public sealed class BuildingBoredPierFootingSchedule : BuildingSpanCondition, IFootingSpecification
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
        public BuildingBoredPierFootingSchedule(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors


        #region Properties

        public double FootingDiameter
        {
            get { return GetSimplePropertyValue(CMFSchema.BoredPierFootingSpecification.C_PROPNAME_Diameter, 0); }
            set { SetSimplePropertyValue(CMFSchema.BoredPierFootingSpecification.C_PROPNAME_Diameter, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double FootingDepth
        {
            get { return GetSimplePropertyValue(CMFSchema.FootingSpecificationBaseProperties.C_PROPNAME_Depth, 0); }
            set { SetSimplePropertyValue(CMFSchema.FootingSpecificationBaseProperties.C_PROPNAME_Depth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double FootingWidth { get { return this.FootingDiameter; } }
        public double FootingLength { get { return this.FootingDiameter; } }

        public FootingShape FootingShape
        {
            get { return FootingShape.CylinderFooting; }
        }

        #endregion



        #region Implementation of ITitledObject

        protected override void DoFillConditionTitle(StringBuilder result)
        {
            base.DoFillConditionTitle(result);

            result.Append(" -> Bored Pier Footing, Depth:");
            result.Append(this.FootingDepth.ToString(CultureInfo.CurrentUICulture));
            result.Append(" x Diameter:");
            result.Append(this.FootingDiameter.ToString(CultureInfo.CurrentUICulture));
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
                    case CMFSchema.LateralBracingSpecification.C_PROPNAME_Count:
                        OnPropertyChanged("Title");
                        break;
                }
        }

        #endregion




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("D1AED518-C6AA-4AC7-BDA2-4BE9F9895285");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.BoredPierFootingSchedule";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingBoredPierFootingSchedule(environment, args);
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

                    Title = "Building Rafter Lateral Bracing Schedule",
                    Description = "Specifies the number of lateral braces fitted to each rafter in the building. Dependent upon the building height (to the eave).",

                    EntityTypeClass = typeof(EntityType),

                    SchemataList = new[]
                    {
                        environment.Schemata[CMFSchema.BoredPierFootingSpecification.CMF_SchemaId],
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
