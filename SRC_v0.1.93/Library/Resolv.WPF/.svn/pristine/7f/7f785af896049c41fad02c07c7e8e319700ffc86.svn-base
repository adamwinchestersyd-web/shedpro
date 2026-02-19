using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;

namespace Resolv.WPF.Controls
{
    /// <summary>
    /// <para>Utility class that provides "Browse" functionality for a textbox (that will 
    /// receive the path returned from the open file dialog) via an attached property.</para>
    /// <para>Usage:</para>
    /// <code>
    ///     <!-- xmlns:rswpf="clr-namespace:Resolv.WPF.Controls;assembly=Resolv.WPF" -->
    ///     <Grid Grid.Row="1">
    ///         <Grid.ColumnDefinitions>
    ///             <ColumnDefinition Width="*"/>
    ///             <ColumnDefinition Width="Auto"/>
    ///         </Grid.ColumnDefinitions>
    ///         <TextBox rswpf:OpenFileDialogEx.Filter="Sqlite Databases|*.s3db;*.sdb|All Files|*.*" Grid.Column="0" />
    ///         <Button Grid.Column="1">Browse</Button>
    ///     </Grid>
    /// </code>
    /// </summary>
    public class OpenFileDialogEx
    {
        public static readonly DependencyProperty FilterProperty =
            DependencyProperty.RegisterAttached(
                "Filter",
                typeof(string),
                typeof(OpenFileDialogEx),
                new PropertyMetadata("All documents (.*)|*.*", (d, e) => AttachFileDialog((TextBox)d, e))
            );


        public static string GetFilter(UIElement element)
        {
            return (string)element.GetValue(FilterProperty);
        }

        public static void SetFilter(UIElement element, string value)
        {
            element.SetValue(FilterProperty, value);
        }

        private static void AttachFileDialog(TextBox textBox, DependencyPropertyChangedEventArgs args)
        {
            var textBoxParent = textBox.TryFindVisualParent<Panel>();
            if (textBoxParent == null)
            {
                Debug.Print("Failed to attach File Dialog Launching Button Click Handler to Textbox parent panel!");
                return;
            }


            textBoxParent.Loaded += delegate
            {
                var button = textBoxParent.Children.Cast<object>().FirstOrDefault(x => x is Button) as Button;

                //var button = textBoxParent.FindChildren<Button>().FirstOrDefault();
                if (button == null)
                    return;

                var filter = (string)args.NewValue;

                button.Click += (s, e) =>
                {
                    var dlg = new OpenFileDialog { Filter = filter };

                    var result = dlg.ShowDialog();

                    if (result == true)
                    {
                        textBox.Text = dlg.FileName;
                    }
                };
            };
        }
    }
}
