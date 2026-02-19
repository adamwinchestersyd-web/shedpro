using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema.ValueTypes;

namespace Resolv.CMF.Schema.RSCMFV1
{
    /// <summary>
    /// Static "collection" of ValueType objects, which define behaviour for certain value (data) types
    /// </summary>
    public static class ValueTypes
    {
        #region Basic Value Types

        /// <summary>
        /// String Value Type
        /// </summary>
        public static StringValueType String
        {
            get { return Resolv.CMF.Schema.ValueTypes.StringValueType.Instance; }
        }


        /// <summary>
        /// Boolean (yes/no) Value Type
        /// </summary>
        public static BooleanValueType Boolean
        {
            get { return Resolv.CMF.Schema.ValueTypes.BooleanValueType.Instance; }
        }


        /// <summary>
        /// Integer number
        /// </summary>
        public static IntegerValueType Integer
        {
            get { return Resolv.CMF.Schema.ValueTypes.IntegerValueType.Instance; }
        }


        /// <summary>
        /// A floating point value
        /// </summary>
        public static FloatValueType Float
        {
            get { return Resolv.CMF.Schema.ValueTypes.FloatValueType.Instance; }
        }


        /// <summary>
        /// A named numeric value representing one of a number of fixed choices
        /// </summary>
        public static EnumValueType Enum
        {
            get { return Resolv.CMF.Schema.ValueTypes.EnumValueType.Instance; }
        }

        #endregion // Basic Value Types


        #region Custom Value Types

        /// <summary>
        /// A numeric range value, containing lower and upper bounds as well as a 
        /// comparisson operator for each bound. With a numeric range it is possible 
        /// to express ranges such as: &gt; 1 &amp;&amp; &lt; 100 or 
        /// &gt;= 10 &amp;&amp; &lt; 100 etc
        /// </summary>
        public static NumericRangeValueType NumericRange
        {
            get { return Resolv.CMF.Schema.ValueTypes.NumericRangeValueType.Instance; }
        }

        #endregion // Custom Value Types



        #region Entity Value Types

        /// <summary>
        /// Entity link forming a back-pointer to a parent entity (which in turn links to the 
        /// source entity somehow in a circular relationship)
        /// </summary>
        public static EntityBackpointerValueType EntityBackpointer
        {
            get { return Resolv.CMF.Schema.ValueTypes.EntityBackpointerValueType.Instance; }
        }


        /// <summary>
        /// Entity link to a child of the source entity.
        /// </summary>
        public static EntityChildValueType EntityChild
        {
            get { return Resolv.CMF.Schema.ValueTypes.EntityChildValueType.Instance; }
        }



        /// <summary>
        /// Entity link to a peer entity that depends on the source entity in some way
        /// </summary>
        public static EntityDependentLinkValueType EntityDependentLink
        {
            get { return Resolv.CMF.Schema.ValueTypes.EntityDependentLinkValueType.Instance; }
        }


        /// <summary>
        /// Entity link to a peer entity (not a child, or a backpointer)
        /// </summary>
        public static EntityLinkValueType EntityLink
        {
            get { return Resolv.CMF.Schema.ValueTypes.EntityLinkValueType.Instance; }
        }

        #endregion // Entity Value Types

    }
}
