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
    public sealed class GridDimensionLengthSetCommand : Command
    {
        private IEntityNamespace _targetComponentNamespace;
        private string _targetGridComponentName;
        private string _targetDimensionName;
        private double _length;
        private double _lengthDistribution;
        private bool _targetDimensionlocked;    // Initial lock status of the dimension

        private bool _applyDimLock;
        private PropertySetArgs _propertySetArgs; //YingZ: move this to the base Command class?

        #region Constructors

        public GridDimensionLengthSetCommand(string label, string description, GridDimension targetDimension, double length, bool lockDimension, PropertySetArgs propertySetArgs, BuildingDesignEnvironment environment, bool executeInBatch = true)
            : this(label, description, targetDimension, length, lockDimension, propertySetArgs, null, environment, true)
        {
        }

        private GridDimensionLengthSetCommand(string label, string description, GridDimension targetDimension, double length, bool lockDimension, PropertySetArgs propertySetArgs, Command redoCommand, BuildingDesignEnvironment environment, bool executeInBatch)
            : base(label, description, redoCommand,environment, executeInBatch)
        {
            // STEP 1: Store references required to get a reference to a new instance of the 
            //         specified dimension at any time in the future.
                _targetComponentNamespace = targetDimension.Source.Namespace;
                _targetGridComponentName = targetDimension.Source.Name;
                _targetDimensionName = targetDimension.Name;

            // STEP 2: Store command arguments
                _length = length;
                _applyDimLock = lockDimension;
                _propertySetArgs = propertySetArgs;

            // STEP 3: Store properties of the dimension, to be re-called during execution
                _lengthDistribution = targetDimension.LengthDistribution;
                _targetDimensionlocked = targetDimension.IsDimensionLocked;


            // STEP 3: Create an Undo command (provided that this command is not being instantiated as an "undo" command).
                if (redoCommand == null)
                {
                    // YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
                    double currentLength = targetDimension.Length;
                    new GridDimensionLengthSetCommand("Undo " + Label, Description, targetDimension, currentLength, lockDimension, propertySetArgs, this, environment, executeInBatch);    // base constructor will set up undo/redo relationship automatically, so no need to set those properties explicitly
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
                    Grid grid = _targetComponentNamespace.GetEntityByName(_targetGridComponentName) as Grid;

                    //double length = GridDimension.DisplayLengthToActualLength(_length, _end1Offset, _end2Offset);

                    if (grid == null)
                        throw new Exception("Internal Error: Entity returned for name \"" + _targetGridComponentName + "\" was not a Grid");

                    // Re-constitute the "saved" dimension object, ready for length set operation
                    GridDimension dim = grid.GetDimensionInstance(_targetDimensionName, null) as GridDimension;
                    dim.LengthDistribution = _lengthDistribution;


                    if (RedoCommand != null) 
                    {
                        // OPTION 1: Perform Undo
                        // Undo will always disregard the locked dimension
                        propSetResult = grid.SetDimensionLength(dim, _length, _propertySetArgs);
                        grid.SetGridDimensionLocked(_targetDimensionName, _targetDimensionlocked, PropertySetArgs.SystemSpecifiedValue);      // TODO: This should respect the initial lock state of the dimension! (not always unlock on undo)
                    }
                    else 
                    {
                        // OPTION 2: Standard command call or a redo
                        if (grid.IsGridDimensionLocked(_targetDimensionName))
                        {
                            //YingZ: We decided that, user input/ text extry should override the locked statues so a user should 
                            //always be allowed to edit a dimension. The system however, must obey locked status.
                            //For situations where, value is a SystemSpecifdied value, the command generate mechanism should always generate 
                            //an unlock command first before dim length set command.
                            if ((_propertySetArgs & PropertySetArgs.UserSpecifiedValue) == PropertySetArgs.UserSpecifiedValue)
                                grid.SetGridDimensionLocked(_targetDimensionName, false, PropertySetArgs.SystemSpecifiedValue);
                            else
                                throw new Exception("This dimension is locked");
                        }

                        // Apply new length to dimension
                        propSetResult = grid.SetDimensionLength(dim, _length, _propertySetArgs);

                        // Automatically Lock dimension following length set
                        if (propSetResult.IsSuccess())
                            grid.SetGridDimensionLocked(_targetDimensionName, _applyDimLock, PropertySetArgs.SystemSpecifiedValue);                        
                    }
                }
                catch (Exception e)
                {
                    propSetResult = new PropertySetResult(OperationResult.SystemError, null, MessageType.SystemError, "There was an error while setting the dimension", e.Message, "");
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
