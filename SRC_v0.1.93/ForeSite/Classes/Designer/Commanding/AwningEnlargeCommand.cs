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

//Consider deprecate
namespace ForeSite.Designer.Commanding
{
    public sealed class AwningEnlargeCommand : Command 
    {
        Building _building;
        string _awningToEnlargeName;
        string _awningToRemoveName;
        int _newLeftFrameIndex;
        int _newRightFrameIndex;
        int _orgLeftFrameIndex;
        int _orgRightFrameIndex;         


        #region Constructors 

        public AwningEnlargeCommand(
            string label, 
            string description, 
            Building building,
            Awning awningToEnlarge,
            Awning awningToRemove,
            int newLeftFrameIndex,
            int newRightFrameIndex
            )
            : this(label, description, building, awningToEnlarge, awningToRemove, newLeftFrameIndex, newRightFrameIndex, null)
        {
        }

        public AwningEnlargeCommand(
            string label,  
            string description, 
            Building building, 
            Awning awningToEnlarge,
            Awning awningToRemove,
            int newLeftFrameIndex,
            int newRightFrameIndex,            
            Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {
            if (building == null)
                throw new ArgumentException("building must not be null");
            if (awningToEnlarge == null)
                throw new ArgumentException("awningToEnlarge must not be null");

            _building = building;
            _awningToEnlargeName = awningToEnlarge.Name;
            _awningToRemoveName = awningToRemove == null? null : awningToRemove.Name;
            _newLeftFrameIndex = newLeftFrameIndex;
            _newRightFrameIndex = newRightFrameIndex;
            _orgLeftFrameIndex = awningToEnlarge.LeftFrameIndex;
            _orgRightFrameIndex = awningToEnlarge.RightFrameIndex;                      


            //TODO!
            //YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
            //if (redoCommand == null)
            //    new AwningShrinkCommand("Undo " + label, "", building, _awningToEnlarge, awningToRemove, _orgLeftFrameIndex, _orgRightFrameIndex, this);
        }

        #endregion // Constructors

        public Awning ResultAwning
        {
            get;
            private set;
        }


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;
            this.ResultMessages.Clear();

            try
            {
                IEntityNamespace nameSpace = _building.Namespace;
                Awning awningToRemove = null;
                Awning awningToEnlarge = null;

                if (_awningToEnlargeName != null)
                {
                    awningToEnlarge = nameSpace.GetEntityByName(_awningToEnlargeName) as Awning;
                    if (awningToEnlarge == null)
                        throw new Exception("Can not get valid reference to awningToEnlarge");
                }

                if (_awningToRemoveName != null)
                {
                    awningToRemove = nameSpace.GetEntityByName(_awningToRemoveName) as Awning;
                    if (awningToRemove == null)
                        throw new Exception("Can not get valid reference to awningToRemove");
                }

                //TODO: HOW WOULD THIS AFFECT THE WALLS USING AWNINGCOLUMN AS SUPPORTS?
                // STEP 1: purge the awning to be removed
                if (awningToRemove != null)
                {
                    Command command = new AwningRemoveCommand("Remove Awning",
                                                              "Remove awning as part of the AwningEnlargeCommand",
                                                              _building, awningToRemove);

                    result = command.Execute();

                    if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort
                        return result;
                }

                //STEP 2: Set the new left and right frame index for the awning we want to enlarge.
                awningToEnlarge.SetSimplePropertyValue(Awning.EntityType.PROPNAME_LeftFrame, (PortalFrame)_building.Frames[_newLeftFrameIndex], PropertySetArgs.SystemSpecifiedValue);
                awningToEnlarge.SetSimplePropertyValue(Awning.EntityType.PROPNAME_RightFrame, (PortalFrame)_building.Frames[_newRightFrameIndex], PropertySetArgs.SystemSpecifiedValue);

                //STEP 3: create new awning frames in the new expanded space if necessary, or modify exsisitig ones
                for (int i = _newLeftFrameIndex; i <= _newRightFrameIndex; i++)
                {
                    ModelAxisDirection orientation = awningToEnlarge.Orientation;

                    AwningFrame awningFrameAtPos = null;
                    awningFrameAtPos = ((PortalFrame)_building.Frames[i]).GetAwningFrame(awningToEnlarge.Orientation);

                    if (awningFrameAtPos == null)
                    {
                        ((PortalFrame)_building.Frames[i]).AddNewAwningFrame(awningToEnlarge);
                    }
                    else
                    {
                        if (awningFrameAtPos.ParentAwning != awningToEnlarge && awningFrameAtPos.ParentAwning == awningToRemove)
                            awningFrameAtPos.ParentAwning = awningToEnlarge;

                        if (((PortalFrame)_building.Frames[i]).FindParentAwningForAwningFrame(orientation) == awningToEnlarge)
                        {
                            if (i == _newRightFrameIndex)
                                awningFrameAtPos.RafterOpenFaceDirection = ModelAxisDirection.Right;
                            else
                                awningFrameAtPos.RafterOpenFaceDirection = ModelAxisDirection.Left;
                        }
                    }
                }

                ResultAwning = awningToEnlarge;
                result = (OperationResult.Success | OperationResult.DataChanged);
            }
            catch (Exception e)
            {
                result = (OperationResult.Failure | OperationResult.SystemError);
                this.ResultMessages.Add(MessageType.SystemError, "There was an error while invoking Building's add component method", e.Message, "");
            }

            // RETURN: SUCCESS if operation successful, or FAILURE + Error Type if unsuccessful
            return result;
        }
        
    }
}
