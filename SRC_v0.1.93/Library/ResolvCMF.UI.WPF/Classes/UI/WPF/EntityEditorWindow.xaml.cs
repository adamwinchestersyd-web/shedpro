using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using Resolv.CMF.Entities;
using Resolv.CMF.UI.WPF.EntityEditors;

namespace Resolv.CMF.UI.WPF
{

    #region Supporting Types

    public enum EntityEditMode : int
    {
        ChildEntity = 1,
        StandaloneEntity = 2
    }

    namespace EntityEditorWindowResources
    {
        public class EditModeToClosePanelVisibilityValueConverter : IValueConverter
        {

            public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            {
                // Convert EditMode value
                if ((value == null) || (!(value is EntityEditMode)))
                    return Visibility.Collapsed;

                switch ((EntityEditMode)value)
                {
                    case EntityEditMode.ChildEntity:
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
                if ((value == null) || (!(value is EntityEditMode)))
                    return Visibility.Collapsed;

                switch ((EntityEditMode)value)
                {
                    case EntityEditMode.ChildEntity:
                        return Visibility.Collapsed;

                    //case EntityEditMode.StandaloneEntity:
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
    /// Interaction logic for ViewerWindow.xaml
    /// </summary>
    public partial class EntityEditorWindow : Window, IEntityEditor, ICMFObjectEditorController
    {
        #region Field Declarations

        private EntitySelection _viewerTarget;

        private bool _cmfViewerCloseIsForced;
        private bool _isClosed;

        #endregion


        #region Dependency Properties

        public static readonly DependencyProperty EntityEditModeProperty =
            DependencyProperty.Register(
                "EntityEditMode",
                typeof(EntityEditMode),
                typeof(EntityEditorWindow),
                new PropertyMetadata(EntityEditMode.StandaloneEntity)
            );

        #endregion


        #region Constructors

        public EntityEditorWindow()
        {
            InitializeComponent();
        }

        static EntityEditorWindow()
        {
            Instances = new Dictionary<EntitySelection, IList<EntityEditorWindow>>();
        }

        #endregion // Constructors



        #region IEntityEditor Implementation

        /// <summary>
        /// Specifies whether the environment that is used for editing entities 
        /// within this window should be automatically disposed when the window 
        /// is closed.
        /// </summary>
        public bool EnvironmentDisposeOnClose { get; set; }


        public bool EnvironmentDisposeOnCloseIsSupported { get { return true; } }

        /// <summary>
        /// Gets the environment in use for editing the target entity/ies.
        /// </summary>
        public CMFEnvironment Environment
        {
            get
            {
                if (this.Viewer == null)
                    return null;

                if (this.Viewer.EntityEditorTarget == null)
                    return null;

                return this.Viewer.EntityEditorTarget.Environment;
            }
            set
            {
                if (this.Viewer == null)
                    throw new InvalidOperationException("Viewer not yet initialised. Cannot pass through Environment reference");

                this.Viewer.Environment = value;
            }
        }

        public EntitySelectionType EntityEditorSelectionTypesAllowed
        {
            get
            {
                return (this.Viewer != null)
                    ? this.Viewer.EntityEditorSelectionTypesAllowed
                    : EntitySelectionType.NONE;
            }
        }

        public EntitySelection EntityEditorTarget
        {
            get
            {
                return (this.Viewer != null)
                           ? this.Viewer.EntityEditorTarget
                           : null;
            }
            set
            {
                if (this.Viewer == null)
                    throw new InvalidOperationException("Cannot set Target of EntityEditorWindow without a valid Viewer reference");

                this.Viewer.EntityEditorTarget = value;
            }
        }

        public OperationResult CMFObjectSave()
        {
            // STEP 1: ABORT if not possible to continue
                if (this.Viewer == null)
                    return OperationResult.Success | OperationResult.Cancelled;

            // STEP 2: Delegate to viewer's save code if possible
                var viewerController = this.Viewer as ICMFObjectEditorController;
                if (viewerController != null)
                    return viewerController.CMFObjectSave();

            // STEP 3: Implement our own save of the viewer target
                // 3a) Ensure all in-progress edits are committed to the entity(ies)
                var result = this.CMFObjectEditorCommit();
                if (!result.IsSuccess())
                    return result;

                // 3b) Save the target entity(ies)
                var entities = this.EntityEditorTarget;
                if (entities != null)
                    result = result.CombineLinked(entities.SaveItems());

                // RETURN: Result of commit / save
                return result;
        }

        public OperationResult CMFObjectEditorCommit()
        {
            if (this.Viewer == null)
                return OperationResult.Success | OperationResult.Cancelled;

            return this.Viewer.CMFObjectEditorCommit();
        }

        public OperationResult CMFObjectEditorRollback()
        {
            if (this.Viewer == null)
                return OperationResult.Success | OperationResult.Cancelled;

            return this.Viewer.CMFObjectEditorRollback();
        }

        public event EntityEditorTargetChangedEventHandler EntityEditorTargetChanged;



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

        #endregion // IEntityEditor Implementation


        #region Public Interface

        public IEntityEditor Viewer
        {
            get { return this.ctlContent.Content as IEntityEditor; }
            set
            {
                if (this.ctlContent.Content != null)
                    UnregisterInstance(this);

                var viewer = this.Viewer;
                if (viewer != null)
                {
                    viewer.EntityEditorTargetChanged -= OnViewerEntityEditorTargetChanged;
                }
                
                this.ctlContent.Content = value;

                viewer = this.Viewer;
                if (viewer != null)
                {
                    viewer.EntityEditorTargetChanged += OnViewerEntityEditorTargetChanged;
                }

                if (this.ctlContent.Content != null)
                    RegisterInstance(this);

                // Fire a "Target Changed" event in order to refresh dependent properties / attach event listeners etc
                OnViewerEntityEditorTargetChanged(this.Viewer, new EventArgs());
            }
        }

        public EntityEditMode EntityEditMode
        {
            get { return (EntityEditMode)GetValue(EntityEditModeProperty); }
            set { this.SetValue(EntityEditModeProperty, value); }
        }


        public void RefreshTitle()
        {
            var selection = this.Viewer != null ? this.Viewer.EntityEditorTarget : null;
            if (selection == null)
            {
                this.Title = "Editing: (Nothing Selected)";
                return;
            }

            if (selection.SelectionType == EntitySelectionType.MultipleSelection)
            {
                this.Title = String.Format("Editing: {0} items", selection.Count);
                return;
            }

            string title = selection[0].GetTitleOrName();

            this.Title = !String.IsNullOrEmpty(title) ? title : "(Untitled Item)";
        }

        #endregion // Public Interface



        #region Event Handlers


        private void OnViewerEntityEditorTargetChanged(IEntityEditor sender, EventArgs e)
        {
            if (sender.EntityEditorTarget == _viewerTarget)
                return;

            // Unsubscribe from property change events from new EntitySelection
            if (_viewerTarget != null)
            {
                _viewerTarget.EntityPropertyChanged -= OnViewerTargetEntityPropertyChanged;
            }

            // Update local reference
            _viewerTarget = sender.EntityEditorTarget;

            // Subscribe to property change event from new EntitySelection
            if (_viewerTarget != null)
            {
                _viewerTarget.EntityPropertyChanged += OnViewerTargetEntityPropertyChanged;
            }

            // Call actions that should occur on change of entity selection
            RefreshTitle();
        }

        private void OnViewerTargetEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Property != null && e.Property.Name == TitledEntity.EntityType.PROPNAME_Title)
                RefreshTitle();
        }



        private void btOk_Click(object sender, RoutedEventArgs e)
        {
            // STEP 1: Save the target object(s)
                var result = this.CMFObjectSave();
                if (!result.IsSuccess())
                {
                    MessageBox.Show("The save operation reported failure. Your changes may not have been saved.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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


        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // STEP 1: Raise an event
                base.OnClosing(e);

            // STEP 2: If the close action hasn't already been cancelled, prompt the user 
            //         to abort if there are unsaved changes.
                if (!e.Cancel && !this._cmfViewerCloseIsForced)
                    e.Cancel = this.PromptForCloseCancel();

            //// STEP 3: Override any external cancellation if we have been told to force close
            //    if (e.Cancel && this._cmfViewerCloseIsForced)
            //    {
            //        e.Cancel = false;
            //    }  

            // STEP 3: Reset "Close is Forced" flag if we are about to cancel closing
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
            if (this.EntityEditMode == EntityEditMode.ChildEntity)
                return false;

            // Determine whether there are any unsaved changes
            if (this.Viewer != null)
            {
                var editorSource = this.Viewer.EntityEditorTarget;
                if (editorSource != null && !editorSource.ItemsAreSynchronized)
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



        #region Static Factory Methods

        /// <summary>
        /// Shows an entity editor window (with the default entity editor control) bound to an 
        /// instance of the specified entity in a standalone environment.
        /// </summary>
        /// <param name="system"></param>
        /// <param name="entityId"></param>
        /// <param name="singleInstanceOnly"></param>
        /// <returns></returns>
        public static EntityEditorWindow Show(CMFUserSession session, Guid entityId, bool singleInstanceOnly = true, bool showModal = false)
        {
            return Show(
                session: session, 
                entityId: entityId, 
                editorControlType: typeof(EntityEditorControl), 
                singleInstanceOnly: singleInstanceOnly, 
                showModal: showModal
            );
        }

        public static EntityEditorWindow Show(CMFUserSession session, Guid entityId, Type editorControlType, bool singleInstanceOnly = true, bool showModal = false)
        {
            // STEP 1: Attempt to get a current open instance of a window editing the specified entity
                Entity entity = session.System.Global.Entities[entityId];
                EntitySelection entities = new EntitySelection(entity);
                EntityEditorWindow result = null;
                if (singleInstanceOnly && TryGetInstance(entities, out result))
                {
                    result.Focus();
                    return result;
                }

            // STEP 2: No open window instance was found.
                CMFEnvironment environment = session.NewEnvironment();
                entity = environment.Entities[entityId];
                entities = new EntitySelection(entity);

            // RETURN: Result of new Editor window creation process
            return Show(
                entities: entities, 
                editorControlType: editorControlType, 
                singleInstanceOnly: false, 
                environmentDisposeOnClose:true, 
                showModal: showModal
            );
        }

        public static EntityEditorWindow Show(Entity entity, bool singleInstanceOnly = true, bool environmentDisposeOnClose = false, bool showModal = false)
        {
            return Show(
                entities: new EntitySelection(entity),
                editorControlType: typeof(EntityEditorControl), 
                singleInstanceOnly: singleInstanceOnly, 
                environmentDisposeOnClose: environmentDisposeOnClose, 
                showModal: showModal
            );
        }


        public static EntityEditorWindow Show(Entity entity, Type editorControlType, bool singleInstanceOnly = true, bool environmentDisposeOnClose = false, bool showModal = false)
        {
            return Show(
                entities: new EntitySelection(entity), 
                editorControlType: editorControlType, 
                singleInstanceOnly: singleInstanceOnly, 
                environmentDisposeOnClose: environmentDisposeOnClose, 
                showModal: showModal
            );
        }


        public static EntityEditorWindow Show(EntitySelection entities, Type editorControlType, bool singleInstanceOnly = true, bool environmentDisposeOnClose = false, bool showModal = false)
        {
            // STEP 1: Determine whether another window instance is open
                EntityEditorWindow result = null;
                if (singleInstanceOnly && TryGetInstance(entities, out result))
                {
                    result.Focus();
                    return result;
                }

            // STEP 2: No window instance is open. Activate a new editor of the requeste type
                object o = Activator.CreateInstance(editorControlType);
                IEntityEditor editor = o as IEntityEditor;

                if (editor == null)
                {
                    throw new Exception(String.Format("Internal Error: Could not instantiate {0}, or {0} does not implement IEntityEditor", editorControlType.Name));
                }

                editor.EntityEditorTarget = entities;

            // STEP 3: Initialise and show a new window
                result = new EntityEditorWindow();
                result.Viewer = editor;
                result.EnvironmentDisposeOnClose = environmentDisposeOnClose;

                if (showModal)
                {
                    result.EntityEditMode = EntityEditMode.ChildEntity;
                    result.ShowDialog();
                }
                else
                {
                    result.Show();
                }
                

            // RETURN: Reference to new window
            return result;
        }

        public static EntityEditorWindow Show(IEntityEditor editor, bool singleInstanceOnly = true)
        {
            if (editor == null)
                return null;

            EntityEditorWindow result = null;
            if (singleInstanceOnly && TryGetInstance(editor.EntityEditorTarget, out result))
            {
                result.Focus();
                return result;
            }

            result = new EntityEditorWindow { Viewer = editor };
            result.Show();

            return result;
        }

        #endregion // Static Factory Methods


        #region Instance Tracking

        public static bool TryGetInstance(EntitySelection entities, out EntityEditorWindow window)
        {
            IList<EntityEditorWindow> instances;
            if (TryGetInstances(entities, out instances) && (instances != null) && (instances.Count > 0))
            {
                window = instances[0];
                return true;
            }

            window = null;
            return false;
        }

        private static bool TryGetInstances(EntitySelection entities, out IList<EntityEditorWindow> instances)
        {
            if (entities == null)
            {
                instances = null;
                return false;
            }

            return Instances.TryGetValue(entities, out instances);
        }


        private static void RegisterInstance(EntityEditorWindow window)
        {
            if (window.Viewer == null)
                return;

            var key = window.Viewer.EntityEditorTarget;
            if (key == null)
                return;

            IList<EntityEditorWindow> instances;
            if (!TryGetInstances(key, out instances))
            {
                instances = new List<EntityEditorWindow>();
                Instances.Add(key, instances);
            }

            instances.Add(window);
        }

        private static void UnregisterInstance(EntityEditorWindow window)
        {
            // STEP 1: Check args
                if (window == null)
                    return;


            // STEP 2: Iterate over all "instances buckets", looking for the window instance
                var keys = new List<EntitySelection>(Instances.Keys);
                int keyIdx = 0;
                while (keyIdx < keys.Count)
                {
                    var key = keys[keyIdx];
                    IList<EntityEditorWindow> instances = Instances[key];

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


        private static Dictionary<EntitySelection, IList<EntityEditorWindow>> Instances;
        
        #endregion // Instance Tracking

    }
}
