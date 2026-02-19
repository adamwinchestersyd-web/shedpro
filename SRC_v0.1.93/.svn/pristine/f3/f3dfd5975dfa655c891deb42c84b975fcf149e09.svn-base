using System;

namespace ForeSite.Presentation.Wizards.Common
{
    /// <summary>
    /// Interaction logic for CustomerCreate.xaml
    /// </summary>
    public partial class BuildingDetailsPage : WizardPage
    {
        public BuildingDetailsPage(BuildingDetailsViewModel model, string key, string title = "") 
            : base(model, key)
        {
            // Initialise component (required by WPF)
            this.InitializeComponent();

            // Override XAML title
            if (!String.IsNullOrEmpty(title))
                this.Title = title;

            RefreshPreviewImage();
        }


        public override bool ContentCanScroll
        {
            get { return true; }
        }

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);

            SetEnvironment();
        }


        protected override void OnDataContextSet(WizardPageViewModel model)
        {
            base.OnDataContextSet(model);

            model.PropertyChanged += model_PropertyChanged;

            SetEnvironment();
        }


        private void SetEnvironment()
        {
            var wizardModel = this.WizardViewModel;

            if (cboWindcode != null)
            {
                cboWindcode.SelectedEntity = this.PageViewModelNative.WindCode;
                cboWindcode.Environment = (wizardModel != null) ? wizardModel.Environment : null;
            }
        }


        void model_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == "BuildingPreviewImage")
            {
                RefreshPreviewImage();
            }
        }

        public BuildingDetailsViewModel PageViewModelNative
        {
            get { return this.PageViewModel as BuildingDetailsViewModel; }
        }

        private void RefreshPreviewImage()
        {
            pnlPreview.Children.Clear();

            if (this.PageViewModelNative == null)
                return;

            var images = this.PageViewModelNative.BuildingPreviewImage;
            if (images == null)
                return;

            foreach (System.Windows.Controls.Image image in images )
            {
                pnlPreview.Children.Add(image);
            }
        }
    }
}
