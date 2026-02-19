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
    public sealed class AwningShrinkCommand : Command 
    {
        Building _building;
        Awning _awningToShrink;        
        Awning _awningToRestore;
        int _newLeftFrameIndex;
        int _newRightFrameIndex;
        int _orgLeftFrameIndex;
        int _orgRightFrameIndex;         


        #region Constructors 

        public AwningShrinkCommand(
            string label, 
            string description, 
            Building building,
            Awning awningToShrink,
            Awning awningToRestore,
            int newLeftFrameIndex,
            int newRightFrameIndex
            )
            : this(label, description, building, awningToShrink, awningToRestore, newLeftFrameIndex, newRightFrameIndex, null)
        {
        }

        public AwningShrinkCommand(
            string label,  
            string description, 
            Building building,
            Awning awningToShrink,
            Awning awningToRestore,
            int newLeftFrameIndex,
            int newRightFrameIndex,            
            Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {
            if (building == null)
                throw new ArgumentException("building must not be null");
            if (awningToShrink == null)
                throw new ArgumentException("awningToShrink must not be null");

            _building = building;
            _awningToShrink = awningToShrink;
            _awningToRestore = awningToRestore;
            _newLeftFrameIndex = newLeftFrameIndex;
            _newRightFrameIndex = newRightFrameIndex;
            _orgLeftFrameIndex = awningToShrink.LeftFrameIndex;
            _orgRightFrameIndex = awningToShrink.RightFrameIndex;                      

            //YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
            if (redoCommand == null)
                new AwningEnlargeCommand("Undo " + label, "", building, _awningToShrink, _awningToRestore, _orgLeftFrameIndex, _orgRightFrameIndex, this);
        }

        #endregion // Constructors


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;
            try
            {
                //TODO: make the method return operational results...
                Awning.ShrinkAwning(_building, _awningToShrink, _awningToRestore, _newLeftFrameIndex, _newRightFrameIndex);

                result = OperationResult.Success | OperationResult.DataChanged;
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.Cancelled;
                ResultMessages.Add(MessageType.SystemError, "There was an error while performing AwningShrinkCommand", e.Message, "");
            }

            return result;
        }
        
    }
}
