using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.MaterialList
{
    public abstract class PartUsageQuantity : Entity, ITitledObject, IExpressionElement
    {
        #region Constants

        protected const string PROPNAME_Multiplier = "QuantityExpression.Multiplier";

        #endregion


        #region Constructors

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected PartUsageQuantity(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        public double Multiplier //Convenience wrapper
        {
            get { return GetSimplePropertyValue(PROPNAME_Multiplier, 0.0); }
            set { SetSimplePropertyValue(PROPNAME_Multiplier, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion




        #region Implementation of ITitledObject

        public virtual string Title
        {
            get { return this.DoGetTitle(); }
            set { throw new ReadOnlyException(); }
        }

        protected abstract string DoGetTitle();



        public bool TitleIsEditable
        {
            get { return false; }
        }

        public string Description
        {
            get { return ""; }
            set { throw new ReadOnlyException(); }
        }

        public bool DescriptionIsEditable
        {
            get { return false; }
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
                case PROPNAME_Multiplier:
                    OnPropertyChanged("Title");
                    break;
            }
        }

        #endregion




        #region Implementation of IExpressionElement

        /// <summary>
        /// Gets the Type of the class that provides context for matching 
        /// this condition
        /// </summary>
        public abstract Type ContextType { get; }

        /// <summary>
        /// Returns TRUE if the context for the expression element may be null.
        /// </summary>
        public virtual bool ContextCanBeNull { get { return false; } }

        /// <summary>
        /// Returns true if the specified context is a valid context for this condition 
        /// to be evaluated
        /// </summary>
        /// <param name="context"></param>
        /// <param name="raiseExceptions"></param>
        /// <returns></returns>
        public virtual bool ContextIsValid(object context, bool raiseExceptions = false)
        {
            if (context == null)
            {
                if (this.ContextCanBeNull)
                    return true;

                if (raiseExceptions)
                {
                    throw new ArgumentNullException("context", "QuantityExpression Context cannot be null");
                }
                return false;
            }

            if (this.ContextType.IsInstanceOfType(context))
            {
                return true;
            }

            if (raiseExceptions)
            {
                throw new ArgumentException(
                    String.Format(
                        "QuantityExpression Context is invalid. Valid contexts must be derived from {0}. The supplied context was a {1} instance.",
                        this.ContextType.Name,
                        context.GetType().Name
                    ),
                    "context"
                );
            }

            return false;
        }

        internal double Evaluate(object context)
        {
            if (!ContextIsValid(context))
                return double.NaN;

            return this.DoEvaluate(context);
        }

        protected abstract double DoEvaluate(object context);

        #endregion





        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID = new Guid("2004F263-E3A3-4D96-BF9D-9C09575B3938");

            public static readonly Guid CMF_CLASSID = new Guid("15D34227-C286-4F3A-AEF0-A6C2787C7DCB");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.MaterialList.PartUsageQuantity";

            public static readonly Guid PROPID_Multiplier = new Guid("F21B3D14-567B-4FB5-91AF-3F29C4A9D31F");
            public static readonly string PROPNAME_Multiplier = PartUsageQuantity.PROPNAME_Multiplier;


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                //return new QuantityValue(environment, args);
                throw new InvalidOperationException("QuantityValue is an abstract Entity type");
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
                    Id = PROPID_Multiplier,
                    Domain = environment.Root,
                    Name = PROPNAME_Multiplier,
                    InitialState = ObjectInitState.New,

                    Type = SimplePropertyType.Instance,
                    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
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

                        Title = "Part Usage Quantity",
                        Description = "Specifies a dynamic quantity for a part usage, based on some part of the building model (e.g. volume of building, length etc)",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_Multiplier],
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

                    BaseId = Entity.EntityType.CMF_CLASSID,

                    Title = schema.Title,
                    Description = schema.Description,

                    EntityTypeClass = typeof(PartUsageQuantity.EntityType),
                    IsAbstract = true,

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
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_Multiplier,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Multiplier",
                        Description = "Multiplies the dynamic quantity by the specified amount.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                ValueSettings.SetDefaultValueSettings(
                    PROPID_Multiplier,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        DefaultValueNative = 1.0
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Implementation


    }
}
