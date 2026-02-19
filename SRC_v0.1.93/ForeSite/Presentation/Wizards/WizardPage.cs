using System.Windows.Controls;


namespace ForeSite.Presentation.Wizards
{
    public class WizardPage : Page
    {
        private WizardPageViewModel _model;

        public WizardPage() 
            : base()
        {
        }

        protected WizardPage(WizardPageViewModel model, string key) 
            : base()
        {
            this.PageViewModel = model;
            this.Key = key;
        }

        public string Key { get; set; }

        public virtual bool ContentCanScroll
        {
            get { return false; }
        }


        /// <summary>
        /// Gets or sets a reference to the view model for this (individual) page
        /// </summary>
        public WizardPageViewModel PageViewModel
        {
            get { return _model; }
            set
            {
                if (_model == value)
                    return;

                _model = value;
                this.OnDataContextSet(_model);
            }
        }

        /// <summary>
        /// Gets a reference to the overall (parent) wizard model
        /// </summary>
        public WizardViewModel WizardViewModel
        {
            get
            {
                if (this.PageViewModel == null)
                    return null;

                return this.PageViewModel.ModelNative;
            }
        }

        protected virtual void OnDataContextSet(WizardPageViewModel model)
        {
            this.DataContext = model;
        }
    }
}
