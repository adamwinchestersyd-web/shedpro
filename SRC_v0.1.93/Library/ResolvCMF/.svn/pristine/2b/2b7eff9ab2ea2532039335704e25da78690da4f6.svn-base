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
    public class SimplePropertyValueEditorEntityBinding : PropertyValueEditorEntityBinding
    {
        public SimplePropertyValueEditorEntityBinding()
            : base()
        {
        }


        protected override Command GetNewValueSetCommand(string label, string description, Property property, PropertyValue value, Entity entity, PropertySetArgs args)
        {
            var valueNative = value as SimplePropertyValue;
            if (valueNative == null)
                throw new ArgumentException("Property Value is not of correct type in SimplePropertyValueEditorEntityBinding", "value");

            return new CMFSimplePropertySetCommand(label, description, entity, property.Name, valueNative, args);
        }

    }
}
