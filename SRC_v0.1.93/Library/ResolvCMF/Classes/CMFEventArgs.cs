using System;
using System.Data;
using System.Diagnostics;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;
using Resolv.Extensions.System;
using ConnectionState = Resolv.CMF.Storage.StorageConnectionState;


// TODO: Implement a Flag for Loading state, which will suppress all OnChange type behaviour (including flagging "dirty")


namespace Resolv.CMF
{
    public abstract class CMFEventArgs : EventArgs, ICMFCopyable
    {
        #region ICopyable Implementation

        public ICopyable CopyObject(CopyDepth depth)
        {
            return CopyAs<CMFEventArgs>(this.Environment, depth);
        }

        #endregion // ICopyable Implementation


        #region ICMFCopyable Implementation

        public abstract CMFEnvironment Environment { get; }

        public ICMFCopyable Copy(CMFEnvironment environment, CopyDepth depth)
        {
            return CopyAs<CMFEventArgs>(this.Environment, depth);
        }

        public TResult CopyAs<TResult>(CMFEnvironment environment, CopyDepth depth)
            where TResult : class, ICMFCopyable
        {
            // TODO: Refactor this into a static class with delegates for DoNewCopyInstance and DoFillCopyInstance

            // STEP 1: Override depth for inter-environment copies
                // TODO: Consider improving this and calling on Environment functionality to fetch existing cached child instances if possible when depth == shallow
                if (environment != this.Environment && depth != CopyDepth.Instance)
                    depth = CopyDepth.InstanceAndPropertiesAndChildren;

            // STEP 2: Instantiate new copy
                var resultWorking = this.DoNewCopyInstance(environment, depth);
                if (resultWorking == null)
                    throw new Exception("Error during CMFObject Copy. DoNewCopyInstance() implementation returned null");

            // STEP 3: Ensure new copy instance is of correct type
                var result = Converters.CastTo<TResult>(
                    resultWorking,
                    "Error during CMFEventArgs CopyAs<>. DoNewCopyInstance() returned object of an unexpected type. An object derived from \"{0}\" was requested but copy intialiser returned \"{1}\"", 
                    ensureNonNull:true
                );

            // STEP 4: Fill new copy instance, if requested
                if (depth == CopyDepth.InstanceAndProperties || depth == CopyDepth.InstanceAndPropertiesAndChildren)
                    this.DoFillCopyInstance(resultWorking, environment, depth);
                else if (depth != CopyDepth.Instance)
                    throw new ArgumentException("Invalid value for [copy] depth parameter.");

            // RETURN: A copy of this object
            return result;
        }

        #endregion // ICopyable<T> Implementation



        #region ICMFCopyable<T> Implementation

        protected abstract CMFEventArgs DoNewCopyInstance(CMFEnvironment environment, CopyDepth depth);

        protected abstract void DoFillCopyInstance(CMFEventArgs target, CMFEnvironment targetEnvironment, CopyDepth depth);

        #endregion // ICMFCopyable<T> Implementation

        #region Implementation of ICMFCopyable<CMFEventArgs>


        #endregion
    }
}
