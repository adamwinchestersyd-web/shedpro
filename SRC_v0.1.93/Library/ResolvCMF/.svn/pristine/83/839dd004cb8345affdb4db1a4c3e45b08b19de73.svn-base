using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace Resolv.CMF.Entities
{
    public class TitledEntity : Entity, ITitledObject
    {
        #region CMF Property Names

        // TODO: Change Property structure so that storage details can be made class-specific (i.e. move them to PropertySettings class)
        internal const string PROPNAME_Title = "Meta.Title";
        internal const string PROPNAME_Description = "Meta.Description";

        #endregion

        #region Field Declarations

        private EntityPropertyValueStatus _titleStatus;
        private string _title;

        private EntityPropertyValueStatus _descriptionStatus;
        private string _description;

        #endregion // Field Declarations


        #region Constructors

        /// <summary>
        /// Instantiate a new TitledEntity, using the default Entity class (if no other class 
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
        public TitledEntity(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        /// <summary>
        /// Consturctor for use by subclasses
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="domainId"></param>
        /// <param name="className"></param>
        /// <param name="args"></param>
        protected TitledEntity(CMFEnvironment environment, Guid domainId, string className, EntityInitArgs args = null)
            : base(environment, domainId, className, args)
        {
        }

        /// <summary>
        /// Special constructor designed for use with "early entities" (which are instantiated before an environment is 
        /// fully initialised). Do not use this constructor under normal circumstances
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="domainId"></param>
        /// <param name="className"></param>
        protected TitledEntity(CMFEnvironment environment, Guid domainId, string className)
            : base(environment, domainId, className)
        {
        }

        #endregion // Constructors



        #region ITitledObject Implementation


        public virtual string Title
        {
            get { return GetValue(EntityType.PROPNAME_Title, this._titleStatus, ref this._title); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Title, value); }
        }
        public virtual bool TitleIsEditable { get { return true; } }

        /// <summary>
        /// Circumvents the normal CMF property assignment process to assign a title. This 
        /// should be used only by "early" entities (such as Domains) that need to assign a 
        /// title to instances before the CMF has fully "bootstrapped".
        /// </summary>
        /// <param name="value"></param>
        protected void InitializeTitle(string value)
        {
            this._title = value;
            this._titleStatus = EntityPropertyValueStatus.Loaded;
        }


        public virtual string Description
        {
            get { return GetValue(EntityType.PROPNAME_Description, this._descriptionStatus, ref this._description); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Description, value); }
        }
        public virtual bool DescriptionIsEditable { get { return true; } }

        /// <summary>
        /// Circumvents the normal CMF property assignment process to assign a title. This 
        /// should be used only by "early" entities (such as Domains) that need to assign a 
        /// title to instances before the CMF has fully "bootstrapped".
        /// </summary>
        /// <param name="value"></param>
        protected void InitializeDescription(string value)
        {
            this._description = value;
            this._descriptionStatus = EntityPropertyValueStatus.Loaded;
        }


        #endregion


        #region CMF Properties
        #endregion // CMF Properties



        #region CMF Methods

        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case PROPNAME_Title:
                    return SetSimpleValue(ref this._title, property, propertyValue, previousPropertyValue, null);

                case PROPNAME_Description:
                    return SetSimpleValue(ref this._description, property, propertyValue, previousPropertyValue, null);

                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case PROPNAME_Title:
                    return new SimplePropertyValue(this, property, this._title);

                case PROPNAME_Description:
                    return new SimplePropertyValue(this, property, this._description);

                default:
                    return base.DoGetCustomPropertyValue(property);
            }


        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case PROPNAME_Title:
                    return this._titleStatus;

                case PROPNAME_Description:
                    return this._descriptionStatus;

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }

        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case PROPNAME_Title:
                    this._titleStatus = status;
                    return true;

                case PROPNAME_Description:
                    this._descriptionStatus = status;
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }

        #endregion

        #region CMF Events

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            base.OnEntityPropertyChanged(e);


            switch (e.Property.Name)
            {
                case PROPNAME_Title:
                    OnPropertyChanged("Title");
                    break;
                case PROPNAME_Description:
                    OnPropertyChanged("Description");
                    break;
            }
        }

        #endregion // CMF Events

        #endregion






        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly string CMF_CLASSNAME = "TitledEntity";
            public static readonly Guid CMF_CLASSID = new Guid("A661E4F2-96C7-422E-9B44-1A1A3DF7329A");


            public static readonly string PROPNAME_Title = TitledEntity.PROPNAME_Title;
            public static readonly Guid PROPID_Title = new Guid("3E916474-8767-40B3-AE3F-C0C257CFBE8D");

            public static readonly string PROPNAME_Description = TitledEntity.PROPNAME_Description;
            public static readonly Guid PROPID_Description = new Guid("34E593D2-CD3A-4B34-9357-E2F53CEAC978");

            public static readonly string CMF_SCHEMANAME_Title = "Meta.Title";
            public static readonly Guid CMF_SCHEMAID_Title = new Guid("ED21F50D-6D28-4FAA-BD2A-8F26DB2722FF");

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new TitledEntity(environment, args);
            }



            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // No class-specific properties to initialise
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // No class-specific schemata to initialise
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // This is now done (manually) in RSCMFSchemaV1.InitializeCoreData()

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_Title,
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                    {
                        Title = "Title",
                        Description = "Display name for the item. This name does not need to be unique, and may contain spaces and punctuation.",
                        IsUserEditable = true,
                        IsUserVisible = true,
                        IsGroupSettable = true,
                        IsReadOnly = false
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_Description, 
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                    {
                        Title = "Description",
                        Description = "A short description of the item.",
                        IsUserEditable = true,
                        IsUserVisible = true,
                        IsGroupSettable = true,
                        IsReadOnly = false
                    }
                );


                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                ValueSettings.SetDefaultValueSettings(
                    PROPID_Description,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AcceptsReturn = true,
                        IsOptional = true,
                        MinimumLength = 0,
                        MaximumLength = 0
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_Title,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AcceptsReturn = false,
                        IsOptional = true,
                        MinimumLength = 0,
                        MaximumLength = 0
                    }
                );


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation
        }

        #endregion // Entity Type Definition


    }
}
