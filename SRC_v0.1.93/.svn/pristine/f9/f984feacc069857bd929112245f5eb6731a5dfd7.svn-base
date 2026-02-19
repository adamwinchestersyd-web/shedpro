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

namespace ForeSite.Presentation.Controls.UI
{
    /// <summary>
    /// Interaction logic for LoginBanner.xaml
    /// </summary>
    public partial class LoginBanner : UserControl
    {

        #region Dependency Properties

        public static readonly DependencyProperty MessagesProperty =
            DependencyProperty.Register(
                "Messages",
                typeof(string),
                typeof(LoginBanner),
                new PropertyMetadata("")
            );

        #endregion

        public LoginBanner()
        {
            InitializeComponent();
        }


        public string Messages
        {
            get { return (string)GetValue(MessagesProperty); }
            set { SetValue(MessagesProperty, value);}
        }
    }
}
