using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.BuildingValidation.Solutions;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Tools;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingValidation.ValidationMessages
{
    class DimensionOutOfRangeMessage : ValidationMessage
    {
        public const int MESSAGEID = 4000;


        public DimensionOutOfRangeMessage(BuildingDesignEnvironment environment, Component target, DimensionBase targetDimension, string dimensionLabel = null, string titleTemplate = "<Hyperlink NavigateUri=\"component:{2}\">{3}</Hyperlink> {0} dimension too {1}", string errorMessageTemplate = "The \"{0}\" dimension must be between {1}mm and {2}mm.", NumericBounds allowedRange = new NumericBounds())
            : base(environment, target, MESSAGEID, ValidationMessageType.Error, "", "")
        {
            // STEP 1: Validate arguments
                if (targetDimension == null)
                    throw new ArgumentNullException("targetDimension");

            // STEP 2: Determine which min/max values to use
                if (!allowedRange.IsOpenRange)
                {
                    this.DimensionLengthMinimum = allowedRange.LowerValue;
                    this.DimensionLengthMaximum = allowedRange.UpperValue;
                } else
                {
                    this.DimensionLengthMinimum = targetDimension.LengthMinimumSafe;
                    this.DimensionLengthMaximum = targetDimension.LengthMaximumSafe;
                }

            // STEP 3: Store reference to target dim and descriptive label (overridable)
                this.TargetDimension = targetDimension;
                this.DimensionLabel = !String.IsNullOrWhiteSpace(dimensionLabel)
                                     ? dimensionLabel
                                     : targetDimension.Name;

            // STEP 4: Determine whether dimension length is below or above allowed 
            //         range of values
                this.DimensionLengthComparison = targetDimension.Length.CompareToRange(this.DimensionLengthMinimum, this.DimensionLengthMaximum, ModelPoint.Precision, ToleranceMode.Exclusive);
                if (this.DimensionLengthComparison == 0)
                {
                    // This should not happen, since this would mean that the dimension was valid
                    throw new InvalidOperationException(String.Format("Cannot initialise DimensionOutOfRange message for a dimension that appears to be valid. Dim Length={0:#,###}, MinValue={1:#,###}, MaxValue={2:#,###}", targetDimension.Length, this.DimensionLengthMinimum, this.DimensionLengthMaximum));
                }

            // STEP 5: Prepare Message
                this.Label = string.Format(
                    titleTemplate, 
                    this.DimensionLabel, 
                    this.DimensionLengthComparisonLabel,
                    target.Name,
                    target.GetTitleOrName()
                );
                this.Description = string.Format(errorMessageTemplate, this.DimensionLabel, this.DimensionLengthMinimum.ToString("#,###", CultureInfo.CurrentUICulture), this.DimensionLengthMaximum.ToString("#,###", CultureInfo.CurrentUICulture)); 
                this.Target = target;
        }


        #region Public Properties

        public int DimensionLengthComparison { get; protected set; }

        public double DimensionLengthMaximum { get; protected set; }
        public double DimensionLengthMinimum { get; protected set; }


        public string DimensionLengthComparisonLabel 
        { 
            get
            {
                return (this.DimensionLengthComparison < 0) ? "Small" : "Large";
            }
        }

        public string DimensionLengthChangeFixLabel
        {
            get
            {
                return (this.DimensionLengthComparison < 0) ? "Increase" : "Decrease";
            }
        }

        public double DimensionLengthChangeFixLength
        {
            get { return (this.DimensionLengthComparison < 0) ? this.DimensionLengthMinimum : this.DimensionLengthMaximum; }
        }

        public string DimensionLabel
        {
            get;
            set;
        }

        public DimensionBase TargetDimension
        {
            get;
            protected set;
        }

        #endregion // Public Properties



        protected override void InitializeSolutions(List<Solution> solutions)
        {
            // STEP 2: Prepare solutions
                // SOLUTION 1: Increase/Decrease dimension length
                DimensionBase targetDimension = this.TargetDimension;

                double commandTargetLength = this.DimensionLengthChangeFixLength;
                string commandLabel = String.Format(
                                            "{0} {1} to {2}", 
                                            this.DimensionLengthChangeFixLabel, 
                                            this.DimensionLabel.ToLower(), 
                                            commandTargetLength.ToString("#,###", CultureInfo.CurrentUICulture)
                                        );

                Command command = null;
                if (targetDimension is GridDimension)
                {
                    command = new GridDimensionLengthSetCommand(
                        commandLabel,
                        "",
                        this.TargetDimension as GridDimension,
                        commandTargetLength,
                        true,
                        PropertySetArgs.UserSpecifiedValue,
                        this.Environment,
                        true
                    );
                }
                else if (targetDimension is Dimension)
                {
                    command = new DimensionLengthSetCommand(
                        commandLabel,
                        "",
                        this.TargetDimension as Dimension,
                        commandTargetLength,
                        true,
                        PropertySetArgs.UserSpecifiedValue,
                        this.Environment,
                        true
                    );
                }

                if (command != null)
                {
                    solutions.Add(
                        new CommandSolution(
                            this,
                            commandLabel,
                            "",
                            command
                        )
                    );
                }

        }
    }
}
