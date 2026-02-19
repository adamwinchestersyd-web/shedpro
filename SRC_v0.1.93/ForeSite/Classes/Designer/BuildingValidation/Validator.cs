using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Tools;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingValidation
{
    #region Supporting Types

    public enum SheetMetalEngineeringSource : int
    {
        NONE = 0,
        WallSheeting = 1,
        RoofSheeting = 2
    }


    public class ValidationUpdatedArgs : EventArgs
    {
        public ValidationUpdatedArgs(ValidationMessageCollection messages)
            : base()
        {
            Messages = messages;
        }

        public ValidationMessageCollection Messages
        {
            get;
            set;
        }

        public bool Handled
        {
            get;
            set;
        }
    }

    public delegate void ValidationUpdatedEventHandler(Validator sender, ValidationUpdatedArgs e);

    #endregion // Supporting Types


    public abstract class Validator
    {
        #region Events

        public event ValidationUpdatedEventHandler ValidationUpdated;

        protected virtual void OnValidationUpdated(ValidationUpdatedArgs e)
        {
            if (ValidationUpdated != null)
                ValidationUpdated(this, e);
        }

        #endregion




        private CMFSerial _serialLastRefreshed;
        private WindCode.WindCode _windCode;

        //// TODO: Think about whether this member is desirable. It means that a Validator 
        ////       instance is now tied to a particular model/environment. May be better to 
        ////       pass an environment in as a parameter to Validate();
        //public BuildingDesignEnvironment Environment
        //{
        //    get;
        //    set;
        //}



        #region Constructors

        protected Validator(WindCode.WindCode windCode)
        {
            this.WindCode = windCode;
        }

        #endregion // Constructors


        

        public WindCode.WindCode WindCode
        {
            get { return _windCode; }
            protected set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "Validator Wind Code cannot be null");

                if (value.Settings == null)
                    throw new ArgumentException(String.Format("Cannot use specified wind code ({0}) because it does not contain a valid Settings coillection", value.Title), "value");
                
                _windCode = value;
            }
        }

        public WindCodeSettings WindCodeSettings
        {
            get { return this._windCode != null ? this._windCode.Settings : null; }
        }



        /// <summary>
        /// Records the "timestamp" when validation was last run. This can be compared with 
        /// the "last modified" "timestamp" on the building model to determine whether 
        /// re-validation is required
        /// </summary>
        public CMFSerial LastRefreshedSerial
        {
            get { return _serialLastRefreshed; }
            protected set
            {
                _serialLastRefreshed = value;
            }
        }


        public virtual void Validate(Component component, ValidationMessageCollection messages)
        {
            // STEP 1: Initialise members
                var environment = component.Environment;
                if (environment == null)
                    return;

                // 1a) FLAG the time of this refresh
                _serialLastRefreshed = environment.CurrentSerial;

                // 1b) Purge previous validation messages
                if (messages.Count > 0)
                    messages.RemoveRange(0, messages.Count);

            // STEP 2: Perform validation
                DoValidateComponent(component, messages, 0);
            
            //STEP 3: Send an message to say the Validation has been updated
                OnValidationUpdated(new ValidationUpdatedArgs(messages));
        }

        protected void DoValidateComponent(Component component, ValidationMessageCollection messages, int recurseCount)
        {
            // STEP 1: Validate arguments and State
                if (component == null || component.Building == null)
                    return;

                if (recurseCount > 255)
                    throw new Exception("Internal Error. Recursed too many times while validating");

                //var environment = component.Environment;

            // STEP 2: Put environment into batch mode before running validation (if appropriate)
                //bool startBatchEdit = environment.TryBatchEditBegin();

            // STEP 3: Validate component
                // DEBUG: Profiling Code
                DateTime startTime = DateTime.Now;

                component.Validate(this, messages);

                // DEBUG: Profiling Code
                TimeSpan elapsedTime = DateTime.Now - startTime;
                Debug.Print("Validation duration for component:" + component);
                Debug.Print("In millisec:" + elapsedTime.TotalMilliseconds);

            // STEP 4: Recurse into children of component
                for (int i = 0; i < component.GetChildCount(); i++)
                {
                    Component child = component.GetChild(i);
                    DoValidateComponent(child, messages, recurseCount + 1);
                }

            // STEP 5: End batch mode (if we were responsible for entering batch mode)
                //if (startBatchEdit)
                //    environment.BatchEditFinish();
        }



        private bool EnsureWindCodeSettings(bool raiseExceptions = true)
        {
            if (this.WindCodeSettings == null)
            {
                if (raiseExceptions)
                {
                    throw new InvalidOperationException("Validator cannot get value from Wind Code Settings as Wind Code is not set, or does not contain valid settings");
                }
                return false;
            }

            return true;
        }


        #region Dynamic Constraints


        /// <summary>
        /// Returns valid materials for use as roof sheeting, as per materials configured 
        /// with purlin spacings. If a particular sheeting type has no entry in the Purlin 
        /// Spacing schedule then it is not allowed as a roofing material.
        /// </summary>
        public virtual SheetMetal[] RoofMaterialConstraints
        {
            get
            {
                this.EnsureWindCodeSettings();
                return this.WindCodeSettings.RoofMaterialConstraints;
            }
        }

        /// <summary>
        /// Returns valid materials for use as wall sheeting, as per materials configured 
        /// with girt spacings. If a particular sheeting type has no entry in the Girt 
        /// Spacing schedule then it is not allowed as a wall material.
        /// </summary>
        public virtual SheetMetal[] WallMaterialConstraints
        {
            get
            {
                this.EnsureWindCodeSettings();
                return this.WindCodeSettings.WallMaterialConstraints;
            }
        }




        public virtual NumericRange BuildingLengthConstraints
        {
            get 
            { 
                this.EnsureWindCodeSettings();

                return this.WindCodeSettings.MainBuildingLengthConstraints;
            }
        }


        public virtual double? AwningMaxSpan
        {
            get
            {
                this.EnsureWindCodeSettings();

                return this.WindCodeSettings.AwningMaxSpan;
            }
        }



        public virtual NumericRange[] BuildingRoofPitchConstraints
        {
            get
            {
                this.EnsureWindCodeSettings();

                var result = new NumericRange[this.WindCodeSettings.RoofPitchesAvailable.Count];
                int idx = 0;
                foreach (var roofPitchAvailable in this.WindCodeSettings.RoofPitchesAvailable.GetValuesAs<int>())
                {
                    result[idx] = new NumericRange((double)roofPitchAvailable, ModelPoint.Precision);
                    idx++;
                }

                return result;
            }


        }


        public virtual NumericRange BuildingSpanConstraints
        {
            get
            {
                this.EnsureWindCodeSettings();

                return this.WindCodeSettings.MainBuildingSpanConstraints;
            }
        }


        public virtual NumericRange BuildingHeightConstraints
        {
            get
            {
                this.EnsureWindCodeSettings();

                return this.WindCodeSettings.MainBuildingHeightConstraints;
            }
        }


        public virtual NumericRange AwningSpanConstraints
        {
            get
            {
                this.EnsureWindCodeSettings();

                return this.WindCodeSettings.AwningSpanConstraints;
            }
        }


        public virtual double MainBuildingEavePurlinLengthMaximum
        {
            get
            {
                this.EnsureWindCodeSettings();
                return this.WindCodeSettings.MainBuildingEavePurlinLengthMaximum;
            }
        }

        public virtual double AwningEavePurlinLengthMaximum
        {
            get 
            { 
                this.EnsureWindCodeSettings();
                return this.WindCodeSettings.AwningEavePurlinLengthMaximum;
            }
        }


        //public abstract double Param_BuildingLengthMin { get; }
        //public abstract double Param_BuildingLengthMax { get; }
        //public abstract double Param_BuildingWidthMin { get; }
        //public abstract double Param_BuildingWidthMax { get; }
        //public abstract double Param_BuildingHeightMin { get; }
        //public abstract double Param_BuildingHeightMax { get; }

        //public abstract double Param_BuildingDefaultOffset { get; } //the gap between wall sheet to the first frame's left edge or the last frame's right edge
        //public abstract double Param_BuildingDefaultFrameBreadth { get; }


        //public abstract double Param_BaySizeMin { get; }
        //public abstract double Param_BaySizeMax { get; }

        public abstract double Param_AwningWidthMax { get; }
        public abstract double Param_AwningWidthMin { get; }
        public abstract double Param_BarnAwningHeightMin { get; }

        public abstract double Param_BarnAwningMinApexOffset { get; }


        public Awning GetWidestAwning(Building building)
        {
            double width = 0.0;
            Awning result = null;
            if (building.Awnings != null && building.Awnings.Count > 0)
            {
                foreach (var awning in building.Awnings.GetValuesAs<Awning>())
                {
                    if (awning.Width > width)
                    {
                        result = awning;
                        width = awning.Width;
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Returns TRUE if the building has at least one awning raking beam in it
        /// </summary>
        /// <param name="building"></param>
        /// <returns></returns>
        public bool GetBuildingHasAwningRakingBeam(Building building)
        {
            foreach (var awning in building.Awnings.GetValuesAs<Awning>())
            {
                var orientation = awning.Orientation;
                for (int i = awning.LeftFrameIndex; i <= awning.RightFrameIndex; i++)
                {
                    var awningFrame = building.Frames.GetValueAs<PortalFrame>(i).GetAwningFrame(orientation);
                    var support = (awningFrame != null) ? awningFrame.Support : null;

                    if (support != null && support.SupportIsSpan)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public double GetWidestAwningOrDefaultWidth(Building building)
        {
            var widestAwning = GetWidestAwning(building);
            return (widestAwning != null) ? widestAwning.Width : 4000.0;
        }



        public virtual CSectionSteel GetAwningColumnMaterial(Building building, bool? hasAwningRakingBeam = null)
        {
            EnsureWindCodeSettings();

            if (building == null)
                throw new ArgumentNullException("building");

            if (hasAwningRakingBeam == null)
                hasAwningRakingBeam = this.GetBuildingHasAwningRakingBeam(building);

            CSectionSteel result;
            if (hasAwningRakingBeam.Value)
            {
                AwningRakingBeamSchedule.TryGetSteelProfileBySpan(
                    this.WindCodeSettings.AwningColumnRafterScheduleRakingBeamItems,
                    GetWidestAwningOrDefaultWidth(building),
                    building.ContainsEnclosedAwning,
                    this.WindCode.Environment,
                    out result);
            } else
            {
                AwningColumnAndRafterSchedule.TryGetSteelProfileBySpan(
                    this.WindCodeSettings.AwningColumnRafterScheduleItems,
                    GetWidestAwningOrDefaultWidth(building),
                    building.ContainsEnclosedAwning,
                    this.WindCode.Environment,
                    out result);                
            }


            return result;
        }

        public virtual CSectionSteel GetAwningRafterMaterial(Building building, bool? hasAwningRakingBeam = null)
        {
            return GetAwningColumnMaterial(building, hasAwningRakingBeam);
        }

        public virtual CSectionSteel GetAwningPurlinMaterial(Building building, bool? hasAwningRakingBeam = null)
        {
            EnsureWindCodeSettings();

            if (building == null)
                throw new ArgumentNullException("building");

            if (hasAwningRakingBeam == null)
                hasAwningRakingBeam = this.GetBuildingHasAwningRakingBeam(building);

            CSectionSteel result;
            if (hasAwningRakingBeam.Value)
            {
                AwningRakingBeamSchedule.TryGetSteelProfileBySpan(
                    this.WindCodeSettings.AwningPurlinScheduleRakingBeamItems,
                    GetWidestAwningOrDefaultWidth(building),
                    building.ContainsEnclosedAwning,
                    this.WindCode.Environment,
                    out result);
            }
            else
            {
                AwningPurlinSchedule.TryGetSteelProfileBySpan(
                    this.WindCodeSettings.AwningPurlinScheduleItems,
                    GetWidestAwningOrDefaultWidth(building),
                    building.ContainsEnclosedAwning,
                    this.WindCode.Environment,
                    out result);
            }

            return result;
        }


        public virtual CSectionSteel GetAwningRakingBeamMaterial(Building building)
        {
            EnsureWindCodeSettings();

            if (building == null)
                throw new ArgumentNullException("building");

            CSectionSteel result;
            AwningRakingBeamSchedule.TryGetSteelProfileBySpan(
                this.WindCodeSettings.AwningRakingBeamScheduleItems,
                GetWidestAwningOrDefaultWidth(building),
                building.ContainsEnclosedAwning,
                this.WindCode.Environment,
                out result);

            return result;
        }




        public virtual CSectionSteel GetMullionMaterial(Building building)
        {
            EnsureWindCodeSettings();

            if (building == null)
                throw new ArgumentNullException("building");

            // TODO: Determine whether this should be based on the height of the tallest mullion in the building, or off the apex height (as it is currently)

            CSectionSteel result;
            BuildingMullionSchedule.TryGetSteelProfileByMaxHeight(
                this.WindCodeSettings.MainBuildingMullionScheduleItems,
                building.TallestMullionHeight,
                out result,
                defaultResult:this.WindCode.Environment.GetEntityAs<CSectionSteel>(CSectionSteel.EntityType.ENTITYID_C10015),
                useClosestNonMatch:true
            );

            return result;
        }

        public virtual CSectionSteel GetRakingBeamMaterial(Building building)
        {
            EnsureWindCodeSettings();

            if (building == null)
                throw new ArgumentNullException("building");

            CSectionSteel result;
            BuildingRakingBeamSchedule.TryGetSteelProfileBySpan(
                this.WindCodeSettings.MainBuildingRakingBeamScheduleItems,
                building.Width,
                this.WindCode.Environment,
                out result);

            return result;
        }


        public virtual CSectionSteel GetPortalFrameMaterial(Building building)
        {
            if (building == null)
                throw new ArgumentNullException("building");

            return GetPortalFrameMaterial(building.Length, building.Width, building.Height);
        }
        public virtual CSectionSteel GetPortalFrameMaterial(double buildingLength, double buildingWidth, double buildingHeight)
        {
            EnsureWindCodeSettings();

            CSectionSteel result;
            BuildingColumnAndRafterSchedule.TryGetSteelProfileBySpan(
                this.WindCodeSettings.MainBuildingColumnRafterScheduleItems,
                buildingWidth,
                this.WindCode.Environment,
                out result);

            return result;
        }

        public virtual double GetPortalFrameWidth(Building building)
        {
            if (building == null)
                throw new ArgumentNullException("building");

            return GetPortalFrameWidth(building.Length, building.Width, building.Height);
        }
        public virtual double GetPortalFrameWidth(double buildingLength, double buildingWidth, double buildingHeight)
        {
            var portalFrameMaterial = this.GetPortalFrameMaterial(buildingLength, buildingWidth, buildingHeight);
            return portalFrameMaterial.ProfileBreadth;
        }




        public virtual ZSectionSteel GetApexTieMaterial(Building building)
        {
            EnsureWindCodeSettings();

            if (building == null)
                throw new ArgumentNullException("building");

            ZSectionSteel result;
            BuildingApexTieSchedule.TryGetSteelProfileBySpanAndHeight(
                this.WindCodeSettings.MainBuildingApexTieScheduleItems,
                building.Width, building.Height,
                this.WindCode.Environment,
                out result);

            return result;
        }


        public virtual ZSectionSteel GetKneeBraceMaterial(Building building)
        {
            EnsureWindCodeSettings();

            if (building == null)
                throw new ArgumentNullException("building");

            ZSectionSteel result;
            BuildingKneeBraceSchedule.TryGetSteelProfileBySpanAndHeight(
                this.WindCodeSettings.MainBuildingKneeBraceScheduleItems,
                building.Width, building.Height,
                this.WindCode.Environment,
                out result);

            return result;
        }

        /// <summary>
        /// Returns the minimum height (from top of wall to bottom of 
        /// wall) required for skirt walls in a specified open building
        /// </summary>
        /// <param name="building"></param>
        /// <returns></returns>
        public virtual double GetMinimumSkirtWallHeight(Building building)
        {
            return (building.Height <= 3000)
                ? Math.Max(building.Height - 2100, 300)
                : building.Height * 1 / 3;
        }


        /// <summary>
        /// Gets the maximum bay size (center to center of adjacent portal frames) for 
        /// the specified building
        /// </summary>
        /// <param name="building"></param>
        /// <returns></returns>
        public virtual double GetMaximumBaySize(Building building)
        {
            if (building == null)
                throw new ArgumentNullException("building");

            return GetMaximumBaySize(building.Length, building.Width, building.Height);
        }

        /// <summary>
        /// Gets the maximum bay size (center to center of adjacent portal frames) for a 
        /// building of the specified size
        /// </summary>
        /// <param name="buildingLength"></param>
        /// <param name="buildingWidth"></param>
        /// <param name="buildingHeight"></param>
        /// <returns></returns>
        public virtual double GetMaximumBaySize(double buildingLength, double buildingWidth, double buildingHeight)
        {
            EnsureWindCodeSettings();

            double result;
            BuildingBaySizeMaxSchedule.TryGetMaximumBaySizeBySpan(
                this.WindCodeSettings.MainBuildingBaySizeMaxScheduleItems,
                buildingWidth,
                out result
                );

            return result;
        }

        public virtual double GetMinimumBaySize(double buildingLength, double buildingWidth, double buildingHeight)
        {
            return 300.0;
        }


        public virtual TopHatSteel GetGirtProfile(Building building)
        {
            if (building == null)
                throw new ArgumentNullException("building");

            return GetGirtProfile(building.Length, building.Width, building.Height);
        }
        public virtual TopHatSteel GetGirtProfile(double buildingLength, double buildingWidth, double buildingHeight)
        {
            EnsureWindCodeSettings();

            return Converters.CastTo<TopHatSteel>(
                this.WindCodeSettings.GirtMaterial, 
                ensureNonNull:true, 
                exceptionTemplate:"Wind Code girt material is mis-configured. Girt material must be Top Hat Steel, not {1}"
            );
        }


        public virtual TopHatSteel GetBuildingPurlinProfile(Building building)
        {
            if (building == null)
                throw new ArgumentNullException("building");

            return GetBuildingPurlinProfile(building.Length, building.Width, building.Height);
        }
        public virtual TopHatSteel GetBuildingPurlinProfile(double buildingLength, double buildingWidth, double buildingHeight)
        {
            EnsureWindCodeSettings();

            return Converters.CastTo<TopHatSteel>(
                this.WindCodeSettings.PurlinMaterial,
                ensureNonNull: true,
                exceptionTemplate: "Wind Code main building purlin material is mis-configured. Material must be Top Hat Steel, not {1}"
            );
        }




        public virtual int GetMinimumBayCount(Building building)
        {
            if (building == null)
                throw new ArgumentNullException("building");

            return GetMinimumBayCount(building.Length, building.Width, building.Height, building.LeftBoundingPortalFrame.WallAlignment, building.RightBoundingPortalFrame.WallAlignment);
        }
        public virtual int GetMinimumBayCount(double buildingLength, double buildingWidth, double buildingHeight, WallAlignment leftEndFrameAlignment, WallAlignment rightEndFrameAlignment)
        {
            // STEP 1: Get offsets for end frames
                double leftOffset;
                double rightOffset;
                GetBaysOffsets(buildingLength, buildingWidth, buildingHeight, leftEndFrameAlignment, rightEndFrameAlignment, out leftOffset, out rightOffset);

            // STEP 2: Establish thickness of portal frames
                double frameBreadth = GetPortalFrameWidth(buildingLength, buildingWidth, buildingHeight);

            // STEP 3: Calculate length available for use with bays
                double avaliableLength = buildingLength - rightOffset - (leftOffset + frameBreadth);
                double bayMaxSizeWithFrame = this.GetMaximumBaySize(buildingLength, buildingWidth, buildingHeight);

            // STEP 4: Calculate whole number of bays required
                int requiredBayNum = (int)(avaliableLength / bayMaxSizeWithFrame);
                if (avaliableLength % bayMaxSizeWithFrame > 0)
                    requiredBayNum += 1;

            // RETURN: Minimum number of bays needed
            return requiredBayNum;
        }


        public virtual int GetMaximumBayCount(Building building)
        {
            if (building == null)
                throw new ArgumentNullException("building");

            return GetMaximumBayCount(building.Length, building.Width, building.Height, building.LeftBoundingPortalFrame.WallAlignment, building.RightBoundingPortalFrame.WallAlignment);
        }
        public virtual int GetMaximumBayCount(double buildingLength, double buildingWidth, double buildingHeight, WallAlignment leftEndFrameAlignment, WallAlignment rightEndFrameAlignment)
        {
            // STEP 1: Get offsets for end frames
                double leftOffset;
                double rightOffset;
                GetBaysOffsets(buildingLength, buildingWidth, buildingHeight, leftEndFrameAlignment, rightEndFrameAlignment, out leftOffset, out rightOffset);

            // STEP 2: Establish thickness of portal frames
                double frameBreadth = GetPortalFrameWidth(buildingLength, buildingWidth, buildingHeight);

            // STEP 3: Calculate length available for use with bays
                double avaliableLength = buildingLength - rightOffset - (leftOffset + frameBreadth);
                double bayMinSizeWithFrame = this.GetMinimumBaySize(buildingLength, buildingWidth, buildingHeight) + frameBreadth;

            // STEP 4: Calculate largest number of bays that can be fit into the length
                int allowedBayNum = (int)(avaliableLength / bayMinSizeWithFrame);

            // RETURN: Maximum number of bays that can be fit into the shed length
            return allowedBayNum;
        }


        /// <summary>
        /// Calculates offsets from either end of the building to the outer edge of the end portal frames.
        /// </summary>
        /// <param name="buildingLength"></param>
        /// <param name="buildingWidth"></param>
        /// <param name="buildingHeight"></param>
        /// <param name="leftEndFrameAlignment"></param>
        /// <param name="rightEndFrameAlignment"></param>
        /// <param name="leftOffset"></param>
        /// <param name="rightOffset"></param>
        public virtual void GetBaysOffsets(double buildingLength, double buildingWidth, double buildingHeight, WallAlignment leftEndFrameAlignment, WallAlignment rightEndFrameAlignment, out double leftOffset, out double rightOffset)
        {
            // STEP 1: Get girt thickness if it will be needed
                double girtThickness = (leftEndFrameAlignment == WallAlignment.Outside || rightEndFrameAlignment == WallAlignment.Outside)
                                       ? GetGirtProfile(buildingLength, buildingWidth, buildingHeight).ProfileDepth
                                       : 0;

            // STEP 2: Calculate left and right offsets
                leftOffset = (leftEndFrameAlignment == WallAlignment.Flush)
                                    ? 0
                                    : girtThickness;

                rightOffset = (leftEndFrameAlignment == WallAlignment.Flush)
                                    ? 0
                                    : girtThickness;
        }
        public virtual void GetBaysOffsets(Building building, out double leftOffset, out double rightOffset)
        {
            if (building == null)
                throw new ArgumentNullException("building");

            GetBaysOffsets(
                building.Length, building.Width, building.Height, 
                building.LeftBoundingPortalFrame.WallAlignment, building.RightBoundingPortalFrame.WallAlignment, 
                out leftOffset, out rightOffset
            );
        }


        /// <summary>
        /// Similar to the regular method GetMinimumLengthForCurrentOpenBays, but, in all likely hood,
        /// the reason we WANT to find out Minimum (and Maximum) allowed building length is because we
        /// want to resize the building. So in essense we should disregard the Building Length's Locked
        /// statues and calculate based on that assumption. If we decide to abandon the method
        /// GetMinimumLengthForCurrentOpenBays, we could rename this method to something more sensible.
        /// </summary>
        /// <param name="building"></param>
        /// <returns></returns>
        public virtual double GetMinimumLengthForCurrentOpenBaysDisregardBuildingLengthLock(Building building, GridDimension lengthDim)
        {
            int openBays = 0;
            double totalFixedLengthWithFrameOffset = 0;

            //STEP 1: Determine if the building Length Dimension is actually locked
                if (lengthDim.IsDimensionLockedImplicitly)
                    return -1;  //Deal with this differently if desired

                if (!lengthDim.IsDimensionLocked)
                {
                    openBays = building.BayCount - building.FixedBaysCount;
                    totalFixedLengthWithFrameOffset = building.FixedBaysLength;
                }
                else
                {
                    //Calculate bays and length PRETENDING that the building length dim is not locked (even if it is)
                    openBays = building.BayCount - building.FixedBayCountDisregardLengthDim;
                    totalFixedLengthWithFrameOffset = building.FixedBaysLengthDisregardLengthDim;
                }

            // STEP 2: Determine number of fixed bays / fixed portion of building's length
                if (openBays == 0)
                    return -1; //Or throw exception stating the calculation is invalid when openBays = 0?            

                double bldLeftOffset = building.LeftBoundingPortalFrame.LeftXCoordinate - building.GridlineLeft.Coordinate;
                double bldRightOffset = building.GridlineRight.Coordinate - building.RightBoundingPortalFrame.RightXCoordinate;

            // STEP 3: Translate minimum bay size to bay+portal-frame size
                double bayMinSizeWithFrame = this.GetMinimumBaySize(building.Length, building.Width, building.Height) + building.FramingProfileBreadth;

                return totalFixedLengthWithFrameOffset
                        + (openBays * bayMinSizeWithFrame)
                        + bldLeftOffset                         // Include distance from left extreme of building to left edge of leftmost portal frame
                        + building.FramingProfileBreadth        // Include width of leftmost (fixed) portal frame
                        + bldRightOffset;                       // Include distance from right extreme of building to right edge of rightmost portal frame
        }

        //This may be deprecated?
        public virtual double GetMinimumLengthForCurrentOpenBays(Building building)
        {
            // STEP 1: Determine number of fixed bays / fixed portion of building's length
                int openBays = building.BayCount - building.FixedBaysCount;
                if (openBays == 0)
                    return -1; //Or throw exception stating the calculation is invalid when openBays = 0?
                double totalFixedLengthWithFrameOffset = building.FixedBaysLength;

                double bldLeftOffset = building.LeftBoundingPortalFrame.LeftXCoordinate - building.GridlineLeft.Coordinate;
                double bldRightOffset = building.GridlineRight.Coordinate - building.RightBoundingPortalFrame.RightXCoordinate;

            // STEP 2: Translate minimum bay size to bay+portal-frame size
                double bayMinSizeWithFrame = this.GetMinimumBaySize(building.Length, building.Width, building.Height) + building.FramingProfileBreadth;

            return  totalFixedLengthWithFrameOffset
                    + (openBays * bayMinSizeWithFrame)
                    + bldLeftOffset                         // Include distance from left extreme of building to left edge of leftmost portal frame
                    + building.FramingProfileBreadth        // Include width of leftmost (fixed) portal frame
                    + bldRightOffset;                       // Include distance from right extreme of building to right edge of rightmost portal frame
        }

        public virtual double GetMaximumLengthForCurrentOpenBays(Building building)
        {
            // STEP 1: Determine number of fixed bays / fixed portion of building's length
                int openBays = building.BayCount - building.LockedBaysCount;
                if (openBays == 0)
                    return -1; //Or throw exception stating the calculation is invalid when openBays = 0?

                double totalFixedLengthWithFrameOffset = building.LockedBaysLength;

                double bldLeftOffset = building.LeftBoundingPortalFrame.LeftXCoordinate - building.GridlineLeft.Coordinate;
                double bldRightOffset = building.GridlineRight.Coordinate - building.RightBoundingPortalFrame.RightXCoordinate;

            // STEP 2: Translate bay size to bay+portal frame size
                double bayMaxSizeWithFrame = this.GetMaximumBaySize(building.Length, building.Width, building.Height);

            // RETURN: Largest length possible with current number of bays / current arrangement of locked bays.
            return  totalFixedLengthWithFrameOffset 
                    + (openBays * bayMaxSizeWithFrame) 
                    + bldLeftOffset                         // Include distance from left extreme of building to left edge of leftmost portal frame
                    + building.FramingProfileBreadth        // Include width of leftmost (fixed) portal frame
                    + bldRightOffset;                       // Include distance from right extreme of building to right edge of rightmost portal frame

        }

        /// <summary>
        /// This method actually returns result for "minimum bays required for the open length"
        /// Which means if there are no open bays in the building then the result is invalid (-1).
        /// A separate GetMinimumBaysRequiredForShed methos is provided that disregards locked bays
        /// </summary>
        /// <param name="building"></param>
        /// <param name="targetLength"></param>
        /// <returns></returns>
        public virtual int GetMinimumBaysRequiredForOpenLength(Building building, double targetLength)
        {
            // STEP 1: Determine number of fixed bays / fixed portion of building's length
                int openBays = building.BayCount - building.LockedBaysCount;
                if (openBays == 0)
                    return -1; //Or throw exception stating the calculation is invalid when openBays = 0?

                double totalLockedLengthWithFrameOffset = building.LockedBaysLength;

                double bldLeftOffset = building.LeftBoundingPortalFrame.LeftXCoordinate - building.GridlineLeft.Coordinate;
                double bldRightOffset = building.GridlineRight.Coordinate - building.RightBoundingPortalFrame.RightXCoordinate;


            // STEP 2: Determine unlocked portion of target length / translate bay size to bay+portal frame size
                double targetUnlockedLength = targetLength - totalLockedLengthWithFrameOffset - bldRightOffset - (bldLeftOffset + building.FramingProfileBreadth);
                double bayMaxSizeWithFrame = this.GetMaximumBaySize(building.Length, building.Width, building.Height);


            // STEP 3: Calculate required bays for unlocked portion of shed length, ensuring that if 
            //         result is not evenly divisible that we always take the next greatest whole number of bays
                int requiredBayNumForUnlockedLength = (int)(targetUnlockedLength / bayMaxSizeWithFrame);
                if (targetUnlockedLength % bayMaxSizeWithFrame > 0)
                    requiredBayNumForUnlockedLength += 1;

            // RETURN: Number of bays (not frames) required
            return requiredBayNumForUnlockedLength + building.LockedBaysCount;
        }

        /// <summary>
        /// This method disregards locked bays and just returns the bare minimum required for the current Shed length
        /// </summary>
        /// <param name="building"></param>
        /// <returns></returns>
        public virtual int GetMinimumBaysRequiredForShed(Building building)
        {
            double bldLeftOffset = building.LeftBoundingPortalFrame.LeftXCoordinate - building.GridlineLeft.Coordinate;
            double bldRightOffset = building.GridlineRight.Coordinate - building.RightBoundingPortalFrame.RightXCoordinate;

            double targetUnlockedLength = building.Length - bldRightOffset - (bldLeftOffset + building.FramingProfileBreadth);
            double bayMaxSizeWithFrame = this.GetMaximumBaySize(building.Length, building.Width, building.Height);

            int requiredBayNumForShedLength = (int)(targetUnlockedLength / bayMaxSizeWithFrame);
            if (targetUnlockedLength % bayMaxSizeWithFrame > 0)
                requiredBayNumForShedLength += 1;

            // RETURN: Number of bays (not frames) required
            return requiredBayNumForShedLength;
        }



        public bool TryGetSheetingScrewInfo(Building building, SheetMetalEngineeringSource engineeringSource, out Fixing screwType, out int screwsPerRow, bool raiseExceptions = false)
        {
            // STEP 1: Determine which engineering profile to use
                SheetMetalEngineeringProfile sheetMetalEngineering;
                if (!this.TryGetSheetingEngineeringProfile(building, engineeringSource, out sheetMetalEngineering))
                {
                    if (raiseExceptions)
                    {
                        throw new Exception("Invalid Building. Could not get current wall sheeting engineering profile");    
                    }
                    screwType = null;
                    screwsPerRow = 0;
                    return false;
                }

            // STEP 2: Determine what type of screw to use (per engineering)
                screwType = sheetMetalEngineering.ScrewType;
                if (screwType == null)
                {
                    if (raiseExceptions)
                    {
                        string sheetingType = (engineeringSource == SheetMetalEngineeringSource.WallSheeting) ? "walls" : "roof";
                        SheetMetal sheetingProfile = (engineeringSource == SheetMetalEngineeringSource.WallSheeting) ? building.WallSheetingProfile : building.RoofSheetingProfile;

                        throw new InvalidOperationException(
                            String.Format(
                                "Invalid Configuration: Current Wind Code does not specify a screw type for {0} sheeted with {1}",
                                sheetingType,
                                NamedCMFObject.GetTitleOrName(sheetingProfile)
                            )
                        );                    
                    }

                    screwsPerRow = 0;
                    return false;
                }

            // STEP 3: Determine how many screws per row/per sheet
                screwsPerRow = sheetMetalEngineering.ScrewsPerRow;

            // RETURN: SUCCESS
            return true;
        }


        public bool TryGetSheetingEngineeringProfile(Building building, SheetMetalEngineeringSource engineeringSource, out SheetMetalEngineeringProfile result, MessageCollection messages = null)
        {
            switch (engineeringSource)
            {
                case SheetMetalEngineeringSource.WallSheeting:
                    return TryGetSheetingEngineeringProfile(building.WallSheetingProfile, this.WindCodeSettings.GirtSpacingSchedule, out result, "wall sheeting", messages);

                case SheetMetalEngineeringSource.RoofSheeting:
                    return TryGetSheetingEngineeringProfile(building.RoofSheetingProfile, this.WindCodeSettings.PurlinSpacingSchedule, out result, "roof sheeting", messages);                    

                default:
                    throw new ArgumentOutOfRangeException("engineeringSource");
            }
        }


        protected virtual bool TryGetSheetingEngineeringProfile(SheetMetal sheetingProfileActive, CollectionPropertyValue sheetingProfiles, out SheetMetalEngineeringProfile result, string usageTitle = null, MessageCollection messages = null)
        {
            if (messages != null && String.IsNullOrEmpty(usageTitle))
                throw new ArgumentNullException("usageTitle", "Usage title must be supplied when providing messages collection for population");

            if (sheetingProfileActive == null)
            {
                MessageCollection.Append(
                    messages, 
                    MessageType.ValidationError, 
                    String.Format("Cannot get sheeting engineering profile for {0}", usageTitle),
                    String.Format("The building does not specify a {0} profile. You should use the property sheet to select one.", usageTitle),
                    createMessagesCollection:false
                );
                result = null;
                return false;
            }

            foreach (var profile in sheetingProfiles.GetValuesAs<SheetMetalEngineeringProfile>())
            {
                if (Entity.EntityReferencesAreEqual(profile.Part, sheetingProfileActive))
                {
                    result = profile;
                    return true;
                }
            }


            MessageCollection.Append(
                messages,
                MessageType.ValidationError,
                String.Format("Cannot get sheeting engineering profile for {0}", usageTitle),
                String.Format("The sheeting type \"{1}\" is not a valid option for {0} in this building because it is prohibited by the selected wind code.", usageTitle, Entity.GetTitleOrName(sheetingProfileActive)),
                createMessagesCollection: false
            );
            result = null;
            return false;
        }




        public bool TryGetFootingSpecification(ISectionComponentRegionSource<FloorSection> floorParent, FloorFootingType footingType, out IFootingSpecification result)
        {
            // STEP 1: Ensure wind code/settings reference is valid
                this.EnsureWindCodeSettings();

            // STEP 2: Get a reference to the wind code footing schedule for the specified parent
                var footingSchedule = this.GetFootingSchedule(floorParent, footingType);

            // STEP 3: Find matching footing specification
                var building = floorParent as Building;
                if (building != null)
                {
                    BuildingSpanCondition resultCondition;
                    BuildingSpanCondition.TryGetConditionBySpan(footingSchedule.GetValuesAs<BuildingSpanCondition>(), building.Width, out resultCondition, useClosestNonMatch: true);

                    result = Converters.CastTo<IFootingSpecification>(resultCondition, ensureNonNull: false);
                    return (result != null);
                }

                var awning = floorParent as Awning;
                if (awning != null)
                {
                    building = awning.Building;

                    AwningSpanCondition resultCondition;
                    AwningSpanCondition.TryGetConditionBySpan(footingSchedule.GetValuesAs<AwningSpanCondition>(), awning.Width, building.ContainsEnclosedAwning, out resultCondition, useClosestNonMatch: true);

                    result = Converters.CastTo<IFootingSpecification>(resultCondition, ensureNonNull: false);
                    return (result != null);
                }

                throw new ArgumentException(String.Format("The wind code does not support footing schedule information for floor region sources of type {0}", floorParent.GetType().Name));

        }


        public OrderedChildEntityPropertyValue GetFootingSchedule(ISectionComponentRegionSource<FloorSection> floorParent, FloorFootingType footingType)
        {
            // STEP 1: Validate Arguments
                if (footingType != FloorFootingType.NoSlab && footingType != FloorFootingType.Slab)
                    throw new ArgumentOutOfRangeException("footingType");

            // STEP 2: 
            if (floorParent is Building)
            {
                switch (footingType)
                {
                    case FloorFootingType.Slab:
                        return this.WindCodeSettings.MainBuildingFootingPiersSchedule;

                    case FloorFootingType.NoSlab:
                        return this.WindCodeSettings.MainBuildingFootingMassSlabSchedule;
                }
            }

            if (floorParent is Awning)
            {
                switch (footingType)
                {
                    case FloorFootingType.Slab:
                        return this.WindCodeSettings.AwningFootingSlabSchedule;

                    case FloorFootingType.NoSlab:
                        return this.WindCodeSettings.AwningFootingNoSlabSchedule;
                }
            }

            throw new ArgumentException(String.Format("The wind code does not support footing schedule information for floor region sources of type {0}", floorParent.GetType().Name));
        }






        public abstract void CapBarnAwningHeight(double buildingHeight, double awningRoofPitch, ref double awningWidth, ref double awningHeight, bool raiseExceptions = true);

        public abstract void CapBarnAwningWidth(double buildingHeight, double awningRoofPitch, ref double awningWidth, ref double awningHeight, bool raiseExceptions = true);


        #endregion Dynamic Constraints




        #region Component Validation

        public abstract bool ValidateBuilding(Building target, ValidationMessageCollection messages);

        public abstract bool ValidateBarnAwning(BarnAwning target, ValidationMessageCollection messages);
        public abstract bool ValidateStandardAwning(StandardAwning target, ValidationMessageCollection messages);
        
        public abstract bool ValidatePortalFrame(PortalFrame target, ValidationMessageCollection messages);
        public abstract bool ValidateAwningFrame(AwningFrame target, ValidationMessageCollection messages);
        
        public abstract bool ValidateColumn(Column target, ValidationMessageCollection messages);
        public abstract bool ValidateRakingBeam(RakingBeam target, ValidationMessageCollection messages);
        public abstract bool ValidateAwningColumn(AwningColumn target, ValidationMessageCollection messages);
        public abstract bool ValidateAwningRakingBeam(AwningRakingBeam target, ValidationMessageCollection messages);
        public abstract bool ValidateMullion(Mullion target, ValidationMessageCollection messages);

        public abstract bool ValidateWallCorner(WallCorner target, ValidationMessageCollection messages);
        public abstract bool ValidateEndWall(EndWall target, ValidationMessageCollection messages);
        public abstract bool ValidateGableInfill(GableInfill target, ValidationMessageCollection messages);
        public abstract bool ValidateSideWall(SideWall target, ValidationMessageCollection messages);
        public abstract bool ValidateTopSideWall(TopSideWall target, ValidationMessageCollection messages);
        
        public abstract bool ValidateOpening(Opening target, ValidationMessageCollection messages);
        public abstract bool ValidateOpeningWindow(Window target, ValidationMessageCollection messages);
        public abstract bool ValidateOpeningSlidingGlassDoor(SlidingGlassDoor target, ValidationMessageCollection messages);
        public abstract bool ValidateOpeningRAD(RAD target, ValidationMessageCollection messages);
        public abstract bool ValidateOpeningPADoor(PADoor target, ValidationMessageCollection messages);
        public abstract bool ValidateOpeningClearOpening(ClearOpening target, ValidationMessageCollection messages);


        public abstract bool ValidateFloorSection(FloorSection target, ValidationMessageCollection messages);

        public abstract bool ValidateGirt(Girt target, ValidationMessageCollection messages);

        #endregion // Component Validation


        #region Helper Methods



        #region Deprecated Methods


        //private class bayHelper
        //{
        //    public bool Processed { get; set; }
        //    public double EqualizedLength { get; set; }

        //    public bayHelper(bool processed, double equalizedLength)
        //    {
        //        Processed = processed;
        //        EqualizedLength = equalizedLength;
        //    }
        //}

        //private class lockedDimensionHelper
        //{
        //    public bool Processed { get; set; }
        //    public GridDimension LockedDim { get; private set; }

        //    public lockedDimensionHelper(bool processed, GridDimension lockedDim)
        //    {
        //        Processed = processed;
        //        LockedDim = lockedDim;
        //    }
        //}


        /*
        /// <summary>
        /// This method equalises the size for all open (non-locked AND non-implicitly locked, ie, effectively open) bays
        /// in the shed. This method should really live in the Formatter once that is in place
        /// </summary>
        /// <param name="building"></param>
        public virtual void FormatBays(Building building)
        {
            // TEST CODE: Disable equalisation
            //return;

            //STEP 1: Get a sorted list of all the locked dimensions on the X Axis. The worting order is as follows:
            //locked dimensions that spans the least bays go first
            //if 2 locked dimension spant he same number of bays, then the one has the smallest starting gridline index goes first
            List<GridDimension> lockedDimss = building.Grid.GetDimensionLocksSorted(ModelAxis.X);

            // STEP 2: A little extra work - we have to take out the "over all building length dim" if it's in that list
            // and replace it with a locked dimension that is from first portalframe to the last.
            // Also any 'noise' lock dims in the X axis, eg, the lock dim between the right most portal frame
            // and the building right
            bool needToAddOverallLock = true;
            List<GridDimension> dimToRemove = new List<GridDimension>(); 
            
            // 2a: Taking out the 'noise' locked dims
            foreach (GridDimension dim in lockedDimss)
            {
                if (dim.End1Gridline == building.GridlineLeft && dim.End2Gridline == building.GridlineRight ||
                    dim.End1Gridline == building.GridlineLeft && dim.End2Gridline == (building.Frames[0] as PortalFrame).GridlineX ||
                    dim.End1Gridline == (building.Frames[building.Frames.Count - 1] as PortalFrame).GridlineX && dim.End2Gridline == building.GridlineRight) 
                    dimToRemove.Add(dim);

                if (dim.End1Gridline == (building.Frames[0] as PortalFrame).GridlineX && dim.End2Gridline == (building.Frames[building.Frames.Count - 1] as PortalFrame).GridlineX)
                    needToAddOverallLock = false;
            }
            foreach (GridDimension dim in dimToRemove)
                lockedDimss.Remove(dim);

            // 2b: insert a locked dimension that spans the first portal frame to the last portalframe, since this is the widest dimension
            // there can be on the X-axis at this stage, we can simply pad it tot he end of our sorted lock dim list.
            if (lockedDimss.Count == 0 || needToAddOverallLock)
            {
                Gridline left = (building.Frames[0] as PortalFrame).GridlineX;
                Gridline right = (building.Frames[building.Frames.Count - 1] as PortalFrame).GridlineX;
                string lockName = left.Id + "_" + right.Id;

                GridDimension dim = building.Grid.GetDimensionInstance(left, right, DimensionEndType.Fixed, DimensionEndType.Movable, null);

                lockedDimss.Add(dim);
            }

            // Initialise a list of boolean values to flag if a particular locked dimension has been processed,
            // thus on the next iteration, they will be excluded from the logic.
            // Tried to use a dictionary but ran into some iteration issues... an alternative is to provide yet
            // another helper struct that encapsulates the list of locked dimensions and the boolean list together...
            //List<bool> lockedDimProcessed = new List<bool>();
            //foreach (GridDimension dim in lockedDims)
            //    lockedDimProcessed.Add(false);

            List<lockedDimensionHelper> lockedDimHelpers = new List<lockedDimensionHelper>();
            foreach (GridDimension dim in lockedDimss)
            {
                lockedDimensionHelper helper = new lockedDimensionHelper(false, dim);
                lockedDimHelpers.Add(helper);
            }
            
            // This contains a list of helpers representing individual bays in the shed. A bay's intended equalised length
            // and whether a bay has been deemed 'processed', ie, fixed to the intended equalised length, and hould no longer
            // be modified by subsequent changes.
            SortedList<int, bayHelper> bayHelpers = new SortedList<int, bayHelper>();
            
            // STEP 3: Initiate the iteration that works against the locked dimension list, calculating an intended equalised
            // length for individual bays, and makring them as 'processed' when necessary.
            // The loop should terminate when all locked dimension has been processed
            
            // CURRENTLY USING THE ALTERNATIVE logic to exit the loop if all bays are deemed processed
            //bool allDimsProcessed = false;            
            //while (!allDimsProcessed)

            bool allBaysProcessed = false;
            while (!allBaysProcessed)
            {
                //allDimsProcessed = true;
                for (int i = 0; i < lockedDimHelpers.Count; i++)
                {
                    //Check against the boolean value to see if a locked Dimension (helper) has been flagged as 'processed'
                    if (lockedDimHelpers[i].Processed) continue;

                    GridDimension dim = lockedDimHelpers[i].LockedDim;
                    //allDimsProcessed = false;

                    double openLength = dim.Length;
                    List<int> openBays = new List<int>();                        
                    Gridline end1Gridline = building.Grid.GridlinesX[dim.End1Gridline.Index] as Gridline;
                    PortalFrame startingFrame = PortalFrame.FindPortalFrameUsingGridlineX(building.System, end1Gridline);
                    int idxOffset = 0;

                    for (int j = dim.End1Gridline.Index; j < dim.End2Gridline.Index; j++)
                    {
                        int bayIdx = startingFrame.Index + idxOffset;
                        //Take away a bay's length from the open length if the bay is flaged as already processed
                        if (bayHelpers.ContainsKey(bayIdx) && bayHelpers[bayIdx].Processed)
                            openLength -= bayHelpers[bayIdx].EqualizedLength;
                        else
                        {
                            if (building.IsBayEffectivelyLocked(bayIdx))
                            {
                                PortalFrame bayLeft = building.Frames[bayIdx] as PortalFrame;
                                PortalFrame bayRight = building.Frames[bayIdx + 1] as PortalFrame;
                                double bayLength = bayRight.CenterXCoordinate - bayLeft.CenterXCoordinate;
                                openLength -= bayLength;

                                if (!bayHelpers.ContainsKey(bayIdx))
                                {
                                    bayHelper bayHelper = new bayHelper(true, bayLength); //It's locked so nothing can be changed! So flag it as already processed
                                    bayHelpers.Add(bayIdx, bayHelper); //Add this helper tot he list
                                }
                            }
                            else
                                openBays.Add(bayIdx); //else the bay is deemed as still open for possible subsequent changes
                        }

                        idxOffset++;
                    }

                    if (openBays.Count > 0)
                    {
                        double equalisedBaySize = openLength / openBays.Count;
                        foreach (int openBay in openBays)
                        {
                            PortalFrame bayLeft = building.Frames[openBay] as PortalFrame;
                            PortalFrame bayRight = building.Frames[openBay + 1] as PortalFrame;
                            double currentBayLength = bayRight.CenterXCoordinate - bayLeft.CenterXCoordinate;

                            if (bayHelpers.ContainsKey(openBay))
                            {
                                if (!bayHelpers[openBay].Processed)
                                    bayHelpers.Remove(openBay);
                                else
                                    throw new Exception("Attempt to assign a new intended equalised length to a bay that has been marked as already processed (fixed)");
                            }

                            bayHelper bayHelper = new bayHelper(false, equalisedBaySize);
                            //If the latest round of changes assigned a equalised length different from the bay's original length then mark it processed.
                            if (Math.Round(currentBayLength, 2) != Math.Round(equalisedBaySize, 2))  //TODO: Check the resolution is adequet...
                            {
                                bayHelper.Processed = true;


                                ////Test to see if the current dim 'intersects' (note, not encompassing) other dims, if so, then the bays are
                                ////considered as not yet processed (because the intersected dim may need to modify the 'shared' bays).
                                //bayHelper.Processed = false;

                                ////TODO: OPTIMISE + CLEAR UP LATER, this should only be done once.
                                //bool usedByUnProcessedLockedDim = false;
                                //for (int j = 0; j < lockedDimHelpers.Count; j++)
                                //{
                                //    usedByUnProcessedLockedDim = false;
                                //    GridDimension testDim = lockedDimHelpers[j].LockedDim;
                                //    if (lockedDimHelpers[j].Processed == false && j != i)   //This is a locked dimension that's not the current one in loop and also not yet flagged as processed
                                //    {
                                //        if ((testDim.End1Gridline.Index < dim.End1Gridline.Index && testDim.End2Gridline.Index < dim.End2Gridline.Index) ||
                                //            (testDim.End1Gridline.Index > dim.End1Gridline.Index && testDim.End2Gridline.Index > dim.End2Gridline.Index))
                                //        {
                                //            usedByUnProcessedLockedDim = true;
                                //            break;
                                //        }
                                //    }
                                //}
                                //if (!usedByUnProcessedLockedDim) //If no other locked dim uses this bay then it is in effect, processed.
                                //    bayHelper.Processed = true;

                            }
                            else //If no other un-processed locked dimension uses this bay, it should be marked as processed too
                            {                                    
                                bool usedByUnProcessedLockedDim = false;
                                for (int j = 0; j < lockedDimHelpers.Count; j++)
                                {
                                    usedByUnProcessedLockedDim = false;
                                    GridDimension testDim = lockedDimHelpers[j].LockedDim;
                                    if (lockedDimHelpers[j].Processed == false && j != i)   //This is a locked dimension that's not the current one and also not yet flagged as processed
                                    {
                                        if ((testDim.End1Gridline.Index <= dim.End1Gridline.Index && testDim.End2Gridline.Index > dim.End2Gridline.Index) ||
                                            (testDim.End1Gridline.Index < dim.End1Gridline.Index && testDim.End2Gridline.Index >= dim.End2Gridline.Index))
                                        {
                                            //Don't need to consider a dimension that 'completely' encompasses the current one.
                                            continue;
                                        }

                                        PortalFrame testBayLeft = building.Frames[openBay] as PortalFrame;
                                        PortalFrame testBayRight = building.Frames[openBay + 1] as PortalFrame;
                                        if (testDim.End1Gridline.Index <= testBayLeft.GridlineX.Index && testDim.End2Gridline.Index >= testBayRight.GridlineX.Index)
                                        {
                                            //If the test dimension's bay span encompass the current bay, then mark it being used
                                            usedByUnProcessedLockedDim = true;
                                            break;
                                        }
                                    }
                                }
                                if (!usedByUnProcessedLockedDim) //If no other locked dim uses this bay then it is in effect, processed.
                                    bayHelper.Processed = true;
                            }

                            bayHelpers.Add(openBay, bayHelper); //Add helper to the list
                        }
                    }

                    //Test if any of the locked dimensions can be marked as processed - This is expensive, test see if all the bays are accounted for
                    //and all are marked as 'processed' would be more efficient...
                    //for (int j = 0; j < lockedDimHelpers.Count; j++)
                    //{
                    //    if (lockedDimHelpers[j].Processed == false) //Only test the ones that's not already flagged as processed
                    //    {
                    //        GridDimension testDim = lockedDimHelpers[j].LockedDim;
                    //        lockedDimHelpers[j].Processed = true;

                    //        Gridline testEnd1Gridline = building.Grid.GridlinesX[testDim.End1Gridline.Index] as Gridline;
                    //        PortalFrame testStartingFrame = PortalFrame.FindPortalFrameUsingGridlineX(building.System, testEnd1Gridline);
                    //        int testIdxOffset = 0;
                    //        for (int k = testDim.End1Gridline.Index; k < testDim.End2Gridline.Index; k++)
                    //        {
                    //            int bayIdx = testStartingFrame.Index + testIdxOffset;
                    //            if (!bayHelpers.ContainsKey(bayIdx) || !bayHelpers[bayIdx].Processed)
                    //            {
                    //                //If there's no record of a bay, or the bay is not marked as processed, then the
                    //                //locked dimension is not processed
                    //                lockedDimHelpers[j].Processed = false;
                    //                break;
                    //            }
                    //            testIdxOffset++;
                    //        }                                
                    //    }
                    //}

                    //Alternative logic that checks if all bays are accounted for and marked as 'processed'
                    if (bayHelpers.Count == building.BayCount)
                    {
                        allBaysProcessed = true;
                        for(int j = 0; j < bayHelpers.Count; j++)
                        {
                            if (bayHelpers[j].Processed == false)
                            {
                                allBaysProcessed = false;
                                break;
                            }
                        }
                    }
                }
            }


            //TODO: maybe add some error checks here, eg, make sure all bays are accounted for?
            SequenceCommand sequenceCommand = new SequenceCommand("SetPropertySequence", "Set property Sequence");

            foreach (int bay in bayHelpers.Keys)
            {
                Gridline bayLeftGridline = (building.Frames[bay] as PortalFrame).GridlineX;
                Gridline bayRightGridline = (building.Frames[bay + 1] as PortalFrame).GridlineX;

                //The very last portal frame is left "open" to soak up any rounding omissions.
                if (bayRightGridline == (building.Frames[building.Frames.Count - 1] as PortalFrame).GridlineX)
                    continue;

                double bayLength = bayHelpers[bay].EqualizedLength;            
                double newCoord = bayLeftGridline.Coordinate + bayLength;

                Command command = new GridlineCoordinateSetCommand("SetCoordinate",
                        "Set Coordinate",
                        bayRightGridline,
                        newCoord,
                        PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);

                command.Execute();
                sequenceCommand.AddCommand(command);

            }
        }
        */

        #endregion // Deprecated Methods



        #endregion




    }
}
