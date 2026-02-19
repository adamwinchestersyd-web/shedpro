using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// Specifies the type of bounds
    /// </summary>
    public class ComponentBoundsType
    {
        public static readonly int OverallBoundsId = 1;

        public static readonly int FramingBoundsId = 2;


        public static readonly ComponentBoundsType OverallBounds = new ComponentBoundsType(OverallBoundsId, "Overall Bounds");

        /// <summary>
        /// Returns framing bounds. This means different things for different components:
        /// * For Portal Frames and Awning Frames: Gets bounds of rafters (as upright supports are separate child components)
        /// </summary>
        public static readonly ComponentBoundsType FramingBounds = new ComponentBoundsType(FramingBoundsId, "Framing Bounds");


        public static bool ValidateBoundsTypeArgument(ref ComponentBoundsType boundsType, bool raiseExceptionOnInvalidValue = true, bool initialiseNullToDefault = true)
        {
            bool result = true;
            if (boundsType == null && initialiseNullToDefault)
                boundsType = OverallBounds;

            if (boundsType == null)
            {
                result = false;
                if (raiseExceptionOnInvalidValue)
                    throw new ArgumentNullException("boundsType", "Component Bounds Type must be specified");
            }

            return result;
        }



        public ComponentBoundsType(int id, string label)
        {
            this.Id = id;
            this.Label = label;
        }


        public int Id { get; private set; }
        public string Label { get; private set; }

    }
}
