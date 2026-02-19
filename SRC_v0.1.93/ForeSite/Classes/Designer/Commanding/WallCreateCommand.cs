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
    public sealed class WallCreateCommand : Command 
    {
        Building _building;

        private string _end1WallCornerName;
        private string _end2WallCornerName;

        private Class _wallType;
        private ModelAxisDirection _wallFaceDirection;
        private WallAlignment _wallAlignment;
        private double? _topHeight;
        private double? _bottomHeight;

        private PropertySetArgs _propSetArgs;


        #region Constructors 

        public WallCreateCommand(
            string label, 
            string description, 
            Building building,
            string end1WallCornerName,
            string end2WallCornerName,
            Class wallType,
            ModelAxisDirection wallFaceDirection,
            WallAlignment wallAlignment,
            PropertySetArgs propSetArgs)

            : this(label, description, building, end1WallCornerName, end2WallCornerName, wallType, wallFaceDirection, wallAlignment, 0, 0, propSetArgs, null)
        {
        }

        public WallCreateCommand(
            string label,
            string description,
            Building building,
            string end1WallCornerName,
            string end2WallCornerName,
            Class wallType,
            ModelAxisDirection wallFaceDirection,
            WallAlignment wallAlignment,
            double? topHeight,
            double? bottomHeight,
            PropertySetArgs propSetArgs)

            : this(label, description, building, end1WallCornerName, end2WallCornerName, wallType, wallFaceDirection, wallAlignment, topHeight, bottomHeight, propSetArgs, null)
        {
        }

        public WallCreateCommand(
            string label, 
            string description, 
            Building building,
            string end1WallCornerName,
            string end2WallCornerName,
            Class wallType,
            ModelAxisDirection wallFaceDirection,
            WallAlignment wallAlignment,
            double? topHeight,
            double? bottomHeight,
            PropertySetArgs propSetArgs,
            Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {

            initCommandParams(building, end1WallCornerName, end2WallCornerName, wallType, wallFaceDirection, wallAlignment, topHeight, bottomHeight, propSetArgs);

            //TODO!
            //if (redoCommand == null)
            //    new WallRemoveCommand("Undo " + label, "", building, atIndex, end1SupportName, end2SupportName, wallType, wallFaceDirection, wallAlignment, topOffset, baseOffset, propSetArgs, this);
        }

        private void initCommandParams(
            Building building,
            string end1WallCornerName,
            string end2WallCornerName,
            Class wallType,
            ModelAxisDirection wallFaceDirection,
            WallAlignment wallAlignment,
            double? topHeight,
            double? bottomHeight,
            PropertySetArgs propSetArgs)
        {
            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            if (wallType == null || !wallType.InheritsFrom(building.Environment.Classes[Wall.EntityType.CMF_CLASSID]))
                throw new ArgumentException("wallType");

            _building = building;
            _end1WallCornerName = end1WallCornerName;
            _end2WallCornerName = end2WallCornerName;
            _wallType = wallType;
            _wallFaceDirection = wallFaceDirection;
            _wallAlignment = wallAlignment;
            _topHeight = topHeight;
            _bottomHeight = bottomHeight;
            _propSetArgs = propSetArgs;
        }

        #endregion // Constructors



        public Wall ResultWall
        {
            get;
            private set;
        }

        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;
            Wall resultWall = null;

            //try
            //{                  
                // STEP 1: Initialise new wall object
                    resultWall = _wallType  .NewEntity() as Wall;
                    if(resultWall == null)
                        throw new Exception("Failed to create a new wall object");

                    resultWall.InitialState = ObjectInitState.New;

                // STEP 2: Set properties   
                    IEntityNamespace nameSpace = _building.Namespace;
                    WallCorner end1WallCorner = nameSpace.GetEntityByName(_end1WallCornerName) as WallCorner;
                    WallCorner end2WallCorner = nameSpace.GetEntityByName(_end2WallCornerName) as WallCorner;

                    if (end1WallCorner == null || end2WallCorner == null)
                        throw new Exception("Can not get valid reference to WallCorner");

                    resultWall.WallFaceDirection = _wallFaceDirection;
                    resultWall.TopHeight = _topHeight;
                    resultWall.BottomHeight = _bottomHeight;

                    //if (resultWall.Axis == ModelAxis.Z)
                    //{
                    //    PortalFrame frame = end1WallCorner.PortalFrame;
                    //    frame.WallAlignment = _wallAlignment;
                    //}

                    //Corner should be set AFTER the properties above being set
                    resultWall.End1WallCorner = end1WallCorner;
                    resultWall.End2WallCorner = end2WallCorner;

                    // STEP 3: Add wall to collection
                    _building.Walls.AppendValue(resultWall, _propSetArgs);

                    // STEP 4: Set wall (portal frame) alignment if specified
                    if (_wallAlignment != WallAlignment.UNSPECIFIED)
                        resultWall.WallAlignment = _wallAlignment;
                
                    result = OperationResult.Success | OperationResult.DataChanged;

                    ResultWall = resultWall;
            //}
            //catch (Exception e)
            //{
            //    result = OperationResult.Failure | OperationResult.Cancelled;
            //    ResultMessages.Add(MessageType.SystemError, "There was an error while performing WallCreateCommand", e.Message, "");
            //}

            return result;
        }
        
    }
}
