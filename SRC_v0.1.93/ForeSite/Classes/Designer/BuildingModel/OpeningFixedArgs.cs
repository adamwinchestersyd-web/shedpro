using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Schema.ValueTypes;

namespace ForeSite.Designer.BuildingModel
{
    public abstract class OpeningFixedArgs : OpeningArgs
    {
        #region Constructors

        protected OpeningFixedArgs(Building building) : base(building)
        {
        }

        #endregion // Constructors


        public FixedOpeningSupplierPart FixedOpeningDefinition
        {
            get { return this.OpeningDefinition as FixedOpeningSupplierPart; }
        }


        #region Implementation

        protected override bool DoGetJambIsRequired(WallEnd end)
        {
            return true;
        }


        /// <summary>
        /// Returns the minimum spacing (from the outside of the jamb) to the next anchor 
        /// on the wall (either the neighbouring opening, or the inner anchor)
        /// </summary>
        /// <param name="end"></param>
        /// <returns></returns>
        protected override double DoGetSpacingMin(WallEnd end)
        {
            if (this.GetAdjacentOpening(end) == null)
                return 5.0;

            // 50mm minimum distance between openings (in addition to jamb size)
            return 50.0;
        }

        protected override double DoGetMaximumHeight()
        {
            var def = this.FixedOpeningDefinition;
            return (def != null) ? def.Height : 0.0;
        }
        protected override double DoGetMinimumHeight()
        {
            var def = this.FixedOpeningDefinition;
            return (def != null) ? def.Height : 0.0;
        }

        protected override double DoGetMaximumWidth()
        {
            var def = this.FixedOpeningDefinition;
            return (def != null) ? def.Width : 0.0;
        }
        protected override double DoGetMinimumWidth()
        {
            var def = this.FixedOpeningDefinition;
            return (def != null) ? def.Width : 0.0;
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


        public override bool IsDynamicHeight
        {
            get { return false; }
        }

        public override bool IsDynamicWidth
        {
            get { return false; }
        }

        protected override bool DoRefreshHeight()
        {
            if (this.FixedOpeningDefinition != null)
            {
                this.Height = this.FixedOpeningDefinition.Height;
                return true;
            }

            if (!double.IsNaN(this.Height) && this.Height.IsEqualToModelDimension(0.0))
            {
                return true;
            }

            return false;
        }
        protected override bool DoRefreshWidth()
        {
            if (this.FixedOpeningDefinition != null)
            {
                this.Width = this.FixedOpeningDefinition.Width;
                return true;
            }

            if (!double.IsNaN(this.Width) && this.Width.IsEqualToModelDimension(0.0))
            {
                return true;
            }

            return false;
        }

        #endregion // Implementation
    }
}
