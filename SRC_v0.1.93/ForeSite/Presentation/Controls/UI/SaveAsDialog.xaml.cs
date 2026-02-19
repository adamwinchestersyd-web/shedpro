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
using System.Windows.Shapes;

namespace ForeSite.Presentation.Controls.UI
{
    /// <summary>
    /// Interaction logic for SaveAsDialog.xaml
    /// </summary>
    public partial class SaveAsDialog : Window, INotifyPropertyChanged
    {
        public SaveAsDialog(SaveAsDialogViewModel model)
        {
            InitializeComponent();
            ViewModel = model;
        }


        #region INotifyPropertyChanged events

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            System.ComponentModel.PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
                handler(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion


        #region Properties

        private SaveAsDialogViewModel _model;
        public SaveAsDialogViewModel ViewModel
        {
            get { return _model; }
            set
            {
                if (_model == value)
                    return;

                _model = value;
                this.DataContext = _model;
            }
        }

        #endregion


        private void cancelButtonClicked(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void okButtonClicked(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }
    }
}
