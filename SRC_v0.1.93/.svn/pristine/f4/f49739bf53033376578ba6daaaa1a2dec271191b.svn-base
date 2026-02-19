using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.WindCode
{
    public sealed class BuildingKneeBraceSchedule : BuildingSpanAndHeightConditionalPart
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
        public BuildingKneeBraceSchedule(CMFEnvironment environment, EntityInitArgs args = null)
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
                    ? String.Concat("Knee braces (", this.Part.GetTitleOrName(), ") fitted")
                    : "Knee braces NOT fitted"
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

        public static bool TryGetSteelProfileBySpanAndHeight(IEnumerable<BuildingKneeBraceSchedule> items, double buildingWidth, double buildingHeight, CMFEnvironment environment, out ZSectionSteel result)
        {
            return TryGetPartBySpanAndHeight(items, buildingWidth, buildingHeight, out result, defaultResult:null, useClosestNonMatch:false);
        }

        public static ZSectionSteel GetSteelProfileBySpanAndHeight(IEnumerable<BuildingKneeBraceSchedule> items, double buildingWidth, double buildingHeight)
        {
            return GetPartBySpanAndHeight<ZSectionSteel, BuildingKneeBraceSchedule>(
                items,
                buildingWidth, buildingHeight,
                "Could not get knee brace profile for building width/height combination"
            );
        }

        #endregion // Static Helper Methods


        // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("0FDC2DA4-51FA-429B-9778-68C7E7D62BC5");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.BuildingKneeBraceSchedule";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingKneeBraceSchedule(environment, args);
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

                    Title = "Building Knee Brace Schedule",
                    Description = "Specifies whether knee braces are fitted to the joints between every column and rafter. Knee braces are fitted depending on width and/or height of building. By default, knee braces are NOT fitted, so buildings with widths/heights that are not covered by this list will NOT have knee braces added.",

                    EntityTypeClass = typeof(BuildingKneeBraceSchedule.EntityType),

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
                        Title = "Knee Brace Material",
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

