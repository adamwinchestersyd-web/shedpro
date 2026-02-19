using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using ForeSite.UI;
using Resolv.CMF;

namespace ForeSite.Presentation.Wizards
{
    public class WizardPageChangeArgs : EventArgs
    {
        public WizardPageChangeArgs(string previousPageKey, string newPageKey)
        {
            this.PreviousPageKey = previousPageKey;
            this.NewPageKey = newPageKey;
        }

        public string PreviousPageKey { get; private set; }

        public string NewPageKey { get; private set; }
    }

    public class WizardPageChangingArgs : WizardPageChangeArgs
    {
        public WizardPageChangingArgs(string previousPageKey, string newPageKey) 
            : base(previousPageKey, newPageKey)
        {
            
        }

        public bool Cancel { get; set; }
    }

    public delegate void WizardPageChangedEventHandler(object sender, WizardPageChangeArgs e);
    public delegate void WizardPageChangingEventHandler(object sender, WizardPageChangingArgs e);



    public abstract class WizardViewModel : INotifyPropertyChanged , IAssistantSource
    {
        public const string C_PAGEKEY_UNKNOWN = "?";

        public event PropertyChangedEventHandler PropertyChanged;
        public event EventHandler WizardFinished;
        public event EventHandler WizardCancelled;
        public event WizardPageChangedEventHandler WizardPageChanged;
        public event WizardPageChangingEventHandler WizardPageChanging;



        private bool _canGoToPreviousPage;
        private bool _canGoToNextPage;
        private bool _canFinish;

        private readonly List<string> _pagesVisited = new List<string>();
        private readonly Dictionary<string, WizardPage> _pagesLoaded = new Dictionary<string, WizardPage>();
        private WizardPage _currentPage;

        protected WizardViewModel(CMFEnvironment environment, string title)
        {
            this.Title = title;
            this.Environment = environment;
        }


        #region Public Properties

        /// <summary>
        /// Gets / sets the CMF Environment used for creating entities
        /// </summary>
        public CMFEnvironment Environment { get; protected set; }


        /// <summary>
        /// Gets / sets the display title. This may be shown to users by the Wizard 
        /// Frame control using this model
        /// </summary>
        public string Title { get; set; }


        /// <summary>
        /// Gets the current Wizard Page
        /// </summary>
        public WizardPage CurrentPage
        {
            get { return _currentPage; }
            protected set 
            {
                // STEP 1: Abort if nothing to do
                    if (_currentPage == value)
                        return;

                // STEP 2: RAISE WizardPageChanging event, and allow handler(s) to cancel navigation
                    string previousPageKey = this.CurrentPageKey;
                    WizardPageChangingArgs changingArgs = new WizardPageChangingArgs(previousPageKey, value.Key);
                    this.OnWizardPageChanging(changingArgs);
                    if (changingArgs.Cancel)
                    {
                        // ABORT
                        return;
                    }


                // STEP 3: Detach event listeners from previous page
                    if ((_currentPage != null) && (_currentPage.PageViewModel != null))
                    {
                        _currentPage.PageViewModel.AssistantContentSet -= this.OnCurrentPageAssistantContentSet;
                        _currentPage.PageViewModel.IsValidChanged -= this.OnCurrentPageIsValidChanged;
                        _currentPage.PageViewModel.OnPageLeave();
                    }

                // STEP 4: Store new page reference
                    this._currentPage = value;

                // STEP 5: Attach event listeners to current page
                    if ((_currentPage != null) && (_currentPage.PageViewModel != null))
                    {
                        _currentPage.PageViewModel.AssistantContentSet += this.OnCurrentPageAssistantContentSet;
                        _currentPage.PageViewModel.IsValidChanged += this.OnCurrentPageIsValidChanged;
                        _currentPage.PageViewModel.OnPageEnter();
                    }

                // STEP 6: Maintain a list of pages visited, in order of visitation
                    if (_currentPage != null)
                    {
                        int idx = _pagesVisited.IndexOf(_currentPage.Key);
                        if ((idx > -1) && (idx < _pagesVisited.Count - 1))
                        {
                            // We have re-visited a page in the "history". Remove all pages ahead of it in the history
                            _pagesVisited.RemoveRange(idx + 1, (_pagesVisited.Count - idx - 1));

                        } else if (idx == -1)
                        {
                            // We have visited a new page. Append to the "history"
                            _pagesVisited.Add(_currentPage.Key);
                        }
                    }

                // STEP 7: Notify listeners that CurrentPage has changed
                    OnPropertyChanged("CurrentPage");
                    OnPropertyChanged("CurrentPageKey");
                    OnPropertyChanged("IsAtLastPage");
                    OnPropertyChanged("IsAtFirstPage");

                // STEP 8: Refresh CanNavigate... properties
                    RefreshNavigationState();

                // STEP 9: Notify listeners that page has changed
                    this.OnWizardPageChanged(new WizardPageChangeArgs(previousPageKey, this.CurrentPageKey));
            }
        }




        public void GoToStartPage()
        {
            this.CurrentPageKey = this.StartPageKey;
        }


        /// <summary>
        /// Gets, or sets the current wizard page Key. Changing this property will load a 
        /// new instance of the specified page.
        /// </summary>
        public string CurrentPageKey
        {
            get { return this.CurrentPage != null ? this.CurrentPage.Key : ""; }
            set 
            {
                // STEP 1: Get an instance of the specified page, either as new instance, or previously used instance
                    WizardPage page;
                    if (!this._pagesLoaded.TryGetValue(value, out page))        // Attempt to get cached instance
                    {
                        // 1a) Attempt to instantiate specified page
                        page = this.DoInitializePage(value);
                        if (page == null)
                            throw new ArgumentException(String.Format("The specified page key \"{0}\" was not recognised", value));

                        // 1b) Store reference for re-use later
                            //this._pagesLoaded.Add(page.Key, page);  // Caching disabled for testing
                    }

                // STEP 2: Set current page (this will raise a change event, which should be detected by the UI and 
                //         passed on to whatever control is used to display pages)
                    this.CurrentPage = page;
            }
        }


        public bool CanGoToPreviousPage
        {
            get { return _canGoToPreviousPage; }
            protected set
            {
                if (_canGoToPreviousPage == value)
                    return;

                _canGoToPreviousPage = value;
                OnPropertyChanged("CanGoToPreviousPage");
            }
        }


        public bool CanGoToNextPage
        {
            get { return _canGoToNextPage; }
            protected set
            {
                if (_canGoToNextPage == value)
                    return;

                _canGoToNextPage = value;
                OnPropertyChanged("CanGoToNextPage");
            }
        }

        
        public bool CanFinish
        {
            get { return _canFinish; }
            protected set
            {
                if (_canFinish == value)
                    return;

                _canFinish = value;
                OnPropertyChanged("CanFinish");
            }
        }

        #endregion // Public Properties



        #region Public Methods

        public bool GoToPreviousPage()
        {
            // STEP 1: Ensure we can go to the next page
                if (!this.CanGoToPreviousPage)
                    return false;

            // STEP 2: Commit values from current page (if valid)
                if ((this.CurrentPage.PageViewModel != null) && (this.CurrentPage.PageViewModel.IsValid))
                {
                    this.CurrentPage.PageViewModel.UpdateWizardModel();
                }

            // STEP 3: Set previous page as current
                this.CurrentPageKey = DoGetPreviousPageKey();

            // RETURN: Success
            return true;
        }

        public bool GoToNextPage()
        {
            // STEP 1: Ensure we can go to the next page
                if (!this.CanGoToNextPage)
                    return false;

            // STEP 2: Commit values from current page
                if (!this.CurrentPage.PageViewModel.UpdateWizardModel())
                    return false;

            // STEP 3: Set next page as current
                this.CurrentPageKey = DoGetNextPageKey();

            // RETURN: Success
            return true;
        }

        public bool Finish()
        {
            // STEP 1: Ensure that we can finish
                if (!this.CanFinish)
                    return false;

            // STEP 2: Perform finish
                if (!this.DoFinish())
                    return false;

            // STEP 3: RAISE Finished event
                this.OnWizardFinished(new EventArgs());

            // RETURN: Success
            return true;
        }

        public bool Cancel()
        {
            // STEP 1: RAISE Cancelled event / perform custom actions
                this.OnWizardCancelled(new EventArgs());

            // RETURN: Success
            return true;
        }

        #endregion // Public Methods



        #region Implementation Details

        protected virtual string DoGetPreviousPageKey()
        {
            if (_pagesVisited.Count <= 1)
                return "";  // There is no previous page

            // RETURN: Page second from last in the "history"
            return _pagesVisited[_pagesVisited.Count - 2];
        }

        /// <summary>
        /// Returns the key of the next page in the sequence. If the wizard branches then 
        /// this may depend on user selected values in the model.
        /// </summary>
        /// <returns></returns>
        protected virtual string DoGetNextPageKey()
        {
            if (String.IsNullOrEmpty(this.CurrentPageKey))
                return C_PAGEKEY_UNKNOWN;

            throw new InvalidOperationException(String.Format("Wizard is currently at an unexpected page (\"{0}\"). Cannot determine the next page.", this.CurrentPageKey));
        }


        /// <summary>
        /// Returns TRUE if it is possible to navigate to the next page (i.e. there is a next 
        /// page, and the current page has all required input)
        /// </summary>
        /// <returns></returns>
        protected virtual bool GetCanGoToNextPage()
        {
            // STEP 1: Ensure there is a next page
                if (this.IsAtLastPage)
                    return false;

            // STEP 2: Only allow moving forward if current page is valid
                if ((this.CurrentPage == null) || (this.CurrentPage.PageViewModel == null))
                    return false;

                if (!this.CurrentPage.PageViewModel.IsValid)
                    return false;

            // STEP 3: Ensure next page is not "unknown"
                return (this.DoGetNextPageKey() != C_PAGEKEY_UNKNOWN);
        }

        /// <summary>
        /// Returns TRUE if it is possible to navigate to the previous page
        /// </summary>
        /// <returns></returns>
        protected virtual bool GetCanGoToPreviousPage()
        {
            // STEP 1: Ensure there is a previous page
                return !String.IsNullOrEmpty(DoGetPreviousPageKey());
        }

        /// <summary>
        /// Returns TRUE if it is possible to complete the wizard (i.e. all required input 
        /// has been provided). This is not mutually exclusive with CanGoToNextPage as some 
        /// wizards may allow early finishing, with optional additional steps.
        /// </summary>
        /// <returns></returns>
        public abstract bool DoGetCanFinish();


        public virtual bool IsAtFirstPage
        {
            get
            {
                // Default Implementation: Start page is first page
                return this.CurrentPageKey == this.StartPageKey;
            }
        }

        /// <summary>
        /// Returns TRUE if the current page is the last page in the wizard (multiple 
        /// pages may be the last page if the wizard branches into different paths)
        /// </summary>
        public virtual bool IsAtLastPage
        {
            get
            {
                // DEFAULT IMPLEMENTATION: Check that there is a next page key returned.
                if (String.IsNullOrEmpty(this.CurrentPageKey))
                    return false;

                var nextPageKey = this.DoGetNextPageKey();
                return String.IsNullOrEmpty(nextPageKey);
            }
        }


        /// <summary>
        /// Initialise the requested page
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        protected abstract WizardPage DoInitializePage(string key);


        /// <summary>
        /// Perform final actions on closing the wizard (as finished, rather than cancelled)
        /// </summary>
        /// <returns></returns>
        protected abstract bool DoFinish();



        /// <summary>
        /// Gets the key of the first (start) page
        /// </summary>
        public abstract string StartPageKey { get; }

        #endregion // Implementation Details



        #region Internal Methods

        protected T GetCurrentPageViewModelAs<T>() 
            where T : WizardPageViewModel
        {
            if (this.CurrentPage == null)
                throw new InvalidOperationException("Cannot get current page view model. There is no current page!");

            if (this.CurrentPage.PageViewModel == null)
                throw new InvalidOperationException("Cannot get current page view model. The current page has no ViewModel set!");

            var result = this.CurrentPage.PageViewModel as T;
            if (result == null)
                throw new Exception("Configuration Error: Unexpected view model type in current page");

            return result;
        }

        protected T GetCurrentPageAs<T>() 
            where T : WizardPage
        {
            if (this.CurrentPage == null)
                throw new InvalidOperationException("Cannot get current page as type. There is no current page");

            var result = this.CurrentPage as T;
            if (result == null)
                throw new Exception("Configuration Error: Unexpected type of current page");

            return result;
        }

        protected void RefreshNavigationState()
        {
            this.CanFinish = this.DoGetCanFinish();
            this.CanGoToNextPage = this.GetCanGoToNextPage();
            this.CanGoToPreviousPage = this.GetCanGoToPreviousPage();
        }

        #endregion // Internal Methods


        #region Event Handlers and Invocators

        private void OnCurrentPageAssistantContentSet(object sender, AssistantContentArgs e)
        {
            // Bubble Event
            OnAssistantContentSet(e);
        }

        void OnCurrentPageIsValidChanged(object sender, EventArgs e)
        {
            RefreshNavigationState();
        }

        protected void OnPropertyChanged(string propertyName)
        {
            if (this.PropertyChanged == null)
                return;

            this.PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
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

        protected virtual void OnWizardPageChanging(WizardPageChangingArgs e)
        {
            var handler = this.WizardPageChanging;
            if (handler != null) handler(this, e);
        }

        protected virtual void OnWizardPageChanged(WizardPageChangeArgs e)
        {
            var handler = this.WizardPageChanged;
            if (handler != null) handler(this, e);
        }

        #endregion // Event Handlers and Invocators



        #region IAssistantSource Members

        public event AssistantContentSetHandler AssistantContentSet;

        protected void OnAssistantContentSet(AssistantContentArgs e)
        {
            AssistantContentSetHandler handler = AssistantContentSet;
            if (handler != null) handler(this, e);
        }

        protected void SetAssistantContent(AssistantContent content, AssistantContentPriority priority = AssistantContentPriority.Optional)
        {
            OnAssistantContentSet(new AssistantContentArgs(content, priority));
        }

        protected void SetAssistantContent(string title, object information, FrameworkElement optionsControl = null, AssistantContentPriority priority = AssistantContentPriority.Optional)
        {
            OnAssistantContentSet(
                new AssistantContentArgs(
                    new AssistantContent(title, information, optionsControl), 
                    priority
                )
            );
        }

        #endregion // IAssistantSource Members
    }
}

