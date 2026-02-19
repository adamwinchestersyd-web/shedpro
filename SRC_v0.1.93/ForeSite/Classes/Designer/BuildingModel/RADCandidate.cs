using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;

namespace ForeSite.Designer.BuildingModel
{
    public sealed class RADCandidate : IOpeningArgs
    {
        #region Static Helper Methods

        //public static RadCandidate GetMaximumWidthCandidate(OpeningRadCreateCommandArgs args, IEnumerable<RadSupplierPart> allowableRadDefinitions, out RadCandidateCollection candidates, double optimumWidthTolerance = 10.0)
        //{
        //    // STEP 1: Validate arguments / init working values
        //        if (args == null)
        //            throw new ArgumentNullException("args");

        //        if (allowableRadDefinitions == null)
        //            throw new ArgumentNullException("allowableRadDefinitions");

        //    // STEP 2: Prepare result collection
        //        candidates = new RadCandidateCollection(args, allowableRadDefinitions);

        //    // STEP 3: Calculate maxium width for each candidate and remove any that do 
        //    //         not fall within range of the maximum width achievable.
        //        var result = candidates.SetCandidatesMaximumWidth(optimumWidthTolerance);

        //    // RETURN: The widest possible RAD
        //    return result;
        //}

        #endregion // Static Helper Methods





        #region Instance Members


        #region Fields

        private RADArgs _args;
        private RadSupplierPart _radDefinition;
        private IRadPartVariation _radVariation;

        private RadDriveSupplierPart _driveSupplierPart;
        private bool _driveTypePreferenceIsValid;

        private double _width;
        private double _height;

        #endregion // Fields



        #region Constructors

        public RADCandidate(RADArgs args, RadSupplierPart radDefinition)
        {
            this.RadDefinition = radDefinition;
            this.Args = args;
            //this.MinimumHeight = double.NaN;
            //this.MinimumWidth = double.NaN;
            //this.MaximumHeight = double.NaN;
            //this.MaximumWidth = double.NaN;

            

            this.HeadClearanceMin = double.NaN;
            this.End1ClearanceMin = double.NaN;
            this.End2ClearanceMin = double.NaN;

            this.Width = double.NaN;
            this.Height = double.NaN;

            this.HCoordinateOffset = double.NaN;
            this.HCoordinate = double.NaN;
            this.Y = double.NaN;
            this.YMode = args.YMode;
        }

        #endregion // Constructors


        #region Public Properties

        public bool IsValid
        {
            get
            {
                // STEP 1: Ensure that candidate is fully initialised
                    if (double.IsNaN(this.Width))
                    {
                        this.SetHPosition();
                    }

                    if (double.IsNaN(this.Height))
                    {
                        this.SetYPosition();
                    }

                // STEP 2: Ensure that width and height both satisfy min/max opening size constraints on rad definition
                    var radDefinition = this.RadDefinition;
                    if (!radDefinition.OpeningHeightConstraint.Contains(this.Height))
                        return false;

                    if (!radDefinition.OpeningWidthConstraint.Contains(this.Width))
                        return false;    
                
                // RETURN: Is Valid
                return true;
            }
        }


        public RadSupplierPart RadDefinition
        {
            get { return _radDefinition; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "RadCandidate.RadDefinition must not be null!");

                if (value == _radDefinition)
                    return;

                _radDefinition = value;

                this.InvalidateCachedData();
            }
        }


        public IRadPartVariation RadVariation
        {
            get
            {
                if (this._radVariation == null)
                {
                    RadSupplierPart radDefinition = this.RadDefinition;
                    if (radDefinition != null)
                    {
                        this._radVariation = radDefinition.GetRadSupplierPartVariation(
                            radDefinition.OpeningWidthToDoorWidth(this.Width),
                            radDefinition.OpeningHeightToDoorHeight(this.Height),
                            this.Args.OpeningFinishEffective
                        );
                    }
                }

                return this._radVariation;
            }
        }

        public Entity DriveType
        {
            get 
            {
                return (this.DriveSupplierPart != null) 
                    ? (Entity)this.DriveSupplierPart 
                    : (Entity)this.DrivePart; 
            }
        }


        public Entity DriveTypePreference
        {
            get { return this.Args.DrivePreference; }
        }




        /// <summary>
        /// Gets the supplier-specific drive type used with this door, based on the active 
        /// RAD variation and the [optional] user preference for a style of drive.
        /// </summary>
        public RadDriveSupplierPart DriveSupplierPart
        {
            get
            {
                if (this._driveSupplierPart == null)
                {
                    this._driveSupplierPart = RadDriveSupplierPart.GetDriveSupplierPartEffective(this.DriveTypePreference, this.RadDefinition, this.RadVariation);
                }

                return this._driveSupplierPart;
            }
        }

        public RadDrivePart DrivePart
        {
            get
            {
                RadDriveSupplierPart driveSupplierPart = this.DriveSupplierPart;
                if (driveSupplierPart != null) 
                    return driveSupplierPart.Part as RadDrivePart;

                var environment = this.Wall.Environment;
                if (environment != null)
                    return environment.GetEntityAs<RadDrivePart>(RadDrivePart.NoDriveId);

                return null;
            }
        }






        public void InvalidateCachedData()
        {
            this._radVariation = null;
            this._driveSupplierPart = null;
        }


        /// <summary>
        /// Optional: Link to args used to populate constraints
        /// </summary>
        public RADArgs Args
        {
            get { return _args; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "RadCandidate.Args must not be null!");
                _args = value;
            }
        }

        //public double MinimumWidth { get; set; }
        //public double MaximumWidth { get; set; }

        //public double MinimumHeight { get; set; }
        //public double MaximumHeight { get; set; }

        public int GetEndAnchorLinksCount(WallEnd end)
        {
            return this.Args.GetEndAnchorLinksCount(end);
        }

        public AnchorLinkArgs GetEndAnchorLinkArgs(WallEnd end, int index = 0)
        {
            return this.Args.GetEndAnchorLinkArgs(end, index);
        }
        public void SetEndAnchorLinkArgs(WallEnd end, AnchorLinkArgs link, int index = 0)
        {
            this.Args.SetEndAnchorLinkArgs(end, link, index);
        }


        public Wall Wall
        {
            get { return this.Args.Wall; }
            set { this.Args.Wall = value; }
        }

        public ModelAxis Axis
        {
            get { return this.Wall.Axis; }
        }

        

        /// <summary>
        /// Width of proposed opening achievable with this type of door
        /// </summary>
        public double Width
        {
            get { return _width; }
            set
            {
                if (_width == value)
                    return;

                _width = value;

                this.InvalidateCachedData();
            }
        }



        public OpeningPositionMode HCoordinateMode
        {
            get { return this.Args.HCoordinateMode; }
        }

        public double HCoordinate { get; set; }
        public double HCoordinateOffset { get; set; }

        public double HCoordinateEffective
        {
            get
            {
                return !double.IsNaN(this.HCoordinate)
                    ? this.HCoordinate + this.HOffsetEffective 
                    : double.NaN;
            }
            set
            {
                this.HCoordinate = value - this.HOffsetEffective;
            }
        }

        public OpeningPositionMode YMode { get; set; }

        private double HOffsetEffective
        {
            get { return !double.IsNaN(this.HCoordinateOffset) ? this.HCoordinateOffset : 0.0; }
        }

        /// <summary>
        /// Width of proposed opening achievable with this type of door
        /// </summary>
        public double Height
        {
            get { return _height; }
            set
            {
                if (_height == value)
                    return;

                _height = value;

                this.InvalidateCachedData();
            }
        }

        public double Y { get; set; }

        public double End1HCoordinate
        {
            get { return Opening.GetEnd1HCoordinate(this.HCoordinateEffective, this.Width); }
        }
        public double End2HCoordinate
        {
            get { return Opening.GetEnd2HCoordinate(this.HCoordinateEffective, this.Width); }
        }

        public double GetEndHCoordinate(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.End1HCoordinate;

                case WallEnd.End2:
                    return this.End2HCoordinate;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }


        public bool End1JambIsRequired
        {
            get { return this.Args.End1JambIsRequired; }
        }

        LinearMetal IOpeningArgs.End1JambMaterial
        {
            get { return this.End1JambMaterial; }
            set { this.End1JambMaterial = value as ZSectionSteel; }
        }

        public ZSectionSteel End1JambMaterial { get; set; }


        public bool End2JambIsRequired
        {
            get { return this.Args.End2JambIsRequired; }
        }

        LinearMetal IOpeningArgs.End2JambMaterial
        {
            get { return this.End2JambMaterial; }
            set { this.End2JambMaterial = value as ZSectionSteel; }
        }

        public ZSectionSteel End2JambMaterial { get; set; }

        public double End1ClearanceMin { get; set; }
        public double End2ClearanceMin { get; set; }
        public double HeadClearanceMin { get; set; }

        #endregion // Public Properties


        #region Public Methods


        public void SetHPosition(double? hCoordinate = null)
        {
            var args = this.Args;
            switch (args.WidthMode)
            {
                case OpeningSizeMode.SpecifiedSize:
                    if (this.HCoordinate != hCoordinate || this.Width != args.Width)
                    {
                        this.DoSetHArgs(hCoordinate, args.Width);
                    }
                    break;

                default:
                    if (this.HCoordinate != hCoordinate)
                    {
                        this.DoSetHArgs(hCoordinate, null);    
                    }
                    break;
            }
        }

        /// <summary>
        /// Sets this candidate to represent the maximum width door achievable 
        /// with the specified RAD definition
        /// </summary>
        /// <returns></returns>
        public void SetMaximumWidth()
        {
            this.DoSetHArgs(null, null);
        }

        private const double C_TOLERANCE_JAMBLESS_DISTANCE = 6.0;


        private ModelVerticalRect GetOpeningBoundsAvailableConstrained(ModelVerticalRect openingBoundsAvailable, double end1SideClearanceRequired, double end2SideClearanceRequired)
        {
            return new ModelVerticalRect(
                openingBoundsAvailable.HMin + end1SideClearanceRequired,
                openingBoundsAvailable.HMax - end2SideClearanceRequired,
                openingBoundsAvailable.YMin,
                openingBoundsAvailable.YMax,
                //Math.Max(openingBoundsAvailable.YMin, args.Y),
                //Math.Min(openingBoundsAvailable.YMax, args.Y + this.OpeningHeightMax),
                openingBoundsAvailable.HAxis
            );
        }

        private void DoSetHArgs(double? hCoordinate, double? width)
        {
            // STEP 1: Get working parameters
                RADArgs args = this.Args;
                RadSupplierPart radDefinition = this.RadDefinition;
                //WallSectionCollection wallBounds = args.OpeningBoundsConstraintWalls;
                ModelVerticalRect openingBoundsAvailable = args.OpeningBoundsConstraint;

            // STEP 2: Determine whether door can fill maximum available width
                var driveSupplierPart = this.DriveSupplierPart;

                var end1JambPart = RAD.GetJambPart(radDefinition, args.Wall, WallEnd.End1, args.DriveSide, driveSupplierPart);
                var end2JambPart = RAD.GetJambPart(radDefinition, args.Wall, WallEnd.End2, args.DriveSide, driveSupplierPart);

                double end1SideClearanceRequired = this.End1JambIsRequired ? OpeningResizable.GetJambHSize(end1JambPart) : 0.0;
                double end2SideClearanceRequired = this.End2JambIsRequired ? OpeningResizable.GetJambHSize(end2JambPart) : 0.0;      


                //double end1SideClearanceRequired = radDefinition.GetSideClearance(args.Wall, WallEnd.End1, args.DriveSide, driveSupplierPart, this.End1JambRequired);
                //double end2SideClearanceRequired = radDefinition.GetSideClearance(args.Wall, WallEnd.End2, args.DriveSide, driveSupplierPart, this.End2JambRequired);

            // STEP 3: Determine position of door
                // TODO: Refactor and call on a standard/shared positioning algorythm to determine the location of the door - taking into account locked offsets in args
                double resultWidth;
                double resultH;

                if (width == null)
                {
                    // OPTION 3a: Automatic Width
                        ModelVerticalRect openingBoundsConstrained = GetOpeningBoundsAvailableConstrained(openingBoundsAvailable, end1SideClearanceRequired, end2SideClearanceRequired);

                        if (hCoordinate == null)
                        {
                            resultWidth = Math.Min(radDefinition.OpeningWidthMax, openingBoundsConstrained.Width);
                            resultH = ((openingBoundsConstrained.HMin + openingBoundsConstrained.HMax) / 2.0);                            
                        }
                        else
                        {
                            // TODO: This is always centering doors - even when doors should be offset for maximum width
                            resultH = hCoordinate.Value;
                            double halfWidth1 = resultH - openingBoundsConstrained.HMin;
                            double halfWidth2 = openingBoundsConstrained.HMax - resultH;

                            resultWidth = Math.Min(halfWidth1 * 2.0, halfWidth2 * 2.0);
                            resultWidth = Math.Min(radDefinition.OpeningWidthMax, resultWidth);
                        }
                }
                else
                {
                    // OPTION 3b: Specified Width
                    resultWidth = width.Value;
                    resultH = (hCoordinate != null) 
                        ? hCoordinate.Value
                        : ((openingBoundsAvailable.HMin + openingBoundsAvailable.HMax) / 2.0);
                }

            // STEP 4: Determine required jamb sizes
                // 4a) Determine whether jambs are needed at either end
                    bool end1JambFitted = this.End1JambIsRequired 
                        || (resultH - (resultWidth / 2.0)) > (openingBoundsAvailable.HMin + C_TOLERANCE_JAMBLESS_DISTANCE);

                    bool end2JambFitted = this.End2JambIsRequired 
                        || (resultH + (resultWidth / 2.0) < (openingBoundsAvailable.HMax - C_TOLERANCE_JAMBLESS_DISTANCE));

                // 4b) Determine adjustment to position of door to center on framing bounds
                    this.End1JambMaterial = end1JambFitted ? RAD.GetJambPart(radDefinition, args.Wall, WallEnd.End1, args.DriveSide, driveSupplierPart) : null;
                    end1SideClearanceRequired = OpeningResizable.GetJambHSize(this.End1JambMaterial);

                    this.End2JambMaterial = end2JambFitted ? RAD.GetJambPart(radDefinition, args.Wall, WallEnd.End2, args.DriveSide, driveSupplierPart) : null;
                    end2SideClearanceRequired = OpeningResizable.GetJambHSize(this.End2JambMaterial);

                    //double hOffset = (end1SideClearance - end2SideClearance) / 2.0;


            // STEP 5: Reduce width if jambs were required due to door bounds not coming close enough to support mullion
                    if (width == null)
                    {
                        // Recalculate available bounds, with constraint. If maximum width does not allow for 
                        // jambless contruction then space will be reserved for jambs and width will be reduced
                        ModelVerticalRect openingBoundsConstrained = GetOpeningBoundsAvailableConstrained(openingBoundsAvailable, end1SideClearanceRequired, end2SideClearanceRequired);
                        resultWidth = Math.Min(resultWidth, openingBoundsConstrained.Width);
                    }


            // STEP 6: Apply resulting position
                //end1HCoordinate = ((openingBoundsConstrained.HMin + openingBoundsConstrained.HMax) / 2.0) - (resultWidth / 2.0) + hOffset;
                //end2HCoordinate = ((openingBoundsConstrained.HMin + openingBoundsConstrained.HMax) / 2.0) + (resultWidth / 2.0) + hOffset;
                this.End1ClearanceMin = end1SideClearanceRequired;
                this.End2ClearanceMin = end2SideClearanceRequired;

                this.Width = resultWidth;
                this.HCoordinate = resultH;
                //this.HCoordinateOffset = hOffset;     // No longer calculated here
                this.HCoordinateOffset = 0.0;     // Not sure if this should be un-commented
        }


        public bool End1JambFitted
        {
            get { return GetEndJambFitted(WallEnd.End1, this.Width); }
        }
        public bool End2JambFitted
        {
            get { return GetEndJambFitted(WallEnd.End2, this.Width); }
        }

        public bool GetEndJambFitted(WallEnd end, double finalWidth)
        {
            if (this.Args == null)
                return true;

            if (this.GetEndJambRequired(end))
                return true;

            double endHCoordinate = Opening.GetEndHCoordinate(this.HCoordinateEffective, finalWidth, end);

            // If end coordinate is further inside the opening constraint than the tolerance then a jamb will be required
            return this.Args.OpeningBoundsConstraint.ContainsHCoordinate(endHCoordinate, C_TOLERANCE_JAMBLESS_DISTANCE);
        }
        public bool GetEndJambRequired(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.End1JambIsRequired;

                case WallEnd.End2:
                    return this.End2JambIsRequired;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }





        public void SetYPosition()
        {
            var args = this.Args;
            switch (args.HeightMode)
            {
                case OpeningSizeMode.SpecifiedSize:
                    this.Y = args.Y;
                    this.Height = args.Height;
                    break;

                case OpeningSizeMode.ToFit:
                    this.SetMaximumHeight(null);
                    break;

                case OpeningSizeMode.BuildingDefault:
                    this.SetMaximumHeight(this.Args.Building.RadDefaultHeight);
                    break;
            }
        }


        /// <summary>
        /// Returns the maximum opening height possible (using this door series) in 
        /// the specified space
        /// </summary>
        /// <param name="maximumHeadHeightConstraint">(optional) If specified, the height set for the door candidate will be limited to the 
        /// specified amount. Note this is door height (not head height)</param>
        /// <returns></returns>
        public void SetMaximumHeight(double? maximumHeadHeightConstraint = null)
        {
            // STEP 1: Get working parameters
                // 1a) Basic arguments
                    RADArgs args = this.Args;
                    RadSupplierPart radDefinition = this.RadDefinition;

                // 1b) Building model
                    WallSectionCollection wallBounds = args.OpeningBoundsConstraintWalls;
                    ModelVerticalRect openingBoundsConstraint = args.OpeningBoundsConstraint;

                // 1c) Ensure that horizontal position is established
                    if ((double.IsNaN(this.End1HCoordinate) || double.IsNaN(this.End2HCoordinate)))
                    {
                        this.SetHPosition();
                    }

                // 1d) Get horizontal bounds of door opening
                    double end1HCoordinate = this.End1HCoordinate;
                    double end2HCoordinate = this.End2HCoordinate;
                    if (double.IsNaN(end1HCoordinate) || double.IsNaN(end2HCoordinate))
                    {
                        throw new InvalidOperationException("Cannot call RadCandidate.SetMaximumHeight until Horizontal Position and Width are determined. Set these properties explicitly, or call SetMaximumWidth() first");
                    }

            // STEP 2: Determine height available between end1 & end2
                // 2a) Determine lowest point in upper edge of wall between door horizontal bounds
                    var upperEdgeRange = wallBounds.GetYRangeBetween(end1HCoordinate, end2HCoordinate, WallSectionYPosition.Upper);

                // 2b) Take the lower of the opening bounds available (due to awnings and other obstacles) 
                //     and the lowest top-height of the wall above the door
                    double openingHeadHeightAvailable = Math.Min(upperEdgeRange.Min, openingBoundsConstraint.YMax);

                // 2c) Establish highest opening allowable in the space
                    double y = args.Y;
                    double resultHeight = radDefinition.GetMaximumOpeningHeightToFit(openingHeadHeightAvailable, y);
            
                // 2d) Constrain the opening size to the specified height (if specified)
                    if (maximumHeadHeightConstraint != null)
                    {
                        double maximumHeightConstraint = maximumHeadHeightConstraint.Value - y;
                        if (maximumHeightConstraint < resultHeight)
                        {
                            resultHeight = maximumHeadHeightConstraint.Value;    
                        }
                    }

            // STEP 3: Apply Result: Subtract required head clearance for door and constrain 
            //         maximum height to tallest door available in this series.
                this.Y = y;
                this.Height = resultHeight;
                this.HeadClearanceMin = radDefinition.GetTopClearance(resultHeight);
        }

        #endregion // Public Methods


        #endregion // Instance Members
    }
}
