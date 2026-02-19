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
    public sealed class GirtRemoveCommand : Command 
    {
        Building _building;

        private string _parentWallName;
        private int _girtIndex; //Maybe we should use Girt Name instead now that we moved to use UID names
        private PropertySetArgs _propSetArgs;

        #region Constructors 

        public GirtRemoveCommand(string label, string description, Building building, string parentWallName, int atIndex, double height, double end1OffSet, double end2OffSet, PropertySetArgs propSetArgs)
            : this(label, description, building, parentWallName, atIndex, height, end1OffSet, end2OffSet, propSetArgs, null)
        {
        }

        public GirtRemoveCommand(string label, string description, Building building, string parentWallName, int atIndex, double height, double end1OffSet, double end2OffSet, PropertySetArgs propSetArgs, Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {

            initCommandParams(building, parentWallName, atIndex, height, end1OffSet, end2OffSet, propSetArgs);

            if (redoCommand == null)
                new GirtCreateCommand("Undo " + label, "", building, parentWallName, atIndex, height, end1OffSet, end2OffSet, propSetArgs, this);
        }

        private void initCommandParams(Building building, string parentWallName, int deleteAtIndex, double height, double end1OffSet, double end2OffSet, PropertySetArgs propSetArgs)
        {
            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            _building = building;
            _parentWallName = parentWallName;
            _girtIndex = deleteAtIndex;
            _propSetArgs = propSetArgs;
        }

        #endregion // Constructors



        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            try
            {
                Wall parentWall = _building.Namespace.GetEntityByName(_parentWallName) as Wall;
                if (parentWall == null)
                    throw new Exception("Can not find the wall to remove girt from");

                // STEP 1: Remove from collection, and keep reference to removed component
                    //Component girt = new Girt(this.Environment);
                    throw new NotImplementedException();
                    //Component girt = parentWall.DeleteGirt(_girtIndex, _propSetArgs);

                // STEP 2: Clean up
                // NOTE: We may not want to destroy later, when these objects are being loaded/saved 
                //       to database, as we may need old objects to hang around so that they will 
                //       know to delete their records from the DB when Save is called. It would 
                //       probably make sense to do some checking inside Destroy to make sure that 
                //       persistent objects aren't destroyed until they are *really* finished with.
                    //if (girt != null)
                    //    girt.Destroy();

                    //result = OperationResult.Success | OperationResult.DataChanged;
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.Cancelled;
                ResultMessages.Add(MessageType.SystemError, "There was an error while performing GirtRemoveCommand", e.Message, "");
            }

            return result;
        }
        
    }
}
