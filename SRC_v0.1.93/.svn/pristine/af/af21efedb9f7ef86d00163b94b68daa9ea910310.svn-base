using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using ForeSite.CMF.Entities.Projects;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.UI;
using ForeSite.CMF.Entities;

namespace ForeSite.Presentation.Controls.EntityEditors
{
    /// <summary>
    /// Interaction logic for ProjectDetailsEditorSimple.xaml
    /// </summary>
    public partial class ProjectDetailsEditorSimple : UserControl, INotifyPropertyChanged
    {
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;


        #region Field Declarations

        private Project _project;

        #endregion //Field Declarations


        public ProjectDetailsEditorSimple()
        {
            InitializeComponent();
        }

        #region Properties

        public CMFEnvironment Environment
        {
            get;
            set;
        }

        public Project DataSource
        {
            get { return _project; }
            set
            {
                if (_project != value)
                {
                    _project = value;                                     
               
                    var source = new EntitySelection(new Entity[] { value });
                    vecMain.Source = source;
                }
            }
        }

        #endregion


    }

}
