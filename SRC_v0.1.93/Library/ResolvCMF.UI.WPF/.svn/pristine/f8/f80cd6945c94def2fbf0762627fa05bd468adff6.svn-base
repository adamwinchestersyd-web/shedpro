using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace Resolv.CMF.UI.WPF.ValueEditors
{
    public abstract class ValueEditorSelectorBase : IValueEditorSelector
    {
        /// <summary>
        /// Allows IValueEditorSelectors to be "chained", providing a means of inheriting functionality 
        /// from an existing ValueEditorSelector
        /// </summary>
        IValueEditorSelector Parent { get; set; }


        #region Implementation of IValueEditorSelector

        public IValueEditor GetValueEditor(PropertyValue propertyValue, object value, ValuePolicy valuePolicy = null)
        {
            IValueEditor result = DoGetValueEditor(propertyValue, value, valuePolicy);
            
            if ((result == null) && (this.Parent != null))
            {
                result = this.Parent.GetValueEditor(propertyValue, value, valuePolicy);
            }

            return result;
        }

        protected abstract IValueEditor DoGetValueEditor(PropertyValue propertyValue, object value, ValuePolicy valuePolicy);

        #endregion
    }
}
