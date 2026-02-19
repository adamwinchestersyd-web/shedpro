using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Storage;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel.CMFSchema
{
    public class WallSupportSchema : StorageInitializer
    {
        #region Global Instance

        private static WallSupportSchema _initializer;
        public static WallSupportSchema Initializer
        {
            get { return _initializer ?? (_initializer = new WallSupportSchema()); }
        }

        #endregion // Global Instance



        #region CMF Constants

        internal const string C_PROPNAME_IntersectingFloorSections = "WallSupport.IntersectingFloorSections";

        internal const string C_PROPNAME_BottomFloorSection = "WallSupport.BottomFloorSection";
        internal const string C_PROPNAME_BottomHeight = "WallSupport.BottomHeight";
        internal const string C_PROPNAME_BottomHeightMode = "WallSupport.BottomHeightMode";



        public static readonly string CMF_SchemaName = "ForeSite.Designer.BuildingModel.WallSupport";
        public static readonly Guid CMF_SchemaId = new Guid("FA95AC8A-2599-443E-A9B3-598EC7FDA904");

        //public static readonly string PROPNAME_IntersectingFloorSections = C_PROPNAME_IntersectingFloorSections;
        //public static readonly Guid PROPID_IntersectingFloorSections = new Guid("75307C92-5312-45E6-A7CA-B85ED8D0821D");

        public static readonly string PROPNAME_BottomFloorSection = C_PROPNAME_BottomFloorSection;
        public static readonly Guid PROPID_BottomFloorSection = new Guid("3D2CD55D-F7E2-4098-BE94-8A605E388B59");

        public static readonly string PROPNAME_BottomHeight = C_PROPNAME_BottomHeight;
        public static readonly Guid PROPID_BottomHeight = new Guid("4C7396A4-B433-4A46-BD60-6793F17A21B7");

        public static readonly string PROPNAME_BottomHeightMode = C_PROPNAME_BottomHeightMode;
        public static readonly Guid PROPID_BottomHeightMode = new Guid("99BF32BE-49DF-407F-9A00-5A0D1999D62E");

        #endregion // CMF Constants



        #region Instance Members

        #region StorageInitializer Implementation

        protected override OperationResult DoInitializeProperties(StorageSchemaIdentifier version, CMFEnvironment environment)
        {
            // STEP 1: Create Objects
                new Property(environment)
                {
                    Id = PROPID_BottomFloorSection,
                    Domain = environment.Root,
                    Name = PROPNAME_BottomFloorSection,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.EntityLink,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

                new Property(environment)
                {
                    Id = PROPID_BottomHeight,
                    Domain = environment.Root,
                    Name = PROPNAME_BottomHeight,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Float,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();


                new Property(environment)
                {
                    Id = PROPID_BottomHeightMode,
                    Domain = environment.Root,
                    Name = PROPNAME_BottomHeightMode,
                    InitialState = ObjectInitState.New,

                    Type = PropertyTypes.Simple,
                    ValueType = ValueTypes.Enum,
                    StorageType = PropertyStorageType.CMFStorage,
                }.Save();

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }

        protected override OperationResult DoInitializeSchemata(StorageSchemaIdentifier version, CMFEnvironment environment)
        {
            // STEP 1: Create Objects
                new Schema(environment)
                {
                    Id = CMF_SchemaId,
                    Domain = environment.Root,
                    Name = CMF_SchemaName,
                    InitialState = ObjectInitState.New,

                    Title = "Wall Support",
                    Description = "Properties common to wall supports (columns, awning columns, mullions etc)",

                    PropertiesList = new[] 
                    {
                        environment.Properties[PROPID_BottomFloorSection],

                        environment.Properties[PROPID_BottomHeightMode],
                        environment.Properties[PROPID_BottomHeight],
                    }
                }.Save();

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }

        protected override OperationResult DoInitializeClasses(StorageSchemaIdentifier version, CMFEnvironment environment)
        {
            // RETURN: Nothing to do
            return OperationResult.Success;
        }

        protected override OperationResult DoInitializePropertySettings(StorageSchemaIdentifier version, CMFEnvironment environment)
        {
            // STEP 1: Create Objects
                //PropertySettings.SetDefaultPropertySettings(
                //    PROPID_IntersectingFloorSections,
                //    new CollectionPropertySettings(environment)
                //    {
                //        InitialState = ObjectInitState.New,

                //        Title = "Intersecting Floor Sections",
                //        Description = "Collection of floor sections that the support intersects with",
                //        IsUserVisible = true,
                //        IsUserEditable = false,
                //        IsReadOnly = false,
                //        IsGroupSettable = false,
                //    }
                //);


                PropertySettings.SetDefaultPropertySettings(
                    PROPID_BottomFloorSection,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,

                        Title = "Base Floor Section",
                        Description = "Specifies the floor section that is located under this column",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                    }
                );

                PropertySettings.SetDefaultPropertySettings(
                    PROPID_BottomHeight,
                    new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,

                        Title = "Base Height",
                        Description = "Specifies the base height of the column",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                    }
                );

            PropertySettings.SetDefaultPropertySettings(
                PROPID_BottomHeightMode,
                new SimplePropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Base Height Mode",
                        Description = "Specifies whether this mullion's base height is automatically set to the floor height, or positioned at another location.",
                        IsUserVisible = true,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,

                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                    }
                );

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }

        protected override OperationResult DoInitializeValueSettings(StorageSchemaIdentifier version, CMFEnvironment environment)
        {
            // STEP 1: Create Objects
                ValueSettings.SetDefaultValueSettings(
                    PROPID_BottomFloorSection,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedClassName = FloorSection.EntityType.CMF_CLASSNAME
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_BottomHeight,
                    new NumericValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        AllowedRange = new NumericRange(ComparisonOperator.GTE, -6000.0, ComparisonOperator.NONE, 6000.0),
                        IsOptional = true,
                        DefaultValueNative = null
                    }
                );

                ValueSettings.SetDefaultValueSettings(
                    PROPID_BottomHeightMode,
                    new EnumValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            IsOptional = false,
                            ValuesList = new[]
                                                {
                                                    new NamedValue<int>(
                                                        (int) ComponentPositionMode.Automatic,
                                                        "Floor Height",
                                                        "The base height of the mullion is automatically matched to the floor height")
                                                    ,
                                                    new NamedValue<int>(
                                                        (int) ComponentPositionMode.Specified,
                                                        "System-Specified Position",
                                                        "The base height of the mullion is managed by the system to match a height other than floor height.")
                                                    ,
                                                },
                            DefaultValueNative = (int)ComponentPositionMode.Automatic
                        }
                );

            // RETURN: Success
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion // StorageInitializer Implementation

        #endregion // Instance Members


        #region Common Functionality

        public static double GetBottomHeightEffective(IWallSupport support)
        {
            var absoluteHeight = support.BottomHeight;
            if (absoluteHeight != null)
                return absoluteHeight.Value;

            var bottomFloor = support.BottomFloorSection;
            if (bottomFloor != null)
                return bottomFloor.TopYCoordinate;

            return 0.0;
        }


        ///// <summary>
        ///// Returns a list of floor sections that "intersect" with the support. If no 
        ///// floor sections intersect with the support then NULL will be returned.
        ///// </summary>
        ///// <param name="support"></param>
        ///// <returns></returns>
        //public static IList<FloorSection> GetIntersectingFloorSections(IWallSupport support)
        //{
        //    var bld = support.Building;
        //    var floors = bld.FloorSections.ToArray<FloorSection>();

        //    return GetIntersectingSections(floors, support);
        //}


        public static IList<T> GetIntersectingSections<T>(IEnumerable<T> sections, IWallSupport support)
            where T: SectionComponent
        {
            // STEP 1: Identify all candidate (overlapped) floors
                List<T> result = null;
                foreach (var section in sections)
                {
                    if (
                        (section.LeftXCoordinate < support.SupportRightXCoordinate)
                        && (section.RightXCoordinate > support.SupportLeftXCoordinate)
                        && (section.RearZCoordinate < support.SupportFrontZCoordinate)
                        && (section.FrontZCoordinate > support.SupportRearZCoordinate)
                        )
                    {
                        if (result == null)
                            result = new List<T>(3);

                        result.Add(section);
                    }
                }

            // RETURN: Result
            return result;
        }


        public static Dictionary<Guid, T> GetIntersectingSectionsDictionary<T>(IEnumerable<T> sections, IWallSupport support)
            where T : SectionComponent
        {
            // STEP 1: Identify all candidate (overlapped) floors
                Dictionary<Guid, T> result = new Dictionary<Guid, T>();
                FillIntersectingSectionsDictionary(result, sections, support);

            // RETURN: Result
            return result;
        }


        public static void InvalidateIntersectingFloorSections(IWallSupport support)
        {
            // STEP 1: MARK intersecting floor sections as Invalid
                support.IntersectingFloorSectionsNeedsRefresh = true;
            
            // STEP 2: MARK bottom floor section (and that floor section's entire 
            //         "supports above" collection) as invalid
                InvalidateBottomFloorSection(support);
        }

        /// <summary>
        /// Refresh intersecting floor sections if required - or if forced
        /// </summary>
        /// <param name="support"></param>
        /// <param name="forceRefresh"></param>
        /// <returns>The number of intersecting floor sections (if a refresh was performed), or -1 if no refresh was performed.s</returns>
        public static int EnsureIntersectingFloorSections(IWallSupport support, bool forceRefresh = false)
        {
            // STEP 1: Check args
                if (support == null)
                {
                    throw new ArgumentNullException("support");
                }

            // STEP 2: ABORT if nothing to do
                if (!forceRefresh && !support.IntersectingFloorSectionsNeedsRefresh)
                    return -1;

                if (!support.IsRenderable)
                    return -1;

            // STEP 3: Refresh Intersecting Floor Sections Collection
                var intersectingFloorSections = new Dictionary<Guid, FloorSection>();
                var result = FillIntersectingSectionsDictionary(intersectingFloorSections, support.Building.FloorSections.GetValuesAs<FloorSection>(), support);
                support.IntersectingFloorSections = intersectingFloorSections;
            
            // STEP 4: FLAG: Up to date
                support.IntersectingFloorSectionsNeedsRefresh = false;

            // RETURN: Number of intersecting floor sections
            return result;
        }


        private static int DoEnsureIntersectingFloorSections(IWallSupport support, ref Dictionary<Guid, FloorSection> intersectingFloorSectionsField, bool forceRefresh = false)
        {
            // STEP 1: Check args
                if (support == null)
                {
                    throw new ArgumentNullException("support");
                }

            // STEP 2: ABORT if nothing to do
                if (!forceRefresh && intersectingFloorSectionsField != null && !support.IntersectingFloorSectionsNeedsRefresh)
                    return -1;

                if (!support.IsRenderable)
                    return -1;

            // STEP 3: Refresh Intersecting Floor Sections Collection
                var value = new Dictionary<Guid, FloorSection>();
                var result = FillIntersectingSectionsDictionary(value, support.Building.FloorSections.GetValuesAs<FloorSection>(), support);

            // STEP 4: Store result collection and FLAG up to date
                SetIntersectingFloorSections(support, ref intersectingFloorSectionsField, value);

            // RETURN: Number of intersecting floor sections
            return result;
        }

        public static Dictionary<Guid, FloorSection> GetIntersectingFloorSections(IWallSupport support, ref Dictionary<Guid, FloorSection> intersectingFloorSectionsField, bool forceRefresh = false)
        {
            DoEnsureIntersectingFloorSections(support, ref intersectingFloorSectionsField, forceRefresh);
            return intersectingFloorSectionsField;
        }

        public static bool SetIntersectingFloorSections(IWallSupport support, ref Dictionary<Guid, FloorSection> intersectingFloorSectionsField, Dictionary<Guid, FloorSection> value)
        {
            bool result = intersectingFloorSectionsField != value;
            intersectingFloorSectionsField = value;
            support.IntersectingFloorSectionsNeedsRefresh = value != null;

            return result;
        }


        public static void InvalidateBottomFloorSection(IWallSupport support)
        {
            support.BottomFloorSectionNeedsRefresh = true;

            if (!support.IsRenderable)
                return;

            foreach (var floorSection in support.Building.FloorSections.GetValuesAs<FloorSection>())
            {
                floorSection.InvalidateSupportsAbove();
            }
        }

        /// <summary>
        /// Refresh "floor section under support" (Bottom Floor Section)
        /// </summary>
        /// <param name="support"></param>
        /// <param name="forceRefresh"></param>
        /// <returns></returns>
        public static bool EnsureBottomFloorSection(IWallSupport support, bool forceRefresh = false)
        {
            // STEP 1: Check args
                if (support == null)
                {
                    throw new ArgumentNullException("support");
                }

            // STEP 2: ABORT if nothing to do
                if (!forceRefresh && !support.BottomFloorSectionNeedsRefresh)
                {
                    // RETURN: Cancelled
                    return false;
                }

                if (!support.IsRenderable)
                    return false;

            // STEP 3: Ensure that intersecting floor sections are up to date
                EnsureIntersectingFloorSections(support, forceRefresh);

            // STEP 4: Refresh bottom floor section property and FLAG up-to-date
                var bottomFloorSection = FindBottomFloorSection(support.IntersectingFloorSections, support);
                SetBottomFloorSection(support, bottomFloorSection);

            // RETURN: Refreshed
            return true;
        }


        public static int FillIntersectingSectionsDictionary<T>(Dictionary<Guid, T> intersectingSectionsDictionary, IEnumerable<T> sections, IWallSupport support)
            where T : SectionComponent
        {
            // STEP 1: Check args
                if (intersectingSectionsDictionary == null)
                    throw new ArgumentNullException("intersectingSectionsDictionary");

            // STEP 2: Identify all candidate (overlapped) floors
                int matchCount = 0;
                foreach (var section in sections)
                {
                    if (!section.IsRenderable)
                        continue;

                    if (
                        (section.LeftXCoordinate < support.SupportRightXCoordinate)
                        && (section.RightXCoordinate > support.SupportLeftXCoordinate)
                        && (section.RearZCoordinate < support.SupportFrontZCoordinate)
                        && (section.FrontZCoordinate > support.SupportRearZCoordinate)
                        )
                    {
                        intersectingSectionsDictionary.Add(section.Id, section);
                        matchCount++;
                    }
                }

            return matchCount;
        }


        /// <summary>
        /// Determines which floor section the support is located on top of
        /// </summary>
        /// <param name="support"></param>
        /// <returns></returns>
        public static FloorSection GetBottomFloorSection(IWallSupport support)
        {
            // STEP 1: Get existing property value
                var supportEntity = (Entity)support;
                var existingValue = supportEntity.GetSimplePropertyValue(WallSupportSchema.PROPNAME_BottomFloorSection, (FloorSection)null);
                var result = existingValue;

            // STEP 2: If result is NULL and we have not already attempted to calculate a result 
            //         and update the stored property, then perform calculation NOW
                if (result == null || support.BottomFloorSectionNeedsRefresh)
                {
                    // 2a) Get current bottom floor section
                        result = WallSupportSchema.FindBottomFloorSection(support.IntersectingFloorSections, support);

                    // 2b) Update property, notify floor section(s) and FLAG property as up to date
                        DoSetBottomFloorSection(support, result, existingValue);
                }

            // RETURN: Floor section below the support
            return result;
        }

        public static bool SetBottomFloorSection(IWallSupport support, FloorSection value)
        {
            var supportEntity = Converters.CastTo<Entity>(support, ensureNonNull: true);
            var existingValue = supportEntity.GetSimplePropertyValue(WallSupportSchema.PROPNAME_BottomFloorSection, (FloorSection)null);

            return DoSetBottomFloorSection(support, value, existingValue);
        }


        private static bool DoSetBottomFloorSection(IWallSupport support, FloorSection value, FloorSection previousValue)
        {
            // STEP 1: Abort if nothing to do
                if (value == previousValue)
                    return false;

            // STEP 2: Assign specified value, without requesting validation (we know it's a valid 
            //         value and don't want to trigger the formatter again)
                var supportEntity = Converters.CastTo<Entity>(support, ensureNonNull: true);
                supportEntity.SetSimplePropertyValue(WallSupportSchema.PROPNAME_BottomFloorSection, value, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);

            // STEP 3: Invalidate cached data in previous and new floor sections
                if (previousValue != null)
                {
                    previousValue.InvalidateSupportsAbove();
                }
                if (value != null)
                {
                    value.InvalidateSupportsAbove();
                }

            // STEP 4: FLAG that support is up to date
                support.BottomFloorSectionNeedsRefresh = false;

            // RETURN: Property changed
            return true;
        }


        /// <summary>
        /// Identify the most appropriate floor section to be considered the "base" 
        /// for the specified support. Where a support straddles two or more floor 
        /// sections, the most appropriate base will be returned. 
        /// 
        /// This will be either: the highest floor section, or the floor section 
        /// that the support overlaps most. Or the floor section with the highest 
        /// index (in case a support straddles two identical-height floor sections 
        /// perfectly evenly).
        /// </summary>
        /// <param name="intersectingFloors">Collection of floor sections that intersect with the support</param>
        /// <param name="support"></param>
        /// <returns></returns>
        public static FloorSection FindBottomFloorSection(Dictionary<Guid, FloorSection> intersectingFloors, IWallSupport support)
        {
            return FindBottomFloorSection(
                intersectingFloors != null ? intersectingFloors.Values : null,
                support
                );
        }


        /// <summary>
        /// Identify the most appropriate floor section to be considered the "base" 
        /// for the specified support. Where a support straddles two or more floor 
        /// sections, the most appropriate base will be returned. 
        /// 
        /// This will be either: the highest floor section, or the floor section 
        /// that the support overlaps most. Or the floor section with the highest 
        /// index (in case a support straddles two identical-height floor sections 
        /// perfectly evenly).
        /// </summary>
        /// <param name="intersectingFloors">Collection of floor sections that intersect with the support</param>
        /// <param name="support"></param>
        /// <returns></returns>
        public static FloorSection FindBottomFloorSection(IEnumerable<FloorSection> intersectingFloors, IWallSupport support)
        {
            // RETURN: NULL if no candidates were found
            if (intersectingFloors == null)
                return null;

            // RETURN: Most approproate candidate if multiple candidates were identified
            // result is initialised to first candidate already
            FloorSection result = null;
            double resultTop = double.NaN;
            double resultOverlap = double.NaN;
            foreach (var candidate in intersectingFloors)
            {
                // If this is our first iteration, initialise result to the first 
                // candidate. If there are additional candidates then we can perform 
                // tests below to see if they are more suitable)
                if (result == null)
                {
                    result = candidate;
                    continue;
                }

                if (double.IsNaN(resultTop))
                    resultTop = result.TopYCoordinate;

                // If candidate top height is greater than existing result, then it takes 
                // precedence.
                double candidateTop = candidate.TopYCoordinate;
                if (candidateTop > resultTop)
                {
                    result = candidate;
                    resultTop = candidateTop;
                    resultOverlap = double.NaN;
                    continue;
                }

                // If candidate top height is the same as existing result then check which 
                // floor section is overlapped more
                if (candidateTop.IsEqualToModelDimension(resultTop))
                {
                    if (double.IsNaN(resultOverlap))
                        resultOverlap = GetOverlappedArea(result, support, false);

                    double candidateOverlap = GetOverlappedArea(candidate, support, false);

                    if (
                        (candidateOverlap > resultOverlap)      // Candidate overlaps by more
                        ||
                        (
                            candidateOverlap.IsEqualToModelDimension(resultOverlap) 
                            && (candidate.Index > result.Index)) // Candidate and existing result are overlapped by the same amount (support perfectly centered on join?). Use highest index
                        )
                    {
                        // Candidate overlaps more
                        result = candidate;
                        resultTop = candidateTop;
                        resultOverlap = candidateOverlap;
                        continue;
                    }
                }

                // Candidate top height is less than existing result. Keep existing result
            }
            return result;
        }


        public static double GetOverlappedArea(FloorSection floorSection, IWallSupport support, bool returnNaNForNonOverlapped = true)
        {
            double right = Math.Min(floorSection.RightXCoordinate, support.SupportRightXCoordinate);
            double left = Math.Max(floorSection.LeftXCoordinate, support.SupportLeftXCoordinate);

            double front = Math.Min(floorSection.FrontZCoordinate, support.SupportFrontZCoordinate);
            double rear = Math.Max(floorSection.RearZCoordinate, support.SupportRearZCoordinate);

            if (right < left || front < rear)
            {
                // Items do not overlap
                return (returnNaNForNonOverlapped) ? double.NaN : -1.0;
            }

            double length = right - left;
            if (length < ModelPoint.Precision)
                length = 0.0;

            double width = front - rear;
            if (width < ModelPoint.Precision)
                width = 0.0;

            // RETURN: Area in MM2
            return length * width;
        }


        /// <summary>
        /// Invalidates all floor section associations in all wall supports
        /// </summary>
        public static void InvalidateWallSupportsIntersectingFloorSections(Building building)
        {
            var wallSupports = GetBuildingWallSupports(building);
            foreach (var support in wallSupports)
            {
                InvalidateIntersectingFloorSections(support);
            }
        }

        /// <summary>
        /// Invalidates the bottom floor section link in all wall supports
        /// </summary>
        public static void InvalidateWallSupportsBottomFloorSections(Building building)
        {
            var wallSupports = GetBuildingWallSupports(building);
            foreach (var support in wallSupports)
            {
                InvalidateBottomFloorSection(support);
            }
        }


        //public static IDictionary<Guid, IWallSupport> GetBuildingWallSupportsDictionary(Building building)
        //{
        //    var result = new Dictionary<Guid, IWallSupport>(building.Frames.Count + building.WallCorners.Count);

        //    // STEP 1: Include all columns and awning columns
        //        foreach (var frame in building.Frames.GetValuesAs<PortalFrame>())
        //        {
        //            var rearSupport = frame.RearSupport as IWallSupport;
        //            if (rearSupport != null)
        //                result.Add(rearSupport.Id, rearSupport);

        //            var frontSupport = frame.FrontSupport as IWallSupport;
        //            if (frontSupport != null)
        //                result.Add(frontSupport.Id, frontSupport);

        //            var rearAwningSupport = (frame.RearAwningFrame != null)
        //                ? frame.RearAwningFrame.Support as IWallSupport
        //                : null;
        //            if (rearAwningSupport != null)
        //                result.Add(rearAwningSupport.Id, rearAwningSupport);

        //            var frontAwningSupport = (frame.FrontAwningFrame != null)
        //                ? frame.FrontAwningFrame.Support as IWallSupport
        //                : null;
        //            if (frontAwningSupport != null)
        //                result.Add(frontAwningSupport.Id, frontAwningSupport);

        //            foreach (var mullion in frame.Mullions.GetValuesAs<Mullion>())
        //            {
        //                result.Add(mullion.Id, mullion);
        //            }
        //        }

        //    // STEP 2: Include opening mullions
        //        foreach (var wall in building.Walls.GetValuesAs<Wall>())
        //        {
        //            foreach (var opening in wall.Openings.GetValuesAs<Opening>())
        //            {
        //                var end1OpeningMullion = opening.End1OpeningMullion;
        //                if (end1OpeningMullion != null)
        //                    result.Add(end1OpeningMullion.Id, end1OpeningMullion);

        //                var end2OpeningMullion = opening.End2OpeningMullion;
        //                if (end2OpeningMullion != null)
        //                    result.Add(end2OpeningMullion.Id, end2OpeningMullion);

        //                // Linked mullions will have been picked up in previous block (iterating over portal frames)
        //            }
        //        }


        //    return result;
        //}

        /// <summary>
        /// Builds a list of all wall supports in a building
        /// </summary>
        /// <param name="building"></param>
        /// <returns></returns>
        public static IList<IWallSupport> GetBuildingWallSupports(Building building)
        {
            var result = new List<IWallSupport>(building.Frames.Count + building.WallCorners.Count);

            // STEP 1: Include all columns, awning columns and mullions
                foreach (var frame in building.Frames.GetValuesAs<PortalFrame>())
                {
                    // 1a) Add main portal frame mullions
                    foreach (var mullion in frame.Mullions.GetValuesAs<Mullion>())
                    {
                        result.Add(mullion);
                    }

                    // 1b) Add portal frame column, awning column and awning mullions in Front and Rear directions
                    foreach (var direction in new ModelAxisDirection[] { ModelAxisDirection.Rear, ModelAxisDirection.Front })
                    {
                        // Add Portal Frame Column
                        var frameSupport = frame.GetSupport(direction) as IWallSupport;
                        if (frameSupport != null)
                            result.Add(frameSupport);

                        // Get awning frame?
                        var awningFrame = frame.GetAwningFrame(direction);
                        if (awningFrame == null)
                            continue;

                        // Add Awning Frame Column
                        var awningSupport = awningFrame.Support as IWallSupport;
                        if (awningSupport != null)
                            result.Add(awningSupport);

                        // Add awning frame mullions
                        foreach (var mullion in awningFrame.Mullions.GetValuesAs<Mullion>())
                        {
                            result.Add(mullion);
                        }
                    }
                }

            // STEP 2: Include opening mullions
                foreach (var wall in building.Walls.GetValuesAs<Wall>())
                {
                    foreach (var opening in wall.Openings.GetValuesAs<Opening>())
                    {
                        var end1OpeningMullion = opening.End1OpeningMullion;
                        if (end1OpeningMullion != null)
                            result.Add(end1OpeningMullion);

                        var end2OpeningMullion = opening.End2OpeningMullion;
                        if (end2OpeningMullion != null)
                            result.Add(end2OpeningMullion);

                        // Linked mullions will have been picked up in previous block (iterating over portal frames)
                    }
                }

            // RETURN: All wall supports in building
            return result;
        }


        #endregion
    }
}
