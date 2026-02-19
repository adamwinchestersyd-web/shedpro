using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows.Input;
using Resolv.CMF.Schema;

namespace Resolv.CMF.UI.WPF.ValueEditors
{
    public class TextValueEditor : TextBox, IValueEditor
    {
        private ValueEditorAdapter _adapter;
        private bool _notifyAdapterOfTextChange;
        private bool _ignoreAdapterChange;

        #region Implementation of IValueEditor

        public ValueEditorAdapter Adapter
        {
            get { return _adapter; }
            set
            {
                // STEP 1: ABORT if no change
                if (value == _adapter)
                    return;

                // STEP 2: UNSUBSCRIBE from events from previous adapter
                if (_adapter != null)
                {
                    _adapter.Reverted -= new EventHandler(_adapter_Reverted);
                    _adapter.ValueCommittedChanged -= new EventHandler(_adapter_ValueCommittedChanged);
                    _adapter.ValueWorkingChanged -= new EventHandler(_adapter_ValueWorkingChanged);
                }

                // STEP 3: Store reference
                _adapter = value;

                // STEP 4: Subscribe to events from new adapter
                if (_adapter != null)
                {
                    _adapter.Reverted += new EventHandler(_adapter_Reverted);
                    _adapter.ValueCommittedChanged += new EventHandler(_adapter_ValueCommittedChanged);
                    _adapter.ValueWorkingChanged += new EventHandler(_adapter_ValueWorkingChanged);
                }                
            }
        }

        void _adapter_ValueWorkingChanged(object sender, EventArgs e)
        {
            Debug.Print("TextValueEditor._adapter_ValueWorkingChanged()");
            if ((this.Adapter == null) || this._ignoreAdapterChange)
            {
                Debug.Print("TextValueEditor._adapter_ValueWorkingChanged(): ABORTING due to null adapter or User edit in progress");
                return;
            }

            this._notifyAdapterOfTextChange = false;

            this.Text = (_adapter.ValueWorking != null)
                ? _adapter.ValueWorking.ToString()
                : "";

            this._notifyAdapterOfTextChange = true;
        }

        void _adapter_ValueCommittedChanged(object sender, EventArgs e)
        {
            Debug.Print("TextValueEditor._adapter_ValueCommittedChanged()");
            if ((this.Adapter == null) || this.Adapter.ValueIsChanged || this._ignoreAdapterChange)
            {
                Debug.Print("TextValueEditor._adapter_ValueCommittedChanged(): ABORTING due to null adapter or User edit in progress");
                return;
            }

            this.Revert();
        }

        void _adapter_Reverted(object sender, EventArgs e)
        {
            if (this.Adapter == null)
                return;

            this.Revert();
        }


        public void Revert()
        {
            // DEBUG CODE:
            //Debug.Print("TextValueEditor.Revert(): Reverting for textbox {0}. Current Text value: \"{1}\"", new object[] { this.Name, this.Text } );

            this._notifyAdapterOfTextChange = false;

            this.Text = (_adapter.ValueCommitted != null)
                ? _adapter.ValueCommitted.ToString()
                : "";

            this._notifyAdapterOfTextChange = true;
        }


        #endregion


        protected override void OnTextChanged(TextChangedEventArgs e)
        {
            base.OnTextChanged(e);

            // ABORT if we cannot (or should not) continue
            if (!this._notifyAdapterOfTextChange || (this.Adapter == null)) 
                return;

            // Update working value
            Debug.Print("TextValueEditor: OnTextChanged() - Notifying Adapter of new value");
            this._ignoreAdapterChange = true;
            this._adapter.ValueWorkingString = this.Text;
            this._ignoreAdapterChange = false;
        }

        protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
        {
            base.OnGotKeyboardFocus(e);
            this.SelectAll();
        }

        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            // STEP 1: Prevent keydown event from bubbling if texbox should accept return
            var policy = (this.Adapter != null)
                ? this.Adapter.ValuePolicy as StringValuePolicy
                : null;

            if (policy != null && !policy.AcceptsReturn && e.Key == Key.Return)
            {

                e.Handled = true;
                return;
            }

            // STEP 2: Call on base functionality / bubble event
            base.OnKeyDown(e);
        }
    }
}
