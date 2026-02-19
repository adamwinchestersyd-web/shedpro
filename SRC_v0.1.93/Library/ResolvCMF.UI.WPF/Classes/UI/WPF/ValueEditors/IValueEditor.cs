using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using Resolv.CMF.Schema;

namespace Resolv.CMF.UI.WPF.ValueEditors
{
    //interface IValueEditor<TValue> : IValueEditor
    //{
    //    /// <summary>
    //    /// Gets / sets a copy of the current value stored in the underlying Entity, 
    //    /// providing a baseline of what is "current"
    //    /// </summary>
    //    TValue NativeValueCommitted { get; set; }

    //    /// <summary>
    //    /// Gets or sets the "working" (or currently displayed value)
    //    /// </summary>
    //    TValue NativeValueWorking { get; set; }
    //}

    public interface IValueEditor
    {
        ValueEditorAdapter Adapter { get; set; }
    }
}
