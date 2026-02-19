using System;
using System.Collections.Generic;

using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Commanding;

namespace Resolv.CMF.UI
{
    public class CollectionPropertyValueEditorEntityBinding : PropertyValueEditorEntityBinding
    {
        public CollectionPropertyValueEditorEntityBinding()
            : base()
        {
        }


        protected override Command GetNewValueSetCommand(string label, string description, Property property, PropertyValue value, Entity entity, PropertySetArgs args)
        {
            var valueNative = value as CollectionPropertyValue;
            if (valueNative == null)
                throw new ArgumentException("Invalid Property Value Type. Expected Property Value derived from CollectionPropertyValue","value");


            return new CMFCollectionPropertySetCommand(label, description, entity, property.Name, valueNative, args);
        }

    }
}
