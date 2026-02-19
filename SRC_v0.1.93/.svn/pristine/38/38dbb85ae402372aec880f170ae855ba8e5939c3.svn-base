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
using Resolv.Extensions.System;

namespace ForeSite.Designer.WindCode
{
    public sealed class BuildingBaySizeMaxSchedule : BuildingSpanCondition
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
        public BuildingBaySizeMaxSchedule(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors


        #region Properties

        public double Value //Convenience wrapper   
        {
            get { return GetSimplePropertyValue(CMFSchema.ConditionalFloat.PROPNAME_Value, 0.0); }
            set { SetSimplePropertyValue(CMFSchema.ConditionalFloat.PROPNAME_Value, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion



        #region Implementation of ITitledObject

        protected override void DoFillConditionTitle(StringBuilder result)
        {
            base.DoFillConditionTitle(result);

            result.Append(" -> Max Bay Size = ");

            var value = this.Value;
            result.Append(value.ToString("#"));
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
                case CMFSchema.ConditionalFloat.C_PROPNAME_Value:
                    OnPropertyChanged("Title");
                    break;
            }
        }

        #endregion




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("4B415EAB-79E1-4D96-9D7D-47F79AA400C0");

            public static readonly Guid CMF_CLASSID = new Guid("3DFA4EFD-0521-440D-91B8-AA4E6228CA00");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.BuildingBaySizeMaxSchedule";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingBaySizeMaxSchedule(environment, args);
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

                    Title = "Building Bay Size Schedule",
                    Description = "Represents a conditional maximum bay size that will be applied based on the span of the building (overall width of the main building, excluding awnings).",
                    EntityTypeClass = typeof(EntityType),

                    SchemataList = new[]
                        {
                            environment.Schemata[CMFSchema.ConditionalFloat.CMF_SchemaId],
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
                    SetClassPropertySettings(
                        environment,
                        CMF_CLASSID,
                        CMFSchema.ConditionalFloat.PROPID_Value,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Maximum Bay Size",
                            Description = "Maximum bay size for buildings in the specified wind range. Value is in Millimetres",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                        }
                    );

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    ValueSettings.SetClassValueSettings(
                        environment,
                        CMF_CLASSID,
                        CMFSchema.ConditionalFloat.PROPID_Value,
                        new NumericValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 8000.0)
                        }
                    );


                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition


        #region Static Helper Methods

        public static bool TryGetMaximumBaySizeBySpan(IEnumerable<BuildingBaySizeMaxSchedule> items, double buildingWidth, out double result)
        {
            return TryGetGetValueBySpan(items, buildingWidth, CMFSchema.ConditionalFloat.PROPNAME_Value, out result, 4000.0, useClosestNonMatch: true);
        }

        public static double GetMaximumBaySizeBySpan(IEnumerable<BuildingBaySizeMaxSchedule> items, double buildingWidth)
        {
            return GetValueBySpan<double, BuildingBaySizeMaxSchedule>(
                items, buildingWidth,
                CMFSchema.ConditionalFloat.PROPNAME_Value, 
                "Could not get maximum bay size for specified building width"
            );
        }

        #endregion // Static Helper Methods
    }
}
