using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using CsvHelper;
using CsvHelper.Configuration;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage.Importers;
using Resolv.Extensions.System;

namespace Resolv.CMF.Storage.Exporters
{
    #region Supporting Types

    public enum CsvColumnHeaderDefaultName : int
    {
        /// <summary>
        /// Properties not explicitly mapped to a column name will have an empty column name
        /// </summary>
        None = 0,

        /// <summary>
        /// Properties not explicitly mapped to a column name will use the property internal name
        /// </summary>
        Name = 1,

        /// <summary>
        /// Properties not explicitly mapped to a column name will use the property's "friendly" title (if available), or will fall back to using the internal name
        /// </summary>
        Title = 2
    }

    public enum CsvErrorMode : int
    {
        UNSPECIFIED = 0,

        /// <summary>
        /// Skips the error property (column) only, allowing the remainder of the entity (row) to be exported or imported. 
        /// </summary>
        SkipProperty = 1,

        /// <summary>
        /// Skips the entire entity (row) and continues with the next entity (row)
        /// </summary>
        SkipEntity = 2,

        /// <summary>
        /// Aborts the export or import with a failure code
        /// </summary>
        HaltOperation = 3,

        /// <summary>
        /// Aborts the import immediately with an exception
        /// </summary>
        HaltOperationWithException = 4
    }

    public sealed class CsvError
    {
        public CsvError(int row, Entity entity, string errorMessage, MessageType messageType = MessageType.ValidationError, string title = "Error in Csv import or export")
        {
            this.Row = row;
            this.Entity = entity;
            this.Message = new Message(messageType, title, errorMessage);
        }

        public int Row { get; private set; }

        public Entity Entity { get; private set; }

        public Message Message { get; private set; }
    }


    public sealed class CsvConfiguration : CopyableObject<CsvConfiguration>
    {
        private static CsvConfiguration _defaultConfiguration;

        public static CsvConfiguration Default
        {
            get
            {
                if (_defaultConfiguration == null)
                {
                    _defaultConfiguration = new CsvConfiguration(CsvErrorMode.SkipEntity)
                    {
                        IncludeMappedPropertiesOnly = false,
                        IncludeReadOnlyProperties = true,
                        IncludeHiddenProperties = false,
                        IncludeVirtualProperties = true,
                        ColumnHeaderDefaultName = CsvColumnHeaderDefaultName.Name,
                    };
                }

                return _defaultConfiguration;
            }
        }

        /// <summary>
        /// Private constructor used for building static "default" confuguration instances
        /// </summary>
        /// <param name="errorMode"></param>
        private CsvConfiguration(CsvErrorMode errorMode)
        {
            
        }

        /// <summary>
        /// Returns a new CsvConfiguration object, with its values initialised based 
        /// on the default configuration
        /// </summary>
        public CsvConfiguration()
        {
            Default.DoFillCopyInstance(this, CopyDepth.InstanceAndPropertiesAndChildren);
        }

        /// <summary>
        /// If set to true, then only properties included in the property map will be included. If 
        /// set to FALSE then mapped properties will be included in addition to those matching 
        /// the filters (e.g. IncludeReadOnlyProperties, IncludeHiddenProperties etc).
        /// </summary>
        public bool IncludeMappedPropertiesOnly { get; set; }

        /// <summary>
        /// If set to FALSE then read-only properties will be excluded where this exporter is initialised 
        /// from CMF Class definition(s).
        /// </summary>
        public bool IncludeReadOnlyProperties { get; set; }

        /// <summary>
        /// If set to FALSE then only user-visible properties will be included where this exporter is 
        /// initialised from CMF class definition(s).
        /// </summary>
        public bool IncludeHiddenProperties { get; set; }

        /// <summary>
        /// If set to FALSE then no virtual properties will be included this exporter is 
        /// initialised from CMF class definition(s).
        /// </summary>
        public bool IncludeVirtualProperties { get; set; }


        /// <summary>
        /// Specifies what value should be used for the column headers where no explicit 
        /// header has been specified in the properties/header map.
        /// </summary>
        public CsvColumnHeaderDefaultName ColumnHeaderDefaultName { get; set; }


        /// <summary>
        /// Specifies whether the export should halt on errors
        /// </summary>
        public CsvErrorMode ErrorMode { get; set; }




        protected override CsvConfiguration DoNewCopyInstance(CopyDepth depth)
        {
            return new CsvConfiguration();
        }

        protected override void DoFillCopyInstance(CsvConfiguration target, CopyDepth depth)
        {
            target.IncludeMappedPropertiesOnly = this.IncludeMappedPropertiesOnly;

            target.IncludeReadOnlyProperties = this.IncludeReadOnlyProperties;
            target.IncludeHiddenProperties = this.IncludeHiddenProperties;
            target.IncludeVirtualProperties = this.IncludeVirtualProperties;

            target.ColumnHeaderDefaultName = this.ColumnHeaderDefaultName;
            target.ErrorMode = this.ErrorMode;
        }
    }

    #endregion // Supporting Types


    public class CsvExporter
    {
        private CMFEnvironment _environment;
        private Domain _domain;

        private CsvConfiguration _configuration;
        public CsvPropertyMap PropertyMap { get; private set; }

        public CsvExporter(Domain domain, IList<Class> classes, CsvConfiguration configuration = null)
            : this(domain, configuration)
        {
            this._configuration = configuration ?? CsvConfiguration.Default;
            this.PropertyMap = new CsvPropertyMap();

            this.PropertyMap.AppendPropertyMappings(domain, classes, this._configuration);
        }


        public CsvExporter(Domain domain, IList<Property> properties, CsvConfiguration configuration = null) 
            : this(domain, configuration)
        {
            // STEP 1: Assign importer properties


        }

        private CsvExporter(Domain domain, CsvConfiguration configuration)
        {
            this.Domain = domain;

            if (configuration == null)
            {
                configuration = CsvConfiguration.Default;
            }
        }

        


        #region Properties




        public CMFEnvironment Environment
        {
            get { return _environment; }
            private set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("environment");
                }

                _environment = value;
            }
        }

        public Domain Domain
        {
            get { return _domain; }
            private set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("domain");
                }

                _domain = value;
                this.Environment = value.Environment;
            }
        }




        /// <summary>
        /// Gets the result of the import operation. If any proeprties have failed to 
        /// import then the result will be Failure. The ErrorMessages collection can 
        /// be read for specific details of errors.
        /// </summary>
        public OperationResult Result { get; private set; }


        #endregion // Properties



        public string ExportToString(IEnumerable<Entity> entities)
        {
            //StringBuilder sb = new StringBuilder();
            //StringWriter sw = new StringWriter(sb);

            using (StringWriter sw = new StringWriter())
            {
                this.Export(entities, sw);
                sw.Dispose();
                return sw.ToString();
            }
        }


        /// <summary>
        /// Export CSV to a file
        /// </summary>
        /// <param name="entities"></param>
        /// <param name="csvFilePath"></param>
        public void ExportToFile(IEnumerable<Entity> entities, string csvFilePath)
        {
            using (StreamWriter textWriter = new StreamWriter(csvFilePath, append: false))
            {
                this.Export(entities, textWriter);
            }
        }

        /// <summary>
        /// Export CSV via specified TextWriter
        /// </summary>
        /// <param name="entities"></param>
        /// <param name="outputWriter"></param>
        public void Export(IEnumerable<Entity> entities, TextWriter outputWriter)
        {
            CsvWriter csv = new CsvHelper.CsvWriter(outputWriter);

            // STEP 2: Write CSV Header
                foreach (CsvPropertyColumn propertyColumn in this.PropertyMap)
                {
                    csv.WriteField(propertyColumn.Heading);
                }
                csv.NextRecord();

            // STEP 3: Write CSV Data
                foreach (Entity entity in entities)
                {
                    foreach (CsvPropertyColumn propertyColumn in this.PropertyMap)
                    {
                        Property property = propertyColumn.Property;
                        if (property == null)
                        {
                            csv.WriteField("");
                            continue;
                        }

                        PropertyValue propertyValue = entity.GetPropertyValue(property);
                        string propertyValueString = propertyValue.ToString();

                        csv.WriteField(propertyValueString);
                    }

                    csv.NextRecord();
                }
        }






    }
}
