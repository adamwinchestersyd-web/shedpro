using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System
{
    /// <summary>
    /// Delegate for use with methods that expect a property getter 
    /// method / lamda function
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public delegate T PropertyGetter<out T>();

    /// <summary>
    /// Delegate for use with methods that expect a property setter 
    /// method / lamda function
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="value"></param>
    public delegate void PropertySetter<in T>(T value);
}
