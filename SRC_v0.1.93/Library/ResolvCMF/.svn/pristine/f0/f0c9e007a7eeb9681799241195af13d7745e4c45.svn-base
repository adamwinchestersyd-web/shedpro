using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Entities
{
    public class EntityReadArgs : CMFObjectReadArgs
    {
        #region Field Declarations

        private Property[] _loadSelectionProperties;
        private Dictionary<string, Property> _loadSelectionPropertiesByName;
        private Dictionary<Schema.Schema, List<Property>> _loadSelectionPropertiesBySchema;
        

        #endregion // Field Declarations

        #region Constructors

        public EntityReadArgs(Class entityClass, ObjectDetailLevel loadDetail)
            : base(loadDetail)
        {
            this.Class = entityClass;
        }

        public EntityReadArgs(Class entityClass, ObjectDetailLevel loadDetail, IEnumerable<string> loadPropertyNames)
            : base(loadDetail, loadPropertyNames)
        {
            this.Class = entityClass;
        }

        public EntityReadArgs(Class entityClass, ObjectDetailLevel loadDetail, string[] loadPropertyNames)
            : base(loadDetail, loadPropertyNames)
        {
            this.Class = entityClass;
        }

        #endregion

        /// <summary>
        /// Gets the class of the entity being read. This is set automatically during entity 
        /// construction. It is not available to be set prior to the target entity being 
        /// instantiated
        /// </summary>
        public Class Class { get; internal set; }


        /// <summary>
        /// Gets the current LoadSelection as an array of property objects
        /// </summary>
        public Property[] LoadSelectionProperties
        {
            get
            {
                if (_loadSelectionProperties == null)
                {
                    // Initialise LoadSelectionProperties collection
                    if (this.Class == null)
                        throw new InvalidOperationException("Cannot resolve LoadSelection list of property names to property instances as no Class peoperty has been set for this EntityReadArgs");

                    var loadSelectionLength = (this.LoadSelection != null) ? this.LoadSelection.Length : 0;
                    _loadSelectionProperties = new Property[loadSelectionLength];

                    var thisClass = this.Class;
                    for (int i = 0; i < loadSelectionLength; i++)
                    {
                        _loadSelectionProperties[i] = thisClass.GetProperty(this.LoadSelection[i]);
                    }
                }

                return _loadSelectionProperties;
            }
        }


        /// <summary>
        /// Gets the current LoadSelection as an dictionary of property objects indexed bby property name
        /// </summary>
        public Dictionary<string, Property> LoadSelectionPropertiesByName
        {
            get
            {
                // STEP 1: Initialise LoadSelectionProperties collection (if required)
                if (_loadSelectionPropertiesByName == null)
                {
                    // Check State
                    if (this.Class == null)
                        throw new InvalidOperationException("Cannot resolve LoadSelection list of property names to property instances as no Class peoperty has been set for this EntityReadArgs");

                    // Initialise result
                    var loadSelectionLength = (this.LoadSelection != null) ? this.LoadSelection.Length : 0;
                    _loadSelectionPropertiesByName = new Dictionary<string, Property>(loadSelectionLength);

                    // Fill result
                    if (this.LoadSelection != null && this.LoadSelectionProperties != null)
                    {
                        foreach (var property in this.LoadSelectionProperties)
                        {
                            _loadSelectionPropertiesByName.Add(property.Name, property);
                        }
                    }
                }

                return _loadSelectionPropertiesByName;
            }
        }





        /// <summary>
        /// Gets a two-tier collection of properties to be loaded, arranged first by schema 
        /// and then (nested) properties to be loaded.
        /// </summary>
        protected Dictionary<Schema.Schema, List<Property>> LoadSelectionPropertiesBySchema
        {
            get
            {
                // STEP 1: Check state
                if (this.Class == null)
                    throw new InvalidOperationException("Cannot build list of schemata and properties to load without a valid class reference");

                // STEP 2: Initialise selection-properties-by-schema collection if necessary
                if (_loadSelectionPropertiesBySchema == null)
                {
                    // Initialise collection
                    this._loadSelectionPropertiesBySchema = new Dictionary<Schema.Schema, List<Property>>();

                    // Fill collection - according to the custom detail level specified
                    foreach (Property prop in this.LoadSelectionProperties)
                    {
                        // Determine which schema included the property
                        var schema = this.Class.GetSchemaFor(prop);
                        if (schema == null)
                            throw new InvalidOperationException(
                                String.Format(
                                    "Invalid property specified to load. The property {0} is not contained in any of the Class schemata. This is likely due to an attempt to load a virtual property",
                                    prop.Name
                                )
                            );

                        // Ensure we only include each unique schema once in the working "schemata" collection
                        List<Property> schemaProperties;
                        if (!this._loadSelectionPropertiesBySchema.TryGetValue(schema, out schemaProperties))
                        {
                            // Add schema to collection of "referenced" schemata and initialise collection of properties from 
                            // that schema to be included in read operation
                            schemaProperties = new List<Property>();
                            this._loadSelectionPropertiesBySchema.Add(schema, schemaProperties);
                        }

                        // Append the property to the list of properties for the schema
                        schemaProperties.Add(prop);
                    }
                }

                // RETURN: Two tier collection of schemata/properties to be loaded
                return _loadSelectionPropertiesBySchema;
            }
        }



        public bool LoadDetailIsCustomSelection
        {
            get { return (!this.LoadDetail.HasFlag(ObjectDetailLevel.AllProperties)); }
        }



        /// <summary>
        /// Gets an enumerable collection of schemata to be loaded with the entity being read. Within 
        /// each schema there will be one or more properties to be loaded. These can be determined 
        /// using the SchemataProperties(schema) method.
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Schema.Schema> GetSchemata()
        {
            if (this.LoadDetailIsCustomSelection)
                return this.LoadSelectionPropertiesBySchema.Keys;
            else
                return this.Class.PropertiesSchemata;       // RETURN: Collection of all schemata (including those inherited from base entity classes)
        }

        /// <summary>
        /// Gets an enumerable collection of properties to be loaded from the specified schema. The 
        /// list of properties will depend on the load selection and load detail settings.
        /// </summary>
        /// <param name="schema"></param>
        /// <returns></returns>
        public IEnumerable<Property> GetProperties(Schema.Schema schema)
        {
            if (schema == null)
                throw new ArgumentNullException("schema");

            if (this.LoadDetailIsCustomSelection)
                return this.LoadSelectionPropertiesBySchema[schema];      // RETURN a custom selection of properties

            if (!this.Class.IsSchemaIncluded(schema))
                throw new ArgumentException(
                    String.Format(
                        "Cannot return {0} schema Properties to be loaded as the entity (class {1}) does not reference the specified schema",
                        schema.Name,
                        this.Class.Name
                    )
                );

            return schema.Properties;                           // RETURN the full list of schema properties
        }


    }
}
