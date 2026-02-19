using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingValidation.Solutions;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Commanding;


namespace ForeSite.Designer.BuildingValidation.ValidationMessages
{
    public class OpeningBoundsCollisionMessage : ValidationMessage
    {
        public const int MESSAGEID = 10000;

        public OpeningBoundsCollisionMessage(BuildingDesignEnvironment environment, Opening target, IWallSupport conflictingSupport)
            : base(environment, target, MESSAGEID, ValidationMessageType.Warning, "", "")
        {
            // STEP 1: Prepare Message
                this.Label = String.Format("A <Hyperlink NavigateUri=\"component:{0}\">{1}</Hyperlink> is placed over a mullion or column", target.Name, target.Class.Title);

                bool isWarning = (target is Window || target is ClearOpening);
                if (isWarning)
                {
                    this.Description = "While this is allowable, it is not advisable for aesthetic reasons. You should consider moving the offending support, or moving the opening clear of the support.";
                    this.Type = ValidationMessageType.Warning;    
                }
                else
                {
                    this.Description = "You must either move the opening, or the support that it is placed over";
                    this.Type = ValidationMessageType.Error;
                }

                this.Target = target;
                this.ConflictingSupport = conflictingSupport;
        }

        public IWallSupport ConflictingSupport { get; set; }



        protected override void InitializeSolutions(List<Solution> solutions)
        {
            // STEP 1: Get reference to target of error
                Opening target = this.Target as Opening;
                if (target == null)
                    return;

                ISupport conflictingSupport = this.ConflictingSupport;

            // STEP 2: Determine direction to set wall sheeting


            // SOLUTION 1 + 2: Move opening
                if ((this.ConflictingSupport != Opening.GetEndAnchor(target, WallEnd.End1)) && (this.ConflictingSupport != Opening.GetEndAnchor(target, WallEnd.End2)))
                {
                    var openingBounds = ModelVerticalRect.Union(
                        target.GetBounds(WallBoundsType.FramingInline),
                        target.GetBounds(WallBoundsType.FramingBehind)
                    );

                    var supportHMax = (target.Axis == ModelAxis.X)
                                          ? conflictingSupport.SupportRightXCoordinate
                                          : conflictingSupport.SupportFrontZCoordinate;

                    var supportHMin = (target.Axis == ModelAxis.X)
                                ? conflictingSupport.SupportLeftXCoordinate
                                : conflictingSupport.SupportRearZCoordinate;

                    // 3a) Move Opening towards End1
                    var end1MoveDistance = openingBounds.HMax - supportHMin + 1.0;
                    AddOpeningMoveSolution(solutions, WallEnd.End1, end1MoveDistance, target);

                    // 3b) Move Opening towards End2
                    var end2MoveDistance = supportHMax - openingBounds.HMin + 1.0;
                    AddOpeningMoveSolution(solutions, WallEnd.End2, end2MoveDistance, target);
                }

            
            // SOLUTION 1: Move Support
                if (this.ConflictingSupport is Mullion)
                {
                    Command cmd = new CMFSimplePropertySetCommand(
                        "Set opening to avoid framing",
                        "",
                        target,
                        Opening.EntityType.PROPNAME_IsSupportBisectable,
                        false,
                        PropertySetArgs.UserSpecifiedValue
                        );
                    cmd.Environment = this.Environment;
                    cmd.ExecuteInBatch = true;


                    //cmd.ExecuteInBatch = true;
                    solutions.Add(
                        new CommandSolution(
                            this,
                            "Move the support(s) (may increase build costs)",
                            "NOTE: that by moving supports clear of the opening, it may be necessary to add additional supports, thereby increasing the cost of the building.",
                            cmd
                            )
                        );
                }

        }

        private void AddOpeningMoveSolution(List<Solution> solutions, WallEnd end, double moveDistance, Opening target)
        {
            // STEP 1: ABORT if the conflicting support cannot be moved
            if (!(this.ConflictingSupport is Mullion)) return;

            // STEP 1: ABORT if there is not sufficient room to move the opening
            if (target.GetAdjacentSpaceLength(end) <= moveDistance)
                return;


            // STEP 2: Get reference to appropriate dimension
            var dim = target.GetEndAnchorDimensionInstance(end, 0, null);
            if (dim == null) return;


            // STEP 3: Prepare descriptive label
                string directionLabel = (target.Axis == ModelAxis.X)
                                            ? (end == WallEnd.End1) ? "left" : "right"
                                            : (end == WallEnd.End1) ? "rearward" : "forward";

                // SOLUTION 1: Move Opening
                Command cmd = new DimensionLengthSetCommand(
                    string.Format("Move opening {0}", directionLabel),
                    "",
                    dim as Dimension,
                    dim.Length - moveDistance,
                    true,
                    PropertySetArgs.UserSpecifiedValue,
                    this.Environment, true
                    );

                //cmd.ExecuteInBatch = true;
                solutions.Add(
                    new CommandSolution(
                        this,
                        String.Format("Move the opening {0}", directionLabel),
                        "",
                        cmd
                        )
                    );
        }
    }
}
