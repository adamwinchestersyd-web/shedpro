using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.UI
{
    /// <summary>
    /// Common interface to all CMF editors/viewers - regardless of whether 
    /// they edit specific object(s) - or whether they merely list contents of the CMF.
    /// </summary>
    public interface ICMFViewer
    {
        /// <summary>
        /// Gets or sets the environment viewed by the control
        /// </summary>
        CMFEnvironment Environment { get; set; }


        /// <summary>
        /// Specifies whether the environment should be disposed when the control is closed
        /// </summary>
        bool EnvironmentDisposeOnClose { get; set; }

        /// <summary>
        /// Returns TRUE if this control supports auto-disposal of its environment when it is closed
        /// </summary>
        bool EnvironmentDisposeOnCloseIsSupported { get; }

        /// <summary>
        /// Closes the control, releasing event handlers and optionally disposing of the environment 
        /// in the process (if EnvironmentDisposeOnClose is set).
        /// 
        /// If the control would normally provide a prompt to save unsaved changes then it should prompt 
        /// the user to save their changes and provide them with a chance to cancel.
        /// </summary>
        /// <param name="forceClose">If the control would normally provide a prompt to save unsaved changes it can be bypassed by supplying forceClose=true. Unsaved changes will be discarded</param>
        /// <returns>TRUE if the entity editor was closed. FALSE if the entity editor was not closed (due to an error, or the user opting to cancel the close following a Yes/No/Cancel prompt to save changes.</returns>
        bool CMFViewerClose(bool forceClose);
    }
}
