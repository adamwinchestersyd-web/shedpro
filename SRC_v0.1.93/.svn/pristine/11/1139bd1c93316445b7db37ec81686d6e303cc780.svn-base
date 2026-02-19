using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Conditions;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    #region Supporting Types

    public interface IRadPartVariation : IPart
    {
        RadSupplierPart ParentRadSupplierPart { get; set; }

        RadDriveSupplierPart DrivePartSupplied { get; set; }

        OrderedCollectionPropertyValue DrivePartsSupported { get; set; }

        RadDriveSupplierPart[] DrivePartsSupportedList { get; set; }
    }

    #endregion // Supporting Types






    public sealed class RadSupplierPart : OpeningSupplierPart, IRadPartVariation
    {
        #region Static Helper Methods

        /// <summary>
        /// Returns the maximum opening height possible from any of the RAD 
        /// supplier parts specified
        /// </summary>
        /// <param name="radSupplierParts"></param>
        /// <returns></returns>
        public static double GetMaximumOpeningHeight(IList<RadSupplierPart> radSupplierParts)
        {
            RadSupplierPart dummy;
            return GetMaximumOpeningHeight(radSupplierParts, out dummy);
        }

        /// <summary>
        /// Returns the maximum opening height possible from any of the RAD 
        /// supplier parts specified
        /// </summary>
        /// <param name="radSupplierParts"></param>
        /// <param name="radDefinition"></param>
        /// <returns></returns>
        public static double GetMaximumOpeningHeight(IList<RadSupplierPart> radSupplierParts, out RadSupplierPart radDefinition)
        {
            return DoGetOpeningConstraint(radSupplierParts, GetMaximumOpeningHeightFromDefinition, false, out radDefinition);
        }
        private static double GetMaximumOpeningHeightFromDefinition(RadSupplierPart definition)
        {
            return definition.OpeningHeightMax;
        }


        /// <summary>
        /// Returns the minimum opening height possible from any of the RAD 
        /// supplier parts specified
        /// </summary>
        /// <param name="radSupplierParts"></param>
        /// <returns></returns>
        public static double GetMinimumOpeningHeight(IList<RadSupplierPart> radSupplierParts)
        {
            RadSupplierPart dummy;
            return GetMinimumOpeningHeight(radSupplierParts, out dummy);
        }

        /// <summary>
        /// Returns the minimum opening height possible from any of the RAD 
        /// supplier parts specified
        /// </summary>
        /// <param name="radSupplierParts"></param>
        /// <param name="radDefinition"></param>
        /// <returns></returns>
        public static double GetMinimumOpeningHeight(IList<RadSupplierPart> radSupplierParts, out RadSupplierPart radDefinition)
        {
            return DoGetOpeningConstraint(radSupplierParts, GetMinimumOpeningHeightFromDefinition, true, out radDefinition);
        }
        private static double GetMinimumOpeningHeightFromDefinition(RadSupplierPart definition)
        {
            return definition.OpeningHeightMin;
        }


        /// <summary>
        /// Returns the maximum opening height possible from any of the RAD 
        /// supplier parts specified
        /// </summary>
        /// <param name="radSupplierParts"></param>
        /// <returns></returns>
        public static double GetMaximumOpeningWidth(IList<RadSupplierPart> radSupplierParts)
        {
            RadSupplierPart dummy;
            return GetMaximumOpeningWidth(radSupplierParts, out dummy);
        }
        public static double GetMaximumOpeningWidth(IList<RadSupplierPart> radSupplierParts, out RadSupplierPart radDefinition)
        {
            return DoGetOpeningConstraint(radSupplierParts, GetMaximumOpeningWidthFromDefinition, false, out radDefinition);
        }
        private static double GetMaximumOpeningWidthFromDefinition(RadSupplierPart definition)
        {
            return definition.OpeningWidthMax;
        }


        /// <summary>
        /// Returns the minimum opening width possible from any of the RAD 
        /// supplier parts specified
        /// </summary>
        /// <param name="radSupplierParts"></param>
        /// <returns></returns>
        public static double GetMinimumOpeningWidth(IList<RadSupplierPart> radSupplierParts)
        {
            RadSupplierPart dummy;
            return GetMinimumOpeningWidth(radSupplierParts, out dummy);
        }
        public static double GetMinimumOpeningWidth(IList<RadSupplierPart> radSupplierParts, out RadSupplierPart radDefinition)
        {
            return DoGetOpeningConstraint(radSupplierParts, GetMinimumOpeningWidthFromDefinition, true, out radDefinition);
        }
        private static double GetMinimumOpeningWidthFromDefinition(RadSupplierPart definition)
        {
            return definition.OpeningWidthMin;
        }



        private static double DoGetOpeningConstraint(IList<RadSupplierPart> radSupplierParts, Func<RadSupplierPart, double> propertyGetter, bool isMinimum, out RadSupplierPart radDefinition)
        {
            double result = (isMinimum) ? double.MaxValue : double.MinValue;
            radDefinition = null;
            if (radSupplierParts != null)
            {
                foreach (var def in radSupplierParts)
                {
                    double defValue = propertyGetter(def);

                    if (isMinimum && defValue < result || !isMinimum && defValue > result)
                    {
                        result = defValue;
                        radDefinition = def;
                    }
                }
            }

            if (radDefinition == null)
            {
                result = 0.0;
            }

            return result;
        }


        #endregion // Static Helper Methods


        #region Constants

        #endregion


        #region Constructors

        /// <summary>
        /// Instantiate a new instance of this Entity type, using the default Entity class (if no other class 
        /// is specified within the args argument)
        /// </summary>
        /// <param name="environment">
        /// Reference to the environment that will contain the entity instance
        /// </param>
        /// <param name="args">
        /// Optional entity initialisation args. This can be used to initialise an 
        /// existing object from storage, or specify whether a new object should be virtual. The 
        /// CMF class associated with the entity can also be overriden using the .Class property.
        /// </param>
        public RadSupplierPart(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors


        #region Properties

        public override bool IsFixedSize
        {
            get { return false; }
        }

        public override ModelPlane[] GetModelPlanesForOrtho(Opening opening, DrawingLayer layer, DrawingController drawingController)
        {
            return null;
        }

        public override ModelPlane[] GetModelPlanesForPlan(Opening opening, DrawingLayer layer, DrawingController drawingController)
        {
            return null;
        }


        #region RAD Properties

        /// <summary>
        /// Gets or sets the min/max door curtain widths for doors of this series
        /// </summary>
        public NumericRange WidthConstraint
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_WidthConstraint, new NumericRange()); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_WidthConstraint, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Gets or sets the min/max door curtain heights for doors of this series
        /// </summary>
        public NumericRange HeightConstraint
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_HeightConstraint, new NumericRange()); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_HeightConstraint, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// TRUE if this door part is a windlocked door (and suitable for high wind / cyclonic areas)
        /// </summary>
        public bool IsWindlocked
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_IsWindlocked, nullValue: false); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_IsWindlocked, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        /// <summary>
        /// Gets the min/max widths for the opening (not door curtain size as with WidthConstraint)
        /// </summary>
        public NumericRange OpeningWidthConstraint
        {
            get
            {
                return new NumericRange(ComparisonOperator.GTE, this.OpeningWidthMin, ComparisonOperator.LTE, this.OpeningWidthMax);
            }
        }



        /// <summary>
        /// Gets the min/max heights for the opening (not door curtain size as with HeightConstraint)
        /// </summary>
        public NumericRange OpeningHeightConstraint
        {
            get
            {
                return new NumericRange(ComparisonOperator.GTE, this.OpeningHeightMin, ComparisonOperator.LTE, this.OpeningHeightMax);
            }
        }


        public double OpeningWidthMin
        {
            get
            {
                NumericBounds constraints = this.WidthConstraint.ToNumericBounds(ModelPoint.Precision);
                return (constraints.LowerValueIsOpen)
                    ? 0.0
                    : DoorWidthToOpeningWidth(constraints.LowerValue);
            }
        }

        public double OpeningHeightMin
        {
            get
            {
                var constraints = this.HeightConstraint.ToNumericBounds(ModelPoint.Precision);
                return (constraints.LowerValueIsOpen)
                    ? 0.0
                    : DoorHeightToOpeningHeight(constraints.LowerValue);
            }
        }

        public double OpeningWidthMax
        {
            get
            {
                var constraints = this.WidthConstraint.ToNumericBounds(ModelPoint.Precision);
                return (constraints.UpperValueIsOpen)
                    ? double.MaxValue
                    : DoorWidthToOpeningWidth(constraints.UpperValue);
            }
        }

        public double OpeningHeightMax
        {
            get
            {
                var constraints = this.HeightConstraint.ToNumericBounds(ModelPoint.Precision);
                return (constraints.UpperValueIsOpen)
                    ? double.MaxValue
                    : DoorHeightToOpeningHeight(constraints.UpperValue);
            }
        }

        public double DoorWidthToOpeningWidth(double doorWidth)
        {
            return doorWidth - (this.DoorSideOverlap * 2.0);
        }

        public double OpeningWidthToDoorWidth(double openingWidth)
        {
            return openingWidth + (this.DoorSideOverlap * 2.0);
        }

        public double DoorHeightToOpeningHeight(double doorHeight)
        {
            return doorHeight - this.DoorTopOverlap;
        }

        public double OpeningHeightToDoorHeight(double openingHeight)
        {
            return openingHeight + this.DoorTopOverlap;
        }


        /// <summary>
        /// Logic to support selection of RAD part variation
        /// </summary>
        /// <param name="doorWidth"></param>
        /// <param name="doorHeight"></param>
        /// <param name="openingFinish"></param>
        /// <returns></returns>
        public IRadPartVariation GetRadSupplierPartVariation(double doorWidth, double doorHeight, MetalFinish openingFinish)
        {
            // TODO: Standardise on architecture for identifying supplier part variations

            foreach (var item in this.Variations.GetValuesAs<RadSupplierPartVariation>())
            {
                if (item.Conditions.Count == 0)
                {
                    // This variation *always* applies
                    return item;
                }

                bool allConditionsMatched = true;
                foreach (var condition in item.Conditions.GetValuesAs<Condition>())
                {
                    var widthCondition = condition as RadWidthCondition;
                    if (widthCondition != null)
                    {
                        if (!widthCondition.ConditionMatches(doorWidth))
                        {
                            allConditionsMatched = false;
                            break;                            
                        }
                        continue;
                    }

                    var heightCondition = condition as RadHeightCondition;
                    if (heightCondition != null)
                    {
                        if (!heightCondition.ConditionMatches(doorHeight))
                        {
                            allConditionsMatched = false;
                            break;
                        }
                        continue;
                    }

                    var finishCondition = condition as MetalFinishCondition;
                    if (finishCondition != null)
                    {
                        if (!finishCondition.ConditionMatches(openingFinish))
                        {
                            allConditionsMatched = false;
                            break;
                        }
                        continue;
                    }

                    var finishTypeCondition = condition as MetalFinishTypeCondition;
                    if (finishTypeCondition != null)
                    {
                        if (openingFinish == null || !finishTypeCondition.ConditionMatches(openingFinish.MetalFinishType))
                        {
                            allConditionsMatched = false;
                            break;
                        }
                        continue;
                    }

                    // Condition not matched (unknown condition)
                    allConditionsMatched = false;
                    break;
                }

                if (allConditionsMatched)
                {
                    // RETURN: This variation (as all specified conditions of the variation were satisfied)
                    return item;
                }
            }

            // RETURN: Default part
            return this;
        }



        /// <summary>
        /// Determine the maximum opening height that can fit within the specified overall height 
        /// available. This takes into account required top clearance above the door
        /// </summary>
        /// <param name="headHeightAvailable"></param>
        /// <param name="y">Base height of proposed opening</param>
        /// <returns></returns>
        public double GetMaximumOpeningHeightToFit(double headHeightAvailable, double y)
        {
            // STEP 1: Begin with minimum top clearance
                double topClearanceTest = this.GetTopClearance(this.OpeningHeightMin);

            // STEP 2: Begin with available height less smallest known top clearance, or maximum 
            //         allowable opening height (whichever is smaller)
                double height = Math.Min(headHeightAvailable - topClearanceTest - y, this.OpeningHeightMax);

            // STEP 3: Decrease candidate height by 5 mm at a time until sum of door opening height and 
            //         top clearance will fit available height
                var minHeight = this.OpeningHeightMin;
                while (
                    (height >= minHeight)
                    && (height + this.GetTopClearance(height) > headHeightAvailable)
                    )
                {
                    height -= 5.0;
                }

                if (height < minHeight)
                    return double.NaN;      // Door cannot fit into the available space as it is too small!

            // RETURN: Maximum opening height allowable within available height
            return height;
        }


        /// <summary>
        /// Specifies how much clearance is required above the opening to accomodate the door 
        /// drum and other mechanicals.
        /// </summary>
        public double GetTopClearance(double openingHeight)
        {
            return GetTopClearanceDefault(this.Domain, openingHeight);
        }



        public static double GetTopClearanceDefault(Domain domain, double openingHeight)
        {
            // Blanket Rule for all series of RADs:
            // 400mm for openings up to 2420 high
            // 500mm for openings up to 2920 high and
            // 600mm for all openings over 2920 ?

            if (openingHeight <= 2420.0)
                return GetTopClearanceDefaultMin(domain);

            if (openingHeight <= 2920.0)
                return 500.0;

            return GetTopClearanceDefaultMax(domain);
        }

        public static double GetTopClearanceDefaultMax(Domain domain)
        {
            return 600.0;
        }
        public static double GetTopClearanceDefaultMin(Domain domain)
        {
            return 400.0;
        }

        public static double GetTopClearanceDefault(Domain domain, ModelSpan spaceToFit)
        {
            // Determine clearance for smallest "maximum height" door (available space less largest clearance ever needed)
            double clearanceMin = GetTopClearanceDefault(domain, spaceToFit.Length - GetTopClearanceDefaultMax(domain));

            // Determine clearance for tallest "maximum height" door (available space less smallest clearance ever needed)
            double clearanceMax = GetTopClearanceDefault(domain, spaceToFit.Length - GetTopClearanceDefaultMin(domain));

            // RETURN: Largest clearance required for a door within the specified vertical bounds
            double maxOpeningHeight = spaceToFit.Length - Math.Min(clearanceMax, clearanceMin);
            return GetTopClearanceDefault(domain, maxOpeningHeight);
        }



        //public double GetSideClearance(Wall wall, IAnchor endAnchor, Opening neighborOpening, OpeningSide side, OpeningSide driveSide, RadDriveSupplierPart drivePart)
        //{
        //    return this.GetSideClearance(side, driveSide, drivePart, RAD.GetJambIsRequired(wall, endAnchor, neighborOpening));            
        //}


        ///// <summary>
        ///// Returns the required clearance, outwards from the edge of the opening, between this opening 
        ///// and the next opening or column / edge of a wall etc.
        ///// </summary>
        ///// <param name="wall"></param>
        ///// <param name="end"></param>
        ///// <param name="driveSide"></param>
        ///// <param name="drivePart"></param>
        ///// <param name="jambIsFitted"></param>
        ///// <returns></returns>
        //public double GetSideClearance(Wall wall, WallEnd end, OpeningSide driveSide, RadDriveSupplierPart drivePart, bool jambIsFitted)
        //{
        //    ZSectionSteel jambPart;
        //    return this.GetSideClearance(end.GetOpeningSide(wall.WallFaceDirection), driveSide, drivePart, jambIsFitted, out jambPart);
        //}

        ///// <summary>
        ///// Returns the required clearance, outwards from the edge of the opening, between this opening 
        ///// and the next opening or column / edge of a wall etc.!!
        ///// </summary>
        ///// <param name="wall"></param>
        ///// <param name="end"></param>
        ///// <param name="driveSide"></param>
        ///// <param name="drivePart"></param>
        ///// <param name="jambIsFitted"></param>
        ///// <param name="jambPart">Returns the Z section steel profile type used for the jamb (if a jamb is required), or NULL</param>
        ///// <returns></returns>
        //public double GetSideClearance(Wall wall, WallEnd end, OpeningSide driveSide, RadDriveSupplierPart drivePart, bool jambIsFitted, out ZSectionSteel jambPart)
        //{
        //    return this.GetSideClearance(end.GetOpeningSide(wall.WallFaceDirection), driveSide, drivePart, jambIsFitted, out jambPart);
        //}

        ///// <summary>
        ///// Returns the required clearance, outwards from the edge of the opening, between this opening 
        ///// and the next opening or column / edge of a wall etc.
        ///// </summary>
        ///// <param name="side"></param>
        ///// <param name="driveSide"></param>
        ///// <param name="drivePart"></param>
        ///// <param name="jambIsFitted"></param>
        ///// <param name="jambPart">Returns the Z section steel profile type used for the jamb (if a jamb is required), or NULL</param>
        ///// <returns></returns>
        //public double GetSideClearance(OpeningSide side, OpeningSide driveSide, RadDriveSupplierPart drivePart, bool jambIsFitted, out ZSectionSteel jambPart)
        //{
        //    // STEP 1: Validate arguments / Init Vars
        //        if (side != OpeningSide.Left && side != OpeningSide.Right)
        //        {
        //            throw new ArgumentOutOfRangeException("side", String.Format("Invalid Opening Side {0} passed to GetSideClearance()", side));
        //        }

        //    // STEP 2: Select size of appropriate jamb, if required/possible
        //        double result = 0.0;
        //        if (jambIsFitted)
        //        {
        //            bool driveIsFitted = (drivePart != null) && (drivePart.Part != null) && (drivePart.Part.Id != RadDrivePart.NoDriveId);

        //            if (driveIsFitted && side == driveSide)
        //            {
        //                jambPart = this.JambPartDriveSide;
        //                result = (jambPart != null) ? jambPart.ProfileDepth : this.TrackProfileDepth;
        //            }
        //            else
        //            {
        //                jambPart = this.JambPartNonDriveSide;
        //                result = (jambPart != null) ? jambPart.ProfileDepth : this.TrackProfileDepth;
        //            }
        //        }
        //        else
        //        {
        //            jambPart = null;
        //        }

        //    // RETURN: Side clearance for specified side
        //    return result;
        //}



        public ZSectionSteel JambPartDriveSide
        {
            get { return (ZSectionSteel)GetSimplePropertyValue(EntityType.PROPNAME_JambPartDriveSide, (ZSectionSteel)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_JambPartDriveSide, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public ZSectionSteel JambPartNonDriveSide
        {
            get { return (ZSectionSteel)GetSimplePropertyValue(EntityType.PROPNAME_JambPartNonDriveSide, (ZSectionSteel)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_JambPartNonDriveSide, value, PropertySetArgs.SystemSpecifiedValue); }
        }





        /// <summary>
        /// Specifies the amount that the roll-a-door curtain overlaps the opening at the top edge. 
        /// The door curtain must therefore be at least this much taller than the opening
        /// </summary>
        public double DoorTopOverlap
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_DoorTopOverlap, 0.0); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_DoorTopOverlap, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        /// <summary>
        /// Specifies the amount that the roll-a-door curtain overlaps the opening at either side. 
        /// The door curtain must therefore be twice this overlap wider than the opening
        /// </summary>
        public double DoorSideOverlap
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_DoorSideOverlap, 0.0); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_DoorSideOverlap, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Specifies the depth of the track profile. Depth is taken to be the "depth" of the "U" 
        /// shaped profile, which will be installed so that this depth is in line with the width 
        /// of the door).
        /// </summary>
        public double TrackProfileDepth
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_TrackProfileDepth, 0.0); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_TrackProfileDepth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Specifies the width of the track profile. Breadth is taken to be the breadth of the U 
        /// shaped profile, which will be installed so that this breadth is at right angles to 
        /// the wall).
        /// </summary>
        public double TrackProfileBreadth
        {
            get { return GetSimplePropertyValue(EntityType.PROPNAME_TrackProfileBreadth, 0.0); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_TrackProfileBreadth, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        #endregion // RAD Properties






        #region IRadPartVariation

        public RadSupplierPart ParentRadSupplierPart
        {
            get { return this; }
            set
            {
                if (value != this)
                    throw new ArgumentOutOfRangeException("RadSupplierPart cannot reference other parts or variations in RadSupplierPart property");
            }
        }

        public RadDriveSupplierPart DrivePartSupplied
        {
            get { return (RadDriveSupplierPart)GetSimplePropertyValue(EntityType.PROPNAME_DrivePartSupplied, (RadDriveSupplierPart)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(EntityType.PROPNAME_DrivePartSupplied, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public OrderedCollectionPropertyValue DrivePartsSupported
        {
            get { return Converters.CastTo<OrderedCollectionPropertyValue>(GetPropertyValue(EntityType.PROPNAME_DrivePartsSupported, loadUnloaded: true, resolveInheritedValues: true)); }
            set { SetPropertyValue(EntityType.PROPNAME_DrivePartsSupported, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public RadDriveSupplierPart[] DrivePartsSupportedList
        {
            get { return this.DrivePartsSupported.ToArray<RadDriveSupplierPart>(); }
            set { this.DrivePartsSupported.SetValues(value, PropertySetArgs.SystemSpecifiedValue); }
        }


        #endregion // IRadPartVariation

        #endregion




        //protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        //{
        //    // STEP 1: Delegate to base class
        //        var result = base.DoInitializeNew(args);
        //        if (!result.IsSuccess())
        //            return result;


        //    // STEP 2: Initialise Jamb Part collections
        //        // 2a) Get all available track types
        //        var trackTypes = this.Environment.Entities.GetEntities<RADTrack>(this.Domain, Environment.Classes[RADTrack.EntityType.CMF_ClassId]);
        //        if (trackTypes != null)
        //        {
        //            foreach (var trackType in trackTypes)
        //            {
        //                string name = trackType.Name;
        //                this.JambPartsDriveSide.AppendValue(name, null, PropertySetArgs.SystemSpecifiedValue);
        //                this.JambPartsNonDriveSide.AppendValue(name, null, PropertySetArgs.SystemSpecifiedValue);
        //            }                    
        //        }

        //    // RETURN: Success
        //    return OperationResult.Success;
        //}




        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_SCHEMAID_RadSupplierPart = new Guid("59FB8B91-192A-4C1B-843A-B46FAD273489");
            public static readonly string CMF_SCHEMANAME_RadSupplierPart = "ForeSite.Inventory.RadSupplierPart";

            public static readonly Guid CMF_SCHEMAID_RadSupplierPartSpecifications = new Guid("8B22692B-00E1-4F35-9F47-9D84A9EAFD25");
            public static readonly string CMF_SCHEMANAME_RadSupplierPartSpecifications = "ForeSite.Inventory.RadSupplierPartSpecifications";

            public static readonly Guid CMF_CLASSID = new Guid("980A9F40-78B0-479A-A2D9-20D19FFA01CB");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.RadSupplierPart";


            public static readonly Guid PROPID_WidthConstraint = new Guid("8BE720A3-0620-4FF3-926C-F0B1FFA2FADE");
            public static readonly string PROPNAME_WidthConstraint = "RadSupplierPart.WidthConstraint";

            public static readonly Guid PROPID_HeightConstraint = new Guid("EE5113F0-7DE0-43E2-B906-BC6FB28B0706");
            public static readonly string PROPNAME_HeightConstraint = "RadSupplierPart.HeightConstraint";

            public static readonly Guid PROPID_IsWindlocked = new Guid("350BE5F5-1DDE-45B4-8CDB-939D5205A41A");
            public static readonly string PROPNAME_IsWindlocked = "RadSupplierPart.IsWindlocked";




            public static readonly Guid PROPID_DoorSideOverlap = new Guid("F3640463-86C5-4D54-800A-EEEC5CF2F6A8");
            public static readonly string PROPNAME_DoorSideOverlap = "RadSupplierPart.DoorSideOverlap";

            public static readonly Guid PROPID_DoorTopOverlap = new Guid("AA6921DF-2945-4927-8AF2-4B67074E72D9");
            public static readonly string PROPNAME_DoorTopOverlap = "RadSupplierPart.DoorTopOverlap";

            //public static readonly Guid PROPID_DoorTopClearance = new Guid("7F3FB9D5-9FCE-46CD-846C-29F9FA1F4A26");
            //public static readonly string PROPNAME_DoorTopClearance = "RadSupplierPart.DoorTopClearance";


            public static readonly Guid PROPID_TrackProfileBreadth = new Guid("7A90A4C9-DB2F-49E5-980B-79E87E3D5644");
            public static readonly string PROPNAME_TrackProfileBreadth = "RadSupplierPart.TrackProfileBreadth";

            public static readonly Guid PROPID_TrackProfileDepth = new Guid("F2D2CCBD-3034-4BE6-8AA9-45577A1B5764");
            public static readonly string PROPNAME_TrackProfileDepth = "RadSupplierPart.TrackProfileDepth";

            public static readonly Guid PROPID_DrivePartsSupported = new Guid("115A4B6F-50A7-4A3E-9728-48D833E57F54");
            public static readonly string PROPNAME_DrivePartsSupported = "RadSupplierPart.DrivePartsSupported";

            public static readonly Guid PROPID_DrivePartSupplied = new Guid("92FC7C42-7EF5-4511-A674-C94EBFB050AE");
            public static readonly string PROPNAME_DrivePartSupplied = "RadSupplierPart.DrivePartSupplied";

            public static readonly Guid PROPID_JambPartDriveSide = new Guid("CAEC637D-21C4-4794-94B8-9F7E81737EEE");
            public static readonly string PROPNAME_JambPartDriveSide = "RadSupplierPart.JambPartDriveSide";

            public static readonly Guid PROPID_JambPartNonDriveSide = new Guid("C4E07D4E-3C95-48FC-A13E-69B47A641580");
            public static readonly string PROPNAME_JambPartNonDriveSide = "RadSupplierPart.JambPartNonDriveSide";




            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new RadSupplierPart(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RAD Part Properties (not overridable in variations)
                new Property(environment)
                {
                    Id = PROPID_WidthConstraint,
                    Domain = environment.Root,
                    Name = PROPNAME_WidthConstraint,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_HeightConstraint,
                    Domain = environment.Root,
                    Name = PROPNAME_HeightConstraint,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.NumericRange,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_IsWindlocked,
                    Domain = environment.Root,
                    Name = PROPNAME_IsWindlocked,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Boolean,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                // RAD Specifications (overridable in variations)
                new Property(environment)
                {
                    Id = PROPID_DoorSideOverlap,
                    Domain = environment.Root,
                    Name = PROPNAME_DoorSideOverlap,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_DoorTopOverlap,
                    Domain = environment.Root,
                    Name = PROPNAME_DoorTopOverlap,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                //new Property(environment)
                //{
                //    Id = PROPID_DoorTopClearance,
                //    Domain = environment.Root,
                //    Name = PROPNAME_DoorTopClearance,
                //    InitialState = ObjectInitState.New,

                //    Type = PropertyTypes.Simple,
                //    ValueType = ValueTypes.Float,
                //    StorageType = PropertyStorageType.CMFStorage,
                //}.Save();


                new Property(environment)
                {
                    Id = PROPID_TrackProfileBreadth,
                    Domain = environment.Root,
                    Name = PROPNAME_TrackProfileBreadth,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_TrackProfileDepth,
                    Domain = environment.Root,
                    Name = PROPNAME_TrackProfileDepth,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_DrivePartSupplied,
                    Domain = environment.Root,
                    Name = PROPNAME_DrivePartSupplied,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_DrivePartsSupported,
                    Domain = environment.Root,
                    Name = PROPNAME_DrivePartsSupported,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.OrderedCollection,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_JambPartDriveSide,
                    Domain = environment.Root,
                    Name = PROPNAME_JambPartDriveSide,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_JambPartNonDriveSide,
                    Domain = environment.Root,
                    Name = PROPNAME_JambPartNonDriveSide,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                new Schema(environment)
                {
                    Id = CMF_SCHEMAID_RadSupplierPart,
                    Domain = environment.Root,
                    Name = CMF_SCHEMANAME_RadSupplierPart,
                    InitialState = ObjectInitState.New,

                    Title = "Supplier Roll-a-Door",
                    Description = "Properties common to all roll-a-door part definitions which must remain constant across all variations of a particular door part",

                    PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_WidthConstraint],
                            environment.Properties[PROPID_HeightConstraint],
                            environment.Properties[PROPID_IsWindlocked],

                            environment.Properties[PROPID_DoorSideOverlap],
                            environment.Properties[PROPID_DoorTopOverlap],

                            //environment.Properties[PROPID_DoorTopClearance],

                            environment.Properties[PROPID_TrackProfileBreadth],
                            environment.Properties[PROPID_TrackProfileDepth],

                            environment.Properties[PROPID_JambPartDriveSide],
                            environment.Properties[PROPID_JambPartNonDriveSide],
                        }
                }.Save();

                new Schema(environment)
                {
                    Id = CMF_SCHEMAID_RadSupplierPartSpecifications,
                    Domain = environment.Root,
                    Name = CMF_SCHEMANAME_RadSupplierPartSpecifications,
                    InitialState = ObjectInitState.New,

                    Title = "Supplier Roll-a-Door Variable Specifications",
                    Description = "Physical properties common to all roll-a-door part definitions, overridable in part variations",

                    PropertiesList = new[] 
                        {
                            environment.Properties[PROPID_DrivePartsSupported],
                            environment.Properties[PROPID_DrivePartSupplied],
                        }
                }.Save();


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    BaseId = OpeningSupplierPart.EntityType.CMF_CLASSID,

                    Title = "Supplier Roll-a-Door",
                    Description = "Supplier-specific Roll-a-Door part",

                    EntityTypeClass = typeof(EntityType),
                    SchemataList = new[]
                    {
                        environment.Schemata[CMF_SCHEMAID_RadSupplierPart],
                        environment.Schemata[CMF_SCHEMAID_RadSupplierPartSpecifications]
                    }

                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                var propertySettings = environment.Properties[SupplierPart.EntityType.PROPID_Variations].Settings;

                // Override property settings for Variations property
                PropertySettings.SetClassPropertySettings(
                    environment,
                    CMF_CLASSID,
                    SupplierPart.EntityType.PROPID_Variations,
                    propertySettings.Duplicate() as PropertySettings
                );


                // ForeSite.Inventory.RadSupplierPart (supplier rad part definition only)
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_WidthConstraint,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Width Limits",
                            Description = "Specifies the minimum and maximum door width for this Roll-a-Door part/series. Note this is the size of the door curtain, which is usually larger than the opening due to overlap at the edges.",

                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_HeightConstraint,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Height Limits",
                            Description = "Specifies the minimum and maximum height for this Roll-a-Door part/series. Note this is the size of the door curtain, which may be larger than the opening.",

                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_IsWindlocked,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Is Windlocked?",
                            Description = "TRUE if this door part is a windlocked door (and suitable for high wind / cyclonic areas)",

                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Checkbox,
                        }
                    );


                // ForeSite.Inventory.RadSupplierPartSpecifications (part and variations)
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_DoorSideOverlap,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Door Side Overlap",
                            Description = "Specifies the amount that the roll-a-door curtain overlaps the opening at either side. The door curtain must therefore be twice this overlap wider than the opening.",

                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_DoorTopOverlap,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Door Top Overlap",
                            Description = "Specifies the amount that the roll-a-door curtain overlaps the opening at the top. There is no bottom overlap, so this figure represents the difference between the door height (as ordered) and the clearance-height of the opening (e.g. an overlap of 80mm means that a door 80mm taller than the opening height will be specified).",

                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        }
                    );

                    //PropertySettings.SetDefaultPropertySettings(
                    //    PROPID_DoorTopClearance,
                    //    new SimplePropertySettings(environment)
                    //    {
                    //        InitialState = ObjectInitState.New,
                    //        Title = "Door Top Clearance",
                    //        Description = "Specifies how much clearance is required above the door opening (to accomodate the drum and other associated mechanicals)",

                    //        IsUserVisible = true,
                    //        IsUserEditable = true,
                    //        IsReadOnly = false,
                    //        IsGroupSettable = true,
                    //        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                    //    }
                    //);


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_TrackProfileBreadth,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Door C-Track Profile Breadth",
                            Description = "Specifies the width of the track profile. Breadth is taken to be the \"breadth\" of the \"U\" shaped profile, which will be installed so that this breadth is at right angles to the wall).",

                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_TrackProfileDepth,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Door C-Track Profile Depth",
                            Description = "Specifies the depth of the track profile. Depth is taken to be the \"depth\" of the \"U\" shaped profile, which will be installed so that this depth is in line with the width of the door).",

                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );



                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_DrivePartsSupported,
                        new CollectionPropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Drive Types Supported",
                            Description = "Specifies which drive types can be fitted to this Roll-a-Door",

                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_DrivePartSupplied,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Drive Type Supplied",
                            Description = "Specifies which drive type is supplied as standard with the Roll-a-Door. This may be overridden for a particular variation of the door",

                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );


                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_JambPartDriveSide,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Jamb Part: Drive Side",
                            Description = "Specifies the jamb part to use for the drive side of the roll-a-door",

                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_JambPartNonDriveSide,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Jamb Part: Non Drive Side",
                            Description = "Specifies the jamb part to use for the non-drive side of the roll-a-door",

                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        }
                    );




                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                ValueSettings.SetClassValueSettings(
                    environment,
                    CMF_CLASSID,
                    SupplierPart.EntityType.PROPID_Variations,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassName = RadSupplierPartVariation.EntityType.CMF_CLASSNAME
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_TrackProfileBreadth,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 500, FloatValueType.Instance.PrecisionDefault)
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_TrackProfileDepth,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 500, FloatValueType.Instance.PrecisionDefault)
                    }
                );



                ValueSettings.SetDefaultValueSettings(
                    PROPID_JambPartDriveSide,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                        {
                            ZSectionSteel.EntityType.CMF_ClassName
                        }
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_JambPartNonDriveSide,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                        {
                            ZSectionSteel.EntityType.CMF_ClassName
                        }
                    }
                );


                ValueSettings.SetDefaultValueSettings(
                    PROPID_DrivePartsSupported,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                        {
                            RadDriveSupplierPart.EntityType.CMF_CLASSNAME
                        }
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_DrivePartSupplied,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                        {
                            RadDriveSupplierPart.EntityType.CMF_CLASSNAME
                        }
                    }
                );



                ValueSettings.SetDefaultValueSettings(
                    PROPID_DoorTopOverlap,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 5000, FloatValueType.Instance.PrecisionDefault),
                        DefaultValueNative = null           // TODO: Implement this with property inheritance instead
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_DoorSideOverlap,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 5000, FloatValueType.Instance.PrecisionDefault),
                        DefaultValueNative = null           // TODO: Implement this with property inheritance instead
                    }
                );


                //ValueSettings.SetDefaultValueSettings(
                //    PROPID_DoorTopClearance,
                //    new NumericValueSettings(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        IsOptional = true,
                //        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0, ComparisonOperator.LTE, 5000),
                //        DefaultValueNative = null           // TODO: Implement this with property inheritance instead
                //    }
                //);




                ValueSettings.SetDefaultValueSettings(
                    PROPID_WidthConstraint,
                    new NumericRangeValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        LowerBoundAllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0, FloatValueType.Instance.PrecisionDefault),
                        UpperBoundAllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0, FloatValueType.Instance.PrecisionDefault)
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_HeightConstraint,
                    new NumericRangeValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        LowerBoundAllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0, FloatValueType.Instance.PrecisionDefault),
                        UpperBoundAllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.NONE, 0.0, FloatValueType.Instance.PrecisionDefault)
                    }
                );


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation
        }

        #endregion // Entity Type Implementation

    }
}
