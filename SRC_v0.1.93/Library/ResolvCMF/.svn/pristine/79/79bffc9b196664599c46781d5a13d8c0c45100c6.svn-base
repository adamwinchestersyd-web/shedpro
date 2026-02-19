using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Resolv.CMF;
using Resolv.CMF.Schema;
using Resolv.CMF.Entities;

namespace Resolv.CMF.Commanding
{
    class CMFOrderedCollectionPropertyItemSetCommand : Command
    {
        #pragma warning disable IDE0051 // Remove unused private members
        private Entity _targetObject;
        private string _targetPropertyName;
        private int _targetItemIndex;
        private Object _propertyValue;
        #pragma warning restore IDE0051 // Remove unused private members

        /* TODO: May need to re-work this so that it does not hold references to the 
         * target object (objects may be deleted and re-created in memory during 
         * undo/redo). Probably better to store the object ID or Name instead as 
         * well as a root "collection" reference. */

        public CMFOrderedCollectionPropertyItemSetCommand(Entity targetObject, string targetPropertyName, int targetItemIndex, Object newPropertyValue, string label = null, string description = null, Command redoCommand = null, bool executeInBatch = true)
            : base(label, description, redoCommand, targetObject.Environment, executeInBatch)
        {
            // TODO: Implement this
            throw new NotImplementedException();
        }


        protected override Resolv.CMF.OperationResult PerformCommand(ref MessageCollection messages)
        {
            throw new NotImplementedException();
        }

    }
}
