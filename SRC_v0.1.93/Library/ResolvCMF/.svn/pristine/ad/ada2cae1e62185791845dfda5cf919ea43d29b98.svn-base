using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

using System.Data.Common;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage.Data;


namespace Resolv.CMF.Storage
{
    public enum DbConnectionPoolMode
    {
        Single = 1,
        PerEnvironment = 2
    }


    public abstract class SQLStorageDevice : StorageDevice
    {
        protected SQLStorageDevice(string connectionParameters, DbConnectionPoolMode connectionPoolMode)
        {
            this.ConnectionParameters = connectionParameters;
            this.ConnectionPoolMode = connectionPoolMode;
        }


        public virtual DbConnection Connection
        {
            get; 
            protected set; 
        }

        public virtual DbConnectionPoolMode ConnectionPoolMode
        {
            get; set; 
        }

        protected abstract DbCommand NewCommand(DbConnection connection);
        protected abstract DbParameter NewParameterWithName(string name, object value);
        protected abstract string FormatFieldName(StorageFieldInfo field, bool includeTableName);
        protected abstract string GetSQLFieldType(StorageFieldInfo field);
        protected abstract string GetSQLJoinType(StorageTableRelationshipCardinality cardinality);



        protected virtual string BuildWhereClauseSQL(FieldValueCriteria criteria)
        {
            if (criteria == null)
                return "";

            var sbSQL = new StringBuilder();
            int fieldsIncluded = 0;

            if (criteria.Count > 1)
            {
                sbSQL.Append("\r\n(\r\n");    
            }

            int criteriaSetCount = 0;
            foreach (var criteriaSet in criteria)
            {
                if (criteriaSetCount > 0)
                {
                    sbSQL.Append("    OR\r\n");
                }

                sbSQL.Append("    (\r\n");

                criteriaSetCount++;
                int criteriaSetFieldsIncluded = 0;
                foreach (FieldValue item in criteriaSet)
                {
                    sbSQL.Append(
                        (criteriaSetFieldsIncluded > 0) 
                            ? "        AND " 
                            : "        "
                    );

                    // [FieldName] = @FieldName
                    sbSQL.Append(FormatFieldName(item.Field, true));
                    sbSQL.Append(" = @id_");
                    sbSQL.Append(item.Field.Name);
                    sbSQL.Append(criteriaSetCount.ToString(CultureInfo.InvariantCulture));

                    sbSQL.Append("\r\n");

                    fieldsIncluded++;
                    criteriaSetFieldsIncluded++;
                }

                sbSQL.Append("    )\r\n");
            }

            if (criteria.Count > 1)
            {
                sbSQL.Append(")");
            }

            return sbSQL.ToString();
        }



        protected virtual void BuildWhereClauseValues(DbCommand command, FieldValueCriteria criteria)
        {
            if (criteria == null)
                return;

            int criteriaSetCount = 0;
            foreach (var criteriaSet in criteria)
            {
                criteriaSetCount++;
                foreach (FieldValue item in criteriaSet)
                {
                    command.Parameters.Add(
                        NewParameterWithName(String.Concat("id_", item.Field.Name, criteriaSetCount.ToString(CultureInfo.InvariantCulture)), item.Value)
                    );
                }
            }
        }



        #region StorageDevice Implementation





        /// <summary>
        /// Implementation of ReadDataHandler Initialises fields in the object based on native data read from storage device
        /// </summary>
        /// <returns></returns>
        public override OperationResult ReadDataHandler_InitSingleObject(CMFEnvironment environment, StorageDevice storageDevice, CMFType targetObjectType, CMFObject targetObject, CMFObjectReadArgs args, IList<StorageFieldInfo> fields, object data, out int rows, out object dataProcessed)
        {
            // Default values
            OperationResult result = OperationResult.Failure;
            dataProcessed = null;
            rows = -1;

            bool dataPointerAdvanced = false;

            // STEP 1: Ensure we have an object instance to work with
                if (targetObject == null)
                    throw new ArgumentNullException("targetObject");


            // STEP 2: Attempt to work with the native database object
                DbDataReader reader = data as DbDataReader;
                if (reader != null)
                {
                    if (reader.Read())
                    {
                        dataPointerAdvanced = true;
                        result = targetObject.InitializeExisting(reader, args);
                    }
                }

            // STEP 3: If first attempt (to work with native database object) failed then attempt to 
            //         convert native StorageDevice data to generic StorageTableData object and 
            //         process that...
                if (result.IsValidResult() && !result.IsSuccess())
                {
                    // 3a) Call on storage device to translate native results into StorageTableData
                        StorageTableData dataTable;
                        result = storageDevice.DoReadData(fields, data, dataPointerAdvanced, out dataTable);          // TODO: May need to add error trapping

                    // 3b) Abort further processing if the tanslation failed
                        if (!result.IsSuccess())
                            return OperationResult.Failure;

                    // 3c) Since we've taken the effort to translate the native data 
                    //     object into a StorageTableData object, we may as well return it.
                        dataProcessed = dataTable;
                        rows = dataTable.Count;

                    // 3d) Attempt to work with generalised StorageTableData object
                        if (dataTable.MoveNext())
                        {
                            OperationResult resultGeneral = targetObject.InitializeExisting(dataTable, args);

                            result = ((resultGeneral & OperationResult.Success) == OperationResult.Success)
                                        ? OperationResult.Success
                                        : OperationResult.Failure;
                        } 
                        else
                        {
                            return OperationResult.Failure;
                        }

                }

            // RETURN: Result of init operation
            return result;
        }





        public override OperationResult ReadDataHandler_InitMultipleObjects(CMFEnvironment environment, StorageDevice storageDevice, CMFType targetObjectType, CMFObject targetObject, CMFObjectReadArgs args, IList<StorageFieldInfo> fields, object data, out int rows, out object dataProcessed)
        {
            var result = new List<CMFObject>();
            var dataReader = data as DbDataReader;

            bool processWorkingData = (dataReader == null);
            bool processWorkingDataAtRow = false;

            // STEP 1: Attempt to process DbDataReader Implementation for faster performance.
                if (!processWorkingData)
                {
                    while (dataReader.Read())
                    {
                        // Call on PersistentObject's own implementation of native-data initialiser
                        CMFObject obj = targetObjectType.NewObject(environment);
                        OperationResult resultInit = obj.InitializeExisting(dataReader, args);

                        if (resultInit.IsSuccess())
                        {
                            result.Add(obj);
                        } 
                        else
                        {
                            // The attempt to  process the native data failed. We'll convert 
                            // the remaining data to a StorageTableData object and attempt processing that:
                            processWorkingData = true;
                            processWorkingDataAtRow = true;     // We have already advanced the pointer to a working row. We need to tell the conversion process not to skip the first row.
                            break;
                        }
                    }
                }


            // STEP 2: Use converted data if source data was not recognised -or- if an attempt to initialise an 
            //         object using native data failed and used converted data instead
                if (processWorkingData)
                {
                    // 2a) Convert data
                    StorageTableData dataConverted = null;
                    OperationResult convertResult = DoReadData(fields, data, processWorkingDataAtRow, out dataConverted);

                        if (!convertResult.IsSuccess())
                        {
                            // ERROR: Data could not be converted. Abort entire operation
                            dataProcessed = result;
                            rows = result.Count;
                            return OperationResult.Failure;
                        }

                    // 2b) Work with converted data
                        while (dataConverted.MoveNext())
                        {
                            CMFObject obj = targetObjectType.NewObject(environment);

                            OperationResult resultInit = obj.InitializeExisting(dataConverted, args);
                            if ((resultInit & OperationResult.Success) == OperationResult.Success)
                            {
                                result.Add(obj);
                            }
                            else
                            {
                                // ERROR: One object could not be loaded. Abort entire operation
                                dataProcessed = result;
                                rows = result.Count;
                                return OperationResult.Failure;
                            }
                        }
                }


            // RETURN: Success
            dataProcessed = result;
            rows = result.Count;
            return OperationResult.Success;


        }





        protected override OperationResult DoRead(CMFEnvironment environment, CMFType targetObjectType, CMFObject targetObject, CMFObjectReadArgs targetObjectReadArgs, ReadArgs args, ReadDataHandler handler, out object returnData)
        {
            OperationResult result = OperationResult.Failure;
            returnData = null;

            // STEP 0: CHECK INPUT
                if (args == null)
                    throw new ArgumentNullException("args");

                int criteriaCount = args.Criteria.FieldCount;

                if (handler == null)
                    throw new ArgumentNullException("handler", "A handler must be provided for the returned data");

            // STEP 1: Check source (target) object and perform special-case processing if necessary
                // Nothing to do here at present

            // STEP 2: Prepare and execute SQL INSERT command
                // 2a) Statement Begins
                    StringBuilder sbSQL = new StringBuilder("SELECT ");

                // 2b) Fields
                    int fieldsIncluded = 0;
                    foreach (StorageFieldInfo field in args.Fields)
                    {
                        // Append field name to the list of fields
                        if (fieldsIncluded > 0)
                            sbSQL.Append(", ");

                        sbSQL.Append(FormatFieldName(field, true));

                        fieldsIncluded++;
                    }

                // 2c) Table Names
                    sbSQL.Append("\r\nFROM ");
                    sbSQL.Append(args.Tables[0].Name);

                    for (int i = 1; i < args.Tables.Count; i++ )
                    {
                        StorageTableInfo table = args.Tables[i];

                        StorageTableRelationship relationship;
                        if (!args.Relationships.TryGetItemByName(table.Name, out relationship))
                            throw new ArgumentException(
                                String.Format("A table \"{0}\" has been included without a relationship linking it to other tables in the requested data set", table.Name), 
                                "args"
                            );

                        sbSQL.Append("\r\n");
                        sbSQL.Append(GetSQLJoinType(relationship.Cardinality));

                        sbSQL.Append(" ");
                        sbSQL.Append(table.Name);
                        sbSQL.Append(" ON ((");

                        int iJoinConditionCount = 0;
                        foreach (var item in relationship.Fields)
                        {
                            if (iJoinConditionCount > 0)
                                sbSQL.Append(") AND (");

                            // TODO: Add support for other comparisson operators other than EQUALS
                            sbSQL.Append(FormatFieldName(item.SourceField, true));
                            sbSQL.Append(" = ");
                            sbSQL.Append(FormatFieldName(item.TargetField, true));

                            iJoinConditionCount++;                            
                        }

                        sbSQL.Append("))");
                    }



                // 2d) WHERE Clause
                    if (criteriaCount > 0)
                    {
                        sbSQL.Append("\r\nWHERE");
                        sbSQL.Append(BuildWhereClauseSQL(args.Criteria));
                    }


                // 2e) ORDER BY Clause
                    // TODO: Implement sorting using new .Sort field value collection, where 
                    //       value of 1 = ASC and -1 = DESC
                    if ((args.Sort != null) && (args.Sort.Count > 0))
                    {
                        sbSQL.Append("\r\nORDER BY ");

                        int sortCount = 0;
                        foreach (FieldValue item in args.Sort)
                        {
                            if (sortCount > 0)
                                sbSQL.Append(", ");

                            sbSQL.Append(FormatFieldName(item.Field, true));

                            switch (Convert.ToInt32(item.Value))
                            {
                                case -1:
                                    sbSQL.Append(" DESC");
                                    break;
                                default:
                                    sbSQL.Append(" ASC");
                                    break;
                            }

                            sortCount++;
                        }

                        sbSQL.Append("\r\n");

                    }



            // STEP 3: Execute command and fetch result row (if any)
                using (DbCommand cmd = NewCommand(this.Connection))
                {
                    cmd.CommandText = sbSQL.ToString();

                    // 3a) Add parameters to query
                        if (criteriaCount > 0)
                            BuildWhereClauseValues(cmd, args.Criteria);

                    // 3b) Execute query and Invoke Read Handler
                        OperationResult handlerResult;
                        using (DbDataReader reader = cmd.ExecuteReader())       // Execute Query
                        {
                            int rows;

                            // Invoke Read Handler
                            handlerResult = handler(environment, this, targetObjectType, targetObject, targetObjectReadArgs, args.Fields, reader, out rows, out returnData);                            
                        }

                    // 3d) Establish result based on handler result
                        result = (handlerResult.HasFlag(OperationResult.Success))
                            ? OperationResult.Success 
                            : OperationResult.Failure;
                }

            // RETURN: SUCCESS, or Failure
            return result;
        }








        public override OperationResult DoReadData(IList<StorageFieldInfo> fields, object data, bool pointerIsOnRow, out StorageTableData returnData)
        {
            // STEP 1: Check input
                if (data == null)
                    throw new ArgumentNullException("data");

                if (!(data is DbDataReader))
                    throw new ArgumentException("Data is not of expected type for Database storage device", "data");

            // STEP 2: Parse data
                var reader = data as DbDataReader;

                returnData = new StorageTableData(fields);

                bool hasRows = (!pointerIsOnRow && reader.Read()) || reader.HasRows;

                

                if (hasRows) {
                    do
                    {
                        //for (int fieldIdx = 0; fieldIdx < reader.FieldCount; fieldIdx++) 

                        returnData.AddRow();
                        for (int fieldIdx = 0; fieldIdx < fields.Count; fieldIdx++)
                        {
                            if (reader.IsDBNull(fieldIdx)) 
                            {
                                // Add DBNull Value
                                returnData.SetValue(fieldIdx, null);
                            }
                            else
                            {
                                // Add value, respecting column requested data type.

                                // TODO: Implement method for Reading a field and returning a .Net object of the right type, boxed to object
                                switch (fields[fieldIdx].Type)
                                {
                                    case StorageFieldType.DateTime:
                                        returnData.SetValue(fieldIdx, reader.GetDateTime(fieldIdx));
                                        break;

                                    case StorageFieldType.Guid:
                                        returnData.SetValue(fieldIdx, reader.GetGuid(fieldIdx));
                                        break;

                                    default:
                                        returnData.SetValue(fieldIdx, reader.GetValue(fieldIdx));
                                        break;
                                }                                
                            }

                        }
                    } while (reader.Read());
                }

            // Close the reader, now that we have finished with it
            reader.Close();

            // Move to "before" first record
            returnData.RowIndexReset();

            // RETURN: Success
            return OperationResult.Success;
        }





        protected override OperationResult DoCreate(CMFObject sourceObject, RowCreateArgs args)
        {
            OperationResult result = OperationResult.Failure;

            // STEP 0: CHECK INPUT
                if (args == null)
                    throw new ArgumentNullException("args");

            // STEP 1: Check source object and perform special-case processing if necessary
                // Nothing to do here at present

            // STEP 2: Prepare and execute SQL INSERT command
            using (DbCommand cmd = NewCommand(Connection))
            {

                // 2a) Statement Begins
                StringBuilder sbSQL = new StringBuilder("INSERT INTO ");
                sbSQL.Append(args.Table.Name);

                // 2b) Field Names
                sbSQL.Append("(");

                StringBuilder sbValues = new StringBuilder();
                int fieldsIncluded = 0;
                foreach (FieldValue item in args.Row.Values)
                {
                    // Append field name to the list of fields
                    if (fieldsIncluded > 0)
                        sbSQL.Append(", ");

                    sbSQL.Append(FormatFieldName(item.Field, false));

                    // Append field value to the collection of parameters
                    cmd.Parameters.Add(NewParameterWithName("@" + item.Field.Name, item.Value));

                    fieldsIncluded++;
                }

                sbSQL.Append(")\r\n");

                // 2c) Field Values (parameters)
                sbSQL.Append("VALUES(");

                fieldsIncluded = 0;
                foreach (DbParameter parameter in cmd.Parameters)
                {
                    if (fieldsIncluded > 0)
                        sbSQL.Append(", ");

                    sbSQL.Append(parameter.ParameterName);

                    fieldsIncluded++;
                }

                sbSQL.Append(")");


                // 2d) Set command text and execute command
                cmd.CommandText = sbSQL.ToString();
                int rowsAffected = cmd.ExecuteNonQuery();

                // 2e) Prepare return result
                result = OperationResult.Success;
                if (rowsAffected > 0)
                    result |= OperationResult.DataChanged;

            }

            // RETURN: SUCCESS, or FAILURE + Data Changed (if applicable)
            return result;
        }










        protected override OperationResult DoUpdate(CMFObject sourceObject, RowUpdateArgs args)
        {
            OperationResult result = OperationResult.Failure;

            // STEP 0: CHECK INPUT
                if (args == null)
                    throw new ArgumentNullException("args");

            // STEP 1: Check source object and perform special-case processing if necessary
                // Nothing to do here at present

            // STEP 2: Prepare and execute SQL INSERT command
                using (DbCommand cmd = NewCommand(Connection))
                {

                    // 2a) Statement Begins
                    StringBuilder sbSQL = new StringBuilder("UPDATE ");
                    sbSQL.Append(args.Table.Name);
                    sbSQL.Append("\r\nSET\r\n    ");

                    // 2b) Field Name / Value Pairs
                    StringBuilder sbValues = new StringBuilder();
                    int fieldsIncluded = 0;
                    foreach (FieldValue item in args.Row.Values)
                    {
                        // Append Fieldname = @FieldValueParam, to the list of fields
                        if (fieldsIncluded > 0)
                            sbSQL.Append(",\r\n    ");

                        string fieldName = item.Field.Name;

                        sbSQL.Append(FormatFieldName(item.Field, false));
                        sbSQL.Append(" = @");
                        sbSQL.Append(fieldName);

                        // Append field value to the collection of parameters
                        cmd.Parameters.Add(NewParameterWithName("@" + fieldName, item.Value));

                        fieldsIncluded++;
                    }

                    // 2c) WHERE clause
                        sbSQL.Append("\r\nWHERE ");
                        sbSQL.Append(BuildWhereClauseSQL(args.Criteria));

                        // Append WHERE clause parameters
                        BuildWhereClauseValues(cmd, args.Criteria);

                    // 2d) Set command text and execute command
                        cmd.CommandText = sbSQL.ToString();
                        int rowsAffected = cmd.ExecuteNonQuery();

                    // 2e) Prepare return result
                        result = OperationResult.Success;
                        if (rowsAffected > 0)
                            result |= OperationResult.DataChanged;

                    // TODO: Consider adding a check that only one row is updated here

                }

            // RETURN: SUCCESS, or FAILURE + Data Changed (if applicable)
            return result;
        }


        protected override OperationResult DoDelete(CMFObject sourceObject, RowDeleteArgs args)
        {
            OperationResult result = OperationResult.Failure;

            // STEP 0: CHECK INPUT
                if (args == null)
                    throw new ArgumentNullException("args");

            // STEP 1: Check source object and perform special-case processing if necessary
                // Nothing to do here at present

            // STEP 2: Prepare and execute SQL INSERT command
                using (DbCommand cmd = NewCommand(Connection))
                {

                    // 2a) Statement Begins
                        StringBuilder sbSQL = new StringBuilder("DELETE FROM ");
                        sbSQL.Append(args.Table.Name);

                    // 2b) WHERE clause
                        sbSQL.Append("\r\nWHERE\r\n    ");
                        sbSQL.Append(BuildWhereClauseSQL(args.Criteria));

                        // Append WHERE clause parameters
                        BuildWhereClauseValues(cmd, args.Criteria);

                    // 2c) Set command text and execute command
                        cmd.CommandText = sbSQL.ToString();
                        int rowsAffected = cmd.ExecuteNonQuery();

                    // 2d) Prepare return result
                        result = OperationResult.Success;

                    if (rowsAffected > 0)
                        result |= OperationResult.DataChanged;
                }

            // RETURN: SUCCESS, or FAILURE + Data Changed (if applicable)
            return result;
        }



        public CMFEnvironment Environment { get; protected set; }

        internal override StorageDevice DoGetInstance(CMFEnvironment environment)
        {
            // STEP 1: Default to this instance
                SQLStorageDevice result = this;

            // STEP 2: If this instance does not belong to the specified environment, then create 
            //         a new (environment-specific) SQL Storage Device, intialised using this 
            //         instance's details.
                if ((this.ConnectionPoolMode == DbConnectionPoolMode.PerEnvironment) && (environment != result.Environment))
                {
                    // Clone instance
                    result = DoNewInstance(result);

                    // FLAG environment that new instance relates to
                    result.Environment = environment;
                }

            // RETURN: Appropriate instance for environment
            return result;
        }

        protected abstract SQLStorageDevice DoNewInstance(SQLStorageDevice source);


        #endregion // StorageDevice Implementation


    }
}
