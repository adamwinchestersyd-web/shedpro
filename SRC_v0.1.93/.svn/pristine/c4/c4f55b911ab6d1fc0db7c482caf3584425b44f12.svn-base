///////////////////////////////////////////////////////////
//  Enums.cs
//  Enumerations used within the Designer namespace
//  Created on:      24-Mar-2010 4:10:59 PM
//  Original author: Daniel
///////////////////////////////////////////////////////////

using System;
using System.ComponentModel;
using System.Windows.Media.Media3D;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using Resolv.Extensions.System;


namespace ForeSite.Designer
{
    public enum ComponentPositionMode
    {
        UNSPECIFIED = 0,

        [Description("Automatic Position")]
        Automatic = 1,

        [Description("Specified Position")]
        Specified = 2
    }


    /// <summary>
    /// Used with various methods that return geometry for components.
    /// </summary>
    public enum GeometryType
    {
        [Description("(Not Specified)")]
        UNSPECIFIED = 0,
        
        [Description("As Constructed")]
        AsConstructed = 1,

        [Description("As Supplied")]
        AsSupplied = 2
    }

    [Flags]
    public enum ModelAxisDirection : int
    {
        NONE = 0,
        Front = 1,
        Rear = 2,
        Left = 4,
        Right = 8,
        Top = 16,
        Bottom = 32,
        ALL = 63

    }//end ModelAxisDirection

    [Flags]
    public enum ModelAxis : int
    {
        NONE = 0,
        X = 1,
        Y = 2,
        Z = 4

    }//end ModelAxis

    [Flags]
    public enum ScreenAxis : int
    {
        X = 1,
        Y = 2

    }//end ScreenAxis

    public enum ModelAxisIncrement
    {
        UNKNOWN = 0,
        Down = -1,
        Up = 1
    }

    public static class EnumExtensions
    {
        public static string ToDescription(this RoofPlaneId roofPlaneId)
        {
            return roofPlaneId.ToStringDescription(", ");
        }


        /// <summary>
        /// Returns a 3D Vector pointing in the specified direction, which may be a combination of 
        /// directions on different axes. Each flagged direction results in a -1 or 1 value along 
        /// the specified axis. (e.g. Front + Left would return x=-1,y=0,z=1)
        /// </summary>
        /// <param name="direction"></param>
        /// <returns></returns>
        public static Vector3D ToVector3D(this ModelAxisDirection direction)
        {
            double x = 0;
            double y = 0;
            double z = 0;


            if (direction.HasFlag(ModelAxisDirection.Left))
            {
                x = -1;
            }
            else if (direction.HasFlag(ModelAxisDirection.Right))
            {
                x = 1;
            }

            if (direction.HasFlag(ModelAxisDirection.Rear))
            {
                z = -1;
            }
            else if (direction.HasFlag(ModelAxisDirection.Front))
            {
                z = 1;
            }

            if (direction.HasFlag(ModelAxisDirection.Bottom))
            {
                y = -1;
            }
            else if (direction.HasFlag(ModelAxisDirection.Top))
            {
                y = 1;
            }

            return new Vector3D(x, y, z);
        }


        /// <summary>
        /// Converts a wall end enum to a dimension end enum in a type safe manner. Both 
        /// enums represent the same information (end1 = lower end, end 2 = upper end). 
        /// For dimensions, the ends may sometimes be reversed (in signed dimensions)
        /// </summary>
        /// <param name="wallEnd"></param>
        /// <returns></returns>
        public static DimensionEnd ToDimensionEnd(this WallEnd wallEnd)
        {
            switch (wallEnd)
            {
                case WallEnd.End1:
                    return DimensionEnd.End1;
                case WallEnd.End2:
                    return DimensionEnd.End2;
                default:
                    return DimensionEnd.NONE;
            }
        }


        /// <summary>
        /// Converts a wall end enum to a model axis increment, suitable for use with 
        /// the X or Z axis that an opening or wall is positioned along.
        /// </summary>
        /// <param name="wallEnd"></param>
        /// <returns></returns>
        public static ModelAxisIncrement ToAxisIncrement(this WallEnd wallEnd)
        {
            switch (wallEnd)
            {
                case WallEnd.End1:
                    return ModelAxisIncrement.Down;
                case WallEnd.End2:
                    return ModelAxisIncrement.Up;
                default:
                    return ModelAxisIncrement.UNKNOWN;
            }
        }


        /// <summary>
        /// Returns TRUE if the specified wall end is a valid, single end (not a 
        /// bitmask combination of two ends, and not empty)
        /// </summary>
        /// <param name="wallEnd"></param>
        /// <returns></returns>
        public static bool IsValidSingleEnd(this WallEnd wallEnd)
        {
            switch (wallEnd)
            {
                case WallEnd.End1:
                case WallEnd.End2:
                    return true;

                default:
                    return false;
            }
        }


        /// <summary>
        /// Returns TRUE if the axis value refers to a single axis (and is not a 
        /// bitflag combination referring to multiple axes, or an UNSPECIFIED value).
        /// </summary>
        /// <param name="axis"></param>
        /// <returns></returns>
        public static bool IsSingleAxis(this ModelAxis axis)
        {
            switch (axis)
            {
                case ModelAxis.X:
                case ModelAxis.Z:
                case ModelAxis.Y:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Returns TRUE if the axis value refers to a single axis on the horizontal 
        /// plane (i.e. X or Z) and is not a bitflag combination referring to 
        /// multiple axes, or an UNSPECIFIED value.
        /// </summary>
        /// <param name="axis"></param>
        /// <returns></returns>
        public static bool IsSingleHorizontalAxis(this ModelAxis axis)
        {
            switch (axis)
            {
                case ModelAxis.X:
                case ModelAxis.Z:
                    return true;
                default:
                    return false;
            }
        }


        /// <summary>
        /// Returns the model axis direction represented by the specified increment along the 
        /// specified axis. The axis must be a single axis only (it cannot be a bitmask 
        /// combination of axes)
        /// </summary>
        /// <param name="sourceAxis"></param>
        /// <param name="increment"></param>
        /// <returns></returns>
        public static ModelAxisDirection GetDirection(this ModelAxis sourceAxis, ModelAxisIncrement increment)
        {
            if (!sourceAxis.IsSingleAxis())
                throw new ArgumentException("Cannot call GetDirection on a combination of Model Axes. The ModelAxis reference must represent a single axis only");

            switch (increment)
            {
                case ModelAxisIncrement.Down:
                    return sourceAxis.GetDirections(includeNegativeDirections: true, includePositiveDirections: false);
                case ModelAxisIncrement.Up:
                    return sourceAxis.GetDirections(includeNegativeDirections: false, includePositiveDirections: true);
                default:
                    throw new ArgumentOutOfRangeException("increment");
            }
        }

        /// <summary>
        /// Returns related model axis directions from the specified axis, or axes.
        /// </summary>
        /// <param name="sourceAxes">A value containing zero or more axis flags</param>
        /// <param name="includeNegativeDirections">Set to TRUE to include negative directions (e.g. down, left, rear) where coordinates decrease in the specified direction.</param>
        /// <param name="includePositiveDirections">Set to TRUE to include positive directions (e.g. up, right, front) where coordinates increase in the specified direction.</param>
        /// <returns></returns>
        public static ModelAxisDirection GetDirections(this ModelAxis sourceAxes, bool includeNegativeDirections = true, bool includePositiveDirections = true)
        {
            ModelAxisDirection result = ModelAxisDirection.NONE;

            if (sourceAxes.HasFlag(ModelAxis.X))
            {
                if (includeNegativeDirections) result |= ModelAxisDirection.Left;
                if (includePositiveDirections) result |= ModelAxisDirection.Right;
            }

            if (sourceAxes.HasFlag(ModelAxis.Z))
            {
                if (includeNegativeDirections) result |= ModelAxisDirection.Rear;
                if (includePositiveDirections) result |= ModelAxisDirection.Front;
            }

            if (sourceAxes.HasFlag(ModelAxis.Y))
            {
                if (includeNegativeDirections) result |= ModelAxisDirection.Bottom;
                if (includePositiveDirections) result |= ModelAxisDirection.Top;
            }

            return result;
        }

        /// <summary>
        /// Returns the complementary axis to the source axis (if it is one of the horizontal axes 
        /// X or Z). Other axis will result in a return value of NONE.
        /// </summary>
        /// <param name="sourceAxis"></param>
        /// <returns></returns>
        public static ModelAxis ToComplementaryHorizontalAxis(this ModelAxis sourceAxis)
        {
            switch (sourceAxis)
            {
                case ModelAxis.X:
                    return ModelAxis.Z;

                case ModelAxis.Z:
                    return ModelAxis.X;

                default:
                    return ModelAxis.NONE;
            }
        }

        /// <summary>
        /// Determines the angle (on a horizontal plane / around the Y axis) between two axes. Returns 0 
        /// if the angle cannot be calculate (because one of the axes is NONE, or is the Y axis)
        /// </summary>
        /// <param name="sourceAxis"></param>
        /// <param name="targetAxis"></param>
        /// <returns></returns>
        public static int GetHorizontalAngleTo(this ModelAxis sourceAxis, ModelAxis targetAxis)
        {
            if (
                (sourceAxis == ModelAxis.X && targetAxis == ModelAxis.Z) ||
                (sourceAxis == ModelAxis.Z && targetAxis == ModelAxis.X)
               )
                return 90;

            // Source Axis is either equal to the target axis - or one of the axes is 
            // the Y axis, which we cannot determine a horizontal direction for.
            return 0;
        }


        /// <summary>
        /// Determines which axis/axes the specified direction(s) relate to. For example, a 
        /// direction of Front would return Z axis (front and rear are the two directions 
        /// possible on the Z axis). If the input direction refers to multiple axes 
        /// (e.g. Front+Right), then multiple axes will be returned (e.g. Z+X).
        /// </summary>
        /// <param name="sourceDirection"></param>
        /// <returns></returns>
        public static ModelAxis GetAxis(this ModelAxisDirection sourceDirection)
        {
            ModelAxis result = ModelAxis.NONE;

            if ((sourceDirection & (ModelAxisDirection.Left | ModelAxisDirection.Right)) != 0)
                result |= ModelAxis.X;

            if ((sourceDirection & (ModelAxisDirection.Front | ModelAxisDirection.Rear)) != 0)
                result |= ModelAxis.Z;

            if ((sourceDirection & (ModelAxisDirection.Top | ModelAxisDirection.Bottom)) != 0)
                result |= ModelAxis.Y;

            return result;
        }


        public static ModelAxisIncrement GetAxisIncrement(this ModelAxisDirection sourceDirection)
        {
            switch (sourceDirection)
            {
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Bottom:
                    return ModelAxisIncrement.Down;

                case ModelAxisDirection.Right:
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Top:
                    return ModelAxisIncrement.Up;

                default:
                    return ModelAxisIncrement.UNKNOWN;
            }
        }


        public static ModelAxisIncrement ToInverse(this ModelAxisIncrement increment, bool raiseExceptionOnInvalidIncrement = false)
        {
            switch (increment)
            {
                case ModelAxisIncrement.Up:
                    return ModelAxisIncrement.Down;

                case ModelAxisIncrement.Down:
                    return ModelAxisIncrement.Up;

                default:
                    if (raiseExceptionOnInvalidIncrement)
                    {
                        throw new ArgumentOutOfRangeException("increment", String.Format("{0} is not a valid axis increment", increment));
                    }
                    return ModelAxisIncrement.UNKNOWN;
            }
        }

        /// <summary>
        /// Returns the angle (in a clockwise direction) between this direction and the specified target direction
        /// </summary>
        /// <param name="sourceDirection"></param>
        /// <param name="direction"></param>
        /// <returns>-1 if the horizontal angle cannot be calculated (because one or both directions are unknown or on the Y axis)</returns>
        public static int GetHorizontalClockwiseAngleTo(this ModelAxisDirection sourceDirection, ModelAxisDirection direction)
        {
            // STEP 1: RETURN "UNKNOWN" if either of the directions does not contain 
            //         a single horizontal direction (cannot get horizontal angles
            //         to combinations of directions, vertical directions, or "empty" 
            //         directions).
                if (!sourceDirection.IsSingleHorizontalDirection() || !direction.IsSingleHorizontalDirection())
                    return -1;

            // STEP 2: RETURN 0 if source direction is target direction 
                if (sourceDirection == direction)
                    return 0;

            // STEP 3: RETURN 180 if axes of both directions are the same (180 is the only 
            //         option left since directions are different, but on the same axis)
                var thisAxis = sourceDirection.GetAxis();
                var targetAxis = direction.GetAxis();

                if (thisAxis == targetAxis)
                    return 180;     // Source and target directions on the same axis, but not the same direction. Must be opposite directions on the same axis

            // STEP 4: Angle is NOT 0 or 180, therefore 90 and 270 are the only remaining 
            //         options. Determine relationship between directions based on axis 
            //         "direction" (up or down)
            //
            //         Z and X axes are arranged as follows:
            //
            //                 ^ down
            //          down   |
            //          <------+------->
            //                 |      up
            //                 v up
            //
                if (thisAxis == ModelAxis.X)
                {
                    // OPTOIN 4a: If the source direction is left or right, then increment 
                    //            of direction at 90 degrees will be up/down to match X axis 
                    //            up/down (left/right)
                    return sourceDirection.GetAxisIncrement() == direction.GetAxisIncrement() ? 90 : 270;       
                }
                else
                {
                    // OPTION 4b: If the source direction is front or rear, then increment 
                    //            of direction at 90 degrees will be up/down to oppose Z 
                    //            axis up/down (rear/front)                
                    return sourceDirection.GetAxisIncrement() == direction.GetAxisIncrement() ? 270 : 90;       
                }
        }


        /// <summary>
        /// Returns TRUE if the direction represents a single direction only (not a combination 
        /// of component directions such as Rear+Right)
        /// </summary>
        /// <param name="sourceDirection"></param>
        /// <returns></returns>
        public static bool IsSingleDirection(this ModelAxisDirection sourceDirection)
        {
            switch (sourceDirection)
            {
                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                case ModelAxisDirection.Bottom:
                case ModelAxisDirection.Top:
                    return true;
            }

            return false;
        }

        /// <summary>
        /// Returns TRUE if the direction represents a single direction on the horizontal 
        /// plane (not a combination of component directions such as Rear+Right, or a 
        /// vertical direction such as Top or Bottom).
        /// </summary>
        /// <param name="sourceDirection"></param>
        /// <returns></returns>
        public static bool IsSingleHorizontalDirection(this ModelAxisDirection sourceDirection)
        {
            switch (sourceDirection)
            {
                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    return true;
            }

            return false;
        }


        /// <summary>
        /// Given a source ModelAxisDirection, work out the direction, clockwise from
        /// the source, at either 90, 180 or 270 degrees angle
        /// </summary>
        /// <param name="sourceDirection"></param>
        /// <param name="angle"></param>
        /// <returns></returns>
        public static ModelAxisDirection AtHorizontalAngle(this ModelAxisDirection sourceDirection, int angle)
        {
            if(angle == 0)
                return sourceDirection;

            if (sourceDirection == ModelAxisDirection.NONE)
                return sourceDirection;

            switch (sourceDirection)
            {
                case ModelAxisDirection.Rear:
                    switch (angle)
                    {
                        case 90:
                            return ModelAxisDirection.Right;

                        case 180:
                            return ModelAxisDirection.Front;

                        case 270:
                            return ModelAxisDirection.Left;
                    }
                    break;

                case ModelAxisDirection.Right:
                    switch (angle)
                    {
                        case 90:
                            return ModelAxisDirection.Front;

                        case 180:
                            return ModelAxisDirection.Left;

                        case 270:
                            return ModelAxisDirection.Rear;
                    }
                    break;

                case ModelAxisDirection.Front:
                    switch (angle)
                    {
                        case 90:
                            return ModelAxisDirection.Left;

                        case 180:
                            return ModelAxisDirection.Rear;

                        case 270:
                            return ModelAxisDirection.Right;
                    }
                    break;

                case ModelAxisDirection.Left:
                    switch (angle)
                    {
                        case 90:
                            return ModelAxisDirection.Rear;

                        case 180:
                            return ModelAxisDirection.Right;

                        case 270:
                            return ModelAxisDirection.Front;
                    }
                    break;
                    
                default:
                    throw new ArgumentOutOfRangeException("sourceDirection", "Invalid sourceDirection, acceptable values are Front, Rear, Left, Right");
            }

            throw new ArgumentOutOfRangeException("angle", "Invalid angle, acceptable values are 0, 90, 180 amd 270");
        }



        /// <summary>
        /// Returns the inverse direction to the one specified
        /// </summary>
        /// <param name="sourceDirection"></param>
        /// <returns></returns>
        public static ModelAxisDirection ToInverse(this ModelAxisDirection sourceDirection)
        {
            switch (sourceDirection)
            {
                case ModelAxisDirection.Top:
                    return ModelAxisDirection.Bottom;

                case ModelAxisDirection.Bottom:
                    return ModelAxisDirection.Top;

                case ModelAxisDirection.Left:
                    return ModelAxisDirection.Right;

                case ModelAxisDirection.Right:
                    return ModelAxisDirection.Left;

                case ModelAxisDirection.Rear:
                    return ModelAxisDirection.Front;

                case ModelAxisDirection.Front:
                    return ModelAxisDirection.Rear;

                default:
                    throw new ArgumentOutOfRangeException("sourceDirection", "sourceDirection must refer to a single valid direction only");
            }
        }


        /// <summary>
        /// Determines which axis/axes the specified drawing alignment direction(s) relate to. For example, a 
        /// direction of Left would return X axis (left and right are the two possible directions along the X axis). 
        /// If the input direction refers to multiple axes (e.g. Left + Up), then multiple axes will be returned 
        /// (e.g. X+Y).
        /// </summary>
        /// <param name="sourceDirection"></param>
        /// <returns></returns>
        public static DrawingAxis GetDrawingAxis(this DrawingAxisDirection sourceDirection)
        {
            DrawingAxis result = DrawingAxis.NONE;

            if ((sourceDirection & (DrawingAxisDirection.Left | DrawingAxisDirection.Right)) != 0)
                result |= DrawingAxis.X;

            if ((sourceDirection & (DrawingAxisDirection.ZOrderUp | DrawingAxisDirection.ZOrderDown)) != 0)
                result |= DrawingAxis.ZOrder;

            if ((sourceDirection & (DrawingAxisDirection.Top | DrawingAxisDirection.Bottom)) != 0)
                result |= DrawingAxis.Y;

            return result;
        }

        /// <summary>
        /// Returns TRUE if the specified DrawingAlignment value represents a single 
        /// direction (and not a bitmask of multiple directions, and not a NONE direction)
        /// </summary>
        /// <param name="direction"></param>
        /// <returns></returns>
        public static bool IsSingleDirection(this DrawingAxisDirection direction)
        {
            switch (direction)
            {
                case DrawingAxisDirection.Left:
                case DrawingAxisDirection.Right:
                case DrawingAxisDirection.Top:
                case DrawingAxisDirection.Bottom:
                    return true;

                default:
                    return false;
            }
        }


    }

}//end namespace ViewModel