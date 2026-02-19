using System;
using System.Globalization;
using System.Text;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace Resolv.CMF.Entities.Conditions
{
    public abstract class BooleanCondition : Condition
    {
        #region Constants

        #endregion


        #region Constructors

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected BooleanCondition(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Properties

        //public OrderedCollectionPropertyValue Conditions //Convenience wrapper
        //{
        //    get { return (OrderedCollectionPropertyValue)GetPropertyValue(RSCMFConditionsSchemaV1.BooleanConditionSchema.C_PROPNAME_Condition); }
        //    set { SetPropertyValue(RSCMFConditionsSchemaV1.BooleanConditionSchema.C_PROPNAME_Condition, value, PropertySetArgs.SystemSpecifiedValue); }
        //}


        //public bool?[] ConditonsList
        //{
        //    get { return this.Conditions.ToArray<bool?>(); }
        //    set { this.Conditions.SetValues(value, PropertySetArgs.SystemSpecifiedValue); }
        //}

        //public bool? Condition
        //{
        //    get { return this.Conditions.GetValueAs<Entity>(0); }
        //    set
        //    {
        //        this.Conditions.Clear();
        //        this.Conditions.AppendValue(value, PropertySetArgs.SystemSpecifiedValue);
        //    }
        //}

        public bool? Condition //Convenience wrapper
        {
            get { return GetSimplePropertyValue(RSCMFConditionsSchemaV1.BooleanConditionSchema.C_PROPNAME_Condition, (bool?)null); }
            set { SetSimplePropertyValue(RSCMFConditionsSchemaV1.BooleanConditionSchema.C_PROPNAME_Condition, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        /// <summary>
        /// Native implementation of condition matching
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public bool ConditionMatches(bool value)
        {
            if (this.Condition == null)
                return true;

            return (this.Condition.Value == value);
        }

        #endregion


        #region Implementation of ITitledObject

        /// <summary>
        /// Gets the title of the condition field in the derived class (e.g. "opening width")
        /// </summary>
        /// <returns></returns>
        protected abstract string DoGetConditionFieldTitle();

        /// <summary>
        /// Builds a string representation of the condition
        /// </summary>
        /// <param name="result"></param>
        protected override void DoFillConditionTitle(StringBuilder result)
        {
            base.DoFillConditionTitle(result);

            result.Append(this.DoGetConditionFieldTitle());

            result.Append(" is ");

            if (this.Condition == null)
            {
                result.Append("any value");
            }
            else
            {
                result.AppendFormat(CultureInfo.InvariantCulture, "{0}", this.Condition);    
            }
            
        }

        #endregion


        #region Condition Implementation

        // Implement in concrete class(es)
        //public override Type ContextClass
        //{
        //    get { return typeof(ForeSite.Designer.BuildingModel.Building); }
        //}

        #endregion // Condition Implementation


        #region CMF Events

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on inherited functionality
            base.OnEntityPropertyChanged(e);

            // STEP 2: RAISE PropertyChanged events for properties with CLR wrappers
            switch (e.Property.Name)
            {
                case RSCMFConditionsSchemaV1.BooleanConditionSchema.C_PROPNAME_Condition:
                    OnPropertyChanged("Title");
                    break;
            }
        }

        #endregion



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("168BD423-2950-41F8-B567-26A1126EA39F");
            public static readonly string CMF_CLASSNAME = "CMF.BooleanCondition";


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                throw new Exception("Cannot create instance of abstract entity class");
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
                var schema = environment.Schemata[RSCMFConditionsSchemaV1.BooleanConditionSchema.CMF_SchemaId];

                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    BaseId = Entities.Conditions.Condition.EntityType.CMF_CLASSID,

                    Title = schema.Title,
                    Description = schema.Description,
                    EntityTypeClass = typeof(EntityType),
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
