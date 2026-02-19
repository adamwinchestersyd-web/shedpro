using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace Resolv.CMF.UI.WPF.ValueEditors
{
    public interface IValueEditorSelector
    {
        IValueEditor GetValueEditor(PropertyValue propertyValue, object value, ValuePolicy valuePolicy = null);
    }
}
