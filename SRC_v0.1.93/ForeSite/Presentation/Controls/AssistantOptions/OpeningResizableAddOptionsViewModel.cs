using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Tools;
using Resolv.CMF.MVVM.Validation;
using Resolv.Extensions.System.UI;
using NumericValidation = Resolv.WPF.MVVM.Validation.NumericValidation;

namespace ForeSite.Presentation.Controls.AssistantOptions
{
    public abstract class OpeningResizableAddOptionsViewModel : OpeningAddOptionsViewModel
    {
        protected OpeningResizableAddOptionsViewModel(AddOpeningResizableTool tool) 
            : base(tool)
        {
        }

        public AddOpeningResizableTool ToolAddOpeningResizable
        {
            get { return this.Tool as AddOpeningResizableTool; }
        }



        #region ViewModel Properties


        public OptionWrapper<OpeningSizeMode>[] OpeningWidthModeOptions
        {
            get
            {
                return new OptionWrapper<OpeningSizeMode>[]
                {
                    new OptionWrapper<OpeningSizeMode>(OpeningSizeMode.ToFit, "Widest Opening to Fit"), 
                    new OptionWrapper<OpeningSizeMode>(OpeningSizeMode.SpecifiedSize, "Specified Width ..."), 
                };
            }
        }



        public OpeningSizeMode OpeningWidthMode
        {
            get { return this.ToolAddOpeningResizable.OpeningWidthMode; }
            set
            {
                if (this.ToolAddOpeningResizable.OpeningWidthMode == value)
                    return;

                this.ToolAddOpeningResizable.OpeningWidthMode = value;

                OnPropertyChanged("OpeningWidthMode");
                OnPropertyChanged("OpeningWidthFieldVisibility");

                this.FlagPropertyValue("OpeningWidth", refreshIsValid: true, refreshBindings: true);
            }
        }

        public Visibility OpeningWidthFieldVisibility
        {
            get { return (this.OpeningWidthMode == OpeningSizeMode.SpecifiedSize) ? Visibility.Visible : Visibility.Hidden; }
        }




        public OptionWrapper<OpeningSizeMode>[] OpeningHeightModeOptions
        {
            get
            {
                return new OptionWrapper<OpeningSizeMode>[]
                {
                    new OptionWrapper<OpeningSizeMode>(OpeningSizeMode.BuildingDefault, "Building Default Height"), 
                    new OptionWrapper<OpeningSizeMode>(OpeningSizeMode.ToFit, "Tallest Opening to Fit"), 
                    new OptionWrapper<OpeningSizeMode>(OpeningSizeMode.SpecifiedSize, "Specified Height ..."), 
                };
            }
        }


        public OpeningSizeMode OpeningHeightMode
        {
            get { return this.ToolAddOpeningResizable.OpeningHeightMode; }
            set
            {
                if (this.ToolAddOpeningResizable.OpeningHeightMode == value)
                    return;

                this.ToolAddOpeningResizable.OpeningHeightMode = value;

                OnPropertyChanged("OpeningHeightMode");
                OnPropertyChanged("OpeningHeightFieldVisibility");

                this.FlagPropertyValue("OpeningHeight", refreshIsValid: true, refreshBindings: true);
            }
        }

        public Visibility OpeningHeightFieldVisibility
        {
            get { return (this.OpeningHeightMode == OpeningSizeMode.SpecifiedSize) ? Visibility.Visible : Visibility.Hidden; }
        } 




        //public OpeningSizeMode OpeningSizeMode
        //{
        //    get { return this.ToolAddOpeningResizable.OpeningSizeMode; }
        //    set
        //    {
        //        if (this.ToolAddOpeningResizable.OpeningSizeMode == value)
        //            return;

        //        this.ToolAddOpeningResizable.OpeningSizeMode = value;

        //        this.FlagPropertyValue("OpeningWidth", refreshIsValid:true, refreshBindings:true);
        //        this.FlagPropertyValue("OpeningHeight", refreshIsValid: true, refreshBindings: true);
        //    }
        //}

        //public bool OpeningSizeModeIsAuto
        //{
        //    get { return this.OpeningSizeMode == OpeningSizeMode.Automatic; }
        //    set { this.OpeningSizeMode = (value) ? OpeningSizeMode.Automatic : OpeningSizeMode.Manual; }
        //}

        //public bool OpeningSizeModeIsManual
        //{
        //    get { return this.OpeningSizeMode == OpeningSizeMode.Manual; }
        //    set { this.OpeningSizeMode = (value) ? OpeningSizeMode.Manual : OpeningSizeMode.Automatic; }
        //}

        #endregion // ViewModel Properties



        #region ViewModel Implementation

        public override string[] ViewModelPropertyNames
        {
            get
            {
                List<string> result = new List<string>(base.ViewModelPropertyNames);

                result.Add("OpeningWidthMode");
                result.Add("OpeningHeightMode");

                return result.ToArray();
            }
        }


        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            // Override default validation behaviour for fixed sized openings
            switch (propertyName)
            {
                case "OpeningWidthMode":
                    propertyIsValid = (this.OpeningWidthMode == OpeningSizeMode.SpecifiedSize || this.OpeningWidthMode == OpeningSizeMode.ToFit);
                    return true;

                case "OpeningWidth":
                    propertyIsValid = (this.OpeningWidthMode != OpeningSizeMode.SpecifiedSize) 
                        || NumericValidation.Validate(this.ValidationErrors, propertyName, this.OpeningWidth, false, false, this.Tool.OpeningWidthMin, this.Tool.OpeningWidthMax, null);
                    return true;

                case "OpeningHeightMode":
                    propertyIsValid = (this.OpeningHeightMode == OpeningSizeMode.SpecifiedSize || this.OpeningHeightMode == OpeningSizeMode.ToFit || this.OpeningHeightMode == OpeningSizeMode.BuildingDefault);
                    return true;

                case "OpeningHeight":
                    propertyIsValid = (this.OpeningHeightMode != OpeningSizeMode.SpecifiedSize) 
                        || NumericValidation.Validate(this.ValidationErrors, propertyName, this.OpeningHeight, false, false, this.Tool.OpeningHeightMin, this.Tool.OpeningHeightMax, null);
                    return true;

                default:
                    return base.DoTryValidatePropertyValue(propertyName, out propertyIsValid);

            }
        }


        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            switch (propertyName)
            {
                case "OpeningSizeMode":
                    // Nothing to do, this property is already in sync
                    return true;

                default:
                    return base.DoTryCommitPropertyValue(propertyName);
            }
        }


        protected override void OnToolPropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            // STEP 1: "Bubble" property change notifications from properties that we wrap
            switch (e.PropertyName)
            {
                case "OpeningSizeMode":
                    this.OnPropertyChanged(e.PropertyName);
                    this.OnPropertyChanged("OpeningSizeModeIsAuto");
                    this.OnPropertyChanged("OpeningSizeModeIsManual");
                    break;

                default:
                    base.OnToolPropertyChanged(sender, e);
                    break;
            }
        }

        #endregion

    }
}
