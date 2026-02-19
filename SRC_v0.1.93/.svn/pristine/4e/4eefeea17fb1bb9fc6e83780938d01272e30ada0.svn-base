using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Threading;
using ForeSite.CMF.Entities.Quotations;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF;
using Resolv.CMF.UI.WPF;

namespace ForeSite.Presentation.Controls.EntityEditors
{
    /// <summary>
    /// Interaction logic for QuotationEditor.xaml
    /// </summary>
    public partial class QuotationEditor : EntityEditorBase
    {
        public QuotationEditor()
        {
            InitializeComponent();

            this.IsVisibleChanged += OnIsVisibleChanged;
        }

        private void OnIsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            Debug.Print("QuotationEditor.OnIsVisibleChanged()");
            if (this.IsVisible)
            {
                this.EnsureQuotation();
            }
        }

        protected override void OnEntityEditorTargetChanged(EventArgs e)
        {
            this.RefreshQuotationDisplay();

            // Raise event
            base.OnEntityEditorTargetChanged(e);
        }

        protected override void OnEnvironmentChanged(CMFEnvironment oldEnvironment, CMFEnvironment newEnvironment)
        {
            // STEP 1: Unbind from previous environment + Bind to current environment
                var oldBuildingEnvironment = oldEnvironment as BuildingDesignEnvironment;
                if (oldBuildingEnvironment != null)
                {
                    oldBuildingEnvironment.QuotationInvalidated -= new EventHandler(this.OnQuotationInvalidated);
                    oldBuildingEnvironment.QuotationRefreshed -= new EventHandler(this.OnQuotationRefreshed);
                    oldBuildingEnvironment.QuotationRefreshing -= this.OnQuotationRefreshing;
                }

                var newBuildingEnvironment = newEnvironment as BuildingDesignEnvironment;
                if (newBuildingEnvironment != null)
                {
                    newBuildingEnvironment.QuotationInvalidated += new EventHandler(this.OnQuotationInvalidated);
                    newBuildingEnvironment.QuotationRefreshed += new EventHandler(this.OnQuotationRefreshed);
                    newBuildingEnvironment.QuotationRefreshing += this.OnQuotationRefreshing;
                }

            // STEP 2: Base actions
                base.OnEnvironmentChanged(oldEnvironment, newEnvironment);
        }


        public BuildingDesignEnvironment BuildingEnvironment
        {
            get { return Resolv.Extensions.System.Converters.CastTo<BuildingDesignEnvironment>(this.Environment, false); }
        }

        public Quotation EntityEditorTargetQuotation
        {
            get { return Resolv.Extensions.System.Converters.CastTo<Quotation>(this.EntityEditorTargetEntity, false); }
            set { this.EntityEditorTargetEntity = value; }
        }


        public void RefreshQuotationDisplay(bool refreshLineItems = true)
        {
            QuotationLineItem selectedItem = this.lvwQuotation.SelectedValue as QuotationLineItem;

            if (refreshLineItems)
            {
                this.lvwQuotation.ItemsSource = null;
                this.lvwQuotation.ItemsSource = this.EntityEditorTargetQuotation.ContentList;
            }


            if (this.EntityEditorTargetQuotation.AmountIsValid)
            {
                this.txtPricingTotal.Text = String.Format("Total: {0:C0}", this.EntityEditorTargetQuotation.TotalAmount);
                //this.btPricingRefresh.IsEnabled = false;
                this.lblPricingWorking.Visibility = Visibility.Hidden;
            }
            else
            {
                this.txtPricingTotal.Text = "Refreshing Total ...";
                //this.btPricingRefresh.IsEnabled = true;
            }

            this.lvwQuotation.SelectedValue = selectedItem;
            this.RefreshQuotationLineItemActionButtons();
        }


        public void RefreshQuotationLineItemActionButtons()
        {
            QuotationLineItem selectedLineItem = lvwQuotation.SelectedValue as QuotationLineItem;
            bool validSelection = (selectedLineItem != null);

            btPricingExtrasAdd.IsEnabled = true;
            btPricingExtrasEdit.IsEnabled = validSelection;
            btPricingExtrasRemove.IsEnabled = validSelection;

            btPricingExtrasRemove.Content = (selectedLineItem != null && selectedLineItem.IsExcluded)
                ? "Restore Line"
                : "Remove Line";
        }




        private void OnQuotationRefreshing(object sender, EventArgs eventArgs)
        {
            // Show "Working..." indicator
            this.lblPricingWorking.Visibility = Visibility.Visible;

            System.Windows.Forms.Application.DoEvents();
        }

        private void OnQuotationRefreshed(object sender, EventArgs e)
        {
            this.RefreshQuotationDisplay();
        }

        void OnQuotationInvalidated(object sender, EventArgs e)
        {
            // Refresh Quotation Automatically
            this.EnsureQuotation();
        }


        public void EnsureQuotation()
        {
            if (!this.IsVisible)
                return;

            this.lblPricingWorking.Visibility = Visibility.Visible;
            Dispatcher.BeginInvoke(new Action(this.DoEnsureQuotation), DispatcherPriority.ContextIdle, null);
        }

        private void DoEnsureQuotation()
        {
            if (this.BuildingEnvironment != null &&
                this.BuildingEnvironment.DraftQuotation == this.EntityEditorTargetQuotation)
            {
                this.BuildingEnvironment.EnsureQuotation();
            }
            this.lblPricingWorking.Visibility = Visibility.Hidden;
        }



        #region Event Handlers

        private void lvwQuotation_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            this.RefreshQuotationLineItemActionButtons();
        }


        private void lvwQuotation_OnMouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            this.PricingLineEdit(this.lvwQuotation.SelectedValue as QuotationLineItem, false);
        }

        private void btPricingExtrasAdd_Click(object sender, RoutedEventArgs e)
        {
            // STEP 1: Initialise new item
            QuotationLineItem item = new QuotationLineItem(this.Environment)
            {
                InitialState = ObjectInitState.New,
                Item = this.EntityEditorTargetQuotation.GetUniqueLineItemName("Extras"),
                IsCustom = true,
            };

            // STEP 2: Append item to quotation
            this.EntityEditorTargetQuotation.Content.AppendValue(item, PropertySetArgs.SystemSpecifiedValue);

            // STEP 3: Edit quotation
            EntityEditorWindow.Show(item, typeof(ForeSite.UI.QuotationUI.QuotationLineItemEditor), singleInstanceOnly: true, environmentDisposeOnClose: false, showModal: true);

            // STEP 4: Refresh Quotation
            this.RefreshQuotationDisplay();

        }

        private void btPricingExtrasEdit_Click(object sender, RoutedEventArgs e)
        {
            this.PricingLineEdit(this.lvwQuotation.SelectedValue as QuotationLineItem);
        }

        public void PricingLineEdit(QuotationLineItem item, bool showEmptySelectionErrorMessage = true)
        {
            if (item == null)
            {
                if (showEmptySelectionErrorMessage)
                {
                    MessageBox.Show("Please select a line item before clicking \"edit\".", "Select an Item", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
                return;
            }

            EntityEditorWindow.Show(item, typeof(ForeSite.UI.QuotationUI.QuotationLineItemEditor), singleInstanceOnly: true, environmentDisposeOnClose: false, showModal: true);
        }


        private void btPricingExtrasRemove_Click(object sender, RoutedEventArgs e)
        {
            QuotationLineItem item = this.lvwQuotation.SelectedValue as QuotationLineItem;
            if (item == null)
            {
                MessageBox.Show("Please select a line item before clicking \"remove\".", "Select an Item", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }


            if (!item.IsCustom)
            {
                // System generated quotation line item: Toggle
                item.IsExcluded = !item.IsExcluded;
            }
            else
            {
                // USer-added quotation line item: Remove
                OperationResult deleteResult = this.EntityEditorTargetQuotation.Content.DeleteValue(item, PropertySetArgs.SystemSpecifiedValue);
                if (!deleteResult.IsSuccess())
                {
                    MessageBox.Show("There was an unexpected error trying to remove the line item.", "Could not delete item", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }


            this.RefreshQuotationDisplay();
        }

        #endregion


    }
}
