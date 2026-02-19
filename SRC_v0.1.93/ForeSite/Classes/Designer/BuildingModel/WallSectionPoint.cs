using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;

namespace ForeSite.Designer.BuildingModel
{
    public struct WallSectionPoint
    {
        public WallSectionPoint(double h, double y, bool isBreak)
            : this()
        {
            this.H = h;
            this.Y = y;

            this.IsBreak = isBreak;
        }

        /// <summary>
        /// Model Axis Coordinate (X or Z)
        /// </summary>
        public double H { get; set; }
        public double Y { get; set; }



        /// <summary>
        /// Wall sheeting profile for the wall section to the "left" of the point
        /// </summary>
        public Entity WallSheetingProfile { get; set; }

        /// <summary>
        /// Wall sheeting finish for the wall section to the "left" of the point
        /// </summary>
        public Entity WallSheetingFinish { get; set; }

        /// <summary>
        /// TRUE if there should be a "break" in resulting model planes at this junction 
        /// of wall sections.
        /// </summary>
        public bool IsBreak { get; set; }


        /// <summary>
        /// Returns a new WallSection point offset by the amount specified, and within the 
        /// specified limits
        /// </summary>
        /// <param name="yOffset"></param>
        /// <param name="hOffset"></param>
        /// <param name="yMin"></param>
        /// <param name="yMax"></param>
        /// <param name="hMin"></param>
        /// <param name="hMax"></param>
        /// <returns></returns>
        public WallSectionPoint MoveBy(double yOffset, double hOffset, double yMin = double.MinValue, double yMax = double.MaxValue, double hMin = double.MinValue, double hMax = double.MaxValue)
        {
            double newY = this.Y + yOffset;
            if (newY < yMin)
                newY = yMin;
            if (newY > yMax)
                newY = yMax;

            double newH = this.H + hOffset;
            if (newH < hMin)
                newH = hMin;
            if (newH > hMax)
                newH = hMax;

            return new WallSectionPoint(newH, newY, this.IsBreak);
        }

        /// <summary>
        /// Returns a ModelPoint based on this WallSectionPoint (with some additional required 
        /// information passed as parameters)
        /// </summary>
        /// <param name="collection"></param>
        /// <returns></returns>
        public ModelPoint ToModelPoint(WallSectionCollection collection)
        {
            if (collection == null)
                throw new ArgumentNullException("collection");

            return this.ToModelPoint(collection.HAxis, collection.PlaneCoordinate);
        }

        /// <summary>
        /// Returns a ModelPoint based on this WallSectionPoint (with some additional required 
        /// information passed as parameters)
        /// </summary>
        /// <param name="hAxis"></param>
        /// <param name="depthCoordinate">A fixed coordinate to use for the axis that is not included 
        /// in the WallSectionPoint. For example, if the H axis was X then the depth would represent 
        /// a Z coordinate.</param>
        /// <returns></returns>
        public ModelPoint ToModelPoint(ModelAxis hAxis, double depthCoordinate)
        {
            switch (hAxis)
            {
                case ModelAxis.X:
                    return new ModelPoint(this.H, this.Y, depthCoordinate);
                case ModelAxis.Z:
                    return new ModelPoint(depthCoordinate, this.Y, this.H);
                default:
                    throw new ArgumentOutOfRangeException("hAxis", "Only X or Z axis is supported");
            }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder("{WallSectionPoint:");
            sb.Append(String.Format(" h{0},y{1} ", this.H, this.Y));
            sb.Append("}");

            return sb.ToString();
        }

    }
}
