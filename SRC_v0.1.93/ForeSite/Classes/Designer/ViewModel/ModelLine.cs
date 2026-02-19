using System;
using System.Collections.Generic;
using System.Text;

using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingModel;

using System.Windows.Media;


namespace ForeSite.Designer.ViewModel
{
    public class ModelLine
    {
        private ModelPoint[] _points;
        private DrawingLineStyle _lineStyle;

        internal ModelLine(ModelPoint[] Points, DrawingLineStyle LineStyle, bool ClosePath)
        {
            if (ClosePath)
            {
                // Path is intended to be closed, so we will copy the first point and append 
                // it to the Points array (forming a closed loop).
                _points = new ModelPoint[Points.Length + 1];
                Points.CopyTo(_points, 0);

                _points[_points.GetUpperBound(0)] = _points[0];
            }
            else
            {
                _points = (ModelPoint[])Points.Clone();
            }


            _lineStyle = LineStyle;
        }

        public DrawingLineStyle LineStyle
        {
            get { return _lineStyle; }
            set { _lineStyle = value; }
        }

        public ModelPoint GetPoint(int Index)
        {
            return _points[Index];
        }

        public int GetPointCount()
        { 
            return _points.GetLength(0);
        }


        public void Move(double xOffset, double yOffset, double zOffset)
        {
            // STEP 1: ABORT if we cannot proceed
                if (_points == null) return;
            
            // STEP 2: Rotate points
                for (int i = 0; i < _points.Length; i++)
                {
                    _points[i].Move(xOffset, yOffset, zOffset);
                }
        }


        public void Rotate(ModelPoint rotationCenter, double zDegrees, double yDegrees, double xDegrees)
        {
            // STEP 1: ABORT if we cannot proceed
                if (_points == null) return;
            
            // STEP 2: Rotate points
                for (int i = 0; i < _points.Length; i++)
                {
                    _points[i].Rotate(rotationCenter, zDegrees, yDegrees, xDegrees);
                }
        }
    }
}
