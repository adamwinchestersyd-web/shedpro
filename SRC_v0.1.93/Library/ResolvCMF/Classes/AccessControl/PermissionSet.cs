using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace Resolv.CMF.AccessControl
{
    /// <summary>
    /// Represents a set of permissions granted to a subject. Contains methods for 
    /// enumerating the permissions and querying whether a particular permission 
    /// is granted.
    /// </summary>
    public sealed class PermissionSet : IEnumerable<Permission>
    {
        private CMFEnvironment _environment;
        private bool _isFrozen;
        private HashSet<PermissionIdValue> _permissions;
        private Permission[] _permissionsSorted;


        #region Constructors

        public PermissionSet(CMFEnvironment environment)
        {
            if (environment == null)
                throw new ArgumentNullException("environment");

            this.Environment = environment;
            this._permissions = new HashSet<PermissionIdValue>();
        }

        
        public PermissionSet(CMFEnvironment environment, IEnumerable<Permission> permissions, bool freeze = true)
            : this(environment)
        {
            if (permissions != null)
            {
                foreach (var permission in permissions)
                {
                    this.Add(permission);
                }
            }

            if (freeze)
            {
                this.IsFrozen = true;
            }
        }


        public PermissionSet(CMFEnvironment environment, IEnumerable<PermissionIdValue> permissionIdValues, bool freeze = true)
            : this(environment)
        {
            if (permissionIdValues != null)
            {
                foreach (var idValue in permissionIdValues)
                {
                    this.Add(idValue);
                }                
            }

            if (freeze)
            {
                this.IsFrozen = true;    
            }
        }

        /// <summary>
        /// Initialise a Permission Set based on a set of permission fields
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="permissionsFields"></param>
        public PermissionSet(CMFEnvironment environment, int[] permissionsFields)
            : this(environment)
        {
            // STEP 1: ABORT if nothing to do
                if (permissionsFields == null)
                    return;

            // STEP 2: Add permissions to dictionary
                foreach (var permission in environment.Permissions.Items)
                {
                    if (permission.IsSetInPermissionMask(permissionsFields))
                    {
                        this.Add(permission);
                    }
                }

            this.IsFrozen = true;
        }

        #endregion // Constructors


        #region Public Properties and Methods

        public CMFEnvironment Environment
        {
            get { return _environment; }
            private set { _environment = value; }
        }


        /// <summary>
        /// Gets or sets a value that specifies whether this collection is frozen (now immutable)
        /// </summary>
        public bool IsFrozen
        {
            get { return _isFrozen; }
            set
            {
                if (_isFrozen == value)
                    return;

                if (!value && _isFrozen)
                    throw new InvalidOperationException("Cannot un-freeze a frozen permission set");

                _isFrozen = value;
            }
        }



        public void Add(PermissionIdValue permissionIdValue)
        {
            if (this.IsFrozen)
                throw new InvalidOperationException("Cannot add permissions to a frozen PermissionSet");

            this._permissions.Add(permissionIdValue);
            this._permissionsSorted = null;
        }

        public void Add(PermissionId permissionId)
        {
            if (permissionId == null)
                throw new ArgumentNullException("permissionId");

            this.Add(permissionId.Value);
        }

        public void Add(Permission permission)
        {
            if (permission == null)
                throw new ArgumentNullException("permission");

            this.Add((PermissionId)permission.Identifier);
        }

        public void Clear()
        {
            if (this.IsFrozen)
                throw new InvalidOperationException("Cannot clear permissions from a frozen PermissionSet");

            this._permissions.Clear();
            this._permissionsSorted = null;
        }


        public bool Remove(PermissionIdValue permissionIdValue)
        {
            if (this.IsFrozen)
                throw new InvalidOperationException("Cannot add permissions to a frozen PermissionSet");

            return this._permissions.Remove(permissionIdValue);
            this._permissionsSorted = null;
        }

        public bool Remove(PermissionId permissionId)
        {
            if (permissionId == null)
                throw new ArgumentNullException("permissionId");

            return this.Remove(permissionId.Value);
        }

        public bool Remove(Permission permission)
        {
            if (permission == null)
                throw new ArgumentNullException("permission");

            return this.Remove((PermissionId)permission.Identifier);
        }

        public int Count
        {
            get { return this._permissions.Count; }
        }

        public Permission this[int index]
        {
            get { return this.PermissionsSorted[index]; }
        }


        public bool IsProperSupersetOf(PermissionSet permissions)
        {
            if (permissions == null)
                throw new ArgumentNullException("permissions");

            return this._permissions.IsProperSupersetOf(permissions._permissions);
        }

        public bool IsProperSubsetOf(PermissionSet permissions)
        {
            if (permissions == null)
                throw new ArgumentNullException("permissions");

            return this._permissions.IsProperSubsetOf(permissions._permissions);
        }

        public bool IsSupersetOf(PermissionSet permissions)
        {
            if (permissions == null)
                throw new ArgumentNullException("permissions");

            return this._permissions.IsSupersetOf(permissions._permissions);
        }

        public bool IsSubsetOf(PermissionSet permissions)
        {
            if (permissions == null)
                throw new ArgumentNullException("permissions");

            return this._permissions.IsSubsetOf(permissions._permissions);
        }


        #endregion // Public Properties and Methods



        public bool Contains(PermissionIdValue permissionIdValue)
        {
            return this._permissions.Contains(permissionIdValue);
        }

        public bool Contains(PermissionId permissionId)
        {
            if (permissionId == null)
                throw new ArgumentNullException("permissionId");

            return this._permissions.Contains(permissionId.Value);
        }


        public bool Contains(Permission permission)
        {
            if (permission == null)
                throw new ArgumentNullException("permission");

            return this._permissions.Contains(((PermissionId)permission.Identifier).Value);
        }


        private Permission[] PermissionsSorted
        {
            get
            {
                if (this._permissionsSorted == null)
                {
                    this._permissionsSorted = new Permission[this._permissions.Count];
                    int idx = 0;

                    foreach (Permission permission in this.Environment.Permissions.Items)
                    {
                        if (!this.Contains(permission))
                            continue;

                        this._permissionsSorted[idx] = permission;

                        idx++;
                    }
                }

                return _permissionsSorted;
            }
        }






        #region Implementation of IEnumerable

        public IEnumerator<Permission> GetEnumerator()
        {
            return ((IEnumerable<Permission>)this.PermissionsSorted).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion
    }
}
