using System;
using System.Windows.Controls;
using ForeSite.Presentation.Wizards;

namespace ForeSite.UI
{
    public sealed class WizardDocument : DocumentWithAssistant
    {
        #region Constructors

        public WizardDocument(WizardViewModel model)
            : base()
        {
            this.Flags = DocumentFlags.OpenInForeground;
            this.Model = model;
            this.Title = model.Title;

            this.ViewerContentCanScroll = false;
            this.ViewerContent = new WizardFrame(model);
            model.GoToStartPage();
            

            // TODO: Need a scrolling, and non-scrolling option that works with WizardFrame's own scrolling
            //((DocumentWithAssistantViewer)Viewer).VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
        }

        #endregion // Constructors



        #region Public Properties

        public WizardViewModel Model
        {
            get; 
            protected set; 
        }

        public override bool IsSynchronized
        {
            get
            {
                // Save button has no use for wizard
                return true;
            }

            protected set
            {
                // do nothing
            }
        }

        #endregion



        #region Document Implementation

        protected override void DoSave()
        {
            // Do nothing
        }

        protected override void OnViewerContentSet(Control contentPrev, Control content)
        {
            base.OnViewerContentSet(contentPrev, content);

            // STEP 1: Unsubscribe from old wizard frame's events
                var contentPrevNative = contentPrev as WizardFrame;
                if (contentPrevNative != null)
                {
                    contentPrevNative.WizardCancelled -= new EventHandler(wizardFrame_WizardCancelled);
                    contentPrevNative.WizardFinished -= new EventHandler(wizardFrame_WizardFinished);
                }

            // STEP 2: Subscribe to new wizard frame's events
                var contentNative = content as WizardFrame;
                if (contentNative != null)
                {
                    contentNative.WizardCancelled += new EventHandler(wizardFrame_WizardCancelled);
                    contentNative.WizardFinished += new EventHandler(wizardFrame_WizardFinished);
                }

        }

        #endregion // Document Implementation



        #region Event Handlers

        void wizardFrame_WizardCancelled(object sender, EventArgs e)
        {
            this.Close();
        }
        void wizardFrame_WizardFinished(object sender, EventArgs e)
        {
            this.Close();
        }

        #endregion // Event Handlers
    }
}
