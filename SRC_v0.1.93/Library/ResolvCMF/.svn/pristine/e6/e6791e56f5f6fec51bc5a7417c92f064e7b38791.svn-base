using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using Resolv.CMF.Storage;

namespace Resolv.CMF.Schema
{
    //public delegate void ObjectLoaded(CMFObject target, int count);

    [Flags]
    public enum StorageSchemaInitializeArgs
    {
        NONE = 0x0,

        Properties = 0x1,
        Schemata = 0x2,
        Classes = 0x4,

        PropertySettings = 0x8,
        ValueSettings = 0x10,

        Instances = 0x100,

        /// <summary>
        /// Includes Properties, Schemata and Classes (all non-entity, non-circular dependent schema information)
        /// </summary>
        SchemaObjects = Properties | Schemata | Classes,

        /// <summary>
        /// Includes all Schema Parts
        /// </summary>
        ALL = SchemaObjects | PropertySettings | ValueSettings | Instances,
    }


    public abstract class CMFType : IEquatable<CMFType>, IStorageInitializer, ITitledObject
    {
        #region Instance Members

        #region Constructors

        protected CMFType(CMFSystem system)
        {
            this.System = system;
            this.Key = GetKey(this.GetType());
            this.IdentifierKey = GetIdentifierKey(this.GetType());
        }

        #endregion


        /// <summary>
        /// Returns the full assembly-qualified name of this (CLR) type. Used for referencing 
        /// System-specific instances in the Types collection.
        /// </summary>
        public string Key { 
            get;
            protected set;
        }

        /// <summary>
        /// Returns a unique name that can be prepended to an object identifier as a namespace, 
        /// ensuring uniqueness across the entire System. 
        /// <para>Typically this is the same as the CLR type name of the CMFType, however, in 
        /// cases where a branch of derived CMFTypes are interoperable it may be overridden 
        /// and set to the name of the base class.</para>
        /// </summary>
        public string IdentifierKey
        {
            get;
            protected set;
        }


        /// <summary>
        /// Reference to the parent System
        /// </summary>
        public CMFSystem System
        {
            // TODO: This class could possibly be made into a singleton, but that may not be wise...
            /* Switching this to a singleton would preclude being able to set up multiple systems 
             * per database etc (allowing each system to have it's own slightly different copy of 
             * a StorageTable object referenced by a CMFType). At present this sort of scheme is 
             * possible as all "constants" are defined within the System instance.
             */

            get;
            protected set;
        }


        public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
        {
            if (environment == null)
                throw new ArgumentNullException("environment");

            if (environment.StorageDevice.ConnectionState != StorageConnectionState.Open)
                throw new ArgumentException("environment is not correctly initialised with an open storage device", "environment");

            return DoInitializeStorage(version, schemaStatus, environment, args);
        }


        #region CMFType Implementation

        /// <summary>
        /// Returns a new instance of this CMF Type
        /// </summary>
        /// <returns></returns>
        public abstract CMFObject NewObject(CMFEnvironment environment);

        /// <summary>
        /// Returns default initialisation arguments (of the correct type) for 
        /// the specified type
        /// </summary>
        public abstract CMFObjectInitArgs NewObjectInitArgs(CMFEnvironment environment, ObjectInitState state);


        /// <summary>
        /// Initialises the storage schema for objects of this "class". An environment is 
        /// provided by callers to work within. The default method delegates to a number of DoInitialiseStorageXXX 
        /// methods (e.g. DoInitializeStorageProperties, DoInitializeStorageSchemata etc). Only override this method 
        /// if some special handling is required for non-standard definition data.
        /// <para>Note, when implementing this method, the base implementation should *not* be called.</para>
        /// </summary>
        /// <param name="schemaVersion"></param>
        /// <param name="schemaStatus"></param>
        /// <param name="environment"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        protected abstract OperationResult DoInitializeStorage(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args);


        /// <summary>
        /// Returns the appropriate library/ies for the class, from the specified 
        /// environment. A library is an authorative source for all instances 
        /// of CMFObjects of this type within the environment. This method may 
        /// return Null if this cmf type does not have an associated library.
        /// </summary>
        /// <param name="environment"></param>
        /// <returns>A reference to the environment's library for objects of 
        /// this type</returns>
        public abstract IList<ICMFObjectLibrary> GetLibraries(CMFEnvironment environment);


        /// <summary>
        /// Returns the title (user friendly) name of this CMF type
        /// </summary>
        /// <returns></returns>
        protected abstract string DoGetTitle();


        /// <summary>
        /// Returns a description of this CMF type.
        /// </summary>
        /// <returns></returns>
        protected abstract string DoGetDescription();


        #endregion // CMFType Implementation


        #region Equality Testing

        public override bool Equals(object obj)
        {
            return this.Equals(obj as CMFType);
        }

        public override int GetHashCode()
        {
            return this.Key.GetHashCode();
        }


        #region Implementation of IEquatable<CMFType>

        public bool Equals(CMFType other)
        {
            if (other == null)
                return false;

            if (other.GetType() != this.GetType())
                return false;

            return this.Key == other.Key;
        }

        #endregion


        #endregion // Equality Testing


        #region ITitledObject Implementation

        public string Title
        {
            get { return DoGetTitle(); }
            set { throw new ReadOnlyException(); }
        }

        public bool TitleIsEditable
        {
            get { return false; }
        }

        public string Description
        {
            get { return DoGetDescription(); }
            set { throw new ReadOnlyException(); }
        }


        public bool DescriptionIsEditable
        {
            get { return false; }
        }

        #endregion // ITitledObject Implementation


        #endregion // Instance Members



        #region Static Helper Methods


        public static string GetKey(Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type", "Could not return CMFType key for null CLR Type");

            return type.AssemblyQualifiedName;
        }

        public static string GetIdentifierKey(Type type)
        {
            if (type == null)
                throw new ArgumentNullException("type", "Could not return CMFType key for null CLR Type");

            return type.FullName;
        }


        public static bool TryParseKey(string cmfTypeKey, out string assemblyName, out string typeName)
        {
            string[] keyParts = cmfTypeKey.Split(',');
            assemblyName = "";
            typeName = "";

            // OPTION 1: Key contains both assembly name and type name
                if (keyParts.Length > 2)
                {
                    // Take first element to be Type Name
                    typeName = keyParts[0];

                    // Take remaining elements as Assembly Name (fully qualified)
                    var assemblyParts = new string[keyParts.Length - 1];
                    Array.Copy(keyParts, 1, assemblyParts, 0, keyParts.Length - 1);

                    assemblyName = String.Join(",", assemblyParts);
                    assemblyName = assemblyName.Trim();

                    if (assemblyName == Assembly.GetExecutingAssembly().FullName)
                        assemblyName = "";

                    //if (assemblyName == typeof(CMFType).Assembly.FullName)
                    //    assemblyName = "";

                    return true;
                }
            
            // OPTION 2: Key contains only type name
                if (keyParts.Length == 1)
                {
                    typeName = keyParts[0];
                    assemblyName = Assembly.GetExecutingAssembly().FullName;
                    return true;
                }

            // RETURN: FAILURE
            return false;
        }

        public static Type ParseKey(string cmfTypeKey)
        {
            // STEP 1: Attempt to parse the specified key, extracting the CLR type and Assembly name
                string assemblyName;
                string typeName;

                if (!TryParseKey(cmfTypeKey, out assemblyName, out typeName))
                {
                    throw new ArgumentException("key", "Unrecognised CMF Type key format.");
                }

            // STEP 2: Get a reference to the appropriate assembly
                Assembly assembly = Assembly.GetExecutingAssembly();
                if (!String.IsNullOrEmpty(assemblyName))
                {
                    // Attempt to reference a currently-loaded assembly
                    bool loadedAssemblyUsed = false;
                    foreach (Assembly loadedAssembly in AppDomain.CurrentDomain.GetAssemblies())
                    {
                        if (loadedAssembly.FullName == assemblyName)
                        {
                            loadedAssemblyUsed = true;
                            assembly = loadedAssembly;
                            break;
                        }
                    }

                    if (!loadedAssemblyUsed)
                        assembly = Assembly.LoadFrom(assemblyName);
                }

                if (assembly == null)
                    throw new ArgumentException(String.Format("Could not load specified assembly \"{0}\".", assemblyName));

            // RETURN: The CLR type associated with the CMF type key
            return assembly.GetType(typeName, true);

        }


        #endregion // Static Helper Methods




        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
    }
}
