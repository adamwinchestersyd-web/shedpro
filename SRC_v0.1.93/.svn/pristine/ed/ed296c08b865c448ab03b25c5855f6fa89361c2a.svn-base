using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.MaterialList.PartUsageQuantities
{
    public sealed class BuildingVolumeQuantity : PartUsageQuantity
    {
        internal const string C_CLASS_TITLE = "Building Volume";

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
        public BuildingVolumeQuantity(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region Properties
        #endregion




        #region Implementation of ITitledObject

        protected override string DoGetTitle()
        {
            return C_CLASS_TITLE;
        }

        #endregion


        public override Type ContextType
        {
            get { return typeof(Building); }
        }

        protected override double DoEvaluate(object context)
        {
            var building = Converters.CastTo<Building>(context, ensureNonNull: true);
            return building.MainBuildingVolumeCubicMeters;
        }



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            //public static readonly Guid CMF_SCHEMAID = new Guid("2004F263-E3A3-4D96-BF9D-9C09575B3938");

            public static readonly Guid CMF_CLASSID = new Guid("2F913F5A-B834-4D7F-B949-98A3965C585A");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.MaterialList.PartUsageQuantities.BuildingVolumeQuantity";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingVolumeQuantity(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                //new Property(environment)
                //{
                //    Id = PROPID_Multiplier,
                //    Domain = environment.Root,
                //    Name = PROPNAME_Multiplier,
                //    InitialState = ObjectInitState.New,

                //    Type = SimplePropertyType.Instance,
                //    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                //    StorageType = PropertyStorageType.CMFStorage,
                //}.Save();

                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                //// STEP 1: Get references to dependencies

                //// STEP 2: Create new objects
                //new Schema(environment)
                //{
                //    Id = CMF_SCHEMAID,
                //    Domain = environment.Root,
                //    Name = CMF_CLASSNAME,
                //    InitialState = ObjectInitState.New,

                //    Title = "Part Usage Quantity",
                //    Description = "Specifies a dynamic quantity for a part usage, based on some part of the building model (e.g. volume of building, length etc)",

                //    PropertiesList = new[] 
                //            {
                //                environment.Properties[PROPID_Multiplier],
                //            }
                //}.Save();


                //// RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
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

                    BaseId = PartUsageQuantity.EntityType.CMF_CLASSID,

                    Title = C_CLASS_TITLE,
                    Description = "",

                    EntityTypeClass = typeof(BuildingVolumeQuantity.EntityType),
                    IsAbstract = false,


                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                //PropertySettings.SetDefaultPropertySettings(
                //    PROPID_Multiplier,
                //    new SimplePropertySettings(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        Title = "Multiplier",
                //        Description = "Multiplies the dynamic quantity by the specified amount.",
                //        IsUserVisible = true,
                //        IsUserEditable = true,
                //        IsReadOnly = false,
                //        IsGroupSettable = true,
                //        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                //        //DefaultValue = null,
                //    }
                //);

                //// RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                //ValueSettings.SetDefaultValueSettings(
                //    PROPID_Multiplier,
                //    new NumericValueSettings(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        DefaultValueNative = 1.0
                //    }
                //);

                //// RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Implementation

    }
}
