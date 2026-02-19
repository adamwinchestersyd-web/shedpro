using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;

namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// Describes a single down pipe
    /// </summary>
    public sealed class DownpipeInfo : IMetalPartWithFinish
    {
        public DownpipeInfo(Gutter gutter, GeometryType geometryType)
        {
            this.Gutter = gutter;
            this.GeometryType = geometryType;
        }

        public DownpipeInfo(Gutter gutter, GeometryType geometryType, Flashing profile, MetalFinish finish, ModelPoint origin, double length) 
            : this(gutter, geometryType)
        {
            this.Profile = profile;
            this.Finish = finish;
            this.Origin = origin;

            this.Length = (geometryType == GeometryType.AsConstructed) ? length - Downpipe.DownpipeBottomClearance : length;
        }

        public Gutter Gutter { get; private set; }
        public GeometryType GeometryType { get; private set; }

        public Flashing Profile { get; set; }
        public double Length { get; set; }
        public ModelPoint Origin { get; set; }



        #region Implementation of IMetalPartWithFinish

        public MetalFinish Finish { get; set; }

        public ModelPlane[] GetModelPlanes(Component owner, DrawingLayer layer, DrawingLineStyle outlineStyle = DrawingLineStyle.Outline)
        {
            double length = (this.Profile != null) ? this.Profile.ProfileBreadth : 50.0;
            double width = (this.Profile != null) ? this.Profile.ProfileDepth : 50.0;

            return ModelShapes.BuildBox(
                owner,
                layer,
                this.Origin.MoveAndCopy(-length/2.0, 0.0, -width/2.0),
                this.Origin.MoveAndCopy(length/2.0, -this.Length, width/2.0),
                true,
                MetalFinish.GetDisplayColor(this.Finish),
                outlineStyle
            );

        }

        #endregion
    }
}
