using System;
using System.Collections.Generic;
using Resolv.CMF.AccessControl;
using Resolv.CMF.AccessControl.Schema;
using Resolv.CMF.Schema;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage.Data;


namespace Resolv.CMF.Storage
{
    public class RSCMFSchemaV1 : StorageSchemaInfo
    {
        #region CMF Constants

        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("RSCMF", 1, 1);

        #endregion // CMF Constants

        /// <summary>
        /// Revision Id of root domain
        /// </summary>
        private static readonly Guid RID_ROOTDOMAIN = new Guid("86814032-6CD5-4116-BA60-075AA69B9966");

        internal const string TABLENAME_SCHEMAVERSION = "RSCMF_Version";
        internal const string TABLENAME_ENTITIES = "RSCMF_Entities";
        internal const string TABLENAME_ENTITIES_REVISIONS = "RSCMF_EntitiesRevisions";

        internal const string TABLENAME_CLASSES = "RSCMF_Classes";
        internal const string TABLENAME_CLASSES_SCHEMATA = "RSCMF_ClassesSchemata";
        internal const string TABLENAME_CLASSES_PROPERTIES_SETTINGS = "RSCMF_ClassesPropertiesSettings";
        internal const string TABLENAME_SCHEMATA = "RSCMF_Schemata";
        internal const string TABLENAME_SCHEMATA_PROPERTIES = "RSCMF_SchemataProperties";
        internal const string TABLENAME_SCHEMATA_PROPERTIES_SETTINGS = "RSCMF_SchemataPropertiesSettings";
        internal const string TABLENAME_PROPERTIES = "RSCMF_Properties";

        internal const string TABLENAME_ACLS = "RSCMF_ACLs";
        internal const string TABLENAME_ACLENTRIES = "RSCMF_ACLEntries";

        internal const string TABLENAME_ACLPATHS = "RSCMF_ACLPaths";
        internal const string TABLENAME_PERMISSIONS = "RSCMF_Permissions";

        internal const string FIELDNAME_SCHEMAVERSION_SCHEMA = "Schema";
        internal const string FIELDNAME_SCHEMAVERSION_VERSION = "Version";
        internal const string FIELDNAME_SCHEMAVERSION_VERSIONCOMPATIBLE = "VersionCompatible";


        public RSCMFSchemaV1(bool isActiveVersion)
            : base(Identifier, StorageSchemaIdentifier.Empty, isActiveVersion)
        {
        }


        #region Public Properties

        public StorageTableInfo Table_SchemaVersion
        {
            get { return GetTable(TABLENAME_SCHEMAVERSION); }
        }


        public StorageTableInfo Table_ACLPaths
        {
            get { return GetTable(TABLENAME_ACLPATHS); }
        }

        public StorageTableInfo Table_Permissions
        {
            get { return GetTable(TABLENAME_PERMISSIONS); }
        }

        public StorageTableInfo Table_ACLs
        {
            get { return GetTable(TABLENAME_ACLS); }
        }

        public StorageTableInfo Table_ACLEntries
        {
            get { return GetTable(TABLENAME_ACLENTRIES); }
        }



        public StorageTableInfo Table_Classes
        {
            get { return GetTable(TABLENAME_CLASSES); }
        }

        public StorageTableInfo Table_ClassesSchemata
        {
            get { return GetTable(TABLENAME_CLASSES_SCHEMATA); }
        }

        public StorageTableInfo Table_ClassesPropertiesSettings
        {
            get { return GetTable(TABLENAME_CLASSES_PROPERTIES_SETTINGS); }
        }


        public StorageTableInfo Table_Entities
        {
            get { return GetTable(TABLENAME_ENTITIES); }
        }

        public StorageTableInfo Table_EntitiesRevisions
        {
            get { return GetTable(TABLENAME_ENTITIES_REVISIONS); }
        }

        public StorageTableInfo Table_Properties
        {
            get { return GetTable(TABLENAME_PROPERTIES); }
        }

        public StorageTableInfo Table_Schemata
        {
            get { return GetTable(TABLENAME_SCHEMATA); }
        }


        public StorageTableInfo Table_SchemataProperties
        {
            get { return GetTable(TABLENAME_SCHEMATA_PROPERTIES); }
        }



        #endregion


        #region Implementation

        protected override OperationResult DoInitializeMetadata()
        {
            // 1) Version Info Table
            this.AddTable(
                TABLENAME_SCHEMAVERSION,
                new StorageFieldInfo[] {
                        new StorageFieldInfo(FIELDNAME_SCHEMAVERSION_SCHEMA, StorageFieldType.StringAscii, 25, false, true, StorageCollationType.CaseInsensitive),
                        new StorageFieldInfo(FIELDNAME_SCHEMAVERSION_VERSION, StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),
                        new StorageFieldInfo(FIELDNAME_SCHEMAVERSION_VERSIONCOMPATIBLE, StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT)
                    }
            );

            // 2) Entities Tables
            this.AddTable(
                TABLENAME_ENTITIES,
                new StorageFieldInfo[] {
                        new StorageFieldInfo("EID", StorageFieldType.Guid, 0, false, true, StorageCollationType.SYSTEMDEFAULT),                     // Primary Key

                        new StorageFieldInfo("ActiveRID", StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),

                        new StorageFieldInfo("NextActiveRID", StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),

                        new StorageFieldInfo("CreatedDate", StorageFieldType.DateTime, 0, true, false, StorageCollationType.SYSTEMDEFAULT)
                    }
            );

            this.AddTable(
                TABLENAME_ENTITIES_REVISIONS,
                new StorageFieldInfo[] {
                        new StorageFieldInfo("RID", StorageFieldType.Guid, 0, false, true, StorageCollationType.SYSTEMDEFAULT),                      // Primary Key
                        new StorageFieldInfo("EID", StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),
                        new StorageFieldInfo("ACLID", StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),

                        new StorageFieldInfo("ClassID", StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),        // TODO: Determine whether this should be changeable (if not then it should be in the Entities table)

                        new StorageFieldInfo("DomainEID", StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),
                        new StorageFieldInfo("Name", StorageFieldType.StringAscii, 255, true, false, StorageCollationType.CaseInsensitive),

                        new StorageFieldInfo("ModifiedDate", StorageFieldType.DateTime, 0, true, false, StorageCollationType.SYSTEMDEFAULT),
                        new StorageFieldInfo("ModifiedUID", StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),

                        new StorageFieldInfo("ActiveDate", StorageFieldType.DateTime, 0, true, false, StorageCollationType.SYSTEMDEFAULT),
                        new StorageFieldInfo("ExpireDate", StorageFieldType.DateTime, 0, true, false, StorageCollationType.SYSTEMDEFAULT),

                        new StorageFieldInfo("OwnerUID", StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT)
                    }
            );

            // 3) Entity Schema Tables
            this.AddTable(
                TABLENAME_PROPERTIES,
                new StorageFieldInfo[] {
                        new StorageFieldInfo(Property.CMFType.StorageFieldName_PID, StorageFieldType.Guid, 0, false, true, StorageCollationType.SYSTEMDEFAULT),                // Primary Key: "Property ID"
                        new StorageFieldInfo(Property.CMFType.StorageFieldName_DomainEID, StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),
                        new StorageFieldInfo(Property.CMFType.StorageFieldName_Name, StorageFieldType.StringAscii, 255, false, false, StorageCollationType.CaseInsensitive),

                        new StorageFieldInfo(Property.CMFType.StorageFieldName_IsPersistable, StorageFieldType.Boolean, 1, false, false, StorageCollationType.SYSTEMDEFAULT),        // Boolean (IsPersistable)
                        new StorageFieldInfo(Property.CMFType.StorageFieldName_Scope, StorageFieldType.NumberInteger, 1, false, false, StorageCollationType.SYSTEMDEFAULT),        // "Enum: Static / Instance property"
                        new StorageFieldInfo(Property.CMFType.StorageFieldName_StorageType, StorageFieldType.NumberInteger, 1, false, false, StorageCollationType.SYSTEMDEFAULT),       // "Enum: CLR / Builtin / Custom"
                        new StorageFieldInfo(Property.CMFType.StorageFieldName_CLRPropertyName, StorageFieldType.StringAscii, 255, true, false, StorageCollationType.SYSTEMDEFAULT),   // "Name of .Net Property for CLR storage"

                        new StorageFieldInfo(Property.CMFType.StorageFieldName_PropertyTypeID, StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),    // "Property Type: E.G. Simple, OrderedCollection etc"
                        new StorageFieldInfo(Property.CMFType.StorageFieldName_ValueTypeID, StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),       // "Value Type: E.G. String, Integer etc"

                        new StorageFieldInfo(Property.CMFType.StorageFieldName_SettingsEID, StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),

                        new StorageFieldInfo(Property.CMFType.StorageFieldName_ModifiedDate, StorageFieldType.DateTime, 0, true, false, StorageCollationType.SYSTEMDEFAULT),            // Date/Time last modified
                        new StorageFieldInfo(Property.CMFType.StorageFieldName_ModifiedUID, StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),                  // User last modified (not used yet, but may be implemented later)
                        new StorageFieldInfo(Property.CMFType.StorageFieldName_AclId, StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),
                    }
            );

            this.AddTable(
                TABLENAME_SCHEMATA,
                new StorageFieldInfo[] {
                        new StorageFieldInfo(Schema.Schema.CMFType.StorageFieldName_SID, StorageFieldType.Guid, 0, false, true, StorageCollationType.SYSTEMDEFAULT),                         // Primary Key "Schema ID"
                        new StorageFieldInfo(Schema.Schema.CMFType.StorageFieldName_DomainEID, StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),
                        new StorageFieldInfo(Schema.Schema.CMFType.StorageFieldName_Name, StorageFieldType.StringAscii, 255, false, false, StorageCollationType.CaseInsensitive),

                        new StorageFieldInfo(Schema.Schema.CMFType.StorageFieldName_Title, StorageFieldType.StringUnicode, 255, true, false, StorageCollationType.CaseInsensitive),
                        new StorageFieldInfo(Schema.Schema.CMFType.StorageFieldName_Description, StorageFieldType.StringUnicode, 0, true, false, StorageCollationType.CaseInsensitive),

                        new StorageFieldInfo(Schema.Schema.CMFType.StorageFieldName_ModifiedDate, StorageFieldType.DateTime, 0, true, false, StorageCollationType.SYSTEMDEFAULT),            // Date/Time last modified
                        new StorageFieldInfo(Schema.Schema.CMFType.StorageFieldName_ModifiedUID, StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),                  // User last modified (not used yet, but may be implemented later)
                        new StorageFieldInfo(Schema.Schema.CMFType.StorageFieldName_AclId, StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),
                    }
            );
            this.AddTable(
                TABLENAME_SCHEMATA_PROPERTIES,
                new StorageFieldInfo[] {
                        new StorageFieldInfo("RowID", StorageFieldType.NumberInteger, 8, false, true, true, StorageCollationType.SYSTEMDEFAULT),        // Primary Key (Auto-Increment)
                        new StorageFieldInfo("SID", StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),                        // "Schema ID"
                        new StorageFieldInfo("PID", StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),                        // "Property ID"
                        new StorageFieldInfo("Order", StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT)              // "Collection Order"
                    }
            );
            this.AddTable(
                TABLENAME_SCHEMATA_PROPERTIES_SETTINGS,
                new StorageFieldInfo[] {
                        new StorageFieldInfo("RowID", StorageFieldType.NumberInteger, 4, false, true, StorageCollationType.SYSTEMDEFAULT),              // Primary Key
                        new StorageFieldInfo("SID", StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),                        // "Schema ID"
                        new StorageFieldInfo("PID", StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),                        // "Property ID"
                        new StorageFieldInfo("SettingsEID", StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),                // "Property Settings override EID"
                    }
            );


            this.AddTable(
                TABLENAME_CLASSES,
                new StorageFieldInfo[] {
                        new StorageFieldInfo(Class.CMFType.StorageFieldName_CID, StorageFieldType.Guid, 0, false, true, StorageCollationType.SYSTEMDEFAULT),                         // Primary Key "Class ID"
                        new StorageFieldInfo(Class.CMFType.StorageFieldName_DomainEID, StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),
                        new StorageFieldInfo(Class.CMFType.StorageFieldName_Name, StorageFieldType.StringAscii, 255, false, false, StorageCollationType.CaseInsensitive),

                        new StorageFieldInfo(Class.CMFType.StorageFieldName_BaseCID, StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),                     // Class ID of parent (base) class

                        new StorageFieldInfo(Class.CMFType.StorageFieldName_EntityTypeAssemblyName, StorageFieldType.StringAscii, 255, false, false, StorageCollationType.CaseInsensitive), // "Name of .Net Assembly for class instantiation"
                        new StorageFieldInfo(Class.CMFType.StorageFieldName_EntityTypeClassName, StorageFieldType.StringAscii, 255, false, false, StorageCollationType.CaseInsensitive),    // "Name of .Net Class for EntityType-derived factory class instantiation"

                        new StorageFieldInfo(Class.CMFType.StorageFieldName_EntityScope, StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),              // ENUM of: Global or Embedded
                        new StorageFieldInfo(Class.CMFType.StorageFieldName_IsAbstract, StorageFieldType.Boolean, 1, false, false, StorageCollationType.SYSTEMDEFAULT),              // TRUE if class is flagged Abstract

                        new StorageFieldInfo(Class.CMFType.StorageFieldName_Title, StorageFieldType.StringUnicode, 255, true, false, StorageCollationType.CaseInsensitive),
                        new StorageFieldInfo(Class.CMFType.StorageFieldName_Description, StorageFieldType.StringUnicode, 0, true, false, StorageCollationType.CaseInsensitive),

                        new StorageFieldInfo(Class.CMFType.StorageFieldName_ModifiedDate, StorageFieldType.DateTime, 0, true, false, StorageCollationType.SYSTEMDEFAULT),            // Date/Time last modified
                        new StorageFieldInfo(Class.CMFType.StorageFieldName_ModifiedUID, StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),                  // User last modified (not used yet, but may be implemented later)

                        new StorageFieldInfo(Class.CMFType.StorageFieldName_AclId, StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),                     // Class ID of parent (base) class
                    }
            );

            this.AddTable(
                TABLENAME_CLASSES_SCHEMATA,
                new StorageFieldInfo[] {
                        new StorageFieldInfo("RowID", StorageFieldType.NumberInteger, 8, false, true, true, StorageCollationType.SYSTEMDEFAULT),        // Primary Key (Auto-Increment)
                        new StorageFieldInfo("CID", StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),                        // "Class ID"
                        new StorageFieldInfo("SID", StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),                        // "Schema ID"
                        new StorageFieldInfo("Order", StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT)              // "Collection Order"
                    }
            );

            this.AddTable(
                TABLENAME_CLASSES_PROPERTIES_SETTINGS,
                new StorageFieldInfo[] {
                        new StorageFieldInfo(Class.CMFType.StorageFieldName_PropertiesSettings_RowID, StorageFieldType.NumberInteger, 8, false, true, true, StorageCollationType.SYSTEMDEFAULT),        // Primary Key (Auto-Increment)
                        new StorageFieldInfo(Class.CMFType.StorageFieldName_PropertiesSettings_CID, StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),                        // "Class ID"
                        new StorageFieldInfo(Class.CMFType.StorageFieldName_PropertiesSettings_PID, StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),                        // "Property ID"
                        new StorageFieldInfo(Class.CMFType.StorageFieldName_PropertiesSettings_SettingsEID, StorageFieldType.Guid, 0, false, false, StorageCollationType.SYSTEMDEFAULT),                // "Property Settings override EID"
                    }
            );




            this.AddTable(
                TABLENAME_ACLS,
                new StorageFieldInfo[] {
                        new StorageFieldInfo(Acl.CMFType.StorageFieldName_Id, StorageFieldType.Guid, 0, false, true, StorageCollationType.SYSTEMDEFAULT),                         // Primary Key "ACL ID"
                        new StorageFieldInfo(Acl.CMFType.StorageFieldName_InheritedPaths, StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),                   // Optional link to Parent ACL

                        new StorageFieldInfo(Acl.CMFType.StorageFieldName_ModifiedDate, StorageFieldType.DateTime, 0, true, false, StorageCollationType.SYSTEMDEFAULT),            // Date/Time last modified
                        new StorageFieldInfo(Acl.CMFType.StorageFieldName_ModifiedUID, StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT)                  // User last modified (not used yet, but may be implemented later)
                    }
            );

            this.AddTable(
                TABLENAME_ACLENTRIES,
                new StorageFieldInfo[] {
                        new StorageFieldInfo(AclEntry.CMFType.StorageFieldName_AclId, StorageFieldType.Guid, 0, false, true, StorageCollationType.SYSTEMDEFAULT),                             // "ACL ID" | Compound Primary Key Column 1
                        new StorageFieldInfo(AclEntry.CMFType.StorageFieldName_SubjectEid, StorageFieldType.Guid, 0, false, true, StorageCollationType.SYSTEMDEFAULT),                      // "Subject EID": User, group, role EID to grant permissions to | Compound Primary Key Column 2
                        new StorageFieldInfo(AclEntry.CMFType.StorageFieldName_PathIds, StorageFieldType.NumberInteger, 4, false, true, StorageCollationType.SYSTEMDEFAULT),                // Path IDs the entry can be used with. Default -1 (all)

                        new StorageFieldInfo(AclEntry.CMFType.GetStorageFieldName_PermissionsAllowed(0), StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),   // Bitmask of allowed permissions (32 available)
                        new StorageFieldInfo(AclEntry.CMFType.GetStorageFieldName_PermissionsAllowed(1), StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),   // Bitmask of allowed permissions (32 available)
                        new StorageFieldInfo(AclEntry.CMFType.GetStorageFieldName_PermissionsAllowed(2), StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),   // Bitmask of allowed permissions (32 available)
                        new StorageFieldInfo(AclEntry.CMFType.GetStorageFieldName_PermissionsAllowed(3), StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),   // Bitmask of allowed permissions (32 available)

                        new StorageFieldInfo(AclEntry.CMFType.GetStorageFieldName_PermissionsDenied(0), StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),    // Bitmask of denied permissions (32 available)
                        new StorageFieldInfo(AclEntry.CMFType.GetStorageFieldName_PermissionsDenied(1), StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),    // Bitmask of denied permissions (32 available)
                        new StorageFieldInfo(AclEntry.CMFType.GetStorageFieldName_PermissionsDenied(2), StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),    // Bitmask of denied permissions (32 available)
                        new StorageFieldInfo(AclEntry.CMFType.GetStorageFieldName_PermissionsDenied(3), StorageFieldType.NumberInteger, 4, false, false, StorageCollationType.SYSTEMDEFAULT),     // Bitmask of denied permissions (32 available)

                        new StorageFieldInfo(AclEntry.CMFType.StorageFieldName_ModifiedDate, StorageFieldType.DateTime, 0, true, false, StorageCollationType.SYSTEMDEFAULT),            // Date/Time last modified
                        new StorageFieldInfo(AclEntry.CMFType.StorageFieldName_ModifiedUID, StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),                  // User last modified (not used yet, but may be implemented later)
                    }
            );

            this.AddTable(
                TABLENAME_PERMISSIONS,
                new StorageFieldInfo[] {
                        new StorageFieldInfo("FieldIndex", StorageFieldType.NumberInteger, 4, false, true, StorageCollationType.SYSTEMDEFAULT),             // Field Index (0 ... 3) | Compound Primary Key Column 1
                        new StorageFieldInfo("BitIndex", StorageFieldType.NumberInteger, 4, false, true, StorageCollationType.SYSTEMDEFAULT),               // Bit Position (within field) for on/off data | Compound Primary Key Column 2

                        new StorageFieldInfo("Title", StorageFieldType.StringUnicode, 255, true, false, StorageCollationType.CaseInsensitive),
                        new StorageFieldInfo("Description", StorageFieldType.StringUnicode, 0, true, false, StorageCollationType.CaseInsensitive),

                        new StorageFieldInfo("ModifiedDate", StorageFieldType.DateTime, 0, true, false, StorageCollationType.SYSTEMDEFAULT),            // Date/Time last modified
                        new StorageFieldInfo("ModifiedUID", StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT),                  // User last modified (not used yet, but may be implemented later)
                    }
            );

            this.AddTable(
                TABLENAME_ACLPATHS,
                new StorageFieldInfo[] {
                        new StorageFieldInfo(AclPath.StorageFieldName_Id, StorageFieldType.NumberInteger, 4, false, true, StorageCollationType.SYSTEMDEFAULT),                         // Primary Key "ACL ID"
                        new StorageFieldInfo(AclPath.StorageFieldName_LabelUp, StorageFieldType.StringUnicode, 255, false, false, StorageCollationType.SYSTEMDEFAULT),                   // Label for "upward" relationship
                        new StorageFieldInfo(AclPath.StorageFieldName_LabelDown, StorageFieldType.StringUnicode, 255, false, false, StorageCollationType.SYSTEMDEFAULT),                   // Label for "downward" relationship
                        new StorageFieldInfo(AclPath.StorageFieldName_Description, StorageFieldType.StringUnicode, 0, true, false, StorageCollationType.SYSTEMDEFAULT),                // Long Description

                        new StorageFieldInfo(AclPath.StorageFieldName_ModifiedDate, StorageFieldType.DateTime, 0, true, false, StorageCollationType.SYSTEMDEFAULT),            // Date/Time last modified
                        new StorageFieldInfo(AclPath.StorageFieldName_ModifiedUID, StorageFieldType.Guid, 0, true, false, StorageCollationType.SYSTEMDEFAULT)                  // User last modified (not used yet, but may be implemented later)
                    }
            );

            return OperationResult.Success;
        }


        protected override OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            CMFSystem system = environment.System;

            // STEP 1: Create core data that cannot be built using normal calls to 
            //         initialise and save CMF Objects
                var result = DoInitializeCoreData(environment, status);
                if (!result.IsSuccess())
                    return result;


                // STEP 2: Create CMF Permissions
                OperationResult permissionsResult = InitializeSchema(new Permission.CMFType(environment.System), status, environment);
                if (!permissionsResult.IsSuccess())
                    throw new Exception("Error creating core CMF permissions");

                // STEP 3: Create CMF Acl Paths
                OperationResult aclPathsResult = InitializeSchema(new AclPath.CMFType(environment.System), status, environment);
                if (!aclPathsResult.IsSuccess())
                    throw new Exception("Error creating core CMF ACL Paths");


            // STEP 3: Initialise Properties, Schemata, and Classes
                // 3a) PropertySettings Classes
                    // SimplePropertySettings entity class
                    InitializeEntityType<SimplePropertySettings.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);   // Do not initialise associated settings yet

                    // CollectionPropertySettings
                    InitializeEntityType<CollectionPropertySettings.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);   // Do not initialise associated settings yet

                // 3b) ValueSettings Classes
                    InitializeEntityType<ValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);         // Do not initialise associated settings yet

                        InitializeEntityType<NumericRangeValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);  // Do not initialise associated settings yet
                        InitializeEntityType<NumericValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);  // Do not initialise associated settings yet

                        InitializeEntityType<EntityValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);  // Do not initialise associated settings yet

                        InitializeEntityType<EnumValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);  // Do not initialise associated settings yet
                        InitializeEntityType<StringValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);  // Do not initialise associated settings yet
                        InitializeEntityType<BooleanValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);  // Do not initialise associated settings yet

                // 3c) NamedValue entity class
                    InitializeEntityType<PropertySettingsNamedValue.EntityType>(status, environment);

                // 3d) Container class
                    InitializeEntityType<Container.EntityType>(status, environment);

                // 3e) User Class
                    InitializeEntityType<Subject.EntityType>(status, environment);
                        InitializeEntityType<Role.EntityType>(status, environment);
                        new SubjectParentsSchema().InitializeStorage(this.Id, status, environment);
                        InitializeEntityType<User.EntityType>(status, environment);


            // STEP 4: Initialise property settings (now that all required schema objects are in place)
                InitializeEntityType<ValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings);

                    InitializeEntityType<NumericRangeValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings);
                    InitializeEntityType<NumericValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings);

                    InitializeEntityType<EntityValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings);

                    InitializeEntityType<EnumValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings);
                    InitializeEntityType<StringValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings);  // Do not initialise associated settings yet
                    InitializeEntityType<BooleanValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings);  // Do not initialise associated settings yet


                InitializeEntityType<Entity.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);

                    InitializeEntityType<TitledEntity.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);

                        InitializeEntityType<PropertySettings.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);

                            InitializeEntityType<SimplePropertySettings.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                            InitializeEntityType<CollectionPropertySettings.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);

                        InitializeEntityType<ValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.ValueSettings);

                            InitializeEntityType<NumericRangeValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.ValueSettings);
                            InitializeEntityType<NumericValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.ValueSettings);

                            InitializeEntityType<EntityValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.ValueSettings);

                            InitializeEntityType<EnumValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.ValueSettings);
                            InitializeEntityType<StringValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.ValueSettings); 
                            InitializeEntityType<BooleanValueSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.ValueSettings);
                
            // STEP 5: Property initialise root domain
                environment.Root.LoadRoot(forceLoadBeforeSchemaInitialized:true);
                var rootDomain = environment.Root;
                rootDomain.Title = "System";
                rootDomain.Description = "The System is the top level entity, under which all other entities are created";
                rootDomain.Save();

            // STEP 5: Initialise ACLs on key objects
                DoInitializeSecurity(environment);

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }


        private OperationResult DoInitializeCoreData(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Create tables and indexes, aborting on failure
                OperationResult result = base.DoInitialize(environment, status);
                if ((result & OperationResult.Failure) == OperationResult.Failure)
                    return result;
                
            // STEP 2: Initialise working values
                var system = environment.System;
                StorageDevice device = environment.StorageDevice;
                DateTime dtNow = DateTime.UtcNow;

            // STEP 3: Create Entity Schema
                #region Entity Schema

                // Entity Class
                device.Create(
                    null,
                    new RowCreateArgs(
                        Table_Classes,
                        new FieldValueCollection(9)
                        {
                            { Table_Classes.GetField("CID"), Entity.EntityType.CMF_CLASSID },
                            { Table_Classes.GetField("DomainEID"), Domain.RootDomainId },
                            { Table_Classes.GetField("Name"), Entity.EntityType.CMF_CLASSNAME },

                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityTypeAssemblyName), typeof(Entity.EntityType).GetCLRAssemblyName() },
                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityTypeClassName), typeof(Entity.EntityType).GetCLRClassName() },

                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityScope), EntityScope.Global},
                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_IsAbstract), false },

                            { Table_Classes.GetField("Title"), "Entity" },
                            { Table_Classes.GetField("Description"), "Base class for all entities" },

                            { Table_Classes.GetField("ModifiedDate"), dtNow },
                            { Table_Classes.GetField("ModifiedUID"), User.SystemUserId }
                        }
                    )
                );

                #endregion // Entity Schema


            // STEP 4: Create Title Schema
                #region Title Schema
                    // Title Property
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_Properties,
                            new FieldValueCollection(9)
                            {
                                { Table_Properties.GetField("PID"), TitledEntity.EntityType.PROPID_Title },
                                { Table_Properties.GetField("DomainEID"), Domain.RootDomainId },
                                { Table_Properties.GetField("Name"), TitledEntity.EntityType.PROPNAME_Title },

                                { Table_Properties.GetField("IsPersistable"), true },
                                { Table_Properties.GetField("Scope"), PropertyScope.Entity },
                                { Table_Properties.GetField("StorageType"), PropertyStorageType.CustomStorage },
                                { Table_Properties.GetField("CLRPropertyName"), "" },

                                { Table_Properties.GetField("PropertyTypeID"), SimplePropertyType.Instance.Id },
                                { Table_Properties.GetField("ValueTypeID"), ValueTypes.String.Id },

                                { Table_Properties.GetField("ModifiedDate"), dtNow },
                                { Table_Properties.GetField("ModifiedUID"), User.SystemUserId }
                            }
                        )
                    );

                    // Description Property
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_Properties,
                            new FieldValueCollection(9)
                            {
                                { Table_Properties.GetField("PID"), TitledEntity.EntityType.PROPID_Description },
                                { Table_Properties.GetField("DomainEID"), Domain.RootDomainId },
                                { Table_Properties.GetField("Name"), TitledEntity.EntityType.PROPNAME_Description },

                                { Table_Properties.GetField("IsPersistable"), true },
                                { Table_Properties.GetField("Scope"), PropertyScope.Entity },
                                { Table_Properties.GetField("StorageType"), PropertyStorageType.CustomStorage },
                                { Table_Properties.GetField("CLRPropertyName"), "" },

                                { Table_Properties.GetField("PropertyTypeID"), SimplePropertyType.Instance.Id },
                                { Table_Properties.GetField("ValueTypeID"), ValueTypes.String.Id },

                                { Table_Properties.GetField("ModifiedDate"), dtNow },
                                { Table_Properties.GetField("ModifiedUID"), User.SystemUserId }
                            }
                        )
                    );

                    // Meta.Title Schema
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_Schemata,
                            new FieldValueCollection(7)
                            {
                                { Table_Schemata.GetField("SID"), TitledEntity.EntityType.CMF_SCHEMAID_Title },
                                { Table_Schemata.GetField("DomainEID"), Domain.RootDomainId },
                                { Table_Schemata.GetField("Name"), TitledEntity.EntityType.CMF_SCHEMANAME_Title },

                                { Table_Schemata.GetField("Title"), "Title" },
                                { Table_Schemata.GetField("Description"), "Defines User-friendly title and description properties" },

                                { Table_Schemata.GetField("ModifiedDate"), dtNow },
                                { Table_Schemata.GetField("ModifiedUID"), User.SystemUserId }
                            }
                        )
                    );

                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_SchemataProperties,
                            new FieldValueCollection(3)
                            {
                                { Table_SchemataProperties.GetField("SID"), TitledEntity.EntityType.CMF_SCHEMAID_Title },
                                { Table_SchemataProperties.GetField("PID"), TitledEntity.EntityType.PROPID_Title },
                                { Table_SchemataProperties.GetField("Order"), 0 },
                            }
                        )
                    );

                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_SchemataProperties,
                            new FieldValueCollection(3)
                            {
                                { Table_SchemataProperties.GetField("SID"), TitledEntity.EntityType.CMF_SCHEMAID_Title },
                                { Table_SchemataProperties.GetField("PID"), TitledEntity.EntityType.PROPID_Description },
                                { Table_SchemataProperties.GetField("Order"), 0 },
                            }
                        )
                    );


                    // TitledEntity Class
                    device.Create(
                        null,
                        new RowCreateArgs(
                            Table_Classes,
                            new FieldValueCollection(10)
                            {
                                { Table_Classes.GetField("CID"), TitledEntity.EntityType.CMF_CLASSID },
                                { Table_Classes.GetField("DomainEID"), Domain.RootDomainId },
                                { Table_Classes.GetField("Name"), TitledEntity.EntityType.CMF_CLASSNAME },

                                { Table_Classes.GetField(Class.CMFType.StorageFieldName_BaseCID), Entity.EntityType.CMF_CLASSID },

                                { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityTypeAssemblyName), typeof(TitledEntity.EntityType).GetCLRAssemblyName() },
                                { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityTypeClassName), typeof(TitledEntity.EntityType).GetCLRClassName() },

                                { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityScope), EntityScope.Global},
                                { Table_Classes.GetField(Class.CMFType.StorageFieldName_IsAbstract), false },

                                { Table_Classes.GetField("Title"), "Titled Entity" },
                                { Table_Classes.GetField("Description"), "Entity base type with a basic implementation of the Meta.Title schema" },

                                { Table_Classes.GetField("ModifiedDate"), dtNow },
                                { Table_Classes.GetField("ModifiedUID"), User.SystemUserId }
                            }
                        )
                    );

                    // Add Title Schema to TitledEntity
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_ClassesSchemata,
                            new FieldValueCollection(3)
                            {
                                { Table_ClassesSchemata.GetField("CID"), TitledEntity.EntityType.CMF_CLASSID },
                                { Table_ClassesSchemata.GetField("SID"), TitledEntity.EntityType.CMF_SCHEMAID_Title },
                                { Table_ClassesSchemata.GetField("Order"), 0 },
                            }
                        )
                    );
                #endregion // Title Schema


            // STEP 5: Create Domain Schema
                #region Domain Schema

                // Domain Class
                device.Create(
                    null,
                    new RowCreateArgs(
                        Table_Classes,
                        new FieldValueCollection(9)
                        {
                            { Table_Classes.GetField("CID"), Domain.EntityType.CMF_CLASSID },
                            { Table_Classes.GetField("DomainEID"), Domain.RootDomainId },
                            { Table_Classes.GetField("Name"), Domain.EntityType.CMF_CLASSNAME },

                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_BaseCID), TitledEntity.EntityType.CMF_CLASSID },

                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityTypeAssemblyName), typeof(Domain.EntityType).GetCLRAssemblyName() },
                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityTypeClassName), typeof(Domain.EntityType).GetCLRClassName() },

                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityScope), EntityScope.Global},
                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_IsAbstract), false },

                            { Table_Classes.GetField("Title"), "Domain" },
                            { Table_Classes.GetField("Description"), "A Domain provides a namespace within the Content Management Framework. Different entities with the same unique name may exist in separate domains. This provides a means to host multiple \"applications\" within the one system." },

                            { Table_Classes.GetField("ModifiedDate"), dtNow },
                            { Table_Classes.GetField("ModifiedUID"), User.SystemUserId }
                        }
                    )
                );

                #endregion // Domain Schema


            // STEP 6: Create PropertySettings Schema
                #region PropertySettings Schema

                    // IsUserVisible Property
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_Properties,
                            new FieldValueCollection(10)
                            {
                                { Table_Properties.GetField("PID"), PropertySettings.EntityType.PROPID_IsUserVisible },
                                { Table_Properties.GetField("DomainEID"), Domain.RootDomainId },
                                { Table_Properties.GetField("Name"), PropertySettings.EntityType.PROPNAME_IsUserVisible },

                                { Table_Properties.GetField("IsPersistable"), true },
                                { Table_Properties.GetField("Scope"), PropertyScope.Entity },
                                { Table_Properties.GetField("StorageType"), PropertyStorageType.CustomStorage },
                                { Table_Properties.GetField("CLRPropertyName"), "" },

                                { Table_Properties.GetField("PropertyTypeID"), SimplePropertyType.Instance.Id },
                                { Table_Properties.GetField("ValueTypeID"), ValueTypes.Boolean.Id },

                                { Table_Properties.GetField("ModifiedDate"), dtNow },
                                { Table_Properties.GetField("ModifiedUID"), User.SystemUserId }
                            }
                        )
                    );

                    // IsUserEditable Property
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_Properties,
                            new FieldValueCollection(10)
                            {
                                { Table_Properties.GetField("PID"), PropertySettings.EntityType.PROPID_IsUserEditable },
                                { Table_Properties.GetField("DomainEID"), Domain.RootDomainId },
                                { Table_Properties.GetField("Name"), PropertySettings.EntityType.PROPNAME_IsUserEditable },

                                { Table_Properties.GetField("IsPersistable"), true },
                                { Table_Properties.GetField("Scope"), PropertyScope.Entity },
                                { Table_Properties.GetField("StorageType"), PropertyStorageType.CustomStorage },
                                { Table_Properties.GetField("CLRPropertyName"), "" },

                                { Table_Properties.GetField("PropertyTypeID"), SimplePropertyType.Instance.Id },
                                { Table_Properties.GetField("ValueTypeID"), ValueTypes.Boolean.Id },

                                { Table_Properties.GetField("ModifiedDate"), dtNow },
                                { Table_Properties.GetField("ModifiedUID"), User.SystemUserId }
                            }
                        )
                    );

                    // IsReadOnly Property
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_Properties,
                            new FieldValueCollection(10)
                            {
                                { Table_Properties.GetField("PID"), PropertySettings.EntityType.PROPID_IsReadOnly },
                                { Table_Properties.GetField("DomainEID"), Domain.RootDomainId },
                                { Table_Properties.GetField("Name"), PropertySettings.EntityType.PROPNAME_IsReadOnly },

                                { Table_Properties.GetField("IsPersistable"), true },
                                { Table_Properties.GetField("Scope"), PropertyScope.Entity },
                                { Table_Properties.GetField("StorageType"), PropertyStorageType.CustomStorage },
                                { Table_Properties.GetField("CLRPropertyName"), "" },

                                { Table_Properties.GetField("PropertyTypeID"), SimplePropertyType.Instance.Id },
                                { Table_Properties.GetField("ValueTypeID"), ValueTypes.Boolean.Id },

                                { Table_Properties.GetField("ModifiedDate"), dtNow },
                                { Table_Properties.GetField("ModifiedUID"), User.SystemUserId }
                            }
                        )
                    );

                    // IsGroupSettable Property
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_Properties,
                            new FieldValueCollection(10)
                            {
                                { Table_Properties.GetField("PID"), PropertySettings.EntityType.PROPID_IsGroupSettable },
                                { Table_Properties.GetField("DomainEID"), Domain.RootDomainId },
                                { Table_Properties.GetField("Name"), PropertySettings.EntityType.PROPNAME_IsGroupSettable },

                                { Table_Properties.GetField("IsPersistable"), true },
                                { Table_Properties.GetField("Scope"), PropertyScope.Entity },
                                { Table_Properties.GetField("StorageType"), PropertyStorageType.CustomStorage },
                                { Table_Properties.GetField("CLRPropertyName"), "" },

                                { Table_Properties.GetField("PropertyTypeID"), SimplePropertyType.Instance.Id },
                                { Table_Properties.GetField("ValueTypeID"), ValueTypes.Boolean.Id },

                                { Table_Properties.GetField("ModifiedDate"), dtNow },
                                { Table_Properties.GetField("ModifiedUID"), User.SystemUserId }
                            }
                        )
                    );

                    // DisplaySuggestion Property
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_Properties,
                            new FieldValueCollection(10)
                            {
                                { Table_Properties.GetField("PID"), PropertySettings.EntityType.PROPID_DisplaySuggestion },
                                { Table_Properties.GetField("DomainEID"), Domain.RootDomainId },
                                { Table_Properties.GetField("Name"), PropertySettings.EntityType.PROPNAME_DisplaySuggestion },

                                { Table_Properties.GetField("IsPersistable"), true },
                                { Table_Properties.GetField("Scope"), PropertyScope.Entity },
                                { Table_Properties.GetField("StorageType"), PropertyStorageType.CustomStorage },
                                { Table_Properties.GetField("CLRPropertyName"), "" },

                                { Table_Properties.GetField("PropertyTypeID"), SimplePropertyType.Instance.Id },
                                { Table_Properties.GetField("ValueTypeID"), ValueTypes.Enum.Id },

                                { Table_Properties.GetField("ModifiedDate"), dtNow },
                                { Table_Properties.GetField("ModifiedUID"), User.SystemUserId }
                            }
                        )
                    );


                    // PropertySettings Schema
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_Schemata,
                            new FieldValueCollection(7)
                            {
                                { Table_Schemata.GetField(Schema.Schema.CMFType.StorageFieldName_SID), PropertySettings.EntityType.CMF_SCHEMAID_PropertySettings },
                                { Table_Schemata.GetField(Schema.Schema.CMFType.StorageFieldName_DomainEID), Domain.RootDomainId },
                                { Table_Schemata.GetField(Schema.Schema.CMFType.StorageFieldName_Name), PropertySettings.EntityType.CMF_CLASSNAME },

                                { Table_Schemata.GetField(Schema.Schema.CMFType.StorageFieldName_Title), "Property Settings" },
                                { Table_Schemata.GetField(Schema.Schema.CMFType.StorageFieldName_Description), "Core properties for property configuration" },

                                { Table_Schemata.GetField(Schema.Schema.CMFType.StorageFieldName_ModifiedDate), dtNow },
                                { Table_Schemata.GetField(Schema.Schema.CMFType.StorageFieldName_ModifiedUID), User.SystemUserId }
                            }
                        )
                    );

                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_SchemataProperties,
                            new FieldValueCollection(3)
                            {
                                { Table_SchemataProperties.GetField("SID"), PropertySettings.EntityType.CMF_SCHEMAID_PropertySettings },
                                { Table_SchemataProperties.GetField("PID"), PropertySettings.EntityType.PROPID_IsUserVisible },
                                { Table_SchemataProperties.GetField("Order"), 0 },
                            }
                        )
                    );
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_SchemataProperties,
                            new FieldValueCollection(3)
                            {
                                { Table_SchemataProperties.GetField("SID"), PropertySettings.EntityType.CMF_SCHEMAID_PropertySettings },
                                { Table_SchemataProperties.GetField("PID"), PropertySettings.EntityType.PROPID_IsUserEditable },
                                { Table_SchemataProperties.GetField("Order"), 1 },
                            }
                        )
                    );
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_SchemataProperties,
                            new FieldValueCollection(3)
                            {
                                { Table_SchemataProperties.GetField("SID"), PropertySettings.EntityType.CMF_SCHEMAID_PropertySettings },
                                { Table_SchemataProperties.GetField("PID"), PropertySettings.EntityType.PROPID_IsReadOnly },
                                { Table_SchemataProperties.GetField("Order"), 2 },
                            }
                        )
                    );
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_SchemataProperties,
                            new FieldValueCollection(3)
                            {
                                { Table_SchemataProperties.GetField("SID"), PropertySettings.EntityType.CMF_SCHEMAID_PropertySettings },
                                { Table_SchemataProperties.GetField("PID"), PropertySettings.EntityType.PROPID_IsGroupSettable },
                                { Table_SchemataProperties.GetField("Order"), 3 },
                            }
                        )
                    );
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_SchemataProperties,
                            new FieldValueCollection(3)
                            {
                                { Table_SchemataProperties.GetField("SID"), PropertySettings.EntityType.CMF_SCHEMAID_PropertySettings },
                                { Table_SchemataProperties.GetField("PID"), PropertySettings.EntityType.PROPID_DisplaySuggestion },
                                { Table_SchemataProperties.GetField("Order"), 4 },
                            }
                        )
                    );
            

                    // PropertySettings Class
                    device.Create(
                        null,
                        new RowCreateArgs(
                            Table_Classes,
                            new FieldValueCollection(10)
                            {
                                { Table_Classes.GetField("CID"), PropertySettings.EntityType.CMF_CLASSID },
                                { Table_Classes.GetField("DomainEID"), Domain.RootDomainId },
                                { Table_Classes.GetField("Name"), PropertySettings.EntityType.CMF_CLASSNAME },

                                { Table_Classes.GetField(Class.CMFType.StorageFieldName_BaseCID), TitledEntity.EntityType.CMF_CLASSID },

                                { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityTypeAssemblyName), typeof(PropertySettings.EntityType).GetCLRAssemblyName() },
                                { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityTypeClassName), typeof(PropertySettings.EntityType).GetCLRClassName() },

                                { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityScope), EntityScope.Global},
                                { Table_Classes.GetField(Class.CMFType.StorageFieldName_IsAbstract), true },

                                { Table_Classes.GetField("Title"), "Property Settings" },
                                { Table_Classes.GetField("Description"), "Base class for defining CMF Property Settings" },

                                { Table_Classes.GetField("ModifiedDate"), dtNow },
                                { Table_Classes.GetField("ModifiedUID"), User.SystemUserId }
                            }
                        )
                    );


                    // Add Property Settings Schema to PropertySettings class
                    environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            Table_ClassesSchemata,
                            new FieldValueCollection(3)
                            {
                                { Table_ClassesSchemata.GetField("CID"), PropertySettings.EntityType.CMF_CLASSID },
                                { Table_ClassesSchemata.GetField("SID"), PropertySettings.EntityType.CMF_SCHEMAID_PropertySettings },
                                { Table_ClassesSchemata.GetField("Order"), 0 },
                            }
                        )
                    );
            #endregion // PropertySettings Schema


            // STEP 7: Create Subject Schema
                #region Subject Schema
                device.Create(
                    null,
                    new RowCreateArgs(
                        Table_Classes,
                        new FieldValueCollection(10)
                        {
                            { Table_Classes.GetField("CID"), Subject.EntityType.CMF_ClassId },
                            { Table_Classes.GetField("DomainEID"), Domain.RootDomainId },
                            { Table_Classes.GetField("Name"), Subject.EntityType.CMF_ClassName },

                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_BaseCID), TitledEntity.EntityType.CMF_CLASSID },

                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityTypeAssemblyName), typeof(Subject.EntityType).GetCLRAssemblyName() },
                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityTypeClassName), typeof(Subject.EntityType).GetCLRClassName() },

                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityScope), EntityScope.Global},
                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_IsAbstract), true },

                            { Table_Classes.GetField("Title"), "Access Control Subject" },
                            { Table_Classes.GetField("Description"), "An Access Control Subject is an entity to which permissions can be granted, such as a user, group or role." },

                            { Table_Classes.GetField("ModifiedDate"), dtNow },
                            { Table_Classes.GetField("ModifiedUID"), User.SystemUserId }
                        }
                    )
                );
                #endregion // Subject Schema

            // STEP 8: Create User Schema
                #region User Schema
                device.Create(
                    null,
                    new RowCreateArgs(
                        Table_Classes,
                        new FieldValueCollection(10)
                        {
                            { Table_Classes.GetField("CID"), User.EntityType.CMF_ClassId },
                            { Table_Classes.GetField("DomainEID"), Domain.RootDomainId },
                            { Table_Classes.GetField("Name"), User.EntityType.CMF_ClassName },

                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_BaseCID), Subject.EntityType.CMF_ClassId },

                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityTypeAssemblyName), typeof(User.EntityType).GetCLRAssemblyName() },
                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityTypeClassName), typeof(User.EntityType).GetCLRClassName() },

                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_EntityScope), EntityScope.Global},
                            { Table_Classes.GetField(Class.CMFType.StorageFieldName_IsAbstract), false },

                            { Table_Classes.GetField("Title"), "User" },
                            { Table_Classes.GetField("Description"), "User Account" },

                            { Table_Classes.GetField("ModifiedDate"), dtNow },
                            { Table_Classes.GetField("ModifiedUID"), User.SystemUserId }
                        }
                    )
                );
                #endregion // User Schema

            // STEP 9: Create Core Entities
                #region Core Entities

                #region Root Domain
                // 2a) Manually create Root Domain Entity
                // Entity Info
                device.Create(
                    null,
                    new RowCreateArgs(
                        Table_Entities,
                        new FieldValueCollection(3)
                            {
                                { Table_Entities.GetField("EID"), Domain.RootDomainId },
                                { Table_Entities.GetField("ActiveRID"), RID_ROOTDOMAIN },
                                { Table_Entities.GetField("CreatedDate"), dtNow }
                            }
                    )
                );

                // Entity Revision Info
                device.Create(
                    null,
                    new RowCreateArgs(
                        Table_EntitiesRevisions,
                        new FieldValueCollection(9)
                            {
                                { Table_EntitiesRevisions.GetField("EID"), Domain.RootDomainId },
                                { Table_EntitiesRevisions.GetField("RID"), RID_ROOTDOMAIN },
                                { Table_EntitiesRevisions.GetField("ACLID"), null },
                                { Table_EntitiesRevisions.GetField("DomainEID"), Domain.RootDomainId },
                                { Table_EntitiesRevisions.GetField("Name"), Domain.RootDomainName },
                                { Table_EntitiesRevisions.GetField("ClassID"), Domain.EntityType.CMF_CLASSID },
                                { Table_EntitiesRevisions.GetField("OwnerUID"), User.SystemUserId },
                                { Table_EntitiesRevisions.GetField("ModifiedDate"), dtNow },
                                { Table_EntitiesRevisions.GetField("ModifiedUID"), User.SystemUserId }
                            }
                    )
                );
                #endregion // Root Domain

                #region System User
                // 2b) Manually create System User
                var systemUserRID = new Guid("AE536E0D-A11A-4FCF-8AC0-A409B396F267");
                // Entity Info
                device.Create(
                    null,
                    new RowCreateArgs(
                        Table_Entities,
                        new FieldValueCollection(3)
                            {
                                { Table_Entities.GetField("EID"), User.SystemUserId },
                                { Table_Entities.GetField("ActiveRID"), systemUserRID },
                                { Table_Entities.GetField("CreatedDate"), dtNow }
                            }
                    )
                );

                // Entity Revision Info
                device.Create(
                    null,
                    new RowCreateArgs(
                        Table_EntitiesRevisions,
                        new FieldValueCollection(9)
                            {
                                { Table_EntitiesRevisions.GetField("EID"), User.SystemUserId },
                                { Table_EntitiesRevisions.GetField("RID"), systemUserRID },
                                { Table_EntitiesRevisions.GetField("ACLID"), null },
                                { Table_EntitiesRevisions.GetField("DomainEID"), Domain.RootDomainId },
                                { Table_EntitiesRevisions.GetField("Name"), "User/System" },
                                { Table_EntitiesRevisions.GetField("ClassID"), User.EntityType.CMF_ClassId },
                                { Table_EntitiesRevisions.GetField("OwnerUID"), User.SystemUserId },
                                { Table_EntitiesRevisions.GetField("ModifiedDate"), dtNow },
                                { Table_EntitiesRevisions.GetField("ModifiedUID"), User.SystemUserId }
                            }
                    )
                );
                #endregion // System User

                #endregion // Core Entities


            //var entityClass = environment.Classes[Entity.EntityType.CMF_CLASSID];
            //var titledEntityClass = environment.Classes[TitledEntity.EntityType.CMF_CLASSID];
            //var domainClass = environment.Classes[CMFSystem.CLASSID_DOMAIN];
            



            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }


        private void DoInitializeSecurity(CMFEnvironment environment)
        {
            ISecurableObject target;
            Acl targetAcl;

            var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


            #region System Domain Permissions

            target = environment.Root;
            targetAcl = Acl.GetOrCreateAcl(target);

            targetAcl.GrantPermissions(
                Role.EveryoneRoleId,
                new[]
                {
                    CMFPermissions.Traverse,
                    CMFPermissions.Read,
                },
                AclPath.CMFType.AclPathIdValue_Object
            );

            targetAcl.Save(recursiveSaveArgs);
            #endregion // System Domain Permissions



            #region Default Entity Permissions

            target = environment.Classes[Entity.EntityType.CMF_CLASSID];
            targetAcl = Acl.GetOrCreateAcl(target);

            targetAcl.GrantPermissions(
                Role.CreatorOwnerRoleId,
                new[]
                {
                    CMFPermissions.Traverse,
                    CMFPermissions.Read,
                    CMFPermissions.Write,
                    CMFPermissions.Delegate,
                    CMFPermissions.TakeOwnership,
                },
                AclPath.CMFType.AclPathIdValue_EntityClassInstances
            );

            targetAcl.Save(recursiveSaveArgs);
            #endregion // Default Entity Permissions


            #region Owner Access to their own user account

            target = environment.Classes[User.EntityType.CMF_ClassId];
            targetAcl = Acl.GetOrCreateAcl(target);

            targetAcl.GrantPermissions(
                Role.CreatorOwnerRoleId,
                new[]
                {
                    CMFPermissions.Traverse,
                    CMFPermissions.Read,
                    CMFPermissions.Write,
                    CMFPermissions.Delete,      // Delete is not included for all entity owners
                    CMFPermissions.Delegate,
                    CMFPermissions.TakeOwnership,
                },
                AclPath.CMFType.AclPathIdValue_EntityClassInstances | AclPath.CMFType.AclPathIdValue_ObjectChildren
            );
            targetAcl.Save(recursiveSaveArgs);


            #endregion // Owner Access to their own user account

        }


        #endregion
    }
}