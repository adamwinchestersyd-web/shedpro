using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingValidation.Solutions;
using ForeSite.Designer.Tools;

using Resolv.CMF;
using Resolv.CMF.Commanding;

namespace ForeSite.Designer.BuildingValidation.ValidationMessages
{
    public class AdditionalBaysRequiredMessage : ValidationMessage  //THis could be renamed for WindCode violation instead?
    {
        public const int MESSAGEID = 3000;

        public AdditionalBaysRequiredMessage(BuildingDesignEnvironment environment, Building target, int additionalBaysRequired, double maximumBaySize)
            : base(environment, target, MESSAGEID, ValidationMessageType.Error, "", "")
        {
            // STEP 1: Prepare Message
                AdditionalBaysRequired = additionalBaysRequired;
                MaximumBaySize = maximumBaySize;

                this.Label = String.Format("There are not enough bays");
                this.Description = String.Format("The building requires at least {1} bays in order to satisfy the wind code requirement that no one bay is larger than {0:#,###}mm.", new object[] { this.MaximumBaySize, (environment.Building.BayCount + additionalBaysRequired) } );

                this.Target = target;
        }

        public int AdditionalBaysRequired
        {
            get;
            protected set;
        }

        public double MaximumBaySize
        {
            get;
            protected set;
        }

        protected override void InitializeSolutions(List<Solution> solutions)
        {
            // STEP 1: Get reference to target of error
                Building target = this.Target as Building;  //TODO Change
                if (target == null)
                    return;

            // STEP 2: Prepare solutions
                // SOLUTION 1: Add additional bay(s)
                string label = (AdditionalBaysRequired == 1) ? "Add an extra bay" : "Add extra bays";
                solutions.Add(new InsertBaySolution(this, label, "", new InsertPortalFrameToolStartArgs(InsertPortalFrameToolMode.AdditionalBaysRequired)));

                // SOLUTION 2: Reduce shed length
                DimensionBase shedLength = this.Environment.Building.GetDimensionInstance("Length", null);
                double maxLength = this.Environment.Validator.GetMaximumLengthForCurrentOpenBays(this.Environment.Building);

                if (!(shedLength as GridDimension).IsDimensionLockedImplicitly)
                {
                    var cmd = new GridDimensionLengthSetCommand(
                        "Reduce Shed Length", 
                        "", 
                        shedLength as GridDimension, 
                        maxLength, 
                        true, 
                        PropertySetArgs.UserSpecifiedValue,
                        this.Environment,
                        true
                    );

                    solutions.Add(
                        new CommandSolution(
                            this, 
                            "Reduce Shed Length to Fit", 
                            String.Format("With the current number of bays, you may create a buiding up to {0} long.", maxLength),
                            cmd
                        )
                    );
                }

        }
    }
}