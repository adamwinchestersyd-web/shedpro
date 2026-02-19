using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ForeSite.Designer.Drawing
{
    public static class EnumExtensions
    {
        private const string C_ERR_TODRAWINGALIGNMENT_BADDIRECTION = "DrawingAxisDirection must not contain contradictory alignments (e.g. cannot be both top and bottom)";


        public static bool IsValid(this GeometryType geometryType)
        {
            switch (geometryType)
            {
                case GeometryType.AsConstructed:
                case GeometryType.AsSupplied:
                    return true;

                default:
                    return false;
            }
        }

        public static DrawingViewAlignment ToDrawingAlignment(this DrawingAxisDirection direction)
        {
            bool xAlignmentFound = false;
            bool yAlignmentFound = false;

            DrawingViewAlignment result = 0;


            if (direction.HasFlag(DrawingAxisDirection.Top))
            {
                result |= DrawingViewAlignment.Top;
                yAlignmentFound = true;
            }

            if (direction.HasFlag(DrawingAxisDirection.Bottom))
            {
                if (yAlignmentFound)
                    throw new ArgumentException(C_ERR_TODRAWINGALIGNMENT_BADDIRECTION);

                result |= DrawingViewAlignment.Bottom;
                yAlignmentFound = true;
            }


            if (direction.HasFlag(DrawingAxisDirection.Left))
            {
                result |= DrawingViewAlignment.Left;
                xAlignmentFound = true;
            }

            if (direction.HasFlag(DrawingAxisDirection.Right))
            {
                if (xAlignmentFound)
                    throw new ArgumentException(C_ERR_TODRAWINGALIGNMENT_BADDIRECTION);

                result |= DrawingViewAlignment.Right;
                xAlignmentFound = true;
            }
                

            if (!xAlignmentFound)
                result |= DrawingViewAlignment.HorizontalCenter;

            if (!yAlignmentFound)
                result |= DrawingViewAlignment.VerticalCenter;


            return result;
        }


        public static double GetAxisDirection(this DrawingAxisDirection alignment)
        {
            switch (alignment)
            {
                case DrawingAxisDirection.Bottom:
                case DrawingAxisDirection.Right:
                case DrawingAxisDirection.ZOrderUp:
                    return 1.0;

                case DrawingAxisDirection.Top:
                case DrawingAxisDirection.Left:
                case DrawingAxisDirection.ZOrderDown:
                    return -1.0;

                case DrawingAxisDirection.NONE:
                    throw new ArgumentOutOfRangeException("alignment", "Empty DrawingAlignment cannot be converted to an axis direction");

                default:
                    throw new ArgumentOutOfRangeException("alignment", String.Format("Invalid alignment \"{0}\"", alignment));
            }
        }


        public static DrawingAxis GetAxis(this DrawingAxisDirection alignment)
        {
            switch (alignment)
            {
                case DrawingAxisDirection.Bottom:
                case DrawingAxisDirection.Top:
                    return DrawingAxis.Y;

                case DrawingAxisDirection.Left:
                case DrawingAxisDirection.Right:
                    return DrawingAxis.X;

                case DrawingAxisDirection.ZOrderUp:
                case DrawingAxisDirection.ZOrderDown:
                    return DrawingAxis.ZOrder;

                case DrawingAxisDirection.NONE:
                    return DrawingAxis.NONE;

                default:
                    throw new ArgumentOutOfRangeException("alignment", String.Format("Invalid alignment \"{0}\"", alignment));
            }
        }


    }
}
