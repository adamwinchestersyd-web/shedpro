using System;
using System.Collections.Generic;

using System.Windows;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Dimensioning;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;


namespace ForeSite.Designer.BuildingModel
{
    public interface IWallSupport : ISupport
    {
        //Gridline SupportCenterXGridline { get; }      // Provided by ISupport
        // Gridline SupportCenterZGridline { get; }      // Provided by ISupport


        /// <summary>
        /// Specifies which direction the open face of the support faces.
        /// </summary>
        ModelAxisDirection OpenFaceDirection { get; }

        /// <summary>
        /// Gets (and optionally sets) a distance to offset the support from the Z 
        /// gridline. To determine if this value can be modified check the ZOffsetIsLocked 
        /// property.
        /// </summary>
        double ZOffset { get; set; }

        /// <summary>
        /// Specifies whether the Z offset can be modified.
        /// </summary>
        bool ZOffsetIsLocked { get; }

        /// <summary>
        /// Gets (and optionally sets) a distance to offset the support from the X 
        /// gridline. To determine if this value can be modified check the XOffsetIsLocked 
        /// property.
        /// </summary>
        double XOffset { get; set; }

        /// <summary>
        /// Specifies whether the X offset can be modified.
        /// </summary>
        bool XOffsetIsLocked { get; }

        /// <summary>
        /// Gets or sets a reference to the component that "owns" the support. Components 
        /// should respect support ownership and not attempt to reposition or delete a 
        /// support "owned" by another component.
        /// </summary>
        Component OwnerComponent { get; set; }

        /// <summary>
        /// Gets the Coordinate of this support along the Axis. This is calculated from Gridline
        /// perpendicular to the specified axis, augumented with the offset
        /// </summary>
        /// <param name="axis"></param>
        /// <returns></returns>
        double GetAxisCoordinate(ModelAxis axis);


        /// <summary>
        /// Invalidates the cached collection of intersecting floor sections (causing it to be 
        /// re-calculated the next time it is requested)
        /// </summary>
        bool IntersectingFloorSectionsNeedsRefresh { get; set; }

        /// <summary>
        /// Gets a collection of floor sections that the support intersects with
        /// </summary>
        Dictionary<Guid, FloorSection> IntersectingFloorSections { get; set; }

        /// <summary>
        /// Invalidates the cached bottom floor section reference (causing it to be 
        /// re-calculated the next time it is requested)
        /// </summary>
        bool BottomFloorSectionNeedsRefresh { get; set; }

        /// <summary>
        /// Gets or sets the floor section "under" the support - which can be used 
        /// (in the absense of a specific Bottomheight) to determine the base height 
        /// of the support.
        /// </summary>
        FloorSection BottomFloorSection { get; set; }


        /// <summary>
        /// Gets or sets an absolute bottom (base) height for the support. If this 
        /// property is NULL then the support will be considered to be placed on top 
        /// of the specified floor section
        /// </summary>
        double? BottomHeight { get; set; }

        /// <summary>
        /// Gets the type of metal used for the wall support
        /// </summary>
        LinearMetal WallSupportProfile { get; }

        /// <summary>
        /// Returns a section through the support that will form a gap in any girts 
        /// passing through the support. Returns an EMPTY rect if the support does not cause 
        /// a break in girts passing it (e.g. in an outside aligned wall, or a 
        /// mullion that is aligned to the back of wall girts)
        /// </summary>
        /// <param name="wallSpan"></param>
        /// <param name="boundsType"></param>
        /// <param name="geometryType"></param>
        /// <returns></returns>
        ModelVerticalRect GetWallSupportGirtBreak(WallSpan wallSpan, WallBoundsType boundsType, GeometryType geometryType);
    }


    #region Supporting Types


    /// <summary>
    /// Compares two wall supports by coordinate (on a given axis), and then by ID (to ensure a 
    /// consistent order if two wall supports have the same coordinate)
    /// </summary>
    public class WallSupportAxisComparer : IComparer<IWallSupport>
    {
        public WallSupportAxisComparer(ModelAxis axis)
        {
            this.Axis = axis;
        }


        public int Compare(IWallSupport x, IWallSupport y)
        {
            // STEP 1: Handle null values
                if (x == null && y == null)
                    return 0;
                if (x == null)
                    return -1;  // y is "greater"
                if (y == null)
                    return 1;  // x is "greater"

            // STEP 2: Handle non-renderable values
                if (!x.IsRenderable && !y.IsRenderable)
                    return 0;

                if (!x.IsRenderable)
                    return -1;    // y is "greater"

                if (!y.IsRenderable)
                    return 1;     // x is "greater"

            // STEP 3: Attempt a coordinate based comparison, for renderable components
                int result = (this.Axis == ModelAxis.X)
                           ? x.SupportLeftXCoordinate.CompareToModelDimension(y.SupportLeftXCoordinate)
                           : x.SupportFrontZCoordinate.CompareToModelDimension(y.SupportFrontZCoordinate);

            // STEP 4: In cases where coordinates are equal, try to break the "deadlock" by 
            //         sorting on a fixed attribute that won't change (the ID)
                if (result == 0)
                {
                    result = x.Id.CompareTo(y.Id);
                }

            // RETURN: Result of comparison (either coordinate, or ID)
            return result;
        }

        private ModelAxis _axis;
        public ModelAxis Axis
        {
            get { return _axis; }
            set
            {
                if (value != ModelAxis.X && value != ModelAxis.Z)
                    throw new ArgumentOutOfRangeException("value", "Axis for WallSupportAxisComparer can only be X or Z");

                _axis = value;
            }
        }
    }


    #endregion
}
