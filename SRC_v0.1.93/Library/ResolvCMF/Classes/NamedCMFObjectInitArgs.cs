using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;

namespace Resolv.CMF
{
    public class NamedCMFObjectInitArgs : CMFObjectInitArgs
    {
        #region Field Declarations

        private CMFName _name;
        private CMFIdentifierSimple<Guid> _id;

        #endregion // Field Declarations



        #region Constructors

        public NamedCMFObjectInitArgs()
            : base()
        {
        }

        public NamedCMFObjectInitArgs(ObjectInitState state)
            : base(state)
        {
        }

        #endregion // Constructors


        public override CMFIdentifier Identifier
        {
            get { return base.Identifier; }
            set
            {
                if (value == this.Identifier) return;

                if (value == null)
                {
                    base.Identifier = null;
                    return;
                }

                // Ensure that Identifier is propagated to the appropriate name or id field
                var name = value as CMFName;
                var id = value as CMFIdentifierSimple<Guid>;

                if (name == null && id == null)
                    throw new ArgumentException("Identifier for a NamedCMFObject must be a CMFName, or a Simple CMF Identifier of GUID type");

                if (name != null)
                    this.Name = name;

                if (id != null)
                    this.Id = id;

                base.Identifier = value;
            }
        }

        /// <summary>
        /// Gets or sets the name of the object. If Id is also set then the Id will be used as 
        /// the primary identifier to query the storage device with.
        /// </summary>
        public virtual CMFName Name
        {
            get { return this._name; }
            set
            {
                if (_name == value) return;

                _name = value;

                if (this.Id == null)
                    this.Identifier = value;
            }
        }

        /// <summary>
        /// Gets or sets the (globally unique) identifier for the object. If a Name is also set 
        /// it will be ignored for the purpose of finding an existing object.
        /// </summary>
        public virtual CMFIdentifierSimple<Guid> Id
        {
            get { return this._id; }
            set
            {
                if (_id == value) return;

                _id = value;

                this.Identifier = value;
            }
        }


        #region ICopyable Implementation

        protected override CMFObjectInitArgs DoNewCopyInstance(Extensions.System.CopyDepth depth)
        {
            return new NamedCMFObjectInitArgs();
        }

        protected override void DoFillCopyInstance(CMFObjectInitArgs target, Extensions.System.CopyDepth depth)
        {
            // STEP 1: Call on base functionality
                base.DoFillCopyInstance(target, depth);

            // STEP 2: Get reference to native interface of target
                // An exception will be raised if supplied target is null or of wrong type
                var targetNative = GetFillCopyInstanceAs<NamedCMFObjectInitArgs>(target);

            // STEP 3: Copy Built-in Properties
                targetNative._id = this._id;
                targetNative._name = this._name;
        }

        #endregion
    }


}
