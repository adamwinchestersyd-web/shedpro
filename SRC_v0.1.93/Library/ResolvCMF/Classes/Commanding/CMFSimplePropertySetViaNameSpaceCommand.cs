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
    /// <summary>
    /// We needed a property set commaqnd that can take both the Entity whose property it is to be set, and an object to be
    /// set as ther value, as entity names. This is useful for setting values in a chain of seq command, when the actual
    /// entity and the value haven't been initialised yet.
    /// </summary>
    public class CMFSimplePropertySetViaNameSpaceCommand : Command
    {
        private IEntityNamespace _namespace;        
        private string _targetEntityName;
        private string _targetPropertyName;
        private string _objectAsValue_Name;
        private PropertySetArgs _propertySetArgs;


        #region Constructors

        public CMFSimplePropertySetViaNameSpaceCommand(string label, string description, CMFEnvironment environment, IEntityNamespace entitynameSpace, string targetEntityName, string targetPropertyName, string objectAsValue_Name, PropertySetArgs propertySetArgs, bool executeInBatch = true)
            : this(label, description, environment, entitynameSpace, targetEntityName, targetPropertyName, objectAsValue_Name, propertySetArgs, null, executeInBatch)
        {
        }

        public CMFSimplePropertySetViaNameSpaceCommand(string label, string description, CMFEnvironment environment, IEntityNamespace entitynameSpace, string targetEntityName, string targetPropertyName, string objectAsValue_Name, PropertySetArgs propertySetArgs, Command redoCommand, bool executeInBatch = true)
            : base(label, description, redoCommand, environment, executeInBatch)
        {
            if (entitynameSpace == null || targetEntityName == "" || targetPropertyName == "" || objectAsValue_Name == "")
                throw new ArgumentException("Invalid command parameter");

            // STEP 1: Record the command Params
                _namespace = entitynameSpace;
                _targetEntityName = targetEntityName;
                _targetPropertyName = targetPropertyName;
                _objectAsValue_Name = objectAsValue_Name;
                _propertySetArgs = propertySetArgs;

            // STEP 2: Check and determine if the target entity already exist and customise undo commands accordingly
                Entity entity = null;
                _namespace.TryGetEntityByName(targetEntityName, out entity);
                Property property;
                if (entity != null) //We can undo by setting an old value
                {
                    property = entity.GetProperty(_targetPropertyName);
                    if (!(property.Type is SimplePropertyType))
                        throw new ArgumentException("Targeted property must be of SimplePropertyType", "targetPropertyName");

                    if (redoCommand == null)
                    {
                        var oldPropertyValue = entity.GetPropertyValue(_targetPropertyName) as SimplePropertyValue;
                        if (oldPropertyValue == null)
                            throw new Exception("Can not get old SimplePropertyValue with the name: " + _targetPropertyName);

                        new CMFSimplePropertySetCommand("Undo " + label, "", entity, _targetPropertyName, oldPropertyValue, propertySetArgs, this);
                    }
                }
            //else 
        }

        #endregion Constructors



        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            // Initialise Vars
            Entity targetEntity = null;
            Object objAsValue = null;

            // STEP 1: Get reference to entity, the object
                targetEntity = _namespace.GetEntityByName(_targetEntityName);
                if (targetEntity == null)
                    throw new Exception("Can not get valid reference to entity");
                objAsValue = _namespace.GetEntityByName(_objectAsValue_Name);
                if (objAsValue == null)
                    throw new Exception("Can not get valid reference to object");

            // STEP 2: Construct a simple property
                Property targetProperty = targetEntity.GetProperty(_targetPropertyName);
                SimplePropertyValue propertyValue = new SimplePropertyValue(targetEntity, targetProperty, objAsValue);
                
            // STEP 3: Set Property
                PropertySetResult propSetResult;
                propSetResult = targetEntity.SetPropertyValue(targetProperty, propertyValue, _propertySetArgs);

                if (propSetResult.MessageCount > 0)
                    ResultMessages = propSetResult.Messages;
                else
                    ResultMessages = null;

                return propSetResult.Status;
        }
    }
}
