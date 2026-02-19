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
    public sealed class PortalFrameRemoveCommand : Command 
    {
        Building _building;
        private int _frameIndex;

        #region Constructors 

        public PortalFrameRemoveCommand(string label, string description, Building building, int index)
            : this(label, description, building, index, null)
        {
        }

        public PortalFrameRemoveCommand(string label, string description, Building building, int index, Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {
            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            _building = building;
            _frameIndex = index;

            if (redoCommand == null)
                new PortalFrameCreateCommand("Undo " + label, "", building, _frameIndex, this);
        }

        #endregion // Constructors



        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            //try
            //{                
                // STEP 1: Get reference to target frame and neighbours
                    var frame = _building.Frames.GetValueAs<PortalFrame>(_frameIndex);  
                    if (frame == null)
                    {
                        ResultMessages.Add(MessageType.SystemError, String.Format("No portal frame was found at index {0}", _frameIndex), "", "ERR.FRAMENOTFOUND");
                        return OperationResult.Failure;
                    }
                    var frameGridline = frame.GridlineX;

                // STEP 2: Remove linked awning frames
                    foreach (ModelAxisDirection direction in new [] { ModelAxisDirection.Front, ModelAxisDirection.Rear})
                    {
                        var awningFrame = frame.GetAwningFrame(direction);
                        if (awningFrame == null)
                            continue;

                        awningFrame.Delete(false);
                        frame.SetAwningFrame(direction, null);

                        // TODO: Call Destroy from Component's OnDeleted override so this call will not be necessary
                        awningFrame.Destroy();
                    }

                // STEP 3: Delete front and rear supports
                    if (frame.FrontSupport != null)
                    {
                        frame.FrontSupport.Delete(false);
                    }

                    if (frame.RearSupport != null)
                    {
                        frame.RearSupport.Delete(false);
                    }

                // STEP 4: Adjust sections (floor sections, mezannines etc) for removed frame - joining them to 
                //         the frames on either side of the deleted frame. This will create (temporarily) 
                //         overlapped sections, which will be cleaned up by the formatter.
                    foreach (var reference in frame.References.GetReferencesByProperty(this.Environment.Properties[SectionComponent.EntityType.PROPID_RightAnchorComponent]))
                    {
                        var section = reference.SourceEntity as SectionComponent;
                        if (section == null)
                            continue;

                        section.RightAnchorComponent = frame.RightNeighbourFrame;
                    }

                    foreach (var reference in frame.References.GetReferencesByProperty(this.Environment.Properties[SectionComponent.EntityType.PROPID_LeftAnchorComponent]))
                    {
                        var section = reference.SourceEntity as SectionComponent;
                        if (section == null)
                            continue;

                        section.LeftAnchorComponent = frame.LeftNeighbourFrame;
                    }

                // STEP 4: Remove from collection, and keep reference to removed component
                    Entity deletedItem;
                    _building.Frames.DeleteValue(_frameIndex, PropertySetArgs.SystemSpecifiedValue, out deletedItem);


                // STEP 6: Clean up
                    // NOTE: We may not want to destroy later, when these objects are being loaded/saved 
                    //       to database, as we may need old objects to hang around so that they will 
                    //       know to delete their records from the DB when Save is called. It would 
                    //       probably make sense to do some checking inside Destroy to make sure that 
                    //       persistent objects aren't destroyed until they are *really* finished with.
                    Component deletedFrame = deletedItem as Component;
                    if (deletedFrame != null)
                    {
                        deletedFrame.Destroy();
                    }

                    result = OperationResult.Success | OperationResult.DataChanged;
            //}
            //catch (Exception e)
            //{
            //    result = OperationResult.Failure | OperationResult.Cancelled;
            //    ResultMessages.Add(MessageType.SystemError, "There was an error while performing PortalFrameRemoveCommand", e.Message, "");
            //}

            return result;
        }
        
    }
}
