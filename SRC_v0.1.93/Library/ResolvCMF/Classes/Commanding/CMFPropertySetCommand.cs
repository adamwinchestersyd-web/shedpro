using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Commanding
{
    public abstract class CMFPropertySetCommand : Command
    {
        private Entity _targetEntity;
        private IEntityNamespace _targetNamespace;
        private string _targetEntityName;
        private string _targetPropertyName;
        private SimplePropertyValue _value;
        private PropertySetArgs _propertySetArgs;


        #region Constructors


        protected CMFPropertySetCommand(string label, string description, Command redoCommand, CMFEnvironment environment, bool executeInBatch = true) 
            : base(label, description, redoCommand, environment, executeInBatch)
        {
        }

        protected CMFPropertySetCommand(string label, string description, Entity targetEntity, string targetPropertyName, PropertyValue value, PropertySetArgs propertySetArgs, Command redoCommand, bool executeInBatch = true)
            : base(label, description, redoCommand, targetEntity.Environment, executeInBatch)
        {
            Property targetProperty;

            // STEP 1: Validate Input (errors will be thrown if not valid)
                InitObject_ValidateEntityAndPropertyName(targetEntity, targetPropertyName, out targetProperty);

            // STEP 2: Initialise object
                InitObject(label, description, targetEntity, targetProperty, value, propertySetArgs, redoCommand); 

        }

        #endregion Constructors



        #region Initialisers


        protected void InitObject_ValidateEntityAndPropertyName(Entity targetEntity, string targetPropertyName, out Property property)
        {
            // STEP 1: Check Input
                if (targetEntity == null)
                    throw new ArgumentException("targetEntity must contain a reference to a valid Entity", "targetEntity");

                if (targetPropertyName == "")
                    throw new ArgumentException("A valid property name must be specified", "targetPropertyName");

            // STEP 2: Get reference to target property
                property = targetEntity.GetProperty(targetPropertyName);

            // STEP 3: Check that property is of the correct type
                if (!(property.Type is SimplePropertyType))
                    throw new ArgumentException("Targeted property must be of SimplePropertyType", "targetPropertyName");

        }

        protected void InitObject(string label, string description, Entity targetEntity, Property targetProperty, PropertyValue value, PropertySetArgs propertySetArgs, Command redoCommand)
        {
            // STEP 1: Check input args
                if (!(value is SimplePropertyValue))
                    throw new ArgumentException("value must be of SimplePropertyValue", "value");

            // STEP 2: Store details of the target entity - using either a direct reference 
            //         to the entity, or (if available) a reference to the entity via the 
            //         containing namespace, using its name.
                Domain targetDomain;
                if (targetEntity.Namespace != null)
                {
                    _targetNamespace = targetEntity.Namespace;
                    _targetEntityName = targetEntity.Name;
                    _targetEntity = null;
                    targetDomain = targetEntity.Domain;
                }
                else
                {
                    _targetNamespace = null;
                    _targetEntityName = "";
                    _targetEntity = targetEntity;
                    targetDomain = targetEntity.Domain;
                }

            // STEP 3: Store details of the property assignment: the target property, value 
            //         to set and any assignment arguments
                _targetPropertyName = targetProperty.Name;
                _value = (value.ShallowCopy(new EntitySelection(targetDomain))) as SimplePropertyValue;
                _propertySetArgs = propertySetArgs;

            // STEP 4: Generate Undo Command
                if (redoCommand == null)
                {
                    var oldPropertyValue = targetEntity.GetPropertyValue(_targetPropertyName) as SimplePropertyValue;
                    if (oldPropertyValue == null)
                        throw new Exception("Can not get old SimplePropertyValue with the name: " + _targetPropertyName);

                    new CMFSimplePropertySetCommand("Undo " + label, "", targetEntity, _targetPropertyName, oldPropertyValue, propertySetArgs, this);
                }
        }

        #endregion // Initialisers



        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            // Initialise Vars
            Entity entity = null;

            // STEP 1: Get reference to entity
                if (_targetEntity != null)
                    entity = _targetEntity;
                else if (_targetNamespace != null)
                    entity = _targetNamespace.GetEntityByName(_targetEntityName);   // Exception thrown if entity not found
                else
                    throw new Exception("Internal Error: Cannot Execute CMFSimplePropertySet command as no target entity reference or namespace has been recorded");

            // STEP 2: Set Property
                // TODO: Move code to shallow copy property values into the Entity class in order to ensure "value semantics" are always obeyed for properties. We shouldn't really have to set the PropertyValue.Entity property here
                var value = _value.ShallowCopy(entity.ToEntitySelection());
                var property = entity.GetProperty(_targetPropertyName);
                PropertySetResult propSetResult = entity.SetPropertyValue(property, value, _propertySetArgs);

            // OUTPUT: Store any messages encountered when setting the property
            messages = ((propSetResult.Messages != null) && (propSetResult.Messages.Count > 0)) ? new MessageCollection(propSetResult.Messages) : null;

            // RETURN: Result of property assignment operation
            return propSetResult.Status;
        }

    }
}
