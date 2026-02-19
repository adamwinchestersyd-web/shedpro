using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Entities
{
    /// <summary>
    /// Specifies the nature of a property assignment (whether is an update/change to 
    /// an existing value, or simply initialisation of a new value - either because a 
    /// new in-memory copy of a stored object is being created, or because a new 
    /// object is being created).
    /// </summary>
    public enum PropertyAssignmentType
    {
        UNSPECIFIED = 0,
        Update = 1,
        Initialize = 2
    }


    public static class EnumExtensions
    {
        public static bool IsLoaded(this EntityPropertyValueStatus status)
        {
            return ((status & EntityPropertyValueStatus.Loaded) == EntityPropertyValueStatus.Loaded);
        }

        public static bool IsInherited(this EntityPropertyValueStatus status)
        {
            return ((status & EntityPropertyValueStatus.Inherited) == EntityPropertyValueStatus.Inherited);
        }
    }



}
