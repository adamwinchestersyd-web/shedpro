using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Microsoft.VisualBasic.FileIO;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.Extensions.System;

namespace Resolv.CMF.Storage.Importers
{
    #region Supporting Types

    public delegate void PreFilterPropertyValue(Property property, ref string value);

    public delegate void FilterPropertyValue(Property property, ref PropertyValue value);

    /// <summary>
    /// Delegate is called to Filter each entity before saving. It can be used 
    /// to replace new entities with matching existing entities, or to perform 
    /// additional processing on full entity properties.
    /// </summary>
    /// <param name="entity">New entity built by import process</param>
    public delegate void FilterEntity(ref Entity entity);



    public enum ImportErrorMode : int
    {
        UNSPECIFIED = 0,

        /// <summary>
        /// Skips the error property only, allowing the remainder of the entity to be saved. 
        /// </summary>
        SkipProperty = 1,

        /// <summary>
        /// Skips the entire entity and continues with the next entity
        /// </summary>
        SkipEntity = 2,

        /// <summary>
        /// Aborts the import with a failure code
        /// </summary>
        HaltImport = 3,

        /// <summary>
        /// Aborts the import immediately with an exception
        /// </summary>
        HaltImportWithException = 4
    }


    public sealed class CSVImporterError
    {
        public CSVImporterError(int row, Entity entity, string errorMessage, MessageType messageType = MessageType.ValidationError, string title = "Error in Import")
        {
            this.Row = row;
            this.Entity = entity;
            this.Message = new Message(messageType, title, errorMessage);
        }

        public int Row { get; private set; }

        public Entity Entity { get; private set; }

        public Message Message { get; private set; }
    }


    #endregion // Supporting Types


    /// <summary>
    /// Allows a headered CSV file to be mapped to simple Entity properties and a 
    /// new collection of entities to be created from the CSV data
    /// </summary>
    public sealed class CSVImporter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="entityClass"></param>
        /// <param name="columnHeaderNames"></param>
        /// <param name="propertyNames"></param>
        /// <param name="saveEntities">Specifies whether to automatically save imported entities. Set to FALSE to simply create entities in memory, ready to be saved by calling code.</param>
        public CSVImporter(Class entityClass, IList<string> columnHeaderNames, IList<string> propertyNames, bool saveEntities = false)
        {
            // STEP 1: Validate arguments
                if (entityClass == null)
                    throw new ArgumentNullException("entityClass");

            // STEP 2: Assign importer properties
            this.ResultEntityClass = entityClass;
            this.ResultEntityDomain = entityClass.Domain;

            this.SetPropertiesMap(columnHeaderNames, propertyNames);

            this.SaveEntities = saveEntities;

            this.ErrorMode = ImportErrorMode.HaltImportWithException;
        }



        #region Properties

        /// <summary>
        /// Gets the type of entities that will be created for each row in the CSV import data
        /// </summary>
        public Class ResultEntityClass
        {
            get; 
            private set; 
        }

        /// <summary>
        /// Gets or sets the domain that should be assigned to new entities
        /// </summary>
        public Domain ResultEntityDomain
        {
            get; 
            set;
        }

        /// <summary>
        /// Gets the map of column headings to CMF properties
        /// </summary>
        public Dictionary<string, Property> PropertiesMap
        {
            get;
            private set;
        }
        private void SetPropertiesMap(IList<string> columnHeaderNames, IList<string> propertyNames)
        {
            // STEP 1: Validate Arguments
                if (columnHeaderNames == null)
                    throw new ArgumentNullException("columnHeaderNames");

                if (propertyNames == null)
                    throw new ArgumentNullException("propertyNames");

                if (propertyNames.Count != columnHeaderNames.Count)
                    throw new ArgumentException("Number of property names and input column names does not match. Be sure to specify a CMF property name for each column named in the souce", "propertyNames");

            // STEP 2: Initialise Properties Map
                this.PropertiesMap = new Dictionary<string, Property>(propertyNames.Count);

            // STEP 3: Populate Properties Map
                for (int i = 0; i < propertyNames.Count; i++)
                {
                    var property = this.ResultEntityClass.GetProperty(propertyNames[i]);
                    if (property == null)
                    {
                        throw new ArgumentException("Invalid property passed to constructor of CSVImporter", "propertyNames");
                    }

                    this.PropertiesMap.Add(columnHeaderNames[i], property);
                }
        }

        /// <summary>
        /// Assigns a delegate to filter property values before they are assigned to a working entity
        /// </summary>
        public PreFilterPropertyValue PropertyValuePreFilter { get; set; }

        /// <summary>
        /// Assigns a delegate that can modify property values after they are assigned to a 
        /// working entity (the entire entity can be accessed via the PropertyValue object)
        /// </summary>
        public FilterPropertyValue PropertyValueFilter { get; set; }

        /// <summary>
        /// Set this to TRUE to save entities as they are created. The default is FALSE
        /// </summary>
        public bool SaveEntities { get; set; }

        /// <summary>
        /// Delegate is called to Filter each entity before saving. It can be used 
        /// to replace new entities with matching existing entities, or to perform 
        /// additional processing on full entity properties.
        /// </summary>
        public FilterEntity EntityFilter { get; set; }

        /// <summary>
        /// Gets the result of the import operation. If any proeprties have failed to 
        /// import then the result will be Failure. The ErrorMessages collection can 
        /// be read for specific details of errors.
        /// </summary>
        public OperationResult Result { get; private set; }


        /// <summary>
        /// Specifies whether the import should halt on errors
        /// </summary>
        public ImportErrorMode ErrorMode { get; set; }


        /// <summary>
        /// Returns a list of errors encountered during import
        /// </summary>
        public IList<CSVImporterError> ErrorMessages
        {
            get { return this._errorMessages.AsReadOnly(); }
        }
        private List<CSVImporterError> _errorMessages;


        #endregion // Properties


        #region Public Methods

        /// <summary>
        /// Creates entities from CSV data in memory
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="csvData"></param>
        /// <returns></returns>
        public IList<TEntity> ImportEntitiesFromString<TEntity>(string csvData) 
            where TEntity : Entity
        {
            using (TextFieldParser parser = new TextFieldParser(csvData.ToMemoryStreamUTF8()))
            {
                return DoImportEntities<TEntity>(parser);
            }
        }

        /// <summary>
        /// Creates entities from CSV data in a file
        /// </summary>
        /// <typeparam name="TEntity"></typeparam>
        /// <param name="filePath"></param>
        /// <param name="defaultEncoding"></param>
        /// <returns></returns>
        public IList<TEntity> ImportEntitiesFromFile<TEntity>(string filePath, Encoding defaultEncoding = null)
            where TEntity : Entity
        {
            if (defaultEncoding == null)
            {
                defaultEncoding = Encoding.UTF8;
            }

            using (TextFieldParser parser = new TextFieldParser(filePath, defaultEncoding))
            {
                return DoImportEntities<TEntity>(parser);
            }
        }

        #endregion // Public Methods



        #region Implementation

        private void InitializeErrors()
        {
            this._errorMessages = new List<CSVImporterError>();
        }

        private CSVImporterError AppendError(int row, Entity entity, string errorMessage, MessageType messageType = MessageType.ValidationError, string title = "Error(s) during import")
        {
            CSVImporterError error = new CSVImporterError(row, entity, errorMessage, messageType, title);
            this._errorMessages.Add(error);

            return error;
        }


        private IList<TEntity> DoImportEntities<TEntity>(TextFieldParser parser) 
            where TEntity : Entity
        {
                this.InitializeErrors();

            // STEP 1: Initialise Parser
                //parser.CommentTokens = new string[] { "#" };
                parser.SetDelimiters(",");
                parser.HasFieldsEnclosedInQuotes = true;

            // STEP 2: Read Header line and determine order of column names
                string[] headerFields = parser.ReadFields();
                if (headerFields == null)
                {
                    throw new InvalidOperationException("The first row of the CSV file must contain column names");
                }

                List<string> columnNames = new List<string>(headerFields.Length);
                foreach (string columnName in headerFields)
                {
                    columnNames.Add(columnName);
                }

            // STEP 3: Read each row of data
                OperationResult resultCode = OperationResult.Success;

                int row = 0;
                List<TEntity> result = new List<TEntity>();
                while (!parser.EndOfData)
                {
                    row++;

                    string[] fields = parser.ReadFields();
                    if (fields == null)
                        continue;

                    // Create new entity
                    TEntity entity = Converters.CastTo<TEntity>(ResultEntityClass.NewEntity(), "Error instantiating new entity during CSV Import. Expected entity of type {0} but the Entity Class NewEntity method returned a {1}", ensureNonNull:true);
                    entity.Domain = ResultEntityClass.Domain;
                    entity.InitialState = ObjectInitState.New;

                    // Apply properties
                    for (int i = 0; i < fields.Length; i++)
                    {
                        // Process property
                            OperationResult propertyResult = DoImportEntities_ImportProperty(row, i, columnNames, fields, entity);
                            resultCode = resultCode.CombineLinked(propertyResult);  // Overall result will be flagged "failure" if there are any errors in individual properties

                        // Abort on errors
                            if (!propertyResult.IsSuccess())
                            {
                                switch (this.ErrorMode)
                                {
                                    case ImportErrorMode.SkipProperty:
                                        continue;

                                    case ImportErrorMode.SkipEntity:
                                        goto ContinueAtNextEntity;

                                    case ImportErrorMode.HaltImport:
                                        goto SaveEntities;
                                }
                            }
                    }

                    // Filter added entity
                    if (EntityFilter != null)
                    {
                        Entity entityBase = entity;
                        EntityFilter(ref entityBase);

                        if (entityBase != entity)
                        {
                            entity = Converters.CastTo<TEntity>(entityBase, "Error filtering entity imported with CSV importer. Entity reference was replaced by filter. Expected a replacement Entity compatible with type {0}, but got {1}.");
                        }
                    }

                    // Add entity to result
                    result.Add(entity);

                    // Next Iteration ...
                    ContinueAtNextEntity:;
                }


            // STEP 4: Save entities if requested
                SaveEntities:
                if (SaveEntities)
                {
                    var saveArgs = new CMFObjectSaveArgs {Depth = ObjectTreeDepth.AllReferenced};

                    StorageTransactionInfo transactionInfo = null;

                    // Begin transaction
                    var storageDevice = ResultEntityClass.Environment.StorageDevice;
                    if (storageDevice.CurrentOpenTransaction == null)
                    {
                        if (!storageDevice.TransactionStart("CVSImporter", out transactionInfo).IsSuccess())
                        {
                            throw new Exception("Cannot save imported entities. Unable to start transaction");
                        }
                    }

                    // Save entities
                    for (int i = 0; i < result.Count; i++)
                    {
                        if (!result[i].Save(saveArgs).IsSuccess())
                        {
                            throw new Exception(String.Format("Unknown error saving imported entity \"{0}\". Save returned failure.", NamedCMFObject.GetTitleOrNameOrIdentity(result[i])));
                        }
                    }

                    // Commit Transaction
                    if (transactionInfo != null)
                    {
                        storageDevice.TransactionCommit(transactionInfo);
                    }
                }

            // RETURN: Imported entities (may be already saved to storage, if requested).
            this.Result = resultCode;
            return result;
        }



        private OperationResult DoImportEntities_ImportProperty(int row, int fieldIndex, List<string> columnNames, string[] fields, Entity entity)
        {
            Property property;
            if (!this.PropertiesMap.TryGetValue(columnNames[fieldIndex], out property))
            {
                // RETURN: Skipped
                return OperationResult.Success | OperationResult.Cancelled;
            }

            // Allow external code to manipulate string values
            if (PropertyValuePreFilter != null)
            {
                PropertyValuePreFilter(property, ref fields[fieldIndex]);
            }

            PropertyValue propertyValue;
            MessageCollection messages = new MessageCollection();
            if (!property.Type.TryParsePropertyValue(
                fields[fieldIndex],
                property,
                entity.GetPropertyValuePolicy(property),
                entity.ToEntitySelection(),
                out propertyValue,
                messages).IsSuccess()
            )
            {
                string errorTitle = String.Format("Error in import of property \"{0}\"", property.GetTitleOrName());
                string errorMessage = messages.ToString(includeMessageTypes: false, includeMessageCodes: false, includeMessageDescriptions: true);

                if (this.ErrorMode == ImportErrorMode.HaltImportWithException)
                {
                    throw new Exception(string.Format("{0} from CSV at row {1}: \"{2}\"", errorTitle, row, errorMessage));
                }

                this.AppendError(row, entity, errorMessage, MessageType.ValidationError, errorTitle);

                // RETURN: Failure
                return OperationResult.Failure | OperationResult.ValidationError;
            }

            // Allow external code to manipulate property values
            if (PropertyValueFilter != null)
            {
                PropertyValueFilter(property, ref propertyValue);
            }

            // Apply property value to entity
            entity.SetPropertyValue(property, propertyValue, PropertySetArgs.UserSpecifiedValue);

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion // Implementation
    }
}
