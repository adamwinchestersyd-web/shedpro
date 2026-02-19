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
    public class OpenBuildingSkirtWallMissingMessage : ValidationMessage 
    {
        public const int MESSAGEID = 30000;

        public OpenBuildingSkirtWallMissingMessage(BuildingDesignEnvironment environment, Building target, ModelAxisDirection side)
            : base(environment, target, MESSAGEID, ValidationMessageType.Error, "", "")
        {
            // STEP 1: Prepare Message
            this.Side = side;

            this.Label = String.Format("{0} of building has no skirt wall", side);
            this.Description = "Open buildings (with less than 25% of the side perimeter fully sheeted) require small skirt walls that run the entire length of the shed.";

            this.Target = target;
        }

        public ModelAxisDirection Side
        {
            get;
            protected set;
        }


        protected override void InitializeSolutions(List<Solution> solutions)
        {
            // STEP 1: Get reference to target of error
                Building target = this.Target as Building;
                if (target == null)
                    throw new Exception("Error initialising solutions in OpenBuildingMissingSkirtWallMessage. Could not get target building");

            // STEP 2: Prepare solutions
                // SOLUTION 1: Create new skirt wall
                solutions.Add(
                    new CommandSolution(
                        this,
                        String.Format("Add {0} Skirt Wall", this.Side),
                        "This will create a short sheeted area that extends down from the eave approximately one third of the shed height and runs the full length of the shed side. This 'skirt wall' provides bracing for the entire building, preventing it from swaying left to right.",
                        target.GetSkirtWallCreateCommand(this.Side)
                    )
                );
        }
    }
}