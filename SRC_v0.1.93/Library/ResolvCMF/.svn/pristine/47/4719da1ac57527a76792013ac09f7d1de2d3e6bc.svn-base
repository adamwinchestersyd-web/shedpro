using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.Text;

using System.Data.Common;
using System.Data.SQLite;


namespace Resolv.CMF.Storage
{
    public sealed class SQLite : SQLStorageDevice
    {
        /// <summary>
        /// Instantiates a new SQLite storage device. SQLite databases support only a single connection 
        /// for writing. As such, only one SQLite storage device can be created per CMF system and will 
        /// be shared by all threads (and all environments)
        /// </summary>
        /// <param name="connectionString"></param>
        public SQLite(string connectionString) 
            : base(connectionString, DbConnectionPoolMode.Single)
        {
        }

        public override DbConnectionPoolMode ConnectionPoolMode
        {
            get { return base.ConnectionPoolMode; }
            set
            {
                if (value != DbConnectionPoolMode.Single)
                    throw new ArgumentOutOfRangeException("value", "SQLite storage device only supports a Shared Connection pool (single connection)");
                base.ConnectionPoolMode = value;
            }
        }


        public override bool SupportsNestedTransactions
        {
            get { return false; }
        }
        public override bool SupportsTransactions
        {
            get { return true; }
        }


        protected override bool DoConnectionClose()
        {
            if ((Connection != null) && (Connection.State != global::System.Data.ConnectionState.Closed))
            {
                Connection.Close();
            }

            return true;
        }
        protected override bool DoConnectionOpen()
        {
            if (Connection == null)
                Connection = new SQLiteConnection(this.ConnectionParameters);

            Connection.Open();

            return Connection.State.HasFlag(global::System.Data.ConnectionState.Open);
        }



        protected override OperationResult DoTransactionStart(string transactionName, out StorageTransactionInfo transaction)
        {
            // STEP 1: Ensure connection is open
            _validateConnection();

            // STEP 2: Begin transaction
            using (var cmd = new SQLiteCommand("BEGIN TRANSACTION", this.Connection as SQLiteConnection))
            {
                cmd.ExecuteNonQuery();
            }

            // STEP 3: Prepare result
                // There is no need to provide a custom StorageTransactionInfo object for this StorageDevice, return NULL 
                // and allow the base class to provide a default transaction object
                transaction = null;

            // RETURN: Success (no exceptions raised)
            return OperationResult.Success;
        }


        protected override OperationResult DoTransactionCancel(StorageTransactionInfo transaction)
        {
            // STEP 1: Ensure connection is open
                _validateConnection();

            // STEP 2: Cancel transaction
                using (var cmd = new SQLiteCommand("ROLLBACK TRANSACTION", this.Connection as SQLiteConnection))
                {
                    cmd.ExecuteNonQuery();
                }

            // RETURN: Success (no exceptions raised)
            return OperationResult.Success | OperationResult.DataChanged;
        }

        protected override OperationResult DoTransactionCommit(StorageTransactionInfo transaction)
        {
            // STEP 1: Ensure connection is open
                _validateConnection();

            // STEP 2: Cancel transaction
                using (var cmd = new SQLiteCommand("COMMIT TRANSACTION", this.Connection as SQLiteConnection))
                {
                    cmd.ExecuteNonQuery();
                }

            // RETURN: Success (no exceptions raised)
            return OperationResult.Success | OperationResult.DataChanged;
        }





        private void _validateConnection()
        {
            SQLiteConnection conn = this.Connection as SQLiteConnection;

            if (conn == null)
                throw new InvalidOperationException("Connection object for SQLite storage device must be an SqLite connection! Cannot perform IsTableExisting!");

            if (!conn.State.HasFlag(global::System.Data.ConnectionState.Open))
                throw new InvalidOperationException("Connection not in open state");

        }




        protected override bool DoIsTableExisting(string tableName)
        {
            _validateConnection();

            string sSQL = "SELECT 1 as [exists] from sqlite_master WHERE name='" + tableName + "'";
            bool result;

            using (SQLiteCommand cmd = new SQLiteCommand(sSQL, (SQLiteConnection)Connection))
            {
                object queryResult = cmd.ExecuteScalar();
                result = !(queryResult == null) && ((Int64)queryResult == 1);
            }

            return result;
        }




        public override OperationResult DoDbTableCreate(string tableName, IList<StorageFieldInfo> fields)
        {
            OperationResult result = OperationResult.Failure;

            // STEP 1: Compile SQL Create Table Command
                // 1a) Table Name
                StringBuilder sbSQL = new StringBuilder("CREATE TABLE ");
                sbSQL.Append(tableName);
                sbSQL.Append(" (\r\n");

                // 1b) Process fields for compound primary key
                int pkFieldCount = 0;
                StringBuilder pkStatement = new StringBuilder(",\r\nPRIMARY KEY (");

                foreach (StorageFieldInfo field in fields)
                {
                    if (!field.IsInPrimaryKey)
                        continue;

                    if (pkFieldCount > 0)
                        pkStatement.Append(", ");


                    pkStatement.Append(FormatFieldName(field, false));

                    pkFieldCount++;

                }

                pkStatement.Append(")");


                // 1c) Field List
                int fieldCount = 0;
                foreach (StorageFieldInfo field in fields)
                {
                    if (fieldCount > 0)
                        sbSQL.Append(",\r\n");

                    sbSQL.Append(FormatFieldName(field, false));
                    sbSQL.Append(" ");
                    sbSQL.Append(GetSQLFieldType(field));

                    if (field.IsNullable == false || field.IsInPrimaryKey)
                        sbSQL.Append(" NOT NULL");

                    if (field.IsInPrimaryKey && pkFieldCount == 1   )
                        sbSQL.Append(" PRIMARY KEY ASC");

                    switch (field.CollationType)
                    {
                        case StorageCollationType.Binary:
                            sbSQL.Append(" COLLATE BINARY");
                            break;
                        case StorageCollationType.CaseInsensitive:
                            sbSQL.Append(" COLLATE NOCASE");
                            break;
                        case StorageCollationType.SYSTEMDEFAULT:
                            break;
                        default:
                            throw new ArgumentException(string.Format("Invalid collation type specified for field \"{0}\"", field.Name), "fields[x].Name");
                    }

                    if (field.IsAutoIncrement)
                        sbSQL.Append(" AUTOINCREMENT");

                    fieldCount++;
                }

                // 1d) Append primary key clause for compound primary keys
                if (pkFieldCount > 1)
                {
                    sbSQL.Append(pkStatement.ToString());
                }



            sbSQL.Append(")");

            // STEP 2: Execute SQL Command
                using (var cmd = new SQLiteCommand(this.Connection as SQLiteConnection))
                {
                    cmd.CommandText = sbSQL.ToString();

                    if (cmd.ExecuteNonQuery() != 0)
                    {
                        result = (OperationResult.Success | OperationResult.DataChanged);                        
                    }
                    else if (DoIsTableExisting(tableName))
                    {
                        // Database engine may not have properly reported a number of 
                        // affected rows / objects. Confirm success with a check for table existence
                        result = (OperationResult.Success | OperationResult.DataChanged);
                    }
                    else
                    {
                        // ERROR: Table does not exist
                        result = (OperationResult.Failure | OperationResult.SystemError);
                    }
                        
                }

            // RETURN: SUCCESS if the table was created
            return result;
        }


        protected override string FormatFieldName(StorageFieldInfo field, bool includeTableName)
        {
            if (includeTableName && (field.Table != null))
            {
                return String.Concat( 
                    new string[]
                        {
                            "\"",
                            field.Table.Name,
                            "\".\"",
                            field.Name,
                            "\""
                        }
                );
            }
            else
            {
                return String.Concat("\"", field.Name, "\"");
            }
        }

        protected override string GetSQLFieldType(StorageFieldInfo field)
        {
            switch (field.Type)
            {
                case StorageFieldType.StringUnicode:
                    if (field.Size == 0)
                        return "NTEXT";
                    else
                        return String.Format("NVARCHAR({0})", field.Size);

                case StorageFieldType.StringAscii:
                    if (field.Size == 0)
                        return "TEXT";
                    else
                        return String.Format("VARCHAR({0})", field.Size);

                case StorageFieldType.Guid:
                    return "GUID(16)";

                case StorageFieldType.NumberInteger:
                    switch (field.Size)
                    {
                        case 1:
                            return "TINYINT";
                        case 2:
                            return "SMALLINT";
                        case 8:
                            return "INTEGER";   // 64-bit int
                        case 4:
                        case 0:
                            return "INT";       // 32 bit int
                        default:
                            throw new ArgumentException(String.Format("Field size {0} not supported for integers in SQLite storage provider", field.Size), "field.size");
                    }

                case StorageFieldType.NumberFloating:
                    return "DOUBLE";

                case StorageFieldType.Boolean:
                    return "BOOL";

                case StorageFieldType.DateTime:
                    return "TIMESTAMP";

                case StorageFieldType.Blob:
                    return "BLOB";

                default:
                    throw new ArgumentException(String.Format("Field type \"{0}\" is unsupported in SQLite storage provider", field.Type.ToString()), "field.type");
            }
        }


        protected override string GetSQLJoinType(StorageTableRelationshipCardinality cardinality)
        {
            return ((cardinality & StorageTableRelationshipCardinality.ZeroAllowed) == StorageTableRelationshipCardinality.ZeroAllowed)
                ? "LEFT OUTER JOIN"
                : "INNER JOIN";
        }



        protected override DbCommand NewCommand(DbConnection connection)
        {
            if (!(connection is SQLiteConnection))
                throw new ArgumentException("Connection object for SQLite storage device must be an SqLite connection!", "connection");

            return new SQLiteCommand((SQLiteConnection)connection);
        }

        protected override DbParameter NewParameterWithName(string name, object value)
        {
            return new SQLiteParameter(name, value);
        }


        public override OperationResult DoDbInit()
        {
            throw new NotImplementedException();
        }

        protected override SQLStorageDevice DoNewInstance(SQLStorageDevice source)
        {
            return new SQLite(source.ConnectionParameters);
        }
    }
}
