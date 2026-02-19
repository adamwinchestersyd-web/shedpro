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
    public sealed class PortalFrameCreateCommand : Command 
    {
        Building _building;
        private int _frameIndex;

        #region Constructors 

        public PortalFrameCreateCommand(string label, string description, Building building, int index)
            : this(label, description, building, index, null)
        {
        }

        public PortalFrameCreateCommand(string label, string description, Building building, int index, Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {
            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            _building = building;
            _frameIndex = index;

            if (redoCommand == null)
                new PortalFrameRemoveCommand("Undo " + label, "", building, _frameIndex, this);
        }

        #endregion // Constructors



        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            try
            {
                // STEP 1: Calculate offset for new portal frame
                    double offset = 0;
                    if (_frameIndex < _building.Frames.Count)
                    {
                        // Frame is to be "inserted" at the location of an existing frame - thereby 
                        // pushing the existing frame (and all frames after it) one position to 
                        // the right. 
                        //The validator will re-arrage the frames to ensure as many bays 
                        // as possible are the same size.
                        PortalFrame currentFrame = (PortalFrame)_building.Frames[_frameIndex];                        
                        offset = currentFrame.Offset - 1.0;
                    }
                    else
                    {
                        // Frame is to be appended to the building, see the way Grid indexes new Gridlines in Gridline.RegisterGridline
                        // This is horrid to have to use coordinate to arrange things, find a more robust way to handle this!
                        offset = ((PortalFrame)_building.Frames[_building.Frames.Count - 1]).Offset + 1.0; //TODO!
                    }

                // STEP 2: Initialise new portal frame object (instantiate + set offset)
                    var frame = new PortalFrame(_building.Environment, offset);

                // STEP 3: Add frame to collection (will automatically shift right neighbours one 
                //         position to the right)
                    _building.Frames.InsertValue(_frameIndex, frame, PropertySetArgs.SystemSpecifiedValue);

                // STEP 4: Add awning frame if the newly inserted portal frame is in the middle of an awning
                    // 4a) Add awning frame to the front if needed
                        Awning frontAwning = frame.FindParentAwningForAwningFrame(ModelAxisDirection.Front);
                        if (frontAwning != null)
                            frame.AddNewAwningFrame(frontAwning);

                    // 4b) Add awning frame to the rear if needed
                        Awning rearAwning = frame.FindParentAwningForAwningFrame(ModelAxisDirection.Rear);
                        if (rearAwning != null)
                            frame.AddNewAwningFrame(rearAwning);


                result = OperationResult.Success | OperationResult.DataChanged;
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.Cancelled;
                ResultMessages.Add(MessageType.SystemError, "There was an error while performing PortalFrameCreateCommand", e.Message, "");
            }

            return result;
        }
        
    }
}
