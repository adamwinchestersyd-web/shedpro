using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.UI;

namespace Resolv.CMF.UI.WPF.AccessControl
{
    /// <summary>
    /// Interaction logic for LoginForm.xaml
    /// </summary>
    public partial class LoginForm : UserControl, ICMFViewer, INotifyPropertyChanged
    {
        private bool _anonymousLoginIsAllowed;

        private bool _savedLoginIsAllowed;
        private ICMFUserSessonRestoreProvider _savedLoginSessionProvider;


        public LoginForm()
        {
            _anonymousLoginIsAllowed = true;
            _savedLoginIsAllowed = false;
            InitializeComponent();
        }

        public LoginForm(ICMFUserSessonRestoreProvider savedLoginSessionProvider) : this()
        {
            if (savedLoginSessionProvider == null)
                throw new ArgumentNullException("savedLoginSessionProvider");

            this.SavedLoginSessionProvider = savedLoginSessionProvider;
        }


        #region Events

        public event EventHandler Proceed;

        public void OnProceed(EventArgs e)
        {
            EventHandler handler = Proceed;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        #endregion // Events


        #region Public Properties

        public bool AnonymousLoginIsAllowed
        {
            get { return _anonymousLoginIsAllowed; }
            set
            {
                if (value == _anonymousLoginIsAllowed)
                    return;
                
                _anonymousLoginIsAllowed = value;

                if (this.tabAnonymousLogin != null)
                {
                    this.tabAnonymousLogin.Visibility = this.AnonymousLoginTabVisibility;
                }
            }
        }


        
        public ICMFUserSessonRestoreProvider SavedLoginSessionProvider
        {
            get { return _savedLoginSessionProvider; }
            set
            {
                _savedLoginSessionProvider = value;
                
                if (_savedLoginSessionProvider != null)
                {
                    var system = this.Environment.System;

                    Domain domain = null;
                    User user = null;
                    string token;
                    bool tokenIsValid;
                    this.SavedUserLoginSessionIsValid =
                        (system != null) &&
                        CMFUserSession.TryRestoreUserSessionDetails(system, this._savedLoginSessionProvider, out domain, out user, out token, out tokenIsValid) &&
                        tokenIsValid;

                    this.SavedLoginSessionDomain = domain;
                    this.SavedUserLoginSessionUser = user;

                    this.SavedLoginIsAllowed = true;    // Refresh tab visibility

                    this.tcLoginType.SelectedItem = (this.SavedUserLoginSessionIsValid) 
                        ? tabSavedUserLogin 
                        : tabUserLogin;
                } 
                else
                {
                    this.SavedLoginIsAllowed = false;
                }
            }
        }

        public bool SavedLoginIsAllowed
        {
            get { return _savedLoginIsAllowed && (this.SavedLoginSessionProvider != null); }
            set
            {
                if (value == _savedLoginIsAllowed)
                    return;

                _savedLoginIsAllowed = value;

                if (this.tabSavedUserLogin != null)
                {
                    this.tabSavedUserLogin.Visibility = this.SavedUserLoginTabVisibility;
                }
            }
        }

        #endregion


        #region DataBound Properties

        protected Visibility AnonymousLoginTabVisibility
        {
            get
            {
                return this.AnonymousLoginIsAllowed
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }

        protected Visibility SavedUserLoginTabVisibility
        {
            get
            {
                return this.SavedLoginIsAllowed
                    ? Visibility.Visible
                    : Visibility.Collapsed;
            }
        }

        protected bool SavedUserLoginSessionIsValid
        {
            get; private set; 
        }

        private string _savedUserLoginSessionUserDescriptionTemplate;


        private Domain _savedLoginSessionDomain;
        protected Domain SavedLoginSessionDomain
        {
            get { return _savedLoginSessionDomain; }
            private set
            {
                _savedLoginSessionDomain = value;

                RefreshSavedLoginMessage();
            }
        }

        private User _savedUserLoginSessionUser;
        protected User SavedUserLoginSessionUser
        {
            get { return _savedUserLoginSessionUser; }
            private set
            {
                _savedUserLoginSessionUser = value;
                RefreshSavedLoginMessage();
            }
        }

        private void RefreshSavedLoginMessage()
        {
            string domainTitle = this.SavedLoginSessionDomain != null
                                     ? this.SavedLoginSessionDomain.Title
                                     : "the system";

            this.txtSavedUserLoginDescription.Text = (this.SavedUserLoginSessionUser != null)
                ? String.Format(C_SAVEDUSERLOGINDESCRIPTION_VALID_SESSION, domainTitle, this.SavedUserLoginSessionUser.UserIdentifier)
                : C_SAVEDUSERLOGINDESCRIPTION_INVALID_SESSION;
        }

        private const string C_SAVEDUSERLOGINDESCRIPTION_VALID_SESSION = "Click Continue below to log in to {0} as \"{1}\".\r\n\r\nTo clear these saved login details, sign in as any user on the next tab and ensure that the \"Remember me\" box is un-ticked.";
        private const string C_SAVEDUSERLOGINDESCRIPTION_INVALID_SESSION = "There is no previously saved login.\r\n\r\nSign in with your username and password and select \"Remember Me\" if you wish to log in with a single click next time.";

        #endregion



        #region Result Properties

        public CMFUserSession LoginUserSession { get; protected set; }

        public Result LoginResult { get; protected set; }

        #endregion // Result Properties

        
        
        #region ICMFViewer Implementation

        public CMFEnvironment Environment
        {
            get { return (this.cboDomain != null) ? this.cboDomain.Environment : null; }
            set
            {
                if (this.cboDomain.Environment == value)
                    return;

                this.cboDomain.Environment = value;
            }
        }

        public bool EnvironmentDisposeOnClose
        {
            get { return false; }
            set { throw new NotSupportedException("Cannot set EnvironmentDisposeOnClose for Login Form"); }
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return false; }
        }

        public bool CMFViewerClose(bool forceClose)
        {
            return this.cboDomain.CMFViewerClose(forceClose);
        }

        private void cboDomain_SelectedEntityChanged(object sender, EventArgs e)
        {
            // Do nothing
        }

        #endregion // ICMFViewer Implementation




        #region Event Handlers

        private void btContinue_Click(object sender, RoutedEventArgs e)
        {
            // Attempt to validate user login details
                var loginTypeTab = tcLoginType.SelectedItem as TabItem;
                string loginType = (loginTypeTab != null && (loginTypeTab.Tag != null)) 
                    ? loginTypeTab.Tag.ToString() 
                    : "";
                

                switch (loginType)
                {
                    case "SavedUserLogin":
                        {
                            var restoreProvider = this.SavedLoginSessionProvider;
                            if (restoreProvider != null)
                            {
                                CMFUserSession userSession;
                                Result loginResult = CMFUserSession.TryRestoreUserSession(this.Environment.System, this.SavedLoginSessionProvider, out userSession);
                                this.LoginResult = loginResult;
                                this.LoginUserSession = userSession;
                            }
                            else
                            {
                                string errorMessage = (this.AnonymousLoginIsAllowed) 
                                    ? "There is no previous login session to restore. You must log in with your user name and password, or log in anonymously." 
                                    : "There is no previous login session to restore. You must log in with your user name and password.";

                                this.LoginResult = new Result(OperationResult.Failure, MessageType.ValidationError, "No saved login", errorMessage, "ERR.LOGIN.RESTORE.NOPREVIOUSSESSION");
                                this.LoginUserSession = null;
                            }

                            this.OnProceed(EventArgs.Empty);
                        }
                        return;  

                    case "UserLogin":
                        {
                            var loginDomain = this.cboDomain.SelectedEntity;
                            if (loginDomain == null)
                            {
                                this.LoginUserSession = null;
                                this.LoginResult = new Result(OperationResult.Failure, MessageType.ValidationError, "Login Failed", "You must select a domain to log in to", "ERR.LOGIN.NOLOGINDOMAIN");
                                this.OnProceed(EventArgs.Empty);
                                return;
                            }

                            CMFUserSession userSession;
                            Result loginResult = CMFUserSession.TryNewUserSession(this.Environment.System,
                                                                                  this.cboDomain.SelectedEntity.Id,
                                                                                  this.txtUserIdentifier.Text,
                                                                                  this.txtPassword.Password, out userSession);

                            // Save session if allowed / requested
                            if (this.SavedLoginIsAllowed && loginResult.IsSuccess())
                            {
                                if (this.chkRememberMe.IsChecked.HasValue && this.chkRememberMe.IsChecked.Value)
                                {
                                    userSession.Save(this.SavedLoginSessionProvider);    
                                } else
                                {
                                    CMFUserSession.ClearSavedSession(this.SavedLoginSessionProvider);
                                }
                                
                            }

                            this.LoginResult = loginResult;
                            this.LoginUserSession = userSession;
                        }
                        this.OnProceed(EventArgs.Empty);
                        return;


                    case "AnonymousLogin":
                        {
                            this.LoginUserSession = new CMFUserSession(this.Environment.System, User.AnonymousUserId);
                            this.LoginResult = new Result(OperationResult.Success);
                        }
                        this.OnProceed(EventArgs.Empty);
                        return;  

                    default:
                        this.LoginUserSession = null;
                        this.LoginResult = new Result(OperationResult.Failure, MessageType.SystemError, "Internal Error", "Internal Error: Login Form not correctly initialised. Unknown login method.", "ERR.CRITICAL.NOLOGINMETHOD");
                        return;
                }

        }

        private void btCancel_Click(object sender, RoutedEventArgs e)
        {
            this.LoginUserSession = null;
            this.LoginResult = new Result(OperationResult.Failure | OperationResult.Cancelled);
            this.OnProceed(EventArgs.Empty);
        }

        #endregion // Event Handlers


        #region Implementation of INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }
        protected void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = this.PropertyChanged;
            if (handler != null)
                handler(this, e);
        }

        #endregion
    }
}
