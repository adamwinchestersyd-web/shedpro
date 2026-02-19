using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
    public enum OpeningSizeMode : int
    {
        UNKNOWN = 0,

        [Description("Building Default")]
        BuildingDefault = 1,
        
        [Description("Largest To Fit")]
        ToFit = 2,

        [Description("Specified Size")]
        SpecifiedSize = 3
    }


    /// <summary>
    /// Defines behaviour for fixed-size openings
    /// </summary>
    public abstract class OpeningResizable : Opening
    {
        #region Static Helper Methods

        public static readonly double MinimumSpacing = 5.0;


        /// <summary>
        /// Returns the minimum spacing (from the outside of the jamb, or the 
        /// outside of the opening if jambless) to the next anchor on the wall 
        /// (either the neighbouring opening, or the inner anchor)
        /// </summary>
        /// <param name="args"></param>
        /// <param name="end"></param>
        /// <returns></returns>
        public static double GetSpacingMin(OpeningArgs args, WallEnd end)
        {
            return args.GetJambIsRequired(end) 
                ? OpeningResizable.MinimumSpacing   // Minimum spacing from jamb outside
                : 0.0;                              // Opening may be jambless. No spacing required
        }


        /// <summary>
        /// Returns the "width" across the specified material when used as a 
        /// jamb (or opening mullion) for a resizable opening
        /// </summary>
        /// <param name="jambMaterial"></param>
        /// <returns></returns>
        public static double GetJambHSize(LinearMetal jambMaterial)
        {
            ZSectionSteel jambMaterialNative = jambMaterial as ZSectionSteel;
            if (jambMaterialNative == null || jambMaterialNative.ProfileOverallDepth == null)
                return 0.0;

            return jambMaterialNative.ProfileOverallDepth.Value;
        }

        #endregion // Static Helper Methods


        #region Instance Members

        internal const string C_PROPNAME_HeightMode = "OpeningResizable.HeightMode";
        internal const string C_PROPNAME_WidthMode = "OpeningResizable.WidthMode";

        //private const double C_MAX_HEIGHT_UNSUPPORTED = 4000.0;
        

        #region Fields

        private double _width;
        private double _height;

        private OpeningSizeMode _heightMode;
        private OpeningSizeMode _widthMode;
        private EntityPropertyValueStatus _widthModeStatus;
        private EntityPropertyValueStatus _heightModeStatus;

        #endregion // Fields


        #region Constructors

        protected OpeningResizable(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
        }

        #endregion



        #region CMF Properties

        
        public OpeningSizeMode HeightMode
        {
            get { return _heightMode; }
            set { SetSimplePropertyValue(OpeningResizable.EntityType.PROPNAME_HeightMode, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public override double Height
        {
            get { return _height; }
            set { SetSimplePropertyValue(Opening.EntityType.PROPNAME_Height, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public OpeningSizeMode WidthMode
        {
            get { return _widthMode; }
            set { SetSimplePropertyValue(OpeningResizable.EntityType.PROPNAME_WidthMode, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public override double Width
        {
            get { return _width; }
            set { SetSimplePropertyValue(Opening.EntityType.PROPNAME_Width, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public override bool IsFixedSize
        {
            get { return false; }
        }

        #endregion



        public bool GetIsEndRadFlashingCandidateAt(WallEnd openingEnd)
        {
            // STEP 1: ABORT if we cannot continue
                WallSpan wallSpan = this.ParentWallSpan;
                if (wallSpan == null)
                    return false;

                if (wallSpan.Axis != ModelAxis.Z)
                    return false;           // ER flashing only applies to openings in end walls


            // STEP 2: Get next fixed support in specified direction, and ensure there are no openings between this openign and the support
                ISupport adjacentSupport = this.GetAdjacentFixedSupport(openingEnd);
                if (adjacentSupport == null)
                {
                    return false;
                }

                if (this.GetAdjacentOpening(openingEnd) != null)
                {
                    return false;
                }

            // STEP 2: Determine whether the wall we are in stops at the specified support
                if (wallSpan.GetEndGridline(openingEnd) != adjacentSupport.SupportOriginZGridline)
                {
                    // Adjacent support is not at end of wall (wall continues past support, such 
                    // as where an awning is out beyond the corner of the shed)
                    return false;
                }

            // RETURN: TRUE, provided that the opening mullion at the specified end is optional. An optional 
            //         end mullion means that the opening is hard up against a column
            return !this.GetIsOpeningMullionRequiredAt(openingEnd);
        }




        #region Opening Implementation


        public override AutomaticYModeModel AutomaticYModeModel
        {
            get { return AutomaticYModeModel.FloorAligned; }
        }

        public override bool AutomaticYTriesToAvoidGirts
        {
            get { return false; }
        }

        public override ModelSpan AutomaticYRange
        {
            get
            {
                return new ModelSpan(
                    ModelAxis.Y,
                    this.Building.GroundPlaneMinY,
                    this.Building.RadDefaultHeight - this.Height
                );
            }
        }


        public override PropertySetResult SetDimensionLength(string name, double length, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Handle fixed dimensions
                switch (name)
                {
                    case C_DimensionName_Height:
                        // Set height mode to be manual
                        this.HeightMode = OpeningSizeMode.SpecifiedSize;
                        return SetSimplePropertyValue(Opening.EntityType.PROPNAME_Height, length, propertySetArgs);

                    case C_DimensionName_Width:
                        // Set height mode to be manual
                        this.WidthMode = OpeningSizeMode.SpecifiedSize;
                        return SetSimplePropertyValue(Opening.EntityType.PROPNAME_Width, length, propertySetArgs);
                }

            // STEP 3: Delegate to base method
                return base.SetDimensionLength(name, length, propertySetArgs);
        }

        public override void SetDimensionLocked(string name, bool locked, PropertySetArgs propSetArgs)
        {
            switch (name)
            {
                case C_DimensionName_Height:
                    this.HeightMode = (locked) ? OpeningSizeMode.SpecifiedSize : OpeningSizeMode.BuildingDefault;
                    break;

                case C_DimensionName_Width:
                    this.WidthMode = (locked) ? OpeningSizeMode.SpecifiedSize : OpeningSizeMode.ToFit;
                    break;
            }
            base.SetDimensionLocked(name, locked, propSetArgs);
        }

        public override bool IsDimensionLocked(string name)
        {
            switch (name)
            {
                case C_DimensionName_Height:
                    return (this.HeightMode == OpeningSizeMode.SpecifiedSize);
            }
            return base.IsDimensionLocked(name);
        }




        public override Flashing SideFlashingType
        {
            get
            {
                var wallSheet = this.ParentWall.SheetingProfile;
                return (wallSheet != null)
                    ? wallSheet.RADSideFlashingPart
                    : this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_RSC);       // TODO: Eliminate this default and return NULL if no wall sheet is set for parent wall
            }
        }


        public override void FormatFlashings()
        {
            foreach (var end in new WallEnd[] {WallEnd.End1, WallEnd.End2})
            {
                IWallSupport support = this.GetAdjacentFixedSupport(end) as IWallSupport;

                SheetMetal sheetProfile = (this.ParentWallSpan != null) 
                    ? this.ParentWallSpan.SheetProfile 
                    : null;


                if (this.GetIsEndRadFlashingCandidateAt(end))
                {
                    this.SetEndSideFlashingIsFitted(end, false);

                    CSectionSteel supportProfile = (support != null)
                        ? support.WallSupportProfile as CSectionSteel
                        : null;

                    Flashing part = (sheetProfile != null && supportProfile != null)
                        ? sheetProfile.GetEndRadFlashingPart(supportProfile)
                        : null;

                    this.SetEndSideFlashingPart(end, part);
                }
                else
                {
                    this.SetEndSideFlashingIsFitted(end, true);

                    Flashing part = (sheetProfile != null)
                        ? sheetProfile.RADSideFlashingPart
                        : null;

                    this.SetEndSideFlashingPart(end, part);
                }
            }
        }


        public override void FormatOpeningMullions()
        {
            // STEP 1: Add Opening Mullions (Jambs) if necessary
                FormatOpeningMullionAt(WallEnd.End1);
                FormatOpeningMullionAt(WallEnd.End2);

            // STEP 2: Refresh opening center coordinate offset depending on difference in opening 
            //         mullion sizes. This will move the opening horizontally along the wall in 
            //         either direction (end1 or end2)
                // 11-Mar-2016: D.Scott: Commented out this entire step as it was conflicting with new OpeningArgs code.

                //var end1Mullion = this.End1OpeningMullion;
                //var end2Mullion = this.End2OpeningMullion;

                //this.HCoordinateOffset = (end1Mullion != null && end2Mullion != null)
                //                             ? (end1Mullion.ProfileZedDepth - end2Mullion.ProfileZedDepth) / 2.0
                //                             : 0.0;
        }



        public bool GetIsOpeningMullionRequiredAt(WallEnd end)
        {
            // STEP 1: Determine coordinate of edge of opening, and coordinate of inside 
            //         of nearest support
                IAnchor endAnchor = Opening.GetEndAnchor(this, end, 0);
                if (endAnchor == null)
                    return true;

                double endAnchorCoordinate = Opening.GetEndAnchorCoordinate(this, end, endAnchor);
                WallCorner endAnchorCorner = endAnchor as WallCorner;
                ISupport endAnchorSupport = (endAnchorCorner != null) 
                    ? endAnchorCorner.Support 
                    : endAnchor as ISupport;
                if (endAnchorSupport == null)
                {
                    // Anchor is not a support, opening mullion cannot be optional
                    return true;
                }

                ModelVerticalRect bounds = this.GetBounds(WallBoundsType.FramingInline);
                double endCoordinate = (end == WallEnd.End2) ? bounds.HMax : bounds.HMin;

            // STEP 2: RETURN TRUE if the end anchor coordinate is more than a tolerable 
            //         distance from the edge of the opening 
                return (end == WallEnd.End2)
                    ? (endAnchorCoordinate - endCoordinate) > 1.0
                    : (endCoordinate - endAnchorCoordinate) > 1.0;
        }

        /// <summary>
        /// Creates or moves opening an Mullion (Jamb) at the specified end of 
        /// the opening and sets properties (such as the member size)
        /// </summary>
        /// <param name="end"></param>
        protected void FormatOpeningMullionAt(WallEnd end)
        {
            // STEP 1: Determine whether an Opening Mullion exists at the specified end
                var openingMullion = this.GetEndOpeningMullion(end);

            // STEP 2: Determine whether an opening mullion is required at the specified end
                var openingMullionRequired = this.GetIsOpeningMullionRequiredAt(end);

            // STEP 3: Add or Remove Opening Mullion as required
                if (openingMullion == null && openingMullionRequired)
                {
                    // Initialise a new opening mullion and add it to the opening
                    openingMullion = new OpeningMullion(this.Environment)
                                         {
                                             Domain = this.Domain,
                                             InitialState = ObjectInitState.New,
                                             Parent = this,
                                             OpeningEnd = end
                                         };

                    this.SetEndOpeningMullion(end, openingMullion);
                }

                if (openingMullion != null)
                {
                    if (openingMullionRequired)
                    {
                        // Refresh properties
                        FormatOpeningMullion(openingMullion);
                    }
                    else
                    {
                        // Remove redundant opening mullion
                        this.SetEndOpeningMullion(end, null);
                        openingMullion.Delete(false);
                    }
                }

            // END TEMP CODE - - - - - - - - - - - - - - - - - - - - - - 
        }


        /// <summary>
        /// Refresh opening mullion properties (e.g. profile size)
        /// </summary>
        /// <param name="openingMullion"></param>
        protected abstract void FormatOpeningMullion(OpeningMullion openingMullion);


        protected override ModelVerticalRect DoGetBounds(WallBoundsType boundsType, GeometryType geometryType)
        {
            // STEP 1: Call on base functionality to get basic bounds of opening
                ModelVerticalRect result = base.DoGetBounds(boundsType, geometryType);

            // STEP 2: Adjust result if "framing behind" bounds are called for. We 
            //         need to take into account the width of the side jambs, which 
            //         are Z sections that inline framing passes, while behind-framing 
            //         must avoid.
                if (boundsType == WallBoundsType.FramingBehind)
                {
                    var end1Mullion = this.End1OpeningMullion;
                    var end2Mullion = this.End2OpeningMullion;
                    var end1Padding = (end1Mullion != null) ? end1Mullion.ProfileZedDepth : 0;
                    var end2Padding = (end2Mullion != null) ? end2Mullion.ProfileZedDepth : 0;

                    result = new ModelVerticalRect(result.HAxis, result.HMin - end1Padding, result.YMin, result.Width + end1Padding + end2Padding, result.Height);
                }


            // STEP 3: Adjust result for sheeting bounds if opening is in a position where an 
            //         "End RAD" flashing should be used to cover a column.
                if (boundsType == WallBoundsType.Sheeting && this.Axis == ModelAxis.Z)
                {
                    foreach (WallEnd end in new[] { WallEnd.End1, WallEnd.End2 })
                    {
                        if (this.GetIsEndRadFlashingCandidateAt(end))
                        {
                            IAnchor endAnchor = Opening.GetEndAnchor(this, end, 0);
                            if (endAnchor == null)
                                continue;

                            //double coordinate = endAnchor.GetAnchorCoordinate(this.Axis.GetDirection(end.ToAxisIncrement()));
                            WallSectionCollection wallSpanSheetingBounds = this.ParentWallSpan.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);
                            if (end == WallEnd.End1)
                            {
                                double oldHMax = result.HMax;
                                result.HMin = wallSpanSheetingBounds.HMin;
                                result.HMax = oldHMax;      // Enlarge width, otherwise width stays constant and bounds shift "left"
                            }
                            else
                            {
                                result.HMax = wallSpanSheetingBounds.HMax;
                            }

                        }
                    }
                }

            // RETURN: Bounds
            return result;
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "Width":
                    _width = Converters.ToDouble(value);
                    return true;

                case "Height":
                    _height = Converters.ToDouble(value);
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }



        protected override void AppendModelPlanesForOrtho_SupportHorizontalFraming(GeometryType geometryType, ModelPlaneCollection planes, DrawingController drawingController, DrawingLayer layer)
        {
            // STEP 1: Call on base functionality
                base.AppendModelPlanesForOrtho_SupportHorizontalFraming(geometryType, planes, drawingController, layer);

            // STEP 2: Append RAD Header
                var building = this.Building;
                var parentWallSpan = this.ParentWallSpan;
                if (building == null || parentWallSpan == null)
                    return;

                var bounds = this.GetBounds(WallBoundsType.OpeningPart);
                var origin = new ModelPoint(
                    parentWallSpan.Axis, 
                    (parentWallSpan.Axis == ModelAxis.X) ? bounds.HMax : bounds.HMin, 
                    bounds.YMax + building.GirtBreadth / 2.0, 
                    parentWallSpan.InnerCoordinate
                );

                var headerPlanes = ModelShapes.BuildTopHatSection(this, layer, origin, bounds.HMax - bounds.HMin, building.GirtMaterial, Colors.LightGray);

                if (parentWallSpan.Axis == ModelAxis.X)
                {
                    ModelPlane.RotateOnAxis(headerPlanes, origin, ModelAxis.Y, 90);
                }
                
                planes.Add(headerPlanes);
        }



        protected override void DoInitCreateArgs(OpeningArgs args)
        {
            base.DoInitCreateArgs(args);

            var argsNative = (args as OpeningResizableArgs);
            if (argsNative != null)
            {
                argsNative.HeightMode = this.HeightMode;
                argsNative.WidthMode = this.WidthMode;
            }

            args.End1JambMaterial = this.End1OpeningMullion != null ? this.End1OpeningMullion.Profile : null;
            args.End2JambMaterial = this.End2OpeningMullion != null ? this.End2OpeningMullion.Profile : null;
        }

        #endregion // Opening Implementation



        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case C_PROPNAME_HeightMode:
                    return SetSimpleValue(ref this._heightMode, property, propertyValue, previousPropertyValue, OpeningSizeMode.UNKNOWN );

                case C_PROPNAME_WidthMode:
                    return SetSimpleValue(ref this._widthMode, property, propertyValue, previousPropertyValue, OpeningSizeMode.UNKNOWN);

                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case C_PROPNAME_HeightMode:
                    return new SimplePropertyValue(this, property, this._heightMode);

                case C_PROPNAME_WidthMode:
                    return new SimplePropertyValue(this, property, this._widthMode);

                default:
                    return base.DoGetCustomPropertyValue(property);
            }


        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case C_PROPNAME_HeightMode:
                    return this._heightModeStatus;

                case C_PROPNAME_WidthMode:
                    return this._widthModeStatus;

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }

        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case C_PROPNAME_HeightMode:
                    this._heightModeStatus = status;
                    return true;

                case C_PROPNAME_WidthMode:
                    this._widthModeStatus = status;
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }

        #endregion



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("86FB3802-1F7C-428A-9234-B70E6B15EACC");
            public static readonly Guid CMF_SCHEMAID = new Guid("5DD72B2B-57E1-4626-899B-D9303A12B69C");

            public const string CMF_CLASSNAME = "Opening.OpeningResizable";


            public static readonly string PROPNAME_WidthMode = C_PROPNAME_WidthMode;
            public static readonly Guid PROPID_WidthMode = new Guid("B853C252-E820-449A-8451-1C653E83AE44");

            public static readonly string PROPNAME_HeightMode = C_PROPNAME_HeightMode;
            public static readonly Guid PROPID_HeightMode = new Guid("6455F434-A174-4314-AB00-9468CFDB3A2C");

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                string className = (args != null && args.Class != null) ? args.Class.Name : CMF_CLASSNAME;
                throw new InvalidOperationException(String.Format("Cannot create a new entity of the type \"{0}\", because the class is abstract!", className));
            }

			protected override string DoGetDefaultClassName()
			{
				return CMF_CLASSNAME;
			}


			#region Entity Storage Initialisation

			protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
                    new Property(environment)
                    {
                        Id = PROPID_WidthMode,
                        Domain = environment.Root,
                        Name = PROPNAME_WidthMode,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.Enum,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

                    new Property(environment)
                    {
                        Id = PROPID_HeightMode,
                        Domain = environment.Root,
                        Name = PROPNAME_HeightMode,
                        InitialState = ObjectInitState.New,

                        Type = SimplePropertyType.Instance,
                        ValueType = ValueTypes.Enum,
                        StorageType = PropertyStorageType.CustomStorage,
                    }.Save();

				// RETURN: SUCCESS
				return OperationResult.Success | OperationResult.DataChanged;
			}

			protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
                    new Resolv.CMF.Schema.Schema(environment)
                    {
                        Id = CMF_SCHEMAID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        Title = "Resizable Opening Properties",
                        Description = "",

                        PropertiesList = new[] 
					    {
					        environment.Properties[PROPID_WidthMode],
					        environment.Properties[PROPID_HeightMode],
					    }
                    }.Save();

				// RETURN: SUCCESS
				return OperationResult.Success | OperationResult.DataChanged;
			}

			protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    BaseId = Opening.EntityType.CMF_CLASSID,

                    Title = "Resizable Opening",
                    Description = "Resizable openings, such as free holes and Roll-a-doors, which do not have a fixed size determined by the type of component placed in the wall (such as with windows and personal-access doors)",
                    EntityTypeClass = typeof(OpeningResizable.EntityType),
                    IsAbstract = true,

                    SchemataList = new[]
					{
					    environment.Schemata[CMF_SCHEMAID],
					}
                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

				// RETURN: SUCCESS
				return OperationResult.Success | OperationResult.DataChanged;
			}

			protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_WidthMode,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Width Is From",
                            Description = "Specifies how the width of this opening is determined. Openings may be set to automatically stretch to the widest possible size, or to use a specified size.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

                    PropertySettings.SetDefaultPropertySettings(
                        PROPID_HeightMode,
                        new SimplePropertySettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            Title = "Height Is From",
                            Description = "Specifies how the height of this opening is determined. Openings may be set to automatically stretch to the talles possible size, to use the building default door height, or to use a specified size.",
                            IsUserVisible = true,
                            IsUserEditable = true,
                            IsReadOnly = false,
                            IsGroupSettable = true,
                            DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                            //DefaultValue = null,
                        }
                    );

				// RETURN: SUCCESS
				return OperationResult.Success | OperationResult.DataChanged;
			}

			protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
                    ValueSettings.SetDefaultValueSettings(
                        PROPID_HeightMode,
                        new EnumValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            ValuesList = new NamedValue<int>[]
                                {
                                    new NamedValue<int>((int)OpeningSizeMode.SpecifiedSize, "Specified Height", "Uses the height specified by the Height property"), 
                                    new NamedValue<int>((int)OpeningSizeMode.BuildingDefault, "Building Default", "Uses the default door height specified at the Building level"), 
                                    new NamedValue<int>((int)OpeningSizeMode.ToFit, "Tallest to Fit", "Maintains the opening at the tallest possible height that will fit in the available space"), 
                                },
                            DefaultValueNative = (int)OpeningSizeMode.SpecifiedSize
                        }
                    );

                    ValueSettings.SetDefaultValueSettings(
                        PROPID_WidthMode,
                        new EnumValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            ValuesList = new NamedValue<int>[]
                            {
                                new NamedValue<int>((int)OpeningSizeMode.SpecifiedSize, "Specified Width", "Uses the width specified by the Width property"), 
                                new NamedValue<int>((int)OpeningSizeMode.ToFit, "Widest to Fit", "Maintains the opening at the widest possible width that will fit in the available space"), 
                            },
                            DefaultValueNative = (int)OpeningSizeMode.SpecifiedSize
                        }
                    );

				// RETURN: SUCCESS
				return OperationResult.Success | OperationResult.DataChanged;
			}

			#endregion // Entity Storage Initialisation
        }

        #endregion


        #region  DISCARDS

        //protected void RefreshLinkedSupports_AtEnd(WallEnd end, double zCoordinate)
        //{
        //    // STEP 1: ABORT if we are on a side wall
        //        if (this.Axis == ModelAxis.X) return;

        //    // STEP 2: Initialise variables
        //        // 2a) Get parent portal frame
        //        var portalFrame = this.ParentWall.GetWallCorner(end).PortalFrame;

        //        // 2b) Mullion Parent (Portal Frame or Awning Frame)
        //        Gridline zReferenceGridline;
        //        var mullionParent = this.Building.FindMullionParent(portalFrame, zCoordinate, out zReferenceGridline);
        //        Debug.Assert(mullionParent != null, "Mullion Parent was not found by FindMullionParent()");

        //    // STEP 3: Determine whether a linked mullion is required (i.e. is the roof tall enough to need it)
        //        double rafterHeight = mullionParent.GetMullionTopCoordinateAt(zCoordinate);
        //        bool linkedMullionRequired = rafterHeight > C_MAX_HEIGHT_UNSUPPORTED;
        //        var zOffset = zCoordinate - ((zReferenceGridline != null) ? zReferenceGridline.Coordinate : 0.0);

        //        // Determine existing linked mullion
        //        var linkedMullion = this.GetEndLinkedMullion(end);


        //        // OPTION 3a: Linked mullion needs to be created
        //        if (linkedMullionRequired && linkedMullion == null)
        //        {
        //            linkedMullion = new Mullion(this.Environment);
        //            linkedMullion.Domain = this.Domain;
        //            linkedMullion.InitialState = ObjectInitState.New;
        //            linkedMullion.SupportOriginZGridline = zReferenceGridline;
        //            linkedMullion.SupportOriginXGridline = portalFrame.GridlineX;
        //            linkedMullion.OpenFaceDirection = (end == WallEnd.End1)
        //                                            ? ModelAxisDirection.Rear
        //                                            : ModelAxisDirection.Front;
        //            linkedMullion.ZOffset = zOffset;
        //            //linkedMullion.OwnerComponent = this;
        //            this.SetEndLinkedMullion(end, linkedMullion);

        //            mullionParent.Mullions.AppendValue(linkedMullion, PropertySetArgs.SystemSpecifiedValue);
        //        }

        //        // OPTION 3b: Existing Linked mullion needs to be removed
        //        if (!linkedMullionRequired && linkedMullion != null)
        //        {
        //            mullionParent.Mullions.DeleteValue(linkedMullion, PropertySetArgs.UserSpecifiedValue);
        //            this.SetEndLinkedMullion(end, null);
        //            linkedMullion = null;
        //        }

        //    // STEP 4: Update offsets
        //        if (linkedMullion != null)
        //        {
        //            var openingMullion = this.GetEndOpeningMullion(end);
        //            double hOffset = (openingMullion != null)
        //                                 ? openingMullion.ProfileZedDepth
        //                                 : 0.0;

        //            // 4a) Z Offset
        //                linkedMullion.ZOffset = (end == WallEnd.End1)
        //                                            ? zOffset - linkedMullion.SupportZSize - hOffset
        //                                            : zOffset + hOffset;

        //            // 4b) X Offset
        //                switch (this.FaceDirection)
        //                {
        //                    case ModelAxisDirection.Left:
        //                        linkedMullion.XOffset = this.ParentWall.InnerCoordinate - this.ParentWall.AxisGridline.Coordinate;
        //                        break;

        //                    case ModelAxisDirection.Right:
        //                        linkedMullion.XOffset = (this.ParentWall.InnerCoordinate - linkedMullion.SupportXSize) - this.ParentWall.AxisGridline.Coordinate;
        //                        break;

        //                    default:
        //                        linkedMullion.XOffset = 0.0;
        //                        break;
        //                }
        //        }
        //}

        #endregion // DISCARDS


        #endregion // Instance Members
    }
}
