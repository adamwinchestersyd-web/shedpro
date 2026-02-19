using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.Extensions.System;

namespace Resolv.CMF
{
    public interface ICMFCopyable : ICopyable
    {
        /// <summary>
        /// Gets the CMF Environment that the in-memory object exists 
        /// within. Must not be null!
        /// </summary>
        CMFEnvironment Environment { get; }

        /// <summary>
        /// Common, non-generic interface for object cloning operations
        /// </summary>
        /// <param name="environment"> </param>
        /// <param name="depth"></param>
        /// <returns></returns>
        ICMFCopyable Copy(CMFEnvironment environment, CopyDepth depth);

        /// <summary>
        /// Clone this object and cast it to the specified type. This is a 
        /// convenient shorthand for Copy() followed by a cast.
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="environment">Environment that the clone should belong to. This can be the same as the source environment.</param>
        /// <param name="depth"></param>
        /// <returns></returns>
        TResult CopyAs<TResult>(CMFEnvironment environment, CopyDepth depth)
            where TResult : class, ICMFCopyable;
    }
}
