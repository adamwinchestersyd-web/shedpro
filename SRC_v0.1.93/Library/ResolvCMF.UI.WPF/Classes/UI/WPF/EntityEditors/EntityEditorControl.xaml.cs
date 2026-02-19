using System;
using System.Collections.Generic;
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
using Resolv.CMF.Entities;
using Resolv.CMF.UI;

namespace Resolv.CMF.UI.WPF.EntityEditors
{
    /// <summary>
    /// Interaction logic for EntityEditorControl.xaml
    /// </summary>
    public partial class EntityEditorControl : UserControl, IEntityEditor, ICMFObjectEditorController
    {
        private double _summaryPanelMinHeight;
        protected const double C_TARGET_DETAILS_PANEL_MIN_HEIGHT_DEFAULT = 60.0;


        public EntityEditorControl()
        {
            InitializeComponent();
        }



        public double SummaryPanelMinHeight
        {
            get { return _summaryPanelMinHeight; }
            set { _summaryPanelMinHeight = value; }
        }

        public bool ShowSummaryPanel
        {
            get { return this.ctlTargetDetails.Visibility == Visibility.Visible; }
            set
            {
                double minHeight = (value) 
                    ? this.SummaryPanelMinHeight 
                    : 0.0;

                Visibility visibility = (value) ? Visibility.Visible : Visibility.Collapsed;

                this.pnlTargetDetailsGridRow.MinHeight = 0;
                this.pnlTargetDetailsBackground.Visibility = visibility;

            }
        }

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
            get { return this.ctlPropertySheet.EnvironmentDisposeOnClose; }
            set { this.ctlPropertySheet.EnvironmentDisposeOnClose = value; }
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return this.ctlPropertySheet.EnvironmentDisposeOnCloseIsSupported; }
        }


        public Entity EntityEditorTargetEntity
        {
            get
            {
                if (this.ctlPropertySheet == null || this.ctlPropertySheet.EntityEditorTarget == null || this.ctlPropertySheet.EntityEditorTarget.Count < 1)
                    return null;

                return this.ctlPropertySheet.EntityEditorTarget[0];
            }
            set
            {
                this.EntityEditorTarget = (value != null)
                    ? new EntitySelection(value)
                    : null;
            }
        }

        public EntitySelectionType EntityEditorSelectionTypesAllowed
        {
            get
            {
                return (this.ctlPropertySheet == null) 
                    ? EntitySelectionType.NONE 
                    : ctlPropertySheet.EntitiesSelectionType;
            }
        }

        public EntitySelection EntityEditorTarget
        {
            get
            {
                if (this.ctlPropertySheet == null)
                    return null;

                return this.ctlPropertySheet.EntityEditorTarget;
            }
            set
            {
                // STEP 1: ABORT if nothing to do
                    if (ctlPropertySheet.EntityEditorTarget == value)
                        return;

                // STEP 2: Attach property sheet to specified selection
                    this.ctlPropertySheet.EntityEditorTarget = value;

                // STEP 3: Display Title / Description
                    if (value == null)
                    {
                        this.ctlTargetDetails.Target = null;
                    }
                    else if (value.SelectionType == EntitySelectionType.MultipleSelection)
                    {
                        this.ctlTargetDetails.Target = null;    // TODO: Write code to establish title / description for a "multiple selection"
                    }
                    else
                    {
                        this.ctlTargetDetails.Target = value[0];
                    } 

                // STEP 4: RAISE TargetChanged event
                    this.OnEntityEditorTargetChanged(new EventArgs());
            }
        }


        protected CMFObject TargetDetailsTarget
        {
            get { return this.ctlTargetDetails.Target; }
            set { 
                ITitledObject target = value as ITitledObject;
                this.ShowSummaryPanel = (target != null);

                this.ctlTargetDetails.Target = value;
            }

        }


        public OperationResult CMFObjectSave()
        {
            // STEP 1: Ensure all in-progress edits are committed to the entity(ies)
                var result = this.CMFObjectEditorCommit();
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Save the target entity(ies)
                var entities = this.EntityEditorTarget;
                if (entities != null)
                    result = result.CombineLinked(entities.SaveItems());

            // RETURN: Combined result of commit and save operations
            return result;
        }

        public OperationResult CMFObjectEditorCommit()
        {
            return OperationResult.Success;
        }

        public OperationResult CMFObjectEditorRollback()
        {
            this.ctlPropertySheet.Refresh(clearAll:true);

            return OperationResult.Success | OperationResult.DataChanged;
        }

        public bool CMFViewerClose(bool forceClose)
        {
            return this.ctlPropertySheet.CMFViewerClose(forceClose);
        }

        public event EntityEditorTargetChangedEventHandler EntityEditorTargetChanged;

        public void OnEntityEditorTargetChanged(EventArgs e)
        {
            EntityEditorTargetChangedEventHandler handler = EntityEditorTargetChanged;
            if (handler != null) 
                handler(this, e);
        }
    }
}
