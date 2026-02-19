using System;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.Extensions.System;

namespace Resolv.CMF
{
    /// <summary>
    /// A CMF Name defines a "by name" reference, including the namespace EID (domain) and a string name
    /// </summary>
    public abstract class CMFName : CMFIdentifier, IEquatable<CMFName>
    {
        private readonly string _name;
        private readonly Guid _domainEID;
        private readonly bool _isIndeterminate;

        protected CMFName(CMFType objectType, Guid domainEID, string name)
            : base(objectType)
        {
            // STEP 1: Initialise properties
                _domainEID = domainEID;
                _name = name;
                _isIndeterminate = String.IsNullOrEmpty(_name);
        }


        protected CMFName(CMFType objectType, NamedCMFObject obj)
            : this(objectType, obj.DomainId, obj.Name)
        {
        }


        public string Name
        {
            get { return _name; }
        }

        public Guid DomainEID
        {
            get
            {
                return _domainEID;
            }
        }

        public override bool IsIndeterminate
        {
            get { return _isIndeterminate; }
        }


        #region CMFIdentifier Implementation Details

        protected override int GetIdentifierHashCode()
        {
            /* 
                // OPTION 1 for hashing algorythm - see C# in a nutshell, chapter 6. Works with 2 or more fields
                int result = 17;    // 17 = prime number "seed"
                result = result*31 + _domainEID.GetHashCode();      // 31 = another prime number
                result = result*31 + _name.GetHashCode();
                return result;
             */
            
            // OPTION 2 for hashing algorythm. Works for two fields.
            return 
                (StringComparer.OrdinalIgnoreCase.GetHashCode(this._name) * 31) 
                + _domainEID.GetHashCode();      // 31 = some prime number
        }


        protected override bool GetIdentifierIsEqual(CMFIdentifier other)
        {
            var otherName = other as CMFName;

            if (otherName == null)
                return false;

            if (this.IsIndeterminate || otherName.IsIndeterminate)
                return false;

            return ((otherName.DomainEID == this.DomainEID) && (String.Compare(this.Name, otherName.Name, StringComparison.OrdinalIgnoreCase) == 0));
        }


        public bool Equals(CMFName name)
        {
            // This method is required for IEquatable<CMFName>
            return this.Equals(name as CMFIdentifier);
        }

        public override string ValueToString()
        {
            return String.Concat(
                new string[] 
                {
                    "Name=", 
                    this.Name,
                    ", DomainId=",
                    this.DomainEID.ToString()
                }
            );
        }

        #endregion // CMFIdentifier Implementation Details

        /// <summary>
        /// Returns a new CMFName of the same type as this one, initialised with a different DomainEID and Name component
        /// </summary>
        /// <param name="domainId"> </param>
        /// <param name="name"></param>
        /// <returns></returns>
        public abstract CMFName NewSiblingName(Guid domainId, string name);

    }
}
