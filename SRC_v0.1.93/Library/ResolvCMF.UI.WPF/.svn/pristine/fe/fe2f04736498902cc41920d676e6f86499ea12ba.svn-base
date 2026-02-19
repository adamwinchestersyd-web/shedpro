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

namespace Resolv.CMF.UI.WPF
{
    /// <summary>
    /// Interaction logic for CMFObjectDetails.xaml
    /// </summary>
    public partial class CMFObjectDetails : UserControl, INotifyPropertyChanged
    {
        private CMFObject _target;

        public static readonly DependencyProperty ShowDescriptionProperty = DependencyProperty.Register(
            "ShowDescription",
            typeof(Boolean),
            typeof(CMFObjectDetails),
            new PropertyMetadata(true)
        );



        public CMFObjectDetails()
        {
            InitializeComponent();
        }


        public CMFObject Target
        {
            get { return _target; }
            set
            {
                if (_target == value)
                    return;

                INotifyPropertyChanged targetEventSource = _target as INotifyPropertyChanged;
                if (targetEventSource != null)
                {
                    targetEventSource.PropertyChanged -= new PropertyChangedEventHandler(target_PropertyChanged);
                }

                _target = value;

                targetEventSource = _target as INotifyPropertyChanged;
                if (targetEventSource != null)
                {
                    targetEventSource.PropertyChanged += new PropertyChangedEventHandler(target_PropertyChanged);
                }

                OnPropertyChanged("Target");
                OnPropertyChanged("Title");
                OnPropertyChanged("Description");
            }
        }
        

        public string Title
        {
            get
            {
                if (this.Target == null)
                    return "";

                var titledObject = this.Target as ITitledObject;
                if (titledObject != null)
                    return titledObject.Title;

                return this.Target.ToString();
            }
        }

        public string Description
        {
            get
            {
                var titledObject = this.Target as ITitledObject;
                if (titledObject != null)
                    return titledObject.Description;

                return "";
            }
        }


        public Boolean ShowDescription
        {
            get { return (Boolean)this.GetValue(ShowDescriptionProperty); }
            set { this.SetValue(ShowDescriptionProperty, value); }
        }





        #region Implementation of INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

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

        #endregion


        #region Event Handlers

        private void target_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Title":
                case "Description":
                    OnPropertyChanged(e.PropertyName);
                    break;
            }
        }

        #endregion // Event Handlers
    }
}
