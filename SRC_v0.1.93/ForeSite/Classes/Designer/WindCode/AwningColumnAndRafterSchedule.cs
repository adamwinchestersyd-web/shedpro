using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.CMF.Text;

namespace ForeSite.Designer.WindCode
{
    public sealed class AwningColumnAndRafterSchedule : AwningSpanConditionalPart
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
        public AwningColumnAndRafterSchedule(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region Public Properties


        #endregion


        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("72017351-4A31-4E14-8904-85BCF79D4DD8");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.AwningColumnAndRafterSchedule";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new AwningColumnAndRafterSchedule(environment, args);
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

                        Title = "Wind Code Awning Column and Rafter Schedule",
                        Description = "A conditional list of awning column and rafter member sizes, depending on the overall width of the awning",
                        EntityTypeClass = typeof(EntityType),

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
                            Title = "Column and Rafter Size",
                            Description = "Steel type that will be used for columns and rafters for awnings between the specified range of widths",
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


        #region Static Helper Methods

        public static bool TryGetSteelProfileBySpan(IEnumerable<AwningColumnAndRafterSchedule> items, double awningWidth, bool awningIsEnclosed, CMFEnvironment environment, out CSectionSteel result)
        {
            bool returnValue = TryGetPartBySpan(items, awningWidth, awningIsEnclosed, out result, null, useClosestNonMatch: true);
            if (result == null)
            {
                result = environment.GetEntityAs<CSectionSteel>(CSectionSteel.EntityType.ENTITYID_C10010);
            }

            return returnValue;
        }

        public static CSectionSteel GetSteelProfileBySpan(IEnumerable<AwningColumnAndRafterSchedule> items, double awningWidth, bool awningIsEnclosed)
        {
            return GetPartBySpan<CSectionSteel, AwningColumnAndRafterSchedule>(
                items,
                awningWidth,
                awningIsEnclosed,
                "Could not get awning column / rafter size for specified awning width"
            );
        }

        #endregion // Static Helper Methods

    }
}
