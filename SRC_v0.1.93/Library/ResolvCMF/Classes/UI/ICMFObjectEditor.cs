using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.UI
{
    public interface ICMFObjectEditor : ICMFViewer
    {
        // TODO: Add a CMFObjectTarget property. Will need a CMFObjectSelection collection class, similar to the EntitySelection class

        /// <summary>
        /// Commits any in-progress changes to memory
        /// </summary>
        /// <returns></returns>
        OperationResult CMFObjectEditorCommit();

        /// <summary>
        /// Cancels any unsaved changes and rolls back to the saved version of the entity being edited.
        /// </summary>
        /// <returns></returns>
        OperationResult CMFObjectEditorRollback();
    }
}
