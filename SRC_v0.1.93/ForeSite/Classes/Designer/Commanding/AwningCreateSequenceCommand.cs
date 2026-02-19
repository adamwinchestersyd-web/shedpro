using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using Resolv.CMF.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.Extensions.System;


namespace ForeSite.Designer.Commanding
{
    public sealed class AwningCreateSequenceCommand : SequenceCommand 
    {
        private Building _building;

        private Type _awningType;
        private int _leftFrameIndex;
        private int _rightFrameIndex;

        private int _initWidth;
        private int _height;
        private double _roofPitchDegrees;
        private ModelAxisDirection _orientation;

        private bool _encloseAwning;
        private bool _removeShedSideWall;
        private bool _createFloor;


        #region Constructors 

        public AwningCreateSequenceCommand(
            string label,  
            string description, 
            Building building,
            Type awningType,
            int leftFrameIndex, 
            int rightFrameIndex,
            int initWidth, 
            int height, 
            ModelAxisDirection orientation,
            bool encloseAwning,
            bool removeShedSideWall,
            bool createFloor
            )
            : base(label, description, building.Environment)
        {

            initCommandParams(building, awningType, leftFrameIndex, rightFrameIndex, initWidth,
                              height, orientation, encloseAwning, removeShedSideWall, createFloor);
        }

        #endregion // Constructors


        public BuildingDesignEnvironment BuildingDesignEnvironment
        {
            get { return Converters.CastTo<BuildingDesignEnvironment>(this.Environment, ensureNonNull: true); }
        }


        public Awning ResultAwning
        {
            get;
            private set;
        }

        private void initCommandParams(
            Building building,
            Type awningType,
            int leftFrameIndex, 
            int rightFrameIndex,
            int initWidth, 
            int height, 
            ModelAxisDirection orientation,
            bool encloseAwning,
            bool removeShedSideWall,
            bool createFloor)
        {
            //Check Input
            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            //Save Params
            _building = building;
            _awningType = awningType;
            _leftFrameIndex = leftFrameIndex;
            _rightFrameIndex = rightFrameIndex;
            _initWidth = initWidth;
            _height = height;
            _orientation = orientation;
            _encloseAwning = encloseAwning;
            _removeShedSideWall = removeShedSideWall;
            _createFloor = createFloor;
        }

        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            //try
            {
                Command command = null;
                SequenceCommand seqCommand = new SequenceCommand("Awning Creating Sequence", "Awning Creating Sequence", this.Environment);

                // STEP 1: Issue Command to create the new awning
                    command = new AwningCreateCommand("Create new awning", "Create awning", _building, _awningType,
                                                        _leftFrameIndex, _rightFrameIndex, _initWidth, _height,
                                                        _orientation);

                    result = command.Execute();
                    if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort
                        return result;

                    var newAwning = ((AwningCreateCommand)command).ResultAwning;
                    ResultAwning = newAwning;


                // STEP 2: Create / Format floors
                    FloorSupplierPart floorSectionPart = _building.DefaultFloorSectionDefinition;

                    if (_createFloor)
                    {
                        SlabFloorPart masterPart = this.Environment.GetEntityAs<SlabFloorPart>(SlabFloorPart.PartId);
                        SlabFloorSupplierPart[] floorSectionTypes = DomainPartsCatalog.GetSupplierPartsAs<SlabFloorSupplierPart>(masterPart, this._building.Domain);

                        double thickness = double.MaxValue;
                        foreach (SlabFloorSupplierPart floorSectionPartCandidate in floorSectionTypes)
                        {
                            if (floorSectionPartCandidate.Thickness < thickness)
                            {
                                floorSectionPart = floorSectionPartCandidate;
                                thickness = floorSectionPartCandidate.Thickness;
                            }
                        }
                    }

                    foreach (var region in newAwning.GetFloorSectionRegions())
                    {
                        // Create floor section
                        var args = new FloorSectionCreateCommandArgs(
                            region.Anchors, 
                            floorSectionPart,
                            (_encloseAwning) ? 0.0 : 100.0, 
                            null
                        );
                        command = new FloorSectionCreateCommand("Add floor to awning", "", _building, args);
                        command.Execute();
                    }   


                // STEP 3: Determine if there are immediate neighbours 
                    Awning leftNeighbour = null;
                    Awning rightNeighbour = null;

                    if (_leftFrameIndex != _building.Frames.FirstIndex)
                    {

                        foreach (Awning awning in _building.Awnings.GetValuesEntitiesAs<Awning>())
                        {
                            if (awning.Orientation == _orientation && awning.RightFrameIndex == _leftFrameIndex)
                            {
                                leftNeighbour = awning;
                                break;
                            }
                        }
                    }

                    if (_rightFrameIndex != _building.Frames.LastIndex)
                    {
                        foreach (Awning awning in _building.Awnings.GetValuesEntitiesAs<Awning>())
                        {
                            if (awning.Orientation == _orientation && awning.LeftFrameIndex == _rightFrameIndex)
                            {
                                rightNeighbour = awning;
                                break;
                            }
                        }
                    }

                // STEP 3: If the to newly created awning is of the same type AND width (and 
                //         height in the case of a barn awning) as its immediate neighbour to 
                //         either the left or right, then merge with the exsisting one.
                    var mergeLeft = leftNeighbour != null 
                        && leftNeighbour.GetType() == _awningType 
                        && leftNeighbour.Width == _initWidth 
                        && leftNeighbour.RoofBaseHeight == _height;

                    var mergeRight = rightNeighbour != null 
                        && rightNeighbour.GetType() == _awningType 
                        && rightNeighbour.Width == _initWidth 
                        && rightNeighbour.RoofBaseHeight == _height;

                    if (mergeLeft || mergeRight)
                    {
                        if (mergeLeft && mergeRight)
                        {
                            command = new AwningMergeCommand("Merge Awning", "Merge with Left and Right neighbours",
                                                             _building,
                                                             new List<Awning>() {leftNeighbour, newAwning, rightNeighbour});
                        }
                        else if (mergeLeft)
                        {
                            command = new AwningMergeCommand("Merge Awning", "Merge with Left and Right neighbours",
                                                             _building,
                                                             new List<Awning>() {leftNeighbour, newAwning});

                        }
                        else // if (mergeRight)
                        {
                            command = new AwningMergeCommand("Merge Awning", "Merge with Left and Right neighbours",
                                                             _building,
                                                             new List<Awning>() {newAwning, rightNeighbour});
                        }

                        result = command.Execute();
                        if (!result.IsSuccess()) //Failed and abort
                            return result;

                        ResultAwning = ((AwningMergeCommand) command).ResultAwning;
                    }

                //STEP 4: Remove Shed side walls ONLY if the enclose awning option is also selected
                    if (_removeShedSideWall && _encloseAwning)
                    {
                        //FindSideWalls
                        Gridline refGridline = null;
                        switch (_orientation)
                        {
                            case ModelAxisDirection.Front:
                                refGridline = _building.GridlineFront;
                                break;

                            case ModelAxisDirection.Rear:
                                refGridline = _building.GridlineRear;
                                break;
                        }

                        var left = ResultAwning.LeftBoundingPortalFrame.GridlineX;
                        var right = ResultAwning.RightBoundingPortalFrame.GridlineX;

                        //TODO Find out the reason walls are no longer referenced by gridlines - I know there is a reason, can't quite remember the cause
                        /*IList<EntityReferenceInfo> refs = gridline.References.GetReferencesByType(_building.Environment.Classes[SideWall.EntityType.CMF_CLASSID]);
                        foreach (var entityReference in refs)
                        {
                            var sideWall = (SideWall)entityReference.SourceEntity;
                        
                            Command wallPunchCommand = new WallPunchCommand("Punch building side wall",
                                                                       "Remove existing building side wall as part of the awning option",
                                                                       _building,
                                                                       sideWall,
                                                                       left,
                                                                       right);
                        }*/

                        foreach (SideWall wall in _building.Walls.GetValuesAs<SideWall>())
                        {
                            if (wall.IsUserRelocatable && wall.AxisGridline == refGridline)
                            {
                                if (wall.End1Gridline.Index < right.Index && wall.End2Gridline.Index > left.Index)
                                {
                                    Command wallPunchCommand = new WallPunchCommand("Punch building side wall",
                                                                                    "Remove existing building side wall as part of the awning option",
                                                                                    _building,
                                                                                    wall,
                                                                                    left,
                                                                                    right);

                                    seqCommand.AddCommand(wallPunchCommand);
                                }
                            }
                        }

                        //YingZ: Test of the effect of executing the sequence command here, on undo (when undo is fixed)
                        if (seqCommand.CommandsCount > 0)
                        {
                            seqCommand.ExecuteInBatch = true;
                            result = seqCommand.Execute();

                            if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort
                                return result;
                        }
                    }

                //STEP 5: Enclose the awning with walls
                    if (_encloseAwning)
                    {
                        result = DoEncloseAwning(ResultAwning);
                        if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort
                            return result;
                    }

                    //STEP 5: Add floor
                    //TODO!


                return result;
            }
        }

        private OperationResult DoEncloseAwning(Awning awning)
        {
            var result = OperationResult.Success;
            var seqCommand = new SequenceCommand("Enclose Awning", "Enclose Awning", this.Environment);

            //Left end 
            DoFillWallGaps(awning.GridlineLeft, awning.GridlineInner, awning.GridlineOuter, ModelAxisDirection.Left, seqCommand);

            //Right end
            DoFillWallGaps(awning.GridlineRight, awning.GridlineInner, awning.GridlineOuter, ModelAxisDirection.Right, seqCommand);

            //SideWall
            DoFillWallGaps(awning.GridlineOuter, awning.GridlineLeft, awning.GridlineRight, awning.Orientation, seqCommand);



            return result;
        }

        private OperationResult DoFillWallGaps(Gridline axisGridline, Gridline gridline1, Gridline gridline2, ModelAxisDirection wallFaceDirection, SequenceCommand sequenceCommand)
        {
            OperationResult result = OperationResult.Success;

            //List<Wall> existingWalls = _building.GetWallsAlongAxis(axisGridline, gridline1, gridline2);

            int startIndex = gridline1.Index < gridline2.Index ? gridline1.Index : gridline2.Index;
            int endIndex = gridline1.Index < gridline2.Index ? gridline2.Index : gridline1.Index;

            int index = startIndex;
            while (index < endIndex)
            {
                List<Wall> existingWalls = Wall.GetWallsAlongAxis(this._building, axisGridline, gridline1, gridline2);

                //Find if any existing walls are 'gapping' the current gridline and
                //(at least) the next gridline in sequence
                bool gapped = false;
                foreach (Wall wall in existingWalls)
                {
                    if (wall.End1Gridline.Index == index ||
                        (wall.End1Gridline.Index < index && wall.End2Gridline.Index > index))
                    {
                        gapped = true;
                        break;
                    }
                }

                if (gapped)
                {
                    index++;
                    continue;
                }

                //If not 'gapped' it means there are no existings walls connecting the current gridline
                //and (at least) the next gridline. Find out how big the gap is
                int gapEnd = endIndex;
                foreach (Wall wall in existingWalls)
                {
                    if (wall.End1Gridline.Index < gapEnd && wall.End1Gridline.Index > index)
                        gapEnd = wall.End1Gridline.Index;
                }

                Gridline end1X;
                Gridline end2X;
                Gridline end1Z;
                Gridline end2Z;
                Class wallClass;
                switch (axisGridline.Axis)
                {
                    case ModelAxis.X: //SideWall
                        end1Z = _building.Grid.GetGridline(ModelAxis.Z, index);
                        end2Z = _building.Grid.GetGridline(ModelAxis.Z, gapEnd);
                        end1X = axisGridline;
                        end2X = axisGridline;
                        wallClass = _building.Environment.Classes[EndWall.EntityType.CMF_CLASSID];
                        break;

                    case ModelAxis.Z: //EndWall
                        end1Z = axisGridline;
                        end2Z = axisGridline;
                        end1X = _building.Grid.GetGridline(ModelAxis.X, index);
                        end2X = _building.Grid.GetGridline(ModelAxis.X, gapEnd);
                        wallClass = _building.Environment.Classes[SideWall.EntityType.CMF_CLASSID];
                        break;

                    default:
                        throw new Exception("Invalid wall axis");
                }

                //Create new wall to bridge the gap
                Command command = new WallCreateSequenceCommand("Create wall",
                                                        "Create wall as part of the enclose awning option",
                                                        _building,
                                                        end1X.Name,
                                                        end2X.Name,
                                                        end1Z.Name,
                                                        end2Z.Name,
                                                        wallClass,
                                                        wallFaceDirection,
                                                        WallAlignment.Outside,
                                                        PropertySetArgs.SystemSpecifiedValue);
                
                result = result.CombineLinked(command.Execute());
                if (!result.IsSuccess())
                    throw new Exception("Error while creating new wall to fill gap between existing walls. Operation reported failure!");

                sequenceCommand.AddCommand(command);

                //Increment the index
                index = gapEnd;
            }

            return result;
        }

        private void createEndWall(Awning awning, Awning neighbour, ModelAxisDirection direction, int frameIndex, SequenceCommand seqCommand)
        {
            Gridline end1Z;
            Gridline end2Z;
            if (neighbour == null)
            {
                end1Z = awning.GridlineOuter;
                end2Z = awning.GridlineInner;
            }
            else
            {
                end1Z = awning.GridlineOuter;
                end2Z = neighbour.GridlineOuter;
            }

            if (end1Z.Index > end2Z.Index)
            {
                Gridline temp = end1Z;
                end1Z = end2Z;
                end2Z = temp;
            }


            Command command = new WallCreateSequenceCommand("Create end wall",
                                                        "Create end wall as part of the enclose awning option",
                                                        _building,
                                                        frameIndex,
                                                        frameIndex,
                                                        end1Z.Name,
                                                        end2Z.Name,
                                                        _building.Environment.Classes[EndWall.EntityType.CMF_CLASSID],
                                                        direction,
                                                        WallAlignment.Outside,
                                                        PropertySetArgs.SystemSpecifiedValue);
            seqCommand.AddCommand(command);
        }
    }
}
