using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Entities
{
    public class EntityInitArgs : NamedCMFObjectInitArgs
    {
        #region Field Declarations

        private EntityName _entityName;
        private EntityId _entityId;

        private Guid _domainId;

        #endregion // Field Declarations



        #region Constructors

        public EntityInitArgs() : base()
        {
        }

        public EntityInitArgs(ObjectInitState state)
            : base(state)
        {
        }

        #endregion // Constructors


        /// <summary>
        /// Gets or sets the name of the entity. If Id is also set then the Id will be used as 
        /// the primary identifier to query the storage device with.
        /// </summary>
        public override CMFName Name
        {
            get { return base.Name; }
            set
            {
                if (this.Name == value) return;

                var entityName = value as EntityName;
                if (entityName == null && value != null)
                    throw new ArgumentException("Entity Name value must be an EntityName-derived type");

                this._entityName = entityName;

                base.Name = entityName;
            }
        }

        /// <summary>
        /// Gets or sets the (globally unique) identifier for the Entity. If a Name is also set 
        /// it will be ignored for the purpose of finding an existing entity.
        /// </summary>
        public override CMFIdentifierSimple<Guid> Id
        {
            get { return base.Id; }
            set
            {
                if (this.Id == value) return;

                var entityId = value as EntityId;
                if (entityId == null && value != null)
                    throw new ArgumentException("Entity Id value must be an EntityId-derived type");

                this._entityId = entityId;

                base.Id = entityId;
            }
        }


        /// <summary>
        /// Gets or sets the name of the entity (as the native EntityName type). If Id is also 
        /// set then the Id will be used as the primary identifier to query the storage device 
        /// with.
        /// </summary>
        public EntityName EntityName
        {
            get { return this._entityName; }
            set { this.Name = value; }
        }

        /// <summary>
        /// Gets or sets the (globally unique) identifier for the Entity (as the native 
        /// EntityId type). 
        /// <para>If an Entity Name is also set it will be ignored for the purpose of finding 
        /// an existing entity and this property will take precedence.</para>
        /// </summary>
        public EntityId EntityId
        {
            get { return this._entityId; }
            set { this.Id = value; }
        }

        /// <summary>
        /// Gets or sets the Class of entity to be instantiated. This is a required argument
        /// </summary>
        public Class Class { get; set; }

        /// <summary>
        /// Gets or sets the Scope Container for an Embedded entity
        /// </summary>
        public Entity EntityScopeContainer { get; set; }

        /// <summary>
        /// Gets or sets the Entity ID of the Domain that the entity will be 
        /// created in (for new entities). It is an optional argument. If not 
        /// provided then the entity will be created in the same domain as 
        /// the Class.
        /// <para>NOTE: If specifying a domain EID, it must be either: the 
        /// same as the class, or a sub-domain of the domain the class is 
        /// defined in.</para>
        /// </summary>
        public Guid DomainId
        {
            get
            {
                return (this._domainId != Guid.Empty || this.Class == null) ?
                    this._domainId :
                    this.Class.DomainId;
            }
            set { this._domainId = value; }
        }


        public override CMFObjectReadArgs GetReadArgs(CMFObject target)
        {
            // STEP 1: Abort if nothing to do
                if (this.State != ObjectInitState.Existing)
                    return null;

            // STEP 2: Determine which CMF class will be used (either use the class specified in 
            //         these args, or the one from the supplied target entity)
                Class cmfClass = this.Class;
                if (cmfClass == null)
                {
                    var targetNative = target as Entity;
                    if ((targetNative == null) || (targetNative.Class == null))
                        throw new InvalidOperationException("Cannot get read args for EntityInitArgs. Entity Init args have not been initialised with a class and it was not possible to infer a class from CMF object supplied to GetReadArgs()");

                    cmfClass = targetNative.Class;
                }

            return new EntityReadArgs(cmfClass, this.Detail, this.DetailSelection);
        }

        public override bool IsValid
        {
            get
            {
                if (!base.IsValid)
                    return false;

                return this.Class != null;
            }
        }



        #region ICopyable Implementation

        protected override CMFObjectInitArgs DoNewCopyInstance(Extensions.System.CopyDepth depth)
        {
            return new EntityInitArgs();
        }

        protected override void DoFillCopyInstance(CMFObjectInitArgs target, Extensions.System.CopyDepth depth)
        {
            // STEP 1: Call on base functionality
                base.DoFillCopyInstance(target, depth);

            // STEP 2: Get reference to native interface of target
                // An exception will be raised if supplied target is null or of wrong type
                var targetNative = GetFillCopyInstanceAs<EntityInitArgs>(target);

            // STEP 3: Copy Built-in Properties
                targetNative._domainId = this._domainId;
                targetNative._entityId = this._entityId;
                targetNative._entityName = this._entityName;
        }

        #endregion

        
    }
}
