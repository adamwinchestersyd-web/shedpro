using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.ViewModel;

namespace ForeSite.Designer.BuildingModel
{
    public interface IRoofedStructure
    {
        /// <summary>
        /// Returns an array of all roof plane IDs in this structure. A roof plane is 
        /// a rectangular section of angled roof.
        /// </summary>
        ModelAxisDirection[] RoofPlaneIds { get; }

        /// <summary>
        /// Gets the roof bounds as a vertical rectangle, rotated about the eave
        /// </summary>
        /// <param name="roofPlaneId"></param>
        /// <param name="boundsType"></param>
        /// <param name="geometryType"> </param>
        /// <returns></returns>
        RoofPlaneInfo GetRoofPlaneInfo(ModelAxisDirection roofPlaneId, WallBoundsType boundsType, GeometryType geometryType = GeometryType.AsSupplied);

        //IList<LinearRunComponent> GetRoofPurlins(ModelAxisDirection roofPlaneId);

        /// <summary>
        /// Returns information about the gutters along the eave of the specified roof plane.
        /// </summary>
        /// <param name="roofPlaneId"></param>
        /// <param name="geometryType"> </param>
        /// <returns></returns>
        Gutter[] GetGuttersInfo(ModelAxisDirection roofPlaneId, GeometryType geometryType = GeometryType.AsSupplied);
    }

}
