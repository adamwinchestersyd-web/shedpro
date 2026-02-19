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
    public sealed class GirtCreateCommand : Command 
    {
        Building _building;

        private string _parentWallName;
        private int _girtIndex; //Maybe we should use Girt Name instead now that we moved to use UID names
        double _height;
        double _end1Offset;
        double _end2Offset;
        private PropertySetArgs _propSetArgs;

        #region Constructors 

        public GirtCreateCommand(string label, string description, Building building, string parentWallName, int atIndex, double height, double end1OffSet, double end2OffSet, PropertySetArgs propSetArgs)
            : this(label, description, building, parentWallName, atIndex, height, end1OffSet, end2OffSet, propSetArgs, null)
        {
        }

        public GirtCreateCommand(string label, string description, Building building, string parentWallName, int atIndex, double height, double end1OffSet, double end2OffSet, PropertySetArgs propSetArgs, Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {

            initCommandParams(building, parentWallName, atIndex, height, end1OffSet, end2OffSet, propSetArgs);

            if (redoCommand == null)
                new GirtRemoveCommand("Undo " + label, "", building, parentWallName, atIndex, height, end1OffSet, end2OffSet, propSetArgs, this);
        }

        private void initCommandParams(Building building, string parentWallName, int createAtIndex, double height, double end1OffSet, double end2OffSet, PropertySetArgs propSetArgs)
        {
            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            _building = building;
            _parentWallName = parentWallName;
            _girtIndex = createAtIndex;
            _height = height;
            _end1Offset = end1OffSet;
            _end2Offset = end2OffSet;
            _propSetArgs = propSetArgs;
        }

        #endregion // Constructors



        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            try
            {                  
                // STEP 1: Initialise new girt object
                    Girt girt = new Girt(_building.Environment);
                    girt.InitialState = ObjectInitState.New;

                // STEP 2: Set properties        
                    girt.PositionCenterOffset = _height;

                    // TODO: Re-Implement this (for multiple "spans" - or runs)
                    //girt.End1Offset = _end1Offset;
                    //girt.End2Offset = _end2Offset;

                // STEP 3: Add girt to collection
                    Wall parentWall = _building.Namespace.GetEntityByName(_parentWallName) as Wall;
                    if (parentWall == null)
                        throw new Exception("Can not find the wall to insert girt from");

                    throw new NotImplementedException();
                    //parentWall.InsertGirt(girt, _girtIndex, _propSetArgs);

                    result = OperationResult.Success | OperationResult.DataChanged;
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.Cancelled;
                ResultMessages.Add(MessageType.SystemError, "There was an error while performing GirtCreateCommand", e.Message, "");
            }

            return result;
        }
        
    }
}
