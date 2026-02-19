using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows.Data;

namespace Resolv.WPF.MVVM
{
    public class CheckableItemWrapper<T> : INotifyPropertyChanged
    {
        #region Fields

        private CheckableObservableCollection<T> _parent;
        private T _value;
        private string _label;
        private bool _isChecked;

        #endregion


        #region Constructor

        public CheckableItemWrapper()
        {
        }

        #endregion


        #region Properties

        internal CheckableObservableCollection<T> Parent
        {
            get { return this._parent; }
            set { this._parent = value; }
        }

        public T Value
        {
            get { return _value; }
            set
            {
                _value = value;
                OnPropertyChanged("Value");
            }
        }

        public string Label
        {
            get { return _label; }
            set
            {
                _label = value;
                OnPropertyChanged("Label");
            }
        }

        public bool IsChecked
        {
            get { return _isChecked; }
            set
            {
                if (_isChecked == value) return;

                _isChecked = value;

                // Notify parent collection of events
                if (this._parent != null)
                {
                    if (value)
                        _parent.OnItemChecked(this);
                    else
                        _parent.OnItemUnchecked(this);
                }

                OnPropertyChanged("IsChecked");
            }
        }

        #endregion


        #region Events

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            System.ComponentModel.PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }



    public class CheckableObservableCollection<T> : ObservableCollection<CheckableItemWrapper<T>>
    {
        private readonly ObservableCollection<T> _checkedValues;

        #region Constructor

        public CheckableObservableCollection()
        {
            this._checkedValues = new ObservableCollection<T>();
        }

        #endregion


        public void Add(T item)
        {
            this.Add(new CheckableItemWrapper<T>() { Value = item });
        }

        public void Add(T item, string label)
        {
            this.Add(new CheckableItemWrapper<T>() { Value = item, Label = label });
        }

        public void Add(T item, string label, bool isChecked)
        {
            this.Add(new CheckableItemWrapper<T>() { Value = item, Label = label, IsChecked = isChecked });
        }

        public ObservableCollection<T> CheckedValues
        {
            get { return _checkedValues; }
        }


        internal void OnItemChecked(CheckableItemWrapper<T> item)
        {
            this.CheckedValues.Add(item.Value);
        }

        internal void OnItemUnchecked(CheckableItemWrapper<T> item)
        {
            this.CheckedValues.Remove(item.Value);
        }


        protected override void OnCollectionChanged(System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            base.OnCollectionChanged(e);

            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Reset:
                case NotifyCollectionChangedAction.Replace:
                    this.RefreshCheckedValues();
                    break;

                case NotifyCollectionChangedAction.Add:
                    foreach (CheckableItemWrapper<T> item in e.NewItems)
                    {
                        if (item.IsChecked)
                            OnItemChecked(item);

                        item.Parent = this;
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    foreach (CheckableItemWrapper<T> item in e.OldItems)
                    {
                        if (item.IsChecked)
                            OnItemUnchecked(item);

                        item.Parent = null;
                    }
                    break;

                //case NotifyCollectionChangedAction.Move:
                    // We don't care about move events
            }
        }

        private void RefreshCheckedValues()
        {
            this.CheckedValues.Clear();
            foreach (var item in this)
            {
                if (item.IsChecked)
                    this.CheckedValues.Add(item.Value);
            }
        }

    }
}
