using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Globalization;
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
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.UI;
using Resolv.CMF.UI.WPF.EntityEditors;

namespace ForeSite.Presentation.DocumentControls
{
    /// <summary>
    /// Interaction logic for ContactEditor.xaml
    /// </summary>
    public partial class ContactEditor : UserControl
    {
        public ContactEditor()
        {
            InitializeComponent();
        }


        #region Properties

        public CMFEnvironment Environment
        {
            get { return this.ctlContactDetails.Environment; }
            set { this.ctlContactDetails.Environment = value; }
        }

        public Contact DataSource
        {
            get { return this.ctlContactDetails.DataSource; }
            set { this.ctlContactDetails.DataSource = value; }
        }

        #endregion

    }
}
