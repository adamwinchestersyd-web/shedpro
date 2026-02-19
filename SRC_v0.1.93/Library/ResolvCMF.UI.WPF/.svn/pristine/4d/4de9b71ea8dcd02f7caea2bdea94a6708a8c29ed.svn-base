using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Resolv.CMF.Entities;

namespace Resolv.CMF.UI.WPF
{
    public enum TextboxInputHandlerMode : int
    {
        CommitOnLostFocus = 1,
        CommitOnChange = 2
    }

    public class TextboxInputHandlerDefault : ValueEditorInputHandlerBase
    {
        public TextboxInputHandlerDefault()
        {
            this.Mode = TextboxInputHandlerMode.CommitOnLostFocus;
        }

        public TextboxInputHandlerMode Mode { get; set; }



        protected override void OnBindControl(UIElement control, IPropertyValueEditor editor)
        {
            control.PreviewKeyDown += new System.Windows.Input.KeyEventHandler(control_PreviewKeyDown);
            control.PreviewKeyUp += new System.Windows.Input.KeyEventHandler(control_PreviewKeyUp);

            control.PreviewLostKeyboardFocus += new KeyboardFocusChangedEventHandler(control_PreviewLostKeyboardFocus);

            IPropertyValueEditor propertyEditor = control as IPropertyValueEditor;
            if (propertyEditor != null)
            {
                propertyEditor.ValueChanged += control_ValueChanged;
            }
        }

        private void control_ValueChanged(object sender, PVEValueChangedArgs e)
        {
            if (this.Mode != TextboxInputHandlerMode.CommitOnChange)
                return;

            IPropertyValueEditor editor = this.Editor;
            if (editor == null) return;
            if (editor.IsDisplayValueChanging)
                return;     // Ignore system-originated changes to Textbox value

            PropertyValueEditorEntityBinding dataSource = editor.DataSource;
            if (dataSource == null) return;

            Debug.Print("TextboxInputHandlerDefault.control_ValueChanged(): Committing ...");
            PropertySetResult result = dataSource.Commit();
        }

        void control_PreviewLostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
        {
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

        void control_PreviewKeyUp(object sender, System.Windows.Input.KeyEventArgs e)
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

        void control_PreviewKeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            
        }

        protected override void OnUnbindControl(UIElement control, IPropertyValueEditor editor)
        {
            throw new NotImplementedException();
        }


    }
}
