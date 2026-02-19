using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Resolv.CMF.UI.WPF.ValueEditors
{
    public delegate void ValueEditorCollectionItemEventHandler(IValueEditorCollection sender, ValueEditorCollectionItemEventArgs e);

    public enum ValueEditorCollectionChangeType : int
    {
        ItemAdded = 1,
        ItemRemoved = 2,
        ItemChanged = 3
    }


    public class ValueEditorCollectionItemEventArgs
    {
        public ValueEditorCollectionItemEventArgs(string fieldKey, ValueEditorCollectionChangeType changeType, IValueEditor item, IValueEditor itemPrevious = null)
        {
            this.Item = item;
            this.ItemPrevious = itemPrevious;

            this.FieldKey = fieldKey;
            this.ChangeType = changeType;
        }

        /// <summary>
        /// The new or removed ValueEditor
        /// </summary>
        public IValueEditor Item { get; protected set; }

        /// <summary>
        /// If a ValueEditor is being replaced, then this will contain the previous value editor
        /// </summary>
        public IValueEditor ItemPrevious { get; protected set; }

        /// <summary>
        /// The field key associated with the value editor being added, removed or replaced
        /// </summary>
        public string FieldKey { get; protected set; }

        public ValueEditorCollectionChangeType ChangeType { get; protected set; } 
    }

    [Obsolete("Not such a good idea after all")]
    public interface IStylableValueEditorCollection : IValueEditorCollection
    {
        /// <summary>
        /// Gets the control template associated with the specified field index. To 
        /// set a default control template to be applied to ValueEditors if no 
        /// field-specific template is specified, pass in a null fieldkey
        /// </summary>
        /// <param name="fieldKey"></param>
        /// <returns></returns>
        Style GetValueEditorControlStyle(string fieldKey = null);

        /// <summary>
        /// Sets or clears a value editor control template
        /// </summary>
        /// <param name="style"></param>
        /// <param name="fieldKey"></param>
        void SetValueEditorControlStyle(Style style, string fieldKey = null);

        /// <summary>
        /// Returns all defined control templates. This may not necessarily match the defined value editors (as often there will only be a single, default, template)
        /// </summary>
        /// <returns></returns>
        IList<string> GetValueEditorControlStyleKeys();
    }


    public interface IValueEditorCollection
    {
        IValueEditor GetValueEditor(string fieldKey = null);

        /// <summary>
        /// Returns all defined value editors
        /// </summary>
        /// <returns></returns>
        IList<string> GetValueEditorKeys();


        event ValueEditorCollectionItemEventHandler ValueEditorCollectionChanged;
    }
}
