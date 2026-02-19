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
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingValidation.ValidationMessages
{
    public class OpenBuildingSkirtWallTooShortMessage : ValidationMessage
    {
        public const int MESSAGEID = 30001;

        public OpenBuildingSkirtWallTooShortMessage(BuildingDesignEnvironment environment, Wall target, ModelAxisDirection side, double minimumHeight)
            : base(environment, target, MESSAGEID, ValidationMessageType.Error, "", "")
        {
            // STEP 1: Prepare Message
            this.Label = String.Format("Skirt wall at {0} of building is too short", side);
            this.Description = "Open buildings (with less than 25% of the side perimeter fully sheeted) require small skirt walls that run the entire length of the shed. These skirt walls must be a minimum height";

            this.Side = side;
            this.MinimumHeight = minimumHeight;
        }

        public ModelAxisDirection Side
        {
            get;
            protected set;
        }

        public double MinimumHeight
        {
            get; 
            protected set;
        }


        protected override void InitializeSolutions(List<Solution> solutions)
        {
            // STEP 1: Get reference to target of error
            Wall target = this.Target as Wall;
            if (target == null)
                throw new Exception("Error initialising solutions in OpenBuildingMissingSkirtWallMessage. Could not get target building");

            // STEP 2: Prepare solutions
                var range = target.GetYBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);
                double topCoordinateExisting = range.Max;
                double bottomCoordinateExisting = range.Min;

                double topSpace = target.TopHeight != null ? target.Building.Height - target.TopHeight.Value : 0.0;
                double bottomSpace = target.BottomHeight != null ? target.BottomHeightCoordinate - target.Building.GroundPlaneMinY : 0.0;


                double requiredIncrease = Math.Max(this.MinimumHeight - (topCoordinateExisting - bottomCoordinateExisting), 0.0);
                if (requiredIncrease.IsEQ(0.0, FloatValueType.Instance.PrecisionDefault))
                {
                    // There is no required increase. We have been called in error?
                    return;
                }

                double bottomIncrease = Math.Min(requiredIncrease / 2.0, bottomSpace);
                double topIncrease = Math.Min(requiredIncrease / 2.0, topSpace);

                double remainingIncrease = requiredIncrease - bottomIncrease - topIncrease;
                bottomIncrease += Math.Min(remainingIncrease, bottomSpace - bottomIncrease);

                remainingIncrease = requiredIncrease - bottomIncrease - topIncrease;
                topIncrease += Math.Min(remainingIncrease, topSpace - topIncrease);


                Command bottomIncreaseCmd = null;
                if (bottomIncrease > 0)
                {
                    double bottomValue = target.BottomHeightCoordinate - bottomIncrease;
                    bottomIncreaseCmd = new CMFSimplePropertySetCommand(String.Format("Lower bottom of {0} skirt wall", this.Side), "", this.Target, Wall.EntityType.PROPNAME_BottomHeight, bottomValue, PropertySetArgs.UserSpecifiedValue);
                }

                Command topIncreaseCmd = null;
                if (topIncrease > 0)
                {
                    double topValue = topCoordinateExisting + topIncrease;
                    topIncreaseCmd = new CMFSimplePropertySetCommand(String.Format("Raise top of {0} skirt wall", this.Side), "", this.Target, Wall.EntityType.PROPNAME_TopHeight, topValue, PropertySetArgs.UserSpecifiedValue);
                }

                Command cmd = null;
                if (bottomIncreaseCmd != null && topIncreaseCmd != null)
                {
                    var sequenceCmd = new SequenceCommand(String.Format("Expand height of {0} skirt wall", this.Side), "", this.Environment, true);
                    sequenceCmd.AddCommand(bottomIncreaseCmd);
                    sequenceCmd.AddCommand(topIncreaseCmd);
                    cmd = sequenceCmd;
                }
                else if (bottomIncreaseCmd != null)
                {
                    cmd = bottomIncreaseCmd;
                }
                else if (topIncreaseCmd != null)
                {
                    cmd = topIncreaseCmd;
                }
                
                if (cmd != null)
                {
                    solutions.Add(
                        new CommandSolution(
                            this,
                            String.Format("Increase skirt wall height"),
                            String.Format("Increase the height of the existing skirt wall ({0}) to meet the minimum requirement", NamedCMFObject.GetTitleOrName(this.Target)),
                            cmd
                        )
                    );
                }
        }
    }
}