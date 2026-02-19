using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingValidation.Solutions;

using Resolv.CMF;
using Resolv.CMF.Commanding;

namespace ForeSite.Designer.BuildingValidation.ValidationMessages
{
    public class BayTooLargeMessage : ValidationMessage
    {
        public const int MESSAGEID = 1000;

        public BayTooLargeMessage(BuildingDesignEnvironment environment, PortalFrame target, double maximumBaySize)
            : base(environment, target, MESSAGEID, ValidationMessageType.Error, "", "")
        {
            // STEP 1: Prepare Message
                this.MaximumBaySize = maximumBaySize;

                this.Label = String.Format("<Hyperlink NavigateUri=\"component:{1}\">Bay {0}</Hyperlink> too large", target.Index, target.Name);
                this.Description = String.Format("The maximum allowable size for a bay in this building is {0:#,###}mm. It is possible to create a wider opening by removing a column in order to merge two adjacent bays.", this.MaximumBaySize);

                this.Target = target;
        }

        public double MaximumBaySize
        {
            get;
            protected set;
        }



        protected override void InitializeSolutions(List<Solution> solutions)
        {
            // STEP 1: Get reference to target of error
                PortalFrame target = this.Target as PortalFrame;
                if (target == null)
                    return;

            // STEP 2: Get Bay Size dimension associated with the target of this error
                GridDimension bayDimension = target.GetDimensionInstance("BayLeft", null) as GridDimension;
                double maxDimensionLength = bayDimension.DisplayLengthToActualLength(this.MaximumBaySize);

            // STEP 3: Prepare solutions ...

                // YingZ: This solution only makes sense IF the bay is functionally open (ie, not implictly locked)
                if (!bayDimension.IsDimensionLockedImplicitly)
                {
                    // SOLUTION 1: Make Bay Smaller
                    Command cmd = new GridDimensionLengthSetCommand(
                            String.Format("Set Bay {0} Size", target.Index),
                            "",
                            bayDimension,
                            maxDimensionLength,
                            true,
                            PropertySetArgs.UserSpecifiedValue,
                            this.Environment,
                            true
                    );
                    solutions.Add(
                        new CommandSolution(
                            this,
                            String.Format("Reduce bay to {0:#,###}mm", this.MaximumBaySize),
                            "",
                            cmd
                        )
                    );
                }
                else
                {
                    //YingZ: Although we now offer a solution to add additional bays via Building component validation, if a bay is
                    //implictly locked it is considered as part of the 'locked' length.
                    //So we offer the alternative solution of insert an extra bay here
                    
                    // SOLUTION 2: Add Bay
                    // Determine whether target of this error is locked. If so, then adding another bay will 
                    // do nothing to help
                    if (!bayDimension.IsDimensionLocked)
                    {

                        solutions.Add(new InsertBaySolution(this, "Add an extra bay", "", null));
                    }              
                }
                // SOLUTION 3: Make overall shed smaller
                // TODO: Implement this
        }



    }
}