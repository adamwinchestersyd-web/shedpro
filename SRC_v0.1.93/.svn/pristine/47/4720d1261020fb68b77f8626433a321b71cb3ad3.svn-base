using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Resolv.CMF.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;


namespace ForeSite.Designer.Commanding
{
    public sealed class GridlineCoordinateSetCommand : Command
    {
        private IEntityNamespace _targetComponentNamespace;
        private string _targetgridlineName;
        private double _coordinate;
        private PropertySetArgs _propertySetArgs; //YingZ: move this to the base Command class?


        #region Constructors

        public GridlineCoordinateSetCommand(string label, string description, Gridline targetGridline, double coordinate, PropertySetArgs propertySetArgs)
            : this(label, description, targetGridline, coordinate, propertySetArgs, null)
        {
        }

        public GridlineCoordinateSetCommand(string label, string description, Gridline targetGridline, double coordinate, PropertySetArgs propertySetArgs, Command redoCommand)
            : base(label, description, redoCommand, targetGridline.Environment)
        {
            // STEP 1: Store references required to get a reference to a new instance of the 
            //         specified dimension at any time in the future.
                _targetComponentNamespace = targetGridline.Namespace;
                _targetgridlineName = targetGridline.Name;

            // STEP 2: Store command arguments
                _coordinate = coordinate;
                _propertySetArgs = propertySetArgs;


            // STEP 3: Create an Undo command (provided that this command is not being instantiated as an "undo" command).
                if (redoCommand == null)
                {
                    // YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
                    double currentCoord = targetGridline.Coordinate;
                    new GridlineCoordinateSetCommand("Undo " + Label, Description, targetGridline, currentCoord, propertySetArgs, this);    // base constructor will set up undo/redo relationship automatically, so no need to set those properties explicitly
                }
        }

        #endregion // Constructors


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            PropertySetResult propSetResult;

            // STEP 1: Check Input
                if (_targetComponentNamespace == null)
                    throw new Exception("Internal Error: Could not perform GridlineCoordinateSet command because no reference to a building was recorded");


            // STEP 2: Attempt to set coordinate
                try
                {
                    Gridline gridline = _targetComponentNamespace.GetEntityByName(_targetgridlineName) as Gridline;
                    if (gridline == null)
                        throw new Exception("Internal Error: Entity returned for name \"" + _targetgridlineName + "\" was not a Gridline");

                    propSetResult = gridline.SetCoordinate(_coordinate, _propertySetArgs);
                }
                catch (Exception e)
                {
                    propSetResult = new PropertySetResult(OperationResult.SystemError, null, MessageType.SystemError, "There was an error while performing GrappleGridlineSetCommand", e.Message, "");
                }

            // STEP 2: Store result messages
                if (propSetResult.MessageCount > 0)
                    ResultMessages = propSetResult.Messages;
                else
                    ResultMessages = null;

                return propSetResult.Status;
        }

    }
}
