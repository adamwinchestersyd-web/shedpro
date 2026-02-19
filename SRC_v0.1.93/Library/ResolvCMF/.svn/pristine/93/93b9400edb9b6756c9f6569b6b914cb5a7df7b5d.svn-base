using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Entities
{
    public interface IEntity : INamedCMFObject
    {
        Entities.EntityType GetEntityType();

        EntityReferenceInfoCollection References { get; }

        T GetPropertyValue<T>(Property property, bool loadUnloaded = true, bool resolveInheritedValues = true)
            where T : PropertyValue;

        PropertySetResult SetPropertyValue(string propertyName, PropertyValue value, PropertySetArgs args = PropertySetArgs.SystemSpecifiedValue);


        T GetSimplePropertyValue<T>(string propertyName, T nullValue, bool loadUnloaded = true, bool resolveInheritedValues = true);
        PropertySetResult SetSimplePropertyValue(string propertyName, object value, PropertySetArgs args = PropertySetArgs.SystemSpecifiedValue);

        Class Class { get; }

        DateTime CreatedDate { get; }

        EntityRevisionInfoCollection Revisions { get; }
        Guid RevisionId { get; }
    }
}
