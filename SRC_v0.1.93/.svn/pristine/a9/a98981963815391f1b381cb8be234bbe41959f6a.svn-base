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
    public sealed class WallCornerCreateCommand : Command 
    {
        private Building _building;
        private string _gridlineXName;
        private string _gridlineZName;
        private bool _isMergable;

        private PropertySetArgs _propSetArgs;



        #region Constructors 

        public WallCornerCreateCommand(
            string label,
            string description,
            Building building,
            string gridlineXName,
            string gridlineZName,
            PropertySetArgs propSetArgs)

            : this(label, description, building, gridlineXName, gridlineZName, false, propSetArgs, null)
        {
        }

        public WallCornerCreateCommand(
            string label,
            string description,
            Building building,
            string gridlineXName,
            string gridlineZName,
            bool isMergable,
            PropertySetArgs propSetArgs)

            : this(label, description, building, gridlineXName, gridlineZName, isMergable, propSetArgs, null)
        {
        }

        public WallCornerCreateCommand(
            string label, 
            string description, 
            Building building,
            string gridlineXName,
            string gridlineZName,
            bool isMergable,
            PropertySetArgs propSetArgs,
            Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {

            initCommandParams(building, gridlineXName, gridlineZName, isMergable, propSetArgs);

            //TODO
            //if (redoCommand == null)
            //    new WallCornerRemoveCommand("Undo " + label, "", building, atIndex, supportName, propSetArgs, this);
        }

        private void initCommandParams(
            Building building,
            string gridlineXName,
            string gridlineZName,
            bool isMergable,
            PropertySetArgs propSetArgs)
        {
            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            _building = building;
            _gridlineXName = gridlineXName;
            _gridlineZName = gridlineZName;
            _isMergable = isMergable;
            _propSetArgs = propSetArgs;
        }

        #endregion // Constructors


        public WallCorner ResultWallCorner
        {
            get;
            private set;
        }

        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;
            WallCorner resultWallCorner = null;

            //try
            //{                  
                // STEP 1: Initialise new object
                    resultWallCorner = new WallCorner(_building.Environment);
                    resultWallCorner.InitialState = ObjectInitState.New;

                // STEP 2: Set properties    
                    Gridline gridlineX = _building.Namespace.GetEntityByName(_gridlineXName) as Gridline;
                    Gridline gridlineZ = _building.Namespace.GetEntityByName(_gridlineZName) as Gridline;
                    if (gridlineX == null || gridlineZ == null)
                        throw new Exception("Can not get valid reference to gridline!");

                    resultWallCorner.SetSimplePropertyValue(WallCorner.EntityType.PROPNAME_GridlineX, gridlineX, PropertySetArgs.SystemSpecifiedValue);
                    resultWallCorner.SetSimplePropertyValue(WallCorner.EntityType.PROPNAME_GridlineZ, gridlineZ, PropertySetArgs.SystemSpecifiedValue);

                resultWallCorner.IsMergable = _isMergable;

                // STEP 3: Add wall to collection
                    string key = resultWallCorner.Key;
                    _building.WallCorners.AppendValue(key, resultWallCorner, _propSetArgs);

                    result = OperationResult.Success | OperationResult.DataChanged;

                    ResultWallCorner = resultWallCorner;
            //}
            //catch (Exception e)
            //{
            //    result = OperationResult.Failure | OperationResult.Cancelled;
            //    ResultMessages.Add(MessageType.SystemError, "There was an error while performing WallCornerCreateCommand", e.Message, "");
            //}

            return result;
        }
    }
}
