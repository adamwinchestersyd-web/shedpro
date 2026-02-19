using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;

namespace Resolv.CMF
{
    /// <summary>
    /// Contains the bare minimum of properties used to identify a CMF Object
    /// </summary>
    public interface ICMFObject : ICMFCopyable
    {
        /// <summary>
        /// Gets the CMF Identifier that uniquely identifies the object in the CMF system
        /// </summary>
        CMFIdentifier Identifier { get; }

        /// <summary>
        /// Convenience property that returns the CMF system that the object resides in. This 
        /// is the same as the .System reference within the Environment.
        /// </summary>
        CMFSystem System { get; }

        /// <summary>
        /// Gets the CMF Type instance that defines the current object
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        T GetCMFType<T>() 
            where T : CMFType;

        /// <summary>
        /// Saves the object to storage
        /// </summary>
        /// <param name="args"></param>
        /// <returns></returns>
        OperationResult Save(CMFObjectSaveArgs args);

        /// <summary>
        /// Gets the current State of the object (new, existing, virtual, requires save etc)
        /// </summary>
        ObjectState State { get; }
    }
}
