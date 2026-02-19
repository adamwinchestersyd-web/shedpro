using System;
using System.Collections.ObjectModel;
using ForeSite.Designer.Drawing;

namespace ForeSite.Designer.Dimensioning
{
    #region Supporting Types

    public class DimensionerCollection : Collection<Dimensioner>
    {
    }

    public enum DimensionBuildPass
    {
        Building = 1,
        Built = 2
    }

    #endregion


    /// <summary>
    /// Contains information about the current drawing's dimensions
    /// </summary>
    public class DimensionBuildEventArgs : EventArgs
    {

        public DimensionBuildEventArgs(AnnotationCollection dimensionSet, DrawingController drawingController)
        {
            this.Dimensioners = new DimensionerCollection();
            this.DrawingController = drawingController;
            this.DimensionSet = dimensionSet;
            this.Pass = DimensionBuildPass.Building;
        }


        public AnnotationCollection DimensionSet { get; set; }

        public DrawingController DrawingController { get; set; }

        public DimensionerCollection Dimensioners { get; private set; }

        public DimensionBuildPass Pass { get; set; }
    }
}