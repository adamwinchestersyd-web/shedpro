using Resolv.CMF.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;

namespace Resolv.CMF.UI.WPF
{
    public abstract class EntityEditorBase : UserControl, IEntityEditor, ICMFObjectEditorController
    {
        public CMFEnvironment Environment
        {
            get
            {
                var target = this.EntityEditorTarget;
                return (target != null) ? target.Environment : null;
            }
            set
            {
                CMFEnvironment previousEnvironment = this.Environment;

                if (this.EntityEditorTarget == null)
                    this.EntityEditorTarget = new EntitySelection(value.Root);
                else if (this.EntityEditorTarget.Environment != value)
                    throw new ArgumentException("Cannot change environment of EntityEditorControl while it is bound to target entities!");

                // else (nothing to do)

                if (this.Environment != previousEnvironment)
                {
                    this.OnEnvironmentChanged(previousEnvironment, this.Environment);
                }
            }
        }


        public virtual bool EnvironmentDisposeOnClose
        {
            get { return _environmentDisposeOnClose; }
            set
            {
                if (!this.EnvironmentDisposeOnCloseIsSupported && value)
                {
                    throw new ArgumentException("EntityEditorBase.EnvironmentDisposeOnClose cannot be set to true for the current control, as it does not support this mode.");
                }

                _environmentDisposeOnClose = value;
            }
        }

        public virtual bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return false; }
        }


        public Entity EntityEditorTargetEntity
        {
            get
            {
                EntitySelection selection = this.EntityEditorTarget;
                return (selection != null && selection.Count > 0) ? selection[0] : null;
            }
            set
            {
                this.EntityEditorTarget = (value != null)
                    ? new EntitySelection(value)
                    : null;
            }
        }

        public virtual EntitySelectionType EntityEditorSelectionTypesAllowed
        {
            get
            {
                return EntitySelectionType.SingleSelection;
            }
        }

        public EntitySelection EntityEditorTarget
        {
            get
            {
                return this._entityEditorTarget;
            }
            set
            {
                // STEP 1: ABORT if nothing to do
                    if (this._entityEditorTarget == value)
                        return;

                    // TODO: Listen for collection change events
                    //this._entityEditorTarget.CollectionChanged

                // STEP 2: Get "Previous" values
                    CMFEnvironment previousEnvironment = this.Environment;

                // STEP 3: Store selection
                    this._entityEditorTarget = value;

                // STEP 3: RAISE TargetChanged event
                    this.OnEntityEditorTargetChanged(new EventArgs());

                // STEP 4: RAISE EnvironmentChanged
                    if (this.Environment != previousEnvironment)
                    {
                        this.OnEnvironmentChanged(previousEnvironment, this.Environment);
                    }
            }
        }

        private EntitySelection _entityEditorTarget;
        private bool _environmentDisposeOnClose;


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
            return OperationResult.Success | OperationResult.DataChanged;
        }

        public virtual bool CMFViewerClose(bool forceClose)
        {
            return true;
        }


        public event EntityEditorTargetChangedEventHandler EntityEditorTargetChanged;




        #region Implementation Details

        protected virtual void OnEntityEditorTargetChanged(EventArgs e)
        {
            EntityEditorTargetChangedEventHandler handler = EntityEditorTargetChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnEnvironmentChanged(CMFEnvironment oldEnvironment, CMFEnvironment newEnvironment)
        {
            // Nothing to do
        }

        #endregion // Implementation Details


    }
}
