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
    public sealed class WallRemoveCommand : Command 
    {
        private Building _building;
        private string _wallName;
        private PropertySetArgs _propSetArgs;

        #region Constructors 

        public WallRemoveCommand(string label, 
            string description, 
            Building building,
            string wallName,
            PropertySetArgs propSetArgs)

            : this(label, description, building, wallName, propSetArgs, null)
        {
        }

        public WallRemoveCommand(string label, 
            string description, 
            Building building,
            string wallName,
            PropertySetArgs propSetArgs,            
            Command redoCommand)
            : base(label, description, redoCommand, building.Environment)
        {

            if (building == null)
                throw new ArgumentException("building must contain a reference to a valid Building object", "building");

            _building = building;
            _wallName = wallName;
            _propSetArgs = propSetArgs;

            //TODO!!!!!
            //if (redoCommand == null)
            //    new WallCreateCommand("Undo " + label, "", building, wallName, propSetArgs, this);
        }

        #endregion // Constructors



        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            OperationResult result;

            try
            {
                //Remove from collection, and keep reference to removed component
                    IEntityNamespace nameSpace = _building.Namespace;
                    var wall = nameSpace.GetEntityByName(_wallName) as Wall;

                    if (wall == null)
                    throw new Exception("Can not get valid reference for wall to be removed");

                    result = _building.Walls.DeleteValue(wall.Index, _propSetArgs);
                    result.CombineLinked(wall.SetSimplePropertyValue(Wall.EntityType.PROPNAME_End1Corner, (Entity)null, _propSetArgs).Status);
                    result.CombineLinked(wall.SetSimplePropertyValue(Wall.EntityType.PROPNAME_End2Corner, (Entity)null, _propSetArgs).Status);
                    result.CombineLinked(wall.SetSimplePropertyValue(Component.EntityType.PROPNAME_Parent, (Component)null, _propSetArgs).Status);
            }
            catch (Exception e)
            {
                result = OperationResult.Failure | OperationResult.Cancelled;
                ResultMessages.Add(MessageType.SystemError, "There was an error while performing WallRemoveCommand", e.Message, "");
            }

            return result;
        }
        
    }
}
