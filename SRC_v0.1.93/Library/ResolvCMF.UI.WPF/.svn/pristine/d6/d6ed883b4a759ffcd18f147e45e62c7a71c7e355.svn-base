using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows.Input;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;

namespace Resolv.CMF.UI.WPF.ValueEditors
{
    public class ComboBoxValueEditor : ComboBox, IValueEditor
    {
        private ValueEditorAdapter _adapter;
        private bool _notifyAdapterOfChange;
        private bool _ignoreAdapterChange;


        #region Constructors

        public ComboBoxValueEditor() 
            : base()
        {
            // We use ComboBoxItem objects to populate the combo box, and 
            // associate these with the selected value via the ComboBoxItem.Tag property.
            this.SelectedValuePath = "Tag";
        }


        #endregion // Constructors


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
                        _adapter.ValueWorkingChanged -= new EventHandler(_adapter_ValueWorkingChanged);
                        _adapter.ValueCommittedChanged -= new EventHandler(_adapter_ValueCommittedChanged);
                        _adapter.ValuePolicyChanged -= new EventHandler(_adapter_ValuePolicyChanged);
                    }

                // STEP 3: Store reference
                    _adapter = value;

                // STEP 4: Subscribe to events from new adapter
                    if (_adapter != null)
                    {
                        _adapter.Reverted += new EventHandler(_adapter_Reverted);
                        _adapter.ValueWorkingChanged += new EventHandler(_adapter_ValueWorkingChanged);
                        _adapter.ValueCommittedChanged += new EventHandler(_adapter_ValueCommittedChanged);
                        _adapter.ValuePolicyChanged += new EventHandler(_adapter_ValuePolicyChanged);
                    }

                // STEP 5: REFRESH combo box items list
                    this.RefreshItems();
            }
        }

        void _adapter_ValuePolicyChanged(object sender, EventArgs e)
        {
            this.RefreshItems();
        }


        void _adapter_ValueWorkingChanged(object sender, EventArgs e)
        {
            // DEBUG CODE:
            Debug.Print("ComboBoxValueEditor._adapter_ValueWorkingChanged()");

            if ((this.Adapter == null) || this._ignoreAdapterChange)
            {
                // DEBUG CODE:
                Debug.Print("ComboBoxValueEditor._adapter_ValueWorkingChanged(): ABORTING due to null adapter or FLAG to ignore adapter changes");

                return;
            }

            this.Revert();
        }

        void _adapter_ValueCommittedChanged(object sender, EventArgs e)
        {
            // DEBUG CODE:
            Debug.Print("ComboBoxValueEditor._adapter_ValueCommittedChanged()");

            if ((this.Adapter == null) || this.Adapter.ValueIsChanged || this._ignoreAdapterChange)
            {
                // DEBUG CODE:
                Debug.Print("ComboBoxValueEditor._adapter_ValueCommittedChanged(): ABORTING due to null adapter or User edit in progress");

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


        private void Revert()
        {
            // DEBUG CODE:
            Debug.Print("ComboBoxValueEditor.Revert(): Reverting for Combo Box {0}. Current value: \"{1}\"", new object[] { this.Name, this.Text });

            this._notifyAdapterOfChange = false;

            this.SelectedValue = this.Adapter.ValueCommitted;

            this._notifyAdapterOfChange = true;
        }


        #endregion



        private void RefreshItems()
        {
            // STEP 1: Turn OFF change notifications to adapter
                this._notifyAdapterOfChange = false;

            // STEP 2: Clear the combo box of items
                this.Items.Clear();

            // STEP 3: Abort if the bound property does not expose a list of fixed 
            //         options
                IValueOptionsList options = this.Adapter.ValuePolicy as IValueOptionsList;
                if (options == null)
                    return;

            // STEP 4: Fill combo box with fixed options
                this.SelectedValuePath = "Tag";
                foreach (INamedValue value in options.ValueOptions)
                {
                    ComboBoxItem cboItem = new ComboBoxItem
                                               {
                                                   Content = value.Label, 
                                                   Tag = value.Value
                                               };

                    var idx = this.Items.Add(cboItem);
                    if (object.Equals(this.Adapter.ValueDisplay, value.Value))
                    {
                        this.SelectedIndex = idx;
                    }
                }

            // STEP 5: Turn ON change notifications to adapter
                this._notifyAdapterOfChange = true;
        }


        protected override void OnSelectionChanged(SelectionChangedEventArgs e)
        {
            // STEP 1: Call base class functionality
                base.OnSelectionChanged(e);

            // STEP 2: ABORT if we cannot (or should not) continue
                if (!this._notifyAdapterOfChange || (this.Adapter == null))
                    return;

            // STEP 3: Update working value and COMMIT immediately if possible
                // Update working value

                // DEBUG CODE:
                Debug.Print("ComboBoxValueEditor: OnSelectionChanged() - Notifying Adapter of new value and commmitting");

                this._ignoreAdapterChange = true;

                this._adapter.ValueWorking = this.SelectedValue;
                if (this._adapter.ValueWorkingIsValid)
                {
                    this._adapter.Commit();
                }

                this._ignoreAdapterChange = false;
        }



        //protected override void OnTextChanged(TextChangedEventArgs e)
        //{
        //    base.OnTextChanged(e);

        //    // ABORT if we cannot (or should not) continue
        //    if (!this._notifyAdapterOfTextChange || (this.Adapter == null))
        //        return;

        //    // Update working value
        //    Debug.Print("TextValueEditor: OnTextChanged() - Notifying Adapter of new value");
        //    this._ignoreAdapterChange = true;
        //    this._adapter.ValueWorkingString = this.Text;
        //    this._ignoreAdapterChange = false;
        //}

        //protected override void OnGotKeyboardFocus(KeyboardFocusChangedEventArgs e)
        //{
        //    base.OnGotKeyboardFocus(e);
        //    this.SelectAll();
        //}



    }
}
