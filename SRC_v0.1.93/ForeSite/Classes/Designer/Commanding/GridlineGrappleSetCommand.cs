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
    public sealed class GridlineGrappleSetCommand : Command
    {
        private IEntityNamespace _targetComponentNamespace;
        private string _targetComponentName;
        private string _targetGrappleName;
        private DimensionEnd _endToSet;
        private string _newGridlineName;
        private double _newCoord;
        private bool _setViaGridline = false;
        //private bool _applyDimLock;
        private PropertySetArgs _propertySetArgs; //YingZ: move this to the base Command class?

        #region Constructors

        //Consider spliting this into GrappleGridlineSetCommand and a separate GrappleLengthSetCommand 
        public GridlineGrappleSetCommand(string label, string description, GridlineGrapple targetGrapple, DimensionEnd end, double coord, PropertySetArgs propertySetArgs, BuildingDesignEnvironment environment, bool executeInBatch = true)
            : this(label, description, targetGrapple, end, null, coord, propertySetArgs, null, environment, true)
        {
        }

        public GridlineGrappleSetCommand(string label, string description, GridlineGrapple targetGrapple, DimensionEnd end, Gridline gridline, PropertySetArgs propertySetArgs, BuildingDesignEnvironment environment, bool executeInBatch = true)
            : this(label, description, targetGrapple, end, gridline, -1, propertySetArgs, null, environment, true)
        {
            if (gridline == null)
                throw new Exception("Gridline can not be null");
        }

        protected GridlineGrappleSetCommand(string label, string description, GridlineGrapple targetGrapple, DimensionEnd end, Gridline newGridline, double newCoord, PropertySetArgs propertySetArgs, Command redoCommand, BuildingDesignEnvironment environment, bool executeInBatch)
            : base(label, description, redoCommand, environment, executeInBatch)
        {
            // STEP 1: Store references required to get a reference to a new instance of the 
            //         specified dimension at any time in the future.
                _targetComponentNamespace = targetGrapple.Source.Namespace;
                _targetComponentName = targetGrapple.Source.Name;
                _targetGrappleName = targetGrapple.Name;

            // STEP 2: Store command arguments
                _endToSet = end;
                if(newGridline != null)
                {
                    _newGridlineName = newGridline.Name;
                    _setViaGridline = true;
                }
                _newCoord = newCoord;
                _propertySetArgs = propertySetArgs;

            // STEP 3: Create an Undo command (provided that this command is not being instantiated as an "undo" command).
                if (redoCommand == null)
                {
                    // YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
                    Gridline currentGridline;
                    if (end == DimensionEnd.End1)
                        currentGridline = targetGrapple.End1Gridline;
                    else
                        currentGridline = targetGrapple.End2Gridline;

                    new GridlineGrappleSetCommand("Undo " + Label, Description, targetGrapple, end, currentGridline, -1, propertySetArgs, this, environment, executeInBatch);    // base constructor will set up undo/redo relationship automatically, so no need to set those properties explicitly
                }
        }

        #endregion // Constructors


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            PropertySetResult propSetResult;

            // STEP 1: Check Input
                if (_targetComponentNamespace == null)
                    throw new Exception("Internal Error: Could not perform DimensionLengthSet command because no reference to a building was recorded");


            // STEP 2: Attempt to set dimension
                try
                {
                    DimensionedComponent component = _targetComponentNamespace.GetEntityByName(_targetComponentName) as DimensionedComponent;
                    if (component == null)
                        throw new Exception("Internal Error: Entity returned for name \"" + _targetComponentName + "\" was not a building Component");

                    Gridline newGridline = null;
                    if (_setViaGridline)
                    {
                        newGridline = _targetComponentNamespace.GetEntityByName(_newGridlineName) as Gridline;
                        if (newGridline == null)
                            throw new Exception("Can not find the required gridline to set grapple");
                    }

                    propSetResult = component.SetGrappleEnd(_targetGrappleName, _endToSet, newGridline, _newCoord, _propertySetArgs);                  
                    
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
