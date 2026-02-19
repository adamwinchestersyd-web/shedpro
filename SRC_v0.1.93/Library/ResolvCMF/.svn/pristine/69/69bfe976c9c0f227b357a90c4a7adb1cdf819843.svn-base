using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;

namespace Resolv.CMF.Schema
{
    #region Supporting Types

    public class SchemaPropertyCollection : CMFOrderedSingleReferenceCollection<Property, Property.CMFType>
    {
        internal SchemaPropertyCollection(Schema schema)
            : base(
                schema,
                schema.Environment.Properties,
                schema.System.StorageSchema_RSCMFV1.Table_SchemataProperties,
                Schema.CMFType.StorageFieldName_Properties_SID,
                Schema.CMFType.StorageFieldName_Properties_PID,
                Schema.CMFType.StorageFieldName_Properties_Order,
                Schema.CMFType.StorageFieldName_Properties_RowID
            )
        {
        }
    }



    public class SchemaName : CMFName
    {
        public SchemaName(CMFSystem system, Guid domainEID, string name)
            : base(Schema.CMFType.GetCMFType(system), domainEID, name)
        {
        }

        public override CMFName NewSiblingName(Guid domainId, string name)
        {
            return new SchemaName(this.System, domainId, name);
        }
    }


    public class SchemaId : NamedCMFObjectId
    {
        public SchemaId(CMFSystem system, Guid id) 
            : base(Schema.CMFType.GetCMFType(system), id)
        {
        }
    }

    #endregion // Supporting Types



    public class Schema : NamedCMFObjectBase<Schema.CMFType>, ITitledObject
    {
        #region Static Members
        
        [Obsolete]
        protected static Schema NewSchema(CMFEnvironment environment, bool isVirtual, bool save, Guid id, Domain domain, string name, string title, string description, IEnumerable<Property> properties)
        {
            // STEP 1: Instantiate new Schema
            var args = new NamedCMFObjectInitArgs()
            {
                Id = new ClassId(environment.System, id),
                State = (isVirtual ? ObjectInitState.Virtual : ObjectInitState.New)
            };

            var result = new Schema(environment, args)
            {
                Domain = domain,
                Name = name
            };

            // STEP 2: Populate "Properties" collection
            foreach (Property property in properties)
            {
                result.Properties.Add(property);
            }

            // STEP 3: Save new Schema if requested
            if ((!isVirtual) && save)
                result.Save();

            // RETURN: New Schema
            return result;
        }

        [Obsolete]
        public static Schema NewSchema(CMFEnvironment environment, Guid id, Domain domain, string name, string title, string description, IEnumerable<Property> properties, bool saveImmediately)
        {
            return NewSchema(environment, false, saveImmediately, id, domain, name, title, description, properties);
        }


        #endregion // Static Members



        #region Instance Members

        #region Field Declarations

        private string _title;
        private string _description;

        private bool? _storageIsInitialized;

        private SchemaPropertyCollection _properties;
        private SchemaStorageInfo _storageInfo;
        private string _storageTableName;

        #endregion // Field Declarations



        #region Constructors

        public Schema(CMFEnvironment environment, CMFObjectInitArgs args = null) 
            : base(environment)
        {
            _properties = new SchemaPropertyCollection(this);

            this.Initialize(args, true);
        }



        #endregion // Constructors



        #region Public Properties (Data)


        public string Title
        {
            get { lock(SyncRoot) { return _title; } }
            set { SetValueAndFlag<String>(ref _title, value); }
        }
        public bool TitleIsEditable { get { return true; } }

        public string Description
        {
            get { lock (SyncRoot) { return _description; } }
            set { SetValueAndFlag<String>(ref _description, value); }
        }
        public bool DescriptionIsEditable { get { return true; } }

        /// <summary>
        /// Collection of properties in the schema
        /// </summary>
        public SchemaPropertyCollection Properties
        {
            get { lock(SyncRoot) { return _properties; } }
        }

        /// <summary>
        /// Accessor and convenience setter for Properties 
        /// collection (accepting generic IEnumerable values)
        /// </summary>
        public IEnumerable<Property> PropertiesList
        {
            get
            {
                foreach (var item in Properties)
                {
                    yield return item;
                }
            }
            set
            {
                this._properties.Clear();

                if (value == null)
                    return;

                foreach (var item in value)
                {
                    this.Properties.Add(item);
                }
            }
        }

        /// <summary>
        /// Accessor and convenience setter for Properties 
        /// collection (accepting enumerable collection of Guid Ids)
        /// </summary>
        public IEnumerable<Guid>  PropertiesIdList
        {
            get
            {
                foreach (var item in Properties)
                {
                    yield return item.Id;
                }
            }
            set
            {
                this._properties.Clear();

                if (value == null)
                    return;

                foreach (var id in value)
                {
                    var property = this.Environment.Properties[id];
                    this.Properties.Add(property);
                }
            }
        }

        #endregion // Public Properties



        #region Public Methods

        /// <summary>
        /// Gets a reference to the associated CMF Type, returning its concrete interface
        /// </summary>
        public Schema.CMFType CMFType_Schema
        {
            get { return this.GetCMFType() as Schema.CMFType; }
        }


        /// <summary>
        /// Returns table definitions and other meta-data describing the structure used to store 
        /// data for entities using this schema
        /// </summary>
        public SchemaStorageInfo StorageInfo
        {
            get
            {
                if (this._storageInfo == null)
                {
                    _storageInfo = GetStorageInfo();
                }

                return this._storageInfo;
            }
        }

        /// <summary>
        /// Returns table definitions and other meta-data describing the structure used to store 
        /// data for entities using this schema
        /// </summary>
        /// <returns></returns>
        protected SchemaStorageInfo GetStorageInfo()
        {
            // STEP 1: Initialise master table details
                // 1a) Table name
                    string schemaTableName = GetStorageTableName();

                // 1b) Core fields
                    StorageTableInfo schemaDataTable = new StorageTableInfo(schemaTableName);

                // 1c) Core indexes
                    schemaDataTable.AddField(new StorageFieldInfo(CMFType.StorageFieldName_SchemaData_RID, StorageFieldType.Guid, 0, false, true, false, StorageCollationType.SYSTEMDEFAULT));

            // STEP 2: Initialise result, beginning with the primary schema table
                var storageSchema = new SchemaStorageInfo(this);
                storageSchema.MasterTable = schemaDataTable;

            // STEP 3: Work through properties, appending storage fields and tables as necessary
                foreach (Property prop in this.Properties)
                {
                    // 3a) Query Property Type (and by extension) ValueType for storage schema info
                        PropertyStorageInfo propStorageInfo;
                        PropertyStorageInfo valueStorageInfo;
                        prop.Type.FillStorageInfo(this.System, this, prop, schemaDataTable, out propStorageInfo, out valueStorageInfo);

                    // 3b) Ensure that storage info backpointers are set correctly
                        propStorageInfo.Property = prop;
                        propStorageInfo.Schema = this;

                        valueStorageInfo.Property = prop;
                        valueStorageInfo.Schema = this;

                    // 3b) Record tagged field information for property value storage mechanism. This in turn (automatically) compile a "combined" 
                    //     set of table definitions in the SchemaStorageInfo object
                        storageSchema.PropertiesStorageInfo.Add(propStorageInfo);
                        storageSchema.ValuesStorageInfo.Add(valueStorageInfo);
                }


            return storageSchema;
        }


        /// <summary>
        /// Gets the name of the "master" table used to store data for this schema
        /// </summary>
        /// <returns></returns>
        protected string GetStorageTableName()
        {
            if (String.IsNullOrEmpty(this._storageTableName))
            {
                this._storageTableName = this.Environment.StorageDevice.GetFilteredStorageTableName(String.Concat("RSCMF_Schema__", this.Domain.Name, "__", this.Name));
            }
                

            return this._storageTableName;
        }


        /// <summary>
        /// Gets a value that indicates whether the table(s) used to store data for this 
        /// schema have been initialised (created in the storage device)
        /// </summary>
        public bool StorageIsInitialized
        {
            get
            {
                if (this._storageIsInitialized == null)
                {
                    // Determine whether storage is initialised
                    this._storageIsInitialized = GetStorageIsInitialized();
                }

                return this._storageIsInitialized.Value;
            }
        }

        public bool EnsureStorageIsInitialized(bool throwError)
        {
            bool result = true;

            if (!this.StorageIsInitialized)
            {
                result = this.StorageInitialize().IsSuccess();

                if (!result && throwError)
                    throw new Exception(String.Format("Could not initialise storage for schema {0}", this.Name));
            }

            return result;
        }


        /// <summary>
        /// Inspects the storage device (used by the current CMFSystem) and returns TRUE if all of the 
        /// tables necessary to store data for entities employing this schema are initialised
        /// </summary>
        /// <returns></returns>
        protected bool GetStorageIsInitialized()
        {
            // STEP 1: Initialise Variables
                StorageDevice storageDevice = this.Environment.StorageDevice;
                var storageInfo = this.StorageInfo;
                bool result = true;

            // STEP 2: Check that each table defined in our StorageInfo is configured 
            //         as required
                foreach (StorageTableInfo table in storageInfo.Tables)
                {
                    result &= storageDevice.IsTableExisting(table.Name);
                    // TODO: Enhance tests performed on tables
                }

            return result;
        }



        /// <summary>
        /// Initialises the table(s) required to store entity data for this schema
        /// </summary>
        /// <returns></returns>
        public OperationResult StorageInitialize()
        {
            // STEP 1: Get storage structure metadata
                var storageInfo = this.StorageInfo;

            // STEP 2: Create tables defined in storage info
                OperationResult result = OperationResult.Success;
                StorageDevice storageDevice = this.GetStorageDevice(true);

                foreach (StorageTableInfo table in storageInfo.Tables)
                {
                    // TODO: Include transaction support and rollback transaction if unsuccessful at any point
                    if (!storageDevice.IsTableExisting(table.Name))
                    {
                        result.CombineLinked(storageDevice.DoDbTableCreate(table.Name, table.Fields));
                    }
                        
                }

            // STEP 3: Invalidate StorageIsInitialized flag
                this._storageIsInitialized = null;

            // RETURN: Aggregate result of all operations
            return result;
        }



        public OperationResult StorageCreateEntity(Entity source, StorageDevice storageDevice)
        {
            this.EnsureStorageIsInitialized(true);

            var cmfType = this.CMFType_Schema;
            var storageInfo = this.StorageInfo;
            var masterTable = storageInfo.MasterTable;

            // STEP 1: Build CreateArgs for the schema data table
                RowCreateArgs masterRowOperation = new RowCreateArgs(masterTable);

            // STEP 2: Add core field values
                masterRowOperation.Row.Values.Add(masterTable.GetField(CMFType.StorageFieldName_SchemaData_RID), source.RevisionId);

            // STEP 3: Add property field values
                var operations = new List<RowOperationArgs>();
                operations.Add(masterRowOperation);

                OperationResult operationInitResult = OperationResult.Success;
                foreach (Property property in this.Properties)
                {
                    PropertyStorageInfo propStorage = storageInfo.PropertiesStorageInfo[property.Id];
                    PropertyStorageInfo valueStorage = storageInfo.ValuesStorageInfo[property.Id];
                    
                    operationInitResult = operationInitResult.CombineLinked(
                        property.Type.CreateValue(source, propStorage, valueStorage, operations, masterRowOperation)
                    );
                }

                if (!operationInitResult.IsSuccess())
                    return operationInitResult;

            // STEP 4: Perform Operations
                OperationResult result = OperationResult.Success;
                foreach (RowOperationArgs op in operations)
                {
                    result = result.CombineLinked(op.Execute(source, storageDevice));
                }

            // RETURN: Result of insert
            return result;
        }

        public OperationResult StorageUpdateEntity(Entity source, StorageDevice storageDevice)
        {
            this.EnsureStorageIsInitialized(true);

            var cmfType = this.CMFType_Schema;
            var storageInfo = this.StorageInfo;
            var masterTable = storageInfo.MasterTable;

            // STEP 1: Build CreateArgs for the schema data table
                var masterRowOperation = new RowUpdateArgs(masterTable);

                // Criteria: Revision ID
                masterRowOperation.Criteria.AppendKeyField(masterTable.GetField(CMFType.StorageFieldName_SchemaData_RID), source.RevisionId);

            // STEP 2: Add property field values
                var operations = new List<RowOperationArgs>();
                operations.Add(masterRowOperation);

                OperationResult operationInitResult = OperationResult.Success;
                foreach (Property property in this.Properties)
                {
                    PropertyStorageInfo propStorage = storageInfo.PropertiesStorageInfo[property.Id];
                    PropertyStorageInfo valueStorage = storageInfo.ValuesStorageInfo[property.Id];

                    operationInitResult = operationInitResult.CombineLinked(
                        property.Type.UpdateValue(source, propStorage, valueStorage, operations, masterRowOperation)
                    );
                }

                if (!operationInitResult.IsSuccess())
                    return operationInitResult;

            // STEP 3: Perform Operations
                OperationResult result = OperationResult.Success;
                foreach (RowOperationArgs op in operations)
                {
                    // Perform Update operation
                    var schemaDataUpdateResult = op.Execute(source, storageDevice);

                    // If updating master row fails (because there is no existing data) then attempt CREATE instead
                    if ((op == masterRowOperation) && (schemaDataUpdateResult.IsSuccess() && !schemaDataUpdateResult.IsDataChanged()))
                    {
                        return StorageCreateEntity(source, storageDevice);
                    }

                    // Build result that relies on ALL steps succeeding
                    result = result.CombineLinked(schemaDataUpdateResult);
                }

            // RETURN: Result of operations
            return result;
        }

        /// <summary>
        /// Delete data for all revisions of an entity
        /// </summary>
        /// <param name="source"></param>
        /// <param name="storageDevice"></param>
        /// <returns></returns>
        public OperationResult StorageDeleteEntity(Entity source, StorageDevice storageDevice)
        {
            OperationResult result = OperationResult.Success;

            // STEP 1: Ensure all necessary tables exist
                this.EnsureStorageIsInitialized(true);

            // STEP 2: Get all revisions
                var revisions = source.Revisions;

            // STEP 3: Delete all revisions
                foreach (var revision in revisions)
                {
                    result = result.CombineLinked(
                        this.StorageDeleteEntityRevision(source, revision.RevisionId, storageDevice, performSchemaInitCheck: false)
                    );
                }

            // RETURN: Result of operations
            return result;
        }

        /// <summary>
        /// Delete data for single entity revision
        /// </summary>
        /// <param name="source"></param>
        /// <param name="revisionId"></param>
        /// <param name="storageDevice"></param>
        /// <returns></returns>
        public OperationResult StorageDeleteEntityRevision(Entity source, Guid revisionId, StorageDevice storageDevice)
        {
            return StorageDeleteEntityRevision(source, revisionId, storageDevice, true);
        }

        private OperationResult StorageDeleteEntityRevision(Entity source, Guid revisionId, StorageDevice storageDevice, bool performSchemaInitCheck)
        {
            // STEP 1: Ensure all necessary tables exist
                if (performSchemaInitCheck)
                    this.EnsureStorageIsInitialized(true);

            // STEP 1: Initialise working variables
                var storageInfo = this.StorageInfo;
                var masterTable = storageInfo.MasterTable;
                var operations = new List<RowOperationArgs>();

            // STEP 2: Build DeleteArgs for the schema data table
                var masterRowOperation = new RowDeleteArgs(
                    masterTable, 
                    new[] { new FieldValue(masterTable.GetField(CMFType.StorageFieldName_SchemaData_RID), source.RevisionId) }
                );

            // STEP 3: Prepend operations to cascade-delete child rows for property values
                OperationResult operationInitResult = OperationResult.Success;
                foreach (Property property in this.Properties)
                {
                    PropertyStorageInfo propStorage = storageInfo.PropertiesStorageInfo[property.Id];
                    PropertyStorageInfo valueStorage = storageInfo.ValuesStorageInfo[property.Id];

                    operationInitResult = operationInitResult.CombineLinked(
                        property.Type.DeleteValue(source, propStorage, valueStorage, operations, masterRowOperation)
                    );
                }

                // ABORT on error
                if (!operationInitResult.IsSuccess())
                    return operationInitResult;
                
            // STEP 4: Append master row delete
                operations.Add(masterRowOperation);

            // STEP 5: Perform Operations
                OperationResult result = OperationResult.Success;
                foreach (RowOperationArgs op in operations)
                {
                    result = result.CombineLinked(op.Execute(source, storageDevice));
                }

            // RETURN: Result of operations
            return result;
        }


        ///// <summary>
        ///// Compiles the master table
        ///// </summary>
        ///// <param name="source"></param>
        ///// <returns></returns>
        //protected Row GetStorageTableRow(Entity source)
        //{
        //    Row row = new Row(this.StorageInfo.MasterTable);
        //}


        #endregion



        #region CMFObject Implementation


        protected override OperationResult OnWrite(CMFObjectWriteArgs args)
        {
            // STEP 1: Delegate to base functionality
                OperationResult result = base.OnWrite(args);

            // STEP 2: Write properties collection
                if (result.IsSuccess())
                    result = result.CombineLinked(_properties.Write(args.OperationType));

            return result;
        }

        protected override OperationResult DoReadProcessData(StorageTableData data, CMFObjectReadArgs args)
        {
            // STEP 1: Read in core fields (ID, Name, Domain, Modified Date)
                OperationResult resultBase = base.DoReadProcessData(data, args);
                if (!resultBase.IsSuccess())
                    return resultBase;

            // STEP 2: Read in fields specific to this class
                var cmfType = this.CMFType_Schema;

                // FIELD: Title
                this.Title = data.GetValueAsString(cmfType.StorageField_Title, "");

                // FIELD: Description
                this.Description = data.GetValueAsString(cmfType.StorageField_Description, "");

            // STEP 3: Read (by querying database) custom collection
                _properties.Read(this.Environment.StorageDevice);

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }


        #endregion // CMFObject Implementation



        #region Equality Testing

        public override CMFIdentifier Identifier
        {
            get { return new SchemaId(this.System, this.Id); }
        }

        #endregion



        #region NamedCMFObject Implementation


        protected override FieldValueCollection DoGetFieldValues()
        {
            // STEP 1: Begin with core field values (ID, Domain, Name)
                var values = base.DoGetFieldValues();

            // STEP 2: Append field values specific to this class
                var cmfType = this.CMFType_Schema;

                // FIELD: Title
                values.Add(cmfType.StorageField_Title, this.Title);

                // FIELD: Description
                values.Add(cmfType.StorageField_Description, this.Description);

            // RETURN: Populated list of fields
            return values;
        }


        protected override void DoFillReferencedObjectsInfo(List<CMFObjectReference> referencedObjects, ReferenceInfo filter)
        {
            // STEP 1: Delegate to base method(s)
                base.DoFillReferencedObjectsInfo(referencedObjects, filter);

            // STEP 2: Add reference info for every property referenced.
                foreach (var propertyItem in this.Properties)
                {
                    referencedObjects.Add(new CMFObjectReference(this, propertyItem, ReferenceInfo.TargetIsSourceDependency));
                }
        }


        #endregion // NamedCMFObject Implementation



        #region ISecurableObject Implementation

        public override Guid OwnerId
        {
            get { return User.SystemUserId; }
            set { throw new NotSupportedException("Cannot set Owner on CMF Schema"); }
        }

        // TODO: Require somewhere to be able to assign "default" permissions for thie CMF type (perhaps a Container entity)
        //protected override void DoFillAclParentPaths(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        //{
        //    // STEP 1: Append paths supported by base class(es)
        //        base.DoFillAclParentPaths(result, aclPathCMFType);

        //    // STEP 2: Append "Parent" relationship
        //        //result.Add(this.Environment.AclPaths[aclPathCMFType.AclPathId_EntityClassInstances]);
        //        //result.Add(this.Environment.AclPaths[aclPathCMFType.AclPathId_ObjectChildren]);
        //}

        protected override void DoFillAclChildPaths(List<AclPath> result, AclPath.CMFType aclPathCMFType)
        {
            // STEP 1: Append paths supported by base class(es)
                base.DoFillAclChildPaths(result, aclPathCMFType);

            // STEP 2: Append "Property Values" relationship (default permissions for all properties)
                result.Add(this.Environment.AclPaths[aclPathCMFType.AclPathId_PropertyValues]);
        }

        #endregion



        #region Private Methods

        #endregion // Private Methods


        #endregion // Instance Members



        #region CMF Type Class

        new public class CMFType : NamedCMFObject.CMFType
        {
            #region Static Helper Methods

            /// <summary>
            /// Returns the single instance of this type defined within the specified CMFSystem. Each instance may be 
            /// configured differently with per-system options.
            /// </summary>
            /// <param name="system"></param>
            /// <returns></returns>
            public static CMF.Schema.CMFType GetCMFType(CMFSystem system)
            {
                return system.Types[GetKey(typeof(Schema.CMFType))];
            }

            #endregion // Static Helper Methods


            #region Constants

            public static readonly string StorageFieldName_SID = "SID";
            public static readonly string StorageFieldName_DomainEID = "DomainEID";
            public static readonly string StorageFieldName_Name = "Name";

            public static readonly string StorageFieldName_Title = "Title";
            public static readonly string StorageFieldName_Description = "Description";

            public static readonly string StorageFieldName_ModifiedDate = "ModifiedDate";
            public static readonly string StorageFieldName_ModifiedUID = "ModifiedUID";

            public static readonly string StorageFieldName_Properties_RowID = "RowID";
            public static readonly string StorageFieldName_Properties_PID = "PID";
            public static readonly string StorageFieldName_Properties_SID = "SID";
            public static readonly string StorageFieldName_Properties_Order = "Order";

            public static readonly string StorageFieldName_SchemaData_RID = "RID";

            public static readonly string StorageFieldName_AclId = "ACLID";

            #endregion Constants


            #region Public Properties

            public StorageFieldInfo StorageField_Title
            {
                get { return StorageTable.GetField(StorageFieldName_Title); }
            }

            public StorageFieldInfo StorageField_Description
            {
                get { return StorageTable.GetField(StorageFieldName_Description); }
            }

            #endregion



            #region CMFType Implementation

            public CMFType(CMFSystem system)
                : base(system)
            {

            }


            protected override string DoGetTitle()
            {
                return "Schema";
            }
            protected override string DoGetDescription()
            {
                return "A schema defines a set of properties and their settings as a single re-usable unit. Entity types (classes) use one or more schemas to define which properties entities of that type will contain.";
            }


            public override IList<ICMFObjectLibrary> GetLibraries(CMFEnvironment environment)
            {
                return new ICMFObjectLibrary[] { environment.Schemata };
            }

            public override CMFObject NewObject(CMFEnvironment environment)
            {
                return new Schema(environment);
            }

            protected override OperationResult DoInitializeStorage(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args)
            {
                throw new NotImplementedException();
            }


            #endregion



            #region NamedCMFObject.CMFType Implementation

            public override bool NameIsOptional
            {
                get { return false; }
            }


            public override CMFIdentifier NewCMFId(Guid id)
            {
                return new SchemaId(this.System, id);
            }

            public override CMFName NewCMFName(Guid domainEID, string name)
            {
                return new SchemaName(this.System, domainEID, name);
            }

            public override StorageTableInfo StorageTable
            {
                get { return System.StorageSchema_RSCMFV1.Table_Schemata; }
            }

            public override StorageFieldInfo StorageField_ID {
                get { return StorageTable.GetField(StorageFieldName_SID); }
            }

            public override StorageFieldInfo StorageField_Name
            {
                get { return StorageTable.GetField(StorageFieldName_Name); }
            }

            public override StorageFieldInfo StorageField_DomainEID
            {
                get { return StorageTable.GetField(StorageFieldName_DomainEID); }
            }

            public override StorageFieldInfo StorageField_ModifiedDate
            {
                get { return StorageTable.GetField(StorageFieldName_ModifiedDate); }
            }

            public override StorageFieldInfo StorageField_ModifiedUID
            {
                get { return StorageTable.GetField(StorageFieldName_ModifiedUID); }
            }

            public override StorageFieldInfo StorageField_AclId
            {
                get { return StorageTable.GetField(StorageFieldName_AclId); }
            }

            public override StorageFieldInfo StorageField_OwnerId
            {
                get { return null; }
            }

            #endregion // NamedCMFObject.CMFType Implementation


            public StorageTableInfo StorageTable_Properties
            {
                get { return System.StorageSchema_RSCMFV1.Table_SchemataProperties; }
            }

            
        }

        #endregion // CMF Type Class
    }
}
