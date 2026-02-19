using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using ForeSite.CMF.Entities;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.BuildingValidation;
using Resolv.CMF.Entities;
using Resolv.CMF.MVVM.Validation;
using Resolv.CMF.UI;
using Resolv.Extensions.System;

namespace ForeSite.Presentation.Wizards.Common
{
    public enum BuildingDetailsAwningType
    {
        [Description("None")]
        None,

        [Description("Standard Awning")]
        Standard,

        [Description("Barn Awning")]
        Barn,

        [Description("Same as Front Awning")]
        SameAsFront,

        [Description("Same as Rear Awning")]
        SameAsRear,
    };

    public abstract class BuildingDetailsViewModel : WizardPageViewModel
    {
        #region Model Property Names

        protected const string PROPNAME_WindCode = "WindCode";

        protected const string PROPNAME_BuildingRoofPitch = "BuildingRoofPitch";

        protected const string PROPNAME_BuildingLength = "BuildingLength";
        protected const string PROPNAME_BuildingWidth = "BuildingWidth";
        protected const string PROPNAME_BuildingHeight = "BuildingHeight";

        protected const string PROPNAME_BuildingBayCount = "BuildingBayCount";

        protected const string PROPNAME_BuildingIsEnclosed = "BuildingIsEnclosed";

        protected const string PROPNAME_AwningIsAllowed = "AwningIsAllowed";

        protected const string PROPNAME_FrontAwningType = "FrontAwningType";
        protected const string PROPNAME_FrontAwningWidth = "FrontAwningWidth";
        protected const string PROPNAME_FrontAwningHeight = "FrontAwningHeight";
        protected const string PROPNAME_FrontAwningIsEnclosed = "FrontAwningIsEnclosed";

        protected const string PROPNAME_RearAwningType = "RearAwningType";
        protected const string PROPNAME_RearAwningWidth = "RearAwningWidth";
        protected const string PROPNAME_RearAwningHeight = "RearAwningHeight";
        protected const string PROPNAME_RearAwningIsEnclosed = "RearAwningIsEnclosed";


        protected const string PROPNAME_RoofProfile = "RoofProfile";
        protected const string PROPNAME_RoofFinish = "RoofFinish";

        protected const string PROPNAME_WallProfile = "WallProfile";
        protected const string PROPNAME_WallFinish = "WallFinish";



        protected const string PROPNAME_GutterProfile = "GutterProfile";
        protected const string PROPNAME_GutterFinish = "GutterFinish";
        protected const string PROPNAME_BargeCapFinish = "BargeCapFinish";

        protected const string PROPNAME_DownpipeProfile = "DownpipeProfile";
        protected const string PROPNAME_DownpipeFinish = "DownpipeFinish";

        protected const string PROPNAME_FlashingFinish = "FlashingFinish";
        protected const string PROPNAME_OpeningFinish = "OpeningFinish";

        #endregion // Model Property Names


        #region Field Declarations

        //Building params
        private WindCode _windCode;

        private int? _buildingRoofPitch;


        private string _buildingLength;
        private int _buildingLengthValue;
        private string _buildingWidth;
        private int _buildingWidthValue;
        private string _buildingHeight;
        private int _buildingHeightValue;

        private int _buildingMinBays;
        private int _buildingMaxBays;

        private string _buildingBayCount;
        private int _buildingBayCountValue;
        private bool _buildingIsEnclosed;

        private SheetMetal _roofProfile;
        private MetalFinish _roofFinish;

        private SheetMetal _wallProfile;
        private MetalFinish _wallFinish;



        //FrontAwning params
        private BuildingDetailsAwningType _frontAwningType;
        private string _frontAwningWidth;
        private int _frontAwningWidthValue;
        private string _frontAwningHeight;
        private int _frontAwningHeightValue;
        private bool _frontAwningIsEnclosed;

        //RearAwning params
        private BuildingDetailsAwningType _rearAwningType;
        private string _rearAwningWidth;
        private int _rearAwningWidthValue;
        private string _rearAwningHeight;
        private int _rearAwningHeightValue;
        private bool _rearAwningIsEnclosed;

        #endregion // Field Declarations


        protected BuildingDetailsViewModel(WizardViewModel wizardViewModel)
            : base(wizardViewModel)
        {
            //Some default values

            //BuildingLength = "";
            //BuildingWidth = "";
            //BuildingHeight = "";
            //BuildingBayCount = "";
            //BuildingRoofPitch = null;

            //BuildingBayCount = "0";

            //FrontAwningWidth = "";
            //FrontAwningHeight = "";
            //RearAwningWidth = "";
            //RearAwningHeight = "";

            // ----------------------
            _buildingLength = "";
            _buildingWidth = "";
            _buildingHeight = "";
            _buildingBayCount = "";
            _buildingRoofPitch = null;

            _buildingBayCount = "0";

            _frontAwningWidth = "";
            _frontAwningHeight = "";
            _rearAwningWidth = "";
            _rearAwningHeight = "";

            _buildingIsEnclosed = true;

            RefreshWallFinishInheritable();
            RefreshGutterFinishInheritable();


            //BuildingLengthValue = 16000;
            //BuildingWidthValue = 6000;
            //BuildingHeightValue = 3000;
            //BuildingBayCountValue = 4;
            //BuildingRoofPitch = 15;

            //FrontAwningWidthValue = 2000;
            //FrontAwningHeightValue = 2000;
            //RearAwningWidthValue = 2000;
            //RearAwningHeightValue = 2000;
        }


        public abstract Project Project { get; }



        public Validator Validator
        {
            get { return this.WindCode != null ? this.WindCode.Validator : null; }
        }

        
        public WindCode WindCode
        {
            get 
            { 
                return _windCode; 
            }
            set
            {
                if (AssignPropertyValue(PROPNAME_WindCode, value, ref _windCode))
                {
                    OnPropertyChanged("WindCodeIsValid");
                    OnPropertyChanged("RoofPitchOptions");

                    OnPropertyChanged("RoofProfileOptions");
                    OnPropertyChanged("RoofFinishOptions");

                    OnPropertyChanged("WallOptionsAreEnabled");
                    OnPropertyChanged("WallProfileOptions");
                    OnPropertyChanged("WallFinishOptions");

                    OnPropertyChanged(PROPNAME_AwningIsAllowed);

                    // Cause re-validation of all wind-code dependent properties
                    FlagPropertyValue(PROPNAME_BuildingRoofPitch);
                    OnPropertyChanged(PROPNAME_BuildingRoofPitch);

                    FlagPropertyValue(PROPNAME_BuildingLength);
                    OnPropertyChanged(PROPNAME_BuildingLength);
                    FlagPropertyValue(PROPNAME_BuildingWidth);
                    OnPropertyChanged(PROPNAME_BuildingWidth);
                    FlagPropertyValue(PROPNAME_BuildingHeight);
                    OnPropertyChanged(PROPNAME_BuildingHeight);

                    FlagPropertyValue(PROPNAME_BuildingBayCount);
                    OnPropertyChanged(PROPNAME_BuildingBayCount);

                    FlagPropertyValue(PROPNAME_RoofProfile);
                    OnPropertyChanged(PROPNAME_RoofProfile);
                    FlagPropertyValue(PROPNAME_RoofFinish);
                    OnPropertyChanged(PROPNAME_RoofFinish);

                    FlagPropertyValue(PROPNAME_GutterProfile);
                    OnPropertyChanged(PROPNAME_GutterProfile);
                    FlagPropertyValue(PROPNAME_GutterFinish);
                    OnPropertyChanged(PROPNAME_GutterFinish);

                    FlagPropertyValue(PROPNAME_DownpipeProfile);
                    OnPropertyChanged(PROPNAME_DownpipeProfile);
                    FlagPropertyValue(PROPNAME_DownpipeFinish);
                    OnPropertyChanged(PROPNAME_DownpipeFinish);

                    FlagPropertyValue(PROPNAME_WallProfile);
                    OnPropertyChanged(PROPNAME_WallProfile);
                    FlagPropertyValue(PROPNAME_WallFinish);
                    OnPropertyChanged(PROPNAME_WallFinish);
                    
                    FlagPropertyValue(PROPNAME_FrontAwningType);
                    OnPropertyChanged(PROPNAME_FrontAwningType);
                    FlagPropertyValue(PROPNAME_FrontAwningWidth);
                    OnPropertyChanged(PROPNAME_FrontAwningWidth);
                    FlagPropertyValue(PROPNAME_FrontAwningHeight);
                    OnPropertyChanged(PROPNAME_FrontAwningHeight);

                    FlagPropertyValue(PROPNAME_RearAwningType);
                    OnPropertyChanged(PROPNAME_RearAwningType);
                    FlagPropertyValue(PROPNAME_RearAwningWidth);
                    OnPropertyChanged(PROPNAME_RearAwningWidth);
                    FlagPropertyValue(PROPNAME_RearAwningHeight);
                    OnPropertyChanged(PROPNAME_RearAwningHeight);

                    RefreshIsValid();
                }
            }
        }


        public bool WindCodeIsValid
        {
            get { return this.IsPropertyValid(PROPNAME_WindCode); }
        }


        public bool WallOptionsAreEnabled
        {
            get { return this.WindCodeIsValid && this.BuildingIsEnclosed; }
        }

        public bool AwningIsAllowed
        {
            get
            {
                var windCode = this.WindCode;
                if (windCode == null)
                    return false;

                var windCodeSettings = this.WindCode.Settings;
                if (windCodeSettings == null)
                    return false;

                return windCodeSettings.AwningIsAllowed;
            }
        }



        protected override bool DoGetIsValid()
        {
            // STEP 1: Validate common properties
                foreach (
                    string propertyname in new string[]
                    {
                        PROPNAME_WindCode, 
                        PROPNAME_BuildingRoofPitch, 
                        PROPNAME_BuildingLength, 
                        PROPNAME_BuildingWidth, 
                        PROPNAME_BuildingHeight, 
                        PROPNAME_BuildingBayCount, 
                        PROPNAME_RoofProfile, 
                        PROPNAME_RoofFinish, 
                        PROPNAME_GutterProfile, 
                        PROPNAME_GutterFinish,

                        PROPNAME_DownpipeProfile, 
                        PROPNAME_DownpipeFinish,

                        PROPNAME_WallProfile,
                        PROPNAME_WallFinish
                    }
                    )
                {
                    if (!DoGetIsPropertyValid(propertyname))
                        return false;
                }

            // STEP 2: Validate optional properties
                if (this.FrontAwningType != BuildingDetailsAwningType.None)
                {
                    if (!DoGetIsPropertyValid(PROPNAME_FrontAwningWidth))
                        return false;

                    if (!DoGetIsPropertyValid(PROPNAME_FrontAwningIsEnclosed))
                        return false;

                    if (this.FrontAwningType == BuildingDetailsAwningType.Barn && !DoGetIsPropertyValid(PROPNAME_FrontAwningHeight))
                        return false;
                }

                if (this.RearAwningType != BuildingDetailsAwningType.None && this.RearAwningType != BuildingDetailsAwningType.SameAsFront)
                {
                    if (!DoGetIsPropertyValid(PROPNAME_RearAwningWidth))
                        return false;

                    if (!DoGetIsPropertyValid(PROPNAME_RearAwningIsEnclosed))
                        return false;

                    if (this.RearAwningType == BuildingDetailsAwningType.Barn && !DoGetIsPropertyValid(PROPNAME_RearAwningHeight))
                        return false;
                }

                //if (this.BuildingIsEnclosed)
                //{
                //    if (!DoGetIsPropertyValid(PROPNAME_WallProfile))
                //        return false;

                //    if (!DoGetIsPropertyValid(PROPNAME_WallFinish))
                //        return false;
                //}

            // RETURN: VALID (all tests passed)
            return true;
        }


        public IEnumerable<Image> BuildingPreviewImage
        {
            get
            {
                var result = new List<Image>();

                // Add images for rear awning (if selected)
                switch (this.RearAwningTypeEffective)
                {
                    case BuildingDetailsAwningType.Standard:
                        result.Add(new Image() { Source = App.Current.FindResource("img_buildingpreview_awning_rear_std") as DrawingImage });
                        if (this.RearAwningIsEnclosed)
                            result.Add(new Image() { Source = App.Current.FindResource("img_buildingpreview_awning_rear_std_walls") as DrawingImage });
                        break;

                    case BuildingDetailsAwningType.Barn:
                        result.Add(new Image() { Source = App.Current.FindResource("img_buildingpreview_awning_rear_barn") as DrawingImage });
                        if (this.RearAwningIsEnclosed)
                            result.Add(new Image() { Source = App.Current.FindResource("img_buildingpreview_awning_rear_barn_walls") as DrawingImage });
                        break;
                }

                // Add base image (core building)
                result.Add(new Image() { Source = App.Current.FindResource("img_buildingpreview_building") as DrawingImage });

                // Overlay building walls if selected
                if (this.BuildingIsEnclosed)
                    result.Add(new Image() { Source = App.Current.FindResource("img_buildingpreview_building_walls") as DrawingImage });

                // Add images for front awning (if selected)
                switch (this.FrontAwningType)
                {
                    case BuildingDetailsAwningType.Standard:
                        result.Add(new Image() { Source = App.Current.FindResource("img_buildingpreview_awning_front_std") as DrawingImage });
                        if (this.FrontAwningIsEnclosed)
                            result.Add(new Image() { Source = App.Current.FindResource("img_buildingpreview_awning_front_std_walls") as DrawingImage });
                        break;

                    case BuildingDetailsAwningType.Barn:
                        result.Add(new Image() { Source = App.Current.FindResource("img_buildingpreview_awning_front_barn") as DrawingImage });
                        if (this.FrontAwningIsEnclosed)
                            result.Add(new Image() { Source = App.Current.FindResource("img_buildingpreview_awning_front_barn_walls") as DrawingImage });
                        break;
                }


                return new ReadOnlyCollection<Image>(result);
            }
        }

        public bool BuildingIsEnclosed
        {
            get { return _buildingIsEnclosed; }
            set
            {
                if (!AssignPropertyValue(PROPNAME_BuildingIsEnclosed, value, ref _buildingIsEnclosed))
                    return;

                // Update linked properties (awnings can only be enclosed if the core building is also enclosed)
                if (!_buildingIsEnclosed)
                {
                    this.FrontAwningIsEnclosed = false;
                    this.RearAwningIsEnclosed = false;
                }

                OnPropertyChanged("BuildingPreviewImage");
                OnPropertyChanged("WallOptionsAreEnabled");

                FlagPropertyValue(PROPNAME_WallProfile);
                OnPropertyChanged(PROPNAME_WallProfile);
                FlagPropertyValue(PROPNAME_WallFinish);
                OnPropertyChanged(PROPNAME_WallFinish);

                // Update inherited finish for downpipe
                this.RefreshDownpipeOptions();

                RefreshIsValid();
            }
        }



        public string BuildingLength
        {
            get { return GetPropertyDisplayValue(_buildingLength, this.BuildingLengthValue.ToString(CultureInfo.CurrentUICulture)); }
            set { AssignPropertyValue(PROPNAME_BuildingLength, value, ref _buildingLength, this.BuildingLengthValue.ToString(CultureInfo.CurrentUICulture)); }
        }
        public int BuildingLengthValue 
        {
            get { return _buildingLengthValue; }
            set
            {
                if (_buildingLengthValue == value)
                    return;

                _buildingLengthValue = value; 

                ////TODO: Flag warning/error prompt
                ////Cap the entry automatically if it's beyond the min/max limit
                //if (_buildingLengthValue < this.Validator.Param_BuildingLengthMin)   //Building length has only a min limit
                //    _buildingLengthValue = (int)this.Validator.Param_BuildingLengthMin;

                //Adjust the Min/MaxBays allowed and the current number of bays
                this.BuildingMinBays = this.Validator.GetMinimumBayCount(
                                            this._buildingLengthValue,
                                            this._buildingWidthValue,
                                            this._buildingHeightValue, 
                                            WallAlignment.Outside,
                                            WallAlignment.Outside
                                        );


                this.BuildingMaxBays = this.Validator.GetMaximumBayCount(
                                            this._buildingLengthValue,
                                            this._buildingWidthValue,
                                            this._buildingHeightValue,
                                            WallAlignment.Outside,
                                            WallAlignment.Outside
                                        );


                //YingZ: Resetting the current value in the bay count spinner control
                //This *MUST* be done after both the new Min and Max limit has been set.
                //Otherwise, if we set the 'Value' of the spinner control when the Min is larger than Max, a
                //stack over flow exception will be thrown.
                FlagPropertyValue(PROPNAME_BuildingBayCount);
                if (!IsPropertyValid(PROPNAME_BuildingBayCount) || (BuildingBayCountValue < BuildingMinBays))
                {
                    this.BuildingBayCountValue = BuildingMinBays;
                    FlagPropertyValue(PROPNAME_BuildingBayCount);
                }
                else if (BuildingBayCountValue > BuildingMaxBays)
                {
                    this.BuildingBayCountValue = BuildingMaxBays;
                }
                OnPropertyChanged(PROPNAME_BuildingBayCount);
                    

                OnPropertyChanged("BuildingLengthValue");
                this._buildingLength = null;
                OnPropertyChanged(PROPNAME_BuildingLength);
            }
        }


        public string BuildingWidth
        {
            get { return GetPropertyDisplayValue(_buildingWidth, this.BuildingWidthValue.ToString(CultureInfo.CurrentUICulture)); }
            set { AssignPropertyValue(PROPNAME_BuildingWidth, value, ref _buildingWidth, this.BuildingWidthValue.ToString(CultureInfo.CurrentUICulture)); }
        }
        public int BuildingWidthValue
        {
            get { return _buildingWidthValue; }
            set
            {
                if (_buildingWidthValue == value) 
                    return;

                //TODO: Flag warning/error prompt
                //Cap the entry automatically if it's beyond the min/max limit
                //if (value < this.Validator.Param_BuildingWidthMin)
                //    _buildingWidthValue = (int)this.Validator.Param_BuildingWidthMin;
                //else if (value > this.Validator.Param_BuildingWidthMax)
                //    _buildingWidthValue = (int)this.Validator.Param_BuildingWidthMax;
                //else
                _buildingWidthValue = value;

                OnPropertyChanged("BuildingWidthValue");
                this._buildingWidth = null;
                OnPropertyChanged(PROPNAME_BuildingWidth);
            }
        }


        public string BuildingHeight
        {
            get { return GetPropertyDisplayValue(_buildingHeight, this.BuildingHeightValue.ToString(CultureInfo.CurrentUICulture)); }
            set { AssignPropertyValue(PROPNAME_BuildingHeight, value, ref _buildingHeight, this.BuildingHeightValue.ToString(CultureInfo.CurrentUICulture)); }
        }
        public int BuildingHeightValue
        {
            get { return _buildingHeightValue; }
            set
            {
                if (_buildingHeightValue == value)
                    return;

                ////TODO: Flag warning/error prompt
                ////Cap the entry automatically if it's beyond the min/max limit
                //if (value < this.Validator.Param_BuildingHeightMin)
                //    _buildingHeightValue = (int)this.Validator.Param_BuildingHeightMin;
                //else if (value > this.Validator.Param_BuildingHeightMax)
                //    _buildingHeightValue = (int)this.Validator.Param_BuildingHeightMax;
                //else
                
                _buildingHeightValue = value;

                double frontAwningWidth = FrontAwningWidthValue;
                double frontAwningHeight = FrontAwningHeightValue;
                this.Validator.CapBarnAwningWidth(BuildingHeightValue, AwningRoofPitch, ref frontAwningWidth, ref frontAwningHeight, raiseExceptions: false);
                this.Validator.CapBarnAwningHeight(BuildingHeightValue, AwningRoofPitch, ref frontAwningWidth, ref frontAwningHeight, raiseExceptions:false);
                FrontAwningWidthValue = (int)frontAwningWidth;
                FrontAwningHeightValue = (int)frontAwningHeight;

                double rearAwningWidth = RearAwningWidthValue;
                double rearAwningHeight = RearAwningHeightValue;
                this.Validator.CapBarnAwningWidth(BuildingHeightValue, AwningRoofPitch, ref rearAwningWidth, ref rearAwningHeight, raiseExceptions: false);
                this.Validator.CapBarnAwningHeight(BuildingHeightValue, AwningRoofPitch, ref rearAwningWidth, ref rearAwningHeight, raiseExceptions: false);
                RearAwningWidthValue = (int)rearAwningWidth;
                RearAwningHeightValue = (int)rearAwningHeight;

                OnPropertyChanged("BuildingHeightValue");
                OnPropertyChanged(PROPNAME_BuildingHeight);
                this._buildingHeight = null;
                OnPropertyChanged("BuildingPreviewImage");
            }
        }


        public string BuildingBayCount
        {
            get { return GetPropertyDisplayValue(_buildingBayCount, this.BuildingBayCountValue.ToString(CultureInfo.CurrentUICulture)); }
            set { AssignPropertyValue(PROPNAME_BuildingBayCount, value, ref _buildingBayCount, this.BuildingBayCountValue.ToString(CultureInfo.CurrentUICulture)); }
        }
        public int BuildingBayCountValue
        {
            get { return _buildingBayCountValue; }
            set
            {
                if (_buildingBayCountValue == value)
                    return;

                _buildingBayCountValue = value;

                OnPropertyChanged("BuildingBayCountValue");
                this._buildingBayCount = null;
                OnPropertyChanged(PROPNAME_BuildingBayCount);
            }
        }

        public int BuildingMinBays
        {
            get { return _buildingMinBays; }
            private set
            {
                if (_buildingMinBays == value) 
                    return;

                _buildingMinBays = value;

                OnPropertyChanged("BuildingMinBays");
            }
        }
        public int BuildingMaxBays
        {
            get { return _buildingMaxBays; }
            private set
            {
                if (_buildingMaxBays == value) 
                    return;

                _buildingMaxBays = value;
                    
                OnPropertyChanged("BuildingMaxBays");
            }
        }

        public List<int> RoofPitchOptions
        {
            get
            {
                if (!this.WindCodeIsValid)
                {
                    return new List<int>();                    
                }

                return new List<int>(this.WindCode.Settings.RoofPitchesAvailable.GetValuesAs<int>());
            }
        }

        
        public int? BuildingRoofPitch
        {
            get { return _buildingRoofPitch; }
            set
            {
                AssignPropertyValue(PROPNAME_BuildingRoofPitch, value, ref _buildingRoofPitch);
            }
        }

        public BuildingDetailsAwningType FrontAwningType 
        {
            get { return _frontAwningType; }
            set
            {
                if (!AssignPropertyValue(PROPNAME_FrontAwningType, value, ref _frontAwningType))
                    return;

                if (this.RearAwningType == BuildingDetailsAwningType.SameAsFront)
                {
                    OnPropertyChanged("RearAwningTypeEffective");
                }

                OnPropertyChanged("BuildingPreviewImage");
                RefreshIsValid();
            }
        }


        public EnumValueInfo<BuildingDetailsAwningType>[] FrontAwningTypeOptions
        {
            get
            {
                return new []
                {
                    new EnumValueInfo<BuildingDetailsAwningType>(BuildingDetailsAwningType.None),
                    new EnumValueInfo<BuildingDetailsAwningType>(BuildingDetailsAwningType.Standard),
                    new EnumValueInfo<BuildingDetailsAwningType>(BuildingDetailsAwningType.Barn)
                };
            }
        }

        public EnumValueInfo<BuildingDetailsAwningType>[] RearAwningTypeOptions
        {
            get
            {
                return new []
                {
                    new EnumValueInfo<BuildingDetailsAwningType>(BuildingDetailsAwningType.None),
                    new EnumValueInfo<BuildingDetailsAwningType>(BuildingDetailsAwningType.Standard),
                    new EnumValueInfo<BuildingDetailsAwningType>(BuildingDetailsAwningType.Barn),
                    new EnumValueInfo<BuildingDetailsAwningType>(BuildingDetailsAwningType.SameAsFront),
                };
            }
        }



        public BuildingDetailsAwningType RearAwningTypeEffective
        {
            get
            {
                return (this.RearAwningType == BuildingDetailsAwningType.SameAsFront)
                                                                  ? this.FrontAwningType
                                                                  : this.RearAwningType;
            }
        }

        public BuildingDetailsAwningType RearAwningType
        {
            get { return _rearAwningType; }
            set
            {
                if (!AssignPropertyValue(PROPNAME_RearAwningType, value, ref _rearAwningType))
                    return;

                OnPropertyChanged("BuildingPreviewImage");

                OnPropertyChanged("RearAwningTypeEffective");
                OnPropertyChanged("RearAwningWidthIsEnabled");
                OnPropertyChanged("RearAwningHeightIsEnabled");

                ValidatePropertyValue(PROPNAME_RearAwningHeight);
                OnPropertyChanged(PROPNAME_RearAwningHeight);
                ValidatePropertyValue(PROPNAME_RearAwningWidth);
                OnPropertyChanged(PROPNAME_RearAwningWidth);

                RefreshIsValid();
            }
        }


        public string FrontAwningWidth
        {
            get { return GetPropertyDisplayValue(_frontAwningWidth, this.FrontAwningWidthValue.ToString(CultureInfo.CurrentUICulture)); }
            set { AssignPropertyValue(PROPNAME_FrontAwningWidth, value, ref _frontAwningWidth, this.FrontAwningWidthValue.ToString(CultureInfo.CurrentUICulture)); }
        }
        public int FrontAwningWidthValue
        {
            get { return _frontAwningWidthValue; }
            set
            {
                if (_frontAwningWidthValue == value) 
                    return;

                //TODO: Flag warning/error prompt
                //Cap the entry automatically if it's beyond the min/max limit
                double width = value;
                double height = FrontAwningHeightValue;
                this.Validator.CapBarnAwningWidth(BuildingHeightValue, AwningRoofPitch, ref width, ref height, raiseExceptions: false);
                _frontAwningWidthValue = (int)width;
                FrontAwningHeightValue = (int)height;

                OnPropertyChanged("FrontAwningWidthValue");
                OnPropertyChanged(PROPNAME_FrontAwningWidth);

                if (this.RearAwningType == BuildingDetailsAwningType.SameAsFront)
                {
                    OnPropertyChanged("RearAwningWidthValue");
                    ValidatePropertyValue(PROPNAME_RearAwningWidth);
                    OnPropertyChanged(PROPNAME_RearAwningWidth);                    
                }
            }
        }


        public bool RearAwningWidthIsEnabled
        {
            get
            {
                return
                    this.RearAwningType != BuildingDetailsAwningType.None
                    && this.RearAwningType != BuildingDetailsAwningType.SameAsFront
                    && this.WindCodeIsValid;
            }
        }

        public string RearAwningWidth
        {
            get 
            { 
                return (this.RearAwningType == BuildingDetailsAwningType.SameAsFront)
                    ? GetPropertyDisplayValue(_frontAwningWidth, this.FrontAwningWidthValue.ToString(CultureInfo.CurrentUICulture))
                    : GetPropertyDisplayValue(_rearAwningWidth, this.RearAwningWidthValue.ToString(CultureInfo.CurrentUICulture)); 
            }
            set { AssignPropertyValue(PROPNAME_RearAwningWidth, value, ref _rearAwningWidth, this.RearAwningWidthValue.ToString(CultureInfo.CurrentUICulture)); }
        }
        public int RearAwningWidthValue
        {
            get { return _rearAwningWidthValue; }
            set
            {
                if (_rearAwningWidthValue == value)
                    return;

                //TODO: Flag warning/error prompt
                //Cap the entry automatically if it's beyond the min/max limit
                double width = value;
                double height = this.RearAwningHeightValue;
                this.Validator.CapBarnAwningWidth(BuildingHeightValue, AwningRoofPitch, ref width, ref height, raiseExceptions: false);
                this._rearAwningWidthValue = (int)width;
                this.RearAwningHeightValue = (int)height;

                OnPropertyChanged("RearAwningWidthValue");
                ValidatePropertyValue(PROPNAME_RearAwningWidth);
                OnPropertyChanged(PROPNAME_RearAwningWidth);

                
            }
        }
        public int RearAwningWidthValueEffective
        {
            get
            {
                return this.RearAwningType == BuildingDetailsAwningType.SameAsFront
                           ? this.FrontAwningWidthValue
                           : this.RearAwningWidthValue;
            }
        }





        public string FrontAwningHeight
        {
            get { return GetPropertyDisplayValue(_frontAwningHeight, this.FrontAwningHeightValue.ToString(CultureInfo.CurrentUICulture)); }
            set { AssignPropertyValue(PROPNAME_FrontAwningHeight, value, ref _frontAwningHeight, this.FrontAwningHeightValue.ToString(CultureInfo.CurrentUICulture)); }
        }
        public int FrontAwningHeightValue
        {
            get { return _frontAwningHeightValue; }
            set
            {
                if (_frontAwningHeightValue == value) 
                    return;

                //TODO: Flag warning/error prompt
                //Cap the entry automatically if it's beyond the min/max limit
                double width = this.FrontAwningWidthValue;
                double height = value;
                this.Validator.CapBarnAwningHeight(BuildingHeightValue, AwningRoofPitch, ref width, ref height, raiseExceptions: false);
                this.FrontAwningWidthValue = (int)width;
                this._frontAwningHeightValue = (int)height;

                OnPropertyChanged("FrontAwningHeightValue");
                OnPropertyChanged(PROPNAME_FrontAwningHeight);

                if (this.RearAwningType == BuildingDetailsAwningType.SameAsFront)
                {
                    OnPropertyChanged("RearAwningHeightValue");
                    ValidatePropertyValue(PROPNAME_RearAwningHeight);
                    OnPropertyChanged(PROPNAME_RearAwningHeight);
                }
            }
        }





        public bool RearAwningHeightIsEnabled
        {
            get
            {
                return this.RearAwningWidthIsEnabled && this.RearAwningType == BuildingDetailsAwningType.Barn;
            }
        }

        public string RearAwningHeight
        {
            get 
            { 
                return (this.RearAwningType == BuildingDetailsAwningType.SameAsFront)
                    ? GetPropertyDisplayValue(_frontAwningHeight, this.FrontAwningHeightValue.ToString(CultureInfo.CurrentUICulture))
                    : GetPropertyDisplayValue(_rearAwningHeight, this.RearAwningHeightValue.ToString(CultureInfo.CurrentUICulture)); 
            }
            set { AssignPropertyValue(PROPNAME_RearAwningHeight, value, ref _rearAwningHeight, this.RearAwningHeightValue.ToString(CultureInfo.CurrentUICulture)); }
        }
        public int RearAwningHeightValue
        {
            get { return _rearAwningHeightValue; }
            set
            {
                if (_rearAwningHeightValue == value)
                    return;

                //TODO: Flag warning/error prompt
                //Cap the entry automatically if it's beyond the min/max limit
                double width = this.RearAwningWidthValue;
                double height = value;
                this.Validator.CapBarnAwningHeight(BuildingHeightValue, AwningRoofPitch, ref width, ref height, raiseExceptions:false);
                this.RearAwningWidthValue = (int)width;
                this._rearAwningHeightValue = (int)height;

                OnPropertyChanged("RearAwningHeightValue");
                ValidatePropertyValue(PROPNAME_RearAwningHeight);
                OnPropertyChanged(PROPNAME_RearAwningHeight);
            }
        }
        public int RearAwningHeightValueEffective
        {
            get
            {
                return this.RearAwningType == BuildingDetailsAwningType.SameAsFront
                           ? this.FrontAwningHeightValue
                           : this.RearAwningHeightValue;
            }
        }


        private Guttering _gutterProfile;
        public Guttering GutterProfile
        {
            get { return _gutterProfile; }
            set
            {
                if (!AssignPropertyValue(PROPNAME_GutterProfile, value, ref _gutterProfile))
                    return;

                FlagPropertyValue(PROPNAME_GutterFinish, refreshIsValid:true, refreshBindings:true);
            }
        }

        public Guttering GutterProfileEffective
        {
            get
            {
                var result = this.GutterProfile;
                return (result == this.GutterNotFittedOption) ? null : result;
            }
        }

        private MetalFinish _gutterFinish;
        private MetalFinish _gutterFinishInheritable;
        public MetalFinish GutterFinish
        {
            get
            {
                return _gutterFinish;
            }
            set 
            { 
                if (AssignPropertyValue(PROPNAME_GutterFinish, value, ref _gutterFinish))
                {
                    RefreshGutterFinishInheritable();
                } 
            }            
        }
        protected void RefreshGutterFinishInheritable()
        {
            // Propagate inheritable value to dependent properties
            _gutterFinishInheritable = GetInheritedEntity(MetalFinish.EntityType.CMF_CLASSID, _gutterFinish,
                                                          titlePropertyName: "Meta.Title",
                                                          inheritableValueTitleTemplate: "Same as Gutter",
                                                          nullTitle: "Nothing Selected!");

            // Barge Cap Finish
            this.BargeCapFinishOptions[0] = new EntityOptionWrapper<MetalFinish>(_gutterFinishInheritable);
            if (Entity.EntityReferencesAreEqual(_bargeCapFinish, _gutterFinishInheritable) && _bargeCapFinish != _gutterFinishInheritable)
                this.BargeCapFinish = _gutterFinishInheritable;
            if (_bargeCapFinish == null && _gutterFinishInheritable != null && _gutterFinishInheritable.Id == Entity.InheritedValueEntityId)
                this.BargeCapFinish = _gutterFinishInheritable;

            // Downpipe Finish
            this.RefreshDownpipeOptions();
        }

        private MetalFinish _bargeCapFinish;
        public MetalFinish BargeCapFinish
        {
            get
            {
                return _bargeCapFinish;
            }
            set { AssignPropertyValue(PROPNAME_BargeCapFinish, value, ref _bargeCapFinish); }
        }



        public Downpipe DownpipeProfileEffective
        {
            get
            {
                var result = this.DownpipeProfile;
                return (result == this.DownpipeNotFittedOption) ? null : result;
            }
        }


        private Downpipe _downpipeProfile;
        public Downpipe DownpipeProfile
        {
            get { return _downpipeProfile; }
            set { AssignPropertyValue(PROPNAME_DownpipeProfile, value, ref _downpipeProfile); }
        }






        private MetalFinish _downpipeFinish;
        public MetalFinish DownpipeFinish
        {
            get
            {
                return _downpipeFinish;
            }
            set { AssignPropertyValue(PROPNAME_DownpipeFinish, value, ref _downpipeFinish); }
        }



        public SheetMetal RoofProfile
        {
            get { return _roofProfile; }
            set { AssignPropertyValue(PROPNAME_RoofProfile, value, ref _roofProfile); }
        }
        public MetalFinish RoofFinish
        {
            get
            {
                return _roofFinish;
            }
            set { AssignPropertyValue(PROPNAME_RoofFinish, value, ref _roofFinish); }
        }


        protected CMFEnvironment Environment
        {
            get
            {
                return this.ModelNative != null ? this.ModelNative.Environment : null;
            }
        }

        protected IList<T> GetEntities<T>(Guid classId) 
            where T : Entity
        {


            var env = this.ModelNative != null ? this.ModelNative.Environment : null;
            if (env == null)
                return new T[0];

            var result = env.Entities.GetEntitiesAs<T>(env.Root, env.Classes[classId]);
            return result;
        }

        private Guttering _gutterNotFittedOption;
        public Guttering GutterNotFittedOption
        {
            get
            {
                if (_gutterNotFittedOption == null)
                {
                    var env = this.Environment;
                    if (env != null)
                    {
                        _gutterNotFittedOption = new Guttering(env)
                        {
                            Id = Entity.InheritedValueEntityId, 
                            InitialState = ObjectInitState.Virtual, 
                            Title = "No Gutters Fitted"
                        };
                    }
                }
                
                return _gutterNotFittedOption;
            }
        }

        public IList<Guttering> GutterProfileOptions
        {
            get
            {
                var result = new List<Guttering>();
                result.Add(this.GutterNotFittedOption);
                result.AddRange(GetEntities<Guttering>(Guttering.EntityType.CMF_ClassId));

                return result.AsReadOnly();
            }
        }

        public IList<MetalFinish> GutterFinishOptions
        {
            get { return GetEntities<MetalFinish>(MetalFinish.EntityType.CMF_CLASSID); }
        }



        private Downpipe _downpipeNotFittedOption;
        public Downpipe DownpipeNotFittedOption
        {
            get
            {
                if (_downpipeNotFittedOption == null)
                {
                    var env = this.Environment;
                    if (env != null)
                    {
                        _downpipeNotFittedOption = new Downpipe(env)
                        {
                            Id = Entity.InheritedValueEntityId,
                            InitialState = ObjectInitState.Virtual,
                            Title = "No Downpipes Fitted"
                        };
                    }
                }

                return _downpipeNotFittedOption;
            }
        }



        public IList<Downpipe> DownpipeProfileOptions
        {
            get
            {
                var result = new List<Downpipe>();
                result.Add(this.DownpipeNotFittedOption);
                result.AddRange(GetEntities<Downpipe>(Downpipe.EntityType.CMF_ClassId));

                return result.AsReadOnly();
            }
        }




        private ObservableCollection<EntityOptionWrapper<MetalFinish>> _bargeCapFinishOptions;
        public ObservableCollection<EntityOptionWrapper<MetalFinish>> BargeCapFinishOptions
        {
            get
            {
                return _bargeCapFinishOptions ??
                       (_bargeCapFinishOptions = GetOptions(MetalFinish.EntityType.CMF_CLASSID, _gutterFinishInheritable, "Same as Gutter"));
            }
        }


        private ObservableCollection<EntityOptionWrapper<MetalFinish>> _downpipeFinishOptions;
        public ObservableCollection<EntityOptionWrapper<MetalFinish>> DownpipeFinishOptions
        {
            get
            {
                if (_downpipeFinishOptions == null)
                {
                    _downpipeFinishOptions = (this.BuildingIsEnclosed)
                        ? GetOptions(MetalFinish.EntityType.CMF_CLASSID, _wallFinishInheritable, "Same as Wall")
                        : GetOptions(MetalFinish.EntityType.CMF_CLASSID, _gutterFinishInheritable, "Same as Gutter");
                }

                return _downpipeFinishOptions;
            }
        }

        /// <summary>
        /// Refreshes the inheritable downpipe finish option
        /// </summary>
        private void RefreshDownpipeOptions()
        {
            MetalFinish inheritableFinish;

            // Determine which finish should be inheritable
                inheritableFinish = (this.BuildingIsEnclosed) ? _wallFinishInheritable : _gutterFinishInheritable;

            // Update current "inherit" option
                string title = null;
                if (inheritableFinish == null)
                    title = (this.BuildingIsEnclosed) ? "Same as Wall" : "Same as Gutter";

                this.DownpipeFinishOptions[0] = new EntityOptionWrapper<MetalFinish>(inheritableFinish, title);

            // Update current selection to new inheritable option, regardless of which previous value was being inherited
                bool isInherited = Entity.EntityReferencesAreEqual(_downpipeFinish, _wallFinishInheritable) ||
                                   Entity.EntityReferencesAreEqual(_downpipeFinish, _gutterFinishInheritable) ||
                                   _downpipeFinish == null;

                if (isInherited)
                    this.DownpipeFinish = inheritableFinish;
        }





        protected T GetInheritedEntity<T>(Guid entityClassId, T inheritableValue, string titlePropertyName = "Meta.Title", string inheritableValueTitleTemplate = "Default ({0})", string nullTitle = "None Selected") 
            where T : Entity
        {
            var env = this.ModelNative != null ? this.ModelNative.Environment : null;
            if (env == null)
                return null;

            return Entity.GetInheritedEntity<T>(env, entityClassId,
                                                          inheritableValue, titlePropertyName: titlePropertyName,
                                                          titleTemplate: inheritableValueTitleTemplate,
                                                          nullTitle: nullTitle,
                                                          forceRefresh: true
                                                          );
        }

        protected EntityOptionWrapper<T>[] GetOptions<T>(Guid entityClassId, ref T inheritableValueField, T inheritableValue, string titlePropertyName = "Meta.Title", string inheritableValueTitleTemplate = "Default ({0})", string nullTitle = "None Selected") 
            where T : Entity
        {
            var env = this.ModelNative != null ? this.ModelNative.Environment : null;
            if (env == null)
                return new EntityOptionWrapper<T>[0];

            T defaultValue = Entity.GetInheritedEntity<T>(ref inheritableValueField, env, entityClassId,
                                                          inheritableValue, titlePropertyName: titlePropertyName,
                                                          titleTemplate: inheritableValueTitleTemplate,
                                                          nullTitle: nullTitle, 
                                                          forceRefresh:true
                                                          );

            return EntityOptionWrapper<T>.GetEntityOptions(
                env.Classes[entityClassId],
                true,
                defaultValue,
                null
            ); 
        }

        protected ObservableCollection<EntityOptionWrapper<T>> GetOptions<T>(Guid entityClassId, T defaultValue, string nullTitle)
            where T : Entity
        {
            var env = this.ModelNative != null ? this.ModelNative.Environment : null;
            if (env == null)
                return null;

            string defaultTitle = defaultValue != null ? null : nullTitle;

            return new ObservableCollection<EntityOptionWrapper<T>>(
                EntityOptionWrapper<T>.GetEntityOptions(
                    env.Classes[entityClassId],
                    true,
                    defaultValue,
                    defaultTitle
                    )
            );
        }


        public IList<SheetMetal> RoofProfileOptions
        {
            get
            {
                if (!this.WindCodeIsValid)
                {
                    return new SheetMetal[0];
                }

                return this.WindCode.Settings.RoofMaterialConstraints;
            }
        }

        public IList<MetalFinish> RoofFinishOptions
        {
            get { return GetEntities<MetalFinish>(MetalFinish.EntityType.CMF_CLASSID); }
        }


        public SheetMetal WallProfile
        {
            get { return _wallProfile; }
            set { AssignPropertyValue(PROPNAME_WallProfile, value, ref _wallProfile); }
        }


        private MetalFinish _wallFinishInheritable;
        public MetalFinish WallFinish
        {
            get
            {
                return _wallFinish;
            }
            set 
            { 
                if (AssignPropertyValue(PROPNAME_WallFinish, value, ref _wallFinish))
                {
                    RefreshWallFinishInheritable();
                } 
            }
        }
        protected void RefreshWallFinishInheritable()
        {
            // Propagate inheritable value to dependent properties
            _wallFinishInheritable = GetInheritedEntity(MetalFinish.EntityType.CMF_CLASSID, _wallFinish,
                                                          titlePropertyName: "Meta.Title",
                                                          inheritableValueTitleTemplate: "Same as Wall",
                                                          nullTitle: "Nothing Selected!");

            // Update Flashing Finish Options and Opening Finish if it is inheriting from this property
            this.FlashingFinishOptions[0] = new EntityOptionWrapper<MetalFinish>(_wallFinishInheritable);
            if (Entity.EntityReferencesAreEqual(_flashingFinish, _wallFinishInheritable) && _flashingFinish != _wallFinishInheritable)
                this.FlashingFinish = _wallFinishInheritable;
            if (_flashingFinish == null && _wallFinishInheritable != null && _wallFinishInheritable.Id == Entity.InheritedValueEntityId)
                this.FlashingFinish = _wallFinishInheritable;

            // Update Opening Finish Options and Opening Finish if it is inheriting from this property
            this.OpeningFinishOptions[0] = new EntityOptionWrapper<MetalFinish>(_wallFinishInheritable);
            if (Entity.EntityReferencesAreEqual(_openingFinish, _wallFinishInheritable) && _openingFinish != _wallFinishInheritable)
                this.OpeningFinish = _wallFinishInheritable;
            if (_openingFinish == null && _wallFinishInheritable != null && _wallFinishInheritable.Id == Entity.InheritedValueEntityId)
                this.OpeningFinish = _wallFinishInheritable;

            // Update downpipe finish if downpipe is inheriting from wall
            this.RefreshDownpipeOptions();
        }



        public IList<SheetMetal> WallProfileOptions
        {
            get
            {
                if (!this.WindCodeIsValid)
                {
                    return new SheetMetal[0];
                }

                return this.WindCode.Settings.WallMaterialConstraints;
            }
        }

        public IList<MetalFinish> WallFinishOptions
        {
            get { return GetEntities<MetalFinish>(MetalFinish.EntityType.CMF_CLASSID); }
        }


        private MetalFinish _flashingFinish;
        public MetalFinish FlashingFinish
        {
            get { return _flashingFinish; }
            set { AssignPropertyValue(PROPNAME_FlashingFinish, value, ref _flashingFinish); }
        }

        private MetalFinish _openingFinish;
        public MetalFinish OpeningFinish
        {
            get { return _openingFinish; }
            set { AssignPropertyValue(PROPNAME_OpeningFinish, value, ref _openingFinish); }
        }


        private ObservableCollection<EntityOptionWrapper<MetalFinish>> _flashingFinishOptions;
        public ObservableCollection<EntityOptionWrapper<MetalFinish>> FlashingFinishOptions
        {
            get
            {
                return _flashingFinishOptions ??
                       (_flashingFinishOptions = GetOptions(MetalFinish.EntityType.CMF_CLASSID, _wallFinishInheritable, "Same as Wall"));
            }
        }

        private ObservableCollection<EntityOptionWrapper<MetalFinish>> _openingFinishOptions;
        public ObservableCollection<EntityOptionWrapper<MetalFinish>> OpeningFinishOptions
        {
            get
            {
                return _openingFinishOptions ??
                       (_openingFinishOptions = GetOptions(MetalFinish.EntityType.CMF_CLASSID, _wallFinishInheritable, "Same as Wall"));
            }
        }


        

        public bool FrontAwningIsEnclosed
        {
            get { return _frontAwningIsEnclosed; }
            set
            {
                if (!AssignPropertyValue(PROPNAME_FrontAwningIsEnclosed, value, ref _frontAwningIsEnclosed))
                    return;

                OnPropertyChanged("BuildingPreviewImage");
            }
        }

        public bool RearAwningIsEnclosed
        {
            get { return _rearAwningIsEnclosed; }
            set
            {
                if (!AssignPropertyValue(PROPNAME_RearAwningIsEnclosed, value, ref _rearAwningIsEnclosed))
                    return;

                OnPropertyChanged("BuildingPreviewImage");
            }
        }

        //TODO: This should be tied-in with the create wall option and dealt in validator
        public int AwningRoofPitch 
        {
            get { return 3; }
        }


        public override bool UpdateWizardModel()
        {
            // Nothing to do here. Building generation and linking will be done on wizard finish
            return true;
        }

        /// <summary>
        /// Generates a new ForeSite Building from the options specified
        /// </summary>
        public BuildingDesignResource GetBuildingDesign()
        {
            // STEP 1: Validate state and arguments
                if (BuildingRoofPitch == null)
                    throw new InvalidOperationException("Internal Error: Building Roof Pitch is Null");

                BuildingDesignEnvironment environment = this.ModelNative.Environment as BuildingDesignEnvironment;
                if (environment == null)
                    throw new Exception("Internal Error: Cannot create new BuildingDesignResource without a reference to a valid BuildingDesignEnvironment");

                Project srcProject = this.Project;
                if (srcProject == null)
                {
                    throw new Exception("Internal Error: Cannot create new BuildingDesignResource without a Project reference from the parent Wizard Model");
                }
                Domain domain = environment.GetLocalObjectInstance(srcProject.Domain);
                if (domain == null)
                {
                    throw new Exception("Internal Error: Could not get Domain for new Building Design from the parent Wizard Model");
                }

            // STEP 2: Initialise basic building properties
                Building building = new Building(environment)
                {
                    InitialState = ObjectInitState.New,
                    Domain = domain,
                    WindCode = this.WindCode,

                    Length = this.BuildingLengthValue,
                    Width = this.BuildingWidthValue,
                    Height = this.BuildingHeightValue,

                    RoofPitchDegrees = this.BuildingRoofPitch.Value,

                    RoofSheetingProfile = this.RoofProfile,
                    RoofSheetingFinish = this.RoofFinish,

                    GutterProfile = this.GutterProfileEffective,
                    GutterFinish = this.GutterFinish,
                    BargeCapFinish = Entity.IsInheritedOrNull(this.BargeCapFinish) ? null : this.BargeCapFinish,

                    DownpipeProfile = this.DownpipeProfileEffective,
                    DownpipeFinish = Entity.IsInheritedOrNull(this.DownpipeFinish) ? null : this.DownpipeFinish,

                    WallSheetingProfile = this.WallProfile,
                    WallSheetingFinish = this.WallFinish,

                    OpeningFinish = Entity.IsInheritedOrNull(this.OpeningFinish) ? null : this.OpeningFinish,
                    FlashingFinish = Entity.IsInheritedOrNull(this.FlashingFinish) ? null : this.FlashingFinish,
                };

            // STEP 3: Create and link building design
                BuildingDesignResource buildingDesign = new BuildingDesignResource(this.ModelNative.Environment)
                {
                    InitialState = ObjectInitState.New,
                    Title = "New Design",
                    Building = building,
                    Domain = domain,
                };

            // STEP 4: Attach new building to building design environment
                environment.BuildingDesign = buildingDesign;

            // STEP 5: Complete batch edit and trigger formatting of basic building
                environment.BatchEditBegin();
                building.FramesInitialize(this.BuildingBayCountValue + 1);
                environment.BatchEditFinish();

            // STEP 6: Lock overall dimensions
                var lengthDim = building.GetDimensionInstance("Length", null);
                lengthDim.SetIsDimensionLocked(true, PropertySetArgs.SystemSpecifiedValue);

                var widthDim = building.GetDimensionInstance("Width", null);
                widthDim.SetIsDimensionLocked(true, PropertySetArgs.SystemSpecifiedValue);

                var heightDim = building.GetDimensionInstance("Height", null);
                heightDim.SetIsDimensionLocked(true, PropertySetArgs.SystemSpecifiedValue);


            // STEP 7: Add additional building components (walls / awnings etc)
                Command command = null;
                var seqCommand = new SequenceCommand("Create building options sequence", "Create building options sequence", building.Environment);

                // 7a) Walls in main building
                    if (this.BuildingIsEnclosed)
                    {
                        //Rear
                        if (!RearAwningIsEnclosed)
                        {
                            command = new WallCreateSequenceCommand("Create rear wall",
                                                                    "Create rear wall as part of the enclose building option",
                                                                    building,
                                                                    0,
                                                                    building.Frames.Count - 1,
                                                                    building.GridlineRear.Name,
                                                                    building.GridlineRear.Name,
                                                                    building.Environment.Classes[SideWall.EntityType.CMF_CLASSID],
                                                                    ModelAxisDirection.Rear,
                                                                    WallAlignment.Outside,
                                                                    PropertySetArgs.SystemSpecifiedValue);
                            seqCommand.AddCommand(command);
                        }

                        //Front
                        if (!FrontAwningIsEnclosed)
                        {
                            command = new WallCreateSequenceCommand("Create front wall",
                                                                    "Create front wall as part of the enclose building option",
                                                                    building,
                                                                    0,
                                                                    building.Frames.Count - 1,
                                                                    building.GridlineFront.Name,
                                                                    building.GridlineFront.Name,
                                                                    building.Environment.Classes[SideWall.EntityType.CMF_CLASSID],
                                                                    ModelAxisDirection.Front,
                                                                    WallAlignment.Outside,
                                                                    PropertySetArgs.SystemSpecifiedValue);
                            seqCommand.AddCommand(command);
                        }

                        //Left
                        command = new WallCreateSequenceCommand("Create left wall",
                                                                "Create left wall as part of the enclose building option",
                                                                building,
                                                                0,
                                                                0,
                                                                building.GridlineRear.Name,
                                                                building.GridlineFront.Name,
                                                                building.Environment.Classes[EndWall.EntityType.CMF_CLASSID],
                                                                ModelAxisDirection.Left,
                                                                WallAlignment.Outside,
                                                                PropertySetArgs.SystemSpecifiedValue);
                        seqCommand.AddCommand(command);

                        //Right
                        command = new WallCreateSequenceCommand("Create right wall",
                                                                "Create right wall as part of the enclose building option",
                                                                building,
                                                                building.Frames.Count - 1,
                                                                building.Frames.Count - 1,
                                                                building.GridlineRear.Name,
                                                                building.GridlineFront.Name,
                                                                building.Environment.Classes[EndWall.EntityType.CMF_CLASSID],
                                                                ModelAxisDirection.Right,
                                                                WallAlignment.Outside,
                                                                PropertySetArgs.SystemSpecifiedValue);
                        seqCommand.AddCommand(command);

                    }
                    else
                    {
                        // Building is open: create skirt walls where needed
                            // Front skirt wall
                            if (this.FrontAwningType != BuildingDetailsAwningType.Barn)
                            {
                                seqCommand.AddCommand(building.GetSkirtWallCreateCommand(ModelAxisDirection.Front));
                            }

                            // Rear skirt wall
                            if (this.RearAwningType != BuildingDetailsAwningType.Barn)
                            {
                                seqCommand.AddCommand(building.GetSkirtWallCreateCommand(ModelAxisDirection.Rear));
                            }
                    }

                // 7b) Floor in main building
                    if (this.BuildingIsEnclosed)
                    {
                        var floorSectionTypes = DomainPartsCatalog.GetSupplierPartsAs<SlabFloorSupplierPart>(environment.GetEntityAs<SlabFloorPart>(SlabFloorPart.PartId), building.Domain);
                        SlabFloorSupplierPart floorSectionPart = null;
                        double thickness = double.MaxValue;
                        foreach (var floorSectionPartCandidate in floorSectionTypes)
                        {
                            if (floorSectionPartCandidate.Thickness < thickness)
                            {
                                floorSectionPart = floorSectionPartCandidate;
                                thickness = floorSectionPartCandidate.Thickness;
                            }
                        }

                        if (floorSectionPart != null)
                        {
                            foreach (var region in building.GetFloorSectionRegions())
                            {
                                if (region.CurrentSectionComponents != null)
                                {
                                    // Update existing floor section
                                    foreach (var floorSection in region.CurrentSectionComponents)
                                    {
                                        command = new CMFSimplePropertySetCommand("Add concrete floor to enclosed building", "", floorSection, FloorSection.C_PROPNAME_Definition, floorSectionPart, PropertySetArgs.SystemSpecifiedValue);
                                        seqCommand.AddCommand(command);
                                    }
                                } 
                                else
                                {
                                    // Create floor section
                                    var args = new FloorSectionCreateCommandArgs(region.Anchors, floorSectionPart, 0.0, null);
                                    command = new FloorSectionCreateCommand("Add floor to enclosed building", "", building, args);    
                                    seqCommand.AddCommand(command);
                                }
                            }                            
                        }
                    }


                // 7c) Awnings / Awning Walls
                    //Create (any) awnings
                    switch (FrontAwningType)
                    {
                        case BuildingDetailsAwningType.Standard:
                            command = new AwningCreateSequenceCommand("Create new front standard awning", 
                                                                      "Create awning", 
                                                                      building, 
                                                                      typeof(StandardAwning),
                                                                      0, 
                                                                      BuildingBayCountValue, 
                                                                      FrontAwningWidthValue,
                                                                      FrontAwningHeightValue, ModelAxisDirection.Front, FrontAwningIsEnclosed, false, this.FrontAwningIsEnclosed && this.BuildingIsEnclosed);
                            seqCommand.AddCommand(command);
                            break;

                        case BuildingDetailsAwningType.Barn:
                            command = new AwningCreateSequenceCommand("Create new front barn awning",
                                                                      "Create awning",
                                                                      building,
                                                                      typeof (BarnAwning),
                                                                      0,
                                                                      BuildingBayCountValue,
                                                                      FrontAwningWidthValue,
                                                                      FrontAwningHeightValue, ModelAxisDirection.Front, FrontAwningIsEnclosed, false, this.FrontAwningIsEnclosed && this.BuildingIsEnclosed);
                            seqCommand.AddCommand(command);
                            break;

                        default: //Nothing to do
                            break;
                    }

                    switch (this.RearAwningTypeEffective)
                    {
                        case BuildingDetailsAwningType.Standard:
                            command = new AwningCreateSequenceCommand("Create new rear standard awning", 
                                                              "Create awning",
                                                              building, 
                                                              typeof(StandardAwning),
                                                              0,
                                                              BuildingBayCountValue,
                                                              RearAwningWidthValueEffective,
                                                              RearAwningHeightValueEffective, ModelAxisDirection.Rear, RearAwningIsEnclosed, false, RearAwningIsEnclosed && this.BuildingIsEnclosed);
                            seqCommand.AddCommand(command);
                            break;

                        case BuildingDetailsAwningType.Barn:
                            command = new AwningCreateSequenceCommand("Create new rear barn awning", 
                                                              "Create awning",
                                                              building, 
                                                              typeof(BarnAwning),
                                                              0,
                                                              BuildingBayCountValue,
                                                              RearAwningWidthValueEffective,
                                                              RearAwningHeightValueEffective, ModelAxisDirection.Rear, RearAwningIsEnclosed, false, RearAwningIsEnclosed && this.BuildingIsEnclosed);
                            seqCommand.AddCommand(command);
                            break;

                        default: //Nothing to do
                            break;
                    }

            // STEP 8: Execute un-executed operations
                if (seqCommand.CommandsCount > 0)
                {
                    seqCommand.ExecuteInBatch = true;
                    seqCommand.Execute();
                    //TODO: error handling?
                }


            // RETURN: Reference to created building
            return buildingDesign;
        }


        internal override void OnPageEnter()
        {
            base.OnPageEnter();

            this.SetAssistantContent("Enter Building Details", "Set options for the new building design here. The options you choose here are a starting point - you can change any of these options during the design process. \r\n\r\nClick Finish to save your new project and open your new building design in the building designer.");
        }


        #region ViewModel Implementation

        public override string[] ViewModelPropertyNames
        {
            get
            {
                return new string[] { 
                    PROPNAME_WindCode, 
                    PROPNAME_BuildingRoofPitch,
                    PROPNAME_BuildingLength, 
                    PROPNAME_BuildingWidth, 
                    PROPNAME_BuildingHeight, 
                    PROPNAME_BuildingBayCount, 

                    PROPNAME_RoofProfile,
                    PROPNAME_RoofFinish,

                    PROPNAME_BuildingIsEnclosed, 
                    PROPNAME_WallProfile,
                    PROPNAME_WallFinish,

                    PROPNAME_FrontAwningType, 
                    PROPNAME_FrontAwningWidth, 
                    PROPNAME_FrontAwningHeight, 
                    PROPNAME_FrontAwningIsEnclosed,
                    PROPNAME_RearAwningType, 
                    PROPNAME_RearAwningWidth, 
                    PROPNAME_RearAwningHeight, 
                    PROPNAME_RearAwningIsEnclosed 
                };
            }
        }

        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            switch (propertyName)
            {
                // Text fields have two-step commit
                case PROPNAME_BuildingLength:
                    this.BuildingLengthValue = Converters.ToInt32(this._buildingLength);
                    return true;

                case PROPNAME_BuildingWidth: 
                    this.BuildingWidthValue = Converters.ToInt32(this._buildingWidth);
                    return true;

                case PROPNAME_BuildingHeight: 
                    this.BuildingHeightValue = Converters.ToInt32(this._buildingHeight);
                    return true;

                case PROPNAME_BuildingBayCount:
                    this.BuildingBayCountValue = Converters.ToInt32(this._buildingBayCount);
                    return true;

                case PROPNAME_FrontAwningWidth:
                    this.FrontAwningWidthValue = Converters.ToInt32(this._frontAwningWidth);
                    return true;

                case PROPNAME_FrontAwningHeight:
                    this.FrontAwningHeightValue = Converters.ToInt32(this._frontAwningHeight);
                    return true;

                case PROPNAME_RearAwningWidth:
                    this.RearAwningWidthValue = Converters.ToInt32(this._rearAwningWidth);
                    return true;

                case PROPNAME_RearAwningHeight:
                    this.RearAwningHeightValue = Converters.ToInt32(this._rearAwningHeight);
                    return true;


                case PROPNAME_BuildingIsEnclosed:
                case PROPNAME_FrontAwningType: 
                case PROPNAME_RearAwningType: 
                case PROPNAME_FrontAwningIsEnclosed:
                case PROPNAME_WindCode:
                case PROPNAME_BuildingRoofPitch:
                case PROPNAME_RearAwningIsEnclosed:

                case PROPNAME_RoofProfile:
                case PROPNAME_RoofFinish:

                case PROPNAME_GutterProfile:
                case PROPNAME_GutterFinish:
                case PROPNAME_BargeCapFinish:

                case PROPNAME_DownpipeProfile:
                case PROPNAME_DownpipeFinish:

                case PROPNAME_WallProfile:
                case PROPNAME_WallFinish:

                case PROPNAME_FlashingFinish:
                case PROPNAME_OpeningFinish:
                    return true;

                default:
                    return false;
            }
        }

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            if (!this.WindCodeIsValid)
            {
                switch (propertyName)
                {
                    case PROPNAME_BuildingLength:
                    case PROPNAME_BuildingRoofPitch:
                    case PROPNAME_BuildingWidth:
                    case PROPNAME_BuildingHeight:
                    case PROPNAME_BuildingBayCount:

                    case PROPNAME_RearAwningWidth:
                    case PROPNAME_FrontAwningWidth:
                    case PROPNAME_FrontAwningHeight:
                    case PROPNAME_RearAwningHeight:

                    case PROPNAME_RoofProfile:
                    case PROPNAME_RoofFinish:

                    case PROPNAME_WallProfile:
                    case PROPNAME_WallFinish:

                    case PROPNAME_GutterProfile:
                    case PROPNAME_GutterFinish:

                    case PROPNAME_DownpipeProfile:
                    case PROPNAME_DownpipeFinish:
                        //this.ValidationErrors.AddError(
                        //    propertyName,
                        //    "ERR.INVALID",
                        //    "You must select a valid wind code before you can fill in this field."
                        //);
                        propertyIsValid = true;
                        return true;
                }
            }



            switch (propertyName)
            {
                case PROPNAME_WindCode:
                    propertyIsValid = EntityValidation.Validate(this.ValidationErrors, PROPNAME_WindCode, this.WindCode, emptyIsAllowed: false);
                    if (propertyIsValid)
                    {
                        if  (this.WindCode.Settings == null)
                        {
                            this.ValidationErrors.AddError(
                                propertyName, 
                                "ERR.INVALID", 
                                "The selected wind code does not contain any valid settings. Please choose another wind code."
                            );
                            propertyIsValid = false;
                        }
                    }
                    return true;

                case PROPNAME_BuildingLength:
                    propertyIsValid = 
                        NumericValidation.Validate(
                            errors:this.ValidationErrors,
                            propertyName: propertyName,
                            value:this.BuildingLength, 
                            validValues: this.Validator.BuildingLengthConstraints,
                            emptyIsAllowed: false,
                            fractionIsAllowed: false
                        );
                    return true;

                case PROPNAME_BuildingRoofPitch:
                    propertyIsValid =
                        NumericValidation.Validate(
                            errors:this.ValidationErrors,
                            propertyName: propertyName,
                            value:this.BuildingRoofPitch, 
                            validValues: this.Validator.BuildingRoofPitchConstraints,
                            emptyIsAllowed: false,
                            fractionIsAllowed: false
                        );
                    return true;

                case PROPNAME_BuildingWidth:
                    propertyIsValid =
                        NumericValidation.Validate(
                            errors:this.ValidationErrors, 
                            propertyName: propertyName,
                            value: this.BuildingWidth, 
                            validValues:this.Validator.BuildingSpanConstraints,
                            emptyIsAllowed: false,
                            fractionIsAllowed: false
                        );
                    return true;

                case PROPNAME_BuildingHeight:
                    propertyIsValid =
                        NumericValidation.Validate(
                            errors:this.ValidationErrors, 
                            propertyName: propertyName,
                            value: this.BuildingHeight, 
                            validValues:this.Validator.BuildingHeightConstraints,
                            emptyIsAllowed: false,
                            fractionIsAllowed: false
                        );
                    return true;

                case PROPNAME_BuildingBayCount:
                    propertyIsValid =
                        Resolv.WPF.MVVM.Validation.NumericValidation.Validate(
                            errors:this.ValidationErrors, 
                            propertyName: propertyName,
                            value: this.BuildingBayCount, 
                            emptyIsAllowed: false,
                            fractionIsAllowed: false, 
                            minimumValue: this.BuildingMinBays,
                            maximumValue: this.BuildingMaxBays
                        );
                    return true;

                case PROPNAME_RearAwningWidth:
                case PROPNAME_FrontAwningWidth:
                    propertyIsValid =
                        WindCodeIsValid &&
                        Resolv.WPF.MVVM.Validation.NumericValidation.Validate(
                            errors:this.ValidationErrors, 
                            propertyName: propertyName,
                            value: (propertyName == PROPNAME_RearAwningWidth) 
                                ? this.RearAwningWidth
                                : this.FrontAwningWidth, 
                            emptyIsAllowed: false,
                            fractionIsAllowed: false, 
                            minimumValue: this.Validator.Param_AwningWidthMin,
                            maximumValue: this.Validator.Param_AwningWidthMax
                        );
                    return true;

                case PROPNAME_FrontAwningHeight:
                case PROPNAME_RearAwningHeight:
                    propertyIsValid =
                        WindCodeIsValid &&
                        Resolv.WPF.MVVM.Validation.NumericValidation.Validate(
                            errors:this.ValidationErrors, 
                            propertyName: propertyName,
                            value: (propertyName == PROPNAME_RearAwningHeight)
                                ? this.RearAwningHeight
                                : this.FrontAwningHeight, 
                            emptyIsAllowed: false,
                            fractionIsAllowed: false, 
                            minimumValue: 500,
                            maximumValue: this.BuildingHeightValue
                        );
                    return true;

                case PROPNAME_RoofProfile:
                    propertyIsValid =
                        WindCodeIsValid &&
                        EntityValidation.Validate(this.ValidationErrors, propertyName, _roofProfile, emptyIsAllowed: false);
                    return true;

                case PROPNAME_RoofFinish:
                    propertyIsValid =
                        WindCodeIsValid &&
                        EntityValidation.Validate(this.ValidationErrors, propertyName, _roofFinish, emptyIsAllowed: false);
                    return true;

                case PROPNAME_GutterProfile:
                    propertyIsValid =
                        EntityValidation.Validate(this.ValidationErrors, propertyName, _gutterProfile, emptyIsAllowed: false);
                    return true;

                case PROPNAME_GutterFinish:
                    propertyIsValid =
                        (_gutterProfile == this.GutterNotFittedOption) ||
                        EntityValidation.Validate(this.ValidationErrors, propertyName, _gutterFinish, emptyIsAllowed: false);
                    return true;

                case PROPNAME_WallProfile:
                    propertyIsValid =
                        //!this.BuildingIsEnclosed ||
                        EntityValidation.Validate(this.ValidationErrors, propertyName, _wallProfile, emptyIsAllowed: false);
                    return true;

                case PROPNAME_WallFinish:
                    propertyIsValid =
                            //!this.BuildingIsEnclosed ||
                            EntityValidation.Validate(this.ValidationErrors, propertyName, _wallFinish, emptyIsAllowed: false);
                    return true;

                case PROPNAME_DownpipeProfile:
                    propertyIsValid =
                        EntityValidation.Validate(this.ValidationErrors, propertyName, _downpipeProfile, emptyIsAllowed: false);
                    return true;


                // These properties always valid
                case PROPNAME_FrontAwningType:
                case PROPNAME_RearAwningType:
                case PROPNAME_BuildingIsEnclosed:
                case PROPNAME_FrontAwningIsEnclosed:
                case PROPNAME_RearAwningIsEnclosed:

                case PROPNAME_BargeCapFinish:
                case PROPNAME_DownpipeFinish:
                case PROPNAME_FlashingFinish:
                case PROPNAME_OpeningFinish:
                    propertyIsValid = true;
                    return true;

                default:
                    propertyIsValid = false;
                    return false;
            }
        }

        #endregion // ViewModel Implementation


    }

    public class AwningTypeToWidthHeightVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            string pramStr = parameter.ToString().ToLower();

            if (value is BuildingDetailsAwningType)
            {
                switch ((BuildingDetailsAwningType)value)
                {
                    case BuildingDetailsAwningType.None:
                        return Visibility.Hidden;

                    case BuildingDetailsAwningType.Standard:
                        if(pramStr == "width")
                            return Visibility.Visible;
                        else if(pramStr == "height")
                            return Visibility.Hidden;
                        else
                            throw new Exception("Invalid converter parameter: AwningTypeToWidthHeightVisibilityConverter");

                    case BuildingDetailsAwningType.Barn:
                        return Visibility.Visible;

                    default:
                        throw new Exception("Invalid value for AwningTypeToWidthHeightEnabledConverter");
                }
            }
            else
                throw new Exception("AwningTypeToWidthHeightEnabledConverter: value is not type ProjectWizard_AwningType");
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        { throw new NotImplementedException(); }
    }
}