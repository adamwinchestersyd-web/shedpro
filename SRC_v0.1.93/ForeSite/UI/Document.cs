using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

using Resolv.CMF;
using Resolv.CMF.Commanding;

namespace ForeSite.UI
{
    #region Supporting Types

    [Flags]
    public enum DocumentFlags : int
    {
        None = 0x0,
        OpenInForeground = 0x1    // Specify that when opened, the document should be automatically focused (i.e. open a new tab and switch to it immediately)
    }

    #endregion // Supporting Types


    /// <summary>
    /// Represents a document, which may have a viewer and a title, that is displayed in the User Interface
    /// </summary>
    public abstract class Document : IPanelsSource, INotifyPropertyChanged
    {
        private CommandQueue _commandQueue;
        private Control _viewer;
        private string _title;
        private CMFEnvironment _environment;


        /// <summary>
        /// Creates a new document, automatically setting properties based on the specified data object
        /// </summary>
        protected Document()
        {
            // Shared init here
        }
        

        public virtual string Title
        {
            get { return _title; }
            set
            {
                if (String.Equals(_title,value))
                    return;

                _title = value;

                OnPropertyChanged("Title");
            }
            // TODO: Consider changing this to a WPF dependency property in order to support better binding to UI controls
        }

        public Control Viewer
        {
            get { return _viewer; }
            set
            {
                if (_viewer == value)
                    return;

                Control viewerPrev = _viewer;
                _viewer = value;

                OnViewerSet(viewerPrev, _viewer);
            }
        }



        /// <summary>
        /// Gets or Sets the "context sensitive" toolbar to be displayed 
        /// in the main toolbar area
        /// </summary>
        public ToolBar ToolBar
        {
            get;
            set;
        }

        /// <summary>
        /// Gets whether the document is "synchronized" (i.e. whether it is saved). This 
        /// will be FALSE if the document is new / has unsaved changes.
        /// </summary>
        public abstract Boolean IsSynchronized
        {
            get;
            protected set;
        }


        public virtual bool Save()
        {
            try
            {
                DoSave();
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    String.Format(
                        "There was an error while saving your work. Your changes have NOT been saved!\n\nDetails of the error are as follows\nSource:{0}\nDescription:{1}",
                        ex.Source,
                        ex.Message
                    ),
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                return false;
            }
        }


        public virtual bool Close()
        {
            // STEP 1: Prompt user to save changes if appropriate
                if (!this.IsSynchronized)
                {
                    MessageBoxResult result = MessageBox.Show("Would you like to save the changes to \"" + Title + "\" before closing?\n\nChoose Yes to save, No to discard your changes, or Cancel to continue working.", "Save Changes?", MessageBoxButton.YesNoCancel, MessageBoxImage.Question, MessageBoxResult.Yes, MessageBoxOptions.None);

                    if (result == MessageBoxResult.Cancel)
                        return false;

                    if (result == MessageBoxResult.Yes)
                    {
                        if (Save() == false)
                        {
                            // There was an error while saving. Abort the attempt to close
                            return false;
                        }
                    }
                }

            // STEP 2: "Close" the document by removing it from the application's OpenDocuments collection
                ((App)(Application.Current)).OpenDocuments.Remove(this);

            // RETURN: TRUE to indicate that the document was closed
            return true;
        }

        public virtual DocumentFlags Flags
        {
            get;
            set;
        }


        public virtual void Print()
        {
            // Not implemented in base class
        }

        public virtual void PrintPreview()
        {
            // Not implemented in base class
        }

        public virtual bool IsPrintAllowed
        {
            get { return false; }
        }


        public virtual CMFEnvironment Environment
        {
            get { return this._environment; }
            set
            {
                if (this._environment == value)
                    return;

                var environmentPrevious = this._environment;
                this._environment = value;

                OnEnvironmentChanged(environmentPrevious);
            }
        }





        public virtual CommandQueue CommandQueue
        {
            get
            {
                if (_commandQueue == null)
                    _commandQueue = new CommandQueue();

                return _commandQueue;
            }
            protected set
            {
                _commandQueue = value;
            }
        }

        #region IPanelsSource Members

        public virtual PanelMetaDataCollection PanelsInfo
        {
            get
            {
                // Default Implementation: Delegate to viewer
                var viewerPanelsSource = this.Viewer as IPanelsSource;
                if (viewerPanelsSource != null)
                {
                    return viewerPanelsSource.PanelsInfo;
                }

                // Viewer was not a Panel Source. We have no panels to return information about
                return null;
            }
        }

        public virtual PanelVisibility GetPanelVisibility(string id)
        {
            // Default Implementation: Delegate to viewer
            var viewerPanelsSource = this.Viewer as IPanelsSource;
            if (viewerPanelsSource != null)
            {
                return viewerPanelsSource.GetPanelVisibility(id);
            }

            // Viewer was not a Panel Source. This method should not have been called
            throw new InvalidOperationException("This document has no panels");
        }
        public virtual void SetPanelVisibility(string id, PanelVisibility visibility)
        {
            // Default Implementation: Delegate to viewer
            var viewerPanelsSource = this.Viewer as IPanelsSource;
            if (viewerPanelsSource != null) 
            {
                viewerPanelsSource.SetPanelVisibility(id, visibility);
                return;
            }

            // Viewer was not a Panel Source. This method should not have been called
            throw new InvalidOperationException("This document has no panels");
        }

        public virtual object GetPanelControl(string id)
        {
            // Default Implementation: Delegate to viewer
            var viewerPanelsSource = this.Viewer as IPanelsSource;
            if (viewerPanelsSource != null)
            {
                return viewerPanelsSource.GetPanelControl(id);
            }

            // Viewer was not a Panel Source. This method should not have been called
            throw new InvalidOperationException("This document has no panels");
        }


        public event PanelVisibilityChangeHandler PanelVisibilityChange;

        public virtual void OnPanelVisibilityChange(IPanelsSource panelOwner, PanelMetaData panelInfo, PanelVisibility previousVisibility)
        {
            if (this.PanelVisibilityChange != null)
                PanelVisibilityChange(this, new PanelVisibilityArgs(panelOwner, panelInfo, previousVisibility)); 
        }

        #endregion



        #region Event Handlers and Implementation

        /// <summary>
        /// Overridable method that can be used to perform configuration on 
        /// viewer when set / subscribing to events etc.
        /// </summary>
        /// <param name="viewerPrev"></param>
        /// <param name="viewer"></param>
        protected virtual void OnViewerSet(Control viewerPrev, Control viewer)
        {
            // Default Implementation: Attach event listeners

            // STEP 1: Detach Panel Source event listeners from previous viewer
                var viewerPrevPanelsSource = viewerPrev as IPanelsSource;
                if (viewerPrevPanelsSource != null)
                {
                    viewerPrevPanelsSource.PanelVisibilityChange -= new PanelVisibilityChangeHandler(OnPanelVisibilityChange);    
                }

            // STEP 2: Attach Panel Source event listeners to new viewer
                var viewerPanelsSource = viewer as IPanelsSource;
                if (viewerPanelsSource != null)
                {
                    // 2a) Attach event listeners (we simply bubble the panelvisibilitychange event)
                    viewerPanelsSource.PanelVisibilityChange += new PanelVisibilityChangeHandler(OnPanelVisibilityChange);    
                }
        }

        protected abstract void DoSave();

        /// <summary>
        /// Overridable method that can be used to perform document-specific 
        /// operations on close
        /// </summary>
        public virtual void OnClose()
        {
            // Do Nothing
        }

        public virtual void OnOpen()
        {
            // Do nothing
        }

        protected virtual void OnPanelVisibilityChange(object sender, PanelVisibilityArgs e)
        {
            OnPanelVisibilityChange(this, e.PanelInfo, e.PreviousVisbility);
        }

        protected virtual void OnEnvironmentChanged(CMFEnvironment environmentPrevious)
        {
            OnPropertyChanged("Environment");
        }

        #endregion  // Event Handlers and Implementation


        #region INotifyPropertyChanged Implementation

        public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        protected void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = this.PropertyChanged;
            if (handler != null)
                handler(this, e);
        }

        #endregion // INotifyPropertyChanged Implementation

    }
}
