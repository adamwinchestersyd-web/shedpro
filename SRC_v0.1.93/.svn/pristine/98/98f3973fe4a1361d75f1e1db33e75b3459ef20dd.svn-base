using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.Designer.BuildingModel.Conditions;
using Microsoft.VisualBasic.FileIO;
using Resolv.CMF;
using Resolv.CMF.Entities.Conditions;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;
using Resolv.Extensions.System.Arithmetic;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public sealed class LysaghtRadVariationImporter
    {
        #region Supporting Types

        private class LysaghtRADVariationData
        {

            public LysaghtRADVariationData(string[] fields)
                : this()
            {
                if (fields == null)
                    return;

                string partNumber = fields.Length > C_CSV_INDEX_PartNumber ? fields[C_CSV_INDEX_PartNumber] : null;
                string description = fields.Length > C_CSV_INDEX_Description ? fields[C_CSV_INDEX_Description] : null;
                string price = fields.Length > C_CSV_INDEX_Price ? fields[C_CSV_INDEX_Price] : null;
                string drivePartSupplied = fields.Length > C_CSV_INDEX_Price ? fields[C_CSV_INDEX_DrivePartSupplied] : null;
                string drivePartsAllowed = fields.Length > C_CSV_INDEX_Price ? fields[C_CSV_INDEX_DrivePartsAllowed] : null;


                this.DoInitialize(partNumber, description, price, drivePartSupplied, drivePartsAllowed);
            }

            public LysaghtRADVariationData(string partNumber, string description, string price, string drivePartSupplied, string drivePartsAllowed)
                : this()
            {
                this.DoInitialize(partNumber, description, price, drivePartSupplied, drivePartsAllowed);
            }

            public LysaghtRADVariationData()
            {
                this.MaxWidth = int.MinValue;
                this.MaxHeight = int.MinValue;
            }


            private void DoInitialize(string partNumber, string description, string price, string drivePartSupplied, string drivePartsAllowed)
            {
                // STEP 1: Split description into interesting components
                    if (!string.IsNullOrEmpty(description))
                    {
                        // FRMADR SER1 <2500HX<3150W CB  
                        Match match = Regex.Match(description, @".*<([0-9]+)H.*<([0-9]+)W\s+(\S+)");

                        if (!match.Success)
                            throw new Exception(String.Format("RAD No {0} has description in unexpected format \"{1}\"", partNumber, description));

                        // Groups[0] is overall matched string
                        if (match.Groups.Count > 1)
                        {
                            this.MaxHeight = int.Parse(match.Groups[1].Value);
                        }
                        if (match.Groups.Count > 2)
                        {
                            this.MaxWidth = int.Parse(match.Groups[2].Value);
                        }
                        if (match.Groups.Count > 3)
                        {
                            this.FinishCode = match.Groups[3].Value.Trim();
                        }
                    }

                // STEP 2: Assign price and part number
                    this.Price = Decimal.Parse(price);
                    this.PartNumber = partNumber.Trim();

                // STEP 3: Assign drive type mappings
                    this.DrivePartNumberSupplied = drivePartSupplied;
                
                    //this.DrivePartNumbersAllowed = Regex.Split(drivePartsAllowed, @"\s*\|\s*");       // This version would consume stray spaces, effectively trimming every item in the pipe-delimited list
                    this.DrivePartNumbersAllowed = (drivePartsAllowed != null) 
                        ? drivePartsAllowed.Split('|') 
                        : null;
            }


            public bool IsValid
            {
                get
                {
                    return !String.IsNullOrEmpty(this.PartNumber) && this.MaxHeight != int.MinValue && this.MaxWidth != int.MinValue;
                }
            }


            public string PartNumber { get; set; }

            public int MaxWidth { get; set; }
            public int MaxHeight { get; set; }

            public string FinishCode { get; set; }


            public decimal Price { get; set; }


            public string DrivePartNumberSupplied { get; set; }


            public string[] DrivePartNumbersAllowed { get; set; }

        }

        #endregion // Supporting Types

        #region Field Declarations

        private CMFEnvironment _environment;
        private RadSupplierPart _rad;

        #endregion Field Declarations


        #region Constructors

        public static LysaghtRadVariationImporter Import(RadSupplierPart rad, string radLysaghtPricingData, Dictionary<string, RadDriveSupplierPart> drivePartsMap)
        {
            LysaghtRadVariationImporter importer = new LysaghtRadVariationImporter(rad, drivePartsMap);
            importer.VariationData = radLysaghtPricingData;
            importer.Import();

            return importer;
        }

        public static LysaghtRadVariationImporter Import(RadSupplierPart rad, string radLysaghtPricingData)
        {
            var drivemap = GetDrivePartsMapLysaght(rad.Environment);
            return Import(rad, radLysaghtPricingData, drivemap);
        }


        public LysaghtRadVariationImporter(RadSupplierPart rad, Dictionary<string, RadDriveSupplierPart> drivePartsMap)
        {
            // STEP 1: Check Arguments
                this.Rad = rad;     // Exceptions thrown if not valid
                this.DrivePartsMap = drivePartsMap;
        }

        /// <summary>
        /// Instantiates an importer using the default lysaght drive parts map
        /// </summary>
        /// <param name="rad"></param>
        public LysaghtRadVariationImporter(RadSupplierPart rad) 
            : this(rad, GetDrivePartsMapLysaght(rad.Environment))
        {
        }

        #endregion Constructors



        #region Properties

        public string VariationData { get; set; }

        public RadSupplierPart Rad
        {
            get { return _rad; }
            private set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Rad");
                }

                if (value.Environment == null || !value.IsInitialized)
                {
                    throw new ArgumentException("LysaghtRadVariationImporter.Rad must be a valid, initialised entity");
                }

                _rad = value;
                this.Environment = _rad.Environment;
            }
        }


        public CMFEnvironment Environment
        {
            get { return _environment; }
            private set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("Environment");
                }
                _environment = value;
            }
        }

        public Dictionary<string, RadDriveSupplierPart> DrivePartsMap { get; private set; }


        #endregion // Properties


        #region Default RAD Drive Map

        /// <summary>
        /// Gets the default lysaght drive parts map, mapping lysaght part numbers to particular drive types
        /// </summary>
        /// <param name="environment"></param>
        /// <returns></returns>
        public static Dictionary<string, RadDriveSupplierPart> GetDrivePartsMapLysaght(CMFEnvironment environment)
        {
            Dictionary<string, RadDriveSupplierPart> result = new Dictionary<string, RadDriveSupplierPart>();

            RadDriveSupplierPart noDrivePart = environment.GetEntityAs<RadDriveSupplierPart>(LysaghtSupplierParts.LysaghtDriveIdNone);
            result.Add(LysaghtSupplierParts.LysaghtDrivePartNumberNone, noDrivePart);

            RadDriveSupplierPart directChainDrivePart = environment.GetEntityAs<RadDriveSupplierPart>(LysaghtSupplierParts.LysaghtDriveIdDirectDrive);
            result.Add(LysaghtSupplierParts.LysaghtDrivePartNumberDirectDrive, directChainDrivePart);


            RadDriveSupplierPart planetaryChainDrivePart = environment.GetEntityAs<RadDriveSupplierPart>(LysaghtSupplierParts.LysaghtDriveIdPlanetaryGearedDrive);
            result.Add(LysaghtSupplierParts.LysaghtDrivePartNumberPlanetaryGearedDrive, planetaryChainDrivePart);

            RadDriveSupplierPart commercialMotorDrivePart = environment.GetEntityAs<RadDriveSupplierPart>(LysaghtSupplierParts.LysaghtDriveIdCommercialRemoteDrive);
            result.Add(LysaghtSupplierParts.LysaghtDrivePartNumberCommercialRemoteDrive, commercialMotorDrivePart);

            RadDriveSupplierPart residentialMotorDrivePart = environment.GetEntityAs<RadDriveSupplierPart>(LysaghtSupplierParts.LysaghtDriveIdResidentialRemoteDrive);
            result.Add(LysaghtSupplierParts.LysaghtDrivePartNumberResidentialRemoteDrive, residentialMotorDrivePart);


            return result;
        }


        public static Dictionary<string, RadDriveSupplierPart> GetDrivePartsMapStramit(CMFEnvironment environment)
        {
            Dictionary<string, RadDriveSupplierPart> result = new Dictionary<string, RadDriveSupplierPart>();

            RadDriveSupplierPart noDrivePart = environment.GetEntityAs<RadDriveSupplierPart>(StramitSupplierParts.NoDriveId);
            result.Add(StramitSupplierParts.NoDrivePartNumber, noDrivePart);

            RadDriveSupplierPart directChainDrivePart = environment.GetEntityAs<RadDriveSupplierPart>(StramitSupplierParts.DirectDriveId);
            result.Add(StramitSupplierParts.DirectDrivePartNumber, directChainDrivePart);


            RadDriveSupplierPart planetaryChainDrivePart = environment.GetEntityAs<RadDriveSupplierPart>(StramitSupplierParts.PlanetaryGearedDriveId);
            result.Add(StramitSupplierParts.PlanetaryGearedDrivePartNumber, planetaryChainDrivePart);

            RadDriveSupplierPart commercialMotorDrivePart = environment.GetEntityAs<RadDriveSupplierPart>(StramitSupplierParts.CommercialRemoteDriveId);
            result.Add(StramitSupplierParts.CommercialRemoteDrivePartNumber, commercialMotorDrivePart);

            RadDriveSupplierPart residentialMotorDrivePart = environment.GetEntityAs<RadDriveSupplierPart>(StramitSupplierParts.ResidentialRemoteDriveId);
            result.Add(StramitSupplierParts.ResidentialRemoteDrivePartNumber, residentialMotorDrivePart);

            return result;
        }


        #endregion // Default RAD Drive Map

        #region Implementation


        private const int C_CSV_INDEX_PartNumber = 0;
        private const int C_CSV_INDEX_Description = 1;
        private const int C_CSV_INDEX_Price = 2;
        private const int C_CSV_INDEX_DrivePartSupplied = 3;
        private const int C_CSV_INDEX_DrivePartsAllowed = 4;

        private const string C_FINISHTYPECODE_COLORBOND = "CB";
        private const string C_FINISHTYPECODE_ZINCALUME = "ZL";


        /// <summary>
        /// Imports pricing for roll-a-doors.
        /// </summary>
        /// <param name="rad"></param>
        /// <param name="radLysaghtPartName">Name of product in description field</param>
        /// <param name="radLysaghtPricingData">See inline comments for format. Columns should be: Key, Description, Price (Ex GST). Description should be in a format as follows: FRMADR SER1&lt;1200HX&lt;1250W CB</param>
        public void Import()
        {
            const int C_MINIMUM_WIDTH = 0;
            const int C_MINIMUM_HEIGHT = 0;

            // NOTE: Format of CSV data
            //       Key          Description	                    Price Ex GST
            //       680404121    FRMADR SER1<1200HX<1250W CB       367.98

            // STEP 2: Set working variables
            CMFEnvironment environment = this.Environment;
                MetalFinishType colorbondFinishType = environment.GetEntityAs<MetalFinishType>(MetalFinishType.ColorbondId);
                MetalFinishType zincAlumeFinishType = environment.GetEntityAs<MetalFinishType>(MetalFinishType.ZincAlumeId);

                List<LysaghtRADVariationData> radData = new List<LysaghtRADVariationData>(50);
            
                // Initialise collections of unique "maximum" values
                Dictionary<int, Range<int>> widths = new Dictionary<int, Range<int>>();
                Dictionary<int, Range<int>> heights = new Dictionary<int, Range<int>>();

            // STEP 3: Read CSV pricing data and generate variation data objects + identify all width and height "tiers"
                // 3a) Identify all variations in the source data, and populate lists of unique sizes
                    using (TextFieldParser parser = new TextFieldParser(this.VariationData.ToMemoryStreamUTF8()))
                    {
                        parser.SetDelimiters(new string[] { "," });
                        parser.HasFieldsEnclosedInQuotes = true;



                        while (!parser.EndOfData)
                        {
                            string[] fields = parser.ReadFields();

                            LysaghtRADVariationData radVariationData = new LysaghtRADVariationData(fields);
                            if (!radVariationData.IsValid)
                            {
                                continue;
                            }

                            // Build collection of unique max sizes
                            heights[radVariationData.MaxHeight] = new Range<int>(-1, radVariationData.MaxHeight);
                            widths[radVariationData.MaxWidth] = new Range<int>(-1, radVariationData.MaxWidth);

                            // Append data to variations collection
                            radData.Add(radVariationData);
                        }
                    }

                // 3b) Link max values to minimum values
                    FillRanges(widths, C_MINIMUM_WIDTH);
                    FillRanges(heights, C_MINIMUM_HEIGHT);
                
            
            // STEP 4: Add variations
            foreach (LysaghtRADVariationData variationData in radData)
            {
                // 4a) Get numeric ranges for width and height
                    Range<int> widthRange;
                    RadWidthCondition widthCondition = (widths.TryGetValue(variationData.MaxWidth, out widthRange))
                        ? new RadWidthCondition(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Condition = GetNumericRange(widthRange, C_MINIMUM_WIDTH),
                            }
                        : null;

                    Range<int> heightRange;
                    RadHeightCondition heightCondition = (heights.TryGetValue(variationData.MaxHeight, out heightRange))
                        ? new RadHeightCondition(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Condition = GetNumericRange(heightRange, C_MINIMUM_HEIGHT),
                        }
                        : null;

                // 4b) Detemine type of finish
                    MetalFinishType finish = null;
                    if (String.Equals(variationData.FinishCode, C_FINISHTYPECODE_COLORBOND, StringComparison.OrdinalIgnoreCase))
                    {
                        finish = colorbondFinishType;
                    }
                    else if (String.Equals(variationData.FinishCode, C_FINISHTYPECODE_ZINCALUME, StringComparison.OrdinalIgnoreCase))
                    {
                        finish = zincAlumeFinishType;
                    }
                    MetalFinishTypeCondition finishCondition = (finish != null)
                        ? new MetalFinishTypeCondition(environment)
                            {
                                InitialState = ObjectInitState.New,
                                Condition = finish
                        }
                        : null;

                // 4c) Get Drive part
                    RadDriveSupplierPart drivePartSupplied = (!String.IsNullOrEmpty(variationData.DrivePartNumberSupplied))
                        ? this.DrivePartsMap[variationData.DrivePartNumberSupplied]
                        : null;

                // 4d) Convert drive part list to array of parts
                    RadDriveSupplierPart[] drivePartsAllowed = GetRadDriveSupplierParts(variationData.DrivePartNumbersAllowed);



                // 4c) Initialise rad Variation
                    if (heightCondition == null)
                    {
                        throw new Exception(String.Format("Lysaght RAD variation {0} has no height condition", variationData.PartNumber));
                    }
                    if (widthCondition == null)
                    {
                        throw new Exception(String.Format("Lysaght RAD variation {0} has no width condition", variationData.PartNumber));
                    }
                    if (finishCondition == null)
                    {
                        throw new Exception(String.Format("Lysaght RAD variation {0} has no finish condition", variationData.PartNumber));
                    }


                    string partTitle = String.Format(
                        format: "{0}: up to {1}H x {2}W, {3}", 
                        args: new object[]
                        {
                            this.Rad.PartTitle,
                            heightRange.Maximum,
                            widthRange.Maximum,
                            finish.Title
                        }
                    );



                    var radVariation =
                        new RadSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,

                            UnitPrice = Convert.ToDouble(variationData.Price),

                            PartNumber = variationData.PartNumber,
                            PartTitle = partTitle,

                            ConditionsList = new Condition[]
                            {
                                widthCondition,
                                heightCondition,
                                finishCondition
                            },
                            DrivePartSupplied = drivePartSupplied,
                            DrivePartsSupportedList = drivePartsAllowed
                        };

                // 4d) Append variation to RAD
                    this.Rad.Variations.AppendValue(radVariation, PropertySetArgs.SystemSpecifiedValue);
            }
                


        }


        private RadDriveSupplierPart[] GetRadDriveSupplierParts(string[] partNumbers)
        {
            if (partNumbers == null || partNumbers.Length == 0)
                return null;

            List<RadDriveSupplierPart> result = new List<RadDriveSupplierPart>(partNumbers.Length);
            foreach (string partNumber in partNumbers)
            {
                RadDriveSupplierPart part = GetRadDriveSupplierPart(partNumber);
                if (part != null)
                    result.Add(part);
            }



            return result.Count > 0 ? result.ToArray() : null;
        }


        private RadDriveSupplierPart GetRadDriveSupplierPart(string partNumber)
        {
            if (string.IsNullOrEmpty(partNumber))
                return null;

            return this.DrivePartsMap[partNumber];
        }


        private NumericRange GetNumericRange(Range<int> range, double rangeMinValue)
        {
            double min = range.Minimum;
            double max = range.Maximum;

            ComparisonOperator lowerBoundOperator = (min == rangeMinValue || range.Minimum == -1)
                ? ComparisonOperator.GTE
                : ComparisonOperator.GT;

            return new NumericRange(lowerBoundOperator, min, ComparisonOperator.LTE, max);
        }


        private void FillRanges(Dictionary<int, Range<int>> ranges, int rangeMinValue)
        {
            List<int> MaxValuesSorted = new List<int>(ranges.Keys);
            MaxValuesSorted.Sort();


            int previousValue = rangeMinValue;
            foreach (int value in MaxValuesSorted)
            {
                ranges[value] = new Range<int>(previousValue, value);
                previousValue = value;
            }




            //foreach (int maxValue in ranges.Keys)
            //{
            //    int minValue = rangeMinValue;

            //    foreach (int value in MaxValuesSorted)
            //    {
            //        if (value >= maxValue)
            //        {
            //            break;
            //        }

            //        minValue = value;
            //    }

            //    ranges[maxValue] = new Range<int>(minValue, maxValue);
            //}
        }




        #endregion // Implementation



    }
}
