using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Entities
{
    /// <summary>
    /// Expression elements (such as conditions or statements for evaluation) require 
    /// a context. This interface establishes context for expression elements.
    /// </summary>
    public interface IExpressionElement
    {
        /// <summary>
        /// Gets the Type of the class that provides context for matching 
        /// this condition
        /// </summary>
        Type ContextType { get; }

        /// <summary>
        /// Returns TRUE if the context for the expression element may be null.
        /// </summary>
        bool ContextCanBeNull { get; }

        /// <summary>
        /// Returns true if the specified context is a valid context for this condition 
        /// to be evaluated
        /// </summary>
        /// <param name="context"></param>
        /// <param name="raiseExceptions"></param>
        /// <returns></returns>
        bool ContextIsValid(object context, bool raiseExceptions = false);

    }
}
