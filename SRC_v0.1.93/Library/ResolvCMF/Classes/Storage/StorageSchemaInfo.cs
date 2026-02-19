using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;

namespace Resolv.CMF.Storage
{
    [Flags]
    public enum StorageSchemaStatus
    {
        UNKNOWN = 0,

        // No version of this schema exists in the storage device
        NonExistent = 0x1,

        // Some version of this schema is defined in the storage device
        Exists = 0x2,

        // Existing version of this schema (defined in the storage device) is compatible with this schema
        ExistingVersionCompatible = 0x4,

        // Existing version may not be compatible with this schema, but an upgrade path is supported
        ExistingVersionUpgradable = 0x8,

        // Existing version of this schema (defined in the storage device) exactly matches this schema
        ExistingVersionCurrent = 0x10,

        // Existing version of the schema (defined in the storage device) is an earlier version than this one
        ExistingVersionPrevious = 0x20,

        // Existing version of the schema (defined in the storage device) is a later version of this one (check ExistingVersionCompatible flag to see whether it matches)
        ExistingVersionLater = 0x40

    }



    public struct StorageSchemaStatusInfo
    {

        #region Static Helper Methods


        #endregion

        #region Constructors

        /// <summary>
        /// Calculates schema status based on existing and required version identifiers
        /// </summary>
        /// <param name="schemaCollection"></param>
        /// <param name="existingVersion"></param>
        /// <param name="requiredVersion"></param>
        public StorageSchemaStatusInfo(StorageSchemaInfoCollection schemaCollection, StorageSchemaIdentifier existingVersion, StorageSchemaIdentifier requiredVersion)
            : this()
        {
            this.Status = schemaCollection.GetSchemaStatus(existingVersion, requiredVersion);
            this.ExistingVersion = existingVersion;
            this.RequiredVersion = requiredVersion;
        }


        public StorageSchemaStatusInfo(StorageSchemaStatus status, StorageSchemaIdentifier existingVersion, StorageSchemaIdentifier requiredVersion) : this()
        {
            this.Status = status;
            this.ExistingVersion = existingVersion;
            this.RequiredVersion = requiredVersion;
        }

        public StorageSchemaStatus Status { get; private set; }

        #endregion // Constructors


        public bool IsEmpty
        {
            get
            {
                if (this.Status == StorageSchemaStatus.UNKNOWN)
                    return true;

                if (this.RequiredVersion.IsEmpty)
                    return true;

                return false;
            }
        }

        /// <summary>
        /// Gets the current version of the schema contained in the StorageDevice
        /// </summary>
        public StorageSchemaIdentifier ExistingVersion { get; private set; }

        /// <summary>
        /// Gets the version of the schema required by the CMFSystem
        /// </summary>
        public StorageSchemaIdentifier RequiredVersion { get; private set; }


        /// <summary>
        /// Returns TRUE if this schema (or any other version of it) exists in the database
        /// </summary>
        public bool Exists { get { return this.Status.HasFlag(StorageSchemaStatus.Exists); } }


        /// <summary>
        /// Returns TRUE if the exact schema exists in the storage device
        /// </summary>
        public bool ExistingVersionIsCurrent
        {
            get { return this.Exists && this.Status.HasFlag(StorageSchemaStatus.ExistingVersionCurrent); }
        }


        /// <summary>
        /// Returns TRUE if the schema, or a compatible schema, exists in the storage device
        /// </summary>
        public bool ExistingVersionIsCompatible
        {
            get { return this.Exists && this.Status.HasFlag(StorageSchemaStatus.ExistingVersionCompatible); }
        }

    }


    public struct StorageSchemaIdentifier : IEquatable<StorageSchemaIdentifier>
    {
        public static readonly StorageSchemaIdentifier Empty = new StorageSchemaIdentifier();


        public StorageSchemaIdentifier(string name, int version, int versionCompatible) 
            : this()
        {
            if (versionCompatible > version)
                throw new ArgumentException("Backwards compatible version number cannot be greater than this version number", "versionCompatible");

            this.Name = name;
            this.Version = version;
            this.VersionCompatible = versionCompatible;
        }

        public bool IsEmpty
        {
            get
            {
                return string.IsNullOrEmpty(this.Name) && this.Version == 0 && this.VersionCompatible == 0;
            }
        }

        public string Name
        {
            get;
            private set;
        }

        public int Version
        {
            get;
            private set;
        }

        public int VersionCompatible
        {
            get;
            private set;
        }

        public override string ToString()
        {
            return GetSchemaVID(this.Name, this.Version);
        }

        // TODO: Implement this
        /*
        public bool IsCompatibleWith(StorageSchemaIdentifier id)
        {
            if (!AreCorrespondingSchema(this, id))
                return false;

            if (
                (this.VersionCompatible > id.Version)
                || (this.Version)
        }
        */



        // TODO: Implement overrides for equality test and < > operators


        #region Static Helper Methods

        /// <summary>
        /// Returns true if the two schema identifiers refer to the same schema (even if they refer to different versions of the schema)
        /// </summary>
        /// <param name="id1"></param>
        /// <param name="id2"></param>
        /// <returns></returns>
        public static bool AreCorrespondingSchema(StorageSchemaIdentifier id1, StorageSchemaIdentifier id2)
        {
            return String.Equals(id1.Name, id2.Name, StringComparison.OrdinalIgnoreCase);
        }

        public static string GetSchemaVID(StorageSchemaIdentifier id)
        {
            return GetSchemaVID(id.Name, id.Version);
        }

        public static string GetSchemaVID(string name, int version)
        {
            return String.Concat(name, "_", version.ToString(CultureInfo.InvariantCulture));
        }

        #endregion // Static Helper Methods




        public bool Equals(StorageSchemaIdentifier other)
        {
            return 
                string.Equals(this.Name, other.Name, StringComparison.OrdinalIgnoreCase) 
                && this.Version == other.Version;
        }

        public bool IsCompatibleWith(StorageSchemaIdentifier other)
        {
            if (!StorageSchemaIdentifier.AreCorrespondingSchema(this, other))
                return false;

            if (this.Version == other.Version)
                return true;

            // Check to see if this version is backward-compatible with other version
            if (this.Version > other.Version && this.VersionCompatible <= other.Version)
                return true;

            // Check to see if other version is backward compatible with this version
            if (this.Version < other.Version && this.Version >= other.VersionCompatible)
                return true;

            // NOT compatible
            return false;
        }
    }


    public abstract class StorageSchemaInfo
    {
        private Dictionary<string, StorageTableInfo> _tables;
        private StorageSchemaStatusInfo _status;


        protected StorageSchemaInfo(StorageSchemaIdentifier id, StorageSchemaIdentifier previousVersionId, bool isActiveVersion) 
            : this(id, previousVersionId)
        {
            this.IsActiveVersion = isActiveVersion;
        }

        protected StorageSchemaInfo(StorageSchemaIdentifier id, StorageSchemaIdentifier previousVersionId)
        {
            this.Id = id;
            this.PreviousVersionId = previousVersionId;

            this._tables = new Dictionary<string, StorageTableInfo>();
            this.Dependencies = new List<StorageSchemaIdentifier>();

            if ((DoInitializeMetadata() & OperationResult.Success) != OperationResult.Success)
                throw new Exception("Storage Schema Metadata could not be initialised");
        }


        public StorageSchemaIdentifier Id { get; protected set; }

        /// <summary>
        /// Specifies the (immediate) previous version of this schema. If this is the 
        /// initial version of the schema (or this schema contains full self-contained 
        /// initialisation code) then this property may be blank
        /// </summary>
        public StorageSchemaIdentifier PreviousVersionId { get; protected set; }



        public List<StorageSchemaIdentifier> Dependencies { get; private set; }

        /// <summary>
        /// Gets or Sets a value that specifies whether this schema is the active (or intended active) 
        /// version in the current system. When requested, the System will initialise all Schema 
        /// marked "active"
        /// </summary>
        public bool IsActiveVersion { get; set; }


        /// <summary>
        /// Version Id (unique identifier for this specific schema version)
        /// </summary>
        public string VID
        {
            get { return StorageSchemaIdentifier.GetSchemaVID(this.Id); }
        }






        protected void InvalidateCachedData()
        {
            this._status = new StorageSchemaStatusInfo();
        }






        public StorageSchemaStatusInfo GetStatus(CMFEnvironment environment, bool forceRefresh = false)
        {
            // STEP 1: Cache result if not already cached
                if (this._status.IsEmpty || forceRefresh)
                {
                    this._status = this.DoGetStatus(environment);
                }

            // RETURN: Result
            return this._status;
        }

        protected virtual StorageSchemaStatusInfo DoGetStatus(CMFEnvironment environment)
        {
            // STEP 1: Validate Arguments and ABORT if we cannot continue
                if (environment == null)
                    return new StorageSchemaStatusInfo(StorageSchemaStatus.UNKNOWN, StorageSchemaIdentifier.Empty, this.Id);

            // STEP 2: Initialise Working Vars
                CMFSystem system = environment.System;
                StorageDevice device = environment.StorageDevice;
                object schemaVersionExisting = null;
                object schemaVersionExistingCompatible = null;

            // STEP 3: Ensure that Schema Version table is in place and attempt to get current version number of this schema
                if (device.IsTableExisting(RSCMFSchemaV1.TABLENAME_SCHEMAVERSION))
                {
                    // Get Information about existing schema from storage
                    schemaVersionExisting = device.GetFieldValue(
                                        table: system.StorageSchema_RSCMFV1.Table_SchemaVersion,
                                        identityField: system.StorageSchema_RSCMFV1.Table_SchemaVersion.GetField(RSCMFSchemaV1.FIELDNAME_SCHEMAVERSION_SCHEMA),
                                        id: this.Id.Name,
                                        field: system.StorageSchema_RSCMFV1.Table_SchemaVersion.GetField(RSCMFSchemaV1.FIELDNAME_SCHEMAVERSION_VERSION)
                                    );

                    // Get compatibility info from storage
                    if (schemaVersionExisting != null)
                    {
                        schemaVersionExistingCompatible = device.GetFieldValue(
                            system.StorageSchema_RSCMFV1.Table_SchemaVersion,
                            system.StorageSchema_RSCMFV1.Table_SchemaVersion.GetField(RSCMFSchemaV1.FIELDNAME_SCHEMAVERSION_SCHEMA),
                            this.Id,
                            system.StorageSchema_RSCMFV1.Table_SchemaVersion.GetField(RSCMFSchemaV1.FIELDNAME_SCHEMAVERSION_VERSIONCOMPATIBLE)
                        );
                    }
            }

            // STEP 4: Create Existing and "this" (required) schema identifiers
                // 4a) Identity from this (required) version
                    StorageSchemaIdentifier schemaIdentifierRequired = this.Id;

                // 4b) Identify of the schema currently in the storage
                    StorageSchemaIdentifier schemaIdentifierExisting = (schemaVersionExisting != null)
                        ? new StorageSchemaIdentifier(
                                name: schemaIdentifierRequired.Name, 
                                version: (int)schemaVersionExisting, 
                                versionCompatible: (schemaVersionExistingCompatible != null) ? (int)schemaVersionExistingCompatible : 0
                            )
                        : new StorageSchemaIdentifier();        // Non-existent, so schema identifier is empty

            // RETURN: Result of Schema Identifier comparison. Status will be calculated based on the two schema identifiers
            return new StorageSchemaStatusInfo(environment.System.StorageSchema, schemaIdentifierExisting, schemaIdentifierRequired);
        }




        public OperationResult Initialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Check that schema is not already initialised
                // TODO: Do proper compatibility test and return failure if existing version is not compatible
                if (status.ExistingVersionIsCurrent)
                    return OperationResult.Success | OperationResult.Cancelled;

            // STEP 2: Perform Initialisation
                // 2a) Raise notice
                    environment.System.RaiseNotice(CMFNotice.SchemaInitializingMessageId, this);

                // 2b) Perform Init
                    // TODO: Implement open / commit transaction support
                    OperationResult initResult = DoInitialize(environment, status);

                // 2c) Ensure any cached information about this schema's status (etc) is invalidated
                    this.InvalidateCachedData();

                // 2d) 
                    if (!initResult.IsSuccess())
                    {
                        environment.System.RaiseNotice(CMFNotice.SchemaInitializationFailedMessageId, this);
                        return initResult;
                    }

            // STEP 3: FLAG Initialised
                // 3a) Write version number to storage
                    SaveStatus(environment, this.Id, status.ExistingVersion);

                // 3b) Raise Success Notice
                    environment.System.RaiseNotice(CMFNotice.SchemaInitializedSuccessfullyMessageId, this);

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }


        public OperationResult Upgrade(CMFSystem system, StorageSchemaIdentifier currentVersion)
        {
            // TODO: Implement this
            return OperationResult.Failure;
        }



        /// <summary>
        /// Record a version entry for a specified schema name and version in storage
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="identifier"></param>
        /// <param name="previousIdentifier"></param>
        /// <returns></returns>
        public static OperationResult SaveStatus(CMFEnvironment environment, StorageSchemaIdentifier identifier, StorageSchemaIdentifier previousIdentifier = default(StorageSchemaIdentifier))
        {
            // STEP 1: Initialise working vars
                StorageTableInfo table = environment.System.StorageSchema_RSCMFV1.Table_SchemaVersion;
                OperationResult result;

            // STEP 2: Create or Update record in version table
                if (!previousIdentifier.IsEmpty)
                {
                    // OPTION 2a: UPDATE existing record
                    result = environment.StorageDevice.Update(
                        null,
                        new RowUpdateArgs(
                            table,
                            new FieldValueCollection(2)
                            {
                                {
                                    table.GetField(RSCMFSchemaV1.FIELDNAME_SCHEMAVERSION_VERSION),
                                    identifier.Version
                                },
                                {
                                    table.GetField(RSCMFSchemaV1.FIELDNAME_SCHEMAVERSION_VERSIONCOMPATIBLE),
                                    identifier.VersionCompatible
                                }
                            },
                            new FieldValueCollection(1)
                            {
                                {
                                    table.GetField(RSCMFSchemaV1.FIELDNAME_SCHEMAVERSION_SCHEMA),
                                    identifier.Name
                                },
                            }
                        )
                    );
                }
                else
                {
                    // OPTION 2b: CREATE record
                    result = environment.StorageDevice.Create(
                        null,
                        new RowCreateArgs(
                            table,
                            new FieldValueCollection(3)
                            {
                                {table.GetField(RSCMFSchemaV1.FIELDNAME_SCHEMAVERSION_SCHEMA), identifier.Name},
                                {table.GetField(RSCMFSchemaV1.FIELDNAME_SCHEMAVERSION_VERSION), identifier.Version},
                                {
                                    table.GetField(RSCMFSchemaV1.FIELDNAME_SCHEMAVERSION_VERSIONCOMPATIBLE),
                                    identifier.VersionCompatible
                                }
                            }
                        )
                    );
                }

            // RETURN: Result of status update
            return result;
        }



        #region Tables Collection

        public IEnumerable<StorageTableInfo> Tables
        {
            get { return this._tables.Values; }
        }

        public StorageTableInfo GetTable(string name)
        {
            return this._tables[name];
        }

        public void AddTable(StorageTableInfo table)
        {
            this._tables.Add(table.Name, table);
        }

        public StorageTableInfo AddTable(string tableName, IEnumerable<StorageFieldInfo> fields)
        {
            StorageTableInfo result = new StorageTableInfo(tableName, fields);
            this._tables.Add(result.Name, result);
            return result;
        }

        public void RemoveTable(StorageTableInfo table)
        {
            this._tables.Remove(table.Name);
        }

        public void ClearTable()
        {
            this._tables.Clear();
        }


        public bool TryGetTable(string name, out StorageTableInfo table)
        {
            return this._tables.TryGetValue(name, out table);
        }

        public bool TableIsDefined(string name)
        {
            return this._tables.ContainsKey(name);
        }

        #endregion // Tables Collection



        protected OperationResult InitializeTables(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // TODO: Use status to determine whether to update or create tables
            OperationResult result = OperationResult.Success | OperationResult.DataChanged;
            StorageDevice device = environment.StorageDevice;

            foreach (StorageTableInfo table in this.Tables)
            {
                OperationResult tableResult = table.Create(device);
                result &= (tableResult | OperationResult.Failure);  // Will unset success flag if any individual step fails, will maintain failure flag if set
                result |= (tableResult & OperationResult.Failure);  // Sets failure flag
            }

            return result;
        }

        /// <summary>
        /// Initialises the schema associated with a particular entity type - initialising properties, 
        /// schemata and the entity class.
        /// </summary>
        /// <param name="entityType"></param>
        /// <param name="environment"></param>
        /// <param name="args">Flags to specify which parts of the storage schema for the entity type to initialise (everything, or just properties, just schemata or just the class definition)</param>
        /// <returns></returns>
        [Obsolete("Use the Generic version of this method instead, for strongly typed invocation")]
        protected OperationResult InitializeEntityType(Type entityType, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
        {
            return environment.System.Types[entityType].InitializeStorage(this.Id, schemaStatus, environment, args);
        }

        /// <summary>
        /// Initialises the schema associated with a particular entity type - initialising properties, 
        /// schemata and the entity class.
        /// </summary>
        /// <typeparam name="TEntityType">The EntityType that defines the type of entity to be initialised</typeparam>
        /// <param name="environment"></param>
        /// <param name="args">Flags to specify which parts of the storage schema for the entity type to initialise (everything, or just properties, just schemata or just the class definition)</param>
        /// <returns></returns>
        protected OperationResult InitializeEntityType<TEntityType>(StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL) 
            where TEntityType : Entities.EntityType
        {
            var entityType = typeof (TEntityType);
            return environment.System.Types[entityType].InitializeStorage(this.Id, schemaStatus, environment, args);
        }


        /// <summary>
        /// Initialises the specified set of schema objects, passing information about this schema 
        /// to the specified SchemaInitializer
        /// </summary>
        /// <param name="schemaInitializer"></param>
        /// <param name="environment"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        protected OperationResult InitializeSchema(IStorageInitializer schemaInitializer, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
        {
            return schemaInitializer.InitializeStorage(this.Id, schemaStatus, environment, args);
        }


        /// <summary>
        /// Called in order to initialise schema from scratch. Default implementation simply creates all 
        /// defined tables and indexes using information in the Tables and Indexes collections. It is safe 
        /// to override this method without calling the base implementation.
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        protected virtual OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            return InitializeTables(environment, status);
        }


        /// <summary>
        /// This method is called when metadata is required (usually on object instantiation). This method 
        /// is used to populate the Tables and Indexes collections
        /// </summary>
        protected abstract OperationResult DoInitializeMetadata();


        /// <summary>
        /// Allows override of the default upgradability check procedure. Returning NULL will tell 
        /// the upgradability checker to follow version numbers instead.
        /// </summary>
        /// <param name="storageSchemaIdentifier"></param>
        /// <returns></returns>
        internal virtual bool? DoGetIsSchemaUpgradableFrom(object storageSchemaIdentifier)
        {
            return null;
        }
    }
}
