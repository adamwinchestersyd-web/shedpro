using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.UI.WPF;
using Resolv.CMF.UI.WPF.Diagnostic;

namespace ForeSite.UI.WindCodeUI
{
    /// <summary>
    /// Interaction logic for WindCodeListWindow.xaml
    /// </summary>
    public partial class WindCodeListWindow : Window, INotifyPropertyChanged
    {
        private static WindCodeListWindow _singleInstance;

        public static WindCodeListWindow Show(CMFEnvironment environment)
        {
            if (_singleInstance == null)
            {
                _singleInstance = new WindCodeListWindow() {Environment = environment};
            }

            _singleInstance.Show();
            _singleInstance.Focus();
            return _singleInstance;
        }



        #region Field Declarations

        private CMFEnvironment _environment;

        #endregion // Field Declarations


        #region Constructors

        public WindCodeListWindow()
        {
            InitializeComponent();

            // Ensure only one instance of this window may be open within the application
            if (_singleInstance != null)
            {
                _singleInstance.Show();
                this.Close();
                return;
            }

            _singleInstance = this;
        }

        #endregion // Constructors



        #region Public Properties

        public CMFEnvironment Environment
        {
            get { return _environment; }
            set
            {
                if (_environment == value)
                    return;
                
                _environment = value;

                this.ctlWindCodeSelector.Environment = _environment;
            }
        }

        public WindCode WindCodeSelected
        {
            get 
            { 
                return (this.ctlWindCodeSelector) != null 
                    ? this.ctlWindCodeSelector.SelectedEntity as WindCode
                    : null; 
            }
        }

        public bool WindCodeSelectedIsValid
        {
            get { return this.WindCodeSelected != null; }
        }

        #endregion



        public bool OpenSelectedWindCode()
        {
            WindCode windCode;
            if (!TryGetWindCodeSelected(out windCode, "Edit"))
                return false;

            // Open wind code in a new environment (if an editor window is not already open)
            EntityEditorWindow.Show(this.Environment.CurrentUserSession, windCode.Id, typeof(WindCodeViewer), singleInstanceOnly: true);

            // RETURN: Success
            return true;
        }





        protected override void OnClosed(EventArgs e)
        {
            if (_singleInstance == this)
                _singleInstance = null;

            base.OnClosed(e);
        }


        private void ctlWindCodeSelector_SelectedEntityChanged(object sender, EventArgs e)
        {
            // Do nothing
            OnPropertyChanged("WindCodeSelected");
            OnPropertyChanged("WindCodeSelectedIsValid");
        }

        private void ctlWindCodeSelector_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            OpenSelectedWindCode();
        }

        private void btClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        private void btWindCodeCreate_Click(object sender, RoutedEventArgs e)
        {
            var windCode = new WindCode(this.Environment, new EntityInitArgs(ObjectInitState.New));
            EntityEditorWindow.Show(windCode, typeof(WindCode), singleInstanceOnly: true);
        }

        private void btWindCodeEdit_Click(object sender, RoutedEventArgs e)
        {
            OpenSelectedWindCode();
        }

        private void btWindCodeDelete_Click(object sender, RoutedEventArgs e)
        {
            WindCode windCode;
            if (!TryGetWindCodeSelected(out windCode, "Delete"))
                return;

            // TODO: Ensure that the delete operation is recursive
            windCode.Delete(true);
        }

        private void btWindCodeDiagnostic_Click(object sender, RoutedEventArgs e)
        {
            WindCode windCode;
            if (!TryGetWindCodeSelected(out windCode, "Inspect"))
                return;

            EntityDiagnosticWindow.Show(windCode);
        }


        private bool TryGetWindCodeSelected(out WindCode windCode, string buttonCaption = "Edit")
        {
            windCode = this.WindCodeSelected;

            if (windCode == null)
            {
                MessageBox.Show(String.Format("You must select a wind code before clicking \"{0}\"", buttonCaption), "Oops!",
                                MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }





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
    }
}
