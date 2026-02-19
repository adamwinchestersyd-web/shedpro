using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{
    public class CollectionPropertyValuePolicy : PropertyValuePolicy
    {
        public CollectionPropertyValuePolicy(Property targetProperty, EntitySelection targetEntities)
            : base(targetProperty, targetEntities)
        {

        }

        private ValuePolicy _valuePolicyDefault;
        private Dictionary<string, ValuePolicy> _valuePolicyPerItem;


        /// <summary>
        /// Specifies the minimum number of values that are required. Must be 0 or more. A property 
        /// with a MinimumValues setting of 0 is an optional property.
        /// </summary>
        public Int32 MinimumItems
        {
            get; 
            set; 
        }


        /// <summary>
        /// Specifies the maximum number of values that are required. Can be set to -1 to represent 
        /// an unlimited number of values.
        /// </summary>
        public Int32 MaximumItems
        {
            get;
            set;
        }




        protected override bool DoTryGetDefaultValuePolicy(out ValuePolicy policy, bool raiseExceptions)
        {
            policy = this._valuePolicyDefault;
            return (policy != null);
        }

        protected override bool DoTryGetValuePolicy(string targetFieldKey, out ValuePolicy policy, bool raiseExceptions)
        {
            if ((_valuePolicyPerItem != null) && _valuePolicyPerItem.TryGetValue(targetFieldKey, out policy))
            {
                return true;
            }

            if (raiseExceptions)
            {
                throw new ArgumentOutOfRangeException("targetFieldKey", String.Format("There is no ValuePolicy defined for an item in the collection with key \"{0}\"", targetFieldKey));
            }

            policy = null;
            return false;
        }

        /// <summary>
        /// Sets a value policy for the item at the specified index/key in the collection. To set 
        /// a default policy, which will be returned for any key not in the "by key" ValuePolicy 
        /// collection, pass a null key. To clear a value policy for a specific field, pass a null policy.
        /// </summary>
        /// <param name="policy"></param>
        /// <param name="targetFieldKey"></param>
        public override void SetValuePolicy(ValuePolicy policy, string targetFieldKey = null)
        {
            if (String.IsNullOrEmpty(targetFieldKey))
            {
                // Set default value policy
                _valuePolicyDefault = policy;
            }
            else if (policy != null)
            {
                // Add or replace per-item policy
                if (_valuePolicyPerItem == null)
                {
                    _valuePolicyPerItem = new Dictionary<string, ValuePolicy>();
                }

                _valuePolicyPerItem[targetFieldKey] = policy;
            }
            else if (_valuePolicyPerItem != null) 
            {
                // Remove per-item policy
                _valuePolicyPerItem.Remove(targetFieldKey);
            }
        }


        public override IList<string> GetValuePolicyFieldKeys()
        {
            // OPTION 1: Return single "default" key
                if (_valuePolicyPerItem == null)
                {
                    return (this._valuePolicyDefault != null)
                               ? new string[] {null}
                               : new string[0];
                }

            // OPTION 2: Return per-item keys, and optionally
                int offset = (this._valuePolicyDefault != null) ? 1 : 0;

                var result = new string[_valuePolicyPerItem.Count + offset];
                int idx = offset;

                foreach (var key in _valuePolicyPerItem.Keys)
                {
                    result[idx] = key;
                    idx++;
                }

                return result;
        }



        #region PropertyValuePolicy Implementation

        public override bool IsValueValid(PropertyValue value, ref MessageCollection messages)
        {
            // STEP 1: Ensure PropertyValue is of the expected type
                var valueNative = value as CollectionPropertyValue;
                if (valueNative == null)
                {
                    MessageCollection.Append(ref messages, MessageType.ValidationError, "Property value is of the wrong type. This is likely due to a misconfiguration in the software.", "", "Error.TypeMismatch");
                    return false;
                }

            // STEP 2: Check property value against parameters in this policy
                var result = true;

                // 2a) Check number of items doesn't exceed maximum
                    if (this.MaximumItems > -1 && valueNative.Count > this.MaximumItems)
                    {
                        MessageCollection.Append(ref messages, MessageType.ValidationError, String.Format("Too many values selected. The maximum number of items is {0}", this.MaximumItems), "", "Validation.Collection.MaxItemsExceeded");
                        result = false;
                    }

                // 2b) Check number of items doesn't fall below minimum
                    if (valueNative.Count < this.MinimumItems)
                    {
                        MessageCollection.Append(ref messages, MessageType.ValidationError, String.Format("You must select at least {0} item(s)", this.MinimumItems), "", "Validation.Collection.MinItemsExceeded");
                        result = false;
                    }

            // STEP 3: Check individual values
                foreach (KeyValuePair<object,object> item in valueNative)
                {
                    var key = item.Key.ToString();
                    var itemValuePolicy = this.GetValuePolicy(key);
                    // TODO: Add some processing for messages relating to collection items and tag them with item number

                    if (!itemValuePolicy.IsValueValid(value, item.Value, ref messages))
                    {
                        result = false;
                    }
                }

            // RETURN: Result of tests
            return result;
        }

        public override bool Equals(PropertyValuePolicy policy)
        {
            return Equals(policy as CollectionPropertyValuePolicy);
        }

        public virtual bool Equals(CollectionPropertyValuePolicy policy)
        {
            // STEP 1: Determine if core elements of property value policy pass equality test
                if (!base.Equals((PropertyValuePolicy)policy))
                    return false;

            // STEP 2: Determine if SimpleValuePolicy-specific items pass 
            //         equality test
                if (policy.MinimumItems != this.MinimumItems)
                    return false;

                if (policy.MaximumItems != this.MaximumItems)
                    return false;

                if (!Equals(policy._valuePolicyDefault, this._valuePolicyDefault))
                    return false;

                if (
                    !(policy._valuePolicyPerItem == null && this._valuePolicyPerItem == null)
                    && (policy._valuePolicyPerItem == null || this._valuePolicyPerItem == null)
                   )
                    return false;

            // RETURN: TRUE to indicate equality - as we have not failed any tests
            return true;
        }




        protected override void DoFillIntersectInstance(PropertyValuePolicy target, PropertyValuePolicy policy)
        {
            // STEP 1: Convert Input (the Intersect method, which calls this method, will have 
            //         already ensured that policy can be cast to this type)
                var policyNative = (CollectionPropertyValuePolicy)policy;

            // STEP 2: Initialise Result
                var result = Converters.CastTo<CollectionPropertyValuePolicy>(target);      // Guaranteed not-null. Exception will be thrown if target is not the correct type

            // STEP 3: Intersect properties

                // 3a) MinimumValues: Intersection of minimum number of items allowed
                    result.MinimumItems = Math.Max(this.MinimumItems, policyNative.MinimumItems);

                // 3b) MaximumValues: Intersection of maximum number of items allowed. If one 
                //     policy has limited numbers then this will take precedence over "limitless" 
                //     option
                    if (policyNative.MaximumItems == -1 && this.MaximumItems == -1)
                    {
                        result.MaximumItems = -1;
                    } 
                    else if ((policyNative.MaximumItems == -1) || (this.MaximumItems == -1))
                    {
                        result.MaximumItems = (policyNative.MaximumItems == -1)
                                                   ? this.MaximumItems
                                                   : policyNative.MaximumItems;
                    } else
                    {
                        result.MaximumItems = Math.Min(policyNative.MaximumItems, this.MaximumItems);
                    }

                // 3c) ValuePolicies
                    result._valuePolicyDefault = ValuePolicy.Intersect(policyNative._valuePolicyDefault, this._valuePolicyDefault);

                    if (this._valuePolicyPerItem != null && policyNative._valuePolicyPerItem != null)
                    {
                        foreach (KeyValuePair<string, ValuePolicy> item in this._valuePolicyPerItem)
                        {
                            ValuePolicy policyValuePolicy;
                            if (policyNative._valuePolicyPerItem.TryGetValue(item.Key, out policyValuePolicy))
                                result.SetValuePolicy(ValuePolicy.Intersect(policyValuePolicy, item.Value), item.Key);
                        }
                    } 
                    else
                    {
                        result._valuePolicyPerItem = CopyableObject.CopyDictionaryValues(this._valuePolicyPerItem ?? policyNative._valuePolicyPerItem);
                    }
        }


        #endregion // PropertyValuePolicy Implementation


        #region CopyableObject Implementation

        protected override PropertyValuePolicy DoNewCopyInstance(CopyDepth depth)
        {
            // TODO: Implement recursive copying of targetentities collection
            return new CollectionPropertyValuePolicy(this.TargetProperty, this.TargetEntities);
        }

        protected override void DoFillCopyInstance(PropertyValuePolicy target, CopyDepth depth)
        {
            var targetNative = Converters.CastTo<CollectionPropertyValuePolicy>(target);

            targetNative._valuePolicyDefault = CopyableObject.Copy(this._valuePolicyDefault);
            targetNative._valuePolicyPerItem = CopyableObject.CopyDictionaryValues(this._valuePolicyPerItem);

            targetNative.MinimumItems = this.MinimumItems;
            targetNative.MaximumItems = this.MaximumItems;
        }

        #endregion // CopyableObject Implementation


    }
}
