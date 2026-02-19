using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace Resolv.CMF.Entities
{

    /// <summary>
    /// Base class for EntityType classes, which contain information about a single type 
    /// of Entity. Such classes are used as "metadata" within the CMF as well as serving 
    /// as a factory for instances of the associated Entity type.
    /// </summary>
    public abstract class EntityType : NamedCMFObject.CMFType
    {
        #region CMF Constants

        public const string PROPNAME_Id = "Entity.Id";
        public static readonly Guid PROPID_Id = new Guid("1E9786B6-638A-46EE-9B4E-AA3A764B44BA");

        public const string PROPNAME_Name = "Entity.Name";
        public static readonly Guid PROPID_Name = new Guid("4AE9F5BC-2325-4654-B64D-0D32289C5405");

        public const string PROPNAME_State = "Entity.State";
        public static readonly Guid PROPID_State = new Guid("F1A2DD23-A75C-4A2B-BECA-101D5AAA55A7");

        public const string PROPNAME_Domain = "Entity.Domain";
        public static readonly Guid PROPID_Domain = new Guid("B7D831E4-11A5-402D-A628-25C3F66F43F6");


        public const string PROPNAME_Owner = "Entity.Owner";
        public static readonly Guid PROPID_Owner = new Guid("D62987E2-C2D7-41E8-9090-F3F6648E168E");

        public const string PROPNAME_ModifiedDate = "Entity.ModifiedDate";
        public static readonly Guid PROPID_ModifiedDate = new Guid("E469E4AE-1445-4E19-820E-7336AA314081");

        public const string PROPNAME_ModifiedUser = "Entity.ModifiedUser";
        public static readonly Guid PROPID_ModifiedUser = new Guid("76245C0F-9639-4C52-83B4-959C944D16B3");



        public const string StorageFieldName_Revisions_RID = "RID";
        public const string StorageFieldName_Revisions_EID = "EID";
        public const string StorageFieldName_Revisions_DomainEID = "DomainEID";
        public const string StorageFieldName_Revisions_Name = "Name";

        public const string StorageFieldName_Revisions_ACLID = "ACLID";
        public const string StorageFieldName_Revisions_CID = "ClassID";

        public const string StorageFieldName_Revisions_ModifiedDate = "ModifiedDate";
        public const string StorageFieldName_Revisions_ModifiedUID = "ModifiedUID";
        public const string StorageFieldName_Revisions_OwnerUID = "OwnerUID";


        public const string StorageFieldName_Entities_EID = "EID";
        public const string StorageFieldName_Entities_ActiveRID = "ActiveRID";
        public const string StorageFieldName_Entities_NextActiveRID = "NextActiveRID";
        public const string StorageFieldName_Entities_CreatedDate = "CreatedDate";

        #endregion // CMF Constants


        #region Field Declarations

        string _title;

        #endregion // Field Declarations



        protected EntityType(CMFSystem system)
            : base(system)
        {

        }


        public abstract void SetClrPropertyValue(Entity entity, Property property, object value);
        public abstract object GetClrPropertyValue(Entity entity, Property property);



        #region Storage Metadata

        public StorageTableInfo StorageTable_Entities
        {
            get { return this.System.StorageSchema_RSCMFV1.Table_Entities; }
        }

        public StorageTableInfo StorageTable_Revisions
        {
            get { return this.System.StorageSchema_RSCMFV1.Table_EntitiesRevisions; }
        }

        public StorageFieldInfo StorageField_Revisions_RID
        {
            get { return this.StorageTable_Revisions.GetField(StorageFieldName_Revisions_RID); }
        }
        public StorageFieldInfo StorageField_Revisions_ClassID
        {
            get { return this.StorageTable_Revisions.GetField(StorageFieldName_Revisions_CID); }
        }


        public StorageFieldInfo StorageField_Entities_EID
        {
            get { return this.StorageTable_Entities.GetField(StorageFieldName_Entities_EID); }
        }
        public StorageFieldInfo StorageField_Entities_ActiveRID
        {
            get { return this.StorageTable_Entities.GetField(StorageFieldName_Entities_ActiveRID); }
        }
        public StorageFieldInfo StorageField_Entities_NextActiveRID
        {
            get { return this.StorageTable_Entities.GetField(StorageFieldName_Entities_NextActiveRID); }
        }
        public StorageFieldInfo StorageField_Entities_CreatedDate
        {
            get { return this.StorageTable_Entities.GetField(StorageFieldName_Entities_CreatedDate); }
        }

        #endregion



        #region CMFType Implementation


        protected override string DoGetTitle()
        {
            if (String.IsNullOrEmpty(_title))
            {
                // Initialise default title
                _title = "Entity";

                // Attempt to determine a class name
                var globalEnvironment = this.System.Global;
                if (globalEnvironment != null)
                {
                    var cmfClass = this.GetDefaultClass(globalEnvironment, raiseExceptions: false);
                    if (cmfClass != null)
                    {
                        _title = cmfClass.Title;
                    }
                }
            }

            return _title;
        }

        protected override string DoGetDescription()
        {
            return "An entity is the most basic form of revisionable content. Entity types (classes) can be defined at runtime.";
        }


        public override IList<ICMFObjectLibrary> GetLibraries(CMFEnvironment environment)
        {
            return (environment.Entities != null) 
                ? new ICMFObjectLibrary[] { environment.Entities } 
                : new ICMFObjectLibrary[0];
        }


        protected override OperationResult DoInitializeStorage(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args)
        {
            var result = OperationResult.Success;

            if (args.HasFlag(StorageSchemaInitializeArgs.Properties))
                result = result.CombineLinked(this.DoInitializeStorageProperties(schemaVersion, schemaStatus, environment));

            if (args.HasFlag(StorageSchemaInitializeArgs.Schemata))
                result = result.CombineLinked(this.DoInitializeStorageSchemata(schemaVersion, schemaStatus, environment));

            if (args.HasFlag(StorageSchemaInitializeArgs.Classes))
                result = result.CombineLinked(this.DoInitializeStorageClasses(schemaVersion, schemaStatus, environment));

            if (args.HasFlag(StorageSchemaInitializeArgs.PropertySettings))
                result = result.CombineLinked(this.DoInitializeStoragePropertySettings(schemaVersion, schemaStatus, environment));

            if (args.HasFlag(StorageSchemaInitializeArgs.ValueSettings))
                result = result.CombineLinked(this.DoInitializeStorageValueSettings(schemaVersion, schemaStatus, environment));

            if (args.HasFlag(StorageSchemaInitializeArgs.Instances))
                result = result.CombineLinked(this.DoInitializeEntities(schemaVersion, schemaStatus, environment));

            return result;
        }


        public override CMFObject NewObject(CMFEnvironment environment)
        {
            var args = new EntityInitArgs { State = ObjectInitState.UNINITIALIZED, Class = environment.Classes[this.BaseClass.Id] };
            return DoNewEntity(environment, args);
        }


        /// <summary>
        /// Gets default initialisation arguments for a new entity. For existing entities this 
        /// defaults to loading ALL detail
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public override CMFObjectInitArgs NewObjectInitArgs(CMFEnvironment environment, ObjectInitState state)
        {
            //return new EntityInitArgs(state) { Detail = ObjectDetailLevel.AllProperties | ObjectDetailLevel.Key | ObjectDetailLevel.Summary };
            return NewEntityInitArgs(environment, state);
        }

        /// <summary>
        /// Entity-Specific implementation of NewObjectInitArgs, guaranteed to return EntityInitArgs-derived 
        /// init args. For existing entities the returned init args default to loading ALL detail
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="state"></param>
        /// <returns></returns>
        public virtual EntityInitArgs NewEntityInitArgs(CMFEnvironment environment, ObjectInitState state)
        {
            return new EntityInitArgs(state) { Detail = ObjectDetailLevel.Key | ObjectDetailLevel.Summary };
        }

        #endregion



        #region NamedCMFObject.CMFType Implementation

        public override bool NameIsOptional
        {
            get { return true; }
        }

        public override CMFName NewCMFName(Guid domainEID, string name)
        {
            return new EntityName(this.System, domainEID, name);
        }

        public override CMFIdentifier NewCMFId(Guid id)
        {
            return new EntityId(this.System, id);
        }

        public override StorageTableInfo StorageTable
        {
            get { return System.StorageSchema_RSCMFV1.Table_EntitiesRevisions; }
        }

        public override StorageFieldInfo StorageField_ID
        {
            get { return StorageTable.GetField(StorageFieldName_Revisions_EID); }
        }

        public override StorageFieldInfo StorageField_Name
        {
            get { return StorageTable.GetField(StorageFieldName_Revisions_Name); }
        }

        public override StorageFieldInfo StorageField_DomainEID
        {
            get { return StorageTable.GetField(StorageFieldName_Revisions_DomainEID); }
        }

        public override StorageFieldInfo StorageField_ModifiedDate
        {
            get { return StorageTable.GetField(StorageFieldName_Revisions_ModifiedDate); }
        }

        public override StorageFieldInfo StorageField_ModifiedUID
        {
            get { return StorageTable.GetField(StorageFieldName_Revisions_ModifiedUID); }
        }

        public override StorageFieldInfo StorageField_AclId
        {
            get { return StorageTable_Revisions.GetField(StorageFieldName_Revisions_ACLID); }
        }

        public override StorageFieldInfo StorageField_OwnerId
        {
            get { return StorageTable.GetField(StorageFieldName_Revisions_OwnerUID); }
        }

        public StorageFieldInfo StorageField_OwnerUID
        {
            get { throw new NotImplementedException(); }
        }

        #endregion // NamedCMFObject.CMFType Implementation



        #region EntityType Implementation

        public Class GetDefaultClass(CMFEnvironment environment)
        {
            return this.GetDefaultClass(environment, true);
        }

        
        public Entity NewEntity(CMFEnvironment environment, EntityInitArgs args)
        {
            // STEP 1: Check input
                if (args == null)
                    throw new ArgumentNullException("args");

                if (!args.IsValid)
                    throw new ArgumentException("EntityInitArgs passed to NewEntity were not valid");

                if (args.Class == null || String.IsNullOrEmpty(args.Class.Name) || args.Class.Domain == null)
                    throw new ArgumentException("Invalid Class Name provided", "args");

                if (args.Class.System != this.System)
                    throw new ArgumentException("Cannot instantiate entity for foreign system", "args");

            // RETURN: New Entity Instance
            return DoNewEntity(environment, args);
        }


        protected abstract Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args);


        protected abstract string DoGetDefaultClassName();


        protected virtual Domain DoGetDefaultClassDomain(CMFEnvironment environment)
        {
            // DEFAULT IMPLEMENTATION: Return root domain
            return environment.Root;
        }

        //public abstract string ClassName { get; }


        /// <summary>
        /// Stores a reference to the Entity Class associated with this Entity Type. Sub-Classes 
        /// may be defined in storage, which use this entity type's codebase. Calls to the CMFType 
        /// method New() will return entities of this class.
        /// </summary>
        public Class BaseClass
        {
            get;
            set;
        }



        /// <summary>
        /// Registers code-only properties to be with the CMF schema system. 
        /// </summary>
        /// <param name="entityClass"></param>
        public void RegisterVirtualProperties(Class entityClass)
        {
            this.DoRegisterVirtualProperties(entityClass);
        }

        /// <summary>
        /// Registers PropertySettings for code-only properties
        /// </summary>
        /// <param name="entityClass"></param>
        public void RegisterVirtualPropertiesSettings(Class entityClass)
        {
            this.DoRegisterVirtualPropertiesSettings(entityClass);
        }



        /// <summary>
        /// Provides a place for code-only properties to be registered with 
        /// the CMF schema system. NOTE: This method *must* be overridden in derived classes 
        /// and should *NOT* call the base.RegisterVirtualProperties method (as this will cause 
        /// properties to be registered twice, which will throw an error).
        /// </summary>
        /// <param name="entityClass"></param>
        protected virtual void DoRegisterVirtualProperties(Class entityClass)
        {
            // Default implementation. Do nothing.   
        }

        protected virtual void DoRegisterVirtualPropertiesSettings(Class entityClass)
        {
            // Default implementation. Do nothing.
        }

        
        #region Storage Implementation

        /// <summary>
        /// Initialises the storage schema for objects of this "class". An environment is 
        /// provided by callers to work within.
        /// <para>Note, when implementing this method, the base implementation should *not* be called.</para>
        /// </summary>
        /// <param name="schemaVersion"></param>
        /// <param name="schemaStatus"></param>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected abstract OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment);

        /// <summary>
        /// Initialises the storage schema for objects of this "class". An environment is 
        /// provided by callers to work within.
        /// <para>Note, when implementing this method, the base implementation should *not* be called.</para>
        /// </summary>
        /// <param name="schemaVersion"></param>
        /// <param name="schemaStatus"></param>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected abstract OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment);

        /// <summary>
        /// Initialises the storage schema for objects of this "class". An environment is 
        /// provided by callers to work within.
        /// <para>Note, when implementing this method, the base implementation should *not* be called.</para>
        /// </summary>
        /// <param name="schemaVersion"></param>
        /// <param name="schemaStatus"></param>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected abstract OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment);

        /// <summary>
        /// Initialises the storage schema for objects of this "class". An environment is 
        /// provided by callers to work within.
        /// <para>Note, when implementing this method, the base implementation should *not* be called.</para>
        /// </summary>
        /// <param name="schemaVersion"></param>
        /// <param name="schemaStatus"></param>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected abstract OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment);

        /// <summary>
        /// Initialises the storage schema for objects of this "class". An environment is 
        /// provided by callers to work within.
        /// <para>Note, when implementing this method, the base implementation should *not* be called.</para>
        /// </summary>
        /// <param name="schemaVersion"></param>
        /// <param name="schemaStatus"></param>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected abstract OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment);


        protected virtual OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
        {
            // Base implementation: Do nothing
            return OperationResult.Success;
        }


        #endregion // Storage Implementation



        #region Storage Implementation Shorthands


        /// <summary>
        /// Syntax shorthand used to set default property value settings on a specified property
        /// </summary>
        [Obsolete("Use static version of this method in ValueSettings")]
        protected virtual void SetPropertyValueSettings(Guid domainId, string propertyName, ValueSettings settings)
        {
            ValueSettings.SetDefaultValueSettings(domainId, propertyName, settings);
        }


        /// <summary>
        /// Syntax shorthand used to set default property value settings on a specified property
        /// </summary>
        [Obsolete("Use static version of this method in ValueSettings")]
        protected virtual void SetPropertyValueSettings(Guid propertyId, ValueSettings settings)
        {
            ValueSettings.SetDefaultValueSettings(propertyId, settings);
        }

        /// <summary>
        /// Shorthand to assign property settings to the specified property, saving the settings and the assignment
        /// </summary>
        /// <param name="property"></param>
        /// <param name="settings"></param>
        [Obsolete("Use static version of this method in ValueSettings")]
        protected virtual void SetPropertyValueSettings(Property property, ValueSettings settings)
        {
            ValueSettings.SetDefaultValueSettings(property, settings);
        }



        /// <summary>
        /// Syntax shorthand used to (persistently) set default property settings 
        /// on a specified property
        /// </summary>
        [Obsolete("Use static version of this method in PropertySettings")]
        protected virtual void SetPropertySettings(Guid domainId, string propertyName, PropertySettings settings)
        {
            PropertySettings.SetDefaultPropertySettings(domainId, propertyName, settings);
        }


        /// <summary>
        /// Syntax shorthand used to (persistently) set default property settings on a 
        /// specified property
        /// </summary>
        [Obsolete("Use static version of this method in PropertySettings")]
        protected virtual void SetPropertySettings(Guid propertyId, PropertySettings settings)
        {
            PropertySettings.SetDefaultPropertySettings(propertyId, settings);
        }

        /// <summary>
        /// Shorthand to assign default property settings to the specified property, 
        /// saving the settings and the assignment
        /// </summary>
        /// <param name="property"></param>
        /// <param name="settings"></param>
        [Obsolete("Use static version of this method in PropertySettings")]
        protected virtual void SetPropertySettings(Property property, PropertySettings settings)
        {
            PropertySettings.SetDefaultPropertySettings(property, settings);
        }



        protected virtual void SetClassPropertySettings(CMFEnvironment environment, Guid entityClassId, Guid propertyId, PropertySettings settings)
        {
            PropertySettings.SetClassPropertySettings(environment, entityClassId, propertyId, settings);
        }


        protected virtual void SetClassPropertySettings(Class entityClass, Property property, PropertySettings settings)
        {
            PropertySettings.SetClassPropertySettings(entityClass, property, settings);
        }



        [Obsolete("Use static version of this method in ValueSettings")]
        protected virtual void SetClassValueSettings(CMFEnvironment environment, Guid entityClassId, Guid propertyId, ValueSettings settings)
        {
            ValueSettings.SetClassValueSettings(environment, entityClassId, propertyId, settings);
        }


        [Obsolete("Use static version of this method in ValueSettings")]
        protected virtual void SetClassValueSettings(Class entityClass, Property property, ValueSettings settings, string fieldKey = null)
        {
            ValueSettings.SetClassValueSettings(entityClass, property, settings, fieldKey);
        }


        #endregion


        #endregion // EntityType Implementation



        #region Protected Methods

        protected Class GetDefaultClass(CMFEnvironment environment, bool raiseExceptions)
        {
            var classDomain = this.DoGetDefaultClassDomain(environment);
            if (classDomain == null)
            {
                if (!raiseExceptions) return null;
                throw new Exception(String.Format("Internal Error: Could not get default class for entity type {0} because no default domain was returned. This entity type may not correctly implement DoGetDefaultClassDomain()", this));
            }

            var className = this.DoGetDefaultClassName();
            if (String.IsNullOrEmpty(className))
            {
                if (!raiseExceptions) return null;
                throw new Exception(String.Format("Internal Error: Could not get default class for entity type {0} because no default class name was returned. This entity type may not correctly implement DoGetDefaultClassName()", this));
            }

            Class result;
            if (!environment.Classes.TryGetItem(classDomain.Id, className, out result))
            {
                if (!raiseExceptions) return null;
                throw new Exception(String.Format("Internal Error: Could not get default class for entity type {0} because the class (\"{1}\") could not be loaded. This entity type may not correctly implement DoGetDefaultClassName()", this, className));
            }

            return result;
        }


        #endregion // Protected Methods
    }
}
