using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Resolv.CMF.UI.WPF
{
    public abstract class ValueEditorInputHandlerBase
    {
        private UIElement _control;
        private IPropertyValueEditor _control_editor;


        public IPropertyValueEditor Editor { get { return _control_editor; } }

        public UIElement Control
        {
            get { return _control; }
            set
            {
                // STEP 1: Validate input
                if ((value != null) && !(value is IPropertyValueEditor))
                    throw new ArgumentException("Specified control does not expose the IPropertyValueEditor interface. It cannot be bound to a ValueEditorInputHandler");

                // STEP 2: Unbind from previous control
                    if (_control != null)
                        OnUnbindControl(_control, _control_editor);

                // STEP 3: Store reference
                    _control = value;
                    _control_editor = (_control != null) ? (IPropertyValueEditor)value : null;

                // STEP 4: Bind to new control
                if (_control != null)
                    OnBindControl(_control, _control_editor);

            }
        }

        protected abstract void OnBindControl(UIElement control, IPropertyValueEditor editor);
        protected abstract void OnUnbindControl(UIElement control, IPropertyValueEditor editor);

    }
}
