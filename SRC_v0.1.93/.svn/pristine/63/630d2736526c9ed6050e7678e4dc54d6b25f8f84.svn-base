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
using ForeSite.UI;

namespace ForeSite.Presentation.Controls.UI
{
    /// <summary>
    /// Interaction logic for Assistant.xaml
    /// </summary>
    public partial class Assistant : UserControl
    {
        public Assistant()
        {
            InitializeComponent();
        }

        public void SetContent(AssistantContent content)
        {
            FrameworkElement optionsControl = null;
            List<AssistantLink> links = null;

            // STEP 1: Determine whether content has been supplied
                if (content == null)
                {
                    txtTitle.Text = "";
                    infoForm.Content = "";
                }
                else
                {
                    GradientStopCollection bgGdStops = new GradientStopCollection();
                    GradientStopCollection titleGdStops = new GradientStopCollection();
                    switch (content.Style)
                    {
                        case AssistantContentStyle.Warning:
                        case AssistantContentStyle.Error:
                            bgGdStops.Add(new GradientStop(Color.FromRgb(0xFF, 0xFF, 0x66), 0));
                            bgGdStops.Add(new GradientStop(Color.FromRgb(0xFF, 0xFF, 0x00), 1));
                            titleGdStops.Add(new GradientStop(Color.FromRgb(0xFF, 0xFF, 0x66), 0.2));
                            titleGdStops.Add(new GradientStop(Color.FromRgb(0xFF, 0xFF, 0x99), 0.7));
                            titleGdStops.Add(new GradientStop(Color.FromRgb(0xFF, 0xFF, 0xCC), 1));
                            break;

                        case AssistantContentStyle.Normal:
                        default:
                            bgGdStops.Add(new GradientStop(Color.FromRgb(0xC9, 0xED, 0xFF), 0));
                            bgGdStops.Add(new GradientStop(Color.FromRgb(0x9C, 0xDE, 0xFF), 1));
                            titleGdStops.Add(new GradientStop(Color.FromRgb(0xCB, 0xEE, 0xFF), 0.2));
                            titleGdStops.Add(new GradientStop(Color.FromRgb(0xD6, 0xF1, 0xFF), 0.7));
                            titleGdStops.Add(new GradientStop(Color.FromRgb(0xCB, 0xEE, 0xFF), 1));
                            break;
                    }
                    bgGradient.GradientStops = bgGdStops;
                    titleGradient.GradientStops = titleGdStops;

                    txtTitle.Text = content.Title;

                    if (content.Information is string)
                    {
                        TextBlock txt = new TextBlock();
                        txt.Text = (string)content.Information;
                        txt.TextWrapping = TextWrapping.Wrap;
                        infoForm.Content = txt;
                    }
                    else
                    {
                        infoForm.Content = content.Information;
                    }
                    
                    if (content.LinksCount > 0)
                        links = content.Links;

                    optionsControl = content.OptionsControl;
                }

            // STEP 2: Attach options control if provided
                if (optionsControl == null)
                {
                    expOptions.Visibility = Visibility.Collapsed;
                }
                else
                {
                    expOptions.Content = optionsControl;

                    expOptions.IsExpanded = true;
                    expOptions.Visibility = Visibility.Visible;
                }

            // STEP 3: Add links, if provided
                if (links == null)
                {
                    expLinks.Visibility = Visibility.Collapsed;
                }
                else
                {
                    expLinks.Visibility = Visibility.Visible;

                    // TODO: Add code to insert links
                }


        }


        /// <summary>
        /// Attaches event listeners to a specified source
        /// </summary>
        /// <param name="source"></param>
        public void AttachSource(IAssistantSource source)
        {
            source.AssistantContentSet += new AssistantContentSetHandler(source_ContentSet);
        }

        public void DetachSource(IAssistantSource source)
        {
            source.AssistantContentSet -= new AssistantContentSetHandler(source_ContentSet);
        }


        protected void source_ContentSet(object sender, AssistantContentArgs e)
        {
            if (e != null)
                SetContent(e.Content);
            else
                SetContent(null);
        }

    }
}
