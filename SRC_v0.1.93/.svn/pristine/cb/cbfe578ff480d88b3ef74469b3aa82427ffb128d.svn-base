using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Tools;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{

    #region Supporting Types


    public class OpeningVerticalRangeInfo
    {
        public OpeningVerticalRangeInfo(Opening opening, WallBoundsType boundsType, ModelSpan openingYRange)
        {
            this.MatchingOpenings = new List<Opening>();
            this.MatchingOpenings.Add(opening);

            this.BoundsType = boundsType;

            this.YRange = openingYRange;
        }

        public WallBoundsType BoundsType { get; private set; }

        public List<Opening> MatchingOpenings { get; private set; }
        public ModelSpan YRange { get; set; }

        public ModelSpan GetGirtExclusionYRange(double girtBreadth)
        {
            double halfBreadth = girtBreadth/2.0;
            return new ModelSpan(this.YRange.Axis, this.YRange.Min - halfBreadth, this.YRange.Max + halfBreadth);
        }


        public class OpeningsCountComparer : IComparer<OpeningVerticalRangeInfo>
        {
            public OpeningsCountComparer(StorageSortOrder order)
            {
                if (order != StorageSortOrder.Descending && order != StorageSortOrder.Ascending)
                {
                    order = StorageSortOrder.Ascending;
                }

                this.Order = order;
            }


            public StorageSortOrder Order { get; private set; }

            #region Implementation of IComparer<in OpeningVerticalRangeInfo>

            /// <summary>
            /// Compares two objects and returns a value indicating whether one is less than, equal to, or greater than the other.
            /// </summary>
            /// <returns>
            /// A signed integer that indicates the relative values of <paramref name="x"/> and <paramref name="y"/>, as shown in the following table.Value Meaning Less than zero<paramref name="x"/> is less than <paramref name="y"/>.Zero<paramref name="x"/> equals <paramref name="y"/>.Greater than zero<paramref name="x"/> is greater than <paramref name="y"/>.
            /// </returns>
            /// <param name="x">The first object to compare.</param><param name="y">The second object to compare.</param>
            public int Compare(OpeningVerticalRangeInfo x, OpeningVerticalRangeInfo y)
            {
                return (this.Order == StorageSortOrder.Ascending) 
                    ? x.MatchingOpenings.Count.CompareTo(y.MatchingOpenings.Count)
                    : y.MatchingOpenings.Count.CompareTo(x.MatchingOpenings.Count);
            }

            #endregion
        }
    }


    public enum AutomaticYModeModel
    {
        UNKNOWN = 0,
        FloorAligned = 1,
        HeadHeightAligned = 2,
        Unsupported = 3
    }

    public enum OpeningPositionMode
    {
        UNKNOWN = 0,
        Automatic = 1,
        SpecifiedPosition = 2
    }


    public enum OpeningSide : int
    {
        NONE = 0,
        Left = 1,
        Right = 2
    }

    /// <summary>
    /// Aliases for special "interesting" anchors, used by the standard 
    /// dimensioning routines.
    /// </summary>
    public enum OpeningEndAnchorAlias : int
    {
        WallEndAnchor = 1,
        BuildingEdgeAnchor = 2
    }


    public static class OpeningExtensions
    {
        public static ModelAxisDirection GetDirection(this OpeningSide openingSide, ModelAxisDirection openingFaceDirection)
        {
            var increment = GetAxisIncrement(openingSide, openingFaceDirection);
            var openingAxis = openingFaceDirection.AtHorizontalAngle(90).GetAxis();
            return openingAxis.GetDirection(increment);
        }


        public static ModelAxisIncrement GetAxisIncrement(this OpeningSide openingSide, ModelAxisDirection openingFaceDirection)
        {
            // STEP 1: Determine relationship between "left" and "right" side 
            //         of opening and axis coordinates for the wall that the 
            //         opening is in.
            ModelAxisIncrement rightAxisIncrement = ModelAxisIncrement.Up;
            switch (openingFaceDirection)
            {
                case ModelAxisDirection.Front:
                    // Opening faces out to front, Left/Right relative to looking towards front (right is towards smaller axis coordinates)
                    rightAxisIncrement = ModelAxisIncrement.Down;
                    break;

                case ModelAxisDirection.Rear:
                    // Opening faces out to rear, Left/Right relative to looking towards rear - right is actual "right" model axis direction
                    rightAxisIncrement = ModelAxisIncrement.Up;
                    break;

                case ModelAxisDirection.Left:
                    // Opening faces out to left, Left/Right relative to looking towards left (right is towards smaller axis coordinates)
                    rightAxisIncrement = ModelAxisIncrement.Down;
                    break;

                case ModelAxisDirection.Right:
                    // Opening faces out to right, Left/Right relative to looking towards right (right is towards larger axis coordinates)
                    rightAxisIncrement = ModelAxisIncrement.Up;
                    break;

                default:
                    // ERROR: Unexpected face direction
                    return ModelAxisIncrement.UNKNOWN;
            }

            // STEP 2: Determine whether to use the "up" value, or the "down" value
            switch (openingSide)
            {
                case OpeningSide.Left:
                    return rightAxisIncrement.ToInverse();

                case OpeningSide.Right:
                    return rightAxisIncrement;

                default:
                    throw new ArgumentOutOfRangeException("openingSide");
            }
        }

        /// <summary>
        /// Returns the WallEnd/OpeningEnd that corresponds with a left 
        /// or right "side" of the opening when viewed from outside looking 
        /// directly at the opening.
        /// </summary>
        /// <param name="openingSide"></param>
        /// <param name="openingFaceDirection">This is the direction that the outside face of the opening points (and the wall sheeting of the parent wall)</param>
        /// <returns></returns>
        public static WallEnd GetOpeningEnd(this OpeningSide openingSide, ModelAxisDirection openingFaceDirection)
        {
            // STEP 1: Determine relationship between "left" and "right" side 
            //         of opening and axis coordinates for the wall that the 
            //         opening is in.
                int rightAxisIncrement = 1;
                switch (openingFaceDirection)
                {
                    case ModelAxisDirection.Front:
                        // Opening faces out to front, Left/Right relative to looking towards front (right is towards smaller axis coordinates)
                        rightAxisIncrement = -1;
                        break;

                    case ModelAxisDirection.Rear:
                        // Opening faces out to rear, Left/Right relative to looking towards rear - right is actual "right" model axis direction
                        rightAxisIncrement = 1;
                        break;

                    case ModelAxisDirection.Left:
                        // Opening faces out to left, Left/Right relative to looking towards left (right is towards smaller axis coordinates)
                        rightAxisIncrement = -1;
                        break;

                    case ModelAxisDirection.Right:
                        // Opening faces out to right, Left/Right relative to looking towards right (right is towards larger axis coordinates)
                        rightAxisIncrement = 1;
                        break;

                    default:
                        // ERROR: Unexpected face direction
                        return WallEnd.NONE;
                }

            // STEP 2: RETURN appropriate wall end, based on axis relationship
                switch (openingSide)
                {
                    case OpeningSide.Left:
                        return (rightAxisIncrement > 0) ? WallEnd.End1 : WallEnd.End2;
                    case OpeningSide.Right:
                        return (rightAxisIncrement > 0) ? WallEnd.End2 : WallEnd.End1;
                    default:
                        // ERROR: Unexpected opening side
                        return WallEnd.NONE;
                }
        }


        public static OpeningSide GetOpeningSide(this WallEnd wallEnd, ModelAxisDirection openingFaceDirection)
        {
            if (wallEnd == WallEnd.NONE)
                return OpeningSide.NONE;

            if (wallEnd != WallEnd.End1 && wallEnd != WallEnd.End2)
                throw new ArgumentOutOfRangeException("wallEnd");

            switch (openingFaceDirection)
            {
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Front:
                    // Front and Left facing openings will have smaller coordinate at "right" of opening when viewed from inside looking out
                    return (wallEnd == WallEnd.End1) ? OpeningSide.Right : OpeningSide.Left;

                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Right:
                    // Right and Rear facing openings will have smaller coordinate at "left" of opening when viewed from inside looking out
                    return (wallEnd == WallEnd.End1) ? OpeningSide.Left : OpeningSide.Right;

                default:
                    // ERROR: Unexpected wall end
                    return OpeningSide.NONE;
            }
        }
    }


    /// <summary>
    /// Sorts an enumerable list of openings into groups of openings between 
    /// certain anchors - based on the inner anchors that each opening is aligned between.
    /// 
    /// This is used primarily by the Add opening tool to generate insertion points for 
    /// additional openings
    /// </summary>
    public sealed class OpeningsByAnchorsCollection : IDictionary<AnchorPair, OpeningGroup>
    {
        private Dictionary<AnchorPair, OpeningGroup> _items;

        #region Constructors

        private OpeningsByAnchorsCollection()
        {
            this._items = new Dictionary<AnchorPair, OpeningGroup>();
        }

        public OpeningsByAnchorsCollection(IEnumerable<Opening> openings) 
            : this()
        {
            // STEP 1: Initialise working variables
                var openingsProcessed = new Dictionary<Guid, Opening>();

            // STEP 2: Place insertion points between openings and openings / anchors
                foreach (Opening opening in openings)
                {
                    // 2a) Skip previously processed openings
                        if (openingsProcessed.ContainsKey(opening.Id)) 
                            continue;

                    // 2b) Determine whether we already have a sorted collection of openings for 
                    //     the specified pair of anchors
                        IAnchor anchor1 = Opening.GetEndAnchor(opening, WallEnd.End1, 0);
                        IAnchor anchor2 = Opening.GetEndAnchor(opening, WallEnd.End2, 0);
                        AnchorPair anchorPair = new AnchorPair(
                            anchor1: anchor1, 
                            anchor2: anchor2, 
                            axis: opening.Axis
                        );

                        OpeningGroup anchorOpenings;
                        if (_items.TryGetValue(anchorPair, out anchorOpenings))
                        {
                            if (anchorOpenings.ContainsOpening(opening))
                            {
                                // Something is also very wrong - the opening and any of its neighbours 
                                // should have been skipped before we got to this point.
                                throw new Exception(String.Format("Opening {0} is part of a duplicate OpeningGroup between a pair of anchors!", opening.Name));
                            }

                            // It is possible within the building model to have multiple groups of 
                            // openings between the same set of anchors (the two groups would be above 
                            // one another, or positioned independently). However, this is not fully 
                            // supported at the present time!
                            var anchorComponent1 = anchor1 as Component;
                            var anchorComponent2 = anchor2 as Component;
                            throw new Exception(
                                String.Format(
                                    "Opening {0} is part of a second OpeningGroup between a pair of anchors! There are multiple rows of openings between \"{1}\" and \"{2}\", which is not presently supported by the building model.", 
                                    opening.Name, 
                                    NamedCMFObject.GetTitleOrNameOrIdentity(anchorComponent1), 
                                    NamedCMFObject.GetTitleOrNameOrIdentity(anchorComponent2)
                                )
                            );
                        }
                
                    // 2c) Initialise an OpeningGroup, beginning with the specified reference item
                        anchorOpenings = new OpeningGroup(opening);
                        _items.Add(anchorPair, anchorOpenings);

                    // 2d) FLAG: Contents of OpeningGroup as processed
                        foreach (OpeningArgs openingProcessed in anchorOpenings.OpeningsByOrder)
                        {
                            if (openingProcessed.ResultOpening != null)
                            {
                                openingsProcessed.Add(openingProcessed.ResultOpening.Id, openingProcessed.ResultOpening);    
                            }
                        }
                }
        }

        #endregion // Constructors



        #region IDictionary interface

        public IEnumerator<KeyValuePair<AnchorPair, OpeningGroup>> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public void Add(KeyValuePair<AnchorPair, OpeningGroup> item)
        {
            _items.Add(item.Key, item.Value);
        }

        public void Clear()
        {
            _items.Clear();
        }

        public bool Contains(KeyValuePair<AnchorPair, OpeningGroup> item)
        {
            return _items.ContainsKey(item.Key);
        }

        public void CopyTo(KeyValuePair<AnchorPair, OpeningGroup>[] array, int arrayIndex)
        {
            ((IDictionary<AnchorPair, OpeningGroup>)_items).CopyTo(array, arrayIndex);
        }

        public bool Remove(KeyValuePair<AnchorPair, OpeningGroup> item)
        {
            return _items.Remove(item.Key);
        }

        public int Count
        {
            get { return _items.Count; }
        }

        public bool IsReadOnly
        {
            get { return false; }
        }

        public bool ContainsKey(AnchorPair key)
        {
            return _items.ContainsKey(key);
        }

        public void Add(AnchorPair key, OpeningGroup value)
        {
            _items.Add(key, value);
        }

        public bool Remove(AnchorPair key)
        {
            return _items.Remove(key);
        }

        public bool TryGetValue(AnchorPair key, out OpeningGroup value)
        {
            return _items.TryGetValue(key, out value);
        }

        public OpeningGroup this[AnchorPair key]
        {
            get { return _items[key]; }
            set { _items[key] = value; }
        }

        public ICollection<AnchorPair> Keys
        {
            get { return _items.Keys; }
        }

        public ICollection<OpeningGroup> Values
        {
            get { return _items.Values; }
        }

        #endregion // IDictionary interface
    }



    /// <summary>
    /// Compares two openings on the same axis and sorts them based on 
    /// horizontal coordinates
    /// </summary>
    public class OpeningCreateCommandArgsHorizontalComparer : IComparer<OpeningArgs>
    {
        private static OpeningCreateCommandArgsHorizontalComparer _instance;

        public static OpeningCreateCommandArgsHorizontalComparer Instance
        {
            get { return _instance ?? (_instance = new OpeningCreateCommandArgsHorizontalComparer()); }
        }


        #region Implementation of IComparer<in Opening>

        public int Compare(OpeningArgs x, OpeningArgs y)
        {
            if (x.Wall.Axis != y.Wall.Axis)
                throw new ArgumentException("Openings on different axes cannot be compared");

            return x.HCoordinate.Value.CompareTo(y.HCoordinate.Value);
        }

        #endregion
    }


    /// <summary>
    /// Compares two openings on the same axis and sorts them based on 
    /// horizontal coordinates
    /// </summary>
    public class OpeningHorizontalComparer : IComparer<Opening>
    {
        private static OpeningHorizontalComparer _instance;

        public static OpeningHorizontalComparer Instance
        {
            get { return _instance ?? (_instance = new OpeningHorizontalComparer()); }
        }


        #region Implementation of IComparer<in Opening>

        public int Compare(Opening x, Opening y)
        {
            if (x.Axis != y.Axis)
                throw new ArgumentException("Openings on different axes cannot be compared");

            var xBounds = x.GetBounds(WallBoundsType.FramingInline);
            var yBounds = y.GetBounds(WallBoundsType.FramingInline);

            return ModelVerticalRectHorizontalComparer.Instance.Compare(xBounds, yBounds);
        }

        #endregion
    }


    #endregion // Supporting Types

    /// <summary>
    /// <para>Represents an opening in a wall, such as a door, window or roll-a-door.</para>
    /// <para><see cref="Parent"/> property for this class is a reference to the containing <see cref="ForeSite.Designer.BuildingModel.Wall">Wall</see> object.</para>
    /// </summary>
    public abstract class Opening : DimensionedComponent, IAnchor, IOpeningArgs, IComparable<Opening>
    {
        #region Static Helper Methods


        public static MetalFinish GetOpeningFinishEffective(MetalFinish openingMetalFinish, Building building)
        {
            if (openingMetalFinish != null)
                return openingMetalFinish;

            return (building != null)
                        ? building.OpeningFinishEffective
                        : null;
        }


        /// <summary>
        /// Returns a list of all unique vertical ranges occupied by single openings. Each item in 
        /// the list represents a unique head-height to sill-height range used by 1 or more openings 
        /// in the building (i.e. the ranges are not unioned into contiguous ranges).
        /// </summary>
        /// <param name="building"></param>
        /// <param name="filterMaximumHeight"></param>
        /// <param name="filterPartialHeightJambsOnly"></param>
        /// <param name="filterFixedYPositionOnly"></param>
        /// <param name="boundsType"></param>
        /// <returns></returns>
        public static IList<OpeningVerticalRangeInfo> GetOpeningsVerticalRanges(Building building,
                                                                                double filterMaximumHeight = 0.0,
                                                                                bool filterPartialHeightJambsOnly = false,
                                                                                bool filterFixedYPositionOnly = false,
                                                                                WallBoundsType boundsType = WallBoundsType.OpeningPart)
        {
            var openingsInfo = new Dictionary<ModelSpan, OpeningVerticalRangeInfo>();

            // If buiding-wide setting for auto window height is locked to a fixed height, then 
            // all windows will be effectively fixed position and can be treated as such.
            bool windowHeadHeightIsGloballyFixed = 
                filterFixedYPositionOnly 
                && (Math.Abs(building.WindowDefaultHeadHeightMax - building.WindowDefaultHeadHeightMin) < ModelPoint.Precision);


            foreach (var wall in building.Walls.GetValuesAs<Wall>())
            {
                foreach (var opening in wall.Openings.GetValuesAs<Opening>())
                {
                    // Skip openings that do not meet our filter criteria
                    if (filterPartialHeightJambsOnly && opening.HasFullHeightJambs)
                        continue;

                    if (filterMaximumHeight > 0.0 && opening.Height > filterMaximumHeight)
                        continue;

                    var window = opening as Window;
                    bool isAutoYWindow = (window != null && window.YMode != OpeningPositionMode.SpecifiedPosition);

                    if (isAutoYWindow && filterFixedYPositionOnly && !windowHeadHeightIsGloballyFixed)
                        continue;


                    // Get opening bounds and determine Y range of bounds height
                    ModelSpan openingYSpan;
                    if (isAutoYWindow)
                    {
                        // Window is automatic Y position

                        var openingBounds = opening.GetBounds(boundsType);
                        var openingHeightHeight = opening.Y + opening.Height;

                        // Get bounds for upper part of range
                            double offset = building.WindowDefaultHeadHeightMax - openingHeightHeight;
                            var upperLimitYSpan = new ModelSpan(ModelAxis.Y, openingBounds.YMin + offset, openingBounds.YMax + offset);

                        // Get bounds for lower part of range
                            offset = building.WindowDefaultHeadHeightMin - openingHeightHeight;
                            var lowerLimitYSpan = new ModelSpan(ModelAxis.Y, openingBounds.YMin + offset, openingBounds.YMax + offset);

                        openingYSpan = upperLimitYSpan.Intersect(lowerLimitYSpan);
                    }
                    else
                    {
                        
                        var openingBounds = opening.GetBounds(boundsType);
                        openingYSpan = new ModelSpan(ModelAxis.Y, openingBounds.YMin, openingBounds.YMax);                        
                    }

                    // Store number of occurrances
                    OpeningVerticalRangeInfo info;
                    if (!openingsInfo.TryGetValue(openingYSpan, out info))
                    {
                        info = new OpeningVerticalRangeInfo(opening, boundsType, openingYSpan);
                        openingsInfo.Add(openingYSpan, info);
                    }
                    else
                    {
                        info.MatchingOpenings.Add(opening);
                    }
                }
            }

            return new List<OpeningVerticalRangeInfo>(openingsInfo.Values);
        }

        /// <summary>
        /// Returns all openings of the specified type in the entire building
        /// </summary>
        /// <typeparam name="TOpening"></typeparam>
        /// <returns></returns>
        public static IList<TOpening> FindOpenings<TOpening>(Building building)
            where TOpening : Opening
        {
            if (building == null)
                throw new ArgumentNullException("building");

            List<TOpening> result = new List<TOpening>(building.Walls.Count + (building.Frames.Count * 2));
            foreach (var wall in building.Walls.GetValuesAs<Wall>())
            {
                foreach (var opening in wall.Openings.GetValuesAs<TOpening>())
                {
                    result.Add(opening);
                }
            }

            return result;
        }

        /// <summary>
        /// Returns the current offset between this opening and the specified target anchor. The target 
        /// anchor need not be part of a current link - any anchor can be used.
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <param name="targetAnchor"></param>
        /// <returns></returns>
        public static double GetEndAnchorOffsetToTarget(IOpeningArgs opening, WallEnd openingEnd, IAnchor targetAnchor)
        {
            if (targetAnchor == null)
                throw new ArgumentNullException("targetAnchor", "targetAnchor argument cannot be null in GetAnchorLinkOffsetFromAnchor()");

            // STEP 1: Determine which edge of the target anchor we should use
                ModelAxisDirection anchorEdge = GetEndAnchorLinkTargetEdge(opening, openingEnd);

            // STEP 2: Get the coordinate at the specified edge of the target Anchor
                double anchorCoordinate = targetAnchor.GetAnchorCoordinate(anchorEdge);

            // STEP 3: Calculate coordinate of opening edge
                double direction = (openingEnd == WallEnd.End2) ? 1.0 : -1.0;
                double openingEdgeCoordinate = opening.HCoordinateEffective + ((opening.Width / 2.0) * direction);

            // RETURN: Offset from edge of opening to the nearest edge of the target anchor
            return Math.Abs(anchorCoordinate - openingEdgeCoordinate);
        }


        /// <summary>
        /// Gets the target Anchor (not anchor link) at the specified index for 
        /// the specified end of this opening.
        /// </summary>
        /// <param name="opening"> </param>
        /// <param name="openingEnd"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public static IAnchor GetEndAnchor(IOpeningArgs opening, WallEnd openingEnd, int index = 0)
        {
            var anchorlink = opening.GetEndAnchorLinkArgs(openingEnd, index);
            return (anchorlink != null) ? anchorlink.TargetAnchor : null;
        }

        /// <summary>
        /// Attempts to get the specified anchor as a Wall Support
        /// </summary>
        /// <param name="opening"> </param>
        /// <param name="openingEnd"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public static IWallSupport GetEndWallSupport(IOpeningArgs opening, WallEnd openingEnd, int index = 0)
        {
            var anchor = GetEndAnchor(opening, openingEnd, index);
            if (anchor == null)
                return null;

            IWallSupport support = anchor as IWallSupport;
            if (support != null)
                return support;


            WallCorner wallCorner = anchor as WallCorner;
            if (wallCorner != null)
            {
                return wallCorner.Support;
            }

            if (opening.Wall.Axis == ModelAxis.X)
            {
                // TODO: Test this (if needed)
                PortalFrame portalFrame = anchor as PortalFrame;
                if (portalFrame != null)
                {
                    // Get support at intersection of frame and wall
                    return WallCorner.FindWallCornerSupport(portalFrame.GridlineX, opening.Wall.AxisGridline,
                                                            raiseExceptions: false);
                }
            }

            // UNKNOWN
            return null;
        }

        /// <summary>
        /// Returns the offset from the specified anchorlink
        /// </summary>
        /// <param name="opening"></param>
        /// <param name="end"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public static double GetEndAnchorOffset(IOpeningArgs opening, WallEnd end, int index = 0)
        {
            // STEP 1: Get anchor link
                var anchorLinkArgs = opening.GetEndAnchorLinkArgs(end, index);
                if (anchorLinkArgs == null)
                {
                    return double.NaN;
                }

            // RETURN: Offset specified in anchorlink
            return anchorLinkArgs.Offset;
        }


        public static Gridline GetEndAnchorGridline(IOpeningArgs opening, WallEnd end, int index)
        {
            var anchor = GetEndAnchor(opening, end, index);
            if (anchor == null)
                return null;

            switch (opening.Axis)
            {
                case ModelAxis.X:
                    return (end == WallEnd.End1) ?
                        anchor.GetAnchorGridline(ModelAxisDirection.Right) :
                        anchor.GetAnchorGridline(ModelAxisDirection.Left);
                case ModelAxis.Z:
                    return (end == WallEnd.End1) ?
                        anchor.GetAnchorGridline(ModelAxisDirection.Front) :
                        anchor.GetAnchorGridline(ModelAxisDirection.Rear);
                default:
                    throw new InvalidOperationException("Cannot get End2 Anchor Gridline as Opening Axis is invalid");
            }
        }


        public static double GetEndAnchorCoordinate(IOpeningArgs opening, WallEnd openingEnd, IAnchor anchor)
        {
            switch (opening.Axis)
            {
                case ModelAxis.X:
                    return (openingEnd == WallEnd.End1) ?
                        anchor.GetAnchorCoordinate(ModelAxisDirection.Right) :
                        anchor.GetAnchorCoordinate(ModelAxisDirection.Left);
                case ModelAxis.Z:
                    return (openingEnd == WallEnd.End1) ?
                        anchor.GetAnchorCoordinate(ModelAxisDirection.Front) :
                        anchor.GetAnchorCoordinate(ModelAxisDirection.Rear);
                default:
                    throw new InvalidOperationException("Cannot get End2 Anchor Coordinate as Opening Axis is invalid");
            }
        }

        public static double GetEndAnchorCoordinate(IOpeningArgs opening, WallEnd openingEnd, int index)
        {
            IAnchor anchor = GetEndAnchor(opening, openingEnd, index);
            if (anchor == null)
                return Double.NaN;

            return GetEndAnchorCoordinate(opening, openingEnd, anchor);
        }

        /// <summary>
        /// Calculates the anchor edge that will be used for an anchor at the specified end of an 
        /// opening on a given axis.
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <returns></returns>
        public static ModelAxisDirection GetEndAnchorLinkTargetEdge(IOpeningArgs opening, WallEnd openingEnd)
        {
            ModelAxis openingAxis = opening.Axis;
            if (openingAxis == ModelAxis.X)
            {
                return (openingEnd == WallEnd.End1)
                           ? ModelAxisDirection.Right
                           : ModelAxisDirection.Left;
            }

            if (openingAxis == ModelAxis.Z)
            {
                return (openingEnd == WallEnd.End1)
                           ? ModelAxisDirection.Front
                           : ModelAxisDirection.Rear;
            }

            throw new ArgumentOutOfRangeException("openingAxis",
                                                  "Cannot determine appropriate anchor link target direction from specified axis. Valid axes are X or Z");
        }


        /// <summary>
        /// Returns TRUE if any anchor offset associated with the specified 
        /// end of the opening is locked (thereby fixing the opening in position)
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <returns></returns>
        public static bool GetEndAnchorOffsetIsLocked(IOpeningArgs opening, WallEnd openingEnd)
        {
            for (int i = 0; i < opening.GetEndAnchorLinksCount(openingEnd); i++ )
            {
                var anchorLinkArgs = opening.GetEndAnchorLinkArgs(openingEnd, i);
                if (anchorLinkArgs.OffsetIsLocked)
                    return true;
            }

            // RETURN: FALSE - no items are locked
            return false;
        }

        /// <summary>
        /// Returns TRUE if the opening is in a fixed position (due to any anchor link offset being locked)
        /// </summary>
        /// <param name="opening"></param>
        /// <returns></returns>
        public static bool GetPositionIsLocked(IOpeningArgs opening)
        {
            return GetEndAnchorOffsetIsLocked(opening, WallEnd.End1)
                               || Opening.GetEndAnchorOffsetIsLocked(opening, WallEnd.End2);
        }

        public static double GetEnd1HCoordinate(double hCoordinateEffective, double width)
        {
            return hCoordinateEffective - (width / 2.0);
        }
        public static double GetEnd2HCoordinate(double hCoordinateEffective, double width)
        {
            return hCoordinateEffective + (width / 2.0);
        }
        public static double GetEndHCoordinate(double hCoordinateEffective, double width, WallEnd end)
        {
            if (!end.IsValidSingleEnd())
                throw new ArgumentOutOfRangeException("end", "end must be a valid single end (not a bitmask combination of values)");

            double multiplier = (double)end.ToAxisIncrement();
            return hCoordinateEffective + (width / 2.0 * multiplier);
        }

        #endregion



        #region Constants

        internal const char C_DimensionName_AnchorOffsetIndexSeparator = '+';
        internal const string C_DimensionName_End1AnchorOffset = "End1AnchorOffset";
        internal const string C_DimensionName_End2AnchorOffset = "End2AnchorOffset";

        internal const string C_DimensionName_End1AdjacentOpeningOffset = "End1AdjacentOpeningOffset";
        internal const string C_DimensionName_End2AdjacentOpeningOffset = "End2AdjacentOpeningOffset";

        internal const string C_DimensionName_Width = "Width";
        internal const string C_DimensionName_Height = "Height";
        internal const string C_DimensionName_Y = "Y";
        internal const string C_DimensionName_YHead = "YHead";

        internal const string C_PROPNAME_Definition = "Opening.Definition";
        internal const string C_PROPNAME_HCoordinate = "Opening.HCoordinate";
        internal const string C_PROPNAME_YMode = "Opening.YMode";
        internal const string C_PROPNAME_Y = "Opening.Y";
        internal const string C_PROPNAME_Width = "Opening.Width";
        internal const string C_PROPNAME_Height = "Opening.Height";

        internal const string C_PROPNAME_Axis = "Opening.Axis";
        internal const string C_PROPNAME_AxisGridline = "Opening.AxisGridline";

        internal const string C_PROPNAME_End1AnchorLinks = "Opening.End1AnchorLinks";
        internal const string C_PROPNAME_End2AnchorLinks = "Opening.End2AnchorLinks";

        internal const string C_PROPNAME_NextOpening = "Opening.NextOpening";
        internal const string C_PROPNAME_PreviousOpening = "Opening.PreviousOpening";
        internal const string C_PROPNAME_NextOpeningOffset = "Opening.NextOpeningOffset";
        internal const string C_PROPNAME_PreviousOpeningOffset = "Opening.PreviousOpeningOffset";


        internal const string C_PROPNAME_IsSupportBisectable = "Opening.IsSupportBisectable";

        internal const string C_PROPNAME_End1OpeningMullion = "Opening.End1OpeningMullion";
        internal const string C_PROPNAME_End2OpeningMullion = "Opening.End2OpeningMullion";

        internal const string C_PROPNAME_End1LinkedMullion = "Opening.End1LinkedMullion";
        internal const string C_PROPNAME_End2LinkedMullion = "Opening.End2LinkedMullion";


        internal const string C_PROPNAME_HeadFlashingIsFitted = "Opening.HeadFlashingIsFitted";
        internal const string C_PROPNAME_HeadFlashingPart = "Opening.HeadFlashingPart";
        internal const string C_PROPNAME_End1SideFlashingIsFitted = "Opening.End1SideFlashingIsFitted";
        internal const string C_PROPNAME_End2SideFlashingIsFitted = "Opening.End2SideFlashingIsFitted";
        internal const string C_PROPNAME_End1SideFlashingPart = "Opening.End1SideFlashingPart";
        internal const string C_PROPNAME_End2SideFlashingPart = "Opening.End2SideFlashingPart";

        internal const string C_PROPNAME_HCoordinateOffset = "Opening.HCoordinateOffset";

        internal const string C_PROPNAME_IncludeOpeningInPartsList = "Opening.IncludeOpeningInPartsList";



        public static readonly string DimensionName_End1AnchorOffset = C_DimensionName_End1AnchorOffset;
        public static readonly string DimensionName_End2AnchorOffset = C_DimensionName_End2AnchorOffset;

        public static readonly string DimensionName_End1AdjacentOpeningOffset =
            C_DimensionName_End1AdjacentOpeningOffset;

        public static readonly string DimensionName_End2AdjacentOpeningOffset =
            C_DimensionName_End2AdjacentOpeningOffset;

        public static readonly string DimensionName_Width = C_DimensionName_Width;
        public static readonly string DimensionName_Height = C_DimensionName_Height;
        public static readonly string DimensionName_Y = C_DimensionName_Y;

        #endregion // Constants



        #region Instance Members

        #region Field Declarations

        private EntityPropertyValueStatus _yModeStatus;
        private OpeningPositionMode _yMode;

        private OrderedChildEntityPropertyValue _end1AnchorLinks;
        private OrderedChildEntityPropertyValue _end2AnchorLinks;

        private Opening _previousOpening;
        private Opening _nextOpening;

        private double _previousOpeningOffset;
        private double _end1AnchorOffset;
        private double _end2AnchorOffset;

        private double _hCoordinate;
        private double _hCoordinateOffset;

        private double _y;

        private bool _includeOpeningInPartsList;
        

        /// <summary>
        /// This flag records when the PreviousOpeningOffset property is assigned a value. It 
        /// is used to determine whether the current dimension length of the 
        /// End1AdjacentOpening (i.e. the previous opening) should be automatically applied 
        /// to the PreviousOpeningOffset property when the corresponding dimension is locked. 
        /// Doing so prevents an old value of PreviousOpeningOffset from suddenly taking 
        /// effect and causing the opening to "jump" when the user clicks the dimension lock 
        /// icon without setting a length.
        /// </summary>
        private double _previousOpeningOffsetApplied = -1.0;

        private double _end1AnchorOffsetApplied = -1.0;
        private double _end2AnchorOffsetApplied = -1.0;

        // Provides information about the "class" of opening
        private OpeningSupplierPart _definition;

        private bool? _isSupportBisectable;

        //private Mullion _end1LinkedMullion;
        //private Mullion _end2LinkedMullion;

        private EntityPropertyValueStatus _flashingFinishStatus;
        private MetalFinish _flashingFinish;

        private EntityPropertyValueStatus _openingFinishStatus;
        private MetalFinish _openingFinish;

        #endregion // Field Declarations


        #region Constructors

        protected Opening(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
        }

        #endregion



        #region Public Methods

        /// <summary>
        /// Refreshes linked mullions, attaching to, or creating new mullions as 
        /// required. This is called as part of the parent WallSpan's 
        /// "RefreshSupports" method.
        /// </summary>
        public abstract void FormatOpeningMullions();


        public abstract void FormatFlashings();


        /// <summary>
        /// Gets the amount of "open" space to the "left" or "right" of the opening. This is 
        /// used to determine the maximum distance the opening may be moved in either 
        /// direction
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <returns></returns>
        public double GetAdjacentSpaceLength(WallEnd openingEnd)
        {
            if (openingEnd != WallEnd.End1 && openingEnd != WallEnd.End2)
                throw new ArgumentOutOfRangeException("openingEnd");

            var adjacentOpening = this.GetAdjacentOpening(openingEnd);

            // STEP 1: Fetch adjacent opening distance
            double adjacentOpeningDistance = Double.MaxValue;
            if (adjacentOpening != null)
            {
                var adjacentOpeningDimension = this.GetDimensionInstance(
                    (openingEnd == WallEnd.End1)
                        ? C_DimensionName_End1AdjacentOpeningOffset
                        : C_DimensionName_End2AdjacentOpeningOffset,
                    null
                    );
                if (adjacentOpeningDimension != null)
                    adjacentOpeningDistance = adjacentOpeningDimension.Length;
            }

            // STEP 2: Fetch distance to nearest anchor
            DimensionBase adjacentAnchorDimension = this.GetEndAnchorDimensionInstance(openingEnd, 0, null);
            double adjacentAnchorDistance = (adjacentAnchorDimension != null)
                                                ? adjacentAnchorDimension.Length
                                                : Double.MaxValue;

            return Math.Min(adjacentAnchorDistance, adjacentOpeningDistance);
        }


        public ISupport GetAdjacentFixedSupport(WallEnd openingEnd)
        {
            //ModelAxisDirection openingEndDirection = this.Axis.GetDirection(openingEnd.ToAxisIncrement());
            OrderedChildEntityPropertyValue anchorLinks = this.GetEndAnchorLinks(openingEnd);

            for (int i = 0; i < anchorLinks.Count; i++)
            {
                AnchorLink anchorLink = anchorLinks.GetValueAs<AnchorLink>(i);
                if (anchorLink == null)
                    continue;

                WallCorner anchorCorner = anchorLink.TargetAnchorComponent as WallCorner;
                ISupport anchorSupport = (anchorCorner != null) 
                    ? anchorCorner.Support 
                    : anchorLink.TargetAnchorComponent as ISupport;

                if (anchorSupport != null)
                {
                    return anchorSupport;
                }
            }

            // RETURN: Support not found in given direction
            return null;
        }

        



        public Opening GetAdjacentOpening(WallEnd openingEnd)
        {
            switch (openingEnd)
            {
                case WallEnd.End1:
                    return this.PreviousOpening;
                case WallEnd.End2:
                    return this.NextOpening;
                default:
                    throw new ArgumentOutOfRangeException("openingEnd");
            }
        }

        /// <summary>
        /// Gets a list of openings adjacent to this one, arranged in ascending 
        /// order outwards from this opening.
        /// </summary>
        /// <param name="end"></param>
        /// <param name="breakAtLockedOpenings"></param>
        /// <returns></returns>
        public List<Opening> GetAdjacentOpenings(WallEnd end, bool breakAtLockedOpenings = true)
        {
            return GetAdjacentOpenings(end, this, includeOpeningInResult: false,
                                       breakAtLockedOpenings: breakAtLockedOpenings);
        }

        /// <summary>
        /// Gets a list of adjacent openings, outwards from the specified opening, 
        /// optionally including the initial opening in the result.
        /// </summary>
        /// <param name="end"></param>
        /// <param name="opening"></param>
        /// <param name="breakAtLockedOpenings"></param>
        /// <param name="includeOpeningInResult"></param>
        /// <returns></returns>
        public static List<Opening> GetAdjacentOpenings(WallEnd end, Opening opening, bool breakAtLockedOpenings = true,
                                                        bool includeOpeningInResult = true)
        {
            var result = new List<Opening>(8);

            int recurseCount = 0;
            Opening initialOpening = opening;
            while (opening != null)
            {
                recurseCount++;
                if (recurseCount > 255)
                    throw new Exception("Recursed too many times following chain of Adjacent opening references");

                // If we encounter an opening that is "locked" to its anchor reference 
                // then we will end the group there, but include it.
                if (breakAtLockedOpenings)
                {
                    if (Opening.GetEndAnchorOffsetIsLocked(opening, WallEnd.End1) ||
                        Opening.GetEndAnchorOffsetIsLocked(opening, WallEnd.End2))
                    {
                        break;
                    }
                }

                // Append opening to collection
                if (includeOpeningInResult || opening != initialOpening)
                {
                    result.Add(opening);
                }

                // Recurse into next opening
                opening = opening.GetAdjacentOpening(end);
            }

            return result;
        }


        /// <summary>
        /// Returns one of a number of "interesting" anchors (used by standard dimensioning 
        /// methods)
        /// </summary>
        /// <param name="openingEnd">Defines the direction from the opening to search for the specified anchor</param>
        /// <param name="anchorAlias"></param>
        /// <returns></returns>
        public IAnchor GetEndAnchorByAlias(WallEnd openingEnd, OpeningEndAnchorAlias anchorAlias)
        {
            switch (anchorAlias)
            {
                case OpeningEndAnchorAlias.WallEndAnchor:
                    return this.GetWallEndAnchor(openingEnd);

                case OpeningEndAnchorAlias.BuildingEdgeAnchor:
                    return this.GetBuildingEdgeAnchor(openingEnd);

                default:
                    throw new ArgumentOutOfRangeException("anchorAlias");
            }
        }


        /// <summary>
        /// Returns the appropriate anchor component for alignment to the end of the parent 
        /// wall. For openings in side walls this will be the portal frame at the specified 
        /// end of the wall. For openings in end walls it will be either a mullion, column, or 
        /// awning column.
        /// </summary>
        /// <param name="wallEnd"></param>
        /// <param name="wall"></param>
        /// <returns></returns>
        public IAnchor GetWallEndAnchor(WallEnd wallEnd)
        {
            // STEP 1: Check state
            Wall wall = this.ParentWall;
            if (wall == null)
                throw new InvalidOperationException(
                    "Opening is not correctly initialised. It is not associated with any wall.");

            // STEP 2: Check wall state
            var corner = wall.GetWallCorner(wallEnd);
            if (corner == null)
                throw new InvalidOperationException(
                    String.Format(
                        "Wall is not correctly initialised. Corner at end {0} is NULL. Could not get wall corner at specified end of parent wall.",
                        wallEnd));

            // STEP 3: RETURN appropriate anchors for side or end walls
            switch (wall.Axis)
            {
                case ModelAxis.X:
                    // OPTION 1: Side Wall
                    {
                        PortalFrame result = corner.PortalFrame;
                        if (result == null)
                            throw new ArgumentException(
                                String.Format(
                                    "Wall corner at end {0} is not correctly initialised. It is not associated with a portal frame!",
                                    wallEnd));

                        return result;
                    }

                case ModelAxis.Z:
                    // OPTION 2: End Wall
                    {
                        IWallSupport result = corner.Support;
                        if (result == null)
                            throw new ArgumentException(
                                String.Format(
                                    "Wall corner at end {0} is not correctly initialised. It is not associated with any support!",
                                    wallEnd));

                        return result;
                    }

                default:
                    throw new ArgumentException("Wall is not correctly initialised. Axis is not set to X or Z");
            }
        }

        /// <summary>
        /// Returns the direction that the specified end of the opening points
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <returns></returns>
        public ModelAxisDirection GetOpeningEndDirection(WallEnd openingEnd)
        {
            // STEP 1: Validate argument
            if (openingEnd != WallEnd.End1 && openingEnd != WallEnd.End2)
                throw new ArgumentOutOfRangeException("openingEnd");

            // STEP 2: RETURN direction
            switch (this.Axis)
            {
                case ModelAxis.X:
                    return (openingEnd == WallEnd.End1)
                               ? ModelAxisDirection.Left
                               : ModelAxisDirection.Right;

                case ModelAxis.Z:
                    return (openingEnd == WallEnd.End1)
                               ? ModelAxisDirection.Rear
                               : ModelAxisDirection.Front;

                default:
                    throw new InvalidOperationException("Opening does not specify a valid axis");
            }
        }

        /// <summary>
        /// Gets the coordinate at the edge of the building along the plane 
        /// of the wall that this opening resides in.
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <returns></returns>
        public double GetBuildingEdgeCoordinate(WallEnd openingEnd)
        {
            // TODO: Need to account for side walls under awnings

            // STEP 1: Get anchor component at edge of building in line with wall.
            IAnchor edgeAnchor = this.GetBuildingEdgeAnchor(openingEnd);

            // STEP 2: Determine appropriate coordinate for building edge near anchor
            switch (this.Axis)
            {
                case ModelAxis.X:
                    // OPTION 2a: Side Wall (left / right edge coordinate)
                    // TODO: Need to account for side walls under awnings
                    return Building.GetAnchorCoordinate(this.GetOpeningEndDirection(openingEnd));

                case ModelAxis.Z:
                    // OPTION 2b: End Wall (front / rear edge coordinate)
                    var edgeAnchorAwningSupport = edgeAnchor as AwningSupport;
                    if (edgeAnchorAwningSupport != null)
                    {
                        // Edge is under an awning
                        return edgeAnchorAwningSupport.ParentAwning.OuterZCoordinate;
                    }

                    var edgeAnchorFrameSupport = edgeAnchor as PortalFrameSupport;
                    if (edgeAnchorFrameSupport != null)
                    {
                        return (edgeAnchorFrameSupport.SupportPosition == ModelAxisDirection.Front)
                                   ? Building.FrontZCoordinate
                                   : Building.RearZCoordinate;

                    }

                    throw new Exception(
                        String.Format("Could not determine building edge coordinate in line with opening {0}", this));

                default:
                    // Call to GetBuildingEdgeAnchor will throw exception if axis is 
                    // invalid - we won't actually get here - but this will keep the 
                    // compiler happy!
                    throw new InvalidOperationException("Opening does not specify a valid axis");
            }
        }

        /// <summary>
        /// Returns the appropiate anchor for the edge of the building along the line 
        /// of the wall that this opening resides in.
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <returns></returns>
        public IAnchor GetBuildingEdgeAnchor(WallEnd openingEnd)
        {
            // STEP 1: Check state
            var building = this.Building;
            if (building == null)
                throw new InvalidOperationException(
                    "Cannot get building edge anchor. The opening does not reference a valid building object.");

            // STEP 2: RETURN appropriate end anchor
            switch (this.Axis)
            {
                case ModelAxis.X:
                    // OPTION 3a: Side Wall Opening
                    // TODO: Need to account for side walls under awnings
                    return openingEnd == WallEnd.End1
                               ? building.LeftBoundingPortalFrame
                               : building.RightBoundingPortalFrame;


                case ModelAxis.Z:
                    // OPTION 3b: End wall opening
                    var wall = this.ParentWall;
                    if (wall == null)
                        throw new InvalidOperationException(
                            "Cannot get wall end anchor. This opening is not a child of any wall.");


                    // Convert "Opening End" (1 vs 2) enum to direction (front vs rear)
                    ModelAxisDirection buildingEdge = openingEnd == WallEnd.End1
                                                          ? ModelAxisDirection.Rear
                                                          : ModelAxisDirection.Front;

                    // Get wall corner at far end of wall for the specified end of the opening (i.e. high end vs low end)
                    var wallCorner = wall.GetWallCorner(openingEnd);
                    if (wallCorner == null)
                        throw new Exception(
                            "Could not get wall corner at specified end of parent wall. Cannot determine wall end anchor for opening.");

                    // Get portal frame that the end wall / opening are attached to.
                    var portalFrame = wallCorner.PortalFrame;
                    var awningFrame = portalFrame.GetAwningFrame(openingEnd == WallEnd.End1
                                                                     ? ModelAxisDirection.Rear
                                                                     : ModelAxisDirection.Front);

                    // RETURN appropriate anchor
                    // OPTION 1: RETURN support from awning frame (extension to portal frame)
                    if (awningFrame != null)
                        return awningFrame.Support as IAnchor;

                    // OPTION 2: RETURN support at end of portal frame
                    return portalFrame.GetSupport(buildingEdge) as IAnchor;


                default:
                    throw new InvalidOperationException("Opening does not specify a valid axis");
            }
        }


        /// <summary>
        /// Returns a rectangle representing the bounds of the opening for either 
        /// sheeting, or framing (i.e. the "hole" that should be punched in either)
        /// </summary>
        /// <param name="boundsType"></param>
        /// <param name="forceRefresh">Force a refresh of any cached data</param>
        /// <returns></returns>
        public ModelVerticalRect GetBounds(WallBoundsType boundsType, bool forceRefresh = false)
        {
            if (_openingBounds == null)
                _openingBounds = new Dictionary<WallBoundsType, ModelVerticalRect>();

            ModelVerticalRect result;
            if (forceRefresh || !_openingBounds.TryGetValue(boundsType, out result))
            {
                result = this.DoGetBounds(boundsType, GeometryType.AsConstructed);
                _openingBounds[boundsType] = result;
            }

            return result;
        }

        private Dictionary<WallBoundsType, ModelVerticalRect> _openingBounds;

        /// <summary>
        /// Specifies the minimum length of sheeting that will be retained under the opening. If the 
        /// opening is less than this threshhold from the bottom of the wall, then the sheeting 
        /// opening will be extended so that the bottom of the wall is cut out.
        /// </summary>
        internal const double C_UNDERNEATH_SHEETING_MIN = 50.0;

        protected virtual ModelVerticalRect DoGetBounds(WallBoundsType boundsType, GeometryType geometryType)
        {
            double hMin = this.HCoordinateEffective - (this.Width/2);
            double hMax = hMin + this.Width;
            double height = this.Height;
            double yMin = this.Y;
            double width = this.Width;

            switch (boundsType)
            {
                case WallBoundsType.Sheeting:
                    // Get bounds of parent wallspan
                    var wallSpanBounds = (this.ParentWallSpan != null)
                                             ? this.ParentWallSpan.GetWallBounds(WallBoundsType.Sheeting, geometryType)
                                             : null;

                    // Adjust size of opening if necessary - extending downwards to meet the bottom 
                    // of the wall sheeting where necessary (e.g. RAD at slab edge where wall 
                    // sheeting continues past slab to form a "lip")
                    if (wallSpanBounds != null)
                    {
                        var wallSpanBottomYRange = wallSpanBounds.GetYRangeBetween(hMin, hMax, WallSectionYPosition.Lower);

                        double wallSheetUnder = (yMin - wallSpanBottomYRange.Max);
                        if (wallSheetUnder < C_UNDERNEATH_SHEETING_MIN)
                        {
                            yMin -= wallSheetUnder;
                            height += wallSheetUnder;
                        }
                    }

                    break; // Use default result

                //case WallBoundsType.FramingBehind:
                //case WallBoundsType.FramingInline:
                //case WallBoundsType.OpeningPart:
                default:
                    break; // Use Default Result

            }



            // Default code, simply return bounds matching opening dimensions
            return new ModelVerticalRect(
                this.Axis,
                hMin,
                yMin,
                width,
                height
                );

        }




        public static bool TryGetPositionFromLockedEndAnchor(Opening opening, WallEnd openingEnd, double widthProposed,
                                                             out double hCoordinateEffective)
        {
            // TODO: Consider encapsulating an OpeningArgs object inside every Opening Entity so that this code can be shared between live and proposed openings

            if (opening == null)
                throw new ArgumentNullException("opening");


            var anchorLinks = opening.GetEndAnchorLinks(openingEnd);

            double direction = (openingEnd == WallEnd.End2) ? -1.0 : 1.0;

            foreach (var link in anchorLinks.GetValuesAs<AnchorLink>())
            {
                if (!link.OffsetIsLocked)
                    continue;

                hCoordinateEffective = link.TargetAnchorCoordinate + ((link.Offset + (widthProposed/2.0))*direction);
                return true;
            }

            // RETURN: No locked anchors
            hCoordinateEffective = double.NaN;
            return false;
        }


        #endregion



        #region Public Properties (Non-CMF)

        /// <summary>
        /// Flags whether the opening's position is current. If this is FALSE then 
        /// the position (HCoordinate) will require recalculating.
        /// </summary>
        public bool PositionIsCurrent { get; set; }


        #region Bounding Gridline Properties

        protected override Gridline DoGetLeftBoundingGridline(ComponentBoundsType boundsType)
        {
            return (this.Axis == ModelAxis.Z) ? this.AxisGridline : null;
        }

        protected override Gridline DoGetRightBoundingGridline(ComponentBoundsType boundsType)
        {
            return (this.Axis == ModelAxis.Z) ? this.AxisGridline : null;
        }

        protected override Gridline DoGetRearBoundingGridline(ComponentBoundsType boundsType)
        {
            return (this.Axis == ModelAxis.X) ? this.AxisGridline : null;
        }

        protected override Gridline DoGetFrontBoundingGridline(ComponentBoundsType boundsType)
        {
            return (this.Axis == ModelAxis.X) ? this.AxisGridline : null;
        }

        public override bool DoGetHasBoundingXGridlines(ComponentBoundsType boundsType)
        {
            return (this.Axis == ModelAxis.Z);
        }

        public override bool DoGetHasBoundingZGridlines(ComponentBoundsType boundsType)
        {
            return (this.Axis == ModelAxis.X);
        }

        public override bool DoGetHasBoundingYGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }






        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            switch (direction)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                    switch (this.Axis)
                    {
                        case ModelAxis.X:
                            // Side Wall Opening
                            return this.ParentWall.GetBoundingCoordinate(direction, boundsType);

                        case ModelAxis.Z:
                            // End Wall Opening
                            return (direction == ModelAxisDirection.Front)
                                       ? this.GetBounds(WallBoundsType.FramingInline).HMax
                                       : this.GetBounds(WallBoundsType.FramingInline).HMin;

                        default:
                            return 0.0;
                    }

                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    switch (this.Axis)
                    {
                        case ModelAxis.X:
                            // Side Wall Opening
                            return (direction == ModelAxisDirection.Right)
                                       ? this.GetBounds(WallBoundsType.FramingInline).HMax
                                       : this.GetBounds(WallBoundsType.FramingInline).HMin;

                        case ModelAxis.Z:
                            // End Wall Opening
                            return this.ParentWall.GetBoundingCoordinate(direction, boundsType);

                        default:
                            return 0.0;
                    }

                case ModelAxisDirection.Bottom:
                    return this.Y;

                case ModelAxisDirection.Top:
                    return this.Y + this.Height;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }



        #endregion


        public virtual string Label
        {
            get { return (this.Definition != null) ? this.Definition.PartNumber : ""; }
        }

        /// <summary>
        /// Returns TRUE if the openign is supported by full height jambs, which run 
        /// from the ground to the rafter or eave and break girts.
        /// </summary>
        public abstract bool HasFullHeightJambs { get; }


        public abstract Flashing SideFlashingType { get; }

        public virtual Flashing HeadFlashingType
        {
            get
            {
                var wallSheet = this.ParentWall.SheetingProfile;
                return (wallSheet != null)
                           ? wallSheet.OpeningHeadFlashingPart
                           : this.Environment.GetEntityAs<Flashing>(CFlashing.EntityType.ENTITYID_YLSM_HEH);
            }
        }



        /// <summary>
        /// Gets a value that specifies whether this opening can be bisected by a support. 
        /// Openings that cannot be bisected by a support form an "obstacle" to the 
        /// positioning of intermediate supports (e.g. Mullions). This method returns the 
        /// "default" value for the CMF class, and can be overridden for a specific 
        /// opening instance.
        /// </summary>
        protected abstract bool IsSupportBisectableDefault { get; }


        /// <summary>
        /// Gets the index of this opening across the entire building. Indexes are unique to 
        /// openings of a certain class (i.e. there could be a RAD #0 and a Window #0)
        /// </summary>
        /// <returns></returns>
        protected abstract int DoGetOpeningIndex();


        /// <summary>
        /// The axis that runs parallel to the opennings.
        /// Z Axis for end wall openings
        /// X axis for side wall openings
        /// NONE if the opening is not initialised with a reference to a parent Wall
        /// </summary>
        public ModelAxis Axis
        {
            get
            {
                return (this.ParentWall != null)
                           ? this.ParentWall.Axis
                           : ModelAxis.NONE;
            }
        }

        /// <summary>
        /// Returns a point that can serve as the point of origin for a label describing 
        /// the opening. A fixed drawing offset may then be applied to this model point 
        /// once it is translated to a drawing coordinate.
        /// </summary>
        public virtual ModelPoint GetLabelCenterPoint(ModelAxisDirection viewDirection)
        {
            var result = this.GetCenterPoint(WallBoundsType.Sheeting);

            if (this.ParentWall != null)
            {
                switch (this.Axis)
                {
                    case ModelAxis.Z:
                        result.X = this.ParentWall.OuterCoordinate;
                        break;
                    case ModelAxis.X:
                        result.Y = this.ParentWall.OuterCoordinate;
                        break;
                }
            }

            return result;
        }

        /// <summary>
        /// Returns the direction that the label should "hang" away from the origin point. A return 
        /// value of "ALL" indicates that the origin should serve as the center of the label.
        /// </summary>
        /// <param name="viewDirection"></param>
        /// <returns></returns>
        public virtual ModelAxisDirection GetLabelHangDirection(ModelAxisDirection viewDirection)
        {
            if (viewDirection != ModelAxisDirection.Top)
                return ModelAxisDirection.ALL;

            return this.FaceDirection;
        }


        /// <summary>
        /// Returns a point in the center of the opening
        /// </summary>
        /// <param name="boundsType"></param>
        /// <returns></returns>
        public ModelPoint GetCenterPoint(WallBoundsType boundsType)
        {
            var bounds = this.GetBounds(boundsType);

            return new ModelPoint(this.Axis, (bounds.HMax + bounds.HMin)/2.0, (bounds.YMin + bounds.YMax)/2.0,
                                  this.AxisGridline.Coordinate);
        }

        /// <summary>
        /// <para>Gridline that runs parallel to the opening axis (with a location on the axis 
        /// perpendicular to the opening's axis).</para>
        /// <para>End wall opening would reference an X Gridline</para>
        /// <para>Side wall opening would reference a Z Gridline</para>
        /// </summary>
        public Gridline AxisGridline
        {
            get
            {
                return (this.ParentWall != null)
                           ? this.ParentWall.AxisGridline
                           : null;
            }
        }

        /// <summary>
        /// Gets the direction that the outside of the opening faces toward. This is the 
        /// same as the parent wall Face Direction
        /// </summary>
        public ModelAxisDirection FaceDirection
        {
            get
            {
                var wall = this.ParentWall;
                return (wall == null)
                           ? ModelAxisDirection.NONE
                           : wall.WallFaceDirection;
            }
        }

        /// <summary>
        /// Gets the parent Wall
        /// </summary>
        public Wall ParentWall
        {
            get
            {
                if (this.Parent == null)
                    return null;

                Wall result = this.Parent as Wall;
                if (result == null)
                    throw new Exception("Invalid Parent: Parent of Wall opening is not a Wall.");

                return result;
            }
        }

        /// <summary>
        /// Gets the parent Wall Span
        /// </summary>
        public WallSpan ParentWallSpan
        {
            get
            {
                return (this.ParentWall == null)
                           ? null
                           : this.ParentWall.WallSpan;
            }
        }

        /// <summary>
        /// Returns a single parent structure over the opening. If an opening fits within two 
        /// parent structures then the lowest parent structure will be returned.
        /// </summary>
        public IWallParentStructure ParentStructure
        {
            get
            {
                var parentWall = this.ParentWall;
                if (parentWall == null)
                    return null;

                // STEP 1: Call on parent wall to determine parent structure(s)
                var parents = this.ParentWall.ParentStructures.ToArray<IWallParentStructure>();
                if (parents == null)
                    return null;

                if (parents.Length == 1)
                    return parents[0];

                // STEP 2: The parent wall passes under multiple structures (main building / 
                //         awning(s)). Determine which one is above this opening
                double overheadHeight = double.MaxValue;
                IWallParentStructure result = null;
                foreach (var parentStructure in parents)
                {
                    var parentStructureComponent = parentStructure as Component;
                    if (parentStructureComponent == null)
                        continue;

                    if (parentStructureComponent.IntersectsComponent(this, ModelAxis.X | ModelAxis.Z,
                                                                     ComponentInterferenceTestMethod.ByBounds))
                    {
                        double topCoord = parentStructure.GetBoundingCoordinate(ModelAxisDirection.Top);
                        if (topCoord < overheadHeight)
                        {
                            overheadHeight = topCoord;
                            result = parentStructure;
                        }
                    }
                }

                // RETURN: Lowest parent structure
                return result;
            }
        }



        /// <summary>
        /// Specifies whether this opening is a fixed size. If an opening is a fixed size, then 
        /// attempts to set width or height will result in an exception.
        /// </summary>
        public abstract bool IsFixedSize { get; }


        /// <summary>
        /// Gets or sets (if allowed) the Width of the opening. This May be a CMF property 
        /// if a derived class of opening implements it - or it may be a fixed property 
        /// derived from some other source.
        /// </summary>
        public abstract double Width { get; set; }


        /// <summary>
        /// Gets or sets (if allowed) the Height of the opening. This May be a CMF property 
        /// if a derived class of opening implements it - or it may be a fixed property 
        /// derived from some other source.
        /// </summary>
        public abstract double Height { get; set; }

        public OpeningPositionMode HCoordinateMode
        {
            get { throw new NotImplementedException(); }
        }


        /// <summary>
        /// Returns TRUE if sheeting should be removed to make room for this opening. Some 
        /// smaller openings may not remove sheeting, allowing for flexible placement on-site 
        /// (sheeting is simply supplied to cover the opening and is cut on-site).
        /// </summary>
        public abstract bool ExcludesSheeting { get; }



        public bool End1JambIsRequired
        {
            get { throw new NotImplementedException(); }
        }

        public virtual LinearMetal End1JambMaterial
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public virtual double End1ClearanceMin
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public virtual bool End2JambIsRequired
        {
            get { throw new NotImplementedException(); }
        }

        public virtual LinearMetal End2JambMaterial
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public virtual double End2ClearanceMin
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public virtual double HeadClearanceMin
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }



        /// <summary>
        /// Gets whether the opening part (i.e. the door / window / rad etc) is to 
        /// be supplioed by the customer. This could be because the opening part is 
        /// configured as a customer-supplied part, or because this specific opening 
        /// has been set to be customer supplied.
        /// </summary>
        public bool IsCustomerSuppliedOpeningPart
        {
            get
            {
                if (!this.IncludeOpeningInPartsList)
                {
                    return true;
                }

                if (this.Definition != null && this.Definition.IsCustomerSupplied)
                {
                    return true;
                }

                return false;
            }
        }


        #endregion // Public Properties (Non-CMF)



        #region CMF Properties


        public OpeningPositionMode YMode
        {
            get { return this.GetValue(C_PROPNAME_YMode, this._yModeStatus, ref this._yMode); }
            set { this.SetSimplePropertyValue(C_PROPNAME_YMode, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public MetalFinish OpeningFinishEffective
        {
            get { return Opening.GetOpeningFinishEffective(this.OpeningFinish, this.Building); }
        }

        public MetalFinish OpeningFinish
        {
            get { return this.GetValue(Building.PROPNAME_OpeningFinish, this._openingFinishStatus, ref this._openingFinish); }
            set { this.SetSimplePropertyValue(Building.PROPNAME_OpeningFinish, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public MetalFinish FlashingFinishEffective
        {
            get { return this.FlashingFinish ?? this.Building.FlashingFinishEffective; }
        }

        public MetalFinish FlashingFinish
        {
            get
            {
                return this.GetValue(Building.PROPNAME_FlashingFinish, this._flashingFinishStatus,
                                     ref this._flashingFinish);
            }
            set
            {
                this.SetSimplePropertyValue(Building.PROPNAME_FlashingFinish, value,
                                            PropertySetArgs.SystemSpecifiedValue);
            }
        }


        /// <summary>
        /// End 1 Opening Mullion (Jamb).
        /// </summary>
        public OpeningMullion End1OpeningMullion { get; set; }

        /// <summary>
        /// End 2 Opening Mullion (Jamb).
        /// </summary>
        public OpeningMullion End2OpeningMullion { get; set; }



        public OpeningMullion GetEndOpeningMullion(WallEnd openingEnd)
        {
            switch (openingEnd)
            {
                case WallEnd.End1:
                    return End1OpeningMullion;
                case WallEnd.End2:
                    return End2OpeningMullion;
                default:
                    throw new ArgumentOutOfRangeException("openingEnd");
            }
        }

        public void SetEndOpeningMullion(WallEnd openingEnd, OpeningMullion value)
        {
            switch (openingEnd)
            {
                case WallEnd.End1:
                    this.SetSimplePropertyValue(C_PROPNAME_End1OpeningMullion, value,
                                                PropertySetArgs.SystemSpecifiedValue);
                    break;
                case WallEnd.End2:
                    this.SetSimplePropertyValue(C_PROPNAME_End2OpeningMullion, value,
                                                PropertySetArgs.SystemSpecifiedValue);
                    break;
                default:
                    throw new ArgumentOutOfRangeException("openingEnd");
            }
        }


        //public Mullion GetEndLinkedMullion(WallEnd openingEnd)
        //{
        //    switch (openingEnd)
        //    {
        //        case WallEnd.End1:
        //            return this.End1LinkedMullion;
        //        case WallEnd.End2:
        //            return this.End2LinkedMullion;
        //        default:
        //            throw new ArgumentOutOfRangeException("openingEnd");
        //    }
        //}
        //public void SetEndLinkedMullion(WallEnd openingEnd, Mullion value)
        //{
        //    switch (openingEnd)
        //    {
        //        case WallEnd.End1:
        //            this.End1LinkedMullion = value;
        //            break;
        //        case WallEnd.End2:
        //            this.End2LinkedMullion = value;
        //            break;
        //        default:
        //            throw new ArgumentOutOfRangeException("openingEnd");
        //    }
        //}



        public OpeningSupplierPart Definition
        {
            get { return _definition; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Definition, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public double HCoordinateEffective
        {
            get { return this.HCoordinate + this.HCoordinateOffset; }
            set { this.HCoordinate = value - this.HCoordinateOffset; }
        }


        /// <summary>
        /// Absolute Horizontal (X or Z) coordinate.
        /// </summary>
        public double HCoordinate
        {
            get { return _hCoordinate; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_HCoordinate, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        /// <summary>
        /// Offset from horizontal coordinate (usually at centre of opening). This 
        /// is most useful with automatically positioned openings, where the framing 
        /// may be assymetrical
        /// </summary>
        public double HCoordinateOffset
        {
            get { return _hCoordinateOffset; }
            set
            {
                SetSimplePropertyValue(EntityType.PROPNAME_HCoordinateOffset, value, PropertySetArgs.SystemSpecifiedValue);
            }
        }


        /// <summary>
        /// Specifies whether the door/window inside the opening will be supplied. Specifying 
        /// that openings are not to be supplied is useful when customers will source their 
        /// own, or already have parts on hand.
        /// </summary>
        public bool IncludeOpeningInPartsList
        {
            get { return _includeOpeningInPartsList; }
            set
            {
                SetSimplePropertyValue(EntityType.PROPNAME_IncludeOpeningInPartsList, value,
                                       PropertySetArgs.SystemSpecifiedValue);
            }
        }


        public void SetEndSideFlashingIsFitted(WallEnd end, bool value)
        {
            switch (end)
            {
                case WallEnd.End1:
                    this.End1SideFlashingIsFitted = value;
                    return;
                case WallEnd.End2:
                    this.End2SideFlashingIsFitted = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }
        public bool GetEndSideFlashingIsFitted(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.End1SideFlashingIsFitted;

                case WallEnd.End2:
                    return this.End2SideFlashingIsFitted;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }


        public bool End1SideFlashingIsFitted
        {
            get { return _end1SideFlashingIsFitted; }
            set { this.SetSimplePropertyValue(C_PROPNAME_End1SideFlashingIsFitted, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public bool End2SideFlashingIsFitted
        {
            get { return _end2SideFlashingIsFitted; }
            set { this.SetSimplePropertyValue(C_PROPNAME_End2SideFlashingIsFitted, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public void SetEndSideFlashingPart(WallEnd end, Flashing value)
        {
            switch (end)
            {
                case WallEnd.End1:
                    this.End1SideFlashingPart = value;
                    return;
                case WallEnd.End2:
                    this.End2SideFlashingPart = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }
        public Flashing GetEndSideFlashingPart(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.End1SideFlashingPart;

                case WallEnd.End2:
                    return this.End2SideFlashingPart;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }


        public Flashing End1SideFlashingPart
        {
            get { return _end1SideFlashingPart; }
            set { this.SetSimplePropertyValue(C_PROPNAME_End1SideFlashingPart, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public Flashing End2SideFlashingPart
        {
            get { return _end2SideFlashingPart; }
            set { this.SetSimplePropertyValue(C_PROPNAME_End2SideFlashingPart, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        public bool HeadFlashingIsFitted
        {
            get { return _headFlashingIsFitted; }
            set { this.SetSimplePropertyValue(C_PROPNAME_HeadFlashingIsFitted, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public Flashing HeadFlashingPart
        {
            get { return _headFlashingPart; }
            set { this.SetSimplePropertyValue(C_PROPNAME_HeadFlashingPart, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        /// <summary>
        /// Gets any defined links to anchors from End1 (the "lower" end) of the opening
        /// </summary>
        public OrderedChildEntityPropertyValue End1AnchorLinks
        {
            get { return _end1AnchorLinks; }
            set
            {
                // STEP 1: Assign value and detach / attach registration & unregistration handlers
                CollectionPropertyValue.AssignCollectionPropertyValueWithEvents(
                    ref this._end1AnchorLinks,
                    value,
                    changeHandler: null,
                    registrationHandler: EndAnchorLinks_ItemRegistered,
                    unregistrationHandler: EndAnchorLinks_ItemUnregistered,
                    broadcastEventsOnCollectionChange: true
                    );
            }
        }


        /// <summary>
        /// Gets any defined links to anchors from End2 (the "upper" end) of the opening
        /// </summary>
        public OrderedChildEntityPropertyValue End2AnchorLinks
        {
            get { return _end2AnchorLinks; }
            set
            {
                // STEP 1: Assign value and detach / attach registration & unregistration handlers
                CollectionPropertyValue.AssignCollectionPropertyValueWithEvents(
                    ref this._end2AnchorLinks,
                    value,
                    changeHandler: null,
                    registrationHandler: EndAnchorLinks_ItemRegistered,
                    unregistrationHandler: EndAnchorLinks_ItemUnregistered,
                    broadcastEventsOnCollectionChange: true
                    );
            }
        }



        /// <summary>
        /// Y position of the base of the opening
        /// </summary>
        public double Y
        {
            get { return _y; }
            set { this.SetSimplePropertyValue(C_PROPNAME_Y, value, PropertySetArgs.SystemSpecifiedValue); }
        }




        /// <summary>
        /// A reference to the previous opening between End1 and End2. This can be null. 
        /// The Next/Prev opening references are used to form lines of wall openings 
        /// that must be evenly distributed between the specified End1 and End2.
        /// </summary>
        public Opening PreviousOpening
        {
            get { return _previousOpening; }
            set { this.SetSimplePropertyValue(C_PROPNAME_PreviousOpening, value, PropertySetArgs.SystemSpecifiedValue); }
        }
        protected void DoSetPreviousOpening(Opening value)
        {
            // STEP 1: ABORT if nothing to do
                if (_previousOpening == value) return;

            // STEP 2: Assign property value and attach event listener
                var previousValue = _previousOpening;
                //AssignEntityReferenceWithEvents(ref _previousOpening, value, AdjacentOpening_PropertyChanged);
                this._previousOpening = value;

            // STEP 3: ABORT further processing if data is being loaded
                if (this.IsReading) return;

            // STEP 4: Unlink complimentary reference in old value
                if ((previousValue != null) && (previousValue.NextOpening == this))
                {
                    previousValue.SetSimplePropertyValue(EntityType.PROPNAME_NextOpening, null,
                                                         PropertySetArgs.SystemSpecifiedValue);
                }

            // STEP 5: Create complimentary reference in new value
                if (_previousOpening != null)
                {
                    _previousOpening.SetSimplePropertyValue(EntityType.PROPNAME_NextOpening, this,
                                                            PropertySetArgs.SystemSpecifiedValue);
                }
        }

        /// <summary>
        /// A reference to the previous opening between End1 and End2. This can be null. 
        /// The Next/Prev opening references are used to form lines of wall openings 
        /// that must be evenly distributed between the specified End1 and End2.
        /// </summary>
        public Opening NextOpening
        {
            get { return _nextOpening; }
            set { this.SetSimplePropertyValue(C_PROPNAME_NextOpening, value, PropertySetArgs.SystemSpecifiedValue); }
        }
        protected void DoSetNextOpening(Opening value)
        {
            // STEP 1: ABORT if nothing to do
                if (_nextOpening == value) return;

            // STEP 2: Assign property value and attach event listener
                var previousValue = _nextOpening;
                //AssignEntityReferenceWithEvents(ref _nextOpening, value, AdjacentOpening_PropertyChanged);
                this._nextOpening = value;

            // STEP 3: Abort further processing if data is being loaded
                if (this.IsReading) return;

            // STEP 4: Unlink complimentary reference in old value
                if ((previousValue != null) && (previousValue.PreviousOpening == this))
                {
                    previousValue.SetSimplePropertyValue(EntityType.PROPNAME_PreviousOpening, null, PropertySetArgs.SystemSpecifiedValue);
                }

            // STEP 5: Create complimentary reference in new value
                if (_nextOpening != null)
                {
                    _nextOpening.SetSimplePropertyValue(EntityType.PROPNAME_PreviousOpening, this, PropertySetArgs.SystemSpecifiedValue);
                }
        }


        /// <summary>
        /// <para>Offset between this and the next opening. This is the primary source for offsets between 
        /// openings: the "NextOpeningOffset" property is actually derived from the next opening's 
        /// "PreviousOpening" offset.</para>
        /// <para>NOTE: This is a "desired" offset. It does not necessary reflect the current offset between this and the previous opening (particularly if the corresponding <see cref="PreviousOpeningOffset"/> property is not TRUE.</para>
        /// </summary>
        public double PreviousOpeningOffset
        {
            get { return _previousOpeningOffset; }
            set { this.SetSimplePropertyValue(C_PROPNAME_PreviousOpeningOffset, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        /// <summary>
        /// Specifies whether the offset between this and the previous opening is 
        /// "locked" and may not change
        /// </summary>
        public bool PreviousOpeningOffsetIsLocked
        {
            get { return this.IsDimensionLocked(DimensionName_End1AdjacentOpeningOffset); }
            set
            {
                this.SetDimensionLocked(DimensionName_End1AdjacentOpeningOffset, value,
                                        PropertySetArgs.SystemSpecifiedValue);
            }
        }


        public bool IsSupportBisectable
        {
            get
            {
                if (!this.IsSupportBisectableDefault)
                    return false;

                return (_isSupportBisectable != null)
                           ? this._isSupportBisectable.Value
                           : this.IsSupportBisectableDefault;

            }
            set { this._isSupportBisectable = value; }
        }

        #endregion // CMF Properties



        #region End Anchor Methods

        // ---------------------------------------------------------------------
        // Methods for working with end anchor links
        // ---------------------------------------------------------------------


        /// <summary>
        /// Create a new anchor link and insert it to the relevent AnchorLinks collection in the correct order
        /// </summary>
        /// <param name="openingEnd"> </param>
        /// <param name="anchorComponent"></param>
        /// <param name="offset"></param>
        /// <param name="offsetIsLocked"></param>
        /// <returns></returns>
        protected AnchorLink CreateEndAnchorLink(WallEnd openingEnd, Component anchorComponent, double offset,
                                                 bool offsetIsLocked = false)
        {
            // STEP 1: Initialise anchor link
            AnchorLink anchorLink = new AnchorLink(this.Environment)
                                        {
                                            Domain = this.Domain,
                                            InitialState = ObjectInitState.New
                                        };

            // STEP 2: Configure anchor link properties
            anchorLink.SourceAnchor = this;
            anchorLink.TargetAnchor = anchorComponent as IAnchor;
            anchorLink.Offset = offset;
            anchorLink.OffsetIsLocked = offsetIsLocked;

            // STEP 3: Add anchor link to the relevent collection (thereby 
            //         also setting up event subscriptions)
            this.GetEndAnchorLinks(openingEnd).AppendValue(anchorLink, PropertySetArgs.SystemSpecifiedValue);

            // RETURN: A reference to the new anchor link
            return anchorLink;
        }


        /// <summary>
        /// Returns the relevent (End1AnchorLinks / End2AnchorLinks) collection for the specified 
        /// end of the opening.
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <returns></returns>
        public OrderedChildEntityPropertyValue GetEndAnchorLinks(WallEnd openingEnd)
        {
            // STEP 1: Validate arguments
            if (openingEnd != WallEnd.End2 && openingEnd != WallEnd.End1)
                throw new ArgumentOutOfRangeException("openingEnd", "Invalid WallEnd. Must be End1 or End2");

            // RETURN: Appropriate collection of anchor links
            return (openingEnd == WallEnd.End1)
                       ? this._end1AnchorLinks
                       : this._end2AnchorLinks;
        }





        #region IOpening Implementation

        public abstract AutomaticYModeModel AutomaticYModeModel { get; }

        /// <summary>
        /// Returns the range of possible base heights for this opening if set 
        /// to "Automatic" vertical position.
        /// </summary>
        public abstract ModelSpan AutomaticYRange { get; }

        /// <summary>
        /// Returns TRUE if this opening should be positioned to avoid girts 
        /// (if possible) when on automatic Y position.
        /// </summary>
        public abstract bool AutomaticYTriesToAvoidGirts { get; }


        /// <summary>
        /// Refreshes the opening's Y/HeadY properties, using automatic positioning 
        /// if specified.
        /// </summary>
        public virtual bool FormatY()
        {
            if (this.YMode != OpeningPositionMode.Automatic)
                return false;

            if (!this.IsRenderable)
                return false;

            switch (this.AutomaticYModeModel)
            {
                case AutomaticYModeModel.FloorAligned:
                    return this.DoFormatYByFloorHeight();

                case AutomaticYModeModel.HeadHeightAligned:
                    return this.DoFormatYByHeadHeight();

                default:
                    return false;
            }
        }


        protected virtual bool DoFormatYByFloorHeight()
        {
            // STEP 1: ABORT if not possible to continue
                var wall = this.ParentWall;
                if (wall == null)
                    return false;

            // STEP 2: Get floor bounds
                var wallBoundsAvailable = wall.GetWallBoundsAvailable(WallBoundsType.FramingInline, GeometryType.AsConstructed);

            // STEP 3: Get opening bounds
                var openingBounds = this.GetBounds(WallBoundsType.OpeningPart, forceRefresh: false);

            // STEP 4: Determine range of floor heights in opening horizontal range
                ModelSpan floorYRange = wallBoundsAvailable.GetYRangeBetween(openingBounds.HMin, openingBounds.HMax, WallSectionYPosition.Lower);

            // STEP 5: Apply calculated maximum floor height position, provided it's 
            //         value is sane.
                this.Y = (!floorYRange.IsEmpty && !floorYRange.Max.IsEqualToModelDimension(double.MaxValue) && !floorYRange.Max.IsEqualToModelDimension(double.MinValue)) 
                    ? floorYRange.Max
                    : 0.0;

            return true;
        }

        /// <summary>
        /// Positions the window (if automatically positioned) to 
        /// avoid girts where possible.
        /// </summary>
        protected virtual bool DoFormatYByHeadHeight()
        {
            // STEP 1: ABORT if not possible to continue
                var wallSpan = this.ParentWallSpan;
                if (wallSpan == null)
                    return false;

            // STEP 2: Determine overall constraint by wall bounds
                var windowBounds = this.GetBounds(WallBoundsType.OpeningPart);
                var wallBounds = wallSpan.GetWallBounds(WallBoundsType.FramingInline, GeometryType.AsConstructed);
                var yWallHeadMax = wallBounds.GetYRangeBetween(windowBounds.HMin, windowBounds.HMax, WallSectionYPosition.Upper).Min;
                var yWallBaseMin = wallBounds.GetYRangeBetween(windowBounds.HMin, windowBounds.HMax, WallSectionYPosition.Lower).Max;

            // STEP 3: Get constraints set at building level and constrain those to the wall bounds
                var automaticYRange = this.AutomaticYRange;

                double yHeadMax = Math.Min(yWallHeadMax, automaticYRange.Max + this.Height);
                double yHeadMin = Math.Max(yWallBaseMin + this.Height, automaticYRange.Min + this.Height);

                //double yHeadMax = Math.Min(this.Building.WindowDefaultHeadHeightMax, yWallHeadMax);
                //double yHeadMin = Math.Max(this.Building.WindowDefaultHeadHeightMin, yWallBaseMin + this.Height);

            // STEP 4: If constrained window head/base range is too small to fit window 
            //         height then ignore wall bounds and use default building values 
            //         (this will place the window outside of the wall, but that is unavoidable)
                if ((yHeadMax - (yHeadMin - this.Height)) < this.Height)
                {
                    yHeadMax = this.Building.WindowDefaultHeadHeightMax;
                    yHeadMin = this.Building.WindowDefaultHeadHeightMin;
                }

            // STEP 5: Further constrain range of window movement based on nearest 
            //         girt above and below the window double yBaseMin = yHeadMin - this.Height;
                double yBaseMax = yHeadMax - this.Height;

                double girtBelowTopCoord = double.MinValue;
                Girt girtBelow = null;

                //Girt girtAbove = null;
                //double girtAboveBottomCoord = double.MaxValue;
                foreach (var girt in wallSpan.Girts.GetValuesAs<Girt>())
                {
                    double girtTopCoord = girt.PositionMaxCoordinate;
                    //double girtBottomCoord = girt.PositionMinCoordinate;

                    if (
                        girtTopCoord <= yBaseMax
                        &&
                        (yBaseMax - girtTopCoord) < (yBaseMax - girtBelowTopCoord)
                        )
                    {
                        girtBelow = girt;
                        girtBelowTopCoord = girtTopCoord;
                    }

                    //if (
                    //    girtBottomCoord >= yHeadMin
                    //    &&
                    //    (girtBottomCoord - yHeadMin) < (girtAboveBottomCoord - yHeadMin)
                    //    )
                    //{
                    //    girtAbove = girt;
                    //    girtAboveBottomCoord = girtBottomCoord;
                    //}

                }

            // STEP 6: Constrain position to between-girt position, or within wall
                double yHeadMinConstrained = (girtBelow != null)
                    ? Math.Max(girtBelowTopCoord + this.Height, yHeadMin)
                    : yHeadMin;
                //double yHeadMaxConstrained = (girtBelow != null) ? girtAboveBottomCoord + this.Height : yHeadMax;

            // STEP 7: Apply calculated Y position
                this.Y = yHeadMinConstrained - this.Height;

            // RETURN: Success
            return true;
        }



        public int GetEndAnchorLinksCount(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return (this._end1AnchorLinks != null) ? this._end1AnchorLinks.Count : 0;

                case WallEnd.End2:
                    return (this._end2AnchorLinks != null) ? this._end2AnchorLinks.Count : 0;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        /// <summary>
        /// Gets the anchor link object at the specified index for the specified 
        /// end of this opening
        /// </summary>
        /// <param name="end"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public AnchorLink GetEndAnchorLink(WallEnd end, int index = 0)
        {
            // STEP 1: Get appropriate anchor links collection
            var anchorLinks = GetEndAnchorLinks(end);

            // RETURN: Specified item from the collection
            return (anchorLinks != null)
                       ? anchorLinks.GetValueAs<AnchorLink>(index)
                       : null;
        }

        /// <summary>
        /// Gets the anchor link arguments at the specified index for the specified 
        /// end of this opening
        /// </summary>
        /// <param name="end"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        public AnchorLinkArgs GetEndAnchorLinkArgs(WallEnd end, int index = 0)
        {
            var anchorLink = this.GetEndAnchorLink(end, index);
            return (anchorLink != null)
                       ? anchorLink.ToAnchorLinkArgs()
                       : null;
        }


        public void SetEndAnchorLinkArgs(WallEnd end, AnchorLinkArgs link, int index = 0)
        {
            // STEP 1: Get appropriate anchor links collection
                var anchorLinks = GetEndAnchorLinks(end);
                if (anchorLinks == null)
                {
                    throw new InvalidOperationException(
                        "Could not set end anchor in opening. End anchor link collection is not initialised");
                }
            
            // STEP 2: Set specified collection item
                var linkEntity = link.ToAnchorLink(this.Environment, this.Domain, ObjectInitState.New);

                anchorLinks.SetValue(index, linkEntity, PropertySetArgs.SystemSpecifiedValue);
        }

        Wall IOpeningArgs.Wall
        {
            get { return this.ParentWall; }
            set { this.Parent = value; }
        }


        #endregion // IOpening Implementation

        /// <summary>
        /// Returns the end of the opening that the specified anchor is linked to
        /// </summary>
        /// <param name="anchor"></param>
        /// <returns></returns>
        public WallEnd GetEndAnchorEnd(IAnchor anchor)
        {
            if (anchor == null)
                return WallEnd.NONE;

            if (EndAnchorLinksContains(this._end1AnchorLinks, anchor))
                return WallEnd.End1;

            if (EndAnchorLinksContains(this._end2AnchorLinks, anchor))
                return WallEnd.End2;

            return WallEnd.NONE;
        }


        ///// <summary>
        ///// Returns TRUE if the specified anchor is at the end of the parent wall. This is 
        ///// based on which gridline(s) are associated with the wall end and the anchor.
        ///// </summary>
        //public bool IsEndAnchorAtWallEnd(WallEnd openingEnd, int index)
        //{
        //    if (this.ParentWall == null) return false;

        //    var anchorGridline = this.GetEndAnchorGridline(openingEnd, index);
        //    if (anchorGridline == null) return false;

        //    return this.ParentWall.GetEndGridline(openingEnd) == anchorGridline;

        //}



        /// <summary>
        /// Searches the specified end anchor links collection for a target anchor.
        /// </summary>
        /// <param name="field"></param>
        /// <param name="targetAnchor"></param>
        /// <returns></returns>
        private static bool EndAnchorLinksContains(CollectionPropertyValue field, IAnchor targetAnchor)
        {
            foreach (AnchorLink item in field.GetValuesAs<AnchorLink>())
            {
                if (item.TargetAnchor == targetAnchor)
                    return true;
            }

            return false;
        }





        #endregion



        #region Event Handlers

        ///// <summary>
        ///// Called when the Next or Previous opening has a property change
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //protected void AdjacentOpening_PropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        //{
        //    // STEP 1: Abort if nothing to do
        //        if (e.Entity == null) return;
        //        if (this.IsReading || e.Entity.IsReading) return;

        //    // STEP 2: React to interesting property changes
        //        switch (e.Property.Name)
        //        {
        //            case C_PROPNAME_HCoordinate:
        //            case C_PROPNAME_Width:
        //                this.RefreshGroupPositions();
        //                //this.RefreshPosition();
        //                //this.InvalidatePosition();
        //                break;
        //        }
        //}


        /// <summary>
        /// Refresh own position when added to building
        /// </summary>
        /// <param name="building"></param>
        protected override void OnComponentAdded(Building building)
        {
            // STEP 1: Delegate to base method
                base.OnComponentAdded(building);

            // STEP 2: Clear cached data
                this.InvalidateCachedData();

            // STEP 3: ABORT if nothing to do
                if (!this.IsRenderable)
                    return;

                if (this.IsReading || this.Building.IsReading) 
                    return;

            // STEP 4: Refresh own position
                //this.RefreshGroupPositions();
                this.InvalidateHorizontalPosition();
                this.InvalidateVerticalPosition();                
        }


        /// <summary>
        /// Prevent jumping on lock/unlock of previous opening dimension by FLAGGING 
        /// property changes to PreviousOpeningOffset property
        /// </summary>
        /// <param name="e"></param>
        protected override void OnEntityPropertySetting(EntityPropertySettingEventArgs e)
        {
            base.OnEntityPropertySetting(e);

            // STEP 1: Get new property value for interesting properties / abort if nothing to do
                if (e.Cancel) return;
                if (e.Property.Name != EntityType.PROPNAME_PreviousOpeningOffset) return;

            // STEP 2: Get new value
                var simpleChangeArgs = e.ChangeArgs as SimplePropertyChangedArgs;
                double newValue = (simpleChangeArgs != null) ?
                    Converters.ToDouble(simpleChangeArgs.NewValue, Double.NaN, Double.NaN) :
                    Double.NaN;

            // STEP 3: If the previous Opening Offset value has changed, record this 
            //         fact by setting a FLAG
                _previousOpeningOffsetApplied = !Double.IsNaN(newValue) ? newValue : -1.0;
        }


        /// <summary>
        /// React to interesting property changes and refresh position
        /// </summary>
        /// <param name="e"></param>
        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            // STEP 1: Update position when interesting properties are changed
                bool boundsChanged = false;
                switch (e.Property.Name)
                {
                    case C_PROPNAME_Definition:
                    case C_PROPNAME_NextOpening:
                    case C_PROPNAME_PreviousOpening:
                    case C_PROPNAME_PreviousOpeningOffset:
                    case C_PROPNAME_HCoordinate:
                    case C_PROPNAME_HCoordinateOffset:
                    case C_PROPNAME_Width:
                    case C_PROPNAME_End1AnchorLinks:
                    //case C_PROPNAME_End1OpeningMullion:
                    case C_PROPNAME_End2AnchorLinks:
                    //case C_PROPNAME_End2OpeningMullion:
                    case DimensionedComponent.EntityType.PROPNAME_DimensionsLocked:
                        this.InvalidateHorizontalPosition();
                        boundsChanged = true;
                        break;
                }

                switch (e.Property.Name)
                {
                    case C_PROPNAME_Definition:
                    case C_PROPNAME_Height:
                    case C_PROPNAME_Y:
                    case DimensionedComponent.EntityType.PROPNAME_DimensionsLocked:
                        this.InvalidateVerticalPosition();
                        boundsChanged = true;
                        break;
                }

            // STEP 2: Raise BoundsChanged event if appropriate
                if (boundsChanged)
                {
                    this.OnBoundsChanged();
                }

            // STEP 3: Call on base implementation to RAISE event
                base.OnEntityPropertyChanged(e);
        }


        protected override string DoGetTitle()
        {
            int index = DoGetOpeningIndex();
            if (index >= 0)
            {
                return String.Format("{0} {1}", this.Class.Title, index + 1);    
            }

            return base.DoGetTitle();
        }

        /// <summary>
        /// Prevent "jumping" on lock/unlock of certain dimensions.
        /// </summary>
        /// <param name="dimensionName"></param>
        protected override void OnDimensionLocked(string dimensionName)
        {
            // STEP 1: Call on inherited functionality
                base.OnDimensionLocked(dimensionName);

            // STEP 2: Handle locking/unlocking of the previous opening offset dimension
                switch (dimensionName)
                {
                    case C_DimensionName_End1AdjacentOpeningOffset:
                        OnDimensionLocked_OffsetDimensionLocked(dimensionName, ref _previousOpeningOffsetApplied, ref _previousOpeningOffset);
                        break;
                    case C_DimensionName_End1AnchorOffset:
                        OnDimensionLocked_OffsetDimensionLocked(dimensionName, ref _end1AnchorOffsetApplied, ref _end1AnchorOffset);
                        break;
                    case C_DimensionName_End2AnchorOffset:
                        OnDimensionLocked_OffsetDimensionLocked(dimensionName, ref _end2AnchorOffsetApplied, ref _end2AnchorOffset);
                        break;
                }
        }

        private void OnDimensionLocked_OffsetDimensionLocked(string dimensionName, ref double appliedOffsetField, ref double currentOffsetField)
        {
            if (appliedOffsetField < 0.0)
            {
                // When locking the previous opening offset dimension, ensure the opening doesn't jump 
                // around by updating the previous opening offset to match the current dimension length.
                var currentDim = GetDimensionInstance(dimensionName, null);
                currentOffsetField = currentDim.Length;
            }
            else
            {
                // The dimension has been locked immediately following an assignment of 
                // a new value to PreviousOpeningOffset. This value will not have been used in 
                // the opening arrangement process yet, so we don't want to stomp all over it by applying 
                // the current dimension length.
                appliedOffsetField = -1.0;   // Reset the flag
            }
        }



        #region Event Handlers: End Anchor Links Handlers
        //(Respond to changes in lock status or offset)


        /// <summary>
        /// Unsubscribe from events from AnchorLink items removed from one of the End1/End2 collections
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EndAnchorLinks_ItemUnregistered(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            var item = e.Value as AnchorLink;
            if (item == null) return;

            item.EntityPropertySetting -= EndAnchorLinks_ItemPropertySetting;
            item.TargetAnchor.AnchorPositionChanged -= EndAnchorLinks_ItemPositionChanged;
            item.EntityPropertyChanged -= EndAnchorLinks_ItemPropertyChanged;
        }


        /// <summary>
        /// Subscribe to events from AnchorLink items added to one of the End1/End2 collections
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EndAnchorLinks_ItemRegistered(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            // STEP 1: Determine whether anchor is at end 1 or end 2
                WallEnd anchorEnd;
                if (sender == _end1AnchorLinks)
                    anchorEnd = WallEnd.End1;
                else if (sender == _end2AnchorLinks)
                    anchorEnd = WallEnd.End2;
                else
                    throw new InvalidOperationException("System Error: _anchorLink_ItemRegistered is bound to an unknown collection");

            // STEP 2: Get item
                var item = e.Value as AnchorLink;
                if (item == null) return;

            // STEP 3: Attach event handlers
                item.EntityPropertySetting += EndAnchorLinks_ItemPropertySetting;
                if (item.TargetAnchor != null)
                {
                    // TODO: Consider cleaning up these anchor links somewhere. Determine how they come to be (removal of the target?)
                    item.TargetAnchor.AnchorPositionChanged += EndAnchorLinks_ItemPositionChanged;
                }
                item.EntityPropertyChanged += EndAnchorLinks_ItemPropertyChanged;

            // STEP 4: Update properties
                // 4a) Ensure target anchor direction is correct - based on which end of the 
                //     opening the anchor link is attached to, and the axis the opening is on.
                if (item.TargetAnchorEdge == ModelAxisDirection.NONE)
                    item.TargetAnchorEdge = Opening.GetEndAnchorLinkTargetEdge(this, anchorEnd);
        }

        /// <summary>
        /// Prevent "Jumping" when toggling anchor link offset dimensions by FLAGGING new 
        /// offset values as they are being applied.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void EndAnchorLinks_ItemPropertySetting(Entity sender, EntityPropertySettingEventArgs e)
        {
            // STEP 1: Abort if nothing to do
                if (e.Cancel) return;
                if (e.Property.Name != AnchorLink.EntityType.PROPNAME_Offset) return;

            // STEP 2: Get a reference to the target anchor
                AnchorLink anchorLink = e.Entity as AnchorLink;
                if (anchorLink == null) return;

                IAnchor anchor = anchorLink.TargetAnchor;
                if (anchor == null) return;

            // STEP 3: Get new value for property
                var simpleChangeArgs = e.ChangeArgs as SimplePropertyChangedArgs;
                double newValue = (simpleChangeArgs != null) ?
                    Converters.ToDouble(simpleChangeArgs.NewValue, Double.NaN, Double.NaN) :
                    Double.NaN;

            // STEP 4: Determine which end of the opening the anchor link belongs to and 
            //         FLAG a change in that end
                var anchorEnd = this.GetEndAnchorEnd(anchor);
                switch (anchorEnd)
                {
                    case WallEnd.End1:
                        _end1AnchorOffsetApplied = !Double.IsNaN(newValue) ? newValue : -1.0;
                        break;
                    case WallEnd.End2:
                        _end2AnchorOffsetApplied = !Double.IsNaN(newValue) ? newValue : -1.0;
                        break;
                    default:
                        // INVALID END
                        return;
                }
        }

        /// <summary>
        /// Respond to changes in AnchorLink properties
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void EndAnchorLinks_ItemPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            switch (e.Property.Name)
            {
                case AnchorLink.EntityType.PROPNAME_Offset:
                case AnchorLink.EntityType.PROPNAME_OffsetIsLocked:
                    this.InvalidateHorizontalPosition();
                    break;
            }
        }

        /// <summary>
        /// Respond to changhes in AnchorLink target Anchor position changes
        /// </summary>
        /// <param name="source"></param>
        /// <param name="e"></param>
        void EndAnchorLinks_ItemPositionChanged(IAnchor source, AnchorPositionChangedEventArgs e)
        {
            if (e.ChangedAxis == this.Axis)
            {
                this.InvalidateHorizontalPosition();
            }
        }

        #endregion // Event Handlers: End Anchor Links Handlers

        #endregion // Event Handlers



        #region Component Deletion

        protected override bool DoGetIsThisRemovable()
        {
            return true;
        }

        protected override Command DoGetThisRemovalCommand()
        {
            return new OpeningRemoveCommand(new OpeningRemoveCommandArgs(this));
        }

        #endregion // Component Deletion



        #region CMF Methods


        #region Custom Properties

        protected override PropertySetResult DoSetCustomPropertyValue(Property property, PropertyValue propertyValue, PropertyValue previousPropertyValue, PropertySetArgs args, PropertyAssignmentType assignmentType)
        {
            switch (property.Name)
            {
                case Building.PROPNAME_FlashingFinish:
                    return SetSimpleValue(ref this._flashingFinish, property, propertyValue, previousPropertyValue, null);
                    //return this.Building.SetPropertyValue(property, new SimplePropertyValue(this.Building, property, ((SimplePropertyValue) propertyValue).Value), args);
                    // Swallow attempts to set for now
                    //return new PropertySetResult(OperationResult.Success, propertyValue);

                case Building.PROPNAME_OpeningFinish:
                    return SetSimpleValue(ref this._openingFinish, property, propertyValue, previousPropertyValue, null);
                    //return this.Building.SetPropertyValue(property, new SimplePropertyValue(this.Building, property, ((SimplePropertyValue) propertyValue).Value), args);
                    // Swallow attempts to set for now
                    //return new PropertySetResult(OperationResult.Success, propertyValue);

                case C_PROPNAME_YMode:
                    return SetSimpleValue(ref this._yMode, property, propertyValue, previousPropertyValue, OpeningPositionMode.UNKNOWN);

                default:
                    return base.DoSetCustomPropertyValue(property, propertyValue, previousPropertyValue, args, assignmentType);
            }
        }

        protected override PropertyValue DoGetCustomPropertyValue(Property property)
        {
            switch (property.Name)
            {
                case Building.PROPNAME_FlashingFinish:
                    return new SimplePropertyValue(this, property, this._flashingFinish);

                case Building.PROPNAME_OpeningFinish:
                    return new SimplePropertyValue(this, property, this._openingFinish);

                case C_PROPNAME_YMode:
                    return new SimplePropertyValue(this, property, this._yMode);

                default:
                    return base.DoGetCustomPropertyValue(property);
            }


        }


        protected override EntityPropertyValueStatus DoGetCustomPropertyValueStatus(Property property)
        {
            switch (property.Name)
            {
                case Building.PROPNAME_FlashingFinish:
                    return this._flashingFinishStatus;

                case Building.PROPNAME_OpeningFinish:
                    return this._openingFinishStatus;

                case C_PROPNAME_YMode:
                    return this._yModeStatus;

                default:
                    return base.DoGetCustomPropertyValueStatus(property);
            }

        }

        protected override bool DoSetCustomPropertyValueStatus(Property property, EntityPropertyValueStatus status)
        {
            switch (property.Name)
            {
                case Building.PROPNAME_FlashingFinish:
                    this._flashingFinishStatus = status;
                    return true;

                case Building.PROPNAME_OpeningFinish:
                    this._openingFinishStatus = status;
                    return true;

                case C_PROPNAME_YMode:
                    this._yModeStatus = status;
                    return true;

                default:
                    return base.DoSetCustomPropertyValueStatus(property, status);
            }
        }

        #endregion

        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
            // STEP 1: Delegate to base functionality and ABORT if unsuccessful
                var result = base.DoInitializeNew(args);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Initialise collection properties
                this.End1AnchorLinks = new OrderedChildEntityPropertyValue(this, Class.GetProperty(EntityType.PROPNAME_End1AnchorLinks));
                this.End2AnchorLinks = new OrderedChildEntityPropertyValue(this, Class.GetProperty(EntityType.PROPNAME_End2AnchorLinks));

            // RETURN: Union of base result and this result
            return result | OperationResult.DataChanged;
        }

        protected override OperationResult DoInitializeExisting(CMFObjectInitArgs args)
        {
            // STEP 1: Delegate to base functionality and ABORT if unsuccessful
                var result = base.DoInitializeExisting(args);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: FLAG position is valid
                this.PositionIsCurrent = true;

            // RETURN: Union of base result and this result
            return result;
        }


        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                // Read Only Properties
                case "Axis":
                    value = this.Axis;
                    return true;

                case "AxisGridline":
                    value = this.AxisGridline;
                    return true;

                case "WallSpan":
                    value = this.ParentWallSpan;
                    return true;


                // Read-Write Properties
                case "PreviousOpening":
                    value = this.PreviousOpening;
                    return true;

                case "NextOpening":
                    value = this.NextOpening;
                    return true;

                case "PreviousOpeningOffset":
                    value = this.PreviousOpeningOffset;
                    return true;


                case "HCoordinate":
                    value = this.HCoordinate;
                    return true;

                case "HCoordinateOffset":
                    value = this.HCoordinateOffset;
                    return true;


                case "Y":
                    value = this.Y;
                    return true;



                case "Width":
                    value = this.Width;
                    return true;


                case "Height":
                    value = this.Height;
                    return true;


                case "Definition":
                    value = this.Definition;
                    return true;


                case "IsSupportBisectable":
                    value = this.IsSupportBisectable;
                    return true;

                case "IncludeOpeningInPartsList":
                    value = this.IncludeOpeningInPartsList;
                    return true;


                case "HeadFlashingPart":
                    value = this.HeadFlashingPart;
                    return true;

                case "End1SideFlashingPart":
                    value = this.End1SideFlashingPart;
                    return true;

                case "End2SideFlashingPart":
                    value = this.End2SideFlashingPart;
                    return true;

                case "HeadFlashingIsFitted":
                    value = this.HeadFlashingIsFitted;
                    return true;

                case "End1SideFlashingIsFitted":
                    value = this.End1SideFlashingIsFitted;
                    return true;

                case "End2SideFlashingIsFitted":
                    value = this.End2SideFlashingIsFitted;
                    return true;


                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "PreviousOpening":
                    this.DoSetPreviousOpening((Opening)value);
                    return true;

                case "NextOpening":
                    this.DoSetNextOpening((Opening)value);
                    return true;


                case "PreviousOpeningOffset":
                    this._previousOpeningOffset = Converters.ToDouble(value);
                    return true;


                case "HCoordinate":
                    this._hCoordinate = Converters.ToDouble(value);
                    return true;

                case "HCoordinateOffset":
                    this._hCoordinateOffset = Converters.ToDouble(value);
                    return true;


                case "Y":
                    this._y = Converters.ToDouble(value);
                    return true;


                case "Definition":
                    this._definition = (OpeningSupplierPart)value;
                    return true;


                //WIDTH and HEIGHT set are delt with by derived classes

                case "HeadFlashingPart":
                    this._headFlashingPart = (Flashing)value;
                    return true;

                case "End1SideFlashingPart":
                    this._end1SideFlashingPart = (Flashing) value;
                    return true;

                case "End2SideFlashingPart":
                    this._end2SideFlashingPart = (Flashing)value;
                    return true;

                case "HeadFlashingIsFitted":
                    this._headFlashingIsFitted = (bool)value;
                    return true;

                case "End1SideFlashingIsFitted":
                    this._end1SideFlashingIsFitted = (bool)value;
                    return true;

                case "End2SideFlashingIsFitted":
                    this._end2SideFlashingIsFitted = (bool)value;
                    return true;

                case "IsSupportBisectable":
                    this._isSupportBisectable = Converters.ToNullableBool(value, this.IsSupportBisectableDefault);
                    return true;

                case "IncludeOpeningInPartsList":
                    this._includeOpeningInPartsList = Converters.ToBool(value);
                    return true;


                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }


        #endregion // CMF Methods



        #region Component Rendering

        [Flags]
        public enum OpeningModelPlanesGroup : int
        {
            NONE = 0,
            Flashings = 0x1,
            SupportVerticalFraming = 0x2,
            SupportHorizontalFraming = 0x4,

            OpeningPart = 0x10,

            ALL = -1
        }


        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            this.AppendModelPlanesForOrtho(OpeningModelPlanesGroup.ALL, GeometryType.AsConstructed, planes, drawingController, drawingController.DrawingLayers[DrawingLayer.OpeningsLayerName]);
        }
        

        public void AppendModelPlanesForOrtho(OpeningModelPlanesGroup group, GeometryType geometryType, ModelPlaneCollection planes, DrawingController drawingController, DrawingLayer layer)
        {
            if (group.HasFlag(OpeningModelPlanesGroup.Flashings))
            {
                AppendModelPlanesForOrtho_Flashings(geometryType, planes, drawingController, layer);
            }
            if (group.HasFlag(OpeningModelPlanesGroup.SupportVerticalFraming))
            {
                AppendModelPlanesForOrtho_SupportVerticalFraming(geometryType, planes, drawingController, layer);
            }
            if (group.HasFlag(OpeningModelPlanesGroup.SupportHorizontalFraming))
            {
                AppendModelPlanesForOrtho_SupportHorizontalFraming(geometryType, planes, drawingController, layer);
            }
            if (group.HasFlag(OpeningModelPlanesGroup.OpeningPart))
            {
                AppendModelPlanesForOrtho_OpeningPart(geometryType, planes, drawingController, layer);
            }
        }

        protected virtual void AppendModelPlanesForOrtho_OpeningPart(GeometryType geometryType, ModelPlaneCollection planes, DrawingController drawingController, DrawingLayer layer)
        {
            // Default implementation - do nothing
        }

        protected virtual void AppendModelPlanesForOrtho_SupportHorizontalFraming(GeometryType geometryType, ModelPlaneCollection planes, DrawingController drawingController, DrawingLayer layer)
        {
            // Default implementation - do nothing
        }

        protected virtual void AppendModelPlanesForOrtho_SupportVerticalFraming(GeometryType geometryType, ModelPlaneCollection planes, DrawingController drawingController, DrawingLayer layer)
        {
            //if (this.End1OpeningMullion != null)
            //    this.End1OpeningMullion.AppendModelPlanesForOrtho(planes, drawingController, layer, this);

            //if (this.End2OpeningMullion != null)
            //    this.End2OpeningMullion.AppendModelPlanesForOrtho(planes, drawingController, layer, this);
        }

        protected virtual void AppendModelPlanesForOrtho_Flashings(GeometryType geometryType, ModelPlaneCollection planes, DrawingController drawingController, DrawingLayer layer)
        {
            // STEP 1: Initialise working vars
                var building = this.Building;
                if (building == null) return;

                double sheetsideBreadth = building.EndCapSheetSideBreadth;
                double capSideBreadth = building.WallSheetingProfileRibDepth + building.WallThickness;

                var bounds = this.GetBounds(WallBoundsType.Sheeting);

                // Get finish of flashing
                var flashingColor = MetalFinish.GetDisplayColor(this.FlashingFinishEffective);
                var wallOuterCoordinate = this.ParentWall.OuterCoordinate + ((Building.FlashingOffset + 1.0) * ((double)this.ParentWall.WallFaceDirection.GetAxisIncrement()));
                var wallFaceDirection = this.ParentWall.WallFaceDirection;

            // STEP 2: Left side flashing
                if (this.End1SideFlashingIsFitted)
                {
                    planes.Add(
                        ModelShapes.BuildLFlashing(
                            this,
                            layer,
                            bounds.GetBottomLeftPoint(wallOuterCoordinate),
                            bounds.Height,
                            wallFaceDirection,
                            (wallFaceDirection == ModelAxisDirection.Right || wallFaceDirection == ModelAxisDirection.Rear) ? WallFlashingOrientation.RightHand : WallFlashingOrientation.LeftHand,
                            sheetsideBreadth,
                            capSideBreadth,
                            flashingColor
                        )
                    );
                }


            // STEP 3: Right side flashing
                if (this.End2SideFlashingIsFitted)
                {
                    planes.Add(
                        ModelShapes.BuildLFlashing(
                            this,
                            layer,
                            bounds.GetBottomRightPoint(wallOuterCoordinate),
                            bounds.Height,
                            wallFaceDirection,
                            (wallFaceDirection == ModelAxisDirection.Right || wallFaceDirection == ModelAxisDirection.Rear) ? WallFlashingOrientation.LeftHand : WallFlashingOrientation.RightHand,
                            sheetsideBreadth,
                            capSideBreadth,
                            flashingColor
                        )
                    );
                }

            // STEP 4: Head Flashing
                if (this.HeadFlashingIsFitted)
                {
                    //var headOrigin = bounds.GetTopLeftPoint(wallOuterCoordinate + (300.0*((double) this.Wall.WallFaceDirection.GetAxisIncrement())));
                    var headOrigin = bounds.GetTopLeftPoint(wallOuterCoordinate);
                    if (wallFaceDirection.GetAxis() == ModelAxis.X)
                    {
                        headOrigin.Z -= sheetsideBreadth;
                        headOrigin.X += 5.0 * ((double)wallFaceDirection.GetAxisIncrement());   // End Wall
                    }
                    else
                    {
                        headOrigin.X -= sheetsideBreadth;
                        headOrigin.Z += 5.0 * ((double)wallFaceDirection.GetAxisIncrement());   // Side Wall
                    }

                    if (drawingController is OrthographicDrawingController)
                    {
                        planes.Add(
                            ModelShapes.BuildOpeningHeadFlashing(
                                this,
                                layer,
                                headOrigin,
                                bounds.Width + (sheetsideBreadth * 2.0),
                                20.0,
                                40.0,
                                //capSideBreadth, 
                                building.WallSheetingProfileRibDepth,
                                this.ParentWall.WallFaceDirection,
                                flashingColor
                            )
                        );
                    }
                }

        }


        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            //double outsideCoord = this.Wall.OuterCoordinate + (50.0 * (double)this.Wall.WallFaceDirection.GetAxisIncrement());
            //double insideCoord = this.Wall.InnerCoordinate - (50.0 * (double)this.Wall.WallFaceDirection.GetAxisIncrement());
            double outsideCoord = this.ParentWall.OuterCoordinate;
            double insideCoord = this.ParentWall.InnerCoordinate;

            var bounds = this.GetBounds(WallBoundsType.Sheeting);
            var layer = drawingController.DrawingLayers["openings"];
            ModelPoint[] points;
            switch (this.ParentWall.Axis)
            {
                case ModelAxis.X:
                    // Side Wall
                    points = new ModelPoint[]
                    {
                        new ModelPoint(bounds.HMin, 1.0, insideCoord), 
                        new ModelPoint(bounds.HMax, 1.0, insideCoord), 
                        new ModelPoint(bounds.HMax, 1.0, outsideCoord), 
                        new ModelPoint(bounds.HMin, 1.0, outsideCoord)
                    };
                    break;
                case ModelAxis.Z:
                    // End Wall
                    points = new ModelPoint[]
                    {
                        new ModelPoint(insideCoord, 1.0, bounds.HMin), 
                        new ModelPoint(insideCoord, 1.0, bounds.HMax), 
                        new ModelPoint(outsideCoord, 1.0, bounds.HMax), 
                        new ModelPoint(outsideCoord, 1.0, bounds.HMin)
                    };
                    break;

                default:
                    return;
            }

            planes.Add(new ModelPlane(points, ModelAxisDirection.Top, ModelPlaneVisibility.SingleSided, this, layer, true, Colors.White, DrawingLineStyle.Outline));

            // Test Code (flashings)
            //AppendModelPlanesForOrtho_Flashings(ref Planes, DrawingController);
        }


        #endregion // Component Rendering


        #region Component Hierarchy

        public override int GetChildCount()
        {
            int result = 0;
            if (this.End1OpeningMullion != null) result++;
            if (this.End2OpeningMullion != null) result++;

            //if (this.End1LinkedMullion != null) result++;
            //if (this.End2LinkedMullion != null) result++;

            return result;
        }

        public override Component GetChild(int Index)
        {
            Component result;

            result = this.End1OpeningMullion;
            if (result != null) Index--;
            if (Index == -1) return result;

            result = this.End2OpeningMullion;
            if (result != null) Index--;
            if (Index == -1) return result;

            //result = this.End1LinkedMullion;
            //if (result != null) Index--;
            //if (Index == -1) return result;

            //result = this.End2LinkedMullion;
            //if (result != null) Index--;
            //if (Index == -1) return result;

            return base.GetChild(Index);
        }


        #endregion


        #region Component Dimensioning


        public override bool IsDimensionLocked(string name)
        {
            switch (name)
            {
                case C_DimensionName_End2AdjacentOpeningOffset:
                    // Special Handling for End2AdjacentOpeningOffset (actually an "alias" for the 
                    // End1AdjacentOpeningOffset dimension in the next component)
                    return (this.NextOpening != null) && this.NextOpening.IsDimensionLocked(C_DimensionName_End1AdjacentOpeningOffset);

                case C_DimensionName_Y:
                case C_DimensionName_YHead:
                    return (this.YMode == OpeningPositionMode.SpecifiedPosition);

                default:
                    return base.IsDimensionLocked(name);
            }
        }

        public override void SetDimensionLocked(string name, bool locked, PropertySetArgs propSetArgs)
        {
            bool invalidatePosition = false;
            bool skipBaseImplementation = false;

            // STEP 1: Intercept attempts to set lock state of AnchorLink dimensions
                WallEnd openingEnd; Component anchorComponent; int anchorLinkIndex; AnchorLink anchorLink;
                if (TryParseEndAnchorDimensionName(name, out openingEnd, out anchorComponent, out anchorLinkIndex, out anchorLink))
                {
                    skipBaseImplementation = true;

                    // If no anchor link exists then create one, so that we can set the lock to TRUE
                    if ((anchorComponent != null) && (anchorLinkIndex == -1))
                    {
                        // If the desired lock state is FALSE then there is no need to create an anchor link
                        if (!locked) return;

                        // Create anchor link and set offset and lock status (if locked)
                            double length = GetEndAnchorOffsetToTarget(this, openingEnd, anchorComponent as IAnchor);
                            anchorLink = this.CreateEndAnchorLink(openingEnd, anchorComponent, length, false);
                    }

                    // If anchor link exists, then set property value
                    if (anchorLink == null)
                    {
                        throw new ArgumentOutOfRangeException("dimension", "Could not get anchor link or parse anchor component from AnchorLink dimension name");
                    }

                    // Apply lock value to anchor link
                    var setResult = anchorLink.SetSimplePropertyValue(AnchorLink.EntityType.PROPNAME_OffsetIsLocked, locked, propSetArgs);
                    if (setResult.Status.IsDataChanged())
                    {
                        // 2015-11-17: Replaced with InvalidatePosition() Call
                        //this.RefreshGroupPositions();
                            
                        invalidatePosition = true;
                    }
                }

            // STEP 2: Handle special case dimensions
                switch (name)
                {
                    // OPTION 2a) Special Handling for End2AdjacentOpeningOffset (actually 
                    //            an "alias" for the End1AdjacentOpeningOffset dimension in 
                    //            the next component)
                    case C_DimensionName_End2AdjacentOpeningOffset:
                        if (this.NextOpening != null)
                        {
                            this.NextOpening.SetDimensionLocked(C_DimensionName_End1AdjacentOpeningOffset, locked, propSetArgs);
                        }

                        return; 

                    case C_DimensionName_End1AdjacentOpeningOffset:
                        // Actual dimension set will be done by base method
                        if (locked != this.IsDimensionLocked(C_DimensionName_End1AdjacentOpeningOffset))
                        {
                            // Lock value will be changed in step 3. Invalidate position!
                            //this.InvalidatePosition();
                            invalidatePosition = true;
                        }
                        break;

                    case C_DimensionName_Y:
                        this.YMode = (locked) ? OpeningPositionMode.SpecifiedPosition : OpeningPositionMode.Automatic;
                        invalidatePosition = true;
                        skipBaseImplementation = true;
                        break;

                }

            // STEP 3: Delegate to base method
                if (!skipBaseImplementation)
                {
                    base.SetDimensionLocked(name, locked, propSetArgs);    
                }

            // STEP 4: Invalidate position if appropriate
                if (invalidatePosition)
                {
                    this.InvalidateHorizontalPosition();
                    //this.RefreshGroupPositions();
                }
        }


        public override string[] GetAvailableDimensionNames()
        {
            return new string[]
            {
                C_DimensionName_End1AdjacentOpeningOffset,
                C_DimensionName_End1AnchorOffset,
                C_DimensionName_End2AdjacentOpeningOffset,
                C_DimensionName_End2AnchorOffset,
                C_DimensionName_Height,
                C_DimensionName_Width,
                C_DimensionName_Y,
                C_DimensionName_YHead
            };

        }

        //private PropertySetResult SetAnchorOffsetDimensionLength(WallEnd end, string dimensionNameSuffix, double length, PropertySetArgs propertySetArgs)
        //{
        //    // STEP 1: Determine which anchor the dimension is for
        //        int index;
        //        if (!int.TryParse(dimensionNameSuffix, out index))
        //            return new PropertySetResult(OperationResult.Failure, null, MessageType.SystemError, "Invalid Anchor Offset Dimension Name", "", "");

        //    // STEP 2: Get target anchor link
        //        var anchorLink = this.GetAnchorLink(end, index);
        //        if (anchorLink == null)
        //            throw new Exception(String.Format("Internal Error. Could not get anchor link index {0} from end {1} of opening {2}", index, end, this));

        //    // STEP 3: Set offset value
        //    return anchorLink.SetSimplePropertyValue(AnchorLink.EntityType.PROPNAME_Offset, length, propertySetArgs);
        //}

        //private DimensionBase GetAnchorOffsetDimensionInstance(WallEnd end, string dimensionName, string dimensionNameSuffix, DrawingController controller)
        //{
        //    // STEP 1: Determine which anchor the dimension is for
        //        int index;
        //        if (!int.TryParse(dimensionNameSuffix, out index))
        //        {
        //            throw new ArgumentException(String.Format("Invalid dimension name. Could not get dimension for end {0} anchor offset with suffix \"{1}\"", end, dimensionNameSuffix));
        //            //return null;
        //        }

        //    // RETURN: Dimension Instance
        //    return GetEndAnchorDimensionInstance(end, index, controller);
        //}


        public override bool IsDimensionLocked(DimensionBase dimension)
        {
            // STEP 1: intercept attempts to get lock state of AnchorLink dimensions
                WallEnd openingEnd; Component anchorComponent; int anchorLinkIndex; AnchorLink anchorLink;
                if (TryParseEndAnchorDimensionName(dimension.Name, out openingEnd, out anchorComponent, out anchorLinkIndex, out anchorLink))
                {
                    // OPTION 1a: If anchor link exists, then get property value
                    if (anchorLink != null)
                    {
                        return anchorLink.OffsetIsLocked;
                    }

                    // OPTION 1b: If no anchor link exists then the dimension cannot be locked
                    return false;
                }

            // STEP 2: Delegate to base implementation
                return base.IsDimensionLocked(dimension);
        }


        public override PropertySetResult SetDimensionLength(string name, double length, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Handle fixed dimensions
                bool manageBatch = false;
                bool useBaseMethod = true;
                bool useAnchorLinkDimensions = true;
                PropertySetResult result = null;
                switch (name)
                {
                    case C_DimensionName_End1AdjacentOpeningOffset:
                        return SetSimplePropertyValue(EntityType.PROPNAME_PreviousOpeningOffset, length, PropertySetArgs.SystemSpecifiedValue);

                    case C_DimensionName_End2AdjacentOpeningOffset:
                        if (this.NextOpening == null)
                            throw new ReadOnlyException("End 2 Adjacent Opening Offset cannot be set because there is no adjacent opening \"after\" the selected opening");

                        return this.NextOpening.SetSimplePropertyValue(EntityType.PROPNAME_PreviousOpeningOffset, length, PropertySetArgs.SystemSpecifiedValue);

                    case C_DimensionName_Height:
                        return SetSimplePropertyValue(EntityType.PROPNAME_Height, length, propertySetArgs);

                    case C_DimensionName_Width:
                        return SetSimplePropertyValue(EntityType.PROPNAME_Width, length, propertySetArgs);

                    case C_DimensionName_Y:
                        manageBatch = this.Environment.TryBatchEditBegin();
                        this.YMode = OpeningPositionMode.SpecifiedPosition;
                        result = SetSimplePropertyValue(EntityType.PROPNAME_Y, length, propertySetArgs);

                        useAnchorLinkDimensions = false;
                        useBaseMethod = false;
                        break;

                    case C_DimensionName_YHead:
                        return SetSimplePropertyValue(EntityType.PROPNAME_Y, length - this.Height, propertySetArgs);
                }

            // STEP 2: Handle "AnchorLink" dimensions
                if (useAnchorLinkDimensions)
                {
                    WallEnd openingEnd; Component anchorComponent; int anchorLinkIndex; AnchorLink anchorLink;
                    if (TryParseEndAnchorDimensionName(name, out openingEnd, out anchorComponent, out anchorLinkIndex, out anchorLink))
                    {
                        // OPTION 2a: If an existing AnchorLink is defined between this opening 
                        //            and the target anchor, set its offset.
                            if (anchorLink != null)
                            {
                                // Set offset value
                                return anchorLink.SetSimplePropertyValue(AnchorLink.EntityType.PROPNAME_Offset, length, propertySetArgs);
                            } 

                        // OPTION 2b: If no AnchorLink is currently defined, then create one and 
                        //            set its offset.
                            if (anchorComponent != null)
                            {
                                // Get previous length
                                double previousLength = GetEndAnchorOffsetToTarget(this, openingEnd, anchorComponent as IAnchor);

                                // Create anchor link and set offset
                                CreateEndAnchorLink(openingEnd, anchorComponent, length, false);

                                return new PropertySetResult(OperationResult.Success | OperationResult.DataChanged, new SimplePropertyValue(this, null, previousLength));
                            }

                        // ERROR: Something went wrong in TryParseAnchorLinkDimensionName
                        return new PropertySetResult(OperationResult.Failure, null, MessageType.SystemError, "Could not get valid anchor link, or anchor component in order to set opening anchor offset", "", "");
                    }
                }


            // STEP 3: Delegate to base method
                if (useBaseMethod)
                {
                    result = base.SetDimensionLength(name, length, propertySetArgs);    
                }

            // STEP 4: Finish batch if needed
                if (manageBatch)
                {
                    this.Environment.BatchEditFinish();
                }

            // RETURN: Result of property assignment
            return result ?? new PropertySetResult(OperationResult.Cancelled, null);
        }


        /// <summary>
        /// <para>Determines whether the specified name relates to an End Anchor Link offset 
        /// dimension and (if so) returns either the anchor link, or the specified 
        /// target anchor (if the dimension name references a target anchor explicitly).</para>
        /// <para>End Anchor Link dimensions can be in one of two forms: 
        /// EndXAnchorLink+[n] (to refer to an established anchor link) or 
        /// EndXAnchorLink+[AnchorComponentName] (to refer to a specified anchor for which 
        /// an anchor link may or may not exist)</para>
        /// <para>If using the AnchorComponentName form, then a search will be made for any 
        /// existing anchor links to the specified anchor. If one is found then the 
        /// anchorLinkIndex result will be set.</para>
        /// </summary>
        /// <param name="name"></param>
        /// <param name="openingEnd"></param>
        /// <param name="anchorComponent"></param>
        /// <param name="anchorLinkIndex"></param>
        /// <param name="anchorLink"></param>
        /// <returns></returns>
        protected bool TryParseEndAnchorDimensionName(string name, out WallEnd openingEnd, out Component anchorComponent, out int anchorLinkIndex, out AnchorLink anchorLink)
        {
            // STEP 1: Split name into component parts
                string[] nameParts = name.Split(C_DimensionName_AnchorOffsetIndexSeparator);

            // STEP 2: Determine which end of the opening the name relates to
                openingEnd = WallEnd.NONE;
                if (nameParts.Length > 1)
                {
                    switch (nameParts[0])
                    {
                        case C_DimensionName_End1AnchorOffset:
                            openingEnd = WallEnd.End1;
                            break;

                        case C_DimensionName_End2AnchorOffset:
                            openingEnd = WallEnd.End2;
                            break;
                    }                    
                }

            // STEP 3: Attempt to determine end anchor
                if (openingEnd != WallEnd.NONE)
                {
                    // 3a) Determine whether the second part of the name represents an anchor link index
                        if (!Int32.TryParse(nameParts[1], out anchorLinkIndex))
                        {
                            // The name is *not* an anchor link index
                            anchorLinkIndex = -1;
                        }

                    // 3b) If the name does NOT represent an anchor link index, then attempt to get a 
                    //     reference to an anchor component by name
                        Entity anchorEntity;
                        if ((anchorLinkIndex == -1) && this.Building.TryGetEntityByName(nameParts[1], out anchorEntity))
                            anchorComponent = (anchorEntity is IAnchor) ? anchorEntity as Component : null;
                        else
                            anchorComponent = null;

                    // 3c) Attempt to locate matching anchor link if we were able to get an anchor 
                    //     component in the previous step.
                        if ((anchorLinkIndex == -1) && (anchorComponent != null))
                        {
                            anchorLinkIndex = this.GetAnchorLinkIndex(openingEnd, anchorComponent as IAnchor);
                        }

                    // 3d) If we have an anchor link index, then get a reference to the anchor link
                        if (anchorLinkIndex > -1)
                        {
                            anchorLink = this.GetEndAnchorLink(openingEnd, anchorLinkIndex);
                            if ((anchorComponent == null) && (anchorLink != null))
                                anchorComponent = anchorLink.TargetAnchor as Component;
                        } 
                        else
                        {
                            anchorLink = null;
                        }

                    // 3e) Check results
                    if ((anchorLinkIndex == -1) && (anchorComponent == null))
                        throw new ArgumentException(String.Format("Dimension Name \"{0}\" seems to refer to an Opening End Anchor, but could not be matched to an existing Anchor Link, or Anchor Component.", name), "name");

                    // RETURN: Success
                    return true;
                }

            // RETURN: FALSE (name does not refer to an Anchor Offset dimension)
                openingEnd = WallEnd.NONE;
                anchorLink = null;
                anchorLinkIndex = -1;
                anchorComponent = null;
                return false;
        }


        /// <summary>
        /// Gets the index of any existing anchor link (at the specified end of this opening) 
        /// that targets the specified anchor.
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <param name="anchor"></param>
        /// <returns></returns>
        public int GetAnchorLinkIndex(WallEnd openingEnd, IAnchor anchor)
        {
            if (anchor == null) 
                return -1;

            var anchorLinks = this.GetEndAnchorLinks(openingEnd);
            for (int i = 0; i < anchorLinks.Count; i++)
            {
                var item = anchorLinks.GetValueAs<AnchorLink>(i);
                if (item.TargetAnchor == anchor)
                {
                    return i;
                }
            }

            // RETURN: Not found
            return -1;
        }


        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            // STEP 1: Handle fixed dimensions
                switch (name)
                {
                    case C_DimensionName_End1AdjacentOpeningOffset:
                        {
                            if (this.PreviousOpening == null) return null;
                            var bounds = this.PreviousOpening.GetBounds(WallBoundsType.Sheeting);
                            return new Dimension(bounds.HMax, this.HCoordinateEffective - this.Width / 2, this.Axis, C_DimensionName_End1AdjacentOpeningOffset, this)
                            {
                                SizingMode = DimensionSizingMode.FullyFlexible
                            };                        
                        }

                    case C_DimensionName_End2AdjacentOpeningOffset:
                        {
                            if (this.NextOpening == null) return null;
                            var nextBounds = this.NextOpening.GetBounds(WallBoundsType.Sheeting);
                            return new Dimension(this.HCoordinateEffective + this.Width / 2, nextBounds.HMin, this.Axis, C_DimensionName_End2AdjacentOpeningOffset, this)
                            {
                                SizingMode = DimensionSizingMode.FullyFlexible
                            };                        
                        }


                    //case C_DimensionName_End1AnchorOffset:
                    //    return new Dimension(this.End1AnchorCoordinate, this.HCoordinate - this.Width / 2, this.Axis, C_DimensionName_End1AnchorOffset, this) 
                    //    {
                    //        SizingMode = DimensionSizingMode.FullyFlexible
                    //    };

                    //case C_DimensionName_End2AnchorOffset:
                    //    return new Dimension(this.HCoordinate + this.Width / 2, this.End2AnchorCoordinate, this.Axis, C_DimensionName_End2AnchorOffset, this)
                    //    {
                    //        SizingMode = DimensionSizingMode.FullyFlexible
                    //    };

                    case C_DimensionName_Height:
                        {
                            NumericBounds constraint = this.OpeningHeightConstraint.ToNumericBounds(1.0);
                            NumericBounds openingDefinitionConstraint = this.OpeningDefinitionHeightConstraint.ToNumericBounds(1.0);

                            var result = new Dimension(this.Y, this.Y + this.Height, ModelAxis.Y, C_DimensionName_Height, this)
                            {
                                SizingMode = DimensionSizingMode.FullyFlexible,
                            };
                            if (!constraint.UpperValueIsOpen)
                                result.LengthMaximumSafe = constraint.UpperValue;

                            if (!openingDefinitionConstraint.UpperValueIsOpen)
                                result.LengthMaximum = openingDefinitionConstraint.UpperValue;

                            if (!constraint.LowerValueIsOpen)
                                result.LengthMinimumSafe = Math.Max(constraint.LowerValue, 0.0);

                            if (!openingDefinitionConstraint.LowerValueIsOpen)
                                result.LengthMinimum = Math.Max(openingDefinitionConstraint.LowerValue, 0.0);

                            return result;
                        }


                    case C_DimensionName_Width:
                        {
                            NumericBounds constraint = this.OpeningWidthConstraint.ToNumericBounds(1.0);
                            NumericBounds openingDefinitionConstraint = this.OpeningDefinitionWidthConstraint.ToNumericBounds(1.0);
                            var result = new Dimension(this.HCoordinateEffective - (this.Width / 2.0), this.HCoordinateEffective + (this.Width / 2.0), this.Axis, C_DimensionName_Width, this)
                            {
                                SizingMode = DimensionSizingMode.FullyFlexible
                            };
                            if (!constraint.UpperValueIsOpen)
                                result.LengthMaximumSafe = constraint.UpperValue;

                            if (!openingDefinitionConstraint.UpperValueIsOpen)
                                result.LengthMaximum = openingDefinitionConstraint.UpperValue;

                            if (!constraint.LowerValueIsOpen)
                                result.LengthMinimumSafe = Math.Max(constraint.LowerValue, 0.0);

                            if (!openingDefinitionConstraint.LowerValueIsOpen)
                                result.LengthMinimum = Math.Max(openingDefinitionConstraint.LowerValue, 0.0);

                            return result;
                        }


                    case C_DimensionName_Y:
                        return new Dimension(0.0, this.Y, ModelAxis.Y, C_DimensionName_Y, this)
                        {
                            SizingMode = DimensionSizingMode.FullyFlexible,
                        };


                    case C_DimensionName_YHead:
                        return new Dimension(0.0, this.Y + this.Height, ModelAxis.Y, C_DimensionName_Y, this)
                        {
                            SizingMode = DimensionSizingMode.FullyFlexible,
                        };
                }


            // STEP 2: Handle "AnchorLink" dimensions
                WallEnd openingEnd; Component anchorComponent; int anchorLinkIndex; AnchorLink anchorLink;
                if (TryParseEndAnchorDimensionName(name, out openingEnd, out anchorComponent, out anchorLinkIndex, out anchorLink))
                {
                    // OPTION 2a: If an existing AnchorLink is defined between this opening 
                    //            and the target anchor, set its offset.
                    if (anchorLink != null)
                    {
                        return GetEndAnchorDimensionInstance(openingEnd, anchorLinkIndex, controller);
                    }

                    // OPTION 2b: If no AnchorLink is currently defined, then create one and 
                    //            set its offset.
                    if (anchorComponent != null)
                    {
                        return GetEndAnchorDimensionInstance_ForAnchor(openingEnd, anchorComponent, controller);
                    }

                    // ERROR: Something went wrong in TryParseAnchorLinkDimensionName
                    throw new ArgumentOutOfRangeException("name", String.Format("Could not get dimension name \"{0}\"", name));
                }


            // STEP 3: Delegate to base method
                return base.GetDimensionInstance(name, controller);
        }


        public static string GetEndAnchorDimensionName(WallEnd openingEnd, int anchorIndex)
        {
            return String.Concat(
                (openingEnd == WallEnd.End1) ? C_DimensionName_End1AnchorOffset : C_DimensionName_End2AnchorOffset,
                C_DimensionName_AnchorOffsetIndexSeparator.ToString(CultureInfo.InvariantCulture),
                anchorIndex.ToString(CultureInfo.InvariantCulture)
            );
        }

        public static string GetEndAnchorDimensionName(WallEnd openingEnd, Component anchorComponent)
        {
            return String.Concat(
                (openingEnd == WallEnd.End1) ? C_DimensionName_End1AnchorOffset : C_DimensionName_End2AnchorOffset,
                C_DimensionName_AnchorOffsetIndexSeparator.ToString(CultureInfo.InvariantCulture),
                anchorComponent.Name
            );
        }



        /// <summary>
        /// Gets one of a range of "aliased" dimension instances. Standard dimensioning routines use 
        /// dimensions between openings and specific, interesting, anchors. These in turn have 
        /// offsets applied to present as relative to certain points on those anchors (e.g. the 
        /// edge of the building, or the end of the wall's sheeting)
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <param name="anchorAlias"></param>
        /// <param name="controller"></param>
        /// <returns></returns>
        public DimensionBase GetEndAnchorDimensionInstance(WallEnd openingEnd, OpeningEndAnchorAlias anchorAlias, DrawingController controller)
        {
            DimensionBase result;
            DimensionEnd dimensionEnd = openingEnd.ToDimensionEnd();

            switch (anchorAlias)
            {
                // OPTION 1: Wall End
                case OpeningEndAnchorAlias.WallEndAnchor:
                    result = this.GetEndAnchorDimensionInstance(openingEnd, this.GetWallEndAnchor(openingEnd) as Component, controller);

                    if (result != null)
                    {
                        result.SetEndOffset(
                            dimensionEnd,
                            this.ParentWall.GetSheetingHCoordinate(openingEnd) - result.GetEndCoordinate(dimensionEnd)
                        );                        
                    }
                    break;

                // OPTION 2: Building Edge
                case OpeningEndAnchorAlias.BuildingEdgeAnchor:
                    result = this.GetEndAnchorDimensionInstance(openingEnd, this.GetBuildingEdgeAnchor(openingEnd) as Component, controller);
                    if (result != null)
                    {
                        result.SetEndOffset(
                            dimensionEnd,
                            this.GetBuildingEdgeCoordinate(openingEnd) - result.GetEndCoordinate(dimensionEnd)
                        );
                    }
                    break;

                default:
                    throw new ArgumentOutOfRangeException("anchorAlias");
            }


            return result;
        }


        /// <summary>
        /// Returns an EndAnchorOffset dimension from this opening to a specified anchor. If 
        /// an anchor link is already defined to the anchor, then that anchor link dimension 
        /// will be returned. If there is no existing anchor link to the anchor, then an anchor 
        /// link dimension referencing that anchor component name will be returned.
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <param name="anchorComponent"></param>
        /// <param name="controller"></param>
        /// <returns></returns>
        public DimensionBase GetEndAnchorDimensionInstance(WallEnd openingEnd, Component anchorComponent, DrawingController controller)
        {
            // STEP 1: Determine whether there is an existing anchor link 
            //         defined to anchorComponent.
                int anchorLinkIndex = this.GetAnchorLinkIndex(openingEnd, anchorComponent as IAnchor);

            // RETURN dimension instance, using appropriate method
            return (anchorLinkIndex > -1)
                ? GetEndAnchorDimensionInstance(openingEnd, anchorLinkIndex, controller) 
                : GetEndAnchorDimensionInstance_ForAnchor(openingEnd, anchorComponent, controller);
        }


        /// <summary>
        /// Returns an EndAnchorOffset dimension to a specified anchor. This method will 
        /// *not* attempt to locate an existing anchor link for the specified anchor.
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <param name="anchorComponent"></param>
        /// <param name="controller"></param>
        /// <returns></returns>
        private DimensionBase GetEndAnchorDimensionInstance_ForAnchor(WallEnd openingEnd, Component anchorComponent, DrawingController controller)
        {
            // STEP 1: Check arguments
            if (anchorComponent == null)
                throw new ArgumentNullException("anchorComponent");

            // STEP 2: Get anchor
            var anchor = anchorComponent as IAnchor;
            if (anchor == null)
                throw new ArgumentException("Anchor component does not implement IAnchor interface");

            // STEP 3: Build dimension name
            string dimensionName = GetEndAnchorDimensionName(openingEnd, anchorComponent);

            // STEP 4: Instantiate dimension
            var targetAnchorEdge = Opening.GetEndAnchorLinkTargetEdge(this, openingEnd);
            var result = (openingEnd == WallEnd.End2)
                ? new Dimension(this.GetAnchorCoordinate(targetAnchorEdge.AtHorizontalAngle(180)), anchor.GetAnchorCoordinate(targetAnchorEdge), this.Axis, dimensionName, this)
                : new Dimension(anchor.GetAnchorCoordinate(targetAnchorEdge), this.GetAnchorCoordinate(targetAnchorEdge.AtHorizontalAngle(180)), this.Axis, dimensionName, this);

            result.InteractiveRegions = DimensionRegion.DEFAULT | DimensionRegion.DimensionLockIcon;
            result.SizingMode = DimensionSizingMode.FullyFlexible;


            // STEP 4: Apply offset for end 2
            // TODO: Apply offset (of half width) for dimension end

            return result;            
        }

        /// <summary>
        /// Returns an EndAnchorOffset dimension from this opening to an anchor 
        /// defined via one of the existing anchor links.
        /// </summary>
        /// <param name="openingEnd"></param>
        /// <param name="anchorIndex"></param>
        /// <param name="controller"></param>
        /// <returns></returns>
        public DimensionBase GetEndAnchorDimensionInstance(WallEnd openingEnd, int anchorIndex, DrawingController controller)
        {
            // STEP 1: Get anchor
                var anchorLink = this.GetEndAnchorLinkArgs(openingEnd, anchorIndex);
                if (anchorLink == null)
                    throw new Exception(String.Format("Internal Error. Could not get anchor link index {0} from end {1} of opening {2}", anchorIndex, openingEnd, this));

            // STEP 2: Build dimension name
                string dimensionName = GetEndAnchorDimensionName(openingEnd, anchorIndex);

            // STEP 3: Instantiate dimension
                var result = (openingEnd == WallEnd.End2)
                    ? new Dimension(anchorLink.SourceAnchorCoordinate, anchorLink.TargetAnchorCoordinate, this.Axis, dimensionName, this)
                    : new Dimension(anchorLink.TargetAnchorCoordinate, anchorLink.SourceAnchorCoordinate, this.Axis, dimensionName, this);

                result.InteractiveRegions = DimensionRegion.DEFAULT | DimensionRegion.DimensionLockIcon;
                result.SizingMode = DimensionSizingMode.FullyFlexible;


            // STEP 4: Apply offset for end 2
                // TODO: Apply offset (of half width) for dimension end

            return result;
        }


        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            dimensioner.DimensionOpening(this, e);
        }

        #endregion  // Component Dimensioning



        #region IAnchor Interface

        public double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            var bounds = this.GetBounds(WallBoundsType.FramingInline);

            switch (edge)
            {
                case ModelAxisDirection.Left:
                    return (this.Axis == ModelAxis.X) ?
                        bounds.HMin : // X coordinate of side wall
                        this.ParentWall.GetAnchorCoordinate(edge);   // X coordinate of end wall

                case ModelAxisDirection.Right:
                    return (this.Axis == ModelAxis.X) ?
                        bounds.HMax : // X coordinate of side wall
                        this.ParentWall.GetAnchorCoordinate(edge);   // X coordinate of end wall

                case ModelAxisDirection.Front:
                    return (this.Axis == ModelAxis.Z) ?
                        bounds.HMax : // Z coordinate of side wall
                        this.ParentWall.GetAnchorCoordinate(edge);   // Z coordinate of side wall

                case ModelAxisDirection.Rear:
                    return (this.Axis == ModelAxis.Z) ?
                        bounds.HMin : // Z coordinate of side wall
                        this.ParentWall.GetAnchorCoordinate(edge);   // Z coordinate of side wall

                case ModelAxisDirection.Top:
                    return bounds.YMax;

                case ModelAxisDirection.Bottom:
                    return bounds.YMin;

                default:
                    throw new ArgumentOutOfRangeException("edge", "Unrecognised edge value. Must be Top, Bottom, Right, Left, Front or Rear only");
            }
        }

        public Gridline GetAnchorGridline(ModelAxisDirection edge)
        {
            switch (edge)
            {
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    return (this.Axis == ModelAxis.Z)
                               ? this.AxisGridline
                               : null;

                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                    return (this.Axis == ModelAxis.X)
                               ? this.AxisGridline
                               : null;

                case ModelAxisDirection.Top:
                case ModelAxisDirection.Bottom:
                default:
                    return null;
            }
        }

        public event AnchorPositionChangedEventHandler AnchorPositionChanged;


        #endregion // IAnchor Interface



        #region IComparable<Opening> Interface

        public int CompareTo(Opening other)
        {
            if (other == null)
                throw new ArgumentNullException("other", "Cannot compare Opening to null");

            return ModelVerticalRectHorizontalComparer.Instance.Compare(this.GetBounds(WallBoundsType.Sheeting), other.GetBounds(WallBoundsType.Sheeting));
        }

        #endregion // IComparable<Opening> Interface



        #region Opening Position Validation

        /// <summary>
        /// Returns an OpeningCreateCommandArgs object, initialised with the 
        /// details of this opening.
        /// </summary>
        /// <returns></returns>
        public OpeningArgs ToOpeningCreateCommandArgs()
        {
            // STEP 1: Create new command args of appropriate type
                var result = this.DoNewCreateArgs();

            // STEP 2: Initialise Command Args
                DoInitCreateArgs(result);

            return result;
        }

        protected abstract OpeningArgs DoNewCreateArgs();

        protected virtual void DoInitCreateArgs(OpeningArgs args)
        {
            args.ResultOpening = this;
            args.Wall = this.ParentWall;

            args.OpeningDefinition = this.Definition;

            args.NextOpening = this.NextOpening;
            args.PreviousOpening = this.PreviousOpening;
            args.PreviousOpeningOffset = this.PreviousOpeningOffset;
            args.PreviousOpeningOffsetIsLocked = this.PreviousOpeningOffsetIsLocked;

            this.DoInitCreateArgsFillAnchorLinks(args, WallEnd.End1);
            this.DoInitCreateArgsFillAnchorLinks(args, WallEnd.End2);

            args.HCoordinateOffset = this.HCoordinateOffset;
            args.HCoordinate = this.HCoordinate;
            args.Width = this.Width;
            args.Height = this.Height;
            args.Y = this.Y;
            args.YMode = this.YMode;
        }

        protected virtual void DoInitCreateArgsFillAnchorLinks(OpeningArgs args, WallEnd end)
        {
            var anchorLinks = this.GetEndAnchorLinks(end);
            for (int i = 0; i < anchorLinks.Count; i++)
            {
                var link = this.GetEndAnchorLink(end, i);
                var linkArgs = link.ToAnchorLinkArgs();

                args.SetEndAnchorLinkArgs(end, linkArgs, i);
            }
        }




        /// <summary>
        /// Returns the furthest horizontal coordinate allowable for the opening 
        /// at end 1, which can be used to determine the range of available 
        /// opening offsets or the maximum width of a proposed opening
        /// </summary>
        /// <param name="wall"></param>
        /// <param name="end1Anchor"></param>
        /// <param name="previousOpening"></param>
        /// <param name="allowNeighbourComponentMovement"> </param>
        /// <returns></returns>
        public static double GetEnd1HLimit(Wall wall, IAnchor end1Anchor, Opening previousOpening, bool allowNeighbourComponentMovement = false)
        {
            //if (!allowNeighbourComponentMovement)
            return GetEnd1AnchorHCoordinate(wall, end1Anchor, previousOpening);


        }


        public static double GetEnd1AnchorHCoordinate(Wall wall, IAnchor end1Anchor, Opening previousOpening)
        {
            return GetEnd1AnchorHCoordinate(wall, (previousOpening != null) ? previousOpening as IAnchor : end1Anchor);
        }

        public static double GetEnd1AnchorHCoordinate(Wall wall, IAnchor anchor)
        {
            return (wall.Axis == ModelAxis.X)
                       ? anchor.GetAnchorCoordinate(ModelAxisDirection.Right)
                       : anchor.GetAnchorCoordinate(ModelAxisDirection.Front);
        }


        /// <summary>
        /// Returns the furthest horizontal coordinate allowable for the opening 
        /// at end 2, which can be used to determine the range of available 
        /// opening offsets or the maximum width of a proposed opening
        /// </summary>
        /// <param name="wall"></param>
        /// <param name="end2Anchor"></param>
        /// <param name="nextOpening"></param>
        /// <param name="allowNeighbourComponentMovement"> </param>
        /// <returns></returns>
        public static double GetEnd2HLimit(Wall wall, IAnchor end2Anchor, Opening nextOpening, bool allowNeighbourComponentMovement = false)
        {
            //if (!allowNeighbourComponentMovement)
            return GetEnd2AnchorHCoordinate(wall, end2Anchor, nextOpening);
        }


        public static double GetEnd2AnchorHCoordinate(Wall wall, IAnchor end2Anchor, Opening nextOpening)
        {
            return GetEnd2AnchorHCoordinate(wall, (nextOpening != null) ? nextOpening as IAnchor : end2Anchor);
        }

        public static double GetEnd2AnchorHCoordinate(Wall wall, IAnchor anchor)
        {
            return (wall.Axis == ModelAxis.X)
                       ? anchor.GetAnchorCoordinate(ModelAxisDirection.Left)
                       : anchor.GetAnchorCoordinate(ModelAxisDirection.Rear);
        }

        #endregion // Opening Position Validation



        private OpeningArgs _openingBoundsConstraintData;
        private Flashing _end1SideFlashingPart;
        private Flashing _end2SideFlashingPart;
        private bool _end1SideFlashingIsFitted;
        private bool _end2SideFlashingIsFitted;
        private bool _headFlashingIsFitted;
        private Flashing _headFlashingPart;

        protected OpeningArgs OpeningBoundsConstraintData
        {
            get { return this._openingBoundsConstraintData ?? (this._openingBoundsConstraintData = this.ToOpeningCreateCommandArgs()); }
        }

        public ModelVerticalRect OpeningBoundsConstraint
        {
            get
            {
                return this.OpeningBoundsConstraintData.OpeningBoundsConstraint;
            }
        }


        /// <summary>
        /// Returns the smallest and largest width of opening possible in 
        /// the space provided around this opening. This will never be a wider 
        /// range than the OpeningDefinitionHeightConstraint
        /// </summary>
        public NumericRange OpeningWidthConstraint
        {
            get { return this.OpeningBoundsConstraintData.WidthConstraint; }
        }

        /// <summary>
        /// Returns the smallest/largest width of opening possible with the 
        /// current opening definition. (ignoring the space available in the 
        /// location of this opening). 
        /// 
        /// If the opening definition is set to "auto" then this range will 
        /// be taken from the full selection of possible opening definitions.
        /// </summary>
        public NumericRange OpeningDefinitionWidthConstraint
        {
            get { return this.OpeningBoundsConstraintData.OpeningDefinitionWidthConstraint; }
        }


        /// <summary>
        /// Returns the smallest and largest height of opening possible in 
        /// the space provided around this opening. This will never be a wider 
        /// range than the OpeningDefinitionHeightConstraint
        /// </summary>
        public NumericRange OpeningHeightConstraint
        {
            get { return this.OpeningBoundsConstraintData.HeightConstraint; }
        }

        /// <summary>
        /// Returns the smallest/largest height of opening possible with the 
        /// current opening definition (ignoring the space available in the 
        /// location of this opening). 
        /// 
        /// If the opening definition is set to "auto" then this range will 
        /// be taken from the full selection of possible opening definitions.
        /// </summary>
        public NumericRange OpeningDefinitionHeightConstraint
        {
            get { return this.OpeningBoundsConstraintData.OpeningDefinitionHeightConstraint; }
        }


        public void InvalidateVerticalPosition()
        {
            // STEP 1: Invalidate Cached Data
                this.InvalidateCachedData();
        }


        public void InvalidateHorizontalPosition()
        {
            // STEP 1: FLAG this opening as having invalid position
                this.PositionIsCurrent = false;

            // STEP 2: ABORT if it's not possible to continue
                if (Building == null)
                    return;

                if (this.IsReading || this.Building.IsReading)
                    return;

                if (!this.IsRenderable)
                    return;     // WallSpan is not in a valid state yet

            // STEP 3: Iterate over all openings in the same 
            //         group as this one, invalidating their positions.
                var group = OpeningGroup.GetGroupOpeningArgs(this);
                foreach (OpeningArgs openingArgs in group)
                {
                    if (openingArgs.ResultOpening != null)
                    {
                        openingArgs.ResultOpening.PositionIsCurrent = false;    
                    }
                }

            // STEP 4: Invalidate Cached Data
                this.InvalidateCachedData();
        }
        

        public void InvalidateCachedData()
        {
            this._openingBoundsConstraintData = null;
            this._openingBounds = null;
        }

        #endregion // Instance Members


        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("BA836643-3E9A-4001-A7D2-8BD7B3BC35CF");
            public static readonly Guid CMF_SCHEMAID = new Guid("2B4F306E-9E1A-4B8A-8E23-FD8F75165E8B");

            public static readonly string CMF_CLASSNAME = "Opening";

            public static readonly string PROPNAME_Axis = C_PROPNAME_Axis;
            public static readonly string PROPNAME_AxisGridline = C_PROPNAME_AxisGridline;

            public static readonly string PROPNAME_End1AnchorLinks = C_PROPNAME_End1AnchorLinks;
            public static readonly string PROPNAME_End2AnchorLinks = C_PROPNAME_End2AnchorLinks;

            public static readonly string PROPNAME_NextOpening = C_PROPNAME_NextOpening;
            public static readonly string PROPNAME_PreviousOpening = C_PROPNAME_PreviousOpening;
            public static readonly string PROPNAME_NextOpeningOffset = C_PROPNAME_NextOpeningOffset;
            public static readonly string PROPNAME_PreviousOpeningOffset = C_PROPNAME_PreviousOpeningOffset;


            public static readonly string PROPNAME_IsSupportBisectable = C_PROPNAME_IsSupportBisectable;


            public static readonly string PROPNAME_End1OpeningMullion = C_PROPNAME_End1OpeningMullion;
            public static readonly string PROPNAME_End2OpeningMullion = C_PROPNAME_End2OpeningMullion;

            //public static readonly string PROPNAME_End1LinkedMullion = C_PROPNAME_End1LinkedMullion;
            //public static readonly string PROPNAME_End2LinkedMullion = C_PROPNAME_End2LinkedMullion;

            public static readonly string PROPNAME_HeadFlashingIsFitted = C_PROPNAME_HeadFlashingIsFitted;
            public static readonly string PROPNAME_End1SideFlashingIsFitted = C_PROPNAME_End1SideFlashingIsFitted;
            public static readonly string PROPNAME_End2SideFlashingIsFitted = C_PROPNAME_End2SideFlashingIsFitted;
            public static readonly string PROPNAME_HeadFlashingPart = C_PROPNAME_HeadFlashingPart;
            public static readonly string PROPNAME_End1SideFlashingPart = C_PROPNAME_End1SideFlashingPart;
            public static readonly string PROPNAME_End2SideFlashingPart = C_PROPNAME_End2SideFlashingPart;

            public static readonly string PROPNAME_HCoordinateOffset = C_PROPNAME_HCoordinateOffset;
            public static readonly Guid PROPID_HCoordinateOffset = new Guid("25683884-A2F0-466C-988C-6A50EA5F7442");

            public static readonly string PROPNAME_IncludeOpeningInPartsList = C_PROPNAME_IncludeOpeningInPartsList;
            public static readonly Guid PROPID_IncludeOpeningInPartsList = new Guid("D76F8117-1BA9-4D9D-9F74-1AB354629C52");

            public static readonly Guid PROPID_IsSupportBisectable = new Guid("36A43A9D-F43F-4AA2-9A4E-2F63020501B0");

            public static readonly Guid PROPID_End1OpeningMullion = new Guid("F1B3AF58-77A6-4FB7-95FA-04D9039F7BD0");
            public static readonly Guid PROPID_End2OpeningMullion = new Guid("F9BDA9D3-ABE3-4BA2-85FE-F89580213A3A");

            //public static readonly Guid PROPID_End1LinkedMullion = new Guid("DAB3DFC8-C0F3-4B49-AF89-40FBF93F2186");
            //public static readonly Guid PROPID_End2LinkedMullion = new Guid("BAB6E11A-6B0E-41CA-AC6B-205F993A15F8");



            public static readonly string PROPNAME_Definition = C_PROPNAME_Definition;
            public static readonly string PROPNAME_HCoordinate = C_PROPNAME_HCoordinate;

            public static readonly string PROPNAME_Y = C_PROPNAME_Y;

            public static readonly string PROPNAME_Width = C_PROPNAME_Width;
            public static readonly string PROPNAME_Height = C_PROPNAME_Height;


            public static readonly string PROPNAME_YMode = C_PROPNAME_YMode;
            public static readonly Guid PROPID_YMode = new Guid("4F1EBC73-8D6F-41D7-B8C4-6DF8C59087D1");

            public static readonly Guid PROPID_Definition = new Guid("88D30B27-7F78-4DDA-A68D-F6906B58CE71");

            public static readonly Guid PROPID_Axis = new Guid("4C0A6667-6CBF-4E6E-B39C-A7D9C3A46305");
            public static readonly Guid PROPID_AxisGridline = new Guid("23B8EA7D-B025-4F9B-91FC-3A3F05026F0F");

            public static readonly Guid PROPID_NextOpening = new Guid("C6FEC9FD-76BD-45BF-81F7-86E4FA074FFD");
            public static readonly Guid PROPID_PreviousOpening = new Guid("E01DDFC7-1FD4-4431-B8E5-5BADC83C930C");
            //public static readonly Guid PROPID_NextOpeningOffset = new Guid("328170E1-4826-443A-B4B2-41FD584D1FDB");
            public static readonly Guid PROPID_PreviousOpeningOffset = new Guid("442081F4-7901-4511-AC6A-AAF83B771D5A");

            public static readonly Guid PROPID_End1AnchorLinks = new Guid("5753D865-CA17-47B2-8378-D18F3878A992");
            public static readonly Guid PROPID_End2AnchorLinks = new Guid("BD26A15C-69A2-4946-965D-99CFFFA0DBE5");

            public static readonly Guid PROPID_HeadFlashingIsFitted = new Guid("C21531F9-2DDD-4B6A-9E2E-8B46DA54169D");
            public static readonly Guid PROPID_End1SideFlashingIsFitted = new Guid("2F4FFE2A-9663-414C-BCBD-12D7FB2B7B99");
            public static readonly Guid PROPID_End2SideFlashingIsFitted = new Guid("389E24E8-A96D-48E8-883E-CDEBEB429657");
            public static readonly Guid PROPID_HeadFlashingPart = new Guid("2CA67920-8A30-413F-90DD-9E1A8FA203CC");
            public static readonly Guid PROPID_End1SideFlashingPart = new Guid("31A6DDC7-44B3-4F7A-9510-3CE40D066C22");
            public static readonly Guid PROPID_End2SideFlashingPart = new Guid("A70E141B-22B9-4572-B0F0-B43BF86113D9");

            //public static readonly Guid PROPID_End1Anchor = new Guid("855D4123-CD05-4D75-AE8A-2C35855BA3CF");
            //public static readonly Guid PROPID_End1AnchorOffset = new Guid("A406897C-5442-44EE-9560-9CC3CE7E82E2");
            //public static readonly Guid PROPID_End2Anchor = new Guid("1B573C70-4B35-4BA7-8B76-F1F1BEE6C4BE");
            //public static readonly Guid PROPID_End2AnchorOffset = new Guid("EDAC2554-925B-4F9C-B79E-370208E1ACB5");


            public static readonly Guid PROPID_HCoordinate = new Guid("161A213D-8D0A-4630-B744-A8872EF49B80");
            public static readonly Guid PROPID_Y = new Guid("9EA87C82-AD82-4FD9-8412-709703868A53");
            //public static readonly Guid PROPID_WallSpan = new Guid("7636160B-3E5A-4320-9BA2-DCE384FD7E16");
            public static readonly Guid PROPID_Width = new Guid("69029088-C30A-46B6-8DAC-1F577A18AFDA");
            public static readonly Guid PROPID_Height = new Guid("8B217A10-C7AA-4C38-BB2A-1961FD16A61D");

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
