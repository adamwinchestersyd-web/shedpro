using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel
{



    public sealed class RADArgs : OpeningResizableArgs
    {
        #region Constant Declarations

        private const double C_WIDTH_INCREMENT = 5.0;
        private const double C_HEIGHT_INCREMENT = 10.0;

        #endregion // Constant Declarations


        #region Instance Members

        #region Field Declarations

        private IList<RadSupplierPart> _radDefinitionsAvailable;
        private RadSupplierPart _radDefinition;
        private bool _isWindlocked;
        private OpeningSide _driveSide;
        private Entity _driveType;
        private Entity _drivePreference;

        private RADCandidateCollection _radCandidates;
        private IRadPartVariation _radVariationEffective;

        #endregion // Field Declarations



        #region Constructors

        public RADArgs(Building building) 
            : base(building)
        {
        }

        #endregion // Constructors



        #region Public Properties


        
        public IRadPartVariation RadVariationEffective
        {
            get
            {
                if (this._radVariationEffective == null)
                {
                    var radDefinition = this.RadDefinitionEffective;
                    if (radDefinition != null)
                    {
                        this._radVariationEffective = radDefinition.GetRadSupplierPartVariation(
                            radDefinition.OpeningWidthToDoorWidth(this.Width),
                            radDefinition.OpeningHeightToDoorHeight(this.Height),
                            this.OpeningFinishEffective
                        );
                    }
                }

                return this._radVariationEffective;
            }
        }


        /// <summary>
        /// Gets the opening definition as a RAD definition. An error will be thrown if the 
        /// opening definition is not compatible with RAD definition
        /// </summary>
        public RadSupplierPart RadDefinitionEffective
        {
            get { return Converters.CastTo<RadSupplierPart>(this.OpeningDefinition); }
            //set { this._radDefinitionEffective = value; }
        }

        /// <summary>
        /// Returns the RAD definitions that could possibly be used for the opening. If 
        /// the user has specified a RAD definition then this will be limited to one 
        /// single definition.
        /// </summary>
        /// <returns></returns>
        public IList<RadSupplierPart> RadDefinitionEffectiveCandidates
        {
            get
            {
                return (this.RadDefinition != null)
                           ? new[] { this.RadDefinition }
                           : RAD.GetRadDefinitionsAvailable(this.Environment, this.IsWindlocked);
            }
        }


        /// <summary>
        /// User choice of door series. This may be Null if the user wishes to have 
        /// the RAD definition selected automatically
        /// </summary>
        public RadSupplierPart RadDefinition
        {
            get { return _radDefinition; }
            set
            {
                if (this._radDefinition == value)
                    return;

                this._radDefinition = value;

                this.InvalidateLayout();
            }
        }


        public bool IsWindlocked
        {
            get { return _isWindlocked; }
            set
            {
                if (this._isWindlocked == value)
                    return;

                this._isWindlocked = value;

                this.InvalidateLayout();
            }
        }


        public OpeningSide DriveSide
        {
            get { return _driveSide; }
            set
            {
                if (this._driveSide == value)
                    return;

                this._driveSide = value;

                this.InvalidateLayout();
            }
        }

        /// <summary>
        /// Gets or sets the actual drive type, or supplier drive part that 
        /// is used with the door.
        /// </summary>
        public Entity DriveType
        {
            get { return _driveType; }
            set
            {
                if (this._driveType == value)
                    return;

                this._driveType = value;

                this.InvalidateLayout();
            }
        }


        /// <summary>
        /// Gets or sets a preference for drive part/type. This can be either a SupplierPart or a 
        /// supplier-agnostic RADDrivePart.
        /// </summary>
        public Entity DrivePreference
        {
            get { return _drivePreference; }
            set
            {
                if (this._drivePreference == value)
                    return;

                this._drivePreference = value;

                this.InvalidateLayout();
            }
        }



        public RadDrivePart DrivePart 
        {
            get { return RadDrivePart.GetRadDrivePartFromDriveType(this.DriveType); } 
        }

        public RadDriveSupplierPart DriveSupplierPart
        {
            get
            {
                // TODO: Implement property to return variation effective
                return RadDriveSupplierPart.GetRadDriveSupplierPartFromDriveType(this.DriveType, this.RadDefinitionEffective, null);
            }
        }

        #endregion // Public Properties


        #region Implementation

        public override double? HCoordinate
        {
            get
            {
                return base.HCoordinate;
            }
            internal set
            {
                double? prevValue = this.HCoordinate;

                base.HCoordinate = value;

                if (value != prevValue)
                {
                    this.RefreshCandidatesHPosition();
                }
            }
        }

        public override double HCoordinateOffset
        {
            get
            {
                return base.HCoordinateOffset;
            }
            set
            {
                double? prevValue = this.HCoordinateOffset;

                base.HCoordinateOffset = value;

                if (value != prevValue)
                {
                    this.RefreshCandidatesHPosition();
                }
            }
        }


        protected override WallBoundsType DoGetOpeningBoundsConstraintWallBoundsType()
        {
            return WallBoundsType.RadAssembly;
        }


        protected override bool DoGetJambIsRequired(WallEnd end)
        {
            return RAD.GetJambIsRequired(this.Wall, this.GetEndAnchor(end), this.GetAdjacentOpening(end));
        }


        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected override double DoGetMaximumHeight()
        {
            // STEP 1: Init Vars
                double result = double.MinValue;

                RadSupplierPart radDefinitionLastCandidate = null;
                double radDefinitionLastCandidateMaxHeight = double.MinValue;
                double radDefinitionHeadClearanceMin = 0;

            // STEP 2: Find tallest possible door within space allowed
                var candidates = new RADCandidateCollection(this);
                candidates.SetCandidatesMaximumHeight(removeInvalidCandidates:true, removeNonOptimalCandidates:true);        // Set all candidates to use maximum height for their widths

                foreach (var candidate in candidates)
                {
                    radDefinitionLastCandidate = candidate.RadDefinition;
                    radDefinitionLastCandidateMaxHeight = candidate.Height;

                    if (candidate.Height < result)
                        continue;

                    if (!candidate.IsValid)
                        continue;

                    result = candidate.Height;
                    radDefinitionHeadClearanceMin = candidate.HeadClearanceMin;
                }

            // STEP 3: If we could not find a valid definition for the current 
            //         width, then use the tallest height found from a door series 
            //         that cannot accomodate our current width.
                if (result.IsEqualToModelDimension(double.MinValue) && radDefinitionLastCandidate != null)
                {
                    result = radDefinitionLastCandidateMaxHeight;
                }


            // STEP 4: Adjust height for constraint by wall
                if (this.HCoordinate.HasValue && !double.IsNaN(this.Width))
                {
                    // Determine range of heights of the top wall edge across the width of the door (i.e. wall heights directly over the door)
                        double end1 = this.HCoordinate.Value - (this.Width / 2.0);
                        double end2 = end1 + this.Width;

                        ModelSpan upperEdgeRange = this.OpeningBoundsConstraintWalls.GetYRangeBetween(end1, end2, WallSectionYPosition.Upper);

                        // If there is any sort of hiccup in the positioning of the door (e.g. it ends up outside of the 
                        // wall bounds - possibly due to shed resizing) then GetYRangeBetween will return a NaN result. 
                        // In this case we will ignore the wall constraint (and swap in double.MaxValue), thereby 
                        // falling back to the constraints of the door product itself.
                        double upperEdgeRangeMin = double.IsNaN(upperEdgeRange.Min) ? double.MaxValue : upperEdgeRange.Min;

                    // Take the most restrictive height (door product's constraints, or the space available within the wall) 
                    // to determine the highest possible door in the current position.
                        double maxHeightConstraint = Math.Min(upperEdgeRangeMin, this.OpeningBoundsConstraint.YMax) - this.Y;   // Subtract base height of

                    // Account for clearance
                    maxHeightConstraint -= radDefinitionHeadClearanceMin;

                    // Take the lowest of: the vertical space available to the top of the wall -or- the maximum height 
                    // allowed by the door product (stored previously in result)
                    result = Math.Min(maxHeightConstraint, result);
                }


            // RETURN: Tallest possible opening in the designated position, given 
            //         the current constraint on RAD series 
            return result;
        }
        protected override double DoGetMinimumHeight()
        {
            return RadSupplierPart.GetMinimumOpeningHeight(this.RadDefinitionEffectiveCandidates);
        }

        protected override double DoGetMaximumWidth()
        {
            // STEP 1: Init Vars
                double result = double.MinValue;

                RadSupplierPart radDefinitionLastCandidate = null;
                double radDefinitionLastCandidateMaxWidth = double.MinValue;

            // STEP 2: Find widest possible door within space allowed
                var candidates = new RADCandidateCollection(this);
                candidates.SetCandidatesMaximumWidth();        // Set all candidates to use maximum width for their widths
                candidates.SetCandidatesYPosition();        // Ensure that height is set according to these args

                foreach (var candidate in candidates)
                {
                    radDefinitionLastCandidate = candidate.RadDefinition;
                    radDefinitionLastCandidateMaxWidth = candidate.Width;

                    if (candidate.Width < result)
                        continue;

                    if (!candidate.IsValid)
                        continue;

                    result = candidate.Width;
                }

            // STEP 3: If we could not find a valid definition for the current 
            //         width, then use the tallest height found from a door series 
            //         that cannot accomodate our current width.
                if (result.IsEqualToModelDimension(double.MinValue) && radDefinitionLastCandidate != null)
                {
                    result = radDefinitionLastCandidateMaxWidth;
                }

            // RETURN: Widest possible opening in the designated position, given 
            //         the current constraint on RAD series 
            return result;
        }
        protected override double DoGetMinimumWidth()
        {
            return RadSupplierPart.GetMinimumOpeningWidth(this.RadDefinitionEffectiveCandidates);
        }



        protected override double DoGetMaximumOpeningDefinitionHeight()
        {
            return RadSupplierPart.GetMaximumOpeningHeight(this.RadDefinitionEffectiveCandidates);
        }
        protected override double DoGetMaximumOpeningDefinitionWidth()
        {
            return RadSupplierPart.GetMaximumOpeningWidth(this.RadDefinitionEffectiveCandidates);
        }

        protected override double DoGetMinimumOpeningDefinitionHeight()
        {
            return RadSupplierPart.GetMinimumOpeningHeight(this.RadDefinitionEffectiveCandidates);
        }
        protected override double DoGetMinimumOpeningDefinitionWidth()
        {
            return RadSupplierPart.GetMinimumOpeningWidth(this.RadDefinitionEffectiveCandidates);
        }


        private RADCandidateCollection EnsureRadCandidateCollection()
        {
            return this._radCandidates ?? (this._radCandidates = new RADCandidateCollection(this));
        }


        protected override bool DoRefreshWidth()
        {
            // STEP 1: Initialise working variables
                // 1a) RAD Candidates. This will be a collection of one item (if the user has manually 
                //     selected a RAD series), or a collection containing a number of alternative door series.
                bool isAutoRadDefinition = this.RadDefinition == null;
                RADCandidateCollection candidateRads = this.EnsureRadCandidateCollection();

            // STEP 2: Determine maximum size of opening that could be achieved with 
            //         each type of RAD
                // 2a) Determine widest door first
                    switch (this.WidthMode)
                    {
                        case OpeningSizeMode.ToFit:
                            // Initialise H position and Width to maximum + eliminate any door series that result in 
                            // notably narrower doors.
                            candidateRads.SetCandidatesMaximumWidth(removeInvalidCandidates: isAutoRadDefinition, removeNonOptimalCandidates:false);
                            break;

                        case OpeningSizeMode.SpecifiedSize:
                            //this.RefreshGroupPositions(); // This is now done by external code

                            // Initialise H position and Width to specified width for each candidate
                            candidateRads.SetCandidatesHPosition(removeInvalidCandidates: isAutoRadDefinition);
                            break;

                        default:
                            throw new InvalidOperationException(String.Format("Invalid WidthMode (\"{0}\") in OpeningRadCreatCommandArgs", this.WidthMode));
                    }

            // STEP 3: Determine most effective RAD candidate
                var candidate = GetRadCandidateEffective();
                if (candidate == null)
                {
                    return false;
                }

            // STEP 4: Apply properties from candidate
                this.DoSetRadCandidate(candidate, true, false);

            // RETURN: SUCCESS
            return true;
        }



        protected override bool DoRefreshHeight()
        {
            // STEP 1: Initialise working variables
                // 1a) RAD Candidates. This will be a collection of one item (if the user has manually 
                //     selected a RAD series), or a collection containing a number of alternative door series.
                bool isAutoRadDefinition = this.RadDefinition == null;
                if (this._radCandidates == null)
                {
                    this.DoRefreshWidth();
                }
                if (this._radCandidates == null)
                {
                    throw new InvalidOperationException("Unknown error populating RAD Candidates in OpeningRadCreatCommandArgs.DoRefreshHeight()");
                }


                foreach (RADCandidate radCandidate in this._radCandidates)
                {
                    radCandidate.SetHPosition(this.HCoordinate);
                }

            // STEP 2: Determine tallest door for width
                switch (this.HeightMode)
                {
                    case OpeningSizeMode.ToFit:
                        // Initialise Height to maximum + eliminate any door series that result in 
                        // notably shorter doors.
                        this._radCandidates.SetCandidatesMaximumHeight(removeInvalidCandidates: isAutoRadDefinition, removeNonOptimalCandidates:false);
                        break;

                    case OpeningSizeMode.BuildingDefault:
                        // Initialise Height to maximum within building default head height + eliminate 
                        // any door series that result in notably shorter doors.
                        this._radCandidates.SetCandidatesMaximumHeight(this.Building.RadDefaultHeight, removeInvalidCandidates: isAutoRadDefinition, removeNonOptimalCandidates:false);
                        break;

                    case OpeningSizeMode.SpecifiedSize:
                        // Initialise Height to specified height for each candidate
                        this._radCandidates.SetCandidatesYPosition(removeInvalidCandidates: isAutoRadDefinition);
                        break;

                    default:
                        throw new InvalidOperationException(String.Format("Invalid WidthMode (\"{0}\") in OpeningRadCreatCommandArgs", this.WidthMode));
                }

            // STEP 3: Remove non-optimal RAD candidates (now that maximum width and height have been established)
                double optimimumWidthTolerance = this.WidthMode == OpeningSizeMode.SpecifiedSize ? double.NaN : 10.0;
                double optimimumHeightTolerance = this.HeightMode == OpeningSizeMode.SpecifiedSize ? double.NaN : 10.0;
                this._radCandidates.FilterCandidates(optimimumWidthTolerance, optimimumHeightTolerance);

            // STEP 4: Determine most effective RAD candidate
                var candidate = GetRadCandidateEffective();
                if (candidate == null)
                {
                    return false;
                }

            // STEP 4: Apply properties from candidate
                this.DoSetRadCandidate(candidate, true, true);

            // RETURN: SUCCESS
            return true;
        }


        public override void FillOpening(Opening target)
        {
            // STEP 1: Set basic properties
                base.FillOpening(target);

            // STEP 2: Set resizable-specific properties
                RAD targetNative = Converters.CastTo<RAD>(target);

                targetNative.RadDefinition = this.RadDefinition;

                targetNative.DriveType = this.DriveType;
                targetNative.DriveSide = this.DriveSide;
                targetNative.DrivePreference = this.DrivePreference;

                targetNative.IsWindlocked = this.IsWindlocked;
        }

        /// <summary>
        /// Applies the Rad Candidate
        /// </summary>
        /// <param name="candidate"></param>
        /// <param name="setWidthProperties"> </param>
        /// <param name="setHeightProperties"> </param>
        private void DoSetRadCandidate(RADCandidate candidate, bool setWidthProperties, bool setHeightProperties)
        {
            // STEP 1: Populate Definition
                RadSupplierPart radDefinitionResult = candidate.RadDefinition;
                this.OpeningDefinition = radDefinitionResult;
                
            // STEP 2: Populate Horizontal properties
                if (setWidthProperties)
                {
                    this.Width = candidate.Width;
                    this.End1JambMaterial = candidate.End1JambMaterial;
                    this.End2JambMaterial = candidate.End2JambMaterial;
                    this.DriveType = candidate.DriveType;
                    this.HCoordinateOffset = candidate.HCoordinateOffset;
                    this.HCoordinate = candidate.HCoordinate;

                    // 6a) Round width to nearest increment if the door is *NOT* a candidate for 
                    //     jambless construction (in which case we want to maximise the width of 
                    //     the door precisely to eliminate the jamb)

                    if (this.End1JambIsRequired || this.End2JambIsRequired)
                    {
                        this.Width = Math.Truncate(this.Width / C_WIDTH_INCREMENT) * C_WIDTH_INCREMENT;
                    }

                    this.Width = this.Width.ConstrainTo(radDefinitionResult.OpeningWidthMin, radDefinitionResult.OpeningWidthMax);
                }

            // STEP 3: Populate Vertical Properties
                if (setHeightProperties)
                {
                    this.Height = candidate.Height;

                    // 6b) Round height to nearest increment
                    this.Height = Math.Truncate(this.Height / C_HEIGHT_INCREMENT) * C_HEIGHT_INCREMENT;

                    this.Height = this.Height.ConstrainTo(radDefinitionResult.OpeningHeightMin, radDefinitionResult.OpeningHeightMax);
                }

        }

        #endregion // Implementation


        #region Private Methods

        private void RefreshCandidatesHPosition()
        {
            if (this._radCandidates == null)
                return;

            foreach (var candidate in this._radCandidates)
            {
                candidate.SetHPosition(this.HCoordinate);
            }
        }

        private RADCandidate GetRadCandidateEffective()
        {
            // STEP 1: Check State
                if (this._radCandidates == null)
                {
                    throw new InvalidOperationException("Cannot get Effective RAD Candidate. RAD Candidates collection not initialised!");
                }

            // STEP 2: Make final door selection. If multiple door series will satisfy size 
            //         criteria, then choose the cheapest
                RADCandidate result = null;
                if (this._radCandidates.Count > 1)
                {
                    // OPTION 3a: Choose cheapest door
                    var cheapestRadDefinition = RAD.GetRadDefinitionOptimum(this._radCandidates);
                    if (cheapestRadDefinition != null)
                    {
                        result = this._radCandidates[cheapestRadDefinition.Id];
                    }
                }
                else if (this._radCandidates.Count == 1)
                {
                    // OPTION 3b: Select only match
                    result = this._radCandidates[0];
                }

            // RETURN: Effective RAD Candidate (or null if no rad candidates match)
            return result;
        }

        #endregion // Private Methods

        #endregion // Instance Members


        #region DISCARDS
        //public override bool DoRefreshDimensions()
        //{


        //    // STEP 1: Initialise working variables
        //        // 1a) RAD Candidates. This will be a collection of one item (if the user has manually 
        //        //     selected a RAD series), or a collection containing a number of alternative door series.
        //        bool isAutoRadDefinition = this.RadDefinition == null;
        //        RadCandidateCollection candidateRads = new RadCandidateCollection(this);

        //    // STEP 2: Determine maximum size of opening that could be achieved with 
        //    //         each type of RAD
        //        // 2a) Determine widest door first
        //            switch (this.WidthMode)
        //            {
        //                case OpeningSizeMode.ToFit:
        //                    // Initialise H position and Width to maximum + eliminate any door series that result in 
        //                    // notably narrower doors.
        //                    candidateRads.SetCandidatesMaximumWidth(removeInvalidCandidates: isAutoRadDefinition);
        //                    break;

        //                case OpeningSizeMode.SpecifiedSize:
        //                    this.RefreshGroupPositions();

        //                    // Initialise H position and Width to specified width for each candidate
        //                    candidateRads.SetCandidatesHPosition(removeInvalidCandidates: isAutoRadDefinition);
        //                    break;

        //                default:
        //                    throw new InvalidOperationException(String.Format("Invalid WidthMode (\"{0}\") in OpeningRadCreatCommandArgs", this.WidthMode));
        //            }
            
        //        // 2b) Determine tallest door for width
        //            switch (this.HeightMode)
        //            {
        //                case OpeningSizeMode.ToFit:
        //                    // Initialise Height to maximum + eliminate any door series that result in 
        //                    // notably shorter doors.
        //                    candidateRads.SetCandidatesMaximumHeight(removeInvalidCandidates: isAutoRadDefinition);
        //                    break;

        //                case OpeningSizeMode.BuildingDefault:
        //                    // Initialise Height to maximum within building default head height + eliminate 
        //                    // any door series that result in notably shorter doors.
        //                    candidateRads.SetCandidatesMaximumHeight(this.Building.RadDefaultHeight, removeInvalidCandidates: isAutoRadDefinition);
        //                    break;

        //                case OpeningSizeMode.SpecifiedSize:
        //                    // Initialise Height to specified height for each candidate
        //                    candidateRads.SetCandidatesYPosition(removeInvalidCandidates: isAutoRadDefinition);
        //                    break;

        //                default:
        //                    throw new InvalidOperationException(String.Format("Invalid WidthMode (\"{0}\") in OpeningRadCreatCommandArgs", this.WidthMode));
        //            }

        //    // STEP 3: Make final door selection. If multiple door series will satisfy size 
        //    //         criteria, then choose the cheapest
        //        RadCandidate radCandidateResult = null;
        //        if (candidateRads.Count > 1)
        //        {
        //            // OPTION 3a: Choose cheapest door
        //            var cheapestRadDefinition = RAD.GetRadDefinition(candidateRads);
        //            if (cheapestRadDefinition != null)
        //            {
        //                radCandidateResult = candidateRads[cheapestRadDefinition.Id];
        //            }
        //        }
        //        else if (candidateRads.Count == 1)
        //        {
        //            // OPTION 3b: Select only match
        //            radCandidateResult = candidateRads[0];
        //        }

        //    // STEP 4: ABORT if we could find no matching doors
        //        if (radCandidateResult == null)
        //        {
        //            // RETURN: FAILURE (No door will fit the space!)
        //            return false;
        //        }

        //    // STEP 5: Populate Args
        //        RadSupplierPart radDefinitionResult = radCandidateResult.RadDefinition;
        //        this.OpeningDefinition = radDefinitionResult;
        //        this.Width = radCandidateResult.ArgsWidth;
        //        this.Height = radCandidateResult.ArgsHeight;

        //    // STEP 6: Clean up width / height
        //        // 6a) Round width to nearest increment if the door is *NOT* a candidate for 
        //        //     jambless construction (in which case we want to maximise the width of 
        //        //     the door precisely to eliminate the jamb)
        //            bool end1JambRequired = RAD.GetJambIsRequired(this.Wall, Opening.GetEndAnchor(this, WallEnd.End1), this.PreviousOpening);
        //            bool end2JambRequired = RAD.GetJambIsRequired(this.Wall, Opening.GetEndAnchor(this, WallEnd.End2), this.NextOpening);
        //            if (end1JambRequired || end2JambRequired)
        //            {
        //                this.Width = Math.Truncate(this.Width / C_WIDTH_INCREMENT) * C_WIDTH_INCREMENT;
        //            }

        //        // 6b) Round height to nearest increment
        //            this.Height = Math.Truncate(this.Height / C_HEIGHT_INCREMENT) * C_HEIGHT_INCREMENT;

        //    // STEP 7: Ensure newly truncated values fit within hard constraints
        //        this.Width = this.Width.ConstrainTo(radDefinitionResult.OpeningWidthMin, radDefinitionResult.OpeningWidthMax);
        //        this.Height = this.Height.ConstrainTo(radDefinitionResult.OpeningHeightMin, radDefinitionResult.OpeningHeightMax);

        //    // RETURN: SUCCESS (found a door to fit)
        //    return true;
        //}





//        public override bool DoRefreshDimensions()
//        {
//            const double C_WIDTH_INCREMENT = 5.0;
//            const double C_HEIGHT_INCREMENT = 10.0;

//            // STEP 1: Initialise working variables
//                RadSupplierPart radDefinitionResult = null;

//            // STEP 2: Determine maximum size of opening that could be achieved with 
//            //         each type of RAD
//                bool isBestFitWidth = (this.WidthMode == OpeningDimensionMode.ToFit);
//                double openingWidthResult = (isBestFitWidth) ? 0.0 : this.Width;

//                double openingHeightResult = 0.0;
//                bool isBestFitHeight = true;
//                switch (this.HeightMode)
//                {
//                    case OpeningDimensionMode.BuildingDefault:
//                        isBestFitHeight = false;
//                        openingHeightResult = this.Building.RadDefaultHeight;
//                        this.Height = openingHeightResult;
//                        break;

//                    case OpeningDimensionMode.SpecifiedSize:
//                        isBestFitHeight = false;
//                        openingHeightResult = this.Height;
//                        break;
//                }


//            // Limit RADs to be inspected to either: a single RAD definition, or all available 
//            // RAD definitions (if we have been told to "select automatically")
//                bool isAutoRadDefinition = (this.RadDefinition == null);
//                IEnumerable<RadSupplierPart> radDefinitions = (isAutoRadDefinition)
//                                                                  ? this.RadDefinitionsAvailable
//                                                                  : new[] { this.RadDefinition };

//                List<RadSupplierPart> candidateRads;


//            // STEP 3: Calculate optimum width/height and RAD definition (door series)
//                if (isAutoRadDefinition || isBestFitHeight || isBestFitWidth)
//                {
//                    candidateRads = new List<RadSupplierPart>();

//                    foreach (var radDefinition in radDefinitions)
//                    {
//                        double openingWidth = openingWidthResult;
//                        double openingHeight = openingHeightResult;

//                        if (isBestFitHeight && isBestFitWidth)
//                        {
//                            if (!radDefinition.GetBestFitOpeningSize(this, out openingWidth, out openingHeight))
//                            {
//                                // The door will not fit into the available space
//                                continue;
//                            }                            
//                        }
//                        else if (isBestFitHeight)
//                        {
//                            double end1H = this.HCoordinateEffective - (openingWidth / 2.0);
//                            double end2H = this.HCoordinateEffective + (openingWidth / 2.0);
//                            openingHeight = radDefinition.GetMaximumHeight(this, end1H, end2H);
//                        }
//                        else if (isBestFitWidth)
//                        {
//                            openingWidth = radDefinition.GetMaximumWidth(this);
//                        }

//                        // Determine whether this RAD definition yields the largest size door, or an equal-largest size door 
//                        // with rad definitions investigated so far.
//                        if (
//                            openingWidth.IsGreaterThan(openingWidthResult, toleranceMode: ToleranceMode.Exclusive)
//                            || (openingHeight.IsGreaterThan(openingHeightResult, 100.0, ToleranceMode.Exclusive) && openingWidth > openingWidthResult - 100.0)
//                            || (openingWidth * openingHeight).IsGreaterThan((openingWidthResult * openingHeightResult), tolerance: 1000.0, toleranceMode: ToleranceMode.Exclusive))
//                        {
//                            // This RAD definition gives the widest door, or a door that is notably taller 
//                            // and not significantly narrower, or a door with a significantly larger area. 
//                            // This is the BEST fit door - remove all others

//                            openingWidthResult = openingWidth;
//                            openingHeightResult = openingHeight;
//                            candidateRads.Clear();
//                            candidateRads.Add(radDefinition);
//                        }
//                        else if (openingHeight.IsEQ(openingHeightResult, 10.0) && openingWidth.IsEqualToCoordinatesEQ(openingWidthResult, 10.0))
//                        {
//                            // This RAD definition gives an opening of (near enough) equal size to the current best fit door
//                            candidateRads.Add(radDefinition);
//                        }
//                    }
//                } 
//                else
//                {
//                    candidateRads = new List<RadSupplierPart>(radDefinitions);
//                }
                

//            // STEP 2: For the maximum size RAD, determine the cheapest
//                if (candidateRads.Count > 1)
//                {
//                    MetalFinish finish = this.OpeningFinish ?? this.Environment.Building.OpeningFinishEffective;
//                    radDefinitionResult = RAD.GetRadDefinition(candidateRads, openingWidthResult, openingHeightResult, finish, this.IsWindlocked);
//                }
//                else if (candidateRads.Count == 1)
//                {
//                    radDefinitionResult = candidateRads[0];
//                }

//                if (radDefinitionResult == null)
//                {
//                    // RETURN: FAILURE (No door will fit the space!)
//                    return false;
//                }

//            // STEP 3: Populate Args
//                this.OpeningDefinition = radDefinitionResult;
//                this.Width = openingWidthResult;
//                this.Height = openingHeightResult;

//            // STEP 4: Clean up width / height
//                // 4a) Round width to nearest increment if the door is *NOT* a candidate for 
//                //     jambless construction (in which case we want to maximise the width of 
//                //     the door precisely to eliminate the jamb)
//                    bool end1JambRequired = RAD.GetJambIsRequired(this.Wall, this.GetEndAnchor(WallEnd.End1), this.PreviousOpening);
//                    bool end2JambRequired = RAD.GetJambIsRequired(this.Wall, this.GetEndAnchor(WallEnd.End2), this.NextOpening);
//                    if (end1JambRequired || end2JambRequired)
//                    {
//                        this.Width = Math.Truncate(this.Width / C_WIDTH_INCREMENT) * C_WIDTH_INCREMENT;
//                    }

//                // 4b) Round height to nearest increment
//                    this.Height = Math.Truncate(this.Height / C_HEIGHT_INCREMENT) * C_HEIGHT_INCREMENT;

//            // RETURN: SUCCESS (found a door to fit)
//            return true;
//        }

        #endregion // DISCARDS
    }
}
