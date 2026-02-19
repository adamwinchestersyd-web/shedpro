using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Reflection;

using System.Diagnostics;

using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;


namespace Resolv.CMF.Schema
{
    public sealed class ClassLibrary : NamedCMFObjectLibrary<Class, Class.CMFType>
    {
        private bool _coreClassesAreRegistered;


        #region Constructors

        internal ClassLibrary(CMFEnvironment environment)
            : base(environment)
        {
            // Ensure two-way linkage to environment + perform other custom initialisation
            this.Initialize();
        }

        #endregion  // Constructors


        protected override void DoPreInitialize(Class target, StorageTableData data)
        {
            // STEP 1: Delegate to base functionality to initialise id/name/domain etc
                base.DoPreInitialize(target, data);

            // STEP 2: Initialise class-specific properties required for class registration
                var cmfType = Converters.CastTo<Class.CMFType>(this.ItemsCMFType);

                target.BaseId = data.GetValueAsGuid(cmfType.StorageField_BaseCID, Guid.Empty);
                target.EntityTypeAssemblyName = data.GetValueAsString(cmfType.StorageField_CLRAssemblyName, null);
                target.EntityTypeClassName = data.GetValueAsString(cmfType.StorageField_CLREntityTypeClassName, null);
        }



        public override void RegisterItem(Class item)
        {
            // STEP 1: Add item to the collection
                base.RegisterItem(item);

            // STEP 2: Register Virtual Properties and Settings
                EntityType entityType;
                if (item.TryGetEntityType(out entityType))
                {
                    entityType.RegisterVirtualProperties(item);         // Ideally this should be done before adding the class to the collection

                    // TODO: Set up mechanism to register virtual properties settings once environment is initialised
                    if (!this.System.StorageSchema_RSCMFV1.GetStatus(this.Environment).Exists)
                        return;

                    entityType.RegisterVirtualPropertiesSettings(item);                    
                }
        }


        public bool CoreClassesAreRegistered
        {
            get { return _coreClassesAreRegistered; }
        }

        public bool RegisterCoreClasses()
        {
            this.Environment.AutoRegisterIsEnabled = false;

            if ((this.System == null) || (this.Environment.StorageDevice == null))
                return this._coreClassesAreRegistered;

            if (!this.System.StorageSchema_RSCMFV1.GetStatus(this.Environment).Exists)
                return this._coreClassesAreRegistered;

            if (this._coreClassesAreRegistered)
                return true;

            var coreClasses = new List<Class>();

            // STEP 1: Register entity (but don't attempt to register virtual properties yet)
                Class item;

                item = LoadItem(Entity.EntityType.CMF_CLASSID);
                if (item != null)
                {
                    base.RegisterItem(item);
                    coreClasses.Add(item);
                }

                item = LoadItem(TitledEntity.EntityType.CMF_CLASSID);
                if (item != null)
                {
                    base.RegisterItem(item);
                    coreClasses.Add(item);
                }

                item = LoadItem(ValueSettings.EntityType.CMF_CLASSID);
                if (item != null)
                {
                    base.RegisterItem(item);
                    coreClasses.Add(item);
                }

                item = LoadItem(PropertySettings.EntityType.CMF_CLASSID);
                if (item != null)
                {
                    base.RegisterItem(item);
                    coreClasses.Add(item);
                }

                item = LoadItem(SimplePropertySettings.EntityType.CMF_CLASSID);
                if (item != null)
                {
                    base.RegisterItem(item);
                    coreClasses.Add(item);
                }

            // STEP 2: Register virtual properties for each "part-initialised" item 
            //         created in step 1
                foreach (Class coreItem in coreClasses)
                {
                    EntityType entityType = coreItem.EntityType;
                    if (entityType != null)
                    {
                        entityType.RegisterVirtualProperties(coreItem);         // Ideally this should be done before adding the class to the collection (DS. why?? - I don't remember?)
                        entityType.RegisterVirtualPropertiesSettings(coreItem);
                    }
                }

            // STEP 3: FLAG that core classes are registered
                _coreClassesAreRegistered = true;

            // STEP 4: Re-enable auto object registration
                this.Environment.AutoRegisterIsEnabled = true;

            // RETURN: TRUE to indicate that core classes are registered
            return true;
        }


        private Class LoadItem(Guid id)
        {
            // STEP 1: Attempt to load the item
                var item = NewItem();
                var loadResult = item.Initialize(
                    new NamedCMFObjectInitArgs { Id = new ClassId(this.System, id), State = ObjectInitState.Existing, Detail = ObjectDetailLevel.Summary }
                );

            // STEP 2: Check that load attempt was successful
            return loadResult.IsSuccess() ? item : null;
        }




        #region ICMFObjectLibrary Implementation

        public override CMFObjectLibraryBehaviour LibraryBehaviour
        {
            get { return CMFObjectLibraryBehaviour.AuthorativeLibrary; }
        }

        #endregion // ICMFObjectLibrary Implementation



        #region Private Methods


        protected override void OnInitialize()
        {
            // STEP 1: Delegate to base class to perform core initialisation (e.g. setting library link)
                base.OnInitialize();

            // STEP 2: Register core classes (Entity, PropertySettings, SimplePropertySettings), which 
            //         are required in order to load property definitions
                this.RegisterCoreClasses();            
        }


        /// <summary>
        /// Gets immediate children of the specified class
        /// </summary>
        /// <param name="targetDomain"></param>
        /// <param name="parentClass"></param>
        /// <returns></returns>
        public IList<Class> GetChildClasses(Domain targetDomain, Class parentClass)
        {
            var system = this.System;
            var tblClasses = system.StorageSchema_RSCMFV1.Table_Classes;
            var fldBaseId = tblClasses.GetField(Class.CMFType.StorageFieldName_BaseCID);

            // TODO: Consider Target Domain ID field and include in criteria

            return GetClasses(
                new FieldValueCriteria(
                    new FieldValue[]
                    {
                        new FieldValue(fldBaseId, parentClass.Id),
                    }
                )
            );
        }

        /// <summary>
        /// Core method for loading "multiple objects", matching a set of query criteria
        /// </summary>
        /// <param name="filter"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        private IList<Class> GetClasses(FieldValueCriteria filter, NamedCMFObjectInitArgs args = null)
        {
            // STEP 1: Initialise working variables
                var system = this.System;
                var environment = this.Environment;

                // Initialise References
                var tblClasses = system.StorageSchema_RSCMFV1.Table_Classes;
                var fldId = tblClasses.GetField(Class.CMFType.StorageFieldName_CID);

                // Instantiate default init args if none were supplied
                if (args == null)
                {
                    args = NewItemInitArgs(ObjectInitState.Existing);
                    args.Detail = ObjectDetailLevel.ALL;
                }

            // STEP 2: Prepare Read Args
                // Get default read arguments for core table(s)
                var readArgs = new ReadArgs(new[] { tblClasses }, tblClasses.Fields, filter, null, null);

            // STEP 3: Execute query to get core information about entities
                var storageDevice = environment.StorageDevice;

                StorageTableData returnData;
                OperationResult readResult = storageDevice.Read(
                    this.Environment,
                    readArgs,
                    out returnData
                );

                if (!readResult.IsSuccess())
                    throw new Exception("Unexpected error in ClassLibrary.GetClasses(). Read Result was Failure!");

            // STEP 4: Initialise classes from result
                var result = new List<Class>(returnData.Count);
                while (returnData.MoveNext())
                {
                    Guid classId = (Guid)returnData.GetValue(fldId);

                    result.Add(this.GetItem(classId, args));
                }

            return result;
        }


        protected override NamedCMFObjectLibrary<Class, Class.CMFType> GetEnvironmentLibrary(CMFEnvironment environment)
        {
            return environment.Classes;
        }

        protected override void SetEnvironmentLibrary(CMFEnvironment environment, NamedCMFObjectLibrary<Class, Class.CMFType> library)
        {
            if (!(library is ClassLibrary))
                throw new ArgumentException("library must be a ClassLibrary", "library");

            environment.Classes = library as ClassLibrary;
        }

        #endregion // Private Methods
    }
}