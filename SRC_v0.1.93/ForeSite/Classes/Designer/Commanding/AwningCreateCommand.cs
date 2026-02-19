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
    public sealed class AwningCreateCommand : Command 
    {
        private Building _building;
        private Type _awningType;
        private int _leftFrameIndex;
        private int _rightFrameIndex;
        private int _initWidth;
        private int _height;
        private ModelAxisDirection _orientation;
       

        #region Constructors 

        public AwningCreateCommand(
            string label,
            string description,
            Building building,
            Type awningType,
            int leftFrameIndex,
            int rightFrameIndex,
            int initWidth,
            int height,
            ModelAxisDirection orientation)
            : this(label, description, building, awningType, leftFrameIndex, rightFrameIndex, initWidth, height, orientation, null)
        {
        }

        public AwningCreateCommand(
            string label,  
            string description, 
            Building building,
            Type awningType,
            int leftFrameIndex, 
            int rightFrameIndex,
            int initWidth, 
            int height, 
            ModelAxisDirection orientation,
            Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {
            if (building == null)
                throw new ArgumentException("building must not be null");

            _building = building;
            _awningType = awningType;
            _leftFrameIndex = leftFrameIndex; 
            _rightFrameIndex = rightFrameIndex;
            _initWidth = initWidth; 
            _height = height; 
            _orientation = orientation;

            //TODO!!!!
            //YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
            //if (redoCommand == null)
            //    new AwningRemoveCommand("Undo " + label, "", building, leftFrameIndex, rightFrameIndex, initWidth, height, roofPitchDegrees, orientation, this);
        }

        #endregion // Constructors

        public Awning ResultAwning
        {
            get;
            private set;
        }


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;
            this.ResultMessages = new MessageCollection();

            try
            {
                Awning resultAwning = null;
                if (_awningType == typeof(StandardAwning))
                    resultAwning = new StandardAwning(this.Environment);
                else if (_awningType == typeof(BarnAwning))
                    resultAwning = new BarnAwning(this.Environment);
                else
                    throw new Exception("Building: AwningInitialize - the awning type specified is invalid.");
                resultAwning.InitialState = ObjectInitState.New;

                //STEP 1: Set up basic params
                resultAwning.LeftBoundingPortalFrame = (PortalFrame)_building.Frames[_leftFrameIndex];
                resultAwning.RightBoundingPortalFrame = (PortalFrame)_building.Frames[_rightFrameIndex];
                resultAwning.InitialWidth = _initWidth;
                if (resultAwning is BarnAwning)
                    resultAwning.RoofBaseHeight = _height;

                resultAwning.Orientation = _orientation;

                //STEP 2: Add the awning to the collection
                _building.Awnings.AppendValue(resultAwning, PropertySetArgs.SystemSpecifiedValue);

                //STEP 3: Add Awning Frames
                //Setup the awningFrame - actually these will become child of portal frames, not awning itself...
                for (int i = _leftFrameIndex; i <= _rightFrameIndex; i++)
                {
                    PortalFrame frame = (PortalFrame)_building.Frames[i];
                    AwningFrame awningFrameExisting = frame.GetAwningFrame(_orientation);

                    //YingZ: determine if we actually need to create a new AwningFrame or take over an exsisting one
                    if (awningFrameExisting == null)
                    {
                        frame.AddNewAwningFrame(resultAwning);
                    }
                    else //existing awning frame at this pos
                    {
                        // Ask the portal frame which awning should be the parent of its awning frame. This 
                        // is based on a set of data integrity rules that ensure the widest awning owns the 
                        // frame.
                        if (frame.FindParentAwningForAwningFrame(_orientation) == resultAwning)
                        {
                            // The portal frame has said that our new awning should be considered the 
                            // parent. Switch the awning frame parent awning

                            //3a: record the gridlines
                            Gridline orgGridline = awningFrameExisting.ParentAwning.GridlineOuter;
                            Gridline newGridline = resultAwning.GridlineOuter;

                            //3b: set the awning frame parent awning to the new awning (this would effectively change the awning column's gridlines)
                            awningFrameExisting.SetSimplePropertyValue(AwningFrame.EntityType.PROPNAME_ParentAwning,
                                                                       resultAwning, PropertySetArgs.SystemSpecifiedValue);

                            //3c: Move any walls that uses the Awning Column as wall corner support to a new
                            //(mullion) supported wall corner at the ORIGINAL z coord.
                            var command = new WallCornerRelocateSequenceCommand("Relocating WallCorners",
                                                                                "Relocating WallCorners",
                                                                                _building,
                                                                                newGridline.Name,
                                                                                orgGridline.Name,
                                                                                orgGridline.Coordinate,
                                                                                PropertySetArgs.SystemSpecifiedValue);

                            //command.Environment = this.Environment;
                            command.ExecuteInBatch = true;
                            command.Execute();

                            // Update the open face direction to suit the new parent
                            // TODO: This is the sort of thing that could be carried out by a formatter 
                            //       (since you could construct a building with the awning frame facing 
                            //       in either direction)
                            if (awningFrameExisting.IsLeftEndFrame)
                                awningFrameExisting.SetSimplePropertyValue(AwningFrame.EntityType.PROPNAME_RafterOpenFaceDirection, (int)ModelAxisDirection.Left, PropertySetArgs.SystemSpecifiedValue);

                            if (awningFrameExisting.IsRightEndFrame)
                                awningFrameExisting.SetSimplePropertyValue(AwningFrame.EntityType.PROPNAME_RafterOpenFaceDirection, (int)ModelAxisDirection.Right, PropertySetArgs.SystemSpecifiedValue);
                        }
                    }
                }

                ResultAwning = resultAwning;

                result = (OperationResult.Success | OperationResult.DataChanged);
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.SystemError;
                this.ResultMessages.Add(MessageType.SystemError, "There was an error while invoking Building's add component method", e.Message, "FS.BUILDING.AWNING.CREATE.ERR");
            }

            // RETURN: SUCCESS if operation successful, or FAILURE + Error Type if unsuccessful
            return result;
        }


        //TODO: TO BE DEPRECATED! We are going to overhaul the awning tool so that the 'dummy' awning is not an actual awning added (then later removed) 
        //from the building. But in the mean time it still needs this method to be a public static. This should be the ONLY usgae of this method
        //until the re-work
        public static void AddAwning(Building building, Awning item, int leftFrameIndex, int rightFrameIndex, double roofPitchDegrees, int initialWidth, int height, ModelAxisDirection orientation)
        {
            //STEP 1: Add Awning
            //Set up basic params
            item.LeftBoundingPortalFrame = (PortalFrame)building.Frames[leftFrameIndex];
            item.RightBoundingPortalFrame = (PortalFrame)building.Frames[rightFrameIndex];
            item.InitialWidth = initialWidth;
            if (item is BarnAwning)
            {
                item.RoofBaseHeight = height;
            }
            item.Orientation = orientation;

            //Add the awning to the collection
            building.Awnings.AppendValue(item, PropertySetArgs.SystemSpecifiedValue);

            //STEP 2: Add Awning Frames
            //Setup the awningFrame - actually these will become child of portal frames, not awning itself...
            for (int i = leftFrameIndex; i <= rightFrameIndex; i++)
            {
                PortalFrame frame = (PortalFrame)building.Frames[i];
                AwningFrame awningFrameExisting = frame.GetAwningFrame(orientation);

                //YingZ: determine if we actually need to create a new AwningFrame or take over an exsisting one
                if (awningFrameExisting == null)
                {
                    frame.AddNewAwningFrame(item);
                }
                
                
                /*else //existing awning frame at this pos
                {
                    // Ask the portal frame which awning should be the parent of its awning frame. This 
                    // is based on a set of data integrity rules that ensure the widest awning owns the 
                    // frame.
                    if (frame.FindParentAwningForAwningFrame(orientation) == item)
                    {
                        // The portal frame has said that our new awning should be considered the 
                        // parent. Switch the awning frame parent awning
                        awningFrameExisting.ParentAwning = item;

                        // Update the open face direction to suit the new parent
                        // TODO: This is the sort of thing that could be carried out by a formatter 
                        //       (since you could construct a building with the awning frame facing 
                        //       in either direction)
                        if (awningFrameExisting.IsLeftEndFrame)
                            awningFrameExisting.SetSimplePropertyValue(AwningFrame.EntityType.PROPNAME_RafterOpenFaceDirection, (int)ModelAxisDirection.Left, PropertySetArgs.SystemSpecifiedValue);

                        if (awningFrameExisting.IsRightEndFrame)
                            awningFrameExisting.SetSimplePropertyValue(AwningFrame.EntityType.PROPNAME_RafterOpenFaceDirection, (int)ModelAxisDirection.Right, PropertySetArgs.SystemSpecifiedValue);
                     
                     
                    }
                }*/
            }
        }
    }

   
}
