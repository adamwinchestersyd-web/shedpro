using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using CsvHelper;
using ForeSite.CMF.Entities.Inventory;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using Resolv.CMF;
using Resolv.Extensions.System;

namespace ForeSite.CMF.Operations
{
    public class SupplierPricingUOMMapping
    {
        public string UOM { get; set; }
        public PricingModel PricingModel { get; set; }
        public double UnitQuantity { get; set; }
    }


    public class SupplierPartMapping
    {
        public IPart Part { get; set; }

        public double? Price { get; set; }

        public string Description { get; set; }

        public SupplierPricingUOMMapping UOM { get; set; }

        /// <summary>
        /// OPTIONAL: Overrides default unit increment value (i.e. smallest increment of units that can be ordered)
        /// </summary>
        public SupplierPricingUOMMapping UOMIncrement { get; set; }


        public string PartNumber
        {
            get { return (this.Part != null) ? this.Part.PartNumber : null; }
        }

        public bool IsValid
        {
            get
            {
                return 
                    this.Part != null 
                    && this.Price != null 
                    && (this.UOM != null && this.UOM.PricingModel == this.Part.PricingModel)
                    && this.ErrorMessages == null;
            }
        }

        /// <summary>
        /// Returns TRUE if the part in the database matches the new pricing 
        /// information (i.e. nothing to update)
        /// </summary>
        public bool IsCurrent
        {
            get
            {
                if (this.Part == null)
                    return true;

                if (!this.IsValid)
                    return false;

                if (this.Part.UnitPriceQuantity != this.UOM.UnitQuantity)
                    return false;

                if (this.UOMIncrement != null && !object.Equals(this.Part.UnitIncrement, this.UOMIncrement.UnitQuantity))
                    return false;

                if (this.Part.UnitPrice != this.Price)
                    return false;

                // RETURN: Part matches new information
                return true;
            }
        }

        public string ErrorMessages { get; set; }


        public bool ApplyPricing()
        {
            if (!this.IsValid)
                return false;

            if (this.IsCurrent)
                return true;

            this.Part.UnitPriceQuantity = this.UOM.UnitQuantity;
            this.Part.UnitPrice = this.Price;

            if (this.UOMIncrement != null)
            {
                this.Part.UnitIncrement = this.UOMIncrement.UnitQuantity;
            }
            return true;
        }
    }


    public class SupplierPricingImportOperation
    {
        private Dictionary<string, SupplierPricingUOMMapping> _uomMappings = new Dictionary<string, SupplierPricingUOMMapping>();
        private Dictionary<string, SupplierPartMapping> _partMappings;

        private bool _isImported = false;


        public SupplierPricingImportOperation(SupplierPartsCatalog catalog)
        {
            this.RegisterUOMMapping("MM", PricingModel.Length, 1);
            this.RegisterUOMMapping("CM", PricingModel.Length, 10);
            this.RegisterUOMMapping("LM", PricingModel.Length, 1000);

            this.RegisterUOMMapping("M2", PricingModel.Area, 1 );

            this.RegisterUOMMapping("EA", PricingModel.Count, 1);
            this.RegisterUOMMapping("50", PricingModel.Count, 50);
            this.RegisterUOMMapping("HU", PricingModel.Count, 100);
            this.RegisterUOMMapping("TH", PricingModel.Count, 1000);
            this.RegisterUOMMapping("2T", PricingModel.Count, 2000);

            this.Catalog = catalog;

            this.UOMFieldName = "UOM";
            this.UOMIncrementFieldName = "UOM Increment";
            this.SupplierPartNumberFieldName = "Key";
            this.PriceFieldName = "Net";
            this.SupplierPartDescriptionFieldName = "Subgroup Description";

        }

        public SupplierPartsCatalog Catalog { get; private set; }

        public int CatalogPartsCount
        {
            get
            {
                return (this.Catalog != null && this.Catalog.Content != null) 
                    ? this.Catalog.Content.Count 
                    : 0;
            }
        }



        public string GetReport()
        {

            if (!this._isImported)
            {
                return "No data has been imported yet";
            }


            StringBuilder report = new StringBuilder("The following actions will be performed ...\r\n");

            report.AppendLine();
            report.AppendLine("--------------------------------------------------------------------------------");
            report.AppendFormat("ERRORS ({0})\r\n", this.ErrorResults.Count);
            report.AppendLine("================================================================================");
            report.Append(MessageCollection.GetMessageString(this.ErrorResults, includeDescription: true));

            report.AppendLine();
            report.AppendLine();
            report.AppendLine("--------------------------------------------------------------------------------");
            report.AppendFormat("NO PRICING UPDATES AVAILABLE ({0})\r\n", this.MissingResults.Count);
            report.AppendLine("================================================================================");
            report.Append(MessageCollection.GetMessageString(this.MissingResults, includeDescription: true));


            report.AppendLine();
            report.AppendLine();
            report.AppendLine("--------------------------------------------------------------------------------");
            report.AppendFormat("TO UPDATE ({0})\r\n", this.UpdateResults.Count);
            report.AppendLine("================================================================================");
            report.Append(MessageCollection.GetMessageString(this.UpdateResults, includeDescription: true));


            report.AppendLine();
            report.AppendLine();
            report.AppendLine("--------------------------------------------------------------------------------");
            report.AppendFormat("TO SKIP ({0})\r\n", this.NoUpdateResults.Count);
            report.AppendLine("These items in the Catalog already have up to date pricing that matches the CSV");
            report.AppendLine("================================================================================");
            report.Append(MessageCollection.GetMessageString(this.NoUpdateResults, includeDescription: true));




            report.AppendLine();
            report.AppendLine();
            report.AppendLine("--------------------------------------------------------------------------------");
            report.AppendFormat("ITEMS IN THE CSV TO BE IGNORED ({0})\r\n", this.NoMatchResults.Count);
            report.AppendLine("Items in the CSV with no matching number in the catalogue will be ignored");
            report.AppendLine("================================================================================");
            report.Append(MessageCollection.GetMessageString(this.NoMatchResults, includeDescription: true));

            return report.ToString();
        }





        public string SupplierPartNumberFieldName { get; set; }

        public int SupplierPartNumberFieldIndex { get; set; }


        public string SupplierPartDescriptionFieldName { get; set; }

        public int SupplierPartDescriptionFieldIndex { get; set; }


        public string UOMFieldName { get; set; }
        public int UOMFieldIndex { get; set; }


        public string PriceFieldName { get; set; }

        public int PriceFieldIndex { get; set; }


        public string UOMIncrementFieldName { get; set; }
        public int UOMIncrementFieldIndex { get; set; }




        protected Dictionary<string, SupplierPartMapping> PartMappings
        {
            get {
                return this._partMappings ??
                       (this._partMappings = new Dictionary<string, SupplierPartMapping>(Math.Min(20, this.CatalogPartsCount)));
            }
        }


        public void RegisterUOMMapping(string uom, PricingModel pricingModel, int unitQuantity)
        {
            SupplierPricingUOMMapping mapping = new SupplierPricingUOMMapping()
            {
                UOM = uom,
                PricingModel = pricingModel,
                UnitQuantity = unitQuantity
            };

            this.RegisterUOMMapping(mapping);
        }

        public void RegisterUOMMapping(SupplierPricingUOMMapping mapping)
        {
            if (string.IsNullOrEmpty(mapping.UOM))
                throw new ArgumentException("UOMMapping UPM property must have a value");

            this._uomMappings[mapping.UOM] = mapping;
        }

        



        public string CSVContents { get; set; }


        public string CSVFilePath { get; set; }


        public Stream CSVStream { get; set; }


        protected TextReader GetTextReader()
        {
            if (this.CSVStream != null)
            {
                return new StreamReader(this.CSVStream);
            }

            if (!string.IsNullOrEmpty(this.CSVContents))
            {
                return new StringReader(this.CSVContents);
            }

            if (!string.IsNullOrEmpty(this.CSVFilePath))
            {
                var fs = new FileStream(this.CSVFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                return new StreamReader(fs);
            }

            return null;
        }


        private bool GetCSVColumnIndexes(CsvReader csv)
        {
            this.SupplierPartNumberFieldIndex = -1;
            this.SupplierPartDescriptionFieldIndex = -1;
            this.UOMFieldIndex = -1;
            this.UOMIncrementFieldIndex = -1;
            this.PriceFieldIndex = -1;
            


            for (int index = 0; index < csv.FieldHeaders.Length; index++)
            {
                string fieldHeader = csv.FieldHeaders[index].Trim();

                if (String.Equals(fieldHeader, this.SupplierPartNumberFieldName, StringComparison.InvariantCultureIgnoreCase))
                {
                    this.SupplierPartNumberFieldIndex = index;
                }
                else if (String.Equals(fieldHeader, this.SupplierPartDescriptionFieldName, StringComparison.InvariantCultureIgnoreCase))
                {
                    this.SupplierPartDescriptionFieldIndex = index;
                }
                else if (String.Equals(fieldHeader, this.UOMFieldName, StringComparison.InvariantCultureIgnoreCase))
                {
                    this.UOMFieldIndex = index;
                }
                else if (String.Equals(fieldHeader, this.PriceFieldName, StringComparison.InvariantCultureIgnoreCase))
                {
                    this.PriceFieldIndex = index;
                }
                else if (String.Equals(fieldHeader, this.UOMIncrementFieldName, StringComparison.InvariantCultureIgnoreCase))
                {
                    this.UOMIncrementFieldIndex = index;
                }
            }

            bool headersValid = true;

            if (this.SupplierPartNumberFieldIndex == -1)
            {
                MessageCollection.Append(
                    messageCollection: this.ErrorResults,
                    type: MessageType.ValidationError,
                    title: "Part Number Column Missing",
                    description: String.Format("The CSV must contain a column named \"{0}\"", this.SupplierPartNumberFieldName)
                );
                headersValid = false;
            }
            if (this.SupplierPartDescriptionFieldIndex == -1)
            {
                MessageCollection.Append(
                    messageCollection: this.ErrorResults,
                    type: MessageType.ValidationError,
                    title: "Part Description Column Missing",
                    description: String.Format("The CSV must contain a column named \"{0}\"", this.SupplierPartDescriptionFieldName)
                );
                headersValid = false;
            }
            if (this.UOMFieldIndex == -1)
            {
                MessageCollection.Append(
                    messageCollection: this.ErrorResults,
                    type: MessageType.ValidationError,
                    title: "Unit of Measure Missing",
                    description: String.Format("The CSV must contain a column named \"{0}\"", this.UOMFieldName)
                );
                headersValid = false;
            }
            if (this.PriceFieldIndex == -1)
            {
                MessageCollection.Append(
                    messageCollection: this.ErrorResults,
                    type: MessageType.ValidationError,
                    title: "Price Column Missing",
                    description: String.Format("The CSV must contain a column named \"{0}\"", this.PriceFieldName)
                );
                headersValid = false;
            }

            // UOM Increment field is optional


            return headersValid;
        }

        public void Import(bool forceImport = false)
        {
            if (!forceImport && this._isImported)
            {
                return;
            }


            this._partMappings = new Dictionary<string, SupplierPartMapping>();

            this.UpdateResults = new MessageCollection(this.Catalog.Content.Count);
            this.NoUpdateResults = new MessageCollection(this.Catalog.Content.Count);
            this.NoMatchResults = new MessageCollection(this.Catalog.Content.Count);
            this.MissingResults = new MessageCollection(this.Catalog.Content.Count);
            this.ErrorResults = new MessageCollection(Math.Max(this.Catalog.Content.Count / 10, 10));

            bool columnIndexesMapped = false;



            using (TextReader textReader = this.GetTextReader())
            {
                using (CsvReader csv = new CsvHelper.CsvReader(textReader))
                {
                    // Get CSV header fields
                    while (csv.Read())
                    {
                        if (!columnIndexesMapped)
                        {
                            if (!this.GetCSVColumnIndexes(csv))
                            {
                                // ABORT: Could not find all columns
                                return;
                            }

                            // FLAG: Column Indexes mapped
                            columnIndexesMapped = true;
                        }

                        DoReadCurrentCsvRecord(csv);
                    }
                }
            }


            // Reconcile items not in the csv
            foreach (IPart part in this.Catalog.PartsAndVariations)
            {
                string partNumber = part.PartNumber;
                if (string.IsNullOrEmpty(partNumber))
                    continue;

                if (!this._partMappings.ContainsKey(partNumber))
                {
                    // Item in the catalog was not in the CSV
                    bool isMissing = true;

                    // Check to see if all variations are found
                    SupplierPart supplierPart = part as SupplierPart;
                    if (supplierPart != null && supplierPart.Variations.Count > 0)
                    {
                        if (supplierPart.UnitPrice == null || supplierPart.UnitPrice.Value == 0)
                        {
                            // Supplier part uses variations for all pricing. Check them ...
                            bool variationFailedMatch = false;
                            foreach (SupplierPartVariation variation in supplierPart.Variations.GetValuesAs<SupplierPartVariation>())
                            {
                                if (!this._partMappings.ContainsKey(variation.PartNumber))
                                {
                                    variationFailedMatch = true;
                                    break;
                                }
                            }

                            isMissing = variationFailedMatch;
                        }
                    }

                    // If we couldn't find matches for all variations then we'll flag the part as missing
                    if (isMissing)
                    {
                        string message = String.Format("Item \"{0}\" was not within the CSV import (no row contained part number \"{1}\"). This item will not be updated in the catalogue.", part.Title, part.PartNumber);
                        MessageCollection.Append(this.MissingResults, MessageType.Information, "Skipped Catalogue Item \"" + partNumber + "\"", message);
                    }
                }
            }



            this._isImported = true;
        }


        private bool DoReadCurrentCsvRecord(CsvReader csv)
        {
            StringBuilder errorMessages = null;

            // STEP 1: Get part description
                string partDescription = csv.GetField<string>(this.SupplierPartDescriptionFieldIndex).Trim();

            // STEP 2: Get Part Number
                string partNumber = csv.GetField<string>(this.SupplierPartNumberFieldIndex).Trim();

                // Try lookup by supplier part number using loose matching (prepending zero padding where needed)
                IPart supplierPart;
                bool supplierPartNumberMatchResult = this.Catalog.TryFindPartByNumber(partNumber, out supplierPart);

                // Try lookup by master part number if not found
                //ISupplierPartsCatalogEntry supplierParts = null;
                //bool partNumberParseResult = (!supplierPartNumberParseResult) && this.Catalog.Content.TryGetValueAs<ISupplierPartsCatalogEntry>(partNumber, out supplierParts);


            // STEP 3: ABORT if part number cannot be found in catalog
                if (!supplierPartNumberMatchResult)
                {
                    // No Match
                    string message = String.Format("Item \"{0}: {1}\" was not found in the parts catalogue. Skipping this item", partNumber, partDescription);
                    MessageCollection.Append(this.NoMatchResults, MessageType.Information, "Skipped Item on Row " + csv.Row.ToString(), message);
                    return false;
                }


            // STEP 4: Get Unit of Measure
                string uom = csv.GetField<string>(this.UOMFieldIndex).Trim();
                SupplierPricingUOMMapping uomMapping = this.DoGetUOMMapping(uom, partNumber, partDescription, supplierPart, csv, ref errorMessages, isOptional:false);


            // STEP 5: OPTIONAL: Get Unit of Measure Increment
                SupplierPricingUOMMapping uomIncrementMapping = null;
                if (this.UOMIncrementFieldIndex > -1)
                {
                    string uomIncrement = csv.GetField<string>(this.UOMIncrementFieldIndex).Trim();
                    if (!string.IsNullOrEmpty(uomIncrement))
                    {
                        uomIncrementMapping = this.DoGetUOMMapping(uomIncrement, partNumber, partDescription, supplierPart, csv, ref errorMessages, isOptional: false);
                    }
                }
                

            // STEP 6: Get Price
                string price = csv.GetField<string>(this.PriceFieldIndex).Trim();
                double priceValue;
                bool priceParseResult = double.TryParse(price,
                    NumberStyles.AllowCurrencySymbol | NumberStyles.AllowDecimalPoint | NumberStyles.AllowThousands,
                    new CultureInfo("en-US"), out priceValue);
                if (!priceParseResult)
                {
                    DoAppendError(ref errorMessages, csv, partNumber, partDescription,
                        String.Format("Price \"{0}\" could not be converted to a number.", price));
                }


            // STEP 7: Build Row Data
                SupplierPartMapping mapping = new SupplierPartMapping()
                {
                    UOM = uomMapping,
                    UOMIncrement = uomIncrementMapping,
                    Price = priceValue,
                    Part = supplierPart,
                    Description = partDescription,
                    ErrorMessages = (errorMessages != null)
                        ? errorMessages.ToString()
                        : (string) null
                };


            // STEP 8: Append to Report Collections
                // 8a: Add to mappings processed
                    this.PartMappings[mapping.PartNumber] = mapping;

                // 8b: ABORT if errors
                    if (errorMessages != null)
                    {
                        // ERROR in CSV
                        MessageCollection.Append(this.ErrorResults, MessageType.ValidationError, "Error in Row " + csv.Row.ToString(), errorMessages.ToString());
                        return false;
                    }

                // 8c) Handle Successful parsing, reporting on what will be done with the data
                    string partIdentifier = mapping.Part.Title;
                    if (mapping.IsCurrent)
                    {
                        string actionSummary = String.Format(
                            "Part \"{0}\" in the catalogue already contains the latest pricing \"{1}\" per {2} {3}",
                            partIdentifier,
                            mapping.Part.UnitPrice,
                            mapping.Part.UnitPriceQuantity,
                            mapping.Part.PricingModel
                        );
                        MessageCollection.Append(
                            messageCollection: this.NoUpdateResults,
                            type: MessageType.Information,
                            title:
                            String.Format("Row {0} (Item \"{1}\") will be skipped", csv.Row, mapping.Part.PartNumber),
                            description: actionSummary
                        );
                    }
                    else
                    {
                        string actionSummary = String.Format(
                            "Part \"{0}\" in the catalogue will be updated from \"{1}\" per {2} {3} to \"{4}\" per {5} {6}",
                            partIdentifier,
                            mapping.Part.UnitPrice,
                            mapping.Part.UnitPriceQuantity,
                            mapping.Part.PricingModel,
                            mapping.Price,
                            mapping.UOM.UnitQuantity,
                            mapping.UOM.PricingModel
                        );
                        MessageCollection.Append(
                            messageCollection: this.UpdateResults,
                            type: MessageType.Information,
                            title:
                            String.Format("Row {0} (Item \"{1}\") will be updated", csv.Row, mapping.Part.PartNumber),
                            description: actionSummary
                        );
                    }


            // RETURN: SUCCESS
            return true;
        }

        private SupplierPricingUOMMapping DoGetUOMMapping(string uom, string partNumber, string partDescription, IPart supplierPart, CsvReader csv, ref StringBuilder errorMessages, bool isOptional)
        {
            // STEP 1: Check for empty values
                if (string.IsNullOrEmpty(uom))
                {
                    if (!isOptional)
                    {
                        DoAppendError(ref errorMessages, csv, partNumber, partDescription, "Unit of Measure (required) was not supplied");
                    }
                    return null;
                }


            // STEP 2: Attempt to parse UOM string
                SupplierPricingUOMMapping uomMapping;
                bool uomParseResult = this._uomMappings.TryGetValue(uom, out uomMapping);
                if (!uomParseResult)
                {
                    // See if UOM is a number
                    double unitQuantity;
                    if (double.TryParse(uom, out unitQuantity))
                    {
                        // OPTION 2a: A Number has been used in "Unit of Measure" column. Translate directly to a UnitQuantity
                        uomMapping = new SupplierPricingUOMMapping()
                        {
                            PricingModel = supplierPart.PricingModel,
                            UnitQuantity = unitQuantity,
                            UOM = unitQuantity.ToString(CultureInfo.InvariantCulture)
                        };
                    }
                    else
                    {
                        // OPTION 2b: Unrecognised Unit of Measure
                        DoAppendError(ref errorMessages, csv, partNumber, partDescription, String.Format("Unit of Measure \"{0}\" not recognised.", uom));
                    }
                }

            // STEP 3: Validate UOM
                if (uomMapping != null && uomMapping.PricingModel != supplierPart.PricingModel)
                {
                    DoAppendError(
                        result: ref errorMessages,
                        csv: csv,
                        partNumber: partNumber,
                        partDescription: partDescription,
                        errorMessage: String.Format(
                            "Unit of Measure \"{0}\" (of type {1}) is not compatible with the catalogue part's pricing model ({2}). You must change the unit of measure to a compatible unit.",
                            uom,
                            uomMapping.PricingModel,
                            supplierPart.PricingModel
                        )
                    );
                }

            // RETURN: UOM Mapping
            return uomMapping;
        }

        private void DoAppendError(ref StringBuilder result, CsvReader csv, string partNumber, string partDescription, string errorMessage)
        {
            if (result == null)
            {
                result = new StringBuilder();
            }

            if (result.Length == 0)
            {
                result.AppendFormat("Error(s) in row {0} (Item \"{1}: {2}\"):", csv.Row, partNumber, partDescription);
            }
            result.AppendLine();

            result.Append("* ");
            result.Append(errorMessage);
        }



        public void Apply(bool saveCatalog)
        {
            // STEP 1: Ensure Imported
                this.Import(false);

            // STEP 2: Apply pricing updates and populate "results" collection
                this.UpdatedResults = new MessageCollection(this._partMappings.Count);
                foreach (SupplierPartMapping mapping in this._partMappings.Values)
                {
                    if (mapping.IsCurrent)
                        continue;

                    if (mapping.IsValid)
                    {
                        string actionSummary = String.Format(
                            "Part \"{0}\" was updated from \"{1}\" per {2} {3} to \"{4}\" per {5} {6}",
                            mapping.Part.Title,
                            mapping.Part.UnitPrice,
                            mapping.Part.UnitPriceQuantity,
                            mapping.Part.PricingModel,
                            mapping.Price,
                            mapping.UOM.UnitQuantity,
                            mapping.UOM.PricingModel
                        );

                        if (mapping.UOMIncrement != null)
                        {
                            actionSummary += String.Format(". (Min Increment {0} {1})", mapping.UOMIncrement.UnitQuantity, mapping.UOMIncrement.PricingModel);
                        }

                        MessageCollection.Append(
                            messageCollection: this.UpdatedResults,
                            type: MessageType.Information,
                            title: String.Format("Part \"{0}\" updated", mapping.Part.Title),
                            description: actionSummary
                        );

                        mapping.ApplyPricing();
                    }
                }

            // STEP 3: Save all parts if requested
                if (saveCatalog)
                {
                    this.Catalog.Save(CMFObjectSaveArgs.SaveAllChildren);
                }
        }






        /// <summary>
        /// Matched and updated items
        /// </summary>
        public MessageCollection UpdateResults { get; private set; }


        /// <summary>
        /// Items in the CSV which are already up to date (price in CSV matches DB catalogue price)
        /// </summary>
        public MessageCollection NoUpdateResults { get; private set; }

        /// <summary>
        /// Items in the CSV which are not in the DB
        /// </summary>
        public MessageCollection NoMatchResults { get; private set; }

        /// <summary>
        /// Items in the DB catalog that were not in the CSV
        /// </summary>
        public MessageCollection MissingResults { get; private set; }

        /// <summary>
        /// Items in the DB that failed to update
        /// </summary>
        public MessageCollection ErrorResults { get; private set; }


        /// <summary>
        /// Matched and Updated items where pricing was applied (with the Apply() step).
        /// </summary>
        public MessageCollection UpdatedResults { get; private set; }

    }
}
