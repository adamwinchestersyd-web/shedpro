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
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.UI;

namespace ForeSite.Presentation.Controls.EntityEditors
{
    /// <summary>
    /// Interaction logic for ContactBasicDetailsEditor.xaml
    /// </summary>
    public partial class ContactDetailsEditor : UserControl, INotifyPropertyChanged
    {
        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        #region Field Declarations

        private Contact _contact;

        #endregion //Field Declarations


        public ContactDetailsEditor()
        {
            InitializeComponent();
        }


        #region Properties

        public CMFEnvironment Environment
        {
            get;
            set;
        }

        public Contact DataSource
        {
            get { return _contact; }
            set
            {
                if (this._contact == value) 
                    return;

                this._contact = value;                                     
               
                var source = new EntitySelection(new Entity[] { value });
                this.vecMain.Source = source;
            }
        }



        #endregion


    }

    public class ContactTypeVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            const Visibility C_RESULT_DEFAULT = Visibility.Visible;

            string pramStr = (parameter != null) ? parameter.ToString() : "";
            if (pramStr != "Individual" && pramStr != "Organization")
                return C_RESULT_DEFAULT;

            // Extract data from CMF Simple Property Value if we have been fed a CMF value
                var spv = value as SimplePropertyValue;
                if (spv != null)
                {
                    value = spv.Value;
                }

            // Default to visible
            if ((value == null) || (value is IndeterminatePropertyValue))
                return C_RESULT_DEFAULT;

            // Return Visibility appropriate to parameter
            switch ((ContactType)value)
            {
                case ContactType.Individual:
                    return pramStr == "Individual" ? Visibility.Visible : Visibility.Collapsed;
                case ContactType.Organization:
                    return pramStr == "Individual" ? Visibility.Collapsed : Visibility.Visible;
                default:
                    return C_RESULT_DEFAULT;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
