using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Commanding;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// Roll-a-Door component
    /// </summary>
    public sealed class RAD : OpeningResizable, IMetalPartWithFinish
    {
        #region Property Names

        internal const string C_PROPNAME_RadDefinition = "RAD.RadDefinition";
        internal const string C_PROPNAME_WindlockIsFitted = "RAD.WindlockIsFitted";
        internal const string C_PROPNAME_DriveType = "RAD.DriveType";
        internal const string C_PROPNAME_DrivePreference = "RAD.DrivePreference";
        internal const string C_PROPNAME_DriveSide = "RAD.DriveSide";

        #endregion


        #region Static Helper Methods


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

        public static ZSectionSteel GetJambPart(RadSupplierPart radDefinition, Wall wall, WallEnd end, OpeningSide driveSide, RadDriveSupplierPart drivePart)
        {
            if (wall == null)
                throw new ArgumentNullException("wall");


            var openingSide = end.GetOpeningSide(wall.WallFaceDirection);
            return GetJambPart(radDefinition, openingSide, driveSide, drivePart);
        }

        public static ZSectionSteel GetJambPart(RadSupplierPart radDefinition, OpeningSide side, OpeningSide driveSide, RadDriveSupplierPart drivePart)
        {
            // STEP 1: Validate arguments / Init Vars
                if (radDefinition == null)
                {
                    throw new ArgumentNullException("radDefinition");
                }

                if (side != OpeningSide.Left && side != OpeningSide.Right)
                {
                    throw new ArgumentOutOfRangeException("side", String.Format("Invalid Opening Side {0} passed to GetSideClearance()", side));
                }

            // STEP 2: Select size of appropriate jamb, if required/possible
                ZSectionSteel result = null;
                bool driveIsFitted = (drivePart != null) && (drivePart.Part != null) && (drivePart.Part.Id != RadDrivePart.NoDriveId);

                if (driveIsFitted && side == driveSide)
                {
                    result = radDefinition.JambPartDriveSide;
                }
                else
                {
                    result = radDefinition.JambPartNonDriveSide;
                }

            // RETURN: Side clearance for specified side
            return result;
        }


        public static IList<Entity> GetRadDriveTypesAvailable(CMFEnvironment environment, IRadPartVariation radVariation)
        {
            // OPTION 1: Return specific supplier parts if possible
                if (radVariation != null)
                {
                    // Limit selection to specific drive types supported by the RAD definition in use
                    var result = new List<Entity>();
                    foreach (var driveType in radVariation.DrivePartsSupportedList)
                    {
                        result.Add(driveType);
                    }
                    return result;
                }

            // OPTION 2: RETURN generic drive types
                return environment.Entities.GetEntitiesAs<Entity>(environment.Root, environment.Classes[RadDrivePart.EntityType.CMF_ClassId]);
        }


        public static IList<RadSupplierPart> GetRadDefinitionsAvailable(CMFEnvironment environment, bool isWindlocked)
        {
            var cmfClass = environment.Classes[RadSupplierPart.EntityType.CMF_CLASSID];
            var rads = environment.Entities.GetEntitiesAs<RadSupplierPart>(cmfClass.Domain, subDomainLevels: -1, targetClass: cmfClass);

            var result = new List<RadSupplierPart>(rads.Count);
            foreach (var rad in rads)
            {
                if (rad.IsWindlocked != isWindlocked)
                    continue;

                result.Add(rad);
            };

            return result;
        }

        /// <summary>
        /// Selects the most economical RAD Definition that will satisfy the width/height/windlocked criteria
        /// </summary>
        /// <param name="radDefinitionsAvailable"></param>
        /// <param name="openingWidth"></param>
        /// <param name="openingHeight"></param>
        /// <param name="openingFinish"> </param>
        /// <param name="openingIsWindLocked"></param>
        /// <returns></returns>
        public static RadSupplierPart GetRadDefinitionOptimum(IList<RadSupplierPart> radDefinitionsAvailable, double openingWidth, double openingHeight, MetalFinish openingFinish, bool openingIsWindLocked)
        {
            // STEP 1: Initialise working values
                double unitPriceMin = double.MaxValue;
                RadSupplierPart result = null;

            // STEP 2: Examine each candidate, eliminate RAD definitions that do not 
            //         match parameters + determine cheapest RAD definition
                foreach (var radDefinition in radDefinitionsAvailable)
                {
                    DoGetRadDefinitionIsOptimal(radDefinition, openingWidth, openingHeight, openingFinish, openingIsWindLocked, ref result, ref unitPriceMin);
                }

            // RETURN: Optimal RAD Definition - or NULL if no RAD definition matched
            return result;
        }


        /// <summary>
        /// Selects the most economical RAD Definition that will satisfy the width/height/windlocked criteria
        /// </summary>
        /// <param name="radCandidates"></param>
        /// <returns></returns>
        public static RadSupplierPart GetRadDefinitionOptimum(RADCandidateCollection radCandidates)
        {
            // STEP 1: Initialise working values
                double unitPriceMin = double.MaxValue;
                RadSupplierPart result = null;

            // STEP 2: Examine each candidate, eliminate RAD definitions that do not 
            //         match parameters + determine cheapest RAD definition
                foreach (var radCandidate in radCandidates)
                {
                    var openingFinish = radCandidate.Args.OpeningFinishEffective;
                    var openingIsWindLocked = radCandidate.Args.IsWindlocked;

                    DoGetRadDefinitionIsOptimal(radCandidate.RadDefinition, radCandidate.Width, radCandidate.Height, openingFinish, openingIsWindLocked, ref result, ref unitPriceMin);
                }

            // RETURN: Optimal RAD Definition - or NULL if no RAD definition matched
            return result;
        }

        private static bool DoGetRadDefinitionIsOptimal(RadSupplierPart radDefinition, double openingWidth, double openingHeight, MetalFinish openingFinish, bool openingIsWindLocked, ref RadSupplierPart optimalRadDefinition, ref double optimalRadDefinitionPrice)
        {
            // STEP 1: Match Filters (Windlocked / Width&Height Constraints)
                if (radDefinition.IsWindlocked != openingIsWindLocked)
                    return false;

                if (!radDefinition.WidthConstraint.Contains(radDefinition.OpeningWidthToDoorWidth(openingWidth)))
                    return false;

                if (!radDefinition.HeightConstraint.Contains(radDefinition.OpeningHeightToDoorHeight(openingHeight)))
                    return false;

            // STEP 2: Determine variation that matches specified arguments
                var part = radDefinition.GetRadSupplierPartVariation(
                    doorWidth: radDefinition.OpeningWidthToDoorWidth(openingWidth),
                    doorHeight: radDefinition.OpeningHeightToDoorHeight(openingHeight), 
                    openingFinish: openingFinish
                    );

                if (part == null)
                    return false;

            // STEP 3: Select cheapest door
                if (part.UnitPrice != null)
                {
                    if (part.UnitPrice < optimalRadDefinitionPrice)
                    {
                        optimalRadDefinition = radDefinition;
                        optimalRadDefinitionPrice = part.UnitPrice.Value;
                        return true;
                    }
                    return false;
                }

                if (optimalRadDefinition == null)
                {
                    // If unit price could not be determined, then use this Rad definition *provided* we 
                    // haven't already found one with valid pricing.
                    optimalRadDefinition = radDefinition;
                    return true;
                }

            // RETURN: Not optimal
            return false;
        }

        /// <summary>
        /// Returns TRUE if the door neighbouring a specified anchor would require a RAD jamb. 
        /// This method will return FALSE if the door track can be affixed directly to the 
        /// specified End Anchor.
        /// </summary>
        /// <param name="wall"></param>
        /// <param name="endAnchor"></param>
        /// <param name="neighborOpening"></param>
        /// <returns></returns>
        public static bool GetJambIsRequired(Wall wall, IAnchor endAnchor, Opening neighborOpening)
        {
            // RADs in side walls always require jambs
                if (wall.Axis == ModelAxis.X)
                    return true;

            // RADs may only be anchored (jamb-less) to a column, or a correctly aligned mullion, so a RAD with a 
            // neigbour between it and the jamb will require a jamb.
                if (neighborOpening != null)
                    return true;

            // If the end anchor is a wall corner, then change the anchor reference to point to 
            // the underlying support
                if (endAnchor is WallCorner)
                {
                    endAnchor = ((WallCorner)endAnchor).Support;
                }

            // RADs may only be anchored (jamb-less) to a column, or a mullion that is aligned long-side 
            // parallel to the wall and flush mounted. We'll ignore the flush mounted status since the 
            // addition of a roll-a-door in an end wall will always flush-mount the wall.
                if ((endAnchor is Column))
                    return false;

                var mullion = endAnchor as Mullion;
                if (mullion != null && mullion.OpenFaceDirection.GetAxis() == ModelAxis.X)
                    return false;

            // RETURN: JAMB REQUIRED
            return true;
        }



        #endregion Static Helper Methods


        #region Field Declarations

        private Entity _driveType;
        private Entity _drivePreference;
        private RadDrivePart _drivePart;

        private OpeningSide _driveSide;

        #endregion


        #region IMetalPartWithFinish

        MetalFinish IMetalPartWithFinish.Finish
        {
            get
            {
                return this.OpeningFinishEffective;
            }
        }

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
        public RAD(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region Building Validation

        public override void Validate(Validator validator, ValidationMessageCollection messages)
        {
            validator.ValidateOpeningRAD(this, messages);
        }

        #endregion // Building Validation


        //private void RefreshAutoRadDefinition()
        //{
        //    this.Definition =
        //        this.RadDefinition
        //        ?? RAD.GetRadDefinition(this.RadDefinitionsAvailable, this.Width, this.Height, this.OpeningFinishEffective, this.IsWindlocked);
        //}

        protected override void FormatOpeningMullion(OpeningMullion openingMullion)
        {
            // Get drive end
                var driveEnd = this.DriveSide.GetOpeningEnd(this.FaceDirection);

            // Get door definition / ABORT if not possible to continue
                var radDefinition = this.Definition as RadSupplierPart;
                if (radDefinition == null)
                {
                    openingMullion.Profile = null;
                    return;
                }

            // Set appropriate type of profile
                openingMullion.Profile = (this.DrivePart != null && this.DrivePart.Id != RadDrivePart.NoDriveId && driveEnd == openingMullion.OpeningEnd)
                                             ? radDefinition.JambPartDriveSide
                                             : radDefinition.JambPartNonDriveSide;
        }


        protected override int DoGetOpeningIndex()
        {
            IList<RAD> openings = Opening.FindOpenings<RAD>(this.Building);
            int result = openings.IndexOf(this);

            return (result >= 0) ? result : openings.Count;
        }


        protected override bool IsSupportBisectableDefault
        {
            get { return false; }
        }


        public override string Label
        {
            get
            {
                return String.Concat(
                    new string[]
                        {
                            "RAD ", 
                            this.Height.ToString("#"), 
                            "h x ", 
                            this.Width.ToString("#"), "w"
                        }
                    );
            }
        }

        public override bool HasFullHeightJambs
        {
            get { return true; }
        }

        #region CMF Properties







        /// <summary>
        /// Type of roll-a-door
        /// </summary>
        public RadSupplierPart RadDefinition
        {
            get; 
            set;
        }


        private IRadPartVariation _radVariationEffective;
        public IRadPartVariation RadVariationEffective
        {
            get
            {
                if (this._radVariationEffective == null)
                {
                        var radDefinition = this.RadDefinitionEffective;
                    if (radDefinition != null)
                    {
                        this._radVariationEffective = radDefinition.GetRadSupplierPartVariation(
                            radDefinition.OpeningWidthToDoorWidth(this.Width),
                            radDefinition.OpeningHeightToDoorHeight(this.Height),
                            this.OpeningFinishEffective
                        );
                    }
                }

                return this._radVariationEffective;
            }
        }



        private void InvalidateRadVariationEffective()
        {
            // STEP 1: Invalidate Effective RAD variation
                this._radVariationEffective = null;

            // STEP 2: List of available Drive Types changes
                this._driveTypesAvailable = null;
                this.OnEntityPropertyValuePolicyChanged(this.GetProperty(RAD.EntityType.PROPNAME_DriveType));

            // STEP 3: Refresh currently selected drive type to "minimum" allowed (i.e. the one shipped with the door)
                var driveSupplierPartCurrent = this.DriveSupplierPart;

                bool driveSupplierPartIsValid = false;
                var radVariation = this.RadVariationEffective;
                var driveTypesSupported = radVariation != null ? radVariation.DrivePartsSupportedList : null;
                if (driveTypesSupported != null)
                {
                    foreach (var driveSupplierPart in driveTypesSupported)
                    {
                        if (driveSupplierPartCurrent == driveSupplierPart)
                        {
                            driveSupplierPartIsValid = true;
                            break;
                        }
                    }

                    if (!driveSupplierPartIsValid)
                    {
                        this.DriveType = radVariation.DrivePartSupplied;
                    }
                }
        }


        


        /// <summary>
        /// Returns the type of roll-a-door in use. Even if RadDefinition 
        /// is null (i.e. set to "automatically choose most economical door") 
        /// this property will return the automatically chosen door. It is a 
        /// copy of the Opening.Definition property cast to the correct type.
        /// </summary>
        public RadSupplierPart RadDefinitionEffective
        {
            get { return Converters.CastTo<RadSupplierPart>(this.Definition, ensureNonNull:false); }
        }


        public IList<RadSupplierPart> RadDefinitionsAvailable
        {
            get
            {
                return _radDefinitionsAvailable ??
                       (_radDefinitionsAvailable = RAD.GetRadDefinitionsAvailable(this.Environment, this.IsWindlocked));
            }
        }
        private IList<RadSupplierPart> _radDefinitionsAvailable;



        public IList<Entity> DriveTypesAvailable
        {
            get
            {
                return _driveTypesAvailable ??
                       (_driveTypesAvailable = RAD.GetRadDriveTypesAvailable(this.Environment, this.RadVariationEffective));
            }
        }
        private IList<Entity> _driveTypesAvailable;



        public IList<Entity> DrivePreferencesAvailable
        {
            get
            {
                return _drivePreferencesAvailable ??
                       (_drivePreferencesAvailable = RAD.GetRadDriveTypesAvailable(this.Environment, this.RadVariationEffective));
            }
        }
        private IList<Entity> _drivePreferencesAvailable;



        /// <summary>
        /// Type of assisted drive
        /// </summary>
        public Entity DriveType
        {
            get { return _driveType; }
            set { this.SetSimplePropertyValue(C_PROPNAME_DriveType, value, PropertySetArgs.SystemSpecifiedValue); }
        }
        private void SetDriveType(Entity value)
        {
            _driveType = value;
            this.DrivePart = RadDrivePart.GetRadDrivePartFromDriveType(this._driveType);
        }


        /// <summary>
        /// Type of assisted drive
        /// </summary>
        public Entity DrivePreference
        {
            get { return _drivePreference; }
            set { this.SetSimplePropertyValue(C_PROPNAME_DrivePreference, value, PropertySetArgs.SystemSpecifiedValue); }
        }
        private void SetDrivePreference(Entity value)
        {
            _drivePreference = value;
        }


        /// <summary>
        /// Type of assisted drive (generic master part)
        /// </summary>
        public RadDrivePart DrivePart
        {
            get { return _drivePart; }
            set { _drivePart = value; }
        }

        /// <summary>
        /// Type of assisted drive (specific supplier part)
        /// </summary>
        public RadDriveSupplierPart DriveSupplierPart
        {
            get { return RadDriveSupplierPart.GetRadDriveSupplierPartFromDriveType(this.DriveType, this.RadDefinitionEffective, null); }
        }


        /// <summary>
        /// Side (Left / Right) that drive is fitted to
        /// </summary>
        public OpeningSide DriveSide
        {
            get { return _driveSide; }
            set { _driveSide = value; }
        }


        /// <summary>
        /// Gets or sets whether the door is windlocked, or whether the door part 
        /// used must have windlocked tracks.
        /// </summary>
        public bool IsWindlocked { get; set; }



        #endregion // CMF Properties



        #region CMF Methods

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Delegate to base functionality
                base.OnEntityPropertyChanged(e);
                if (this.IsReading)
                    return;

            // STEP 2: Handle changes in key door properties
                switch (e.Property.Name)
                {
                    case C_PROPNAME_Width:
                    case C_PROPNAME_Height:
                    case C_PROPNAME_RadDefinition:
                        // Clear cached effective variation and dependent data (e.g. Drive Types allowed)
                        this.InvalidateRadVariationEffective();

                        if (this.IsRenderable)
                        {
                            // 2015-12-30: This should now be handled by the formatter
                            //RefreshAutoRadDefinition();

                            // 2015-11-16: This should now be handled by the formatter
                            //RefreshOpeningMullions();  
                            this.InvalidateHorizontalPosition();
                        }
                        break;

                    case C_PROPNAME_WindlockIsFitted:
                        // Clear cached effective variation and dependent data (e.g. Drive Types allowed)
                        this.InvalidateRadVariationEffective();

                        // List of available RADs changes
                        this._radDefinitionsAvailable = null;
                        this.OnEntityPropertyValuePolicyChanged(this.GetProperty(RAD.EntityType.PROPNAME_RadDefinition));

                        if (this.IsRenderable)
                        {
                            // 2015-12-30: This should now be handled by the formatter
                            //RefreshAutoRadDefinition();

                            // 2015-11-16: This should now be handled by the formatter
                            //RefreshOpeningMullions();                            
                            this.InvalidateHorizontalPosition();
                        }
                        break;

                    case C_PROPNAME_Definition:
                        // Clear cached effective variation and dependent data (e.g. Drive Types allowed)
                        this.InvalidateRadVariationEffective();

                        if (this.IsRenderable)
                        {
                            // 2015-11-16: This should now be handled by the formatter
                            //RefreshOpeningMullions();                            
                            this.InvalidateHorizontalPosition();
                        }
                        break;

                    case C_PROPNAME_DriveType:
                    case C_PROPNAME_DriveSide:
                        {
                            if (this.IsRenderable)
                            {
                                // 2015-11-16: This should now be handled by the formatter
                                //RefreshOpeningMullions();   
                                this.InvalidateHorizontalPosition();
                            }
                            break;
                        }
                }
        }


        protected override PropertyValuePolicy DoGetEntityPropertyValuePolicy(Property property, PropertySettings settings)
        {
            // STEP 1: Delegate to base functionality
                var result = base.DoGetEntityPropertyValuePolicy(property, settings);

            // STEP 2: Customise returned property value policy for selected properties
                switch (property.Name)
                {
                    case C_PROPNAME_DrivePreference:
                        {
                            var valuePolicy = Converters.CastTo<EntityValuePolicy>(result.GetValuePolicy(null));
                            valuePolicy.AllowedEntities = this.DrivePreferencesAvailable;
                        }
                        break;

                    case C_PROPNAME_DriveType:
                        {
                            var valuePolicy = Converters.CastTo<EntityValuePolicy>(result.GetValuePolicy(null));
                            valuePolicy.AllowedEntities = this.DriveTypesAvailable;
                        }
                        break;

                    case C_PROPNAME_RadDefinition:
                        {
                            var valuePolicy = Converters.CastTo<EntityValuePolicy>(result.GetValuePolicy(null));
                            valuePolicy.AllowedEntities = this.RadDefinitionsAvailable.ToArray();
                            break;
                        }

                }

            // RETURN: Property Value Policy
            return result;
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "DriveType":
                    this.SetDriveType(Converters.CastTo<Entity>(value, ensureNonNull:false));
                    return true;

                case "DrivePreference":
                    this.SetDrivePreference(Converters.CastTo<Entity>(value, ensureNonNull: false));
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion // CMF Methods


        #region ViewModel Generation

        private const double C_RAD_INSET = 5.0;             // Perpendicular Distance in from inside edge of wall
        private const double C_RAD_RIBSIZE = 45.0;
        private const double C_RAD_DRUM_DIAMETER = 450.0;



        public double DoorTrackWidth
        {
            get
            {
                var radDefinition = this.Definition as RadSupplierPart;
                return radDefinition != null ? radDefinition.TrackProfileDepth : 0.0;
            }
        }


        /// <summary>
        /// Returns (X or Z) coordinate of the outside of the door face. The axis this 
        /// represents (X or Z) will be perpendicular to the wall's Axis.
        /// </summary>
        public double RADDoorOutsidePerpendicularCoordinate
        {
            get { return this.ParentWall.InnerCoordinate - (C_RAD_INSET * (double)this.ParentWall.WallFaceDirection.GetAxisIncrement()); }
        }


        /// <summary>
        /// Returns (X or Z) coordinate of the outside face of the drum (at the point 
        /// closest to the wall that the RAD is inserted into)
        /// </summary>
        public double RADDoorDrumOutsidePerpendicularCoordinate
        {
            get { return RADDoorOutsidePerpendicularCoordinate; }
        }


        /// <summary>
        /// Returns (X or Z) coordinate of the inside face of the drum (at the point 
        /// furthest from the wall that the RAD is inserted into)
        /// </summary>
        public double RADDoorDrumInsidePerpendicularCoordinate
        {
            get { return this.RADDoorOutsidePerpendicularCoordinate - (C_RAD_DRUM_DIAMETER * (double)this.ParentWall.WallFaceDirection.GetAxisIncrement()); }
        }

        /// <summary>
        /// Returns (X or Z) coordinate of the center of the Drum. The axis this 
        /// represents (X or Z) will be perpendicular to the wall's Axis.
        /// </summary>
        public double RADDoorDrumCenterPerpendicularCoordinate
        {
            get { return this.RADDoorOutsidePerpendicularCoordinate - (C_RAD_DRUM_DIAMETER * 0.5 * (double)this.ParentWall.WallFaceDirection.GetAxisIncrement()); }
        }

        public double RADDoorHMinCoordinate
        {
            get
            {
                var sideOverlap = (this.RadDefinitionEffective != null) ? this.RadDefinitionEffective.DoorSideOverlap : 0.0;
                return this.HCoordinateEffective - (this.Width / 2.0) - sideOverlap;
            }
        }

        public double RADDoorHMaxCoordinate
        {
            get
            {
                var sideOverlap = (this.RadDefinitionEffective != null) ? this.RadDefinitionEffective.DoorSideOverlap : 0.0;
                return this.HCoordinateEffective + (this.Width / 2.0) + sideOverlap;
            }
        }

        protected override void AppendModelPlanesForOrtho_OpeningPart(GeometryType geometryType, ModelPlaneCollection planes, DrawingController drawingController, DrawingLayer layer)
        {
            // STEP 1: Call on base functionality
                base.AppendModelPlanesForOrtho_OpeningPart(geometryType, planes, drawingController, layer);

            // STEP 2: Build door
                var wallAxis = this.ParentWall.Axis;
                Color doorColor = MetalFinish.GetDisplayColor(this.OpeningFinishEffective);

                var doorBounds = this.GetBounds(WallBoundsType.Sheeting);
                var doorPlaneCoordinate = this.RADDoorOutsidePerpendicularCoordinate;

                // Widen door bounds
                doorBounds.HMin = this.RADDoorHMinCoordinate;
                doorBounds.HMax = this.RADDoorHMaxCoordinate;
                doorBounds.YMax += (C_RAD_DRUM_DIAMETER/2.0);       // Come up from the top of the opening by the radius of the drum (to meet it at a tangent)

                // 2a Door plane
                var plane = new ModelPlane(
                    doorBounds.GetModelPoints(doorPlaneCoordinate),
                    this.ParentWall.WallFaceDirection,
                    ModelPlaneVisibility.DoubleSided,
                    this,
                    layer,
                    true,
                    doorColor,
                    DrawingLineStyle.Outline
                );

                // 2b Corrugations
                var y = doorBounds.YMin;
                while (y < doorBounds.YMax)
                {
                    plane.AddLine(new ModelPoint[] { new ModelPoint(wallAxis, doorBounds.HMin, y, doorPlaneCoordinate), new ModelPoint(wallAxis, doorBounds.HMax, y, doorPlaneCoordinate) }, DrawingLineStyle.FineDetail, false);
                    y += C_RAD_RIBSIZE;
                }

                planes.Add(plane);

            // STEP 3: Build door drum
                // TEST CODE:
                //return;

                ModelPoint drumOrigin = new ModelPoint(wallAxis, doorBounds.HMin, doorBounds.YMax, this.RADDoorDrumCenterPerpendicularCoordinate);
                ModelPlane[] drumPlanes = ModelShapes.BuildCylinder(this, layer, drumOrigin, doorBounds.HMax - doorBounds.HMin, (C_RAD_DRUM_DIAMETER / 2.0), 12, Colors.Gray, doorColor, C_RAD_RIBSIZE);

                if (this.ParentWall.Axis == ModelAxis.X)
                {
                    ModelPlane.RotateOnAxis(drumPlanes, drumOrigin, ModelAxis.Y, -90);
                }
                planes.Add(drumPlanes);
        }


        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            double outsideCoord = this.RADDoorOutsidePerpendicularCoordinate;
            double drumCenterOffset = this.RADDoorDrumCenterPerpendicularCoordinate - outsideCoord;
            double insideCoord = outsideCoord + (2.0 * drumCenterOffset);

            double hMinCoord = this.RADDoorHMinCoordinate;
            double hMaxCoord = this.RADDoorHMaxCoordinate;

            var layer = drawingController.DrawingLayers["openings"];
            var wallAxis = this.ParentWall.Axis;

            var plane = new ModelPlane(
                new ModelPoint[]
                {
                    new ModelPoint(wallAxis, hMinCoord, 1.0, insideCoord), 
                    new ModelPoint(wallAxis, hMaxCoord, 1.0, insideCoord), 
                    new ModelPoint(wallAxis, hMaxCoord, 1.0, outsideCoord), 
                    new ModelPoint(wallAxis, hMinCoord, 1.0, outsideCoord)
                }, 

                ModelAxisDirection.Top, 
                ModelPlaneVisibility.SingleSided, 
                this, 
                layer, 
                true, 
                Colors.White, 
                DrawingLineStyle.Outline
            );

            var increment = outsideCoord > insideCoord ? -C_RAD_RIBSIZE : C_RAD_RIBSIZE;
            for (double hDepth = outsideCoord; ((hDepth - insideCoord) * increment) < 0.0; hDepth += increment )
            {
                plane.AddLine(new ModelPoint[] { new ModelPoint(wallAxis, hMinCoord, 1.0, hDepth), new ModelPoint(wallAxis, hMaxCoord, 1.0, hDepth) }, DrawingLineStyle.FineDetail, false);
            }

            planes.Add(plane);


            if (this.DrivePart != null && this.DrivePart.Id != RadDrivePart.NoDriveId)
            {
                var driveSideAxisIncrement = this.DriveSide.GetDirection(this.FaceDirection).GetAxisIncrement();
                

                double drivePartInnerH = (driveSideAxisIncrement == ModelAxisIncrement.Up) ? hMaxCoord : hMinCoord;
                double drivePartOuterH = drivePartInnerH + ((double)driveSideAxisIncrement * 65.0);


                var faceAxisIncrement = this.FaceDirection.GetAxisIncrement();
                insideCoord += ((double)faceAxisIncrement * 50.0);
                outsideCoord -= ((double)faceAxisIncrement * 50.0);

                plane = new ModelPlane(
                    new ModelPoint[]
                    {
                        new ModelPoint(wallAxis, drivePartInnerH, 1.0, insideCoord), 
                        new ModelPoint(wallAxis, drivePartOuterH, 1.0, insideCoord), 
                        new ModelPoint(wallAxis, drivePartOuterH, 1.0, outsideCoord), 
                        new ModelPoint(wallAxis, drivePartInnerH, 1.0, outsideCoord)
                    },
                    ModelAxisDirection.Top,
                    ModelPlaneVisibility.SingleSided,
                    this,
                    layer,
                    true,
                    Colors.Transparent,
                    DrawingLineStyle.Outline
                );
                plane.ShadedIntensity = 1.0;
                planes.Add(plane);
            }


            // Test Code (flashings)
            //AppendModelPlanesForOrtho_Flashings(ref Planes, DrawingController);
        }

        #endregion


        #region Opening Implementation

        protected override OpeningArgs DoNewCreateArgs()
        {
            return new RADArgs(this.Building);
        }

        protected override void DoInitCreateArgs(OpeningArgs args)
        {
            // STEP 1: Call on base functionality
                base.DoInitCreateArgs(args);

            // STEP 2: Class specific functionality
                var argsNative = Converters.CastTo<RADArgs>(args);

                argsNative.RadDefinition = this.RadDefinition;

                argsNative.DriveType = this.DriveType;
                argsNative.DrivePreference = this.DrivePreference;
                argsNative.DriveSide = this.DriveSide;
                
                argsNative.IsWindlocked = this.IsWindlocked;
        }

        public override bool ExcludesSheeting
        {
            get { return true; }
        }

        #endregion // Opening Implementation



        #region Entity Type Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("17117C9B-0A66-45F3-93A9-8C2EC3000F88");
            public static readonly Guid CMF_SCHEMAID = new Guid("33D4FF64-51C6-48F2-B30E-62DDEFB3ECA4");

            public const string CMF_CLASSNAME = "Opening.RAD";
            public const string CMF_SCHEMANAME = CMF_CLASSNAME;


            public static readonly Guid PROPID_RadDefinition = new Guid("CA12DBB2-3667-4439-B878-B1C03F990583");
            public static readonly string PROPNAME_RadDefinition = C_PROPNAME_RadDefinition;

            public static readonly Guid PROPID_WindlockIsFitted = new Guid("1982F4EB-ED09-456F-B712-22A85799C028");
            public static readonly string PROPNAME_WindlockIsFitted = C_PROPNAME_WindlockIsFitted;

            public static readonly Guid PROPID_DriveType = new Guid("FBEEAD7D-508D-433E-A791-BEBC95B61AE6");
            public static readonly string PROPNAME_DriveType = C_PROPNAME_DriveType;

            public static readonly Guid PROPID_DrivePreference = new Guid("5F3D8E9D-A36A-49EC-9125-0A2BAE55623A");
            public static readonly string PROPNAME_DrivePreference = C_PROPNAME_DrivePreference;

            public static readonly Guid PROPID_DriveSide = new Guid("028EBC74-7371-43D2-B71C-B8FDE951337D");
            public static readonly string PROPNAME_DriveSide = C_PROPNAME_DriveSide;

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new RAD(environment, args);
			}

			protected override string DoGetDefaultClassName()
			{
				return CMF_CLASSNAME;
			}



			#region Entity Storage Initialisation

			protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Property(environment)
					//{
					//    Id = PROPID_MyFloatProperty,
					//    Domain = environment.Root,
					//    Name = PROPNAME_MyFloatProperty,
					//    InitialState = ObjectInitState.New,

					//    Type = SimplePropertyType.Instance,
					//    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
					//    StorageType = PropertyStorageType.CMFStorage,
					//}.Save();

					//new Property(environment)
					//{
					//    Id = PROPID_MyEntityProperty,
					//    Domain = environment.Root,
					//    Name = PROPNAME_MyEntityProperty,
					//    InitialState = ObjectInitState.New,

					//    Type = OrderedChildEntityPropertyType.Instance,
					//    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
					//    StorageType = PropertyStorageType.CMFStorage,
					//}.Save();

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Resolv.CMF.Schema.Schema(environment)
					//{
					//    Id = CMF_SchemaId,
					//    Domain = environment.Root,
					//    Name = CMF_SchemaName,
					//    InitialState = ObjectInitState.New,

					//    Title = "xxx_Title_xxx",
					//    Description = "",

					//    PropertiesList = new[] 
					//                    {
					//                        environment.Properties[PROPID_MyFloatProperty],
					//                        environment.Properties[PROPID_MyEntityProperty],
					//                    }
					//}.Save();

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//new Class(environment)
					//{
					//    Id = CMF_ClassId,
					//    Domain = environment.Root,
					//    Name = CMF_ClassName,
					//    InitialState = ObjectInitState.New,

					//    BaseId = Entity.EntityType.CMF_CLASSID,

					//    Title = schema.Title,
					//    Description = schema.Description,
					//    EntityTypeClass = typeof(MyEntity.EntityType),

					//    SchemataList = new[]
					//                    {
					//                        environment.Schemata[CMF_SchemaId],
					//                    }
					//}.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//PropertySettings.SetDefaultPropertySettings(
					//    PROPID_MyFloatProperty,
					//    new SimplePropertySettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        Title = "xxx_Title_xxx",
					//        Description = "xxx_Description_xxx",
					//        IsUserVisible = true,
					//        IsUserEditable = true,
					//        IsReadOnly = false,
					//        IsGroupSettable = true,
					//        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
					//        //DefaultValue = null,
					//    }
					//);

					//PropertySettings.SetDefaultPropertySettings(
					//    PROPID_MyEntityProperty,
					//    new CollectionPropertySettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        Title = "xxx_Title_xxx",
					//        Description = "xxx_Description_xxx",
					//        IsUserVisible = true,
					//        IsUserEditable = true,
					//        IsReadOnly = false,
					//        IsGroupSettable = false,
					//        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
					//        MinimumItems = 1,
					//        MaximumItems = 10,
					//        //DefaultValue = null,
					//    }
					//);

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
					//ValueSettings.SetDefaultValueSettings(
					//    PROPID_MyEntityProperty,
					//    new NumericValueSettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 100000, "xxx_Label_OPTIONAL_xxx")
					//    }
					//);

					//ValueSettings.SetDefaultValueSettings(
					//    PROPID_MyEntityProperty,
					//    new EntityValueSettings(environment)
					//    {
					//        InitialState = ObjectInitState.New,
					//        AllowedClassNamesList = new[]
					//                {
					//                    MyOtherEntity.EntityType.CMF_CLASSNAME
					//                }
					//    }
					//);

				// RETURN: SUCCESS
				//return OperationResult.Success | OperationResult.DataChanged;
				return OperationResult.Success;
			}

			#endregion // Entity Storage Initialisation
        }

        #endregion //Entity Type Implementation

    }
}