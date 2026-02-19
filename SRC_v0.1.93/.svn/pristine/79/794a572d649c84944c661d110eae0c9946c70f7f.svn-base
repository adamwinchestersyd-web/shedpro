using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel
{
    #region Supporting Types

    public delegate WallSectionCollection WallSectionCollectionBuilder(WallBoundsType boundsType, GeometryType geometryType);


    // TODO: This could be made into a generic Cache, e.g. ObjectCache<TKey, TObject, TObjectBuilderDelegate>
    public class WallSectionCollectionCache : Dictionary<int, WallSectionCollection>
    {
        public WallSectionCollectionCache() 
            : base(Wall.C_WALLBOUNDSTYPESCOUNT)
        {
        }


        public bool WallBoundsIsCached(WallBoundsType boundsType, GeometryType geometryType)
        {
            return this.ContainsKey(GetWallBoundsKey(boundsType, geometryType));
        }


        /// <summary>
        /// Attempts to fetch the specified wall bounds from the cache.
        /// </summary>
        /// <param name="boundsType"></param>
        /// <param name="geometryType"></param>
        /// <returns></returns>
        public bool TryGetWallBoundsCached(WallBoundsType boundsType, GeometryType geometryType, out WallSectionCollection wallBounds)
        {
            return this.TryGetValue(GetWallBoundsKey(boundsType, geometryType), out wallBounds);
        }

        /// <summary>
        /// Gets the specified wall bounds. If a previous result is not cached, then the specified 
        /// build method will be called to populate the cache
        /// </summary>
        /// <param name="boundsType"></param>
        /// <param name="geometryType"></param>
        /// <param name="buildMethod"></param>
        /// <returns></returns>
        public WallSectionCollection GetWallBounds(WallBoundsType boundsType, GeometryType geometryType, WallSectionCollectionBuilder buildMethod)
        {
            // STEP 1: Determine Key
                int key = GetWallBoundsKey(boundsType, geometryType);

            // STEP 2: Attempt to get cached result
                WallSectionCollection result;
                if (this.TryGetValue(key, out result) && result != null && result.Count > 0)
                {
                    // RETURN: Cached result
                    return result;
                }

            // STEP 3: Build wall bounds and add to CACHE
                if (buildMethod == null)
                    throw new ArgumentNullException("buildMethod");

                result = buildMethod(boundsType, geometryType);
                if (result != null) // If the build method failed, do not add a null result to the cache - try again on the next call
                {
                    if (double.IsNaN(result.YMin))
                    {
                        System.Diagnostics.Debug.Print("ERROR: Wonky Bounds");
                    }
                    this[key] = result;    
                }

            // RETURN: Newly built result
            return result;
        }

        public static int GetWallBoundsKey(WallBoundsType boundsType, GeometryType geometryType)
        {
            return (int)boundsType + (int)geometryType;
        }


        public static WallSectionCollection GetWallBounds(ref WallSectionCollectionCache cache, WallBoundsType boundsType, GeometryType geometryType, WallSectionCollectionBuilder buildMethod)
        {
            // STEP 1: Initialise cache if required
                if (cache == null)
                {
                    cache = new WallSectionCollectionCache();
                }

            // RETURN: Cached (or new) wall section collection
            return cache.GetWallBounds(boundsType, geometryType, buildMethod);
        }
    }



    #endregion // Supporting Types





    public class WallSectionCollection : IList<WallSection>
    {
        private const double C_TOLERANCE = 0.125;

        private List<ModelVerticalRect> _holes;
        private bool _holesNeedSort;

        private List<WallSection> _items;
        private bool _itemsAreSorted;

        private WallSectionLineCollection _bottomProfile;
        private WallSectionLineCollection _topProfile;



        #region Constructors

        protected WallSectionCollection()
        {
            // Common initialisation
            this._items = new List<WallSection>();

            this.YMax = double.NaN;
            this.YMin = double.NaN;
            this.HMax = double.NaN;
            this.HMin = double.NaN;
        }


        


        public WallSectionCollection(WallSectionCollection source) 
            : this(source.HAxis, source.PlaneCoordinate, source.WallFaceDirection)
        {
            for (int i = 0; i < source.Count; i++)
            {
                var section = source[i];
                this.Add(new WallSection(section));
            }
        }

        public WallSectionCollection(ModelAxis axis, double planeCoordinate, ModelAxisDirection wallFaceDirection)
            : this()
        {
            this.HAxis = axis;
            this.PlaneCoordinate = planeCoordinate;
            this.WallFaceDirection = wallFaceDirection;
        }

        public WallSectionCollection(WallSectionLineCollection topLines, WallSectionLineCollection bottomLines)
            : this()
        {
            // STEP 1: Arguments required
                if (topLines == null)
                    throw new ArgumentNullException("topLines");

                if (bottomLines == null)
                    throw new ArgumentNullException("bottomLines");

            // STEP 2: Validate axis/plane coordinate/face direction argumnets
                if (!topLines.IsMergableWith(bottomLines))
                    throw new ArgumentException("bottomLines", "topLines and bottomLines must be on the same axis, have the same plane coordinate and the same wall face direction.");

            // STEP 3: Initialise collection properties 
                this.HAxis = topLines.Axis;
                this.PlaneCoordinate = topLines.PlaneCoordinate;
                this.WallFaceDirection = topLines.WallFaceDirection;

            // STEP 4: Build wall sections
                int idxTop = -1;
                int idxBottom = -1;
                double h = double.MinValue;

                double hMax = Math.Max(topLines.HMax, bottomLines.HMax);

                //bool[] endsBreak = new bool[2];
                WallSectionPoint[] endsTop = new WallSectionPoint[2];
                WallSectionPoint[] endsBottom = new WallSectionPoint[2];
                int endIdx = 0;

                while (h < hMax)
                {
                    int idxNextTop;
                    int idxNextBottom;

                    // STEP 4a: Get next coordinate right:
                    var ptNextTop = topLines.GetNextPointRightFrom(h, idxTop, out idxNextTop, C_TOLERANCE);
                    var ptNextBottom = bottomLines.GetNextPointRightFrom(h, idxBottom, out idxNextBottom, C_TOLERANCE);

                    // STEP 4b: Determine whether to place an "end" at the next nearest right coordinate
                    if (Math.Abs(ptNextTop.H - ptNextBottom.H) < C_TOLERANCE)
                    {
                        // OPTTION 1: Top and bottom line collections both have a point at the same H coordinate
                        // Move pointers to current line section from each collection
                        idxTop = idxNextTop;
                        idxBottom = idxNextBottom;                        

                        // Add points from both lines as end points in the current "end"
                        endsTop[endIdx] = new WallSectionPoint(ptNextTop.H, ptNextTop.Y, ptNextTop.IsBreak);
                        endsBottom[endIdx] = new WallSectionPoint(ptNextBottom.H, ptNextBottom.Y, ptNextBottom.IsBreak);
                    }
                    else if (ptNextTop.H < ptNextBottom.H)
                    {
                        // OPTION 2: Top lines have a point first
                        // Move pointers to current line section from each collection
                        idxTop = idxNextTop;
                        //idxBottom = idxNextBottom;    // Remain on current bottom index as it has not been processed yet!

                        // Is there a line under the point at top?
                        var bottomY = bottomLines.GetYAt(ptNextTop.H, double.NaN, C_TOLERANCE, idxBottom);

                        if (double.IsNaN(bottomY))
                        {
                            // There is no line under the next top point. Continue searching
                            h = ptNextTop.H;

                            // If we were searching for a finishing point, then discard the 
                            // "in progress" section (by moving pointer to overwrite). 

                            // It is not possible to create a section at this location.
                            endIdx = 0;

                            continue;
                        }

                        // There is a line under the top
                        endsTop[endIdx] = new WallSectionPoint(ptNextTop.H, ptNextTop.Y, ptNextTop.IsBreak);
                        endsBottom[endIdx] = new WallSectionPoint(ptNextTop.H, bottomY, false);


                    }
                    else // ptNextBottom.H < ptNextTop.H
                    {
                        // OPTION 3: Bottom lines have a point first
                        // Move pointers to current line section from each collection
                        //idxTop = idxNextTop;        // Remain on current top index as it has not been processed yet!
                        idxBottom = idxNextBottom;

                        // Is there a line over the point at bottom?
                        var topY = topLines.GetYAt(ptNextBottom.H, double.NaN, C_TOLERANCE, idxTop);

                        if (double.IsNaN(topY))
                        {
                            // There is no line over the next bottom point. Continue searching
                            h = ptNextBottom.H;

                            // If we were searching for a finishing point, then discard the 
                            // "in progress" section (by moving pointer to overwrite). 

                            // It is not possible to create a section at this location.
                            endIdx = 0;

                            continue;
                        }

                        // There is a line over the bottom
                        endsTop[endIdx] = new WallSectionPoint(ptNextBottom.H, topY, false);
                        endsBottom[endIdx] = new WallSectionPoint(ptNextBottom.H, ptNextBottom.Y, ptNextBottom.IsBreak);


                    }

                    // If we have reached this position, then we have identified another "end". We should increment 
                    // the various "pointers" ready for the next iteration
                    h = endsTop[endIdx].H;

                    endIdx++;   // Move to next point

                    // Build Wall Section if we have two ends
                    if (endIdx > 1)
                    {
                        var section = new WallSection(this.HAxis, endsTop[0].H, endsBottom[0].Y, endsTop[0].Y, endsTop[1].H, endsBottom[1].Y, endsTop[1].Y);
                        section.End1Break = endsTop[0].IsBreak || endsBottom[0].IsBreak;
                        section.End2Break = endsTop[1].IsBreak || endsBottom[1].IsBreak;

                        this.Add(section);

                        // Reset pointer to "End1" ready for next iteration
                        endIdx = 0;
                    }


            }

        }

        #endregion // Constructors




        public double YMin { get; private set; }

        public double YMax { get; private set; }

        /// <summary>
        /// Gets the range between the lowest point of the bottom 
        /// edge and the highest point of the top edge.
        /// </summary>
        public ModelSpan YRange
        {
            get { return new ModelSpan(ModelAxis.Y, this.YMin, this.YMax); }
        }



        public double HMin { get; private set; }

        public double HMax { get; private set; }

        /// <summary>
        /// Gets the overall horizontal range
        /// </summary>
        public ModelSpan HRange
        {
            get { return new ModelSpan(this.HAxis, this.HMin, this.HMax); }
        }


        public ModelAxis HAxis { get; private set; }

        public ModelAxisDirection WallFaceDirection { get; private set; }

        /// <summary>
        /// Returns the surface area, disregarding holes
        /// </summary>
        public double SurfaceArea
        {
            get
            {
                double result = 0;
                for (int index = 0; index < this._items.Count; index++)
                {
                    result += this._items[index].SurfaceArea;
                }

                return result;
            }
        }

        /// <summary>
        /// Gets/Sets the coordinate along the axis at 90 degrees to this wall section collection's "Axis" (e.g. if 
        /// the Axis is X then this is the Z coordinate).
        /// </summary>
        public double PlaneCoordinate { get; set; }

        protected List<WallSection> ItemsSorted 
        {
            get
            {
                if (!this._itemsAreSorted)
                {
                    this._items.Sort();     // Uses IComparable<WallSection> implementation
                    
                    // DS 2019-05-10: This was missing before - OOPS!
                    this._itemsAreSorted = true;

                    // TEMP FIX (Kludge): Perform "cleanup" of any weird WallSections
                    // TODO: Find out *why* these wall sections are being created (it'll be some stupid floating point comparison thing)
                    this.DoWallSectionsCleanup();
                }

                return this._items;
            }
        }


        private void DoWallSectionsCleanup()
        {
            // STEP 1: Initialise vars
                // Keep a local reference (not copy) of the contents of this collection
                List<WallSection> itemsCollection = this.ItemsSorted;
                bool itemsCollectionChanged = false;


            // STEP 2: Iterate over the collection in a way that is safe where items 
            //         may be removed one-at-a-time on each iteration.
                for (int i = itemsCollection.Count - 1; i >= 0; i--)
                {
                    itemsCollectionChanged |= DoWallSectionCleanup(itemsCollection, i);
                }

            // STEP 3: Invalidate cached data if we have modified the collection
                if (itemsCollectionChanged)
                {
                    this.DoInvalidateCachedData();
                }
        }


        /// <summary>
        /// NOTE: This is to work around a hard-to-trace bug ...
        /// where various operations on wall section collections seem to resolv in tiny "slivers" 
        /// under 1mm wide stuck between WallSections on either side and overlapping with them. 
        /// This method will remove such WallSections and prevent exceptions being thrown by the 
        /// WallSectionLine constructor when getting top or bottom profiles of the wall.
        /// 
        /// NOTE: This method is intended to be called on each WallSection in the collection 
        /// *after* they have been sorted into "axis order"
        /// </summary>
        /// <param name="idx"></param>
        private static bool DoWallSectionCleanup(List<WallSection> items, int idx)
        {
            const double C_TOLERANCE = 1.0;

            var wallSection = items[idx];

            // TEST 1: Is the wall section too narrow?
                if (wallSection.Width <= C_TOLERANCE)
                {
                    items.RemoveAt(idx);
                    return true;
                }


            var previousWallSection = (idx > 0) ? items[idx -1] : null;
            var nextWallSection = (idx < items.Count - 1) ? items[idx + 1] : null;

            // TEST 2: Do the neighbouring WallSections come too close to each other?
            if (previousWallSection != null && nextWallSection != null)
                {
                    if (previousWallSection.End2AxisCoordinate.IsEQ(nextWallSection.End1AxisCoordinate, C_TOLERANCE / 2.0))
                    {
                        // Wall sections either side are too close together. Remove this wall section.
                        items.RemoveAt(idx);
                        return true;
                    }

                    // Current Wall section is wide enough -and- Wall Sections either side are far enough apart. No need for cleanup
                    return false;
                }

            // TEST 3: Does the previous WallSection overlap the current wall section entirely?
                if (previousWallSection != null && previousWallSection.End2AxisCoordinate >= wallSection.End2AxisCoordinate)
                {
                    items.RemoveAt(idx);
                    return true;
                }

            // TEST 4: Does the next WallSection overlap the current wall section entirely?
                if (nextWallSection != null && nextWallSection.End1AxisCoordinate <= wallSection.End1AxisCoordinate)
                {
                    items.RemoveAt(idx);
                    return true;
                }

            // RETURN: FALSE to indicate the collection was not changed (this WallSection is OK)
            return false;
        }


        /// <summary>
        /// Adds a wall section to the end of the collection
        /// </summary>
        /// <param name="section"></param>
        public void Add(WallSection section)
        {
            if (section == null)
                return;

            // STEP 1: Validate argument
                if (section.Axis != this.HAxis)
                    throw new ArgumentException("section");

            // STEP 2: Add new item to collection
                _items.Add(section);

            // STEP 3: Update min/max "bounds" properties
                this.YMin = double.IsNaN(this.YMin) ? section.YMin : Math.Min(this.YMin, section.YMin);
                this.YMax = double.IsNaN(this.YMax) ? section.YMax : Math.Max(this.YMax, section.YMax);
                this.HMin = double.IsNaN(this.HMin) ? section.End1AxisCoordinate : Math.Min(this.HMin, section.End1AxisCoordinate);
                this.HMax = double.IsNaN(this.HMax) ? section.End2AxisCoordinate : Math.Max(this.HMax, section.End2AxisCoordinate);

            // STEP 4: Invalidate cached data
                this.DoInvalidateCachedData();
                this.DoFlagItemsAreSorted(false);
        }

        private void DoFlagItemsAreSorted(bool itemsAreSorted)
        {
            this._itemsAreSorted = itemsAreSorted;
        }

        private void DoInvalidateCachedData()
        {
            this._bottomProfile = null;
            this._topProfile = null;
        }

        public void Append(IEnumerable<WallSection> sections)
        {
            foreach (var section in sections)
                this.Add(section);
        }

        public void Append(WallSectionCollection sections)
        {
            if (sections.HAxis != this.HAxis)
                throw new ArgumentException("sections - Axis mismatch");

            //Ensure the PlaneCoordinate matches
            if (Math.Abs(sections.PlaneCoordinate - this.PlaneCoordinate) > ModelPoint.Precision)
                throw new ArgumentException("sections - PlaneCoordinate mismatch");

            if (sections.WallFaceDirection != this.WallFaceDirection)
                throw new ArgumentException("sections - WallFaceDirection mismatch");

            foreach (WallSection section in sections)
                this.Add(section);
        }

        public WallSection GetItemAt(double axisCoordinate)
        {
            foreach (WallSection item in this.ItemsSorted)
            {
                if (axisCoordinate < item.End1AxisCoordinate)
                    break;        // No need to continue searching, the coordinate is before the beginning of the next (first to begin with) item - it can't be anywhere within the collection

                if (item.End1AxisCoordinate <= axisCoordinate && item.End2AxisCoordinate >= axisCoordinate)
                    return item;
            }

            return null;
        }

        public IEnumerator<WallSection> GetEnumerator()
        {
            return this.ItemsSorted.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public WallSectionCollection Intersect(ModelVerticalRect constraint, double topProfileOffset)
        {
            var constrainedWallSections = new WallSectionCollection(this.HAxis, this.PlaneCoordinate, this.WallFaceDirection);

            // TODO: Improve efficiency here by using sorted items and determining whether the specified rectangle could intersect the collection at all
            foreach (WallSection section in _items)
            {
                var constrained = section.Intersect(constraint, topProfileOffset);
                if (constrained != null)
                    constrainedWallSections.Append(constrained);
            }

            return constrainedWallSections;
        }

        public void SetSheetingProperties(Entity sheetingProfile, Entity sheetingFinish)
        {
            foreach (WallSection section in _items)
            {
                section.SheetingProfile = sheetingProfile;
                section.SheetingFinish = sheetingFinish;
            }
        }




        /// <summary>
        /// Gets the range of heights of the specified edge, within a pair of horizontal coordinates.
        /// </summary>
        /// <param name="h1"></param>
        /// <param name="h2"></param>
        /// <param name="edge"></param>
        /// <param name="hTolerance"></param>
        /// <returns></returns>
        public ModelSpan GetYRangeBetween(double h1, double h2, WallSectionYPosition edge, double hTolerance = ModelPoint.C_PRECISION)
        {
            // STEP 1: Ensure the H coordinate is within the wall bounds (within 
            //         tolerances)
                if (h1 > h2)
                {
                    var hUpper = h1;
                    h1 = h2;
                    h2 = hUpper;
                }

                if (h2 < (this.HMin - hTolerance) || h1 > (this.HMax + hTolerance))
                    return new ModelSpan(ModelAxis.Y);      // H Coordinate is outside our bounds. RETURN: Empty result

            // STEP 2: Clip end ranges to bounds of spans
                if (h1 < this.HMin)
                    h1 = this.HMin;

                if (h2 < this.HMin)
                    h2 = this.HMin;

                if (h1 > this.HMax)
                    h1 = this.HMax;

                if (h2 > this.HMax)
                    h2 = this.HMax;

            // STEP 3: Determine lower and upper bounds at specified H location
            // TODO: Provide mechanism for pre-sorting (and caching sort result)
                double upperBound = double.MinValue;
                double lowerBound = double.MaxValue;

                double h = h1;

            foreach (WallSection section in this.ItemsSorted)
            {
                if (section.End2AxisCoordinate < h1)
                    continue;   // We have not reached the beginning of the test range yet

                if (section.End1AxisCoordinate > h2)
                    break;      // We have passed the end of the test range, no need to continue


                // Test lower, upper and mid coordinate
                if (section.End1AxisCoordinate.IsBetweenModelDimension(h1, h2))
                {
                    GetYRangeBetween_AddToYRange(
                            ((edge == WallSectionYPosition.Upper) ? section.End1UpperYCoordinate : section.End1LowerYCoordinate),
                            ref upperBound,
                            ref lowerBound
                        );
                }

                if (section.End2AxisCoordinate.IsBetweenModelDimension(h1, h2))
                {
                    GetYRangeBetween_AddToYRange(
                            ((edge == WallSectionYPosition.Upper) ? section.End2UpperYCoordinate : section.End2LowerYCoordinate),
                            ref upperBound,
                            ref lowerBound
                        );
                }

                
                if (h1 > section.End1AxisCoordinate && h1 < section.End2AxisCoordinate)
                {
                    // Edge of our test range is within the current wall section
                    var ySpan = GetYSpanAt(h1);
                    GetYRangeBetween_AddToYRange(
                            ((edge == WallSectionYPosition.Upper) ? ySpan.Max : ySpan.Min),
                            ref upperBound,
                            ref lowerBound
                        );
                }
                if (h2 > section.End1AxisCoordinate && h2 < section.End2AxisCoordinate)
                {
                    // Edge of our test range is within the current wall section
                    var ySpan = GetYSpanAt(h2);
                    GetYRangeBetween_AddToYRange(
                            ((edge == WallSectionYPosition.Upper) ? ySpan.Max : ySpan.Min),
                            ref upperBound,
                            ref lowerBound
                        );
                }
            }

            // RETURN: Minimum and Maximum values throughout the edge
            return new ModelSpan(ModelAxis.Y, lowerBound, upperBound);
        }

        private void GetYRangeBetween_AddToYRange(double coordinate, ref double upperBound, ref double lowerBound)
        {
            if (coordinate > upperBound)
                upperBound = coordinate;

            if (coordinate < lowerBound)
                lowerBound = coordinate;
        }




        public ModelSpan GetYSpanAt(double h)
        {
            // STEP 1: Ensure the H coordinate is within the wall bounds (within 
            //         tolerances)
                if (!h.IsBetweenModelDimension(this.HMin, this.HMax, ToleranceMode.Inclusive))
                    return new ModelSpan(ModelAxis.Y);      // H Coordinate is outside our bounds. RETURN: Empty result

            // STEP 2: Smooth out small double floating point rounding errors by setting 
            //         h value to end coordinate if it is "tolerably" outside of the wall's 
            //         bounds.
                h = h.ConstrainTo(this.HMin, this.HMax);

            // STEP 3: Determine lower and upper bounds at specified H location
                // TODO: Provide mechanism for pre-sorting (and caching sort result)
                    double yUpper = double.MinValue;
                    double yLower = double.MaxValue;

                    foreach (WallSection section in this._items)
                    {
                        // TODO: could improve sorting by calling GetItemAt and using a process similar to a shell sort that homes in on the right item
                        if (h >= section.End1AxisCoordinate && h <= section.End2AxisCoordinate)
                        {
                            var ySpan = section.GetYSpanAt(h);

                            if (ySpan.Max > yUpper)
                                yUpper = ySpan.Max;

                            if (ySpan.Min < yLower)
                                yLower = ySpan.Min;
                        }

                        
                    }

            // RETURN: YSpan at specified H location
            return new ModelSpan(ModelAxis.Y, yLower, yUpper);
        }


        public ModelSpanCollection GetHorizontalSlice(double y)
        {
            var runs = new ModelSpanCollection(this.HAxis);


            int index = 0;
            while(index < this.Count())
            {
                WallSection section = this[index];
                if (y >= section.YMin && y <= section.YMax)
                {
                    int start = index;
                    int end = start;
                    for (int i = start; i < this.Count() - 1; i++)
                    {
                        WallSection next = this[i + 1];
                        if (y >= next.YMax || y <= next.YMin)
                        {
                            break;
                        }
                        end = i + 1;
                    }

                    var run = new ModelSpan(
                        this.HAxis,
                        this[start].GetEdgeHCoordAtY(y, ModelAxisDirection.Left),
                        this[end].GetEdgeHCoordAtY(y, ModelAxisDirection.Right)
                    );

                    runs.Add(run);

                    index = end + 1;
                }
                else
                {
                    index++;
                }
            }
            return runs;
        }


        public ModelPlaneCollection GetModelPlanes(DrawingLayer layer, double sheetProfilePanWidth, double sheetProfileRibWidth, double planeOffset = 2.0, Component planeComponent = null, MetalFinish sheetFinish = null)
        {
            // STEP 1: Initialise result / abort if nothing to do
                ModelPlaneCollection planes = new ModelPlaneCollection();
                if (_items.Count == 0)
                    return planes;

            // STEP 2: Group Wall Sections into WallSectionsModelPlaneInfo objects based on the location 
            //         of the various 'breaks' (designed to create separate model planes)
                this.FillModelPlanes(planes, layer, sheetProfilePanWidth, sheetProfileRibWidth, planeOffset, planeComponent , sheetFinish);

            // RETURN: Collection of planes, with holes and vertical sheeting lines, representing 
            //         this wall section collection
            return planes;
        }


        public int FillModelPlanes(IList<ModelPlane> planes, DrawingLayer layer, double sheetProfilePanWidth, double sheetProfileRibWidth, double planeOffset = 2.0, Component planeComponent = null, MetalFinish sheetFinish = null)
        {
            // STEP 1: Initialise result / abort if nothing to do
                if (planes == null)
                    throw new ArgumentNullException("planes");

            // STEP 2: Group Wall Sections into WallSectionsModelPlaneInfo objects based on the location 
            //         of the various 'breaks' (designed to create separate model planes)
                var modelPlanesInfo = WallSectionsModelPlaneInfo.GetModelPlanesInfo(this, planeOffset);

            // STEP 3: Determine colour of wall span
                Color color = (sheetFinish != null) ? sheetFinish.DisplayColor : new Color();

            // STEP 3: construct the modelplane(s) from the bounds
                int result = 0;
                double panelLineOffset = double.NaN;
                foreach (WallSectionsModelPlaneInfo modelPlaneInfo in modelPlanesInfo)
                {
                    result++;
                    planes.Add(
                        modelPlaneInfo.GetModelPlane(layer, planeComponent, ref panelLineOffset, sheetProfilePanWidth, sheetProfileRibWidth, this.Holes, color)
                    );
                }

            // RETURN: Number of planes added
            return result;
        }





        public static WallSectionCollection Merge(IList<WallSectionCollection> collections)
        {
            // STEP 1: Validate arguments
                if (collections == null)
                {
                    throw new ArgumentNullException("collections");
                }

            // STEP 2: Simply clone the only element in the source collection if 
            //         it is a collection of 1 item.
                if (collections.Count == 1)
                {
                    return new WallSectionCollection(collections[0]);
                }

            // STEP 3: Merge multiple WallSectionCollections into a single, new, collection.
                var topProfiles = new List<WallSectionLineCollection>();
                var bottomProfiles = new List<WallSectionLineCollection>();

                foreach (var collection in collections)
                {
                    if (collection == null || collection.Count == 0)
                        continue;

                    topProfiles.Add(collection.TopProfile);
                    bottomProfiles.Add(collection.BottomProfile);
                }

                if (topProfiles.Count == 0 || bottomProfiles.Count == 0)
                    return null;

                return new WallSectionCollection(
                    WallSectionLineCollection.Merge(topProfiles, ModelAxisDirection.Top, 0.0), 
                    WallSectionLineCollection.Merge(bottomProfiles, ModelAxisDirection.Bottom, 0.0)
                );
        }

        
        public WallSectionLineCollection BottomProfile
        {
            get { return this._bottomProfile ?? (this._bottomProfile = DoGetProfile(ModelAxisDirection.Bottom)); }
        }

        public WallSectionLineCollection TopProfile
        {
            get { return this._topProfile ?? (this._topProfile = DoGetProfile(ModelAxisDirection.Top)); }
        }

        private WallSectionLineCollection DoGetProfile(ModelAxisDirection direction)
        {
            var result = new WallSectionLineCollection(this.HAxis, this.PlaneCoordinate, this.WallFaceDirection);

            foreach (WallSection item in this.ItemsSorted)
            {
                result.Add(item.GetLine(direction));
            }

            return result;
        }


        public int IndexOf(WallSection item)
        {
            return this.ItemsSorted.IndexOf(item);
        }

        public void Insert(int index, WallSection item)
        {
            throw new ReadOnlyException("Cannot insert items in Wall Section Collection. Use Add method instead.");
        }

        public void RemoveAt(int index)
        {
            throw new ReadOnlyException("Cannot remove items from Wall Section Collection");
        }

        public WallSection this[int i]
        {
            get { return this.ItemsSorted[i]; }
            set { throw new ReadOnlyException("Cannot set items in Wall Section Collection. Use Add method instead."); }
        }

        public void Clear()
        {
            throw new ReadOnlyException("Cannot remove items from Wall Section Collection");
        }

        public bool Contains(WallSection item)
        {
            return _items.Contains(item);
        }

        public void CopyTo(WallSection[] array, int arrayIndex)
        {
            this.ItemsSorted.CopyTo(array, arrayIndex);
        }

        public bool Remove(WallSection item)
        {
            throw new ReadOnlyException("Cannot remove items from Wall Section Collection");
        }

        public int Count
        {
            get { return _items.Count; }
        }

        public bool IsReadOnly
        {
            get { return true; }
        }


        
        public IList<ModelVerticalRect> Holes
        {
            get
            {
                this.EnsureHoles(sort:true);

                return _holes.AsReadOnly();
            }
            protected set { _holes = (List<ModelVerticalRect>)value; }
        }

        private void EnsureHoles(bool sort)
        {
            if (_holes == null)
            {
                this._holes = new List<ModelVerticalRect>();
            }

            if (sort && _holesNeedSort)
            {
                this._holes.Sort(ModelVerticalRectHorizontalComparer.Instance);
            }
        }


        public void AddHoles(IEnumerable<ModelVerticalRect> holes)
        {
            if (holes == null)
                return;

            this.EnsureHoles(sort:true);

            foreach (var hole in holes)
            {
                this._holes.Add(hole);
            }

            this._holesNeedSort = true;
        }

        public void AddHole(ModelVerticalRect hole)
        {
            if (hole.IsEmpty)
                return;

            this.EnsureHoles(sort:false);

            this._holes.Add(hole);
            this._holesNeedSort = true;
        }


        public void RemoveHoleAt(int index)
        {
            if (this._holes == null || index < 0 || index >= _holes.Count)
            {
                throw new ArgumentOutOfRangeException("index");
            }
                
            this._holes.RemoveAt(index);
        }


        public bool RemoveHole(ModelVerticalRect hole)
        {
            if (this._holes == null)
            {
                throw new ArgumentOutOfRangeException("hole");
            }

            return this._holes.Remove(hole);
        }






        #region ModelPlaneInfo

        protected class WallSectionsModelPlaneInfo
        {
            #region Field Declarations

            private int _end2SectionIndex = -1;
            private List<ModelPoint> _pointsBottom;
            private List<ModelPoint> _pointsTop;

            #endregion // Field Declarations


            #region Constructors

            public WallSectionsModelPlaneInfo(WallSectionCollection wallSections, double planeCoordinateOffset = 2.0)
            {
                this.WallSections = wallSections;
                this.PlaneCoordinateOffset = planeCoordinateOffset;
            }

            #endregion // Constructors


            #region Properties

            /// <summary>
            /// Offset from the wall section collection's Plane coordinate at which 
            /// planes will be generated. The default is 2mm. This ensures that wall 
            /// sheeting appears in front of framing and other elements.
            /// </summary>
            public double PlaneCoordinateOffset { get; set; }


            /// <summary>
            /// The plane coordinate to be used for generating wall sheeting planes. 
            /// This is the result of the wall's plane coordinate +/- the offset 
            /// for display
            /// </summary>
            public double PlaneCoordinate
            {
                get
                {
                    // Add or subtract plane offset from coordinate depending on wall face direction (plane 
                    // offset always moves wall "outwards"). AxisIncrement will return 1 or -1 depending on 
                    // whether the face direction goes "up" along the axis scale, or down.
                    var sourceCollection = this.WallSections;
                    return sourceCollection.PlaneCoordinate + (this.PlaneCoordinateOffset * Convert.ToDouble(sourceCollection.WallFaceDirection.GetAxisIncrement()));
                }
            }

            /// <summary>
            /// Backpointer to source Wall Section Collection
            /// </summary>
            public WallSectionCollection WallSections { get; private set; }

            /// <summary>
            /// Index at which this "set" of wall sections will begin
            /// </summary>
            public int End1SectionIndex { get; set; }

            /// <summary>
            /// Index at which this "set" of wall sections will end
            /// </summary>
            public int End2SectionIndex
            {
                get { return _end2SectionIndex; }
                set
                {
                    if (value == _end2SectionIndex) return;
                    _end2SectionIndex = value;

                    if (_end2SectionIndex != -1)
                        this.ClearCachedData();
                }
            }

            /// <summary>
            /// Bounds: Minimum Vertical Coordinate
            /// </summary>
            public double YMin { get; private set; }

            /// <summary>
            /// Bounds: Maximum Vertical Coordinate
            /// </summary>
            public double YMax { get; private set; }

            /// <summary>
            /// Bounds: Minimum Horizontal Coordinate
            /// </summary>
            public double HMin { get; private set; }

            /// <summary>
            /// Bounds: Maximum Horizontal Coordinate
            /// </summary>
            public double HMax { get; private set; }

            /// <summary>
            /// Bounds: Overall Width
            /// </summary>
            public double Width { get { return this.HMax - this.HMin; } }

            /// <summary>
            /// Bounds: Overall Height
            /// </summary>
            public double Height{ get { return this.YMax - this.YMin; } }


            #endregion // Properties


            #region Public Methods

            public ModelPlane GetModelPlane(DrawingLayer layer, Component component, ref double planePanelLinesHStart, double sheetProfileWidth = 0.0, double sheetProfileCapWidth = 0.0, IList<ModelVerticalRect> holes = null, Color color = new Color())
            {
                // Highlight missing colour information
                if (color == Color.FromArgb(0,0,0,0))
                {
                    color = MetalFinish.NullColor;
                }

                this.EnsureCachedData();
                var sections = this.WallSections;
                var planeCoordinate = this.PlaneCoordinate;

                if (double.IsNaN(planePanelLinesHStart))
                    planePanelLinesHStart = sections[this.End1SectionIndex].End1AxisCoordinate;

                //2b: Generate the plane
                    var modelPoints = new List<ModelPoint>();
                    modelPoints.AddRange(this._pointsTop);
                    modelPoints.AddRange(this._pointsBottom);

                    var wallPlane = new ModelPlane(
                        modelPoints.ToArray(),
                        sections.WallFaceDirection, ModelPlaneVisibility.DoubleSided,
                        component, //Eventually we will have local COmponent property, for now, just use the passed in param
                        layer, true,
                        color
                    );

                //2c: Add outlines
                    wallPlane.AddLine(this._pointsTop.ToArray(), DrawingLineStyle.Outline, false);   //Top
                    wallPlane.AddLine(this._pointsBottom.ToArray(), DrawingLineStyle.Outline, false); //Bottom

                    wallPlane.AddLine(new ModelPoint[] { this._pointsTop[0], this._pointsBottom[this._pointsBottom.Count - 1] }, DrawingLineStyle.Outline, false);
                    wallPlane.AddLine(new ModelPoint[] { this._pointsTop[this._pointsTop.Count - 1], this._pointsBottom[0] }, DrawingLineStyle.Outline, false);

                //2d: Add profile lines
                    if (!sheetProfileWidth.IsEqualToModelDimension(0.0) || !sheetProfileCapWidth.IsEqualToModelDimension(0.0))
                    {
                        DrawProfileLines(wallPlane, ref planePanelLinesHStart, this.HMax, sheetProfileWidth, sheetProfileCapWidth);    
                    }

                // 2e: Add holes
                    if (holes != null && holes.Count > 0)
                    {
                        var bounds = new ModelVerticalRect(sections.HAxis, this.HMin, this.YMin, this.Width, this.Height);
                        foreach (var hole in holes)
                        {
                            var holeResult = hole.Intersect(bounds);
                            if (holeResult.IsEmpty) continue;

                            wallPlane.AddHole(holeResult.GetModelPoints(planeCoordinate), DrawingLineStyle.Outline);
                        }
                    }

                // RETURN: Wall plane with holes and vertical lines
                return wallPlane;
            }
            
            #endregion Public Methods


            #region Private Methods

            private void DrawProfileLines(ModelPlane wallPlane, ref double h, double hMax, double sheetProfileWidth, double sheetProfileCapWidth)
            {
                // Initialise working variables
                    var axis = this.WallSections.HAxis;
                    var planeCoordinate = this.PlaneCoordinate;
                    var sections = this.WallSections;

                // STEP 1: Iterate between pair of H coordinates specified, adding vertical lines 
                //         at regular intervals
                    double xLine1 = 0, zLine1 = 0, xLine2 = 0, zLine2 = 0;
                    while (h < hMax)
                    {
                        // Increment working variables
                            switch (axis)
                            {
                                case ModelAxis.X:
                                    zLine1 = planeCoordinate;
                                    xLine1 = h;
                                    zLine2 = planeCoordinate;
                                    xLine2 = h - sheetProfileCapWidth;
                                    break;

                                case ModelAxis.Z:
                                    zLine1 = h;
                                    xLine1 = planeCoordinate;
                                    zLine2 = h - sheetProfileCapWidth;
                                    xLine2 = planeCoordinate;
                                    break;
                            }

                        // Add a pair of profile lines
                            wallPlane.AddLine(
                                    sections.GetYSpanAt(h).ToModelPoints(xLine1, 0.0, zLine1),
                                    DrawingLineStyle.FineDetail,
                                    false
                                );

                            wallPlane.AddLine(
                                    sections.GetYSpanAt(h - sheetProfileCapWidth).ToModelPoints(xLine2, 0.0, zLine2),
                                    DrawingLineStyle.FineDetail,
                                    false
                                );

                        // Move to next "ridge" in sheet
                            h += sheetProfileWidth;
                    }
            }



            private void EnsureCachedData()
            {
                if (_pointsTop == null)
                    RefreshCachedData();
            }

            private void ClearCachedData()
            {
                _pointsTop = null;
                _pointsBottom = null;


            }

            private void RefreshCachedData()
            {
                // Initialise working variables
                    WallSectionCollection sourceCollection = this.WallSections;
                    var planeCoordinate = this.PlaneCoordinate;

                // STEP 1: Initialise collections and other cached data
                    _pointsTop = new List<ModelPoint>();
                    _pointsBottom = new List<ModelPoint>();

                    this.YMin = double.MaxValue;
                    this.HMin = double.MaxValue;

                    this.YMax = double.MinValue;
                    this.HMax = double.MinValue;

                // STEP 2: Build collections of points along top and bottom edges + calculate rectangular bounds around model plane
                    //2a: Gather the Model points from left to right along the top edge
                        for (int i = this.End1SectionIndex; i <= this.End2SectionIndex; i++)
                        {
                            var section = sourceCollection[i];

                            // Update "Bounds" Values during this loop
                            this.YMin = Math.Min(this.YMin, section.YMin);
                            this.YMax = Math.Max(this.YMax, section.YMax);

                            this.HMin = Math.Min(this.HMin, section.End1AxisCoordinate);
                            this.HMax = Math.Max(this.HMax, section.End2AxisCoordinate);

                            // Append points
                            switch (sourceCollection.HAxis)
                            {
                                case ModelAxis.X:
                                    _pointsTop.Add(new ModelPoint(section.End1AxisCoordinate, section.End1UpperYCoordinate, planeCoordinate));
                                    _pointsTop.Add(new ModelPoint(section.End2AxisCoordinate, section.End2UpperYCoordinate, planeCoordinate));
                                    break;

                                case ModelAxis.Z:
                                    _pointsTop.Add(new ModelPoint(planeCoordinate, section.End1UpperYCoordinate, section.End1AxisCoordinate));
                                    _pointsTop.Add(new ModelPoint(planeCoordinate, section.End2UpperYCoordinate, section.End2AxisCoordinate));
                                    break;
                            }
                        }

                    // 2b: Gather Model points from right to left along the bottom edge
                        for (int i = this.End2SectionIndex; i >= this.End1SectionIndex; i--)
                        {
                            var section = sourceCollection[i];
                            switch (sourceCollection.HAxis)
                            {
                                case ModelAxis.X:
                                    _pointsBottom.Add(new ModelPoint(section.End2AxisCoordinate, section.End2LowerYCoordinate, planeCoordinate));
                                    _pointsBottom.Add(new ModelPoint(section.End1AxisCoordinate, section.End1LowerYCoordinate, planeCoordinate));
                                    break;

                                case ModelAxis.Z:
                                    _pointsBottom.Add(new ModelPoint(planeCoordinate, section.End2LowerYCoordinate, section.End2AxisCoordinate));
                                    _pointsBottom.Add(new ModelPoint(planeCoordinate, section.End1LowerYCoordinate, section.End1AxisCoordinate));
                                    break;
                            }
                        }
            }

            #endregion // Private Methods


            #region Static Helper Methods


            public static List<WallSectionsModelPlaneInfo> GetModelPlanesInfo(WallSectionCollection source, double planeOffset = 2.0)
            {
                // STEP 1: Initialise result
                    var result = new List<WallSectionsModelPlaneInfo>();

                // STEP 2: Group Wall Sections into WallSectionsModelPlaneInfo objects based on the location 
                //         of the various 'breaks' (designed to create separate model planes)
                    var bounds = new WallSectionsModelPlaneInfo(source, planeOffset) { End1SectionIndex = 0 }; //Start off with a new bounds
                    for (int i = 0; i < source.Count(); i++)
                    {
                        if (source[i].End2Break)
                        {
                            //Finish off the current one
                            bounds.End2SectionIndex = i;
                            result.Add(bounds);

                            //Start off a new one
                            bounds = new WallSectionsModelPlaneInfo(source, planeOffset) { End1SectionIndex = i + 1 }; //Start off with a new bounds
                        }
                    }

                    //Finish off the current/last one
                    bounds.End2SectionIndex = source.Count - 1;
                    result.Add(bounds);

                // RETURN: A collection of WallSectionsModelPlaneInfo objects
                return result;
            }


            #endregion

        }


        #endregion
    }
}
