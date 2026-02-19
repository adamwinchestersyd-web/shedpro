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

//Refactor to SimpleGridlineRemoveCommand
namespace ForeSite.Designer.Commanding
{
    //Actually there's nothing to stop us from using this SAME command for unregister bound gridlines.
    //But we've not decided if we need/ require such a command for the bound gridline yet.
    public sealed class SimpleGridlineUnregisterCommand : Command 
    {
        Building _building;
        SimpleGridline _gridline;
       
        #region Constructors 

        public SimpleGridlineUnregisterCommand(
            string label, 
            string description, 
            Building building,
            SimpleGridline gridline)
            : this(label, description, building, gridline, gridline.Axis, gridline.PositionMode, gridline.Coordinate, gridline.RelativeSource, gridline.RelativeOffset, null)
        {
        }

        public SimpleGridlineUnregisterCommand(
            string label,
            string description,
            Building building,
            SimpleGridline gridline,
            ModelAxis axis,
            GridlinePositionMode positionMode,
            double coordinate,
            Gridline relativeSource,
            double relativeOffset)
            : this(label, description, building, gridline, axis, positionMode, coordinate, relativeSource, relativeOffset, null)
        {
        }

        public SimpleGridlineUnregisterCommand(
            string label,  
            string description, 
            Building building,
            SimpleGridline gridline,
            ModelAxis axis,
            GridlinePositionMode positionMode,
            double coordinate,
            Gridline relativeSource,
            double relativeOffset,
            Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {
            if (building == null)
                throw new ArgumentException("building must not be null");
            if (gridline == null)
                throw new ArgumentException("gridline must not be null");

            _building = building;
            _gridline = gridline;                        

            //TODO
            //YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
            //if (redoCommand == null)
            //    new SimpleGridlineRegisterCommand("Undo " + label, "", building, gridline, axis, positionMode, coordinate, relativeSource, relativeOffset, this);
        }

        #endregion // Constructors


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            try
            {
                _building.Grid.UnregisterGridline(_gridline);

                result = OperationResult.Success | OperationResult.DataChanged;
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.Cancelled;
                ResultMessages.Add(MessageType.SystemError, "There was an error while performing SimpleGridlineUnregisterCommand", e.Message, "");
            }

            return result;
        }
        
    }
}
