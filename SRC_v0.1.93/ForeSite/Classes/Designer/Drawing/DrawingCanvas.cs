using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Input;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;


namespace ForeSite.Designer.Drawing
{
    public sealed class DrawingCanvas : Control
    {
        #region Field Definitions

        // Contains all child controls/visuals
        private VisualCollection _children;
        // Persistent children (e.g. text field used for dimension entry)
        private VisualCollection _childrenPersistent;
        private DrawingController _controller;
        private bool _isLocked;
        private CanvasCurtain _curtain;

        #endregion  // Field Definitions


        #region Constructors

        public DrawingCanvas()
            : base()
        {
            _isLocked = false;
        }

        #endregion  // Constructors


        #region Public Properties

        public DrawingController Controller
        {
            get { return _controller; }
            set 
            {
                if (_controller == value) return;

                _controller = value;

                if (_controller != null)
                {
                    _controller.DrawingCanvas = this;    
                }
            }
        }

        internal VisualCollection Children
        {
            get { return _children ?? (_children = new VisualCollection(this)); }
        }

        internal VisualCollection ChildrenPersistent
        {
            get { return _childrenPersistent ?? (_childrenPersistent = new VisualCollection(this)); }
        }

        /*
        public Visual RemoveChild(int index) 
        {
            Visual result = _children[index];

            _children.RemoveAt(index);
            RemoveLogicalChild(result);

            return result;
        }
        */

        public bool IsLocked
        {
            get { return _isLocked; }
            set
            {
                if (_isLocked == value) 
                    return;

                _isLocked = value;

                // TODO: The whole relationship with the CanvasCurtain is a bit ugly. Make communication between classes more elegant

                if (_isLocked)
                {
                    //if (_curtain == null)
                        _curtain = new CanvasCurtain(_controller);

                    this.ChildrenPersistent.Add(_curtain);

                    // This is required in order to display the control immediately
                    this.InvalidateMeasure();
                }
                else
                {
                    if (_curtain != null)
                        _curtain.RequestClose();    // After closing animation has played, curtain will remove itself from persistent children collection
                }
            }
        }


        #endregion //Public Properties




        #region Public Methods


        /// <summary>
        /// Re-generate planes / dimensions etc from scratch
        /// </summary>
        public void RefreshDrawing(bool forceRefresh = false)
        {
            _controller.Refresh(forceRefresh);
        }

        /// <summary>
        /// Clear all visual objects off the canvas (planes / 
        /// dimensions etc)
        /// </summary>
        /*
        public void ClearCanvas()
        {
            Children.Clear();
        }*/


        public void Draw()
        {
            if (_controller == null)
                return;

            foreach (Visual visual in Children)
            {
                DrawingElement el = visual as DrawingElement;
                if (el != null)
                    el.Draw(_controller);
            }
        }

        #endregion // Public Methods



        #region Measure / Arrange overrides


        protected override Size MeasureOverride(Size availableSize)
        {
            Size resultSize = new Size(0, 0);

            /*
             // Code taken from panel sample
            foreach (UIElement child in Children)
            {
                child.Measure(availableSize);
                resultSize.Width = Math.Max(resultSize.Width, child.DesiredSize.Width);
                resultSize.Height = Math.Max(resultSize.Height, child.DesiredSize.Height);
            } 
             
            resultSize.Width = double.IsPositiveInfinity(availableSize.Width) ?
                resultSize.Width : availableSize.Width;

            resultSize.Height = double.IsPositiveInfinity(availableSize.Height) ?
                resultSize.Height : availableSize.Height;
            */

            //System.Diagnostics.Debug.Print("DrawingCanvas.MeasureOverride(): Measuring Children");

            var drawingBounds = (_controller != null) 
                ? _controller.DrawingBounds 
                : new Rect(0.0,0.0, availableSize.Width, availableSize.Height);
            Size availableSizeDrawing = new Size(drawingBounds.Width, drawingBounds.Height);
            foreach (Visual child in _childrenPersistent)
            {
                //System.Diagnostics.Debug.Print("DrawingCanvas.MeasureOverride(): Measuring Persistent Child");

                var uiElement = child as UIElement;
                if (uiElement == null)
                    continue;

                if (child is DrawingWatermark)
                {
                    uiElement.Measure(availableSizeDrawing);
                }
                else
                {
                    uiElement.Measure(availableSize);
                }
            }

            // STEP 1: Establish size of rectangle required to include drawing and any 
                //         padding applied.
                if (_controller != null)
                {
                    // PREVIOUS CODE USED BOTTOM RIGHT POINT, IGNORING POSSIBLE NEGATIVE TOP/LEFT. This may have been correct?
                    //Point ptBottomRight = _controller.DrawingCanvasBounds.BottomRight;
                    //resultSize.Width = ptBottomRight.X;
                    //resultSize.Height = ptBottomRight.Y;

                    // Changed from above 24-Mar-2017
                    resultSize.Width = _controller.DrawingCanvasBounds.Width;
                    resultSize.Height = _controller.DrawingCanvasBounds.Height;

                }

            // STEP 2: Make control "grow" to fill available space when required space is 
            //         smaller than available space
                if (!double.IsPositiveInfinity(availableSize.Width) && (availableSize.Width > resultSize.Width))
                    resultSize.Width = availableSize.Width;

                if (!double.IsPositiveInfinity(availableSize.Height) && (availableSize.Height > resultSize.Height))
                    resultSize.Height = availableSize.Height;

            if (double.IsNaN(resultSize.Height) || double.IsNaN(resultSize.Width))
            {
                // DEBUG CODE:
                Debug.Fail("ERROR: Canvas desired size is NaN");
                return new Size(0,0);
            }

            // RETURN: Desired Size
            return resultSize;
        }


        protected override Size ArrangeOverride(Size finalSize)
        {
            /*
            // TODO: Implement arrangement for child controls
            // Taken from a panel sample
            foreach (UIElement child in Children)
            {
                child.Arrange(new Rect(0, 0, child.DesiredSize.Width, child.DesiredSize.Height));
            }*/

            //System.Diagnostics.Debug.Print("DrawingCanvas.ArrangeOverride(): Arranging Children");

            foreach (Visual child in _childrenPersistent)
            {
                if (child is DrawingWatermark)
                {
                    DrawingWatermark ctl = (DrawingWatermark)child;
                    var drawingBounds = this.Controller.DrawingBounds;
                    //var width = Math.Min(drawingBounds.Width, finalSize.Width - drawingBounds.Left);
                    //var height = Math.Min(drawingBounds.Height, finalSize.Height - drawingBounds.Top);

                    //ctl.Arrange(new Rect(drawingBounds.Left, drawingBounds.Top, width, height));
                    
                    ctl.Arrange(drawingBounds);
                }
                if (child is DrawingControl)
                {
                    DrawingControl ctl = (DrawingControl)child;

                    ctl.Arrange(new Rect(ctl.Left, ctl.Top, ctl.DesiredSize.Width, ctl.DesiredSize.Height));
                }
            }

            return finalSize;
        }


        #endregion  // Measure / Arrange overrides



        #region Visual Children Overrides


        /// <summary>
        /// Get number of children
        /// </summary>
        protected override int VisualChildrenCount
        {
            get { return Children.Count + ChildrenPersistent.Count; }
        }

        /// <summary>
        /// Get visual child 
        /// </summary>
        protected override Visual GetVisualChild(int index)
        {
            // Initialise Variables
            int offset = 0;

            // STEP 1: Determine if the index should fall within the first child collection
            if ((offset + Children.Count) > index)
                return Children[index - offset];
            else
                offset += Children.Count;

            // STEP 2: Determine if the index should fall within the second child collection
            if ((offset + ChildrenPersistent.Count) > index)
                return ChildrenPersistent[index - offset];
            else
                offset += ChildrenPersistent.Count;

            // ERROR
            throw new ArgumentOutOfRangeException("index");
        }


        #endregion  // Visual Children Overrides



        #region User-Input Event Handlers

        protected override void OnMouseDown(MouseButtonEventArgs e)
        {
            base.OnMouseDown(e);

            // Capture the mouse (this ensures that the MouseUp event is received even if the mouse 
            // is moved off the canvas)
            if (!this.IsMouseCaptured)
                this.CaptureMouse();

            if (e.Handled)
                return;

            if ((_controller != null) && (_controller.CurrentTool != null) && !this.IsLocked)
                _controller.CurrentTool.NotifyMouseDown(e, this, _controller);

        }

        protected override void OnMouseUp(MouseButtonEventArgs e)
        {
            base.OnMouseUp(e);

            // Release mouse capture if we have it
            if (Mouse.Captured == this)
                this.ReleaseMouseCapture();

            if (e.Handled)
                return;

            if ((_controller != null) && (_controller.CurrentTool != null) && !this.IsLocked)
                _controller.CurrentTool.NotifyMouseUp(e, this, _controller);

            e.Handled = true;
        }

        protected override void OnMouseEnter(MouseEventArgs e)
        {
            base.OnMouseEnter(e);

            if (e.Handled)
                return;

            if ((_controller != null) && (_controller.CurrentTool != null) && !this.IsLocked)
                _controller.CurrentTool.NotifyMouseEnter(e, this, _controller);
        }

        protected override void  OnMouseLeave(MouseEventArgs e)
        {
 	        base.OnMouseLeave(e);

            if (e.Handled)
                return;

            if ((_controller != null) && (_controller.CurrentTool != null) && !this.IsLocked)
                _controller.CurrentTool.NotifyMouseLeave(e, this, _controller);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (e.Handled)
                return;

            if ((_controller != null) && (_controller.CurrentTool != null) && !this.IsLocked)
                _controller.CurrentTool.NotifyMouseMove(e, this, _controller);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.Handled)
                return;

            if ((_controller != null) && (_controller.CurrentTool != null) && !this.IsLocked)
                _controller.CurrentTool.NotifyKeyDown(e, this, _controller);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);

            if (e.Handled)
                return;

            if ((_controller != null) && (_controller.CurrentTool != null) && !this.IsLocked)
                _controller.CurrentTool.NotifyKeyUp(e, this, _controller);
        }

        protected override void OnGotFocus(RoutedEventArgs e)
        {
            base.OnGotFocus(e);

            if (e.Handled)
                return;

            if ((_controller != null) && (_controller.CurrentTool != null))
                _controller.CurrentTool.OnGotFocus(e, this, _controller);
        }

        protected override void OnLostFocus(RoutedEventArgs e)
        {
            base.OnLostFocus(e);

            if (e.Handled)
                return;

            if ((_controller != null) && (_controller.CurrentTool != null))
                _controller.CurrentTool.OnLostFocus(e, this, _controller);
        }


        #endregion //User-Input Event Handlers


        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);

            // STEP 1: Generate a background fill. This is required in order 
            //         for a mouse event to be raised when users click an empty 
            //         area of the drawing.
                drawingContext.DrawRectangle(
                    Brushes.Transparent,
                    null,
                    new Rect(0, 0, ActualWidth, ActualHeight)
                );


            /*
            // TEST CODE: Generate a coloured background rectangle filling the control.
                drawingContext.DrawRectangle(
                    new SolidColorBrush(Color.FromRgb(0xFF, 0xFF, 0xDD)),
                    null,
                    new Rect(0, 0, ActualWidth, ActualHeight)
                );
            */


            // TEST CODE: Generate a background rectangle slightly larger than the 
            //            drawing bounds, to serve as a HitTest target.
                /*
                if (_controller == null)
                    return;

                Rect rectBG;

                drawingContext.PushOpacity(.1);
                rectBG = _controller.DrawingCanvasBounds;
                drawingContext.DrawRectangle(Brushes.LightGray, new Pen(Brushes.Gray, 1), rectBG);
                drawingContext.Pop();

                drawingContext.PushOpacity(.25);
                rectBG = _controller.DrawingBounds;
                drawingContext.DrawRectangle(Brushes.LightGray, new Pen(Brushes.Blue, 1), rectBG);                
                drawingContext.Pop();
            */
        }


        #region Private Supporting Types

        private class CanvasCurtain : DrawingControl
        {
            private DoubleAnimation _openningAnimation;
            private DoubleAnimation _closingAnimation;
            private Storyboard _storyboard;
            private Rectangle _curtainRect;
            private StackPanel _panel;

            private const double C_OPACITY = 0.90;

            #region Constructors

            public CanvasCurtain(DrawingController controller)
            {
                _drawingController = controller;

                _panel = new StackPanel();

                _curtainRect = new Rectangle();
                _curtainRect.Name = "curtainRect";
                _curtainRect.Width = 10000;
                _curtainRect.Height = 10000;
                _curtainRect.Fill = Brushes.Black;
                _curtainRect.Opacity = C_OPACITY;
                _panel.Children.Add(_curtainRect);
                AddVisualChild(_panel);

                _openningAnimation = new DoubleAnimation();
                _openningAnimation.From = 0.0;
                _openningAnimation.To = C_OPACITY;
                _openningAnimation.Duration = new Duration(TimeSpan.FromMilliseconds(500));

                _closingAnimation = new DoubleAnimation();
                _closingAnimation.From = C_OPACITY;
                _closingAnimation.To = 0.0;
                _closingAnimation.Duration = new Duration(TimeSpan.FromMilliseconds(500));


                _storyboard = new Storyboard();
                _storyboard.Children.Add(_openningAnimation);
                Storyboard.SetTarget(_curtainRect, _openningAnimation);
                Storyboard.SetTargetProperty(_openningAnimation, new PropertyPath(Rectangle.OpacityProperty));
                _storyboard.Begin(this);
            }

            #endregion



            #region WPF Layout and Rendering Overrides

            protected override Visual GetVisualChild(int index)
            {
                return _panel;
            }

            protected override int VisualChildrenCount
            {
                get { return 1; }
            }

            #endregion



            #region Public Methods

        
            public void RequestClose()
            {
                _storyboard = new Storyboard();
                _storyboard.Children.Add(_closingAnimation);
                Storyboard.SetTarget(_curtainRect, _closingAnimation);
                Storyboard.SetTargetProperty(_closingAnimation, new PropertyPath(Rectangle.OpacityProperty));
                _storyboard.Completed += new EventHandler(OnEndAnimationCompleted);
                _storyboard.Begin(this);
            
            }

            private void OnEndAnimationCompleted(object sender, EventArgs e)
            {
                // Remove this control from the Persistent Children collection
                _drawingController.DrawingCanvas.ChildrenPersistent.Remove(this);

                // Clear backpointers
                Destroy();
            }

            #endregion
        }

        #endregion
    }
}
