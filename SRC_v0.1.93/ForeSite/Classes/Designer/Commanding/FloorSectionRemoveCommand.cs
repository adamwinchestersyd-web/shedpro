using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using ForeSite.Designer.BuildingModel.CMFSchema;
using Resolv.CMF.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.Extensions.System;


namespace ForeSite.Designer.Commanding
{
    public sealed class FloorSectionRemoveCommand : Command 
    {
        Building _building;
        Guid _floorSectionId;
        
        //private SectionComponentAnchors _anchors;
        //int _thickness;
        

        #region Constructors 

        public FloorSectionRemoveCommand(string label, string description, Building building, FloorSection floorSection)
            : this(label, description, building, floorSection, null)
        {
        }

        public FloorSectionRemoveCommand(string label, string description, Building building, FloorSection floorSection, Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {
            _building = building;
            _floorSectionId = floorSection.Id;
            //initCommandParams(building, atIndex, anchors, thickness);

            //TODO
            //if (redoCommand == null)
            //    new FloorSectionCreateCommand("Undo " + label, "", building, _oldFloorIndex, anchors, thickness, this);
        }

        /*
        private void initCommandParams(Building building, int deleteAtIndex, SectionComponentAnchors anchors, int thickness)
        {
            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            _building = building;
            
            _anchors = anchors.Clone(true);     // Ensure we are using name-based references
            _thickness = thickness;

            if (_anchors == null)
                throw new ArgumentException("Can not get a valid reference for _anchors", "building");

        }
         * */

        #endregion // Constructors



        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            //try
            //{
                // STEP 1: Get reference to floor
                    var index = _building.FloorSections.IndexOf(_floorSectionId);
                    if (index < 0)
                        return OperationResult.Failure | OperationResult.ValidationError;

                    FloorSection floor = Converters.CastTo<FloorSection>(_building.FloorSections.GetValueAs<FloorSection>(index));
                        

                // STEP 2: Invalidate all linked supports
                    foreach (var wallSupport in floor.SupportsAbove)
                    {
                        WallSupportSchema.InvalidateIntersectingFloorSections(wallSupport);
                    }

                // STEP 3: Remove from collection, and keep reference to removed component
                    _building.FloorSections.DeleteValue(index, PropertySetArgs.SystemSpecifiedValue);

                // STEP 4: Clean up
                    // NOTE: We may not want to destroy later, when these objects are being loaded/saved 
                    //       to database, as we may need old objects to hang around so that they will 
                    //       know to delete their records from the DB when Save is called. It would 
                    //       probably make sense to do some checking inside Destroy to make sure that 
                    //       persistent objects aren't destroyed until they are *really* finished with.
                    floor.Destroy();
                        

                    result = OperationResult.Success | OperationResult.DataChanged;
            //}
            //catch (Exception e)
            //{
            //    result = OperationResult.Failure | OperationResult.Cancelled;
            //    ResultMessages.Add(MessageType.SystemError, "There was an error while performing FloorSectionRemoveCommand", e.Message, "");
            //}

            return result;
        }
        
    }
}
