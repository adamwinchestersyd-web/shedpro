using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ForeSite.Designer.ViewModel
{
    /// <summary>
    /// Represents a 3D box. Useful for describing bounds of three dimensional objects
    /// </summary>
    public struct ModelBox
    {
        private readonly double _rear;
        private readonly double _front;
        private readonly double _top;
        private readonly double _bottom;
        private readonly double _left;
        private readonly double _right;


        public ModelBox(ModelPoint point1, ModelPoint point2) 
            : this()
        {
            this._left = (point1.X < point2.X) ? point1.X : point2.X;
            this._right = (point1.X > point2.X) ? point1.X : point2.X;

            this._rear = (point1.Z < point2.Z) ? point1.Z : point2.Z;
            this._front = (point1.Z > point2.Z) ? point1.Z : point2.Z;

            this._bottom = (point1.Y < point2.Y) ? point1.Y : point2.Y;
            this._top = (point1.Y > point2.Y) ? point1.Y : point2.Y;

        }


        public ModelPoint GetPoint(ModelAxisDirection xDirection, ModelAxisDirection yDirection, ModelAxisDirection zDirection)
        {
            if (xDirection.GetAxis() != ModelAxis.X)
                throw new ArgumentOutOfRangeException("xDirection", "X Direction must be on the X axis");

            if (yDirection.GetAxis() != ModelAxis.Y)
                throw new ArgumentOutOfRangeException("yDirection", "Y Direction must be on the Y axis");

            if (zDirection.GetAxis() != ModelAxis.Z)
                throw new ArgumentOutOfRangeException("zDirection", "Z Direction must be on the Z axis");

            return new ModelPoint(
                    (xDirection == ModelAxisDirection.Left) ? _left : _right,
                    (yDirection == ModelAxisDirection.Bottom) ? _bottom : _top,
                    (zDirection == ModelAxisDirection.Rear) ? _rear : _front
                );
        }


        public double Length { get { return this._right - this._left; } }

        public double Height { get { return this._top - this._bottom; } }

        public double Width { get { return this._front - this._rear; } }


        public double GetCoordinate(ModelAxisDirection direction)
        {
            switch (direction)
            {
                case ModelAxisDirection.Bottom:
                    return this._bottom;

                case ModelAxisDirection.Top:
                    return this._top;

                case ModelAxisDirection.Left:
                    return this._left;
                case ModelAxisDirection.Right:
                    return this._right;
                case ModelAxisDirection.Rear:
                    return this._rear;
                case ModelAxisDirection.Front:
                    return this._front;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }


        /// <summary>
        /// Given a specified point and a specified axis, this method will return the 
        /// direction of the closest edge. For example, if a point is specified and the 
        /// X axis is nominated, this method will return Left or Right depending on 
        /// whether the point is closer to the Left or Right face of the Box.
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="point"></param>
        /// <returns></returns>
        public ModelAxisDirection GetNearestEdge(ModelAxis axis, ModelPoint point)
        {
            switch (axis)
            {
                case ModelAxis.X:
                    return (Math.Abs(point.X - _left) < Math.Abs(point.X - _right))
                               ? ModelAxisDirection.Left
                               : ModelAxisDirection.Right;

                case ModelAxis.Y:
                    return (Math.Abs(point.Y - _bottom) < Math.Abs(point.Y - _top))
                               ? ModelAxisDirection.Bottom
                               : ModelAxisDirection.Top;

                case ModelAxis.Z:
                    return (Math.Abs(point.Z - _rear) < Math.Abs(point.Z - _front))
                               ? ModelAxisDirection.Rear
                               : ModelAxisDirection.Front;

                default:
                    throw new ArgumentOutOfRangeException("axis", "Unsupported Axis Value");
            }
        }
    }
}
