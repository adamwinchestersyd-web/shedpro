using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.ViewModel;

namespace ForeSite.Designer.BuildingModel
{
    public sealed class ClearOpeningArgs : OpeningResizableArgs
    {
        public ClearOpeningArgs(Building building)
            : base(building)
        {
        }


        protected override bool DoGetJambIsRequired(WallEnd end)
        {
            return false;
        }

        protected override double DoGetMaximumHeight()
        {
            if (this.HCoordinate == null)
            {
                return 0.0;
            }

            double end1 = this.HCoordinate.Value - (this.Width / 2.0);
            double end2 = end1 + this.Width;
            var upperEdgeRange = this.OpeningBoundsConstraintWalls.GetYRangeBetween(end1, end2, WallSectionYPosition.Upper);
            return Math.Min(upperEdgeRange.Min, this.OpeningBoundsConstraint.YMax) - this.Y;
        }
        protected override double DoGetMinimumHeight()
        {
            return 100.0;
        }

        protected override double DoGetMaximumWidth()
        {
            return this.OpeningBoundsConstraint.Width;
        }
        protected override double DoGetMinimumWidth()
        {
            return 100.0;
        }


        protected override double DoGetMaximumOpeningDefinitionHeight()
        {
            return this.DoGetMaximumHeight();
        }
        protected override double DoGetMaximumOpeningDefinitionWidth()
        {
            return this.DoGetMaximumWidth();
        }

        protected override double DoGetMinimumOpeningDefinitionHeight()
        {
            return this.DoGetMinimumHeight();
        }
        protected override double DoGetMinimumOpeningDefinitionWidth()
        {
            return this.DoGetMinimumWidth();
        }


        protected override bool DoRefreshHeight()
        {
            switch (this.HeightMode)
            {
                case OpeningSizeMode.ToFit:
                case OpeningSizeMode.BuildingDefault:
                    WallSectionCollection wallBounds = this.OpeningBoundsConstraintWalls;
                    ModelVerticalRect openingBoundsConstraint = this.OpeningBoundsConstraint;

                    // Intersection of wall bounds and opening constraint
                    ModelSpan upperEdgeRange = wallBounds.GetYRangeBetween(this.End1HCoordinate, this.End2HCoordinate, WallSectionYPosition.Upper);

                    this.Height = Math.Min(openingBoundsConstraint.YMax, upperEdgeRange.Min) - this.Y;

                    if (this.HeightMode == OpeningSizeMode.BuildingDefault)
                    {
                        this.Height = Math.Min(this.Height, this.Building.RadDefaultHeight - this.Y);
                    }
                    break;

                case OpeningSizeMode.SpecifiedSize:
                    // Nothing to do
                    break;

            }
               
            // RETURN: Success
            return true;
        }

        protected override bool DoRefreshWidth()
        {
            // STEP 1: Establish width
                switch (this.WidthMode)
                {
                    case OpeningSizeMode.ToFit:
                        var openingBoundsConstraint = this.OpeningBoundsConstraint;
                        this.Width = openingBoundsConstraint.Width;
                        break;

                    case OpeningSizeMode.SpecifiedSize:
                        // Nothing to do
                        break;

                }

            // STEP 2: Establish jamb material
                this.End1JambMaterial = this.Environment.GetEntityAs<ZSectionSteel>(ClearOpening.JambPartId);
                this.End2JambMaterial = this.Environment.GetEntityAs<ZSectionSteel>(ClearOpening.JambPartId);

            // RETURN: SUCCESS
            return true;
        }

    }
}
