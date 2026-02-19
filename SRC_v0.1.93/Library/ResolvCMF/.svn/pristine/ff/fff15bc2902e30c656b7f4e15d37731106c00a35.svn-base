using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Text
{
    public abstract class CMFObjectFormatter : IFormatProvider, ICustomFormatter
    {
        protected delegate void Formatter(StringBuilder result, string format, object arg, int recurseLevel, int recurseLevelMax, Dictionary<CMFIdentifier, CMFObject> objectsListed);


        private CMFObjectFormatter _parentCMFObjectFormatter;
        private IFormatProvider _parent;

        /// <summary>
        /// Allows a CMFObjectFormatter to extend an existing CMFObjectFormatter 
        /// by referencing that formatter as a parent. Any objects or formats 
        /// not handled by this formatter will be delegated to the parent.
        /// </summary>
        public IFormatProvider Parent
        {
            get { return _parent; }
            set
            {
                _parent = value;
                _parentCMFObjectFormatter = value as CMFObjectFormatter;
            }
        }

        #region Implementation of IFormatProvider

        public object GetFormat(Type formatType)
        {
            if (formatType == typeof(ICustomFormatter))
                return this;

            return null;
        }

        #endregion

        #region Implementation of ICustomFormatter

        public string Format(string format, object arg, IFormatProvider formatProvider)
        {
            return Format(format, arg, 0, 64);
        }

        #endregion


        public string Format(string format, object arg, int recurseLevel, int recurseLevelMax)
        {
            // STEP 1: Initialise additional arguments for formatting
                // Dictionary of previously visited objects
                Dictionary<CMFIdentifier, CMFObject> objectsListed = new Dictionary<CMFIdentifier, CMFObject>();

                // Result StringBuilder
                StringBuilder result = new StringBuilder();

            // STEP 2: Perform formatting
                Format(result, format, arg, recurseLevel, recurseLevelMax, objectsListed);

            // RETURN: Result of formatting
            return result.ToString();
        }


        protected void Format(StringBuilder result, string format, object arg, int recurseLevel, int recurseLevelMax, Dictionary<CMFIdentifier, CMFObject> objectsListed)
        {
            // STEP 1: If we have reached the maximum recurse level then recurse no further
                recurseLevel++;
                if (recurseLevel >= recurseLevelMax)
                {
                    result.Append(String.Format("(Recursion Limited to {0} Levels)", recurseLevelMax));
                    return;
                }

            // STEP 2: Determine whether the "arg" object is one we know how to 
            //         format. If not, attempt to hand off to the "parent".
                var formatter = DoGetFormatter(format, arg);

            // STEP 3: If the "arg" object or the format are not ones that this 
            //         CustomFormatter recognises, then delegate to the parent 
            //         Formatter Source, or to the arg object's default 
            //         ToString() implementation
                if (formatter == null)
                {
                    if (_parentCMFObjectFormatter != null)
                    {
                        _parentCMFObjectFormatter.Format(result, format, arg, recurseLevel, recurseLevelMax, objectsListed);
                    }
                    else
                    {
                        string compositeFormat = (!String.IsNullOrEmpty(format))
                                                     ? String.Concat("{0:", format, "}")
                                                     : "{0}";
                        if (_parent != null)
                        {
                            result.Append(string.Format(this._parent, compositeFormat, arg));
                        }
                        else if (arg != null) 
                        {
                            result.Append(string.Format(CultureInfo.CurrentCulture, compositeFormat, arg));
                        }
                    }

                    return;
                }

            // STEP 4: FLAG that the arg object has been listed
                var argCMFObject = arg as CMFObject;
                if (argCMFObject != null)
                {
                    // Check for infinite recursion
                    if (objectsListed.ContainsKey(argCMFObject.Identifier))
                        return;     // INFINITE RECURSION (recursing to an object previously included in the working output). Exit!

                    objectsListed.Add(argCMFObject.Identifier, argCMFObject);
                }

            // STEP 5: Perform formatting
                formatter(result, format, arg, recurseLevel, recurseLevelMax, objectsListed);
        }


        /// <summary>
        /// Implementors must implement this method, to return a delegate referencing the appropriate FormatImplementation method 
        /// </summary>
        /// <param name="format"></param>
        /// <param name="arg"></param>
        /// <returns></returns>
        protected abstract Formatter DoGetFormatter(string format, object arg);

    }
}
