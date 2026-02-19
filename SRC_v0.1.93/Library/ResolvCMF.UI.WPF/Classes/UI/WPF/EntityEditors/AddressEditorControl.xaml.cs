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
using Resolv.CMF.Entities;
using Resolv.CMF.UI;
using Resolv.CMF.UI.WPF;
using Resolv.CMF.Entities.Location;


namespace Resolv.CMF.UI.WPF.EntityEditors
{
    /// <summary>
    /// Interaction logic for AddressEditorControl.xaml, leave empty as we are going to 'inject' the
    /// control into another UserControl class, that doesn't contain xaml, so we can inherit from it.
    /// </summary>
    public partial class AddressEditorControl : UserControl
    {
        #region Dependency Properties

        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register("Value", typeof(Address), typeof(AddressEditorControl), new PropertyMetadata(ValuePropertyChanged));



        public static void ValuePropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            var senderNative = sender as AddressEditorControl;
            if (senderNative == null)
                return;

            senderNative.addressEditorController.SourceEntity = e.NewValue as Address;
        }

        #endregion // Dependency Properties

        #region Constructors

        public AddressEditorControl()
        {
            InitializeComponent();
        }

        #endregion // Constructors

        public Address Value
        {
            get { return this.GetValue(ValueProperty) as Address; }
            set { this.SetValue(ValueProperty, value); }
        }



        //#region IPropertyValueEditor Implementation

        //public PropertyValueEditorEntityBinding DataSource
        //{
        //    get
        //    {
        //        throw new NotImplementedException();
        //    }
        //    set
        //    {
        //        throw new NotImplementedException();
        //    }
        //}

        //public bool IsValueChanged
        //{
        //    get { throw new NotImplementedException(); }
        //}

        //public bool IsValueValid
        //{
        //    get { throw new NotImplementedException(); }
        //}

        //public MessageCollection ValidationMessages
        //{
        //    get { throw new NotImplementedException(); }
        //}

        //public event ValueChangedEventHandler ValueChanged;

        //PropertyValue IPropertyValueDisplay.Value
        //{
        //    get
        //    {
        //        throw new NotImplementedException();
        //    }
        //    set
        //    {
        //        throw new NotImplementedException();
        //    }
        //}

        //#endregion // IPropertyValueEditor Implementation
    }
}
