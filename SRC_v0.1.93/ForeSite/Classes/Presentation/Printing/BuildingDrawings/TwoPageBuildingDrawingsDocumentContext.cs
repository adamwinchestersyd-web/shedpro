using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using ForeSite.Designer.BuildingModel;

namespace ForeSite.Presentation.Printing.BuildingDrawings
{
    public class TwoPageBuildingDrawingsDocumentContext : BuildingDrawingsDocumentContext
    {
        public TwoPageBuildingDrawingsDocumentContext(Building model, FixedDocument document, BuildingDrawingsPrintSection printSection, bool fillDocument) 
            : base(model, document, printSection, fillDocument)
        {
        }


        private GridLength _endElevationsColumnWidth;
        public GridLength EndElevationsColumnWidth
        {
            get { return _endElevationsColumnWidth; }
            private set
            {
                if (_endElevationsColumnWidth == value)
                    return;

                _endElevationsColumnWidth = value;

                OnPropertyChanged("EndElevationsColumnWidth");
            }
        }

        private GridLength _sideElevationsColumnWidth;
        public GridLength SideElevationsColumnWidth
        {
            get { return _sideElevationsColumnWidth; }
            private set
            {
                if (_sideElevationsColumnWidth == value)
                    return;

                _sideElevationsColumnWidth = value;

                OnPropertyChanged("SideElevationsColumnWidth");
            }
        }

        private GridLength _elevationsRowHeight;
        public GridLength ElevationsRowHeight
        {
            get { return _elevationsRowHeight; }
            private set
            {
                if (_elevationsRowHeight == value)
                    return;

                _elevationsRowHeight = value;

                OnPropertyChanged("ElevationsRowHeight");
            }
        }


        protected override void OnModelSet(Building model)
        {
            // STEP 1: Call on base functionality
                base.OnModelSet(model);

            // STEP 2: ABORT if nothing to do
                if (model == null)
                    return;

            // STEP 3: Determine relative width/length of building
                var widthOverall = model.WidthOverall;
                var lengthOverall = model.LengthOverall;
                //var endElevationsWidth = Math.Round((widthOverall / (widthOverall + lengthOverall)) * 100.0);
                var endElevationsWidth = Math.Round((widthOverall / lengthOverall) * 100.0);

                this.EndElevationsColumnWidth = new GridLength(endElevationsWidth, GridUnitType.Star);
                this.SideElevationsColumnWidth = new GridLength(100.0 - endElevationsWidth, GridUnitType.Star);
        }


        protected override void OnCanvasesInitialize(BuildingDrawingsDocumentContext buildingDrawingsDocumentContext, Dictionary<string, Designer.Drawing.DrawingCanvas> canvases)
        {
            // STEP 1: Call on base functionality
            base.OnCanvasesInitialize(buildingDrawingsDocumentContext, canvases);

            // STEP 2: Change proportions of layout to suit building
                // TODO: Improve the method used to calculate optimum scale

                // 2a) Determine fixed-width portion of "side" and "end" elevations. The fixed width 
                //     portion contains padding and dimensions etc (and does not significantly change 
                //     with drawing scale)
                    var leftViewCanvas = canvases[LeftViewCanvasName];
                    leftViewCanvas.Controller.Refresh(true);
                    leftViewCanvas.Controller.DrawingScalingFactor = leftViewCanvas.Controller.GetMaxScalingFactor(new Size(leftViewCanvas.ActualWidth, leftViewCanvas.ActualHeight));
                    double leftFixedPortion = leftViewCanvas.Controller.AnnotationsTiersThickness.Left + leftViewCanvas.Controller.AnnotationsTiersThickness.Right;
                    //double leftCanvasVariablePortion = leftViewCanvas.ActualWidth - leftFixedPortion;

                    var frontViewCanvas = canvases[FrontViewCanvasName];
                    frontViewCanvas.Controller.Refresh(true);
                    frontViewCanvas.Controller.DrawingScalingFactor = frontViewCanvas.Controller.GetMaxScalingFactor(new Size(frontViewCanvas.ActualWidth, frontViewCanvas.ActualHeight));
                    double frontFixedPortion = frontViewCanvas.Controller.AnnotationsTiersThickness.Left + frontViewCanvas.Controller.AnnotationsTiersThickness.Right;
                    //double frontCanvasVariablePortion = frontViewCanvas.ActualWidth - frontFixedPortion;

                    double leftFixedWidthPercentage = leftFixedPortion / this.PrintableWidth * 100;
                    double frontFixedWidthPercentage = frontFixedPortion / this.PrintableWidth * 100;

                // 2b) Determine building proportions
                    var building = this.ModelNative;
                    if (building == null)
                        return;

                    var widthOverall = building.WidthOverall;
                    var lengthOverall = building.LengthOverall;

                // 2c) Determine percentage widths for end and side elevation columns
                    var leftVariableWidthPercentage = (widthOverall / (widthOverall + lengthOverall))
                                                      * (100.0 - leftFixedWidthPercentage - frontFixedWidthPercentage);

                    var endElevationsWidth = Math.Round(leftVariableWidthPercentage + leftFixedWidthPercentage);

            // STEP 3: Apply proportions to layout (via data binding)
                this.EndElevationsColumnWidth = new GridLength(endElevationsWidth, GridUnitType.Star);
                this.SideElevationsColumnWidth = new GridLength(100.0 - endElevationsWidth, GridUnitType.Star);
        }

    }
}
