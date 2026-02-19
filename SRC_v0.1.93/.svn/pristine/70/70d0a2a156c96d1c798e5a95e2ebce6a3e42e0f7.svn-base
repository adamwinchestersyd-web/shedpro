using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using ForeSite.Presentation.Wizards.Common;
using ForeSite.UI;

namespace ForeSite.Presentation.Wizards
{
    /// <summary>
    /// Interaction logic for ProjectWizard.xaml
    /// </summary>
    public partial class WizardFrame : UserControl, IAssistantSource
    {
        #region Field and Constant Declarations

        private WizardViewModel _model;

        #endregion // Field and Constant Declarations



        #region Events

        public event EventHandler WizardFinished;
        public event EventHandler WizardCancelled;

        #endregion // Events



        #region Constructors

        public WizardFrame(WizardViewModel model)
        {
            this.Model = model;

            InitializeComponent();
        }

        #endregion // Constructors


        
        #region Public Properties


        public WizardViewModel Model
        {
            get { return _model; }
            protected set
            {
                if (_model == value)
                    return;

                // Unsubsribe from old model events
                if (_model != null)
                {
                    _model.PropertyChanged -= new System.ComponentModel.PropertyChangedEventHandler(_model_PropertyChanged);
                    _model.AssistantContentSet -= new AssistantContentSetHandler(_model_AssistantContentSet);
                    _model.WizardCancelled -= new EventHandler(_model_WizardCancelled);
                    _model.WizardFinished -= new EventHandler(_model_WizardFinished);
                }

                _model = value;

                // Subscribe to current model events
                if (_model != null)
                {
                    _model.PropertyChanged += new System.ComponentModel.PropertyChangedEventHandler(_model_PropertyChanged);
                    _model.AssistantContentSet += new AssistantContentSetHandler(_model_AssistantContentSet);
                    _model.WizardCancelled += new EventHandler(_model_WizardCancelled);
                    _model.WizardFinished += new EventHandler(_model_WizardFinished);
                }

                // Set Data Context to the ViewModel
                this.DataContext = _model;

                // Navigate to current page in model
                _showModelCurrentPage();
            }
        }

        void _model_WizardFinished(object sender, EventArgs e)
        {
            OnWizardFinished(new EventArgs());
        }

        void _model_WizardCancelled(object sender, EventArgs e)
        {
            OnWizardCancelled(new EventArgs());
        }

        void _model_AssistantContentSet(object sender, AssistantContentArgs e)
        {
            // Bubble event
            OnAssistantContentSet(e);
        }

        void _model_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "CurrentPage":
                    _showModelCurrentPage();
                    return;
            }
        }

        void _showModelCurrentPage()
        {
            if (frameMain == null)
                return;

            this.CurrentPage = (this.Model != null) ? this.Model.CurrentPage : null;

            //if (this.Model == null) 
            //{
            //    frameMain.Navigate(null);
            //    this.txtStepTitle.Text = "";
            //    this.txtTitle.Text = "Wizard";
            //}
            //else 
            //{
            //    if (this.Model.CurrentPage != null) {
            //        frameMain.Navigate(this.Model.CurrentPage);
            //        this.txtStepTitle.Text = this.Model.CurrentPage.Title;
            //        this.txtTitle.Text = this.Model.Title;
            //    }
            //    //frameMain.Navigate(new Uri(@"pack://application:,,,/ForeSite;component/Presentation/DocumentControls/ProjectWizard/Pages/ContactNewOrExisting.xaml"));
            //    //frameMain.Navigate(new Pages.TestPage(new ContactNewOrExistingViewModel(this.Model)));
            //}
        }


        private WizardPage _currentPage;
        protected WizardPage CurrentPage
        {
            get { return _currentPage; }
            set
            {
                if (_currentPage == value)
                    return;

                var previousPageFrame = GetFrameFor(this._currentPage);
                var newPageFrame = GetFrameFor(value);
                if (previousPageFrame == null || newPageFrame == null)
                    return;

                if (previousPageFrame != newPageFrame)
                {
                    previousPageFrame.Navigate(null);
                }

                this._currentPage = value;

                newPageFrame.Navigate(this._currentPage);
                this.txtStepTitle.Text = (this._currentPage != null) ? this._currentPage.Title : "";
                this.txtTitle.Text = (this.Model != null) ? this.Model.Title : "";

                this.CurrentPageFrame = newPageFrame;
            }
        }

        public bool ContentCanScroll
        {
            get { return this.CurrentPage != null && this.CurrentPage.ContentCanScroll; }
        }

        private Frame _currentPageFrame;
        protected Frame CurrentPageFrame
        {
            get { return this._currentPageFrame; }
            set
            {
                // STEP 1: Abort if not initialised
                    if (this.frameMain == null || this.frameMainScrolling == null || this.frameMainScrollingBorder == null)
                        return;

                // STEP 2: Validate argument              
                    if (value != null && value != this.frameMain && value != this.frameMainScrolling)
                    {
                        throw new ArgumentOutOfRangeException("value", "Unrecognised CurrentPageFrame in WizardFrame control");
                    }

                // STEP 3: ABORT if no change
                    if (this._currentPageFrame == value)
                        return;

                // STEP 4: Store reference
                    this._currentPageFrame = value;

                // STEP 5: Set control visibility
                    this.frameMain.Visibility = (_currentPageFrame == this.frameMain) ? Visibility.Visible : Visibility.Hidden;
                    this.frameMainScrolling.Visibility = (this._currentPageFrame == this.frameMainScrolling) ? Visibility.Visible : Visibility.Hidden;
                    this.frameMainScrollingBorder.Visibility = (this._currentPageFrame == this.frameMainScrolling) ? Visibility.Visible : Visibility.Hidden;
            }
        }

        protected Frame GetFrameFor(WizardPage content)
        {
            return (content != null && content.ContentCanScroll) ? this.frameMainScrolling : this.frameMain;
        }



        #endregion // Public Properties


        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);

            _showModelCurrentPage();
        }




        private void btCancel_Click(object sender, RoutedEventArgs e)
        {
            if (this.Model != null)
                this.Model.Cancel();
        }

        private void btBack_Click(object sender, RoutedEventArgs e)
        {
            if (this.Model != null)
                this.Model.GoToPreviousPage();
        }

        private void btNext_Click(object sender, RoutedEventArgs e)
        {
            if (this.Model != null)
                this.Model.GoToNextPage();
        }

        private void btFinish_Click(object sender, RoutedEventArgs e)
        {
            if (this.Model != null)
                this.Model.Finish();
        }




        protected virtual void OnWizardFinished(EventArgs e)
        {
            EventHandler handler = WizardFinished;
            if (handler != null) handler(this, e);
        }

        protected virtual void OnWizardCancelled(EventArgs e)
        {
            EventHandler handler = WizardCancelled;
            if (handler != null) handler(this, e);
        }





        #region IAssistantSource Members

        public event AssistantContentSetHandler AssistantContentSet;

        protected void OnAssistantContentSet(AssistantContentArgs e)
        {
            AssistantContentSetHandler handler = AssistantContentSet;
            if (handler != null) handler(this, e);
        }

        #endregion // IAssistantSource Members


    }


    #region Supporting Types

    /// <summary>
    /// Converts a boolean property into a visiblility (visible, or hidden/collapsed if false). The value 
    /// for false can be specified as a parameter (hidden, or collapsed). Defaults to collapsed.
    /// </summary>
    public class BooleanVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Ensure value is boolean
            var bValue = System.Convert.ToBoolean(value);

            // Get parameter
            string sParameter = (parameter != null) ? parameter.ToString() : "";

            // RETURN: Visible, or Hidden/Collapsed depending on parameter
            return bValue 
                ? Visibility.Visible 
                : (sParameter.ToLower() == "hidden" ? Visibility.Hidden : Visibility.Collapsed);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();

            // Get IsChecked state
            //var valueNative = (Visibility)((value != null) ? System.Convert.ToInt32(value) : 0);

            // Return TRUE for visible / FALSE for hidden/collapsed
            //return (valueNative == Visibility.Visible) ? true : false;
        }
    }

    /// <summary>
    /// Converts a boolean property into a visiblility (visible if false, or hidden/collapsed if true). This 
    /// converter works in the "opposite" way to the BooleanVisibilityConverter The value 
    /// for true can be specified as a parameter (hidden, or collapsed). Defaults to collapsed.
    /// </summary>
    public class BooleanVisibilityNegatedConverter : IValueConverter
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter">should be a string containing "Hidden" or "Collapsed" depending on the desired hiding behaviour</param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Ensure value is boolean
            var bValue = System.Convert.ToBoolean(value);

            // Get parameter
            string sParameter = (parameter != null) ? parameter.ToString() : "";

            // RETURN: Visible, or Hidden/Collapsed depending on parameter
            return bValue
                       ? (sParameter.ToLower() == "hidden" ? Visibility.Hidden : Visibility.Collapsed)
                       : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();

            // Get IsChecked state
            //var valueNative = (Visibility)((value != null) ? System.Convert.ToInt32(value) : 0);

            // Return TRUE for visible / FALSE for hidden/collapsed
            //return (valueNative == Visibility.Visible) ? true : false;
        }
    }

    ///// <summary>
    ///// Shows or hides the continue button depending on whether the wizard is at the last page
    ///// </summary>
    //public class ContinueButtonVisibilityConverter : IValueConverter
    //{
    //    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    //    {
    //        // Default result
    //        Visibility result = Visibility.Visible;

    //        var model = value as WizardViewModel;
    //        if (model != null)
    //        {
    //            result = model.IsAtLastPage ? Visibility.Collapsed : Visibility.Visible;
    //        }

    //        return result;
    //    }

    //    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    //    {
    //        throw new NotSupportedException();
    //    }
    //}

    #endregion // Supporting Types
}
