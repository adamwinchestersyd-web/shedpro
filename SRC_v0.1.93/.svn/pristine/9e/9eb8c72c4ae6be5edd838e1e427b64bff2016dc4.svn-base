using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace ForeSite.CMF.Storage
{
    public static class FSStorageCompatibility
    {
        #region Factory / Initialiser Methods

        /// <summary>
        /// Initialises a new,unsaved SimplePropertySettings object
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="targetPropertyName"></param>
        /// <param name="targetClassName"></param>
        /// <param name="label"></param>
        /// <param name="description"></param>
        /// <param name="isUserEditable"></param>
        /// <param name="isUserVisible"></param>
        /// <param name="isReadOnly"></param>
        /// <param name="isGroupSettable"></param>
        /// <param name="isOptional"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        [Obsolete("This overload of InitNew is provided soley for compatibility with old code that used to instantiate PropertySettings directly. Calls to this method should be replaced with other overloads of this InitNew method, or (better) calls to the SimplePropertySettings constructor, followed by use of object initialisers.", false)]
        public static SimplePropertySettings InitNewSimplePropertySettings(Domain domain, string label, string description, bool isUserEditable, bool isUserVisible, bool isReadOnly, bool isGroupSettable, bool isOptional, SimplePropertyValue defaultValue)
        {
            // STEP 1: Instantiate new SimplePropertySettings
            var returnValue = new SimplePropertySettings(domain.Environment)
                                  {
                                      Domain = domain,
                                      InitialState = ObjectInitState.New,
                                      Title = label,
                                      Description = description,
                                      IsUserEditable = isUserEditable,
                                      IsUserVisible = isUserVisible,
                                      IsReadOnly = isReadOnly,
                                      IsGroupSettable = isGroupSettable,
                                      IsOptional = isOptional,
                                  };

            // RETURN: Initialised Object
            return returnValue;
        }


        /// <summary>
        /// Initialises a new/unsaved CollectionPropertySettings object
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="targetPropertyName"></param>
        /// <param name="targetClassName"></param>
        /// <param name="label"></param>
        /// <param name="description"></param>
        /// <param name="isUserEditable"></param>
        /// <param name="isUserVisible"></param>
        /// <param name="isReadOnly"></param>
        /// <param name="isGroupSettable"></param>
        /// <param name="isOptional"></param>
        /// <param name="defaultValue"></param>
        /// <returns></returns>
        [Obsolete("This overload of InitNew is provided soley for compatibility with old code that used to instantiate PropertySettings directly. Calls to this method should be replaced with other overloads of this InitNew method, or (better) calls to the SimplePropertySettings constructor, followed by use of object initialisers.", false)]
        public static CollectionPropertySettings InitNewCollectionPropertySettings(Domain domain, string label, string description, bool isUserEditable, bool isUserVisible, bool isReadOnly, bool isGroupSettable, bool isOptional, SimplePropertyValue defaultValue)
        {
            // STEP 1: Instantiate new SimplePropertySettings
            var returnValue = new CollectionPropertySettings(domain.Environment)
                                  {
                                      Domain = domain,
                                      InitialState = ObjectInitState.New,
                                      Title = label,
                                      Description = description,
                                      IsUserEditable = isUserEditable,
                                      IsUserVisible = isUserVisible,
                                      IsReadOnly = isReadOnly,
                                      IsGroupSettable = isGroupSettable,
                                      IsOptional = isOptional,
                                  };

            // RETURN: Initialised Object
            return returnValue;
        }


        // Deprecated method was used for initialising allowed values
        //public static SimplePropertySettings InitNewSimplePropertySettings(Domain domain, string targetPropertyName, string targetClassName, string label, string description, bool isUserEditable, bool isUserVisible, bool isReadOnly, bool isGroupSettable, bool isOptional, IEnumerable<Entity> allowedValues, IEnumerable<object> disallowedValues, PropertyDisplaySuggestion displaySuggestion, SimplePropertyValue defaultValue)

        #endregion
    }
}
