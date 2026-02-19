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


namespace ForeSite.Designer.Commanding
{
    public sealed class RemoveReplaceColumnCommand : Command 
    {
        private Building _building;
        private string _parentFrameName;
        private ModelAxisDirection _supportPosition;
        private bool _supportIsRemoved;

        public RemoveReplaceColumnCommand(BuildingDesignEnvironment environment, ISupportedFrame parentFrame,  ModelAxisDirection supportPosition, bool supportIsRemoved, RemoveReplaceColumnCommand redoCommand = null)
            : base("", "", redoCommand, environment)
        {
            // STEP 1: Validate arguments
                if (parentFrame == null)
                    throw new ArgumentNullException("parentFrame");

                Component parentFrameComponent = parentFrame as Component;
                if (parentFrameComponent == null)
                    throw new ArgumentException("parentFrame must be a valid building component", "parentFrame");

            // STEP 2: Store command arguments
                _parentFrameName = parentFrameComponent.Name;
                _supportPosition = supportPosition;
                _building = environment.Building;
                _supportIsRemoved = supportIsRemoved;


            // STEP 3: Generate descriptive label
                Component supportComponent = parentFrame.GetSupport(supportPosition) as Component;
                string supportComponentType = (supportComponent != null) ? supportComponent.Class.Title : "[Column]";

                this.Label = (_supportIsRemoved)
                                 ? String.Format("Remove {0}", supportComponentType)
                                 : String.Format("Replace {0}", supportComponentType);

            // STEP 4: Generate Undo Command
                if (redoCommand == null)
                {
                    bool currentSupportRemovalState = parentFrame.GetColumnIsRemoved(_supportPosition);
                    new RemoveReplaceColumnCommand(environment, parentFrame, supportPosition, currentSupportRemovalState, this);
                }

        }


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result = OperationResult.UNINITIALIZED;

            try
            {
                // STEP 1: Get a reference to the specified frame
                    var frame = _building.Namespace.GetEntityByName(_parentFrameName) as ISupportedFrame;
                    if (frame == null)
                        throw new Exception(String.Format("Could not get a reference to the specified parent Frame ({0}). Cannot set support removed option.", _parentFrameName));

                // STEP 2: Set column removed
                    bool currentSupportRemovalState = frame.GetColumnIsRemoved(_supportPosition);

                    if (currentSupportRemovalState != _supportIsRemoved)
                    {
                        frame.SetColumnIsRemoved(_supportPosition, _supportIsRemoved);
                        result |= OperationResult.DataChanged;
                    }
                    
                    result |= OperationResult.Success;

            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.Cancelled;
                ResultMessages.Add(MessageType.SystemError, "There was an error while performing WallCornerCreateCommand", e.Message, "");
            }

            return result;
        }

    }
}
