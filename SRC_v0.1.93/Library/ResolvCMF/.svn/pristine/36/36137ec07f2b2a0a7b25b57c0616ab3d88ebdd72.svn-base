using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema.ValueTypes
{
    /// <summary>
    /// A named numeric value representing one of a number of fixed choices
    /// </summary>
    public class EnumValueType : IntegerValueType
    {
        #region Singleton code

        public new static readonly EnumValueType Instance;

        /// <summary>
        /// Static constructor instantiates singleton
        /// </summary>
        static EnumValueType()
        {
            Instance = new EnumValueType();
        }

        /// <summary>
        /// Private constructor ensures that this class cannot be instantiated
        /// </summary>
        private EnumValueType()
        {
        }

        #endregion


        public override int Id
        {
            get { return 35; }
        }

        public override string Title
        {
            get { return "Enum"; }
        }
        public override string Name
        {
            get { return "enum"; }
        }

        public override Type CLRType
        {
            get { return typeof(Enum); }
        }


        protected override string DoValueToString(object input, ValuePolicy policy)
        {
            double dblData = 0;

            if (input == null)
            {
                return null;
            }

            EnumValuePolicy policyNative = policy as EnumValuePolicy;
            if (policyNative != null)
            {
                int value;
                if (Converters.TryToInt32(input, out value))
                {
                    NamedValue<int> enumValue;
                    if (policyNative.TryGetValue(value, out enumValue) && !String.IsNullOrEmpty(enumValue.Label))
                    {
                        return enumValue.Label;
                    }

                    if (input is Enum)
                    {
                        return String.Concat(input.ToString(), " (Unsupported Value)");
                    }
                }
            }


            if (input is Enum)
            {
                return input.ToString();
            }
            
            if (input is int)
            {
                int data = (int)input;
                return data.ToString();
            }
            
            if (double.TryParse(input.ToString(), out dblData))
            {
                return Math.Truncate(dblData).ToString();
            }
            
            throw new ArgumentException("Value is of wrong type. Must be numeric (integer) or Enum value");
        }

        protected override ValuePolicy DoGetDefaultValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new EnumValuePolicy(targetProperty, targetFieldKey, targetEntities)
            {
                IsNullable = false,
                DefaultValue = 0
            };
        }

        public override void OnGetValue(Entities.Entity entity, Property property, object fieldKey, ref object value)
        {
            if (value != null)
            {
                value = (int)value;    
            }
        }

    }
}
