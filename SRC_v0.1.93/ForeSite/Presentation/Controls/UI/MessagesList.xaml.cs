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

namespace ForeSite.Presentation.Controls.UI
{
    /// <summary>
    /// Interaction logic for MessagesList.xaml
    /// </summary>
    public partial class MessagesList : UserControl
    {
        public static readonly DependencyProperty MessageCollectionProperty = DependencyProperty.Register(
            name: "Messages", 
            propertyType: typeof(MessageCollection), 
            ownerType: typeof(MessagesList), 
            typeMetadata: new PropertyMetadata((MessageCollection)null, PropertyChangedCallback)
        );

        private static void PropertyChangedCallback(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
        {
            MessagesList owner = dependencyObject as MessagesList;
            if (owner != null)
            {
                owner.lvwItems.ItemsSource = dependencyPropertyChangedEventArgs.NewValue as MessageCollection;
            }
        }


        public MessagesList()
        {
            InitializeComponent();
        }


        public MessageCollection Messages
        {
            get { return (MessageCollection)this.GetValue(MessageCollectionProperty); }
            set { this.SetValue(MessageCollectionProperty, value); }
        }
    }
}
