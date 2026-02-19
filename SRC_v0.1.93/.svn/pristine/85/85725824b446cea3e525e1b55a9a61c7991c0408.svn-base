using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Tools;

using Resolv.CMF;
using Resolv.CMF.Commanding;


namespace ForeSite.Designer.Drawing
{
    /// <summary>
    /// Free text label, which can be placed on a dimension tier 
    /// along with other dimensions
    /// </summary>
    public sealed class LabelDimension : DimensionBase
    {
        #region Field Declarations

        private double _end1Coord;
        private double _end2Coord;

        private string _textContent;
        
        #endregion



        #region Constructor and helpers

        public LabelDimension(double end1Coord, double end2Coord, ModelAxis direction, string name, Component component, string text)
            : base(direction, name)
        {
            this.LinkedComponent = component;
            _end1Coord = end1Coord;
            _end2Coord = end2Coord;

            this._textContent = text;

            this.DrawingRegions = DimensionRegion.DimensionText;
        }

        #endregion



        #region Public Properties

        public override DimensionRegion InteractiveRegions
        {
            get { return base.InteractiveRegions; }
            set
            {
                // Do nothing
            }
        }

        public override DimensionRegion DrawingRegions
        {
            get { return base.DrawingRegions & this.DrawingRegionsAvailable; }
            set { base.DrawingRegions = value & this.DrawingRegionsAvailable; }
        }

        /// <summary>
        /// Gets the drawing regions that are available with this 
        /// dimension class
        /// </summary>
        public DimensionRegion DrawingRegionsAvailable
        {
            get { return (DimensionRegion.DimensionText | DimensionRegion.DimensionBody | DimensionRegion.DimensionDragHandleEnd1 | DimensionRegion.DimensionDragHandleEnd2); }
        }


        public string Text
        {
            get { return _textContent; }
            set
            {
                if (_textContent == value)
                    return;

                _textContent = value;

                if (this.DrawingController != null)
                {
                    this.Draw(this.DrawingController);    
                }
            }
        }

        public override string DisplayLengthText
        {
            get { return _textContent; }
        }

        public override List<int> LengthStopsDisplayList
        {
            get { throw new NotImplementedException(); }
        }

        public override double End1Coordinate
        {
            get { return _end1Coord; }
        }

        public override double End2Coordinate
        {
            get { return _end2Coord; }
        }

        public override bool IsDimensionLockedImplicitly
        {
            get
            {
                // TODO: Implement this
                return false;
            }
        }

        #endregion



        #region Helper Methods

        public override double GetLengthSigned()
        {
            return _end2Coord - _end1Coord;
        }

        protected override int GetLengthStepForDisplay(double lengthStep)
        {
            throw new NotImplementedException("TO DO !!!!");
        }
        
        #endregion



        #region Drawing Methods

        protected override Point GetEnd1Point(DrawingController drawingController)
        {
            return this.GetDrawingPoint(this.End1DisplayCoordinate, this.Axis);
        }

        protected override Point GetEnd2Point(DrawingController drawingController)
        {
            return this.GetDrawingPoint(this.End2DisplayCoordinate, this.Axis);
        }

        #endregion



        #region User Interface Methods

        /// <summary>
        /// Displays a text entry control for users to resize the dimension
        /// This could be a TextBox or a ComboBox
        /// </summary>
        public override DimensionDrawingControl OpenTextInput()
        {
            return null;
        }

        #endregion

    }
}