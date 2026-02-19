using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;

namespace Resolv.CMF.UI.WPF
{
    class ComboBoxDefaultInputHandler : ValueEditorInputHandlerBase
    {
        protected override void OnBindControl(UIElement control, IPropertyValueEditor editor)
        {
            control.PreviewKeyDown += new System.Windows.Input.KeyEventHandler(OnControlPreviewKeyDown);
            control.PreviewKeyUp += new System.Windows.Input.KeyEventHandler(OnControlPreviewKeyUp);

            //var controlNative = Converters.CastTo<ComboBox>(control, ensureNonNull:true, exceptionTemplate:"ComboBoxDefaultInputHandler can only be used with controls derived from ComboBox. It is not applicable to controls of type {1}");
            //controlNative.SelectionChanged += new SelectionChangedEventHandler(OnComboBoxSelectionChanged);
            control.AddHandler(Selector.SelectionChangedEvent, new RoutedEventHandler(OnComboBoxSelectionChanged));

            control.PreviewLostKeyboardFocus += new KeyboardFocusChangedEventHandler(OnControlPreviewLostKeyboardFocus);
        }

        private void OnComboBoxSelectionChanged(object sender, RoutedEventArgs routedEventArgs)
        {
            //IPropertyValueEditor editor = this.Editor;
            //if (editor == null) return;

            //PropertyValueEditorEntityBinding dataSource = editor.DataSource;
            //if (dataSource == null) return;

            //dataSource.Commit();
        }

        void OnControlPreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
            // DEBUG CODE:
            Debug.Print("ComboBoxBoxDefaultInputHandler.OnControlPreviewLostKeyboardFocus()");

            if (e.Handled)
                return;

            IPropertyValueEditor editor = this.Editor;
            if (editor == null) return;

            PropertyValueEditorEntityBinding dataSource = editor.DataSource;
            if (dataSource == null) return;

            PropertySetResult result = dataSource.Commit();

            if (!result.IsSuccess())
            {
                // Commit failed! Do not allow lost focus
                e.Handled = true;
            }
        }

        void OnControlPreviewKeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Handled)
                return;

            IPropertyValueEditor editor = this.Editor;
            if (editor == null) return;

            PropertyValueEditorEntityBinding dataSource = editor.DataSource;
            if (dataSource == null) return;


            switch (e.Key)
            {
                case Key.Enter:
                    e.Handled = true;
                    dataSource.Commit();
                    break;

                case Key.Escape:
                    e.Handled = true;
                    dataSource.Revert();
                    break;
            }
        }

        void OnControlPreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            
        }

        protected override void OnUnbindControl(UIElement control, IPropertyValueEditor editor)
        {
            throw new NotImplementedException();
        }
    }
}
