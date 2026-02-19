using System;
using Resolv.CMF;
using Resolv.CMF.Entities;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;

namespace ForeSite.Designer.BuildingModel
{
    public interface IDimensionSource
    {
        /// <summary>
        /// Gets the name of the dimension source object
        /// </summary>
        string Name { get; }

        /// <summary>
        /// Gets the namespace, within which the name (of the dimension source 
        /// object) is unique
        /// </summary>
        IEntityNamespace Namespace { get; }


        void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e);
        string[] GetAvailableDimensionNames();
        string[] GetLinkedDimensionIds(string name);

        DimensionBase GetDimensionInstance(string name, DrawingController controller);
        //PropertySetResult SetDimensionLength(string name, double length, Resolv.CMF.PropertySetArgs propertySetArgs);
        PropertySetResult SetDimensionLength(DimensionBase dimension, double length, Resolv.CMF.PropertySetArgs propertySetArgs);
        PropertySetResult SetGrappleEnd(string name, DimensionEnd end, Gridline newGridline, double newCoord, Resolv.CMF.PropertySetArgs propertySetArgs);
        bool IsDimensionLocked(DimensionBase dimension);

        // TODO: Straighten this lot (from Ying) out. Shouldn't require dedicated GridDimension / Grapple methods
        bool IsGridDimensionLocked(string name);
        bool IsGridlineGrappleLocked(string name);
        void SetDimensionLocked(DimensionBase dimension, bool locked, PropertySetArgs propSetArgs);
        void SetGridDimensionLocked(string name, bool locked, PropertySetArgs propSetArgs);
        void SetGrappleLocked(string name, bool locked, PropertySetArgs propSetArgs);
    }
}
