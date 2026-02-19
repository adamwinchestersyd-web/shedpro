using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace Resolv.CMF.Text
{
    public class ExpandedDisplayObjectFormatter : CMFObjectFormatter
    {
        #region Single Instance

        private static ExpandedDisplayObjectFormatter _instance;

        public static ExpandedDisplayObjectFormatter Instance
        {
            get { return _instance ?? (_instance = new ExpandedDisplayObjectFormatter()); }
        }

        #endregion Single Instance


        #region Constructors

        /// <summary>
        /// Private constructor. All accesses should be to ExpandedObjectFormatter.Instance
        /// </summary>
        protected ExpandedDisplayObjectFormatter()
        {
            this.Parent = SummaryDisplayObjectFormatter.Instance;
        }

        #endregion Constructors


        #region Overrides of CMFObjectFormatter

        protected override Formatter DoGetFormatter(string format, object arg)
        {
            if (format == null || format.ToUpperInvariant() != "DE")
                return null;

            //if (arg is Entity)
            //    return new Formatter(FormatEntity);

            //if (arg is IndeterminatePropertyValue)
            //    return new Formatter(FormatIndeterminatePropertyValue);

            //if (arg is SimplePropertyValue)
            //    return new Formatter(FormatSimplePropertyValue);

            if (arg is CollectionPropertyValue)
                return new Formatter(FormatCollectionPropertyValue);

            //if (arg is CMFObject)
            //    return new Formatter(FormatCMFObject);

            // Unsupported object type (defer to parent)
            return null;
        }

        //private void FormatEntity(StringBuilder result, string format, object arg, int recurseLevel, int recurseLevelMax, Dictionary<CMFIdentifier, CMFObject> objectsListed)
        //{
        //    var argEntity = arg as Entity;
        //    if (argEntity == null)
        //        return;

        //    result.Append(argEntity.GetTitleOrName());
        //}


        //private void FormatIndeterminatePropertyValue(StringBuilder result, string format, object arg, int recurseLevel, int recurseLevelMax, Dictionary<CMFIdentifier, CMFObject> objectsListed)
        //{
        //    var argValue = arg as IndeterminatePropertyValue;
        //    if (argValue == null)
        //        return;

        //    result.Append(argValue.Label);
        //}


        //private void FormatSimplePropertyValue(StringBuilder result, string format, object arg, int recurseLevel, int recurseLevelMax, Dictionary<CMFIdentifier, CMFObject> objectsListed)
        //{
        //    var argValue = arg as SimplePropertyValue;
        //    if (argValue == null || argValue.Property == null || argValue.Property.ValueType == null)
        //        return;

        //    ValuePolicy valuePolicy;
        //    argValue.TryGetValuePolicy(out valuePolicy);

        //    result.Append(
        //        argValue.Property.ValueType.ValueToString(argValue.Value, valuePolicy)
        //    );
        //}

        private void FormatCollectionPropertyValue(StringBuilder result, string format, object arg, int recurseLevel, int recurseLevelMax, Dictionary<CMFIdentifier, CMFObject> objectsListed)
        {
            var argValue = arg as CollectionPropertyValue;
            if (argValue == null || argValue.Property == null)
                return;

            var itemValueType = argValue.Property.ValueType;
            if (itemValueType == null)
            {
                result.Append("(ERROR: Collection Property not configured correctly with a Value Type for items)");
                return;
            }

            if (argValue.Count == 0)
                result.Append("No Items");
            else if (argValue.Count == 1)
                result.Append("1 Item:");
            else
            {
                result.Append(argValue.Count);
                result.Append(" Items:");
            }

            foreach (object key in argValue.Keys)
            {
                ValuePolicy valuePolicy;
                argValue.TryGetItemValuePolicy(key, out valuePolicy);

                result.AppendFormat(
                    this,
                    "\r\n{0})  {1}",
                    key,
                    itemValueType.ValueToString(argValue.GetValue(key), valuePolicy)
                    );
            }
        }

        //private void FormatCMFObject(StringBuilder result, string format, object arg, int recurseLevel, int recurseLevelMax, Dictionary<CMFIdentifier, CMFObject> objectsListed)
        //{
        //    var titledObject = arg as ITitledObject;
        //    if (titledObject != null)
        //    {
        //        result.Append(titledObject.Title);
        //        return;
        //    }

        //    // Call on default "ToString" representation of object
        //    result.Append(arg.ToString());
        //}

        #endregion
    }
}
