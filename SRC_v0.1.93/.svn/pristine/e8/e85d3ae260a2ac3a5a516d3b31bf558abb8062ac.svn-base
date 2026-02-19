using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.ViewModel;

namespace ForeSite.Designer.BuildingModel
{
    public sealed class RoofPlaneInfo : IMetalPartWithFinish
    {
        public RoofPlaneInfo(ModelPoint eavePoint1, ModelPoint eavePoint2, ModelPoint apexPoint1, SheetMetal sheetingProfile = null, MetalFinish sheetingFinish = null)
        {
            this.EavePoint1 = eavePoint1;
            this.EavePoint2 = eavePoint2;
            this.ApexPoint1 = apexPoint1;

            this.SheetingProfile = sheetingProfile;
            this.SheetingFinish = sheetingFinish;


            // STEP 2: Determine eave orientation
                if (this.EavePoint1.X.IsEqualToModelDimension(this.EavePoint2.X))
                {
                    if (this.ApexPoint1.X.IsEqualToModelDimension(this.EavePoint1.X))
                        throw new ArgumentException("Invalid roof plane. Apex is on top of eave");

                    this.EaveAxis = ModelAxis.Z;
                    this.SideAxis = ModelAxis.X;


                    this.ApexPoint2 = new ModelPoint(this.ApexPoint1.X, this.ApexPoint1.Y, this.EavePoint2.Z);

                    this.EaveDirection = (this.ApexPoint1.X > this.EavePoint1.X) ? ModelAxisDirection.Left : ModelAxisDirection.Right;
                    this.Pitch = Math.Atan2(this.ApexPoint1.Y - this.EavePoint1.Y, Math.Abs(this.ApexPoint1.X - this.EavePoint1.X));
                }
                else if (this.EavePoint1.Z.IsEqualToModelDimension(this.EavePoint2.Z))
                {
                    if (this.ApexPoint1.Z.IsEqualToModelDimension(this.EavePoint1.Z))
                        throw new ArgumentException("Invalid roof plane. Apex is on top of eave");

                    this.EaveAxis = ModelAxis.X;
                    this.SideAxis = ModelAxis.Z;
                    this.ApexPoint2 = new ModelPoint(this.EavePoint2.X, this.ApexPoint1.Y, this.ApexPoint1.Z);

                    this.EaveDirection = (this.ApexPoint1.Z > this.EavePoint1.Z) ? ModelAxisDirection.Rear : ModelAxisDirection.Front;
                    this.Pitch = Math.Atan2(this.ApexPoint1.Y - this.EavePoint1.Y, Math.Abs(this.ApexPoint1.Z - this.EavePoint1.Z));
                }
                else
                {
                    throw new ArgumentException("Eave points are not in line along the X or Z axis. This system does not support roof planes rotated at arbitrary angles to the axes.");
                }


        }

        public ModelPoint EavePoint1 { get; set; }
        public ModelPoint EavePoint2 { get; set; }

        public ModelPoint ApexPoint1 { get; set; }
        public ModelPoint ApexPoint2 { get; set; }

        public ModelAxisDirection EaveDirection { get; set; }
        public ModelAxis EaveAxis { get; private set;}
        public ModelAxis SideAxis { get; private set; }

        public double Pitch { get; private set; }


        public SheetMetal SheetingProfile { get; set; }

        public MetalFinish SheetingFinish { get; set; }


        public double SheetingLength
        {
            get
            {
                switch (this.EaveDirection.GetAxis())
                {
                    case ModelAxis.X:
                        return Math.Sqrt(Math.Pow(this.EavePoint1.X - this.ApexPoint1.X, 2) + Math.Pow(this.EavePoint1.Y - this.ApexPoint1.Y, 2));

                    case ModelAxis.Z:
                        return Math.Sqrt(Math.Pow(this.EavePoint1.Z - this.ApexPoint1.Z, 2) + Math.Pow(this.EavePoint1.Y - this.ApexPoint1.Y, 2));

                    default:
                        throw new InvalidOperationException("Cannot get sheeting length for uninitialised RoofPlaneInfo");
                }
            }
        }

        public double EaveLength
        {
            get
            {
                switch (this.EaveDirection.GetAxis())
                {
                    case ModelAxis.X:
                        return Math.Abs(this.EavePoint2.Z - this.EavePoint1.Z);

                    case ModelAxis.Z:
                        return Math.Abs(this.EavePoint2.X - this.EavePoint1.X);

                    default:
                        throw new InvalidOperationException("Cannot get eave length for uninitialised RoofPlaneInfo");
                }
            }
        }

        /// <summary>
        /// Gets the "plan" area of the roof plane (i.e. the horizontal area that the roof 
        /// plane occupies, regardless of its slope)
        /// </summary>
        public ModelRect RoofCatchmentArea
        {
            get
            {
                if (this._roofCatchmentArea.IsEmpty)
                {
                    this._roofCatchmentArea = new ModelRect(this.EavePoint1, new ModelPoint(this.ApexPoint2.X, this.EavePoint1.Y, this.ApexPoint2.Z));
                }

                return this._roofCatchmentArea;
            }
        }
        private ModelRect _roofCatchmentArea;


        #region Implementation of IMetalPartWithFinish

        MetalFinish IMetalPartWithFinish.Finish
        {
            get { return this.SheetingFinish; }
        }

        #endregion
    }
}
