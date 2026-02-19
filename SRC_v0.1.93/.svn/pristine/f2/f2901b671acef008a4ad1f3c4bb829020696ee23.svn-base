using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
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
    public class BuildingMullionHeightMaxCondition : Condition, ITitledObject
    {
        #region Constants

        protected const string C_PROPNAME_MullionHeightMaxCondition = "BuildingMullionHeightMaxCondition.MullionHeightMaxCondition";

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
        public BuildingMullionHeightMaxCondition(CMFEnvironment environment, EntityInitArgs args = null)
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
        protected BuildingMullionHeightMaxCondition(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public NumericRange MullionHeightMaxCondition //Convenience wrapper
        {
            get { return GetSimplePropertyValue(C_PROPNAME_MullionHeightMaxCondition, new NumericRange()); }
            set { SetSimplePropertyValue(C_PROPNAME_MullionHeightMaxCondition, value, PropertySetArgs.SystemSpecifiedValue); }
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
            return this.MullionHeightMaxCondition.Contains(contextNative.TallestMullionHeight);


            //return this.MullionHeightMaxCondition.Contains(GetMaximumMullionHeight(contextNative));
        }


        public static double GetMaximumMullionHeight(Building building)
        {
            double maxHeight = double.MinValue;

            for (int i = 0; i < building.Frames.Count; i++)
            {
                var frame = building.Frames.GetValueAs<PortalFrame>(0);
                for (int m = 0; m < frame.Mullions.Count; m++)
                {
                    var mullion = frame.Mullions.GetValueAs<Mullion>(m);
                    maxHeight = Math.Max(maxHeight, mullion.Height);
                }
            }

            return maxHeight;
        }


        #endregion // Condition Implementation


        #region Implementation of ITitledObject

        protected override void DoFillConditionTitle(StringBuilder result)
        {
            base.DoFillConditionTitle(result);

            result.Append("Building's Tallest Mullion is ");
            var range = this.MullionHeightMaxCondition;

            result.Append(range.ToString());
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
                case C_PROPNAME_MullionHeightMaxCondition:
                    OnPropertyChanged("Title");
                    break;
            }
        }

        #endregion



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("DC3001D6-DBB8-4A08-A654-C056F3C77767");

            public static readonly Guid CMF_CLASSID = new Guid("8643A155-C153-457D-A10C-89472D837D57");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.WindCode.BuildingMullionHeightMaxCondition";

            public static readonly Guid PROPID_MullionHeightMaxCondition = new Guid("FA552CB1-4CFD-47B2-9A18-7B513197330B");
            public static readonly string PROPNAME_MullionHeightMaxCondition = C_PROPNAME_MullionHeightMaxCondition;


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new BuildingMullionHeightMaxCondition(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                new Property(environment)
                {
                    Id = PROPID_MullionHeightMaxCondition,
                    Domain = environment.Root,
                    Name = PROPNAME_MullionHeightMaxCondition,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                new Schema(environment)
                {
                    Id = CMF_SCHEMAID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    Title = "Building Tallest Mullion Height",
                    Description = "Matches a size range against the tallest mullion height in the building.",

                    PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_MullionHeightMaxCondition],
                        }
                }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var schema = environment.Schemata[CMF_SCHEMAID];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = Condition.EntityType.CMF_CLASSID,

                        Title = schema.Title,
                        Description = schema.Description,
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
                // STEP 1: Get references to dependencies
                // STEP 2: Registerproperty settings
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_MullionHeightMaxCondition,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Building Tallest Mullion Height",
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
                // STEP 2: Register property value settings
                    //ValueSettings.SetDefaultValueSettings(
                    //    PROPID_MullionHeightMaxCondition,
                    //    new EntityValueSettings(environment)
                    //    {
                    //        InitialState = ObjectInitState.New,
                    //        IsOptional = false,
                    //    }
                    //);

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition
    }
}
