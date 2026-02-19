using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Commanding
{
    public class CMFCollectionPropertySetCommand : CMFPropertySetCommand
    {

        #region Constructors

        public CMFCollectionPropertySetCommand(string label, string description, Entity targetEntity, string targetPropertyName, CollectionPropertyValue value, PropertySetArgs propertySetArgs)
            : this(label, description, targetEntity, targetPropertyName, value, propertySetArgs, null) { }

        public CMFCollectionPropertySetCommand(string label, string description, Entity targetEntity, string targetPropertyName, CollectionPropertyValue value, PropertySetArgs propertySetArgs, Command redoCommand)
            : base(label, description, targetEntity, targetPropertyName, value, propertySetArgs, redoCommand) { }

        #endregion Constructors
    }
}
