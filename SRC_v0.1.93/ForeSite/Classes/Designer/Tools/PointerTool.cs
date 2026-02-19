using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

using System.Windows.Input;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Media;
using ForeSite.UI;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Dimensioning;
using System.Diagnostics;
using Resolv.CMF.UI;


namespace ForeSite.Designer.Tools
{
    public enum PointerToolSelectionMode
    {
        None = 0,
        Single = 1,
        Multiple = 2
    }

    

    public class PointerTool : Tool, ISelectionSource
    {
        #region Field Declarations

        // Stores a reference to the canvas that the current mousedown operation began in
        protected DrawingCanvas _mouseDownCanvas;
        protected PointerToolSelectionMode _selectionMode;
        protected PointerToolSelectionMode _selectionModePrev;
        protected Point _mouseDownPosition;
        //protected DrawingElement _mouseDownElement;
        

        protected EntitySelection _componentsSelected;
        protected List<Entity> _componentsHighlighted;

        private SelectionRectangle _selectionRectangle;
        protected Rect _selectionRectanglePrev;

        protected Dimensioner _dimensioner;

        #endregion


        #region Debugging Id (Instance ID)

        private int _debugId;

        #if DEBUG
        private static int _debugIdLast;
        private static readonly object _debugIdLocker = new object();
        #endif

        protected static int GetNewDebugId()
        {
            int result = 0;

            #if DEBUG
            lock (_debugIdLocker)
            {
                _debugIdLast++;
                result = _debugIdLast;
            }
            #endif

            return result;
        }

        #endregion // Debugging Id (Instance ID)


        public PointerTool()
            : base()
        {
            _componentsHighlighted = new List<Entity>(25);
            _dimensioner = new SelectedComponentDimensioner();

            _icon = App.Current.Resources["icon_toolbox_common_pointertool"] as DrawingImage;
            _debugId = GetNewDebugId();

            PanelPriority = BuildingDesignViewerPanelPriority.ErrorPriority;
        }

        public override string Label
        {
            get { return "Pointer"; }
        }
        public override string Description
        {
            get { return "Allows selection of existing shed components for editing or deletion"; }
        }

        public DrawingElement ClampDrawingElement
        {
            get;
            set;
        }


        public string DebugLabel
        {
            get { return String.Format("Pointer Tool {0}:\"{1}\"", this.DebugId, this.Name); }
        }

        public int DebugId
        {
            get { return this._debugId; }
        }

        protected override void OnEnvironmentChanged(BuildingDesignEnvironment previousEnvironment, BuildingDesignEnvironment environment)
        {
            // STEP 1: Delegate to inherited functionality
                base.OnEnvironmentChanged(previousEnvironment, environment);

            // STEP 2: Initialise Entity Selection based on Environment
                this.Selection = (environment != null) 
                    ? new EntitySelection(environment.Building.Domain) 
                    : null;
        }


        /*
        public ObservableCollection<Component> ComponentsSelected
        {
            get { return _componentsSelected; }
        }
        */

        public PointerToolSelectionMode SelectionMode
        {
            get { return _selectionMode; }
            protected set { _selectionMode = value;  }
        }

        public bool IsButtonDownInCanvas(DrawingCanvas canvas)
        {
            return ((_mouseDownCanvas != null) && (canvas == _mouseDownCanvas));
        }



        /*
        public void ComponentHighlightClear()
        {
            while (_componentsHighlighted.Count > 0)
            {
                // TODO: Test performance of removing from *end* of List instead of from 
                // element 0 (could be performance penalty for shifting elements left).

                Component component = _componentsHighlighted[0];
                if (_componentsSelected.Contains(component))
                    SetComponentState(component, DrawingElementState.Selected);
                else
                    SetComponentState(component, DrawingElementState.Active);

                _componentsHighlighted.RemoveAt(0);
            }
        }
        */

        public void HighlightClear()
        {
            // STEP 1: Check state and abort if nothing to do
            if ((_componentsHighlighted == null) || (_componentsHighlighted.Count == 0))
                return;

            // STEP 2: Clear the collection
                _componentsHighlighted.Clear();

            // STEP 3: TEST CODE: Refresh drawing
                DrawingControllersRefresh();
        }


        /*
        public void HighlightSet(IList<Component> items)
        {
            IList<Entity> entities = new List<Entity>(items);
            HighlightSet(entities);
        }*/

        public void HighlightSet(IList<Entity> items)
        {
            // STEP 1: Update collection
            bool bNeedRefresh = Entity.EntityCollectionSync(_componentsHighlighted, items, IsEntityHighlightable);

            // STEP 2: TEST CODE: Refresh drawing if collection changed
            if (bNeedRefresh)
                DrawingControllersRefresh();
        }


        private bool IsEntityHighlightable(Entity entity)
        {
            return entity is Component;
        }


        public void SetComponentState(Component component, DrawingElementState state)
        {
            foreach (DrawingController controller in DrawingControllers)
            {
                controller.SetComponentDrawingElementsState(component, state);
            }
        }

        public override bool SetInputCapture(IInterativeElement target)
        {
            InputCaptureTarget = target;
            return true;
        }


        public override void OnGotFocus(RoutedEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            //throw new NotImplementedException();
            // DEBUG CODE:
            //Debug.Print("PointerTool.OnGotFocus() GOT FOCUS");
        }

        public override void OnLostFocus(RoutedEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // DEBUG CODE:
            //Debug.Print("PointerTool.OnLostFocus() Lost Focus");
            OnOperationCancelled(canvas, controller);
        }

        public override void OnKeyDown(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            //throw new NotImplementedException();
        }

        public override void OnKeyUp(KeyEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            //throw new NotImplementedException();
        }

        public override void OnMouseLeave(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            //throw new NotImplementedException();
        }

        public override void OnMouseEnter(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            //throw new NotImplementedException();
        }

        public override void OnMouseMove(MouseEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // STEP 1: Perform tool-specific processing.
                if (_selectionMode == PointerToolSelectionMode.None)
                {
                    // OPTION 3a: We are simply moving the mouse around. No button was pressed
                        // Highlight element under mouse
                        if (elTopHit == null || elTopHit.LinkedComponent == null)
                            HighlightClear();
                        else
                            HighlightSet(new List<Entity>(new Component[] { elTopHit.LinkedComponent }));
                }
                else if (_selectionMode == PointerToolSelectionMode.Single)
                {
                    // OPTION 3b: The left mouse button has been depressed, and now the mouse has been moved. 
                   
                    // We should begin "multiple selection" mode only if the mouse has moved far enough 
                    // (we try to ignore slow clicks with small movements of the mouse while the button 
                    // is down).
                    Vector vDistanceMoved = Point.Subtract(_mouseDownPosition, e.GetPosition(canvas));
                    if (vDistanceMoved.Length > 3)
                    {
                        // The mouse has moved enough. Begin "rubber band box" style multiple selection
                        SelectionMode = PointerToolSelectionMode.Multiple;

                        // Create Selection Rectangle if necessary
                        if (_selectionRectangle == null)
                        {
                            _selectionRectangle = new SelectionRectangle(controller);   // Two-way relationship, which also adds the SelectionRectangle to the linked DrawingCanvas
                            _selectionRectangle.Corner1 = _mouseDownPosition;
                        }
                    }
                }

            // STEP 2: Handle multiple selection mode
                if (_selectionMode == PointerToolSelectionMode.Multiple) 
                {
                    // Update position of selection rectangle
                    _selectionRectangle.Corner2 = e.GetPosition(canvas);

                    // Perform Hit Testing
                    List<Entity> highlightedComponents = new DrawingCanvasHitTestHelper(canvas).GetComponentHitsInRectangle(_selectionRectangle.Rectangle);
                    HighlightSet(highlightedComponents);
                }
        }


        public override void OnMouseDown(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // DEBUG CODE:
            //Debug.Print("PointerTool.OnMouseDown()");

            // STEP 1: FLAG that a button was depressed
                // FLAG which canvas the button down was received in
                _mouseDownCanvas = canvas;

                // Store position that mouse button was depressed
                _mouseDownPosition = e.GetPosition(canvas);

            // STEP 2: FLAG that we have begun a "selection" operation
                if (e.ChangedButton == MouseButton.Left)
                {
                    // FLAG that mouse button is down
                    SelectionMode = PointerToolSelectionMode.Single;
                }
        }

        public override void OnMouseUpRequiredActions(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller)
        {
            // STEP 1: Abort if the mouse button was not depressed within the canvas
            if (IsButtonDownInCanvas(canvas) == false)
                return;

            // STEP 2: Clear Selection rectangle if necessary
            _selectionRectanglePrev = new Rect();
            if (_selectionRectangle != null)
            {
                _selectionRectanglePrev = _selectionRectangle.Rectangle;
                ClearSelectionRectangle();
            }

            // STEP 3: Flag that mouse down/drag operation is finished
            PointerToolSelectionMode selectionMode = _selectionMode;
            _selectionModePrev = _selectionMode;
            Point mouseDownPosition = _mouseDownPosition;

            _mouseDownCanvas = null;
            _selectionMode = PointerToolSelectionMode.None;
        }


        public override void OnMouseUp(MouseButtonEventArgs e, DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            // DEBUG CODE:
            //Debug.Print("PointerTool.OnMouseUp()");           

            // STEP 1: Handle selection operation
                if (e.ChangedButton == MouseButton.Left)
                {
                    switch (_selectionModePrev)
                    {
                        case PointerToolSelectionMode.Single:
                            // TODO: Need to determine all hits at the specified point and look for 
                            //       ones in the current layer. (Two objects on different layers 
                            //       could be on top of one another)

                            // Determine whether there was a valid element under the mouse when 
                            // clicked, and if so, either set the selection, or add to or remove 
                            // from it.
                            if (
                                    (elTopHit == null) ||
                                    (elTopHit.LinkedComponent == null) ||
                                    (elTopHit.DrawingLayer != controller.DrawingLayers.CurrentLayer)
                                )
                            {
                                // Handle clicking on "nothing", or on an object that is not in the current 
                                // layer (which is treated as nothing).
                                if (!(
                                    Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift) 
                                    || 
                                    Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl)
                                    ))
                                {
                                    // Clear selection if no modifier key was pressed
                                    SelectionClear();
                                }
                            }
                            else
                            {
                                // Selection is valid. Handle use of modifier keys
                                if (Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift))
                                {
                                    // SHIFT key held. Add targeted element to selection
                                    SelectionAdd(elTopHit.LinkedComponent);
                                }
                                else if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
                                {
                                    // CTRL key held. Remove targeted element from selection
                                    SelectionRemove(elTopHit.LinkedComponent);
                                }
                                else
                                {
                                    // No Modifier key pressed. Replace current selection with targeted element
                                    SelectionSet(elTopHit.LinkedComponent);
                                }
                            }

                            // Notify listeners of selection change
                            OnSelectionChanged();

                            break;

                        case PointerToolSelectionMode.Multiple:
                            HighlightClear();

                            // Perform Hit Testing
                            List<Entity> selectedComponents = new DrawingCanvasHitTestHelper(canvas).GetComponentHitsInRectangle(_selectionRectanglePrev);
                            SelectionSet(selectedComponents);

                            // Notify listeners of selection change
                            OnSelectionChanged();

                            break;
                    }
                }

                // Set to default / appropriate cursor for current state
                SetCursor(canvas, controller, elTopHit);
        }

        public override void OnOperationCancelled(DrawingCanvas canvas, DrawingController controller)
        {
            ClearSelectionRectangle();

            if (Mouse.Captured == canvas)
                canvas.ReleaseMouseCapture();

            // Set to default / appropriate cursor for current state
            SetCursor(canvas, controller, null);
        }

        public override void SetCursor(DrawingCanvas canvas, DrawingController controller, DrawingElement elTopHit)
        {
            base.SetCursor(canvas, controller, elTopHit);
        }


        /// <summary>
        /// Removes the active selection rectangle if one is on the canvas
        /// </summary>
        public void ClearSelectionRectangle()
        {
            if (_selectionRectangle == null)
                return;

            _selectionRectangle.DrawingController.RemovePersistentElement(_selectionRectangle);
            _selectionRectangle.DrawingController = null;
            _selectionRectangle = null;
        }

        public override void OnDrawingElementAdd(DrawingElement element, DrawingCanvas canvas, DrawingController controller, ref bool cancelAdd)
        {
            element.State = DrawingElementState.Active;

            if (_componentsHighlighted.Contains(element.LinkedComponent)) 
            {
                element.State = DrawingElementState.MouseOver;
            }

            if (this.Selection.Contains(element.LinkedComponent))
            {
                element.State = DrawingElementState.Selected;
            }
            
        }

        public override void OnDimensionsBuilding(BuildingModel.Component component, DimensionBuildEventArgs e)
        {
            if (_dimensioner != null)
                _dimensioner.OnDimensionsBuilding(this.Environment.Building, e);
        }

        public override void OnDrawingBuild(DrawingController controller, DrawingCanvas canvas)
        {
            // Do Nothing! (for now)
        }

        public override void OnToolActivated()
        {
            // STEP 1: Set default assistant content
                ResetDefaultAssistantContent();

            // STEP 2: Refresh view
                DrawingControllersRefresh();
        }

        public override void OnToolDeactivated()
        {
            SelectionClear();
            RaiseAssistantContentSet(null);

            RaiseToolFinished(new ToolFinishedArgs(null, null, ToolTerminatingMode.Deactivated));
        }

        public override void ResetDefaultAssistantContent()
        {
            AssistantContent content = new AssistantContent(
                        "Select a component",
                        "Use the mouse to select one or more components of the shed for editing. Details of the selected item(s) will appear in the property sheet.\n\n" +
                        "You may select more than one component by holding the left mouse button while dragging the mouse, or by holding the SHIFT key while clicking on individual components. You may remove a component from the current selection by holding the CTRL key while clicking."
                    );

                this.RaiseAssistantContentSet(content, AssistantContentPriority.Optional);
        }

        #region Delegates & Events

        protected void OnSelectionChanged()
        {
            if (SelectionChanged != null)
            {
                //ObservableCollection<Entity> selectedComponentsAsEntities = new ObservableCollection<Entity>();
                //foreach (Component comp in _componentsSelected)
                //    selectedComponentsAsEntities.Add((Entity)comp);

                SelectionChanged(this);
            }

        }
        #endregion



        #region ISelectionSource Members

        public event SelectionChangedHandler SelectionChanged;

        public EntitySelection Selection
        {
            get { return _componentsSelected; }
            protected set
            {
                if (_componentsSelected == value)
                    return;

                var previousSelection = _componentsSelected;
                _componentsSelected = value;

                if (previousSelection != null)
                {
                    previousSelection.Dispose();
                }


                #if DEBUG
                if (this._componentsSelected != null)
                {
                    this._componentsSelected.DebugLabel = String.Format("{0} Selection", this.DebugLabel);
                }
                #endif

                OnSelectionChanged();
            }
        }


        /// <summary>
        /// Add a component to the current selection (thereby rendering it as "selected").
        /// </summary>
        /// <param name="item">Entity to add to the selection</param>
        public void SelectionAdd(Entity item)
        {
            // STEP 1: Check input
                //1a) Abort if nothing to do
                if (this.Selection.Contains(item))
                    return;

                //1b) Check type of item
                if (!(item is Component))
                    throw new ArgumentException("Only entities of type Component can be added to the selection");


            // Commented out this code as it seems to be faster to refresh the entire 
            // drawing. Need to find out why!
            /*
            // Render associated drawing elements as "selected" in all bound 
            // drawing controllers
            foreach (DrawingController controller in DrawingControllers) 
            {
                List<DrawingElement> elements = controller.GetComponentDrawingElements(component);
                if ((elements != null) && (elements.Count > 0))
                {
                    foreach (DrawingElement el in elements)
                    {
                        el.State = DrawingElementState.Selected;
                    }
                }
            } */

            // STEP 2: Add the component to the selection
                _componentsSelected.Add(item);

            // STEP 3: RAISE a change event
                //OnSelectionChange();
        }


        /// <summary>
        /// Remove a component from the current selection.
        /// </summary>
        /// <param name="item">The component to remove from the selection</param>
        public void SelectionRemove(Entity item)
        {
            // STEP 1: Check input 
                //1a) Abort if nothing to do
                if (!_componentsSelected.Contains(item))
                    return;


            // Commented out this code as it seems to be faster to refresh the entire 
            // drawing. Need to find out why!
            /*
            // Render associated drawing elements in appropriate style, according to 
            // layer selection
            foreach (DrawingController controller in DrawingControllers)
            {
                // Initialise Variables
                DrawingLayer currentLayer = controller.DrawingLayers.CurrentLayer;

                // Iterate over associated DrawingElements
                List<DrawingElement> elements = controller.GetComponentDrawingElements(component);
                if ((elements != null) && (elements.Count > 0))
                {
                    foreach (DrawingElement el in elements)
                    {
                        if (el.DrawingLayer == currentLayer)
                            el.State = DrawingElementState.Active;
                        else
                            el.State = DrawingElementState.Inactive;
                    }
                }
            }
            */

            // STEP 2: Remove the component from the selection
                _componentsSelected.Remove(item);

            // STEP 3: RAISE a change event
                OnSelectionChanged();
        }

        /// <summary>
        /// Clears the selection of all items
        /// </summary>
        public void SelectionClear()
        {
            bool bNeedRefresh = false;

            // STEP 1: Clear items if necessary
                if (_componentsSelected.Count > 0)
                {
                    _componentsSelected.Clear();
                    bNeedRefresh = true;
                }

            /*
            while (_componentsSelected.Count > 0)
            {
                ComponentDeselect(_componentsSelected[0]);
                bNeedRefresh = true;
            }*/

            // STEP 2: RAISE a change event if there were selected items that 
            //         have now been removed
                if (bNeedRefresh)
                    OnSelectionChanged();

            // STEP 3: TEST CODE: Try refreshing entire drawing instead of using 
            //         above approach
                if (bNeedRefresh)
                    DrawingControllersRefresh();

        }

        public void SelectionSet(Entity item)
        {
            // STEP 1: Check input
                //1a) Check type of item
                if (!(item is Component))
                    throw new ArgumentException("Only entities of type Component can be added to the selection");

            // STEP 2: Sychronise collection
                bool bNeedRefresh = Entity.EntityCollectionSync(_componentsSelected, item);


            // STEP 4: RAISE a change event if there were selected items that 
            //         have now been removed
                if (bNeedRefresh)
                    OnSelectionChanged();

            // STEP 5: TEST CODE: Try refreshing entire drawing instead of using 
            //         above approach
                if (bNeedRefresh)
                    DrawingControllersRefresh();
        }

        public void SelectionSet(IList<Entity> items)
        {
            // STEP 1: Synchronise the collection
            bool bNeedRefresh = Entity.EntityCollectionSync(_componentsSelected, items);

            // STEP 2: TEST CODE: Try refreshing entire drawing instead of 
            //         setting state on the fly
            if (bNeedRefresh)
                DrawingControllersRefresh();
        }

        #endregion
       
    }
}
