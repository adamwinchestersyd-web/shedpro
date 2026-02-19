using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;

namespace ForeSite.Designer.Drawing
{
    /// <summary>
    /// Base class for any type of visual element that forms part of a 2D 
    /// building drawing (plan or orthographic projection).
    /// </summary>
    public abstract class DrawingElement : DrawingVisual
    {
        private DrawingElementState _state;
        private DrawingController _drawingController;

        // Links this drawing element to a component within the building model
        private Component _linkedComponent;

        private DrawingLayer _drawingLayer;

        private bool _isInteractive = true;
        private bool _isLocked;


        /// <summary>
        /// Invalidates any cached position data
        /// </summary>
        public virtual void InvalidatePosition()
        {
            // Default Implementation: Do nothing
        }


        /// <summary>
        /// Gets or sets a value that indicates whether the item is "active", or should be 
        /// locked (and rendered as inactive - i.e. "greyed out")
        /// </summary>
        public virtual bool IsLocked
        {
            get { return _isLocked; }
            set
            {
                if (_isLocked == value) return;

                _isLocked = value;

                if (_isLocked)
                    this.State = DrawingElementState.Inactive;
            }
        }



        /// <summary>
        /// Gets or sets a value that specifies whether the element is interactive (and is thus 
        /// "enabled" for receiving mouse clicks etc - if it is also an IInteractiveElement). 
        /// 
        /// Note that this property works in conjunction with the IsLocked property. A locked 
        /// element will not return TRUE for this property.
        /// </summary>
        public virtual bool IsInteractive
        {
            get { return !_isLocked && _isInteractive; }
            set
            {
                if (_isInteractive == value) return;

                _isInteractive = value;

                if (_drawingController != null)
                    this.Draw(_drawingController);
            }
        }


        public Component LinkedComponent
        {
            get { return _linkedComponent; }
            set
            {
                if (_linkedComponent == value) return;

                var valuePrev = _linkedComponent;

                _linkedComponent = value;

                this.OnLinkedComponentChange(valuePrev, value);
            }
        }


        /// <summary>
        /// Executes on change of linked component
        /// </summary>
        /// <param name="previousLinkedComponent"></param>
        /// <param name="linkedComponent"></param>
        protected virtual void OnLinkedComponentChange(Component previousLinkedComponent, Component linkedComponent)
        {
            // Default Implementation: Do nothing
        }


        public DrawingController DrawingController
        {
            get { return _drawingController; }
            set
            {
                if (_drawingController == value) return;

                var valuePrev = _drawingController;

                _drawingController = value;

                this.OnDrawingControllerChange(valuePrev, value);
            }
        }


        /// <summary>
        /// Executes on change of drawing controller
        /// </summary>
        /// <param name="previousDrawingController"></param>
        /// <param name="drawingController"></param>
        protected virtual void OnDrawingControllerChange(DrawingController previousDrawingController, DrawingController drawingController)
        {
            // Default Implementation: Do nothing
        }


        public DrawingLayer DrawingLayer
        {
            get { return _drawingLayer; }
            set { _drawingLayer = value; }
        }


        public DrawingElementState State
        {
            get { return _state; }
            set
            {
                if (!_isInteractive)
                {
                    value = DrawingElementState.Inactive;
                }

                if (_state == value) return;

                DrawingElementState previousState = _state;
                _state = value;

                bool bCancelRedraw = false;

                this.OnStateChange(previousState, ref bCancelRedraw);

                if (!bCancelRedraw && (_drawingController != null))
                    Draw(_drawingController);
            }
        }

        protected DrawingCanvas GetDrawingCanvas()
        {
            return (_drawingController == null) ? 
                null : 
                _drawingController.DrawingCanvas;
        }


        public abstract void Draw(DrawingController drawingController);


        public void Redraw()
        {
            this.Redraw(this.DrawingController);
        }

        public void Redraw(DrawingController drawingController)
        {
            if (drawingController == null)
                return;

            this.Draw(drawingController);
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


        /// <summary>
        /// Clears all "backpointers" to parent objects
        /// </summary>
        public void Destroy()
        {
            /* D.Scott: This code was interfering with dimension set operations (from DimensionTextbox 
             * controls), where the linked Dimension would no longer have its drawingcontroller or 
             * component references in-tact when the time came to set the dimension length. Clearing 
             * backpointers is probably overkill, so I have commented it out for now.
             */

            /*
            _buildingComponent = null;
            _drawingLayer = null;
            _drawingController = null;
             */
        }


        #region Helper Methods

        protected Point GetDrawingPoint(double coordinate, ModelAxis axis, double complementaryDrawingCoordinate = 0.0)
        {
            var drawingController = this.GetDrawingController("Cannot get drawing coordinate from model coordinate because the dimension does not have a valid Drawing Controller reference");
            return drawingController.ToDrawingPoint(coordinate, axis, complementaryDrawingCoordinate);
        }

        protected double GetDrawingCoordinate(double coordinate, ModelAxis axis)
        {
            var drawingController = this.GetDrawingController("Cannot get drawing coordinate from model coordinate because the dimension does not have a valid Drawing Controller reference");
            return drawingController.ToDrawingCoordinate(coordinate, axis);
        }

        protected double GetDrawingCoordinate(double coordinate, ModelAxis axis, out DrawingAxis drawingAxis, out double drawingAxisCoordinateRelationship)
        {
            var drawingController = this.GetDrawingController("Cannot get drawing coordinate from model coordinate because the dimension does not have a valid Drawing Controller reference");
            drawingController.GetModelAxisMappingInfo(axis, out drawingAxis, out drawingAxisCoordinateRelationship);

            var drawingPoint = drawingController.ToDrawingPoint(new ModelPoint(axis, coordinate));
            switch (drawingAxis)
            {
                case DrawingAxis.X:
                    return drawingPoint.X;
                case DrawingAxis.Y:
                    return drawingPoint.Y;

                default:
                    throw new ArgumentException("Specified Model Axis does not map to a 2d (X or Y) drawing axis.");
            }
        }

        protected DrawingController GetDrawingController(string exceptionTemplate = "This dimension does not have a valid drawing controller reference")
        {
            var result = this.DrawingController;
            if (result == null)
            {
                throw new InvalidOperationException(exceptionTemplate);
            }

            return result;
        }

        #endregion
    }
}
