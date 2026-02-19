using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;

namespace ForeSite.Designer.BuildingModel
{
    public interface IBuildingModelRenderable
    {
        /// <summary>
        /// Generate ModelPlane objects, defining the geometry of this component 
        /// in 3D - and append them to the specified collection.
        /// </summary>
        /// <param name="planes"></param>
        /// <param name="drawingController"> </param>
        void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController);


        /// <summary>
        /// Generate ModelPlane objects, defining the symbolic representation of this 
        /// component in plan view. Planes are in 3D space, but Y coordinate is used 
        /// only for stacking order.
        /// </summary>
        /// <param name="planes"></param>
        /// <param name="drawingController"> </param>
        void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController);


        /// <summary>
        /// Gets a value that indicates whether the object is in a renderable state
        /// </summary>
        bool IsRenderable { get; }
    }
}
