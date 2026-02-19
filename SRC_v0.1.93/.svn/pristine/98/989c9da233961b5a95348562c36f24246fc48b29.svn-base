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
using System.Windows.Shapes;

namespace ForeSite.Presentation.Controls.UI
{
    /// <summary>
    /// Interaction logic for DiagnosticWindow.xaml
    /// </summary>
    public partial class DiagnosticWindow : Window
    {
        public DiagnosticWindow()
        {
            InitializeComponent();
        }

        private void btClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        public string Text
        {
            get { return txtOutput.Text; }
            set { txtOutput.Text = value; }
        }


        public static DiagnosticWindow Show(string title, string text)
        {
            DiagnosticWindow win = new DiagnosticWindow();
            win.Title = title;
            win.Text = text;

            win.Show();

            return win;
        }
    }
}
