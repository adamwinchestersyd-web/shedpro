using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{

    #region Supporting Types

    public enum WallBoundsType : int
    {
        // WARNING: WallSectionCollectionCache uses an argument of this type, along with an argument 
        //          of type GeometryType to form a "key" by adding the integer values of the two enums 
        //          together. It is vital that this Enum does not contain the same int values for its 
        //          members as GeometryType!

        //[Description("Wall Sheeting")]
        Sheeting = 0x10000,

        //[Description("Sheeting with Holes")]
        //SheetingWithHoles = 0x20000,

        FramingInline = 0x40000,            // Returns available bounds for framing in line with girts
        FramingBehind = 0x80000,            // Returns available bounds for framing that attaches to the rear of a wall (e.g. intermediate mullions).
        
        OpeningPart = 0x100000,              // Returns bounds for opening part inside opening assembly (i.e. window, pa door (minus jambs), or RAD door curtain opening)
        RadAssembly = 0x200000                // Returns bounds available for entire RAD (including drum)
    }

    public enum WallSectionYPosition
    {
        Lower = 1,
        Upper = 2
    }


    public interface IWallParentStructure : IComponent
    {
        PortalFrame LeftBoundingPortalFrame { get; }
        PortalFrame RightBoundingPortalFrame { get; }

        /// <summary>
        /// Returns TRUE if this parent structure contains any walls - even walls that 
        /// pass through the structure (i.e. walls not wholy contained within the structure). 
        /// A parent structure is also considered to "contain" a wall even if one end of a 
        /// wall meets the edge of the component
        /// </summary>
        bool ContainsWalls { get; }

        /// <summary>
        /// Returns a set of wall sections that describe the "bounds" for wall sheeting under the structure. The 
        /// wall sections represent the largest wall possible underneath the structure, and will 
        /// extend from the floor (or ground) up to the roofline (or under the purlins for internal walls).
        /// <para>This returns the largest possible wall bounds at the specified position - across the entire structure!</para>
        /// <para> No attempt is made to calculate bounds for a specific wall, since it is the Wall and WallCorner classes' responsibility to 
        /// calculate where sheeting and framing for a particular wall will start / stop along the horizontal.
        /// </para>
        /// </summary>
        /// <param name="boundsType">The type of wall bounds being requested. May be Sheeting, or Framing. Sheeting can often extend further than framing, so two bounds are possible</param>
        /// <param name="geometryType"> </param>
        /// <param name="axis">Axis parallel to the wall being queried (i.e. X axis for End Wall, and Z axis for side wall)</param>
        /// <param name="axisGridline">Gridline on the axis perpendicular to the wall axis, determining the position "forwards and backwards" for the wall. I.e. a Z gridline for side walls, and X gridline for end walls</param>
        /// <param name="axisGridlineOffset">An offset specifying where the back of the wall sheeting is located relative to the gridline. Expressed as a positive or negative number in the direction of axis coordinates.</param>
        /// <param name="wallFaceDirection">The face direction for the wall (i.e. Left or Right for end walls, Front or Rear for side walls)</param>
        /// <returns></returns>
        WallSectionCollection GetWallBoundsAvailable(WallBoundsType boundsType, GeometryType geometryType, ModelAxis axis, Gridline axisGridline, double axisGridlineOffset, ModelAxisDirection wallFaceDirection);

        /// <summary>
        /// Event raised when wall bounds have changed and walls need to be refreshed
        /// </summary>
        event EventHandler WallParentStructureBoundsChanged;
    }


    public enum WallAlignment : int 
    {
        UNSPECIFIED = 0,

        /// <summary>
        /// The wall girts are fixed to the outside of its supporting columns and/or mullions
        /// </summary>
        Outside = 1,

        /// <summary>
        /// The wall girts are fixed between the supporting columns and/or mullions using angle 
        /// connectors so that the outside edge of the girts are flush with the sides of the 
        /// columns/mullions. The wall sheeting therefore touches the supporting columns/mullions 
        /// (rather than being set 60+mm out from them)
        /// </summary>
        Flush = 2
    }

    public enum WallEnd : int
    {
        NONE = 0,
        End1 = 1,
        End2 = 2
    }

    public enum WallJuction
    {
        NONE = 0,
        Cross,              // +
        TEnd1,              // |- or T
        TEnd2               // -| or ⊥
        //T_SideWallEnd1,     // |-
        //T_SideWallEnd2,     // -|
        //T_EndWallEnd1,      // T
        //T_EndWallEnd2       // ⊥
    }

    public enum PlanDisplayMode
    {
        Visible,
        Ghosted,
        Hidden
    }


    /// <summary>
    /// Comparer used to compare two walls along the same axis. The wall that begins at 
    /// the lowest gridline index, or finishes at the lowest gridline index (if both 
    /// walls begin at the same gridline) will be the "lesser" Wall.
    /// </summary>
    public class WallHorizontalComparer : IComparer<Wall> 
    {
        private static WallHorizontalComparer _instance;

        public static WallHorizontalComparer Instance
        {
            get { return _instance ?? (_instance = new WallHorizontalComparer()); }
        }


        private WallHorizontalComparer()
        {
        }


        #region Implementation of IComparer<in Wall>

        public int Compare(Wall x, Wall y)
        {
            if (x.Axis != y.Axis)
                throw new ArgumentException("Walls on different axes cannot be compared");

            if (x.End1Gridline == null || x.End2Gridline == null || y.End1Gridline == null || y.End2Gridline == null)
                throw new ArgumentException("Walls must have valid gridline references in order to be compared");

            if (x.End1Gridline.Index < y.End1Gridline.Index)
                return -1;

            if (x.End1Gridline.Index > y.End1Gridline.Index)
                return 1;

            // End1Gridline index is equal for both walls. RETURN comparison 
            // of End2 gridline
            return x.End2Gridline.Index.CompareTo(y.End2Gridline.Index);

        }

        #endregion
    }


    #endregion // Supporting Types





    /// <summary>
    /// Base class for wall (either side walls or "peaked" end walls)
    /// </summary>
    public abstract class Wall : DimensionedComponent, IAnchor
    {
        /// <summary>
        /// Specifies the number of combinations of wall bounds types and geometry types that are possible. Caches will be initialised to contain this many cached results.
        /// </summary>
        internal const int C_WALLBOUNDSTYPESCOUNT = 6;

        internal const double C_EndWallTopAsSuppliedExtra = 20.0;




        #region Static Helper Methods

        private static void _validateBuilding(Building building, string methodName)
        {
            if (building == null)
            {
                throw new ArgumentNullException("building", String.Format("Wall.{0}() expects building reference to be a valid building", methodName));
            }

            if (!building.IsInitialized)
            {
                throw new ArgumentException(String.Format("Wall.{0}() expects building reference to be a valid building. Building must be initialised", methodName), "building");
            }
        }



        ///// <summary>
        ///// Returns a list of all wall supports along the portal frame (mullions and columns/awning columns)
        ///// </summary>
        ///// <returns></returns>
        //public IList<IWallSupport> GetWallSupports(PortalFrame frame)
        //{
        //    if (frame == null)
        //    {
        //        throw new ArgumentNullException("frame");
        //    }


        //    List<IWallSupport> result = new List<IWallSupport>(frame.Mullions.Count + 4);

        //    bool frontAwningColumnProcessed = false;
        //    bool frontColumnProcessed = false;
        //    bool rearColumnProcessed = false;
        //    bool rearAwningColumnProcessed = false;

        //    foreach (Mullion mullion in frame.Mullions.GetValuesAs<Mullion>())
        //    {
        //        if (mullion.SupportOriginZGridline == null)
        //            continue;

        //        if (mullion.SupportOriginZGridline.Index)
        //        {
                    
        //        }
        //    }


        //}


        /// <summary>
        /// Tests the specified gridline intersection and returns the "fixed" wall 
        /// support that exists there (if any). Fixed wall supports are supports that 
        /// cannot be moved. i.e: Mullions at wall intersections (wallcorners).
        /// </summary>
        /// <param name="gridline1"></param>
        /// <param name="gridline2"></param>
        /// <returns>Fixed wall support (e.g. column, or mullion attached to wall corner) at gridline intersection -or- NULL if no fixed wall support is located at the gridline intersection</returns>
        public static IWallSupport GetFixedWallSupport(Gridline gridline1, Gridline gridline2)
        {
            if (gridline1 == null)
                throw new ArgumentNullException("gridline1");
            if (gridline2 == null)
                throw new ArgumentNullException("gridline2");
            var building = gridline1.Building;

            // STEP 1: Convert ambiguous gridline parameters into X and Z gridline references
                Gridline gridlineX, gridlineZ;
                Grid.DetermineXandZGridline(gridline1, gridline2, out gridlineX, out gridlineZ);

            // STEP 2: First check if there's an existing wall corner on the cross section
                WallCorner wallCorner;
                if (building.WallCorners.TryGetValueAs<WallCorner>(WallCorner.GetKey(gridline1, gridline2), out wallCorner)) 
                {
                    // RETURN: Support for WallCorner (situated at gridline intersection)
                    return wallCorner.Support;
                }

            // STEP 3: Check for other types of support at the gridline intersections
                PortalFrame frame = PortalFrame.FindPortalFrameUsingGridlineX(gridlineX);
                if (frame == null) return null;

                if (gridlineZ == building.GridlineCenter)
                    return null;

                if (gridlineZ == building.GridlineRear)
                    return frame.RearSupport as Column;

                if (gridlineZ == building.GridlineFront)
                    return frame.FrontSupport as Column;

                //Check for awning Column
                Awning rearAwning = frame.GetAwning(ModelAxisDirection.Rear);
                if (rearAwning != null && gridlineZ == rearAwning.GridlineOuter)
                    return frame.RearAwningFrame.Support as AwningColumn;

                Awning frontAwning = frame.GetAwning(ModelAxisDirection.Front);
                if (frontAwning != null && gridlineZ == frontAwning.GridlineOuter)
                    return frame.FrontAwningFrame.Support as AwningColumn;

            // RETURN: NOT FOUND
            return null;
        }


        /// <summary>
        /// Returns an enumeration of all user relocatable walls of a specified type. An 
        /// optional axis parameter can further limit the results to only side, or 
        /// end walls. An optional wall face direction parameter can filter results 
        /// based on the direction the sheeting faces.
        /// </summary>
        /// <typeparam name="TWall"></typeparam>
        /// <param name="building"> </param>
        /// <param name="userRelocatableOnly"></param>
        /// <param name="nonUserRelocatableOnly"></param>
        /// <param name="wallAxis"></param>
        /// <param name="wallFaceDirection"></param>
        /// <returns></returns>
        public static IEnumerable<TWall> GetWalls<TWall>(Building building, bool userRelocatableOnly = false, bool nonUserRelocatableOnly = false, ModelAxis wallAxis = ModelAxis.NONE, ModelAxisDirection wallFaceDirection = ModelAxisDirection.NONE) 
            where TWall : Wall
        {
            // STEP 1: Validate arguments
                _validateBuilding(building, "GetWalls");

            // STEP 2: Search for walls
                foreach (Wall wall in building.Walls.GetValuesAs<Wall>())
                {
                    // Skip walls that are not user relocatable (if requested)
                    if (userRelocatableOnly && !wall.IsUserRelocatable) 
                        continue;

                    // Skip walls that are user relocatable (if requested)
                    if (nonUserRelocatableOnly && !wall.IsUserRelocatable)
                        continue;

                    var result = wall as TWall;
                    if (result == null) continue;

                    // If optional axis parameter is supplied, ensure that result wall is 
                    // oriented the correct way.
                    if ((wallAxis != ModelAxis.NONE) && (wallAxis != wall.Axis)) 
                        continue;

                    // If optional wall face direction parameter is provided, ensure that 
                    // the result wall faces the desired way.
                    if ((wallFaceDirection != ModelAxisDirection.NONE) && (wall.WallFaceDirection != wallFaceDirection))
                        continue;

                    yield return result;
                }
        }

        /// <summary>
        /// Returns TRUE if there are any outward facing walls on the specified side of the main building
        /// </summary>
        /// <param name="building"> </param>
        /// <param name="side"></param>
        /// <returns></returns>
        public static bool BuildingHasOutsideWallOnSide(Building building, ModelAxisDirection side)
        {
            // STEP 1: Validate arguments
                _validateBuilding(building, "BuildingHasOutsideWallOnSide");

            // STEP 2: Determine which gridline to search
                Gridline axisGridline;
                Gridline gridline1;
                Gridline gridline2;
                switch (side)
                {
                    case ModelAxisDirection.Front:
                        axisGridline = building.GridlineFront;
                        gridline1 = building.GridlineLeft;
                        gridline2 = building.GridlineRight;
                        break;

                    case ModelAxisDirection.Rear:
                        axisGridline = building.GridlineRear;
                        gridline1 = building.GridlineLeft;
                        gridline2 = building.GridlineRight;
                        break;

                    case ModelAxisDirection.Left:
                        axisGridline = building.GridlineLeft;
                        gridline1 = building.GridlineRear;
                        gridline2 = building.GridlineFront;
                        break;

                    case ModelAxisDirection.Right:
                        axisGridline = building.GridlineRight;
                        gridline1 = building.GridlineRear;
                        gridline2 = building.GridlineFront;
                        break;

                    default:
                        throw new ArgumentOutOfRangeException("side");
                }

            // STEP 3: Search along edge gridline for wall(s)
                List<Wall> walls = Wall.GetWallsAlongAxis(building, axisGridline, gridline1, gridline2, ComponentInterferenceTestType.IntersectsComponent);
                foreach (var wall in walls)
                {
                    if (wall.WallFaceDirection == side)
                        return true;
                }

            // RETURN: NO side walls along side
            return false;
        }

        /// <summary>
        /// Returns TRUE if the building contains any walls matching the specified criteria
        /// </summary>
        /// <typeparam name="TWall"></typeparam>
        /// <param name="building"> </param>
        /// <param name="userRelocatableOnly"></param>
        /// <param name="nonUserRelocatableOnly"></param>
        /// <param name="wallAxis"></param>
        /// <param name="wallFaceDirection"></param>
        /// <returns></returns>
        public static bool BuildingHasWalls<TWall>(Building building, bool userRelocatableOnly = false, bool nonUserRelocatableOnly = false, ModelAxis wallAxis = ModelAxis.NONE, ModelAxisDirection wallFaceDirection = ModelAxisDirection.NONE)
            where TWall : Wall
        {
            // STEP 1: Validate arguments
                _validateBuilding(building, "BuildingHasWalls");

            // STEP 2: RETURN TRUE on first wall found by GetWalls enumerator
                foreach (TWall item in GetWalls<TWall>(building, userRelocatableOnly, nonUserRelocatableOnly, wallAxis, wallFaceDirection))
                {
                    return true;
                }

            // RETURN: NOT FOUND
            return false;
        }



        /// <summary>
        /// Gets a collection of all vertical coordinate ranges occupied by wall(s) in the spcecified building
        /// </summary>
        /// <param name="building"></param>
        /// <param name="boundsType"></param>
        /// <param name="geometryType"></param>
        /// <returns></returns>
        public static ModelSpanCollection GetWallVerticalRanges(Building building, WallBoundsType boundsType = WallBoundsType.Sheeting, GeometryType geometryType = GeometryType.AsConstructed)
        {
            // STEP 1: Validate arguments
                _validateBuilding(building, "GetWallVerticalRanges");

            // STEP 2: Initialise result collection
                var result = new ModelSpanCollection(ModelAxis.Y);

            // STEP 3: Get vertical "range" of every wall in the building
                //var openingYSpans = new ModelSpanCollection(ModelAxis.Y);
                foreach (var wall in building.Walls.GetValuesAs<Wall>())
                {
                    if (!wall.IsWallInitialized) 
                    {
                        continue;  // Skip uninitialised walls
                    }

                    ModelSpan wallYSpan = wall.GetYBounds(boundsType, geometryType);
                    result.Union(wallYSpan);
                }

            return result;
        }


        /// <summary>
        /// Returns a collection of walls that run along a particular axis gridline. One or two intersecting 
        /// gridlines can be specified as bounds to the query, thereby restricting the results to only those 
        /// walls that fit entirely within the bounds.
        /// </summary>
        /// <param name="building"> </param>
        /// <param name="axisGridline"></param>
        /// <param name="gridline1"></param>
        /// <param name="gridline2"></param>
        /// <param name="testType">Type of test operation to perform. EnclosesComponent means that returned walls must fit entirely within the specified gridlines. IntersectsComponent requires that the matching walls enter into the space between the two gridlines and IntersectsOrAbutsComponent will also return walls that touch one of the two gridlines (but are otherwise outside of the gridline range) </param>
        /// <param name="wallFaceDirection">Optionally, specify a wall face direction being sought - walls facing other directions will be excluded from the result</param>
        /// <returns></returns>
        public static List<Wall> GetWallsAlongAxis(Building building, Gridline axisGridline, Gridline gridline1 = null, Gridline gridline2 = null, ComponentInterferenceTestType testType = ComponentInterferenceTestType.IntersectsComponent, ModelAxisDirection wallFaceDirection = ModelAxisDirection.NONE)
        {
            // STEP 1: Validate arguments
                _validateBuilding(building, "GetWallsAlongAxis");

            // STEP 2: Get Walls along axis
                List<Wall> result = new List<Wall>();
                FillWallsAlongAxis(building, result, axisGridline, gridline1, gridline2, testType, wallFaceDirection);

            return result;
        }


        /// <summary>
        /// Returns a collection of walls that run past (and optionally also walls that start or end) 
        /// at a particular intersection of gridlines.
        /// </summary>
        /// <param name="building"> </param>
        /// <param name="gridline1"></param>
        /// <param name="gridline2"></param>
        /// <param name="includeAbuttingWalls"></param>
        /// <returns></returns>
        public static List<Wall> GetWallsAt(Building building, Gridline gridline1, Gridline gridline2, bool includeAbuttingWalls = true)
        {
            // STEP 1: Validate arguments
                _validateBuilding(building, "GetWallsAt");

            // STEP 2: Ensure that gridlines are on different axes
                Gridline gridlineX; Gridline gridlineZ;
                Grid.DetermineXandZGridline(gridline1, gridline2, out gridlineX, out gridlineZ);

            // STEP 3: Determine test type to use
                ComponentInterferenceTestType testType = (includeAbuttingWalls)
                                                             ? ComponentInterferenceTestType.IntersectsOrAbutsComponent
                                                             : ComponentInterferenceTestType.IntersectsComponent;

            // STEP 4: Find walls along Z and X axes
                List<Wall> result = new List<Wall>();
                FillWallsAlongAxis(building, result, gridlineX, gridlineZ, gridlineZ, testType);
                FillWallsAlongAxis(building, result, gridlineZ, gridlineX, gridlineX, testType);

            // RETURN: List of walls that pass through the specified intersection 
            //         and (optionally) walls that start or end at the intersection
            return result;
        }


        /// <summary>
        /// Either: tests to see if at least one wall is on the axis / optionally between the 
        /// specified perpendicular gridlines - or - populates a collection with all walls 
        /// that match the criteria.
        /// </summary>
        /// <param name="building"> </param>
        /// <param name="resultWalls">If non null then matching walls are appended to the collection. If null, then this method will test only that at least one wall matches the criteria</param>
        /// <param name="axisGridline"></param>
        /// <param name="gridline1"></param>
        /// <param name="gridline2"></param>
        /// <param name="testType"></param>
        /// <param name="wallFaceDirection">Optionally, specify a wall face direction being sought - walls facing other directions will be excluded from the result</param>
        /// <returns></returns>
        public static bool FillWallsAlongAxis(Building building, List<Wall> resultWalls, Gridline axisGridline, Gridline gridline1, Gridline gridline2, ComponentInterferenceTestType testType, ModelAxisDirection wallFaceDirection = ModelAxisDirection.NONE)
        {
            // STEP 1: Validate arguments
                _validateBuilding(building, "FillWallsAlongAxis");

                if (axisGridline == null)
                    throw new ArgumentNullException("axisGridline");

                switch (axisGridline.Axis)
                {
                    case ModelAxis.X:
                    case ModelAxis.Z:
                        break;
                    default:
                        throw new ArgumentException("axisGridline must be on the X or Z axis only");
                }


                if (wallFaceDirection != ModelAxisDirection.NONE && !wallFaceDirection.IsSingleHorizontalDirection())
                {
                    throw new ArgumentException("Wall Face Direction must be a single direction only, or NONE to allow walls facing any direction", "wallFaceDirection");
                }

            bool result = false;

            if ((gridline1 != null && axisGridline.Axis == gridline1.Axis) ||
                (gridline2 != null && axisGridline.Axis == gridline2.Axis))
                throw new ArgumentException("axis Gridline must be perpendicular to end gridlines");

            //Ensure start always before end in sequence
            Gridline start = gridline1;
            Gridline end = gridline2;
            if (gridline1 != null && gridline2 != null && gridline1.Index >= gridline2.Index)
            {
                start = gridline2;
                end = gridline1;
            }


            // Option to find only relevent walls. Probably more complicated / lesser performance than iterating over all walls
            // ------------------------
            //var wallCornerGridlineProperty = (axisGridline.Axis == ModelAxis.X) 
            //    ? this.Environment.Properties[WallCorner.EntityType.PROPID_GridlineX]
            //    : this.Environment.Properties[WallCorner.EntityType.PROPID_GridlineZ];

            //IList<EntityReferenceInfo> wallCorners;
            //if (axisGridline.References.GetReferencesByProperty(wallCornerGridlineProperty, out wallCorners) == 0)
            //    return rtnWalls;

            //foreach (var cornerReference in wallCorners)
            //{
            //    var wallCorner = cornerReference.SourceEntity as WallCorner;
            //    if (wallCorner == null)
            //        continue;

            //    var wall = wallCorner.GetWalls()
            //    // Would need to get collection of walls in high and low direction, then check we haven't already found any of those walls via a previous corner.
            //}


            foreach(Wall wall in building.Walls.GetValuesAs<Wall>())
            {
                if (wall.AxisGridline != axisGridline) 
                    continue;

                if (wallFaceDirection != ModelAxisDirection.NONE && wallFaceDirection != wall.WallFaceDirection)
                    continue;


                if (start != null && end != null)
                {
                    // OPTION 1: "Between these gridlines" condition
                    switch (testType)
                    {
                        case ComponentInterferenceTestType.IntersectsComponent:
                            if (wall.End2Gridline.Index > start.Index && wall.End1Gridline.Index < end.Index)
                            {
                                if (resultWalls == null)
                                    return true;

                                result = true;
                                resultWalls.Add(wall);
                            }
                            break;

                        case ComponentInterferenceTestType.IntersectsOrAbutsComponent:
                            if (wall.End2Gridline.Index >= start.Index && wall.End1Gridline.Index <= end.Index)
                            {
                                if (resultWalls == null)
                                    return true;

                                result = true;
                                resultWalls.Add(wall);
                            }
                            break;

                        case ComponentInterferenceTestType.EnclosesComponent:
                            if (wall.End2Gridline.Index <= end.Index && wall.End1Gridline.Index >= start.Index)
                            {
                                if (resultWalls == null)
                                    return true;

                                result = true;
                                resultWalls.Add(wall);
                            }
                                
                            break;

                        case ComponentInterferenceTestType.EnclosedByComponent:
                            if (wall.End2Gridline.Index >= end.Index && wall.End1Gridline.Index <= start.Index)
                            {
                                if (resultWalls == null)
                                    return true;

                                result = true;
                                resultWalls.Add(wall);
                            }

                            break;
                    }


                }
                else if (start != null)
                {
                    // OPTION 2: "After this gridline" condition
                    if (
                        ((testType == ComponentInterferenceTestType.IntersectsOrAbutsComponent) && (wall.End2Gridline.Index >= start.Index))
                        ||
                        (wall.End2Gridline.Index > start.Index)
                        )
                    {
                        if (resultWalls == null)
                            return true;

                        result = true;
                        resultWalls.Add(wall);  
                    }
                        
                }
                else if (end != null)
                {
                    // OPTION 3: "Before this gridline" condition
                    if (
                        ((testType == ComponentInterferenceTestType.IntersectsOrAbutsComponent) && (wall.End1Gridline.Index <= end.Index))
                        ||
                        (wall.End1Gridline.Index < end.Index)
                        )
                    {
                        if (resultWalls == null)
                            return true;

                        result = true;
                        resultWalls.Add(wall);
                    }
                }

                else
                {
                    // OPTION 4: No conditions - add all walls on the gridlines
                    if (resultWalls == null)
                        return true;

                    result = true;
                    resultWalls.Add(wall);
                }
                    
            }

            return result;
        }


        /// <summary>
        /// Returns a collection of walls that run along a particular axis gridline, sorted in a two-level 
        /// structure of contiguous walls. The outer list contains "sets" of walls that are connected 
        /// end-to-end.
        /// </summary>
        /// <param name="building"> </param>
        /// <param name="axisGridline"></param>
        /// <param name="gridline1"></param>
        /// <param name="gridline2"></param>
        /// <returns></returns>
        public static List<List<Wall>> GetWallsAlongAxisGroupedAndSorted(Building building, Gridline axisGridline, Gridline gridline1 = null, Gridline gridline2 = null)
        {
            // STEP 1: Validate arguments
                _validateBuilding(building, "GetWallsAlongAxisGroupedAndSorted");

            // STEP 2: Get total walls collection
                List<Wall> walls = GetWallsAlongAxis(building, axisGridline, gridline1, gridline2) as List<Wall>;

            // STEP 3: Pre-sort the walls collection into "horizontal order"
                walls.Sort(WallHorizontalComparer.Instance);

                List<List<Wall>> result = new List<List<Wall>>();

            // STEP 4: Group sorted walls into a collection of contiguous "chains", sorted in order 
            //         of "left to right" on starting position.
                List<Wall> resultSet = new List<Wall>();
                result.Add(resultSet);

                Wall wallPrev = null;

                int i = 0;
                while (walls.Count > 0)
                {
                    // If we have reached the end of the source list then add the current 
                    // (working) set to the result, re-initialise working set, move back to 
                    // the beginning of the source collection
                    if (i >= walls.Count)
                    {
                        if (resultSet.Count > 0)
                        {
                            resultSet = new List<Wall>();
                            result.Add(resultSet);
                        }
                        i = 0;
                        wallPrev = null;
                    }

                    // Fetch next wall from the source collection
                    var wall = walls[i];

                    // If we are beginning a "set", or we have found a wall that follows on 
                    // from the previous wall in the set, then "move" this wall from the source collection.
                    if ((wallPrev == null) || (wallPrev.End2Gridline.Index == wall.End1Gridline.Index))
                    {
                        walls.RemoveAt(i);
                        resultSet.Add(wall);
                        wallPrev = wall;

                        continue;   // Remain at this index for next iteration
                    }

                    // If we have not identified an interesting wall, move to the 
                    // next wall in the source collection
                    i++;
                }

            // RETURN: Sorted + Grouped collection of walls
            return result;
        }


        

        #endregion // Static Helper Methods


        #region Instance Members

        #region Field and Constant Declarations

        protected int _index;
        protected OrderedChildEntityPropertyValue _girts;

        protected ModelAxisDirection _wallFaceDirection;

        private WallSpan _wallSpan;

        protected double? _topHeight;
        protected double? _bottomHeight;

        private WallCorner _end1WallCorner;
        private WallCorner _end2WallCorner;

        private double _end1SheetOffset;
        private double _end2SheetOffset;

        private double _end1GirtOffset;
        private double _end2GirtOffset;

        private OrderedCollectionPropertyValue _parentStructures;

        private WallSectionCollectionCache _wallBoundsAvailable;
        private WallSectionCollectionCache _wallBounds;

        #endregion


        #region Events

        public event EventHandler CachedDataInvalidated;

        #endregion


        #region Constructors

        /// <summary>
        /// Constructor for use by sub-classes. Sub-classes must specify a 
        /// default domain and CMF Entity Class name for use if no class is 
        /// specified (via the args) by the caller.
        /// </summary>
        /// <param name="environment">Environment to instantiate the new Entity within</param>
        /// <param name="defaultDomainId">Domain element of the class name, for use if no other class is named in the InitArgs (or they are absent)</param>
        /// <param name="defaultClassName">Name element of the class name, for use if no other class is named in the InitArgs (or they are absent)</param>
        /// <param name="args">Optional EntityInitArgs containing specific initialisation instructions</param>
        protected Wall(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion


        #region Bounding Gridline Properties

        public override bool DoGetHasBoundingXGridlines(ComponentBoundsType boundsType)
        {
            return true;
        }

        public override bool DoGetHasBoundingZGridlines(ComponentBoundsType boundsType)
        {
            return true;
        }

        public override bool DoGetHasBoundingYGridlines(ComponentBoundsType boundsType)
        {
            return true;
        }


        protected override Gridline DoGetLeftBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Axis == ModelAxis.X ? this.End1Gridline : this.AxisGridline;
        }
        protected override Gridline DoGetRightBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Axis == ModelAxis.X ? this.End2Gridline : this.AxisGridline;
        }

        protected override Gridline DoGetRearBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Axis == ModelAxis.Z ? this.End1Gridline : this.AxisGridline;
        }
        protected override Gridline DoGetFrontBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Axis == ModelAxis.Z ? this.End2Gridline : this.AxisGridline;
        }

        protected override Gridline DoGetBottomBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Building.GridlineApex;
        }
        protected override Gridline DoGetTopBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.Building.GridlineBottom;
        }


        #endregion



        /// <summary>
        /// Returns the effective height (from highest point of top edge to 
        /// lowest point of bottom edge) of the wall, for the given bounds type.
        /// </summary>
        /// <param name="boundsType"></param>
        /// <returns></returns>
        public double GetWallHeightEffective(WallBoundsType boundsType, GeometryType geometryType)
        {
            var yRange = this.GetYBounds(boundsType, geometryType);
            return yRange.Length;
        }


        #region Bounding Coordinate Implementation

        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            switch (direction)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:

                    if (direction.GetAxis() == this.Axis)
                    {
                        return (direction.GetAxisIncrement() == ModelAxisIncrement.Up)
                                   ? this.End2HCoordinate
                                   : this.End1HCoordinate;   
                    } 
                    else
                    {
                        return (direction == this.WallFaceDirection)
                            ? this.OuterCoordinate
                            : this.InnerCoordinate;                        
                    }

                case ModelAxisDirection.Bottom:
                    return this.BottomHeightCoordinate;

                case ModelAxisDirection.Top:
                    return this.TopHeightCoordinate;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        #endregion // Bounding Coordinate Implementation


        #region Component Implementation

        public abstract string TitlePrefix { get; }

        public int GetIndex()
        {
            if (this.Building == null)
                return -1;

            return this.Building.Walls.IndexOf(this);
        }

        protected override string DoGetTitle()
        {
            var end1Corner = this.End1WallCorner;
            var end2Corner = this.End2WallCorner;

            string end1Code = end1Corner != null ? end1Corner.GetCode() : "(?)";
            string end2Code = end2Corner != null ? end2Corner.GetCode() : "(?)";

            string titleBase = String.Format("{0} {1}-{2}", TitlePrefix, end1Code, end2Code);

            int index = 1;
            var walls = this.Building.Walls.ToArray<Wall>();
            string title = titleBase;
            while (true)
            {
                bool matched = false;
                foreach (var wall in walls)
                {
                    if (wall.Title == title)
                    {
                        if (wall == this)
                        {
                            return title;
                        }

                        index++;
                        title = String.Concat(titleBase, " #", index.ToString(CultureInfo.InvariantCulture));
                        matched = true;
                        break;
                    }
                }

                if (!matched)
                {
                    return title;
                }
            }

        }

        #endregion // Component Implementation


        public override string ToString()
        {
            var result = new StringBuilder();
            result.Append("{");

            result.Append(this.GetType().Name);

            result.Append(": Axis Gridline=");
            ToStringAppendGridlineDetails(result, this.AxisGridline);

            result.Append(", End 1 Gridline=");
            ToStringAppendGridlineDetails(result, this.End1Gridline);

            result.Append(", End 2 Gridline=");
            ToStringAppendGridlineDetails(result, this.End2Gridline);

            result.Append("}");

            return result.ToString();
        }

        protected void ToStringAppendGridlineDetails(StringBuilder result, Gridline gridline)
        {
            if (gridline != null)
            {
                result.Append(gridline.GridAxis);
                result.Append(gridline.Index);
                result.Append(" (");
                result.Append(gridline.Coordinate);
                result.Append(" )");
            }
            else
            {
                result.Append("(NONE)");
            }
        }


        #region Properties

        /// <summary>
        /// Offset down from the roof of the building that keeps profile of the
        /// roof angle
        /// </summary>
        public double TopProfileOffset
        {
            get;
            set;
        }

        public int Index
        {
            get { return _index; }
            set { _index = value; }
        }




        /// <summary>
        /// Maintains a collection of links to parent structures (main shed, awnings etc) that 
        /// the wall passes through. This collection is refreshed on certain property changes 
        /// (ends, end gridlines etc). Changes in the parent structures are watched and trigger 
        /// refreshes of this wall.
        /// </summary>
        public OrderedCollectionPropertyValue ParentStructures
        {
            get { return _parentStructures; }
            protected set
            {
                if (!CollectionPropertyValue.AssignCollectionPropertyValueWithEvents(
                    ref _parentStructures,
                    value,
                    changeHandler: null,
                    registrationHandler: _parentStructures_ItemRegistering,
                    unregistrationHandler: _parentStructures_ItemUnregistering,
                    broadcastEventsOnCollectionChange: true
                    )
                )
                    return;     // Value has not changed

                // ParentStructures Value has changed. Flush cache!
                this.InvalidateCachedData();
            }
        }

        void _parentStructures_ItemUnregistering(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            var parentStructure = Converters.CastTo<IWallParentStructure>(e.Value, "Wall Parent does not implement IWallParentStructure. Cannot un-register parent");
            var parentEntity = Converters.CastTo<Entity>(e.Value);

            parentEntity.EntityPropertyChanged -= OnParentStructurePropertyChanged;
            parentStructure.WallParentStructureBoundsChanged -= new EventHandler(OnWallParentStructureBoundsChanged);
        }



        void _parentStructures_ItemRegistering(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            var parentStructure = Converters.CastTo<IWallParentStructure>(e.Value, "Wall Parent does not implement IWallParentStructure. Cannot register parent");
            var parentEntity = Converters.CastTo<Entity>(e.Value);

            parentEntity.EntityPropertyChanged -= OnParentStructurePropertyChanged;                     // Ensure only one copy of our event listener is attached
            parentStructure.WallParentStructureBoundsChanged -= OnWallParentStructureBoundsChanged;     // Ensure only one copy of our event listener is attached

            parentEntity.EntityPropertyChanged += OnParentStructurePropertyChanged;
            parentStructure.WallParentStructureBoundsChanged += OnWallParentStructureBoundsChanged;
        }




        /// <summary>
        /// Property specifying which direction the face (lined) side of the wall is
        /// oriented. For Side Walls, this can be Front or Rear. For End Walls, this 
        /// can be Left or Right.
        /// </summary>
        public virtual ModelAxisDirection WallFaceDirection
        {
            get { return _wallFaceDirection; }
            set
            {
                // STEP 1: Validate value
                    // TODO: Move this code into a value policy somewhere (when CMF validation + formatter framework available)
                    var valueAxis = value.GetAxis();
                    if ((valueAxis != ModelAxis.X && valueAxis != ModelAxis.Z) || (valueAxis == this.Axis)) 
                    {
                        throw new ArgumentOutOfRangeException(
                            "value",
                            (
                                (this.Axis == ModelAxis.X)
                                ? "Invalid face direction for this wall. Valid values are Front or Rear"
                                : "Invalid face direction for this wall. Valid values are Left or Right"
                            )
                        );
                    }
                    
                // STEP 2: Abort if nothing to do
                    if (_wallFaceDirection == value) 
                        return;

                // STEP 3: Store Value
                    _wallFaceDirection = value;

                // STEP 4: Invalidate cached data on property change
                if (!this.IsReading)
                {
                    this.InvalidateCachedData();
                }
            }
        }

        /// <summary>
        /// <para>
        /// Reference to the material type for sheeting profile.
        /// </para>
        /// <para>
        /// To be implemented late in phase 1 - or possibly in phase 2
        /// </para>
        /// </summary>
        public SheetMetal SheetingProfile {
            get { return this.Building.WallSheetingProfile; }
        }

        /// <summary>
        /// <para>
        /// Reference to the "finish" (e.g. ZincAlum, or Colourbond - Green) of the 
        /// wall sheeting.
        /// </para>
        /// <para>
        /// To be implemented late in phase 1 - or possibly in phase 2
        /// </para>
        /// </summary>
        public MetalFinish SheetingFinish {
            get { return this.Building.WallSheetingFinish; }
        }


        /// <summary>
        /// Specifies the corner at the first end of the wall.
        /// </summary>
        public WallCorner End1WallCorner
        {
            get { return _end1WallCorner; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_End1Corner, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// Specifies the corner at the second end of the wall.
        /// </summary>
        public WallCorner End2WallCorner
        {
            get { return _end2WallCorner; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_End2Corner, value, PropertySetArgs.UserSpecifiedValue); }
        }

        public abstract WallAlignment WallAlignment //VIRTUAL PROPERTY
        { get; set; }

        protected virtual void DoSetWallCorner(ref WallCorner endToSet, WallCorner otherEnd, WallCorner value)
        {
            // STEP 1: Abort if nothing to do
                if (endToSet == value) return;

                if(otherEnd == value && otherEnd != null)
                    throw new ArgumentException("Wall cannot begin and end on the same wall corner","value");

            // STEP 2: Unsubscribe from previous value's events
                WallCorner prev = endToSet;
                if (endToSet != null)
                {
                    endToSet.EntityPropertyChanged -= OnWallCornerPropertyChanged;
                    endToSet.AnchorPositionChanged -= OnWallCornerPositionChanged;
                }

            // STEP 3: Store value
                endToSet = value;

            // STEP 4: Subscribe to current value's events
                if (endToSet != null)
                {
                    endToSet.EntityPropertyChanged += OnWallCornerPropertyChanged;
                    endToSet.AnchorPositionChanged += OnWallCornerPositionChanged;
                }

            // STEP 5: Update the wall corner with wall (this)
                if(prev != null)
                    prev.InvalidateModel();

                if(endToSet != null)
                    endToSet.InvalidateModel();

            // STEP 6: FLAG changed / invalidate cached data
                if (!this.IsReading)
                {
                    InvalidateCachedData();
                }
        }

        public void SetWallCorner(WallEnd end, WallCorner wallCorner)
        {
            switch (end)
            {
                case WallEnd.End1:
                    this.End1WallCorner = wallCorner;
                    break;
                case WallEnd.End2:
                    this.End2WallCorner = wallCorner;
                    break;
                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        public WallCorner GetWallCorner(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.End1WallCorner;
                case WallEnd.End2:
                    return this.End2WallCorner;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        public Gridline GetEndGridline(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.End1Gridline;
                case WallEnd.End2:
                    return this.End2Gridline;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }            
        }


        /// <summary>
        /// Returns the direction that the specified end of the wall points
        /// </summary>
        /// <param name="end"></param>
        /// <returns></returns>
        public ModelAxisDirection GetEndDirection(WallEnd end)
        {
            // STEP 1: Validate argument
                if (end != WallEnd.End1 && end != WallEnd.End2)
                    throw new ArgumentOutOfRangeException("end");

            // STEP 2: RETURN direction
            switch (this.Axis)
            {
                case ModelAxis.X:
                    return (end == WallEnd.End1)
                        ? ModelAxisDirection.Left
                        : ModelAxisDirection.Right;

                case ModelAxis.Z:
                    return (end == WallEnd.End1)
                        ? ModelAxisDirection.Rear
                        : ModelAxisDirection.Front;

                default:
                    throw new InvalidOperationException("Opening does not specify a valid axis");
            }
        }



        /// <summary>
        /// Positive value "expands" the wall, while negative value "shrinks"
        /// </summary>
        public double End1SheetOffset
        {
            get { return _end1SheetOffset; }
            set
            {
                if (_end1SheetOffset == value) return;

                _end1SheetOffset = value;

                if (!this.IsReading)
                {
                    InvalidateCachedData();
                }
            }
        }

        /// <summary>
        /// Positive value "expands" the wall, while negative value "shrinks"
        /// </summary>
        public double End2SheetOffset
        {
            get { return _end2SheetOffset; }
            set
            {
                if (_end2SheetOffset == value) 
                    return;

                _end2SheetOffset = value;

                if (!this.IsReading)
                {
                    InvalidateCachedData();    
                }
            }
        }

        /// <summary>
        /// Positive value "expands" the wall, while negative value "shrinks"
        /// </summary>
        public double End1GirtOffset
        {
            get { return _end1GirtOffset; }
            set
            {
                if (_end1GirtOffset == value) 
                    return;

                _end1GirtOffset = value;

                if (!this.IsReading)
                {
                    InvalidateCachedData();
                }
            }
        }

        /// <summary>
        /// Positive value "expands" the wall, while negative value "shrinks"
        /// </summary>
        public double End2GirtOffset
        {
            get { return _end2GirtOffset; }
            set
            {
                if (_end2GirtOffset == value) 
                    return;

                _end2GirtOffset = value;

                if (!this.IsReading)
                {
                    InvalidateCachedData();
                }
            }
        }

        /// <summary>
        /// Null value indicates the maximum allowed height under parent structure,
        /// numeric value is an absolute height.
        /// </summary>
        public double? TopHeight
        {
            get { return _topHeight; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_TopHeight, value, PropertySetArgs.UserSpecifiedValue); }
        }

        /// <summary>
        /// Null value indicates the minimum allowed height under parent structure (i.e. in contact with ground),
        /// numeric value is an absolute height.
        /// </summary>
        public virtual double? BottomHeight
        {
            get { return _bottomHeight; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_BottomHeight, value, PropertySetArgs.UserSpecifiedValue);}
        }

        /// <summary>
        /// Effective coordinate of top of wall "rectangle". This is intersected with the 
        /// bounds of the building to form an actual wall plane, so this coordinate may 
        /// not necessarily be the true top of the wall (that can only be determined by 
        /// generating the WallSections and finding the maximum Y coordinate)
        /// </summary>
        public double TopHeightCoordinate
        {
            get { return ResolveTopHeightCoodinate(this._topHeight, this.Building); }
        }

        public static double ResolveTopHeightCoodinate(double? topHeight, Building building)
        {
            if (topHeight != null)
                return topHeight.Value;

            if (building != null)
                return building.RoofApexHeight;

            return 10000.0;
        }


        /// <summary>
        /// Effective coordinate of bottom of wall "rectangle". This is intersected with the 
        /// bounds of the building (i.e. the floor underneath) to form an actual wall plane, 
        /// so this coordinate may not necessarily be the true bottom of the wall:
        /// (that can only be determined by generating the WallSections and finding the 
        /// minimum Y coordinate)
        /// </summary>
        public double BottomHeightCoordinate
        {
            get { return ResolveBottomHeightCoodinate(this._bottomHeight, this.Building); }
        }

        public static double ResolveBottomHeightCoodinate(double? bottomHeight, Building building)
        {
            if (bottomHeight != null)
                return bottomHeight.Value;

            if (building != null)
                return building.GroundPlaneMinY;

            return 0.0;
        }


        /// <summary>
        /// <para>
        /// Reference to material used for flashing around openings in this wall
        /// </para>
        /// <para>
        /// To be implemented in phase 2, or late in phase 1
        /// </para>
        /// </summary>
        public Entity OpeningFlashing
        {
            get;
            set;
        }

        /// <summary>
        /// <para>
        /// Reference to finish used on flashing around openings in this wall 
        /// (e.g. ZincAlum, Colorbond - Green)
        /// </para>
        /// <para>
        /// To be implemented in phase 2, or late in phase 1
        /// </para>
        /// </summary>
        public Entity OpeningFlashingFinish
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets a value that indicates whether the wall will be visible, or can be interacted with by the user.
        /// </summary>
        public virtual PlanDisplayMode PlanDisplayMode
        {
            get { return PlanDisplayMode.Visible; }
        }



        public WallSpan WallSpan
        {
            get { return this._wallSpan; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_WallSpan, value, PropertySetArgs.SystemSpecifiedValue); }
        }
        protected void SetWallSpan(WallSpan value)
        {
            this._wallSpan = value;
        }

        /// <summary>
        /// Gets the minimum and maximum Y coordinates for the wall (the Y coordinates 
        /// of the "bounding box" that would enclose the wall).
        /// </summary>
        /// <param name="boundsType"></param>
        /// <returns></returns>
        public ModelSpan GetYBounds(WallBoundsType boundsType, GeometryType geometryType)
        {
            var wallSections = this.GetWallBounds(boundsType, geometryType);
            return new ModelSpan(ModelAxis.Y, wallSections.YMin, wallSections.YMax);
        }


        /// <summary>
        /// Gets the minimum and maximum heights available across the plane where the wall resides
        /// </summary>
        public ModelSpan WallBoundsAvailableYSpan
        {
            get
            {
                if (_wallBoundsAvailableYSpan == null)
                {
                    var bounds = this.GetWallBoundsAvailable(WallBoundsType.Sheeting, GeometryType.AsConstructed);
                    _wallBoundsAvailableYSpan = new ModelSpan(ModelAxis.Y, bounds.YMin, bounds.YMax);
                }

                return _wallBoundsAvailableYSpan.Value;
            }
        }
        private ModelSpan? _wallBoundsAvailableYSpan;
        private AssociativeChildEntityPropertyValue _openings;


        /// <summary>
        /// Gets the bounds within which the wall must reside - based on the "shape"
        /// of the wall's parent structures along its plane.
        /// </summary>
        public WallSectionCollection GetWallBoundsAvailable(WallBoundsType wallBoundsType, GeometryType geometryType)
        {
            return WallSectionCollectionCache.GetWallBounds(ref _wallBoundsAvailable, wallBoundsType, geometryType, this.DoGetWallBoundsAvailableFromParentStructures);
        }



        /// <summary>
        /// Gets the bounds of this wall
        /// </summary>
        public WallSectionCollection GetWallBounds(WallBoundsType wallBoundsType, GeometryType geometryType)
        {
            return WallSectionCollectionCache.GetWallBounds(ref this._wallBounds, wallBoundsType, geometryType, this.DoGetWallBounds);
        }



        public override bool IsRenderable
        {
            get { return base.IsRenderable && this.IsWallInitialized; }
        }

        /// <summary>
        /// Returns TRUE if the basic details of the wall have been set (corner 
        /// references, building reference etc)
        /// </summary>
        public bool IsWallInitialized
        {
            get { return this.Building != null && this.End1Gridline != null && this.End2Gridline != null && this.AxisGridline != null; }
        }

        #endregion



        public PropertySetResult SetSheetingOffset(WallEnd wallEnd, double offset, PropertySetArgs propertySetArgs = PropertySetArgs.UserSpecifiedValue)
        {
            if (wallEnd != WallEnd.End1 && wallEnd != WallEnd.End2)
                throw new ArgumentOutOfRangeException("wallEnd");

            string propertyName = wallEnd == WallEnd.End1
                                      ? EntityType.PROPNAME_End1SheetOffset
                                      : EntityType.PROPNAME_End2SheetOffset;

            return this.SetSimplePropertyValue(propertyName, offset, propertySetArgs);
        }

        public PropertySetResult SetGirtOffset(WallEnd wallEnd, double offset, PropertySetArgs propertySetArgs = PropertySetArgs.UserSpecifiedValue)
        {
            if (wallEnd != WallEnd.End1 && wallEnd != WallEnd.End2)
                throw new ArgumentOutOfRangeException("wallEnd");

            string propertyName = wallEnd == WallEnd.End1
                                      ? EntityType.PROPNAME_End1GirtOffset
                                      : EntityType.PROPNAME_End2GirtOffset;

            return this.SetSimplePropertyValue(propertyName, offset, propertySetArgs);
        }


        #region Component Deletion

        protected override bool DoGetIsThisRemovable()
        {
            return true;
        }

        protected override IList<Component> DoGetRemovalCascadedTargets()
        {
            return this.Openings.ToArrayOf<Component>();
        }

        protected override Resolv.CMF.Commanding.Command DoGetThisRemovalCommand()
        {
            return new WallRemoveCommand("Remove Wall", "", this.Building, this.Name, PropertySetArgs.SystemSpecifiedValue);
        }

        #endregion // Component Deletion

        #region Derived Properties

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Do not allow Null values for WallSpan property. If necessary create and link a new WallSpan!
                if (e.Property != null && !this.IsReading)
                {
                    switch (e.Property.Name)
                    {
                        case EntityType.PROPNAME_WallSpan:
                            var eNative = e as SimplePropertyChangedArgs;
                            if ((eNative != null) && (eNative.NewValue == null || eNative.NewValue.Value == null))
                            {
                                this.RefreshWallSpan(this.Building);
                            }
                                

                            return;     // Swallow event and wait for code to re-enter on refresh of wall span

                        case EntityType.PROPNAME_TopHeight:
                        case EntityType.PROPNAME_BottomHeight:
                            if (!this.IsReading)
                            {
                                InvalidateCachedData();
                            }
                            break;
                    }
                }

            // STEP 2: Call on base implementation to RAISE event
                base.OnEntityPropertyChanged(e);

        }


        public abstract double End1HCoordinate { get; }

        public abstract double End2HCoordinate { get; }

        /// <summary>
        /// The coordinate on Axis, where the Girt 'meets' the support
        /// </summary>
        public abstract double InnerCoordinate { get; }

        /// <summary>
        /// The coordinate where the Girt 'meets' the back of the sheeting
        /// </summary>
        public abstract double OuterCoordinate { get; }

        /// <summary>
        /// The "outside" of the wall sheeting, ie where the tallest part of the
        /// sheeting profile extrudes from the girt.
        /// </summary>
        public abstract double SheetingOuterCoordinate { get; }


        /// <summary>
        /// All openings linked to this wall
        /// </summary>
        public AssociativeChildEntityPropertyValue Openings
        {
            get
            {
                return _openings;
            }
            set
            {
                CollectionPropertyValue.AssignCollectionPropertyValueWithEvents(ref _openings, value, null, this.OnOpeningsItemRegistered, this.OnOpeningsItemUnregistered, true);
            }
        }

        private void OnOpeningsItemUnregistered(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            Opening value = e.Value as Opening;
            if (value == null)
                return;

            value.EntityPropertyChanged -= this.OnOpeningEntityPropertyChanged;
        }

        private void OnOpeningsItemRegistered(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            Opening value = e.Value as Opening;
            if (value == null)
                return;

            value.EntityPropertyChanged -= this.OnOpeningEntityPropertyChanged;
            value.EntityPropertyChanged += this.OnOpeningEntityPropertyChanged;
        }

        private void OnOpeningEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            switch (e.Property.Name)
            {
                case Opening.C_PROPNAME_End1SideFlashingIsFitted:
                case Opening.C_PROPNAME_End2SideFlashingIsFitted:
                    this.InvalidateCachedData(false, false, false);
                    break;
            }
        }


        /// <summary>
        /// Returns a sorted collection of openings for each pair of anchors. This is 
        /// used primarily by the Add opening tool to generate insertion points for 
        /// additional openings
        /// </summary>
        public OpeningsByAnchorsCollection GetOpeningsByAnchors()
        {
            return new OpeningsByAnchorsCollection(this.Openings.GetValuesAs<Opening>());
        }


        /// <summary>
        /// Returns an array of openings in this wall sorted in ascending horizontal order
        /// </summary>
        public Opening[] GetOpeningsSorted()
        {
            var result = this.Openings.ToArray<Opening>();
            Array.Sort(result);   // TODO: Replace Opening's IComparable implementation with an IComparer that accepts a WallBoundsType argument                    

            return result;
        }




        //public AssociativeChildEntityPropertyValue Openings
        //{
        //    get { return _openings; }
        //    protected set
        //    {
        //        if (
        //            !CollectionPropertyValue.AssignCollectionPropertyValueWithEvents(
        //                ref _openings, 
        //                value, 
        //                changeHandler: _openings_CollectionPropertyChange, 
        //                registrationHandler:OnOpeningsItemRegistered, 
        //                unregistrationHandler:OnOpeningsItemUnregistered, 
        //                broadcastEventsOnCollectionChange:true
        //            )
        //          )
        //        {
        //            return;
        //        }
                    
        //        this.InvalidateOpeningsCachedData();
        //    }
        //}
        //private AssociativeChildEntityPropertyValue _openings;


        //private void OnOpeningsItemUnregistered(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        //{
        //    Opening opening = e.Value as Opening;
        //    if (opening != null)
        //    {
        //        opening.EntityPropertyChanged -= new EntityPropertyChangedEventHandler(OnOpeningEntityPropertyChanged);
        //    }
        //}



        //private void OnOpeningsItemRegistered(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        //{
        //    Opening opening = e.Value as Opening;
        //    if (opening != null)
        //    {
        //        opening.EntityPropertyChanged -= new EntityPropertyChangedEventHandler(OnOpeningEntityPropertyChanged);
        //        opening.EntityPropertyChanged += new EntityPropertyChangedEventHandler(OnOpeningEntityPropertyChanged);
        //    }
        //}


        //private void _openings_CollectionPropertyChange(PropertyValue sender, CollectionPropertyChangedArgs collectionPropertyChangedArgs)
        //{
        //    this.InvalidateOpeningsCachedData();
        //}

        //private void OnOpeningEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        //{
        //    switch (e.Property.Name)
        //    {
        //        case Opening.C_PROPNAME_End1AnchorLinks:
        //        case Opening.C_PROPNAME_End2AnchorLinks:
        //        case Opening.C_PROPNAME_NextOpening:
        //        case Opening.C_PROPNAME_PreviousOpening:
        //            this.InvalidateOpeningsCachedData();
        //            break;
        //    }
        //}


        

        //private void InvalidateOpeningsCachedData()
        //{
        //    _openingsByAnchors = null;
        //    _openingsSorted = null;
        //}

        ///// <summary>
        ///// Returns a sorted collection of openings for each pair of anchors. This is 
        ///// used primarily by the Add opening tool to generate insertion points for 
        ///// additional openings
        ///// </summary>
        //public OpeningsByAnchorsCollection OpeningsByAnchors
        //{
        //    get
        //    {
        //        if (_openingsByAnchors == null)
        //            _openingsByAnchors = new OpeningsByAnchorsCollection(this.Openings.GetValuesAs<Opening>());

        //        return _openingsByAnchors;
        //    }
        //}
        //private OpeningsByAnchorsCollection _openingsByAnchors;


        ///// <summary>
        ///// Returns an array of openings in this wall sorted in ascending horizontal order
        ///// </summary>
        //public Opening[] OpeningsSorted
        //{
        //    get 
        //    { 
        //        if (_openingsSorted == null)
        //        {
        //            this._openingsSorted = this.Openings.ToArray<Opening>();
        //            Array.Sort(this._openingsSorted);   // TODO: Replace Opening's IComparable implementation with an IComparer that accepts a WallBoundsType argument                    
        //        }


        //        return _openingsSorted;
        //    }
        //}
        //private Opening[] _openingsSorted;



        public abstract Gridline AxisGridline { get; }

        public abstract Gridline End1Gridline { get; }

        public abstract Gridline End2Gridline { get; }

        public abstract bool IsUserRelocatable { get; }

        public abstract bool IsSplittable { get; }


        /// <summary>
        /// Because we use '0' value for TopHeight property to indicate "Whatever the tallest possible"
        /// under IWallParentStructure, we need to supply this derived property to get the actual "tallest possible
        /// Y coordinate".
        /// </summary>
        public double ActualTopHeight
        {
            get
            {
                var bounds = this.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);
                return bounds.YMax;
            }
        }

        public double GetHCoordinate(WallEnd end, WallBoundsType wallBoundsType)
        {
            switch (wallBoundsType)
            {
                case WallBoundsType.Sheeting:
                    return GetSheetingHCoordinate(end);
                case WallBoundsType.FramingInline:
                    return GetFramingHCoordinate(end);
                default:
                    throw new ArgumentOutOfRangeException("wallBoundsType");
            }
        }


        public double GetSheetingHCoordinate(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.End1SheetingHCoordinate;
                case WallEnd.End2:
                    return this.End2SheetingHCoordinate;
                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        public double End1SheetingHCoordinate
        {
            get { return End1HCoordinate - End1SheetOffset; }
        }

        public double End2SheetingHCoordinate
        {
            get { return End2HCoordinate + End2SheetOffset; }
        }


        public double GetFramingHCoordinate(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.End1FramingHCoordinate;
                case WallEnd.End2:
                    return this.End2FramingHCoordinate;
                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        public double End1FramingHCoordinate
        {
            get { return End1HCoordinate - End1GirtOffset; }
        }

        public double End2FramingHCoordinate
        {
            get { return End2HCoordinate + End2GirtOffset; }
        }

        #endregion



        #region ViewModel Generation

        private ModelPlane[] _getModelPlanesForPlan(DrawingLayer layer, DrawingLineStyle outlineStyle, DrawingLineStyle thickOutlineStyle)
        {
            const int COL_HMinFraming = 0;
            const int COL_HMinSheeting = 1;
            const int COL_HMaxFraming = 2;
            const int COL_HMaxSheeting = 3;

            // STEP 1: Determine location of all breaks in the wall
                var openings = this.GetOpeningsSorted();

                var hCoordinates = new double[openings.Length + 1, 4];
                hCoordinates[0, COL_HMinFraming] = this.End1FramingHCoordinate;
                hCoordinates[0, COL_HMinSheeting] = this.End1SheetingHCoordinate;
                int idx = 0;


                foreach (Opening opening in openings)
                {
                    var openingBoundsFraming = opening.GetBounds(WallBoundsType.FramingInline);
                    var openingBoundsSheeting = opening.GetBounds(WallBoundsType.Sheeting);

                    if (
                        openingBoundsFraming.HMin <= hCoordinates[idx, COL_HMinFraming] || 
                        openingBoundsSheeting.HMin <= hCoordinates[idx, COL_HMinSheeting]
                        )
                    {
                        // opening overlaps previous opening. Adjust beginning of new span 
                        // to "end" of this span, and then move to next span
                        hCoordinates[idx, COL_HMinFraming] = openingBoundsFraming.HMax;
                        hCoordinates[idx, COL_HMinSheeting] = openingBoundsSheeting.HMax;
                        continue; // skip opening
                    }

                    // Append coordinates for end of current span, taking us to the 
                    // "beginning" of the current opening
                    hCoordinates[idx, COL_HMaxFraming] = openingBoundsFraming.HMin;
                    hCoordinates[idx, COL_HMaxSheeting] = openingBoundsSheeting.HMin;

                    // Begin a new span
                    idx++;
                    hCoordinates[idx, COL_HMinFraming] = openingBoundsFraming.HMax;
                    hCoordinates[idx, COL_HMinSheeting] = openingBoundsSheeting.HMax;
                }

                // End the last span
                hCoordinates[idx, 2] = this.End2FramingHCoordinate;
                hCoordinates[idx, 3] = this.End2SheetingHCoordinate;

            // STEP 2: Build planes for each of the spans
                int spanCount = idx;
                var result = new ModelPlane[spanCount + 1];
                for (idx = 0; idx <= spanCount; idx++)
                {
                    result[idx] = _getModelPlaneForPlanSection(
                        layer,
                        hCoordinates[idx, COL_HMinFraming],
                        hCoordinates[idx, COL_HMinSheeting],
                        hCoordinates[idx, COL_HMaxFraming],
                        hCoordinates[idx, COL_HMaxSheeting],
                        outlineStyle,
                        thickOutlineStyle
                        );
                }

            // RETURN: A collection of model planes for the curent wall
            return result;
        }

        private ModelPlane _getModelPlaneForPlanSection(DrawingLayer layer, double hMinFraming, double hMinSheeting, double hMaxFraming, double hMaxSheeting, DrawingLineStyle outlineStyle, DrawingLineStyle thickOutlineStyle)
        {
            // STEP 1: Initialise variables
                double x1 = Axis == ModelAxis.X ? hMinFraming : OuterCoordinate;
                double x2 = Axis == ModelAxis.X ? hMaxFraming : OuterCoordinate;
                double x3 = Axis == ModelAxis.X ? hMaxFraming : InnerCoordinate;
                double x4 = Axis == ModelAxis.X ? hMinFraming : InnerCoordinate;

                double z1 = Axis == ModelAxis.Z ? hMinFraming : OuterCoordinate;
                double z2 = Axis == ModelAxis.Z ? hMaxFraming : OuterCoordinate;
                double z3 = Axis == ModelAxis.Z ? hMaxFraming : InnerCoordinate;
                double z4 = Axis == ModelAxis.Z ? hMinFraming : InnerCoordinate;


            // STEP 2: Determine stack order in plan
                double yPlane = this.IsUserRelocatable ? -100.0 : -110.0;
                double yLines = this.IsUserRelocatable ? -99.0 : -109.0;


            // STEP 2: Generate the plane
                var plane = new ModelPlane(
                    new ModelPoint[] {
                        new ModelPoint(x1, yPlane, z1),
                        new ModelPoint(x2, yPlane, z2),
                        new ModelPoint(x3, yPlane, z3),
                        new ModelPoint(x4, yPlane, z4)
                    },
                    ModelAxisDirection.Top, 
                    ModelPlaneVisibility.SingleSided,
                    this, layer, false,
                    Colors.Transparent,
                    DrawingLineStyle.NONE
                );

            // STEP 3: Generate the lines
                double x5 = Axis == ModelAxis.X ? hMinSheeting : OuterCoordinate;
                double x6 = Axis == ModelAxis.X ? hMaxSheeting : OuterCoordinate;

                double z5 = Axis == ModelAxis.Z ? hMinSheeting : OuterCoordinate;
                double z6 = Axis == ModelAxis.Z ? hMaxSheeting : OuterCoordinate;

            plane.AddLine(
                    new ModelPoint[] {
                        new ModelPoint(x5, yLines, z5),
                        new ModelPoint(x6, yLines, z6),
                    },
                    thickOutlineStyle,
                    false
                );

            plane.AddLine(
                    new ModelPoint[] {
                        new ModelPoint(x1, yLines, z1),
                        new ModelPoint(x2, yLines, z2)
                    },
                    outlineStyle,
                    false
                );

            plane.AddLine(
                    new ModelPoint[] {
                        new ModelPoint(x1, yLines, z1),
                        new ModelPoint(x4, yLines, z4)
                    },
                    outlineStyle,
                    false
                );

            plane.AddLine(
                    new ModelPoint[] {
                        new ModelPoint(x2, yLines, z2),
                        new ModelPoint(x3, yLines, z3)
                    },
                    outlineStyle,
                    false
                );

            plane.AddLine(
                    new ModelPoint[] {
                        new ModelPoint(x4, yLines, z4),
                        new ModelPoint(x3, yLines, z3)
                    },
                    outlineStyle,
                    false
                );

            return plane;
        }


        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            if (PlanDisplayMode == PlanDisplayMode.Hidden)
                return;

            DrawingLineStyle outlineStyle = DrawingLineStyle.Outline;
            DrawingLineStyle thickOutlineStyle = DrawingLineStyle.ThickOutline;
            DrawingLayer layer = drawingController.DrawingLayers["walls"];
            
            if (PlanDisplayMode == PlanDisplayMode.Ghosted)
            {
                outlineStyle = DrawingLineStyle.RoofOutline;
                thickOutlineStyle = DrawingLineStyle.ThickRoofOutline;
                //layer = DrawingController.DrawingLayers["wallsinactive"];
                layer = drawingController.DrawingLayers["walls"];
            }

            planes.Add(_getModelPlanesForPlan(layer, outlineStyle, thickOutlineStyle));
        }


        #endregion



        #region CMF Methods

        //protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        //{
        //    // STEP 1: Delegate to base functionality and ABORT if unsuccessful
        //        var result = base.DoInitializeNew(args);
        //        if (!result.IsSuccess())
        //            return result;

        //    // STEP 2: Perform class-specific initialisation
        //        // This should really be done automatically by the CMF!

        //        // Initialise ParentStructures property
        //        this.ParentStructures = new OrderedCollectionPropertyValue(this, this.Class.GetProperty(EntityType.PROPNAME_ParentStructures));

        //        // Initialise Openings property
        //        this.Openings = new AssociativeChildEntityPropertyValue(this, this.Class.GetProperty(EntityType.PROPNAME_Openings));

        //    // RETURN: Union of base result and this result
        //    return result | OperationResult.DataChanged;
        //}

        #endregion // CMF Methods



        #region Dimensioning

        public override bool IsDimensionLocked(string name)
        {
            switch (name.ToLower())
            {
                case "topheight":
                case "height":
                    // Special Handling for topheight and height, which are considered locked if it is a non-null value
                    return (this.TopHeight != null);

                default:
                    return base.IsDimensionLocked(name);
            }
        }

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            var grid = this.Building.Grid;

            switch (name.ToLower())
            {
                case "length":
                    {
                        var sheeting = this.GetWallBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed);

                        var dim = grid.GetDimensionInstance(End1Gridline, End2Gridline, DimensionEndType.Movable, DimensionEndType.Movable, null) as GridDimension;
                        dim.SizingMode = DimensionSizingMode.FullyFlexible;

                        dim.End1Offset = sheeting.HMin - this.End1Gridline.Coordinate;
                        dim.End2Offset = sheeting.HMax - this.End2Gridline.Coordinate;

                        return dim;
                    }

                case "height":
                    {
                        var dim = new Dimension(this.BottomHeightCoordinate, this.ActualTopHeight, ModelAxis.Y, name, this)
                        {
                            SizingMode = DimensionSizingMode.FullyFlexible,
                            LengthMaximum = this.WallBoundsAvailableYSpan.Max - this.BottomHeightCoordinate,
                            LengthMinimum = this.Building.GirtBreadth,
                            InteractiveRegions = DimensionRegion.ALL & (~DimensionRegion.DimensionLockIcon),
                            //DrawingRegions = DimensionRegion.ALL & (~DimensionRegion.DimensionLockIcon),
                        };

                        if (this.TopHeight == null)
                        {
                            dim.DrawingRegions = DimensionRegion.ALL & (~DimensionRegion.DimensionLockIcon);
                        }

                        return dim;
                    }

                case "bottomheight":
                    {
                        var dim = new Dimension(this.Building.GroundPlaneMinY, this.BottomHeightCoordinate, ModelAxis.Y, name, this)
                                      {
                                          SizingMode = DimensionSizingMode.FullyFlexible,
                                          LengthMaximum = this.WallBoundsAvailableYSpan.Max - this.Building.GirtBreadth,
                                          LengthMinimum = 0.0,
                                          InteractiveRegions = DimensionRegion.ALL & (~DimensionRegion.DimensionLockIcon),
                                          //DrawingRegions = DimensionRegion.ALL & (~DimensionRegion.DimensionLockIcon),
                                      };

                        return dim;
                    }

                case "topheight":
                    {
                        var dim = new Dimension(this.Building.GroundPlaneMinY, this.ActualTopHeight, ModelAxis.Y, name, this)
                        {
                            SizingMode = DimensionSizingMode.FullyFlexible,
                            LengthMaximum = this.WallBoundsAvailableYSpan.Max - this.Building.GroundPlaneMinY,
                            LengthMinimum = this.BottomHeightCoordinate + this.Building.GirtBreadth,
                            InteractiveRegions = DimensionRegion.ALL & (~DimensionRegion.DimensionLockIcon),
                            //DrawingRegions = DimensionRegion.ALL & (~DimensionRegion.DimensionLockIcon),
                        };

                        if (this.TopHeight == null)
                        {
                            dim.DrawingRegions = DimensionRegion.ALL & (~DimensionRegion.DimensionLockIcon);
                        }

                        return dim;
                    }

                default:
                    return base.GetDimensionInstance(name, controller);
            }
        }


        public override PropertySetResult SetDimensionLength(string name, double length, PropertySetArgs propertySetArgs)
        {
            switch (name.ToLower())
            {
                case "height":
                    {
                        var topHeight = (this.BottomHeightCoordinate + length) - this.Building.GroundPlaneMinY;
                        return this.SetDimensionLength("topheight", topHeight, propertySetArgs);
                    }

                case "bottomheight":
                    {
                        double? height = (length > 0.0) 
                            ? (this.Building.GroundPlaneMinY + length) 
                            : (double?)null;

                        return this.SetSimplePropertyValue(EntityType.PROPNAME_BottomHeight, height, propertySetArgs);
                    }

                case "topheight":
                    {
                        double? topHeight = (length >= this.GetYBounds(WallBoundsType.Sheeting, GeometryType.AsConstructed).Max - this.Building.GroundPlaneMinY)
                            ? (double?) null
                            : this.Building.GroundPlaneMinY + length;

                        return this.SetSimplePropertyValue(EntityType.PROPNAME_TopHeight, topHeight, propertySetArgs);
                    }

                default:
                    return base.SetDimensionLength(name, length, propertySetArgs);
            }
            
        }

        #endregion


        public List<WallCorner> FindAllWallCorners(bool includeEnds, Building building)
        {
            var wallCorners = new List<WallCorner>();
            if (building == null || this.End1Gridline == null || this.End2Gridline == null)
                return wallCorners;

            int start = includeEnds ? this.End1Gridline.Index : this.End1Gridline.Index + 1;
            int end = includeEnds ? this.End2Gridline.Index : this.End2Gridline.Index - 1;

            var endGridlineAxis = this.End1Gridline.Parent as GridAxis;
            if (endGridlineAxis != null)
            {
                for (int i = start; i <= end; i++)
                {
                    var rightAngleGridline = endGridlineAxis.Gridlines[i] as Gridline;
                    string key = WallCorner.GetKey(rightAngleGridline, AxisGridline);

                    if (building.WallCorners.ContainsKey(key))
                    {
                        wallCorners.Add(building.WallCorners[key] as WallCorner);
                    }
                }                
            }

            return wallCorners;
        }



        protected override void OnComponentAdded(Building building)
        {
            // STEP 1: Invalidate cached data if this is a new wall
                if (this.IsNew && !this.IsBuildingModelReading)
                {
                    this.InvalidateCachedData();    
                }
            
            // STEP 2: Call on base functionality
                base.OnComponentAdded(building);

            // STEP 3: Invalidate model for wall corners that this wall 
            //         passes through
                if (!this.IsBuildingModelReading)
                {
                    List<WallCorner> wallCorners = this.FindAllWallCorners(true, this.Building);
                    foreach (var wallCorner in wallCorners)
                    {
                        wallCorner.InvalidateModel();
                    }
                }
        }



        protected override void OnComponentRemoved(Building building)
        {
            // STEP 1: Get the current list of wall corners ferenceing this wall
            //         This must be placed before the base implement
                List<WallCorner> wallCorners = this.FindAllWallCorners(true, building);

            // STEP 2: Call on base functionality to remove this component from the 
            //         Building namespace
                base.OnComponentRemoved(building);

            // STEP 3: Clear backpointers to parent structures and unsubscribe from their events.
                this.ParentStructures = null;
            
            //Update the wall corners (that used to) reference us, and thus removing us from those corners
                foreach (var wallCorner in wallCorners)
                {
                    wallCorner.InvalidateModel();
                }
            
            // Call RefreshWallSpan manually as the call to InvalidateCachedData inside 
            // the ParentStructures setter will abort before calling RefreshWallSpan (since 
            // the Wall has already been removed from the building model and is no longer 
            // valid)
                this.RefreshWallSpan(building);
        }


        /// <summary>
        /// Returns the axis that the wall runs along (X for side wall, Z for end walls). Coordinates on 
        /// this axis will correspond with a distance "along" the wall between the two ends.
        /// </summary>
        public abstract ModelAxis Axis { get; }



        /// <summary>
        /// Calculate the parent structures of this wall based on its position within the building layout. This 
        /// is called on certain change events and the return value is used to re-populate the 
        /// ParentStructures[] collection property.
        /// </summary>
        protected abstract List<IWallParentStructure> GetParentStructures();

        /// <summary>
        /// Check if the other wall intersects with us. To be considered as "intersected"
        /// the other wall must share the same axis Gridline, and overlap in either the axis direction
        /// or Y direction
        /// </summary>
        /// <param name="otherWall"></param>
        /// <returns></returns>
        protected bool OverlapsWith(Wall otherWall, WallBoundsType wallBoundsType = WallBoundsType.Sheeting, GeometryType geometryType = GeometryType.AsConstructed, bool strictWallFaceDirection = true, double hTolerance = ModelPoint.C_PRECISION, double yTolerance = ModelPoint.C_PRECISION)
        {
            // STEP 1: Perform basic tests to check whether walls are possible overlap candidates
                if (otherWall == null)
                    throw new ArgumentNullException("otherWall");

                // Same Axis?
                if (this.Axis != otherWall.Axis)
                    return false;

                // Same Wall Face Direction (if this is a criteria)
                if (strictWallFaceDirection && (this.WallFaceDirection != otherWall.WallFaceDirection))
                    return false;

                // Same Plane?
                if (this.AxisGridline != otherWall.AxisGridline)
                    return false;

            // STEP 2: Determine whether walls overlap on the Horizontal plane
                double hMin, hMax;
                if (!this.TryGetHOverlapDetails(otherWall, wallBoundsType, strictWallFaceDirection, out hMin, out hMax, hTolerance))
                    return false;

            // STEP 3: Determine whether walls overlap on the Vertical plane
                // 2a) Test first end
                    ModelSpan ySpan;
                    ySpan = this.GetYSpanAt(hMin, wallBoundsType, geometryType, hTolerance).Intersect(otherWall.GetYSpanAt(hMin, wallBoundsType, geometryType, hTolerance), yTolerance);
                    if (!double.IsNaN(ySpan.Max) && !double.IsNaN(ySpan.Min))
                        return true;

                // 2b) If we did not intersect at first end of H overlap, check the second end
                    ySpan = this.GetYSpanAt(hMax, wallBoundsType, geometryType, hTolerance).Intersect(otherWall.GetYSpanAt(hMax, wallBoundsType, geometryType, hTolerance), yTolerance);
                    if (!double.IsNaN(ySpan.Max) && !double.IsNaN(ySpan.Min))
                        return true;

            // RETURN: Non Overlapping (we do overlap on the H axis, but not on the Y axis)
            return false;
        }

        /// <summary>
        /// Checks if the otherwall overlaps all or part of this wall on the Y Axis 
        /// Interestingly, the method caling this referrs to those wass and 'intersecting', which may cause confusing
        /// witht he 'InteresectingWith' check above, consider name change for WallCorner 'Intersecting'?
        /// </summary>
        /// <param name="otherwall"></param>
        /// <returns></returns>
        [Obsolete("This test only checks bounding rectangle. Most intersection tests should be done using Y spans at specific H positions")]
        public bool OverlapsYWith(Wall otherwall)
        {
            if (this == otherwall)
                return false;

            return this.BottomHeightCoordinate < otherwall.ActualTopHeight && this.ActualTopHeight > otherwall.BottomHeightCoordinate;
        }


        /// <summary>
        /// Returns TRUE if the this and the specified wall intersect (in three dimensions). The other wall *must* be at right angles to this wall (overlapping walls are not considered intersecting for this test).
        /// </summary>
        /// <param name="otherWall"></param>
        /// <param name="wallBoundsType"></param>
        /// <param name="ySpans"></param>
        /// <param name="thisHCoordinate"></param>
        /// <param name="otherWallHCoordinate"></param>
        /// <param name="hTolerance"></param>
        /// <returns></returns>
        public bool TryGetPerpendicularIntersectionDetails(Wall otherWall, WallBoundsType wallBoundsType, GeometryType geometryType, out ModelSpanCollection ySpans, out double thisHCoordinate, out double otherWallHCoordinate, double hTolerance = ModelPoint.C_PRECISION, double yTolerance = ModelPoint.C_PRECISION)
        {
            // Test that walls are at right angles to each other
            if (this.Axis == otherWall.Axis)
                goto NoResult;


            // Get coordinates for this wall
            var thisPlaneH2 = this.GetPlaneCoordinate(wallBoundsType);
            var thisEnd1H1 = this.GetHCoordinate(WallEnd.End1, wallBoundsType);
            var thisEnd2H1 = this.GetHCoordinate(WallEnd.End2, wallBoundsType);

            // Get coordinates for other wall
            var otherPlaneH1 = otherWall.GetPlaneCoordinate(wallBoundsType);
            var otherEnd1H2 = otherWall.GetHCoordinate(WallEnd.End1, wallBoundsType);
            var otherEnd2H2 = otherWall.GetHCoordinate(WallEnd.End2, wallBoundsType);

            // Test that this wall passes somewhere between (or at) the two ends of the other wall
            if (!thisPlaneH2.IsBetween(otherEnd1H2, otherEnd2H2, hTolerance, ToleranceMode.Inclusive))
                goto NoResult;

            // Test that the other wall passes somewhere between (or at) the two ends of this wall
            if (!otherPlaneH1.IsBetween(thisEnd1H1, thisEnd2H1, hTolerance, ToleranceMode.Inclusive))
                goto NoResult;

            // Record horizontal position of intersection along each wall
            thisHCoordinate = otherPlaneH1;
            otherWallHCoordinate = thisPlaneH2;

            // Calculate vertical overlap between walls at the intersection point
            ySpans = this.GetYSpansAt(thisHCoordinate, wallBoundsType, geometryType, hTolerance);
            ModelSpanCollection otherWallYSpan = otherWall.GetYSpansAt(otherWallHCoordinate, wallBoundsType, geometryType, hTolerance);
            ySpans.Intersect(otherWallYSpan, yTolerance);

            // RETURN: TRUE if vertical overlap found
            return !ySpans.IsEmpty;

            NoResult:
                thisHCoordinate = double.NaN;
                otherWallHCoordinate = double.NaN;
                ySpans = new ModelSpanCollection(ModelAxis.Y);
                return false;
        }


        public bool IsWallIntersectingAt(double h, Wall otherWall, WallBoundsType wallBoundsType, bool strictWallFaceDirection, double hTolerance = ModelPoint.C_PRECISION)
        {
            ModelSpanCollection ySpans;
            double otherWallHCoordinate;

            return TryGetIntersectionDetailsAt(
                h, 
                otherWall, 
                wallBoundsType,
                GeometryType.AsConstructed, 
                strictWallFaceDirection, 
                out ySpans, 
                out otherWallHCoordinate, 
                hTolerance
            );
        }


        /// <summary>
        /// Returns TRUE if this and the specified wall intersect (at right angles) or overlap at 
        /// the specified Horizontal position on this wall. Tests are in three dimensions (walls 
        /// are tested vertically as well as on horizontal axes).
        /// 
        /// The other wall may be on either axis, and may intersect this wall at right angles, 
        /// overlap this wall on the same axis, or abut* this wall (with a suitable tolerance).
        /// 
        /// * Abut in this case means to "touch" ends (i.e. two parallel walls on the same plane, 
        /// one starting where the first ends).
        /// </summary>
        /// <param name="h"></param>
        /// <param name="otherWall"></param>
        /// <param name="wallBoundsType"></param>
        /// <param name="strictWallFaceDirection"></param>
        /// <param name="ySpan"></param>
        /// <param name="otherWallHCoordinate"></param>
        /// <param name="hTolerance"></param>
        /// <returns></returns>
        public bool TryGetIntersectionDetailsAt(double h, Wall otherWall, WallBoundsType wallBoundsType, GeometryType geometryType, bool strictWallFaceDirection, out ModelSpanCollection ySpans, out double otherWallHCoordinate, double hTolerance = ModelPoint.C_PRECISION, double yTolerance = ModelPoint.C_PRECISION)
        {
            if (this.Axis == otherWall.Axis)
            {
                // OPTION 1a: Test / Calculate intersection (overlap) for walls on the same axis

                // Test to see if walls overlap (must be on the same axis, and optionally - if strictWallFaceDirection 
                // set - have the same wall face direction)
                double hMin, hMax;
                if (!this.TryGetHOverlapDetails(otherWall, wallBoundsType, strictWallFaceDirection, out hMin, out hMax, hTolerance))
                    goto NegativeResult;

                // If walls do cross paths, then test to see that our specified 
                // horizontal "search coordinate" is at (or near) the intersection
                if (h > hMax + (hTolerance / 2) || h < hMin - (hTolerance / 2))
                    goto NegativeResult;      // Specified H coordinate is not within the overlap region

                // The two walls overlap at the specified H position.
                otherWallHCoordinate = h;

                // Determine the vertical overlap between the two walls at the point of intersection
                var otherWallYSpans = otherWall.GetYSpansAt(otherWallHCoordinate, wallBoundsType, geometryType, hTolerance);
                ySpans = this.GetYSpansAt(h, wallBoundsType, geometryType, hTolerance);
                ySpans.Intersect(otherWallYSpans, yTolerance);
            } 
            else
            {
                // OPTION 2: Test / Calculate intersection for walls on perpendicular axes

                // Test to see whether the two walls (on different axes) intersect
                double thisHCoordinate;
                if (!TryGetPerpendicularIntersectionDetails(otherWall, wallBoundsType, geometryType, out ySpans, out thisHCoordinate, out otherWallHCoordinate, hTolerance, yTolerance))
                    goto NegativeResult;

                // Fail if intersection point found in previous step is *not* near the 
                // specified H position
                if (!Coordinate.AreEqual(h, thisHCoordinate, hTolerance))
                    goto NegativeResult;

                // The two walls overlap at the specified H position.
                otherWallHCoordinate = h;
            }

            // RETURN: TRUE if vertical overlap found
            return !ySpans.IsEmpty;

            // RETURN: FALSE (No intersection found at the specified H position)
            NegativeResult:
                otherWallHCoordinate = double.NaN;
                ySpans = new ModelSpanCollection(ModelAxis.Y);
                return false;
        }


        /// <summary>
        /// Returns TRUE if this wall and the specified wall overlap on the horizontal axis. The 
        /// test is run irrespective of whether the walls are on the same "plane" or not (i.e. 
        /// parallel walls can be tested for "H axis" overlap without having to be inline 
        /// with each other). Additionally this method returns the range of overlap.
        /// </summary>
        /// <param name="otherWall"></param>
        /// <param name="wallBoundsType"></param>
        /// <param name="strictWallFaceDirection"> </param>
        /// <param name="minOverlapH"></param>
        /// <param name="maxOverlapH"></param>
        /// <param name="hTolerance"></param>
        /// <returns></returns>
        public bool TryGetHOverlapDetails(Wall otherWall, WallBoundsType wallBoundsType, bool strictWallFaceDirection, out double minOverlapH, out double maxOverlapH, double hTolerance = ModelPoint.C_PRECISION)
        {
            minOverlapH = double.NaN;
            maxOverlapH = double.NaN;

            // TODO: Refactor this intersection (overlap) calculation code and place it in a shared ModelSpan class as a static method accepting two spans, or four doubles.

            // STEP 1: Determine whether the walls can overlap / abort if 
            //         they cannot
                if (this.Axis != otherWall.Axis)
                    return false;

                if (strictWallFaceDirection && (this.WallFaceDirection != otherWall.WallFaceDirection))
                    return false;

            // STEP 2: Determine whether the walls (on the same axis) overlap (horizontally)
                double thisEnd1H = this.GetHCoordinate(WallEnd.End1, wallBoundsType);
                double thisEnd2H = this.GetHCoordinate(WallEnd.End2, wallBoundsType);

                double otherEnd1H = otherWall.GetHCoordinate(WallEnd.End1, wallBoundsType);
                double otherEnd2H = otherWall.GetHCoordinate(WallEnd.End2, wallBoundsType);

                if ((thisEnd1H >= otherEnd2H + hTolerance) || (thisEnd2H <= otherEnd1H - hTolerance))
                    return false;

            // STEP 3: Walls definitely overlap on H axis. Determine intersection
                minOverlapH = Math.Max(thisEnd1H, otherEnd1H);
                maxOverlapH = Math.Min(thisEnd2H, otherEnd2H);

            // RETURN: HOverlap!
            return true;
        }

        /// <summary>
        /// Returns TRUE if this wall and the specified wall overlap on the horizontal axis. The 
        /// test is run irrespective of whether the walls are on the same "plane" or not (i.e. 
        /// parallel walls can be tested for "H axis" overlap without having to be inline 
        /// with each other)
        /// </summary>
        /// <param name="otherWall"></param>
        /// <param name="wallBoundsType"></param>
        /// <param name="hTolerance"></param>
        /// <returns></returns>
        public bool OverlapsHWith(Wall otherWall, WallBoundsType wallBoundsType, double hTolerance = ModelPoint.C_PRECISION)
        {
            // STEP 1: Determine whether the walls can overlap / abort if 
            //         they cannot
                if (this.Axis != otherWall.Axis)
                    return false;

            // STEP 2: Determine whether H spans of two walls overlap (regardless of whether 
            //         walls are on the same plane or not)
            return (this.GetHCoordinate(WallEnd.End1, wallBoundsType) < otherWall.GetHCoordinate(WallEnd.End2, wallBoundsType)) &&
                   (this.GetHCoordinate(WallEnd.End2, wallBoundsType) > otherWall.GetHCoordinate(WallEnd.End1, wallBoundsType));
        }


        /// <summary>
        /// Returns the vertical "cross section" at the specified end.
        /// </summary>
        /// <param name="end"></param>
        /// <returns></returns>
        public ModelSpan GetYSpanAt(WallEnd end, WallBoundsType wallBoundsType = WallBoundsType.Sheeting, GeometryType geometryType = GeometryType.AsConstructed)
        {
            return GetYSpanAt(this.GetSheetingHCoordinate(end), wallBoundsType, geometryType);
        }

        /// <summary>
        /// Returns the vertical "cross section" at a specified horizontal coordinate. 
        /// The vertical "cross section" is returned as a YSpan from the bottom of 
        /// the wall to the top.
        /// </summary>
        /// <param name="h"></param>
        /// <returns></returns>
        public ModelSpan GetYSpanAt(double h, WallBoundsType wallBoundsType = WallBoundsType.Sheeting, GeometryType geometryType = GeometryType.AsConstructed, double hTolerance = ModelPoint.C_PRECISION)
        {
            var end1H = this.GetHCoordinate(WallEnd.End1, wallBoundsType);
            var end2H = this.GetHCoordinate(WallEnd.End2, wallBoundsType);

            // STEP 1: Ensure the H coordinate is within the wall bounds (within 
            //         tolerances)
                if (
                    h < (end1H - hTolerance) ||
                    h > (end2H + hTolerance)
                    )
                    return new ModelSpan(ModelAxis.Y);      // Non-Result

            // STEP 2: Smooth out small double floating point rounding errors by setting 
            //         h value to end coordinate if it is "tolerably" outside of the wall's 
            //         bounds.
                if (h < end1H)
                    h = end1H;

                if (h > end2H)
                    h = end2H;

            // STEP 3: Get appropriate wall sections collection
                var wallSections = this.GetWallBounds(wallBoundsType, geometryType);
                if (wallSections == null)
                    return new ModelSpan(ModelAxis.Y);

            // RETURN: Y Span from top coordinate to bottom coordinate location
            return wallSections.GetYSpanAt(h);
        }



        /// <summary>
        /// Returns the vertical "cross section" at the specified end, taking into account any major "holes" 
        /// in the wall (i.e. roll-a-doors), which would subtract sheeting
        /// </summary>
        /// <param name="end"></param>
        /// <returns></returns>
        public ModelSpanCollection GetYSpansAt(WallEnd end, WallBoundsType wallBoundsType = WallBoundsType.Sheeting, GeometryType geometryType = GeometryType.AsConstructed)
        {
            return GetYSpansAt(this.GetSheetingHCoordinate(end), wallBoundsType, geometryType);
        }


        /// <summary>
        /// Returns the vertical "cross section" at a specified horizontal coordinate, taking into 
        /// account any "holes" in the wall (i.e. wall openings). Where a wall opening is found, 
        /// there will likely be at least two Y Spans (one above and one below the hole)
        /// </summary>
        /// <param name="h"></param>
        /// <param name="wallBoundsType"></param>
        /// <param name="geometryType"></param>
        /// <param name="hTolerance"></param>
        /// <returns></returns>
        public ModelSpanCollection GetYSpansAt(double h, WallBoundsType wallBoundsType = WallBoundsType.Sheeting, GeometryType geometryType = GeometryType.AsConstructed, double hTolerance = ModelPoint.C_PRECISION)
        {
            // STEP 1: Get overall Y Span from wall
                ModelSpanCollection result = new ModelSpanCollection(this.GetYSpanAt(h, wallBoundsType, geometryType, hTolerance));

            // STEP 2: Determine holes that affect sheeting
                ModelVerticalRect[] holes = this.GetOpeningsBoundsFiltered(WallBoundsType.Sheeting, nonSupportBisectableOnly: false, sheetingExcludedOnly: true);

            // STEP 3: Subtract window geometry from overall span
                foreach (var hole in holes)
                {
                    ModelSpan yRange = hole.GetYSpanAt(h);
                    if (yRange.IsEmpty)
                        continue;

                    result.Subtract(yRange);
                }

            // RETURN: Vertical cross-section through wall, taking into account holes
            return result;

        }



        /// <summary>
        /// Returns a collection of all wall opening bounds in this wallspan.
        /// </summary>
        /// <param name="boundsType"></param>
        /// <param name="nonSupportBisectableOnly">Returns only openings that are not bisectable by a support</param>
        /// <param name="sheetingExcludedOnly">Set to TRUE to only include openings if they exclude sheeting </param>
        /// <returns></returns>
        public ModelVerticalRect[] GetOpeningsBoundsFiltered(WallBoundsType boundsType = WallBoundsType.Sheeting, bool nonSupportBisectableOnly = true, bool sheetingExcludedOnly = false)
        {
            var result = new List<ModelVerticalRect>(this.Openings.Count);
            foreach (var item in this.Openings.GetValuesAs<Opening>())
            {
                if (nonSupportBisectableOnly && item.IsSupportBisectable)
                    continue;

                if (sheetingExcludedOnly && !item.ExcludesSheeting)
                    continue;

                result.Add(item.GetBounds(boundsType));
            }

            return result.ToArray();
        }



        /// <summary>
        /// Returns the Junction type this wall forms with the other wall
        /// </summary>
        /// <param name="otherwall"></param>
        /// <returns></returns>
        public WallJuction GetJunctionType(Wall otherwall)
        {
            // If walls are on the same axis then they cannot form a junction
            if(this.Axis == otherwall.Axis)
                return WallJuction.NONE;

            // Test whether the other wall intersects our End1 (this could be an L corner, or a T)
            if(this.AxisGridline.Index == otherwall.End1Gridline.Index)
                return WallJuction.TEnd1;

            // Test whether the other wall intersects our End2 (this could be an L corner, or a T)
            if(this.AxisGridline.Index == otherwall.End2Gridline.Index)
                return WallJuction.TEnd2;
            
            // Test whether walls "cross" each other (forming a "four way" intersection)
            if(this.AxisGridline.Index > otherwall.End1Gridline.Index && this.AxisGridline.Index < otherwall.End2Gridline.Index)
                return WallJuction.Cross;
            
            // RETURN: No junction (walls do not intersect)
            return WallJuction.NONE;
        }

        protected void RefreshParentStructures()
        {
            // STEP 1: Abort if we are in the process of reading data (lots of things will be changing)
                if (this.IsReading)
                    return;

            // STEP 2: Abort if there is no building yet set + Ensure that parent structures 
            //         collection is empty
                if (this.Building == null)
                {
                    if ((this.ParentStructures != null) && (this.ParentStructures.Count > 0))
                        this.ParentStructures.Clear(PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);

                    return;
                }

            // STEP 3: Get new list of parent structures
                var parentStructures = this.GetParentStructures();


            // STEP 4: Reconcile current parent structures collection with newly calculated collection
                // NOTE: The SetValues method needs to be completed, so that items in the new "value", which 
                //       are already in the collection aren't wiped and re-added. Like an ObservableCollection, 
                //       ItemRemoved and ItemAdded events should be raised as appropriate.
                this.ParentStructures.SetValues(parentStructures);
        }

        /// <summary>
        /// Invalidates cached data, such as wall bounds, parent wall span etc
        /// 
        /// Called on:
        /// * Change of TopProfileOffset in EndWall
        /// * Change of ParentStructures collection in Wall
        /// * Change of WallFaceDirection in Wall
        /// * Set of either Wall Corner
        /// * Set of Sheeting Offset for either wall end
        /// * Set of girt offset for either wall end
        /// * Set of Top Height or Bottom Height property
        /// 
        /// * On change of position from either Wall Corner
        /// * On change of X or Z gridline in either wall corner (consider removing this and ensuring wall corner raises PositionChanged event on gridline change)
        /// * On change of Wall or flashing finish from any parent structure (should wall profile be here too?
        /// * On change of bounds from any parent structures
        /// </summary>
        /// <param name="refreshParentStructures"></param>
        public void InvalidateCachedData(bool refreshWallBounds = true, bool refreshParentStructures = true, bool refreshOpeningPositions = true)
        {
            // STEP 1: Invalidate Wall Bounds "cache"
                if (refreshWallBounds)
                {
                    _wallBounds = null;
                    _wallBoundsAvailable = null;                
                }

            // STEP 2: Abort if nothing further to do
                if (!this.IsWallInitialized)
                    return;

            // STEP 3: Refresh parent structures if requested
                if (refreshParentStructures)
                {
                    this.RefreshParentStructures();
                }

            // STEP 4: Notify child openings
                if (this.Openings != null && !this.IsReading)
                {
                    foreach (Opening opening in this.Openings.GetValuesAs<Opening>())
                    {
                        opening.InvalidateCachedData();
                    }
                }

            // STEP 4: RAISE an event to let related objects know we have changed
                OnCachedDataInvalidated(new EventArgs());

            // STEP 5: Re-evaluate which WallSpan this wall should belong 
                //         to (perform merging / splitting with other walls)
                if (refreshWallBounds)
                {
                    this.RefreshWallSpan(this.Building);    
                }
        }

        protected void OnCachedDataInvalidated(EventArgs args)
        {
            if (this.CachedDataInvalidated != null)
                this.CachedDataInvalidated(this, args);
        }



        private static void CreateWallSpanAndAddWalls(IList<Wall> walls)
        {
            if (walls.Count == 0)
                throw new ArgumentException("walls collection must contain at least one wall", "walls");

            if (walls[0].Building == null)
                throw new ArgumentException("Walls must be linked to an existing building", "walls");

            WallSpan wallSpan = null;
            ModelAxis wallSpanAxis = walls[0].Axis;
            switch (wallSpanAxis)
            {
                case ModelAxis.X:
                    wallSpan = new SideWallSpan(walls[0].Environment);
                    break;
                case ModelAxis.Z:
                    wallSpan = new EndWallSpan(walls[0].Environment);
                    break;
                default:
                    throw new ArgumentException("Walls must be on the X or Z axis", "walls");
            }

            wallSpan.InitialState = ObjectInitState.New;
            wallSpan.Domain = walls[0].Domain;
            wallSpan.WallFaceDirection = walls[0].WallFaceDirection;
            //wallSpan.WallAlignment = walls[0].WallAlignment;
            
            foreach (Wall wall in walls)
            {
                wallSpan.AddWall(wall, PropertySetArgs.SystemSpecifiedValue);
            }

            // DEBUG CODE:
            //Debug.Print("Adding WallSection {0}", wallSpan.Id);

            walls[0].Building.WallSpans.AppendValue(
                wallSpan.Id.ToString(), 
                wallSpan, 
                PropertySetArgs.SystemSpecifiedValue
            );
        }




        protected WallSectionCollection DoGetWallBounds(WallBoundsType wallBoundsType, GeometryType geometryType)
        {
            // STEP 1: ABORT if not possible to continue
                if (!this.IsWallInitialized)
                    return null;

            // STEP 2: Establish overall bounding rectangle (of the specified bounds type) for wall
                var wallRect = this.GetBoundingRectangle(wallBoundsType, geometryType);

            // STEP 3: Get bounds available from parent structure
                WallSectionCollection wallBoundsAvailable = this.GetWallBoundsAvailable(wallBoundsType, geometryType);

            // STEP 4: INTERSECT bounding rectangle and parent structure available bounds
                WallSectionCollection result = wallBoundsAvailable.Intersect(wallRect, this.TopProfileOffset);

            // STEP 5: Apply sheeting properties to wall bounds collection
                result.SetSheetingProperties(this.SheetingProfile, this.SheetingFinish);

            return result;
        }


        public ModelVerticalRect GetBoundingRectangle(WallBoundsType wallBoundsType, GeometryType geometryType)
        {
            const double C_GIRT_CLEARANCE = 5.0;

            // STEP 1: ABORT if not possible to continue
                if (!this.IsWallInitialized)
                    return new ModelVerticalRect();

            // STEP 2: Establish horizontal range
                double hMin;
                double hMax;
                switch (wallBoundsType)
                {
                    case WallBoundsType.Sheeting:
                    case WallBoundsType.FramingBehind:
                        hMin = End1SheetingHCoordinate;
                        hMax = End2SheetingHCoordinate;
                        break;

                    case WallBoundsType.FramingInline:
                        // TODO: Consider whether to only deduct clearances for AsSupplied GeometryType

                        hMin = End1FramingHCoordinate + C_GIRT_CLEARANCE;
                        hMax = End2FramingHCoordinate - C_GIRT_CLEARANCE;
                        break;

                    //case WallBoundsType.RadAssembly:
                    //case WallBoundsType.OpeningPart:
                    default:
                        hMin = End1FramingHCoordinate;
                        hMax = End2FramingHCoordinate;
                        break;
                }

            // STEP 3: Add additional length for sheeting on full height end walls only
                double topOffset = 0.0;
                if (this.Axis == ModelAxis.Z)
                {
                    if ((geometryType == GeometryType.AsSupplied && wallBoundsType == WallBoundsType.Sheeting) && (this.TopHeight == null))
                    {
                        topOffset = Wall.C_EndWallTopAsSuppliedExtra;
                    }                    
                }

            // RETURN: Rectangle representing bounds of wall (to be intersected with 
            //         non-rectangular bounds available taken from parent structure)
            return new ModelVerticalRect(hMin, hMax, this.BottomHeightCoordinate, this.TopHeightCoordinate + topOffset, this.Axis);
        }


        public double GetPlaneCoordinate(WallBoundsType wallBoundsType)
        {
            switch (wallBoundsType)
            {
                case WallBoundsType.Sheeting:
                case WallBoundsType.OpeningPart:
                case WallBoundsType.RadAssembly:
                    return this.OuterCoordinate;

                case WallBoundsType.FramingBehind:
                case WallBoundsType.FramingInline:
                default:
                    return this.InnerCoordinate;
            }
        }

        protected WallSectionCollection DoGetWallBoundsAvailableFromParentStructures(WallBoundsType wallBoundsType, GeometryType geometryType)
        {
            double planeCoord = GetPlaneCoordinate(wallBoundsType);
            double axisGridlineOffset = planeCoord - this.AxisGridline.Coordinate;

            var rawWallSections = new WallSectionCollection(Axis, planeCoord, this.WallFaceDirection);
            foreach (IWallParentStructure parentStruct in ParentStructures.Values)
            {
                rawWallSections.Append(parentStruct.GetWallBoundsAvailable(wallBoundsType, geometryType, Axis, this.AxisGridline, axisGridlineOffset, this.WallFaceDirection));
            }

            return rawWallSections;
        }


        private void RefreshWallSpan(Building building)
        {
            // STEP 1: Abort if not possible to continue
                if (this.IsReading)
                    return;

            // STEP 2: If we have been removed from the Building, then clean up references 
            //         to this wall
                if (building == null || building != this.Building)
                {
                    if (this.WallSpan != null)
                    {
                        this.WallSpan.RemoveWall(this, PropertySetArgs.SystemSpecifiedValue);
                    }

                    return;
                }

            // STEP 3: If this wall already belongs to a wallspan, check to see whether it 
            //         should still be a valid member
                // 3a) If this wall has been flipped, then the existing wallspan it belongs to is no longer valid
                if ((this.WallSpan != null) && (this.WallSpan.WallFaceDirection != this.WallFaceDirection) && (this.WallSpan.WallAlignment != this.WallAlignment))
                {
                    this.WallSpan.RemoveWall(this, PropertySetArgs.SystemSpecifiedValue);
                }

                // 3b) Check to see that either: the existing wall span contains *only* this 
                //     wall, or that if the wallspan contains other walls then this wall overlaps 
                //     at least one of the walls in that wallspan
                if ((this.WallSpan != null) && (this.WallSpan.Walls != null))
                {
                    // TODO: Move this check to a method in WallSpan
                    int overlappingWallCount = 0;
                    bool wallSpanContainsThis = false;
                    foreach (var wall in this.WallSpan.Walls.GetValuesAs<Wall>())
                    {
                        if (wall == this)
                        {
                            wallSpanContainsThis = true;
                            continue;
                        }

                        if (this.OverlapsWith(wall))
                            overlappingWallCount++;
                    }

                    if (wallSpanContainsThis && (overlappingWallCount == 0) && this.WallSpan.Walls.Count > 1)
                        this.WallSpan.RemoveWall(this, PropertySetArgs.SystemSpecifiedValue);

                    if (!wallSpanContainsThis)
                        this.SetWallSpan(null); // Avoid triggering a recursion into this same method caused by setting WalLSpan to null via CMF
                }

            // STEP 4: Check other walls on the same axis to see if we intersect with any of them. Add this wall to 
                // TODO: consider using entity reference to get walls on the same axis instead of loop through the whole walls collection.
                foreach (Wall otherWall in building.Walls.GetValuesEntitiesAs<Wall>())
                {
                    if (this.Equals(otherWall) || this.WallFaceDirection != otherWall.WallFaceDirection)
                    {
                        continue;
                    }
                        

                    if (this.OverlapsWith(otherWall, WallBoundsType.Sheeting, GeometryType.AsConstructed, true, 1.0))
                    {
                        if (this.WallSpan == null)
                        {
                            if (otherWall.WallSpan != null)
                            {
                                // Join this wall to the existing wall span used by the other wall
                                otherWall.WallSpan.AddWall(this, PropertySetArgs.SystemSpecifiedValue);
                            }
                            else
                            {
                                // Neither wall has an existing wallspan. Create new WallSpan and 
                                // assign both walls
                                CreateWallSpanAndAddWalls(new Wall[] { this, otherWall} );

                                // TODO: Consider if this would ever be needed. 
                                // If each wall added / changed has RefreshWallSpan called on it then even without 
                                // this, eventually each wall should get joined to a wallspan? (since the first of 
                                // the two intersecting walls would initially create a wallspan just for itself)
                            }

                            // Our work here is done!
                            return;
                        }

                        if (otherWall.WallSpan == null)
                        {
                            // TODO: Consider if this would ever be needed. 
                            // If each wall added / changed has RefreshWallSpan called on it then even without 
                            // this, eventually each wall should get joined to a wallspan? (since the first of 
                            // the two intersecting walls would initially create a wallspan just for itself)

                            this.WallSpan.AddWall(otherWall, PropertySetArgs.SystemSpecifiedValue);
                        }

                        else if (otherWall.WallSpan != this.WallSpan)
                        {
                            WallSpan wallSpanRemoveFrom = null;
                            WallSpan wallSpanAddTo = null;
                            Wall wallChanged = null;

                            //reassign
                            if (this.End1Gridline.Index < otherWall.End1Gridline.Index ||
                                (this.End1Gridline.Index == otherWall.End1Gridline.Index && this.Index < otherWall.Index))
                            {
                                //Remove 'otherwall' from it's WallSpan, and reasign to our WallSpan
                                wallSpanRemoveFrom = otherWall.WallSpan;
                                wallSpanAddTo = this.WallSpan;
                                wallChanged = otherWall;
                            }
                            else
                            {
                                //The reverse of the above
                                wallSpanRemoveFrom = this.WallSpan;
                                wallSpanAddTo = otherWall.WallSpan;
                                wallChanged = this;
                            }

                            wallSpanRemoveFrom.RemoveWall(wallChanged, PropertySetArgs.SystemSpecifiedValue);
                            wallSpanAddTo.AddWall(wallChanged, PropertySetArgs.SystemSpecifiedValue);
                            
                            //self cleaned
                            //if (wallSpanRemoveFrom.GetChildCount() == 0)
                            //    building.WallSpans.DeleteValue(wallSpanRemoveFrom.Id.ToString(), PropertySetArgs.SystemSpecifiedValue);                        
                        }
                    }
                    else
                    {
                        if (this.WallSpan != null)
                        {
                            // TODO: Consider if this would ever be needed. 
                            // If each wall added / changed has RefreshWallSpan called on it then even without 
                            // this, eventually each wall should get joined to a wallspan? (since the first of 
                            // the two intersecting walls would initially create a wallspan just for itself)

                            //checked if the other wall in currently in our wall span and remove
                            if (this.WallSpan.Walls.ContainsKey(otherWall.Id))
                                this.WallSpan.RemoveWall(otherWall, PropertySetArgs.SystemSpecifiedValue);
                        }
                    }
                }

            // STEP 5: If we found no intersecting walls, and we do not belong to a 
            //         wall span then create a new wall span and add this wall only.
                if (this.WallSpan == null && !this.IsDeleted && !this.IsDeleting)
                {
                    CreateWallSpanAndAddWalls(new Wall[] { this });
                }
        }



        #region Hierarchy Navigation

        public override Component GetChild(int Index)
        {
            int offset = 0;
            //if (_girts != null && ((offset + _girts.Count) > Index))
            //    return (Girt)_girts[Index - offset];
            //else
            //    offset += _girts.Count;

            if (this.Openings != null && ((offset + Openings.Count) > Index))
                return this.Openings.GetValueAs<Opening>(Index - offset);

            offset += this.Openings.Count;

            throw new ArgumentOutOfRangeException("Index");
        }

        public override int GetChildCount()
        {
            int total = 0;
            //if (_girts != null)
            //    total += _girts.Count;

            if (this.Openings != null)
                total += this.Openings.Count;

            return total;
        }

        #endregion



        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "Index":
                    value = this.Index;
                    return true;

                case "WallFaceDirection":
                    value = this.WallFaceDirection;
                    return true;

                case "End1SheetOffset":
                    value = this.End1SheetOffset;
                    return true;

                case "End2SheetOffset":
                    value = this.End2SheetOffset;
                    return true;

                case "End1GirtOffset":
                    value = this.End1GirtOffset;
                    return true;

                case "End2GirtOffset":
                    value = this.End2GirtOffset;
                    return true;

                case "End1WallCorner":
                    value = this.End1WallCorner;
                    return true;

                case "End2WallCorner":
                    value = this.End2WallCorner;
                    return true;

                case "TopHeight":
                    value = this.TopHeight;
                    return true;

                case "BottomHeight":
                    value = this.BottomHeight;
                    return true;

                case "WallSpan":
                    value = this.WallSpan;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "Index":
                    this.Index = (int)value;
                    return true;

                case "WallFaceDirection":
                    this.WallFaceDirection = (ModelAxisDirection)value;
                    return true;

                case "End1SheetOffset":
                    this.End1SheetOffset = Converters.ToDouble(value);
                    return true;

                case "End2SheetOffset":
                    this.End2SheetOffset = Converters.ToDouble(value);
                    return true;

                case "End1GirtOffset":
                    this.End1GirtOffset = Converters.ToDouble(value);
                    return true;

                case "End2GirtOffset":
                    this.End2GirtOffset = Converters.ToDouble(value);
                    return true;

                case "End1WallCorner":
                    this.DoSetWallCorner(ref _end1WallCorner, End2WallCorner, (WallCorner)value);
                    return true;

                case "End2WallCorner":
                    this.DoSetWallCorner(ref _end2WallCorner, End1WallCorner, (WallCorner)value);
                    return true;

                case "TopHeight":
                    this._topHeight = (double?)value;
                    return true;

                case "BottomHeight":
                    this._bottomHeight = (double?)value;
                    return true;

                case "WallSpan":
                    this.SetWallSpan((WallSpan)value);
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        
        #endregion



        #region Event Handlers

        protected virtual void OnWallCornerPositionChanged(IAnchor sender, AnchorPositionChangedEventArgs e)
        {
            this.InvalidateCachedData();
        }

        protected virtual void OnWallCornerPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (sender != e.Entity) return;     // Event that has bubbled up
            if ((this.IsReading) || (e.Entity == null) || e.Entity.IsReading) return;

            switch (e.Property.Name)
            {
                case WallCorner.EntityType.PROPNAME_GridlineX:
                case WallCorner.EntityType.PROPNAME_GridlineZ:
                    this.InvalidateCachedData();
                    break;
            }
        }

        protected virtual void  OnParentStructurePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (sender != e.Entity) return;     // Event that has bubbled up
            if ((this.IsReading) || (e.Entity == null) || e.Entity.IsReading) return;

            switch (e.Property.Name)
            {
                case Building.PROPNAME_WallFinish:      // Wall Finish may affect corner flashing colours in cached data (due to inheritence of wall colour)
                case Building.PROPNAME_FlashingFinish:      // Flashing Finish may affect corner flashing colours in cached data
                    this.InvalidateCachedData(refreshParentStructures:false);
                    break;
            }
        }

        void OnWallParentStructureBoundsChanged(object sender, EventArgs e)
        {
            if (this.IsReading) 
                return;

            this.InvalidateCachedData(refreshParentStructures:false);
        }

        #endregion


        #region IAnchor Interface

        public abstract double GetAnchorCoordinate(ModelAxisDirection edge);

        public abstract Gridline GetAnchorGridline(ModelAxisDirection edge);

        public event AnchorPositionChangedEventHandler AnchorPositionChanged;

        #endregion // IAnchor Interface


        #endregion // Instance Members


        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("23742A93-D0B4-4953-BC19-FEF07A96A0B1");
            public static readonly Guid CMF_SCHEMAID = new Guid("176C246E-CAF6-45CA-A5F9-BF678A9D60A7");

            public const string CMF_CLASSNAME = "Wall"; //"DimensionedComponent.Wall"

            public const string PROPNAME_Index = "Wall.Index";
            public const string PROPNAME_End1SheetOffset = "Wall.End1SheetOffset";
            public const string PROPNAME_End2SheetOffset = "Wall.End2SheetOffset";
            public const string PROPNAME_End1GirtOffset = "Wall.End1GirtOffset";
            public const string PROPNAME_End2GirtOffset = "Wall.End2GirtOffset";
            public const string PROPNAME_End1Corner = "Wall.End1WallCorner";
            public const string PROPNAME_End2Corner = "Wall.End2WallCorner";
            public const string PROPNAME_WallFaceDirection = "Wall.WallFaceDirection";
            public const string PROPNAME_TopHeight = "Wall.TopHeight";
            public const string PROPNAME_BottomHeight = "Wall.BottomHeight";
            public const string PROPNAME_ParentStructures = "Wall.ParentStructures";
            public const string PROPNAME_WallSpan = "Wall.WallSpan";
            public const string PROPNAME_Openings = "Wall.Openings";

            public static readonly Guid PROPID_Index = new Guid("CDF52AC5-27FE-4657-9A37-8E344D1516F9");
            public static readonly Guid PROPID_End1SheetOffset = new Guid("4DE21E41-811F-42B2-9701-1B88106100E7");
            public static readonly Guid PROPID_End2SheetOffset = new Guid("F8C4F732-15B6-4902-A584-441DFD40EB19");
            public static readonly Guid PROPID_End1GirtOffset = new Guid("DE7F559A-18C9-42C0-9223-3689889BDB97");
            public static readonly Guid PROPID_End2GirtOffset = new Guid("8E547669-19ED-464D-B8F6-74BAD170C348");
            public static readonly Guid PROPID_End1Corner = new Guid("CAC52594-ECAA-4329-A2DD-EDE746678B35");
            public static readonly Guid PROPID_End2Corner = new Guid("B5C5B836-3FA6-409F-9020-DDCE6350A5FA");
            public static readonly Guid PROPID_WallFaceDirection = new Guid("DD65508A-AB3A-4580-A8EC-01B3C1262AE2");
            public static readonly Guid PROPID_TopHeight = new Guid("A877858D-F731-4BFD-BCB7-22E59AB592DB");
            public static readonly Guid PROPID_BottomHeight = new Guid("D6282EC1-B481-4DCE-B97D-FA30954D39A6");
            public static readonly Guid PROPID_ParentStructures = new Guid("812E8888-C618-48F4-BEFF-639AB7027B71");
            public static readonly Guid PROPID_WallSpan = new Guid("67781960-1EB2-4F1F-BD61-A3DE1C501A7D");
            public static readonly Guid PROPID_Openings = new Guid("B07310AD-7A80-4EFD-AA56-10EAA350AFF5");

            //virtual
            public const string PROPNAME_WallAlignment = "Wall.WallAlignment";
            public static readonly Guid PROPID_WallAlignment = new Guid("241F42D2-7A27-4B26-A446-AAE94A0E4CFB");

            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override void DoRegisterVirtualProperties(Class entityClass)
            {
                var environment = entityClass.Environment;
                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_WallAlignment,
                        Name = PROPNAME_WallAlignment,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Enum,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "WallAlignment"
                    }
                );
            }


            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                var environment = entityClass.Environment;

                entityClass.GetProperty(PROPNAME_WallAlignment).Settings =
                    new SimplePropertySettings(environment)
                    {
                        Id = new Guid("D7D581B3-61AD-4E71-8054-09D8E2214E54"),
                        InitialState = ObjectInitState.Virtual,
                        Domain = entityClass.Domain,
                        Title = "Wall Alignment",
                        Description = "Specifies the manner in which the wall is aligned with the fixed supports (columns and awning columns) that support it. Girts may be run either on the outside face of these supports, or mounted such that the sheeted side of the girt is flush with the fixed supports.",
                        IsUserVisible = true,
                        IsUserEditable = true,
                        IsOptional = false,
                        IsReadOnly = false,
                        IsGroupSettable = true,
                        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                        ValueSettings = new EnumValueSettings(environment, typeof(WallAlignment), ObjectInitState.Virtual)
                    };


                // TODO: These should be handled by the CMF automatically (in schema)
                Property openingsProperty = entityClass.Environment.Properties[PROPID_Openings];
                openingsProperty.CollectionParentLinkedPropertyName = Component.EntityType.PROPNAME_Parent;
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

        #endregion


    }
}


