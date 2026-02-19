using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Diagnostics;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;


using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Tools;

using Resolv.CMF;
using Resolv.Extensions.System;


namespace ForeSite.Designer.Drawing
{
    public abstract class ActionPoint : DrawingElement, IInterativeElement
    {
        #region Field Declarations

       // public const double INSERTIONPT_ICON_WIDTH = 10;
       // public const double INSERTIONPT_ICON_HALFWIDTH = INSERTIONPT_ICON_WIDTH / 2.0;
       // public const double INSERTIONPT_ICON_HEIGHT = 10;

        private ModelPoint _pointOrigin;
        protected ModelAxisDirection _orientation;
        //protected Point _pointOrigin2D;
        //protected bool _pointOrigin2DIsCurrent;

        protected Rect _iconRect;
        protected bool _isActive;
        protected double _zoomFactor;

        private double _xOffset;
        private double _yOffset;

        #endregion


        #region Constructors

        protected ActionPoint(ModelPoint pointOrigin, ModelAxisDirection orientation, Component component) 
            : this(component)
        {
            _pointOrigin = pointOrigin;
            _orientation = orientation;
        }

        protected ActionPoint(Component linkedComponent)
        {
            _isActive = true;
            _zoomFactor = 1.0;

            this.LinkedComponent = linkedComponent;
        }

        #endregion // Constructors


        #region Public Properties

        /// <summary>
        /// ModelPoint representing the "fixed" end of the dimension
        /// </summary>
        public virtual ModelPoint PointOrigin
        {
            get { return _pointOrigin; }
            set
            {
                _pointOrigin = value;                  
            }
        }

        public ModelAxisDirection Orientation
        {
            get { return _orientation; }
            set
            {
                _orientation = value;
            }
        }

        //public Point PointOrigin2D
        //{
        //    get { return _pointOrigin2D; }
        //    protected set
        //    {
        //        _pointOrigin2D = value;
        //    }
        //}

        public Point GetPointOrigin2D(DrawingController controller)
        {
            var result = controller.ToDrawingPoint(this.PointOrigin);
            result.X += this.XOffset;
            result.Y += this.YOffset;

            return result;
        }

        public bool IsActive
        {
            get { return _isActive; }
            set
            {
                if (_isActive == value)
                    return;

                _isActive = value;

                this.Redraw();
            }
        }


        /// <summary>
        /// Offset from Model Point "origin" in screen coordinates
        /// </summary>
        public double XOffset
        {
            get { return _xOffset; }
            set
            {
                if (_xOffset.IsEqualToModelDimension(value)) return;

                _xOffset = value;

                this.Redraw();
            }
        }

        /// <summary>
        /// Offset from Model Point "origin" in screen coordinates
        /// </summary>        
        public double YOffset
        {
            get { return _yOffset; }
            set
            {
                if (_yOffset.IsEqualToModelDimension(value)) return;

                _yOffset = value;

                this.Redraw();
            }
        }


        public double ZoomFactor
        {
            get { return _zoomFactor; }
            set
            {
                if (_zoomFactor.IsEqualToModelDimension(value)) return;
                _zoomFactor = value;

                this.Redraw();
            }
        }

        #endregion



        public override void OnStateChange(DrawingElementState previousState, ref bool bCancelRedraw)
        {
            //Not implemented yet!
        }
       

        public bool IsUnderMousePointer(Point mousePosition)
        {
            return _iconRect.Contains(mousePosition);
        }

        #region IInterativeElement Members        

        public virtual Cursor GetCursor(Point mousePosition, Tool tool)
        {
            return Cursors.Hand;
        }

        public virtual void OnMouseDown(MouseButtonEventArgs e, Tool tool, ref bool handled)
        {
            //DO NOTHING
        }

        public virtual void OnMouseMove(MouseEventArgs e, Tool tool, ref bool handled)
        {
            //DO NOTHING
        }
        public virtual void OnMouseUp(MouseButtonEventArgs e, Tool tool, ref bool handled)
        {
            //DO NOTHING
        }

        public virtual void OnMouseLeave(MouseEventArgs e, Tool tool, ref bool handled)
        {
            //DO NOTHING
        }

        public virtual void OnMouseEnter(MouseEventArgs e, Tool tool, ref bool handled)
        {
            //DO NOTHING
        }

        public virtual void OnKeyDown(KeyEventArgs e, Tool tool, ref bool handled)
        {
            //DO NOTHING
        }

        public virtual void OnKeyUp(KeyEventArgs e, Tool tool, ref bool handled)
        {
            //DO NOTHING
        }

        public virtual void OnGotFocus(Tool tool)
        {
            //DO NOTHING
        }

        public virtual void OnLostFocus(Tool tool)
        {
            //DO NOTHING
        }

        #endregion
    }
}
