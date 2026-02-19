using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Storage
{
    public abstract class StorageInitializer : IStorageInitializer
    {
        #region Implementation Details

        /// <summary>
        /// Initialises the storage schema for objects of this "class". An environment is 
        /// provided by callers to work within.
        /// <para>Note, when implementing this method, the base implementation should *not* be called.</para>
        /// </summary>
        /// <param name="version">Identifier specifying which storage schema version to initialise.</param>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected abstract OperationResult DoInitializeProperties(StorageSchemaIdentifier version, CMFEnvironment environment);

        /// <summary>
        /// Initialises the storage schema for objects of this "class". An environment is 
        /// provided by callers to work within.
        /// <para>Note, when implementing this method, the base implementation should *not* be called.</para>
        /// </summary>
        /// <param name="version">Identifier specifying which storage schema version to initialise.</param>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected abstract OperationResult DoInitializeSchemata(StorageSchemaIdentifier version, CMFEnvironment environment);

        /// <summary>
        /// Initialises the storage schema for objects of this "class". An environment is 
        /// provided by callers to work within.
        /// <para>Note, when implementing this method, the base implementation should *not* be called.</para>
        /// </summary>
        /// <param name="version">Identifier specifying which storage schema version to initialise.</param>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected abstract OperationResult DoInitializeClasses(StorageSchemaIdentifier version, CMFEnvironment environment);

        /// <summary>
        /// Initialises the storage schema for objects of this "class". An environment is 
        /// provided by callers to work within.
        /// <para>Note, when implementing this method, the base implementation should *not* be called.</para>
        /// </summary>
        /// <param name="version">Identifier specifying which storage schema version to initialise.</param>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected abstract OperationResult DoInitializePropertySettings(StorageSchemaIdentifier version, CMFEnvironment environment);

        /// <summary>
        /// Initialises the storage schema for objects of this "class". An environment is 
        /// provided by callers to work within.
        /// <para>Note, when implementing this method, the base implementation should *not* be called.</para>
        /// </summary>
        /// <param name="version">Identifier specifying which storage schema version to initialise.</param>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected abstract OperationResult DoInitializeValueSettings(StorageSchemaIdentifier version, CMFEnvironment environment);


        /// <summary>
        /// Initialises any entity instances required to support the class/schema/properties 
        /// defined in this storage initialiser
        /// </summary>
        /// <param name="version"></param>
        /// <param name="environment"></param>
        /// <returns></returns>
        protected virtual OperationResult DoInitializeEntities(StorageSchemaIdentifier version, CMFEnvironment environment)
        {
            // Base implementation: Do nothing
            return OperationResult.Success;
        }

        /// <summary>
        /// Core implementation - calls individual steps in order of: DoInitializeProperties, DoInitializeSchemata, 
        /// DoInitializeClasses, DoInitializePropertySettings, DoInitializeValueSettings, DoInitializeInstances
        /// </summary>
        /// <param name="version"></param>
        /// <param name="environment"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        protected virtual OperationResult DoInitializeStorage(StorageSchemaIdentifier version, CMFEnvironment environment, StorageSchemaInitializeArgs args)
        {
            var result = OperationResult.Success;

            if (args.HasFlag(StorageSchemaInitializeArgs.Properties))
                result = result.CombineLinked(this.DoInitializeProperties(version, environment));

            if (args.HasFlag(StorageSchemaInitializeArgs.Schemata))
                result = result.CombineLinked(this.DoInitializeSchemata(version, environment));

            if (args.HasFlag(StorageSchemaInitializeArgs.Classes))
                result = result.CombineLinked(this.DoInitializeClasses(version, environment));

            if (args.HasFlag(StorageSchemaInitializeArgs.PropertySettings))
                result = result.CombineLinked(this.DoInitializePropertySettings(version, environment));

            if (args.HasFlag(StorageSchemaInitializeArgs.ValueSettings))
                result = result.CombineLinked(this.DoInitializeValueSettings(version, environment));

            if (args.HasFlag(StorageSchemaInitializeArgs.Instances))
                result = result.CombineLinked(this.DoInitializeEntities(version, environment));

            return result;
        }

        #endregion // Implementation Details





        #region IStorageInitializer

        public OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
        {
            if (environment == null)
                throw new ArgumentNullException("environment");

            if (environment.StorageDevice.ConnectionState != StorageConnectionState.Open)
                throw new ArgumentException("environment is not correctly initialised with an open storage device", "environment");

            return this.DoInitializeStorage(version, environment, args);
        }

        #endregion // IStorageInitializer
    }
}
