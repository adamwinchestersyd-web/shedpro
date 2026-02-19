using System;
using System.Windows.Controls;
using ForeSite.Presentation.DocumentControls;
using Resolv.Extensions.System;

namespace ForeSite.UI
{
    /// <summary>
    /// Represents a document, which may have a viewer and a title ans also a user-sizable assist panel
    /// to the right of the main content, that is displayed in the User Interface
    /// </summary>
    public abstract class DocumentWithAssistant : Document, IPanelsSource
    {
        private Control _viewerContent;

        protected DocumentWithAssistant()
            : base()
        {
            this.Viewer = new DocumentWithAssistantViewer();
        }


        protected DocumentWithAssistantViewer ViewerNative
        {
            get
            {
                return Converters.CastTo<DocumentWithAssistantViewer>(
                    this.Viewer, 
                    ensureNonNull: true, 
                    exceptionTemplate:"DocumentWithAssistant cannot get Native Viewer. Either the viewer (type {1}) is of the wrong type, or is not initialised"
                );
            }
        }

        public Control ViewerContent
        {
            get { return _viewerContent; }
            set
            {
                var viewer = this.Viewer as DocumentWithAssistantViewer;
                if (viewer == null)
                    throw new InvalidOperationException("Cannot set viewer content because viewer is either null, or not a DocumentWithAssistantViewer");

                viewer.ViewerContent = value;   // This will raise a PropertyChanged notification, which will cause _viewerContent to be synced.
            }
        }

        public bool ViewerContentCanScroll
        {
            get { return this.ViewerNative.ViewerContentCanScroll; }
            set { this.ViewerNative.ViewerContentCanScroll = value; }
        }

        protected void SyncViewerContent()
        {
            var viewer = this.Viewer as DocumentWithAssistantViewer;
            var viewerContent = (viewer != null) ? viewer.ViewerContent : null;

            if (_viewerContent == viewerContent)
                return;

            var viewerContentPrev = _viewerContent;
            _viewerContent = viewerContent;

            OnViewerContentSet(viewerContentPrev, viewerContent);
        }


        protected override void OnViewerSet(Control viewerPrev, Control viewer)
        {
            base.OnViewerSet(viewerPrev, viewer);

            // STEP 1: Unsubscribe from old DocumentWithAssistantViewer events
                var viewerPrevNative = viewerPrev as DocumentWithAssistantViewer;
                if (viewerPrevNative != null)
                {
                    viewerPrevNative.PropertyChanged -= new System.ComponentModel.PropertyChangedEventHandler(_viewer_PropertyChanged); 
                }

            // STEP 2: Subscribe to new DocumentWithAssistantViewer events
                var viewerNative = viewer as DocumentWithAssistantViewer;
                if (viewerNative != null)
                {
                    viewerNative.PropertyChanged += new System.ComponentModel.PropertyChangedEventHandler(_viewer_PropertyChanged);
                }

            // Viewer content may have changed along with the viewer. Update our local _viewerContent reference
                SyncViewerContent();
        }

        private void _viewer_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            // OPTION 1: Handle changes in ViewerContent property
            if (e.PropertyName == DocumentWithAssistantViewer.PROPERTYNAME_ViewerContent)
                SyncViewerContent();

        }


        protected virtual void OnViewerContentSet(Control contentPrev, Control content)
        {
            // Default implementation: Do nothing  
        }


    }
}
