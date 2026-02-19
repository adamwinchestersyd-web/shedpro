using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;

using Resolv.CMF.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;


namespace ForeSite.Designer.Commanding
{
    public sealed class WallCreateSequenceCommand : SequenceCommand 
    {
        private Building _building;

        private string _end1GridlineXName;
        private string _end2GridlineXName;

        private string _end1GridlineZName;
        private string _end2GridlineZName;

        private double _end1ZCoord;
        private double _end2ZCoord;

        private double? _topHeight;
        private double? _bottomHeight;

        private Class _wallType;
        private ModelAxisDirection _wallFaceDirection;
        private WallAlignment _wallAlignment;

        private bool _makeWallCornerMergable;

        private ModelAxis _wallAxis;

        private PropertySetArgs _propSetArgs;


        #region Constructors 

        public WallCreateSequenceCommand(
            string label,
            string description,
            Building building,
            PortalFrame end1PortalFrame,
            PortalFrame end2PortalFrame,
            string end1GridlineZName,
            string end2GridlineZName,
            Wall prototypeWall,
            PropertySetArgs propSetArgs)
            : this(label, description, building, end1PortalFrame.GridlineX.Name, end2PortalFrame.GridlineX.Name, end1GridlineZName, end2GridlineZName,
                   0, 0, prototypeWall.TopHeight, prototypeWall.BottomHeight,
                   prototypeWall.Class, prototypeWall.WallFaceDirection, prototypeWall.WallAlignment, false, propSetArgs, null)
        {
        }

        //public WallCreateSequenceCommand(
        //    string label,
        //    string description,
        //    Building building,
        //    string end1GridlineXName,
        //    string end2GridlineXName,
        //    string end1GridlineZName,
        //    string end2GridlineZName,
        //    Wall prototypeWall,
        //    PropertySetArgs propSetArgs)
        //    : this(label, description, building, end1GridlineXName, end2GridlineXName, end1GridlineZName, end2GridlineZName,
        //           0, 0, prototypeWall.TopHeight, prototypeWall.BottomHeight,
        //           prototypeWall.Class, prototypeWall.WallFaceDirection, prototypeWall.WallAlignment, false, propSetArgs, null)
        //{
        //}

        public WallCreateSequenceCommand(
            string label,
            string description,
            Building building,
            int end1PortalFrameIndex,
            int end2PortalFrameIndex,
            string end1GridlineZName,
            string end2GridlineZName,
            Class wallType,
            ModelAxisDirection wallFaceDirection,
            WallAlignment wallAlignment,
            PropertySetArgs propSetArgs)
            : this(label, description, building, ((PortalFrame)(building.Frames[end1PortalFrameIndex])).GridlineX.Name, ((PortalFrame)(building.Frames[end2PortalFrameIndex])).GridlineX.Name, end1GridlineZName, end2GridlineZName, 0, 0, null, null, wallType, wallFaceDirection, wallAlignment, false, propSetArgs, null)
        {
        }

        public WallCreateSequenceCommand(
            string label,
            string description,
            Building building,
            string end1GridlineXName,
            string end2GridlineXName,
            string end1GridlineZName,
            string end2GridlineZName,
            Class wallType,
            ModelAxisDirection wallFaceDirection,
            WallAlignment wallAlignment,
            PropertySetArgs propSetArgs)
            : this(label, description, building, end1GridlineXName, end2GridlineXName, end1GridlineZName, end2GridlineZName, 0, 0, null, null, wallType, wallFaceDirection, wallAlignment, false, propSetArgs, null)
        {
        }

        public WallCreateSequenceCommand(
            string label,
            string description,
            Building building,
            PortalFrame end1PortalFrame,
            PortalFrame end2PortalFrame,
            string end1GridlineZName,
            string end2GridlineZName,
            double end1ZCoord,
            double end2ZCoord,
            Class wallType,
            ModelAxisDirection wallFaceDirection,
            WallAlignment wallAlignment,
            PropertySetArgs propSetArgs)
            : this(label, description, building, end1PortalFrame.GridlineX.Name, end2PortalFrame.GridlineX.Name, end1GridlineZName, end2GridlineZName, end1ZCoord, end2ZCoord, null, null, wallType, wallFaceDirection, wallAlignment, false, propSetArgs, null)
        {
        }

        //public WallCreateSequenceCommand(
        //    string label, 
        //    string description, 
        //    Building building,
        //    string end1GridlineXName,
        //    string end2GridlineXName,
        //    string end1GridlineZName,
        //    string end2GridlineZName,
        //    double end1ZCoord,
        //    double end2ZCoord,
        //    Class wallType,
        //    ModelAxisDirection wallFaceDirection,
        //    WallAlignment wallAlignment,
        //    PropertySetArgs propSetArgs)
        //    : this(label, description, building, end1GridlineXName, end2GridlineXName, end1GridlineZName, end2GridlineZName, end1ZCoord, end2ZCoord, null, null, wallType, wallFaceDirection, wallAlignment, false, propSetArgs, null)
        //{
        //}

        public WallCreateSequenceCommand(
           string label,
           string description,
           Building building,
           int end1PortalFrameIndex,
           int end2PortalFrameIndex,
           string end1GridlineZName,
           string end2GridlineZName,
           double end1ZCoord,
           double end2ZCoord,
           double? topHeight,
           double? bottomHeight,
           Class wallType,
           ModelAxisDirection wallFaceDirection,
           WallAlignment wallAlignment,
           bool makeWallCornerMergable,
           PropertySetArgs propSetArgs)
            : this(label, description, building, ((PortalFrame)(building.Frames[end1PortalFrameIndex])).GridlineX.Name, ((PortalFrame)(building.Frames[end2PortalFrameIndex])).GridlineX.Name, end1GridlineZName, end2GridlineZName, end1ZCoord, end2ZCoord, topHeight, bottomHeight, wallType, wallFaceDirection, wallAlignment, makeWallCornerMergable, propSetArgs, null)
        {
        }

        //public WallCreateSequenceCommand(
        //    string label,
        //    string description,
        //    Building building,
        //    PortalFrame end1PortalFrame,
        //    PortalFrame end2PortalFrame,
        //    string end1GridlineZName,
        //    string end2GridlineZName,
        //    double end1ZCoord,
        //    double end2ZCoord,
        //    double? topHeight,
        //    double? bottomHeight,
        //    Class wallType,
        //    ModelAxisDirection wallFaceDirection,
        //    WallAlignment wallAlignment,
        //    bool makeWallCornerMergable,
        //    PropertySetArgs propSetArgs)
        //    : this(label, description, building, end1PortalFrame.GridlineX.Name, end2PortalFrame.GridlineX.Name, end1GridlineZName, end2GridlineZName, end1ZCoord, end2ZCoord, topHeight, bottomHeight, wallType, wallFaceDirection, wallAlignment, makeWallCornerMergable, propSetArgs, null)
        //{
        //}

        //public WallCreateSequenceCommand(
        //    string label,
        //    string description,
        //    Building building,
        //    string end1GridlineXName,
        //    string end2GridlineXName,
        //    string end1GridlineZName,
        //    string end2GridlineZName,
        //    double end1ZCoord,
        //    double end2ZCoord,
        //    double? topHeight,
        //    double? bottomHeight,
        //    Class wallType,
        //    ModelAxisDirection wallFaceDirection,
        //    WallAlignment wallAlignment,
        //    bool makeWallCornerMergable,
        //    PropertySetArgs propSetArgs)
        //    : this(label, description, building, end1GridlineXName, end2GridlineXName, end1GridlineZName, end2GridlineZName, end1ZCoord, end2ZCoord, topHeight, bottomHeight, wallType, wallFaceDirection, wallAlignment, makeWallCornerMergable, propSetArgs, null)
        //{
        //}

        public WallCreateSequenceCommand(
            string label,
            string description,
            Building building,
            string end1GridlineXName,
            string end2GridlineXName,
            string end1GridlineZName,
            string end2GridlineZName,
            double end1ZCoord,
            double end2ZCoord,
            double? topHeight,
            double? bottomHeight,
            Class wallType,
            ModelAxisDirection wallFaceDirection,
            WallAlignment wallAlignment,
            bool makeWallCornerMergable,
            PropertySetArgs propSetArgs,
            Command redoCommand)
            : base(label, description, building.Environment)
        {
            initCommandParams(building, end1GridlineXName, end2GridlineXName, end1GridlineZName, end2GridlineZName,
                              end1ZCoord, end2ZCoord, topHeight, bottomHeight, wallType, wallFaceDirection,
                              wallAlignment, makeWallCornerMergable, propSetArgs);
        }

        #endregion // Constructors



        public List<Wall> ResultWalls
        {
            get;
            private set;
        }

        private void initCommandParams(
            Building building,
            string end1GridlineXName,
            string end2GridlineXName,
            string end1GridlineZName,
            string end2GridlineZName,
            double end1ZCoord,
            double end2ZCoord,
            double? topHeight,
            double? bottomHeight,
            Class wallType,
            ModelAxisDirection wallFaceDirection,
            WallAlignment wallAlignment,
            bool makeWallCornerMergable,
            PropertySetArgs propSetArgs)
        {
            //Check Input
            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            if (end1GridlineXName == null || end2GridlineXName == null)
                throw new ArgumentException("X Gridlines must be valid");

            //Save Params
            _building = building;
            _end1GridlineXName = end1GridlineXName;
            _end2GridlineXName = end2GridlineXName;
            _end1GridlineZName = end1GridlineZName;
            _end2GridlineZName = end2GridlineZName;
            _end1ZCoord = end1ZCoord;
            _end2ZCoord = end2ZCoord;
            _topHeight = topHeight;
            _bottomHeight = bottomHeight;
            _wallType = wallType;
            _wallFaceDirection = wallFaceDirection;
            _wallAlignment = wallAlignment;
            _makeWallCornerMergable = makeWallCornerMergable;
            _propSetArgs = propSetArgs;

            Class endWallBaseClass = _building.Environment.Classes[EndWall.EntityType.CMF_CLASSID];
            if (_wallType.InheritsFrom(endWallBaseClass))
                _wallAxis = ModelAxis.Z;
            else
                _wallAxis = ModelAxis.X;
        }

        //TODO change to return PropertySetResult?
        private OperationResult getWallCorner(Gridline gridline1, Gridline gridline2, ref WallCorner wallCorner)
        {
            //Check if there is existing WallCorner on the cross section of the gridlines, and create a new one if not
            string cornerKey = WallCorner.GetKey(gridline1, gridline2);

            Object obj = null;
            if(_building.WallCorners.TryGetValue(cornerKey, out obj))
            {
                wallCorner = obj as WallCorner;
                if(wallCorner == null)
                    throw new Exception("Can not get valid reference to WallCorner");

                return OperationResult.Success;
            }
            else
            {
                Gridline gridlineX = gridline1.Axis == ModelAxis.X ? gridline1 : gridline2;
                Gridline gridlineZ = gridline1.Axis == ModelAxis.Z ? gridline1 : gridline2;

                Command command = new WallCornerCreateCommand("Create and add new WallCorner",
                                                              "Create and add new WallCorner",
                                                              _building,
                                                              gridlineX.Name,
                                                              gridlineZ.Name,
                                                              _makeWallCornerMergable,
                                                              _propSetArgs);

                OperationResult result = command.Execute();
                if((result & OperationResult.Success) == OperationResult.Success)
                {
                    this.AddCommand(command);
                    wallCorner = ((WallCornerCreateCommand)command).ResultWallCorner;    
                    if(wallCorner == null)
                        throw new Exception("Can not get valid reference to WallCorner");
                }
                return result;
            }
        }

        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            ResultWalls = new List<Wall>();

            IEntityNamespace nameSpace = _building.Namespace;

            var end1GridlineX = nameSpace.GetEntityByName(_end1GridlineXName) as Gridline;
            var end2GridlineX = nameSpace.GetEntityByName(_end2GridlineXName) as Gridline;
            if (end1GridlineX == null || end2GridlineX == null)
                throw new Exception("Can not get valid reference to X Gridlines");
                
            Gridline end1GridlineZ = null;
            if (_end1GridlineZName != null)
            {
                end1GridlineZ = nameSpace.GetEntityByName(_end1GridlineZName) as Gridline;
                if (end1GridlineZ == null)
                    throw new Exception("Can not get valid reference to gridlineZ");
            }
            Gridline end2GridlineZ = null;
            if (_end2GridlineZName != null)
            {
                end2GridlineZ = nameSpace.GetEntityByName(_end2GridlineZName) as Gridline;
                if (end2GridlineZ == null)
                    throw new Exception("Can not get valid reference to gridlineZ");
            }

            if (end1GridlineZ == null)  //If any of the gridlineZ is null, then we need to create new Gridline
            {
                Command createZGridline = SimpleGridlineCreateCommand.GetZGridlineCreateCommand(_building, _end1ZCoord);
                result = createZGridline.Execute();
                if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort the rest
                    return result;

                end1GridlineZ = ((SimpleGridlineCreateCommand) createZGridline).ResultGridline;

                //set the PrimaryWallFacing property for the created gridline
                if (_wallAxis == ModelAxis.Z) 
                    end1GridlineZ.PrimaryWallDirection = ModelAxisDirection.Rear;
                else 
                    end1GridlineZ.PrimaryWallDirection = _wallFaceDirection;
            }
            if (end2GridlineZ == null)
            {
                if (_wallAxis == ModelAxis.Z) 
                {
                    Command createZGridline = SimpleGridlineCreateCommand.GetZGridlineCreateCommand(_building, _end2ZCoord);
                    result = createZGridline.Execute();
                    if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort
                        return result;

                    end2GridlineZ = ((SimpleGridlineCreateCommand) createZGridline).ResultGridline;

                    //set the PrimaryWallFacing property for the created gridline
                    end2GridlineZ.PrimaryWallDirection = ModelAxisDirection.Front;
                }
                else
                    end2GridlineZ = end1GridlineZ;
            }

            //set the PrimaryWallFacing property for the special gridline (Building.GridlineCenter) the first time a wall is attached to it
            if (_wallAxis == ModelAxis.Z) 
            {
                if (end1GridlineZ == _building.GridlineCenter && end1GridlineZ.PrimaryWallDirection == ModelAxisDirection.NONE)
                    end1GridlineZ.PrimaryWallDirection = ModelAxisDirection.Rear;
                else if (end2GridlineZ == _building.GridlineCenter && end2GridlineZ.PrimaryWallDirection == ModelAxisDirection.NONE)
                    end2GridlineZ.PrimaryWallDirection = ModelAxisDirection.Front;
            }
            else
            {
                if (end1GridlineZ == _building.GridlineCenter && end1GridlineZ.PrimaryWallDirection == ModelAxisDirection.NONE)
                    end1GridlineZ.PrimaryWallDirection = _wallFaceDirection;
            }

            //Check to see if we should merge or split the intended wall into separate walls

            //Check if there is existing WallCorner on the cross section of the gridlines, and create a new one if not
            WallCorner firstWallCorner = null;
            result = getWallCorner(end1GridlineX, end1GridlineZ, ref firstWallCorner);
            if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort
                return result;

            WallCorner lastWallCorner = null;
            result = getWallCorner(end2GridlineX, end2GridlineZ, ref lastWallCorner);
            if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort
                return result;


            //TODO: Consider how to handle this in an UNDO command
            //Check if there are existing walls attached to the wall corners, and are of the same facing

            //TODO: Disabled for a temp solution to Awning Enclosure option...
            Wall mergeablePrev = firstWallCorner.FindMergeableWall(-1, Wall.ResolveTopHeightCoodinate(_topHeight, _building), Wall.ResolveBottomHeightCoodinate(_bottomHeight, _building), _wallFaceDirection);
            Wall mergeableNext = lastWallCorner.FindMergeableWall(1, Wall.ResolveTopHeightCoodinate(_topHeight, _building), Wall.ResolveBottomHeightCoodinate(_bottomHeight, _building), _wallFaceDirection);
                
            if (mergeablePrev != null) //delete the old prev wall and recreate to the new length
            {
                //Reassign the end 1 corner to be the prev neighbour's end 1 corner
                firstWallCorner = mergeablePrev.End1WallCorner;
                firstWallCorner.IsBatchWallUpdateInProgressREMOVEME = true;

                //TODO: remove the reference of mergable from it's wall corner's wall collection?
                //TODO: WallDeleteCommand
                _building.Walls.DeleteValue(mergeablePrev.Index, _propSetArgs);
            }
            if (mergeableNext != null) //delete the old next wall and recreate to the new length
            {
                //Reassign the end 2 corner to be the front neighbour's end 2 corner
                lastWallCorner = mergeableNext.End2WallCorner;
                lastWallCorner.IsBatchWallUpdateInProgressREMOVEME = true;

                //TODO: remove the reference of mergable from it's wall corner's wall collection?
                //TODO: WallDeleteCommand
                _building.Walls.DeleteValue(mergeableNext.Index, _propSetArgs);
            }

            List<WallCorner> wallCorners;
            result = _getWallCorners(firstWallCorner, lastWallCorner, out wallCorners);
            if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort
                return result;
                 

            //Create the wall(s), for splittable types we create walls between each pair of wall corners
            //for non splittable types we create a single wall betweent he first and last

            //TODO: Find better ways to test this condition: Maybe add a static property getter?
            if (_wallType == _building.Environment.Classes[TopSideWall.EntityType.CMF_CLASSID] ||
                _wallType == _building.Environment.Classes[GableInfill.EntityType.CMF_CLASSID])
            {
                result = _createWall(firstWallCorner, lastWallCorner);
                if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort
                    return result;
            }
            else
            {
                for (int i = 0; i < wallCorners.Count - 1; i++)
                {
                    result = _createWall(wallCorners[i], wallCorners[i + 1]);
                    if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort
                        return result;
                }
            }

            foreach (WallCorner corner in wallCorners)
            {
                //Unset any "batch wall update" flags that may have been set in wall corner.
                corner.IsBatchWallUpdateInProgressREMOVEME = false;

                //Check for intersected walls and update wall corner on intersection(s)
                corner.InvalidateModel();

                //For all the wall corners along the axis of the new wall(s) created, find and split
                //any (existing) walls that are now intersected by the newly created ones.
                _splitWalls(corner);

            }

            return result;
        }

        private OperationResult _createWall(WallCorner end1WallCorner, WallCorner end2WallCorner)
        {
            OperationResult result = OperationResult.Success;
            Command command = new WallCreateCommand("Create new Wall",
                                                    "Create new Wall",
                                                    _building,
                                                    end1WallCorner.Name,
                                                    end2WallCorner.Name,
                                                    _wallType,
                                                    _wallFaceDirection,
                                                    _wallAlignment,
                                                    _topHeight,
                                                    _bottomHeight,
                                                    _propSetArgs);

            result = command.Execute();
            if ((result & OperationResult.Success) == OperationResult.Success)
            {
                this.AddCommand(command);
                //Assign to ResultWalls
                ResultWalls.Add(((WallCreateCommand) command).ResultWall);
            }
            
            return result;
        }

        private OperationResult _splitWalls(WallCorner corner)
        {
            OperationResult result = OperationResult.Success;

            // Get walls to left of split as disconnected array
            var leftOfSplit = _wallAxis == ModelAxis.X
                                ? corner.RearWalls.ToArray<Wall>()
                                : corner.LeftWalls.ToArray<Wall>();

            // Get walls to right of split as disconnected indexed array (dictionary)
            var rightOfSplit = _wallAxis == ModelAxis.X
                                ? corner.FrontWalls.ToDictionary<Wall>()
                                : corner.RightWalls.ToDictionary<Wall>();

            foreach(Wall wall in leftOfSplit)
            {
                // Skip non-splittable walls (e.g. barn awning top-side walls)
                if (!wall.IsSplittable) continue;

                string wallEID = wall.Id.ToString();
                
                if (rightOfSplit.ContainsKey(wallEID)) //This is a pass through AND splittable wall
                {
                    WallCorner originalEnd2 = wall.End2WallCorner;
                    originalEnd2.IsBatchWallUpdateInProgressREMOVEME = true;

                    //set the original pass through wall's end 2 to this wall corner, effectively 'shrinks it
                    //TODO: make this into a command for undo
                    wall.End2WallCorner = corner;

                    //create a new wall that starts at this corner and ends at the original's end 2
                    Command command = new WallCreateCommand("Create new Wall",
                                                            "Create new Wall",
                                                            _building,
                                                            corner.Name,
                                                            originalEnd2.Name,
                                                            wall.Class,
                                                            wall.WallFaceDirection,
                                                            wall.WallAlignment,
                                                            wall.TopHeight,
                                                            wall.BottomHeight,
                                                            _propSetArgs);

                    result = command.Execute();

                    originalEnd2.IsBatchWallUpdateInProgressREMOVEME = false;

                    if ((result & OperationResult.Success) == OperationResult.Success)
                        this.AddCommand(command);
                    else
                        return result;
                }
            }

            return result;
        }

        private OperationResult _getWallCorners(WallCorner first, WallCorner last, out List<WallCorner> wallCorners)
        {
            OperationResult result = OperationResult.Success;

            if(first == null || last == null)
                throw new Exception("first or last wall corner can not be null");

            //Add the first
            wallCorners = new List<WallCorner>();
            wallCorners.Add(first);

            //determine axis gridline, start and end gridlines
            Gridline axisGridline = null;
            Gridline firstGridline = null;
            Gridline lastGridline = null;
            ModelAxis perpendicularAxis;

            if (_wallAxis == ModelAxis.Z)
            {
                axisGridline = first.GridlineX;
                firstGridline = first.GridlineZ;
                lastGridline = last.GridlineZ;
                perpendicularAxis = ModelAxis.X;
            }
            else
            {
                axisGridline = first.GridlineZ;
                firstGridline = first.GridlineX;
                lastGridline = last.GridlineX;
                perpendicularAxis = ModelAxis.Z;
            }

            //Check if any existing wall will 'intersect' the intended new wall's path
            SortedList<int, Gridline> intersectingGridlines = new SortedList<int, Gridline>();
            foreach (Wall wall in _building.Walls.GetValuesEntitiesAs<Wall>())
            {
                if (wall.Axis == perpendicularAxis)
                {
                    if(!intersectingGridlines.ContainsKey(wall.AxisGridline.Index))
                    {
                        if((wall.AxisGridline.Index > firstGridline.Index && wall.AxisGridline.Index < lastGridline.Index) &&
                           (wall.End1Gridline.Index <= axisGridline.Index && wall.End2Gridline.Index >= axisGridline.Index))
                        {
                            intersectingGridlines.Add(wall.AxisGridline.Index, wall.AxisGridline);
                        }
                    }
                }
            }

            //Find or generate wall corners and add to the list
            foreach(int key in intersectingGridlines.Keys)
            {
                WallCorner wallCorner = null;
                Gridline perpendicularGridline = intersectingGridlines[key];
                result = getWallCorner(axisGridline, perpendicularGridline, ref wallCorner); //create or find existing wall corner @ intersection
                if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort
                {
                    wallCorners = null;
                    return result;
                }

                wallCorners.Add(wallCorner);
            }

            //Add the last
            wallCorners.Add(last);

            return result;
        }
    }
}
