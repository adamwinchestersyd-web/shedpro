using System;
using System.Collections.Generic;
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
using Resolv.CMF;

namespace ForeSite.Presentation.DocumentControls
{
    /// <summary>
    /// Interaction logic for HomePageViewer.xaml
    /// </summary>
    public partial class HomePageViewer : UserControl
    {
        public HomePageViewer()
        {
            InitializeComponent();
        }


        #region Public Properties and Methods

        public App Application
        {
            get { return ((App)System.Windows.Application.Current); }
        }

        public CMFEnvironment Environment
        {
            get { return this.Application.FsMainEnvironment; }
        }

        #endregion // Public Properties and Methods
    }
}
