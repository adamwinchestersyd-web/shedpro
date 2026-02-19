using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Sockets;
using System.Printing;
using System.Reflection;
using System.Runtime.Remoting;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using CrashReporterDotNET;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer.WindCode;
using ForeSite.Presentation;
using ForeSite.Designer.BuildingModel;

using ForeSite.CMF;
using ForeSite.Presentation.Controls.UI;
using ForeSite.Presentation.Printing;
using ForeSite.Presentation.Wizards.ProjectWizard;
using ForeSite.Presentation.Wizards.BuildingWizard;
using ForeSite.UI;
using ForeSite.UI.HomeUI;
using ForeSite.UI.InventoryUI;
using ForeSite.UI.PartScheduleUI;
using ForeSite.UI.ProjectUI;
using ForeSite.UI.SearchUI;
using ForeSite.UI.SupplierPartsUI;
using ForeSite.UI.UserUI;
using ForeSite.UI.WindCodeUI;

using Microsoft.Shell;  // ISingleInstanceApplication

using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.Schema;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using System.IO;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Entities.Quotations;
using ForeSite.Presentation.Wizards.SupplierPricingImportWizard;
using ForeSite.UI.ContactUI;
using ForeSite.UI.DesignerUI;
using ForeSite.UI.QuotationUI;
using Microsoft.Win32;
using Resolv.CMF.UI.WPF.AccessControl;
using Resolv.Extensions.System;
using Resolv.WPF;
using Resolv.WPF.Controls;


namespace ForeSite
{
    public static class AppStartup
    {
        private const string ApplicationInstanceIdentifier = "au.com.shedmarket.foresite";

        [STAThread]
        public static void Main(string[] args)
        {
            // STEP 1: Ensure that there are no other copies of the application 
            //         (or previous versions) running
                bool canLaunch = false;
                try
                {
                    canLaunch = SingleInstanceApplication<App>.InitializeAsFirstInstance(ApplicationInstanceIdentifier);
                }
                catch (RemotingException ex)
                {
                }

                if (!canLaunch)
                {
                    ShowSingleInstanceMessage();
                    return;
                }


            // STEP 2: Launch application
            try
            {
                AppDomain.CurrentDomain.UnhandledException += new UnhandledExceptionEventHandler(OnUnhandledException);
                App application = new App();
                
                if (args != null)
                {
                    foreach (string item in args)
                    {
                        if (item.StartsWith("/notimelock="))
                        {
                            application.BypassTimeLockKey = item.Substring(12).Trim();
                        }
                    }
                }

                application.InitializeComponent();
                application.Run();
            }
#if !NOEXCEPTIONHANDLING
            catch (Exception ex)
            {
                //MessageBox.Show(
                //    String.Concat(
                //        "An unexpected error occurred. The application must now shut down.\r\n\r\nDetails of the error were as follows:\r\n",
                //        ex.Message,
                //        "\r\n\r\nStack Trace:\r\n",
                //        ex.StackTrace.Substring(0, 500),
                //        " ..."
                //        ),
                //    "Fatal Error",
                //    MessageBoxButton.OK,
                //    MessageBoxImage.Error);
                if (Debugger.IsAttached)
                {
                    throw;
                }

                App.ReportCrash(ex);
                return;
            }
#endif
            finally
            {
                // Allow single instance code to perform cleanup operations
                SingleInstanceApplication<App>.Cleanup();
            }
        }

        static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (!Debugger.IsAttached)
            {
                App.ReportCrash((Exception) e.ExceptionObject);
                Environment.Exit(0);
            }
        }

        public static void ShowSingleInstanceMessage()
        {
            // STEP 1: Focus the main window
                var app = ((App)Application.Current);
                var mainWindow = (app != null) ? app.MainWindow : null;
                if (mainWindow != null)
                {
                    mainWindow.Activate();
                }

                // STEP 2: Display a message
                MessageBox.Show(
                    "You may only run one copy of ShedPro CS at one time.\r\n\r\nIf you wish to run another version of this software then you must close the copy that is running",
                    "Application already running", MessageBoxButton.OK, MessageBoxImage.Exclamation);
        }

    }


    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : System.Windows.Application, INotifyPropertyChanged, ISingleInstanceApplication
    {

        public string BypassTimeLockKey
        {
            get; set;
        }

        #region Time Lock

        private static readonly DateTime ExpireDate = new DateTime(2022,06,30,23,59,59);
        public static string RegistryKeyHome = "Software\\YLSM\\ForeSite";


        /// <summary>
        /// Opens and returns the base key for storing printer settings
        /// </summary>
        protected RegistryKey SettingsRegistryKey
        {
            get
            {
                var result = Registry.CurrentUser.CreateSubKey(RegistryKeyHome, RegistryKeyPermissionCheck.ReadWriteSubTree);
                if (result == null)
                    throw new Exception("Can not get valid value for Registry Key");

                return result;
            }
        }


        private static class Encryption
        {
            public static string Encrypt(string input, string key)
            {
                byte[] inputArray = UTF8Encoding.UTF8.GetBytes(input);
                TripleDESCryptoServiceProvider tripleDES = new TripleDESCryptoServiceProvider();
                tripleDES.Key = UTF8Encoding.UTF8.GetBytes(key);
                tripleDES.Mode = CipherMode.ECB;
                tripleDES.Padding = PaddingMode.PKCS7;
                ICryptoTransform cTransform = tripleDES.CreateEncryptor();
                byte[] resultArray = cTransform.TransformFinalBlock(inputArray, 0, inputArray.Length);
                tripleDES.Clear();
                return Convert.ToBase64String(resultArray, 0, resultArray.Length);
            }

            public static string Decrypt(string input, string key)
            {
                byte[] inputArray = Convert.FromBase64String(input);
                TripleDESCryptoServiceProvider tripleDES = new TripleDESCryptoServiceProvider();
                tripleDES.Key = UTF8Encoding.UTF8.GetBytes(key);
                tripleDES.Mode = CipherMode.ECB;
                tripleDES.Padding = PaddingMode.PKCS7;
                ICryptoTransform cTransform = tripleDES.CreateDecryptor();
                byte[] resultArray = cTransform.TransformFinalBlock(inputArray, 0, inputArray.Length);
                tripleDES.Clear();
                return UTF8Encoding.UTF8.GetString(resultArray);
            }
        }

        public string VersionNumber
        {
            get { return typeof (App).Assembly.GetName().Version.ToString(); }
        }


        public string Title
        {
            get { return "ShedPro CS"; }
        }


        private class SimplerAES
        {
            private static byte[] key = { 123, 217, 19, 113, 24, 26, 85, 45, 114, 184, 27, 162, 37, 112, 222, 209, 241, 240, 175, 144, 173, 53, 196, 29, 24, 26, 17, 218, 131, 224, 53, 209 };
            private static byte[] vector = { 146, 64, 191, 33, 23, 3, 113, 119, 231, 121, 221, 245, 79, 32, 114, 156 };
            private ICryptoTransform encryptor, decryptor;
            private UTF8Encoding encoder;

            public SimplerAES()
            {
                RijndaelManaged rm = new RijndaelManaged();
                encryptor = rm.CreateEncryptor(key, vector);
                decryptor = rm.CreateDecryptor(key, vector);
                encoder = new UTF8Encoding();
            }

            public string Encrypt(string unencrypted)
            {
                return Convert.ToBase64String(Encrypt(encoder.GetBytes(unencrypted)));
            }

            public string Decrypt(string encrypted)
            {
                return encoder.GetString(Decrypt(Convert.FromBase64String(encrypted)));
            }

            public byte[] Encrypt(byte[] buffer)
            {
                return Transform(buffer, encryptor);
            }

            public byte[] Decrypt(byte[] buffer)
            {
                return Transform(buffer, decryptor);
            }

            protected byte[] Transform(byte[] buffer, ICryptoTransform transform)
            {
                MemoryStream stream = new MemoryStream();
                using (CryptoStream cs = new CryptoStream(stream, transform, CryptoStreamMode.Write))
                {
                    cs.Write(buffer, 0, buffer.Length);
                }
                return stream.ToArray();
            }
        }


        public int TimeLockDaysRemaining { get; private set; }

        public string TimeLockUsageRegistryValueName
        {
            get
            {
                return String.Concat(VersionNumber, "_Usage");
            }
        }


        public bool TimeLockCheck(out string message)
        {
            if (this.BypassTimeLockKey == "NooTime!")
            {
                message = "";
                return true;
            }


            double daysRemaining = ExpireDate.Subtract(DateTime.Now).TotalDays;
            this.TimeLockDaysRemaining = Convert.ToInt32(daysRemaining);

            // Attempt to determine accurate date
            DateTime activateDate;
            DateTime lastRunDate;
            int minutesUsage;

            if (!GetUsage(out activateDate, out lastRunDate, out minutesUsage))
            {
                // Get date from internet
                activateDate = GetFastestNISTDate();
                if (activateDate == DateTime.MinValue)
                {
                    message = "Could not get activation information from the Internet.\r\n\r\nYou must have a working Internet connection the first time that you run this software. After the first run you may use the software offline without an Internet connection.";
                    return false;
                }

                var timeDifference = activateDate.Subtract(DateTime.Now);
                if (Math.Abs(timeDifference.TotalDays) > 1)
                {
                    message =
                        "The date on this PC is set more than one day from the correct date. Please set the correct date and time on this PC before running this software";
                    return false;
                }

                SetUsage(activateDate, activateDate, 0);
            }
            else
            {
                if ((activateDate.Subtract(DateTime.Now).TotalDays > 1) || (lastRunDate.Subtract(DateTime.Now).TotalDays) > 1)
                {
                    message =
                        "The date on this PC has been tampered with. Please set the correct date and time on this PC before running this software";
                    return false;
                }

                SetUsage(activateDate, DateTime.Now, 0);
            }

            if (this.TimeLockDaysRemaining < 0)
            {
                message = "This software has expired. Please contact Your Local Shed Market (www.shedmarket.com.au) to arrange a replacement copy";
                return false;
            }

            message = "";
            return true;
        }


        private const string C_TIMELOCK_DATEFORMAT = "yyyy-MM-dd_HH:mm";
        public bool GetUsage(out DateTime activateDate, out DateTime lastRunDate, out int minutesUsage)
        {
            var crypto = new SimplerAES();

            var registryKey = this.SettingsRegistryKey;
            string usageData = registryKey.GetValue(this.TimeLockUsageRegistryValueName, null) as string;

            if (string.IsNullOrEmpty(usageData))
            {
                activateDate = DateTime.MinValue;
                lastRunDate = DateTime.MinValue;
                minutesUsage = 0;
                return false;
            }

            string usageInfo = crypto.Decrypt(usageData);
            var usageInfoFields = usageInfo.Split('|');

            bool result = true;
            result &= DateTime.TryParseExact(usageInfoFields[0], C_TIMELOCK_DATEFORMAT, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out activateDate);
            result &= DateTime.TryParseExact(usageInfoFields[1], C_TIMELOCK_DATEFORMAT, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out lastRunDate);
            minutesUsage = 0;

            return result;
        }


        public bool SetUsage(DateTime activateDate, DateTime lastRunDate, int minutesUsage)
        {
            string activateDateStr = activateDate.ToString(C_TIMELOCK_DATEFORMAT);
            string lastRunDateStr = lastRunDate.ToString(C_TIMELOCK_DATEFORMAT);

            string usageInfo = String.Concat(activateDateStr, "|", lastRunDateStr, "|", minutesUsage);

            var crypto = new SimplerAES();
            string usageData = crypto.Encrypt(usageInfo);


            var registryKey = this.SettingsRegistryKey;
            registryKey.SetValue(this.TimeLockUsageRegistryValueName, usageData, RegistryValueKind.String);

            return true;
        }


        public static DateTime GetFastestNISTDate()
        {
            var result = DateTime.MinValue;

            // Initialize the list of NIST time servers
            // http://tf.nist.gov/tf-cgi/servers.cgi
            string[] servers = new string[] {
                    "time-a.nist.gov",
                    "time-b.nist.gov",
                    "time-c.nist.gov",
                    "time-d.nist.gov",
                    "ntp.internode.on.net",
                    "nist1-pa.ustiming.org",
                    "wwv.nist.gov",
                    "time.nist.gov",
                    //"ntp.cs.mu.oz.au",
                    //"nist1-ny.ustiming.org",
                    //"nist1-nj.ustiming.org",
                    //"nist1-pa.ustiming.org",
                    //"nist1-chi.ustiming.org",
            };

            // Try 5 servers in random order to spread the load
            Random rnd = new Random();
            foreach (string server in servers.OrderBy(s => rnd.NextDouble()).Take(5))
            {
                StreamReader reader = null;
                TcpClient tcpConnection = null;
                try
                {
                    Debug.Print("Trying NTP Server \"{0}\"", server);

                    // Connect to the server (at port 13) and get the response
                    string serverResponse = string.Empty;

                    tcpConnection = new TcpClient(server, 13);
                    reader = new StreamReader(tcpConnection.GetStream());
                    serverResponse = reader.ReadToEnd();


                    // If a response was received
                    if (!string.IsNullOrEmpty(serverResponse))
                    {
                        // Split the response string ("55596 11-02-14 13:54:11 00 0 0 478.1 UTC(NIST) *")
                        string[] tokens = serverResponse.Split(' ');

                        // Check the number of tokens
                        if (tokens.Length >= 6)
                        {
                            // Check the health status
                            string health = tokens[5];
                            if (health == "0")
                            {
                                // Get date and time parts from the server response
                                string[] dateParts = tokens[1].Split('-');
                                string[] timeParts = tokens[2].Split(':');

                                // Create a DateTime instance
                                DateTime utcDateTime = new DateTime(
                                    Convert.ToInt32(dateParts[0]) + 2000,
                                    Convert.ToInt32(dateParts[1]), Convert.ToInt32(dateParts[2]),
                                    Convert.ToInt32(timeParts[0]), Convert.ToInt32(timeParts[1]),
                                    Convert.ToInt32(timeParts[2]));

                                // Convert received (UTC) DateTime value to the local timezone
                                result = utcDateTime.ToLocalTime();

                                return result;
                                // Response successfully received; exit the loop

                            }
                        }

                    }
                    else
                    {
                        Debug.Print("Received empty response from NTP server");
                    }

                }
                catch
                {
                    // Ignore exception and try the next server
                }
                finally
                {
                    if (reader != null)
                    {
                        reader.Close();
                    }
                    reader = null;

                    if (tcpConnection != null)
                    {
                        tcpConnection.Close();
                    }
                    tcpConnection = null;
                }
            }
            return result;
        }

        //public void UpdateUsage()

#endregion // Time Lock




#region Field Declarations

        private ObservableCollection<Document> _openDocuments;
        private FSSystem _fsSystem;
        private CMFUserSession _fsSession;

        /// <summary>
        /// Shared environment for main UI and "reading" system contents (e.g. the find windows)
        /// </summary>
        private CMFEnvironment _fsMainEnvironment;

#endregion


#region Crash Reporting

        public static void ReportCrash(Exception exception)
        {
            //var reportCrash = new ReportCrash
            //{
            //    Exception = exception,

            //    //CaptureScreen = true,
            //    //IncludeScreenshot = true,
            //    AnalyzeWithDoctorDump = true,

            //    DoctorDumpSettings = new DoctorDumpSettings() { 
            //        ApplicationID = new Guid("{e3bb9156-ee9c-4964-9e37-c9db992a342c}"), 
            //        OpenReportInBrowser = false, 
            //        SendAnonymousReportSilently = false 
            //    },
            //};
            //reportCrash.Send();


            var reportCrash = new ReportCrash
            {
                CaptureScreen = true,
                IncludeScreenshot = true,
                AnalyzeWithDoctorDump = true,
                ToEmail = "dscott@resolv.net.au",
                //DeveloperMessage = "Please note the steps you were performing before the program crashed. When you are ready to submit your error report, click \"Send\".",

                DoctorDumpSettings = new DoctorDumpSettings()
                {
                    ApplicationID = new Guid("{e3bb9156-ee9c-4964-9e37-c9db992a342c}"),
                    OpenReportInBrowser = false,
                    SendAnonymousReportSilently = false
                },
            };
            reportCrash.Send(exception);

            //reportCrash = new ReportCrash() { ToEmail = "dscott@resolv.net.au"};
            //reportCrash.Send(exception);
        }

#endregion


        public FSSystem FsSystem
        {
            get { return this._fsSystem; }
        }

        public CMFUserSession FsSession
        {
            get { return this._fsSession; }
        }

        public CMFEnvironment FsMainEnvironment
        {
            get { return this._fsMainEnvironment; }
        }



#region Static fields and Methods



#endregion


#region WPF Command Declarations

        public static readonly RoutedCommand AboutCommand = new RoutedUICommand(
            "About",
            "AboutCommand",
            typeof(ForeSite.App)
        );

        public static readonly RoutedCommand NewHomePageCommand = new RoutedUICommand(
            "Home",
            "NewHomePageCommand", 
            typeof(ForeSite.App), 
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.H, ModifierKeys.Control) }
            )
        );
        public static readonly RoutedCommand NewSearchCommand = new RoutedUICommand(
            "Find...",
            "NewSearchCommand", 
            typeof(ForeSite.App),
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.F, ModifierKeys.Control) }
            )
        );

        public static readonly RoutedCommand NewDocumentCommand = new RoutedUICommand(
            "New...",
            "NewDocumentCommand", 
            typeof(ForeSite.App),
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.N, ModifierKeys.Control) }
            )
        );


        public static readonly RoutedCommand NewNoteDocumentCommand = new RoutedUICommand(
            "New Note",
            "NewNoteDocumentCommand",
            typeof(ForeSite.App)
        );


        public static readonly RoutedCommand NewProjectDocumentCommand = new RoutedUICommand(
            "New Project",
            "NewProjectDocumentCommand",
            typeof(ForeSite.App)
        );


        public static readonly RoutedCommand NewProjectWizardCommand = new RoutedUICommand(
            "New Project Wizard",
            "NewProjectWizardCommand",
            typeof(ForeSite.App)
        );


        public static readonly RoutedCommand NewContactDocumentCommand = new RoutedUICommand(
            "New Contact",
            "NewContactDocumentCommand",
            typeof(ForeSite.App)
        );


        public static readonly RoutedCommand NewBuildingDesignDocumentCommand = new RoutedUICommand(
            "New Shed Design",
            "NewBuildingDesignDocumentCommand",
            typeof(ForeSite.App)
        );




        public static readonly RoutedCommand NewSupplierPartsInventoryManagerDocumentCommand = new RoutedUICommand(
            "Manage Supplier Parts and Pricing",
            "NewSupplierPartsInventoryManagerDocumentCommand",
            typeof(ForeSite.App)
        );


        public static readonly RoutedCommand NewWindCodeManagerDocumentCommand = new RoutedUICommand(
            "Manage Wind Codes",
            "NewWindCodeManagerDocumentCommand",
            typeof(ForeSite.App)
        );
        public static readonly RoutedCommand NewInventoryManagerDocumentCommand = new RoutedUICommand(
            "Manage Parts Inventory",
            "NewInventoryManagerDocumentCommand",
            typeof(ForeSite.App)
        );
        public static readonly RoutedCommand NewPartScheduleManagerDocumentCommand = new RoutedUICommand(
            "Manage Parts Schedules",
            "NewPartScheduleManagerDocumentCommand",
            typeof(ForeSite.App)
        );
        public static readonly RoutedCommand NewUserManagerDocumentCommand = new RoutedUICommand(
            "Manage Users and Organisations",
            "NewUserManagerDocumentCommand",
            typeof(ForeSite.App)
        );





        public static readonly RoutedCommand CurrentUserDetailsCommand = new RoutedUICommand(
            "My Details",
            "CurrentUserDetailsCommand",
            typeof(ForeSite.App)
        );



        public static readonly RoutedCommand CloseCurrentDocumentCommand = new RoutedUICommand(
            "Close",
            "CloseCurrentDocumentCommand", 
            typeof(ForeSite.App),
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.F4, ModifierKeys.Control) }
            )
        );


        public static readonly RoutedCommand SaveCurrentDocumentCommand = new RoutedUICommand(
            "Save",
            "SaveCurrentDocumentCommand",
            typeof(ForeSite.App),
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.S, ModifierKeys.Control) }
            )
        );

        public static readonly RoutedCommand SaveCurrentDocumentAsCommand = new RoutedUICommand(
            "Save As...",
            "SaveCurrentDocumentAsCommand",
            typeof(ForeSite.App)
        );

        public static readonly RoutedCommand PrintCurrentDocumentCommand = new RoutedUICommand(
            "Print",
            "PrintCurrentDocumentCommand",
            typeof(ForeSite.App),
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.P, ModifierKeys.Control) }
            )
        );

        public static readonly RoutedCommand ExitCommand = new RoutedUICommand(
            "Exit",
            "ExitCommand",
            typeof(ForeSite.App),
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.F4, ModifierKeys.Alt) }
            )
        );

        public static readonly RoutedCommand PrintCommand = new RoutedUICommand(
            "Print",
            "PrintCommand",
            typeof(ForeSite.App),
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.P, ModifierKeys.Control) }
            )
        );

        public static readonly RoutedCommand PrintPreviewCommand = new RoutedUICommand(
            "Print Preview",
            "PrintPreviewCommand",
            typeof(ForeSite.App)
        );

        public static readonly RoutedCommand UndoCommand = new RoutedUICommand(
            "Undo",
            "UndoCommand",
            typeof(ForeSite.App),
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.Z, ModifierKeys.Control) }
            )
        );

        public static readonly RoutedCommand RedoCommand = new RoutedUICommand(
            "Redo",
            "RedoCommand",
            typeof(ForeSite.App),
            new InputGestureCollection(
                new KeyGesture[] { new KeyGesture(Key.Z, ModifierKeys.Alt) }
            )
        );

#endregion

        /// <summary>
        /// Returns a new instance of the application's login banner
        /// </summary>
        /// <returns></returns>
        public FrameworkElement GetBanner()
        {
            LoginBanner banner = new LoginBanner();
            banner.Messages = string.Format("Pre-Release Version {0}\r\nTime Limited Release: {1} days remaining", typeof(App).Assembly.GetName().Version, this.TimeLockDaysRemaining);

            return banner;
        }


#region Application Initialisation Code

#region ISingleInstanceApp Members

        public bool SignalExternalCommandLineArgs(IList<string> args)
        {
            // handle command line arguments of second instance
            // …
            if (args == null || args.Count <= 1)
            {
                // NOTE: args is at least one element long (the path to the EXE that was run)
                AppStartup.ShowSingleInstanceMessage();
            }
            else
            {
                // TODO: Implement support for performing actions with command line arguments (and staying un-focused)
                AppStartup.ShowSingleInstanceMessage();
            }

            return true;
        }

#endregion

        protected override void OnStartup(StartupEventArgs e)
        {
            // STEP 1: Delegate to WPF
                base.OnStartup(e);

            // STEP 2: Ensure that application doesn't shut down when the login dialog is closed
                this.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            // TIME LOCK CHECK
                string activationMessage;
                if (!this.TimeLockCheck(out activationMessage))
                {
                    MessageBox.Show(
                        activationMessage,
                        "Activation Failed",
                        MessageBoxButton.OK,
                        MessageBoxImage.Exclamation);

                    this.Shutdown(-1);
                    return;
                }


            // STEP 3: Initialise application and UI
                //_shedDesignerPrintSettings = new ShedDesignerPrintSettings();

            // STEP 4: Initialise connection to storage
                // 4a) Set up FMSSystem
                    _fsSystem = FSSystem.NewSystemDesktop(
                                dataFilePath: Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ShedProData-Stramit.s3db")
                            );
                    _fsSystem.StateChanged += OnFSSystemStateChanged;
                    _fsSystem.Notice += OnFsSystemNotice;

                // 4b) Ensure schema is compatible
                    this.EnsureSchemaCompatible();


            // STEP 6: Prompt User to Log In and ABORT on cancel or failed login
                RegistryCMFUserSessionRestoreProvider savedSessionProvider = new RegistryCMFUserSessionRestoreProvider("Software\\YLSM\\ForeSite\\LoginManager");
                Result loginResult = LoginWindow.ShowLogin(
                                        system: this.FsSystem, 
                                        session: out this._fsSession, 
                                        anonymousLoginIsAllowed: false, 
                                        savedLoginSessionProvider: savedSessionProvider, 
                                        banner: ((App)Application.Current).GetBanner()
                                    );
                if (!loginResult.IsSuccess())
                {
                    this.Shutdown(-1);
                    return;
                }

                //throw new Exception("Test Exception!");

            // STEP 6: Initialise user session and main environment
                // 6a) User session set by ShowLogin() above
                // 6b) Create a main environment with the user's details
                this._fsMainEnvironment = this._fsSession.NewEnvironment("MainEnvironment");
                this._fsMainEnvironment.ChangePropagationMode = EnvironmentChangePropagationMode.Live;

            // STEP 7: Show main window and set Shutdown mode to watch for window close
                this.MainWindow = new ApplicationWindow();
                this.MainWindow.Show();

                this.ShutdownMode = ShutdownMode.OnMainWindowClose;

            //_shedDesignerPrintSettings.LoadRegistrySettings();
        }



        private void OnFsSystemNotice(CMFSystem sender, CMFSystemNoticeEventArgs e)
        {
            if (_busyWindow != null)
            {
                LoginBanner banner = _busyWindow.Viewer as LoginBanner;
                if (banner != null)
                {
                    banner.Messages = String.Concat("System Busy ...\r\n", e.Message);
                    UiServices.DoEvents();
                }
            }
        }

        private void OnFSSystemStateChanged(CMFSystem sender, CMFSystemStateChangedEventArgs e)
        {
            if (e.CurrentState.HasFlag(CMFSystemState.Busy))
            {
                if (_busyWindow == null)
                {
                    // We have become busy
                    LoginBanner banner = this.GetBanner() as LoginBanner;
                    if (banner != null)
                    {
                        string message = this._fsSystem.StateNoticeText;
                        banner.Messages = (!string.IsNullOrEmpty(message)) ? message : "System Busy";
                        _busyWindow = ContainerWindow.Show("BusyWindow", "Busy ...", ContainerWindowEditMode.SplashWindow, banner, true, null, 485, 120, true);
                    }
                }
            }
            else
            {
                if (_busyWindow != null)
                {
                    _busyWindow.Close();
                    _busyWindow = null;
                }
            }
        }

        private ContainerWindow _busyWindow;

        protected void EnsureSchemaCompatible()
        {
            string versionNumber = String.Concat("v", typeof(App).Assembly.GetName().Version.ToString());

            // STEP 1: ABORT if schema is incompatible
                if (_fsSystem.IsSchemaIncompatible)
                {
                    MessageBox.Show(
                        messageBoxText: "The current data file is not compatible with this version of ShedPro and cannot be upgraded. You must create a new data file",
                        caption: String.Concat("ShedPro CS (", versionNumber, "): Data File Not Compatible"),
                        button: MessageBoxButton.OK,
                        icon: MessageBoxImage.Exclamation
                    );
                    this.Shutdown(-1);
                    return;
                }


            // STEP 2: Loop while schema update is available. If schema updates fail to produce 
            //         compatibility, messages will repeat.
                while (_fsSystem.IsSchemaUpdateAvailable)
                {
                    // 2a) Offer schema upgrade
                        if (_fsSystem.IsSchemaUninitialized)
                        {
                            // OPTION 1: Schema Upgrade is Mandatory
                        }
                        else if (_fsSystem.IsSchemaUpdateRequired)
                        {
                            // OPTION 2: Schema Upgrade is Mandatory
                                MessageBoxResult response = MessageBox.Show(
                                    messageBoxText:
                                    "The current data file must be upgraded before it can be used with this version of ShedPro. Upgrading the data file will make it incompatible with earlier versions of ShedPro.\r\n\r\nChoose Yes to upgrade, or No to exit.",
                                    caption: String.Concat("ShedPro CS (", versionNumber, "): Data File Requires Upgrade"),
                                    button: MessageBoxButton.YesNo,
                                    icon: MessageBoxImage.Exclamation,
                                    defaultResult: MessageBoxResult.No
                                );
                                if (response != MessageBoxResult.Yes)
                                {
                                    // ABORT: Program cannot launch
                                    MessageBox.Show(
                                        messageBoxText: "This version of Shed Pro cannot be used with your current data file unless you upgrade the data file.\r\n\r\nIf you would prefer to begin a new data file, rename your current data file and start ShedPro again. A new data file will be created automatically.",
                                        caption: String.Concat("ShedPro CS (", versionNumber, "): Data File Not Compatible"), 
                                        button: MessageBoxButton.OK, 
                                        icon: MessageBoxImage.Exclamation
                                    );

                                    this.Shutdown(-1);
                                    return;
                                }

                        }
                        else if (_fsSystem.IsSchemaUpdateAvailable)
                        {
                            // OPTION 3: Schema upgrade is optional
                                MessageBoxResult response = MessageBox.Show(
                                            messageBoxText: "The current data file may be upgraded for best compatibility with this version of ShedPro, but the upgrade is not mandatory.\r\n\r\nChoose Yes to upgrade (which will make this data file incompatible with earlier versions of ShedPro), or No to use the file as is.",
                                            caption: String.Concat("ShedPro CS (", versionNumber, "): Data File Upgrade Available"),
                                            button: MessageBoxButton.YesNo,
                                            icon: MessageBoxImage.Question,
                                            defaultResult: MessageBoxResult.No
                                        );

                                if (response != MessageBoxResult.Yes)
                                {
                                    // EXIT: Schema is compatible
                                    return;
                                }
                        }


                    // 2b) Perform schema initialisation/upgrade if required
                        string successMessage = (_fsSystem.IsSchemaUninitialized) 
                            ? "A new data file has been created. You may now log in and begin working."
                            : "The existing data file has been upgraded to work with this version of ShedPro. You may now log in and begin working.";

                        string successTitle = (_fsSystem.IsSchemaUninitialized)
                            ? "Data File Initialised"
                            : "Data File Upgraded";

                        this._fsSystem.InitializeStorage(true);

                        MessageBox.Show(successMessage, successTitle, MessageBoxButton.OK, MessageBoxImage.Information);
                }


        }

#endregion



#region Documents collection / methods


        /// <summary>
        /// Opens a new editing "document" for the specified entity
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public Document NewDocument(Entity entity, bool openNewEnvironment = false, bool displayUnsupportedWarning = true, DocumentFlags flags = DocumentFlags.None, EnvironmentChangePropagationMode changePropagationMode = EnvironmentChangePropagationMode.None)
        {
            // STEP 1: ABORT if nothing to do
                if (entity == null)
                    return null;

            // STEP 2: Show a wait cursor (will return to normal automatically when dispatcher thread is idle)
                UiServices.SetBusyState();

            // STEP 2: Test for special-case entity types
                var buildingDesign = entity as BuildingDesignResource;

            // STEP 3: Instantiate new environment and re-load object in new environment if asked
                if (
                    openNewEnvironment ||
                    ((buildingDesign != null) && !(buildingDesign.Environment is BuildingDesignEnvironment))
                   )
                {
                    var environment = (buildingDesign != null) 
                        ? new BuildingDesignEnvironment(this.FsSession, entity.Id)
                        : entity.Environment.CurrentUserSession.NewEnvironment();

                    environment.ChangePropagationMode = changePropagationMode;

                    ObjectDetailLevel detail = (buildingDesign != null)
                                                   ? ObjectDetailLevel.ALL
                                                   : ObjectDetailLevel.AllProperties;

                    entity = environment.GetEntity(entity.Id, detail);
                }

            // STEP 4: Test for known entity types
                var project = entity as Project;
                var contact = entity as Contact;
                var user = entity as User;
                buildingDesign = entity as BuildingDesignResource;
                var quotation = entity as Quotation;

            // STEP 5: Work through supported entity types, and call on specific "New Document" method
                if (project != null)
                    return NewDocument_Project(project);
                
                if (contact != null)
                    return NewDocument_Contact(contact);

                if (user != null)
                    return NewDocument_User(user);

                if (buildingDesign != null)
                    return NewDocument_BuildingDesign(buildingDesign);

                if (quotation != null)
                    return NewDocument_Quotation(quotation);

            // STEP 6: Handle unrecognised entity type
                if (displayUnsupportedWarning)
                    MessageBox.Show(
                        String.Format(
                            "There is no editor available to edit objects of type \"{0}\"",
                            entity.Class.Title
                        ),
                        "Whoops!", 
                        MessageBoxButton.OK, 
                        MessageBoxImage.Exclamation
                    );

            // RETURN: Unsupported entity type
            return null;
        }


        public ProjectDocument NewDocument_Project(Project project)
        {
            var doc = new ProjectDocument(project);
            doc.Flags |= DocumentFlags.OpenInForeground;

            OpenDocuments.Add(doc);

            return doc;
        }

        public ProjectDocument NewDocument_Project()
        {
            Project project = new Project(_fsSession.NewEnvironment(), new EntityInitArgs(ObjectInitState.New));

            // TODO: This code should not be necessary. The Address editor should instantiate a new address if the bound (Address) property is null
            //Address projectAddress = new Address(project.Domain);
            //projectAddress.InitialState = ObjectInitState.New;

            //project.SetSimplePropertyValue(
            //    Project.EntityType.PROPNAME_Address,
            //    projectAddress,
            //    PropertySetArgs.SystemSpecifiedValue
            //);

            return NewDocument_Project(project);
        }


        public WizardDocument NewDocument_ProjectWizard()
        {
            var model = new ProjectWizardViewModel(new BuildingDesignEnvironment(_fsSession, isGlobal:false, id: String.Format("NewProjectWizardEnvironment #{0}", Guid.NewGuid())));
            var doc = new WizardDocument(model);

            doc.Title = "Create New Project ...";
            doc.Flags |= DocumentFlags.OpenInForeground;

            OpenDocuments.Add(doc);
            return doc;
        }


        public UserDocument NewDocument_User(User user)
        {
            var doc = new UserDocument(user);
            doc.Flags |= DocumentFlags.OpenInForeground;

            OpenDocuments.Add(doc);

            return doc;
        }


        public ContactDocument NewDocument_Contact(Contact contact)
        {
            ContactDocument doc = new ContactDocument(contact);
            doc.Flags |= DocumentFlags.OpenInForeground;

            OpenDocuments.Add(doc);

            return doc;
        }

        public ContactDocument NewDocument_Contact()
        {
            var environment = _fsSession.NewEnvironment();

            Contact contact = new Contact(environment)
                                  {
                                      Domain = environment.CurrentUserSessionDomain,
                                      InitialState = ObjectInitState.New,
                                      ContactType = ContactType.Individual
                                  };

            return NewDocument_Contact(contact);
        }


        public WizardDocument NewDocument_SupplierPricingImport(SupplierPartsCatalog catalog)
        {
            var model = new SupplierPricingImportWizardViewModel(catalog);
            var doc = new WizardDocument(model);
            //doc.Title = "Create New Building Design For Project...";
            //doc.Flags |= DocumentFlags.OpenInForeground;      // This is set by default

            OpenDocuments.Add(doc);
            return doc;
        }

        public WizardDocument NewDocument_BuildingWizard()
        {
            return NewDocument_BuildingWizard(null);
        }

        public WizardDocument NewDocument_BuildingWizard(Project project)
        {
            var model = new BuildingWizardViewModel(new BuildingDesignEnvironment(_fsSession), project);
            var doc = new WizardDocument(model);

            doc.Title = "Create New Building Design For Project...";
            doc.Flags |= DocumentFlags.OpenInForeground;

            OpenDocuments.Add(doc);
            return doc;
        }

        public BuildingDesignDocument NewDocument_BuildingDesign(BuildingDesignResource buildingDesign)
        {
            // STEP 1: Ensure we have a valud buildingDesign
                if (!(buildingDesign.Environment is BuildingDesignEnvironment))
                {
                    if (!buildingDesign.IsExisting)
                    {
                        MessageBox.Show(
                            "Internal Error: The building design cannot be displayed because it has been intialised inside a BasicEnvironment. The shed designer requires a BuildingDesignEnvironment.",
                            "Cannot open building design", MessageBoxButton.OK, MessageBoxImage.Error);
                        return null;
                    }

                    var environment = new BuildingDesignEnvironment(this.FsSession, isGlobal: false);
                    buildingDesign = environment.GetEntityAs<BuildingDesignResource>(buildingDesign.Id, ObjectDetailLevel.ALL);
                    environment.BuildingDesign = buildingDesign;
                }


            // STEP 1: Initialise document
                BuildingDesignDocument doc = new BuildingDesignDocument(buildingDesign);
                doc.Flags |= DocumentFlags.OpenInForeground;

            // STEP 2: Validate the building for the first time
                //doc.BuildingValidator.Validate(bld, doc.ValidationMessages);

            // STEP 3: Add document to OpenDocuments collection (which is databound to the UI)
                OpenDocuments.Add(doc);

            return doc;
        }


        public BuildingDesignDocument NewDocument_BuildingDesign()
        {
            var environment = new BuildingDesignEnvironment(this._fsSession, isGlobal:false);

            // TEST CODE: Generate new building object
                Building building = new Building(environment, new EntityInitArgs(ObjectInitState.New));
                building.WindCode = environment.GetEntityAs<WindCode>(WindCode.EntityType.ENTITYID_N2);
                building.Length = 15000;
                building.Width = 6000;
                building.Height = 3000;
                building.RoofPitchDegrees = 15;

                building.RoofSheetingProfile = environment.GetEntityAs<SheetMetal>(SheetMetal.EntityType.ENTITYID_TrimDek);
                building.RoofSheetingFinish = environment.GetEntityAs<MetalFinish>(MetalFinishIds.ColorbondCove);

                building.WallSheetingProfile = environment.GetEntityAs<SheetMetal>(SheetMetal.EntityType.ENTITYID_TrimWall);
                building.WallSheetingFinish = environment.GetEntityAs<MetalFinish>(MetalFinishIds.ColorbondPaperbark);

                building.GutterProfile = environment.GetEntityAs<Guttering>(Guttering.QuadHiFrontId);
                building.GutterFinish = environment.GetEntityAs<MetalFinish>(MetalFinishIds.ColorbondMangrove);
                

            // Lock overall dimensions
                var lengthDim = building.GetDimensionInstance(Building.LengthDimensionName, null);
                lengthDim.SetIsDimensionLocked(true, PropertySetArgs.SystemSpecifiedValue);

                var widthDim = building.GetDimensionInstance(Building.WidthDimensionName, null);
                widthDim.SetIsDimensionLocked(true, PropertySetArgs.SystemSpecifiedValue);

                var heightDim = building.GetDimensionInstance(Building.HeightDimensionName, null);
                heightDim.SetIsDimensionLocked(true, PropertySetArgs.SystemSpecifiedValue);


            // Init Gridlines
            //    bld.GridlinesInitialize();

            // Create Frames
                building.FramesInitialize(5);

            // Add Floors
                //bld.FloorSectionsInitialize();

            // Add Walls
                //bld.WallsInitialize();

            //YingZ: These steps are now handled by the method NewDocument_BuildingDesign
            //No longer need these steps.
            /*
            // STEP 2: Initialise document
                BuildingDesignDocument doc = new BuildingDesignDocument(bld);
                doc.Title = "New Design " + OpenDocuments.Count.ToString();
                doc.Flags |= DocumentFlags.OpenInForeground;

            // STEP 2.1: Validate the building for the first time
            //doc.BuildingValidator.Validate(bld, doc.ValidationMessages);

            // STEP 3: Add document to OpenDocuments collection (which is databound to the UI)
             * */

                environment.BuildingDesign = new BuildingDesignResource(environment)
                {
                    InitialState = ObjectInitState.New,
                    Building = building
                };

                // Trigger a format
                environment.BatchEditBegin();
                environment.BatchEditFinish();


                return NewDocument_BuildingDesign(environment.BuildingDesign);
        }


        public NoteDocument NewDocument_Note()
        {
            NoteDocument doc = new NoteDocument("");
            doc.Title = "New Note " + OpenDocuments.Count.ToString();
            doc.Flags |= DocumentFlags.OpenInForeground;

            OpenDocuments.Add(doc);

            return doc;
        }

        public QuotationDocument NewDocument_Quotation(Quotation quotation)
        {
            // STEP 1: Ensure we have a quotation that is open in a building design environment
                if (quotation != null && !(quotation.Environment is BuildingDesignEnvironment))
                {
                    if (quotation.Subject != null)
                    {
                        BuildingDesignEnvironment environment = new BuildingDesignEnvironment(this._fsSession, quotation.Subject.Id);
                        quotation = environment.GetEntityAs<Quotation>(quotation.Id);
                    }
                    else
                    {
                        // ERROR: Quotation has no subject
                        quotation = null;
                    }
                }
            
            // STEP 2: Initialise quotation document
                QuotationDocument doc = new QuotationDocument(quotation);
                doc.Flags |= DocumentFlags.OpenInForeground;

            // STEP 3: Display document
                OpenDocuments.Add(doc);

            // RETURN: QuotationDocument Instance
            return doc;
        }


        public SearchDocument NewSearch()
        {
            SearchDocument doc = new SearchDocument(this.FsMainEnvironment);
            doc.Flags |= DocumentFlags.OpenInForeground;

            OpenDocuments.Add(doc);

            return doc;
        }

        public HomePageDocument NewHomePage()
        {
            HomePageDocument doc = CurrentHomePage;

            // STEP 2: Add home page document to OpenDocuments if it is 
            //         not already there
            if (doc == null)
            {
                doc = new HomePageDocument();
                OpenDocuments.Insert(0, doc);

                /*
                if (OpenDocuments.Count)
                    OpenDocuments.Insert(0, doc);
                else
                    OpenDocuments.Add(doc);
               */
            }

            return doc;
        }

        public HomePageDocument CurrentHomePage
        {
            get
            {
                foreach (Document doc in OpenDocuments)
                {
                    if (doc is HomePageDocument)
                        return (HomePageDocument)doc;
                }

                return null;
            }
        }



        public SupplierPartsCatalogDocument NewDocument_SupplierPartsInventoryManager()
        {
            return OpenOrShowDocumentOfType<SupplierPartsCatalogDocument>(showInForeground: true);
        }


        public InventoryManagerDocument NewDocument_InventoryManager()
        {
            return OpenOrShowDocumentOfType<InventoryManagerDocument>(showInForeground: true);
        }

        public WindCodeManagerDocument NewDocument_WindCodeManager()
        {
            return OpenOrShowDocumentOfType<WindCodeManagerDocument>(showInForeground: true);
        }

        public PartScheduleManagerDocument NewDocument_PartScheduleManager()
        {
            return OpenOrShowDocumentOfType<PartScheduleManagerDocument>(showInForeground: true);
        }


        internal UserManagerDocument NewDocument_UserManager()
        {
            return OpenOrShowDocumentOfType<UserManagerDocument>(showInForeground: true);
        }




#endregion



#region Documents Collection / Events

        private Document _currentDocument;

        public Document CurrentDocument
        {
            get { return _currentDocument; }
            set
            {
                if (_currentDocument == value)
                    return;

                _currentDocument = value;

                OnPropertyChanged("CurrentDocument");
            }
        }

        public ObservableCollection<Document> OpenDocuments
        {
            get 
            { 
                if (_openDocuments == null)
                {
                    this.OpenDocuments = new ObservableCollection<Document>();                    
                }

                return this._openDocuments;
            }
            private set
            {
                if (_openDocuments == value)
                    return;

                if (this._openDocuments != null)
                {
                    this._openDocuments.CollectionChanged -= _openDocuments_CollectionChanged;
                }

                this._openDocuments = value;

                if (this._openDocuments != null)
                {
                    this._openDocuments.CollectionChanged += _openDocuments_CollectionChanged;    
                }
                

                OnPropertyChanged("OpenDocuments");
            }
        }

        void _openDocuments_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add || e.Action == NotifyCollectionChangedAction.Replace)
            {
                foreach (var documentObj in e.NewItems)
                {
                    var doc = documentObj as Document;
                    if (doc == null)
                        continue;

                    doc.OnOpen();
                }
            }

            if (e.Action == NotifyCollectionChangedAction.Replace || e.Action == NotifyCollectionChangedAction.Remove || e.Action == NotifyCollectionChangedAction.Reset)
            {
                foreach (var documentObj in e.OldItems)
                {
                    var doc = documentObj as Document;
                    if (doc == null)
                        continue;

                    doc.OnClose();
                }
            }
        }





        //void OnOpenDocumentsCollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        //{
        //    // STEP 1: If CurrentDocument is still contained within the OpenDocuments collection then ABORT
        //    if (this.OpenDocuments.Contains(this.CurrentDocument))
        //        return;


        //    if (this.OpenDocuments.Count > 0)
        //    {
        //        this._currentDocument = this.OpenDocuments[0];
        //    }
        //    else
        //    {
        //        this._currentDocument = null;
        //    }
        //}


        public InventoryManagerDocument OpenOrShowInventoryManagerDocument()
        {
            return this.OpenOrShowDocumentOfType<InventoryManagerDocument>();
        }


        public T GetCurrentDocumentOfType<T>()
            where T : Document
        {
            foreach (Document doc in OpenDocuments)
            {
                var docNative = doc as T;
                if (docNative != null)
                    return docNative;
            }

            return null;
        }

        public T OpenOrShowDocumentOfType<T>(bool showInForeground = false) 
            where T : Document
        {
            // STEP 1: Attempt to get current open Inventory Manager
                T doc = GetCurrentDocumentOfType<T>();

                if (doc != null)
                {
                    this.CurrentDocument = doc;
                }

            // STEP 2: Add home page document to OpenDocuments if it is 
            //         not already there
                if (doc == null)
                {
                    doc = Activator.CreateInstance<T>();
                    doc.Environment = this.FsMainEnvironment;

                    if (showInForeground)
                        doc.Flags |= DocumentFlags.OpenInForeground;

                    OpenDocuments.Insert(0, doc);
                }

            // RETURN: A reference to the existing, or new, document
            return doc;
        }


#endregion



#region INotifyPropertyChanged Implementation

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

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

#endregion // INotifyPropertyChanged Implementation

    }
}
