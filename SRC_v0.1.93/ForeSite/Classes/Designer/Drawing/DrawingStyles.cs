using System;
using System.Collections.Generic;
using System.Text;

using System.Windows;
using System.Windows.Media;

namespace ForeSite.Designer.Drawing
{
    /// <summary>
    /// The DrawingStyles object holds information about line and fill styles 
    /// used to render a drawing
    /// </summary>
    public class DrawingStyles
    {
        private DrawingController _drawingController;

        private double _lineWidthDevicePixels;
        private double _lineWidth;
        private double _dashLength;
        private double _dashGap;
        private double _dotLength;
        private double _dotGap;

        private double _clLongDashLength;
        private double _clShortDashLength;
        private double _clDashGap;

        private Brush[] _brushes;
        private Pen[,] _pens;

        private double _dimensionEndCapOverhang;   // Specifies the distance above and below the dimension text that the caps will extend.
        private double _dimensionTextStackSpacing; // Distance between vertically stacked text in small dimensions
        private double _dimensionTierSpacing;
        private double _dimensionTierPadding;  // Distance from first tier to edge of drawing


        public DrawingStyles()
        {
            _dimensionTextStackSpacing = 2.0;
            _dimensionTierSpacing = 10.0;
            _dimensionTierPadding = 50.0;
            this.DimensionTextPadding = 2.0;
            this.DimensionEndCapOverhang = 1.0;


            _clLongDashLength = 10.0;
            _clShortDashLength = 2.0;
            _clDashGap = 4.0;

            _lineWidth = 1.0;
            _dashLength = 10.0;
            _dashGap = 4.0;
            _dotLength = 2.0;
            _dotGap = 6.0;

            this.DimensionFontSize = 12.0;
            this.DimensionFontFamily = "Segoe UI, Verdana, Arial";

            this.AnnotationFontSize = 12.0;
            this.AnnotationFontFamily = "Segoe UI, Verdana, Arial";
        }

        /// <summary>
        /// Padding from edge of drawing to first tier
        /// </summary>
        public double DimensionTierPadding
        {
            get { return _dimensionTierPadding; }
            set
            {
                _dimensionTierPadding = value;
            }
        }

        /// <summary>
        /// Space between tiers
        /// </summary>
        public double DimensionTierSpacing
        {
            get { return _dimensionTierSpacing; }
            set
            {
                _dimensionTierSpacing = value;
            }
        }

        /// <summary>
        /// Distance between vertically stacked text in small dimensions
        /// </summary>
        public double DimensionTextStackSpacing
        {
            get { return _dimensionTextStackSpacing; }
            set
            {
                _dimensionTextStackSpacing = value;
            }
        }

        /// <summary>
        /// Padding from edge of drawing to first tier
        /// </summary>
        public double DimensionEndCapOverhang
        {
            get { return _dimensionEndCapOverhang; }
            set
            {
                _dimensionEndCapOverhang = value;
            }
        }

        /// <summary>
        /// Specifies the padding either side of text and lock icon (between text/icon and dimension lines)
        /// </summary>
        public double DimensionTextPadding { get; set; }

        public double DimensionFontSize { get; set; }
        public string DimensionFontFamily { get; set; }

        public double AnnotationFontSize { get; set; }
        public string AnnotationFontFamily { get; set; }




        private static int GetEnumMaxValue(Type EnumerationType)
        {
            Array values = Enum.GetValues(EnumerationType);
            int max = int.MinValue;

            foreach (int value in values) {
                max = Math.Max(max, value);
            }

            return max;

        }


        public DrawingController DrawingController 
        {
            get { return _drawingController; }
            set
            {
                if (_drawingController != value)
                {
                    _drawingController = value;

                    // Re-calculate Device Pixel to Device Independent Unit conversion
                    if (_lineWidthDevicePixels != 0)
                    {
                        _lineWidth = 0;     // Reset Device Indpendent Width, to ensure conversion is done again
                        LineWidthDevicePixels = _lineWidthDevicePixels;
                    }
                }
            }
        }



        public double LineWidthDevicePixels
        {
            get
            {
                return _lineWidthDevicePixels;
            }
            set
            {
                // STEP 1: Abort if there is nothing to do
                    if ((_lineWidthDevicePixels == value) && (_lineWidth != 0))
                        return;

                // STEP 2: Attempt to convert device pixels to device independent units
                    double lineWidth = ConvertDevicePixelsToIndependentPixels(_lineWidthDevicePixels, _drawingController.DrawingCanvas);
                    if (lineWidth == -1)
                        throw new Exception("Error coverting device pixels to independent units");

                // STEP 3: Fill _lineWidth value with value calculated from 
                //         device pixel width
                    _lineWidth = lineWidth;
                    _lineWidthDevicePixels = value;

                // STEP 4: Clear Cached Pens
                    _ClearPens();
            }
        }


        public double LineWidth
        {
            get 
            {
                return _lineWidth;
            }
            set 
            {
                if (_lineWidth != value)
                {
                    _lineWidthDevicePixels = 0;
                    _lineWidth = value;

                    _ClearPens();
                }
            }
        }


        private double _lineWidthFineDetail;
        public double LineWidthFineDetail
        {
            get { return _lineWidthFineDetail > 0.0 ? _lineWidthFineDetail : this.LineWidth / 4.0; }
            set
            {
                if (_lineWidthFineDetail == value)
                    return;

                _lineWidthFineDetail = value;

                this._ClearPens();
            }
        }

        private double _lineWidthHeavy;
        public double LineWidthHeavy
        {
            get { return _lineWidthHeavy > 0.0 ? _lineWidthHeavy : this.LineWidth * 3.0; }
            set
            {
                if (_lineWidthHeavy == value)
                    return;

                _lineWidthHeavy = value;

                this._ClearPens();
            }
        }


        private void _ClearPens()
        {
            _pens = null;
        }

        private void _InitPens()
        {
            // STEP 1: Ensure brushes array is initialised
            if (_brushes == null)
                _InitBrushesDefault();

            // STEP 2: Initialise Array
            _pens = new Pen[
                GetEnumMaxValue(typeof(DrawingElementState)) + 1,
                GetEnumMaxValue(typeof(DrawingLineStyle)) + 1
                ];

            // STEP 3: Determine maximum number of states
            int iStateMax = GetEnumMaxValue(typeof(DrawingElementState));

            // STEP 4: Create Pens for each line style in the appropriate colours 
            //         for different object states
            // Solid Line
            for (int i = 0; i <= iStateMax; i++)
            {
                Pen pen = new Pen(_brushes[i], _lineWidth);
                pen.MiterLimit = 1;
                pen.Freeze();

                _pens[i, (int)DrawingLineStyle.Outline] = pen;
            }

            // Hidden Detail and Profile Lines
            {
                DashStyle style = new DashStyle(new double[] { _dashLength, _dashGap }, 0.0);
                style.Freeze();

                for (int i = 0; i <= iStateMax; i++)
                {
                    Pen pen = new Pen(_brushes[i], _lineWidth);
                    pen.DashStyle = style;
                    pen.MiterLimit = 1;
                    pen.Freeze();

                    _pens[i, (int)DrawingLineStyle.HiddenDetail] = pen;
                    _pens[i, (int)DrawingLineStyle.RoofOutline] = pen;
                }
            }

            // Thick Roof Outline Lines
            {
                DashStyle style = new DashStyle(new double[] { _dashLength / 3.0, _dashGap / 3.0 }, 0.0);
                style.Freeze();

                for (int i = 0; i <= iStateMax; i++)
                {
                    Pen pen = new Pen(_brushes[i], this.LineWidthHeavy);
                    pen.DashStyle = style;
                    pen.MiterLimit = 1;
                    pen.Freeze();

                    _pens[i, (int)DrawingLineStyle.ThickRoofOutline] = pen;
                }
            }

            // Centre Line
            {
                DashStyle style = new DashStyle(new double[] { _clLongDashLength, _clDashGap, _clShortDashLength, _clDashGap }, 0.0);
                style.Freeze();

                for (int i = 0; i <= iStateMax; i++)
                {
                    Pen pen = new Pen(_brushes[i], _lineWidth);
                    pen.DashStyle = style;
                    pen.MiterLimit = 1;
                    pen.Freeze();

                    _pens[i, (int)DrawingLineStyle.CenterLine] = pen;
                }
            }

            // Thick Solid Line (Double line thickness)
            for (int i = 0; i <= iStateMax; i++)
            {
                Pen pen = new Pen(_brushes[i], this.LineWidthHeavy);
                pen.MiterLimit = 1;
                pen.Freeze();

                _pens[i, (int)DrawingLineStyle.ThickOutline] = pen;
            }

            // Dotted Line - eg, FloorSections that are joined and have the same thickness
            {
                DashStyle style = new DashStyle(new double[] { _dotLength, _dotGap }, 0.0);
                style.Freeze();

                for (int i = 0; i <= iStateMax; i++)
                {
                    Pen pen = new Pen(_brushes[i], _lineWidth);
                    pen.DashStyle = style;
                    pen.MiterLimit = 1;
                    pen.Freeze();

                    _pens[i, (int)DrawingLineStyle.SectionBoundary] = pen;
                }
            }

            // Fine Detail Line - e.g. Sheeting profile
            for (int i = 0; i <= iStateMax; i++)
            {
                Pen pen = new Pen(_brushes[i], this.LineWidthFineDetail);
                pen.MiterLimit = 1;
                pen.Freeze();

                _pens[i, (int)DrawingLineStyle.FineDetail] = pen;
            }
        }



        public Pen GetPen(DrawingElementState ElementState, DrawingLineStyle LineStyle)
        {
            if (_pens == null) 
                _InitPens();

            if (_pens[(int)ElementState, (int)LineStyle] == null) 
                _InitPens();

            return _pens[(int)ElementState, (int)LineStyle];
        }

        public Brush GetBrush(DrawingElementState ElementState)
        {
            if (_brushes == null) 
                _InitBrushesDefault();

            return _brushes[(int)ElementState];
        }




        public static double ConvertDevicePixelsToIndependentPixels(double DevicePixels, Visual TargetVisual)
        {
            // STEP 1: Attempt to get a PresentationSource from the drawing 
            //         canvas object
            PresentationSource ps = PresentationSource.FromVisual(TargetVisual);
            if (ps == null) return -1;       // RETURN: Failure

            // STEP 2: Transform Device-Independend to Device Pixels
            Matrix m = ps.CompositionTarget.TransformToDevice;
            double dpiFactor = 1 / m.M11;   // Number of 96dpiDevice Independent units in one device pixel.

            // RETURN: Line Width in device-independent pixels
            return DevicePixels * dpiFactor;
        }



        private void _InitBrushes()
        {
            // Initialise empty brushes array, with enough elements to correspond to 
            // the number of items in the ElementState enum
            _brushes = new Brush[
                GetEnumMaxValue(typeof(DrawingElementState)) + 1
                ];
        }


        private void _InitBrushesDefault()
        {
            // STEP 1: Initialise Brushes Array
                _InitBrushes();

            // STEP 2: Create brushes in the default colours
                _brushes[(int)DrawingElementState.Inactive] = new SolidColorBrush(Color.FromArgb(0x33,0x0, 0x0, 0x0));
                _brushes[(int)DrawingElementState.Active] = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                _brushes[(int)DrawingElementState.Selected] = new SolidColorBrush(Color.FromRgb(0, 0x33, 0xFF));
                _brushes[(int)DrawingElementState.MouseOver] = new SolidColorBrush(Color.FromRgb(0, 0xAA, 0xFF));

                _brushes[(int)DrawingElementState.SelectedOrange] = new SolidColorBrush(Color.FromRgb(0xFF, 0x66, 0x00));
                _brushes[(int)DrawingElementState.MouseOverOrange] = new SolidColorBrush(Color.FromRgb(0xFF, 0xAA, 0x00));
        }

    }
}
