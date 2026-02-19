using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

using System.Windows.Input;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using ForeSite.Designer.Dimensioning;
using ForeSite.UI;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;

namespace ForeSite.Designer.Tools
{
    #region Supporting Types

    public enum ToolTerminatingMode
    {
        Finished,   //Or rename to "Completed". This means the tool has finished it's task ans is ending via itself
        Deactivated //Or rename to "Aborted". This means the tool is requested to be ternimated from an outside source - it doesn't necesarily mean the task is NOT completed
    };

    public class ToolFinishedArgs : EventArgs
    {
        

        public ToolFinishedArgs(IList<Entity> selectionSuggestion, Tool toolSuggestion, ToolTerminatingMode terminatingMode)
        {
            SelectionSuggestion = selectionSuggestion;
            ToolSuggestion = toolSuggestion;
            TerminatingMode = terminatingMode;
        }

        /// <summary>
        /// Suggested list of components that will be selected after the current tool is 
        /// deactivated. This will apply only if the next tool to be activated is an 
        /// ISelectionSource (such as the pointer tool). Otherwise it is ignored. 
        /// 
        /// If set to NULL then any existing/default selection will be left intact. To 
        /// force an empty selection pass an empty List.
        /// </summary>
        public IList<Entity> SelectionSuggestion
        {
            get;
            set;
        }

        /// <summary>
        /// Suggested tool that should be activated after the current tool is deactivated. If 
        /// this is set to NULL then the application will choose the default tool.
        /// </summary>
        public Tool ToolSuggestion
        {
            get;
            set;
        }

        public ToolTerminatingMode TerminatingMode
        {
            get;
            set;
        }
    }

    public delegate void ToolFinishedEventHandler(Tool sender, ToolFinishedArgs e);

    #endregion // Supporting Types



    public enum BuildingDesignViewerPanelPriority : int
    {
        AssistantPriority,
        ErrorPriority
    }



    public abstract class Tool : IAssistantSource
    {
        internal Tool()
        {
            // Default Constructor
        }

        private List<DrawingController> _drawingControllers;
        private Dictionary<Type,List<DrawingController>> _drawingControllersByType;

        protected ImageSource _icon;
        private BuildingDesignEnvironment _environment;
        protected DrawingElement _mouseOverElement;
        protected bool _overrideElementCursor = false;
        private BuildingDesignViewerPanelPriority _panelPriority = BuildingDesignViewerPanelPriority.AssistantPriority;

        public event ToolFinishedEventHandler ToolFinished;

        private Dictionary<DrawingController, ModelAxisDirection> _viewDirectionRestoreList;



        private Dictionary<DrawingController, ModelAxisDirection> ViewDirectionRestoreList
        {
            get 
            {
                return 
                    _viewDirectionRestoreList ?? 
                    (_viewDirectionRestoreList = new Dictionary<DrawingController, ModelAxisDirection>(this.DrawingControllers.Count));
            }
        }

        public bool SetViewDirection(DrawingController drawingController, ModelAxisDirection direction)
        {
            // STEP 1: Check arguments and abort if nothing to do
                var orthoDrawingController = drawingController as OrthographicDrawingController;
                if (orthoDrawingController == null) return false;
                if (orthoDrawingController.DrawingViewDirection == direction) return false;

            // STEP 2: Record current view direction for later restore
                this.ViewDirectionRestoreList[orthoDrawingController] = orthoDrawingController.DrawingViewDirection;

            // STEP 3: Assign new view direction
                orthoDrawingController.DrawingViewDirection = direction;

            // RETURN: View direction changed
            return true;
        }

        public bool RestoreViewDirection(DrawingController drawingController)
        {
            // STEP 1: Check arguments and abort if nothing to do
                var orthoDrawingController = drawingController as OrthographicDrawingController;
                if (orthoDrawingController == null) return false;

            // STEP 2: Determine whether there is a previous view direction to restore
                ModelAxisDirection previousViewDirection;
                if (!this.ViewDirectionRestoreList.TryGetValue(orthoDrawingController, out previousViewDirection))
                    return false;

            // STEP 3: Restore previous view direction
                orthoDrawingController.DrawingViewDirection = previousViewDirection;

            // STEP 4: UN-FLAG drawing controller restore direction
                this.ViewDirectionRestoreList.Remove(orthoDrawingController);

            // RETURN: View direction restored
            return true;
        }

        public bool SetViewDirections(ModelAxisDirection direction)
        {
            bool result = false;
            foreach (var drawingController in this.DrawingControllers)
            {
                result |= SetViewDirection(drawingController, direction);
            }

            return result;
        }

        public bool RestoreViewDirections()
        {
            bool result = false;
            foreach (var drawingController in this.DrawingControllers)
            {
                result |= RestoreViewDirection(drawingController);
            }

            return result;
        }



        /// <summary>
        /// Comma-separated list of names that the tool applies to. Can set the 
        /// special value ALL to have tool available on all layers.
        /// </summary>
        public string LayerNames
        {
            get { return GetLayerNames(this._layerNamesCollection, nullMeansAll: true); }
            set { SetLayerNames(value, ref this._layerNamesCollection, nullMeansAll: true); }
        }
        public IList<string> LayerNamesList
        {
            get { return GetLayerNamesList(this._layerNamesCollection); }
            set { SetLayerNamesCollection(ref this._layerNamesCollection, value); }
        }


        /// <summary>
        /// Comma-separated list of layer names that the tool should not be displayed on. May be used 
        /// in conjunction with LayerNames=ALL to hide the tool from specific layers.
        /// </summary>
        public string LayerNamesExcluded
        {
            get { return GetLayerNames(this._layerNamesExcludedCollection, nullMeansAll: false); }
            set { SetLayerNames(value, ref this._layerNamesExcludedCollection, nullMeansAll: false); }
        }
        public IList<string> LayerNamesExcludedList
        {
            get { return GetLayerNamesList(this._layerNamesExcludedCollection); }
            set { SetLayerNamesCollection(ref this._layerNamesExcludedCollection, value); }
        }


        /// <summary>
        /// Returns TRUE if this tool should be active/visible in the specified layer
        /// </summary>
        /// <param name="layerName"></param>
        /// <returns></returns>
        public bool IsActiveInLayer(string layerName)
        {
            if (String.IsNullOrEmpty(layerName))
                return false;

            bool isIncluded = (this._layerNamesCollection == null) || this._layerNamesCollection.Contains(layerName);
            bool isExcluded = (this._layerNamesExcludedCollection != null && this._layerNamesExcludedCollection.Contains(layerName));

            return isIncluded && !isExcluded;
        }




        #region Layer Names Implementation

        private HashSet<string> _layerNamesCollection;
        private HashSet<string> _layerNamesExcludedCollection;

        private void SetLayerNames(string value, ref HashSet<string> layerNamesCollection, bool nullMeansAll)
        {
            if (value == null || (value == DrawingLayer.AllLayersName && nullMeansAll))
            {
                layerNamesCollection = null;
                return;
            }

            SetLayerNamesCollection(ref layerNamesCollection, value.Split(','));
        }

        private string GetLayerNames(HashSet<string> layerNamesCollection, bool nullMeansAll)
        {
            var layerNamesList = GetLayerNamesList(layerNamesCollection);
            if (layerNamesList == null)
            {
                return (nullMeansAll) ? DrawingLayer.AllLayersName : "";
            }

            return String.Join(",", layerNamesList);
        }

        private IList<string> GetLayerNamesList(HashSet<string> layerNamesCollection)
        {
            return (layerNamesCollection != null)
                            ? new List<string>(layerNamesCollection)
                            : (IList<string>)null;
        }


        private void SetLayerNamesCollection(ref HashSet<string> layerNamesCollection, IList<string> layerNames)
        {
            if (layerNames == null)
            {
                layerNamesCollection = null;
            }
            else
            {
                layerNamesCollection = new HashSet<string>();
                foreach (string layerName in layerNames)
                {
                    layerNamesCollection.Add(layerName);
                }
            }
        }

        #endregion // Layer Names Implementation



        public IInterativeElement InputCaptureTarget
        {
            get;
            protected set;
        }

        public bool IsInputCaptured(IInterativeElement target)
        {
            return (target == InputCaptureTarget);
        }

        public virtual ImageSource Icon
        {
            get
            {
                return _icon;
            }
        }

        public virtual string Name
        {
            get
            {
                return this.GetType().Name;
            }
        }

        public abstract string Label
        {
            get;
        }

        public abstract string Description
        {
            get;
        }

        public ToolArgs ActivationArgs
        {
            get;
            set;
        }

        public BuildingDesignViewerPanelPriority PanelPriority
        {
            get { return _panelPriority; }
            set { _panelPriority = value; }
        }

        /// <summary>
        /// Gets or sets a reference to a BuildingDesignEnvironment, with a Building model object.
        /// </summary>
        public BuildingDesignEnvironment Environment
        {
            get { return _environment; }
            set
            {
                if (_environment == value)
                    return;

                var previousEnvironment = _environment;
                _environment = value;

                this.OnEnvironmentChanged(previousEnvironment, _environment);
            }
        }

        protected virtual void OnEnvironmentChanged(BuildingDesignEnvironment previousEnvironment, BuildingDesignEnvironment environment)
        {
            // DEFAULT: Do nothing
        }

        public CMFSystem GetSystem()
        {
            return (this.Environment != null) ? this.Environment.System : null;
        }



        internal List<DrawingController> DrawingControllers 
        {
            get { return _drawingControllers ?? (_drawingControllers = new List<DrawingController>(3)); }
        }


        internal void AttachDrawingController(DrawingController drawingController)
        {
            if (!DrawingControllers.Contains(drawingController))
                DrawingControllers.Add(drawingController);

            _drawingControllersByType = null;
        }

        internal void DetachDrawingController(DrawingController drawingController)
        {
            DrawingControllers.Remove(drawingController);
            _drawingControllersByType = null;
        }

        protected List<DrawingController> GetDrawingControllersByType<TDrawingController>() 
            where TDrawingController: DrawingController
        {
            // STEP 1: Refresh Drawing Controllers By Type collection if necessary
                if (_drawingControllersByType == null)
                {
                    _drawingControllersByType = new Dictionary<Type, List<DrawingController>>();
                }

                //if (_drawingControllersByType == null)
                //{
                //    _drawingControllersByType = new Dictionary<Type, List<DrawingController>>();

                //    foreach (DrawingController item in this.DrawingControllers)
                //    {
                //        var dcType = item.GetType();

                //        List<DrawingController> collection;
                //        if (!_drawingControllersByType.TryGetValue(dcType, out collection))
                //        {
                //            collection = new List<DrawingController>();
                //            _drawingControllersByType.Add(dcType, collection);
                //        }

                //        collection.Add(item);
                //    }
                //}


            // STEP 2: Attempt to get "cached query results"
                var dcType = typeof(TDrawingController);
                List<DrawingController> result;
                if (_drawingControllersByType.TryGetValue(dcType, out result))
                    return result;

            // STEP 3: Build new result set
                result = new List<DrawingController>(0);
                foreach (DrawingController item in this.DrawingControllers)
                {
                    if (item is TDrawingController)
                        result.Add(item);
                }
                _drawingControllersByType.Add(dcType, result);

            // RETURN: Result set
            return result;
        }



        /// <summary>
        /// Refreshes the drawings controlled by each of the drawing 
        /// controllers bound to this tool
        /// </summary>
        public void DrawingControllersRefresh()
        {
            foreach (DrawingController controller in DrawingControllers)
            {
                // DEBUG CODE:
                //Debug.Print("Tool.DrawingControllersRefresh(): Drawing Controller Refresh in Tool!");
                controller.Refresh();
            }
        }

        /// <summary>
        /// Commence re-routing of keyboard and mouse events to specified target
        /// </summary>
        /// <param name="target"></param>
        /// <returns>
        /// true - if input capture allowed, 
        /// false - if input capture not allowed or not implemented
        /// </returns>
        public virtual bool SetInputCapture(IInterativeElement target)
        {
            return false;
        }

        public virtual void ReleaseInputCapture(IInterativeElement target)
        {
            if (IsInputCaptured(target))
                InputCaptureTarget = null;
        }

        public virtual void OnToolFinished()
        {
            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Finished));
        }

        public virtual void OnToolCancelled()
        {
            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Finished));
        }

        public abstract void OnToolActivated();

        public abstract void OnToolDeactivated();        

        public virtual void OnMouseDown(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement topHit)
        { 
        }
        public virtual void OnMouseMove(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement topHit)
        {
        }
        public virtual void OnMouseUp(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement topHit)
        { 
        }
        public virtual void OnMouseLeave(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement topHit)
        {
        }
        public virtual void OnMouseEnter(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement topHit)
        { 
        }
        public virtual void OnKeyDown(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
        }
        public virtual void OnKeyUp(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
        }

        public virtual void OnMouseDownRequiredActions(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
        }
        public virtual void OnMouseMoveRequiredActions(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
        }
        public virtual void OnMouseUpRequiredActions(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
        }
        public virtual void OnMouseLeaveRequiredActions(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
        }
        public virtual void OnMouseEnterRequiredActions(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
        }
        public virtual void OnKeyDownRequiredActions(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
        }
        public virtual void OnKeyUpRequiredActions(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
        }

        public void NotifyMouseDown(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            bool handled = false;

            OnMouseDownRequiredActions(e, canvas, controller);

            IInterativeElement captureTarget = InputCaptureTarget;
            if (captureTarget != null)
                captureTarget.OnMouseDown(e, this, ref handled);

            if (handled)
                return;

            DrawingElement topHit = new DrawingCanvasHitTestHelper(canvas).GetDrawingElementTopHit(e.GetPosition(canvas));
            if (
                (topHit != null) &&
                (topHit is IInterativeElement) &&
                (topHit.IsInteractive) &&
                (topHit != captureTarget)
                )
            {
                ((IInterativeElement)topHit).OnMouseDown(e, this, ref handled);
                if (handled) return;
            }

            OnMouseDown(e, canvas, controller, topHit);

            if(_overrideElementCursor)
                SetCursor(canvas, controller, topHit);            
        }

        public void NotifyMouseMove(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            bool handled = false;
            bool bSetElementCursor = false;

            // STEP 1: Allow derived tool to perform any *mandatory* actions on mouse move
                OnMouseMoveRequiredActions(e, canvas, controller);

            // STEP 2: If an IInteractiveElement has asked to be notified of all mouse events, then 
            //         we'll hand over control to that element.
                IInterativeElement captureTarget = InputCaptureTarget;
                if (captureTarget != null)
                    captureTarget.OnMouseMove(e, this, ref handled);

                // Abort further processing if instructed
                if (handled)
                    return;

            // STEP 4: Determine which element (if any) is under the mouse
                DrawingElement topHit = new DrawingCanvasHitTestHelper(canvas).GetDrawingElementTopHit(e.GetPosition(canvas));
                // TEST CODE:
                //if (topHit != null)
                //{
                //    Debug.Print("Over Top Hit {0}", topHit);
                //}

            // STEP 5: If an IInteractiveElement is under the mouse then we'll pass on mouse 
            //         event information to that element, and ask it to set the cursor
                if (
                    (topHit != null) &&
                    (topHit is IInterativeElement) &&
                    (topHit.IsInteractive) &&
                    (topHit != captureTarget)
                    )
                {
                    ((IInterativeElement)topHit).OnMouseMove(e, this, ref handled);

                    //YingZ: there are cases where we want the tool to handle the cursor
                    if (!_overrideElementCursor)
                    {
                        canvas.Cursor = ((IInterativeElement)topHit).GetCursor(e.GetPosition(canvas), this);
                        bSetElementCursor = true;
                    }
                }

            // STEP 6: Generate MouseOver / MouseLeave notifications for IInteractiveElements
                if (_mouseOverElement != topHit)
                {
                    if ((_mouseOverElement != null) && (_mouseOverElement is IInterativeElement))
                    {
                        // Mouse has left an interactive element. Send it notification of 
                        // MouseLeave
                        bool bDummy = false;
                        ((IInterativeElement)_mouseOverElement).OnMouseLeave(e, this, ref bDummy);
                    }

                    if ((topHit != null) && (topHit is IInterativeElement))
                    {
                        // Mouse has entered a new interactive element, send it notification 
                        // of MouseEnter
                        bool bDummy = false;
                        ((IInterativeElement)topHit).OnMouseEnter(e, this, ref bDummy);
                    }

                    // Store a reference to the element currently under the mouse
                    _mouseOverElement = topHit;
                }

            // STEP 7: Abort further processing if IInteractiveElement under the mouse 
            //         told us to
                if (handled) return;

            // STEP 8: Allow the derived tool to perform its actions if the event wasn't 
            //         "handled" by the IInteractiveElement under the mouse.
                OnMouseMove(e, canvas, controller, topHit);

            // STEP 9: Ask derived tool to set the mouse cursor based on its own logic, 
            //         if an IInteractiveElement hasn't already provided one.
                if (!bSetElementCursor)                
                    SetCursor(canvas, controller, topHit);

        }

        public void NotifyMouseUp(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            bool handled = false;

            OnMouseUpRequiredActions(e, canvas, controller);

            IInterativeElement captureTarget = InputCaptureTarget;
            if (captureTarget != null)
                captureTarget.OnMouseUp(e, this, ref handled);

            if (handled)
                return;

            DrawingElement topHit = new DrawingCanvasHitTestHelper(canvas).GetDrawingElementTopHit(e.GetPosition(canvas));

            var topInteractiveHit = topHit as IInterativeElement;
            if (topInteractiveHit != null)
            {
                // DEBUG CODE:
                //Debug.Print("Tool.OnMouseUp(): Calling IInteractiveElement.OnMouseUp() for mouse up target");

                topInteractiveHit.OnMouseUp(e, this, ref handled);
                if (handled) return;
            }

            OnMouseUp(e, canvas, controller, topHit);

            //Re-getting tophit as the screen pos might have shifted...
            topHit = new DrawingCanvasHitTestHelper(canvas).GetDrawingElementTopHit(e.GetPosition(canvas));

            if (_overrideElementCursor)
                SetCursor(canvas, controller, topHit);            
        }

        public void NotifyMouseLeave(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            bool handled = false;

            OnMouseLeaveRequiredActions(e, canvas, controller);

            IInterativeElement captureTarget = InputCaptureTarget;
            if (captureTarget != null)
                captureTarget.OnMouseLeave(e, this, ref handled);

            if (handled)
                return;

            DrawingElement topHit = new DrawingCanvasHitTestHelper(canvas).GetDrawingElementTopHit(e.GetPosition(canvas));
            if (
                (topHit != null) &&
                (topHit is IInterativeElement) &&
                (topHit.IsInteractive) &&
                (topHit != captureTarget)
                )
            {
                ((IInterativeElement)topHit).OnMouseLeave(e, this, ref handled);                
            }

            if (_mouseOverElement != topHit)
            {
                if ((_mouseOverElement != null) && (_mouseOverElement is IInterativeElement))
                {
                    bool bDummy = false;
                    ((IInterativeElement)_mouseOverElement).OnMouseLeave(e, this, ref bDummy);
                }
                _mouseOverElement = null;
            }

            if (handled) return;

            OnMouseLeave(e, canvas, controller, topHit);
        }

        public void NotifyMouseEnter(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            bool handled = false;

            OnMouseEnterRequiredActions(e, canvas, controller);

            IInterativeElement captureTarget = InputCaptureTarget;
            if (captureTarget != null)
                captureTarget.OnMouseEnter(e, this, ref handled);

            if (handled)
                return;

            DrawingElement topHit = new DrawingCanvasHitTestHelper(canvas).GetDrawingElementTopHit(e.GetPosition(canvas));
            if (
                (topHit != null) &&
                (topHit is IInterativeElement) &&
                (topHit.IsInteractive) &&
                (topHit != captureTarget)
                )
            {
                ((IInterativeElement)topHit).OnMouseEnter(e, this, ref handled);
                _mouseOverElement = topHit;
                if (handled) return;
            }

            OnMouseEnter(e, canvas, controller, topHit);
        }

        public void NotifyKeyDown(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            bool handled = false;

            OnKeyDownRequiredActions(e, canvas, controller);

            IInterativeElement captureTarget = InputCaptureTarget;
            if (captureTarget != null)
                captureTarget.OnKeyDown(e, this, ref handled);

            if (handled)
                return;

            OnKeyDown(e, canvas, controller);
        }

        public void NotifyKeyUp(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            bool handled = false;

            OnKeyUpRequiredActions(e, canvas, controller);

            IInterativeElement captureTarget = InputCaptureTarget;
            if (captureTarget != null)
                captureTarget.OnKeyUp(e, this, ref handled);

            if (handled)
                return;

            OnKeyUp(e, canvas, controller);
        }

        public abstract void OnOperationCancelled(DrawingCanvas canvas, DrawingController controller);


        public abstract void OnGotFocus(RoutedEventArgs e, DrawingCanvas canvas, DrawingController controller);
        public abstract void OnLostFocus(RoutedEventArgs e, DrawingCanvas canvas, DrawingController controller);

        /// <summary>
        /// Provides a hook for tools to add it's content to a drawing
        /// </summary>
        /// <param name="canvas"></param>
        /// <param name="controller"></param>
        public abstract void OnDrawingBuild(DrawingController controller, DrawingCanvas canvas);

        /// <summary>
        /// Provides a hook for drawing tools to alter drawing elements as they are added to the canvas
        /// </summary>
        /// <param name="element"></param>
        /// <param name="canvas"></param>
        /// <param name="controller"></param>
        /// <param name="cancelAdd">In/Out boolean value that specifies whether to cancel adding the element. Set to TRUE to block the addition of the specified drawing element</param>
        public abstract void OnDrawingElementAdd(DrawingElement element, DrawingCanvas canvas, DrawingController controller, ref bool cancelAdd);



        /// <summary>
        /// Provides a hook for drawing tools to add their own dimensions prior to any other 
        /// dimensioners being called.
        /// </summary>
        /// <param name="component">The root component being dimensioned</param>
        /// <param name="e">The context for the dimensioning operation</param>
        public virtual void OnDimensionsBuilding(Component component, DimensionBuildEventArgs e)
        {
            // Default: Do Nothing
        }

        /// <summary>
        /// Provides a hook for drawing tools to add or remove dimensions after 
        /// all dimensioners have been run.
        /// </summary>
        /// <param name="component">The root component being dimensioned</param>
        /// <param name="e">The context for the dimensioning operation</param>
        public virtual void OnDimensionsBuilt(Component component, DimensionBuildEventArgs e)
        {
            // Default: Do nothing
        }



        public virtual void SetCursor(DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            canvas.Cursor = Cursors.Arrow;
        }

        //YZ: Not sure if I will break encapsulation if I change RaiseAssistantContentSet to public -
        //so just a wrapper with a different name to SPECIFY that we got the Assistant content from an external source.
        //Just deprecate or change the access level of RaiseAssistantContentSet is necessary.
        public void ExternalAssistantContentSet(AssistantContent content, AssistantContentPriority priority)
        {
            RaiseAssistantContentSet(content, priority);
        }

        protected void RaiseAssistantContentSet(AssistantContent content)
        {
            if (AssistantContentSet != null)
                AssistantContentSet(this, new AssistantContentArgs(content));
        }

        protected void RaiseAssistantContentSet(AssistantContent content, AssistantContentPriority priority)
        {
            if (AssistantContentSet != null)
                AssistantContentSet(this, new AssistantContentArgs(content, priority));
        }

        protected void RaiseToolFinished(ToolFinishedArgs e)
        {
            if (ToolFinished != null)
                ToolFinished(this, e);
        }

        public virtual void ResetDefaultAssistantContent()
        {
            throw new NotImplementedException("Derived classes should handle this.");
        }


        #region IAssistantSource Members

        public event AssistantContentSetHandler AssistantContentSet;

        #endregion
    }
}
