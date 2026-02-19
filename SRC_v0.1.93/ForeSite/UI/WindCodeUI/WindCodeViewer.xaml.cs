using System;
using System.Data;
using System.Windows.Controls;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.UI;

namespace ForeSite.UI.WindCodeUI
{
    /// <summary>
    /// Interaction logic for WindCodeViewer.xaml
    /// </summary>
    public partial class WindCodeViewer : UserControl, IEntityEditor
    {


        public WindCodeViewer()
        {
            InitializeComponent();
        }



        public Entity Target
        {
            get
            {
                if (this.controller == null || this.controller.Source == null || this.controller.Source.Count < 1)
                    return null;
                
                return this.controller.Source[0];
            }
            set
            {
                this.EntityEditorTarget = (value != null) 
                    ? new EntitySelection(value) 
                    : null;
            }
        }



        #region Implementation of ICMFViewer

        public CMFEnvironment Environment
        {
            get
            {
                var target = this.EntityEditorTarget;
                return (target != null) ? target.Environment : null;
            }
            set
            {
                if (this.EntityEditorTarget == null)
                    this.EntityEditorTarget = new EntitySelection(value.Root);
                else if (this.EntityEditorTarget.Environment != value)
                    throw new ArgumentException("Cannot change environment of EntityEditorControl while it is bound to target entities!");

                // else (nothing to do)
            }
        }

        public bool EnvironmentDisposeOnClose
        {
            get { return false; }
            set { throw new ReadOnlyException(); }
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return false; }
        }

        #endregion


        #region Implementation of IEntityEditor

        public EntitySelectionType EntityEditorSelectionTypesAllowed
        {
            get { return EntitySelectionType.SingleSelection; }
        }

        public EntitySelection EntityEditorTarget
        {
            get { return this.controller.Source; }
            set 
            {
                // STEP 1: ABORT if nothing to do
                    if (this.controller.Source == value)
                        return;

                // STEP 2: Check new value
                    if (value != null && value.SelectionType == EntitySelectionType.MultipleSelection)
                        throw new ArgumentException("This viewer does not accept multiple entity selections");

                    var windCode = (value != null) ? value[0] as WindCode : null;
                    var windCodeSettingsSelection = (windCode != null) ? new EntitySelection(windCode.Settings) : null;

                // STEP 3: Store reference to new target in constituent controls
                    this.controller.Source = value;
                    this.ctlProperties.EntityEditorTarget = windCodeSettingsSelection;

                // STEP 4: RAISE a TargetChanged event
                    OnEntityEditorTargetChanged(new EventArgs());
            }
        }

        public OperationResult CMFObjectSave()
        {
            // STEP 1: Ensure all in-progress edits are committed to the entity(ies)
                var result = this.CMFObjectEditorCommit();
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Save the target entity(ies)
                if (this.controller.Source != null)
                    result = result.CombineLinked(this.controller.Source.SaveItems());

            // RETURN: Combined result of commit and save operations
            return result;
        }

        public OperationResult CMFObjectEditorCommit()
        {
            this.controller.Commit();

            return OperationResult.Success;
        }

        public OperationResult CMFObjectEditorRollback()
        {
            this.controller.Revert();

            return OperationResult.Success | OperationResult.DataChanged;
        }

        public bool CMFViewerClose(bool forceClose)
        {
            // Detatch event listeners
            this.EntityEditorTarget = null;

            // RETURN: Success
            return true;
        }

        public event EntityEditorTargetChangedEventHandler EntityEditorTargetChanged;

        public void OnEntityEditorTargetChanged(EventArgs e)
        {
            EntityEditorTargetChangedEventHandler handler = EntityEditorTargetChanged;
            if (handler != null) 
                handler(this, e);
        }

        #endregion
    }
}
