using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.Extensions.System;

namespace Resolv.CMF
{
    public class CMFObjectInitArgs : CopyableObject<CMFObjectInitArgs>
    {
        public CMFObjectInitArgs()
        {
            this.Detail = ObjectDetailLevel.AllProperties;
        }

        public CMFObjectInitArgs(ObjectInitState state) 
            : this()
        {
            // Identifier will be NULL. This is taken as "auto generate new ID" when initialising a new or virtual object.
            this.State = state;
        }

        //public CMFObjectInitArgs(CMFIdentifier identifier, ObjectInitState state) 
        //    : this(identifier, state, ObjectDetailLevel.ALL)
        //{
        //}

        //public CMFObjectInitArgs(CMFIdentifier identifier, ObjectInitState state, ObjectDetailLevel detail = ObjectDetailLevel.ALL) 
        //{
        //    this.Identifier = identifier;
        //    this.State = state;
        //    this.Detail = detail;
        //}


        /// <summary>
        /// Identifier for the object
        /// </summary>
        public virtual CMFIdentifier Identifier { get; set; }

        /// <summary>
        /// Initial state for the object (Existing will cause the object to be fetched from storage, new 
        /// or virtual will cause a new or virtual object to be initialised).
        /// </summary>
        public ObjectInitState State { get; set; }

        /// <summary>
        /// Level of detail to load for Existing objects. This option has no meaning with new or 
        /// virtual objects.
        /// </summary>
        public ObjectDetailLevel Detail { get; set; }
        public string[] DetailSelection { get; set; }


        /// <summary>
        /// Gets a CMFObjectReadArgs-derived object, initialised with any relevent arguments 
        /// from this InitArgs object
        /// </summary>
        /// <returns></returns>
        public CMFObjectReadArgs GetReadArgs()
        {
            return this.GetReadArgs(null);
        }

        /// <summary>
        /// Gets a CMFObjectReadArgs-derived object, initialised with any relevent arguments 
        /// from this InitArgs object
        /// </summary>
        /// <param name="target">The object that the ReadArgs are being prepared for (if applicable). This 
        /// may be used by some derived ObjectInitArgs implementations to populate missing Init 
        /// information. It is not required if the read args represent read args for a collection 
        /// of objects.</param>
        /// <returns></returns>
        public virtual CMFObjectReadArgs GetReadArgs(CMFObject target)
        {
            if (this.State != ObjectInitState.Existing)
                return null;

            var result = new CMFObjectReadArgs(this.Detail, this.DetailSelection);
            return result;
        }

        /// <summary>
        /// Returns TRUE if the arguments are valid
        /// </summary>
        public virtual bool IsValid
        {
            get
            {
                // RETURN: Valid, provided we're not initialising an existing object and 
                //         the identifier is null (null identifier is allowed for a new 
                //         object)
                return this.State != ObjectInitState.Existing || this.Identifier != null;
            }
        }




        #region ICMFCopyable<CMFObjectInitArgs> Implementation

        protected override CMFObjectInitArgs DoNewCopyInstance(CopyDepth depth)
        {
            return new CMFObjectInitArgs();
        }

        /// <summary>
        /// Initialise properties of clone object. This is the "meat" of the 
        /// cloning process. Derived classes should first call base.CloneInit(obj) 
        /// in order to allow parent classes to perform their initialisation.
        /// </summary>
        /// <param name="target"></param>
        /// <param name="depth">Depth of copy to perform (shallow or recursive)</param>
        protected override void DoFillCopyInstance(CMFObjectInitArgs target, CopyDepth depth)
        {
            target.Identifier = this.Identifier;
            target.State = this.State;

            target.Detail = this.Detail;
            target.DetailSelection = (this.DetailSelection != null) 
                ? this.DetailSelection.Clone() as string[]
                : null;

        }



        #endregion // ICMFCopyable<CMFObjectInitArgs> Support
    }
}
