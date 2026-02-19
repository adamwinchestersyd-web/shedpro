using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Controls;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.ValueTypes;

namespace Resolv.CMF.UI.WPF.ValueEditors
{
    /// <summary>
    /// Interaction logic for NumericRangeValueEditor.xaml
    /// </summary>
    public partial class NumericRangeValueEditor : UserControl, IValueEditor, INotifyPropertyChanged
    {
        private ValueEditorAdapter _adapter;
        private bool _notifyAdapterOfTextChange;



        public NumericRangeValueEditor()
        {
            InitializeComponent();
        }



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
                }

                // STEP 3: Store reference
                _adapter = value;

                // STEP 4: Subscribe to events from new adapter
                if (_adapter != null)
                {
                    _adapter.Reverted += new EventHandler(_adapter_Reverted);
                    _adapter.ValueCommittedChanged += new EventHandler(_adapter_ValueCommittedChanged);
                }
            }
        }

        void _adapter_ValueCommittedChanged(object sender, EventArgs e)
        {
            Debug.Print("TextValueEditor._adapter_ValueCommittedChanged()");
            if ((this.Adapter == null) || this.Adapter.ValueIsChanged)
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
            this._notifyAdapterOfTextChange = false;

            object value = (this.Adapter != null)
                               ? this.Adapter.ValueCommitted
                               : null;

            // DEBUG CODE:
            //Debug.Print("TextValueEditor.Revert(): Reverting for NumericRangeValueEditor {0}. Current working value: \"{1}\". <-- Current Committed Value \"{2}\"", new object[] { this.Name, this.ValueWorking, value });

            if (value is NumericRange)
            {
                var valueNative = (NumericRange) value;
                this.LowerBoundOperator = valueNative.LowerBoundOperator;
                this.LowerBound = valueNative.LowerBoundValue;

                this.UpperBoundOperator = valueNative.UpperBoundOperator;
                this.UpperBound = valueNative.UpperBoundValue;
            }

            this._notifyAdapterOfTextChange = true;
        }

        private ComparisonOperator _lowerBoundOperator;
        private ComparisonOperator _upperBoundOperator;

        public ComparisonOperator LowerBoundOperator
        {
            get { return _lowerBoundOperator; }
            set
            {
                _lowerBoundOperator = value;
                OnFieldChange("LowerBoundOperator");
            }
        }

        
        public ComparisonOperator UpperBoundOperator
        {
            get { return _upperBoundOperator; }
            set
            {
                _upperBoundOperator = value;
                OnFieldChange("UpperBoundOperator");
            }
        }

        private double _lowerBound;
        private double _upperBound;

        public double LowerBound
        {
            get { return _lowerBound; }
            set
            {
                _lowerBound = value;
                OnFieldChange("LowerBound");
            }
        }

        public double UpperBound
        {
            get { return _upperBound; }
            set
            {
                _upperBound = value;
                OnFieldChange("UpperBound");
            }
        }


        public NumericRange ValueWorking
        {
            get
            {
                NumericRange value;

                this.TryGetValueWorking(out value);

                return value;
            }
        }

        protected bool TryGetValueWorking(out NumericRange valueWorking, MessageCollection messages = null, string label = "")
        {
            return NumericRange.TryParse(this.LowerBoundOperator, this.LowerBound, this.UpperBoundOperator, this.UpperBound, FloatValueType.Instance.PrecisionDefault, out valueWorking, label, messages);
        }

        protected void OnFieldChange(string fieldName)
        {
            NumericRange value;
            MessageCollection messages = new MessageCollection();

            var isParsed = TryGetValueWorking(out value, messages);

            if (this._notifyAdapterOfTextChange && isParsed)
            {
                this._adapter.ValueWorking = value;
            }

            OnPropertyChanged(fieldName);
        }


        #endregion


        #region INotifyPropertyChanged

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        protected void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = this.PropertyChanged;
            if (handler != null)
                handler(this, e);
        }

        #endregion // INotifyPropertyChanged
    }
}
