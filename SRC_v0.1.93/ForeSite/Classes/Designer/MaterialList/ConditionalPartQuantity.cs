using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.MaterialList.PartUsageQuantities;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Conditions;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.MaterialList
{
    public class ConditionalPartQuantity : PartQuantity
    {
        private const string PROPNAME_Condition = "ConditionalPartQuantity.Condition";
        private const string PROPNAME_QuantityExpression = "ConditionalPartQuantity.QuantityExpression";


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
        public ConditionalPartQuantity(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId"></param>
        /// <param name="defaultClassName"></param>
        /// <param name="args"></param>
        protected ConditionalPartQuantity(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        protected string GetDynamicQuantityTitle(IPartDefinition part)
        {
            string partTitle = GetTitleOrName(part as Entity, "(No Part Selected)");
            
            
            string quantityTitle = GetQuantityFormatted(
                part: part, 
                quantity: (this.QuantityEffective != null) ? this.QuantityEffective.Value : 0.0, 
                format: "L"
            );

            return String.Concat(partTitle, " x ", quantityTitle);
        }


        public override string Title
        {
            get
            {
                string baseTitle;

                if (this.QuantityExpression == null)
                {
                    baseTitle = base.Title;
                }
                else
                {
                    string partTitle = GetTitleOrName(this.Part, "(No Part Selected)");
                    string quantityTitle = GetTitleOrName(this.QuantityExpression, "(ERR: No Expression Selected)");
                    baseTitle = String.Concat(partTitle, " x [", quantityTitle, " ", GetQuantitySuffix(this.Part, "S"), "]");
                }

                StringBuilder result = new StringBuilder(baseTitle);

                result.Append(" ");

                if (this.Condition != null && this.Condition.Count > 0)
                {
                    result.Append("(");
                    int count = 0;
                    foreach (var item in this.Condition.GetValuesAs<Condition>())
                    {
                        if (count > 0)
                            result.Append(") and (");

                        result.Append(item.Title);
                        count++;
                    }

                    result.Append(")");
                }
                else
                {
                    result.Append("(always)");
                }

                return result.ToString();
            }
            set
            {
                base.Title = value;
            }
        }

        public IList<Condition> ConditionList
        {
            set
            {
                SetCollectionPropertyValue(PROPNAME_Condition, value);
            }
        }

        public OrderedChildEntityPropertyValue Condition
        {
            set { SetPropertyValue(GetProperty(PROPNAME_Condition), value, PropertySetArgs.SystemSpecifiedValue); }
            get { return this.GetPropertyValue<OrderedChildEntityPropertyValue>(PROPNAME_Condition, loadUnloaded: true, resolveInheritedValues: true); }
        }

        public PartUsageQuantity QuantityExpression
        {
            set { SetSimplePropertyValue(PROPNAME_QuantityExpression, value, PropertySetArgs.SystemSpecifiedValue); }
            get { return GetSimplePropertyValue(PROPNAME_QuantityExpression, (PartUsageQuantity)null); }
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on inherited functionality
            base.OnEntityPropertyChanged(e);

            // STEP 2: RAISE PropertyChanged events for properties with CLR wrappers
            switch (e.Property.Name)
            {
                case PROPNAME_Condition:
                    OnPropertyChanged("Title");
                    break;
            }
        }


        // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("186F9EB2-C59A-492D-A509-97F171233373");

            public static readonly Guid CMF_CLASSID = new Guid("DCA55FD9-5816-4138-9E45-9C87EA8B0F68");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.ConditionalPartQuantity";

            public static readonly Guid PROPID_Condition = new Guid("DDDD1B71-11A1-428A-9EAF-2A45E680C927");
            public static readonly string PROPNAME_Condition = ConditionalPartQuantity.PROPNAME_Condition;

            public static readonly Guid PROPID_QuantityExpression = new Guid("193BC8C2-721F-4449-B4F6-6232F0FF8CF7");
            public static readonly string PROPNAME_QuantityExpression = ConditionalPartQuantity.PROPNAME_QuantityExpression;

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new ConditionalPartQuantity(environment, args);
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
                    Id = PROPID_Condition,
                    Domain = environment.Root,
                    Name = PROPNAME_Condition,
                    InitialState = ObjectInitState.New,

                    Type = OrderedChildEntityPropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_QuantityExpression,
                    Domain = environment.Root,
                    Name = PROPNAME_QuantityExpression,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityChild,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var conditionProperty = environment.Properties[PROPID_Condition];
                    var quantityExpressionProperty = environment.Properties[PROPID_QuantityExpression];

                // STEP 2: Create new objects
                new Schema(environment)
                {
                    Id = CMF_SCHEMAID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    Title = "Conditional Part and Quantity",
                    Description = "Specifies a quantity of a part to be included in the schedule of parts. By specifying one or more conditions, the part can be included in certain circumstances only.",

                    PropertiesList = new[] 
                            {
                                conditionProperty,
                                quantityExpressionProperty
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

                    BaseId = PartQuantity.EntityType.CMF_CLASSID,

                    SchemataList = new[]
                        {
                            schema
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
                    var entityClass = environment.Classes[ConditionalPartQuantity.EntityType.CMF_CLASSID];
                    var conditionProperty = environment.Properties[ConditionalPartQuantity.EntityType.PROPID_Condition];
                    var quantityExpressionProperty = environment.Properties[PROPID_QuantityExpression];

                // STEP 2: Register class-specific property settings overrides
                    entityClass.RegisterPropertySettings(
                        conditionProperty,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Conditions",
                            Description = "If specified, the part will only be added if all of the conditions are met",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        quantityExpressionProperty,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Quantity Expression",
                            Description = "If specified, this will override the fixed quantity and use a dynamic value (such as the volume of the building, or the length of a mullion etc)",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = false,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );


                entityClass.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                var entityClass = environment.Classes[CMF_CLASSID];

                var conditionPropertySettings = (CollectionPropertySettings)entityClass.GetPropertySettings(PROPNAME_Condition);

                // STEP 2: Create new objects
                conditionPropertySettings.ItemValueSettings = new EntityValueSettings(environment)
                {
                    InitialState = ObjectInitState.New,
                    AllowedClassNamesList = new[]
                    {
                        // ForeSite.Designer.MaterialList.Condition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.BuildingSpanCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.BuildingHeightCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.BuildingRoofPitchCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.BuildingColumnProfileCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.BuildingColumnProfileDepthCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.BuildingMullionProfileCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.BuildingMullionProfileDepthCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.BuildingRafterProfileCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.BuildingRafterProfileDepthCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.BuildingGirtProfileCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.BuildingEngineeringClassCondition.EntityType.CMF_CLASSNAME,

                        ForeSite.Designer.WindCode.AwningSpanCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.AwningColumnAndRafterProfileCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.AwningColumnAndRafterProfileDepthCondition.EntityType.CMF_CLASSNAME,

                        ForeSite.Designer.WindCode.UprightProfileCondition.EntityType.CMF_CLASSNAME,
                        ForeSite.Designer.WindCode.UprightProfileDepthCondition.EntityType.CMF_CLASSNAME,

                        ForeSite.Designer.WindCode.MullionAlignmentCondition.EntityType.CMF_CLASSNAME,

                        ForeSite.Designer.WindCode.GirtAlignmentCondition.EntityType.CMF_CLASSNAME,

                        OpeningPartIncludedCondition.EntityType.CMF_CLASSNAME,
                        RadWidthCondition.EntityType.CMF_CLASSNAME,
                        RadHeightCondition.EntityType.CMF_CLASSNAME,

                    }
                };
                conditionPropertySettings.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });


                ValueSettings.SetDefaultValueSettings(
                    PROPID_QuantityExpression,
                    new EntityValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            AllowedClassNamesList = new[]
                            {
                                BuildingVolumeQuantity.EntityType.CMF_CLASSNAME, 
                                BuildingAreaQuantity.EntityType.CMF_CLASSNAME, 
                                AwningLengthQuantity.EntityType.CMF_CLASSNAME,
                                WallSpanAreaQuantity.EntityType.CMF_CLASSNAME,
                                RakingBeamLengthQuantity.EntityType.CMF_CLASSNAME
                            },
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
