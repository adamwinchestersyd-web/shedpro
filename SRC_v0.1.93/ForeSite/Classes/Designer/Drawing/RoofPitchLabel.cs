using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using ForeSite.Designer.BuildingModel;

namespace ForeSite.Designer.Drawing
{
    public sealed class RoofPitchLabel : Label
    {
        private const double C_PADDING_TOP = 0.0;
        private const double C_PADDING_LEFT = 0.0;
        private const double C_TEXT_SPACING = 3.0;

        private double _width;
        private double _height;
        private double _angleIndicatorWidth;


        public RoofPitchLabel()
        {
            this._angleIndicatorWidth = 30.0;
            this._width = 50.0;
        }


        
        public double AngleIndicatorWidth
        {
            get { return _angleIndicatorWidth; }
            set
            {
                _angleIndicatorWidth = value;
                this.InvalidatePosition();
            }
        }

        public double Width
        {
            get { return _width; }
            set
            {
                _width = value;
                this.InvalidatePosition();
            }
        }

        
        private double Height
        {
            get { return _height; }
            set
            {
                _height = value;
                this.InvalidatePosition();
            }
        }


        protected override void OnLinkedComponentChange(Component previousLinkedComponent, Component linkedComponent)
        {
            base.OnLinkedComponentChange(previousLinkedComponent, linkedComponent);

            var building = linkedComponent as Building;

            if (building == null && linkedComponent != null)
                throw new InvalidOperationException("Roof Pitch Label may only be linked to a building");
            
            this.Text = (building != null)
                ? building.RoofPitchDegrees.ToString("#°")
                : "";

            if (this.DrawingController == null)
                return;

            //this.FontSize = 10.0;

        }


        private double GetAngleIndicatorHeight()
        {
            var building = this.LinkedComponent as Building;
            return (building != null) ? Math.Tan(building.RoofPitchRadians) * this.AngleIndicatorWidth : 0.0;            
        }


        protected override double DoGetWidth()
        {
            var textWidth = (this.FormattedText != null) ? this.FormattedText.Width : 0.0;


            if (this._modelOrigin != null)
            {
                this.XOffset = -textWidth;
                InvalidatePosition();
            }
            

            return this.AngleIndicatorWidth + textWidth + C_TEXT_SPACING;
            
        }

        protected override double DoGetHeight()
        {
            // Calculate height
            double angleHeight = GetAngleIndicatorHeight();
            double textHeight = this.FormattedText.Height;

            this._height = Math.Max(angleHeight, textHeight + C_PADDING_TOP);


            var bottomPadding = Math.Max(this._height - textHeight - C_PADDING_TOP, 0.0);
            var rightPadding = Math.Max(this.Width - this.FormattedText.Width - C_PADDING_LEFT, 0.0);

            this.Padding = new Thickness(C_PADDING_LEFT, C_PADDING_TOP, rightPadding, bottomPadding);


            return this._height;
        }


        public override void Draw(DrawingController drawingController)
        {
            // STEP 1: Calculate position
            this.EnsureLayout(drawingController);

            DrawingContext dc = RenderOpen();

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

            var anglePen = new Pen(this.GetBrush(drawingController), 1.0);


            var ptTopLeft = new Point(_boundsSource.Right - this.AngleIndicatorWidth, _boundsSource.Top);
            dc.DrawLine(anglePen, ptTopLeft, _boundsSource.TopRight);

            var building = this.LinkedComponent as Building;
            if (building != null)
            {

                var ptBottomLeft = new Point(ptTopLeft.X,
                                             ptTopLeft.Y + this.GetAngleIndicatorHeight());
                dc.DrawLine(anglePen, _boundsSource.TopRight, ptBottomLeft);
            }



            

            if (dc != null)
                dc.Close();


        }
    }
}
