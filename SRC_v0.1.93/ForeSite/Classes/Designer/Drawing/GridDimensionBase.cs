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
using ForeSite.Presentation.Controls.AssistantOptions;

namespace ForeSite.Designer.Drawing
{   
    public abstract class GridDimensionBase : DimensionBase
    {
        #region Field Declarations

        protected Gridline _end1Gridline;
        protected Gridline _end2Gridline;
        protected DimensionEndType _end1Type;
        protected DimensionEndType _end2Type;
        
        protected List<Gridline> _gridlineStops;

        #endregion



        #region Constructors

        protected GridDimensionBase(ModelAxis direction, Gridline end1Gridline, Gridline end2Gridline, DimensionEndType end1Type, DimensionEndType end2Type, string name)
            : base (direction, name)
        {           
            _end1Gridline = end1Gridline;
            _end2Gridline = end2Gridline;
            End1Type = end1Type; //Note the use of Property here
            End2Type = end2Type;
        }

        #endregion


        #region Properties and helpers

        public DimensionEndType End1Type
        {
            get { return _end1Type; }
            set
            {
                _end1Type = value;
                if (_end1Type == DimensionEndType.Movable)
                {
                    InteractiveRegions |= DimensionRegion.DimensionDragHandleEnd1;
                    DrawingRegions |= DimensionRegion.DimensionDragHandleEnd1;
                } 
                else
                {
                    InteractiveRegions &= (~DimensionRegion.DimensionDragHandleEnd1);
                    DrawingRegions &= (~DimensionRegion.DimensionDragHandleEnd1);
                }
            }
        }

        public DimensionEndType End2Type
        {
            get { return _end2Type; }
            set
            {
                _end2Type = value;
                if (_end2Type == DimensionEndType.Movable)
                {
                    InteractiveRegions |= DimensionRegion.DimensionDragHandleEnd2;
                    DrawingRegions |= DimensionRegion.DimensionDragHandleEnd2;
                }
                else
                {
                    InteractiveRegions &= (~DimensionRegion.DimensionDragHandleEnd2);
                    DrawingRegions &= (~DimensionRegion.DimensionDragHandleEnd2);
                }
            }
        }

        public Gridline End1Gridline
        {
            get { return _end1Gridline; }
            set
            {
                if (_end1Gridline != value)
                {
                    _end1Gridline = value;
                }
            }
        }

        public Gridline End2Gridline
        {
            get { return _end2Gridline; }
            set
            {
                if (_end2Gridline != value)
                {
                    _end2Gridline = value;
                }
            }
        }

        public List<Gridline> GridlineStops
        {
            get { return _gridlineStops; }
            set { _gridlineStops = value; }
        }

        public override double End1Coordinate
        {
            get { return End1Gridline.Coordinate; }
        }

        public override double End2Coordinate
        {
            get { return End2Gridline.Coordinate; }
        }

        public override List<int> LengthStopsDisplayList
        {
            get
            {
                List<int> lengthStopsDisplay = new List<int>();
                foreach (Gridline gridline in _gridlineStops)
                    lengthStopsDisplay.Add(GetLengthStepForDisplay(gridline.Coordinate));

                return lengthStopsDisplay;
            }
        }

        #endregion



        #region User Interface Methods

        /// <summary>
        /// Displays a text entry control for users to resize the dimension
        /// This could be a TextBox or a ComboBox
        /// </summary>
        public override DimensionDrawingControl OpenTextInput()
        {
            if (_gridlineStops != null && _gridlineStops.Count > 0)
                return LaunchTextInput(true);
            else
                return LaunchTextInput(false);
        }

        #endregion

         

    }
}
