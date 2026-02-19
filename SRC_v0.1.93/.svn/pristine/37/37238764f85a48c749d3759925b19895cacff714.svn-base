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
    public sealed class DimensionComboBox : DimensionDrawingControl
    {
        private EditableComboBox _comboField = null;

        private const double COMBOFIELD_PADDING_VERTICAL = 4;
        private const double COMBOFIELD_PADDING_HORIZONTAL = 22;

        #region Constructors

        public DimensionComboBox(DimensionBase dimension)
            : base(dimension)
        {
            // STEP 1: Initialise combo box and add it as our single child
                _comboField = new EditableComboBox();
                _comboField.BorderBrush = Brushes.Transparent;
                _comboField.BorderThickness = new Thickness(0);
                _comboField.Background = Brushes.White;
                _comboField.IsEditable = true; 
                
                _comboField.FontFamily = new FontFamily(_dimension.FontFamily);
                _comboField.FontSize = _dimension.FontSize;

                _comboField.VerticalAlignment = VerticalAlignment.Stretch;
                _comboField.HorizontalAlignment = HorizontalAlignment.Stretch;
                _comboField.Margin = new Thickness(1);

                _comboField.ItemsSource = dimension.LengthStopsDisplayList;
            
                if(dimension.LengthMode == DimensionLengthMode.LengthOnly)
                    _comboField.SelectedItem = Math.Abs(dimension.DisplayLength);
                else
                    _comboField.SelectedItem = dimension.DisplayLength;

                _comboField.LostFocus += new RoutedEventHandler(OnComboFieldLostFocus);
                _comboField.DropDownClosed += new EventHandler(OnComboFieldDropDownClose);

                AddVisualChild(_comboField);

            // YingZ: this part is exactly the SAME as DimensionTextbox - However,
            // I haven't worked out verticle placement of combo box yet, if this proves to be
            // the same after all,consolidate it with a base class method.
            // STEP 2: Determine position/size of this control
                if (_dimension.DrawingAxis == DrawingAxis.Y)
                {
                    // OPTION 2a) Vertical! Bounds represents rectangle on canvas containing 
                    //            rotated combo box.
                        Rect bounds = _dimension.TextBounds;

                        // Place Top/Left point on bottom/left corner of bounds (as this will be the point 
                        // around which the control is rotated 90 degrees counter-clockwise).
                        Left = bounds.Left - COMBOFIELD_PADDING_VERTICAL;
                        Top = bounds.Bottom + COMBOFIELD_PADDING_HORIZONTAL;

                        // Set Width and Height to that of "un-rotated" text (so width = height and 
                        // vice-versa)
                        Width = bounds.Height + (COMBOFIELD_PADDING_HORIZONTAL * 2);
                        Height = bounds.Width + (COMBOFIELD_PADDING_VERTICAL * 2);

                        // Create and apply rotate transformation
                        RotateTransform trans = new RotateTransform(-90);
                        trans.CenterX = 0;
                        trans.CenterY = 0;
                        this.RenderTransform = trans;
                }
                else
                {
                    // OPTION 2b) Horizontal
                        Rect bounds = _dimension.TextBounds;
                        bounds.Inflate(COMBOFIELD_PADDING_HORIZONTAL, COMBOFIELD_PADDING_VERTICAL);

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
            //System.Diagnostics.Debug.Print("DimensionComboBox.OnGotFocus(): GOT FOCUS");

            if (_comboField != null)
            {
                _comboField.Focus();
            }

            e.Handled = true;
        }



        protected override void OnKeyDown(KeyEventArgs e)
        {
            //YingZ: if we want to enable FULL keyboard navigation for the combo field
            //ie, similar to property sheet, then we will need to use a derived ComboBox
            //class and override it's default event handlers, Check with Dan first.
            base.OnKeyDown(e);

            bool cancel = false;

            switch (e.Key)
            {
                case Key.Escape:
                    FinishEdit(_comboField.Text, false, true, out cancel);
                    break;

                case Key.Enter:
                    FinishEdit(_comboField.Text, true, false, out cancel);
                    break;

                case Key.Space:
                    _comboField.IsDropDownOpen = !_comboField.IsDropDownOpen;
                    break;

                default:
                    return;
            }

            if (cancel)
            {
                UiServices.DoEvents();
                _comboField.Focus();
            }

        }

        private void OnComboFieldLostFocus(object sender, RoutedEventArgs e)
        {
            //The combobox is a complex beast! When you click anywhere INSIDE the combobox it will event as a lost focus!
            //Obviously we don't want to close the combobox in cases like this. And since a combobox will ALWAYS
            //report IsFocused == false, we have to use IsKeyboardFocusWithin.
            if (IsKeyboardFocusWithin) 
                return;

            bool cancel = false;
            //System.Diagnostics.Debug.Print("DimensionCombobox._comboField_LostFocus(): Focus Lost");

            FinishEdit(_comboField.Text, true, true, out cancel);

            if (cancel)
            {
                //System.Diagnostics.Debug.Print("DimensionCombobox._comboField_LostFocus(): Setting Focus to ComboBox");
                if (IsKeyboardFocusWithin)
                    _comboField.Focus();
            }

            e.Handled = true;
        }

        private void OnComboFieldDropDownClose(object sender, EventArgs e)
        {
            bool cancel = false;
            FinishEdit(_comboField.Text, true, true, out cancel, true);
        }

        #endregion



        #region WPF Layout and Rendering Overrides

        protected override Size ArrangeOverride(Size arrangeBounds)
        {
            // STEP 1: Arrange child so that it fills entire control area
            _comboField.Arrange(new Rect(0, 0, arrangeBounds.Width, arrangeBounds.Height));

            // STEP 2: Defer to base class implementation
            return base.ArrangeOverride(arrangeBounds);
        }

        protected override Visual GetVisualChild(int index)
        {
            return _comboField;
        }

        protected override int VisualChildrenCount
        {
            get { return 1; }
        }

        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);

            // STEP 1: Check state and abort if appropriate
                if (_drawingController == null)
                    return;

            // STEP 2: Draw Border
                Pen pnOutline = _drawingController.DrawingStyles.GetPen(DrawingElementState.Selected, DrawingLineStyle.Outline);
                drawingContext.DrawRectangle(null, pnOutline, new Rect(0, 0, Width, Height));
        }

        #endregion
    }
}
