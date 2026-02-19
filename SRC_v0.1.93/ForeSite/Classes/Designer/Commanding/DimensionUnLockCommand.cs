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
    public sealed class DimensionUnLockCommand : Command
    {
        private IEntityNamespace _targetComponentNamespace;
        private string _targetComponentName;
        private string _targetDimensionName;
        private Type _targetDimensionType;
        private PropertySetArgs _propertySetArgs;

        #region Constructors

        public DimensionUnLockCommand(string label, string description, BuildingDesignEnvironment environment, DimensionBase targetDimension, PropertySetArgs propertySetArgs)
            : this(label, description, environment, targetDimension, propertySetArgs, null)
        {
        }

        public DimensionUnLockCommand(string label, string description, BuildingDesignEnvironment environment, DimensionBase targetDimension, PropertySetArgs propertySetArgs, Command redoCommand)
            : base(label, description, redoCommand, environment)
        {
            // STEP 1: Store references required to get a reference to a new instance of the 
            //         specified dimension at any time in the future.
                _targetComponentNamespace = targetDimension.Source.Namespace;
                _targetComponentName = targetDimension.Source.Name;
                _targetDimensionName = targetDimension.Name;
                _targetDimensionType = targetDimension.GetType();

            // STEP 2: Store command arguments;
                //Component component = _targetComponentNamespace.GetEntityByName(_targetComponentName) as Component;
                _propertySetArgs = propertySetArgs;

            // STEP 3: Create an Undo command (provided that this command is not being instantiated as an "undo" command).
                if (redoCommand == null)
                {
                    // YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
                    new DimensionLockCommand("Undo " + Label, Description, environment, targetDimension, propertySetArgs, this);
                }
        }

        #endregion // Constructors


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            // STEP 1: Check Input
                if (_targetComponentNamespace == null)
                    throw new Exception("Internal Error: Could not perform DimensionUnLockCommand command because no reference to a building was recorded");


            // STEP 2: Attempt to set dimension lock
                try
                {
                    DimensionedComponent component = _targetComponentNamespace.GetEntityByName(_targetComponentName) as DimensionedComponent;
                    if (component == null)
                        throw new Exception("Internal Error: Entity returned for name \"" + _targetComponentName + "\" was not a building Component");

                    if (_targetDimensionType == typeof(GridlineGrapple))
                        component.SetGrappleLocked(_targetDimensionName, false, _propertySetArgs);
                    else if (_targetDimensionType == typeof(GridDimension))
                        component.SetGridDimensionLocked(_targetDimensionName, false, _propertySetArgs);
                    else if (_targetDimensionType == typeof(Dimension))
                        component.SetDimensionLocked(_targetDimensionName, false, _propertySetArgs);
                    else
                        throw new Exception("Unsupported dimension type");

                    result = OperationResult.Success | OperationResult.DataChanged;
                }
                catch (Exception e)
                {
                    result = OperationResult.Failure | OperationResult.Cancelled;
                    ResultMessages.Add(MessageType.SystemError, "There was an error while performing DimensionUnLockCommand", e.Message, "");
                }

                return result;
        }

    }
}
