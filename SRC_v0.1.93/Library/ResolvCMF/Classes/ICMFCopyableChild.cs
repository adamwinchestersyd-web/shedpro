using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.Extensions.System;

namespace Resolv.CMF
{
    /// <summary>
    /// An object that depends on a parent, and is copyable between environments
    /// </summary>
    public interface ICMFCopyableChild
    {
        /// <summary>
        /// Gets the CMF Environment that the in-memory object exists 
        /// within. Must not be null!
        /// </summary>
        CMFEnvironment Environment { get; }

        /// <summary>
        /// Common, non-generic interface for object cloning operations
        /// </summary>
        /// <param name="parent">Reference to the new parent object that is requesting the copy. Its Environment property will refer to the target environment for the clone</param>
        /// <param name="depth"></param>
        /// <returns></returns>
        ICMFCopyableChild Copy(ICMFCopyable parent, CopyDepth depth);

        /// <summary>
        /// Clone this object and cast it to the specified type. This is a 
        /// convenient shorthand for Copy() followed by a cast.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="parent">Reference to the new parent object that is requesting the copy. Its Environment property will refer to the target environment for the clone</param>
        /// <param name="depth"></param>
        /// <returns></returns>
        TResult CopyAs<TResult>(ICMFCopyable parent, CopyDepth depth)
            where TResult : class, ICMFCopyableChild;
    }
}
