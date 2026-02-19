using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Storage
{
    /// <summary>
    /// Interface to be implemented by classes that can perform initialisation 
    /// of a storage device (adding schema records and base data)
    /// </summary>
    public interface IStorageInitializer
    {
        OperationResult InitializeStorage(StorageSchemaIdentifier version, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment, StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL);
    }
}
