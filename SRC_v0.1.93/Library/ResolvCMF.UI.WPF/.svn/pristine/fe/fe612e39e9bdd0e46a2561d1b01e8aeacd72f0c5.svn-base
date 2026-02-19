using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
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
using Resolv.CMF.Schema;
using Resolv.CMF.UI;

namespace Resolv.CMF.UI.WPF
{
    public delegate void ContactSelectPopupClickHandler(ContactSelectPopup sender);

    /// <summary>
    /// Interaction logic for SelectContactModal.xaml
    /// </summary>
    public partial class ContactSelectPopup : Popup
    {
        #region Constructors

        public ContactSelectPopup() 
            : base()
        {
            InitializeComponent();
        }

        #endregion // Constructors



        #region properties

        private ValueEditorContactSelector _contactSelector;
        public ValueEditorContactSelector ContactSelector
        {
            get { return _contactSelector; }
            set
            {
                if (_contactSelector == value)
                    return;

                _contactSelector = value;
                this.DataContext = _contactSelector;
            }
        }

        public Entity SelectedEntity
        {
            get { return ctlEntitySelector.SelectedEntity; }
            set { ctlEntitySelector.SelectedEntity = value; }
        }

        public CMFEnvironment Environment
        {
            get { return ctlEntitySelector.Environment; }
            set { ctlEntitySelector.Environment = value; }
        }

        public Guid FilterDomainId
        {
            get { return this.ctlEntitySelector.FilterDomainId; }
            set { this.ctlEntitySelector.FilterDomainId = value; }
        }


        private string _filterContactCategoryNames;
        public string FilterContactCategoryNames
        {
            get { return _filterContactCategoryNames; }
            set
            {
                if (_filterContactCategoryNames == value)
                    return;

                _filterContactCategoryNames = value;

                var criteria = OrderedCollectionPropertyValue.GetFilterExpressionContainingAnyOf(
                    this.Environment.Properties.GetItem(Contact.EntityType.PROPID_Categories),
                    this.Environment.Entities.GetEntitiesByName(this.ctlEntitySelector.FilterDomainId, _filterContactCategoryNames)
                );
                this.ctlEntitySelector.FilterExpression = criteria;
            }
        }


        #endregion



        private void ctlEntitySelector_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            //TODO: Do we want a double click selection?
        }

        private void btCancel_Click(object sender, RoutedEventArgs e)
        {
            this.IsOpen = false;
        }

        private void btSelect_Click(object sender, RoutedEventArgs e)
        {
            //The ContactSelector handles the actual retriving of data and commiting
            this.IsOpen = false;
        }  

    }
}
