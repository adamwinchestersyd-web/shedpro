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
    public sealed class WallPunchCommand : Command 
    {
        private Building _building;
        private string _targetWallName;
        private string _gridline1Name;
        private string _gridline2Name;
       

        #region Constructors 

        public WallPunchCommand(
            string label,
            string description,
            Building building,
            Wall targetWall,
            Gridline gridline1,
            Gridline gridline2)
            : this(label, description, building, targetWall, gridline1, gridline2, null)
        {
        }

        public WallPunchCommand(
            string label,
            string description,
            Building building,
            Wall targetWall,
            Gridline gridline1,
            Gridline gridline2,
            Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {
            if (building == null || targetWall == null || gridline1 == null || gridline2 == null)
                throw new ArgumentException("arguments must not be null");

            if (targetWall.End1Gridline.Index >= gridline2.Index || targetWall.End2Gridline.Index <= gridline1.Index)
                throw new ArgumentException("Wall outside the bounds of the punch");

            if (gridline1.Index >= gridline2.Index)
                throw new ArgumentException("Index of gridline2 must be larger than index of gridline1");

            if (targetWall.Axis != gridline1.Axis || targetWall.Axis != gridline2.Axis)
                throw new ArgumentException("gridlines must be perpendicular to target wall");

            _building = building;
            _targetWallName = targetWall.Name;
            _gridline1Name = gridline1.Name;
            _gridline2Name = gridline2.Name;
            

            //TODO!!!!
            //YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
            //What's the UNDO of this? A Wall 'Mend' Command of some sort
        }

        #endregion // Constructors


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;
            this.ResultMessages = new MessageCollection();

            try
            {
                Wall targetWall = _building.Namespace.GetEntityByName(_targetWallName) as Wall;
                Gridline gridline1 = _building.Namespace.GetEntityByName(_gridline1Name) as Gridline;
                Gridline gridline2 = _building.Namespace.GetEntityByName(_gridline2Name) as Gridline;
                if (targetWall == null || gridline1 == null || gridline2 == null)
                    throw new Exception("Can not get valid reference to leftNeighbour!");

                //the intended ounch hole is larger than the span of the target wall - delete wall
                if (gridline1.Index <= targetWall.End1Gridline.Index && gridline2.Index >= targetWall.End2Gridline.Index)
                {
                    _building.Walls.DeleteValue(targetWall.Index, PropertySetArgs.SystemSpecifiedValue);
                    targetWall.Destroy();
                }
                else if (gridline1.Index > targetWall.End1Gridline.Index && gridline2.Index < targetWall.End2Gridline.Index)
                {
                    //Punch a hole in the middle - delete the original and add 2 pieces either side of the hole

                    PortalFrame newEnd1Frame = null;
                    PortalFrame newEnd2Frame = null;
                    Gridline end1GridlineZ = null;
                    Gridline end2GridlineZ = null;

                    var seqCommand = new SequenceCommand("Create walls both side of the punch", "Create walls both side of the punch sequence", this.Environment);
                    Command command = null;

                    //First piece
                    switch(targetWall.Axis)
                    {
                        case ModelAxis.X: //Side wall
                            newEnd1Frame = ((SideWall) targetWall).End1PortalFrame;
                            
                            IList<EntityReferenceInfo> portalFrameRefs =
                                gridline1.References.GetReferencesByProperty(_building.Environment.Properties[PortalFrame.EntityType.PROPID_GridlineX]);

                            newEnd2Frame = portalFrameRefs[0].SourceEntity as PortalFrame;

                            end1GridlineZ = end2GridlineZ = targetWall.AxisGridline;
                            break;

                        case ModelAxis.Z: //End wall
                            newEnd1Frame = newEnd2Frame = ((EndWall)targetWall).PortalFrame;
                            end1GridlineZ = targetWall.End1Gridline;
                            end2GridlineZ = gridline1;
                            break;
                    }

                    command = new WallCreateSequenceCommand("Create wall left of the punch",
                                                            "Create wall as part of the wall punch command",
                                                            _building,
                                                            newEnd1Frame,
                                                            newEnd2Frame,
                                                            end1GridlineZ.Name,
                                                            end2GridlineZ.Name,
                                                            targetWall,
                                                            PropertySetArgs.SystemSpecifiedValue);
                    seqCommand.AddCommand(command);
                    //command.Execute();


                    //Second piece
                    switch (targetWall.Axis)
                    {
                        case ModelAxis.X: //Side wall
                            IList<EntityReferenceInfo> portalFrameRefs =
                                gridline2.References.GetReferencesByProperty(_building.Environment.Properties[PortalFrame.EntityType.PROPID_GridlineX]);

                            newEnd1Frame = portalFrameRefs[0].SourceEntity as PortalFrame;
                            newEnd2Frame = ((SideWall)targetWall).End2PortalFrame;
                            end1GridlineZ = end2GridlineZ = targetWall.AxisGridline;
                            break;

                        case ModelAxis.Z: //End wall
                            newEnd1Frame = newEnd2Frame = ((EndWall)targetWall).PortalFrame;
                            end1GridlineZ = gridline2;
                            end2GridlineZ = targetWall.End2Gridline;
                            break;
                    }

                    command = new WallCreateSequenceCommand("Create wall right of the punch",
                                                            "Create wall as part of the wall punch command",
                                                            _building,
                                                            newEnd1Frame,
                                                            newEnd2Frame,
                                                            end1GridlineZ.Name,
                                                            end2GridlineZ.Name,
                                                            targetWall,
                                                            PropertySetArgs.SystemSpecifiedValue);
                    seqCommand.AddCommand(command);
                    //command.Execute();

                    if (seqCommand.CommandsCount > 0)
                    {
                        seqCommand.ExecuteInBatch = true;
                        seqCommand.Execute();
                        //TODO: error handling?
                    }


                    //Delete the original (TODO: need to mind how to restore these on redo when serialisation works)
                    _building.Walls.DeleteValue(targetWall.Index, PropertySetArgs.SystemSpecifiedValue);
                    targetWall.Destroy();
                }
                else
                {
                    Command command = null;

                    Gridline newGridline = null;
                    WallEnd end = WallEnd.NONE;

                    if (gridline2.Index < targetWall.End2Gridline.Index) //lop off end1
                    {
                        newGridline = gridline2;
                        end = WallEnd.End1;
                    }

                    if (gridline1.Index > targetWall.End1Gridline.Index) //lop off end2
                    {
                        newGridline = gridline1;
                        end = WallEnd.End2;
                    }

                    string gridlineXName = targetWall.AxisGridline.Axis == ModelAxis.X
                                               ? targetWall.AxisGridline.Name
                                               : newGridline.Name;

                    string gridlineZName = targetWall.AxisGridline.Axis == ModelAxis.Z
                                               ? targetWall.AxisGridline.Name
                                               : newGridline.Name;
                    
                    string cornerKey = WallCorner.GetKey(targetWall.AxisGridline, newGridline);
                    Object wallCorner = null;
                    if (!_building.WallCorners.TryGetValue(cornerKey, out wallCorner))
                    {
                        command = new WallCornerCreateCommand("Create and add new WallCorner",
                                                                "Create and add new WallCorner for wall end",
                                                                _building,
                                                                gridlineXName,
                                                                gridlineZName,
                                                                true,
                                                                PropertySetArgs.SystemSpecifiedValue);

                        result = command.Execute();
                        if (!result.IsSuccess())
                            throw new Exception("Failed to create new wall corner");

                        wallCorner = ((WallCornerCreateCommand)command).ResultWallCorner;
                        if (wallCorner == null)
                            throw new Exception("Can not get valid reference to WallCorner");
                    }
                    else
                    {
                        ((WallCorner)wallCorner).IsMergable = true;
                    }

                    //Assign new wall corner for this wall
                    targetWall.SetWallCorner(end, (WallCorner)wallCorner);
                }

                result = (OperationResult.Success | OperationResult.DataChanged);
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.SystemError;
                this.ResultMessages.Add(MessageType.SystemError, "There was an error while invoking WallPunchCommandd", e.Message, "");
            }

            // RETURN: SUCCESS if operation successful, or FAILURE + Error Type if unsuccessful
            return result;
        }
       
    }
   
}
