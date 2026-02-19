using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ForeSite.UI
{
    /// <summary>
    /// Interaction logic for DocumentControl.xaml
    /// </summary>
    public partial class DocumentControl : UserControl, INotifyPropertyChanged
    {
        private string _title;
        private UIElement _viewer;


        public DocumentControl()
        {
            InitializeComponent();
        }


        public string Title
        {
            get { return _title; }
            set
            {
                if (_title == value)
                    return;

                this._title = value;

                OnPropertyChanged("Title");
            }
        }


        public UIElement Viewer
        {
            get { return this._viewer; }
            set
            {
                if (_viewer == value)
                    return;

                this._viewer = value;

                OnPropertyChanged("Viewer");
            }
        }


        #region INotifyPropertyChanged Implementation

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

        #endregion // INotifyPropertyChanged Implementation
    }
}
