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
using System.Windows.Shapes;

namespace Resolv.CMF.UI.WPF.AccessControl
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window, ICMFViewer
    {
        public LoginWindow()
        {
            InitializeComponent();
        }


        #region Public Properties

        public FrameworkElement Banner
        {
            get { return this.ctlBanner.Content as FrameworkElement; }
            set { this.ctlBanner.Content = value; }
        }

        public bool AnonymousLoginIsAllowed
        {
            get { return this.ctlLoginForm.AnonymousLoginIsAllowed; }
            set { this.ctlLoginForm.AnonymousLoginIsAllowed = value; }
        }

        public bool SavedLoginIsAllowed
        {
            get { return this.ctlLoginForm.SavedLoginIsAllowed; }
            set { this.ctlLoginForm.SavedLoginIsAllowed = value; }
        }

        public ICMFUserSessonRestoreProvider SavedLoginSessionProvider
        {
            get { return this.ctlLoginForm.SavedLoginSessionProvider; }
            set { this.ctlLoginForm.SavedLoginSessionProvider = value; }
        }


        #region Result Properties

        public CMFUserSession LoginUserSession { get { return this.ctlLoginForm.LoginUserSession; } }

        public Result LoginResult { get { return this.ctlLoginForm.LoginResult; } }

        #endregion // Result Properties

        #endregion // Public Properties

        public CMFSystem CmfSystem
        {
            get
            {
                var environment = this.Environment;
                return (environment != null) ? environment.System : null;
            }
            set
            {
                this.Environment = (value != null) ? value.Global : null;
            }
        }



        #region ICMFViewer Implementation

        public CMFEnvironment Environment
        {
            get { return this.ctlLoginForm.Environment; }
            set { this.ctlLoginForm.Environment = value; }
        }

        public bool EnvironmentDisposeOnClose
        {
            get { return false; }
            set
            {
                throw new NotSupportedException("Cannot set EnvironmentDisposeOnClose for Login Window");
            }
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return false; }
        }

        public bool CMFViewerClose(bool forceClose)
        {
            return this.ctlLoginForm.CMFViewerClose(forceClose);
        }

        #endregion // ICMFViewer Implementation



        #region Event Handlers

        protected override void OnInitialized(EventArgs e)
        {
            // STEP 1: Delegate to base class
            base.OnInitialized(e);

            // STEP 2: Connect event handlers for hosted LoginForm
            this.ctlLoginForm.Proceed += new EventHandler(OnLoginFormProceed);

        }


        void OnLoginFormProceed(object sender, EventArgs e)
        {
            var loginResult = this.LoginResult;

            // STEP 1: Close window on successful login
                if (loginResult.IsSuccess())
                {
                    this.Close();
                    return;
                }


            // STEP 2: Process failures - display message(s)
                if (loginResult.MessageCount > 0)
                {
                    foreach (var loginResultMessage in loginResult.Messages)
                    {
                        MessageBoxImage icon;
                        switch (loginResultMessage.Type)
                        {
                            case MessageType.Information:
                                icon = MessageBoxImage.Information;
                                break;

                            case MessageType.Warning:
                            case MessageType.ValidationError:
                                icon = MessageBoxImage.Warning;
                                break;

                            case MessageType.SystemError:
                            default:
                                icon = MessageBoxImage.Error;
                                break;

                        }

                        MessageBox.Show(loginResultMessage.Description, loginResultMessage.Title, MessageBoxButton.OK, icon);
                    }
                }
                else if (!loginResult.IsCancelled())
                {
                    MessageBox.Show("The login failed for an unspecified reason", "Login Failed", MessageBoxButton.OK, MessageBoxImage.Error);
                }


            // STEP 3: Close cancelled logins
                if (loginResult.IsCancelled())
                    this.Close();
            
        }

        #endregion // Event Handlers



        public static Result ShowLogin(CMFSystem system, out CMFUserSession session, bool anonymousLoginIsAllowed = true, ICMFUserSessonRestoreProvider savedLoginSessionProvider = null, FrameworkElement banner = null, double? windowWidth = null)
        {
            if (system == null)
            {
                throw new ArgumentNullException("system");
            }

            LoginWindow loginForm = new LoginWindow
                                {
                                    CmfSystem = system, 
                                    AnonymousLoginIsAllowed = anonymousLoginIsAllowed, 
                                    SavedLoginSessionProvider = savedLoginSessionProvider, 
                                    Banner = banner
                                };

            if (windowWidth.HasValue)
            {
                loginForm.Width = windowWidth.Value;
            }

            loginForm.ShowDialog();

            session = loginForm.LoginUserSession;
            var result = loginForm.LoginResult ?? new Result(OperationResult.Failure | OperationResult.Cancelled);

            return result;
        }
    }


}
