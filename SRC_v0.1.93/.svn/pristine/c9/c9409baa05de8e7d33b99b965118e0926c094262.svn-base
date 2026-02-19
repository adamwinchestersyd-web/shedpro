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
    public class SimpleGridlineCreateCommand : Command 
    {
        private Building _building;
        private ModelAxis _axis;
        private GridlinePositionMode _positionMode;
        private double _coordinate;
        private string _relativeSourceName;
        private double _relativeOffset;       
       

        #region Constructors 

        //TODO: Add PropertySet Arguments, this requires some refactoring of code in Grid and GridAxis class
        public SimpleGridlineCreateCommand(
            string label, 
            string description, 
            Building building,
            ModelAxis axis,
            GridlinePositionMode positionMode,
            double coordinate
        )
            : this(label, description, building, axis, positionMode, coordinate, null, 0, null)
        {
        }

        public SimpleGridlineCreateCommand(
            string label,
            string description,
            Building building,
            ModelAxis axis,
            Gridline relativeSource,
            double relativeOffset
        )
            : this(label, description, building, axis, GridlinePositionMode.Relative, 0, relativeSource, relativeOffset, null)
        {
        }

        public SimpleGridlineCreateCommand(
            string label,  
            string description, 
            Building building,
            ModelAxis axis,
            GridlinePositionMode positionMode,
            double coordinate,
            Gridline relativeSource,
            double relativeOffset,
            Command redoCommand
        )
            : base(label, description, redoCommand, building.Environment)
        {
            if (building == null)
                throw new ArgumentException("building must not be null");

            _building = building;                        
            _axis = axis;
            _positionMode = positionMode;
            _coordinate = coordinate;

            if (relativeSource != null)
                _relativeSourceName = relativeSource.Name;
            else if (positionMode == GridlinePositionMode.Relative)
                throw new ArgumentException("If position mode is relative, then relative source can not be null.");

            _relativeOffset = relativeOffset;

            //YingZ: if this is an 'Undo' command, then there will be no "undo of undo"
            //TODO
            //if (redoCommand == null)
            //    new SimpleGridlineUnregisterCommand("Undo " + label, "", building, gridline, axis, positionMode, _coordinate, relativeSource, relativeOffset, this);
        }

        #endregion // Constructors

        public static SimpleGridlineCreateCommand GetZGridlineCreateCommand(Building building, double zCoord)
        {
            //RelativeSource and relative offset
            Gridline relativeSrc = null;
            double offset = 0;
            if (zCoord < building.RearZCoordinate)
            {
                relativeSrc = building.GridlineRear;
                offset = zCoord - building.RearZCoordinate;
            }
            else if (zCoord > building.FrontZCoordinate)
            {
                relativeSrc = building.GridlineFront;
                offset = zCoord - building.FrontZCoordinate;
            }
            else if (zCoord < 0 || zCoord > 0)
            {
                relativeSrc = building.GridlineCenter;
                offset = zCoord;
            }

            return new SimpleGridlineCreateCommand("Create and add new Gridline",
                                                              "Create and add new Simple Gridline for wall end",
                                                              building,
                                                              ModelAxis.Z,
                                                              relativeSrc,
                                                              offset);
        }



        public SimpleGridline ResultGridline
        {
            get; 
            private set;
        }


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;
            SimpleGridline resultGridline = null;

            try
            {
                resultGridline = new SimpleGridline(_building.Environment);
                resultGridline.InitialState = ObjectInitState.New;

                IEntityNamespace nameSpace = _building.Namespace;
                if (_relativeSourceName == null)
                {
                    resultGridline.Axis = _axis;
                    resultGridline.Coordinate = _coordinate;
                    resultGridline.PositionMode = _positionMode;

                    _building.Grid.RegisterGridline(resultGridline);
                }
                else
                {
                    Gridline relativeSrc = nameSpace.GetEntityByName(_relativeSourceName) as Gridline;
                    if (relativeSrc == null)
                        throw new Exception("Can not get valid reference to relative source");

                    _building.Grid.RegisterNewSimpleGridlineWithOffset(resultGridline, _axis, relativeSrc, _relativeOffset);
                }

                result = OperationResult.Success | OperationResult.DataChanged;
                this.ResultGridline = resultGridline;
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.Cancelled;
                ResultMessages.Add(MessageType.SystemError, "There was an error while performing SimpleGridlineCreateCommand", e.Message, "");
            }

            return result;
        }
        
    }
}
