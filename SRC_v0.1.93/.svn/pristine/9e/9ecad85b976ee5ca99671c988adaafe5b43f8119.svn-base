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
    public sealed class AwningMergeCommand : Command 
    {
        private Building _building;
        private List<String> _awningNames;

        #region Constructors 

        public AwningMergeCommand(
            string label, 
            string description, 
            Building building,
            List<Awning> awnings
            )
            : this(label, description, building, awnings, null)
        {
        }

        public AwningMergeCommand(
            string label,  
            string description, 
            Building building, 
            List<Awning> awnings,           
            Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {
            //Check Input
            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            if(awnings == null || awnings.Count <= 1)
                throw new ArgumentException("awnings must be valid and contain at least 2 items", "awnings");

            for(int i = 1; i < awnings.Count; i++)
            {
                var curr = awnings[i];
                var prev = awnings[i - 1];
                if (curr.GetType() != prev.GetType() || curr.Orientation != prev.Orientation || 
                    curr.GridlineOuter != prev.GridlineOuter || curr.RoofBaseHeight != prev.RoofBaseHeight || 
                    curr.GridlineLeft != prev.GridlineRight)
                    throw new ArgumentException("awnings to be merged must all be of the same type, with matching Orientation, Width (GridlineOuter), Height, and 'join' each other in sequence",
                                                "awnings");
            }


            //Save Params
            _building = building;
            _awningNames = new List<string>();
            foreach(Awning awning in awnings)
                _awningNames.Add(awning.Name);

            //TODO         
            //YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
            //if (redoCommand == null)
            //    new AwningSeparateCommand("Undo " + label, "", building, awningLeft, awningMiddle, awningRight, this);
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

            try
            {
                var awnings = new List<Awning>();
                foreach (var name in _awningNames)
                {
                    var awning = _building.Namespace.GetEntityByName(name) as Awning;
                    if (name == null)
                        throw new Exception("Can not get valid reference to awning");

                    awnings.Add(awning);
                }

                var orientation = awnings[0].Orientation;
                var first = awnings[0];

                //Set the first awning to be the parent awning for all awningFrames in sequence
                for (int i = 1; i < awnings.Count; i++)
                {
                    var awningFrame = ((PortalFrame)awnings[i].LeftBoundingPortalFrame).GetAwningFrame(orientation);
                    //awningFrame.ParentAwning = first;
                    awningFrame.SetSimplePropertyValue(AwningFrame.EntityType.PROPNAME_ParentAwning, first, PropertySetArgs.SystemSpecifiedValue);
                }
                //And one more...
                var lastPortalFrame = (PortalFrame) awnings[awnings.Count - 1].RightBoundingPortalFrame;
                var lastAwningFrame = lastPortalFrame.GetAwningFrame(orientation);
                lastAwningFrame.SetSimplePropertyValue(AwningFrame.EntityType.PROPNAME_ParentAwning, first, PropertySetArgs.SystemSpecifiedValue);

                //Set the first awning's new span...
                first.SetSimplePropertyValue(Awning.EntityType.PROPNAME_RightFrame, lastPortalFrame, PropertySetArgs.SystemSpecifiedValue);

                //Remove all apart from the first
                for (int i = 1; i < awnings.Count; i++)
                {
                    Command command = new AwningRemoveCommand("Remove Awning",
                                                              "Remove awning as part of the AwningEnlargeCommand",
                                                              _building, awnings[i]);

                    result = command.Execute();

                    if ((result & OperationResult.Success) != OperationResult.Success) //Failed and abort
                        return result;
                }

                ResultAwning = first;

                result = OperationResult.Success | OperationResult.DataChanged;
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.Cancelled;
                ResultMessages.Add(MessageType.SystemError, "There was an error while performing AwningMergeCommand", e.Message, "");
            }

            return result;
        }
        
    }
}
