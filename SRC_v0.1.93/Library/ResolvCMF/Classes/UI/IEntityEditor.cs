using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;

namespace Resolv.CMF.UI
{
    public delegate void EntityEditorTargetChangedEventHandler(IEntityEditor sender, EventArgs e);


    public interface IEntityEditor : ICMFObjectEditor
    {
        /// <summary>
        /// Gets information about the entity editor's capabilities (specifically 
        /// whether it can edit multiple entities, or will accept only a single 
        /// entity).
        /// </summary>
        EntitySelectionType EntityEditorSelectionTypesAllowed { get; }

        /// <summary>
        /// Gets or sets the entity(ies) being edited by the editor
        /// </summary>
        EntitySelection EntityEditorTarget { get; set; }

        /// <summary>
        /// Event raised whenever a new target is specified
        /// </summary>
        event EntityEditorTargetChangedEventHandler EntityEditorTargetChanged;

        ///// <summary>
        ///// Event raised whenever any property changes in the bound entit(ies)
        ///// </summary>
        //event EntityPropertyChangedEventHandler EntityPropertyChanged;
    }
}
