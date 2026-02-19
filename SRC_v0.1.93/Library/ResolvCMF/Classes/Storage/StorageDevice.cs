using System;
using System.Diagnostics;
using System.Collections.Generic;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System.Hashing;
using System.Text.RegularExpressions;
using Resolv.CMF.Schema;


namespace Resolv.CMF.Storage
{
    public enum StorageConnectionState
    {
        UNINITIALIZED = 0x0,
        Closed = 0x1,
        Open = 0x2
    }

    public enum StorageSortOrder : int
    {
        Unspecified = 0,
        Descending = -1,
        Ascending = 1
    }


    /// <summary>
    /// Delegate that can be passed to Read() method in order to process results in native format
    /// </summary>
    /// <param name="environment"> </param>
    /// <param name="storageDevice"></param>
    /// <param name="targetObjectType"></param>
    /// <param name="targetObject">(optional) Provides a reference to a previously instantiated PersistentObject which should receive the data</param>
    /// <param name="fields"></param>
    /// <param name="data"></param>
    /// <param name="rows"></param>
    /// <param name="dataProcessed">(optional) This can be assigned in order to have the result returned via the calling PerformRead method as the argument returnData</param>
    /// <returns></returns>
    public delegate OperationResult ReadDataHandler(CMFEnvironment environment, StorageDevice storageDevice, CMFType targetObjectType, CMFObject targetObject, CMFObjectReadArgs args, IList<StorageFieldInfo> fields, object data, out int rows, out object dataProcessed);


    /// <summary>
    /// Base class for storage mechanism provider for Resolv CMF
    /// </summary>
    public abstract class StorageDevice : IDisposable
    {
        string _connectionParameters = "";


        public string ConnectionParameters
        {
            get { return _connectionParameters; }
            set 
            {
                if (_connectionParameters == value) return;

                string oldValue = _connectionParameters;
                _connectionParameters = value;

                if ((!String.IsNullOrWhiteSpace(value)) && (this.ConnectionState == StorageConnectionState.UNINITIALIZED))
                    this.ConnectionState = StorageConnectionState.Closed;

                OnConnectionParametersChange(oldValue, value);
            }
        }

        public StorageConnectionState ConnectionState
        {
            get;
            protected set;
        }


        /// <summary>
        /// Backpointer to associated system. Set on association with system
        /// </summary>
        public CMFSystem System
        {
            get;
            internal set;
        }



        public bool ConnectionOpen()
        {
            // STEP 1: ABORT if nothing to do
                if (this.ConnectionState == StorageConnectionState.Open)
                {
                    // RETURN: NO CHANGE
                    return false;
                }

            // STEP 2: Attempt to Open Connection
                if (!this.DoConnectionOpen())
                {
                    // RETURN: No Change
                    return false;
                }

            // STEP 3: FLAG state and raise events
                // 3a) FLAG Connected
                    this.ConnectionState = StorageConnectionState.Open;

                // 3b) Inform System that we have disconnected
                    if (this.System != null)
                    {
                        this.System.OnConnectionOpened(this);
                    }

            // RETURN: CHANGED
            return true;
        }


        public bool ConnectionClose()
        {
            // STEP 1: ABORT if nothing to do
                if (this.ConnectionState != StorageConnectionState.Open)
                {
                    // RETURN: NO CHANGE
                    return false;
                }

            // STEP 2: Attempt to Close Connection
                if (!this.DoConnectionClose())
                {
                    // RETURN: No Change
                    return false;
                }

            // STEP 3: FLAG state and raise events
                // 3a) FLAG Disconnected
                    this.ConnectionState = StorageConnectionState.Closed;

                // 3b) Inform System that we have disconnected
                    if (this.System != null)
                    {
                        this.System.OnConnectionClosed(this);
                    }

            // RETURN: CHANGED
            return true;

        }



        /// <summary>
        /// Returns a reference to the "current" (or "innermost") open transaction. If no 
        /// transactions are currently open then this property will return NULL.
        /// </summary>
        public StorageTransactionInfo CurrentOpenTransaction
        {
            get
            {
                StorageTransactionInfo transaction;

                for (int i = (this.Transactions.Count - 1); i >= 0; i--)
                {
                    transaction = this.Transactions[i];
                    if (transaction.IsRunning)
                        return transaction;
                }

                return null;
            }
        }

        public IEnumerable<StorageTransactionInfo> OpenTransactions
        {
            get 
            {
                // Ensure that there is no way for outside code to modify the internal list of transactions
                foreach (StorageTransactionInfo transaction in Transactions)
                {
                    if (transaction.IsRunning)
                    {
                        yield return transaction;
                    }
                }
            }
        }

        private List<StorageTransactionInfo> _transactions;
        protected List<StorageTransactionInfo> Transactions
        {
            get
            {
                if (_transactions == null)
                    _transactions = new List<StorageTransactionInfo>();

                return _transactions;
            }
        }


        public OperationResult TransactionStart(string transactionName, out StorageTransactionInfo transaction)
        {
            // STEP 1: Ensure connection open
                this.EnsureConnectionOpen();

            // STEP 2: Call on storage device implementation to open a transaction
                OperationResult result = DoTransactionStart(transactionName, out transaction);

            // STEP 3: FLAG transaction state if step 1 was successful
                if (result.IsSuccess())
                {
                    // DEBUG CODE:
                    //Debug.Print(">>> TRANSACTION STARTED");

                    // If a custom transaction object was not provided by the StorageDevice implementation 
                    // then we'll provide a default one.

                    if (transaction == null)
                        transaction = new StorageTransactionInfo() { Name = transactionName };

                    // Ensure that IsRunning is flagged
                    transaction.IsRunning = true;

                    // Add the transaction to our list of "running" transactions
                    this.Transactions.Add(transaction);

                    // Flag "data changed" to indicate something has changed in the database (i.e. a transaction is now open)
                    result |= OperationResult.DataChanged;
                }
                else if (!result.IsValidResult())
                {
                    throw new Exception("Invalid result received from StorageDevice PerformTransactionStart implementation");
                }

            // RETURN: Success, or Failure
            return result;
        }

        public OperationResult TransactionCancel(StorageTransactionInfo transaction)
        {
            // DEBUG CODE:
            //Debug.Print("TransactionCancel() ...");

            // STEP 1: Ensure connection open
                this.EnsureConnectionOpen();

            // STEP 2: Check input
                if (transaction == null)
                    return OperationResult.Success | OperationResult.Cancelled;

            // STEP 3: Call on storage device implementation to cancel the transaction
                OperationResult result = DoTransactionCancel(transaction);
                if (result.IsSuccess())
                {
                    // DEBUG CODE:
                    //Debug.Print("<<< TRANSACTION CANCELLED (!)");

                    // Set flags on transaction object
                    transaction.IsRunning = false;
                    transaction.Result = OperationResult.Success | OperationResult.Cancelled;

                    // Remove transaction from our list of open transactions
                    Transactions.Remove(transaction);

                    // Flag "data changed" to indicate something has changed in the database (i.e. a transaction is now closed)
                    result |= OperationResult.DataChanged;
                }
                else if (!result.IsValidResult())
                {
                    throw new Exception("Invalid result received from StorageDevice PerformTransactionCancel implementation");
                }

            // RETURN: Success, or Failure
                return result;
        }

        public OperationResult TransactionCommit(StorageTransactionInfo transaction)
        {
            // DEBUG CODE:
            //Debug.Print("TransactionCommit() ...");

            // STEP 1: Ensure connection open
                this.EnsureConnectionOpen();

            // STEP 2: Check input
                if (transaction == null)
                    return OperationResult.Success | OperationResult.Cancelled;

            // STEP 3: Call on storage device implementation to cancel the transaction
                OperationResult result = DoTransactionCommit(transaction);
                if (result.IsSuccess())
                {
                    // DEBUG CODE:
                    //Debug.Print("<<< TRANSACTION COMMITTED");

                    // Set flags on transaction object
                    transaction.IsRunning = false;
                    transaction.Result = OperationResult.Success | OperationResult.DataChanged;

                    // Remove transaction from our list of open transactions
                    Transactions.Remove(transaction);

                    // Flag "data changed" to indicate something has changed in the database (i.e. a transaction is now closed)
                    result |= OperationResult.DataChanged;
                }
                else if (!result.IsValidResult())
                {
                    throw new Exception("Invalid result received from StorageDevice PerformTransactionCommit implementation");
                }

            // RETURN: Success, or Failure
            return result;
        }


        /// <summary>
        /// Implements filtering of object names for tables
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public virtual string GetFilteredStorageTableName(string name)
        {
            const int C_TABLENAME_MAX_LENGTH = 64;

            string result = Regex.Replace(name, @"[^a-zA-Z0-9]", "_");

            if (result.Length > C_TABLENAME_MAX_LENGTH)
            {
                // Calculate hash from remaining characters
                UInt32 extendedHash = Crc32.Compute(result.Substring(C_TABLENAME_MAX_LENGTH - 9));

                result = String.Concat(
                    result.Substring(0, C_TABLENAME_MAX_LENGTH - 9),
                    "_",
                    extendedHash.ToString("X8")
                );
            }

            return result;
        }



        public OperationResult Create(CMFObject sourceObject, RowCreateArgs args)
        {
            this.EnsureConnectionOpen();
            return DoCreate(sourceObject, args);
        }


        public OperationResult Update(CMFObject sourceObject, RowUpdateArgs args)
        {
            this.EnsureConnectionOpen();
            return DoUpdate(sourceObject, args);
        }


        public OperationResult Delete(CMFObject sourceObject, RowDeleteArgs args)
        {
            this.EnsureConnectionOpen();
            return DoDelete(sourceObject, args);
        }



        /// <summary>
        /// Read arbitrary data using default read handler that simply returns a StorageDataTable object
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="args"></param>
        /// <param name="returnData"></param>
        /// <returns></returns>
        public OperationResult Read(CMFEnvironment environment, ReadArgs args, out StorageTableData returnData)
        {
            // STEP 1: Ensure connection open
            this.EnsureConnectionOpen();

            // STEP 2: Call on implementation-specific read procedure to query storage device
                object data;
                var readResult = DoRead(environment, null, null, null, args, ReadDataHandler_GetStorageTableData, out data);

            // RETURN: Storage data as storage table
            returnData = data != null ? data as StorageTableData : null;

            // RETURN: Result of operation (success / failure)
            return readResult;
        }


        public OperationResult Read(CMFEnvironment environment, CMFType targetObjectType, CMFObject targetObject, CMFObjectReadArgs targetObjectReadArgs, ReadArgs args, ReadDataHandler handler, out object returnData)
        {
            this.EnsureConnectionOpen();
            return this.DoRead(environment, targetObjectType, targetObject, targetObjectReadArgs, args, handler, out returnData);
        }




        public bool IsTableExisting(string tableName)
        {
            this.EnsureConnectionOpen();
            return this.DoIsTableExisting(tableName);
        }



        #region Default Read Handler Implementations

        /// <summary>
        /// Default Read Handler simply calls implementation-specific PerformReadData() method to 
        /// translate native DB reader (or other object) into standardised (abstracted) data format.
        /// </summary>
        /// <param name="environment"> </param>
        /// <param name="storageDevice"></param>
        /// <param name="fields"></param>
        /// <param name="data"></param>
        /// <param name="rows"></param>
        /// <param name="dataProcessed"></param>
        /// <returns></returns>
        public OperationResult ReadDataHandler_GetStorageTableData(CMFEnvironment environment, StorageDevice storageDevice, CMFType targetObjectType, CMFObject targetObject, CMFObjectReadArgs args, IList<StorageFieldInfo> fields, object data, out int rows, out object dataProcessed)
        {
            StorageTableData dataWorking;

            OperationResult result = DoReadData(fields, data, false, out dataWorking);

            dataProcessed = dataWorking;
            rows = (dataWorking != null) ? dataWorking.Count : 0;

            return result;
        }


        /// <summary>
        /// ReadDataHandler that initialises an existing single CMF object
        /// </summary>
        /// <param name="environment"> </param>
        /// <param name="storageDevice"></param>
        /// <param name="targetObjectType"></param>
        /// <param name="targetObject"></param>
        /// <param name="fields"></param>
        /// <param name="data"></param>
        /// <param name="rows"></param>
        /// <param name="dataProcessed"></param>
        /// <returns></returns>
        public abstract OperationResult ReadDataHandler_InitSingleObject(CMFEnvironment environment, 
                                                                         StorageDevice storageDevice,
                                                                         CMFType targetObjectType,
                                                                         CMFObject targetObject,
                                                                         CMFObjectReadArgs args,
                                                                         IList<StorageFieldInfo> fields, object data,
                                                                         out int rows, out object dataProcessed);


        /// <summary>
        /// ReadDataHandler that returns a list of CMF Objects
        /// </summary>
        /// <param name="environment"> </param>
        /// <param name="storageDevice"></param>
        /// <param name="targetObjectType"></param>
        /// <param name="fields"></param>
        /// <param name="data"></param>
        /// <param name="rows"></param>
        /// <param name="dataProcessed"></param>
        /// <returns></returns>
        public abstract OperationResult ReadDataHandler_InitMultipleObjects(CMFEnvironment environment, 
                                                                            StorageDevice storageDevice,
                                                                            CMFType targetObjectType,
                                                                            CMFObject targetObject,
                                                                            CMFObjectReadArgs args,
                                                                            IList<StorageFieldInfo> fields, object data,
                                                                            out int rows, out object dataProcessed);



        #endregion // Default Read Handler Implementations


        protected virtual void EnsureConnectionOpen()
        {
            if (this.ConnectionState != StorageConnectionState.Open)
                this.ConnectionOpen();

            if (this.ConnectionState != StorageConnectionState.Open)
                throw new Exception("Could not open connection to storage device for unknown reason");
        }



        public abstract bool SupportsTransactions { get; }
        public abstract bool SupportsNestedTransactions { get; }

        protected abstract OperationResult DoTransactionStart(string transactionName, out StorageTransactionInfo transaction);
        protected abstract OperationResult DoTransactionCancel(StorageTransactionInfo transaction);
        protected abstract OperationResult DoTransactionCommit(StorageTransactionInfo transaction);


        protected abstract bool DoIsTableExisting(string tableName);

        protected abstract OperationResult DoCreate(CMFObject sourceObject, RowCreateArgs args);
        protected abstract OperationResult DoUpdate(CMFObject sourceObject, RowUpdateArgs args);
        protected abstract OperationResult DoDelete(CMFObject sourceObject, RowDeleteArgs args);
        protected abstract OperationResult DoRead(CMFEnvironment environment, CMFType targetObjectType, CMFObject targetObject, CMFObjectReadArgs targetObjectReadArgs, ReadArgs args, ReadDataHandler handler, out object returnData);


        /// <summary>
        /// Translates a native data set from the storage device into a generic CMF StorageTableData object, which 
        /// can be used throughout the framework. This is used as a fallback whenever CMF objects have no built-in 
        /// understanding of the storage device in use.
        /// </summary>
        /// <param name="fields"></param>
        /// <param name="data"></param>
        /// <param name="pointerIsOnRow"></param>
        /// <param name="returnData"></param>
        /// <returns></returns>
        public abstract OperationResult DoReadData(IList<StorageFieldInfo> fields, object data, bool pointerIsOnRow, out StorageTableData returnData);



        protected abstract bool DoConnectionOpen();
        protected abstract bool DoConnectionClose();

        /*
        /// <summary>
        /// Checks to ensure database is initialised to be compatible with a particular schema revision
        /// </summary>
        /// <param name="schemaRevision"></param>
        /// <returns></returns>
        // public abstract bool PerformDBInitCheck(int schemaCompatibleRevision);
        */
        
        public abstract OperationResult DoDbInit();
        public abstract OperationResult DoDbTableCreate(string tableName, IList<StorageFieldInfo> fields);



        protected virtual void OnConnectionParametersChange(string oldValue, string newValue)
        {
            // Do nothing
        }





        public void Dispose()
        {
            if (this.ConnectionState == Storage.StorageConnectionState.Open)
                this.ConnectionClose();
        }


        public object GetFieldValue(StorageTableInfo table, StorageFieldInfo identityField, object id, StorageFieldInfo field)
        {
            StorageTableData data;
            OperationResult readResult = Read(
                null,
                new ReadArgs(
                    table,
                    new StorageFieldInfo[] {field},
                    new FieldValue[] {new FieldValue(identityField, id)}
                ),
                out data
            );

            if ((readResult == OperationResult.Success) && (data.Count == 1))
            {
                data.MoveFirst();
                return data.GetValue(field);
            }
            else
                return null;
        }

        /// <summary>
        /// Returns the first field value matching the specified criteria
        /// </summary>
        /// <param name="table"></param>
        /// <param name="criteria"></param>
        /// <param name="field"></param>
        /// <returns></returns>
        public object GetFieldValue(StorageTableInfo table, IList<FieldValue> criteria, StorageFieldInfo field)
        {
            // STEP 1: Prepare and execute query
                StorageTableData data;
                OperationResult readResult = Read(
                    null,
                    new ReadArgs(
                        table,
                        new StorageFieldInfo[] { field },
                        criteria
                    ),
                    out data
                );

            // RETURN: First Result
                if ((readResult == OperationResult.Success) && (data.Count > 0))
                {
                    data.MoveFirst();
                    return data.GetValue(field);
                }
            
            // RETURN: Failure
            return null;
        }

        /// <summary>
        /// Returns an instance (or copy) of this storage device suitable for use with the specified 
        /// environment. For many storage devices (such as databases), this will involve cloning the 
        /// instance so that each environment has its own "handle" or "connection" to the data store. 
        /// Some StorageDevices may share a single "global" connection however.
        /// </summary>
        /// <returns></returns>
        internal abstract StorageDevice DoGetInstance(CMFEnvironment environment);
    }
}
