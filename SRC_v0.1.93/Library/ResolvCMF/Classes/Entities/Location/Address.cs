using System;
using System.Data;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace Resolv.CMF.Entities.Location
{
    public enum AddressFormat : int
    {
        SingleLine = 1,
        Compact = 2,
        Full = 3
    }

    public class Address : Entity, ITitledObject
    {
        #region Instance Members

        #region Field Declarations

        private string _street1;
        private string _street2;
        private string _city;
        private string _regionLevel2;
        private string _regionLevel1;
        private string _postalCode;
        private Country _country;

        #endregion //Field Declarations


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
        public Address(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }


        #endregion // Constructors


        #region ITitledObject Implementation

        public string Title
        {
            get
            {
                return this.ContentSingleLine;
            }
            set { throw new ReadOnlyException(); }
        }

        public bool TitleIsEditable
        {
            get { return false; }
        }

        public string Description
        {
            get
            {
                return this.ContentCompact;
            }
            set { throw new ReadOnlyException(); }
        }

        public bool DescriptionIsEditable
        {
            get { return false; }
        }

        #endregion // ITitledObject Implementation



        #region CMF Properties


        public string GetContent(AddressFormat format)
        {
            switch (format)
            {
                case AddressFormat.Full:
                    return this.Content;

                case AddressFormat.Compact:
                    return this.ContentCompact;

                case AddressFormat.SingleLine:
                    return this.ContentSingleLine;

                default:
                    throw new ArgumentOutOfRangeException("format");
            }
        }

        /// <summary>
        /// Returns the address as a full string representation over multiple lines
        /// </summary>
        public string Content
        {
            get { return BuildAddressString("\r\n", "\r\n"); }
        }

        /// <summary>
        /// Returns the address as a string representation over multiple lines, with certain fields grouped 
        /// together on various lines. This usually results, in a three line address
        /// </summary>
        public string ContentCompact
        {
            get { return BuildAddressString("\r\n", ", "); }
        }

        public string ContentSingleLine
        {
            get { return BuildAddressString(", ", ", "); }
        }

        public string BuildAddressString(string primaryFieldSeparator, string secondaryFieldSeparator)
        {
            // HACK: Ensure property values are loaded!
            // TODO: Replace CLR wrappers around CMF properties with proper implementations
            this.GetLazyLoadedValueEnsureLoaded(EntityType.PROPNAME_Street1, this.GetPropertyValueStatus(this.GetProperty(EntityType.PROPNAME_Street1)));


            StringBuilder result = new StringBuilder();
            string nextFieldSeparator = primaryFieldSeparator;
            bool fieldNeedsSeparator = false;

            // FIELD 1 (Optional): Street Address Line 1
                if (!String.IsNullOrWhiteSpace(_street1))
                {
                    result.Append(_street1);
                    fieldNeedsSeparator = true;
                }

            // FIELD 2 (Optional): Street Address Line 2
                if (!String.IsNullOrWhiteSpace(_street2))
                {
                    if (fieldNeedsSeparator)
                        result.Append(nextFieldSeparator);

                    result.Append(_street2);
                    fieldNeedsSeparator = true;
                }
                
            // FIELD 3: CITY
                if (!String.IsNullOrWhiteSpace(_city))
                {
                    if (fieldNeedsSeparator)
                        result.Append(nextFieldSeparator);

                    result.Append(_city.ToUpper());
                    fieldNeedsSeparator = true;
                    nextFieldSeparator = secondaryFieldSeparator;
                }

            // FIELD 4 (Optional): County/Municipality
                if (!String.IsNullOrWhiteSpace(_regionLevel2))
                {
                    if (fieldNeedsSeparator)
                        result.Append(nextFieldSeparator);

                    result.Append(_regionLevel2);

                
                    if (String.IsNullOrWhiteSpace(_regionLevel1) && String.IsNullOrWhiteSpace(_postalCode))
                    {
                        result.Append(nextFieldSeparator);
                    }
                    else if (!String.IsNullOrWhiteSpace(_regionLevel1))
                    {
                        result.Append(", ");
                    }
                    else // if (!String.IsNullOrWhiteSpace(_postalCode))
                    {
                        result.Append(" ");
                    }
                    fieldNeedsSeparator = false;
                    nextFieldSeparator = secondaryFieldSeparator;
                }

            // FIELD 5 (Optional): State
                if (!String.IsNullOrWhiteSpace(_regionLevel1))
                {
                    if (fieldNeedsSeparator)
                        result.Append(nextFieldSeparator);

                    result.Append(_regionLevel1);
                    fieldNeedsSeparator = true;
                    nextFieldSeparator = secondaryFieldSeparator;
                }

            // FIELD 5 (Optional): Postcode
                if (!String.IsNullOrWhiteSpace(_postalCode))
                {
                    if (!String.IsNullOrWhiteSpace(_regionLevel1))
                        result.Append(" ");
                    else if (fieldNeedsSeparator)
                        result.Append(nextFieldSeparator);

                    result.Append(_postalCode);
                    fieldNeedsSeparator = true;
                }

            // FIELD 6: Country
                //nextFieldSeparator = primaryFieldSeparator;     // Country always after a primary field separator
                if (_country != null)
                {
                    if (fieldNeedsSeparator)
                        result.Append(nextFieldSeparator);

                    result.Append(_country.Title);
                }


            return result.ToString();
        }


        public string Street1
        {
            get { return _street1; }
            set 
            {
                //if (value.Length > 10)
                //    throw new Exception("DUMMY fail result: Length too long for this field");
                _street1 = value; 
            }
        }

        public string Street2
        {
            get { return _street2; }
            set { _street2 = value; }
        }

        public string City
        {
            get { return _city; }
            set { _city = value; }
        }

        public string RegionLevel2
        {
            get { return _regionLevel2; }
            set { _regionLevel2 = value; }
        }

        public string RegionLevel1
        {
            get { return _regionLevel1; }
            set { _regionLevel1 = value; }
        }

        public string PostalCode
        {
            get { return _postalCode; }
            set { _postalCode = value; }
        }

        public Country Country
        {
            get { return _country; }
            set { _country = value; }
        }

        #endregion //CMF Properties


        #region CMF Methods

        /*public override object GetPropertyValueCLR(string clrPropertyName)
        {
            //TODO
        }

        public override void SetPropertyValueCLR(string clrPropertyName, object value)
        {
            //TODO
        }*/

        #endregion

        #endregion // Instance Members


        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_SCHEMANAME_Address = "Location.Address";
            public static readonly Guid CMF_SCHEMAID_Address = new Guid("89A75EE7-0CB6-4285-87DA-BF5E0169F4F2");

            public const string CMF_CLASSNAME = "Location.Address";
            public static readonly Guid CMF_CLASSID = new Guid("5643AD26-6CB6-4C16-90BC-F70CC19FA6AD");

            public const string PROPNAME_Street1 = "Address.Street1";
            public const string PROPNAME_Street2 = "Address.Street2";
            public const string PROPNAME_City = "Address.City";
            public const string PROPNAME_RegionLevel2 = "Address.RegionLevel2";
            public const string PROPNAME_RegionLevel1 = "Address.RegionLevel1";
            public const string PROPNAME_PostalCode = "Address.PostalCode";
            public const string PROPNAME_Country = "Address.Country";

            public static readonly Guid PROPID_Street1 = new Guid("9E41CF90-1B45-46CE-A942-FCBEBD0A2874");
            public static readonly Guid PROPID_Street2 = new Guid("BD6B0943-E28A-4AE5-AD59-22C7CBF0A975");
            public static readonly Guid PROPID_City = new Guid("3FF49751-DEC9-4C4A-8000-5EF4CA8E16A6");
            public static readonly Guid PROPID_RegionLevel2 = new Guid("8943DF04-E05A-42DB-A500-8007654CEA51");
            public static readonly Guid PROPID_RegionLevel1 = new Guid("1B33A456-0A6D-4B03-9FBB-E963F2E58703");
            public static readonly Guid PROPID_PostalCode = new Guid("22DA7B60-06A4-4D80-8154-1954ACFCC46A");
            public static readonly Guid PROPID_Country = new Guid("8BC92AAD-01F1-4D46-88B0-DBD2B38D6BF8");

            #endregion



            #region EntityType Implementation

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
                return new Address(environment, args);
            }



            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies

                // STEP 2: Create new objects
                    //new Property(environment)
                    //{
                    //    Id = PROPID_First,
                    //    Domain = environment.Root,
                    //    Name = PROPNAME_First,
                    //    InitialState = ObjectInitState.New,

                    //    Type = SimplePropertyType.Instance,
                    //    ValueType = RSCMFV1.ValueTypes.ValueTypeName,
                    //    StorageType = PropertyStorageType.OptionName

                    //}.Save();

                throw new NotImplementedException();

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstProperty = environment.Properties[PROPID_First];
                    //var secondProperty = environment.Properties[PROPID_Second];

                // STEP 2: Create new objects
                    //new Schema(environment)
                    //{
                    //    Id = CMF_SCHEMAID_ValueSettings,
                    //    Domain = environment.Root,
                    //    Name = CMF_CLASSNAME,
                    //    InitialState = ObjectInitState.New,

                    //    Title = "Value Settings",
                    //    Description = "Properties common to all Value Settings entities",

                    //    PropertiesList = new[] 
                    //    {
                    //        firstProperty,
                    //        secondProperty
                    //    }
                    //}.Save();

                throw new NotImplementedException();

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstSchema = environment.Schemata[CMF_SCHEMAID_First];
                    //var secondSchema = environment.Schemata[CMF_SCHEMAID_Second];

                // STEP 2: Create new objects
                    //new Class(environment)
                    //{
                    //    Id = CMF_CLASSID,
                    //    Domain = environment.Root,
                    //    Name = CMF_CLASSNAME,
                    //    InitialState = ObjectInitState.New,

                    //    Title = "Display_Class_Name_Here__Spaces_OK",
                    //    Description = "Description_Here__Spaces_OK",
                    //    EntityTypeClass = typeof(EntityDerivedClass.EntityType),

                    //    SchemataList = new[]
                    //    {
                    //        firstSchema,
                    //        secondSchema
                    //    }
                    //}.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                throw new NotImplementedException();

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstProperty= environment.Properties[PROPID_Property1];
                    //var secondProperty= environment.Properties[PROPID_Property2];

                // STEP 2: Create new objects
                    //firstProperty.Settings = new SimplePropertySettings(environment)
                    //{
                    //    InitialState = ObjectInitState.New,
                    //    Title = "Property_Title_Here_Spaces_OK",
                    //    Description = "Property_Desceription_Here_Spaces_OK",
                    //    IsUserVisible = true,
                    //    IsUserEditable = true,
                    //    IsReadOnly = false,
                    //    IsGroupSettable = true,
                    //    DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    //    //DefaultValue = null,
                    //};
                    //firstProperty.Save();

                throw new NotImplementedException();

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                    //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects
                    // TODO: Implement this

                throw new NotImplementedException();

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation

            #endregion // EntityType Implementation
        }

        #endregion // Entity Type Definition
    }
}
