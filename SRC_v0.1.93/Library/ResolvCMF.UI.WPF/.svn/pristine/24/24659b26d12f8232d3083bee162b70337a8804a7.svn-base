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
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using PropertyChangedEventHandler = System.ComponentModel.PropertyChangedEventHandler;

namespace Resolv.CMF.UI.WPF
{
    /// <summary>
    /// Interaction logic for EntitySelectorWindow.xaml
    /// </summary>
    public partial class EntitySelectorWindow : Window, INotifyPropertyChanged
    {
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;
        public event EventHandler SelectedEntityChanged;

        //private CMFEnvironment _environment;


        public EntitySelectorWindow(CMFEnvironment environment)
        {
            InitializeComponent();

            this.Environment = environment;
        }


        public CMFEnvironment Environment
        {
            get { return (ctlEntitySelector != null) ? ctlEntitySelector.Environment : null; }
            set
            {
                //_environment = value;
                ctlEntitySelector.Environment = value;
            }
        }

        public Entity SelectedEntity
        {
            get { return (ctlEntitySelector != null) ? ctlEntitySelector.SelectedEntity : null; }
            set { ctlEntitySelector.SelectedEntity = value; }
        }


        public string FilterClassName
        {
            get { return (ctlEntitySelector != null) ? ctlEntitySelector.FilterClassName : ""; }
            set { ctlEntitySelector.FilterClassName = value; }
        }

        public Guid FilterDomainEID
        {
            get { return (ctlEntitySelector != null) ? ctlEntitySelector.FilterDomainId : Guid.Empty; }
            set { ctlEntitySelector.FilterDomainId = value; }
        }

        public Domain FilterDomain
        {
            get { return (ctlEntitySelector != null) ? ctlEntitySelector.FilterDomain : null; }
        }

        public Entity Entity
        {
            get { return (ctlEntitySelector != null) ? ctlEntitySelector.FilterReferencedEntity : null; }
            set { ctlEntitySelector.FilterReferencedEntity = value; }
        }


        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);

            ctlEntitySelector.SelectedEntityChanged +=new EventHandler(ctlEntitySelector_SelectedEntityChanged);
            ctlEntitySelector.PropertyChanged += new PropertyChangedEventHandler(ctlEntitySelector_PropertyChanged);
        }



        protected void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        protected virtual void OnPropertyChanged(PropertyChangedEventArgs args)
        {
            if (this.PropertyChanged != null)
                this.PropertyChanged(this, args);
        }

        protected virtual void OnSelectedEntityChanged(EventArgs args)
        {
            if (this.SelectedEntityChanged != null)
                this.SelectedEntityChanged(this, args);
        }

        protected virtual void ctlEntitySelector_SelectedEntityChanged(object sender, EventArgs args)
        {
            OnPropertyChanged("SelectedEntity");
        }

        void ctlEntitySelector_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            switch (e.PropertyName.ToLower())
            {
                case "environment":
                case "filterclass":
                case "filterreferencedentity":
                    OnPropertyChanged(e.PropertyName);
                    break;

                case "filterdomain":
                case "filterdomaineid":
                    OnPropertyChanged("FilterDomainEID");
                    OnPropertyChanged("FilterDomain");
                    break;
            }
        }

        private void btOk_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


    }
}
