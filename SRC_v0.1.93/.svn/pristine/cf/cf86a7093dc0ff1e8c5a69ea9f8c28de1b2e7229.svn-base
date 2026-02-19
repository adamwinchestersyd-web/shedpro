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
    public sealed class AwningSeparateCommand : Command 
    {
        private Building _building;
        string _awningLeftName;
        string _awningMiddleName;
        string _awningRightName;

        //int _newLeftFrameIndex;
        //int _newRightFrameIndex;
        //int _orgLeftFrameIndex;
        //int _orgRightFrameIndex;         


        #region Constructors 

        public AwningSeparateCommand(
            string label, 
            string description, 
            Building building,
            Awning awningLeft,
            Awning awningMiddle,
            Awning awningRight
            )
            : this(label, description, building, awningLeft, awningMiddle, awningRight, null)
        {
        }

        public AwningSeparateCommand(
            string label,  
            string description, 
            Building building,
            Awning awningLeft,
            Awning awningMiddle,
            Awning awningRight,            
            Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {
            if (building == null)
                throw new ArgumentException("building must not be null");
            if (awningLeft == null || awningRight == null)
                throw new ArgumentException("The left and right part to merge must not be null");

            _building = building;
            _awningLeftName = awningLeft.Name;
            if (awningMiddle != null)
                _awningMiddleName = awningMiddle.Name;
            _awningRightName = awningRight.Name;                    

            //TODO
            //YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
            //if (redoCommand == null)
            //    new AwningMergeCommand("Undo " + label, "", building, awningLeft, awningMiddle, awningRight, this);
        }

        #endregion // Constructors


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            try
            {
                //TODO: make the method return operational results...
                IEntityNamespace _namespace = _building.Namespace;
                Awning awningLeft = null, awningMiddle = null, awningRight = null;
                awningLeft = _namespace.GetEntityByName(_awningLeftName) as Awning;
                if (awningLeft == null)
                    throw new Exception("Can not find valid reference to Left Awning.");
                awningRight = _namespace.GetEntityByName(_awningRightName) as Awning;
                if (awningRight == null)
                    throw new Exception("Can not find valid reference to Right Awning.");
                if (_awningMiddleName != null)
                {
                    awningMiddle = _namespace.GetEntityByName(_awningMiddleName) as Awning;
                    if (awningMiddle == null)
                        throw new Exception("Can not find valid reference to Middle Awning.");
                }

                //TODO: THIS IS NOT WORKING PROPERLY - The countertpart AwningMerge command would have called methods
                //to remove those awnings, so we can't expect to get valid reference to these again!
                //We have to store awning params so we can recreate them later.

                Awning.SeparateAwnings(_building, awningLeft, awningMiddle, awningRight);

                result = OperationResult.Success | OperationResult.DataChanged;
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.Cancelled;
                ResultMessages.Add(MessageType.SystemError, "There was an error while performing AwningSeparateCommand", e.Message, "");
            }

            return result;
        }
        
    }
}
