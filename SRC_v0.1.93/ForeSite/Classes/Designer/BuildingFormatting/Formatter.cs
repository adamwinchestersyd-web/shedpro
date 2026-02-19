using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.WindCode;
using Resolv.CMF;

namespace ForeSite.Designer.BuildingFormatting
{
    public abstract class Formatter
    {
        #region Field Declarations

        private CMFSerial _serialLastRefreshed;
        private WindCode.WindCode _windCode;

        #endregion // Field Declarations


        #region Constructors

        protected Formatter(WindCode.WindCode windCode)
        {
            this.WindCode = windCode;
        }

        #endregion // Constructors


        ///// <summary>
        ///// Records the "timestamp" when formatting was last run. This can be compared with 
        ///// the "last modified" "timestamp" on the building model to determine whether 
        ///// re-formatting is required
        ///// </summary>
        //public CMFSerial LastRefreshedSerial
        //{
        //    get { return _serialLastRefreshed; }
        //    protected set
        //    {
        //        _serialLastRefreshed = value;
        //    }
        //}


        public WindCode.WindCode WindCode
        {
            get { return _windCode; }
            protected set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "Validator Wind Code cannot be null");

                if (value.Settings == null)
                    throw new ArgumentException(String.Format("Cannot use specified wind code ({0}) because it does not contain a valid Settings coillection", value.Title), "value");
                
                _windCode = value;
            }
        }

        public WindCodeSettings WindCodeSettings
        {
            get { return this._windCode != null ? this._windCode.Settings : null; }
        }

        public Validator WindCodeValidator
        {
            get { return this._windCode != null ? this._windCode.Validator : null; }
        }


        /// <summary>
        /// Applies properties based on engineering/business rules to the main building
        /// </summary>
        public void Format(Building target)
        {
            this.FormatBuilding(target);
        }


        public abstract void FormatBuilding(Building target);


        /// <summary>
        /// This method equalises the size for all open (non-locked AND non-implicitly locked, ie, effectively open) bays
        /// in the shed. This method should really live in the Formatter once that is in place
        /// </summary>
        /// <param name="building"></param>
        public virtual void EqualizeBays(Building building)
        {
            var dimensions = GetBayDimensions(building);
            building.Grid.GetGridAxis(ModelAxis.X).EqualizeGridDimensions(dimensions, building.BuildingDesignEnvironment);

            //Debug_PrintBaySizes(building);
        }

        //#if DEBUG
        //protected void Debug_PrintBaySizes(Building building)
        //{
        //    var dimensions = GetBayDimensions(building);
        //    int idx = 1;
        //    foreach (var dimension in dimensions)
        //    {
        //        Debug.Print("Bay {0} Dimension Size={1}mm: ({2} - {3})", new object[] { idx, dimension.Length, dimension.End1Gridline.Coordinate, dimension.End2Gridline.Coordinate });
        //        idx++;
        //    }
        //}
        //#endif


        /// <summary>
        /// Returns all bay dimensions in a single array
        /// </summary>
        /// <returns></returns>
        private GridDimension[] GetBayDimensions(Building target)
        {
            var result = new GridDimension[target.Frames.Count - 1];
            //var endOffset = target.FramingProfileBreadth / 2.0;

            for (int idx = 0; idx < target.Frames.Count - 1; idx++)
            {
                //var leftFrame = target.Frames.GetValueAs<PortalFrame>(idx);
                //var rightFrame = target.Frames.GetValueAs<PortalFrame>(idx + 1);

                //result[idx] = target.Grid.GetDimensionInstance(leftFrame.GridlineX, rightFrame.GridlineX, DimensionEndType.Movable, DimensionEndType.Movable, null) as GridDimension;
                //result[idx].SizingMode = DimensionSizingMode.FullyFlexible;
                //result[idx].End1Offset = endOffset;
                //result[idx].End2Offset = -endOffset;

                //// Ensure that length changes favour left end of bay in last bay
                //result[idx].LengthDistribution = rightFrame.IsLastFrame ? 1.0 : 0.0;
                
                //new GridDimension(leftFrame.GridlineX, rightFrame.GridlineX, DimensionEndType.Movable, DimensionEndType.Movable, ModelAxis.X, target.Grid);
                result[idx] = (GridDimension)target.Frames.GetValueAs<PortalFrame>(idx + 1).GetDimensionInstance("BayLeft", null);
            }

            return result;
        }


    }
}
