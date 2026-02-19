using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    [Flags]
    public enum PropertyDisplaySuggestion : int
    {
        UNSPECIFIED = 0x0,
        Textbox = 0x1,
        Textarea = 0x2,
        ComboBox = 0x4,
        RadioButtons = 0x8,
        Checkbox = 0xA
    }


    // TODO: Consider implementing some sort of method (to be used by derived classes), which can initialise 
    //       only the basic property settings - and then defer full instantiation until later. This could 
    //       allow propertysettings-derived classes to use derived propertysettings classes with their own 
    //       properties (including a derived propertysettings class using *itself* for its own 
    //       propertysettings).
    public abstract class PropertySettings : TitledEntity
    {
        #region Static Helper Methods

        /// <summary>
        /// Syntax shorthand used to (persistently) set default property settings 
        /// on a specified property
        /// </summary>
        public static void SetDefaultPropertySettings(Guid domainId, string propertyName, PropertySettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException("settings");

            var environment = settings.Environment;

            var property = environment.Properties.GetItem(domainId, propertyName); // Exception will be thrown if property not found

            // Delegate to another overload to do the work
            SetDefaultPropertySettings(property, settings);
        }


        /// <summary>
        /// Syntax shorthand used to (persistently) set default property settings on a 
        /// specified property
        /// </summary>
        public static void SetDefaultPropertySettings(Guid propertyId, PropertySettings settings)
        {
            if (settings == null)
                throw new ArgumentNullException("settings");

            var environment = settings.Environment;

            var property = environment.Properties[propertyId]; // Exception will be thrown if property not found

            // Delegate to another overload to do the work
            SetDefaultPropertySettings(property, settings);
        }

        /// <summary>
        /// Shorthand to assign default property settings to the specified property, 
        /// saving the settings and the assignment
        /// </summary>
        /// <param name="property"></param>
        /// <param name="settings"></param>
        public static void SetDefaultPropertySettings(Property property, PropertySettings settings)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            property.Settings = settings;

            var result = property.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            if (!result.IsSuccess())
            {
                throw new Exception("Internal Error: Unknown error when saving revised Property (after assigning default PropertySettings)");
            }
        }


        /// <summary>
        /// Gets a duplicate of the global settings for the specified property. 
        /// <para>Note: If a duplicate of the settings used with the property for a specific class is 
        /// required (which will recognise any class-specific property settings overrides), then use 
        /// the GetDuplicateClassPropertySettingsAs<>() method instead of this.</para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="environment"></param>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        public static T GetDuplicateDefaultPropertySettingsAs<T>(CMFEnvironment environment, Guid propertyId) 
            where T : PropertySettings
        {
            if (environment == null)
                throw new ArgumentNullException("environment");

            var property = environment.Properties[propertyId];
            if (property.Settings == null)
            {
                throw new InvalidOperationException(String.Format("Cannot duplicate default property settings because the property \"{0}\" does not have any default settings", property.Name));
            }

            var result = property.Settings.Duplicate();
            return Converters.CastTo<T>(result);
        }


        /// <summary>
        /// Gets a duplicate of the settings for the specified property, which are effective in 
        /// the specified class. If the class uses overridden settings then the class-specific 
        /// settings will be duplicated. Otherwise the ("global") default settings for the 
        /// property will be duplicated, ready to be modified and applied as a class-specific 
        /// override.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="environment"></param>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        public static T GetDuplicateClassPropertySettingsAs<T>(Class entityClass, string propertyName)
            where T : PropertySettings
        {
            if (entityClass == null)
            {
                throw new ArgumentNullException("environment");
            }

            PropertySettings propertySettings = entityClass.GetPropertySettings(propertyName);
            if (propertySettings == null)
            {
                if (!entityClass.ContainsProperty(propertyName))
                {
                    throw new ArgumentException(String.Format("Cannot get property settings for property \"{0}\" in class \"{1}\" because the class does not contain a property by that name", propertyName, entityClass.GetNameOrIdentity()));
                }

                throw new InvalidOperationException(String.Format("Unexpected error while duplicating settings for property \"{0}\" in class \"{1}\". The property has no settings.", propertyName, entityClass.GetNameOrIdentity()));
            }

            var result = propertySettings.Duplicate();
            return Converters.CastTo<T>(result);
        }



        /// <summary>
        /// Initialises a class override of the default property settings for a specified property - with a 
        /// duplicate of the default property settings, which can then be modified. This method saves the 
        /// duplicate immediately. further changes to the duplicate will need to be saved however.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="environment"></param>
        /// <param name="entityClassId"></param>
        /// <param name="propertyId"></param>
        /// <returns></returns>
        public static T SetClassPropertySettingsOverrideAs<T>(CMFEnvironment environment, Guid entityClassId, Guid propertyId) 
            where T : PropertySettings
        {
            // STEP 1: Get default property settings
                T settings = PropertySettings.GetDuplicateDefaultPropertySettingsAs<T>(environment, propertyId);

            // STEP 2: Assign new (duplicate) settings to class
                SetClassPropertySettings(environment, entityClassId, propertyId, settings);

            // RETURN: Reference to the new property settings
            return settings;
        }

        /// <summary>
        /// Sets the specified class to use the specified property settings to override the default property settings for a given property.
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="entityClassId"></param>
        /// <param name="propertyId"></param>
        /// <param name="settings"></param>
        public static void SetClassPropertySettings(CMFEnvironment environment, Guid entityClassId, Guid propertyId, PropertySettings settings)
        {
            if (entityClassId == Guid.Empty)
                throw new ArgumentOutOfRangeException("entityClassId");

            if (propertyId == Guid.Empty)
                throw new ArgumentOutOfRangeException("propertyId");

            if (environment == null)
                throw new ArgumentNullException("environment");

            var entityClass = environment.Classes[entityClassId];
            var property = environment.Properties[propertyId];

            SetClassPropertySettings(entityClass, property, settings);
        }


        /// <summary>
        /// Sets the specified class to use the specified property settings to override the default property settings for a given property.
        /// </summary>
        /// <param name="entityClass"></param>
        /// <param name="property"></param>
        /// <param name="settings"></param>
        public static void SetClassPropertySettings(Class entityClass, Property property, PropertySettings settings)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            entityClass.RegisterPropertySettings(property, settings);

            var result = entityClass.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

            if (!result.IsSuccess())
            {
                throw new Exception("Internal Error: Unknown error when saving revised Property (after assigning default PropertySettings)");
            }
        }

        #endregion


        #region Field Declarations

        private EntityPropertyValueStatus _isUserEditableStatus;
        private bool _isUserEditable;

        private EntityPropertyValueStatus _isUserVisibleStatus;
        private bool _isUserVisible;

        private EntityPropertyValueStatus _isGroupSettableStatus;
        private bool _isGroupSettable;

        private EntityPropertyValueStatus _isReadOnlyStatus;
        private bool _isReadOnly;

        private EntityPropertyValueStatus _displaySuggestionStatus;
        private PropertyDisplaySuggestion _displaySuggestion;

        #endregion // Field Declarations


        #region Constructors

        protected PropertySettings(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
        }

        #endregion // Constructors


        #region Public Members


        /// <summary>
        /// Gets the value settings for the specified field. A null field key will 
        /// return the default value settings for all fields.
        /// </summary>
        /// <param name="fieldKey"></param>
        /// <returns></returns>
        public abstract ValueSettings GetValueSettings(string fieldKey = null);

        /// <summary>
        /// Assigns value settings for the specified field. A null field key will 
        /// set default value settings common to all fields.
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="fieldKey"></param>
        public abstract void SetValueSettings(ValueSettings settings, string fieldKey = null);


        /// <summary>
        /// Gets a list of all defined item value settings field keys
        /// </summary>
        /// <returns></returns>
        public abstract IList<string> GetValueSettingsFieldKeys();


        /// <summary>
        /// <para>
        /// Returns a PropertyValuePolicy based on the settings in this object. 
        /// </para>
        /// <para>
        /// Derived PropertySettings classes may return specific types of PropertyValuePolicy 
        /// specific to their own implementation (e.g. a value policy for a SimpleProperty 
        /// will differ substantially to a value policy for an OrderedCollectionProperty).
        /// </para>
        /// </summary>
        /// <param name="property">Reference to the property that the value policy will be for</param>
        /// <param name="entities"></param>
        /// <returns></returns>
        public PropertyValuePolicy ToPropertyValuePolicy(Property property, EntitySelection entities)
        {
            // STEP 1: Check Arguments
                if (property == null)
                    throw new ArgumentNullException("property");

            // STEP 2: Initialise new result property value policy
                var result = DoNewPropertyValuePolicy(property, entities);

            // STEP 3: Populate result property value policy
                this.DoFillPropertyValuePolicy(result, property);

            // RETURN: Property Value Policy
            return result;
        }


        /// <summary>
        /// Indicates whether the property can accept an empty value (true), or whether it 
        /// must have a valid value applied (false). This can be based on other properties 
        /// (such as the value of IsOptional for the value in simple property values, or 
        /// the minimum items count being zero for collection property values).
        /// </summary>
        [Obsolete("IsOptional will be a read only property, derived from ValueSettings or other properties (such as MinimumValues)")]
        public abstract bool IsOptional 
        { 
            get; 
            set; 
        }

        #endregion // Public Members


        #region PropertySettings Implementation

        /// <summary>
        /// Instantiates a new value policy of the appropriate type for this type of value settings. 
        /// Initialisation of the value policy should be done separately in DoFillValuePolicy. 
        /// Overrides of this method should not call base implementations.
        /// </summary>
        /// <param name="property"></param>
        /// <param name="entities">EntitySelection containing zero or more entities. If no entities are specified by the entityselection then it will at least contain basic context information</param>
        /// <returns></returns>
        protected abstract PropertyValuePolicy DoNewPropertyValuePolicy(Property property, EntitySelection entities);

        /// <summary>
        /// Initialises properties of the specified value policy using these settings. When 
        /// overriding this method the base implementation should be called.
        /// </summary>
        /// <param name="policy"></param>
        /// <param name="property"></param>
        protected abstract void DoFillPropertyValuePolicy(PropertyValuePolicy policy, Property property);


        #endregion //PropertySettings Implementation


        #region CMF Properties

        /// <summary>
        /// Specifies whether the property should be visible to users when displayed in entity 
        /// editing controls (e.g. property sheets)
        /// </summary>
        public bool IsUserVisible
        {
            get { return GetValue(EntityType.PROPNAME_IsUserVisible, _isUserVisibleStatus, ref _isUserVisible); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_IsUserVisible, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// Specifies whether the property is user editable
        /// </summary>
        public bool IsUserEditable
        {
            get { return GetValue(EntityType.PROPNAME_IsUserEditable, _isUserEditableStatus, ref _isUserEditable); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_IsUserEditable, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// Specifies whether the property should be assignable for multiple entities. This 
        /// should be set to false for properties that generally require a unique value per 
        /// entity.
        /// </summary>
        public bool IsGroupSettable
        {
            get { return GetValue(EntityType.PROPNAME_IsGroupSettable, _isGroupSettableStatus, ref _isGroupSettable); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_IsGroupSettable, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// Specifies whether the property is read only (once initialised cannot be re-set)
        /// </summary>
        public bool IsReadOnly
        {
            get { return GetValue(EntityType.PROPNAME_IsReadOnly, _isReadOnlyStatus, ref _isReadOnly); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_IsReadOnly, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// Gets or sets an enum value that recommends a particular category of user 
        /// interface control for displaying/editing the property
        /// </summary>
        public PropertyDisplaySuggestion DisplaySuggestion
        {
            get { return GetValue(EntityType.PROPNAME_DisplaySuggestion, _displaySuggestionStatus, ref _displaySuggestion); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_DisplaySuggestion, value, PropertySetArgs.UserSpecifiedValue); }
        }


        #endregion // CMF Properties



        #region CMF Methods

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case EntityType.PROPNAME_IsReadOnly:
                    return new SimplePropertyValue(this, property, this._isReadOnly);

                case EntityType.PROPNAME_IsUserEditable:
                    return new SimplePropertyValue(this, property, this._isUserEditable);

                case EntityType.PROPNAME_IsUserVisible:
                    return new SimplePropertyValue(this, property, this._isUserVisible);

                case EntityType.PROPNAME_IsGroupSettable:
                    return new SimplePropertyValue(this, property, this._isGroupSettable);

                case EntityType.PROPNAME_DisplaySuggestion:
                    return new SimplePropertyValue(this, property, this._displaySuggestion);

                default:
                    return base.DoGetCustomPropertyValue(property);
            }

            
        }


        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case EntityType.PROPNAME_IsReadOnly:
                    return SetSimpleValue(ref this._isReadOnly, property, propertyValue, previousPropertyValue);

                case EntityType.PROPNAME_IsUserEditable:
                    return SetSimpleValue(ref this._isUserEditable, property, propertyValue, previousPropertyValue);

                case EntityType.PROPNAME_IsUserVisible:
                    return SetSimpleValue(ref this._isUserVisible, property, propertyValue, previousPropertyValue);

                case EntityType.PROPNAME_IsGroupSettable:
                    return SetSimpleValue(ref this._isGroupSettable, property, propertyValue, previousPropertyValue);

                case EntityType.PROPNAME_DisplaySuggestion:
                    return SetSimpleValue(ref this._displaySuggestion, property, propertyValue, previousPropertyValue);

                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case EntityType.PROPNAME_IsReadOnly:
                    return this._isReadOnlyStatus;

                case EntityType.PROPNAME_IsUserEditable:
                    return this._isUserEditableStatus;

                case EntityType.PROPNAME_IsUserVisible:
                    return this._isUserVisibleStatus;

                case EntityType.PROPNAME_IsGroupSettable:
                    return this._isGroupSettableStatus;

                case EntityType.PROPNAME_DisplaySuggestion:
                    return this._displaySuggestionStatus;

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }
            
        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case EntityType.PROPNAME_IsReadOnly:
                    this._isReadOnlyStatus = status;
                    return true;

                case EntityType.PROPNAME_IsUserEditable:
                    this._isUserEditableStatus = status;
                    return true;

                case EntityType.PROPNAME_IsUserVisible:
                    this._isUserVisibleStatus = status;
                    return true;

                case EntityType.PROPNAME_IsGroupSettable:
                    this._isGroupSettableStatus = status;
                    return true;

                case EntityType.PROPNAME_DisplaySuggestion:
                    this._displaySuggestionStatus = status;
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }

        #endregion



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID_PropertySettings = new Guid("9B598A6A-C43C-4CC9-95B3-3C50D946FE47");

            public static readonly Guid CMF_CLASSID = new Guid("69373735-485E-4B68-89D8-F854AE5EDF9C");
            public const string CMF_CLASSNAME = "PropertySettings";


            public const string PROPNAME_IsUserEditable = "PropertySettings.IsUserEditable";
            public static readonly Guid PROPID_IsUserEditable = new Guid("5B7336A7-4D72-4E9A-AEC6-8BF5BB64D342");

            public const string PROPNAME_IsUserVisible = "PropertySettings.IsUserVisible";
            public static readonly Guid PROPID_IsUserVisible = new Guid("CCA3A55C-AD95-4521-8AC0-92C90721D882");


            public const string PROPNAME_IsReadOnly = "PropertySettings.IsReadOnly";
            public static readonly Guid PROPID_IsReadOnly = new Guid("3D245E37-D47E-4BAE-BA09-E3C6AAEF2791");

            public const string PROPNAME_IsGroupSettable = "PropertySettings.IsGroupSettable";
            public static readonly Guid PROPID_IsGroupSettable = new Guid("81F465A3-20F9-466E-A784-B3AF8E42B2CA");


            public const string PROPNAME_DefaultValue = "PropertySettings.DefaultValue";
            public static readonly Guid PROPID_DefaultValue = new Guid("6D93A3A6-4916-4AD7-B7BF-9823F9B1514C");


            public static readonly Guid PROPID_DisplaySuggestion = new Guid("A031EA8C-3563-4577-8E60-956CF3D37C4E");
            public const string PROPNAME_DisplaySuggestion = "PropertySettings.DisplaySuggestion";

            #endregion //CMF Constants



            public EntityType(CMFSystem system)
                : base(system)
            {
            }


            #region EntityType Implementation

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                string className = (args != null && args.Class != null) ? args.Class.Name : CMF_CLASSNAME;
                throw new InvalidOperationException(String.Format("Cannot create a new entity of the type \"{0}\", because the class is abstract!", className));
            }

            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // PropertySettings Class/Schema/Properties created in raw storage inserts

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // PropertySettings Class/Schema/Properties created in raw storage inserts

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // PropertySettings Class/Schema/Properties created in raw storage inserts

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                PropertySettings.SetDefaultPropertySettings(
                    PROPID_IsUserVisible,
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                        {
                            Title = "Visible to Users",
                            Description =
                                "Specifies whether the property can be seen by users in the application user interface",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsGroupSettable = true,
                            IsOptional = false,
                            IsReadOnly = false
                        }
                    );


                PropertySettings.SetDefaultPropertySettings(
                    PROPID_IsUserEditable,
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                        {
                            Title = "Editable by Users",
                            Description =
                                "Specifies whether the property is editable by users, or can only be changed by application program code",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsGroupSettable = true,
                            IsOptional = false,
                            IsReadOnly = false
                        }
                    );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_IsReadOnly,
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                        {
                            Title = "Read-Only",
                            Description =
                                "Specifies whether the property value can be changed. If set to Yes, neither users or application code will be able to modify the property value once set",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsGroupSettable = true,
                            IsOptional = false,
                            IsReadOnly = false
                        }
                    );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_IsGroupSettable,
                    new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                        {
                            Title = "Group Settable",
                            Description =
                                "Specifies whether user interface controls (that operate on multiple entities at once) can set this property value simultaneously for more than one entity. Properties that must contain unique values should have this option set to NO.",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsGroupSettable = true,
                            IsOptional = false,
                            IsReadOnly = false
                        }
                    );


                var cmfClass = environment.Classes[CMF_CLASSID];

                var titleSettings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_CLASSID, TitledEntity.EntityType.PROPID_Title);
                titleSettings.Title = "Title";
                titleSettings.Description = "Display name for the item. This name does not need to be unique, and may contain spaces and punctuation.";

                var descriptionSettings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_CLASSID, TitledEntity.EntityType.PROPID_Description);
                descriptionSettings.Title = "Property Description";
                descriptionSettings.Description = "A short description of the property, which may be shown as help text in various editing forms";

                cmfClass.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced});

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                    //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects
                    // TODO: Implement this

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Entity Storage Initialisation

            #endregion // EntityType Implementation

        }

        #endregion // Entity Type Definition

    }
}
