using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF;
using Resolv.CMF.Commanding;

namespace Resolv.CMF.UI
{
    public class LinkedSimplePropertyValueEditorEntityBinding : PropertyValueEditorEntityBinding
    {
        #region Field Declarations

        private Property _linkedProperty;
        private PropertyValue _linkedPropertyValueStored;

        #endregion // Field Declarations


        #region Event Declarations

        /// <summary>
        /// Raised when the property value changes
        /// </summary>
        public event EntityPropertyChangedEventHandler LinkedPropertyChanged;

        #endregion // Event Declarations


        #region Constructors

        public LinkedSimplePropertyValueEditorEntityBinding()
            : base()
        {
        }

        #endregion // Constructors


        /// <summary>
        /// Gets or sets the property being bound to
        /// </summary>
        public Property LinkedProperty
        {
            // TODO: Refactor this - it doesn't belong here! Perhaps in a LinkedPropertyValueEditorBinding when LinkedSimplePropertyType is implemented
            get { return _linkedProperty; }
            set
            {
                if (_linkedProperty == value)
                    return;

                _linkedProperty = value;

                var linkedPropertyeditor = this.EditorControl as ILinkedPropertyValueDisplay;
                if (linkedPropertyeditor == null)
                    throw new Exception("Bound editor does not Implement ILinkedPropertyValueDisplay");

                linkedPropertyeditor.LinkedPropertyValue = this.LinkedPropertyValue;

                // Raise a "Linked Property Definition Changed" event
                OnLinkedPropertyDefinitionChanged(new EventArgs());
            }
        }



        public PropertyValue LinkedPropertyValue
        {
            get
            {
                if ((_linkedPropertyValueStored == null) || (_linkedPropertyValueStored is IndeterminatePropertyValue))
                {
                    if ((this.Entities != null) && (_linkedProperty != null))
                        _linkedPropertyValueStored = this.Entities.GetPropertyValue(_linkedProperty);

                    if (_linkedPropertyValueStored == null)
                        _linkedPropertyValueStored = new IndeterminatePropertyValue(null, _linkedProperty, "Could not get linked property value");
                }

                return _linkedPropertyValueStored;
            }
        }


        protected override Command GetNewValueSetCommand(string label, string description, Property property, PropertyValue value, Entity entity, PropertySetArgs args)
        {
            return new CMFSimplePropertySetCommand(label, description, entity, property.Name, value, args);
        }

        protected override void OnEntitiesPropertyValueChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Call on base functionality
                base.OnEntitiesPropertyValueChanged(sender, e);

            // STEP 2: Handle change in our linked property (if defined)
                if (e.Property.Equals(_linkedProperty))
                {
                    // 2a) Invalidate stored value
                    _linkedPropertyValueStored = null;

                    // 2b) Raise event to notify editor control (if it's listening)
                    OnLinkedPropertyChanged(sender, e);
                }
        }



        protected virtual void OnLinkedPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (this.LinkedPropertyChanged != null)
                this.LinkedPropertyChanged(sender, e);
        }
    }
}