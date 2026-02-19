using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Input;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Commanding;
using Resolv.CMF.Commanding;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.WPF;


namespace ForeSite.Designer.Drawing
{
    public sealed class DimensionTextbox : DimensionDrawingControl
    {
        private TextBox _textField = null;

        private const double TEXTFIELD_PADDING_VERTICAL = 2;
        private const double TEXTFIELD_PADDING_HORIZONTAL = 5;

        #region Constructors

        public DimensionTextbox(DimensionBase dimension)
            : base(dimension)
        {
            this.VisualEdgeMode = EdgeMode.Aliased;
            this.UseLayoutRounding = true;
            this.SnapsToDevicePixels = true;

            // STEP 1: Initialise text box and add it as our single child
                _textField = new TextBox();
                _textField.BorderBrush = Brushes.Transparent;
                _textField.BorderThickness = new Thickness(0);
                _textField.Background = Brushes.White;
                _textField.Text = dimension.DisplayLength.ToString();
                _textField.TextAlignment = TextAlignment.Left;
                _textField.FontFamily = new FontFamily(_dimension.FontFamily);
                _textField.FontSize = _dimension.FontSize;
                _textField.SnapsToDevicePixels = true;
                _textField.Padding = new Thickness(0);

                _textField.VerticalAlignment = VerticalAlignment.Stretch;
                _textField.HorizontalAlignment = HorizontalAlignment.Stretch;
                _textField.Margin = new Thickness(0);

                _textField.LostFocus += new RoutedEventHandler(_textField_LostFocus);

                AddVisualChild(_textField);

            // STEP 2: Determine position/size of this control
                if (_dimension.DrawingAxis == DrawingAxis.Y)
                {
                    // OPTION 2a) Vertical text! Bounds represents rectangle on canvas containing 
                    //            rotated text.
                        Rect bounds = _dimension.TextBounds;

                        // Place Top/Left point on bottom/left corner of bounds (as this will be the point 
                        // around which the control is rotated 90 degrees counter-clockwise).
                        Left = bounds.Left - TEXTFIELD_PADDING_VERTICAL;
                        Top = bounds.Bottom + TEXTFIELD_PADDING_HORIZONTAL;

                        // Set Width and Height to that of "un-rotated" text (so width = height and 
                        // vice-versa)
                        Width = bounds.Height + (TEXTFIELD_PADDING_HORIZONTAL * 2);
                        Height = bounds.Width + (TEXTFIELD_PADDING_VERTICAL * 2);

                        // Create and apply rotate transformation
                        RotateTransform trans = new RotateTransform(-90);
                        trans.CenterX = 0;
                        trans.CenterY = 0;
                        this.RenderTransform = trans;
                }
                else
                {
                    // OPTION 2b) Horizontal text
                        Rect bounds = _dimension.TextBounds;
                        bounds.Inflate(TEXTFIELD_PADDING_HORIZONTAL, TEXTFIELD_PADDING_VERTICAL);

                        Left = bounds.Left;
                        Top = bounds.Top;

                        Width = bounds.Width;
                        Height = bounds.Height;
                }
        }

        #endregion



        #region Event Handlers

        protected override void OnGotFocus(RoutedEventArgs e)
        {
            base.OnGotFocus(e);
            //System.Diagnostics.Debug.Print("DimensionTextbox.OnGotFocus(): GOT FOCUS");

            if (_textField != null)
            {
                _textField.SelectAll();
                _textField.Focus();
            }

            e.Handled = true;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            bool cancel = false;

            switch (e.Key)
            {
                case Key.Escape:
                    FinishEdit(_textField.Text, false, true, out cancel);
                    break;

                case Key.Enter:
                    FinishEdit(_textField.Text, true, false, out cancel);
                    break;

                default:
                    return;
            }

            if (cancel)
            {
                UiServices.DoEvents();
                _textField.Focus();
            }

            e.Handled = true;
        }

        void _textField_LostFocus(object sender, RoutedEventArgs e)
        {
            bool cancel = false;

            //System.Diagnostics.Debug.Print("DimensionTextbox._textField_LostFocus(): Focus Lost");

            FinishEdit(_textField.Text, true, true, out cancel);

            if (cancel)
            {
                //System.Diagnostics.Debug.Print("DimensionTextbox._textField_LostFocus(): Setting Focus to TextBox");
                if(IsKeyboardFocusWithin)
                    _textField.Focus();
            }

            e.Handled = true;
        }

        #endregion



        #region WPF Layout and Rendering Overrides


        protected override Size ArrangeOverride(Size arrangeBounds)
        {
            // STEP 1: Arrange child so that it fills entire control area
            _textField.Arrange(new Rect(0, 0, arrangeBounds.Width, arrangeBounds.Height));

            // STEP 2: Defer to base class implementation
            return base.ArrangeOverride(arrangeBounds);
        }

        protected override Visual GetVisualChild(int index)
        {
            return _textField;
        }

        protected override int VisualChildrenCount
        {
            get { return 1; }
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            /*//_dimension.Draw(DrawingController);
            Rect bounds = _dimension.TextBounds;
            bounds.Inflate(TEXTFIELD_PADDING_HORIZONTAL, TEXTFIELD_PADDING_VERTICAL);

            Left = bounds.Left;
            Top = bounds.Top;

            Width = bounds.Width;
            Height = bounds.Height;*/

            base.OnRender(drawingContext);

            // STEP 1: Check state and abort if appropriate
                if (_drawingController == null)
                    return;

            // STEP 2: Draw Border
                Pen pnOutline = _drawingController.DrawingStyles.GetPen(DrawingElementState.Selected, DrawingLineStyle.Outline);

                //double strokeHalfThickness = pnOutline.Thickness/2.0;
                //drawingContext.PushGuidelineSet(new GuidelineSet(new double[] { 0 + strokeHalfThickness, Width + strokeHalfThickness }, new double[] { 0 + strokeHalfThickness, Height + strokeHalfThickness }));
                
                drawingContext.DrawRectangle(null, pnOutline, new Rect(0, 0, Width, Height));
        }


        #endregion


    }
}
