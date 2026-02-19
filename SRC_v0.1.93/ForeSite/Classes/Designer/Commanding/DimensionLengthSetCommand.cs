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
    public sealed class DimensionLengthSetCommand : Command
    {
        private IEntityNamespace _targetComponentNamespace;
        private string _targetComponentName;
        private string _targetDimensionName;
        private double _length;

        private bool _applyDimLock;

        private PropertySetArgs _propertySetArgs;
        private bool _targetDimensionlocked;

        #region Constructors

        //Consider spliting this into GrappleGridlineSetCommand and a separate GrappleLengthSetCommand 
        public DimensionLengthSetCommand(string label, string description, Dimension targetDimension, double length, bool lockDimension, PropertySetArgs propertySetArgs, BuildingDesignEnvironment environment, bool executeInBatch = true)
            : this(label, description, targetDimension, length, lockDimension, propertySetArgs, null,environment, true)
        {
        }

        public DimensionLengthSetCommand(string label, string description, Dimension targetDimension, double length, bool lockDimension, PropertySetArgs propertySetArgs, Command redoCommand, BuildingDesignEnvironment environment, bool executeInBatch)
            : base(label, description, redoCommand, environment, executeInBatch)
        {
            // STEP 1: Store references required to get a reference to a new instance of the 
            //         specified dimension at any time in the future.
                _targetComponentNamespace = targetDimension.Source.Namespace;   // .Environment.Building;
                _targetComponentName = targetDimension.Source.Name;
                _targetDimensionName = targetDimension.Name;

            // STEP 2: Store command arguments                
                _length = length;
                _applyDimLock = lockDimension;
                _propertySetArgs = propertySetArgs;

            // STEP 3: Store properties of the dimension, to be re-called during execution
                _targetDimensionlocked = targetDimension.IsDimensionLocked;

            // STEP 4: Create an Undo command (provided that this command is not being instantiated as an "undo" command).
                if (redoCommand == null)
                {
                    // YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
                    new DimensionLengthSetCommand("Undo " + Label, Description, targetDimension, targetDimension.Length, false, propertySetArgs, this, environment, true);    // base constructor will set up undo/redo relationship automatically, so no need to set those properties explicitly
                }
        }

        #endregion // Constructors


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            PropertySetResult propSetResult;

            // STEP 1: Check Input
                if (_targetComponentNamespace == null)
                    throw new Exception("Internal Error: Could not perform DimensionLengthSetCommand because no reference to a building was recorded");


            // STEP 2: Attempt to set dimension
                try
                {
                    // 2a) Get reference to target component
                    var component = _targetComponentNamespace.GetEntityByName(_targetComponentName) as DimensionedComponent;
                    if (component == null)
                        throw new Exception("Internal Error: Entity returned for name \"" + _targetComponentName + "\" was not a building Component");


                    // 2b) Set Length (and optionally lock state)
                    if (RedoCommand != null)
                    {
                        // OPTION 1: Perform Undo
                            // Undo will always disregard the locked dimension
                            propSetResult = component.SetDimensionLength(_targetDimensionName, _length, _propertySetArgs);
                            component.SetDimensionLocked(_targetDimensionName, _targetDimensionlocked, PropertySetArgs.SystemSpecifiedValue);
                    }
                    else
                    {
                        // OPTION 2: Standard command call or a redo
                        if (component.IsDimensionLocked(_targetDimensionName))
                        {
                            //YingZ: We decided that, user input/ text extry should override the locked statues so a user should 
                            //always be allowed to edit a dimension. The system however, must obey locked status.
                            //For situations where, value is a SystemSpecifdied value, the command generate mechanism should always generate 
                            //an unlock command first before dim length set command.
                            if (_propertySetArgs.HasFlag(PropertySetArgs.UserSpecifiedValue))
                                component.SetDimensionLocked(_targetDimensionName, false, PropertySetArgs.SystemSpecifiedValue);
                            else
                                throw new Exception("This dimension is locked");
                        }

                        // Apply new length to dimension
                        propSetResult = component.SetDimensionLength(_targetDimensionName, _length, _propertySetArgs);

                        // Automatically Lock dimension following length set
                        if (propSetResult.IsSuccess() && _applyDimLock)
                            component.SetDimensionLocked(_targetDimensionName, _applyDimLock, PropertySetArgs.SystemSpecifiedValue);
                    }
                }
                catch (Exception e)
                {
                    propSetResult = new PropertySetResult(OperationResult.SystemError, null, MessageType.SystemError, "There was an error while performing DimensionLengthSetCommand", e.Message, "");
                }

            // STEP 3: Store result messages
                ResultMessages = (propSetResult.MessageCount > 0) ? 
                    propSetResult.Messages : 
                    null;

            // RETURN: Success, or Failure
            return propSetResult.Status;
        }

    }
}
