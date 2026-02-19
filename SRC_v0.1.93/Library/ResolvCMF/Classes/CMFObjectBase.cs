using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;

namespace Resolv.CMF
{
   /// <summary>
    /// Generic base class for implementors to inherit. Any object wishing to implement CMFObject 
    /// functionality should derive from this class (and not diectly from CMFObject)
    /// </summary>
    /// <typeparam name="TCMFType">The CMFType class to use as a factory and CMF type definition for instances of the CMFObject</typeparam>
    public abstract class CMFObjectBase<TCMFType> : CMFObject 
        where TCMFType : CMFObject.CMFTypeBase
    {
        protected CMFObjectBase(CMFEnvironment environment) 
            : base(environment)
        {
        }


        /// <summary>
        /// CLR Type of associated CMFType class, which contains factory methods to generate 
        /// new instances of PersistentObject-derived objects as well as other "collection" 
        /// methods.
        /// </summary>
        public override Type CMFTypeInfo
        {
            get { return typeof(TCMFType); }
        }

        /// <summary>
        /// Gets the CMFType (for the current system) associated with this object's 
        /// class, in its native form - as determined by the concrete class deriving 
        /// from CMFObjectBase&gt;&gt;
        /// </summary>
        /// <returns></returns>
        protected TCMFType GetCMFType()
        {
            return this.GetCMFType<TCMFType>();
        }



        #region CMFObject Implementation


        #region CRUD Operations

        // Code for loading/saving property definition to DB
        protected override OperationResult DoRead(StorageDevice storageDevice, CMFObjectReadArgs args)
        {
            // STEP 1: Validate identity criteria
                var cmfType = this.GetCMFType<TCMFType>();

            // STEP 2: Execute query
                object returnData;
                OperationResult readResult = storageDevice.Read(
                    this.Environment,
                    this.GetCMFType(),
                    this,
                    args,
                    new ReadArgs(
                        cmfType.StorageTable,
                        cmfType.StorageTable.Fields,
                        this.DoGetIdentityFieldValues()
                    ),
                    storageDevice.ReadDataHandler_InitSingleObject,
                    out returnData
                );

            // STEP 3: Abort if matching item was not found
            if (readResult != OperationResult.Success)
                return readResult;

            // RETURN: Success    
            return OperationResult.Success;

        }

        protected override OperationResult DoReadModifiedDate(StorageDevice storageDevice, out DateTime modifiedDate)
        {
            var cmfType = this.GetCMFType<TCMFType>();

            // STEP 1: Read modified date from storage device
                object fieldValue = storageDevice.GetFieldValue(
                    cmfType.StorageTable,
                    this.DoGetIdentityFieldValues(),
                    cmfType.StorageField_ModifiedDate
                );

            // STEP 2: RETURN: Modified Date (if found)
                if (fieldValue != null)
                {
                    modifiedDate = DateTime.Parse(fieldValue.ToString());
                    return OperationResult.Success;
                }

            // RETURN: Failure
            modifiedDate = DateTime.MinValue;
            return OperationResult.Failure;
        }

        protected override OperationResult DoCreate(StorageDevice storageDevice)
        {
            var cmfType = this.GetCMFType<TCMFType>();

            var values = this.DoGetFieldValues();

            return storageDevice.Create(this, new RowCreateArgs(cmfType.StorageTable, values));
        }

        protected override OperationResult DoUpdate(StorageDevice storageDevice)
        {
            var cmfType = this.GetCMFType<TCMFType>();

            var values = this.DoGetFieldValues();

            return storageDevice.Update(
                this,
                new RowUpdateArgs(
                    cmfType.StorageTable,
                    values,
                    this.DoGetIdentityFieldValues()
                )
            );

        }

        protected override OperationResult DoDelete(StorageDevice storageDevice)
        {
            var cmfType = this.GetCMFType<TCMFType>();
            return storageDevice.Delete(
                this,
                new RowDeleteArgs(
                    cmfType.StorageTable,
                    this.DoGetIdentityFieldValues()
                )
            );
        }

        #endregion // CRUD Operations



        #region Instance Initialisation Operations

        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
            // STEP 1: Initialise Id
                this.DoFillIdentifiers(args);

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }


        protected override OperationResult DoInitializeVirtual(CMFObjectInitArgs args)
        {
            // STEP 1: Initialise Id
                this.DoFillIdentifiers(args);

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }


        protected override OperationResult DoInitializeExistingProcessArgs(CMFObjectInitArgs args)
        {
            // STEP 1: Validate args
                if (args == null)
                    throw new ArgumentNullException("args");

            // STEP 2: Process any contained ID properties in the InitArgs.
                DoFillIdentifiers(args);

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }


        protected override OperationResult DoReadProcessData(StorageTableData data, CMFObjectReadArgs args)
        {
            var cmfType = this.GetCMFType<TCMFType>();

            // FIELD: Modified Date
            this.ModifiedDate = data.GetValueAsDate(cmfType.StorageField_ModifiedDate, DateTime.MinValue);

            // FIELD: Modified User ID
            this.ModifiedUID = data.GetValueAsGuid(cmfType.StorageField_ModifiedUID, Guid.Empty);

            // FIELD: Modified User
            // TEMP CODE: Not Implemented at preset
            //this.ModifiedUser = null;

            // RETURN: SUCCESS
            return OperationResult.Success;
        }

        #endregion // Instance Initialisation Operations



        #region CMFObjectBase Implementation

        /// <summary>
        /// Ensures that the various properties making up this object's ID are 
        /// filled (if not already) by the specified args. An exception will 
        /// be thrown if the IDs are still invalid after processing.
        /// </summary>
        /// <param name="args"></param>
        protected abstract void DoFillIdentifiers(CMFObjectInitArgs args);

        /// <summary>
        /// Returns a FieldValueCollection describing this object's identity - taken 
        /// from the current property values. Implementations of this method must throw 
        /// an exception if the identify values in the current properties are not valid.
        /// </summary>
        /// <returns></returns>
        protected abstract FieldValueCollection DoGetIdentityFieldValues();

        /// <summary>
        /// Returns a FieldValueCollection containing all field values from the primary 
        /// storage record for this object.
        /// </summary>
        /// <returns></returns>
        protected virtual FieldValueCollection DoGetFieldValues()
        {
            var cmfType = this.GetCMFType<TCMFType>();

            var values = new FieldValueCollection(cmfType.StorageTable.Fields.Count)
            {
                // FIELD: Modified Date
                {cmfType.StorageField_ModifiedDate, this.ModifiedDate.ToUniversalTime()},

                // FIELD: Modified User ID
                {cmfType.StorageField_ModifiedUID, this.ModifiedUID}
            };

            return values;
        }

        #endregion // CMFObjectBase Implementation



        #endregion // CMFObject Implementation

    }
}
