using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ForeSite.Designer.ViewModel;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel
{
    public class WallSectionLineCollection : IEnumerable<WallSectionLine>
    {
        // TODO: Create a key of type RangeKey (double/double) and implement an iEqualityComparer that will consider two intersecting ranges as equal. That will provide better validation for this collection
        private SortedList<double, WallSectionLine> _items;

        private ModelAxis _axis;
        private ModelAxisDirection _wallFaceDirection;

        private const double C_TOLERANCE = 0.125;

        #region Constructors

        public WallSectionLineCollection(ModelAxis axis, double planeCoordinate, ModelAxisDirection wallFaceDirection)
        {
            this._items = new SortedList<double, WallSectionLine>();

            this.Axis = axis;
            this.WallFaceDirection = wallFaceDirection;
            this.PlaneCoordinate = planeCoordinate;
        }

        #endregion // Constructors


        /// <summary>
        /// Gets or sets the "front" face direction of the wall section lines. This 
        /// can be used when comparing wall section line collections, and when 
        /// generating wall sections.
        /// </summary>
        public ModelAxisDirection WallFaceDirection
        {
            get { return _wallFaceDirection; }
            set
            {
                var valueAxis = value.GetAxis();
                if (valueAxis != ModelAxis.X && valueAxis != ModelAxis.Z)
                    throw new ArgumentOutOfRangeException("value", "Wall Face Direction must be Front, Rear, Left or Right only");

                if (valueAxis == this.Axis)
                    throw new ArgumentOutOfRangeException("value", "Wall Face Direction must be perpendicular to wall axis");

                _wallFaceDirection = value;
            }
        }


        /// <summary>
        /// Gets or Sets an axis that the wall runs "along". For a side wall this is 
        /// the X axis. For an end wall this is the Z axis.
        /// </summary>
        public ModelAxis Axis
        {
            get { return _axis; }
            private set
            {
                if (value != ModelAxis.X && value != ModelAxis.Z)
                    throw new ArgumentOutOfRangeException("Axis must be X or Z only.");

                _axis = value;
            }
        }

        /// <summary>
        /// Gets or sets the coordinate (perpendicular to the wall's axis) of 
        /// the Wall Sections
        /// </summary>
        public double PlaneCoordinate { get; set; }


        public void Add(WallSectionLine line)
        {
            if (this._items.ContainsKey(line.End1.H))
            {
                // throw new ArgumentException("Line at the specified coordinate already in collection", "line");
                Debug.Print("WallSectionLineCollection.Add: WARNING: Line at the specified coordinate already in collection");
                // TODO: Subtract existing item from line and try adding result
                return;
            }

            // Ensure that the new item does not overlap any existing items
            foreach (WallSectionLine item in this._items.Values)
            {
                if (line.IsOverlappedHWith(item))
                {
                    Debug.Print("WallSectionLineCollection.Add: WARNING: Invalid (overlapping) line specified");
                    // TODO: Subtract item from line and try adding result
                    return;
                }
            }

            this._items.Add(line.End1.H, line);
        }

        public WallSectionLine this[int index]
        {
            get { return _items[_items.Keys[index]]; }
        }

        public int Count
        {
            get { return _items.Count; }
        }

        /// <summary>
        /// Gets the minimum coordinate along the (H)orizontal Axis. (The "lower bound")
        /// </summary>
        public double HMin
        {
            get
            {
                return this._items.Count == 0 ?
                    double.NaN :
                    this._items[this._items.Keys[0]].End1.H;
            }
        }

        /// <summary>
        /// Gets the maximum coordinate along the (H)orizontal Axis. (The "upper bound")
        /// </summary>
        public double HMax
        {
            get
            {
                return this._items.Count == 0 ?
                    double.NaN :
                    this._items[this._items.Keys[this._items.Count - 1]].End2.H;
            }
        }


        /// <summary>
        /// Returns a slice of the line collection, consisting of unbroken 
        /// lines between the two horizontal coordinates.
        /// </summary>
        /// <param name="hMin"></param>
        /// <param name="hMax"></param>
        /// <returns></returns>
        public WallSectionLine[] Slice(double hMin, double hMax)
        {
            if (hMax < hMin)
                throw new ArgumentOutOfRangeException("hMax");

            if (hMax < this.HMin || hMin > this.HMax)
                return new WallSectionLine[0];

            int hMinLineIdx = GetItemIndexAt(hMin, ModelPoint.EqualityTolerance);
            int hMaxLineIdx = GetItemIndexAt(hMax, ModelPoint.EqualityTolerance, hMinLineIdx);

            if (hMinLineIdx < 0 && hMaxLineIdx < 0)
            {
                return new WallSectionLine[0];
            } 
            
            if (hMinLineIdx < 0)
            {
                hMinLineIdx = 0;
            } 
            else if (hMaxLineIdx < 0)
            {
                hMaxLineIdx = this.Count - 1;
            }


            WallSectionLine[] result = new WallSectionLine[hMaxLineIdx - hMinLineIdx + 1];
            int idxOut = 0;

            for (int idxIn = hMinLineIdx; idxIn <= hMaxLineIdx; idxIn++)
            {
                var line = this[idxIn];

                double h1 = line.End1.H;
                double y1 = line.End1.Y;
                if (hMin.IsGTE(line.End1.H, ModelPoint.EqualityTolerance))
                {
                    h1 = hMin;
                    y1 = line.GetYAt(hMin);
                }

                double h2 = line.End2.H;
                double y2 = line.End2.Y;
                if (hMax.IsLTE(line.End2.H, ModelPoint.EqualityTolerance))
                {
                    h2 = hMax;
                    y2 = line.GetYAt(hMax);
                }

                if (Math.Abs(h1 - h2) > ModelPoint.EqualityTolerance)
                {
                    // Do not add items to the result if there is no change in horizontal component
                    result[idxOut] = new WallSectionLine(h1, y1, h2, y2, line.Component);
                    idxOut++;
                }
            }

            // If we have returned fewer than expected items, then prune the result
                if (idxOut < result.Length)
                {
                    Array.Resize(ref result, idxOut);
                }

            return result;
        }



        public WallSectionLine? GetItemAt(double hCoordinate, double tolerance = C_TOLERANCE, int startIndex = 0)
        {
            int idx = GetItemIndexAt(hCoordinate, tolerance, startIndex);
            return (idx > -1) ? new WallSectionLine?(this[idx]) : null;
        }

        public int GetItemIndexAt(double hCoordinate, double tolerance = C_TOLERANCE, int startIndex = 0)
        {
            // TODO: Could optimise this by using a "shell sort" style of algorythm that "homed in" on the correct section from top and bottom of collection
            if (startIndex < 0)
                startIndex = 0;

            for (int idx = startIndex; idx < this._items.Count; idx++)
            {
                WallSectionLine item = this[idx];

                if (hCoordinate <= (item.End1.H - (tolerance / 2)))
                {
                    // Items are sorted by ascending "left" coordinate. If the current item is to the "right" 
                    // of the axis coordinate then there are no remaining candidates
                    break;
                }

                if ((item.End2.H + (tolerance / 2)) >= hCoordinate)
                {
                    // Axis coordinate is between upper and lower bound of section. This section line is "at" 
                    // the specified axis coordinate
                    return idx;
                }
            }

            // We will only get here if the axis coordinate is "outside" the range of the collection. No matches found.
            return -1;
        }

        public double GetYAt(double hCoordinate, double baseYCoordinate = double.NaN, double tolerance = C_TOLERANCE, int startIndex = 0)
        {
            // STEP 1: Determine Wall Section at specified coordinate
            int idx = this.GetItemIndexAt(hCoordinate, tolerance, startIndex);

            // STEP 2: Return wall section line height - or return base coordinate if specified H coordinate does not fall within a line
            return (idx > -1) ? this[idx].GetYAt(hCoordinate, baseYCoordinate, tolerance) : baseYCoordinate;

        }

        public bool IsMergableWith(WallSectionLineCollection collection)
        {
            if (this.Axis != collection.Axis)
                return false;

            if (this.PlaneCoordinate != collection.PlaneCoordinate)
                return false;

            if (this.WallFaceDirection != collection.WallFaceDirection)
                return false;

            return true;
        }


        /// <summary>
        /// Moves all of the points in the collection up, or down by the specified amount, with (optional) limits 
        /// on the minimum and maximum values possible.
        /// </summary>
        /// <param name="yOffset"></param>
        /// <param name="yMin"></param>
        /// <param name="yMax"></param>
        public void MoveYCoordinatesBy(double yOffset, double yMin = double.MinValue, double yMax = double.MaxValue)
        {
            for (int i = 0; i < this._items.Count; i++)
            {
                var item = this[i];

                this._items[this._items.Keys[i]] = new WallSectionLine(
                    item.End1.MoveBy(yOffset, 0, yMin, yMax),
                    item.End2.MoveBy(yOffset, 0, yMin, yMax),
                    item.Component
                );
            }
        }



        private class MergeSource
        {
            internal MergeSource(WallSectionLineCollection collection)
            {
                this.Collection = collection;
                this.CurrentLineIndex = -1;
                this.CurrentLinePointIndex = 0;
            }

            public WallSectionLineCollection Collection { get; private set; }

            public int CurrentLineIndex { get; set; }
            public int CurrentLinePointIndex { get; set; }

            public WallSectionLine CurrentLine
            {
                get { return this.Collection[this.CurrentLineIndex]; }
            }

            public WallSectionPoint CurrentPoint
            {
                get { return this.Collection[this.CurrentLineIndex].GetEnd(this.CurrentLinePointIndex); }
            }
        }

        /// <summary>
        /// Merges any number of WallSectionLineCollections, resulting in a single collection
        /// </summary>
        /// <param name="sourceCollections"></param>
        /// <param name="mergeDirection">Specifies whether the higher, or lower Y coordinates will be used when 
        /// merging. Only Top or Bottom are valid values. A valud of top means the "highest" points will be 
        /// used, whereas bottom means the lowest points will be used</param>
        /// <param name="baseYCoordinate">Specifies the Y coordinate to be used in any "gaps" in the line collections</param>
        /// <returns></returns>
        public static WallSectionLineCollection Merge(IEnumerable<WallSectionLineCollection> sourceCollections, ModelAxisDirection mergeDirection, double baseYCoordinate, double tolerance = C_TOLERANCE)
        {
            // STEP 1: Validate arguments
            if (mergeDirection != ModelAxisDirection.Top && mergeDirection != ModelAxisDirection.Bottom)
                throw new ArgumentOutOfRangeException("mergeDirection", "Merge Direction must be top or Bottom");

            var sources = new List<MergeSource>();

            foreach (WallSectionLineCollection sourceItem in sourceCollections)
            {
                // Skip null or empty items
                if ((sourceItem == null) || (sourceItem.Count <= 0)) continue;

                // After first item, check that subsequent items are mergable
                if ((sources.Count > 1) && !sources[0].Collection.IsMergableWith(sourceItem))
                {
                    //throw new ArgumentException("All collections specified as sources must be on the same axis, be on the same plane and have the same wall face direction");
                    // IGNORE errors (simply do not attempt to merge non-compatible items)
                    continue;
                }

                // Add the item once validated
                sources.Add(new MergeSource(sourceItem));
            }

            if (sources.Count == 1)
                return sources[0].Collection.MemberwiseClone() as WallSectionLineCollection;

            if (sources.Count == 0)
                return null;

            // STEP 2: Initialise working variables
            var result = new WallSectionLineCollection(sources[0].Collection.Axis, sources[0].Collection.PlaneCoordinate, sources[0].Collection.WallFaceDirection);

            int currentSourceIdx = -1;
            var h = double.MinValue;
            var end = new WallSectionPoint[2];
            int endIdx = -1;
            
            double hMax = double.MinValue;
            foreach (MergeSource source in sources)
            {
                hMax = Math.Max(source.Collection.HMax, hMax);
            }


            // STEP 3: Iterate over all lines in all collections
            do
            {
                WallSectionLine? currentLine = null;

                // Get next line "right" from current point and at highest / lowest point
                if (currentSourceIdx == -1)
                {
                    var currentSourceLineIdx = -1;
                    currentLine = GetNextLineRightFrom(h, sources, out currentSourceIdx, out currentSourceLineIdx, mergeDirection, tolerance);

                    //if (currentLine != null)
                    //    sources[currentSourceIdx].CurrentLineIndex = currentSourceLineIdx;
                } 
                else
                {
                    currentLine = sources[currentSourceIdx].CurrentLine;
                }

                // Even after searching for a new line, one could not be found. We have run out of lines!
                if (currentSourceIdx == -1)
                    break;

                // Update source indexes to match current H position
                    // TODO: Do this for performance increase

                // Establish first point
                    var end0h = (h < currentLine.Value.End1.H + (tolerance/2)) ? currentLine.Value.End1.H : h;

                    end[0] = currentLine.Value.IsAtEnd1(end0h, tolerance)
                                 ? currentLine.Value.End1           // From current line start
                                 : new WallSectionPoint(end0h, currentLine.Value.GetYAt(end0h, baseYCoordinate, tolerance), false);     // From some point along the current line (current line has taken over due to intersection with previous line)


                // Establish second point
                    int handoverSourceIdx;
                    int handoverLineIdx;
                    double handoverH;
                    WallSectionLine? handoverLine = GetHandoverLine(sources, currentSourceIdx,
                                                                    sources[currentSourceIdx].CurrentLineIndex,
                                                                    out handoverSourceIdx, out handoverLineIdx,
                                                                    out handoverH, mergeDirection);


                    if (handoverLine != null)
                    {
                        end[1] = new WallSectionPoint(handoverH, currentLine.Value.GetYAt(handoverH), false);

                        // Pre-select line for next iteration
                        currentSourceIdx = handoverSourceIdx;
                        sources[currentSourceIdx].CurrentLineIndex = handoverLineIdx;

                    } else
                    {
                        end[1] = currentLine.Value.End2;
                        currentSourceIdx = -1;      // Look for start of new line
                    }

                    
                // Add new Line to result, provided the distance between the two ends is 
                // more than a minimum distance
                if (end[1].H > end[0].H + (tolerance/2))
                {
                    result.Add(new WallSectionLine(end[0], end[1], currentLine.Value.Component));

                    // Move horizontal position "cursor" for next iteration
                    h = end[1].H;
                }
                else
                {
                    // Prevent infinite loop by incrementing H
                    h += (tolerance * 2);
                }
                

            } while (h < hMax);

            // RETURN: Merged collection
            return result;
        }


        private static WallSectionLine? GetHandoverLine(IList<MergeSource> sources, int currentSourceIndex, int currentLineIndex, out int resultSourceIndex, out int resultLineIndex, out double resultHandoverH, ModelAxisDirection pickDirection, double tolerance = C_TOLERANCE)
        {
            if (pickDirection != ModelAxisDirection.Top && pickDirection != ModelAxisDirection.Bottom)
                throw new ArgumentOutOfRangeException("pickDirection", "Only Top and Bottom are acceptable values");

            resultSourceIndex = -1;
            resultLineIndex = -1;
            resultHandoverH = double.MaxValue;

            WallSectionLine currentLine = sources[currentSourceIndex].Collection[currentLineIndex];

            WallSectionLine? result = null;

            for (int sourceIdx = 0; sourceIdx < sources.Count; sourceIdx++)
            {
                // Skip lines in current source collection
                    if (sourceIdx == currentSourceIndex) continue;

                // Test lines in collection against current line
                    // for (int lineIdx = sources[sourceIdx].CurrentLineIndex + 1; lineIdx < sources[sourceIdx].Collection.Count ; lineIdx++)
                    for (int lineIdx = sources[sourceIdx].CurrentLineIndex; lineIdx < sources[sourceIdx].Collection.Count; lineIdx++)
                    {
                        WallSectionLine line = sources[sourceIdx].Collection[lineIdx];

                        // Abort once we are working with lines past the second end of the target (current source) line
                        if (line.End1.H >= (currentLine.End2.H - (tolerance / 2)))
                            break;

                        // Init values for iteration
                        bool pickLine = false;
                        double handoverH = double.NaN;


                        if (currentLine.IsOverlappedHWith(line, tolerance))
                        {
                            // TEST 1: Does line start higher/lower than current line?
                            double currentLineY = currentLine.GetYAt(line.End1.H);
                            pickLine = (pickDirection == ModelAxisDirection.Top)
                                           ? line.End1.Y > currentLineY + (tolerance / 2)
                                           : line.End1.Y < currentLineY - (tolerance / 2);

                            if (pickLine)
                                handoverH = line.End1.H;


                            // TEST 2: If line does not start higher / lower than current line, does it intersect?
                            if (!pickLine)
                            {
                                WallSectionPoint ptIntersect = currentLine.GetIntersectionPoint(line);
                                pickLine = (!double.IsNaN(ptIntersect.H));

                                if (pickLine)
                                    handoverH = ptIntersect.H;
                            }

                            // TEST 3: If line does not start higher / lower than current line and does not 
                            //         intersect, is it parallel to the line and forming an extension?
                            if (!pickLine)
                            {
                                pickLine = (currentLine.IsInlineWith(line, tolerance) && (line.End2.H > currentLine.End2.H + (tolerance / 2)));

                                if (pickLine)
                                    handoverH = line.End1.H;
                            }
                        }

                        if (pickLine && handoverH < resultHandoverH)
                        {
                            resultSourceIndex = sourceIdx;
                            resultLineIndex = lineIdx;
                            resultHandoverH = handoverH;
                        }

                    }
            }

            if (resultSourceIndex > -1)
            {
                result = sources[resultSourceIndex].Collection[resultLineIndex];
            }

            return result;
        }


        internal static double GetMergedYAt(double hCoordinate, IList<WallSectionLineCollection> sources, int[] sourceItemIndexesAtH, double baseYCoordinate, ModelAxisDirection mergeDirection, out int sourceIndex, out int sourceItemIndex)
        {
            // STEP 1: Validate Arguments
            if (mergeDirection != ModelAxisDirection.Top && mergeDirection != ModelAxisDirection.Bottom)
                throw new ArgumentOutOfRangeException("mergeDirection", "Merge Direction must be Top or Bottom");

            // STEP 2: Get heights from each source
            double y = baseYCoordinate;
            sourceIndex = -1;
            sourceItemIndex = -1;

            for (int i = 0; i < sources.Count; i++)
            {
                // Get Y coordinate from source collection, or use base coordinate if specified position is not 
                // within a line in the collection
                double sourceY = sourceItemIndexesAtH[i] > -1 ? sources[i][sourceItemIndexesAtH[i]].GetYAt(hCoordinate) : baseYCoordinate;

                // Select this source if it is the highest/lowest height so far
                if ((mergeDirection == ModelAxisDirection.Top) ? (sourceY >= y) : (sourceY <= y))
                {
                    sourceIndex = i;
                    sourceItemIndex = sourceItemIndexesAtH[i];
                    y = sourceY;
                }
            }

            // RETURN: The highest, or lowest Y coordinate found in the source collections
            return y;
        }

        //private double _getNextHCoordinate(WallSectionLineCollection[] sources, int[] sourceIndexes, double h, out int resultSourceIndex, out int resultSourceItemIndex)
        //{
        //    throw new NotImplementedException();
        //}

        /// <summary>
        /// Gets the next line extending right of the specified H coordinate. This can be 
        /// either a line with a starting point (Left End/End1) at, or to the right of a 
        /// particular coordinate - or a line that starts left of the specified H 
        /// coordinate, but continuing right from the specified point.
        /// </summary>
        /// <param name="h"></param>
        /// <param name="startLineIndex">The line index from which to start the search. Only lines with indexes *higher* than the start index will be returned (the line at the starting index is not elligable as a result)</param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        internal int GetNextLineIndexRightFrom(double h, int startLineIndex = 0, double tolerance = C_TOLERANCE)
        {
            if (startLineIndex < 0) startLineIndex = 0;
            for (int i = startLineIndex; i < this._items.Count; i++)
            {
                if (
                    (this._items.Keys[i] > h - (C_TOLERANCE / 2) ||
                    (this._items.Values[i].End2.H > h + (C_TOLERANCE / 2)))
                    )
                {
                    return i;
                }
            }

            return -1;
        }


        /// <summary>
        /// Chooses the closest line right from the specified Horizontal coordinate, from all of the source collections. Additionally, 
        /// if lines from multiple collections are equally close (have the same End1 H coordinate) then the highest, or lowest, one 
        /// can be automatically chosen.
        /// </summary>
        /// <param name="h"></param>
        /// <param name="sources"></param>
        /// <param name="resultSourceIndex"></param>
        /// <param name="resultLineIndex"></param>
        /// <param name="pickDirection"></param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        private static WallSectionLine? GetNextLineRightFrom(double h, IList<MergeSource> sources, out int resultSourceIndex, out int resultLineIndex, ModelAxisDirection pickDirection, double tolerance = C_TOLERANCE)
        {

            if (pickDirection != ModelAxisDirection.Top && pickDirection != ModelAxisDirection.Bottom && pickDirection != ModelAxisDirection.NONE)
                throw new ArgumentOutOfRangeException("pickDirection", "Only Top, Bottom or NONE are acceptable values");

            resultSourceIndex = -1;
            resultLineIndex = -1;

            double nextRight = double.MaxValue;
            WallSectionLine? result = null;

            for (int i = 0; i < sources.Count; i++)
            {
                int lineIndex = sources[i].Collection.GetNextLineIndexRightFrom(h, sources[i].CurrentLineIndex);
                sources[i].CurrentLineIndex = lineIndex > -1 ? lineIndex : sources[i].Collection.Count;
                if (lineIndex <= -1) continue;

                double lineLeft = sources[i].Collection[lineIndex].End1.H;

                bool pickLine = (lineLeft < (nextRight - (tolerance / 2)));

                if (
                    !pickLine && 
                    (pickDirection != ModelAxisDirection.NONE) && 
                    Math.Abs(lineLeft - nextRight) < tolerance
                    )
                {
                    // This line left point is equal to the line found in another of the source collections. We 
                    // should choose the line that is highest / lowest as specified

                    double resultLineEnd1Y = sources[resultSourceIndex].Collection[resultLineIndex].End1.Y;
                    double lineEndY = sources[i].Collection[lineIndex].End1.Y;

                    pickLine = (pickDirection == ModelAxisDirection.Top)
                                   ? lineEndY > resultLineEnd1Y
                                   : lineEndY < resultLineEnd1Y;
                }

                if (pickLine)
                {
                    nextRight = lineLeft;

                    resultSourceIndex = i;
                    resultLineIndex = lineIndex;

                    result = sources[resultSourceIndex].Collection[resultLineIndex];
                }
            }

            return result;
        }

        internal WallSectionPoint GetNextPointRightFrom(double axisCoordinate, int wallSectionLineIndex, out int resultWallSectionIndex, double tolerance = C_TOLERANCE)
        {
            WallSectionLine? line = (wallSectionLineIndex > -1) ? new WallSectionLine?(this[wallSectionLineIndex]) : null;

            if (line == null)
            {
                // Current point not inside a line - look for left edge of next line
                if (axisCoordinate < this.HMax)
                {
                    int idx = -1;
                    foreach (var item in this._items)
                    {
                        idx++;
                        if (item.Key > axisCoordinate)
                        {
                            resultWallSectionIndex = idx;   // Save a search using IndexOfKey
                            return item.Value.End1;
                        }
                    }

                    // Check last line and return its right end if appropriate
                    if ((idx > -1) && this[idx].ContainsHCoordinate(axisCoordinate, tolerance))
                    {
                        resultWallSectionIndex = idx;
                        return this[idx].End2;
                    }
                }

                // There are no more lines to the right of the specified point
                resultWallSectionIndex = -1;
                return new WallSectionPoint(double.PositiveInfinity, double.NaN, false);
            }

            // We have been provided with a line index / reference
            // Check to see whether the specified point is within the line
            if (axisCoordinate < (line.Value.End1.H - (tolerance / 2.0)))
                throw new ArgumentOutOfRangeException("axisCoordinate", "Axis coordinate must past start of specified line");

            if (
                axisCoordinate > line.Value.End2.H      // Point is past right end of specified line
                || 
                line.Value.IsAtEnd2(axisCoordinate, tolerance)) // Point is *at* end of specified line
            {
                // Get next line
                resultWallSectionIndex = (wallSectionLineIndex < (this.Count - 1)) ? wallSectionLineIndex + 1 : -1;
                return (resultWallSectionIndex > -1)
                           ? this[resultWallSectionIndex].End1
                           : new WallSectionPoint(double.PositiveInfinity, double.NaN, false);
            }

            // RETURN: Right of current wall section line
            resultWallSectionIndex = wallSectionLineIndex;
            return line.Value.End2;
        }



        #region IEnumerable Interface

        public IEnumerator<WallSectionLine> GetEnumerator()
        {
            return _items.Values.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return this.GetEnumerator();
        }

        #endregion
    }
}
