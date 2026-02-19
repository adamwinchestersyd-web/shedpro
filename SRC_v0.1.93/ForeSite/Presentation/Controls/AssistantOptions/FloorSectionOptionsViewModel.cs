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
using Resolv.Extensions.System.UI;
using Resolv.WPF.MVVM;
using NumericValidation = Resolv.WPF.MVVM.Validation.NumericValidation;

namespace ForeSite.Presentation.Controls.AssistantOptions
{
    public class FloorSectionOptionsViewModel : ToolViewModel<FloorSectionPointerTool>
    {
        internal const string C_FloorDefinitionPropertyName = "FloorDefinition";
        internal const string C_StepDownPropertyName = "StepDown";

        #region Field Declarations

        #endregion // Field Declarations


        #region Constructors

        public FloorSectionOptionsViewModel(FloorSectionPointerTool tool)
            : base(tool)
        {
            this._stepDownOptions = new OptionWrapper<int>[]
                                        {
                                            new OptionWrapper<int>(0, "0 mm: No step-down"), 
                                            new OptionWrapper<int>(50, "50 mm step-down"), 
                                            new OptionWrapper<int>(100, "100 mm step-down"), 
                                        };
        }

        #endregion // Constructors


        #region Public Properties (General)

        private int _stepDown;
        public int StepDown
        {
            get { return _stepDown; }
            set
            {
                if (_stepDown == value)
                    return;

                _stepDown = value;

                FlagPropertyValue(C_StepDownPropertyName, refreshIsValid: true, refreshBindings: true);
            }
        }


        private FloorSupplierPart _floorDefinition;
        public FloorSupplierPart FloorDefinition
        {
            get { return _floorDefinition; }
            set
            {
                if (_floorDefinition == value)
                    return;
                
                _floorDefinition = value;

                FlagPropertyValue(C_FloorDefinitionPropertyName, refreshIsValid:true, refreshBindings:true);
            }
        }


        /// <summary>
        /// Gets available options for step down
        /// </summary>
        public OptionWrapper<int>[] StepDownOptionsAvailable
        {
            get
            {
                return this._stepDownOptions;
            }
        }
        private OptionWrapper<int>[] _stepDownOptions;

        public virtual IList<FloorSupplierPart> FloorDefinitionsAvailable
        {
            get
            {
                return this.Environment.Entities.GetEntitiesAs<FloorSupplierPart>(
                    this.Building.Domain,
                    this.Environment.Classes[FloorSupplierPart.EntityType.CMF_CLASSID]
                    );
            }
        }

        protected override void OnModelSet(Tool model)
        {
            // STEP 1: Perform standard actions
                base.OnModelSet(model);

            // STEP 2: Get tool as native type
                var pointerTool = (FloorSectionPointerTool)model;
                pointerTool.SelectionChanged += new SelectionChangedHandler(OnToolSelectionChanged);

            // STEP 3: Initialise options to defaults
                this.FloorDefinition = this.Building.DefaultFloorSectionDefinition;

        }

        void OnToolSelectionChanged(ISelectionSource sender)
        {
            this.CanApplySettings = sender.Selection != null && sender.Selection.Count > 0;
        }

        private bool _canApplySettings;
        public bool CanApplySettings
        {
            get { return _canApplySettings; }
            set
            {
                if (_canApplySettings == value)
                    return;

                _canApplySettings = value;

                OnPropertyChanged("CanApplySettings");
            }
        }

        #endregion // Public Properties (General)




        #region Public Properties (ModelView Properties)

        /*
         * These properties are used to supply values to data bound fields
         */

        public override string[] ViewModelPropertyNames
        {
            get { return new string[] { C_StepDownPropertyName, C_FloorDefinitionPropertyName }; }
        }

        #endregion // Public Properties (ModelView Properties)



        #region ViewModel Implementation

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            switch (propertyName)
            {
                case C_FloorDefinitionPropertyName:

                    propertyIsValid = (this.FloorDefinition != null);
                    if (!propertyIsValid)
                    {
                        this.ValidationErrors.AddError(propertyName, "ERR.NULL", "You must choose a floor type");
                    }
                    return true;

                case C_StepDownPropertyName:
                    propertyIsValid = NumericValidation.Validate(this.ValidationErrors, propertyName, this.StepDown, false, false, 0.0, 100.0, null);
                    return true;

                default:
                    // return base.DoTryValidatePropertyValue(propertyName, out propertyIsValid);
                    propertyIsValid = false;
                    return false;
            }
        }

        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            switch (propertyName)
            {
                case C_FloorDefinitionPropertyName:
                case C_StepDownPropertyName:
                    return true;

                default:
                    return false;
            }
        }

        #endregion



        #region Helper Methods

        #endregion Helper Methods



        #region Event Handlers

        //protected virtual void OnToolPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        //{
        //    // STEP 1: "Bubble" property change notifications from properties that we wrap
        //    switch (e.PropertyName)
        //    {
        //        case "OpeningWidth":
        //        case "OpeningHeight":
        //        case "OpeningY":
        //        case "OpeningYTop":
        //        case "OpeningYAnchor":
        //        case "OpeningDefinition":
        //            this.ValidationErrors.FlagPropertyRequiresValidation(e.PropertyName);
        //            this.OnPropertyChanged(e.PropertyName);
        //            break;
        //    }
        //}

        #endregion // Event Handlers
    }
}
