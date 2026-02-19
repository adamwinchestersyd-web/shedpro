using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resolv.Extensions.System
{
    /// <summary>
    /// Contains methods to help work with .Net objects
    /// </summary>
    public static class ObjectHelper
    {
        [Obsolete("Use Obj.TryDispose() instead")]
        public static bool TryDispose(object obj, bool catchExceptions = true)
        {
            return Obj.TryDispose(obj, catchExceptions);
        }

        [Obsolete("Use Obj.TryDispose() instead")]
        public static bool TryDispose(IDisposable objDisposable, bool catchExceptions = true)
        {
            return Obj.TryDispose(objDisposable, catchExceptions);
        }

    }
}
