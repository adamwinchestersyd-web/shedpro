using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Schema.DataTypes
{
    /// <summary>
    /// Represents a value that has an associated label and (optionally) description. Such 
    /// values can be used with user interface controls such as combo-boxes and radio-button 
    /// groups to show friendly labels in place of underlying values.
    /// </summary>
    public interface INamedValue
    {
        string Label { get; set; }
        string Description { get; set; }

        object Value { get; }

        /// <summary>
        /// Returns the data type of the value
        /// </summary>
        Type ValueType { get; }

    }
}
