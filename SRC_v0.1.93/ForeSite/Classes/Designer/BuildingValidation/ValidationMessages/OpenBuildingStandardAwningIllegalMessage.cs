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
    public class OpenBuildingStandardAwningIllegalMessage : ValidationMessage 
    {
        public const int MESSAGEID = 30010;

        public OpenBuildingStandardAwningIllegalMessage(Awning target)
            : base(target.BuildingDesignEnvironment, target, MESSAGEID, ValidationMessageType.Error, "", "")
        {
            this.Label = "Open buildings cannot include <Hyperlink NavigateUri=\"component:{0}\">standard awnings</Hyperlink>";
            this.Description = "Open buildings (with less than 25% of the side perimeter fully sheeted) cannot include standard awnings due to the construction of the eave purlins that the awnings must attach to. You must either sheet enough of the building in order for it to be considered an \"enclosed\" building, or remove the <Hyperlink NavigateUri=\"component:{0}\">awning</Hyperlink>.";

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
                Awning target = this.Target as Awning;
                Building building = (target != null) ? target.Building : null;
                if (target == null)
                {
                    throw new Exception("Error initialising solutions in OpenBuildingStandardAwningIllegalMessage. Could not get target Awning or Building");
                }

                ModelAxisDirection skirtWallSide = target.Orientation.ToInverse();

            // STEP 2: Prepare solutions
                bool wallSolutionAdded = false;

                // SOLUTION 1: Change existing wall bottom height
                    List<Wall> skirtWallCandidates = building.GetSkirtWallCandidates(skirtWallSide);
                    foreach (Wall skirtWall in skirtWallCandidates)
                    {
                        if (skirtWall.BottomHeight == null)
                        {
                            continue;
                        }

                        solutions.Add(
                            new CommandSolution(
                                this,
                                String.Format("Add full height wall across {0} of building", skirtWallSide),
                                "The building will be considered an \"enclosed\" building if a full height wall is added on the opposite side of the building",
                                new CMFSimplePropertySetCommand("Set Base Height to Zero", "", skirtWall, Wall.EntityType.PROPNAME_BottomHeight, (double?)null, PropertySetArgs.UserSpecifiedValue)
                            )
                        );
                        wallSolutionAdded = true;
                        break;
                    }

                // SOLUTION 2: Add a new full height wall
                    if (!wallSolutionAdded)
                    {
                        string solutionLabel = String.Format("Add full height wall across {0} of building", skirtWallSide);
                        var zGridline = building.GetBoundingGridline(skirtWallSide);

                        solutions.Add(
                            new CommandSolution(
                                this,
                                solutionLabel,
                                "The building will be considered an \"enclosed\" building if a full height wall is added on the opposite side of the building",
                                new WallCreateSequenceCommand(solutionLabel, "", building, building.LeftBoundingPortalFrame.GridlineX.Name, building.RightBoundingPortalFrame.GridlineX.Name, zGridline.Name, zGridline.Name, building.Environment.Classes[SideWall.EntityType.CMF_CLASSID], skirtWallSide, WallAlignment.Outside, PropertySetArgs.UserSpecifiedValue)
                            )
                        );
                    }


                // SOLUTION 3: Remove the awning
                    solutions.Add(
                        new HelpSolution(
                            message: this, 
                            label: "Remove the awning", 
                            description: "", 
                            
                            helpTitle: "Remove the awning to fix this error", 
                            helpText: "If you do not wish to add a full-height wall to the opposite side of the building, then you must remove the awning. To remove the awning, first remove any walls that are located under the awning, or pass through it. Then select the awning and delete it."
                        )
                    );
        }
    }
}