using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using ValueType = Resolv.CMF.Schema.ValueTypes.ValueType;

namespace Resolv.CMF.Schema
{
    public class PropertySettingsNamedValue : TitledEntity
    {
        #region Static Members

        public static PropertySettingsNamedValue NewNamedValue(Domain domain, string value, string title, string description)
        {
            var result = new PropertySettingsNamedValue(domain.Environment, new EntityInitArgs(ObjectInitState.New))
            {
                Value = value, 
                Title = title, 
                Description = description
            };

            //result.Name = "NamedValue_" + result.EID.ToString();

            return result;
        }

        #endregion

        #region Instance Members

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
        public PropertySettingsNamedValue(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region CMF Properties

        public string Value
        {
            get { return GetSimplePropertyValue<string>(EntityType.PROPNAME_Value, null); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Value, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // CMF Properties


        #region CMF Methods
        #endregion


        #region Factory / Initialiser Methods


        public static PropertySettingsNamedValue InitNewValue(CMFEnvironment environment, Domain domain, string value, string title, string description)
        {
            // STEP 1: Instantiate new SimplePropertySettings
            var result = new PropertySettingsNamedValue(environment, new EntityInitArgs(ObjectInitState.New))
            {
                Value = value,
                Title = title,
                Description = description
            };

            // RETURN: Initialised Object
            return result;
        }


        /// <summary>
        /// Returns an array of PropertySettingsNamedValue objects based on the 
        /// specified .Net Enum type.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="system"></param>
        /// <returns></returns>
        public static PropertySettingsNamedValue[] InitNamedValuesFromEnum<T>(CMFEnvironment environment)
        {
            // STEP 1: Get all values and titles for the enum type
            Array values = Enum.GetValues(typeof(T));
            string[] titles = Enum.GetNames(typeof(T));

            // STEP 2: Initialise return array
            PropertySettingsNamedValue[] result = new PropertySettingsNamedValue[values.Length];

            // STEP 3: Populate return array
            int idx = 0;
            foreach (T value in values)
            {
                if (Enum.GetUnderlyingType(typeof(T)) == typeof(Int32))
                {
                    int iValue = Convert.ToInt32(value);
                    result[idx] = InitNewValue(environment, environment.Root, iValue.ToString(), titles[idx], "");
                }
                else
                {
                    result[idx] = InitNewValue(environment, environment.Root, value.ToString(), titles[idx], "");
                }
                idx++;
            }

            // RETURN: An array of PropertySettingsNamedValue objects, each corresponding to an enum value
            return result;


        }


        /// <summary>
        /// This utility method creates a list of NamedValue&lt;T&gt; objects based on a collection 
        /// of PropertySettingsNamedValue entities.
        /// </summary>
        /// <param name="propertySettingNamedValueCollection"></param>
        /// <param name="property">Optional</param>
        /// <returns></returns>
        public static List<INamedValue> InitNewNamedValueList(CollectionPropertyValue propertySettingNamedValues, Property property)
        {
            // Initialise local vars
                Type valueType = null;
                ValueType cmfValueType = null;
                if ((property != null) && (property.ValueType != null)) 
                {
                    cmfValueType = property.ValueType;
                    valueType = property.ValueType.CLRType;
                }

            // STEP 1: Initialise target collection
                List<INamedValue> valueList = new List<INamedValue>(propertySettingNamedValues.Count);

            // STEP 2: Initialise a new INamedValue for each item in the source collection and add it to the target
                foreach (object item in propertySettingNamedValues.Values)
                {
                    bool copyAsObject = (valueType == null);
                    PropertySettingsNamedValue sourceItem = item as PropertySettingsNamedValue;
                    if (sourceItem != null)
                    {
                        // Create a NamedValue<T> object of the appropriate type for the value
                        if (!copyAsObject)
                        {
                            if ((valueType == typeof(int)) || (cmfValueType == RSCMFV1.ValueTypes.Enum))
                            {
                                NamedValue<int> value = new NamedValue<int>(int.Parse(sourceItem.Value), sourceItem.Title, sourceItem.Description);
                                valueList.Add(value);
                            } 
                            else if (valueType == typeof(string)) 
                            {
                                NamedValue<string> value = new NamedValue<string>(sourceItem.Value, sourceItem.Title, sourceItem.Description);
                                valueList.Add(value);
                            }
                            else if (valueType == typeof(double))
                            {
                                    NamedValue<double> value = new NamedValue<double>(double.Parse(sourceItem.Value), sourceItem.Title, sourceItem.Description);
                                    valueList.Add(value);
                            }
                            else if (valueType == typeof(bool))
                            {
                                NamedValue<bool> value = new NamedValue<bool>(bool.Parse(sourceItem.Value), sourceItem.Title, sourceItem.Description);
                                valueList.Add(value);
                            }
                            else if (valueType == typeof(Entity))
                            {
                                // TODO: Implement load/get method in CMF System that can fetch an entity by EID (as sourceItem.Value should contain a GUID)
                                // TODO: Perhaps consider if a PropertySettingsNamedReference would be more appropriate? (with an entity reference property instead of a string). This may be a much better way to implement this.
                                throw new NotImplementedException();
                            }
                            else 
                            {
                                    copyAsObject = true;
                            }
                        }


                        if (copyAsObject) 
                        {
                            NamedValue<string> value = new NamedValue<string>(sourceItem.Value, sourceItem.Title, sourceItem.Description);
                            valueList.Add(value);
                        }

                    }
                }

            // RETURN: A collection of INamedValue objects, based on the input collection of entities
            return valueList;
        }


        #endregion


        #endregion // Instance Members




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public const string PROPNAME_Value = "PropertySettingsNamedValue.Value";
            public static readonly Guid PROPID_Value = new Guid("6556726F-F3EE-4CFE-A56B-07094D89B7DB");

            public static readonly Guid CMF_SCHEMAID_NamedValue = new Guid("2E96CC96-670D-43CD-81BE-9610CEA73ED3");

            public static readonly Guid CMF_CLASSID = new Guid("0CCD2950-65CE-4F73-ABC8-2C4FD30F0611");
            public const string CMF_CLASSNAME = "PropertySettingsNamedValue";

            #endregion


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
                return new PropertySettingsNamedValue(environment, args);
            }


            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_Value,
                        Domain = environment.Root,
                        Name = PROPNAME_Value,
                        InitialState = ObjectInitState.New,

                        Type = RSCMFV1.PropertyTypes.Simple,
                        ValueType = RSCMFV1.ValueTypes.String,
                        StorageType = PropertyStorageType.CMFStorage

                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                    new Schema(environment)
                    {
                        Id = CMF_SCHEMAID_NamedValue,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Named Value",
                        Description = "Properties specific to the NamedValue entity type",

                        PropertiesList = new[] 
                            {
                                environment.Properties[PROPID_Value],
                            }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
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

                        BaseId = TitledEntity.EntityType.CMF_CLASSID,
                        EntityTypeClass = typeof(EntityType),

                        Title = "Named Value",
                        Description = "Specifies a value (or range of values) with a corresponding textual label",

                        SchemataList = new Schema[]
                        {
                            environment.Schemata[CMF_SCHEMAID_NamedValue],
                        },
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_Value,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Value",
                            Description = "The raw value associated with the name",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                            //DefaultValue = null,
                        }  
                    );

                    PropertySettings.SetClassPropertySettings(
                        environment,
                        CMF_CLASSID,
                        TitledEntity.EntityType.PROPID_Title,
                        new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                        {
                            Title = "Name",
                            Description = "Display name for the value.",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsGroupSettable = true,
                            IsOptional = false,
                            IsReadOnly = false
                        }
                        );

                    PropertySettings.SetClassPropertySettings(
                        environment,
                        CMF_CLASSID,
                        TitledEntity.EntityType.PROPID_Description,
                        new SimplePropertySettings(environment, new EntityInitArgs(ObjectInitState.New))
                        {
                            Title = "Description",
                            Description = "A short description of the value, which may be shown as help text in various editing forms",
                            IsUserEditable = true,
                            IsUserVisible = true,
                            IsGroupSettable = true,
                            IsOptional = true,
                            IsReadOnly = false
                        }
                    );


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                ValueSettings.SetClassValueSettings(
                    environment,
                    CMF_CLASSID,
                    TitledEntity.EntityType.PROPID_Description,
                    new StringValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AcceptsReturn = true,
                        IsOptional = true,
                        MinimumLength = 0,
                        MaximumLength = 0
                    }
                );

                ValueSettings.SetClassValueSettings(
                    environment,
                    CMF_CLASSID,
                    TitledEntity.EntityType.PROPID_Title,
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

            #endregion // EntityType Implementation
        }

        #endregion // Entity Type Definition

    }
}
