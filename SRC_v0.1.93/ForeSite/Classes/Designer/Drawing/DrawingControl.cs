using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Input;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;

namespace ForeSite.Designer.Drawing
{

    /// <summary>
    /// UIElement
    /// </summary>
    public abstract class DrawingControl : Control
    {
        protected double _left;
        protected double _top;


        protected DrawingElementState _state;
        protected DrawingController _drawingController;
        protected Component _component;



        public Component BuildingComponent
        {
            get { return _component; }
            set { _component = value; }
        }


        public DrawingController DrawingController
        {
            get { return _drawingController; }
            set
            {
                _drawingController = value;
            }
        }


        public DrawingElementState State
        {
            get { return _state; }
            set
            {
                if (_state != value)
                {
                    DrawingElementState previousState = _state;
                    _state = value;

                    bool bCancelRedraw = false;
                    OnStateChange(previousState, ref bCancelRedraw);

                    if (!bCancelRedraw)
                        InvalidateVisual();
                }
            }
        }

        public double Left
        {
            get { return _left; }
            set { _left = value; }
        }

        public double Top
        {
            get { return _top; }
            set { _top = value; }
        }

        /// <summary>
        /// Allows derived classes to perform some actions on state change
        /// </summary>
        /// <param name="previousState">Specifies the previous value for State - immediately before the change to the current value</param>
        /// <param name="bCancelRedraw">Set to TRUE to avoid re-drawing the element</param>
        public virtual void OnStateChange(DrawingElementState previousState, ref bool bCancelRedraw)
        {
            // Do Nothing
        }


        public void Destroy()
        {
            _drawingController = null;
        }



        /*
        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);
        }*/


    }
}
