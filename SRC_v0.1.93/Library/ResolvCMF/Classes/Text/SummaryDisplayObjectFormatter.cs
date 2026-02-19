using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Text
{
    public class SummaryDisplayObjectFormatter : CMFObjectFormatter
    {
        #region Single Instance

        private static SummaryDisplayObjectFormatter _instance;

        public static SummaryDisplayObjectFormatter Instance
        {
            get { return _instance ?? (_instance = new SummaryDisplayObjectFormatter()); }
        }

        #endregion Single Instance


        #region Constructors

        /// <summary>
        /// Private constructor. All accesses should be to ExpandedObjectFormatter.Instance
        /// </summary>
        protected SummaryDisplayObjectFormatter()
        {
        }

        #endregion Constructors


        #region Overrides of CMFObjectFormatter

        protected override Formatter DoGetFormatter(string format, object arg)
        {
            // This is the default formatter for all known types
            if (format != null && (format.ToUpperInvariant() != "DS" && format.ToUpperInvariant() != "G"))
                return null;

            if (arg is Entity)
                return new Formatter(FormatEntity);

            if (arg is IndeterminatePropertyValue)
                return new Formatter(FormatIndeterminatePropertyValue);

            if (arg is SimplePropertyValue)
                return new Formatter(FormatSimplePropertyValue);

            if (arg is CollectionPropertyValue)
                return new Formatter(FormatCollectionPropertyValue);

            if (arg is CMFObject)
                return new Formatter(FormatCMFObject);

            // Unsupported object type. Defer to parent (which will be the current culture)
            return null;
        }

        private void FormatEntity(StringBuilder result, string format, object arg, int recurseLevel, int recurseLevelMax, Dictionary<CMFIdentifier, CMFObject> objectsListed)
        {
            var argEntity = arg as Entity;
            if (argEntity == null)
                return;

            result.Append(argEntity.GetTitleOrName());
        }


        private void FormatIndeterminatePropertyValue(StringBuilder result, string format, object arg, int recurseLevel, int recurseLevelMax, Dictionary<CMFIdentifier, CMFObject> objectsListed)
        {
            var argValue = arg as IndeterminatePropertyValue;
            if (argValue == null)
                return;

            result.Append(argValue.Label);
        }


        private void FormatSimplePropertyValue(StringBuilder result, string format, object arg, int recurseLevel, int recurseLevelMax, Dictionary<CMFIdentifier, CMFObject> objectsListed)
        {
            var argValue = arg as SimplePropertyValue;
            if (argValue == null || argValue.Property == null || argValue.Property.ValueType == null)
                return;

            ValuePolicy valuePolicy;
            argValue.TryGetValuePolicy(out valuePolicy);

            result.Append(
                argValue.Property.ValueType.ValueToString(argValue.Value, valuePolicy)
            );
        }

        private void FormatCollectionPropertyValue(StringBuilder result, string format, object arg, int recurseLevel, int recurseLevelMax, Dictionary<CMFIdentifier, CMFObject> objectsListed)
        {
            // STEP 1: Check arguments
                var argValue = arg as CollectionPropertyValue;
                if (argValue == null || argValue.Property == null)
                    return;

                var itemValueType = argValue.Property.ValueType;
                if (itemValueType == null)
                {
                    result.Append("(ERROR: Collection Property not configured correctly with a Value Type for items)");
                    return;
                }

            // STEP 2: Iterate over collection, building a comma separated list of values
                bool isNotFirst = false;
                foreach (KeyValuePair<object, object> item in argValue)
                {
                    string key = (item.Key != null) ? item.Key.ToString() : null;

                    ValuePolicy valuePolicy;
                    argValue.TryGetItemValuePolicy(key, out valuePolicy);

                    if (isNotFirst)
                        result.Append(", ");
                    else
                        isNotFirst = true;

                    // Delegate to the itemValueType for string conversion
                    result.Append(itemValueType.ValueToString(item.Value, valuePolicy));
                }
        }

        private void FormatCMFObject(StringBuilder result, string format, object arg, int recurseLevel, int recurseLevelMax, Dictionary<CMFIdentifier, CMFObject> objectsListed)
        {
            var titledObject = arg as ITitledObject;
            if (titledObject != null)
            {
                result.Append(titledObject.Title);
                return;
            }

            // Call on default "ToString" representation of object
            result.Append(arg.ToString());
        }

        #endregion
    }
}
