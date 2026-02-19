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

    public class Dimension : DimensionBase
    {
        #region Field Declarations

        double _end1Coord;
        double _end2Coord;
        
        #endregion



        #region Constructor and helpers

        public Dimension(double end1Coord, double end2Coord, ModelAxis direction, string name, Component component)
            : base(direction, name)
        {
            this.LinkedComponent = component;
            _end1Coord = end1Coord;
            _end2Coord = end2Coord;
        }

        #endregion



        #region Public Properties

        public List<double> LengthStops
        {
            get;
            set;
        }

        public override double End1Coordinate
        {
            get { return _end1Coord; }
        }

        public override double End2Coordinate
        {
            get { return _end2Coord; }
        }

        public override List<int> LengthStopsDisplayList
        {
            get { throw new NotImplementedException("TODO"); }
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
            if (LengthStops != null && LengthStops.Count > 0)
                return LaunchTextInput(true);
            else
                return LaunchTextInput(false);
        }

        #endregion

    }
}