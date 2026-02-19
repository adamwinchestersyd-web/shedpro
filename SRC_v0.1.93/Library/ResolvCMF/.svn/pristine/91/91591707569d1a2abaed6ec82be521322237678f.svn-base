using System;
using System.Collections.Generic;
using System.Linq;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class EntityValuePolicy : ValuePolicy, IValueOptionsList
    {
        #region Instance Members

        private Dictionary<string, Class> _allowedClassNames;
        private Dictionary<Guid, Entity> _allowedEntities;

        private bool? _isLimitedToValueList;

        public EntityValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
            : base(targetProperty, targetFieldKey, targetEntities)
        {
            this.IsNullable = true;
        }


        private void InvalidateAllowedValuesCache()
        {
            _isLimitedToValueList = null;
        }


        /// <summary>
        /// Specifies a (CMF) property to be displayed as the string representation of the 
        /// referenced entity. This only has an effect if the default String conversion is 
        /// left in place (i.e. TextLabelFormatter and TextLabelFormatString are not set).
        /// 
        /// If this is left null or zero length then the default entity "ToString" conversion 
        /// (for display) will be used: i.e. Entity Title used if available, falling back 
        /// to entity name or id.
        /// </summary>
        public string TextLabelPropertyName { get; set; }



        public IList<Class> AllowedClasses
        {
            get
            {
                return (_allowedClassNames != null) 
                    ? _allowedClassNames.Values.ToArray() 
                    : new Class[0]; 
            }
        }

        public IList<string> AllowedClassNames
        {
            get
            {
                return (_allowedClassNames != null) 
                    ? _allowedClassNames.Keys.ToArray() 
                    : new string[0];
            }
            set
            {
                _allowedClassNames = new Dictionary<string, Class>();

                Domain domain = this.TargetProperty.Domain;

                foreach (string name in value)
                {
                    if (String.IsNullOrEmpty(name))
                        continue;

                    Class classInstance;
                    if (this.Environment.Classes.TryGetItem(domain.Id, name, out classInstance))
                    {
                        _allowedClassNames.Add(name, classInstance);    
                    }
                }

                InvalidateAllowedValuesCache();
            }
        }

        public void AddAllowedClassName(string item)
        {
            if (string.IsNullOrEmpty(item))
                return;

            if (_allowedClassNames == null)
                _allowedClassNames = new Dictionary<string, Class>();

            Domain domain = this.TargetProperty.Domain;
            Class classInstance;
            if (this.Environment.Classes.TryGetItem(domain.Id, item, out classInstance))
            {
                _allowedClassNames.Add(item, classInstance);
            }
            
            InvalidateAllowedValuesCache();
        }
        public void RemoveAllowedClassName(string item)
        {
            if (_allowedClassNames == null)
                return;

            if (string.IsNullOrEmpty(item))
                return;

            _allowedClassNames.Remove(item);

            InvalidateAllowedValuesCache();
        }


        public IList<Entity> AllowedEntities
        {
            get
            {
                return _allowedEntities != null ? _allowedEntities.Values.ToArray() : new Entity[0];
            }
            set
            {
                _allowedEntities = new Dictionary<Guid, Entity>();
                foreach (Entity item in value)
                {
                    if (item == null)
                        continue;

                    _allowedEntities.Add(item.Id, item);
                }

                InvalidateAllowedValuesCache();
            }
        }

        public bool AllowedEntityContains(Entity entity)
        {
            return (_allowedEntities != null) && _allowedEntities.ContainsKey(entity.Id);
        }

        public void AddAllowedEntity(Entity item)
        {
            if (_allowedEntities == null)
                _allowedEntities = new Dictionary<Guid, Entity>();

            if (item == null)
                return;

            _allowedEntities.Add(item.Id, item);

            InvalidateAllowedValuesCache();
        }
        public void RemoveAllowedEntity(Entity item)
        {
            if (item == null)
                return;

            if (_allowedEntities == null)
                return;

            _allowedEntities.Remove(item.Id);

            InvalidateAllowedValuesCache();
        }


        public override bool IsValueValid(PropertyValue propertyValue, object value, ref MessageCollection messages)
        {
            // STEP 1: Check arguments
                var environment = propertyValue.Entity != null ? propertyValue.Entity.Environment : null;
                if (environment == null)
                {
                    MessageCollection.Append(ref messages, MessageType.ValidationError, "Internal Error: Property Value not correctly initialised (no Entity and/or Environment reference). Cannot validate value", null, "INTERNALERROR");
                    return false;
                }


            // STEP 2: Ensure Required Value is not Null
                var valueNative = value as Entity;
                if (valueNative == null)
                {
                    if (!this.IsNullable)
                    {
                        // Value cannot be null. INVALID
                        MessageCollection.Append(ref messages, MessageType.ValidationError, "You must provide a value for this field. It cannot contain an empty (null) value.", null, "NULLVALUE");
                        return false;                    
                    }

                    return true;
                }

            // STEP 3: Check Class Constraint
                if ((_allowedClassNames != null) && (_allowedClassNames.Count > 0))
                {
                    // Value is limited by class
                    if (valueNative.Class == null)
                    {
                        // Value has no class (not initialised). INVALID
                        MessageCollection.Append(ref messages, MessageType.ValidationError, String.Format("Invalid selection. \"{0}\" is not yet initialised with a Class definition.", valueNative), null, "OUTOFRANGE");
                        return false;
                    }

                    bool classIsValid = valueNative.Class.GetBaseClasses(true).Any(
                        classItem => this.AllowedClassNames.Contains(classItem.Name)
                    );
                
                    if (!classIsValid)
                    {
                        // Value has no class (not initialised). INVALID
                        MessageCollection.Append(ref messages, MessageType.ValidationError, String.Format("Invalid selection. This property does not accept \"{0}\" values.", valueNative.Class.Title), null, "TYPEMISMATCH");
                        return false;                    
                    }
                }

            // STEP 4: Check Value Constraint
                if ((_allowedEntities != null) && (_allowedEntities.Count > 0))
                {
                    // Value is limited by ... errr ... value
                    bool valueIsValid = this.AllowedEntities.Any(
                        valueItem => ((valueItem != null) && (valueItem.Equals(valueNative)))
                    );
                    if (!valueIsValid)
                    {
                        // Value is not valid
                        MessageCollection.Append(ref messages, MessageType.ValidationError, String.Format("\"{0}\" is not a valid selection.", valueNative.GetTitleOrName()), null, "OUTOFRANGE");
                        return false;
                    }
                }

            // RETURN: VALID!
            return true;
        }

        protected override void DoFillIntersectInstance(ValuePolicy target, ValuePolicy policy)
        {
            // STEP 1: Call on base functionality
                base.DoFillIntersectInstance(target, policy);

            // STEP 2: Get other policy as native policy 
                var policyNative = (EntityValuePolicy)policy;

            // STEP 3: Instantiate new policy for result
                var targetNative = Converters.CastTo<EntityValuePolicy>(target);

            // STEP 4: Interset Policies
                // 4a) Intersect allowed values
                    if (this._allowedEntities != null && policyNative._allowedEntities != null)
                        targetNative.AllowedEntities = new List<Entity>(this.AllowedEntities.Intersect(policyNative.AllowedEntities));
                    else if (this._allowedEntities != null)
                        targetNative._allowedEntities = new Dictionary<Guid, Entity>(this._allowedEntities);
                    else if (policyNative._allowedEntities != null)
                        targetNative._allowedEntities = new Dictionary<Guid, Entity>(policyNative._allowedEntities);

                // 4b) Intersect allowed class names
                    if (this._allowedClassNames != null && policyNative._allowedClassNames != null)
                        targetNative.AllowedClassNames = new List<string>(this.AllowedClassNames.Intersect(policyNative.AllowedClassNames));
                    else if (this._allowedClassNames != null)
                        targetNative._allowedClassNames = new Dictionary<string, Class>(this._allowedClassNames);
                    else if (policyNative._allowedClassNames != null)
                        targetNative._allowedClassNames = new Dictionary<string, Class>(policyNative._allowedClassNames);

        }


        #region CopyableObject Implementation

        protected override ValuePolicy DoNewCopyInstance(CopyDepth depth)
        {
            return new EntityValuePolicy(this.TargetProperty, this.TargetFieldKey, this.TargetEntities);
        }

        protected override void DoFillCopyInstance(ValuePolicy target, CopyDepth depth)
        {
            // STEP 1: Delegate to base functionality
                base.DoFillCopyInstance(target, depth);

            // STEP 2: Get native interface
                var targetNative = Converters.CastTo<EntityValuePolicy>(target);

            // STEP 3: Copy implementation-specific properties
                targetNative.AllowedEntities = this.AllowedEntities;
                targetNative.AllowedClassNames = this.AllowedClassNames;
        }


        #endregion CopyableObject Implementation



        #region Equality Testing

        protected override bool DoGetContentsAreEqual(ValuePolicy policy)
        {
            var policyNative = (EntityValuePolicy)policy;       // Caller has already ensured other policy is not null and of correct type

            // STEP 1: Test contents of allowed class names
                if (!this.AllowedClassNames.SequenceEqual(policyNative.AllowedClassNames))
                    return false;

            // STEP 2: Test contents of Allowed Entities collection
                return (this.AllowedEntities.SequenceEqual(policyNative.AllowedEntities, EntityIdEqualityComparer.Instance));
        }

        #endregion



        #region IValueOptionsList Implementation

        public int ValueOptionsCount
        {
            get { return this.AllowedEntities.Count; }
        }

        public IList<INamedValue> ValueOptions
        {
            get {
                var source = this.AllowedEntities;
                var result = new INamedValue[source.Count];

                for (int i = 0; i < result.Length; i++)
                {
                    result[i] = source[i].ToNamedValue<Entity>();
                }

                return result;
            }
        }

        public bool IsLimitedToList
        {
            get
            {
                // Return cached result if available
                if (_isLimitedToValueList.HasValue)
                    return _isLimitedToValueList.Value;

                // Check each allowed range, looking for valid values
                _isLimitedToValueList = (this._allowedEntities != null) && (this._allowedEntities.Count > 0);

                // There are either no allowed ranges, or all allowed "ranges" are single 
                // values (not ranges), comprising a fixed value list.
                return _isLimitedToValueList.Value;
            }
        }

        #endregion // IValueOptionsList Implementation

        #endregion // Instance Members

        #region Static Factory Methods

        public static EntityValuePolicy FromEntityList(IList<Entity> allowedEntities, Property targetProperty, EntitySelection targetEntities, string targetFieldKey = null)
        {
            return new EntityValuePolicy(targetProperty, targetFieldKey, targetEntities)
                             {
                                 AllowedEntities = (allowedEntities.IsReadOnly)
                                                       ? allowedEntities
                                                       : allowedEntities.ToArray()
                             };
        }

        #endregion // Static Factory Methods
    }
}
