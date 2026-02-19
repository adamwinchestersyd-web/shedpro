using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Entities
{
    /// <summary>
    /// Provides an interface for finding entities based on their name. Typically the root of 
    /// an entity hierarchy would implement this interface.
    /// </summary>
    public interface IEntityNamespace
    {
        Entity GetEntityByName(string name);
        bool TryGetEntityByName(string name, out Entity entity);

        void RegisterEntity(Entity entity);
        void UnregisterEntity(Entity entity);

        void UpdateEntity(Entity entity, string previousName);
    }
}
