using System;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Importers;

namespace Resolv.CMF.Entities.Location
{
    public class Country : TitledEntity
    {
        private const string C_NAMEPREFIX = "Country/";
        private const string C_PROPNAME_CountryCode = "Country.CountryCode";


        #region Static Helper Methods

        public static string CountryCodeToName(string countryCode)
        {
            return String.IsNullOrEmpty(countryCode)
                            ? ""
                            : String.Concat(C_NAMEPREFIX, countryCode);
        }

        public static string NameToCountryCode(string name)
        {
            if (String.IsNullOrEmpty(name) || name.Length < C_NAMEPREFIX.Length)
                return "";

            return (name.Substring(C_NAMEPREFIX.Length));
        }

        public static Country GetCountry(CMFEnvironment environment, string countryCode, Domain domain = null, ObjectDetailLevel detailLevel = ObjectDetailLevel.Summary)
        {
            // STEP 1: Validate args
                if (environment == null)
                {
                    throw new ArgumentNullException("environment");
                }

                Guid domainId = (domain != null) ? domain.Id : environment.Root.Id;


            // RETURN: Specified country
            return environment.GetEntityAs<Country>(domainId, CountryCodeToName(countryCode), detailLevel);
        }

        #endregion // Static Helper Methods



        #region Instance Members


        #region Field Declarations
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
        public Country(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        /// <summary>
        /// Gets or sets the country's ISO identifier. This must be a unique two-letter code
        /// </summary>
        public string CountryCode
        {
            set { SetSimplePropertyValue(EntityType.PROPNAME_CountryCode, value); }
            get
            {
                GetLazyLoadedValueEnsureLoaded(EntityType.PROPNAME_CountryCode, GetCountryCodeStatus());
                return NameToCountryCode(this.Name);
            }
        }
        private EntityPropertyValueStatus GetCountryCodeStatus()
        {
            return this.Detail.HasFlag(ObjectDetailLevel.FlagSummary)
                ? EntityPropertyValueStatus.Loaded
                : EntityPropertyValueStatus.Unloaded;
        }



        public override string Name
        {
            get
            {
                return base.Name;
            }
            set
            {
                if (
                        !String.IsNullOrEmpty(value)
                        && value.Substring(0, C_NAMEPREFIX.Length) != C_NAMEPREFIX
                    )
                {
                    value = String.Concat(C_NAMEPREFIX, value);
                }

                base.Name = value;
            }
        }

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            if (e.Property.Id == Entities.EntityType.PROPID_Name)
            {
                // Raise a change event for the CountryCode virtual property
                object previousNameValue = ((SimplePropertyChangedArgs) e).PreviousValue.Value;
                string previousName = (previousNameValue != null) ? previousNameValue.ToString() : "";

                object newNameValue = ((SimplePropertyChangedArgs)e).NewValue.Value;
                string newName = (newNameValue != null) ? newNameValue.ToString() : "";

                OnEntityPropertyChanged(new SimplePropertyChangedArgs(this, Country.EntityType.PROPNAME_CountryCode, NameToCountryCode(previousName), NameToCountryCode(newName), EntityPropertyChangeType.ValueChanged, PropertySetArgs.SystemSpecifiedValue));
            }

        }



        #region CMF Methods

        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case C_PROPNAME_CountryCode:
                    this.Name = CountryCodeToName(((SimplePropertyValue)propertyValue).Value.ToString());
                    return new PropertySetResult(OperationResult.Success | OperationResult.DataChanged, previousPropertyValue);

                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case C_PROPNAME_CountryCode:
                    return new SimplePropertyValue(this, property, NameToCountryCode(this.Name));

                default:
                    return base.DoGetCustomPropertyValue(property);
            }
        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case C_PROPNAME_CountryCode:
                    // UserIdentifier is an alias for the Name property
                    return GetCountryCodeStatus();

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }

        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case C_PROPNAME_CountryCode:
                    // CountryCode is an alias for the Name property. Do nothing and return SUCCESS
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }


        #endregion

        #endregion



        #endregion // Instance Members


        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_CLASSNAME = "Location.Country";
            public static readonly Guid CMF_CLASSID = new Guid("E005BD97-3565-4245-9A47-EEBD4EDB2493");
            public static readonly Guid CMF_SCHEMAID = new Guid("625327E7-D76B-419C-8A5C-913513BFBC70");


            public const string PROPNAME_CountryCode = C_PROPNAME_CountryCode;
            public static readonly Guid PROPID_CountryCode = new Guid("62AAB9D5-4F71-43A6-9ED8-E832E233AF02");


            #endregion



            #region EntityType Implementation

            public EntityType(CMFSystem environment)
                : base(environment)
            {
            }


            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new Country(environment, args);
            }



            protected override void DoRegisterVirtualProperties(Class entityClass)
            {
                var environment = entityClass.Environment;

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_CountryCode,
                        Domain = environment.Root,
                        Name = PROPNAME_CountryCode,
                        InitialState = ObjectInitState.Virtual,
                        IsPersistable = false,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.String,
                        StorageType = PropertyStorageType.CustomStorage
                    }
                );
            }

            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                var environment = entityClass.Environment;

                entityClass.GetProperty(PROPNAME_CountryCode).Settings =
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.Virtual,
                        Title = "ISO Country Code",
                        Description = "ISO 3166-1 alpha-2 country code (e.g. UK, AU, US etc). Generally these coincide with top level domains used for websites in each country (e.g. .uk, .au, .nz etc)",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        //DefaultValue = null,
                        //IsOptional = false,
                        ValueSettings = new StringValueSettings(environment)
                        {
                            InitialState = ObjectInitState.Virtual,
                            AcceptsReturn = false,
                            MinimumLength = 0,
                            MaximumLength = 2,
                            IsOptional = false
                        }
                    };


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

                // RETURN: SUCCESS
                return OperationResult.Success;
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

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstSchema = environment.Schemata[CMF_SCHEMAID_First];
                    //var secondSchema = environment.Schemata[CMF_SCHEMAID_Second];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Country",
                        Description = "Country objects form a fixed list of available countries for use with addresses and other location information",

                        BaseId = TitledEntity.EntityType.CMF_CLASSID,
                        EntityTypeClass = typeof(Country.EntityType),

                        //SchemataList = new[]
                        //    {
                        //        firstSchema,
                        //        secondSchema
                        //    }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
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

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                    //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Define country data
                    #region Country Data

                    string countriesData = @"iso,name
AF,Afghanistan
AX,""Åland Islands""
AL,Albania
DZ,Algeria
AS,""American Samoa""
AD,Andorra
AO,Angola
AI,Anguilla
AQ,Antarctica
AG,""Antigua and Barbuda""
AR,Argentina
AM,Armenia
AW,Aruba
AC,""Ascension Island""
AU,Australia
AT,Austria
AZ,Azerbaijan
BS,Bahamas
BH,Bahrain
BD,Bangladesh
BB,Barbados
BY,Belarus
BE,Belgium
BZ,Belize
BJ,Benin
BM,Bermuda
BT,Bhutan
BO,Bolivia
BQ,""Bonaire, Sint Eustatius, and Saba""
BA,""Bosnia and Herzegovina""
BW,Botswana
BV,""Bouvet Island""
BR,Brazil
IO,""British Indian Ocean Territory""
VG,""British Virgin Islands""
BN,Brunei
BG,Bulgaria
BF,""Burkina Faso""
BI,Burundi
KH,Cambodia
CM,Cameroon
CA,Canada
IC,""Canary Islands""
CV,""Cape Verde""
KY,""Cayman Islands""
CF,""Central African Republic""
EA,""Ceuta and Melilla""
TD,Chad
CL,Chile
CN,China
CX,""Christmas Island""
CP,""Clipperton Island""
CC,""Cocos [Keeling] Islands""
CO,Colombia
KM,Comoros
CG,""Congo - Brazzaville""
CD,""Congo - Kinshasa""
CK,""Cook Islands""
CR,""Costa Rica""
CI,""Côte d’Ivoire""
HR,Croatia
CU,Cuba
CW,Curaçao
CY,Cyprus
CZ,""Czech Republic""
DK,Denmark
DG,""Diego Garcia""
DJ,Djibouti
DM,Dominica
DO,""Dominican Republic""
EC,Ecuador
EG,Egypt
SV,""El Salvador""
GQ,""Equatorial Guinea""
ER,Eritrea
EE,Estonia
ET,Ethiopia
EU,""European Union""
FK,""Falkland Islands""
FO,""Faroe Islands""
FJ,Fiji
FI,Finland
FR,France
GF,""French Guiana""
PF,""French Polynesia""
TF,""French Southern Territories""
GA,Gabon
GM,Gambia
GE,Georgia
DE,Germany
GH,Ghana
GI,Gibraltar
GR,Greece
GL,Greenland
GD,Grenada
GP,Guadeloupe
GU,Guam
GT,Guatemala
GG,Guernsey
GN,Guinea
GW,Guinea-Bissau
GY,Guyana
HT,Haiti
HM,""Heard Island and McDonald Islands""
HN,Honduras
HK,""Hong Kong SAR China""
HU,Hungary
IS,Iceland
IN,India
ID,Indonesia
IR,Iran
IQ,Iraq
IE,Ireland
IM,""Isle of Man""
IL,Israel
IT,Italy
JM,Jamaica
JP,Japan
JE,Jersey
JO,Jordan
KZ,Kazakhstan
KE,Kenya
KI,Kiribati
KW,Kuwait
KG,Kyrgyzstan
LA,Laos
LV,Latvia
LB,Lebanon
LS,Lesotho
LR,Liberia
LY,Libya
LI,Liechtenstein
LT,Lithuania
LU,Luxembourg
MO,""Macau SAR China""
MK,Macedonia
MG,Madagascar
MW,Malawi
MY,Malaysia
MV,Maldives
ML,Mali
MT,Malta
MH,""Marshall Islands""
MQ,Martinique
MR,Mauritania
MU,Mauritius
YT,Mayotte
MX,Mexico
FM,Micronesia
MD,Moldova
MC,Monaco
MN,Mongolia
ME,Montenegro
MS,Montserrat
MA,Morocco
MZ,Mozambique
MM,""Myanmar [Burma]""
NA,Namibia
NR,Nauru
NP,Nepal
NL,Netherlands
AN,""Netherlands Antilles""
NC,""New Caledonia""
NZ,""New Zealand""
NI,Nicaragua
NE,Niger
NG,Nigeria
NU,Niue
NF,""Norfolk Island""
KP,""North Korea""
MP,""Northern Mariana Islands""
NO,Norway
OM,Oman
QO,""Outlying Oceania""
PK,Pakistan
PW,Palau
PS,""Palestinian Territories""
PA,Panama
PG,""Papua New Guinea""
PY,Paraguay
PE,Peru
PH,Philippines
PN,""Pitcairn Islands""
PL,Poland
PT,Portugal
PR,""Puerto Rico""
QA,Qatar
RE,Réunion
RO,Romania
RU,Russia
RW,Rwanda
BL,""Saint Barthélemy""
SH,""Saint Helena""
KN,""Saint Kitts and Nevis""
LC,""Saint Lucia""
MF,""Saint Martin""
PM,""Saint Pierre and Miquelon""
VC,""Saint Vincent and the Grenadines""
WS,Samoa
SM,""San Marino""
ST,""São Tomé and Príncipe""
SA,""Saudi Arabia""
SN,Senegal
RS,Serbia
CS,""Serbia and Montenegro""
SC,Seychelles
SL,""Sierra Leone""
SG,Singapore
SX,""Sint Maarten""
SK,Slovakia
SI,Slovenia
SB,""Solomon Islands""
SO,Somalia
ZA,""South Africa""
GS,""South Georgia and the South Sandwich Islands""
KR,""South Korea""
SS,""South Sudan""
ES,Spain
LK,""Sri Lanka""
SD,Sudan
SR,Suriname
SJ,""Svalbard and Jan Mayen""
SZ,Swaziland
SE,Sweden
CH,Switzerland
SY,Syria
TW,Taiwan
TJ,Tajikistan
TZ,Tanzania
TH,Thailand
TL,Timor-Leste
TG,Togo
TK,Tokelau
TO,Tonga
TT,""Trinidad and Tobago""
TA,""Tristan da Cunha""
TN,Tunisia
TR,Turkey
TM,Turkmenistan
TC,""Turks and Caicos Islands""
TV,Tuvalu
UM,""U.S. Minor Outlying Islands""
VI,""U.S. Virgin Islands""
UG,Uganda
UA,Ukraine
AE,""United Arab Emirates""
GB,""United Kingdom""
US,""United States""
UY,Uruguay
UZ,Uzbekistan
VU,Vanuatu
VA,""Vatican City""
VE,Venezuela
VN,Vietnam
WF,""Wallis and Futuna""
EH,""Western Sahara""
YE,Yemen
ZM,Zambia
ZW,Zimbabwe
";

                    #endregion // Country Data

                // STEP 2: Initialise Importer and perform import
                    var importer = new CSVImporter(
                        entityClass: environment.Classes[Country.EntityType.CMF_CLASSID],
                        columnHeaderNames: new string[] { "iso", "name" },
                        propertyNames: new string[]
                                                {
                                                    Country.EntityType.PROPNAME_CountryCode, 
                                                    TitledEntity.EntityType.PROPNAME_Title
                                                },
                        saveEntities: true
                    );
                    importer.ImportEntitiesFromString<Country>(countriesData);

                // RETURN: Success!
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation
        }

        #endregion // Entity Type Definition

    }
}
