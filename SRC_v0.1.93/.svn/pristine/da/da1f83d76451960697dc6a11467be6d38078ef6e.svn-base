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
using ForeSite.CMF.Entities.Quotations;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.UI;

namespace ForeSite.UI.QuotationUI
{
    /// <summary>
    /// Interaction logic for QuotationLineItemEditor.xaml
    /// </summary>
    public partial class QuotationLineItemEditor : UserControl, IEntityEditor
    {
        public QuotationLineItemEditor()
        {
            InitializeComponent();
        }



        public Entity Target
        {
            get
            {
                if (this.ValueEditorControllerMain == null || this.ValueEditorControllerMain.Source == null || this.ValueEditorControllerMain.Source.Count < 1)
                    return null;

                return this.ValueEditorControllerMain.Source[0];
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
            get { return this.ValueEditorControllerMain.Source; }
            set
            {
                // STEP 1: ABORT if nothing to do
                    if (this.ValueEditorControllerMain.Source == value)
                        return;

                // STEP 2: Check new value
                    if (value != null && value.SelectionType == EntitySelectionType.MultipleSelection)
                        throw new ArgumentException("This viewer does not accept multiple entity selections");

                // STEP 3: Store reference to new target in constituent controls
                    this.ValueEditorControllerMain.Source = value;
                    this.DataContext = (value != null) ? value[0] : null;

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
                if (this.ValueEditorControllerMain.Source != null)
                    result = result.CombineLinked(this.ValueEditorControllerMain.Source.SaveItems());

            // RETURN: Combined result of commit and save operations
            return result;
        }

        public OperationResult CMFObjectEditorCommit()
        {
            this.ValueEditorControllerMain.Commit();

            return OperationResult.Success;
        }

        public OperationResult CMFObjectEditorRollback()
        {
            this.ValueEditorControllerMain.Revert();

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
            // STEP 1: Perform custom actions
                QuotationLineItem target = this.Target as QuotationLineItem;
                if (target != null)
                {
                    this.txtItem.IsEnabled =  target.IsCustom;
                    this.txtAmount.IsEnabled = target.IsCustom;

                    this.txtTaxCode.IsReadOnly = true;
                    this.txtTaxRate.IsReadOnly = true;
                }
                else
                {
                    // Disable all controls
                    this.txtItem.IsEnabled = false;
                    this.txtAmount.IsEnabled = false;

                    this.txtTaxCode.IsReadOnly = true;
                    this.txtTaxRate.IsReadOnly = true;
                }

                this.txtAdjustmentAmount.IsEnabled = false;


            // STEP 2: RAISE event
                EntityEditorTargetChangedEventHandler handler = EntityEditorTargetChanged;
                if (handler != null)
                    handler(this, e);
        }

        #endregion

    }
}
