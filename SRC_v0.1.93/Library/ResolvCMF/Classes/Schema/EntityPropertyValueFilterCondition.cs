using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;

namespace Resolv.CMF.Schema
{

    public enum FilterTestType
    {
        [Description("Not Specified")]
        UNSPECIFIED = 0,

        [Description("Is")]
        Equals = 1,

        [Description("Is Greater than")]
        GreaterThan = 2,

        [Description("Is Greater than or Equal to")]
        GreaterThanOrEqual = 3,

        [Description("Is Less than")]
        LessThan = 4,

        [Description("Is Less than or Equal to")]
        LessThanOrEqual = 5,

        [Description("Begins with")]
        BeginsWith = 6,

        [Description("Contains")]
        Contains = 7,

        [Description("Ends with")]
        EndsWith = 8,
    }

    public static class FilterTestTypeExtensions
    {
        public static bool IsValidTestType(this FilterTestType testType)
        {
            switch (testType)
            {
                case FilterTestType.Equals:
                case FilterTestType.LessThan:
                case FilterTestType.LessThanOrEqual:
                case FilterTestType.GreaterThan:
                case FilterTestType.GreaterThanOrEqual:
                case FilterTestType.BeginsWith:
                case FilterTestType.Contains:
                case FilterTestType.EndsWith:
                    return true;

                default:
                    return false;
            }
        }
    }

    public class EntityPropertyValueFilterCondition : IEntityFilterExpression
    {
        public EntityPropertyValueFilterCondition()
        {
        }

        public EntityPropertyValueFilterCondition(Property property, PropertyValue value) 
            : this(property, FilterTestType.Equals, value)
        {
            
        }

        public EntityPropertyValueFilterCondition(Property property, FilterTestType testType, PropertyValue value)
        {
            this.Property = property;
            this.TestType = testType;
            this.Value = value;
        }

        private Property _property;
        public Property Property
        {
            get { return _property; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException("value", "A property must be selected for each filter condition");
                }

                _property = value;
            }
        }

        private bool TestIsNegated { get; set; }
        public FilterTestType TestType { get; set; }

        public PropertyValue Value { get; set; }

        #region Implementation of IEntityFilterExpression

        /// <summary>
        /// Returns the number of conditions in this expression
        /// </summary>
        public int SubExpressionsCount
        {
            get { return 0; }
        }

        /// <summary>
        /// Gets or sets the specified sub expression. Index is zero-based.
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public IEntityFilterExpression GetSubExpression(int index)
        {
            throw new IndexOutOfRangeException(String.Format("There are no sub-expressions in the filter condition {0}", this));
        }

        /// <summary>
        /// Returns TRUE if the specified entity matches the filter expression
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool Matches(Entity entity)
        {
            var property = this.Property;
            if (property == null)
                return true;

            if (this.TestType == FilterTestType.UNSPECIFIED)
                return true;

            if (entity == null)
                return false;

            // Delegate to property type implementation of test
            var entityPropertyValue = entity.GetPropertyValue(property);
            return this.Property.Type.TestPropertyValue(property, this.TestType, this.Value, entityPropertyValue);
        }


        public override string ToString()
        {
            var property = this.Property;
            if (property == null)
            {
                return "(Property not selected)";
            }

            var testType = this.TestType;
            if (testType == FilterTestType.UNSPECIFIED)
            {
                return "(Comparison not specified)";
            }

            var result = new StringBuilder();

            if (this.TestIsNegated)
            {
                result.Append("NOT (");
            }


            result.Append(property.Title);
            result.Append(" ");

            result.Append(testType.ToStringDescription());

            
            var value = this.Value;
            if (value != null)
            {
                result.Append("\"");
                result.Append(value.ToString());
                result.Append("\"");
            }
            else
            {
                result.Append("[Value not Specified]");
            }

            if (this.TestIsNegated)
            {
                result.Append(")");
            }

            return result.ToString();
        }

        #endregion
    }
}
