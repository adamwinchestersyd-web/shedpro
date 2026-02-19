using System;
using System.Collections.Generic;
using System.Diagnostics;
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
    public sealed class WallCornerRelocateSequenceCommand : SequenceCommand 
    {
        private Building _building;

        private string _sourceGridlineName;
        private string _targetGridlineName;
        private double _targetCoord;

        private PropertySetArgs _propSetArgs;


        #region Constructors 

        public WallCornerRelocateSequenceCommand(
            string label, 
            string description, 
            Building building,
            string sourceGridlineName,
            double targetCoord,
            PropertySetArgs propSetArgs)
            : this(label, description, building, sourceGridlineName, null, targetCoord, propSetArgs, null)
        {
        }

        public WallCornerRelocateSequenceCommand(
            string label,
            string description,
            Building building,
            string sourceGridlineName,
            string targetGridlineName,
            PropertySetArgs propSetArgs)
            : this(label, description, building, sourceGridlineName, targetGridlineName, -1, propSetArgs, null)
        {
        }

        public WallCornerRelocateSequenceCommand(
            string label,
            string description,
            Building building,
            string sourceGridlineName,
            string targetGridlineName,
            double targetCoord,
            PropertySetArgs propSetArgs)
            : this(label, description, building, sourceGridlineName, targetGridlineName, targetCoord, propSetArgs, null)
        {
        }

        public WallCornerRelocateSequenceCommand(
            string label,
            string description,
            Building building,
            string sourceGridlineName,
            string targetGridlineName,
            double targetCoord,
            PropertySetArgs propSetArgs,
            Command redoCommand)
            : base(label, description, building.Environment)
        {
            initCommandParams(building, sourceGridlineName, targetGridlineName, targetCoord, propSetArgs);
        }

        #endregion // Constructors


        private void initCommandParams(
            Building building,
            string sourceGridlineName,
            string targetGridlineName,
            double targetCoord,
            PropertySetArgs propSetArgs)
        {
            //Check Input
            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            //Save Params
            _building = building;
            _sourceGridlineName = sourceGridlineName;
            _targetGridlineName = targetGridlineName;
            _targetCoord = targetCoord;
            _propSetArgs = propSetArgs;

            this.ExecuteInBatch = true;
        }

        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;
            PropertySetResult propSetResult = new PropertySetResult(OperationResult.Success, null);

            List<WallCorner> wallCornersInBatch = new List<WallCorner>();

            try
            {
                IEntityNamespace nameSpace = _building.Namespace;

                //STEP 1: Gather the components needed for this move
                Gridline sourceGridline = null;
                sourceGridline = nameSpace.GetEntityByName(_sourceGridlineName) as Gridline;
                if (sourceGridline == null)
                    throw new Exception("Can not get valid reference to fromGridline");

                if (sourceGridline.Axis == ModelAxis.Y || sourceGridline.Axis == ModelAxis.NONE)
                    throw new Exception("Wallcorners can only relocate on X and Z axis");

                if (sourceGridline.Axis == ModelAxis.X && _targetGridlineName == null)
                    throw new Exception("Wall corners relocating on X Axis can only be moved to existing PortalFrame supporting gridlines/");

                Gridline targetGridline = null;
                if (_targetGridlineName != null)
                {
                    targetGridline = nameSpace.GetEntityByName(_targetGridlineName) as Gridline;
                    if (targetGridline == null)
                        throw new Exception("Can not get valid reference to toGridline");
                }

                //Just in case - although we should have used some simple logic to skip the scenario before creating the command
                if (sourceGridline == targetGridline)
                    propSetResult = new PropertySetResult(OperationResult.Success, null);

                if (targetGridline == null)  //If toGridline is null, then we need to create new Gridline
                {
                    //By this point we can be sure we want the new gridline on Z Axis
                    Command createZGridline = SimpleGridlineCreateCommand.GetZGridlineCreateCommand(_building, _targetCoord);
                    result = createZGridline.Execute();
                    if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort the rest
                        return result;

                    targetGridline = ((SimpleGridlineCreateCommand) createZGridline).ResultGridline;
                }

                Property prop = (sourceGridline.Axis == ModelAxis.X)
                                    ? _building.Environment.Properties[WallCorner.EntityType.PROPID_GridlineX]
                                    : _building.Environment.Properties[WallCorner.EntityType.PROPID_GridlineZ];

                Class wallCornerClass = sourceGridline.Environment.Classes[WallCorner.EntityType.CMF_CLASSID];
                IList<EntityReferenceInfo> wallCornerRefs = sourceGridline.References.GetReferencesByType(wallCornerClass);
                


                foreach (var entityReference in wallCornerRefs)
                {
                    var originWallCorner = entityReference.SourceEntity as WallCorner;
                    if(originWallCorner == null)
                        throw new Exception("Can not find valid reference to wallCornerToMove");

                    //This is to prevent any wall corner that had been affected by previous changes - eg, if we move a side wall inside the
                    //building to under a TopsideWall, the changes to it's End1 Wall Corner would update it's End2 Wall Corner, and if there
                    //are no other walls on it, it's End2 Wall Corner would have been removed from the building. 
                    if (originWallCorner.Building == null)
                        continue;

                    //If there are ONLY non movable walls on this wall corner, just leave it alone
                    if (originWallCorner.OnlyNonRelocatableWallsEnds)
                        continue;

                    var targetGridlineX = targetGridline.Axis == ModelAxis.X ? targetGridline : originWallCorner.GridlineX;
                    var targetGridlineZ = targetGridline.Axis == ModelAxis.Z ? targetGridline : originWallCorner.GridlineZ;
                    var key = WallCorner.GetKey(targetGridlineX, targetGridlineZ);

                    Entity targetWallCorner;
                    _building.WallCorners.TryGetValue(key, out targetWallCorner);

                    //Check to see if there are any existing wall corners on the crossing of gridlines we are moving to (targetWallCorner)
                    if (targetWallCorner != null || originWallCorner.IsEndOfNonUserRelocatableWall)
                    {
                        WallCorner source;
                        WallCorner destination;

                        if (targetWallCorner != null)
                        {
                            // There is an existing target wall corner at the destination location. We need to move all user-relocatable 
                            // walls to the existing wall corner - or "overwrite" the existing corner with walls from the source (mergable) 
                            // wall corner. 
                            
                            // If neither wall corner is mergable then we have an exception (we should not find ourselves in 
                            // this situation as the candidate "target" locations should have been chosen based on whether 
                            // one of the corners was mergable)
                            if (!originWallCorner.IsMergable && !((WallCorner)targetWallCorner).IsMergable)
                                throw new Exception("Can only relocate wall corner if either the one to be moved or the one 'in position' is mergable");

                            source = originWallCorner.IsMergable ? (WallCorner)targetWallCorner : originWallCorner;
                            destination = originWallCorner.IsMergable ? originWallCorner : (WallCorner)targetWallCorner;
                        } 
                        else
                        {
                            // If there are any non user relocatable walls on the original, we would create a new wall corner at
                            // destination (target) and move all the movable ones to it

                            Command command = new WallCornerCreateCommand("Create and add new WallCorner",
                                                              "Create and add new WallCorner for wall end",
                                                              _building,
                                                              targetGridlineX.Name,
                                                              targetGridlineZ.Name,
                                                              false, //note the false here because user movable wall will be on this one
                                                              PropertySetArgs.SystemSpecifiedValue);

                            result = command.Execute();
                            if (!result.IsSuccess())
                                throw new Exception("Failed to create new wall corner");

                            source = originWallCorner;

                            destination = ((WallCornerCreateCommand)command).ResultWallCorner;
                            if (destination == null)
                                throw new Exception("Can not get valid reference to WallCorner");
                        }

                        source.IsBatchWallUpdateInProgressREMOVEME = true;
                        wallCornersInBatch.Add(source);
                        destination.IsBatchWallUpdateInProgressREMOVEME = true;
                        wallCornersInBatch.Add(destination);

                        source.MoveWallsTo(destination, true);
                    }
                    else
                    {
                        originWallCorner.IsBatchWallUpdateInProgressREMOVEME = true;
                        wallCornersInBatch.Add(originWallCorner);

                        //If there are no non user relocatable walls on the original, we simply move it to the new position
                        propSetResult.Merge(originWallCorner.SetSimplePropertyValue(prop.Name, targetGridline, _propSetArgs));
                    }
                }

                //If there are no more wall corners on the original gridline, set the PrimaryWallDirection to NONE.
                if (!sourceGridline.References.IsReferencedByType(wallCornerClass))
                {
                    propSetResult.Merge(sourceGridline.SetSimplePropertyValue(
                        Gridline.EntityType.PROPNAME_PrimaryWallDirection, (int) ModelAxisDirection.NONE, _propSetArgs));
                }
            }
            catch (Exception e)
            {
                propSetResult = new PropertySetResult(OperationResult.SystemError, null, MessageType.SystemError, "There was an error while performing WallCornerRelocateSequenceCommand", e.Message, "");
            }
            finally
            {
                //// FLAG: Any wall corners placed into batch mode as NOT in batch mode.
                foreach (var corner in wallCornersInBatch)
                {
                    corner.IsBatchWallUpdateInProgressREMOVEME = false;
                }
            }

            ResultMessages = propSetResult.MessageCount > 0 ? 
                propSetResult.Messages : 
                null;

            return propSetResult.Status;
        }

        //private void _relocateWalls(WallCorner source, WallCorner destination)
        //{
        //    //Move the user relocatable walls in the collection from the mergable wall corner 
        //    source.MoveWallsTo(destination, true);

        //    //This will allow toTakeOVer pickup any walls passing through it
        //    destination.UpdateWallCollections();

        //    //Anywalls remaining in toRemove would be walls passing through it. if this occurs on a single axis, the 
        //    //toRemove wall corner would clean itself up

        //    //Update IsMergable property for the wall corners now that we had walls added to/ removed from it 
        //    //maybe let wall corner self update this??? But how to avoid un-necessary updates when we are in the
        //    //middle of something?
        //    source.UpdateIsMergable();
        //    destination.UpdateIsMergable();
        //}

        /// <summary>
        /// Find the 'limit' for the wall (corner) grapples movement.
        /// </summary>
        /// <param name="movingFromGridline"></param>
        /// <param name="step"></param>
        /// <returns></returns>
        private static Gridline GetWallCornerMovementLimit(Gridline movingFromGridline, int step)
        {
            var building = movingFromGridline.Building;
            var gridAxis = (GridAxis)movingFromGridline.Parent;

            var wallCornerClass = building.Environment.Classes[WallCorner.EntityType.CMF_CLASSID];
            var portalFrameClass = building.Environment.Classes[PortalFrame.EntityType.CMF_CLASSID];

            bool movingWallCornersAllMergable = true;

            IList<EntityReferenceInfo> movingWallCornerRefs = movingFromGridline.References.GetReferencesByType(wallCornerClass);
            foreach (var entityReference in movingWallCornerRefs)
            {
                var movingWallCorner = entityReference.SourceEntity as WallCorner;
                if (!movingWallCorner.IsMergable)
                {
                    movingWallCornersAllMergable = false;
                    break;
                }
            }

            for (int i = movingFromGridline.Index + step; i >= 0 && i < gridAxis.Gridlines.Count; i += step)
            {
                var gridlineToCheck = (Gridline)gridAxis.Gridlines[i];

                //For the X Axis, we can only move the grapple onto a gridline that is referenced by a PortalFrame(GridlineX)
                if (movingFromGridline.Axis == ModelAxis.X && !gridlineToCheck.References.IsReferencedByType(portalFrameClass))
                {
                    return gridlineToCheck;
                }

                //If there are existing wall corners on the gridline we are checking, then we can only move 'onto' 
                //it, if none of the existing wall corners have the property IsMergable set to true, or that all the 
                //wall corners on the grindline we are moving are mergable.
                if (!movingWallCornersAllMergable)
                {
                    IList<EntityReferenceInfo> existingWallCornerRefs = gridlineToCheck.References.GetReferencesByType(wallCornerClass);
                    foreach (var entityReference in existingWallCornerRefs)
                    {
                        WallCorner existingWallCorner = entityReference.SourceEntity as WallCorner;
                        if (!existingWallCorner.IsMergable)
                        {
                            return gridlineToCheck;
                        }
                    }
                }
            }

            return null;
        }

        public static GridlineGrapple GetWallCornerGrapple(Gridline referenceGridline, string grappleName, DimensionSizingMode sizingMode)
        {
            // STEP 1: Find all user-relocatable corners along the specified gridline 
            //         and abort if none found
                var corners = WallCorner.GetWallCorners(referenceGridline, requireUserRelocatable: true);
                if (corners.Count == 0)
                    return null;

            // STEP 2: Establish parameters for grapple
                var gridAxis = (GridAxis) referenceGridline.Parent;
                int startIdx = 0;
                int endIdx = gridAxis.Gridlines.Count - 1;
                Gridline prev = GetWallCornerMovementLimit(referenceGridline, -1);
                Gridline next = GetWallCornerMovementLimit(referenceGridline, 1);

                if (prev != null)
                    startIdx = prev.Index + 1;
                if (next != null)
                    endIdx = next.Index - 1;

                var stops = new List<Gridline>();
                for (int i = startIdx; i <= endIdx; i++)
                    stops.Add(gridAxis.Gridlines[i] as Gridline);

                var grapple = new GridlineGrapple(referenceGridline, DimensionEndType.Movable, grappleName, referenceGridline);
                grapple.GridlineStops = stops;
                grapple.SizingMode = sizingMode | DimensionSizingMode.Draggable;

                if (sizingMode == DimensionSizingMode.FullyFlexible)
                {
                    //TODO: define this properly somewhere
                    const double WallGrappleSafeOffset = 350;

                    grapple.LengthMinimum = prev != null
                                                ? Math.Abs(referenceGridline.Coordinate - (prev.Coordinate + WallGrappleSafeOffset))
                                                : Math.Abs(referenceGridline.Coordinate -
                                                           ((Gridline) gridAxis.Gridlines[startIdx]).Coordinate);

                    grapple.LengthMaximum = next != null
                                                ? Math.Abs((next.Coordinate - WallGrappleSafeOffset) - referenceGridline.Coordinate)
                                                : Math.Abs(((Gridline) gridAxis.Gridlines[endIdx]).Coordinate -
                                                           referenceGridline.Coordinate);
                }
            
            // RETURN: An initialised grapple instance
            return grapple;
        }
        
    }
}
