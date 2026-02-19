using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System
{
    public interface IIntersectable<T> : ICopyable<T>
        where T : class, IIntersectable<T>
    {
        /// <summary>
        /// Intersects this object with a second intersectable object
        /// </summary>
        /// <param name="objectB"></param>
        /// <returns></returns>
        T Intersect(T objectB);
    }
}