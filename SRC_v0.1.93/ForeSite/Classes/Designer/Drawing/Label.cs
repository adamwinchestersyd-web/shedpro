using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using ForeSite.Designer.ViewModel;
using Resolv.Extensions.System;

namespace ForeSite.Designer.Drawing
{
    public class Label : DrawingElement
    {
        private double? _fontSize;
        private string _fontFamily;
        private FontWeight? _fontWeight;

        private bool _layoutIsSet;
        protected Point? _origin;
        protected ModelPoint? _modelOrigin;

        private double? _width;
        private double? _height;


        protected Rect _boundsSource;     // Bounds of un-transformed text

        private string _text;
        protected FormattedText FormattedText;
        protected Transform TextTransform;

        //public Label()
        //{
            
        //}

        /// <summary>
        /// The default colour for text can be overridden
        /// </summary>
        public Brush TextBrush { get; set; }

        public DrawingElementState GetRenderState(DrawingController drawingController)
        {
            return (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModePrinting) ?
                DrawingElementState.Active :    // We are in "print" mode, so there should be no distinction between inactive, active and selected items
                this.State;
        }

        public Brush GetTextBrushEffective(DrawingController drawingController)
        {
            if (this.TextBrush != null)
            {
                return this.TextBrush;
            }
                
            if (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModePrinting)
            {
                return drawingController.DrawingStyles.GetBrush(this.GetRenderState(drawingController));
            }

            return drawingController.DrawingStyles.GetBrush(
                this.IsInteractive 
                    ? this.GetRenderState(drawingController) 
                    : DrawingElementState.Inactive
            );
        }

        public Brush FillBrush { get; set; }

        public Brush BorderBrush { get; set; }

        public Thickness BorderThickness { get; set; }

        public Thickness Padding { get; set; }

        public double XOffset { get; set; }

        public double YOffset { get; set; }


        public Point Origin
        {
            get
            {
                if (_origin == null)
                {
                    this.EnsureLayout(this.GetDrawingController());
                }
                
                return _origin.Value;
            }
            set
            {
                if (_origin == value)
                    return;

                _origin = value;

                this._modelOrigin = null;
                this.InvalidatePosition();
            }
        }

        
        public ModelPoint ModelOrigin
        {
            get { return _modelOrigin ?? new ModelPoint(0.0, 0.0, 0.0); }
            set
            {
                if (_modelOrigin == value)
                    return;

                _modelOrigin = value;

                this._origin = null;
                this.InvalidatePosition();
            }
        }


        private ModelAxisDirection? _modelAlignment;
        public ModelAxisDirection ModelAlignment
        {
            get { return _modelAlignment ?? ModelAxisDirection.NONE; }
            set
            {
                if (_modelAlignment == value)
                    return;

                _modelAlignment = value;

                this._alignment = null;
                this.InvalidatePosition();
            }
        }


        public DrawingAxisDirection TextTopDirection { get; set; }



        private DrawingViewAlignment? _alignment;
        public DrawingViewAlignment Alignment
        {
            get
            {
                if (_alignment == null)
                {
                    this.EnsureLayout(this.GetDrawingController());
                }

                return _alignment.Value;
            }
            set
            {
                if (_alignment == value)
                    return;

                _alignment = value;

                this._modelAlignment = null;
                this.InvalidatePosition();
            }
        }


        public double Width
        {
            get
            {
                if (this._height == null && this.DrawingController != null)
                    EnsureLayout(this.DrawingController);

                return (this._width != null) ? this._width.Value : 0.0;
            }
        }

        public double Height
        {
            get
            {
                if (this._height == null && this.DrawingController != null)
                    EnsureLayout(this.DrawingController);

                return (this._width != null) ? this._height.Value : 0.0;
            }
        }


        
        public string Text
        {
            get { return _text; }
            set
            {
                if (_text == value)
                    return;

                _text = value;

                this.InvalidatePosition();
            }
        }


        public string FontFamily
        {
            get
            {
                if (_fontFamily != null)
                    return _fontFamily;

                if (this.DrawingController != null && this.DrawingController.DrawingStyles != null)
                    return this.DrawingController.DrawingStyles.AnnotationFontFamily;

                return "Arial";    // Default
            }
            set
            {
                if (_fontFamily == value)
                    return;

                _fontFamily = value;

                if (this.DrawingController != null)
                    Draw(this.DrawingController);
            }
        }

        public double FontSize
        {
            get
            {
                if (_fontSize != null)
                    return _fontSize.Value;

                if (this.DrawingController != null && this.DrawingController.DrawingStyles != null)
                    return this.DrawingController.DrawingStyles.AnnotationFontSize;

                return 12.0;    // Default
            }
            set
            {
                if (_fontSize == value)
                    return;

                _fontSize = (value > 0)
                    ? value
                    : (double?)null;

                if (this.DrawingController != null)
                    Draw(this.DrawingController);
            }
        }

        
        public FontWeight FontWeight
        {
            get
            {
                return (_fontWeight != null) ? _fontWeight.Value : FontWeights.Normal;
            }
            set 
            {
                if (_fontWeight == value)
                    return;

                _fontWeight = value;

                if (this.DrawingController != null)
                    Draw(this.DrawingController);
            }
        }

        public override void InvalidatePosition()
        {
            this._layoutIsSet = false;

            if (this._modelOrigin != null)
            {
                this._origin = null;    
            }

            this._width = null;
            this._height = null;
        }


        protected Brush GetBrush(DrawingController drawingController)
        {
            var renderState = (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModePrinting) ?
                DrawingElementState.Active :    // We are in "print" mode, so there should be no distinction between inactive, active and selected items
                this.State;

            return (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModePrinting)
                                              ? drawingController.DrawingStyles.GetBrush(renderState)
                                              : this.IsInteractive
                                                    ? drawingController.DrawingStyles.GetBrush(renderState)
                                                    : drawingController.DrawingStyles.GetBrush(DrawingElementState.Inactive);
        }


        protected void EnsureLayout(DrawingController drawingController)
        {
            // STEP 1: ABORT if nothing to do
                if (this._layoutIsSet)
                    return;

            // STEP 2: Initialise Text object
                this.RefreshFormattedText(drawingController);

            // STEP 3: Calculate width and height
                var height = this.DoGetHeight();
                var width = this.DoGetWidth();

                this._width = width;
                this._height = height;


            // STEP 4: Calculate "alignment"
                if (_alignment == null)
                {
                    if (_modelAlignment != null)
                    {
                        _alignment = drawingController.ToDrawingDirection(_modelAlignment.Value).ToDrawingAlignment();
                    } else
                    {
                        _alignment = DrawingViewAlignment.VerticalCenter | DrawingViewAlignment.HorizontalCenter;
                    }
                }



            // STEP 4: Calculate origin point
                if (_origin == null)
                {
                    if (this._modelOrigin == null)
                        throw new InvalidOperationException("Label has no origin specified (either as drawing coordinate, or 3d model coordinate)");

                    var origin = drawingController.ToDrawingPoint(_modelOrigin.Value);
                    if (this.XOffset != 0)
                        origin.X += this.XOffset;

                    if (this.YOffset != 0)
                        origin.Y += this.YOffset;

                    this._origin = origin;
                }

            // STEP 5: Calculate overall bounds of label
                var align = this.Alignment;
                double xOriginOffset = 0.0;
                if (align.HasFlag(DrawingViewAlignment.Right))
                    xOriginOffset = -width;
                else if (align.HasFlag(DrawingViewAlignment.HorizontalCenter))
                    xOriginOffset = -width / 2.0;

                double yOriginOffset = 0.0;
                if (align.HasFlag(DrawingViewAlignment.Bottom))
                    yOriginOffset = -height;
                else if (align.HasFlag(DrawingViewAlignment.VerticalCenter))
                    yOriginOffset = -height / 2.0;

                this._boundsSource = new Rect(_origin.Value.X + xOriginOffset, _origin.Value.Y + yOriginOffset, width, height);


            // STEP 6: Calculate transformation
                int rotationAngle = 0;
                switch (this.TextTopDirection)
                {
                    case DrawingAxisDirection.Left:
                        rotationAngle = -90;
                        break;
                    case DrawingAxisDirection.Right:
                        rotationAngle = 90;
                        break;
                    case DrawingAxisDirection.Bottom:
                        rotationAngle = 180;
                        break;
                }
                this.TextTransform = (rotationAngle != 0) 
                    ? new RotateTransform(-90) { CenterX = _origin.Value.X, CenterY = _origin.Value.Y }
                    : null;

            // STEP 7: FLAG layout data set
                this._layoutIsSet = true;
        }




        protected virtual double DoGetHeight()
        {
            return this.FormattedText.Height + this.Padding.Top + this.Padding.Bottom + this.BorderThickness.Top + this.BorderThickness.Bottom;
        }

        protected virtual double DoGetWidth()
        {
            return this.FormattedText.Width + this.Padding.Left + this.Padding.Right + this.BorderThickness.Left + this.BorderThickness.Right;
        }


        #region Overrides of DrawingElement

        public override void Draw(DrawingController drawingController)
        {
            // STEP 1: Calculate position
            this.EnsureLayout(drawingController);

            DrawingContext dc = RenderOpen();
            if (dc == null)
                return;


            var widthOverall = this.Width;
            var heightOverall = this.Height;

            if (this.FillBrush != null)
            {
                dc.DrawRectangle(
                    this.FillBrush,
                    null,
                    new Rect(_boundsSource.Left, _boundsSource.Top, widthOverall, heightOverall)
                );
            }

            Pen borderPen = null;
            if (this.BorderThickness.Top > 0.0)
            {
                borderPen = new Pen(this.BorderBrush, this.BorderThickness.Top);
                dc.DrawLine(borderPen, _boundsSource.TopLeft, _boundsSource.TopRight );
            }
            if (this.BorderThickness.Bottom > 0.0)
            {
                if (this.BorderThickness.Bottom != this.BorderThickness.Top)
                {
                    borderPen = new Pen(this.BorderBrush, this.BorderThickness.Bottom);    
                }
                
                dc.DrawLine(borderPen, _boundsSource.BottomLeft, _boundsSource.BottomRight);
            }

            if (this.BorderThickness.Left > 0.0)
            {
                if (this.BorderThickness.Left != this.BorderThickness.Bottom)
                {
                    borderPen = new Pen(this.BorderBrush, this.BorderThickness.Left);
                }

                dc.DrawLine(borderPen, _boundsSource.TopLeft, _boundsSource.BottomLeft);
            }

            if (this.BorderThickness.Right > 0.0)
            {
                if (this.BorderThickness.Right != this.BorderThickness.Left)
                {
                    borderPen = new Pen(this.BorderBrush, this.BorderThickness.Right);
                }

                dc.DrawLine(borderPen, _boundsSource.TopRight, _boundsSource.BottomRight);
            }

            //dc.DrawRectangle(
            //    null, 
            //    new Pen(Brushes.Red, 1.0), 
            //    new Rect(_textBoundsSource.TopLeft, new Point(_textBoundsSource.X + 1000, _textBoundsSource.Y + 1000))
            //);


            // Render dimension length text
            if (TextTransform != null)
                dc.PushTransform(TextTransform);

            var textOrigin = new Point(
                    _boundsSource.Left + this.Padding.Left + this.BorderThickness.Left,
                    _boundsSource.Top + this.Padding.Top + this.BorderThickness.Top
                );

            dc.DrawText(FormattedText, textOrigin);

            if (TextTransform != null)
                dc.Pop();


            dc.Close();


        }


        public override void OnStateChange(DrawingElementState previousState, ref bool bCancelRedraw)
        {
            // STEP 1: Invalidate layout / cached pens
            if (!(this.DrawingController != null && this.DrawingController.DrawingOutputMode == DrawingOutputMode.OutputModePrinting))
            {
                this.InvalidatePosition();
            }
        }

        #endregion

        

        public void SetFontSizeToFitWidth(double availableWidth, DrawingController drawingController)
        {
            if (this.FormattedText == null)
                this.RefreshFormattedText(drawingController);

            var widthCurrent = this.FormattedText.Width;
            var targetFontSize = availableWidth/widthCurrent*this.FontSize;

            if (!targetFontSize.IsEQ(this.FontSize, 0.001))
            {
                this.FontSize = targetFontSize;
            }
        }

        private void RefreshFormattedText(DrawingController drawingController)
        {
            this.FormattedText = new FormattedText(
                                    this.Text,
                                    CultureInfo.CurrentUICulture,
                                    FlowDirection.LeftToRight,

                                    new Typeface(new FontFamily(this.FontFamily), FontStyles.Normal, this.FontWeight, FontStretches.Normal),
                                    this.FontSize,
                                    this.GetTextBrushEffective(drawingController)
                                );
        }

    }
}
