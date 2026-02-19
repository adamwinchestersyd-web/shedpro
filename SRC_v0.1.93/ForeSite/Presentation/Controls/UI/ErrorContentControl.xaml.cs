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
using System.Windows.Markup;

using System.IO;
using System.Text.RegularExpressions;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.BuildingModel;
using Resolv.Extensions.System;
using Resolv.WPF;

namespace ForeSite.Presentation.Controls.UI
{
    /// <summary>
    /// Interaction logic for ErrorContentControl.xaml
    /// </summary>
    public partial class ErrorContentControl : UserControl
    {
        private const string URIPREFIX_COMPONENT = "component:";


        private ValidationMessage _message;


        public ErrorContentControl()
        {
            InitializeComponent();
        }


        public ErrorsPanel ParentErrorsPanel
        {
            get;
            set;
        }


        public ValidationMessage ValidationMessage
        {
            get { return _message; }
            set
            {
                if (_message == value)
                    return;
                
                // STEP 1: Store reference to message
                    _message = value;

                // STEP 2: Update display
                    if (_message != null)
                    {
                        // Set Rich Text Label and Description
                            //string label = _message.Label.IndexOf("<Hyperlink") != -1
                            //    ? _message.Label // string contains XAML markup. Do not encode special chars
                            //    : _message.Label.XamlEncode();
                            //SetTextBlockParsedContent(errorLabel, label);

                            //string description = _message.Description.IndexOf("<Hyperlink") != -1
                            //    ? _message.Description // string contains XAML markup. Do not encode special chars
                            //    : _message.Description.XamlEncode();
                            //SetTextBlockParsedContent(errorDescription, description);

                            SetTextBlockParsedContent(errorLabel, _message.Label);
                            SetTextBlockParsedContent(errorDescription, _message.Description);

                        // Data Bind list of Solutions
                        solutionsPanel.ItemsSource = _message.Solutions;

                        // Show/Hide Dismiss button based on whether the message is "dismissable"
                        btDismiss.Visibility = (_message.Type == ValidationMessageType.Error) ? Visibility.Collapsed : Visibility.Visible;
                    }
                    else
                    {
                        errorLabel.Text = "";
                        errorDescription.Text = "";
                        solutionsPanel.ItemsSource = null;

                        btDismiss.Visibility = Visibility.Collapsed;
                    }

            }

        }


        private static void SetTextBlockParsedContent(TextBlock textblock, string markup) 
        {
            // STEP 1: Take a shortcut where no XAML is found and simply set unformatted text
                if (!Regex.IsMatch(markup, @"<[A-Za-z\/]+[^>]*>"))       // Regex looks for anything that looks like a tag (< followed immediately by letters or a slash, followed by anything up to a >).
                {
                    textblock.Text = markup;
                    return;
                }

            // STEP 2: Build XAML formatted object graph
                Paragraph xamlContainer = null;
                try
                {
                    StringBuilder sb = new StringBuilder("<?xml version=\"1.0\" encoding=\"utf-8\" ?>\r\n");
                    sb.Append("<Paragraph xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\r\n");
                    sb.Append(markup);
                    sb.Append("</Paragraph>");
                    xamlContainer = DeserializeXaml(sb.ToString()) as Paragraph;
                }
                catch (Exception ex)
                {
                    textblock.Text = String.Format("(XAML Text Parsing Error: \"{0}\")", ex.Message);
                    return;
                }

            // STEP 3: Set rich-text textblock content
                if (xamlContainer != null)
                {
                    // Flush existing content
                    textblock.Inlines.Clear();

                    // Iterate over parsed content, further refine it and append it to the 
                    // texblock's content.
                    Inline[] items = xamlContainer.Inlines.ToArray();
                    foreach (Inline item in items)
                    {
                        // Format hyperlinks
                        Hyperlink itemLink = item as Hyperlink;
                        if (itemLink != null)
                        {
                            // Format Component Links
                            if (itemLink.NavigateUri != null && itemLink.NavigateUri.ToString().StartsWith(URIPREFIX_COMPONENT, StringComparison.OrdinalIgnoreCase))
                            {
                                itemLink.ToolTip = "Highlight the problem component in the drawing";
                            }
                        }

                        // Append item to textblock content
                        textblock.Inlines.Add(item);
                    }

                }
                else
                {
                    // ERROR: Something went wrong with the parsing (or the wrong sort of 
                    //        object was returned). This should never happen
                    textblock.Text = "(ERROR: Could not parse markup)";
                }
                

        }



        private void btDismiss_Click(object sender, RoutedEventArgs e)
        {
            // STEP 1: Check State
                if ((_message == null) || (_message.Environment == null))
                    return;

            // STEP 2: Update environment
                _message.Environment.Building.ValidationMessagesDismissed[_message.Name] = _message.Name;

            // STEP 3: Refresh the parent errors panel
                ParentErrorsPanel.Refresh();
        }






        private static object DeserializeXaml(string xaml)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                // Convert the text into a byte array so that 
                // it can be loaded into the memory stream.
                byte[] bytes = Encoding.UTF8.GetBytes(xaml);

                // Write the XAML bytes into a memory stream.
                stream.Write(bytes, 0, bytes.Length);

                // Reset the stream's current position back 
                // to the beginning so that when it is read 
                // from, the read begins at the correct place.
                stream.Position = 0;

                // Convert the XAML into a .NET object.
                return XamlReader.Load(stream);
            }
        }

        private void solutions_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            // STEP 1: Prevent the event from bubbling higher
                e.Handled = true;

            // STEP 2: Attempt to reference the solution associated with the link
                Hyperlink clickedLink = e.OriginalSource as Hyperlink;
                Solution solution = (clickedLink != null) ? clickedLink.Tag as Solution : null;
                if (solution == null)
                {
                    MessageBox.Show("Could not launch solution. Unable to get reference to clicked solution", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

            // STEP 3: Activate the solution
                solution.Perform();
        }

        private void message_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            // STEP 1: Check State 
                if ((_message == null) || (_message.Environment == null))
                    return;

            // STEP 2: Get references
                BuildingDesignEnvironment env = _message.Environment;
            
                Hyperlink clickedLink = e.OriginalSource as Hyperlink;
                string uri = (clickedLink != null) ? clickedLink.NavigateUri.ToString() : "";

            // STEP 3: Respond to component reference links
                if (uri.StartsWith(URIPREFIX_COMPONENT, StringComparison.OrdinalIgnoreCase))
                {
                    string path = uri.Substring(URIPREFIX_COMPONENT.Length);
                    Component cpo = env.EntityNamespace.GetEntityByName(path) as Component;

                    if (cpo == null)
                    {
                        MessageBox.Show("Could not find the component named in the link");
                        return;
                    }

                    env.RequestSelection(new Component[] { cpo }, null, null);
                    e.Handled = true;
                    return;
                }
        }


    }
}
