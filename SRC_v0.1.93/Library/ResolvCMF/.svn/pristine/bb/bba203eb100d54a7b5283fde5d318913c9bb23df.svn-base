using System;
using System.Collections.Generic;
using System.Text;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;


namespace Resolv.CMF
{
    #region Supporting Types

    public abstract class NamedCMFObjectId : CMFIdentifierSimple<Guid>
    {
        protected NamedCMFObjectId(CMFType objectType, Guid objectIdentifier)
            : base(objectType, objectIdentifier)
        {
        }
    }

    #endregion // Supporting Types


    public abstract class NamedCMFObject : CMFObjectSecurableBase<NamedCMFObject.CMFType>, INamedCMFObject
    {

        protected Guid _id;
        protected string _name;

        private Domain _domain;
        private Guid _domainId;



        #region Constructors

        /// <summary>
        /// Instantiate a new initialised object (either new, virtual, or existing)
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="args"></param>
        protected NamedCMFObject(CMFEnvironment environment) 
            : base(environment)
        {
        }

        #endregion // Constructors



        #region Public Properties

        public virtual Guid Id
        {
            get { return _id; }
            set { SetValueAndFlag<Guid>(ref _id, value); }
        }


        /// <summary>
        /// Unique string identifier, for internal use
        /// </summary>
        public virtual string Name
        {
            get { return _name; }
            set { SetValueAndFlag<string>(ref _name, value); }
        }


        /// <summary>
        /// Gets or sets the Name of this object, using a CMFName-derived object, which uniquely 
        /// identifies the object (domain + string identifier)
        /// </summary>
        public virtual CMFName CMFName
        {
            get { return this.GetCMFType<NamedCMFObject.CMFType>().NewCMFName(this.DomainId, this.Name); }
            set
            {
                if (value == null)
                    throw new ArgumentNullException("value");

                if (value.IsIndeterminate)
                {
                    this.Name = "";
                    return;
                }

                this.Name = value.Name;
                this.DomainId = value.DomainEID;
            }
        }

        public bool IsNameValid(string name)
        {
            MessageCollection validationMessagesDummy = null;
            return this.DoGetIsNameValid(name, ref validationMessagesDummy, false);
        }

        public bool IsNameValid(string name, ref MessageCollection validationMessages)
        {
            return this.DoGetIsNameValid(name, ref validationMessages, true);
        }

        protected virtual bool DoGetIsNameValid(string name, ref MessageCollection validationMessages, bool returnValidationMessages)
        {
            // STEP 1: Handle empty names
                if (String.IsNullOrEmpty(name))
                {
                    if (this.GetCMFType().NameIsOptional)
                    {
                        // Empty name is allowed
                        return true;
                    }

                    if (returnValidationMessages)
                    {
                        MessageCollection.Append(
                            messageCollection: ref validationMessages, 
                            type: MessageType.ValidationError, 
                            title: "Name is Required", 
                            description: "You must supply a unique name for this item", 
                            code: "REQUIRED"
                        );
                    }

                    return false;
                }

            // STEP 2: Ensure that name is not in use
                IList<ICMFObjectLibrary> libraries;
                if (
                    (this.DomainId != Guid.Empty) 
                    && this.Environment.TryGetLocalObjectLibraries(this, out libraries)
                    )
                {
                    foreach (ICMFObjectLibrary library in libraries)
                    {
                        INamedCMFObjectLibrary namedLibrary = library as INamedCMFObjectLibrary;
                        if (namedLibrary == null)
                            continue;

                        NamedCMFObject existingItem;
                        if (!namedLibrary.TryGetObject(this.DomainId, name, out existingItem))
                            continue;   // Name is not used in library

                        if (existingItem != this)
                        {
                            if (returnValidationMessages)
                            {
                                MessageCollection.Append(
                                    messageCollection: ref validationMessages,
                                    type: MessageType.ValidationError, 
                                    title: "Name is in Use", 
                                    description: String.Format("The name \"{0}\" is already in use by another item. You must supply a unique name for this item", name),
                                    code: "NOTUNIQUE"
                                );
                            }
                            return false;
                        }
                    }
                }

            // RETURN: Is Valid
            return true;
        }


        /// <summary>
        /// Gets or sets the Domain that the object resides within. The DomainId property will be updated 
        /// accordingly if this property is changed.
        /// </summary>
        public Domain Domain
        {
            get { return Entity.GetCachedEntityReference<Domain>(this.Environment, _domainId, ref _domain); }
            set
            {
                if (SetCachedNamedCMFObjectReferenceAndFlag<Domain>(ref _domainId, value, ref _domain))
                    OnDomainChanged();
            }
        }

        /// <summary>
        /// Gets or sets the EID (Entity ID) of the domain that the object resides within. The Domain 
        /// property will be updated accordingly if this property is changed.
        /// </summary>
        public Guid DomainId
        {
            get { return _domainId; }
            set
            {
                if (SetCachedNamedCMFObjectReferenceAndFlag<Domain>(ref _domainId, value, ref _domain))
                    OnDomainChanged();
            }
        }


        /// <summary>
        /// Returns a string "title" for this object, made up of either; the 
        /// object "title, or the internal unique name.
        /// </summary>
        /// <returns></returns>
        public string GetTitleOrName()
        {
            var titledEntity = this as ITitledObject;
            if (titledEntity != null)
            {
                if (this.IsReading)
                {
                    return "{Title Loading}";
                }

                return titledEntity.Title;
            }

            return this.Name;
        }


        /// <summary>
        /// Returns either: the internal unique name, or the Type and Internal ID
        /// </summary>
        /// <returns></returns>
        public virtual string GetNameOrIdentity()
        {
            var name = this.Name;
            if (!String.IsNullOrWhiteSpace(name))
                return name;

            return this.Identifier.ToString();
        }

        /// <summary>
        /// Returns a string "title" for this object, made up of either; the 
        /// object "title, or the internal unique name, or the Type and Internal ID
        /// </summary>
        /// <returns></returns>
        public virtual string GetTitleOrNameOrIdentity()
        {
            var titleOrName = this.GetTitleOrName();
            if (!String.IsNullOrWhiteSpace(titleOrName))
                return titleOrName;

            return this.Identifier.ToString();
        }

        /// <summary>
        /// Returns a string "title" *and* a Name or ID to uniquely identify the object. 
        /// This is primarily useful in debugging output.
        /// </summary>
        /// <param name="includeType"></param>
        /// <returns></returns>
        public virtual string GetTitleAndIdentity(bool includeType = true)
        {
            StringBuilder result = new StringBuilder();

            if (includeType)
            {
                var cmfType = this.GetCMFType();
                result.Append(cmfType.Title);
                result.Append(": ");
            }

            var titledObject = this as ITitledObject;
            if (titledObject != null)
            {
                if (this.IsReading)
                {
                    result.Append("{Title Loading}");
                }
                //else if (!this.Detail.HasFlag(ObjectDetailLevel.FlagPropertiesAll))
                //{
                //    result.Append("{Title Not Yet Loaded}");
                //}
                else
                {
                    result.Append("\"");
                    result.Append(titledObject.Title);
                    result.Append("\" (");
                }
            }

            var name = this.Name;
            if (string.IsNullOrEmpty(name))
            {
                result.Append("Id ");
                result.Append(this.Id.ToString());
            }
            else
            {
                result.Append("Name \"");
                result.Append(name);
                result.Append("\"");
            }

            if (titledObject != null)
            {
                result.Append(")");
            }

            return result.ToString();
        }





        public NamedValue<T> ToNamedValue<T>() 
            where T : NamedCMFObject
        {
            var titledEntity = this as ITitledObject;
            string description;
            string title;
            if (titledEntity != null)
            {
                title = titledEntity.Title;
                description = titledEntity.Description;
            }
            else
            {
                title = this.Name;
                description = "";
            }

            return new NamedValue<T>((T)this, title, description);
        }


        #endregion // Public Properties



        #region NamedCMFObject Implementation

        protected virtual void OnDomainChanged()
        {
            // Default Implementation: Do nothing
        }

        #endregion // NamedCMFObject Implementation





        #region CMFObject Implementation

        public override Type CMFTypeInfo
        {
            get { throw new NotImplementedException("Objects must not derive directly from NamedCMFObject. Instead, use the provided base class NamedCMFObjectBase<TCMFType>"); }
        }


        protected override FieldValueCollection DoGetFieldValues()
        {
            // STEP 1: Call on base method to create FieldValueCollection 
            //         and fill with core properties
                var values = base.DoGetFieldValues();

            // STEP 2: Get reference to this object's CMFType
                var cmfType = this.GetCMFType<NamedCMFObject.CMFType>();

            // STEP 3: Add field values specific to this CMF type
                // FIELD: ID
                values.Add(cmfType.StorageField_ID, this.Id);

                // FIELD: DomainEID
                values.Add(cmfType.StorageField_DomainEID, this._domainId);

                // FIELD: Name
                values.Add(cmfType.StorageField_Name, this.Name);

            return values;
        }

        protected override FieldValueCollection DoGetIdentityFieldValues()
        {
            // STEP 1: Get reference to CMF Type
                var cmfType = this.GetCMFType<NamedCMFObject.CMFType>();
                

            // STEP 2: Attempt to get valid set of Identifier key values
                // 2a) Select by ID
                var id = (NamedCMFObjectId)this.IdentifierStored;
                if (id.ObjectIdentifier != Guid.Empty)
                {
                    return new FieldValueCollection()
                    {
                        {cmfType.StorageField_ID, id.ObjectIdentifier}
                    };
                }

                // 2b) Select by Name
                // TODO: Implement NameChanged mechanism as for IdentifierChanged
                if (!String.IsNullOrEmpty(this.Name) && (this.Domain != null))
                {
                    return new FieldValueCollection()
                    {
                        {cmfType.StorageField_DomainEID, this.Domain.Id},
                        {cmfType.StorageField_Name, this.Name}
                    };
                }

            // THROW: Invalid Key exception
            throw new InvalidOperationException(String.Format("Invalid call to DoGetIdentityFieldValues. {0} object must have a value set for ID or Domain/Name before calling InitExisting()", this.GetType().Name));
        }

        protected override void DoFillIdentifiers(CMFObjectInitArgs args)
        {
            // STEP 1: Get args as native
                var argsNative = args as NamedCMFObjectInitArgs;
                if (argsNative == null)
                    throw new ArgumentException("Invalid Init Args for Named CMF Object. Named CMF Object constructors expect args derived from NamedCMFObjectInitArgs");

            // STEP 2: Ensure Id is initialised
                // 2a) Apply ID from args (always takes precedence)
                if (argsNative.Id != null && argsNative.Id.ObjectIdentifier != Guid.Empty)
                    this.Id = argsNative.Id.ObjectIdentifier;

                // 2b) Generate new ID for New and Virtual objects
                if ((this.Id == Guid.Empty) && (argsNative.State != ObjectInitState.Existing))
                    this.Id = Guid.NewGuid();   

            // STEP 3: Initialise name / domain EID if possible
                // 3a) Domain and string name in args take precendance - only as a complete 
                //     pair however!
                if (argsNative.Name != null)
                {
                    if ((argsNative.Name.DomainEID != Guid.Empty) && !String.IsNullOrEmpty(argsNative.Name.Name))
                    {
                        this.Name = argsNative.Name.Name;
                        this.DomainId = argsNative.Name.DomainEID;
                    }
                }
                    
            // STEP 5: THROW exception if we still don't have a valid name/id/domain eid
                if ((this.Id == Guid.Empty) && (String.IsNullOrEmpty(this.Name) || (this.DomainId == Guid.Empty)))
                {
                    throw new ArgumentException("Invalid Init Args for Named CMF Object. An identifier was not specified, and none has been provided directly. Either an ID is required, or a Domain/Object Name pair");
                }
        }


        protected override OperationResult DoReadProcessData(StorageTableData data, CMFObjectReadArgs args)
        {
            // STEP 1: Read in core fields (ID, Name, Domain, Modified Date)
                OperationResult result = base.DoReadProcessData(data, args);
                if (result.HasFlag(OperationResult.Failure))
                    return result;  

            // STEP 2: Read in values
                var cmfType = this.GetCMFType<NamedCMFObject.CMFType>();

                // FIELD: ID 
                this._id = (Guid)data.GetValue(cmfType.StorageField_ID);                // This value should never be DBNull. Big trouble if it is!

                // FIELD: DomainEID
                this._domainId = (Guid)data.GetValue(cmfType.StorageField_DomainEID);  // This value should never be DBNull. Big trouble if it is!
                this._domain = null;        // Clear cached reference

                // FIELD: Name
                this._name = data.GetValueAsString(cmfType.StorageField_Name, "");      // This value should never be DBNull. TODO: Determine what to do if it is null!

            return OperationResult.Success;
        }


        protected override void DoFillReferencedObjectsInfo(List<CMFObjectReference> referencedObjects, ReferenceInfo filter)
        {
            // STEP 1: Get any objects referenced by base class (and initialise result)
                base.DoFillReferencedObjectsInfo(referencedObjects, filter);

            // STEP 2: Domain field
                var domainReferenceInfo = ReferenceInfo.TargetIsParent | ReferenceInfo.TargetIsBackpointer | ReferenceInfo.TargetIsSourceDependency;
                if ((filter & domainReferenceInfo) != ReferenceInfo.UNDEFINED)
                {
                    if ((this.Domain != null) && (this.Domain != this))
                    {
                        referencedObjects.Add(new CMFObjectReference(this, this.Domain, domainReferenceInfo));
                    }
                }
            
        }


        #endregion // CMFObject Implementation




        #region Equality Testing

        // Implementing classes MUST implement this property
        //public override CMFIdentifier Identifier
        //{
        //    get { return new NamedCMFObjectId(this.GetCMFType(), this.Id); }
        //}

        #endregion


        #region Net Framework Implementation

        public override string ToString()
        {
            var result = new StringBuilder();
            result.Append("{");

                result.Append(this.GetType().Name);

                var titledObject = this as ITitledObject;
                if (titledObject != null)
                {
                    if (this.IsReading)
                    {
                        result.Append("(loading...)");
                    }
                    else
                    {
                        result.Append(" \"");
                        result.Append(titledObject.Title);
                        result.Append("\"");                                            
                    }
                }

                result.Append(": Name=\"");
                result.Append(this.Name);

                result.Append("\", Domain=\"");
                result.Append(this.Domain.Name);

                result.Append("\", Id=");
                result.Append(this.Id);

            result.Append("}");

            return result.ToString();
        }

        #endregion


        #region ICMFCopyable<CMFObject> Support

        protected override void DoFillCopyInstance(CMFObject target, CMFEnvironment targetEnvironment, Extensions.System.CopyDepth depth)
        {
            // STEP 1: Call on base functionality
                base.DoFillCopyInstance(target, targetEnvironment, depth);

            // STEP 2: Get reference to native interface of target
                // An exception will be raised if supplied target is null or of wrong type
                var targetNative = GetFillCopyInstanceAs<NamedCMFObject>(target);

            // STEP 3: Copy Properties
                targetNative._domainId = this._domainId;
                targetNative._id = this._id;
                targetNative._name = this._name;

            // STEP 4: Copy cached references
                targetNative._domain = targetEnvironment.GetLocalObjectReference(this._domain) as Domain;

        }

        #endregion // ICMFCopyable<CMFObject> Support


        #region Static Helper Methods


        public static string GetNameOrIdentity(NamedCMFObject target, string nullTitle = "(NULL)")
        {
            return (target == null)
                ? nullTitle
                : target.GetNameOrIdentity();
        }

        public static string GetTitleOrNameOrIdentity(NamedCMFObject target, string nullTitle = "(NULL)")
        {
            return (target == null)
                ? nullTitle
                : target.GetTitleOrNameOrIdentity();
        }

        public static string GetTitleOrName(NamedCMFObject target, string nullTitle = "(NULL)")
        {
            return (target == null) 
                ? nullTitle 
                : target.GetTitleOrName();
        }

        /// <summary>
        /// Returns the NamedObject Title, Object Type and Name or title
        /// </summary>
        /// <returns></returns>
        public static string GetTitleAndIdentity(NamedCMFObject target, string nullTitle = "(NULL)", bool includeType = true)
        {
            return (target != null) 
                ? target.GetTitleAndIdentity(includeType)
                : nullTitle;
        }


        /// <summary>
        /// Returns a NamedCMFObject instance, loading it from storage if necessary
        /// </summary>
        /// <typeparam name="T">NamedCMFObject derived Type</typeparam>
        /// <param name="library">Reference to master "library" with access to all objects of the specified type</param>
        /// <param name="id"></param>
        /// <returns></returns>
        public static T GetNamedCMFObjectReference<T>(INamedCMFObjectLibrary<T> library, Guid id) 
            where T : NamedCMFObject
        {
            // STEP 1: Handle empty "Null" reference
                if (id == Guid.Empty)
                    return null;

            // STEP 2: Fetch Named CMF Object
            return library.GetItem(id);
        }


        /// <summary>
        /// Returns a NamedCMFObject reference, loading the object from the system if necessary 
        /// and storing the result in a "local" cache field.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="eid"></param>
        /// <param name="library"></param>
        /// <param name="cacheReference"></param>
        /// <returns></returns>
        public static T GetCachedNamedCMFObjectReference<T>(INamedCMFObjectLibrary<T> library, Guid eid, ref T cacheReference) where T : NamedCMFObject
        {
            // STEP 1: Load and cache reference if required
            if (cacheReference == null)
            {
                cacheReference = GetNamedCMFObjectReference<T>(library, eid);
            }

            // RETURN: Cached reference
            return cacheReference;
        }


        /// <summary>
        /// Returns a NamedCMFObject instance, loading it from storage if necessary
        /// </summary>
        /// <typeparam name="T">NamedCMFObject derived Type</typeparam>
        /// <param name="domainEID"></param>
        /// <param name="name"></param>
        /// <param name="library">Reference to master "library" with access to all objects of the specified type</param>
        /// <returns></returns>
        public static T GetNamedCMFObjectReference<T>(INamedCMFObjectLibrary<T> library, Guid domainEID, string name)
            where T : NamedCMFObject
        {
            // STEP 1: Handle empty "Null" reference
            if (domainEID == Guid.Empty)
                return null;

            if (String.IsNullOrEmpty(name))
                return null;

            // STEP 2: Fetch Named CMF Object using name reference
            return library.GetItem(domainEID, name);
        }


        /// <summary>
        /// Returns a NamedCMFObject reference, loading the object from the system if necessary 
        /// and storing the result in a "local" cache field.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="domainEID">The Entity ID of the Domain within which to search for the string name</param>
        /// <param name="name">string "Name", uniquely identifying the object within the target domain</param>
        /// <param name="library"></param>
        /// <param name="objectCacheField"></param>
        /// <returns></returns>
        public static T GetCachedNamedCMFObjectReference<T>(INamedCMFObjectLibrary<T> library, Guid domainEID, string name, ref T objectCacheField) where T : NamedCMFObject
        {
            // STEP 1: Load and cache reference if required
            if (objectCacheField == null)
            {
                objectCacheField = GetNamedCMFObjectReference<T>(library, domainEID, name);
            }

            // RETURN: Cached reference
            return objectCacheField;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="idField"></param>
        /// <param name="value"></param>
        /// <returns>TRUE if the value was changed. FALSE if the specified value was equal to the existing value</returns>
        public static bool SetNamedCMFObjectReference<T>(ref Guid idField, T value)
            where T : NamedCMFObject
        {
            // STEP 1: Validate arguments
                if ((value != null) && (!value.IsInitialized))
                    throw new ArgumentException(
                        "Specified content object cannot be referenced as it is not yet initialised. Content objects must be initialised with a call to Init[New|Existing|Virtual]"
                    );

                // STEP 2: Determine if existing value matches proposed value
                    if (value == null)
                    {
                        if (idField == Guid.Empty)
                            return false;
                    }
                    else if (value.Id == idField)
                    {
                        return false;
                    }

                // STEP 3: Perform assignment
                    idField = (value == null) 
                        ? Guid.Empty 
                        : value.Id;

            // RETURN: TRUE to indicate the value was changed
            return true;
        }


        /// <summary>
        /// Updates a Guid field holding a NamedCMFObject ID, while invalidating cached data on any change.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="idField"></param>
        /// <param name="value"></param>
        /// <param name="objectCacheField">Reference to the backing cache field used to hold cached object references</param>
        /// <returns>TRUE if the value was changed. FALSE if the specified value was equal to the existing value</returns>
        public static bool SetCachedNamedCMFObjectReference<T>(ref Guid idField, T value, ref T objectCacheField)
            where T : NamedCMFObject
        {
            // STEP 1: Update cached reference (always do this even if the EID hasn't changed - just incase a 
            //         caller wants to switch entity instances)
                bool result = (objectCacheField != value);    // Test for referential equality (not value equality - i.e. default class behaviour)
                objectCacheField = value;

            // STEP 2: Call on base flag-modified functionality for entity references (equality based on EID)
                result |= SetNamedCMFObjectReference<T>(ref idField, value);

            // RETURN: TRUE if the stored EID and/or the cached instance changed
            return result;
        }

        /// <summary>
        /// Updates a Guid field holding a NamedCMFObject ID, while invalidating cached data on any change.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="idField"></param>
        /// <param name="idValue"></param>
        /// <param name="objectCacheField">Reference to the backing cache field used to hold cached object references</param>
        /// <returns>TRUE if the value was changed. FALSE if the specified value was equal to the existing value</returns>
        public static bool SetCachedNamedCMFObjectReference<T>(ref Guid idField, Guid idValue, ref T objectCacheField)
            where T : NamedCMFObject
        {
            // STEP 1: ABORT if nothing to do
                if (idField == idValue)
                    return false;

            // STEP 2: Record assigned ID value and CLEAR cache
                idField = idValue;
                objectCacheField = null;

            // RETURN: TRUE to indicate a new value was assigned/cache cleared
            return true;
        }



        #endregion


        #region NamedCMFObject CMFType

        public abstract class CMFType : CMFTypeSecurableBase
        {
            protected CMFType(CMFSystem system) 
                : base(system)
            {
            }


            #region Public Methods

            /// <summary>
            /// Loads all defined objects of this type
            /// </summary>
            /// <param name="environment"> </param>
            /// <param name="result"> </param>
            /// <returns></returns>
            public OperationResult ReadAll(CMFEnvironment environment, CMFObjectReadArgs args, out IEnumerable<CMFObject> result)
            {
                object returnData;
                environment.StorageDevice.Read(
                    environment,
                    this, 
                    null,
                    args,
                    new ReadArgs(
                        StorageTable,
                        StorageTable.Fields
                    ),
                    environment.StorageDevice.ReadDataHandler_InitMultipleObjects, 
                    out returnData
                );

                // RETURN: Success + Result Data (if possible)
                if (returnData is IEnumerable<CMFObject>)
                {
                    result = returnData as IEnumerable<CMFObject>;
                    return OperationResult.Success;
                }

                // RETURN: Failure
                result = null;
                return OperationResult.Failure;

            }

            #endregion // Public Methods


            #region CMFType Implementation

            public override CMFObjectInitArgs NewObjectInitArgs(CMFEnvironment environment, ObjectInitState state)
            {
                return new NamedCMFObjectInitArgs(state);
            }

            #endregion // CMFType Implementation


            #region NamedCMFObject.CMFType Implementation

            public abstract bool NameIsOptional { get; }

            //public abstract StorageTableInfo StorageTable { get; }                // <-- In CMFTypeBase now   
            public abstract StorageFieldInfo StorageField_ID { get; }
            public abstract StorageFieldInfo StorageField_DomainEID { get; }
            public abstract StorageFieldInfo StorageField_Name { get; }

            //public abstract StorageFieldInfo StorageField_ModifiedDate { get; }   // <-- In CMFTypeBase now

            /// <summary>
            /// Returns a CMF Name identifier (of the appropriate type) initialised with 
            /// the specified domain and string name
            /// </summary>
            /// <param name="domain"></param>
            /// <param name="name"></param>
            /// <returns></returns>
            public abstract CMFName NewCMFName(Guid domainEID, string name);

            /// <summary>
            /// Returns a CMF Identifier (of the appropriate type) for NamedCMFObjects 
            /// of this type
            /// </summary>
            /// <param name="id"></param>
            /// <returns></returns>
            public abstract CMFIdentifier NewCMFId(Guid id);

            #endregion
        }

        #endregion // END: NamedCMFObject.CMFType

    }   // END: NamedCMFObject



    public abstract class NamedCMFObjectBase<TCMFType> : NamedCMFObject 
        where TCMFType : NamedCMFObject.CMFType
    {
        protected NamedCMFObjectBase(CMFEnvironment environment) 
            : base(environment)
        {
        }

        public override Type CMFTypeInfo
        {
            get { return typeof(TCMFType); }
        }
    }
}