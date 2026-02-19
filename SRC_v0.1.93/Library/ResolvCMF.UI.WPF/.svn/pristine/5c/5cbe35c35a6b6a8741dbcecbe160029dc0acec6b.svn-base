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
using Resolv.CMF.AccessControl;

namespace Resolv.CMF.UI.WPF.AccessControl
{
    /// <summary>
    /// Interaction logic for AclEditorWindow.xaml
    /// </summary>
    public partial class AclEditorWindow : Window, ICMFObjectEditor
    {
        #region Field Declarations

        private bool _cmfViewerCloseIsForced;
        private bool _isClosed;

        #endregion


        #region Constructors

        public AclEditorWindow(ISecurableObject target) 
            : this()
        {
            this.Target = target;
        }

        public AclEditorWindow()
        {
            InitializeComponent();
        }

        static AclEditorWindow()
        {
            Instances = new Dictionary<CMFIdentifier, IList<AclEditorWindow>>();
        }

        #endregion // Constructors


        #region Static Factory Methods

        public static AclEditorWindow Show(ISecurableObject target, bool singleInstanceOnly = true, bool environmentDisposeOnClose = false)
        {
            // STEP 1: Attempt to get a current open instance of a window editing the specified entity
                AclEditorWindow win = null;
                if (singleInstanceOnly && TryGetInstance(target.Identifier, out win))
                {
                    win.Focus();
                }

            // STEP 2: Create new instance
                if (win == null)
                {
                    win = new AclEditorWindow(target)
                    {
                        EnvironmentDisposeOnClose = environmentDisposeOnClose
                    };
                    win.Show();                    
                }

            // RETURN: Reference to new or existing window
            return win;
        }

        #endregion // Static Factory Methods


        #region Public Properties / Methods

        private CMFEnvironment _environment;
        public CMFEnvironment Environment
        {
            get { return _environment; }
            set
            {
                if (_environment == value)
                    return;

                _environment = value;
            }
        }

        public bool EnvironmentDisposeOnClose
        {
            get; set; 
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return true; }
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


        public static string GetSecurableObjectTitle(ISecurableObject securableObject)
        {
            if (securableObject == null)
                return "(No Object Selected)";

            var titledObject = securableObject as ITitledObject;
            string title = (titledObject != null) ? titledObject.Title : securableObject.ToString();

            return String.Format("Edit Permissions for \"{0}\"", title);
        }


        public ISecurableObject Target
        {
            get { return this.ctlAclEditor.Target; }
            set
            {
                if (this.ctlAclEditor.Target == value)
                    return;


                if (this.ctlAclEditor.Content != null)
                    UnregisterInstance(this);


                this.ctlAclEditor.Target = value;
                this.ctlTargetDetails.Target = value as CMFObject;
                this.ctlEffectivePermissionsViewer.Target = value;
                this.Title = GetSecurableObjectTitle(value);

                this.Environment = (value != null) ? value.Environment : null;

                if (this.ctlAclEditor.Content != null)
                    RegisterInstance(this);               
            }
        }

        #endregion // Public Properties / Methods



        #region Event Handlers

        private void btCancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btOk_Click(object sender, RoutedEventArgs e)
        {
            var acl = this.Target.Acl;
            if (acl != null)
            {
                OperationResult result = acl.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced});
                if (!result.IsSuccess())
                {
                    MessageBox.Show(
                        "Could not save the Access Control List due to an unknown error",
                        "Internal Error. ACL not saved", 
                        MessageBoxButton.OK, 
                        MessageBoxImage.Error
                    );
                    return;
                }
            }

            this.Close();
        }

        private void btClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }


        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // STEP 1: Raise an event
                base.OnClosing(e);

            // STEP 2: If the close action hasn't already been cancelled, prompt the user 
            //         to abort if there are unsaved changes.
                if (!e.Cancel && !this._cmfViewerCloseIsForced)
                {
                    e.Cancel = this.PromptForCloseCancel();    
                }

            // STEP 3: Override any external cancellation if we have been told to force close
                if (e.Cancel && this._cmfViewerCloseIsForced)
                {
                    e.Cancel = false;
                }  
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
                //if (this.ctlAclEditor != null)
                //{
                //    this.ctlAclEditor.CMFViewerClose(true);
                //}

            // STEP 5: Dispose of environment if auto dispose is on 
                if (this.EnvironmentDisposeOnClose)
                {
                    if (environment != null)
                        environment.Dispose();
                }

            // STEP 6: FLAG Closed
                this._isClosed = true;
        }


        #endregion // Event Handlers



        #region Private Methods

        /// <summary>
        /// Prompts the user to cancel closing the window and return (to save unsaved changes). If 
        /// there are no unsaved changes, then no prompt will be shown.
        /// </summary>
        /// <returns>TRUE if the window closing "operation" is to be cancelled</returns>
        private bool PromptForCloseCancel()
        {
            // Do not prompt to save changes if this window is part of a group of 
            // editor windows (and the load/save will be handled by a "parent" window).
            //if (this.EntityEditMode == EntityEditMode.ChildEntity)
            //    return false;

            // Determine whether there are any unsaved changes
            if (this.ctlAclEditor.Acl != null)
            {
                if (!this.ctlAclEditor.Acl.IsSynchronized)
                {
                    var response =
                        MessageBox.Show(
                            "You have unsaved changes. Are you sure you wish to cancel?\r\n" +
                            "\r\n" +
                            "Click Yes to discard your unsaved changes and close the window. " +
                            "Click No to continue working.",
                            "Discard Changes?",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Warning
                        );

                    if (response == MessageBoxResult.No)
                        return true;
                }
            }

            // RETURN: FALSE (continue with window closing)
            return false;
        }

        #endregion // Private Methods




        #region Instance Tracking

        public static bool TryGetInstance(CMFIdentifier targetId, out AclEditorWindow window)
        {
            IList<AclEditorWindow> instances;
            if (TryGetInstances(targetId, out instances) && (instances != null) && (instances.Count > 0))
            {
                window = instances[0];
                return true;
            }

            window = null;
            return false;
        }

        private static bool TryGetInstances(CMFIdentifier targetId, out IList<AclEditorWindow> instances)
        {
            if (targetId == null)
            {
                instances = null;
                return false;
            }

            return Instances.TryGetValue(targetId, out instances);
        }


        private static void RegisterInstance(AclEditorWindow window)
        {
            var key = window.Target.Identifier;
            if (key == null)
                return;

            IList<AclEditorWindow> instances;
            if (!TryGetInstances(key, out instances))
            {
                instances = new List<AclEditorWindow>();
                Instances.Add(key, instances);
            }

            instances.Add(window);
        }

        private static void UnregisterInstance(AclEditorWindow window)
        {
            // STEP 1: Check args
            if (window == null)
                return;


            // STEP 2: Iterate over all "instances buckets", looking for the window instance
            var keys = new List<CMFIdentifier>(Instances.Keys);
            int keyIdx = 0;
            while (keyIdx < keys.Count)
            {
                var key = keys[keyIdx];
                IList<AclEditorWindow> instances = Instances[key];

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


        private static Dictionary<CMFIdentifier, IList<AclEditorWindow>> Instances;

        #endregion // Instance Tracking

        #region Implementation of ICMFObjectEditor

        public OperationResult CMFObjectEditorCommit()
        {
            throw new NotImplementedException();
        }

        public OperationResult CMFObjectEditorRollback()
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
