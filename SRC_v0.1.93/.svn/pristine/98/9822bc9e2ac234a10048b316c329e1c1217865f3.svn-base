using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Input;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Media;

using ForeSite.Designer.BuildingModel;

using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace ForeSite.Designer.Drawing
{
    public class DrawingCanvasHitTestHelper
    {
        private DrawingCanvas _canvas;
        private DrawingElement _hitTestResultElement;
        private List<DrawingElement> _hitTestResultElements;    // For multiple hittest

        #region Constructor

        public DrawingCanvasHitTestHelper(DrawingCanvas canvas)
        {
            _canvas = canvas;
        }

        #endregion


        /// <summary>
        /// Attempts to get the DrawingElement under the specified point. Returns NULL if 
        /// either: there is nothing under the specified point -or- the visual under the 
        /// specified point is not a DrawingElement.
        /// </summary>
        /// <param name="point"></param>
        /// <param name="_canvas"></param>
        /// <returns>
        /// A reference to the topmost DrawingElement under the specified point. NULL 
        /// if there is nothing under the point, or the object at that location is not 
        /// a DrawingElement
        /// </returns>
        public DrawingElement GetDrawingElementTopHit(Point point)
        {
            _hitTestResultElement = null;
            DrawingElement result = null;

            //return VisualTreeHelper.HitTest(_canvas, point).VisualHit as DrawingElement;
            VisualTreeHelper.HitTest(
                _canvas,
                null,
                new HitTestResultCallback(HitTestPointCallback),
                new PointHitTestParameters(point)
            );

            result = _hitTestResultElement;
            _hitTestResultElement = null;

            return result;
        }

        public Component GetComponentTopHit(Point point)
        {
            DrawingElement el = GetDrawingElementTopHit(point);

            if (el == null)
                return null;
            else
                return el.LinkedComponent;
        }


        public List<DrawingElement> GetDrawingElementHitsInRectangle(Rect selection)
        {
            // Initialise Variables
            RectangleGeometry rect = new RectangleGeometry(selection);
            _hitTestResultElements = new List<DrawingElement>();

            VisualTreeHelper.HitTest(
                _canvas,
                null,
                new HitTestResultCallback(HitTestRectangleCallback),
                new GeometryHitTestParameters(rect)
                );

            List<DrawingElement> result = _hitTestResultElements;
            _hitTestResultElements = null;

            return result;

        }

        public List<Entity> GetComponentHitsInRectangle(Rect selection)
        {
            List<DrawingElement> elements = GetDrawingElementHitsInRectangle(selection);

            List<Entity> result = new List<Entity>(elements.Count);

            foreach (DrawingElement el in elements)
            {
                Component cpo = el.LinkedComponent;
                if ((cpo != null) && (!result.Contains(cpo)))
                {
                    result.Add(cpo);
                }
            }

            return result;
        }

        private HitTestResultBehavior HitTestPointCallback(HitTestResult result)
        {
            DrawingElement el = result.VisualHit as DrawingElement;

            if ((el != null) && (el.Parent is DrawingCanvas))
            {
                DrawingCanvas _canvas = (DrawingCanvas)el.Parent;
                if (_canvas.Controller != null)
                {
                    if (el.DrawingLayer == _canvas.Controller.DrawingLayers.CurrentLayer)
                    {
                        _hitTestResultElement = el;         // TODO: Consider the implications of using a shared variable with multiple threads. Hopefully only one hitttest should be going on at once?

                        // No further hit testing required. We have found an item
                        return HitTestResultBehavior.Stop;
                    }
                }
            }

            return HitTestResultBehavior.Continue;
        }

        /// <summary>
        /// Hit Testing Callback for multiple selection behaviour.
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        private HitTestResultBehavior HitTestRectangleCallback(HitTestResult result)
        {
            bool bContinue = true;

            if (!(result is GeometryHitTestResult))
                bContinue = false;

            //if (((GeometryHitTestResult)result).IntersectionDetail != IntersectionDetail.FullyInside)
            //    bContinue = false;

            if (bContinue)
            {
                DrawingElement el = result.VisualHit as DrawingElement;
                if ((el != null) && (el.Parent is DrawingCanvas))
                {
                    DrawingCanvas _canvas = (DrawingCanvas)el.Parent;
                    if (_canvas.Controller != null)
                    {
                        if (el.DrawingLayer == _canvas.Controller.DrawingLayers.CurrentLayer)
                        {
                            _hitTestResultElements.Add(el);
                        }
                    }
                }
            }

            return HitTestResultBehavior.Continue;
        }
    }
}
