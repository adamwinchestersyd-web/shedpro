using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.WindCode
{
    public sealed class BuildingApexTieSchedule : BuildingSpanAndHeightConditionalPart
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
        public BuildingApexTieSchedule(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        protected override void DoFillTitle(StringBuilder result)
        {
            DoFillConditionTitle(result);

            result.Append(" -> ");
            result.Append(
                (this.Part != null)
                    ? String.Concat("Apex ties (", this.Part.GetTitleOrName(), ") fitted")
                    : "Apex ties NOT fitted"
            );
        }

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on inherited functionality
                base.OnEntityPropertyChanged(e);

            // STEP 2: RAISE PropertyChanged events for properties with CLR wrappers
                switch (e.Property.Name)
                {
                    case CMFSchema.ConditionalBoolean.C_PROPNAME_Value:
                        OnPropertyChanged("Title");
                        break;
                }
        }


        #region Static Helper Methods

        public static bool TryGetSteelProfileBySpanAndHeight(IEnumerable<BuildingApexTieSchedule> items, double buildingWidth, double buildingHeight, CMFEnvironment environment, out ZSectionSteel result)
        {
            return TryGetPartBySpanAndHeight(items, buildingWidth, buildingHeight, out result);
        }

        public static ZSectionSteel GetSteelProfileBySpanAndHeight(IEnumerable<BuildingApexTieSchedule> items, double buildingWidth, double buildingHeight)
        {
            return GetPartBySpanAndHeight<ZSectionSteel, BuildingApexTieSchedule>(
                items,
                buildingWidth, buildingHeight,
                "Could not get apex tie profile for building width/height combination"
            );
        }

        #endregion // Static Helper Methods


        // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("EB2E59E6-895B-4C39-A758-519B41909F3B");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.BuildingApexTieSchedule";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingApexTieSchedule(environment, args);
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

                        BaseId = BuildingSpanAndHeightConditionalPart.EntityType.CMF_CLASSID,


                        Title = "Building Apex Tie Schedule",
                        Description = "Specifies whether apex ties are fitted to every portal frame, depending on width and/or height of building. By default, apex ties are NOT fitted, so buildings with widths/heights that are not covered by this list will NOT have apex ties added.",

                        EntityTypeClass = typeof(BuildingApexTieSchedule.EntityType),

                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Register class-specific property settings overrides
                    SetClassPropertySettings(
                        environment,
                        CMF_CLASSID,
                        CMFSchema.ConditionalPart.PROPID_Part,
                        new SimplePropertySettings(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Title = "Apex Tie Material",
                                Description = "",
                                IsUserVisible = true,
                                IsUserEditable = true,
                                IsReadOnly = false,
                                IsGroupSettable = true,
                            }
                        );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Register class-specific value settings overrides
                ValueSettings.SetClassValueSettings(
                    environment,
                    CMF_CLASSID,
                    CMFSchema.ConditionalPart.PROPID_Part,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AllowedClassName = LinearMetal.EntityType.CMF_CLASSNAME
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition
        // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
    }
}

