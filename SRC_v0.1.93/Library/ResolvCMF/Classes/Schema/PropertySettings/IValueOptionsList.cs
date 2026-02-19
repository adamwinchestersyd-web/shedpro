using System.Collections.Generic;
using Resolv.CMF.Schema.DataTypes;

namespace Resolv.CMF.Schema
{
    /// <summary>
    /// Provides access to a list of possible values - suitable for displaying 
    /// in a user interface control such as a set of radio buttons / check boxes / combo 
    /// box / select list etc.
    /// </summary>
    public interface IValueOptionsList
    {
        int ValueOptionsCount { get; }


        /// <summary>
        /// List of values and corresponding textual Labels
        /// </summary>
        IList<INamedValue> ValueOptions { get; }

        /// <summary>
        /// Gets a value that indicates whether values not in the values list may be 
        /// entered for the property. This can be used by user-interface controls to 
        /// determine whether to allow free text input by users. 
        /// 
        /// TRUE indicates that the values in the list are the only allowable values. 
        /// 
        /// FALSE indicates that the values in the list are "suggestions" only.
        /// </summary>
        bool IsLimitedToList { get; }
    }
}
