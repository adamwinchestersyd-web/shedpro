using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System
{
    public struct EnumValueInfo<TUnderlyingType>
    {
        /// <summary>
        /// Initialises a new EnumValueInfo object, populating the Description property from the 
        /// specified enum value's Description attribute if available
        /// </summary>
        /// <param name="value"></param>
        public EnumValueInfo(TUnderlyingType value) 
            : this()
        {
            // STEP 1: Get mapping dictionary
                var enumType = typeof (TUnderlyingType);
                var namesMap = EnumExtensions.GetEnumValuesDescriptions(enumType);

            // STEP 2: Prepare result Map
                string name = Enum.GetName(enumType, value);
                this.Value = (TUnderlyingType) value;
                this.Name = name;
                this.Description = namesMap[name];
        }

        /// <summary>
        /// Initialises a new EnumValueInfo object using explicit underlying value, internal 
        /// name and user-friendly description attributes.
        /// </summary>
        /// <param name="value"></param>
        /// <param name="name"></param>
        /// <param name="description"></param>
        public EnumValueInfo(TUnderlyingType value, string name, string description)
            : this()
        {
            this.Value = value;
            this.Name = name;
            this.Description = description;
        }

        public TUnderlyingType Value { get; private set; }

        public string Name { get; private set; }

        public string Description { get; private set; }

    }

    public static class EnumExtensions
    {
        private static Dictionary<Type, Dictionary<string, string>> _enumDescriptionsDictionary;


        private const char C_ENUM_SEPERATOR_CHARACTER = ',';

        internal static Dictionary<string,string> GetEnumValuesDescriptions(Type enumType)
        {
            Dictionary<string, string> result;

            // STEP 1: Initialise global dictionary if needed
                if (_enumDescriptionsDictionary == null)
                {
                    _enumDescriptionsDictionary = new Dictionary<Type, Dictionary<string, string>>();
                }

            // STEP 2: Determine whether the enum has been mapped
                if (_enumDescriptionsDictionary.TryGetValue(enumType, out result))
                {
                    return result;
                }

            // STEP 3: Map all enum values to descriptions, using reflection
                result = new Dictionary<string, string>();
                var descriptionAttrubuteType = typeof (DescriptionAttribute);
                foreach (string name in Enum.GetNames(enumType))
                {
                    var fieldInfo = enumType.GetField(name);
                    var attributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(descriptionAttrubuteType, false);

                    string description = (attributes.Length > 0)
                        ? attributes[0].Description
                        : name;

                    result.Add(name, description);
                }
                _enumDescriptionsDictionary.Add(enumType, result);

            // RETURN: mapping of all enum values and their values
            return result;
        }

        /// <summary>
        /// Returns a list of enum values (in the order they are defined) along 
        /// with descriptions suitable for displaying in the UI.
        /// </summary>
        /// <param name="enumType"></param>
        /// <returns></returns>
        public static EnumValueInfo<TUnderlyingType>[] GetEnumValueDescriptions<TUnderlyingType>(Type enumType)
        {
            // STEP 1: Get mapping dictionary
                var namesMap = GetEnumValuesDescriptions(enumType);

            // STEP 2: Initialise result
                var values = Enum.GetValues(enumType);
                var result = new EnumValueInfo<TUnderlyingType>[values.Length];

            // STEP 3: Prepare result Map
                int idx = 0;
                foreach (object value in values)
                {
                    string name = Enum.GetName(enumType, value);
                    result[idx] = new EnumValueInfo<TUnderlyingType>((TUnderlyingType)value, name, namesMap[name]);
                    idx++;
                }

            // RETURN: Map of values to names to descriptions
            return result;
        }


        public static string GetEnumValueDescriptionFromName(Type enumType, string valueName, bool ignoreUnknownNames = true)
        {
            // STEP 1: Get mapping dictionary
                var namesMap = GetEnumValuesDescriptions(enumType);

            // STEP 2: Attempt to match name
                string result;
                if (namesMap.TryGetValue(valueName, out result))
                    return result;

            // STEP 3: The name wasn't found! Something very odd has happened.
                if (ignoreUnknownNames)
                    return valueName;

            throw new InvalidOperationException(String.Format("Unknown enum value name {0} for enum {1}", valueName, enumType.Name));
        }



        public static string ToStringDescription(this Enum value, string delimeter = ", ")
        {
            // STEP 1: Ensure all enum values are mapped to their descriptions
                var namesMap = GetEnumValuesDescriptions(value.GetType());

            // STEP 2: Split comma delimited values (from flags enum) into separate values
                var names = value.ToString().Split(C_ENUM_SEPERATOR_CHARACTER);
                var result = new StringBuilder();
                foreach (string name in names)
                {
                    if (result.Length > 0)
                        result.Append(delimeter);

                    result.Append(namesMap[name.Trim()]);
                }
            
            // RETURN: Delimited list of descriptions
            return result.ToString();
        }


    }
}
