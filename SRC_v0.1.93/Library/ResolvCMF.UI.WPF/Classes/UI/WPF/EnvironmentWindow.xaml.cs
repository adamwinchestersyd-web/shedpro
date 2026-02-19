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
using Resolv.CMF.UI;
using Resolv.CMF.UI.WPF;

namespace Resolv.CMF.UI.WPF
{
    /// <summary>
    /// Interaction logic for EnvironmentWindow.xaml
    /// </summary>
    public partial class EnvironmentWindow : Window, ICMFViewer
    {
        #region Field Declarations

        private string _instanceKey;

        #endregion


        #region Constructors

        public EnvironmentWindow()
        {
            InitializeComponent();
        }

        static EnvironmentWindow()
        {
            Instances = new Dictionary<string, IList<EnvironmentWindow>>();
        }

        #endregion // Constructors


        #region ICMFViewer Implementation


        public bool EnvironmentDisposeOnClose { get; set; }


        public bool EnvironmentDisposeOnCloseIsSupported { get { return true; } }


        public CMFEnvironment Environment
        {
            get
            {
                if (this.Viewer == null)
                    return null;

                return this.Viewer.Environment;
            }
            set
            {
                if (this.Viewer == null)
                    throw new InvalidOperationException("Viewer not yet initialised. Cannot pass through Environment reference");

                this.Viewer.Environment = value;
            }
        }

        public bool CMFViewerClose(bool forceClose)
        {
            // STEP 1: Store forcer close parameter for re-use during window.Closed()
                this._cmfViewerCloseIsForced = forceClose;

            // STEP 2: Close this window. OnClosed handler will dispose of environment 
            //         and pass on CMFViewerClose call if instructed
                this.Close();

            // RETURN: TRUE if succesfully closed.
            return this._isClosed;
        }

        #endregion ICMFViewer Implementation


        #region Public Properties

        public ICMFViewer Viewer
        {
            get { return this.content.Content as ICMFViewer; }
            set
            {
                var viewer = this.content.Content as ICMFViewer;
                if (value == viewer)
                    return;
                
                UnregisterInstance(this);

                this.content.Content = value;

                RegisterInstance(this);

            }
        }

        public string InstanceKey
        {
            get { return _instanceKey; }
            set
            {
                if (_instanceKey == value)
                    return;

                UnregisterInstance(this);

                _instanceKey = value;

                RegisterInstance(this);
            }
        }


        #endregion // Public Properties


        #region Event Handlers

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // STEP 1: Raise an event
                base.OnClosing(e);

            //// STEP 2: Override any external cancellation if we have been told to force close
            //    if (e.Cancel && this._cmfViewerCloseIsForced)
            //    {
            //        e.Cancel = false;
            //    }  

            // STEP 2: Reset "Close is Forced" flag if we are about to cancel closing
                if (e.Cancel)
                    this._cmfViewerCloseIsForced = false;
        }


        protected override void OnClosed(EventArgs e)
        {
            // STEP 1: Raise an event
                base.OnClosed(e);

            // STEP 2: Unregister the window instance from the application collection 
            //         of open instances
                UnregisterInstance(this);

            // STEP 3: Because our Environment reference comes from the Viewer, store a 
            //         reference to the environment before telling viewer to close/dispose.
                var environment = this.Environment;

            // STEP 4: Tell viewer that it is being closed (and should release any resources 
            //         it's holding onto)
                if (this.Viewer != null)
                {
                    this.Viewer.CMFViewerClose(true);
                }

            // STEP 5: Dispose of environment if auto dispose is on 
                if (this.EnvironmentDisposeOnClose)
                {
                    if (environment != null)
                        environment.Dispose();
                }

            // STEP 6: FLAG Closed
                this._isClosed = true;
        }

        #endregion



        #region Static Factory Methods

        public static EnvironmentWindow Show(CMFEnvironment environment, Type viewerControlType, string instanceKey = "", bool singleInstanceOnly = true, bool environmentDisposeOnClose = false, string title = "")
        {
            // STEP 1: Determine whether another window instance is open
                EnvironmentWindow result = null;
                if (singleInstanceOnly && TryGetInstance(GetInstanceKey(viewerControlType, instanceKey), out result))
                {
                    result.Focus();
                    return result;
                }

            // STEP 2: No window instance is open. Activate a new viewer of the requested type
                object o = Activator.CreateInstance(viewerControlType);
                ICMFViewer viewer = o as ICMFViewer;
                if (viewer == null)
                {
                    throw new Exception(String.Format("Internal Error: Could not instantiate {0}, or {0} does not implement IEntityEditor", viewerControlType.Name));
                }
                viewer.Environment = environment;

            // RETURN: Reference to new window
            return Show(viewer, instanceKey, singleInstanceOnly, environmentDisposeOnClose, title);
        }


        public static EnvironmentWindow Show(ICMFViewer viewer, string instanceKey = "", bool singleInstanceOnly = true, bool environmentDisposeOnClose = false, string title = "")
        {
            // STEP 1: Attempt to find existing instance of window. Return 
            //         that instance if we have been asked to maintain 
            //         only one instance of the window
                EnvironmentWindow result = null;
                if (singleInstanceOnly && TryGetInstance(GetInstanceKey(viewer, instanceKey), out result))
                {
                    result.Focus();
                }

            // STEP 2: Initialise a new instance
                if (result == null)
                {
                    result = new EnvironmentWindow
                    {
                        InstanceKey = instanceKey,
                        Viewer = viewer
                    };
                    result.Show();                    
                }

            // STEP 3: Ensure common properties are set
                result.EnvironmentDisposeOnClose = environmentDisposeOnClose;
                if (!String.IsNullOrEmpty(title))
                {
                    result.Title = title;
                }

            // RETURN: A reference to the new, or existing instance
            return result;
        }

        #endregion // Static Factory Methods



        #region Instance Tracking

        private static readonly Dictionary<string, IList<EnvironmentWindow>> Instances;
        private bool _isClosed;
        private bool _cmfViewerCloseIsForced;


        private static string GetInstanceKey(EnvironmentWindow window)
        {
            if (window == null)
                return null;

            return GetInstanceKey(
                (window.Viewer != null) ? window.Viewer.GetType() : null, 
                window.InstanceKey
            );
        }

        private static string GetInstanceKey(ICMFViewer viewer, string instanceKey)
        {
            return GetInstanceKey(
                (viewer != null) ? viewer.GetType() : null, 
                instanceKey
            );
        }

        private static string GetInstanceKey(Type viewerType, string instanceKey)
        {
            if (!String.IsNullOrEmpty(instanceKey))
                return instanceKey;

            if (viewerType == null)
                return "DEFAULT";

            return String.Concat("{ViewerType:", viewerType.FullName, "}");
        }




        public static bool TryGetInstance(ICMFViewer viewer, out EnvironmentWindow window)
        {
            if (viewer == null)
                throw new ArgumentNullException("viewer");

            return TryGetInstance(viewer.GetType().FullName, out window);
        }

        public static bool TryGetInstance(string key, out EnvironmentWindow window)
        {
            IList<EnvironmentWindow> instances;
            if (TryGetInstances(key, out instances) && (instances != null) && (instances.Count > 0))
            {
                window = instances[0];
                return true;
            }

            window = null;
            return false;
        }

        private static bool TryGetInstances(string key, out IList<EnvironmentWindow> instances)
        {
            if (String.IsNullOrEmpty(key))
            {
                instances = null;
                return false;
            }

            return Instances.TryGetValue(key, out instances);
        }




        private static void RegisterInstance(EnvironmentWindow window)
        {
            if (window.Viewer == null)
                return;

            string key = GetInstanceKey(window);
            if (key == null)
                return;

            IList<EnvironmentWindow> instances;
            if (!TryGetInstances(key, out instances))
            {
                instances = new List<EnvironmentWindow>();
                Instances.Add(key, instances);
            }

            instances.Add(window);
        }

        private static void UnregisterInstance(EnvironmentWindow window)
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
                IList<EnvironmentWindow> instances = Instances[key];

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

        #endregion // Instance Tracking
    }
}
