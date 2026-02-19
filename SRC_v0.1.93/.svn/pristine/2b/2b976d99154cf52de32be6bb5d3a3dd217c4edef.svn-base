using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace ForeSite.Designer.Drawing
{
    public class DrawingWatermark : Control
    {
        public DrawingWatermark()
        {
            //this.TextBrush = new SolidColorBrush(Color.FromArgb(50, 255, 0, 0));
            //this.TextBrush = new SolidColorBrush(Color.FromRgb(255,0,0));
            //this.TextOutlineColor = Color.FromRgb(255, 0, 0);

            this.TextOutlineColor = Colors.Red;
            this.TextOutlineThickness = 1.0;
            this.TextFillColor = Colors.Transparent;
            this.FontSize = 48;
            this.FontFamily = new FontFamily("Arial");
            this.FontWeight = FontWeights.Bold;
            this.FontStyle = FontStyles.Normal;
        }



        //public FontFamily FontFamily { get; set; }
        //public FontStyle FontStyle { get; set; }
        //public FontWeight FontWeight { get; set; }
        //public double FontSize { get; set; }


        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register(
                name: "Text",
                propertyType: typeof(string),
                ownerType: typeof(DrawingWatermark),
                typeMetadata: new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.AffectsRender, OnTextPropertyChanged)
            );

        private static void OnTextPropertyChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs dependencyPropertyChangedEventArgs)
        {
            DrawingWatermark control = dependencyObject as DrawingWatermark;
            if (control == null)
                return;

            control.InvalidateCachedData();
        }


        private void InvalidateCachedData()
        {
            // Nothing to do here (yet)
            this.InvalidateVisual();
        }



        private double _textOutlineThickness;
        public double TextOutlineThickness
        {
            get { return _textOutlineThickness; }
            set
            {
                if (_textOutlineThickness == value)
                    return;

                _textOutlineThickness = value;

                this.InvalidateVisual();
            }
        }


        private Color _textOutlineColor;
        public Color TextOutlineColor
        {
            get { return _textOutlineColor; }
            set
            {
                if (_textOutlineColor == value)
                    return;

                _textOutlineColor = value;

                this.InvalidateVisual();
            }
        }


        private Color _textFillColor;
        public Color TextFillColor
        {
            get { return _textFillColor; }
            set
            {
                if (_textFillColor == value)
                    return;

                _textFillColor = value;

                this.InvalidateVisual();
            }
        }



        protected FormattedText TextFormatted
        {
            get
            {
                return new FormattedText(
                    textToFormat: this.Text,
                    culture: CultureInfo.GetCultureInfo("en-us"),
                    flowDirection: FlowDirection.LeftToRight,
                    typeface: new Typeface(FontFamily, FontStyle, FontWeight, FontStretches.Normal),
                    emSize: FontSize,
                    foreground: Brushes.Black
                );
            }
        }



        protected override void OnRender(DrawingContext drawingContext)
        {
            FormattedText formattedText = this.TextFormatted;

            Geometry textGeometry = formattedText.BuildGeometry(new Point(0, 0));
            //this.MinWidth = textGeometry.Bounds.Width;
            //this.MinHeight = textGeometry.Bounds.Height;

            //TranslateTransform translateTransform = new TranslateTransform();
            //translateTransform.X = -textGeometry.Bounds.Left;
            //translateTransform.Y = -textGeometry.Bounds.Top;


            TranslateTransform translateTransform = new TranslateTransform();
            translateTransform.X = ((this.ActualWidth - formattedText.Width) / 2.0) - textGeometry.Bounds.Left;
            translateTransform.Y = ((this.ActualHeight - formattedText.Height) / 2.0) - textGeometry.Bounds.Top;
            drawingContext.PushTransform(translateTransform);

            Thickness margins = new Thickness(10);


            double scaleY = (this.ActualHeight - margins.Top - margins.Bottom) / formattedText.Height;
            double scaleX = (this.ActualWidth - margins.Left - margins.Right) / formattedText.Width;

            double centerY = (this.ActualHeight - margins.Bottom + margins.Top) / 2.0;
            double centerX = (this.ActualWidth - margins.Right + margins.Left) / 2.0;
            double scale = Math.Min(scaleY, scaleX);

            //Size targetSize = new Size(formattedText.Width * scale, formattedText.Height * scale);

            ScaleTransform scaleTransform = new ScaleTransform(scale, scale, centerX - translateTransform.X, centerY - translateTransform.Y);
            drawingContext.PushTransform(scaleTransform);

            Brush fillBrush = (this.TextFillColor == Colors.Transparent)
                ? null
                : new SolidColorBrush(this.TextFillColor);

            Brush strokeBrush = (this.TextOutlineColor == Colors.Transparent)
                ? null
                : new SolidColorBrush(this.TextOutlineColor);

            Pen strokePen = (strokeBrush != null && this.TextOutlineThickness > 0.0)
                ? new Pen(strokeBrush, this.TextOutlineThickness)
                : null;

            drawingContext.DrawGeometry(brush: fillBrush, pen: strokePen, geometry: textGeometry);
        }


        protected override Size MeasureOverride(Size constraint)
        {
            //return base.MeasureOverride(constraint);

            if (constraint.IsEmpty || double.IsInfinity(constraint.Width) || double.IsInfinity(constraint.Height))
            {
                FormattedText formattedText = this.TextFormatted;
                return new Size(formattedText.Width, formattedText.Height);
            }

            return new Size(constraint.Width, constraint.Height);
        }

    }
}
