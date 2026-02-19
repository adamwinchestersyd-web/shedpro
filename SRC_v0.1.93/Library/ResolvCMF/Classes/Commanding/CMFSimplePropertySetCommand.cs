using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection; //included for testing purposes
using System.Text;

using Resolv.CMF;
using Resolv.CMF.Schema;
using Resolv.CMF.Entities;


namespace Resolv.CMF.Commanding
{
    public class CMFSimplePropertySetCommand : CMFPropertySetCommand
    {
 
        #region Constructors

        public CMFSimplePropertySetCommand(string label, string description, Entity targetEntity, string targetPropertyName, SimplePropertyValue value, PropertySetArgs propertySetArgs)
            : this(label, description, targetEntity, targetPropertyName, value, propertySetArgs, null) { }

        public CMFSimplePropertySetCommand(string label, string description, Entity targetEntity, string targetPropertyName, SimplePropertyValue value, PropertySetArgs propertySetArgs, Command redoCommand)
            : base(label, description, targetEntity, targetPropertyName, value, propertySetArgs, redoCommand) { }


        public CMFSimplePropertySetCommand(string label, string description, Entity targetEntity, string targetPropertyName, object value, PropertySetArgs propertySetArgs) 
            : this(label, description, targetEntity, targetPropertyName, value, propertySetArgs, null) { }

        public CMFSimplePropertySetCommand(string label, string description, Entity targetEntity, string targetPropertyName, object value, PropertySetArgs propertySetArgs, Command redoCommand)
            : base(label, description, redoCommand, targetEntity.Environment)
        {
            Property targetProperty;

            // STEP 1: Validate Input (errors will be thrown if not valid)
                InitObject_ValidateEntityAndPropertyName(targetEntity, targetPropertyName, out targetProperty);

            // STEP 2: Instantiate a SimplePropertyValue based on the object provided
                PropertyValue propertyValue = new SimplePropertyValue(targetEntity, targetProperty, value);

            // STEP 3: Initialise object
                InitObject(label, description, targetEntity, targetProperty, propertyValue, propertySetArgs, redoCommand);
        }


        #endregion Constructors
    }
}
