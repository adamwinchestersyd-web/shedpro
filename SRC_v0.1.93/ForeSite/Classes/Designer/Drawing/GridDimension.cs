using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;

using System.Windows;
//using System.Windows.Controls;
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

    public class GridDimension : GridDimensionBase
    {
        #region Field Declarations

        double _lengthDistribution = 0.5;
        
        #endregion



        #region Constructors

        //The component will be a reference to a Grid object
        public GridDimension(Gridline end1Gridline, Gridline end2Gridline, DimensionEndType end1Type, DimensionEndType end2Type, ModelAxis direction, Grid component)
            : base(direction, end1Gridline, end2Gridline, end1Type, end2Type, Grid.GetDimensionName(end1Gridline, end2Gridline))
        {
            this.LinkedComponent = component;
        }

        #endregion // Constructors



        #region Public Properties

        /// <summary>
        /// Gets or sets a fractional value (between 0 and 1.0), which specifies the 
        /// preferred distribution of length changes to end 1. 
        /// <para>For example: LengthDistribution = 0 means that only End2 will move, while 
        /// LengthDistribution = 1 means that only end 1 will move (as the fraction of the 
        /// change applied to End2 is 1 minus LengthDistribution). A value of 0.5 (the default) 
        /// will attempt to move both ends of the dimension equally.</para>
        /// <para>If the preferred ratio is not possible (due to obstructions or other 
        /// limitations) then the change in length will be applied wherever possible.</para>
        /// </summary>
        public double LengthDistribution
        {
            get { return _lengthDistribution; }
            set
            {
                if ((value < 0) || (value > 1.0))
                    throw new ArgumentOutOfRangeException("value", "LengthDistribution must be between 0 and 1.0");

                _lengthDistribution = value;
            }
        }

        /// <summary>
        /// Sets a fractional value (between 0 and 1.0), which specifies the preferred 
        /// proportion of length changes that will be sent to the specified end. A value 
        /// of 1.0 will attempt to send the entire length change to the specified end, a 
        /// value of 0.5 would send length changes to each end, while a value of 0 would 
        /// try to move the opposite end of the dimension wherever possible.
        /// </summary>
        /// <param name="dimensionEnd"></param>
        /// <param name="lengthApplication"></param>
        /// <returns></returns>
        public void SetLengthApplication(DimensionEnd dimensionEnd, double lengthApplication)
        {
            switch (dimensionEnd)
            {
                case DimensionEnd.End1:
                    this.LengthDistribution = lengthApplication;
                    return;

                case DimensionEnd.End2:
                    this.LengthDistribution = (1.0 - lengthApplication);
                    return;

                default:
                    throw new ArgumentOutOfRangeException("dimensionEnd", "SetLengthApplication() only accepts End1 or End2");
            }
        }

        /// <summary>
        /// Gets a fractional value (between 0 and 1.0), which specifies the preferred 
        /// proportion of length changes that will be sent to the specified end. A value 
        /// of 1.0 will attempt to send the entire length change to the specified end, a 
        /// value of 0.5 would send length changes to each end, while a value of 0 would 
        /// try to move the opposite end of the dimension wherever possible.
        /// </summary>
        /// <param name="dimensionEnd"></param>
        /// <returns></returns>
        public double GetLengthApplication(DimensionEnd dimensionEnd)
        {
            switch (dimensionEnd)
            {
                case DimensionEnd.End1:
                    return this.LengthDistribution;

                case DimensionEnd.End2:
                    return 1.0 - this.LengthDistribution;

                default:
                    throw new ArgumentOutOfRangeException("dimensionEnd", "GetLengthApplication() only accepts End1 or End2");
            }
        }

        /// <summary>
        /// Returns a reference to the "parent" Grid
        /// </summary>
        public Grid LinkedGrid
        {
            get
            {
                var result = this.Source as Grid;

                if (result == null && this.Source != null)
                    throw new InvalidOperationException(String.Format("Grid Dimension {0} is not correctly initialised. Source property should refer to a Grid", this.Name));

                return result;
            }
        }

        /// <summary>
        /// Gets the associated grid axis
        /// </summary>
        public GridAxis LinkedGridAxis
        {
            get { return this.LinkedGrid.GetGridAxis(this.Axis); }
        }

        /// <summary>
        /// Gets the key used to identify this grid dimension within the appropriate grid 
        /// axis (LinkedGridAxis)
        /// </summary>
        public string AxisKey
        {
            get { return GridAxis.GetDimensionAxisKey(this.End1Gridline, this.End2Gridline); }
        }

        /// <summary>
        /// The difference between End2Gridline and End1Gridline index
        /// </summary>
        public int Gap
        {
            get { return End2Gridline.Index - End1Gridline.Index; }
        }


        public override bool IsDimensionLockedImplicitly
        {
            get
            {
                // Wrapper around grid functionality
                var grid = this.Source as Grid;
                return grid.GetIsDimensionLockedImplicitly(this);
            }
        }

        #endregion



        #region Helper Methods

        public override double GetLengthSigned()
        {
            return End2Gridline.Coordinate - End1Gridline.Coordinate;
        }

        protected override int GetLengthStepForDisplay(double lengthStep)
        {
            throw new NotImplementedException("TO DO !!!!");
        }

        public Gridline GetEndGridline(DimensionEnd end)
        {
            switch (end)
            {
                case DimensionEnd.End1:
                    return this.End1Gridline;
                case DimensionEnd.End2:
                    return this.End2Gridline;
                default:
                    throw new ArgumentException("Invalid value for end. Must be End1 or End2", "end");
            }
        }

        public DimensionEndType GetEndType(DimensionEnd end)
        {
            switch (end)
            {
                case DimensionEnd.End1:
                    return this.End1Type;
                case DimensionEnd.End2:
                    return this.End2Type;
                default:
                    throw new ArgumentException("Invalid value for end. Must be End1 or End2", "end");
            }
        }

        public void SetEndType(DimensionEnd end, DimensionEndType endType)
        {
            switch (end)
            {
                case DimensionEnd.End1:
                    this.End1Type = endType;
                    return;
                case DimensionEnd.End2:
                    this.End2Type = endType;
                    return;
            }

            throw new ArgumentException("Invalid value for end. Must be End1 or End2", "end");
        }

        public bool IsEndMovable(DimensionEnd end)
        {
            return IsEndMovable(this.GetEndType(end), this.GetEndGridline(end));
        }

        private static bool IsEndMovable(DimensionEndType endType, Gridline endGridline)
        {
            if (endType == DimensionEndType.Fixed)
                return false;
            
            if (endGridline.IsLocked)
                return false;
            
            return true;
        }

        public static bool IsDimensionEndValid(DimensionEnd end)
        {
            return ((end == DimensionEnd.End1) || (end == DimensionEnd.End2));
        }
        

        #endregion



        #region Drawing Methods

        protected override Point GetEnd1Point(DrawingController drawingController)
        {
            return this.GetDrawingPoint(_end1Gridline.Coordinate + _end1Offset, this.Axis);
        }

        protected override Point GetEnd2Point(DrawingController drawingController)
        {
            return this.GetDrawingPoint(_end2Gridline.Coordinate + _end2Offset, this.Axis);
        }

        #endregion

    }
}