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
    public sealed class AwningRemoveCommand : Command 
    {
        Building _building;
        string _awningName;
       

        #region Constructors 

        public AwningRemoveCommand(
            string label, 
            string description, 
            Building building,
            Awning awning)
            : this(label, description, building, awning, null)
        {
        }

        public AwningRemoveCommand(
            string label,  
            string description, 
            Building building, 
            Awning awning, 
            Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {
            if (building == null)
                throw new ArgumentException("building must not be null");
            if (awning == null)
                throw new ArgumentException("awning must not be null");

            _building = building;
            _awningName = awning.Name;
                        
            //TODO
            //YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
            //if (redoCommand == null)
            //    new AwningCreateCommand("Undo " + label, "", building, awning, awningIndex, leftFrameIndex, rightFrameIndex, width, height, roofPitchDegrees, orientation, this);
        }

        #endregion // Constructors


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            try
            {

                Awning awningToRemove = _building.Namespace.GetEntityByName(_awningName) as Awning;
                if (awningToRemove == null)
                    throw new Exception("Can not get valid reference to awningToRemove");

                RemoveAwning(_building, awningToRemove);

                result = OperationResult.Success | OperationResult.DataChanged;
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.Cancelled;
                ResultMessages.Add(MessageType.SystemError, "There was an error while performing AwningRemoveCommand", e.Message, "");
            }

            return result;
        }

        //This is made public static because the AwningTool need to call this method to purge a dummy awning.
        //We are looking at changing the tool eventually and can then make this method private to the command
        public static void RemoveAwning(Building building, Awning awning)
        {
            // STEP 1: Remove awning floor sections
            RemoveAwningFloorSections(building, awning);



            // STEP 2: Remove awning frames
                int leftFrameIndex = awning.LeftFrameIndex;
                int rightFrameIndex = awning.RightFrameIndex;
                ModelAxisDirection orientation = awning.Orientation;

                for (int i = leftFrameIndex; i <= rightFrameIndex; i++)
                {
                    if (((PortalFrame)building.Frames[i]).GetAwningFrame(orientation).ParentAwning == awning)
                    {
                        if (ShouldRemoveAwningFrameAtPos(i, awning)) // this means we can just remove this one
                        {
                            //YingZ: Note, be careful Not to use GetExsistingAwningFrameAtPortalFramePos(i) here, ie
                            //AwningFrame exsistingAwningFrame = GetExsistingAwningFrameAtPortalFramePos(i);
                            //exsistingAwningFrame = null;
                            //The above will NOT null the original AwningFrame - find out how to return by
                            //reference in c#???

                            ((PortalFrame) building.Frames[i]).RemoveAwningFrame(orientation);
                        }
                        else if (ShouldRestoreAwningFrameAtPos(i, awning, leftFrameIndex, rightFrameIndex))
                        {
                            Awning neighbour;
                            if (i == leftFrameIndex)
                                neighbour = awning.GetNeighbourAwningLeft();
                            else if (i == rightFrameIndex)
                                neighbour = awning.GetNeighbourAwningRight();
                            else
                                throw new Exception(
                                    "ShouldRestoreAwningFrameAtPos: position is not the left or right most in awning.");

                            if (neighbour != null)
                            {
                                AwningFrame awningFrameToRestore =
                                    ((PortalFrame) building.Frames[i]).GetAwningFrame(orientation);
                                if (orientation == ModelAxisDirection.Front)
                                    awningFrameToRestore.ParentAwning = neighbour;
                                else if (orientation == ModelAxisDirection.Rear)
                                    awningFrameToRestore.ParentAwning = neighbour;

                                if (i == leftFrameIndex)
                                    awningFrameToRestore.RafterOpenFaceDirection = ModelAxisDirection.Right;
                                else if (i == rightFrameIndex)
                                    awningFrameToRestore.RafterOpenFaceDirection = ModelAxisDirection.Left;
                            }
                        }
                    }
                }

            //Clear up connected references
            // NOTE: This should no longer be needed, since references will be cleared up on delete
                //awning.GridlineOuter.References.RemoveReference(awning, null);
                //awning.GridlineEave.References.RemoveReference(awning, null);
                //if (awning is BarnAwning)
                //{
                //    awning.GridlineApex.References.RemoveReference(awning, null);
                //}

            // STEP 3: Delete Awning
                var outerGridline = awning.GridlineOuter;
                var apexGridline = awning.GridlineApex;
                var eaveGridline = awning.GridlineEave;
                building.Awnings.DeleteValue(awning.Index, PropertySetArgs.SystemSpecifiedValue);

            // STEP 4: Clean up gridlines that are not children of the awning
                //Clear up potentially-shared gridlines.
                //TODO! Re-evaluate this
                building.Grid.Cleanup(outerGridline);
                building.Grid.Cleanup(apexGridline);
                building.Grid.Cleanup(eaveGridline);
        }

        /// <summary>
        /// Remove awning floor sections immediately, or populate a new (or supplied) sequence 
        /// command with the commands necessary to remove all floor sections in the awning.
        /// </summary>
        /// <param name="building"></param>
        /// <param name="awning"></param>
        /// <param name="sequence"></param>
        /// <param name="execute"></param>
        /// <returns></returns>
        public static SequenceCommand RemoveAwningFloorSections(Building building, Awning awning, SequenceCommand sequence = null, bool execute = true)
        {
            if (sequence == null)
            {
                sequence = new SequenceCommand("Remove awning floors", "Remove all floors in an awning", awning.Environment, true);
            }

            IList<SectionComponentRegion<FloorSection>> floorSectionRegions = awning.GetFloorSectionRegions();
            foreach (var floorRegionInfo in floorSectionRegions)
            {
                if (floorRegionInfo.CurrentSectionComponents == null)
                    continue;

                foreach (var floor in floorRegionInfo.CurrentSectionComponents)
                {
                    sequence.AddCommand(floor.GetRemovalCommand());    
                }
                
            }

            if (execute && sequence.CommandsCount > 0)
            {
                sequence.Execute();
            }

            return sequence;
        }



        //See Comments for RemoveAwning
        private static bool ShouldRemoveAwningFrameAtPos(int pos, Awning awningToRemove)
        {
            //Check if there are any exisiting awningFrames at left or right most pos
            if (pos == awningToRemove.LeftFrameIndex) //check if there's an awning to the left of this one
            {
                Awning leftNeighbour = awningToRemove.GetNeighbourAwningLeft();
                return leftNeighbour == null;
            }
            
            if (pos == awningToRemove.RightFrameIndex)
            {
                Awning awningToTheRight = awningToRemove.GetNeighbourAwningRight();
                return awningToTheRight == null;
            }

            //This position is somewhere in the middle of the new awning, so remove the awning frame for sure
            return true;
        }

        //See Comments for RemoveAwning
        private static bool ShouldRestoreAwningFrameAtPos(int pos, Awning newAwning, int firstFrameIndex, int lastFrameIndex)
        {
            Awning neighbour;
            if (pos == firstFrameIndex)
                neighbour = newAwning.GetNeighbourAwningLeft();
            else if (pos == lastFrameIndex)
                neighbour = newAwning.GetNeighbourAwningRight();
            else
                throw new Exception("ShouldRestoreAwningFrameAtPos: position is not the left or right most in awning.");

            if (neighbour.GetType() != newAwning.GetType()) //This shoudn't really happen if the validator does it's job
                return false;

            if (neighbour.Width > newAwning.Width && neighbour.RoofApexHeight == newAwning.RoofApexHeight)
                return false;
            else if (neighbour.Width == newAwning.Width && neighbour.RoofApexHeight > newAwning.RoofApexHeight)
                return false;
            else if (neighbour.Width < newAwning.Width && neighbour.RoofApexHeight == newAwning.RoofApexHeight)
                return true;
            else if (neighbour.Width == newAwning.Width && neighbour.RoofApexHeight < newAwning.RoofApexHeight)
                return true;
            else if (newAwning.Width == neighbour.Width && newAwning.RoofApexHeight == neighbour.RoofApexHeight)
            {
                //If the width and height are equal, AND if we are to the right of our neighbour, we took over the neighbour's
                //awning frame during the create command, which means we have to restore the awning frame to our neighbour.
                if (pos == firstFrameIndex)
                    return true;
                else
                    return false;
            }
            else //nothing equals, something wrong!
            {
                throw new Exception("The neighbouring awnings have differing WIDTH AND HEIGHT, they shoudn't be placed next to each other.");
            }
        }
        
    }
}
