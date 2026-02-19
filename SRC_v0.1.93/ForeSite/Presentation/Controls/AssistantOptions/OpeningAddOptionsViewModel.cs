using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Tools;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.MVVM.Validation;
using Resolv.CMF.Schema;
using Resolv.CMF.UI;
using Resolv.Extensions.System;
using Resolv.WPF.MVVM;
using NumericValidation = Resolv.WPF.MVVM.Validation.NumericValidation;

namespace ForeSite.Presentation.Controls.AssistantOptions
{
    public class OpeningAddOptionsViewModel : ViewModel<object>
    {
        #region Field Declarations

        private AddOpeningTool _tool;

        private string _openingWidthDisplay = null;
        private string _openingHeightDisplay = null;

        private string _openingYDisplay = null;
        private string _openingYTopDisplay = null;
        private ModelAxisDirection _openingYAnchor;

        private OpeningSupplierPart _openingDefinition;

        private MetalFinish _flashingFinish;
        private MetalFinish _flashingFinishInherited;
        private MetalFinish _openingFinish;
        private MetalFinish _openingFinishInherited;

        private EntityOptionWrapper<MetalFinish>[] _flashingFinishesAvailable;
        private EntityOptionWrapper<MetalFinish>[] _openingFinishesAvailable;

        #endregion // Field Declarations


        #region Constructors

        public OpeningAddOptionsViewModel(AddOpeningTool tool) 
            : base(new object())
        {
            this.Tool = tool;
            this.Culture = CultureInfo.CurrentCulture;

            AddOpeningTool.GetInheritedMetalFinish(this.Environment, ref this._flashingFinishInherited, this.Building.FlashingFinishEffective, "Building Default ({0})");
            AddOpeningTool.GetInheritedMetalFinish(this.Environment, ref this._openingFinishInherited, this.Building.OpeningFinishEffective, "Building Default ({0})");
        }

        #endregion // Constructors


        #region Public Properties (General)


        public BuildingDesignEnvironment Environment
        {
            get
            {
                const string C_ERROR_MESSAGE = "Internal Error: Cannot get reference to BuildingDesignEnvironment in OpeningAddOptionsViewModel";

                if (this.Tool == null)
                    throw new Exception(String.Concat(C_ERROR_MESSAGE, ". Tool reference is null"));

                var env = this.Tool.Environment;
                if (env == null)
                    throw new Exception(String.Concat(C_ERROR_MESSAGE, ". Tool is not initialised with an environment"));

                var result = env as BuildingDesignEnvironment;
                if (result == null)
                    throw new Exception(String.Concat(C_ERROR_MESSAGE, ". Tool environment is not a BuildingDesignEnvironment"));

                return result;
            }
        }


        public Building Building
        {
            get
            {
                const string C_ERROR_MESSAGE = "Internal Error: Cannot get reference to Building in OpeningAddOptionsViewModel";

                var result = this.Environment.Building;
                if (result == null)
                    throw new Exception(String.Concat(C_ERROR_MESSAGE, ". Environment building reference is not set"));

                return result;
            }
        }

        public WindCode WindCode
        {
            get
            {
                const string C_ERROR_MESSAGE = "Internal Error: Cannot get reference to Wind Code in OpeningAddOptionsViewModel";

                var result = this.Building.WindCode;
                if (result == null)
                    throw new Exception(String.Concat(C_ERROR_MESSAGE, ". Building is not correctly initialised. There is no have Wind Code set"));

                return result;
            }
        }

        public WindCodeSettings WindCodeSettings
        {
            get
            {
                const string C_ERROR_MESSAGE = "Internal Error: Cannot get reference to Wind Code Settings in OpeningAddOptionsViewModel";

                var result = this.WindCode.Settings;
                if (result == null)
                    throw new Exception(String.Concat(C_ERROR_MESSAGE, ". Building Wind Code does not contain a Settings object"));

                return result;
            }
        }

        
        /// <summary>
        /// Gets available finishes for flashing
        /// </summary>
        public virtual EntityOptionWrapper<MetalFinish>[] FlashingFinishesAvailable
        {
            get
            {
                return GetMetalFinishes(ref _flashingFinishesAvailable, this._flashingFinishInherited);
            }
        }

        /// <summary>
        /// Gets available finishes for flashing
        /// </summary>
        public virtual EntityOptionWrapper<MetalFinish>[] OpeningFinishesAvailable
        {
            get
            {
                return GetMetalFinishes(ref _openingFinishesAvailable, this._openingFinishInherited);
            }
        }






        public AddOpeningTool Tool
        {
            get { return _tool; }
            set
            {
                if (_tool == value) return;

                // Unsubscribe from event handlers in old Tool
                if (_tool != null)
                    _tool.PropertyChanged -= OnToolPropertyChanged;

                _tool = value;

                // Subscribe to event handlers
                if (_tool != null)
                {
                    _tool.PropertyChanged -= OnToolPropertyChanged;
                    _tool.PropertyChanged += OnToolPropertyChanged;
                }

                OnPropertyChanged("Tool");
            }
        }

        #endregion // Public Properties (General)




        #region Public Properties (ModelView Properties)

        /*
         * These properties are used to supply values to data bound fields
         */

        public override string[] ViewModelPropertyNames
        {
            get { return new string[] { "OpeningWidth", "OpeningHeight", "OpeningY", "OpeningYTop", "OpeningYAnchor", "OpeningDefinition", "FlashingFinish", "OpeningFinish", "IncludeOpeningInPartsList" }; }
        }


        public bool IncludeOpeningInPartsList
        {
            get { return this.Tool.IncludeOpeningInPartsList; }
            set { this.Tool.IncludeOpeningInPartsList = value; }
        }

        public bool ExcludeOpeningInPartsList
        {
            get { return !this.Tool.IncludeOpeningInPartsList; }
            set { this.Tool.IncludeOpeningInPartsList = !value; }
        }


        public string OpeningWidth
        {
            get { return GetPropertyDisplayValue(_openingWidthDisplay, this.Tool.OpeningWidth.ToString("G", this.Culture)); }
            set { AssignPropertyValue("OpeningWidth", value, ref _openingWidthDisplay, this.OpeningWidth); }
        }

        public string OpeningHeight
        {
            get { return GetPropertyDisplayValue(_openingHeightDisplay, this.Tool.OpeningHeight.ToString("G", this.Culture)); }
            set { AssignPropertyValue("OpeningHeight", value, ref _openingHeightDisplay, this.OpeningHeight); }
        }

        public string OpeningY
        {
            get { return GetPropertyDisplayValue(_openingYDisplay, this.Tool.OpeningY.ToString("N0", this.Culture)); }
            set
            {
                if (AssignPropertyValue("OpeningY", value, ref _openingYDisplay, this.OpeningY))
                {
                    this.OpeningYAnchor = ModelAxisDirection.Bottom;
                }
            }
        }

        public string OpeningYTop
        {
            get { return GetPropertyDisplayValue(_openingYTopDisplay, this.Tool.OpeningYTop.ToString("N0", this.Culture)); }
            set 
            {
                if (AssignPropertyValue("OpeningYTop", value, ref _openingYTopDisplay, this.OpeningYTop))
                {
                    this.OpeningYAnchor = ModelAxisDirection.Top;
                } 
            }
        }

        public ModelAxisDirection OpeningYAnchor
        {
            get { return GetPropertyDisplayValue(_openingYAnchor, this.Tool.OpeningYAnchor, ModelAxisDirection.NONE); }
            set { AssignPropertyValue("OpeningYAnchor", value, ref _openingYAnchor, this.Tool.OpeningYAnchor, ModelAxisDirection.NONE); }            
        }

        public OpeningSupplierPart OpeningDefinition
        {
            get { return GetPropertyDisplayValue(_openingDefinition, this.Tool.OpeningDefinition, null); }
            set { AssignPropertyValue("OpeningDefinition", value, ref _openingDefinition, this.Tool.OpeningDefinition, null); }
        }

        public MetalFinish FlashingFinish
        {
            get { return GetPropertyDisplayValue(_flashingFinish, this.Tool.FlashingFinish, null) ?? _flashingFinishInherited; }
            set
            {
                if (value == _flashingFinishInherited)
                    value = null;

                AssignPropertyValue("FlashingFinish", value, ref _flashingFinish, this.Tool.FlashingFinish, null);
            }
        }

        public MetalFinish OpeningFinish
        {
            get { return GetPropertyDisplayValue(_openingFinish, this.Tool.OpeningFinish, null) ?? _openingFinishInherited; }
            set
            {
                if (value == _openingFinishInherited)
                    value = null;
                
                AssignPropertyValue("OpeningFinish", value, ref _openingFinish, this.Tool.OpeningFinish, null);
            }
        }

        #endregion // Public Properties (ModelView Properties)



        #region ViewModel Implementation

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            switch (propertyName)
            {
                case "OpeningWidth":
                    propertyIsValid = NumericValidation.Validate(this.ValidationErrors, propertyName, this.OpeningWidth, false, false, this.Tool.OpeningWidthMin, this.Tool.OpeningWidthMax, null);
                    return true;

                case "OpeningHeight":
                    propertyIsValid = NumericValidation.Validate(this.ValidationErrors, propertyName, this.OpeningHeight, false, false, this.Tool.OpeningHeightMin, this.Tool.OpeningHeightMax, null);
                    return true;

                case "OpeningY":
                    propertyIsValid = NumericValidation.Validate(this.ValidationErrors, propertyName, this.OpeningY, true, false, 0.0, this.Tool.OpeningYMax, null);
                    return true;

                case "OpeningYTop":
                    propertyIsValid = NumericValidation.Validate(this.ValidationErrors, propertyName, this.OpeningYTop, true, false, this.Tool.OpeningHeight, this.Tool.OpeningYMax + this.Tool.OpeningHeight, null);
                    return true;

                case "OpeningYAnchor":
                    propertyIsValid = ValidatePropertyValue_OpeningYAnchor();
                    return true;

                case "OpeningDefinition":
                    propertyIsValid = EntityValidation.Validate(this.ValidationErrors, propertyName, this.OpeningDefinition, emptyIsAllowed: true);
                    return true;

                case "FlashingFinish":
                    propertyIsValid = EntityValidation.Validate(this.ValidationErrors, propertyName, this.FlashingFinish, emptyIsAllowed: true);
                    return true;

                case "OpeningFinish":
                    propertyIsValid = EntityValidation.Validate(this.ValidationErrors, propertyName, this.OpeningFinish, emptyIsAllowed: true);
                    return true;

                case "IncludeOpeningInPartsList":
                    propertyIsValid = true;
                    return true;

                default:
                    // return base.DoTryValidatePropertyValue(propertyName, out propertyIsValid);
                    propertyIsValid = false;
                    return false;
            }
        }

        private bool ValidatePropertyValue_OpeningYAnchor()
        {
            var propertyErrors = this.ValidationErrors.GetOrCreateErrors("OpeningYAnchor");
            propertyErrors.Clear();

            if (this.OpeningYAnchor == ModelAxisDirection.Bottom)
                return true;

            if (this.OpeningYAnchor == ModelAxisDirection.Top)
                return true;

            propertyErrors.Add("OutOfRange", "You must choose either Top or Bottom");
            return false;
        }


        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            switch (propertyName)
            {
                case "OpeningWidth":
                    this.Tool.OpeningWidth = Converters.ToInt32(_openingWidthDisplay);
                    return true;

                case "OpeningHeight":
                    this.Tool.OpeningHeight = Converters.ToInt32(_openingHeightDisplay);
                    return true;

                case "OpeningY":
                    // Cooerce Value
                    if (String.IsNullOrEmpty(_openingYDisplay))
                        _openingYDisplay = "0";

                    this.OpeningYAnchor = ModelAxisDirection.Bottom;
                    this.Tool.OpeningY = Converters.ToInt32(_openingYDisplay);
                    return true;

                case "OpeningYTop":
                    this.OpeningYAnchor = ModelAxisDirection.Top;
                    this.Tool.OpeningYTop = Converters.ToInt32(_openingYTopDisplay);
                    return true;

                case "OpeningYAnchor":
                    this.Tool.OpeningYAnchor = this._openingYAnchor;
                    return true;

                case "OpeningDefinition":
                    this.Tool.OpeningDefinition = _openingDefinition;
                    return true;

                case "FlashingFinish":
                    this.Tool.FlashingFinish = _flashingFinish;
                    return true;

                case "OpeningFinish":
                    this.Tool.OpeningFinish = _openingFinish;
                    return true;

                case "IncludeOpeningInPartsList":
                case "ExcludeOpeningInPartsList":
                    return true;

                default:
                    return false;
            }
        }

        #endregion



        #region Helper Methods



        protected EntityOptionWrapper<MetalFinish>[] GetMetalFinishes(ref EntityOptionWrapper<MetalFinish>[] cachedResult, MetalFinish defaultFinish)
        {
            if (cachedResult == null)
            {
                EntityOptionWrapper<MetalFinish>.GetEntityOptions(ref cachedResult, this.Environment.Classes[MetalFinish.EntityType.CMF_CLASSID], true, defaultFinish, null);
            }

            return cachedResult;
        }

        //protected EntityOptionWrapper<MetalFinish>[] GetMetalFinishes(ref EntityOptionWrapper<MetalFinish>[] cachedResult, Building building, string defaultFinishPropertyName)
        //{
        //    if (cachedResult == null)
        //    {
        //        var env = this.Environment;
        //        var defaultFinish = building.GetSimplePropertyValue<MetalFinish>(defaultFinishPropertyName, null);

        //        var inheritFinish = new MetalFinish(env)
        //                                {
        //                                    Id = InheritFinishOptionId,
        //                                    InitialState = ObjectInitState.Virtual,
        //                                    Color = defaultFinish != null ? defaultFinish.Color : "#FFFF00",
        //                                    Title = string.Format("Building Default ({0})", defaultFinish != null ? defaultFinish.Title : "None Selected")
        //                                };

        //        GetEntityOptions(ref cachedResult, env.Classes[MetalFinish.EntityType.CMF_CLASSID], true, inheritFinish);
        //    }

        //    return cachedResult;
        //}


        #endregion Helper Methods



        #region Event Handlers

        protected virtual void OnToolPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            // STEP 1: "Bubble" property change notifications from properties that we wrap
                switch (e.PropertyName)
                {
                    case "OpeningWidth":
                    case "OpeningHeight":
                    case "OpeningY":
                    case "OpeningYTop":
                    case "OpeningYAnchor":
                    case "OpeningDefinition":
                    case "IncludeOpeningInPartsList":
                        this.ValidationErrors.FlagPropertyRequiresValidation(e.PropertyName);
                        this.OnPropertyChanged(e.PropertyName);
                        break;
                }

            // STEP 2: Special Case Handling for linked properties
                switch (e.PropertyName)
                {
                    case "IncludeOpeningInPartsList":
                        this.OnPropertyChanged("ExcludeOpeningInPartsList");
                        break;
                }
        }

        #endregion // Event Handlers
    }
}
