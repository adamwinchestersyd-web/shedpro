using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Tools;
using Resolv.CMF.Entities;
using Resolv.CMF.MVVM.Validation;
using Resolv.CMF.UI;
using Resolv.Extensions.System;
using Resolv.Extensions.System.UI;
using Resolv.WPF.MVVM;

namespace ForeSite.Presentation.Controls.AssistantOptions
{
    public class OpeningRadAddOptionsViewModel : OpeningResizableAddOptionsViewModel
    {
        private const string C_PROPNAME_DriveTypePreference = "DriveTypePreference";
        private const string C_PROPNAME_DriveSide = "DriveSide";
        private const string C_PROPNAME_IsWindlocked = "IsWindlocked";
        private const string C_PROPNAME_RadDefinition = "RadDefinition";



        private EntityOptionWrapper<RadSupplierPart>[] _radDefinitionsAvailable;
        private EntityOptionWrapper<Entity>[] _driveTypesAvailable;


        private bool _ignoreRadDefinitionChange;
        private bool _ignoreDriveTypeChange;



        public OpeningRadAddOptionsViewModel(AddOpeningRadTool tool) 
            : base(tool)
        {
        }



        #region ViewModel Properties







        public AddOpeningRadTool ToolNative
        {
            get { return this.Tool as AddOpeningRadTool; }
        }

        private bool? _isWindlocked;
        public bool IsWindlocked
        {
            get { return GetPropertyDisplayValue(_isWindlocked, this.ToolNative.IsWindlocked, null) ?? false; }
            set { AssignPropertyValue(C_PROPNAME_IsWindlocked, value, ref _isWindlocked, this.ToolNative.IsWindlocked, null); }
        }


        private Entity _driveTypePreference;
        public Entity DriveTypePreference
        {
            get { return GetPropertyDisplayValue(_driveTypePreference, this.ToolNative.DriveTypePreference, null); }
            set
            {
                if (_ignoreDriveTypeChange)
                    return;

                AssignPropertyValue(C_PROPNAME_DriveTypePreference, value, ref _driveTypePreference, this.ToolNative.DriveTypePreference, null);
            }
        }

        private OpeningSide _driveSide;
        public OpeningSide DriveSide
        {
            get { return GetPropertyDisplayValue(_driveSide, this.ToolNative.DriveSide, OpeningSide.NONE); }
            set { AssignPropertyValue(C_PROPNAME_DriveSide, value, ref _driveSide, this.ToolNative.DriveSide, OpeningSide.NONE); }
        }


        public RadSupplierPart RadDefinition
        {
            get { return this.ToolNative.RadDefinition; }
            set
            {
                if (_ignoreRadDefinitionChange)
                    return;

                if (this.ToolNative.RadDefinition == value)
                    return;

                this.ToolNative.RadDefinition = value;

                FlagPropertyValue(C_PROPNAME_RadDefinition, refreshIsValid:true);

                //AssignPropertyValue(C_PROPNAME_RadDefinition, value, ref _radDefinition, this.ToolNative.RadDefinition, null);
                //AssignPropertyValue(C_PROPNAME_RadDefinition, value, ref _radDefinition);
            }
        }


        public string OpeningDefinitionTitle
        {
            get 
            { 
                var def = this.OpeningDefinition;
                if (def == null)
                    return "None Selected";

                if (!String.IsNullOrWhiteSpace(def.PartTitle))
                    return def.PartTitle;

                if (!String.IsNullOrWhiteSpace(def.PartNumber))
                    return def.PartNumber;

                return def.GetTitleOrNameOrIdentity();
            }
        }

        /// <summary>
        /// Returns valid 
        /// </summary>
        public EntityOptionWrapper<RadSupplierPart>[] RadDefinitionsAvailable
        {
            get
            {
                if (_radDefinitionsAvailable == null)
                {
                    
                    string defaultTitle = "Use Best Fit + Most Economical";
                    if (this.OpeningSizeModeIsManual)
                    {
                        var autoRad = this.ToolNative.RadDefinitionAuto;
                        defaultTitle = (autoRad != null) 
                            ? String.Concat("Use Most Economical (", autoRad.PartTitle, ")")
                            : "Use Most Economical";
                    }

                    _radDefinitionsAvailable = EntityOptionWrapper<RadSupplierPart>.GetEntityOptions(this.ToolNative.RadDefinitionsAvailable, includeDefaultOption: true, defaultTitle: defaultTitle, defaultValue: null);
                }

                return _radDefinitionsAvailable;
            }
        }

        #endregion // ViewModel Properties


        public bool OpeningSizeModeIsManual
        {
            get { return this.ToolAddOpeningResizable.OpeningSizeModeIsManual; }
        }

        public bool IsWindlockedOptionEnabled
        {
            get { return !this.WindCodeSettings.RadWindlocksMandatory; }
        }

        public OptionWrapper<bool>[] IsWindlockedOptionsAvailable
        {
            get
            {
                if (this.WindCodeSettings.RadWindlocksMandatory)    // WindCodeSettings Guaranteed to be non-null
                {
                    return new []
                    {
                        new OptionWrapper<bool>(true, "Yes")
                    };
                } 

                return new []
                {
                    new OptionWrapper<bool>(false, "No"),
                    new OptionWrapper<bool>(true, "Yes")
                };
            }
        }



        /// <summary>
        /// Gets available drive types
        /// </summary>
        public OptionWrapper<OpeningSide>[] DriveSidesAvailable
        {
            get
            {
                return new []
                {
                    new OptionWrapper<OpeningSide>(OpeningSide.Left, "Left Side"), 
                    new OptionWrapper<OpeningSide>(OpeningSide.Right, "Right Side"), 
                };
            }
        }

        /// <summary>
        /// Gets available drive types
        /// </summary>
        public EntityOptionWrapper<Entity>[] DriveTypesAvailable
        {
            get
            {
                return EntityOptionWrapper<Entity>.GetEntityOptions(ref _driveTypesAvailable, this.ToolNative.DriveTypesAvailable, includeDefaultOption:true, defaultTitle:"Use Drive Supplied with Door");
            }
        }


        #region ViewModel Implementation

        public override string[] ViewModelPropertyNames
        {
            get
            {
                List<string> result = new List<string>(base.ViewModelPropertyNames);

                result.Add(C_PROPNAME_DriveSide);
                result.Add(C_PROPNAME_DriveTypePreference);
                result.Add(C_PROPNAME_IsWindlocked);
                result.Add(C_PROPNAME_RadDefinition);

                return result.ToArray();
            }
        }


        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            // Override default validation behaviour for fixed sized openings
            switch (propertyName)
            {
                case C_PROPNAME_DriveTypePreference:
                    //propertyIsValid = EntityValidation.Validate(this.ValidationErrors, propertyName, this.DriveTypePreference, emptyIsAllowed: true);
                    propertyIsValid = true;
                    return true;

                case C_PROPNAME_DriveSide:
                    propertyIsValid = this.DriveSide == OpeningSide.Left || this.DriveSide == OpeningSide.Right;
                    if (!propertyIsValid)
                    {
                        this.ValidationErrors.AddError(propertyName, "ERR.INVALIDVALUE", "You must choose between the Left or Right side to mount the drive");
                    }
                    return true;

                case C_PROPNAME_IsWindlocked:
                    propertyIsValid = true;
                    return true;

                case C_PROPNAME_RadDefinition:
                    {
                        var radDefinition = this.RadDefinition;
                        if (radDefinition == null)
                        {
                            propertyIsValid = true;
                            return true;
                        }
                            
                        foreach (var radDefinitionItem in this.RadDefinitionsAvailable)
                        {
                            if (radDefinitionItem.Value == radDefinition)
                            {

                                propertyIsValid = true;
                                return true;
                            }
                        }

                        this.ValidationErrors.AddError(propertyName, "ERR.INVALIDVALUE", "The type of roll-a-door specified is not valid for the currently selected options (have you just changed the \"windlocked\" setting?). Please choose another door type, or use the \"select automatically\" option.");
                        propertyIsValid = false;
                        return true;
                    }



                default:
                    return base.DoTryValidatePropertyValue(propertyName, out propertyIsValid);

            }
        }



        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            switch (propertyName)
            {
                case C_PROPNAME_DriveTypePreference:
                    this.ToolNative.DriveTypePreference = this._driveTypePreference;
                    return true;

                case C_PROPNAME_DriveSide:
                    this.ToolNative.DriveSide = this._driveSide;
                    return true;

                case C_PROPNAME_IsWindlocked:
                    this.ToolNative.IsWindlocked = this._isWindlocked.Value;
                    return true;

                case C_PROPNAME_RadDefinition:
                    //this.ToolNative.RadDefinition = this._radDefinition;
                    return true;

                default:
                    return base.DoTryCommitPropertyValue(propertyName);
            }
        }


        protected override void OnToolPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            // STEP 1: Special action handling for selected properties
            switch (e.PropertyName)
            {
                case "DriveTypesAvailable":
                    this._driveTypesAvailable = null;
                    this._ignoreDriveTypeChange = true;
                    this.OnPropertyChanged("DriveTypesAvailable");
                    this._ignoreDriveTypeChange = false;

                    // Ping combo box to make sure that correct option is set after databinding has flushed items
                    FlagPropertyValue(C_PROPNAME_DriveTypePreference, refreshIsValid: true, refreshBindings: true);
                    break;

                //case "OpeningSizeMode":
                //case "OpeningWidth":
                //case "OpeningHeight":
                //case C_PROPNAME_IsWindlocked:

                case "OpeningDefinition":
                case "RadDefinitionsAvailable":
                    // Rebuild list of options (including the "select automatically" option)
                    this._radDefinitionsAvailable = null;
                    _ignoreRadDefinitionChange = true;
                    this.OnPropertyChanged("RadDefinitionsAvailable");
                    _ignoreRadDefinitionChange = false;

                    // Ping combo box to make sure that correct option is set after databinding has flushed items
                    FlagPropertyValue(C_PROPNAME_RadDefinition, refreshIsValid:true, refreshBindings:true);
                    break;
            }

            // STEP 3: "Bubble" property change notifications from properties that we wrap
            switch (e.PropertyName)
            {
                case C_PROPNAME_DriveTypePreference:
                    _ignoreDriveTypeChange = true;
                    FlagPropertyValue(e.PropertyName, refreshIsValid: true, refreshBindings: true);
                    _ignoreDriveTypeChange = false;
                    break;

                case C_PROPNAME_RadDefinition:
                    _ignoreRadDefinitionChange = true;
                    FlagPropertyValue(e.PropertyName, refreshIsValid: true, refreshBindings: true);
                    _ignoreRadDefinitionChange = false;
                    break;

                case C_PROPNAME_DriveSide:
                case C_PROPNAME_IsWindlocked:
                    FlagPropertyValue(e.PropertyName, refreshIsValid: true, refreshBindings: true);
                    break;

                default:
                    base.OnToolPropertyChanged(sender, e);
                    break;
            }
        }

        #endregion

    }
}
