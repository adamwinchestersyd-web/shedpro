using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.WindCode
{
    public sealed class BuildingPurlinAndGirtLateralBracingSchedule : BuildingSpanCondition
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
        public BuildingPurlinAndGirtLateralBracingSchedule(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors


        #region Properties

        public NumericRange BaySizeCondition //Convenience wrapper
        {
            get { return GetSimplePropertyValue(CMFSchema.BuildingBaySizeCondition.C_PROPNAME_BaySizeCondition, new NumericRange()); }
            set { SetSimplePropertyValue(CMFSchema.BuildingBaySizeCondition.C_PROPNAME_BaySizeCondition, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public int LateralBracingRatio
        {
            get { return GetSimplePropertyValue(CMFSchema.LateralBracingSpecification.C_PROPNAME_Count, 0); }
            set { SetSimplePropertyValue(CMFSchema.LateralBracingSpecification.C_PROPNAME_Count, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion


        protected override bool DoEvaluate(object context, bool raiseExceptions)
        {
            // STEP 1: Ensure span matches our condition
                if (!base.DoEvaluate(context, raiseExceptions))
                    return false;

            // STEP 2: Ensure bay size matches our condition
                Building contextNative = Converters.CastTo<Building>(context, ensureNonNull: true);
                return this.BaySizeCondition.Contains(contextNative.GetMaximumBaySize());
        }



        #region Implementation of ITitledObject

        protected override void DoFillConditionTitle(StringBuilder result)
        {
            base.DoFillConditionTitle(result);

            result.Append(" and Bay Size ");


            var baySize = this.BaySizeCondition;
            result.Append(baySize.ToString());

            result.Append(" -> ");

            int count = this.LateralBracingRatio;
            switch (count)
            {
                case 0:
                    result.Append("No lateral Bracing");
                    break;

                case 1:
                    result.Append("1 lateral brace per girt/purlin");
                    break;

                default:
                    result.Append("1 lateral brace per ");
                    result.Append(count.ToString(CultureInfo.CurrentUICulture));
                    result.Append(" girts/purlins");
                    break;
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
                case CMFSchema.BuildingBaySizeCondition.C_PROPNAME_BaySizeCondition:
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

            public static readonly Guid CMF_CLASSID = new Guid("2547B69C-0E6D-4AB9-ADF3-518220B33EBA");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.BuildingPurlinAndGirtLateralBracingSchedule";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingPurlinAndGirtLateralBracingSchedule(environment, args);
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

                    Title = "Building Purlin and Girt Lateral Bracing Schedule",
                    Description = "Specifies the proportion of girts/purlins that have lateral bracing applied, based on the building span (overall width) and the size of the largest bay(s) in the shed.",

                    EntityTypeClass = typeof(EntityType),

                    SchemataList = new[]
                                {
                                    environment.Schemata[CMFSchema.BuildingBaySizeCondition.CMF_SchemaId],
                                    environment.Schemata[CMFSchema.LateralBracingSpecification.CMF_SchemaId],
                                }
                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                SimplePropertySettings countPropertySettings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_CLASSID, CMFSchema.LateralBracingSpecification.PROPID_Count);
                countPropertySettings.Title = "Lateral Bracing Ratio";
                countPropertySettings.Description = "Specifies the ratio of girts/purlins that are lateral braced. For example, to apply lateral bracing to every girt/purlin, specify 1. To apply lateral bracing to every other girt/purlin (50% braced) then enter 2.";
                countPropertySettings.Save();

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
