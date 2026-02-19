using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.UI
{
    public interface ICMFObjectEditorController : ICMFObjectEditor
    {
        /// <summary>
        /// Saves unsaved changes to storage. A call to this method must also perform 
        /// a commit in order to capture any inn-progress edits.
        /// </summary>
        /// <returns></returns>
        OperationResult CMFObjectSave();
    }
}
