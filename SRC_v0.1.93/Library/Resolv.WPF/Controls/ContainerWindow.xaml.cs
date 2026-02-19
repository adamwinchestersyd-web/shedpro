using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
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

namespace Resolv.WPF.Controls
{
    #region Supporting Types

    public enum ContainerWindowEditMode : int
    {
        /// <summary>
        /// Shows a "Close" button
        /// </summary>
        ReadOnly = 1,

        /// <summary>
        /// Shows "OK" and "Cancel" buttons, with call to Save handler on click of OK
        /// </summary>
        ReadWrite = 2,

        /// <summary>
        /// Shows an OK button only (which will call the Save handler). Thus, there is 
        /// no option to "cancel" and revert changes.
        /// </summary>
        ReadWriteNoCancel = 3,

        /// <summary>
        /// Hides all buttons
        /// </summary>
        SplashWindow = 4, 
    }


    public enum ContainerWindowSaveResult : int
    {
        UNDEFINED = 0,
        Success = 1,
        Failure = 2
    }


    public class ContainerWindowSaveEventArgs : EventArgs
    {
        public ContainerWindowSaveEventArgs(ContainerWindow window)
        {
            this.Window = window;
            this.Key = window != null ? window.Key : "";
        }

        public ContainerWindow Window { get; private set; }

        public string Key { get; private set; }

        public ContainerWindowSaveResult SaveResult { get; set; }

        public string SaveErrorMessage { get; set; }

        public bool IsHandled { get; set; }

        public void SetSaveResult(ContainerWindowSaveResult result, string errorMessage)
        {
            this.IsHandled = true;
            this.SaveResult = result;

            this.SaveErrorMessage = (result == ContainerWindowSaveResult.Failure) 
                ? errorMessage 
                : "";
        }
    }

    public delegate void ContainerWindowSaveEventHandler(ContainerWindow sender, ContainerWindowSaveEventArgs e);

    namespace ContainerWindowResources
    {
        public class EditModeToClosePanelVisibilityValueConverter : IValueConverter
        {

            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                // Convert EditMode value
                if ((value == null) || (!(value is ContainerWindowEditMode)))
                    return Visibility.Collapsed;

                switch ((ContainerWindowEditMode)value)
                {
                    case ContainerWindowEditMode.ReadOnly:
                        return Visibility.Visible;

                    //case EntityEditMode.StandaloneEntity:
                    default:
                        return Visibility.Collapsed;
                }
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }

        public class EditModeToOkCancelPanelVisibilityValueConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                // Convert EditMode value
                if ((value == null) || (!(value is ContainerWindowEditMode)))
                    return Visibility.Collapsed;

                switch ((ContainerWindowEditMode)value)
                {
                    case ContainerWindowEditMode.ReadWrite:
                    case ContainerWindowEditMode.ReadWriteNoCancel:
                        return Visibility.Visible;

                    //case EntityEditMode.StandaloneEntity:
                    default:
                        return Visibility.Collapsed;

                }
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }

        public class EditModeToCancelButtonVisibilityValueConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                // Convert EditMode value
                if ((value == null) || (!(value is ContainerWindowEditMode)))
                    return Visibility.Collapsed;

                switch ((ContainerWindowEditMode)value)
                {
                    case ContainerWindowEditMode.ReadWrite:
                        return Visibility.Visible;

                    //case ContainerWindowEditMode.ReadWriteNoCancel:
                    default:
                        return Visibility.Collapsed;

                }
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }


        public class EditModeToSharedControlsVisibilityConverter : IValueConverter
        {
            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                // Convert EditMode value
                if ((value == null) || (!(value is ContainerWindowEditMode)))
                    return Visibility.Collapsed;

                switch ((ContainerWindowEditMode)value)
                {
                    case ContainerWindowEditMode.SplashWindow:
                        return Visibility.Collapsed;

                    default:
                        return Visibility.Visible;

                }
            }

            public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            {
                throw new NotImplementedException();
            }
        }
    }

    #endregion // Supporting Types


    /// <summary>
    /// Interaction logic for ContainerWindow.xaml
    /// </summary>
    public partial class ContainerWindow : Window
    {
        #region Dependency Properties

        public static readonly DependencyProperty EntityEditModeProperty =
            DependencyProperty.Register(
                "EntityEditMode",
                typeof(ContainerWindowEditMode),
                typeof(ContainerWindow),
                new PropertyMetadata(ContainerWindowEditMode.ReadOnly)
            );

        #endregion

        #region Events

        public event ContainerWindowSaveEventHandler Save;

        protected void OnSave(ContainerWindowSaveEventArgs e)
        {
            ContainerWindowSaveEventHandler handler = Save;
            if (handler != null) handler(this, e);
        }

        protected virtual void OnSave()
        {
            this.OnSave(new ContainerWindowSaveEventArgs(this));
        }

        #endregion // Events


        #region Field Declarations

        private string _key;
        private bool _isClosed;

        #endregion // Field Declarations


        #region Constructors

        public ContainerWindow()
        {
            InitializeComponent();
        }

        static ContainerWindow()
        {
            Instances = new Dictionary<string, IList<ContainerWindow>>();
        }

        #endregion // Constructors



        #region Public Interface

        
        public string Key
        {
            get { return _key; }
            set
            {
                if (String.Equals(_key, value, StringComparison.Ordinal))
                    return;

                if (!String.IsNullOrEmpty(_key))
                    UnregisterInstance(this);

                _key = value;

                if (!String.IsNullOrEmpty(_key))
                    RegisterInstance(this);
            }
        }

        public UIElement Viewer
        {
            get { return this.ctlContent.Content as UIElement; }
            set
            {
                this.ctlContent.Content = value;
            }
        }

        public ContainerWindowEditMode EditMode
        {
            get { return (ContainerWindowEditMode)GetValue(EntityEditModeProperty); }
            set
            {
                // TODO: Use attached property to hide Close button when value is "SplashWindow" - see article below
                //https://stackoverflow.com/questions/743906/how-to-hide-close-button-in-wpf-window
                //https://stackoverflow.com/a/3247575

                // STEP 1: Set Edit Mode Property
                    this.SetValue(EntityEditModeProperty, value);

                // STEP 2: Set Window Appearance / Behaviours based on Edit Mode 
                    if (value == ContainerWindowEditMode.SplashWindow)
                    {
                        this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                        this.WindowStyle = WindowStyle.None;
                    }
                    else
                    {
                        this.WindowStartupLocation = WindowStartupLocation.Manual;
                        this.WindowStyle = WindowStyle.SingleBorderWindow;
                    }
            }
        }


        #endregion // Public Interface



        #region Event Handlers



        private void btOk_Click(object sender, RoutedEventArgs e)
        {
            // STEP 1: Attempt to save the model
                if (!this.DoSave())
                {
                    return;
                }

            // STEP 2: Close the window (it should now close without further 
            //         prompts as the object(s) will be synchonised)
                this.Close();
        }

        private void btCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        private void btClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        //protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        //{
        //    // STEP 1: Raise an event
        //        base.OnClosing(e);

        //    // STEP 2: If the close action hasn't already been cancelled, prompt the user 
        //    //         to abort if there are unsaved changes.
        //        // TODO: Implement Closing event with EventArgs to return dirty status

        //    //// STEP 3: Override any external cancellation if we have been told to force close
        //    //    if (e.Cancel && this._cmfViewerCloseIsForced)
        //    //    {
        //    //        e.Cancel = false;
        //    //    }  

        //}

        protected override void OnClosing(CancelEventArgs e)
        {
            base.OnClosing(e);
            if (e.Cancel)
                return;

            // If in NoCancel mode, then closing the window must cause save to be 
            // executed. However, we will not prevent the window from closing on failure
            if (this.EditMode == ContainerWindowEditMode.ReadWriteNoCancel)
            {
                this.DoSave();
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            // STEP 1: Raise an event
                base.OnClosed(e);

            // STEP 2: Unregister the window instance from the application collection 
            //         of open instances
                UnregisterInstance(this);

            // STEP 3: Tell viewer that it is being closed (and should release any resources 
            //         it's holding onto)
                if (this.Viewer != null)
                {
                    IDisposable disposableViewer = this.Viewer as IDisposable;
                    if (disposableViewer != null)
                    {
                        disposableViewer.Dispose();
                    }
                }

            // STEP 6: FLAG Closed
                this._isClosed = true;
        }



        private bool DoSave()
        {
            // STEP 1: RAISE save event for external handler
                ContainerWindowSaveEventArgs saveArgs = new ContainerWindowSaveEventArgs(this);
                this.OnSave(saveArgs);

            // STEP 2: Save the target object(s)
                if (!saveArgs.IsHandled)
                {
                    MessageBox.Show("The save operation is not implemented. Your changes may not have been saved.", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                if (saveArgs.SaveResult == ContainerWindowSaveResult.Failure)
                {
                    string message = !String.IsNullOrEmpty(saveArgs.SaveErrorMessage)
                                         ? saveArgs.SaveErrorMessage
                                         : "The save operation failed for an unspecified reason. Your changes have not been saved";

                    MessageBox.Show(message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

                if (saveArgs.SaveResult != ContainerWindowSaveResult.Success)
                {
                    MessageBox.Show("The save operation returned an unexpected result. Your changes may not have been saved.", "Internal Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }

            // RETURN: SUCCESS
            return true;
        }

        #endregion // Event Handlers


        #region Instance Tracking

        public static bool TryGetInstance(string key, out ContainerWindow window)
        {
            IList<ContainerWindow> instances;
            if (TryGetInstances(key, out instances) && (instances != null) && (instances.Count > 0))
            {
                window = instances[0];
                return true;
            }

            window = null;
            return false;
        }

        private static bool TryGetInstances(string key, out IList<ContainerWindow> instances)
        {
            if (String.IsNullOrEmpty(key))
            {
                instances = null;
                return false;
            }

            return Instances.TryGetValue(key, out instances);
        }


        private static void RegisterInstance(ContainerWindow window)
        {
            var key = window.Key;
            if (String.IsNullOrEmpty(key))
                return;

            IList<ContainerWindow> instances;
            if (!TryGetInstances(key, out instances))
            {
                instances = new List<ContainerWindow>();
                Instances.Add(key, instances);
            }

            instances.Add(window);
        }

        private static void UnregisterInstance(ContainerWindow window)
        {
            // STEP 1: Check args
            if (window == null)
                return;


            // STEP 2: Iterate over all "instances buckets", looking for the window instance
            var keys = new List<string>(Instances.Keys);
            int keyIdx = 0;
            while (keyIdx < keys.Count)
            {
                var key = keys[keyIdx];
                IList<ContainerWindow> instances = Instances[key];

                // Iterate over all instances for the current entity selection "key"
                int i = 0;
                while (i < instances.Count)
                {
                    if (instances[i] == window)
                    {
                        instances.RemoveAt(i);
                        continue;
                    }

                    i++;
                }

                if (instances.Count == 0)
                {
                    Instances.Remove(key);
                    keys.RemoveAt(keyIdx);
                    continue;
                }

                keyIdx++;
            }

        }


        private static Dictionary<string, IList<ContainerWindow>> Instances;

        #endregion // Instance Tracking


        #region Static Factory Methods

        /// <summary>
        /// Displays an existing instance, or initialises a new container window containing a dynamically 
        /// created viewer control. The ViewerInitializer delegate will be passed the string key of the 
        /// window AND an object reference (which should contain the object being displayed/edited in the 
        /// viewer, or some information to identify what to display in the viewer)
        /// </summary>
        /// <param name="key"></param>
        /// <param name="title"></param>
        /// <param name="editMode"></param>
        /// <param name="viewerInitializer">Delegate that accepts a string argument (the window key) and an object (the context for the viewer) and returns a WPF UIElement, ready to be displayed in the window</param>
        /// <param name="viewerContext"></param>
        /// <param name="singleInstanceOnly"></param>
        /// <param name="saveHandler"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public static ContainerWindow Show(string key, string title, ContainerWindowEditMode editMode, Func<string, object, UIElement> viewerInitializer, object viewerContext, bool singleInstanceOnly = true, ContainerWindowSaveEventHandler saveHandler = null, double? width = null, double? height = null, bool showWindow = true)
        {
            // STEP 1: Determine whether another window instance is open
                ContainerWindow result = null;
                if (singleInstanceOnly && TryGetInstance(key, out result))
                {
                    result.Focus();
                    return result;
                }

            // STEP 2: Initialise a new viewer
                var viewer = viewerInitializer(key, viewerContext);

            // STEP 3: Initialise a new window
                result = InitializeWindow(key, title, editMode, viewer, saveHandler, width, height);

            // STEP 4: Show window
                if (showWindow)
                {
                    result.Show();
                }

            // RETURN: Reference to new window
            return result;
        }


        public static ContainerWindow Show(string key, string title, ContainerWindowEditMode editMode, UIElement viewer, bool singleInstanceOnly = true, ContainerWindowSaveEventHandler saveHandler = null, double? width = null, double? height = null, bool showWindow = true, Window ownerWindow = null)
        {
            // STEP 1: Determine whether another window instance is open
                ContainerWindow result = null;
                if (singleInstanceOnly && TryGetInstance(key, out result))
                {
                    result.Focus();
                    return result;
                }

            // STEP 2: Initialise a new window
                result = InitializeWindow(key, title, editMode, viewer, saveHandler, width, height);

            // STEP 3: Show window
                if (showWindow)
                {
                    if (ownerWindow != null)
                    {
                        result.Owner = ownerWindow;
                        result.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                    }

                    result.Show();
                }

            // RETURN: Reference to new window
            return result;
        }


        private static ContainerWindow InitializeWindow(string key, string title, ContainerWindowEditMode editMode, UIElement viewer, ContainerWindowSaveEventHandler saveHandler = null, double? width = null, double? height = null)
        {
            ContainerWindow result = new ContainerWindow
                                         {
                                             Key = key, 
                                             Title = title, 
                                             EditMode = editMode, 
                                             Viewer = viewer
                                         };

            if (saveHandler != null)
            {
                result.Save += saveHandler;
            }

            if (width != null)
            {
                result.Width = width.Value;
            }

            if (height != null)
            {
                result.Height = height.Value;
            }

            return result;
        }


        #endregion // Static Factory Methods
    }
}
