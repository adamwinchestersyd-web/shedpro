using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System
{
    /// <summary>
    /// Specifies the depth of copying for use with the ICopyable%lt;T&gt;.Copy() method.
    /// </summary>
    public enum CopyDepth
    {
        /// <summary>
        /// Returns a new instance only - without initialising/copying properties.
        /// </summary>
        Instance = 1,

        /// <summary>
        /// Duplicate properties, but do not duplicate the objects referenced by properties.
        /// </summary>
        InstanceAndProperties = 3,

        /// <summary>
        /// Duplicate properties and all referenced objects
        /// </summary>
        InstanceAndPropertiesAndChildren = 7
    }


    public interface ICopyable
    {
        /// <summary>
        /// Common, non-generic interface for object cloning operations
        /// </summary>
        /// <param name="depth"></param>
        /// <returns></returns>
        ICopyable CopyObject(CopyDepth depth);
    }


    /// <summary>
    /// Type-safe cloning interface. Implements ICopyable (non-generic) 
    /// cloning interface
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ICopyable<T> : ICopyable
        where T : class, ICopyable<T>
    {
        /// <summary>
        /// Clone this object
        /// </summary>
        /// <param name="depth"></param>
        /// <returns></returns>
        T Copy(CopyDepth depth);

        /// <summary>
        /// Clone this object and cast it to the specified type. This is a 
        /// convenient shorthand for Copy() followed by a cast.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="depth"></param>
        /// <returns></returns>
        TResult CopyAs<TResult>(CopyDepth depth)
            where TResult : class, T;

    }
}
