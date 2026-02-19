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

//TODO rewrite/ refactor
namespace ForeSite.Designer.Commanding
{
    /*public sealed class WallCornerRemoveCommand : Command 
    {
        private Building _building;        
        private int _cornerIndex;
        private PropertySetArgs _propSetArgs;

        #region Constructors 

        public WallCornerRemoveCommand(string label,
            string description,
            Building building,
            WallCorner cornerToRemove,
            PropertySetArgs propSetArgs)
            : this(label, description, building, cornerToRemove.Index, (cornerToRemove.Support as Component).Name, propSetArgs, null)
        {
        }

        public WallCornerRemoveCommand(string label, 
            string description, 
            Building building,
            int atIndex,
            string supportName,
            PropertySetArgs propSetArgs)

            : this(label, description, building, atIndex, supportName, propSetArgs, null)
        {
        }

        public WallCornerRemoveCommand(string label, 
            string description, 
            Building building,
            int atIndex,
            string supportName,
            PropertySetArgs propSetArgs,
            Command redoCommand)
            : base(label, description, redoCommand)
        {

            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            _building = building;
            _cornerIndex = atIndex;
            _propSetArgs = propSetArgs;

            //TODO!!!
            //if (redoCommand == null)
            //    new WallCornerCreateCommand("Undo " + label, "", building, supportName, propSetArgs, this);
        }

        #endregion // Constructors



        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            PropertySetResult propSetResult = new PropertySetResult();
            try
            {                  


                    propSetResult = new PropertySetResult(OperationResult.Success | OperationResult.DataChanged);
            }
            catch (Exception e)
            {
                propSetResult = new PropertySetResult(OperationResult.SystemError, MessageType.SystemError, "Error! Error while performing MullionCreateCommand!", e.Message, "");
            }

            // Copy property set messages to command messages collection
            if (propSetResult.MessageCount > 0)
                ResultMessages = propSetResult.Messages;
            else
                ResultMessages = null;

            // RETURN: Result code
            if ((propSetResult.Result & OperationResult.Success) == OperationResult.Success)
                return OperationResult.Success | OperationResult.DataChanged;
            else
                return OperationResult.Failure | OperationResult.Cancelled;
        }
        
    }*/
}
