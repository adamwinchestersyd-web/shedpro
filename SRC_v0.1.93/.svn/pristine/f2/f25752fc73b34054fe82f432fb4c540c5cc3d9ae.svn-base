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
    public class WallDirectionWeatherSealMessage : ValidationMessage
    {
        public const int MESSAGEID = 2000;

        public WallDirectionWeatherSealMessage(BuildingDesignEnvironment environment, Wall target)
            : base(environment, target, MESSAGEID, ValidationMessageType.Warning, "", "")
        {
            // STEP 1: Prepare Message
                this.Label = String.Format("An <Hyperlink NavigateUri=\"component:{0}\">exterior wall</Hyperlink> faces inwards", target.Name);
                this.Description = "Walls at the edge of the building should face outwards in order to prevent rain from entering the building. \r\n\r\nInterior \"partition\" walls can face either direction.";

                this.Target = target;
        }



        protected override void InitializeSolutions(List<Solution> solutions)
        {
            // STEP 1: Get reference to target of error
                Wall target = this.Target as Wall;
                if (target == null)
                    return;

            // STEP 2: Determine direction to set wall sheeting
                ModelAxisDirection directionDesired = ModelAxisDirection.NONE;
                
                if (target.Axis == ModelAxis.Z) 
                {
                    directionDesired = (target.WallFaceDirection == ModelAxisDirection.Left) ? ModelAxisDirection.Right : ModelAxisDirection.Left;
                } 
                else if (target.Axis == ModelAxis.X) 
                {
                    directionDesired = (target.WallFaceDirection == ModelAxisDirection.Front) ? ModelAxisDirection.Rear : ModelAxisDirection.Front;
                } 
                else 
                {
                    // UNKNOWN WALL TYPE
                    return;
                }

            // STEP 3: Prepare solutions

                // SOLUTION 1: Flip wall
                Command cmd = new CMFSimplePropertySetCommand(
                    "Set wall sheeting direction",
                    "",
                    target,
                    Wall.EntityType.PROPNAME_WallFaceDirection,
                    directionDesired,
                    PropertySetArgs.UserSpecifiedValue
                );
                cmd.Environment = this.Environment;
                cmd.ExecuteInBatch = true;


                //cmd.ExecuteInBatch = true;
                solutions.Add(
                    new CommandSolution(
                        this,
                        "Flip wall to face outwards",
                        "",
                        cmd
                    )
                );


        }
    }
}
