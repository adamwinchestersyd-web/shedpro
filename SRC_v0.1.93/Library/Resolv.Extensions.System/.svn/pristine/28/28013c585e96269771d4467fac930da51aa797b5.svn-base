using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.Exceptions
{
    /// <summary>
    /// Describes an exception that can be displayed to users directly in a messagebox
    /// </summary>
    public interface IUserException
    {
        /// <summary>
        /// TRUE if the error can be ignored and the operation continued
        /// </summary>
        bool IsIgnorable { get; set; }

        /// <summary>
        /// TRUE if the error requires that the entire program be shut down
        /// </summary>
        bool IsFatal { get; set; }

        /// <summary>
        /// Allows for a short title to be applied (e.g. "an error has occurred"). This may be used as the title for a messagebox window.
        /// </summary>
        string Title { get; set; }

        /// <summary>
        /// Provides a means for a detailed description
        /// </summary>
        string Description { get; set; }
    }
}
