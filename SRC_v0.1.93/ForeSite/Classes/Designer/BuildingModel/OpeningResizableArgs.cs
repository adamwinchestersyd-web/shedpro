using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel
{
    public abstract class OpeningResizableArgs : OpeningArgs
    {
        private OpeningSizeMode _heightMode;
        private OpeningSizeMode _widthMode;

        #region Constructors

        protected OpeningResizableArgs(Building building) : base(building)
        {
        }

        #endregion // Constructors


        /// <summary>
        /// Desired width of the new opening - for resizable openings.
        /// </summary>
        public OpeningSizeMode WidthMode
        {
            get { return _widthMode; }
            set
            {
                if (_widthMode == value)
                    return;

                _widthMode = value;

                this.InvalidateCachedData();
            }
        }



        /// <summary>
        /// Desired height of the new opening - for resizable openings.
        /// </summary>
        public OpeningSizeMode HeightMode
        {
            get { return _heightMode; }
            set
            {
                if (_heightMode == value)
                    return;

                _heightMode = value;

                this.InvalidateCachedData();
            }
        }


        public override bool IsDynamicHeight
        {
            get { return (this.HeightMode != OpeningSizeMode.SpecifiedSize) && (this.HeightMode != OpeningSizeMode.UNKNOWN); }
        }

        public override bool IsDynamicWidth
        {
            get { return (this.WidthMode != OpeningSizeMode.SpecifiedSize) && (this.WidthMode != OpeningSizeMode.UNKNOWN); }
        }


        

        /// <summary>
        /// Returns the minimum spacing (from the outside of the jamb) to the next anchor 
        /// on the wall (either the neighbouring opening, or the inner anchor)
        /// </summary>
        /// <param name="end"></param>
        /// <returns></returns>
        protected override double DoGetSpacingMin(WallEnd end)
        {
            return OpeningResizable.GetSpacingMin(this, end);
        }

        protected override double DoGetJambHSize(WallEnd end, LinearMetal jambMaterial)
        {
            return OpeningResizable.GetJambHSize(jambMaterial);
        }


        public override void FillOpening(Opening target)
        {
            // STEP 1: Set basic properties
                base.FillOpening(target);

            // STEP 2: Set resizable-specific properties
                var targetNative = Converters.CastTo<OpeningResizable>(target);
                targetNative.Width = this.Width;
                targetNative.WidthMode = this.WidthMode;

                targetNative.Height = this.Height;
                targetNative.HeightMode = this.HeightMode;
        }
    }
}
