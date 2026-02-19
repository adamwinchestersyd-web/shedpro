using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingValidation.Solutions;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Tools;

using ForeSite.Designer.BuildingValidation.ValidationMessages;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingValidation
{
    public class StandardValidator2010 : Validator
    {
        private const double C_BAYSIZE_TOLERANCE = 1.0;


        public override double Param_BarnAwningMinApexOffset
        {
            get { return 500; }
        }

        public override double Param_AwningWidthMin
        {
            get { return 500; }
        }

        public override double Param_AwningWidthMax
        {
            get { return 9000; }
        }

        public override double Param_BarnAwningHeightMin
        {
            get { return 500; }
        }

        public StandardValidator2010(WindCode.WindCode windCode)
            : base(windCode)
        {
        }

        public override bool ValidateAwningFrame(AwningFrame target, ValidationMessageCollection messages)
        {
            //TODO!!!!!!!!!!!!!!!!!!!
            return true;
        }

        public override bool ValidateAwningRakingBeam(AwningRakingBeam target, ValidationMessageCollection messages)
        {
            //TODO!!!!!!!!!!!!!!!!!!!
            return true;
        }

        public override bool ValidateAwningColumn(AwningColumn target, ValidationMessageCollection messages)
        {
            //TO DO!!!!!!!!!!!!
            return true;
        }

        public override bool ValidateBarnAwning(BarnAwning target, ValidationMessageCollection messages)
        {
            return ValidateAwning(target, messages);
        }

        protected bool ValidateAwning(Awning target, ValidationMessageCollection messages)
        {
            // STEP 1: Get awning maximum span
                double? awningMaxSpan = this.AwningMaxSpan;

            // STEP 2: Handle awnings not allowed
                if (!this.WindCodeSettings.AwningIsAllowed || awningMaxSpan == null)
                {
                    //var message = new GenericValidationMessage(target.BuildingDesignEnvironment, target, ValidationMessageType.Error, "Wind Code Does not Permit Awnings", "The current wind code does not permit awnings to be added to the building. You must either choose a different wind code, or remove the awning.");
                    //messages.Add(message);

                    // A single message is added at the building level
                    return false;
                }

            // STEP 3: Ensure awning is within allowable width
                if (target.Width > awningMaxSpan.Value)
                {
                    var message = new GenericValidationMessage(
                        environment: target.BuildingDesignEnvironment, 
                        target: target, 
                        type: ValidationMessageType.Error, 
                        label: ValidationMessage.GetLabelWithLink("{0} too wide", target, "Awning"), 
                        description: String.Format("The current wind code only allows for awnings up to {0}mm wide.", awningMaxSpan));

                    var widthDimension = target.GetDimensionInstance(Awning.DimensionNameWidth, null) as GridDimension;
                    if (widthDimension != null)
                    {
                        // NOTE: Needs to be user-specified proeprty change in order to allow setting of locked dimension
                        var widthDimensionSetCommand = new GridDimensionLengthSetCommand(
                            label: "Reduce Awning Width to Maximum Allowed", 
                            description: "", 
                            targetDimension: widthDimension, 
                            length: awningMaxSpan.Value, 
                            lockDimension: widthDimension.IsLocked, 
                            propertySetArgs: PropertySetArgs.UserSpecifiedValue, 
                            environment: target.BuildingDesignEnvironment);

                        var widthSetSolution = new CommandSolution(
                            environment: target.BuildingDesignEnvironment, 
                            label: "Reduce Awning Width", 
                            description: String.Format("Reduce the awning width to {0}mm", awningMaxSpan), 
                            command: widthDimensionSetCommand
                        );
                        message.Solutions.Add(widthSetSolution);
                    }

                    messages.Add(message);
                    return false;
                }

            return true;
        }

        public override bool ValidateBuilding(Building target, ValidationMessageCollection messages)
        {
            var environment = target.BuildingDesignEnvironment;
            bool result = true;

            // STEP 1: Ensure there are enough bays
                int additionalBays = GetMinimumBaysRequiredForOpenLength(target, (double)target.Length) - target.BayCount;
                if (additionalBays > 0)
                {
                    var maximumBaySize = this.GetMaximumBaySize(target.Length, target.Width, target.Height) - target.FramingProfileBreadth;
                    ValidationMessage message = new AdditionalBaysRequiredMessage(environment, target, additionalBays, maximumBaySize);
                    messages.Add(message);
                    result = false;
                }

            // STEP 2: Ensure building Length/Width/Height are within spec
                if (!this.BuildingLengthConstraints.Contains(target.Length))
                {
                    var dimension = target.GetDimensionInstance(Building.LengthDimensionName, null);
                    var message = new DimensionOutOfRangeMessage(target.BuildingDesignEnvironment, target, dimension, "Building Length");
                    messages.Add(message);
                    result = false;
                }

                if (!this.BuildingHeightConstraints.Contains(target.Height))
                {
                    var dimension = target.GetDimensionInstance(Building.HeightDimensionName, null);
                    var message = new DimensionOutOfRangeMessage(target.BuildingDesignEnvironment, target, dimension, "Building Height");
                    messages.Add(message);
                    result = false;
                }

                if (!this.BuildingSpanConstraints.Contains(target.Width))
                {
                    var dimension = target.GetDimensionInstance(Building.WidthDimensionName, null);
                    var message = new DimensionOutOfRangeMessage(target.BuildingDesignEnvironment, target, dimension, "Building Width");
                    messages.Add(message);
                    result = false;
                }

            // STEP 3: Ensure roof pitch is valid
                var roofPitchProperty = target.GetProperty(Building.EntityType.PROPNAME_RoofPitchDegrees);
                var roofPitchPolicy = target.GetPropertyValuePolicy(roofPitchProperty);
                var roofPitchValue = target.GetPropertyValue(roofPitchProperty);
                if (!roofPitchPolicy.IsValueValid(roofPitchValue))
                {
                    var message = new PropertyInvalidMessage(target.BuildingDesignEnvironment, target, roofPitchValue, roofPitchPolicy);
                    messages.Add(message);
                    result = false;
                }

            // STEP 4: Ensure that wall sheeting material and finish is valid
                if (target.Walls.Count > 0)
                {
                    var wallProfileProperty = target.GetProperty(Building.EntityType.PROPNAME_WallProfile);
                    var wallProfilePolicy = target.GetPropertyValuePolicy(wallProfileProperty);
                    var wallProfileValue = target.GetPropertyValue(wallProfileProperty);
                    if (!wallProfilePolicy.IsValueValid(wallProfileValue))
                    {
                        var message = new PropertyInvalidMessage(target.BuildingDesignEnvironment, target, wallProfileValue, wallProfilePolicy);
                        messages.Add(message);
                        result = false;
                    }                  
  
                    var wallFinishProperty = target.GetProperty(Building.EntityType.PROPNAME_WallFinish);
                    var wallFinishPolicy = target.GetPropertyValuePolicy(wallFinishProperty);
                    var wallFinishPropertyValue = target.GetPropertyValue(Building.EntityType.PROPNAME_WallFinish) as SimplePropertyValue;
                    //if (wallFinishPropertyValue == null || wallFinishPropertyValue.Value == null)
                    if (!wallFinishPolicy.IsValueValid(wallFinishPropertyValue))
                    {
                        var message = new PropertyInvalidMessage(target.BuildingDesignEnvironment, target, wallFinishPropertyValue, wallFinishPolicy, "A default wall finish has not been set in the <Hyperlink NavigateUri=\"component:{1}\">{0}</Hyperlink> properties.", "Click the \"Building\" link above to select the overall building and then use the properties panel to specify a default wall finish.");
                        messages.Add(message);
                        result = false;
                    }
                }

            // STEP 5: Ensure that roof sheeting material is valid
                var roofProfileProperty = target.GetProperty(Building.EntityType.PROPNAME_RoofProfile);
                var roofProfilePolicy = target.GetPropertyValuePolicy(roofProfileProperty);
                var roofProfileValue = target.GetPropertyValue(roofProfileProperty);
                if (!roofProfilePolicy.IsValueValid(roofProfileValue))
                {
                    var message = new PropertyInvalidMessage(target.BuildingDesignEnvironment, target, roofProfileValue, roofProfilePolicy);
                    messages.Add(message);
                    result = false;
                }

            // STEP 6: Ensure there is a skirt wall
                if (target.EngineeringClass == BuildingEngineeringClass.OpenBuilding)
                {
                    ValidateBuildingSkirtWalls(messages, target, ModelAxisDirection.Rear);
                    ValidateBuildingSkirtWalls(messages, target, ModelAxisDirection.Front);                    
                }


            // STEP 7: RAISE an error if there are awnings, but the wind code does not allow them
                if (this.WindCodeSettings != null && !this.WindCodeSettings.AwningIsAllowed)
                {
                    if (target.Awnings.Count > 0)
                    {
                        var message = new GenericValidationMessage(target.BuildingDesignEnvironment, target,
                                                                   ValidationMessageType.Error,
                                                                   ValidationMessage.GetLabelWithLink("This {0} cannot contain awnings", target, "building"),
                                                                   "The current wind code does not allow awnings. You must either change the current wind code (by selecting the main building and choosing another wind code in the properties sheet) or delete all awnings. To delete an awning you must first remove any walls within the awning.");
                        messages.Add(message);
                        result = false;
                    }
                }


            // RETURN: TRUE if all tests passed
            return result;
        }


        public bool ValidateBuildingSkirtWalls(ValidationMessageCollection messages, Building building, ModelAxisDirection side)
        {
            // STEP 1: Check for walls along the full perimeter edge of the main building
                // 1a) Look for full length walls of the correct height
                    Wall validSkirtWall = building.GetValidSkirtWall(side);
                    if (validSkirtWall != null)
                    {
                        return true;
                    }

                // 1b) There are no full length walls of the correct height. If there are some 
                //     full length walls, then propose a solution to make them taller
                    List<Wall> skirtWallCandidates = building.GetSkirtWallCandidates(side);
                    if (skirtWallCandidates != null && skirtWallCandidates.Count > 0)
                    {
                        messages.Add(new OpenBuildingSkirtWallTooShortMessage(building.BuildingDesignEnvironment, skirtWallCandidates[0], side, this.GetMinimumSkirtWallHeight(building)));
                        return false;
                    }

            // STEP 2: FLAG Missing skirt wall
                messages.Add(new OpenBuildingSkirtWallMissingMessage(building.BuildingDesignEnvironment, building, side));
                return false;
        }






        public override bool ValidateColumn(Column target, ValidationMessageCollection messages)
        {
            //purely test code for now  


            /*ValidationMessage message = new ValidationMessage();
            message.Name = Target.Name + "Validation Error (Test)";
            message.Title = "Column Validation Error:";
            message.Description = "DUMMY VALIDATION ERROR DESCRIPTION FOR COLUMN: " + Target.Name;
            message.Type = ValidationMessageType.Information;

            Messages.Add(message);*/
            return true;
        }


        public override bool ValidateEndWall(EndWall target, ValidationMessageCollection messages)
        {
            //DEBUG
            //return true;

            // Abort validation if wall is not yet fully initialised (valid building reference, both 
            // ends initialised etc)
            if (!target.IsInitialized)
                return true;

            var environment = target.BuildingDesignEnvironment;

            Building bld = target.Building;
            if (bld == null)
                throw new Exception("Internal Error: Could not get parent Building reference from end wall component");


            #region Validating
           
                // STEP 1: Check for if the target is the most 'outside' wall but faces 'inside'
                if (!EndWallFacingDirectionValid(bld, target))
                {
                    ValidationMessage message = new ValidationMessages.WallDirectionWeatherSealMessage(target.BuildingDesignEnvironment, target);
                    messages.Add(message);
                }

            #endregion //Validating



            return true;
        }

        public override bool ValidateFloorSection(FloorSection target, ValidationMessageCollection messages)
        {
            //return true;

            

            return true;
        }

        public override bool ValidateGirt(Girt target, ValidationMessageCollection messages)
        {
            //TODO!!!!!!!!!!!!!!!!!!!
            return true;
        }

        public override bool ValidateMullion(Mullion target, ValidationMessageCollection messages)
        {
            //TODO!!!!!!!!!!!!!!!!!!!
            return true;
        }

        public override bool ValidateOpening(Opening target, ValidationMessageCollection messages)
        {
            const double C_OPENING_OVERLAP_TOLERANCE = 1.0;

            // STEP 1: Get a reference to wall span & ABORT if it could not be found
                var wallSpan = target.ParentWallSpan;
                if (wallSpan == null) return true;

            // STEP 2: Get opening's bounds
                var environment = target.BuildingDesignEnvironment;
                var boundsInline = target.GetBounds(WallBoundsType.FramingInline);
                ModelVerticalRect boundsBehind = target.GetBounds(WallBoundsType.FramingBehind);

                ModelVerticalRect bounds = ModelVerticalRect.Union(boundsInline, boundsBehind);


            // STEP 3: FLAG errors if opening bounds are across a column or mullion
                bool result = true;
                foreach (var support in wallSpan.AllSupportsSorted)
                {
                    if (support.OwnerComponent == target)
                    {
                        continue;
                    }


                    var hMinSupport = wallSpan.Axis == ModelAxis.X
                                          ? support.SupportLeftXCoordinate
                                          : support.SupportRearZCoordinate;

                    var hMaxSupport = wallSpan.Axis == ModelAxis.X
                                          ? support.SupportRightXCoordinate
                                          : support.SupportFrontZCoordinate;

                    // Check for intersection
                    if (
                        hMinSupport < bounds.HMax - C_OPENING_OVERLAP_TOLERANCE 
                        && hMaxSupport > bounds.HMin + C_OPENING_OVERLAP_TOLERANCE
                        )
                    {
                        var message = new OpeningBoundsCollisionMessage(environment, target, support);
                        messages.Add(message);
                        result = false;
                    }
                }

            return result;
        }


        public bool ValidateOpeningResizable(OpeningResizable target, ValidationMessageCollection messages)
        {
            // STEP 1: Carry out common opening validation
                bool result = this.ValidateOpening(target, messages);

            // STEP 2: Carry out resizable opening validation
                var environment = target.BuildingDesignEnvironment;

                // 2a) Validate Width
                    if (!target.OpeningWidthConstraint.Contains(target.Width))
                    {
                        var message = new DimensionOutOfRangeMessage(environment, target, target.GetDimensionInstance(Opening.DimensionName_Width, null), String.Format("{0} width", target.GetTitleOrName()));
                        messages.Add(message);
                    }

                // 2b) Validate height
                    if (!target.OpeningHeightConstraint.Contains(target.Height))
                    {
                        var message = new DimensionOutOfRangeMessage(environment, target, target.GetDimensionInstance(Opening.DimensionName_Height, null), String.Format("{0} height", target.GetTitleOrName()));
                        messages.Add(message);

                        if (target.Height > target.OpeningHeightConstraint.UpperBoundValue && target.OpeningDefinitionHeightConstraint.Contains(target.Height))
                        {
                            // The opening size is valid for this opening definition, so increasing the height of the parent structure is an option
                            double heightIncrease = target.Height - target.OpeningHeightConstraint.UpperBoundValue;

                            // Determine parent structure
                            var parentStructure = target.ParentStructure;
                            if (parentStructure is StandardAwning || parentStructure is Building)
                            {
                                var heightDimension = (GridDimension)target.Building.GetDimensionInstance(Building.HeightDimensionName, null);
                                double heightTarget = target.Building.Height + heightIncrease;
                                if (heightDimension.LengthMaximum >= heightTarget)
                                {
                                    string label = String.Format("Increase building height to suit {0}", target.Class.Title);
                                    var heightSetCommand = new GridDimensionLengthSetCommand(label, "", heightDimension, heightTarget, true, PropertySetArgs.UserSpecifiedValue, environment);
                                    message.Solutions.Add(new CommandSolution(environment, label, "", heightSetCommand));
                                }
                            }
                            else if (parentStructure is BarnAwning)
                            {
                                // TODO: Implement this
                            }
                        }

                    }


            // RETURN: TRUE if opening is valid
            return result;
        }


        public override bool ValidateOpeningPADoor(PADoor target, ValidationMessageCollection messages)
        {
            // STEP 1: Perform common validation
                bool result = ValidateOpening(target, messages);

            // RETURN: Common and class-specific tests result
            return result;
        }

        public override bool ValidateOpeningWindow(Window target, ValidationMessageCollection messages)
        {
            // STEP 1: Perform common validation
                bool result = ValidateOpening(target, messages);

            // RETURN: Common and class-specific tests result
            return result;
        }

        public override bool ValidateOpeningSlidingGlassDoor(SlidingGlassDoor target, ValidationMessageCollection messages)
        {
            // STEP 1: Perform common validation
                bool result = ValidateOpening(target, messages);

            // RETURN: Common and class-specific tests result
            return result;
        }


        public override bool ValidateOpeningClearOpening(ClearOpening target, ValidationMessageCollection messages)
        {
            // STEP 1: Perform common validation
                bool result = ValidateOpeningResizable(target, messages);

            // RETURN: Common and class-specific tests result
            return result;
        }

        public override bool ValidateOpeningRAD(RAD target, ValidationMessageCollection messages)
        {
            // STEP 1: Perform common validation
                bool result = ValidateOpeningResizable(target, messages);

            // RETURN: Common and class-specific tests result
            return result;
        }



        public override bool ValidatePortalFrame(PortalFrame target, ValidationMessageCollection messages)
        {
            //purely test code for now

            var environment = target.BuildingDesignEnvironment;

            bool result = true;

            // Test bay size
            if (target.Index > 0)
            {
                Building bld = target.Parent as Building;  //TODO Change
                if (bld == null)
                    throw new Exception("Internal Error: Could not get parent Building reference from portal frame component");

                // TEST 1: Check Bay Size
                    double baysizeMax = GetMaximumBaySize(bld.Length, bld.Width, bld.Height);

                    // TODO: Implement BayLeftSize and BayRightSize properties for easy access to calculated bay size
                    if (target.BayLeftSize >= (baysizeMax + C_BAYSIZE_TOLERANCE))
                    {
                        ValidationMessage message = new BayTooLargeMessage(environment, target, baysizeMax - bld.FramingProfileBreadth);
                        messages.Add(message);
                        result = false;
                    }


                // TEST 2: If frame is last frame, ensure that frame doesn't extend past 
                //         the length of the roof
                    // This should be completely prevented using lower-level techniques. It is not a valid building construct
                    /*
                    if (
                        (Target.Index == (bld.Frames.Count - 1)) &&
                        (Target.Offset > bld.Length - bld.FramingProfileBreadth)
                        ) 
                    {
                        ValidationMessage message = new ValidationMessage();
                        message.Name = Target.Name + "_PortalFrame.OutsideShed";
                        message.Title = "Portal Frame Outside Building";
                        message.Description = "The right-most portal frame is positioned outside the shed roof";
                        message.Type = ValidationMessageType.Error;

                        Messages.Add(message);
                    }
                     * */
            }

            return result;
        }

        public override bool ValidateRakingBeam(RakingBeam target, ValidationMessageCollection messages)
        {
            //purely test code for now
            /*ValidationMessage message = new ValidationMessage();
            message.Name = Target.Name + "Validation Error (Test)";
            message.Title = "Racking beam Validation Error";
            message.Description = "DUMMY VALIDATION ERROR DESCRIPTION FOR RACKING BEAM: " + Target.Name;
            message.Type = ValidationMessageType.Information;

            Messages.Add(message);*/
            return true;
        }

        public override bool ValidateSideWall(SideWall target, ValidationMessageCollection messages)
        {
            //DEBUG
            //return true;

            return true;
        }

        public override bool ValidateTopSideWall(TopSideWall target, ValidationMessageCollection messages)
        {
            return true;
        }

        public override bool ValidateGableInfill(GableInfill target, ValidationMessageCollection messages)
        {
            return true;
        }

        public override bool ValidateStandardAwning(StandardAwning target, ValidationMessageCollection messages)
        {
            //Formatting
            //Basic stuff
            /*bool awningMerged = false;
            if(!Target.IsDummyAwning)
                awningMerged = checkForAwningMerging(Target);

            if(awningMerged)
                return true; //Need to kick off another round of validation/formatting here...

            */

            // STEP 1: Disallow standard awnings in "open" buildings
                if (target.Building.EngineeringClass == BuildingEngineeringClass.OpenBuilding)
                {
                    messages.Add(new OpenBuildingStandardAwningIllegalMessage(target));
                }

            // STEP 2: Perform shared awning validation
                return ValidateAwning(target, messages);
        }

        public override bool ValidateWallCorner(WallCorner target, ValidationMessageCollection messages)
        {
            //Debug
            return true;

            /*
            Building bld = Target.Parent as Building;  //TODO Change
            if (bld == null)
                throw new Exception("Internal Error: Could not get parent Building reference from side wall component");

            #region Formatting
            /////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //This is Formatting related code and will eventually live in a dedicated Formatter class.

            Command command;
            SequenceCommand seqCommand = new SequenceCommand("SideWallFormattingSequence", "Formatting Sequence for SideWall", Environment, true);
            PropertySetArgs propSetArgs = PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation;

            //Start the sequence command
            if ((Environment != null) && (Environment.CommandQueue != null))
                Environment.BatchEditBegin();

            //TODO: this code assumes a support can only support a single section of side wall and /or end wall.
            //Awaiting confirmation from Dan if a support can support 2 end walls of different facing direction.
            // STEP 1: Set the wall properties for the corner (ie, LeftWall, RightWall etc)
                IWallSupport support = Target.Support;
                List<Wall> sideWalls = Wall.FindWallsUsingSupport(bld, typeof(SideWall), support);
                List<Wall> endWalls = Wall.FindWallsUsingSupport(bld, typeof(EndWall), support);

                Wall leftWall = null;
                Wall rightWall = null;
                Wall frontWall = null;
                Wall rearWall = null;

                if (sideWalls.Count > 0)
                {
                    foreach (Wall wall in sideWalls)
                    {
                        if (((SideWall)wall).End1PortalFrame.Index == (support as IWallSupport).GetSupportPortalFrame().Index)
                            rightWall = wall;
                        else if (((SideWall)wall).End2PortalFrame.Index == (support as IWallSupport).GetSupportPortalFrame().Index)
                            leftWall = wall;
                        else
                        {
                            leftWall = wall;
                            rightWall = wall;
                        }
                    }
                }
                else
                {
                    leftWall = null;
                    rightWall = null;
                }

                if (endWalls.Count > 0)
                {
                    foreach (Wall wall in endWalls)
                    {
                        if (Math.Round((wall.End1Support as IWallSupport).GetEndWallSupportZCoord(WallSupportEnd.End1), 2) == Math.Round((support as IWallSupport).GetEndWallSupportZCoord(WallSupportEnd.End1), 2))
                            frontWall = wall;
                        else if (Math.Round((wall.End2Support as IWallSupport).GetEndWallSupportZCoord(WallSupportEnd.End2), 2) == Math.Round((support as IWallSupport).GetEndWallSupportZCoord(WallSupportEnd.End2), 2))
                            rearWall = wall;
                        else
                        {
                            frontWall = wall;
                            rearWall = wall;
                        }
                    }
                }
                else
                {
                    frontWall = null;
                    rearWall = null;
                }

                if (Target.LeftWall != leftWall)
                {
                    command = new CMFSimplePropertySetCommand("SetProperty",
                                                              "Set property",
                                                              Target as Entity,
                                                              WallCorner.PROP_LeftWall,
                                                              leftWall,
                                                              propSetArgs);
                    Command.ExecuteCommandAndAddToSequence(command, seqCommand);
                }

                if (Target.RightWall != rightWall)
                {
                    command = new CMFSimplePropertySetCommand("SetProperty",
                                                              "Set property",
                                                              Target as Entity,
                                                              WallCorner.PROP_RightWall,
                                                              rightWall,
                                                              propSetArgs);
                    Command.ExecuteCommandAndAddToSequence(command, seqCommand);
                }

                if (Target.RearWall != rearWall)
                {
                    command = new CMFSimplePropertySetCommand("SetProperty",
                                                              "Set property",
                                                              Target as Entity,
                                                              WallCorner.PROP_RearWall,
                                                              rearWall,
                                                              propSetArgs);
                    Command.ExecuteCommandAndAddToSequence(command, seqCommand);
                }

                if (Target.FrontWall != frontWall)
                {
                    command = new CMFSimplePropertySetCommand("SetProperty",
                                                              "Set property",
                                                              Target as Entity,
                                                              WallCorner.PROP_FrontWall,
                                                              frontWall,
                                                              propSetArgs);
                    Command.ExecuteCommandAndAddToSequence(command, seqCommand);
                }

            //Wrap up the sequence command
            if ((Environment != null) && (Environment.CommandQueue != null))
            {
                Environment.BatchEditFinish();
                if (seqCommand.CommandsCount > 0)
                    Environment.CommandQueue.AddCommand(seqCommand);
            }

            #endregion //Formatting
            /////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            */
            return true;
        }

        #region helper functions

        private bool checkForAwningMerging(Awning awning)
        {
            throw new Exception("Refactor");
            /*Building building = awning.Building;
            Awning leftNeighbour = awning.GetNeighbourAwningLeft();
            Awning rightNeighbour = awning.GetNeighbourAwningRight();

            bool awningMerged = false;
            bool mergeLeft = false;
            bool mergeRight = false;
            if (leftNeighbour != null)
            {
                if (!leftNeighbour.IsDummyAwning && leftNeighbour.GetType() == awning.GetType() && leftNeighbour.Width == awning.Width && leftNeighbour.RoofBaseHeight == awning.RoofBaseHeight)
                    mergeLeft = true;
            }
            if (rightNeighbour != null)
            {
                if (!rightNeighbour.IsDummyAwning && rightNeighbour.GetType() == awning.GetType() && rightNeighbour.Width == awning.Width && rightNeighbour.RoofBaseHeight == awning.RoofBaseHeight)
                    mergeRight = true;
            }

            Command command = null;
            if (mergeLeft && mergeRight)
                command = new AwningMergeCommand("Merge exsisting awnings", "Merge awning", building, leftNeighbour, awning, rightNeighbour);
            else if (mergeLeft)
                command = new AwningMergeCommand("Merge exsisting awnings", "Merge awning", building, leftNeighbour, null, awning);
            else if (mergeRight)//merging with the right neighbour
                command = new AwningMergeCommand("Merge exsisting awnings", "Merge awning", building, awning, null, rightNeighbour);

            if (command != null)
            {
                 
                command.Execute();

                awningMerged = true;
            }
            return awningMerged;*/
        }

        private static bool EndWallFacingDirectionValid(Building building, EndWall endwall)
        {
            ModelAxisDirection directionToCheck = ModelAxisDirection.NONE;
            double buildingCenter = building.Length / 2;
            if (Math.Round(endwall.OuterCoordinate, 2) == Math.Round(buildingCenter, 2))
                return true;
            
            if (Math.Round(endwall.OuterCoordinate, 2) < Math.Round(buildingCenter, 2))
                directionToCheck = ModelAxisDirection.Left;
            else if (Math.Round(endwall.OuterCoordinate, 2) > Math.Round(buildingCenter, 2))
                directionToCheck = ModelAxisDirection.Right;

            if (endwall.WallFaceDirection == directionToCheck)
                return true;

            switch (directionToCheck)
            {
                case ModelAxisDirection.Left:
                    foreach (Wall wall in building.Walls.GetValuesEntitiesAs<Wall>())
                    {
                        if (wall is EndWall && ((EndWall)wall).PortalFrame.Index < endwall.PortalFrame.Index)
                        {
                            
                            if (((EndWall)wall).End1Gridline.Index <= endwall.End1Gridline.Index && 
                                ((EndWall)wall).End2Gridline.Index >= endwall.End2Gridline.Index)
                                return true;
                        }
                    }
                    break;

                case ModelAxisDirection.Right:
                    foreach (Wall wall in building.Walls.GetValuesEntitiesAs<Wall>())
                    {
                        if (wall is EndWall && ((EndWall)wall).PortalFrame.Index > endwall.PortalFrame.Index)
                        {
                            if (((EndWall)wall).End1Gridline.Index <= endwall.End1Gridline.Index &&
                                ((EndWall)wall).End2Gridline.Index >= endwall.End2Gridline.Index)
                                return true;
                        }
                    }
                    break;

                default:
                    throw new Exception("EndWallIsWeatherSealed directionToCheck must be Left or Right.");
            }

            return false;
        }






        #endregion


        #region Overriding methods

    

        public override void CapBarnAwningHeight(double buildingHeight, double awningRoofPitch, ref double awningWidth, ref double awningHeight, bool raiseExceptions = true)
        {
            double roofPitchRadian = awningRoofPitch * (Math.PI / 180);

            //STEP 1: Basic capping
                if (awningHeight < this.Param_BarnAwningHeightMin)
                    awningHeight = this.Param_BarnAwningHeightMin;

            //STEP 2: Make sure awning height is not over the max limit
                double minEaveApexDist = (this.Param_AwningWidthMin * Math.Tan(roofPitchRadian));
                double maxAllowedHeight = buildingHeight - this.Param_BarnAwningMinApexOffset - minEaveApexDist;
                if (awningHeight > maxAllowedHeight)
                {
                    awningHeight = maxAllowedHeight;

                    //Also adjust the awning width to cap at Minimum
                    if (awningWidth > this.Param_AwningWidthMin)
                        awningWidth = this.Param_AwningWidthMin;
                }

            //STEP 3: Make sure the width is not too wide for given height
                double actualEaveApexDist = buildingHeight - this.Param_BarnAwningMinApexOffset - awningHeight;
                double maxAllowedWidthCorrespondingToHeight = actualEaveApexDist / Math.Sin(roofPitchRadian);
                if (maxAllowedWidthCorrespondingToHeight < this.Param_AwningWidthMin && raiseExceptions)  //This should never happen due to STEP 2? Leave here for now for debugging
                    throw new Exception("Paradox scenario, the awning width and height can not reach a satisfactory compromise.");

                if (awningWidth > maxAllowedWidthCorrespondingToHeight && maxAllowedWidthCorrespondingToHeight >= this.Param_AwningWidthMin)
                    awningWidth = maxAllowedWidthCorrespondingToHeight;
        }

        public override void CapBarnAwningWidth(double buildingHeight, double awningRoofPitch, ref double awningWidth, ref double awningHeight, bool raiseExceptions = true)
        {
            double roofPitchRadian = awningRoofPitch * (Math.PI / 180);

            //STEP 1: Basic capping
                if (awningWidth > this.Param_AwningWidthMax)
                    awningWidth = this.Param_AwningWidthMax;
                else if (awningWidth < this.Param_AwningWidthMin)
                    awningWidth = this.Param_AwningWidthMin;

            //STEP 2: Make sure the height is not too high for given width
                double actualEaveApexDist = (awningWidth * Math.Tan(roofPitchRadian));
                double maxAllowedHeightCorrespondingToWidth = buildingHeight - this.Param_BarnAwningMinApexOffset - actualEaveApexDist;

                if (maxAllowedHeightCorrespondingToWidth < this.Param_BarnAwningHeightMin && raiseExceptions)  //Would this EVER happen?
                    throw new Exception("Paradox scenario, the awning width and height can not reach a satisfactory compromise.");

                if (awningHeight > maxAllowedHeightCorrespondingToWidth && maxAllowedHeightCorrespondingToWidth >= this.Param_BarnAwningHeightMin)
                    awningHeight = maxAllowedHeightCorrespondingToWidth;

            // STEP 3: Check to see if the width is so wide it causes the eave height to dip below 
            //         the minimum allowed height. This scenario is unlikely due to other restrictions            
                double maxAllowedEaveApexDist = buildingHeight - this.Param_BarnAwningMinApexOffset - this.Param_BarnAwningHeightMin;
                if ((buildingHeight - this.Param_BarnAwningMinApexOffset - actualEaveApexDist) < this.Param_BarnAwningHeightMin)
                {
                    awningWidth = maxAllowedEaveApexDist / Math.Sin(roofPitchRadian);

                    //Also adjust the awning height to cap at Minimum
                    if (awningHeight > this.Param_BarnAwningHeightMin)
                        awningHeight = this.Param_BarnAwningHeightMin;
                }
        }


        #endregion



        #region Discarded Code


        //Work in progress for setting up wall corners and 'key' supports for walls by the builing formatter rather than doing it
        //per wall. This approach is being out in hold for now.
        /*private void refreshWallCorners(Building building, SequenceCommand sequenceCommandToAppend, PropertySetArgs propSetArgs)
        {
            //Delete all current ones
            RemoveCornersInList(building, building.WallCorners., sequenceCommandToAppend, propSetArgs);

            //Go though the walls
            List<SideWall> sideWalls = new List<SideWall>();
            List<EndWall> endWalls = new List<EndWall>();
            foreach(Wall wall in building.Walls)
            {
                if(wall is SideWall)
                    sideWalls.Add(wall as SideWall);
                else
                    endWalls.Add(wall as EndWall);
            }

            foreach(SideWall sidewall in sideWalls)
            {

            }
        }*/


        //private static bool SideWallFacingDirectionValid(Building building, SideWall sidewall)
        //{
        //    ModelAxisDirection directionToCheck = ModelAxisDirection.NONE;
        //    if (sidewall.OuterCoordinate == 0)
        //        return true;
        //    else if (sidewall.OuterCoordinate < 0)
        //        directionToCheck = ModelAxisDirection.Rear;
        //    else if (sidewall.OuterCoordinate > 0)
        //        directionToCheck = ModelAxisDirection.Front;

        //    if (sidewall.WallFaceDirection == directionToCheck)
        //        return true;

        //    switch (directionToCheck)
        //    {
        //        case ModelAxisDirection.Rear:
        //            foreach (Wall wall in building.Walls.GetValuesEntitiesAs<Wall>())
        //            {
        //                if (wall is SideWall && wall.OuterCoordinate < sidewall.OuterCoordinate)
        //                {
        //                    if (((SideWall)wall).End1PortalFrame.Index <= sidewall.End1PortalFrame.Index &&
        //                        ((SideWall)wall).End2PortalFrame.Index >= sidewall.End2PortalFrame.Index)
        //                        return true;
        //                }
        //            }
        //            break;

        //        case ModelAxisDirection.Front:
        //            foreach (Wall wall in building.Walls.GetValuesEntitiesAs<Wall>())
        //            {
        //                if (wall is SideWall && wall.OuterCoordinate > sidewall.OuterCoordinate)
        //                {
        //                    if (((SideWall)wall).End1PortalFrame.Index <= sidewall.End1PortalFrame.Index &&
        //                        ((SideWall)wall).End2PortalFrame.Index >= sidewall.End2PortalFrame.Index)
        //                        return true;
        //                }
        //            }
        //            break;

        //        default:
        //            throw new Exception("SideWallIsWeatherSealed directionToCheck must be Front or Rear.");
        //    }

        //    return false;
        //}


        #endregion // Discarded Code
    }
}
