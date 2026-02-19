using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.Designer.BuildingModel.CMFSchema;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;

using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;
using Resolv.Extensions.System.NumberSystems;

namespace ForeSite.Designer.BuildingModel
{

    #region Supporting Types

    public enum WallFlashingType
    {
        UNKNOWN = 0,
        
        /// <summary>
        /// Wall Opening Flashing (Endcap)
        /// </summary>
        WO = 1,

        /// <summary>
        /// Inside Corner Flashing (actually a "no flashing")
        /// </summary>
        InsideCorner = 20,

        /// <summary>
        /// Corner Flashing (Outside Corner)
        /// </summary>
        CO = 30,

        /// <summary>
        /// End Roll-a-Door Flashing (Endcap or Outside Corner)
        /// </summary>
        ER = 40,

        /// <summary>
        /// Null flashing (used to represent a deliberate absence of flashing)
        /// </summary>
        NoFlashing = 100,
    };

    public enum WallFlashingOrientation
    {
        LeftHand = 1,
        RightHand = 2
    }




    public class WallFlashingInfo
    {
        #region Static Helper Methods

        public static WallCorner GetWallCorner(WallFlashingInfo wallFlashingInfo)
        {
            if (wallFlashingInfo == null)
                return null;

            return wallFlashingInfo.WallCorner;
        }

        #endregion


        private double _topHeight;
        private double _bottomHeight;
        private ModelPoint _origin;
        private WallFlashingType _type;


        public WallFlashingInfo(WallCorner wallCorner, Wall wall, ModelAxisDirection flashingDirection, WallFlashingType flashingType, WallFlashingOrientation orientation, MetalFinish finish, double bottomHeight, double topHeight, ModelPoint origin)
        {
            this.WallCorner = wallCorner;
            this.Wall = wall;
            this.Direction = flashingDirection;

            this.Type = flashingType;
            this.Orientation = orientation;
            this.Finish = finish;

            this.TopHeight = topHeight;
            this.BottomHeight = bottomHeight;

            this.Origin = origin;
        }


        private void RefreshFlashingPart()
        {
            SheetMetal wallSheeting = this.Wall.SheetingProfile;
            if (wallSheeting == null)
            {
                this.Part = null;
                return;
            }

            switch (this.Type)
            {
                case WallFlashingType.CO:
                    this.Part = wallSheeting.CornerFlashingPart;
                    return;

                case WallFlashingType.WO:
                    this.Part = wallSheeting.WallOpeningFlashingPart;
                    return ;

                case WallFlashingType.ER:
                    IWallSupport support = WallCorner.GetSupport(GetWallCorner(this));

                    this.Part = (support != null) 
                        ? wallSheeting.GetEndRadFlashingPart(support.WallSupportProfile as CSectionSteel) 
                        : null;
                    
                    return;

                default:
                    this.Part = null;
                    return;
            }
        }


        public WallCorner WallCorner { get; private set; }

        public Wall Wall { get; private set; }

        public ModelAxisDirection Direction { get; private set; }

        public WallFlashingType Type
        {
            get { return _type; }
            private set
            {
                this._type = value;
                this.RefreshFlashingPart();
            }
        }

        public Flashing Part { get; private set; }
        public WallFlashingOrientation Orientation { get; private set; }

        /// <summary>
        /// Allows additional "overlap" or allowance material to be specified above the top 
        /// constructed height of the flashing
        /// </summary>
        public double TopAdditionalSupplied { get; set; }

        public double TopHeight
        {
            get { return _topHeight; }
            private set
            {
                Coordinate.ValidateCoordinate(value, "TopHeight");
                _topHeight = value;
            }
        }

        
        public double BottomHeight
        {
            get { return _bottomHeight; }
            private set
            {
                Coordinate.ValidateCoordinate(value, "BottomHeight");
                _bottomHeight = value;
            }
        }

        /// <summary>
        /// Allows additional "overlap" or allowance material to be specified below the bottom 
        /// constructed height of the flashing
        /// </summary>
        public double BottomAdditionalSupplied { get; set; }


        /// <summary>
        /// Specifies the metal finish to be used for this flashing
        /// </summary>
        public MetalFinish Finish { get; private set; }

        
        public ModelPoint Origin
        {
            get { return _origin; }
            set
            {
                if (!value.IsValid)
                    throw new ArgumentException(String.Format("Invalid origin point {0} for Flashing", value));

                _origin = value;
            }
        }

        //public double CapSideOffset { get; set; }

        public double Height
        {
            get { return this.TopHeight - this.BottomHeight; }
        }


        public double LengthConstructed
        {
            get { return Math.Abs(this.TopHeight - this.BottomHeight);}
        }

        public double LengthSupplied
        {
            get { return this.LengthConstructed + this.TopAdditionalSupplied + this.BottomAdditionalSupplied; }
        }

        public ModelPlane[] GetFlashingPlanes(Building building, Component component, DrawingLayer layer, Color flashingColor)
        {
            ModelPlane[] result = null;

            ModelPoint origin = new ModelPoint(this.Origin.X, this.BottomHeight, this.Origin.Z);

            Color color = MetalFinish.GetDisplayColor(this.Finish);

            switch (this.Type)
            {
                case WallFlashingType.CO:
                    {
                        double capSideBreadth = building.WallSheetingProfileRibDepth + building.WallThickness;

                        result = ModelShapes.BuildLFlashing(component, layer, origin, this.Height, this.Direction, this.Orientation, capSideBreadth, capSideBreadth, color);
                    }

                    break;

                case WallFlashingType.WO:
                    {
                        double sheetsideBreadth = building.EndCapSheetSideBreadth;
                        double capSideBreadth = building.WallSheetingProfileRibDepth + building.WallThickness;

                        result = ModelShapes.BuildLFlashing(component, layer, origin, this.Height, this.Direction, this.Orientation, capSideBreadth, sheetsideBreadth, color);
                    }
                    break;


                case WallFlashingType.ER:
                    {
                        if (this.Part != null)
                        {
                            result = ModelShapes.BuildERFlashing(component, layer, origin, this.Height, this.Direction, this.Orientation, this.Part.ProfileDepth, this.Part.ProfileBreadth, color);
                        }

                    }
                    break;
            }

            return result;
        }



        /// <summary>
        /// Returns the remainder of this flashing when the specified flashing is "subtracted"
        /// </summary>
        /// <param name="flashing"></param>
        /// <returns></returns>
        public WallFlashingInfo[] Subtract(WallFlashingInfo flashing)
        {
            if (!this.Overlaps(flashing))
                return new WallFlashingInfo[] { this };

            WallFlashingInfo topFlashing = (flashing.TopHeight < (this.TopHeight - (ModelPoint.Precision / 2)))
                                               ? new WallFlashingInfo(this.WallCorner, this.Wall, this.Direction, this.Type, this.Orientation, this.Finish, flashing.TopHeight, this.TopHeight, this.Origin)
                                               : null;

            WallFlashingInfo bottomFlashing = (flashing.BottomHeight > (this.BottomHeight + (ModelPoint.Precision / 2)))
                                               ? new WallFlashingInfo(this.WallCorner, this.Wall, this.Direction, this.Type, this.Orientation, this.Finish, this.BottomHeight, flashing.BottomHeight, this.Origin)
                                               : null;

            if (topFlashing != null && bottomFlashing != null)
                return new WallFlashingInfo[] { topFlashing, bottomFlashing };   // The flashing being subtracted has left two "fragments" above/below it

            if (topFlashing != null)
                return new WallFlashingInfo[] { topFlashing };                  // The flashing being subtracted has left a single smaller flashing

            if (bottomFlashing != null)
                return new WallFlashingInfo[] { bottomFlashing };               // The flashing being subtracted has left a single smaller flashing

            // Nothing is left (the flashing being subtracted totally encloses this flashing)
            return null;
        }



        public bool Overlaps(WallFlashingInfo flashing, double tolerance = ModelPoint.C_PRECISION)
        {
            if (flashing == null)
                return false;

            return (flashing.TopHeight > this.BottomHeight + ModelPoint.Precision) &&
                   (flashing.BottomHeight < this.TopHeight - ModelPoint.Precision);
        }


        /// <summary>
        /// Returns true if this flashing is a higher priority flashing than the specified flashing
        /// </summary>
        /// <param name="flashing"></param>
        /// <returns></returns>
        public bool Replaces(WallFlashingInfo flashing)
        {
            if (flashing == null) return true;
            
            return (int)this.Type > (int)flashing.Type;
        }


    }



    public class WallFlashingInfoCollection : IEnumerable<WallFlashingInfo>
    {
        private List<WallFlashingInfo> _items;
        private bool _isSorted = false;

        public WallFlashingInfoCollection()
        {
            this._items = new List<WallFlashingInfo>();
        }

        public void Clear()
        {
            this._items.Clear();
        }


        public void Subtract(WallFlashingInfo flashing)
        {
            int i = 0;
            while (i < _items.Count)
            {
                Subtract(flashing, i);
                i++;
            }
        }


        private bool Subtract(WallFlashingInfo flashing, int itemIndex)
        {
            WallFlashingInfo item = _items[itemIndex];
            if (!item.Overlaps(flashing))
                return false;

            // span overlaps the current item. Perform subtraction
            WallFlashingInfo[] subtractResult = item.Subtract(flashing);

            // If subtraction left no remainder then remove the item and 
            // continue from the current index (which will then contain 
            // the next item)
            if (subtractResult == null)
            {
                _items.RemoveAt(itemIndex);
                // Removal of an item does not affect sorted status

                return true;
            }

            // Subtraction left one or more remainder items. Add them to the collection 
            // and continue from the next item.
            for (int j = 0; j < subtractResult.Length; j++)
            {
                if (j == 0)
                    _items[itemIndex] = subtractResult[j];      // Replace source item with first result
                else
                    _items.Add(subtractResult[j]);      // Append subsequent results
            }

            this._isSorted = false;
            return true;
        }


        public void Add(WallFlashingInfo flashing)
        {
            // STEP 1: Ensure that the list is sorted ascending by bottom coordinate
                this._ensureSorted();

            // STEP 2: Check to see whether the new flashing overlaps any existing 
            //         item(s). If it does, then those items should be subtracted 
            //         from, replaced, or subtract from the flashing being added.
                int idx = 0;
                while (idx < this._items.Count)
                {
                    WallFlashingInfo item = this._items[idx];

                    // 2a) Check to see if flashing overlaps the current item
                        if (!flashing.Overlaps(item))
                        {
                            idx++;
                            continue;
                        }

                    // 2b) flashing overlaps an item of the same type. Merge!
                        if (flashing.Type == item.Type)
                        {
                            // Absorb item into working flashing (to be added to this 
                            // collection in the next step)
                            flashing = new WallFlashingInfo(
                                flashing.WallCorner,
                                flashing.Wall,
                                flashing.Direction,
                                flashing.Type, 
                                flashing.Orientation, 
                                flashing.Finish, 
                                Math.Min(flashing.BottomHeight, item.BottomHeight),
                                Math.Max(flashing.TopHeight, item.TopHeight),
                                flashing.Origin
                            );
                            // TODO: May need to consider origin equality here and perform a subtraction if origin of existing item and new flashing do not match


                            // remove previous item
                            _items.RemoveAt(idx);

                            // continue searching remaining items in case new "unioned" flashing 
                            // overlaps any additional items
                            continue;
                        }

                    // 2c) Flashing overlaps an item of lower priority
                        if (flashing.Replaces(item))
                        {
                            // Subtract the working flashing from the item - leaving either 
                            // one, two, or no remaining pieces

                            this.Subtract(flashing, idx);

                            continue;
                        }


                    // 2d) Existing item is a higher priority than flashing. Subtract the existing 
                    //     item from the (working) flashing to be added
                        WallFlashingInfo[] subtractResult = flashing.Subtract(item);

                        if (subtractResult == null || subtractResult.Length == 0)
                            return; // nothing further to do

                        // We have at least one fragment in the subtract result. That will be our new item to append
                            flashing = subtractResult[0];

                        // For any additional fragments found, recurse into this method and append them
                        for (int j = 1; j < subtractResult.Length; j++)
                        {
                            this.Add(subtractResult[j]);
                        }

                    // Move to the next item and continue
                    idx++;
                    continue;
                }

            // STEP 3: Append the remaining flashing
                if (flashing != null)
                {
                    _items.Add(flashing);

                    // Invalidate "sorted" state
                    this._isSorted = false;
                }
        }


        public WallFlashingInfo this[int i]
        {
            get
            {
                this._ensureSorted();
                return _items[i];
            }
        }


        public int Count
        {
            get { return this._items.Count; }
        }


        public IEnumerator<WallFlashingInfo> GetEnumerator()
        {
            this._ensureSorted();
            return _items.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }


        private void _ensureSorted()
        {
            if (!this._isSorted)
                this.Sort();
        }


        public void Sort()
        {
            this._items.Sort(
                delegate(WallFlashingInfo info, WallFlashingInfo flashingInfo)
                { return info.BottomHeight.CompareTo(flashingInfo.BottomHeight); }
            );

            this._isSorted = true;
        }
    }



    public sealed class WallIntersectionInfo
    {
        /// <summary>
        /// Delegate used to inject test into ContainsJunction method
        /// </summary>
        /// <param name="intersectingWall"></param>
        /// <param name="intersectingWallAngle"></param>
        /// <returns></returns>
        private delegate bool JunctionTest(Wall intersectingWall, int intersectingWallAngle);

        public WallIntersectionInfo(WallCorner wallCorner, Wall sourceWall, ModelAxisDirection sourceDirection)
        {
            this.WallCorner = wallCorner;
            this.SourceWall = sourceWall;
            this.SourceDirection = sourceDirection;

            Walls90 = new List<Wall>();
            Walls180 = new List<Wall>();
            Walls270 = new List<Wall>();
        }


        #region Public Properties

        public List<Wall> Walls90 { get; private set; }
        public List<Wall> Walls180 { get; private set; }
        public List<Wall> Walls270 { get; private set; }


        public WallCorner WallCorner { get; set; }

        /// <summary>
        /// Gets the wall whose intersecting walls are contained in the Walls90/180/270 collections.
        /// </summary>
        public Wall SourceWall { get; private set; }

        /// <summary>
        /// Gets the direction (front, rear, left or right) that the source wall enters the 
        /// intersection point (wall corner)
        /// </summary>
        public ModelAxisDirection SourceDirection { get; private set; }
            
        /// <summary>
        /// Returns TRUE if the source wall passes directly through the intersection point 
        /// (wall corner)
        /// </summary>
        public bool SourceWallIsPassThrough { get; set; }


        public double SourceWallCornerHCoordinate
        {
            get
            {
                return (this.SourceWall.Axis == ModelAxis.X)
                            ? this.WallCorner.GridlineX.Coordinate
                            : this.WallCorner.GridlineZ.Coordinate;
            }
        }
        

        public int Count
        {
            get { return this.Walls90.Count + this.Walls270.Count + this.Walls180.Count; }
        }

        #endregion


        #region Cached Tests
        private Dictionary<Guid, bool> _isPassThrough;
        private Dictionary<Guid, bool> _isNotOpposed;
        private Dictionary<Guid, ModelSpanCollection> _nonOpposedSpan;
        private ModelAxisDirection _outsideCornerWallFaceDirection;
        private int _outsideCornerWallAngle = -1;
        private int _tJunctionWallAngle = -1;
        private int _sourceWallFaceAngle = -1;


        /// <summary>
        /// Returns TRUE if the specified wall passes directly through the intersection. This test 
        /// can only be performed on walls at 90 and 270 degrees.
        /// </summary>
        /// <param name="intersectingWall"></param>
        /// <param name="intersectingWallAngle"></param>
        /// <returns></returns>
        public bool IsPassThrough(Wall intersectingWall, int intersectingWallAngle)
        {
            if (intersectingWallAngle != 90 && intersectingWallAngle != 270)
                throw new ArgumentOutOfRangeException("intersectingWallAngle", "Cannot determine pass through status of intersecting walls at 180 degrees as there is no complementary data at 0 degrees.");

            if (_isPassThrough == null)
                _isPassThrough = new Dictionary<Guid, bool>(this.Count);

            bool result;
            if (!_isPassThrough.TryGetValue(intersectingWall.Id, out result))
            {
                result = this.GetIntersectingWalls(AddClockwiseAngles(intersectingWallAngle, 180)).Contains(intersectingWall);
                _isPassThrough.Add(intersectingWall.Id, result);
            }

            return result;
        }


        /// <summary>
        /// Returns TRUE if the specified wall has no walls on the opposite side of the intersection that meet 
        /// with it, or form a continuation of it.
        /// </summary>
        /// <param name="intersectingWall"></param>
        /// <param name="intersectingWallAngle"></param>
        /// <returns></returns>
        public bool IsNotOpposed(Wall intersectingWall, int intersectingWallAngle)
        {
            if (intersectingWallAngle != 90 && intersectingWallAngle != 270)
                throw new ArgumentOutOfRangeException("intersectingWallAngle", "Cannot determine opposed status intersecting walls at 180 degrees as there is no complementary data at 0 degrees.");

            if (_isNotOpposed == null)
                _isNotOpposed = new Dictionary<Guid, bool>(this.Count);

            bool result;
            if (!_isNotOpposed.TryGetValue(intersectingWall.Id, out result))
            {
                // Get the non-opposed span. The NonOpposed span treats the wall as a rectangle, no matter what 
                // shape it is and returns a span from within the full height of the wall.
                ModelSpanCollection nonOpposedSpan = GetNonOpposedSpans(intersectingWall, intersectingWallAngle, WallBoundsType.FramingInline);

                // TEST 1: Ensure that the nonOpposedSpan is not null, and contains only one item. Null spans collection 
                //         indicates that wall is completely opposed, Multiple spans indicate there is a "gap" in the 
                //         non-opposed height of the wall
                result = ((nonOpposedSpan != null) && (nonOpposedSpan.Count == 1));

                // TEST 2: If the first test passed, check that the single non-opposed span covers 
                //         the full height of the wall
                if (result)
                {
                    ModelSpan span = nonOpposedSpan[0];
                    result = Coordinate.AreEqual(span.Max, intersectingWall.ActualTopHeight)
                        && Coordinate.AreEqual(span.Min, intersectingWall.BottomHeightCoordinate);                        
                }

                _isNotOpposed.Add(intersectingWall.Id, result);
            }

            return result;
        }

        public double IntersectionTolerance
        {
            get
            {
                if (this.SourceWall == null || this.SourceWall.Building == null)
                    throw new InvalidOperationException("Wall intersection info not properly initialised. Require a SourceWall which is joined to a valid building");

                if (this.WallCorner == null || this.WallCorner.Support == null)
                    throw new InvalidOperationException("Wall intersection info not properly initialised. Require a WallCorner reference which is joined to a valid support");

                IWallSupport support = this.WallCorner.Support;

                // RETURN: Tolerance that is the largest of the support dimensions, plus two girt "thicknesses", plus a small fudge factor
                return this.SourceWall.Building.GirtDepth * 2 + Math.Max(support.SupportXSize, support.SupportZSize) + 40.0;
            }
        }


        /// <summary>
        /// Returns the vertical span(s) where the specified wall has no walls on the opposite side 
        /// of the wall corner intersection.
        /// </summary>
        /// <param name="intersectingWall"></param>
        /// <param name="intersectingWallAngle"></param>
        /// <returns></returns>
        public ModelSpanCollection GetNonOpposedSpans(Wall intersectingWall, int intersectingWallAngle, WallBoundsType wallBoundsType, GeometryType geometryType = GeometryType.AsConstructed)
        {
            // STEP 1: Validate Arguments
                if (intersectingWallAngle != 90 && intersectingWallAngle != 270)
                    throw new ArgumentOutOfRangeException("intersectingWallAngle", "Cannot determine opposed status intersecting walls at 180 degrees as there is no complementary data at 0 degrees.");

            // STEP 2: Initialise cache (if necessary)
                if (_nonOpposedSpan == null)
                    _nonOpposedSpan = new Dictionary<Guid, ModelSpanCollection>(this.Count);

            // STEP 3: Fetch result from cache, or calculate fresh result
                double intersectionH = this.SourceWallCornerHCoordinate;

                ModelSpanCollection result;
                if (!_nonOpposedSpan.TryGetValue(intersectingWall.Id, out result))
                {
                    // calculate fresh result ...

                    if (IsPassThrough(intersectingWall, intersectingWallAngle))
                    {
                        // Save some time finding the same wall on the opposite side of the intersection
                        result = null;
                    }
                    else
                    {
                        // Initialise result to full vertical span of wall
                        result = new ModelSpanCollection(ModelAxis.Y, intersectingWall.ActualTopHeight, intersectingWall.BottomHeightCoordinate);

                        // Subtract any "overlapping" walls on the opposite side of the 
                        // intersection from the result
                        foreach (Wall wall in this.GetIntersectingWalls(AddClockwiseAngles(intersectingWallAngle, 180)))
                        {
                            ModelSpanCollection intersectionSpans;
                            double intersectionH2;

                            if (wall.TryGetIntersectionDetailsAt(
                                intersectionH,
                                intersectingWall,
                                wallBoundsType,
                                geometryType,
                                false,
                                out intersectionSpans,
                                out intersectionH2,
                                this.IntersectionTolerance))
                            {
                                result.Subtract(intersectionSpans);
                            }
                        }
                    }

                    _nonOpposedSpan.Add(intersectingWall.Id, result);
                }

            return result;
        }



            
        public ModelAxisDirection OutsideCornerWallFaceDirection
        {
            get
            {
                if (_outsideCornerWallFaceDirection == ModelAxisDirection.NONE)
                    _outsideCornerWallFaceDirection = this.SourceDirection.AtHorizontalAngle(180);

                return _outsideCornerWallFaceDirection;
            }
        }

            
        public int OutsideCornerWallAngle
        {
            get
            {
                if (_outsideCornerWallAngle == -1)
                    _outsideCornerWallAngle = this.GetAngleTo(this.SourceWall.WallFaceDirection.AtHorizontalAngle(180));

                return _outsideCornerWallAngle;
            }
        }

        public int TJunctionWallAngle
        {
            get { return this.SourceWallFaceAngle; }
        }

        public int SourceWallFaceAngle
        {
            get
            {
                if (_sourceWallFaceAngle == -1)
                    _sourceWallFaceAngle = this.GetAngleTo(this.SourceWall.WallFaceDirection);

                return _sourceWallFaceAngle;
            }
        }




        #endregion // Cached Tests



        #region Public Methods

        public List<Wall> GetIntersectingWalls(int angle)
        {
            switch (angle)
            {
                case 90:
                    return this.Walls90;
                case 180:
                    return this.Walls180;
                case 270:
                    return this.Walls270;
                default:
                    throw new ArgumentOutOfRangeException("angle", "Angle only accepts values 90, 180 and 270");
            }
        }

        public List<Wall> GetIntersectingWalls(ModelAxisDirection direction)
        {
            return GetIntersectingWalls(this.GetAngleTo(direction));
        }

        public int GetAngleTo(ModelAxisDirection direction)
        {
            return this.SourceDirection.GetHorizontalClockwiseAngleTo(direction);
        }


        #endregion



        /// <summary>
        /// Test each intersecting wall at the specified angle for whether it forms a 
        /// particular junction type and return TRUE if at least one of the specified junction type is found.
        /// </summary>
        /// <param name="junctionTest"></param>
        /// <param name="testAngle"></param>
        /// <param name="containsFlush"></param>
        /// <returns></returns>
        private bool _containsJunction(JunctionTest junctionTest, int testAngle, out bool containsFlush)
        {
            // STEP 1: Initialise result
                bool result = false;
                containsFlush = false;

            // STEP 2: Iterate over walls at test angle looking for specified junction type
                foreach (Wall wall in this.GetIntersectingWalls(testAngle))
                {
                    if (junctionTest(wall, testAngle))
                    {
                        result = true;

                        if (wall.WallAlignment == WallAlignment.Flush)
                            containsFlush = true;
                    }

                    if (result && containsFlush)
                        break;      // We have set all flags, no need to continue searching.
                }

            return result;
        }



        public bool ContainsTJunction(out bool containsFlush)
        {
            return this._containsJunction(this.IsTJunction, this.TJunctionWallAngle, out containsFlush);
        }

        /// <summary>
        /// Returns TRUE if the specified intersecting wall forms a "T Junction"
        /// with the source wall at any point along its height.
        /// 
        /// A T-Junction is a junction where two walls form an "inside corner" but 
        /// where wall face directions don't "coincide" (to form a true inside corner), 
        /// because the other wall's sheeting faces "outwards" away from the corner.
        /// </summary>
        /// <param name="intersectingWall"></param>
        /// <param name="intersectingWallAngle"></param>
        /// <returns></returns>
        public bool IsTJunction(Wall intersectingWall, int intersectingWallAngle)
        {
            /*
                *  ^^^^^^^^^^^^^^^^^^^^+  <-- Does not matter whether
                *  ---------------<----+      this wall continues out this side
                *                 < |+-+      of the intersection
                *                 < |  |
                *                 < |+-+
                *                 < |
                *  Reference      < |
                *  Wall --------> < |
                *
                *  "T-Junction"
                */

            // TEST 1: Check that the reference wall does not "pass through" the intersection
                if (this.SourceWallIsPassThrough)
                    return false;

            // TEST 2: Check that wall face direction of intersecting wall is the 
            //         correct direction to form an outside corner.
                return (intersectingWallAngle == this.TJunctionWallAngle) &&
                    (intersectingWall.WallFaceDirection == this.OutsideCornerWallFaceDirection);
        }




        /// <summary>
        /// Tests whether there is at least one outside corner formed with any of 
        /// the intersecting walls. Does not take into consideration 
        /// </summary>
        /// <param name="containsFlush">TRUE if one or more of the outside corners formed at the intersection is with a flush mounted wall</param>
        /// <returns></returns>
        public bool ContainsOutsideCorner(out bool containsFlush)
        {
            return this._containsJunction(this.IsOutsideCorner, this.OutsideCornerWallAngle, out containsFlush);
        }

        /// <summary>
        /// Returns TRUE if the specified intersecting wall forms an "outside corner" 
        /// with the source wall at any point along its height
        /// </summary>
        /// <param name="intersectingWall"></param>
        /// <param name="intersectingWallAngle"></param>
        /// <returns></returns>
        public bool IsOutsideCorner(Wall intersectingWall, int intersectingWallAngle)
        {
            // STEP 1: Perform core tests to ensure that source wall and intersecting wall 
            //         meet basic criteria for forming an outside corner
                ModelSpanCollection intersectingWallNonOpposedSpan;
                if (!_isOutsideCornerCandidate(intersectingWall, intersectingWallAngle, WallBoundsType.FramingInline, out intersectingWallNonOpposedSpan))
                    return false;

            // STEP 2: Perform test of non-opposed spans for both walls to see if there 
            //         is any overlap
                return (this.SourceWallNonOpposedFramingYSpans.Overlaps(intersectingWallNonOpposedSpan));
        }


        /// <summary>
        /// Gets a collection of ModelYSpans indicating all of the regions where an 
        /// outside corner is formed
        /// </summary>
        /// <param name="intersectingWall"></param>
        /// <param name="intersectingWallAngle"></param>
        /// <returns></returns>
        public ModelSpanCollection GetOutsideCornerSheetingYSpans(Wall intersectingWall, int intersectingWallAngle)
        {
            // STEP 1: Perform core tests to ensure that source wall and intersecting wall 
            //         meet basic criteria for forming an outside corner
                ModelSpanCollection intersectingWallNonOpposedSpan;
                if (!_isOutsideCornerCandidate(intersectingWall, intersectingWallAngle, WallBoundsType.Sheeting, out intersectingWallNonOpposedSpan))
                    return null;

            // STEP 2: Perform test of non-opposed spans for both walls to see if there 
            //         is any overlap
                ModelSpanCollection result = this.SourceWallNonOpposedSheetingYSpans.Copy();
                result.Intersect(intersectingWallNonOpposedSpan);

            // RETURN: Collection of vertical spans (ModelYSpans) showing all of the areas where an un-opposed 
            //         Outside Corner is formed.
            return result;
        }


        private bool _isOutsideCornerCandidate(Wall intersectingWall, int intersectingWallAngle, WallBoundsType wallBoundsType, out ModelSpanCollection intersectingWallNonOpposedYSpan)
        {
            intersectingWallNonOpposedYSpan = null;

            // TEST 1: Check that the reference wall does not "pass through" the intersection and that 
            //         it is not completely "opposed" by another wall
                if (this.SourceWallIsPassThrough)
                    return false;

                if (this.SourceWallNonOpposedFramingYSpans.Count == 0)
                    return false;

            // TEST 2: Check that wall face direction of intersecting wall is the 
            //         correct direction to form an outside corner.
                if (
                        (intersectingWallAngle != this.OutsideCornerWallAngle) ||
                        (intersectingWall.WallFaceDirection != this.OutsideCornerWallFaceDirection)
                    )
                    return false;

            // TEST 3: Test to see if any part of the intersecting wall's height is 
            //         "non opposed' (i.e. that there is not another wall joining with 
            //         it from the opposite direction, causing a "pass through" situation 
            //         - although in this case "pass through" also includes walls with 
            //         sheeting facing the opposite way)
                intersectingWallNonOpposedYSpan = this.GetNonOpposedSpans(intersectingWall, intersectingWallAngle, wallBoundsType);
                return intersectingWallNonOpposedYSpan != null && intersectingWallNonOpposedYSpan.Count != 0;
        }



        public ModelSpanCollection GetSourceWallNonOpposedYSpans(WallBoundsType wallBoundsType = WallBoundsType.FramingInline)
        {
            switch (wallBoundsType)
            {
                case WallBoundsType.Sheeting:
                    return this.SourceWallNonOpposedSheetingYSpans;
                case WallBoundsType.FramingInline:
                    return this.SourceWallNonOpposedFramingYSpans;
                default:
                    throw new ArgumentOutOfRangeException("wallBoundsType");
            }
        }


        private ModelSpanCollection _sourceWallNonOpposedSheetingYSpans;
        public ModelSpanCollection SourceWallNonOpposedSheetingYSpans
        {
            // TODO: Make sure this cached information is cleared if any of our Walls90|180|270 are modified
            get {
                return _sourceWallNonOpposedSheetingYSpans ??
                        (_sourceWallNonOpposedSheetingYSpans = _getSourceWallNonOpposedYSpans(WallBoundsType.Sheeting, GeometryType.AsConstructed));
            }
        }


        private ModelSpanCollection _sourceWallNonOpposedFramingYSpans;
        public ModelSpanCollection SourceWallNonOpposedFramingYSpans
        {
            // TODO: Make sure this cached information is cleared if any of our Walls90|180|270 are modified
            get {
                return _sourceWallNonOpposedFramingYSpans ??
                        (_sourceWallNonOpposedFramingYSpans = _getSourceWallNonOpposedYSpans(WallBoundsType.FramingInline, GeometryType.AsConstructed));
            }
        }

        private ModelSpanCollection _getSourceWallNonOpposedYSpans(WallBoundsType wallBoundsType, GeometryType geometryType)
        {
            double hTolerance = this.IntersectionTolerance;

            // Begin with ySpan from source wall
            ModelSpanCollection result = new ModelSpanCollection(
                this.SourceWall.GetYSpanAt(this.SourceWallCornerHCoordinate, wallBoundsType, geometryType, hTolerance)
                );

            // Subtract any overlapping spans from walls at 180
            foreach (Wall wall in this.Walls180)
            {
                result.Subtract(
                    wall.GetYSpanAt(this.SourceWallCornerHCoordinate, wallBoundsType, geometryType, hTolerance)
                );
            }

            // RETURN: Collection of YSpans representing the non-opposed height ranges in the source wall
            return result;
        }


        public bool ContainsInsideCorner()
        {
            bool containsFlush;
            return this._containsJunction(this.IsInsideCorner, this.SourceWallFaceAngle, out containsFlush); 
        }

        public bool ContainsInsideCorner(out bool containsFlush)
        {
            return this._containsJunction(this.IsInsideCorner, this.SourceWallFaceAngle, out containsFlush);
        }


        /// <summary>
        /// Returns TRUE if the specified intersecting wall forms an "inside corner" 
        /// with the source wall at any point along its height, in any quadrant
        /// </summary>
        /// <param name="intersectingWall"></param>
        /// <param name="intersectingWallAngle"></param>
        /// <returns></returns>
        public bool IsInsideCorner(Wall intersectingWall, int intersectingWallAngle)
        {
            /*
             *                < |     <------- Does not matter if reference
             *                < |+-+           wall passes through the intersection
             *                < |  |
             *                < |+-+
             *  -------------------------  <-- Does not matter whether
             *  vvvvvvvvvvvvvvvvvvvvvvvvv      this wall passes through
             *                < |              the intersection
             *                < |
             *                < | 
             *                < |
             * Reference      < |
             * Wall --------> < |
             * 
             * "Inside Corner"
             */

            // TEST 1: Check that wall face direction of intersecting wall is the 
            //         correct direction to form an inside corner.
                if ((intersectingWallAngle == this.SourceWallFaceAngle) &&
                    (intersectingWall.WallFaceDirection == this.SourceDirection))
                    return true;

            // TEST 2: Look for inside corner in other quadrants
                if ((this.SourceWallIsPassThrough) && (intersectingWall.WallFaceDirection == this.SourceDirection.AtHorizontalAngle(180)))
                    return true;

                if (this.IsPassThrough(intersectingWall, intersectingWallAngle) && (intersectingWall.WallFaceDirection == this.SourceDirection))
                    return true;

            // All tests failed. RETURN FALSE
            return false;
        }



        private static int AddClockwiseAngles(int angle1, int angle2)
        {
            return (angle1 + angle2) - (((angle1 + angle2) / 360) * 360);
        }

            
    }



    #endregion // Supporting Types



    

    public class WallCorner : DimensionedComponent, IAnchor
    {
        #region Static Helper Methods

        public static IWallSupport GetSupport(WallCorner wallCorner)
        {
            if (wallCorner == null)
                return null;

            return wallCorner.Support;
        }



        /// <summary>
        /// Attempts to locate any valid wall support (e.g. column / awning column / mullion) at the specified 
        /// gridline intersection.
        /// </summary>
        /// <param name="gridlineX"></param>
        /// <param name="gridlineZ"></param>
        /// <param name="raiseExceptions"></param>
        /// <returns></returns>
        public static IWallSupport FindWallCornerSupport(Gridline gridlineX, Gridline gridlineZ, bool raiseExceptions = true)
        {
            return FindWallCornerSupport(
                PortalFrame.FindPortalFrameUsingGridlineX(gridlineX, raiseExceptions),
                gridlineZ,
                raiseExceptions
            );
        }


        /// <summary>
        /// Attempts to locate any valid wall support (e.g. column / awning column / mullion) at the specified 
        /// portalframe and gridline intersection.
        /// </summary>
        /// <param name="portalFrame"></param>
        /// <param name="gridlineZ"></param>
        /// <param name="raiseExceptions"></param>
        /// <returns></returns>
        public static IWallSupport FindWallCornerSupport(PortalFrame portalFrame, Gridline gridlineZ, bool raiseExceptions = true)
        {
            // STEP 1: Attempt to locate a fixed support
                IWallSupport result = FindWallCornerSupportFixed(portalFrame, gridlineZ, raiseExceptions);
                if (result != null)
                    return result;

            // STEP 2: Attempt to locate a mullion at the specified intersection
                IMullionParent mullionParent = Mullion.FindMullionParent(portalFrame, gridlineZ, raiseExceptions);
                if (mullionParent != null)
                {
                    foreach (Mullion mullion in mullionParent.Mullions.GetValuesAs<Mullion>())
                    {
                        if (mullion.SupportOriginZGridline == gridlineZ)
                            return mullion;
                    }
                }
                    
            // RETURN: NOT FOUND
            return null;
        }


        /// <summary>
        /// Attempts to locate a fixed wall support (e.g. column / awning column) at the specified 
        /// portalframe and gridline intersection.
        /// </summary>
        /// <param name="portalFrame"></param>
        /// <param name="gridlineZ"></param>
        /// <param name="raiseExceptions"></param>
        /// <returns>An IWallSupport if a valid wall support was found (i.e. not a raking beam), or NULL if no valid support was found</returns>
        public static IWallSupport FindWallCornerSupportFixed(PortalFrame portalFrame, Gridline gridlineZ, bool raiseExceptions = true)
        {
            // Validate arguments
            if (portalFrame == null)
            {
                throw new ArgumentNullException("portalFrame");
            }

            Building building = portalFrame.Building;
            if (building == null)
            {
                throw new ArgumentException("PortalFrame instance passed to WallCorner.FindWallCornerSupportFixed is not correctly initialised with a building reference");
            }

            // STEP 1: Test Rear Portal Frame Column Position
                if (gridlineZ == building.GridlineRear)
                {
                    if (!(portalFrame.RearSupport is IWallSupport) && (raiseExceptions))
                    {
                        throw new Exception("A WallCorner can not be placed at this point because the PortalFrameSupport is not a column");
                    }

                   return portalFrame.RearSupport as IWallSupport;
                }
            
            // STEP 2: Test Front Portal Frame Column Position
                if (gridlineZ == building.GridlineFront)
                {
                    if (!(portalFrame.FrontSupport is IWallSupport) && (raiseExceptions))
                        throw new Exception("A WallCorner can not be placed at this point because the PortalFrameSupport is not a column");

                    return portalFrame.FrontSupport as IWallSupport;
                }


            // STEP 3: Test front and rear awning column positions
            {
                AwningSupport awningSupport = null;

                // 3a) Test rear awning column position
                AwningFrame rearAwningFrame = portalFrame.RearAwningFrame;
                if (rearAwningFrame != null && rearAwningFrame.EaveZGridline == gridlineZ)
                    awningSupport = rearAwningFrame.Support;

                // 3b) Test front awning column position
                if (awningSupport == null)
                {
                    AwningFrame frontAwningFrame = portalFrame.FrontAwningFrame;
                    if (frontAwningFrame != null && frontAwningFrame.EaveZGridline == gridlineZ)
                        awningSupport = frontAwningFrame.Support;
                }

                // RETURN: Candidate wall support
                if (awningSupport != null)
                {
                    if (!(awningSupport is IWallSupport) && (raiseExceptions))
                        throw new Exception("A WallCorner can not be placed at this point because the AwningFrameSupport is not a Column");

                    return awningSupport as IWallSupport;
                }
            }

            // RETURN: Not found!
            return null;
        }


        /// <summary>
        /// Attempts to locate a fixed wall support (e.g. column / awning column) at the specified 
        /// gridline intersection.
        /// </summary>
        /// <param name="gridlineX"></param>
        /// <param name="gridlineZ"></param>
        /// <param name="raiseExceptions"></param>
        /// <returns></returns>
        public static IWallSupport FindWallCornerSupportFixed(Gridline gridlineX, Gridline gridlineZ, bool raiseExceptions = true)
        {
            // STEP 1: Determine which portal frame the X gridline refers to
                // 1a) Attempt to get a portal frame reference
                PortalFrame portalFrame = PortalFrame.FindPortalFrameUsingGridlineX(gridlineX);

                // 1b) Check result portal frame and either: raise exception, or quietly 
                //     ABORT if one was not found.
                    if (portalFrame == null)
                    {
                        if (raiseExceptions)
                        {
                            throw new Exception("Can not find PortalFrame referenceing gridlineX");
                        }

                        return null;
                    }

            // STEP 2: Delegate to PortalFrame overload of this method
                return FindWallCornerSupportFixed(portalFrame, gridlineZ, raiseExceptions);        
        }


        /// <summary>
        /// Gets a list of all Wall Corners along the specified gridline - selecting only 
        /// user-relocatable or non user-relocatable corners as requested.
        /// </summary>
        /// <param name="gridline"></param>
        /// <param name="requireUserRelocatable"></param>
        /// <param name="requireNonUserRelocatable"></param>
        /// <returns></returns>
        public static IList<WallCorner> GetWallCorners(Gridline gridline, bool requireUserRelocatable = false, bool requireNonUserRelocatable = false)
        {
            if (requireUserRelocatable && requireNonUserRelocatable)
                throw new ArgumentException("WallCorner.GetWallCorners(): Cannot specify requireUserRelocatable and requireNonUserRelocatable at the same time", "requireNonUserRelocatable");

            List<WallCorner> result = new List<WallCorner>();
            Class wallCornerClass = gridline.Environment.Classes[WallCorner.EntityType.CMF_CLASSID];

            IList<EntityReferenceInfo> refs = gridline.References.GetReferencesByType(wallCornerClass);
            if (refs.Count == 0)
                return result;

            foreach (EntityReferenceInfo reference in refs)
            {
                WallCorner wallCorner = reference.SourceEntity as WallCorner;
                if (wallCorner == null)
                    continue;

                if (requireUserRelocatable && !wallCorner.IsUserRelocatable)
                    continue;

                if (requireNonUserRelocatable && wallCorner.IsUserRelocatable)
                    continue;

                result.Add(wallCorner);
            }

            return result;
        }


        /// <summary>
        /// Attempt to remove a wall corner (if it is unused0
        /// </summary>
        public static bool TryRemoveUnusedWallCorner(WallCorner wallCorner)
        {
            // STEP 1: Check whether this corner should be removed
                bool? required = wallCorner.IsRequiredByAnyWalls;
                if (required == null || required.Value)
                {
                    return false;
                }

            // STEP 2: Remove / unlink the corner
                wallCorner.Building.WallCorners.DeleteValue(wallCorner.Key, PropertySetArgs.SystemSpecifiedValue);
                wallCorner.Destroy();

            // RETURN: Removed
            return true;
        }

        #endregion  // Static Helper Methods





        #region Instance Members


        #region Field Declarations

        // Persistent Data
            private const double CORNERSIZE = 150;
            private IWallSupport _support;
            private Gridline _gridlineX;
            private Gridline _gridlineZ;
            private AssociativeCollectionPropertyValue _rearWalls;
            private AssociativeCollectionPropertyValue _frontWalls;
            private AssociativeCollectionPropertyValue _leftWalls;
            private AssociativeCollectionPropertyValue _rightWalls;

        // Cached Data
            private Dictionary<Guid, Wall> _allWalls = new Dictionary<Guid, Wall>();
            private PortalFrame _portalFrame;

            private Dictionary<Guid, WallIntersectionInfo> _intersectingWalls;

            private WallFlashingInfoCollection _flashingsInfoRear;
            private WallFlashingInfoCollection _flashingsInfoFront;
            private WallFlashingInfoCollection _flashingsInfoLeft;
            private WallFlashingInfoCollection _flashingsInfoRight;


        // State Data
            private bool _isFormatNeeded;
            private bool _isWallCollectionUpdateNeeded;
            private bool? _isUserRelocatable;

        #endregion // Field Declarations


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
        public WallCorner(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        /// <summary>
        /// Flags whether the corner's properties are current. If this is FALSE then 
        /// the position (HCoordinate) will require recalculating.
        /// </summary>
        public bool FormattingIsCurrent
        {
            get; 
            set;
        }

        /// <summary>
        /// Flags whether the corner's left/right/front/rear walls collections are 
        /// current. If this is FALSe then the walls collections will be re-populated 
        /// at the next format.
        /// </summary>
        public bool WallsCollectionsAreCurrent
        {
            get;
            set;
        }


        public void InvalidateFormatting()
        {
            if (!this.IsBuildingModelReading)
            {
                this.FormattingIsCurrent = false;    
            }
            
            this.InvalidateCachedData();
        }

        public void InvalidateCachedData()
        {
            this._portalFrame = null;

            this._intersectingWalls = null;
            this._isUserRelocatable = null;

            this._flashingsInfoRear = null;
            this._flashingsInfoFront = null;
            this._flashingsInfoLeft = null;
            this._flashingsInfoRight = null;
        }

        public void InvalidateModel()
        {
            if (!this.IsBuildingModelReading)
            {
                this.WallsCollectionsAreCurrent = false;
                this.InvalidateCachedData();                
            }
        }

        public void EnsureModel()
        {
            if (!this.WallsCollectionsAreCurrent && !this.IsBuildingModelReading)
            {
                this.DoUpdateWallCollections();
            }
        }

        // TODO: Remove this and all references
        public bool IsBatchWallUpdateInProgressREMOVEME { get; set; }


        #region CMF Properties

        public Gridline GetGridline(ModelAxis axis)
        {
            switch (axis)
            {
                case ModelAxis.X:
                    return this.GridlineX;
                case ModelAxis.Z:
                    return this.GridlineZ;
                default:
                    throw new ArgumentOutOfRangeException("axis", "WallCorner.GetGridline(axis) only accepts X and Z axes");
            }
        }

        /// <summary>
        /// Gets the complimentary gridline for the specified axis (e.g. if 
        /// axis = X then the Z gridline will be returned and vice/versa)
        /// </summary>
        /// <param name="axis"></param>
        /// <returns></returns>
        public Gridline GetGridlineIntersecting(ModelAxis axis)
        {
            switch (axis)
            {
                case ModelAxis.X:
                    return this.GridlineZ;
                case ModelAxis.Z:
                    return this.GridlineX;
                default:
                    throw new ArgumentOutOfRangeException("axis", "WallCorner.GetGridlineIntersecting(axis) only accepts X and Z axes");
            }
        }


        /// <summary>
        /// Gets or sets the Z gridline (front to back location) that the wall corner is located 
        /// at. This must intersect with a portal frame or awning frame
        /// </summary>
        public Gridline GridlineZ
        {
            get { return this._gridlineZ; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_GridlineZ, value, PropertySetArgs.UserSpecifiedValue); }
        }


        /// <summary>
        /// Gets or sets the X gridline that the wall corner is located on. This must correspond 
        /// to the centre gridline of a portal frame.
        /// </summary>
        public Gridline GridlineX
        {
            get { return this._gridlineX; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_GridlineX, value, PropertySetArgs.UserSpecifiedValue); }
        }

        
        /// <summary>
        /// Specifies whether the wall corner can be merged with another wall corner (usually through the 
        /// act of dragging walls with the drag handles). this is used generally for system generated wall 
        /// corners, such as the ones used for top-side walls or gable infills.
        /// </summary>
        public bool IsMergable
        {
            get; 
            set;
        }


        /// <summary>
        /// Gets the portal frame that the wall corner is aligned 
        /// (on the x axis) with.
        /// </summary>
        public PortalFrame PortalFrame
        {
            get
            {
                if (this._portalFrame == null && this._gridlineX != null)
                {
                    this._portalFrame = PortalFrame.FindPortalFrameUsingGridlineX(this.GridlineX, raiseExceptions: true);
                }

                return _portalFrame;
            }
            private set
            {
                _portalFrame = value;
            }
        }


        protected void OnAnchorPositionChanged(AnchorPositionChangedEventArgs e)
        {
            AnchorPositionChangedEventHandler handler = this.AnchorPositionChanged;
            if (handler != null) handler(this, e);
        }


        protected void OnWallPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Check source wall
                if ((e.Entity == null) || !(e.Entity is Wall)) return;
                if (this.IsReading || e.Entity.IsReading) return;
                if (e.Property == null) return;

            // STEP 2: If the changed property is End 1 or End2 WallCorner, then update our 
            // wall collections to match the change
                switch (e.Property.Name)
                {
                    case Wall.EntityType.PROPNAME_End1Corner:
                        if (this.GetEndForWall(e.Entity as Wall) == WallEnd.End1)
                            this.DoUpdateWallCollections(e.Entity as Wall);
                        break;

                    case Wall.EntityType.PROPNAME_End2Corner:
                        if (this.GetEndForWall(e.Entity as Wall) == WallEnd.End2)
                            this.DoUpdateWallCollections(e.Entity as Wall);
                        break;
                }

            // STEP 2: Perform format on certain, intereting, property changes
                switch (e.Property.Name)
                {
                    case Wall.EntityType.PROPNAME_WallFaceDirection:
                    case Wall.EntityType.PROPNAME_WallAlignment:
                    case Wall.EntityType.PROPNAME_BottomHeight:
                    case Wall.EntityType.PROPNAME_TopHeight:
                        this.InvalidateFormatting();
                        break;
                }
        }

        ///// <summary>
        ///// Refresh wall collection references for the specified wall. Wall will be removed 
        ///// from collections (LeftWalls, RightWalls, FrontWalls, RearWalls) that should not 
        ///// reference it, and added to those which should.
        ///// A "UpdateWallCollections (for all walls)" operation will be queued if a 
        ///// BatchWallUpdate is in progress.
        ///// </summary>
        ///// <param name="wall"></param>
        ///// <returns></returns>
        //public bool UpdateWallCollections(Wall wall)
        //{
        //    // STEP 1: Abort if batch wall update in progress + FLAG that 
        //    //         wall collections update is required
        //        if (this.IsBatchWallUpdateInProgress)
        //        {
        //            this._isWallCollectionUpdateNeeded = true;
        //        return false;
        //        }

        //    // STEP 2: FLAG that batch update is in progress
        //        this.IsBatchWallUpdateInProgress = true;

        //    // STEP 3: Perform wall collections update for specified wall
        //        var result = DoUpdateWallCollections(wall);

        //    // STEP 4: FLAG Batch update finished (plus perform FormatCorner method if required)
        //        this.IsBatchWallUpdateInProgress = false;

        //    return result;
        //    }


        ///// <summary>
        ///// Refresh Wall collections for every wall in the building (adding walls not already 
        ///// referenced by this wall corner if necessary). Operation will be queued if Batch Wall 
        ///// Update already in progress.
        ///// </summary>
        ///// <returns></returns>
        //public bool UpdateWallCollections()
        //{
        //    // STEP 1: Abort if batch wall update in progress + FLAG that 
        //    //         wall collections update is required
        //        if (this.IsBatchWallUpdateInProgress)
        //        {
        //            this._isWallCollectionUpdateNeeded = true;
        //            return false;
        //        }

        //    // STEP 2: FLAG that batch update is in progress
        //        this.IsBatchWallUpdateInProgress = true;

        //    // STEP 3: Perform "update" of wall collections for every wall in the building
        //        this.DoUpdateWallCollections();

        //    // STEP 4: FLAG Batch update finished (plus perform FormatCorner method if required)
        //        this.IsBatchWallUpdateInProgress = false;

        //    // RETURN: Success
        //    return true;
        //}



        /// <summary>
        /// Returns which end this particular WallCorner is on a given wall.
        /// May return NONE if it's not one of the end, eg, at a cross intersection between 
        /// and end and a side wall.
        /// </summary>
        /// <returns></returns>
        public WallEnd GetEndForWall(Wall wall)
        {
            if (wall == null)
                throw new ArgumentNullException("wall");

            if (this == wall.End1WallCorner)
            {
                return WallEnd.End1;
            }

            if (this == wall.End2WallCorner)
            {
                return WallEnd.End2;
            }


            if (wall.AxisGridline == null || wall.AxisGridline.Equals(this.GridlineX) || wall.AxisGridline.Equals(this.GridlineZ))
            {
                return WallEnd.NONE;
            }

            throw new ArgumentException(
                String.Format(
                    "Wall {0} does not pass through WallCorner {1}. Cannot get WallEnd for this wall",
                    Entity.GetTitleOrNameOrIdentity(wall),
                    Entity.GetTitleOrNameOrIdentity(this)
                ),
                "wall"
            );
        }


        /// <summary>
        /// Returns the end coordinate at this corner for the specified wall. If the wall 
        /// </summary>
        /// <param name="wall"></param>
        /// <returns></returns>
        public double GetEndHCoordinateForWall(Wall wall)
        {
            switch (this.GetEndForWall(wall))
            {
                case WallEnd.End1:
                    return wall.End1SheetingHCoordinate;

                case WallEnd.End2:
                    return wall.End2SheetingHCoordinate;

                case WallEnd.NONE:
                    return (wall.Axis == ModelAxis.X)
                        ? this.GridlineX.Coordinate
                        : this.GridlineZ.Coordinate;

                default:
                    throw new InvalidOperationException("Invalid Wall Corner / Wall configuration. Cannot get flashing info");
            }
        }


        public ModelPoint GetFlashingOriginPoint(ModelAxisDirection flashingDirection, Wall wall)
        {
            double originH = this.GetEndHCoordinateForWall(wall);

            double wallEndDirectionIncrement = (double)flashingDirection.GetAxisIncrement();
            double wallFaceDirectionIncrement = (double)wall.WallFaceDirection.GetAxisIncrement();

            ModelPoint originPoint = new ModelPoint(
                hAxis: wall.Axis,
                h: originH + (Building.FlashingOffset * wallEndDirectionIncrement),               // X or Z axis
                y: 0.0,
                hDepth: wall.OuterCoordinate + (Building.FlashingOffset * wallFaceDirectionIncrement)     // Z or X axis (perpendicular to wall axis)
            );

            //ModelPoint originPoint = (wall.Axis == ModelAxis.X)
            //                      ? new ModelPoint(
            //                          x: originH + (Building.FlashingOffset * wallEndDirectionIncrement),
            //                          y: 0.0,
            //                          z: wall.OuterCoordinate + (Building.FlashingOffset * wallFaceDirectionIncrement)
            //                        )
            //                      : new ModelPoint(
            //                          x: wall.OuterCoordinate + (Building.FlashingOffset * wallFaceDirectionIncrement),
            //                          y: 0.0,
            //                          z: originH + (Building.FlashingOffset * wallEndDirectionIncrement)
            //                        );

            return originPoint;
        }



        // Set the X or Z gridline
        private void DoSetGridline(ref Gridline field, Gridline value)
        {
            // STEP 1: Abort if no need to continue
                if (field == value) 
                    return;

            // STEP 2: Preserve old values
                string oldKey = (!this.IsReading) ? this.Key : null;
                Gridline oldGridline = field;

            // STEP 3: Update target field reference
                field = value;

            // STEP 4: Manage event subscriptions
                if (oldGridline != null)
                {
                    oldGridline.EntityPropertyChanged -= OnGridlinePropertyChanged;
                }

                if (field != null)
                {
                    field.EntityPropertyChanged -= OnGridlinePropertyChanged;
                    field.EntityPropertyChanged += OnGridlinePropertyChanged;
                }
                
            // STEP 5: ABORT if we are simply setting fields
                if (this.IsReading) 
                    return;

            // STEP 6: Update wall corner location in building WallCorners collection
                // TODO: Consider moving this to event handler in Building (it really belongs there)
                //Resync with Building's WallCorner collection (new key)
                if (this.Building != null)
                {
                    string newKey = this.Key;
                    if (oldKey != null)
                    {
                        if (newKey == null)
                            Building.WallCorners.DeleteValue(oldKey, PropertySetArgs.SystemSpecifiedValue);
                        else
                            Building.WallCorners.MoveValue(oldKey, newKey, PropertySetArgs.SystemSpecifiedValue);
                    }
                    else if (newKey != null) 
                    {
                        Building.WallCorners.AppendValue(newKey, this, PropertySetArgs.SystemSpecifiedValue);
                    }
                }

            // STEP 7: Update Support reference
                RefreshSupport();

            // STEP 8: Invalidate Model and Cached Data
                this.InvalidateCachedData();
                this.InvalidateModel();

            // STEP 9: Notify listeners of position change
                this.OnAnchorPositionChanged(new AnchorPositionChangedEventArgs(value.Axis));

            // DISCARDS
            //UpdateWallCollections();

            //// This should be called before format corner
            //this.OnAnchorPositionChanged(new AnchorPositionChangedEventArgs(value.Axis));

            //this.InvalidateCachedData();
        }


        /// <summary>
        /// Refresh Wall collections for every wall in the building (adding walls not already 
        /// referenced by this wall corner if necessary)
        /// </summary>
        /// <returns></returns>
        protected bool DoUpdateWallCollections()
        {
            // STEP 1: Validate state / abort if nothing to do
                if (!IsWallCornerInitialized)
                    return false;

                if (this.IsBuildingModelReading)
                    return false;

            // STEP 2: Update wall collections for every wall in building
                // Clear all walls collection first
                //this.LeftWalls.Clear(PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                //this.RightWalls.Clear(PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                //this.RearWalls.Clear(PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                //this.FrontWalls.Clear(PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);

                // 2a) Refresh each wall and build an index of all wall Ids currently in the building
                    HashSet<string> buildingWallIds = new HashSet<string>();
                    foreach (Wall wall in Building.Walls.GetValuesAs<Wall>())
                    {
                        this.DoUpdateWallCollections(wall, updateEvenIfCollectionsNotCurrent:true);
                        buildingWallIds.Add(wall.Id.ToString());
                    }

                // 2b) Prune any walls found in walls collections, but no longer in building model
                    this.DoCleanWallcollection(this._leftWalls, buildingWallIds);
                    this.DoCleanWallcollection(this._rightWalls, buildingWallIds);
                    this.DoCleanWallcollection(this._rearWalls, buildingWallIds);
                    this.DoCleanWallcollection(this._frontWalls, buildingWallIds);

            // STEP 3: FLAG: Walls collections now current
                this.WallsCollectionsAreCurrent = true;

            // RETURN: Success
            return true;
        }


        protected void DoCleanWallcollection(AssociativeCollectionPropertyValue wallCollection, HashSet<string> buildingWallIds)
        {
            if (wallCollection == null)
                return;

            IList<object> wallIds = wallCollection.Keys;
            foreach (string wallId in wallIds)
            {
                if (!buildingWallIds.Contains(wallId))
                {
                    wallCollection.DeleteValue(wallId, PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation);
                }
            }
        }

        /// <summary>
        /// Perform refresh of wall collection references for the specified wall. Wall will 
        /// be removed from collections (LeftWalls, RightWalls, FrontWalls, RearWalls) that 
        /// should not reference it, and added to those which should. 
        /// </summary>
        /// <param name="wall"></param>
        /// <returns></returns>
        protected bool DoUpdateWallCollections(Wall wall, bool updateEvenIfCollectionsNotCurrent = false)
        {
            // STEP 1: Abort if nothing to do / cannot proceed
                if (Building == null || !this.IsWallCornerInitialized)
                return false;

                if (Building.IsReading || this.IsReading)
                return false;

                if (!updateEvenIfCollectionsNotCurrent && !this.WallsCollectionsAreCurrent)
                    return false;

            // STEP 2: Determine which collections (left/right/rear/front) the wall *should* be referenced by
                List<AssociativeCollectionPropertyValue> toAddTo = GetWallCollectionsFor(wall);

            // STEP 3: Abort if there is nothing to do (the wall should not be referenced by this corner and 
            //         is not currently referenced)
                if (toAddTo.Count == 0 && !_allWalls.ContainsKey(wall.Id))
                    return false;

            // STEP 4: Initialise working variables
                // 4a) Reference list of "all wall collections"
                    AssociativeCollectionPropertyValue[] collections = new AssociativeCollectionPropertyValue[] { this._rearWalls, this._frontWalls, this._leftWalls, this._rightWalls };

                // 4b) Wall Key
                    string key = wall.Id.ToString();

            // STEP 6: Determine which of the four walls collections the wall should be removed from (i.e. is 
            //         currently referenced by, but should not be)
                List<AssociativeCollectionPropertyValue> toRemoveFrom = new List<AssociativeCollectionPropertyValue>(collections);
                foreach (AssociativeCollectionPropertyValue collection in collections)
                {
                    if (toAddTo.Contains(collection))
                        toRemoveFrom.Remove(collection);
                }

            // STEP 7: Remove wall from collections that currently reference it - but should not do.
                foreach (AssociativeCollectionPropertyValue collection in toRemoveFrom)
                {
                    collection.DeleteValue(key, PropertySetArgs.SystemSpecifiedValue);
                }
          

            // STEP 8: Add wall to collections which do not contain the wall - but should do.
                foreach (AssociativeCollectionPropertyValue collection in toAddTo)
                {
                    if(!collection.ContainsKey(key))
                        collection.AppendValue(key, wall, PropertySetArgs.SystemSpecifiedValue);
                }

            return true;
        }



        //public bool UpdateWallCollectionsForReferencedWalls()
        //{
        //    // STEP 1: Validate state / abort if nothing to do
        //        if (Building == null)
        //            return false;

        //        if (GridlineX == null || GridlineZ == null)
        //            return false;

        //    // STEP 2: Abort if batch wall update in progress + FLAG that 
        //    //         wall collections update is required
        //        if (this.IsBatchWallUpdateInProgress)
        //        {
        //            this._isWallCollectionUpdateNeeded = true;
        //            return false;
        //        }

        //    // STEP 3: FLAG that batch update is in progress
        //        this.IsBatchWallUpdateInProgress = true;

        //    // STEP 4: Update wall collections for every wall currently referenced by this wall corner
        //        var allWalls = this.AllWalls.ToArray();
        //        foreach (var wall in allWalls)
        //        {
        //            DoUpdateWallCollections(wall);
        //        }

        //    // STEP 5: FLAG Batch update finished (plus perform FormatCorner method if required)
        //        this.IsBatchWallUpdateInProgress = false;

        //    return true;
        //}

        protected List<AssociativeCollectionPropertyValue> GetWallCollectionsFor(Wall wall)
        {
            // STEP 1: Initialise working values
                // 1a) Result
                    List<AssociativeCollectionPropertyValue> result = new List<AssociativeCollectionPropertyValue>();

                // 1b) Reference corner gridlines relative to wall
                    Gridline axisGridline = wall.Axis == ModelAxis.Z ? this.GridlineX : this.GridlineZ;
                    Gridline rightAngleGridline = wall.Axis == ModelAxis.Z ? this.GridlineZ : this.GridlineX;

                // 1c) Determine which pair of our wall collections lie upon the 
                //     specified wall's axis
                    AssociativeCollectionPropertyValue axisLowerCollection = wall.Axis == ModelAxis.Z ? this._rearWalls : this._leftWalls;
                    AssociativeCollectionPropertyValue axisUpperCollection = wall.Axis == ModelAxis.Z ? this._frontWalls : this._rightWalls;

            // STEP 2: If wall does not lie on one of this corner's gridlines 
            //         then RETURN EMPTY
                if (axisGridline != wall.AxisGridline)
                {
                    return result;
                }
                
            // STEP 3: If wall begins or ends at this corner then RETURN one walls 
            //         collection
                if (this.GetEndForWall(wall) == WallEnd.End1)
                {
                    result.Add(axisUpperCollection);
                    return result;
                }

                if (this.GetEndForWall(wall) == WallEnd.End2)
                {
                    result.Add(axisLowerCollection);
                    return result;
                }

            // STEP 4: Determine whether wall passes directly through corner (it will be in two 
            //         wall collections then)
                if (wall.End1WallCorner != null && wall.End2WallCorner != null)
                {
                    // If wall does not pass through this corner then RETURN empty result
                    if (rightAngleGridline.Index < wall.End1Gridline.Index ||
                        rightAngleGridline.Index > wall.End2Gridline.Index)
                    {
                        return result;
                    }
                        
                    // Add wall to upper and lower collections if appropriate
                    if (rightAngleGridline.Index > wall.End1Gridline.Index)
                        result.Add(axisLowerCollection);

                    if (rightAngleGridline.Index < wall.End2Gridline.Index)
                        result.Add(axisUpperCollection);
                }

            // RETURN: Collections that wall should be referenced by
            return result;
        }



        private void OnWallCachedDataInvalidated(object sender, EventArgs e)
        {
            this.InvalidateCachedData();
        }


        private void OnGridlinePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Check source gridline
                if ((e.Entity == null) || !(e.Entity is Gridline)) return;
                if (this.IsReading || e.Entity.IsReading) return;
                if (e.Property ==null) return;

                BoundGridline boundGridline = e.Entity as BoundGridline;
                if ((boundGridline != null) && (boundGridline.CoordinateSourceEntity.IsReading))
                    return;

                Gridline gridline = e.Entity as Gridline;
                if (gridline == null)
                    throw new Exception("Gridline PropertyChange event received from unexpected source. Source is not a gridline!");

            // STEP 2: Perform format on certain, interesting, property changes
                switch (e.Property.Name)
                {
                    case Gridline.EntityType.PROPNAME_Coordinate:
                    case Gridline.EntityType.PROPNAME_PrimaryWallDirection:
                        this.InvalidateFormatting();
                        this.OnAnchorPositionChanged(new AnchorPositionChangedEventArgs(gridline.Axis));
                        break;
                }
        }



        /// <summary>
        /// Returns TRUE if the wall corner is not necessary and can be removed. 
        /// 
        /// Wall corners can be removed if no walls reference them (i.e. all of the Top/Bottom/Left/Right 
        /// Walls collections are empty - or if the only walls linked to the corner pass through the corner 
        /// on a single axis (i.e. the corner is mid-wall on one or more walls and does not form an 
        /// intersection).
        /// </summary>
        public bool? IsRequiredByAnyWalls
        {
            get
            {
                // STEP 1: Abort if not initialised or not able to continue
                    if ((this.Building == null) || this.IsReading || this.Building.IsReading)
                        return null;

                    if (this._leftWalls == null || this._rightWalls == null || this._rearWalls == null || this._frontWalls == null)
                        return null;     // This object is not yet intialised

                // STEP 2: Also remove self if all walls on an axis pass through us with no right angle walls
                    ModelAxis axis = ModelAxis.NONE;
                    if (HasAnyWallsOnAxis(ModelAxis.X))
                        axis = ModelAxis.X;

                    if (HasAnyWallsOnAxis(ModelAxis.Z))
                    {
                        if (axis == ModelAxis.X)
                            return true;   // There are walls on both axis, which means this corner is either a L, T or + intersection.

                        axis = ModelAxis.Z;
                    }

                // STEP 3: If all walls attached to this gridline are attached along a single axis, then check 
                //         to see if they are all "pass through" walls - which enter on one side and exit the 
                //         opposite side. 
                //         If the corner is supporting *only* pass through walls on a single axis then it is 
                //         not necessary and can be removed.
                    if (axis != ModelAxis.NONE)
                    {
                        AssociativeCollectionPropertyValue low;
                        AssociativeCollectionPropertyValue high;
                        GetWalls(axis, out low, out high);

                        //If the count doesn't match, at least a single wall did not pass straight through
                        if (low.Count != high.Count)
                            return true;

                        foreach (string key in high.KeysNative)
                        {
                            if (!low.ContainsKey(key))
                                return true;       // A wall was in one collection, but not the opposite-side collection. Thus the wall does not pass through!
                        }
                    }

                // All tests for a required wall corner failed. The corner is a candidate for removal
                return false;
            }
        }





        /// <summary>
        /// Returns TRUE if there are any walls on the specified axis (entering from 
        /// either "end" of the axis)
        /// </summary>
        /// <param name="axis"></param>
        /// <returns></returns>
        public bool HasAnyWallsOnAxis(ModelAxis axis)
        {
            switch(axis)
            {
                case ModelAxis.X:
                    return this.LeftWalls.Count + this.RightWalls.Count > 0;

                case ModelAxis.Z:
                    return this.RearWalls.Count + this.FrontWalls.Count > 0;

                default:
                    throw new ArgumentOutOfRangeException("axis");
            }
        }


        public override bool IsRenderable
        {
            get { return base.IsRenderable && this.IsWallCornerInitialized; }
        }

        public bool IsWallCornerInitialized
        {
            get { return this.Building != null && this.GridlineX != null && this.GridlineZ != null; }
        }

        //private bool _isBatchWallUpdateInProgress;


        //public bool IsBatchWallUpdateInProgress
        //{
        //    get { return _isBatchWallUpdateInProgress; }
        //    set
        //    {
        //        // STEP 1: Abort if nothing to do
        //            if (value == _isBatchWallUpdateInProgress)
        //                return;

        //        // STEP 2: Peform any queued UpdateWallCollections operations before 
        //        //         un-setting BatchWallUpdate
        //            if (!value)
        //            {
        //                // Batch Update is about to be unset. While it is still set, we should 
        //                // perform any Wall Collection updates required (these would normally 
        //                // set BatchWallUpdate to true. This will prevent excess FormatCorner calls.

        //                if (_isWallCollectionUpdateNeeded)
        //                    this.DoUpdateWallCollections();
        //            }

        //        // STEP 3: Store value
        //            this._isBatchWallUpdateInProgress = value;

        //        // STEP 4: Perform queued format operation if necessary
        //            if (!this._isBatchWallUpdateInProgress && _isFormatNeeded)
        //                this.FormatCorner();
        //    }
        //}


        ///// <summary>
        ///// Re-calculates, and applies, offsets and direction attributes for connected support(s) 
        ///// and wall(s)
        ///// </summary>
        //public void FormatCorner()
        //{
        //    // STEP 1: Abort if not possible to continue
        //        if (this.IsReading || !this.IsWallCornerInitialized)
        //            return;

        //    // STEP 2: Invalidate cached data
        //        this.InvalidateCachedData();

        //    // STEP 3: Abort and queue operation if a Batch update is in progress
        //        if (this.IsBatchWallUpdateInProgress)
        //        {
        //            this._isFormatNeeded = true;
        //            return;
        //        }

        //    // STEP 4: Automatically remove this wall corner if it is no longer required
        //        CheckForRemoval();

        //    // STEP 5: Format associated walls and support
        //        UpdateSupportDirection();
        //        UpdateSupportOffset();
        //        UpdateWallOffsets();

        //    // STEP 6: FLAG that format has been performed and corner is "current"
        //        this._isFormatNeeded = false;
        //}



        public AssociativeCollectionPropertyValue RearWalls
        {
            get { return this.DoGetWallsField(ref _rearWalls); }
            set { this.DoSetWallsField(ref _rearWalls, value); }
        }

        public AssociativeCollectionPropertyValue FrontWalls
        {
            get { return this.DoGetWallsField(ref _frontWalls); }
            set { this.DoSetWallsField(ref _frontWalls, value); }
        }

        public AssociativeCollectionPropertyValue LeftWalls
        {
            get { return this.DoGetWallsField(ref _leftWalls); }
            set { this.DoSetWallsField(ref _leftWalls, value); }
        }

        public AssociativeCollectionPropertyValue RightWalls
        {
            get { return this.DoGetWallsField(ref _rightWalls); }
            set { this.DoSetWallsField(ref _rightWalls, value); }
        }


        private AssociativeCollectionPropertyValue DoGetWallsField(ref AssociativeCollectionPropertyValue field)
        {
            if (!this.IsBuildingModelReading && !this.WallsCollectionsAreCurrent)
            {
                this.DoUpdateWallCollections();
            }

            return field;
        }

        /// <summary>
        /// Assigns a value to the specified *Walls field, performing actions that must be carried out during 
        /// assignment (such as subscribing/unsubscribing to events and invalidating cached data)
        /// </summary>
        /// <param name="field"></param>
        /// <param name="value"></param>
        private void DoSetWallsField(ref AssociativeCollectionPropertyValue field, AssociativeCollectionPropertyValue value)
        {
            // STEP 1: Assign value and detach / attach registration & unregistration handlers
                if (!CollectionPropertyValue.AssignCollectionPropertyValueWithEvents(
                    ref field,
                    value,
                    changeHandler: null,
                    registrationHandler: OnWallsCollectionItemRegistering,
                    unregistrationHandler: OnWallsCollectionItemUnregistering,
                    broadcastEventsOnCollectionChange: true)
                )
                    return; // Value has not changed


            // STEP 2: Walls collection has changed! Clean up
                if (!this.IsReading)
                {
                    this.InvalidateCachedData();
                    this.InvalidateFormatting();                    
                }
        }

        private void OnWallsCollectionItemRegistering(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            Wall wall = (e.Value as Wall);
            if (wall == null) return;

            this._allWalls[wall.Id] = wall;

            wall.CachedDataInvalidated += OnWallCachedDataInvalidated;
            wall.EntityPropertyChanged += OnWallPropertyChanged;
            wall.ComponentAdded += OnLinkedWallAddedToBuilding;
            wall.ComponentRemoved += OnLinkedWallRemovedFromBuilding;

            if (!this.IsReading && wall.IsUserRelocatable && this.GetEndForWall(wall) != WallEnd.NONE)
                this.IsMergable = false;

            if (!this.IsReading && wall.IsWallInitialized)
            {
                this.InvalidateFormatting();
            }
        }


        private void OnWallsCollectionItemUnregistering(CollectionPropertyValue sender, CollectionPropertyItemRegistrationArgs e)
        {
            Wall wall = (e.Value as Wall);
            if (wall == null) return;

            //Ensure we are not deleting a wall from All walls collection that is in walls collection of a different direction
            //The only case this could happen is if the wall used to be a pass through wall
            //Or maybe I should check all 3 other directions???
            ModelAxisDirection dir = this.GetWallsDirection(sender as AssociativeCollectionPropertyValue);
            if (!GetWalls(dir.AtHorizontalAngle(180)).ContainsKey(wall.Id.ToString()))
                this._allWalls.Remove(wall.Id);

            // Unsubscribe from wall events
            wall.CachedDataInvalidated -= OnWallCachedDataInvalidated;
            wall.EntityPropertyChanged -= OnWallPropertyChanged;
            wall.ComponentAdded -= OnLinkedWallAddedToBuilding;
            wall.ComponentRemoved -= OnLinkedWallRemovedFromBuilding;

            // Refresh corner and other wall offset(s)
            if (!this.IsReading)
            {
                this.InvalidateFormatting();
            }
        }

        void OnLinkedWallAddedToBuilding(Component sender, ComponentRegistrationArgs e)
        {
            Wall wall = sender as Wall;
            if (wall == null) return;

            if (wall.IsWallInitialized)
            {
                this.InvalidateFormatting();
            }
        }

        void OnLinkedWallRemovedFromBuilding(Component sender, ComponentRegistrationArgs e)
        {
            Wall wall = sender as Wall;
            if (wall != null)
            {
                if (wall.End1WallCorner == this)
                    wall.End1WallCorner = null;
                else if (wall.End2WallCorner == this)
                    wall.End2WallCorner = null;
                
                if (this.AllWalls.Contains(wall))
                    this.DoUpdateWallCollections(wall);
            }
        }




       




        public MetalFinish FlashingFinish
        {
            get
            {
                // TODO: Implement this as an override
                return (this.Building != null) ? this.Building.WallSheetingFinish : null;
            }
            set 
            { 
                // Swallow attempts to set for now 
            }
        }


        public IWallSupport Support
        {
            get { return _support; }
            set { SetSimplePropertyValue(EntityType.PROPNAME_Support, (Entity)value, PropertySetArgs.UserSpecifiedValue); }
        }



        /// <summary>
        /// Gets an automatically-generated key, which identifies the unique position of this wall 
        /// corner at the intersection of two gridlines. This property requires that the wall 
        /// corner be fully initialised, with an X and a Z gridline. If the wall corner is not 
        /// initialised then the key returned will be NULL.
        /// </summary>
        public string Key
        {
            get
            {
                if (GridlineX == null || GridlineZ == null)
                    return null;

                return GetKey(this.GridlineX, this.GridlineZ);
            }
        }

        /// <summary>
        /// Returns the wall corner at the specified gridline intersection. If no 
        /// wall corner is located at the intersection then NUll is returned.
        /// </summary>
        /// <param name="building"></param>
        /// <param name="gridline1"></param>
        /// <param name="gridline2"></param>
        /// <returns></returns>
        public static WallCorner GetWallCornerAt(Building building, Gridline gridline1, Gridline gridline2)
        {
            if (gridline1 == null || gridline2 == null)
                return null;

            string cornerKey = GetKey(gridline1, gridline2);

            WallCorner result = null;

            Object obj = null;
            if (building.WallCorners.TryGetValue(cornerKey, out obj))
            {
                result = Converters.CastTo<WallCorner>(
                    obj, 
                    ensureNonNull:true, 
                    exceptionTemplate:String.Concat("Unexpected component ({1}) found at wall corner key \"", cornerKey, "\". Component was not a WallCorner")
                );
            }

            return result;
        }

        public int GetUniqueIndex()
        {
            if (this.Building == null)
                return -1;

            int index = Math.Max(this.Building.WallCorners.Count - 1, 0);
            WallCorner[] wallCorners = this.Building.WallCorners.ToArray<WallCorner>();


            while (true)
            {
                string title = BuildTitle(index);

                bool matched = false;
                foreach (WallCorner wallCorner in wallCorners)
                {
                    if (wallCorner.Title == title)
                    {
                        if (wallCorner == this)
                        {
                            return index;
                        }

                        index++;
                        matched = true;
                        break;
                    }
                }

                if (!matched)
                {
                    return index;
                }
            }
        }

        private static string BuildTitle(int index)
        {
            return String.Format("{0} {1}", TitlePrefix, index.ToBase26());
        }


        /// <summary>
        /// Generates a wall corner key for the intersection of a pair of gridlines.
        /// </summary>
        /// <param name="gridline1"></param>
        /// <param name="gridline2"></param>
        /// <returns></returns>
        static public string GetKey(Gridline gridline1, Gridline gridline2)
        {
            Gridline gridlineX;
            Gridline gridlineZ;
            Grid.DetermineXandZGridline(gridline1, gridline2, out gridlineX, out gridlineZ);

            return gridlineX.Id + "_" + gridlineZ.Id;
        }

        protected Dictionary<Guid, WallIntersectionInfo> IntersectingWalls
        {
            get
            {
                if (_intersectingWalls == null)
                {
                    _intersectingWalls = this.GetWallsIntersectionInfo();
                }

                return _intersectingWalls;
            }
        }

        public WallIntersectionInfo GetWallIntersectionInfo(Wall sourceWall)
        {
            if (this.IntersectingWalls == null || sourceWall == null) 
                return null;

            WallIntersectionInfo result = null;
            this.IntersectingWalls.TryGetValue(sourceWall.Id, out result);

            return result;
        }




        private WallFlashingInfoCollection FlashingInfoRear
        {
            get { return GetFlashingInfo(ModelAxisDirection.Rear); }
        }

        private WallFlashingInfoCollection FlashingInfoFront
        {
            get { return GetFlashingInfo(ModelAxisDirection.Front); }
        }

        private WallFlashingInfoCollection FlashingInfoLeft
        {
            get { return GetFlashingInfo(ModelAxisDirection.Left); }
        }

        private WallFlashingInfoCollection FlashingInfoRight
        {
            get { return GetFlashingInfo(ModelAxisDirection.Right); }
        }

        #endregion // CMF Properties


        #region CMF Methods

        // REMOVED 28-Nov-2015. Collection initialisation should now be handled by the CMF
        //protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        //{
        //    var result = base.DoInitializeNew(args);
        //    if (!result.IsSuccess())
        //        return result;

        //    this.RearWalls = new AssociativeCollectionPropertyValue(this, this.Environment.Properties[EntityType.PROPID_RearWalls]);
        //    this.FrontWalls = new AssociativeCollectionPropertyValue(this, this.Environment.Properties[EntityType.PROPID_FrontWalls]);
        //    this.LeftWalls = new AssociativeCollectionPropertyValue(this, this.Environment.Properties[EntityType.PROPID_LeftWalls]);
        //    this.RightWalls = new AssociativeCollectionPropertyValue(this, this.Environment.Properties[EntityType.PROPID_RightWalls]);

        //    return result | OperationResult.DataChanged;
        //}

        #endregion

        #region Virtual Properties


        public WallSupportCapType ColumnCapType
        {
            get
            {
                IEnclosableWallSupport enclosableSupport = this.Support as IEnclosableWallSupport;
                return (enclosableSupport != null) ? enclosableSupport.CapType : WallSupportCapType.None;
            }
            set
            {
                IEnclosableWallSupport enclosableSupport = this.Support as IEnclosableWallSupport;
                if (enclosableSupport != null)
                {
                    enclosableSupport.CapType = value;
                }
            }
        }

        public MetalFinish ColumnCapFinish
        {
            get
            {
                IEnclosableWallSupport enclosableSupport = this.Support as IEnclosableWallSupport;
                return enclosableSupport != null ? enclosableSupport.CapFinish : null;
            }
            set 
            {
                IEnclosableWallSupport enclosableSupport = this.Support as IEnclosableWallSupport;
                if (enclosableSupport == null)
                {
                    throw new InvalidOperationException("Cannot set column cap finish on wall corner that is not initialised around a (column) support");
                }

                enclosableSupport.CapFinish = value; 
            }
        }

        #endregion


        #region Derived Properties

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
            return false;
        }

        protected override Gridline DoGetLeftBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GridlineX;
        }
        protected override Gridline DoGetRightBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GridlineX;
        }

        protected override Gridline DoGetRearBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GridlineZ;
        }
        protected override Gridline DoGetFrontBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GridlineZ;
        }

        #endregion


        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            switch (direction)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    if (this.Support == null)
                    {
                        Gridline gridline = this.GetGridline(direction.GetAxis());
                        return (gridline != null)
                            ? gridline.Coordinate
                            : double.NaN;
                    }

                    return this.Support.GetBoundingCoordinate(direction, ComponentBoundsType.OverallBounds);

                case ModelAxisDirection.Bottom:
                case ModelAxisDirection.Top:
                    if (this.Support == null)
                    {
                        return double.NaN;
                    }

                    return this.Support.GetBoundingCoordinate(direction, ComponentBoundsType.OverallBounds);

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }



        public IEnumerable<Wall> AllWalls
        {
            get
            {
                this.EnsureModel();
                return _allWalls.Values;
            }
        }

        public bool IsWallReferenced(Wall wall)
        {
            this.EnsureModel();

            return this._allWalls.ContainsKey(wall.Id);
        }


        public bool OnlyNonRelocatableWallsEnds
        {
            get
            {
                foreach (Wall wall in AllWalls)
                {
                    if (wall.IsUserRelocatable)
                        return false;
                    else
                    {
                        if(GetEndForWall(wall) == WallEnd.NONE)
                            return false;
                    }
                }

                return true;
            }
        }

        public bool IsUserRelocatable
        {
            get
            {
                if (this._isUserRelocatable == null)
                {
                    this._isUserRelocatable = 
                        IsAnyUserRelocatableWallAt(ModelAxisDirection.Rear) || 
                        IsAnyUserRelocatableWallAt(ModelAxisDirection.Front) ||
                        IsAnyUserRelocatableWallAt(ModelAxisDirection.Left) || 
                        IsAnyUserRelocatableWallAt(ModelAxisDirection.Right);
                }

                return _isUserRelocatable.Value;
            }
        }


        /// <summary>
        /// Returns TRUE if there is at least one user-relocatable wall joined to the 
        /// specified edge of this corner.
        /// </summary>
        /// <param name="direction"></param>
        /// <returns></returns>
        public bool IsAnyUserRelocatableWallAt(ModelAxisDirection direction)
        {
            AssociativeCollectionPropertyValue walls = GetWalls(direction);
            AssociativeCollectionPropertyValue walls180 = GetWalls(direction.AtHorizontalAngle(180));
            foreach(Wall wall in walls.Values)
            {
                if (wall.IsUserRelocatable == true)
                {
                    if (!walls180.ContainsKey(wall.Id.ToString()))
                        return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Returns TRUE if this wall corner is at the end of a non user-relocatable 
        /// wall (e.g. a top side wall or a gable infill)
        /// </summary>
        public bool IsEndOfNonUserRelocatableWall
        {
            get
            {
                foreach (Wall wall in AllWalls)
                {
                    if (!wall.IsUserRelocatable && this.GetEndForWall(wall) != WallEnd.NONE)
                        return true;
                }

                return false;
            }
        }

        #endregion


        #region Component Implementation

        public static readonly string TitlePrefix = "Wall Corner";

        //public int GetIndex()
        //{
        //    if (this.Building == null)
        //        return -1;

        //    int result;
        //    return (int.TryParse(this.Building.WallCorners.KeyOf(this), out result)) ? result : -1;
        //}

        protected override string DoGetTitle()
        {
            // This method is only called on adding new Wall Corners. Simply number corners based 
            // on count of building WallCorners collection (while checking for collisions, which 
            // could occur once items have been removed from the collection).
            if (this.Building == null)
                return "(No-Building)";

            return BuildTitle(GetUniqueIndex());
        }

        /// <summary>
        /// Returns the Wall corner "code" (e.g. A, B, AA etc) for this wall corner, parsed from the title
        /// </summary>
        /// <returns></returns>
        public string GetCode()
        {
            string code = this.Title.Substring(TitlePrefix.Length);
            if (!String.IsNullOrEmpty(code))
                return code.Trim();

            return "(UNKNOWN)";
        }

        #endregion // Component Implementation






        public void MoveWallsTo(WallCorner target, bool moveUserRelocatableOnly = false)
        {
            if (this == target)
                return;

            Wall[] allWalls = this.AllWalls.ToArray();
            foreach (Wall wall in allWalls)
            {
                if (wall.IsUserRelocatable  || !moveUserRelocatableOnly)
                {
                    WallEnd end = this.GetEndForWall(wall);
                    if (end != WallEnd.NONE)
                        wall.SetWallCorner(end, target);
                }
            }

            target.InvalidateModel();
            target.RefreshIsMergable();

            this.RefreshIsMergable();
        }

        private Dictionary<Guid, WallIntersectionInfo> GetWallsIntersectionInfo()
        {
            Dictionary<Guid, WallIntersectionInfo> result = new Dictionary<Guid, WallIntersectionInfo>();

            _fillWallsIntersectionInfo(ModelAxisDirection.Rear, result);
            _fillWallsIntersectionInfo(ModelAxisDirection.Right, result);
            _fillWallsIntersectionInfo(ModelAxisDirection.Front, result);
            _fillWallsIntersectionInfo(ModelAxisDirection.Left, result);

            return result;
        }


        private void _fillWallsIntersectionInfo(ModelAxisDirection referenceDirection, Dictionary<Guid, WallIntersectionInfo> result)
        {
            if (!this.IsWallCornerInitialized) return;

            // STEP 1: Get the collection of "source" walls in the specified direction
                AssociativeCollectionPropertyValue wallsReference = GetWalls(referenceDirection);
                if (wallsReference == null) return;

            // STEP 2: Init Vars
                double intersectionTolerance = this.Building.GirtDepth * 2 + 40.0;        // Allow for up to two "wall thicknesses" + a small "fudge factor"
                intersectionTolerance += (this.Support != null) ? Math.Max(this.Support.SupportXSize, this.Support.SupportZSize) : 0.0;        // Add the support size to the tolerance

                double cornerH = referenceDirection.GetAxis() == ModelAxis.X ? this.GridlineX.Coordinate : this.GridlineZ.Coordinate;

                


            // STEP 2: Get references to the possible "target" walls in the other three directions
                //var directions = new ModelAxisDirection[3];
                AssociativeCollectionPropertyValue[] walls = new AssociativeCollectionPropertyValue[3];
                int[] angles = new int[] {90, 180, 270};

                for (int i = 0; i < angles.Length; i++)
                {
                    //directions[i] = referenceDirection.AtAngle(angles[i]);
                    walls[i] = this.GetWalls(referenceDirection.AtHorizontalAngle(angles[i]));
                }
                

            // STEP 3: For each wall in the "source" walls collection, determine if any walls 
            //         in the "target" collections intersect
                foreach (Wall wall in wallsReference.Values)
                {
                    // Skip walls that are in the process of being joined to the model
                    if (!wall.IsWallInitialized)
                        continue;

                    // 3a) Skip intersection calculations if wall has already been "processed"
                        if (result.ContainsKey(wall.Id))
                        {
                            // Walls that pass straight through a wall corner will appear in two of the 
                            // four separate ("by-direction") walls collections. If we have already 
                            // processed the current wall because it was investigated via one of the 
                            // other three collections then we'll skip doing it a second time.
                            continue;
                        }

                    // 3b) Initialise a new collection to list all walls that intersect the 
                    //     current wall (var wall)
                    WallIntersectionInfo intersectionInfo = new WallIntersectionInfo(this, wall, referenceDirection);

                    // 3c) For each of the possible intersecting "directions", determine which 
                    //     wall(s) intersect and add them to the intersection info.
                    for (int i = 0; i < angles.Length; i++)
                    {
                        if (walls[i] == null) continue;


                        List<Wall> intersectingWallsCollection = intersectionInfo.GetIntersectingWalls(angles[i]);
                        foreach (Wall wallOpposite in walls[i].GetValuesAs<Wall>())
                        {
                            // Skip walls that are in the process of being joined to the model
                            if (!wallOpposite.IsWallInitialized)
                                continue;

                            if (wall == wallOpposite)
                            {
                                intersectionInfo.SourceWallIsPassThrough = true;
                            }
                            else if (wall.IsWallIntersectingAt(cornerH, wallOpposite, WallBoundsType.FramingInline, false, intersectionTolerance))
                            {
                                intersectingWallsCollection.Add(wallOpposite);
                            }
                        }
                    }

                    // Append the intersection info for the current wall (var wall) to the result.
                    result.Add(wall.Id, intersectionInfo);
                }


            /* NOTE on 3c!!!
             * FOR YING: The code in 3c could be written as below and step 2 then 
             * removed completely. However, this would create many redundant calls to 
             * GetWalls and AtAngle methods for each wall in the source collection. 
             * Doing it at the start of the method, outside the loop, creates a little 
             * more code and a less elegant looking loop, but here performance is a 
             * fair consideration */
            //foreach (int angle in new int[] { 90, 180, 270 })
            //{
            //    var wallsOpposite = this.GetWalls(referenceDirection.AtAngle(angle));
            //    if (wallsOpposite == null) continue;

            //    foreach (Wall wallOpposite in wallsOpposite.GetValuesAs<Wall>())
            //    {
            //        if (wall != wallOpposite && wall.OverlapsYWith(wallOpposite))
            //            intersectionInfo.GetIntersectingWalls(angle).Add(wallOpposite);
            //    }

            //}
        }


        private ModelPoint GetFlashingOrigin(Wall wallA, Wall wallB)
        {
            if (wallA.Axis.GetHorizontalAngleTo(wallB.Axis) != 90)
                throw new Exception("Walls must meet at a right angle");

            double x = wallA.Axis == ModelAxis.Z ? wallA.SheetingOuterCoordinate : wallB.SheetingOuterCoordinate;
            double z = wallA.Axis == ModelAxis.X ? wallA.SheetingOuterCoordinate : wallB.SheetingOuterCoordinate;

            return new ModelPoint(x, 0, z);
        }

        public Wall FindMergeableWall(int direction, Wall refWall)
        {
            return FindMergeableWall(direction, refWall.TopHeightCoordinate, refWall.BottomHeightCoordinate, refWall.WallFaceDirection);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="direction"></param> indicates the direction we want to find a mergable wall -1 indicates "Previous" direction, 1 indicates "Next" direction
        /// <param name="topHeightCoordinate"></param>
        /// <param name="bottomHeightCoordinate"></param>
        /// <param name="faceDirection"></param>
        /// <param name="hTolerance"> </param>
        /// <returns></returns>
        public Wall FindMergeableWall(int direction, double topHeightCoordinate, double bottomHeightCoordinate, ModelAxisDirection faceDirection, double hTolerance = ModelPoint.C_PRECISION)
        {
            //TODO: Maybe consider adding a universal enum to describe Previous and Next
            if (direction != -1 && direction != 1)
                throw new ArgumentOutOfRangeException("direction", "direction param can only take value -1 or 1");

            //deduct the reference direction from params
            AssociativeCollectionPropertyValue refDirWalls;
            ModelAxis perpendicularDir;
            switch (faceDirection)
            {
                    //search for endwall
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    refDirWalls = direction == -1 ? RearWalls : FrontWalls;
                    perpendicularDir = ModelAxis.X;
                    break;

                    //search for sidewall
                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Front:
                    refDirWalls = direction == -1 ? LeftWalls : RightWalls;
                    perpendicularDir = ModelAxis.Z;
                    break;

                default: 
                    throw  new ArgumentOutOfRangeException("faceDirection");
            }

            Wall mergeableWall = null;

            if (!HasAnyWallsOnAxis(perpendicularDir))
            {
                foreach (Wall wall in refDirWalls.Values)
                {
                    if (wall.WallFaceDirection == faceDirection && 
                        (wall.TopHeightCoordinate > (topHeightCoordinate - hTolerance) && wall.TopHeightCoordinate < (topHeightCoordinate + hTolerance)) && 
                        (wall.BottomHeightCoordinate > (bottomHeightCoordinate - hTolerance) && wall.BottomHeightCoordinate < (bottomHeightCoordinate + hTolerance)))
                    {
                        mergeableWall = wall;
                        break;
                    }
                }
            }

            return mergeableWall;
        }




        /// <summary>
        /// Returns the combined wall face direction of all walls in the specified collection. This 
        /// method will either return ModelAxisDirection.NONE (if there are no walls in the collection), 
        /// a single direction (if all walls in the collection face the same way), or a combined 
        /// direction value (if walls in the collection face in both possible directions).
        /// </summary>
        /// <param name="cornerEdge">Specifies which wall collection to read. Valid values are 
        /// front/left/right/rear.</param>
        /// <returns></returns>
        public ModelAxisDirection GetWallsFaceDirection(ModelAxisDirection cornerEdge)
        {
            AssociativeCollectionPropertyValue walls = this.GetWalls(cornerEdge);
            ModelAxisDirection result = ModelAxisDirection.NONE;

            foreach (Wall wall in walls.GetValuesAs<Wall>())
            {
                if (wall.WallFaceDirection == ModelAxisDirection.NONE)
                    throw new Exception("Wall Face Direction in wall joined to wall corner is invalid!");

                if (wall.WallFaceDirection == result)
                    continue;

                if ((result != ModelAxisDirection.NONE) && (wall.WallFaceDirection != result.AtHorizontalAngle(180))) // Will throw exception if "result" is not currently a single direction
                    throw new Exception("Invalid wall face direction encountered within collection. Wall face directions in a single WallCorner Walls collection should be at 180 degrees to one another!");

                result |= wall.WallFaceDirection;

                // If we have picked up two directions then we can quit early
                if (
                    (result == (ModelAxisDirection.Left | ModelAxisDirection.Right)) ||
                    (result == (ModelAxisDirection.Front | ModelAxisDirection.Rear))
                    )
                    break;
            }

            return result;
        }


        /// <summary>
        /// Determines the best direction for the open=face of the mullion C-section to face for this corner.
        /// </summary>
        /// <returns></returns>
        public ModelAxisDirection GetMullionOpenFaceDirection()
        {
            // Default direction is Left or Right according to portal frame
                ModelAxisDirection result = this.PortalFrame.OpenFaceDirection;
                ModelAxis resultAxis = ModelAxis.X;


            // STEP 1: Determine whether the mullion should be turned so that its long side is 
            //         perpendicular to the portal frame (open face direction front or rear / 
            //         on Z axis). This situation only occurs for "standalone" end walls. 
            //
            //         If two end walls with opposite face directions meet at a mullion, or if 
            //         a corner is formed then the mullion should be turned long side parallel 
            //         to the portal frame.
                if ((RightWalls.Count == 0) && (LeftWalls.Count == 0))
                {
                    // There are no walls entering this corner from left or right. Check 
                    // existence and face direction(s) of walls entering from front and rear.

                    ModelAxisDirection rearWallsDirections = GetWallsFaceDirection(ModelAxisDirection.Rear);
                    ModelAxisDirection frontWallsDirections = GetWallsFaceDirection(ModelAxisDirection.Front);

                    if (
                        (rearWallsDirections.IsSingleHorizontalDirection() && frontWallsDirections.IsSingleHorizontalDirection() && (rearWallsDirections == frontWallsDirections)) ||
                        (rearWallsDirections.IsSingleHorizontalDirection() && frontWallsDirections == ModelAxisDirection.NONE) ||
                        (frontWallsDirections.IsSingleHorizontalDirection() && rearWallsDirections == ModelAxisDirection.NONE)
                        )
                    {
                        // Mullion should be oriented "perpendicular" to portal frame
                        resultAxis = ModelAxis.Z;
                    }
                }


            // STEP 2: Determine which direction the mullion's open face should point now that 
            //         we have determined which "orientation" (parallel or perpendicular) it 
            //         should be in
                switch (resultAxis)
                {
                    case ModelAxis.X:
                        // Attempt to orient the mullion to turn it "inwards" 
                        // along a stand-alone side wall
                        if (FrontWalls.Count == 0 && RearWalls.Count == 0)
                        {
                            if (LeftWalls.Count > 0 && RightWalls.Count == 0)
                                result = ModelAxisDirection.Left;
                            else if (RightWalls.Count == 0 && LeftWalls.Count > 0)
                                result = ModelAxisDirection.Right;
                        }
                        break;

                    case ModelAxis.Z:
                        // Attempt to orient the mullion to turn it "inwards" 
                        // along a stand-alone end wall

                        // No need to check for absence of left/right walls as mullion 
                        // will only be set "perpendicular" if there are no left/right walls.
                        if (FrontWalls.Count > 0 && RearWalls.Count == 0)
                            result = ModelAxisDirection.Front;
                        else if (FrontWalls.Count == 0 && RearWalls.Count > 0)
                            result = ModelAxisDirection.Rear;
                        else
                            // We have walls entering from both front and rear of the corner.
                            // Point open face of mullion towards outside of 
                            // shed (so that it has the best appearance looking from inside)
                            result = (this.GridlineZ.Coordinate > 0)
                                         ? ModelAxisDirection.Front
                                         : ModelAxisDirection.Rear;
                        break;
                }

            // RETURN: A direction
            return result;
        }

        public void FormatWallOffsets()
        {
            DoFormatWallOffsets(ModelAxisDirection.Rear);
            DoFormatWallOffsets(ModelAxisDirection.Front);
            DoFormatWallOffsets(ModelAxisDirection.Left);
            DoFormatWallOffsets(ModelAxisDirection.Right);
        }

        private void DoFormatWallOffsets(ModelAxisDirection direction)
        {
            if (!this.IsWallCornerInitialized)
                return;

            AssociativeCollectionPropertyValue walls = this.GetWalls(direction);

            foreach (Wall wall in walls.GetValuesAs<Wall>())
            {
                this.DoFormatWallOffsets(wall, direction);
            }
        }

        protected void DoFormatWallOffsets(Wall wall, ModelAxisDirection direction)
        {
            // STEP 1: Check wall state and relationship to this corner and abort 
            //         if nothing to do
                if (!wall.IsWallInitialized)
                    return;

                WallEnd wallEndOfCorner = this.GetEndForWall(wall);
                
                if (wallEndOfCorner == WallEnd.NONE || this.Support == null)
                    return;

            // STEP 2: Initialise working variables
                double sheetOffset = 0.0;
                double girtOffset = 0.0;
                double girtThickness = this.Building.GirtDepth;
                double supportThickness = wall.Axis == ModelAxis.X ? this.Support.SupportXSize : this.Support.SupportZSize;

                bool junctionInsideCornerFlush = false;
                bool junctionInsideCorner = false;

                bool junctionTFlush = false;
                bool junctionT = false;

                bool junctionOutsideCornerFlush = false;
                bool junctionOutsideCorner = false;

            // STEP 3: Perform tests on intersecting walls
                WallIntersectionInfo intersectingWalls = this.GetWallIntersectionInfo(wall);
                if (intersectingWalls != null && intersectingWalls.Count > 0)
                {
                    // Determine corner types
                    // Inside corner (where two walls meet at right angles with their sheeting facing "into" the L).
                    junctionInsideCorner = intersectingWalls.ContainsInsideCorner(out junctionInsideCornerFlush);

                    // Junction where two walls form an "inside corner" but where wall face 
                    // directions don't "coincide" because the other wall's sheeting faces 
                    // "outwards" away from the corner
                    junctionT = intersectingWalls.ContainsTJunction(out junctionTFlush);
                        
                    // Junction where two walls form an "outside corner"
                    junctionOutsideCorner = intersectingWalls.ContainsOutsideCorner(out junctionOutsideCornerFlush);


                    if (junctionInsideCorner)
                    {
                        sheetOffset = -supportThickness - ((junctionInsideCornerFlush) ? 0.0 : girtThickness);
                        girtOffset = 0.0;
                    } 
                    else if (junctionT)
                    {
                        sheetOffset = (junctionTFlush) ? 0.0 : girtThickness;
                        girtOffset = 0.0;
                    } 
                    else if (junctionOutsideCorner)
                    {
                        sheetOffset = (junctionOutsideCornerFlush) ? 0.0 : girtThickness;
                        girtOffset = (wall.Axis == ModelAxis.Z) ? 
                            ((junctionOutsideCornerFlush) ? 0.0 : girtThickness) :
                            0.0;
                    } 
                }

            // STEP 4: Perform test for end wall ending on an awning or building column.
                if (wall.Axis == ModelAxis.Z && (this.Support is Column || this.Support is AwningColumn))
                {
                    // Always apply an offset to end-walls that end at columns / awning columns (so that 
                    // wall end lines up with edge of building and makes an easy location to attach 
                    // down-pipes from guttering

                    if (junctionInsideCorner || junctionT)
                        girtOffset = 0.0;
                    else
                        girtOffset = girtThickness;

                    sheetOffset = girtThickness;
                }

            // STEP 5: Perform test for "flush aligned" walls meeting mullions or columns "in-line" 
            //         with the girts
                if (wall.WallAlignment == WallAlignment.Flush && wall.Axis == ModelAxis.Z && this.Support.OpenFaceDirection.GetAxis() == ModelAxis.X)
                {
                    girtOffset = -this.Support.SupportZSize;
                }

            // STEP 5: Apply offsets
                wall.SetSheetingOffset(wallEndOfCorner, sheetOffset, PropertySetArgs.SystemSpecifiedValue);
                wall.SetGirtOffset(wallEndOfCorner, girtOffset, PropertySetArgs.SystemSpecifiedValue);
        }


        /// <summary>
        /// Formats the support at the wall corner's location (if it is a mullion)
        /// </summary>
        public void FormatSupport()
        {
            // STEP 1: Determine current support
                this.RefreshSupport();

            // STEP 2: Create support if necessary
                bool formatSupportDirection = true;
                if (this.Support == null)
                {
                    Mullion newMullion = new Mullion(this.Environment)
                                         {
                                             Domain = this.Domain,
                                             InitialState = ObjectInitState.New,
                                             OpenFaceDirection = GetMullionOpenFaceDirection(),
                                             SupportOriginZGridline = GridlineZ,
                                             SupportOriginXGridline = GridlineX
                                         };

                    // FLAG not to attempt another set of the mullion open face 
                    // direction (we've already done it)
                    formatSupportDirection = false;

                    // Refresh support again (to set up circular links)
                    this.RefreshSupport();
                }

            // STEP 3: Format support offsets
                if (formatSupportDirection)
                {
                    this.FormatSupportDirection();    
                }
                
                this.FormatSupportOffsets();
        }

        public void FormatSupportDirection()
        {
            if (!IsWallCornerInitialized)
                return;

            Mullion supportMullion = Support as Mullion;
            if (supportMullion == null)
                return;

            //Set the default direction
            supportMullion.OpenFaceDirection = GetMullionOpenFaceDirection();
        }

        public void FormatSupportOffsets()
        {
            // STEP 1: Abort if not possible to proceed
                //TODO: this is here due to execution order... check how to make this more robust
                if (!this.IsWallCornerInitialized)
                    return;

                Mullion supportMullion = Support as Mullion;
                if (supportMullion == null)
                    return;

                double xOffset;
                double zOffset;


            // STEP 2: Calculate / Update X Offset
                switch (supportMullion.OpenFaceDirection)
                {
                    case ModelAxisDirection.Right:
                    case ModelAxisDirection.Left:
                        // OPTION 2a: Mullion is oriented long-side "parallel" to rafter/portal 
                        //            frame. This alignment is easy - it always sits neatly 
                        //            centred under the rafter since the member sizes are 
                        //            chosen so that the short side is equal to the short side 
                        //            of the rafter/columns.
                        
                            xOffset = 0.0;

                            //xOffset = -(supportMullion.SupportXSize / 2);
                            break;

                    case ModelAxisDirection.Rear:
                    case ModelAxisDirection.Front:
                        // OPTION 2b: Mullion is oriented "perpendicular" to rafter/portal frame
                            ModelAxisDirection mullionDirection = ModelAxisDirection.Left;
                            WallAlignment mullionAlignment = WallAlignment.Outside;

                            //The only scenario for this type of layout is the wall corner is supporting end wall(s) only 
                            //as it's rear or front wall. And all end walls are facing the same direction
                            EndWall endWall = null;
                            if (RearWalls.Count > 0)
                                endWall = RearWalls.GetValue(RearWalls.FirstKey) as EndWall;
                            else if (FrontWalls.Count > 0)
                                endWall = FrontWalls.GetValue(FrontWalls.FirstKey) as EndWall;

                            
                            if (endWall != null)
                            {
                                mullionDirection = endWall.WallFaceDirection.ToInverse();
                                mullionAlignment = endWall.WallAlignment;
                            }
                            else
                            {
                                // This should not happen with system specified values, but if some 
                                // user preference has overridden the normal layout rules then we may 
                                // have a perpendicular-aligned mullion attached to a standalone sidewall.

                                if(LeftWalls.Count > 0)
                                    mullionDirection = ModelAxisDirection.Right;

                                //For side wall entering corner from right, we use mullionDirection Left(default)
                            }

                            double mullionAlignmentOffset = (mullionAlignment == WallAlignment.Flush) 
                                ? Building.RafterProfileBreadth 
                                : 0.0;

                            switch (mullionDirection)
                            {
                                case ModelAxisDirection.Left:
                                    xOffset = (Building.RafterProfileBreadth / 2) - mullionAlignmentOffset - (supportMullion.SupportXSize / 2.0);
                                    break;

                                case ModelAxisDirection.Right:
                                    xOffset = -(Building.RafterProfileBreadth / 2) + mullionAlignmentOffset + (supportMullion.SupportXSize / 2.0);
                                    break;

                                default:
                                    throw new Exception("Error calculating mullion alignment direction");
                            }
                        break;

                    default:
                        throw new Exception("Invalid mullion open face direction.");
                }


            // STEP 3: Calculate / Update Z Offset
                double zGirtOffset = 0.0;
                if (LeftWalls.Values.Any() || RightWalls.Values.Any())
                {
                    zGirtOffset = Building.GirtDepth;
                }

                switch (GridlineZ.PrimaryWallDirectionEffective)
                {
                    case ModelAxisDirection.Rear:
                        zOffset = zGirtOffset + (supportMullion.SupportZSize / 2.0);
                        break;

                    case ModelAxisDirection.Front:
                        zOffset = -((supportMullion.SupportZSize / 2.0) + zGirtOffset);
                        break;

                    default:
                        throw new Exception("Invalid GridlineZ PrimaryWallDirection.");
                }


            // STEP 4: Apply offsets
                supportMullion.SetSimplePropertyValue(Mullion.EntityType.PROPNAME_ZOffset, zOffset, PropertySetArgs.SystemSpecifiedValue);
                supportMullion.SetSimplePropertyValue(Mullion.EntityType.PROPNAME_XOffset, xOffset, PropertySetArgs.SystemSpecifiedValue);
                
        }


        /// <summary>
        /// Determines which support (if any) is located at the wall corner's position
        /// </summary>
        /// <returns></returns>
        public IWallSupport GetSupportAtCornerLocation()
        {
            // STEP 1: Determine intersection location. ABORT if not possible to continue
                PortalFrame portalFrame = this.PortalFrame;
                Gridline zGridline = this.GridlineZ;
                if (portalFrame == null || zGridline == null)
                    return null;

            // STEP 2: Detect whether our current position has a fixed support (e.g. column/awning column)
                IWallSupport locationFixedSupport = WallCorner.FindWallCornerSupportFixed(portalFrame, this.GridlineZ, raiseExceptions:true);
                if (locationFixedSupport != null)
                    return locationFixedSupport;

            // STEP 3: Find any mullion at the intersection of this corner's gridlines
                double tolerance = this.Building.MullionProfileDepth;
                NumericRange toleranceRange = new NumericRange(ComparisonOperator.GTE, zGridline.Coordinate - tolerance, ComparisonOperator.LTE, zGridline.Coordinate + tolerance);

                return Mullion.FindMullionNearestTo(portalFrame, this.GridlineZ, targetCoordinate:null, zCoordinateRange:toleranceRange);
        }


        /// <summary>
        /// Refreshes the Support property and maintains an OwnerComponent back-pointer to 
        /// this corner in linked mullions
        /// </summary>
        private void RefreshSupport()
        {
            // STEP 1: Abort if not possible to proceed
                if (!this.IsRenderable)
                    return;

            // STEP 2: Get current corner support
                IWallSupport supportPrevious = this.Support;

            // STEP 2: Get support currently at corner location
                IWallSupport supportAtLocation = this.GetSupportAtCornerLocation();

            // STEP 3: ABORT if nothing to do
                if (supportPrevious == supportAtLocation)
                    return;

                // TODO: Consider adding test to see if different mullion instances are at the same location

            // STEP 4: Assign Support reference
                this.Support = supportAtLocation;

            // STEP 5: Maintain OwnerComponent reference
                Mullion mullionAtLocation = supportAtLocation as Mullion;
                if (mullionAtLocation != null && mullionAtLocation.OwnerComponent != this)
                {
                    mullionAtLocation.OwnerComponent = this;
                }

                Mullion mullionPrevious = supportPrevious as Mullion;
                if (mullionPrevious != null && mullionPrevious.OwnerComponent == this)
                {
                    mullionPrevious.OwnerComponent = null;
                }
        }


        /// <summary>
        /// Updates the IsMergable property, depending on whuch types of walls are joined to the corner
        /// </summary>
        public void RefreshIsMergable()
        {
            this.IsMergable = true;
            foreach (Wall wall in AllWalls)
            {
                if (wall.IsUserRelocatable && this.GetEndForWall(wall) != WallEnd.NONE)
                {
                    IsMergable = false;
                    break;
                }
            }
        }



        ///// <summary>
        ///// Attaches this wall corner to an IWallCornerSupport at the corner's location (e.g. a Column, 
        ///// Awning Column, or Mullion). If no support already exists at the corner's location then one 
        ///// will be created (a Mullion).
        ///// 
        ///// Called on Creation and on change of gridline properties
        ///// </summary>
        //private void RefreshSupport()
        //{
        //    // STEP 1: Abort if not possible to proceed
        //        //TODO: this is here due to execution order... check how to make this more robust
        //        var building = this.Building;
        //        if (building == null)
        //            return;

        //    // STEP 2: invalidate PortalFrame property
        //        this._portalFrame = null;

        //    // STEP 3: Detect whether our current position has a fixed support (e.g. column/awning column)
        //        IWallSupport locationFixedSupport = WallCorner.FindWallCornerSupportFixed(GridlineX, GridlineZ);

        //    // STEP 4: Determine whether the current support is still valid, attaching or creating a 
        //    //         new support if necessary
        //        IWallSupport newSupport = null;
        //        if (locationFixedSupport != null)
        //        {
        //            // OPTION 1: There is a fixed support at our current location. If we're already 
        //            //           using it then we don't need to do anything further.

        //            if (this.Support == locationFixedSupport)
        //                return;     // Support is current. Nothing more to do.

        //            // We will set this corner's support to the fixed support at our current position
        //            newSupport = locationFixedSupport;
        //        } 
        //        else
        //        {
        //            // OPTION 2: There is no fixed support at our current location. Determine whether 
        //            //           we need to create a mullion - or if our current support is "correct" 
        //            //           (i.e. also at our current location)

        //            if ((this.Support != null) && (this.Support.SupportOriginXGridline == this.GridlineX) && (this.Support.SupportOriginZGridline == this.GridlineZ))
        //                return;     // Our current support is at the correct gridline intersection. Nothing more to do.

        //            // Create a new mullion to be used as our support
        //                var newMullion = new Mullion(this.Environment);
        //                newMullion.Domain = this.Domain;
        //                newMullion.InitialState = ObjectInitState.New;
        //                newMullion.OpenFaceDirection = this.GetMullionOpenFaceDirection();
        //                newMullion.SupportOriginZGridline = GridlineZ;
        //                newMullion.SupportOriginXGridline = GridlineX;
                        
        //            // FLAG the new mullion as our new support (to be set in next step)
        //                newSupport = newMullion;
        //        }

        //    // STEP 5: Record old support (for use later) and assign to new support
        //        var oldSupportMullion = this.Support as Mullion;

        //        this.Support = newSupport;

        //    // STEP 6: delete old support    
        //        if (oldSupportMullion != null)
        //        {
        //            //TODO: need to check other dependent components?
        //            oldSupportMullion.OwnerComponent = null;
        //            //(oldSupportMullion.Parent as IMullionParent).Mullions.DeleteValue(oldSupportMullion.Index, PropertySetArgs.SystemSpecifiedValue);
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
            this.InvalidateFormatting();
        }

        //protected override void OnComponentAdded(Building building)
        //{
        //    base.OnComponentAdded(building);

        //    if (!this.IsReading && !building.IsReading)
        //    {
        //        this.RefreshSupport();    
        //    }
        //}

        protected override void OnComponentRemoved(Building building)
        {
            base.OnComponentRemoved(building);

            Mullion oldSupportMullion = this.Support as Mullion; 
            if (oldSupportMullion != null)
            {
                //TODO: need to check other dependent components?
                //TODO: if we don't supress change notification, an exception will be thrown - find out why
                //(oldSupportMullion.Parent as IMullionParent).Mullions.DeleteValue(oldSupportMullion.Index, PropertySetArgs.SystemSpecifiedValue);
                oldSupportMullion.OwnerComponent = null;
            }
        }

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            if (e.Property != null && !this.IsReading)
            {
                switch (e.Property.Name)
                {
                    case EntityType.PROPNAME_Support:
                    {
                        if (!this.IsReading)
                        {
                            FormatSupportDirection();
                            FormatSupportOffsets();
                        }

                        SimplePropertyChangedArgs eNative = e as SimplePropertyChangedArgs;
                        if (eNative != null)
                        {
                            //Unset the previous Mullion's OwnerComponent property
                            if (eNative.PreviousValue.Value is Mullion)
                                ((Mullion)(eNative.PreviousValue.Value)).OwnerComponent = null;

                            //Set the new Mullion's OwnerComponent property
                            if (eNative.NewValue.Value is Mullion)
                                ((Mullion)(eNative.NewValue.Value)).OwnerComponent = this;

                            //Unset event handler
                            if (eNative.PreviousValue.Value is AwningColumn)
                                ((AwningColumn) (eNative.PreviousValue.Value)).EntityPropertyChanged -=
                                    HandleSupportPropertyChanged;

                            //Set event handler
                            if (eNative.NewValue.Value is AwningColumn)
                                ((AwningColumn) (eNative.NewValue.Value)).EntityPropertyChanged +=
                                    HandleSupportPropertyChanged;

                            //Set Gridlines
                            if (eNative.NewValue.Value is IWallSupport)
                            {
                                SetSimplePropertyValue(WallCorner.EntityType.PROPNAME_GridlineX,
                                                       ((IWallSupport) (eNative.NewValue.Value)).SupportOriginXGridline,
                                                       PropertySetArgs.SystemSpecifiedValue);

                                SetSimplePropertyValue(WallCorner.EntityType.PROPNAME_GridlineZ,
                                                       ((IWallSupport)(eNative.NewValue.Value)).SupportOriginZGridline,
                                                       PropertySetArgs.SystemSpecifiedValue);
                            }
                        } 
                    }
                    break;
                }
            }

            //base implementation
            base.OnEntityPropertyChanged(e);
        }

        private void HandleSupportPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            // STEP 1: Validate state / arguments
            AwningColumn support = e.Entity as AwningColumn;
            if (support == null) return;
            if (e.Property.Name != AwningColumn.EntityType.PROPNAME_GridlineZ) return;

            SimplePropertyChangedArgs eNative = e as SimplePropertyChangedArgs;
            if (eNative == null) return;

            // STEP 2: Re assign GridlineZ
            Gridline curr = eNative.NewValue.Value as Gridline;
            SetSimplePropertyValue(WallCorner.EntityType.PROPNAME_GridlineZ, curr,
                                                    PropertySetArgs.SystemSpecifiedValue);

        }

        /// <summary>
        /// Determines which direction (rear, front, left, right) the specified walls collection represents.
        /// </summary>
        /// <param name="walls"></param>
        /// <returns></returns>
        public ModelAxisDirection GetWallsDirection(AssociativeCollectionPropertyValue walls)
        {
            if(walls == null)
                throw new ArgumentOutOfRangeException("walls", "unable to determine direction for null collection");

            if(walls == this._rearWalls)
                return ModelAxisDirection.Rear;
            
            if(walls == this._frontWalls)
                return ModelAxisDirection.Front;
            
            if(walls == this._leftWalls)
                return ModelAxisDirection.Left;
            
            if(walls == this._rightWalls)
                return ModelAxisDirection.Right;
            

            return ModelAxisDirection.NONE;
        }

        public AssociativeCollectionPropertyValue GetWalls(ModelAxisDirection direction)
        {
            switch (direction)
            {
                case ModelAxisDirection.Rear:
                    return this.RearWalls;

                case ModelAxisDirection.Front:
                    return this.FrontWalls;

                case ModelAxisDirection.Left:
                    return this.LeftWalls;

                case ModelAxisDirection.Right:
                    return this.RightWalls;

                default:
                    throw new ArgumentOutOfRangeException("direction", "Invalid direction, accepted values are Front, Rear, Left and Right");
            }
        }

        public void GetWalls(ModelAxis axis, out AssociativeCollectionPropertyValue lowDir, out AssociativeCollectionPropertyValue highDir)
        {
            switch(axis)
            {
                case ModelAxis.X:
                    lowDir = this.LeftWalls;
                    highDir = this.RightWalls;
                    return;

                case ModelAxis.Z:
                    lowDir = this.RearWalls;
                    highDir = this.FrontWalls;
                    return;

                default:
                    throw new ArgumentOutOfRangeException("axis");
            }
        }


        /// <summary>
        /// Gets the specified flashing info collection, building/refreshing it if necessary
        /// </summary>
        /// <param name="flashingDirection">Left, Right, Front or Rear to indicate which "quadrant" 
        /// to return flashing information for. 
        /// <para>The quadrant is from the specified direction to 90 degrees clockwise from that 
        /// direction. E.G. Rear would return flashing for the Rear/Right quadrant.</para></param>
        /// <returns></returns>
        public WallFlashingInfoCollection GetFlashingInfo(ModelAxisDirection flashingDirection)
        {
            /*
             *                   --+ <-- Outside corner flashing on 
             *    ----------------+|     "Rear Quadrant" (Rear/Right)
             *    --------------+ |
             *               --+| | 
             *                 || |
             * Inside Corner    | |
             * Flashing in 
             * "Front" 
             * quadrant 
             * (Front/Left)
             * 
             */

            WallFlashingInfoCollection result = DoGetFlashingInfo(flashingDirection);
            if (result == null)
            {
                result = DoBuildFlashingInfo(flashingDirection);
                DoSetFlashingInfo(flashingDirection, result);
            }

            return result;
        }


        private void DoSetFlashingInfo(ModelAxisDirection flashingDirection, WallFlashingInfoCollection value)
        {
            switch (flashingDirection)
            {
                case ModelAxisDirection.Rear:
                    this._flashingsInfoRear = value;
                    break;

                case ModelAxisDirection.Front:
                    this._flashingsInfoFront = value;
                    break;

                case ModelAxisDirection.Left:
                    this._flashingsInfoLeft = value;
                    break;

                case ModelAxisDirection.Right:
                    this._flashingsInfoRight = value;
                    break;

                default:
                    throw new ArgumentOutOfRangeException("direction", "Invalid direction, accepted values are Front, Rear, Left and Right");
            }
        }


        private WallFlashingInfoCollection DoGetFlashingInfo(ModelAxisDirection flashingDirection)
        {
            switch (flashingDirection)
            {
                case ModelAxisDirection.Rear:
                    return _flashingsInfoRear;

                case ModelAxisDirection.Front:
                    return _flashingsInfoFront;

                case ModelAxisDirection.Left:
                    return _flashingsInfoLeft;

                case ModelAxisDirection.Right:
                    return _flashingsInfoRight;

                default:
                    throw new ArgumentOutOfRangeException("direction", "Invalid direction, accepted values are Front, Rear, Left and Right");
            }
        }


        private const double C_INTERSECTION_TOLERANCE = (60.0 * 2) + 240.0;

        private class WallCornerWallInfo
        {
            public WallCornerWallInfo(WallCorner wallCorner, ModelAxisDirection flashingDirection, Wall wall)
            {
                this.WallCorner = wallCorner;
                this.Wall = wall;
                this.FlashingDirection = flashingDirection;

                this.WallEnd = wallCorner.GetEndForWall(wall);
                this.WallIntersectionHCoordinate = wallCorner.GetEndHCoordinateForWall(wall);

                //int wallFaceAngle = intersectingWalls.GetAngleTo(wall.WallFaceDirection);

                this.FlashingOrientation = GetFlashingOrientation(wall, flashingDirection);
                this.FlashingOriginPoint = wallCorner.GetFlashingOriginPoint(flashingDirection, wall);

            }


            public WallCorner WallCorner { get; private set; }

            public Wall Wall { get; private set; }

            public ModelAxisDirection FlashingDirection { get; private set; }


            /// <summary>
            /// "wallHandedness"
            /// </summary>
            public WallFlashingOrientation FlashingOrientation { get; private set; }


            /// <summary>
            /// "originPoint"
            /// </summary>
            public ModelPoint FlashingOriginPoint { get; private set; }


            public WallEnd WallEnd { get; private set; }

            public double WallIntersectionHCoordinate { get; private set; }


            /// <summary>
            /// Gets the direction (from the wall corner) that the subject wall belongs in
            /// </summary>
            public ModelAxisDirection WallCornerCollectionDirection
            {
                get
                {
                    return this.FlashingDirection.ToInverse();
                }
            }

            /// <summary>
            /// "intersectingWalls"
            /// </summary>
            public WallIntersectionInfo IntersectionInfo
            {
                get
                {
                    return this._intersectionInfo ?? (this._intersectionInfo = this.WallCorner.GetWallIntersectionInfo(this.Wall));
                }
            }

            private WallIntersectionInfo _intersectionInfo;

            /// <summary>
            /// Get angle from reference wall end to wall face
            /// </summary>
            public int WallFaceAngle
            {
                get
                {
                    return this.IntersectionInfo.GetAngleTo(this.Wall.WallFaceDirection);
                }
            }


        }




        private WallFlashingInfoCollection DoBuildFlashingInfo(ModelAxisDirection flashingDirection)
        {
            // STEP 1: Initialise result
            WallFlashingInfoCollection result = new WallFlashingInfoCollection();

            // STEP 2: Initialise working variables
                ModelAxisDirection wallDirection = flashingDirection.ToInverse();
                AssociativeCollectionPropertyValue walls = this.GetWalls(wallDirection);

            // STEP 3: ABORT if we cannot continue
                if (walls == null)
                    return null;

            // STEP 4: Iterate over each wall meeting the corner from the opposite side to the flashing 
            //         we are populating. 
                foreach (Wall wall in walls.GetValuesAs<Wall>())
                {
                    // This method will also investigate walls that intersect with the 
                    // target wall ("wall").
                    this.DoBuildFlashingInfo_ProcessWall(result, flashingDirection, wall);
                }

            // RETURN: FlashingInfo collection
            return result;
        }


        private void DoBuildFlashingInfo_ProcessWall(WallFlashingInfoCollection result, ModelAxisDirection flashingDirection, Wall wall )
        {
            // STEP 1: Check arguments / abort if we cannot continue
                if (!wall.IsWallInitialized)
                    return;

            // STEP 2: Get properties of wall
                WallCornerWallInfo wallInfo = new WallCornerWallInfo(this, flashingDirection, wall);
                ModelSpanCollection ySpans = wall.GetYSpansAt(wallInfo.WallIntersectionHCoordinate, WallBoundsType.Sheeting, GeometryType.AsConstructed, C_INTERSECTION_TOLERANCE);

            // STEP 3: Add default flashings for this flashing direction based on intersection 
            //         of specified wall
                // 3a) Add WO or "NoFlashing" to vertical ranges where the wall meets the corner
                    foreach (ModelSpan ySpan in ySpans)
                    {
                        if (ySpan.IsEmpty || double.IsInfinity(ySpan.Length) || double.IsNaN(ySpan.Min) || double.IsNaN(ySpan.Max))
                            continue;

                        if (wallInfo.IntersectionInfo.SourceWallIsPassThrough)
                        {
                            // OPTION 1: If source wall passes through corner, then add a "noflashing" item to block 
                            //           any other conflicting flashings
                            result.Add(
                                new WallFlashingInfo(
                                    this,
                                    wall,
                                    flashingDirection,
                                    WallFlashingType.NoFlashing,
                                    wallInfo.FlashingOrientation,
                                    null,
                                    ySpan.Min,
                                    ySpan.Max,
                                    wallInfo.FlashingOriginPoint
                                )
                            );
                        }
                        else
                        {
                            // OPTION 2: Add an end cap flashing for the wall. This is the "default" flashing.
                            result.Add(
                                new WallFlashingInfo(
                                    this,
                                    wall,
                                    flashingDirection,
                                    WallFlashingType.WO,
                                    wallInfo.FlashingOrientation,
                                    this.FlashingFinish,
                                    ySpan.Min,
                                    ySpan.Max,
                                    wallInfo.FlashingOriginPoint
                                    )
                            );
                        }
                    }

                // 3b) Handle ER Flashings due to openings in the intersecting wall overlapping the support
                    // This adds either ER flashing, or "no flashing" depending on flashingDirection.
                    this.DoBuildFlashingInfo_AddERFlashings(result, flashingDirection, wallInfo, wallInfo.Wall);


            // STEP 4: Handle walls that intersect with the reference wall at this corner
                this.DoBuildFlashingInfo_ProcessWall_Walls90(result, flashingDirection, wallInfo);
                this.DoBuildFlashingInfo_ProcessWall_Walls180(result, flashingDirection, wallInfo);
                this.DoBuildFlashingInfo_ProcessWall_Walls270(result, flashingDirection, wallInfo);
        }


        private void DoBuildFlashingInfo_ProcessWall_Walls90(WallFlashingInfoCollection result, ModelAxisDirection flashingDirection, WallCornerWallInfo wallInfo)
        {
            // Remove flashing for any remaining "T-Junctions" we may not have detected. 
            //
            //         This step also removes flashing for the "second wall" in an outside corner (we 
            //         only place corner flashing on the wall for whom the outside corner is formed 
            //         at 270 degrees. That way we avoid doubling up on flashings. Without this test 
            //         we would end up with both an outside corner flashing (belonging to one wall in 
            //         the outside corner) *and* a WO "end cap" flashing belonging to the other wall.
            foreach (Wall wallOpposite in wallInfo.IntersectionInfo.Walls90)
            {
                // Remove flashing for T junctions and outside corners where flashing 
                // will be installed in a different direction
                ModelSpanCollection verticalOverlaps;
                double wallH, wallOppositeH;
                if (
                    wallInfo.Wall.TryGetPerpendicularIntersectionDetails(
                        otherWall: wallOpposite, 
                        wallBoundsType: WallBoundsType.Sheeting, geometryType: GeometryType.AsConstructed, 
                        ySpans: out verticalOverlaps, thisHCoordinate: out wallH, otherWallHCoordinate: out wallOppositeH,
                        hTolerance: C_INTERSECTION_TOLERANCE)
                    )
                {
                    foreach (ModelSpan verticalOverlap in verticalOverlaps)
                    {
                        // Wall is not an outside corner (wall face directions are not in the right alignment). 
                        // We have a T-Junction
                        if (wallInfo.WallFaceAngle == 90 || wallOpposite.WallFaceDirection != wallInfo.WallCornerCollectionDirection)
                        {
                            result.Add(
                                new WallFlashingInfo(
                                    this,
                                    wallInfo.Wall,
                                    flashingDirection,
                                    WallFlashingType.NoFlashing,
                                    wallInfo.FlashingOrientation,
                                    null,
                                    verticalOverlap.Min,
                                    verticalOverlap.Max,
                                    wallInfo.FlashingOriginPoint
                                    )
                                );
                        }
                    }
                }

                // Handle ER Flashings due to openings in the intersecting wall overlapping the support
                if (wallOpposite.Axis == ModelAxis.Z)
                {
                    this.DoBuildFlashingInfo_AddERFlashings(result, flashingDirection, wallInfo, wallOpposite);
                }

            }
        }

        private void DoBuildFlashingInfo_ProcessWall_Walls180(WallFlashingInfoCollection result, ModelAxisDirection flashingDirection, WallCornerWallInfo wallInfo)
        {
            foreach (Wall wallOpposite in wallInfo.IntersectionInfo.Walls180)
            {
                //Wall wall = wallInfo.Wall;
                ModelSpanCollection verticalOverlaps;
                double wallOppositeH;

                if (
                    (
                        (wallInfo.Wall.WallFaceDirection == wallOpposite.WallFaceDirection) || (wallInfo.Wall.WallAlignment == WallAlignment.Flush)
                    ) 
                    && wallInfo.Wall.TryGetIntersectionDetailsAt(wallInfo.WallIntersectionHCoordinate, wallOpposite, WallBoundsType.Sheeting, GeometryType.AsConstructed, false, out verticalOverlaps, out wallOppositeH, C_INTERSECTION_TOLERANCE)
                    )
                {
                    foreach (ModelSpan verticalOverlap in verticalOverlaps)
                    {
                        result.Add(
                            new WallFlashingInfo(
                                this,
                                wallInfo.Wall,
                                flashingDirection,
                                WallFlashingType.NoFlashing,
                                wallInfo.FlashingOrientation,
                                null,
                                verticalOverlap.Min,
                                verticalOverlap.Max,
                                wallInfo.FlashingOriginPoint
                                )
                            );
                    }
                }
            }
        }

        private void DoBuildFlashingInfo_ProcessWall_Walls270(WallFlashingInfoCollection result, ModelAxisDirection flashingDirection, WallCornerWallInfo wallInfo)
        {
            // STEP 3: Test for outside corner flashing - or T-Junction
            foreach (Wall wallOpposite in wallInfo.IntersectionInfo.Walls270)
            {
                // 3a) Replace default WO flashing with CO (Corner) flashing where two walls 
                //     meet at an outside corner. Remove flashing entirely where we have a T junction
                    ModelSpanCollection verticalOverlaps;
                    double wallH, wallOppositeH;
                    if (
                        wallInfo.Wall.TryGetPerpendicularIntersectionDetails(
                            otherWall: wallOpposite,
                            wallBoundsType: WallBoundsType.Sheeting, geometryType: GeometryType.AsConstructed,
                            ySpans: out verticalOverlaps, thisHCoordinate: out wallH, otherWallHCoordinate: out wallOppositeH,
                            hTolerance: C_INTERSECTION_TOLERANCE)
                        )
                    {
                        foreach (ModelSpan verticalOverlap in verticalOverlaps)
                        {
                            if (wallInfo.IntersectionInfo.IsOutsideCorner(wallOpposite, 270))
                            {
                                // Add corner flashing
                                result.Add(
                                    new WallFlashingInfo(
                                        this,
                                        wallInfo.Wall,
                                        flashingDirection,
                                        WallFlashingType.CO,
                                        wallInfo.FlashingOrientation,
                                        this.FlashingFinish,
                                        verticalOverlap.Min,
                                        verticalOverlap.Max,
                                        wallInfo.FlashingOriginPoint
                                        )
                                    );
                            }
                            else if (wallInfo.WallFaceAngle == 270)
                            {
                                // Wall is not an outside corner (wall face directions are not in the right alignment). 
                                // We have a T-Junction

                                result.Add(
                                    new WallFlashingInfo(
                                        this,
                                        wallInfo.Wall,
                                        flashingDirection,
                                        WallFlashingType.NoFlashing,
                                        wallInfo.FlashingOrientation,
                                        null,
                                        verticalOverlap.Min,
                                        verticalOverlap.Max,
                                        wallInfo.FlashingOriginPoint
                                        )
                                    );
                            }
                        }
                    }

                // 3b) Handle ER Flashings due to openings in the intersecting wall overlapping the support
                    if (wallOpposite.Axis == ModelAxis.Z)
                    {
                        this.DoBuildFlashingInfo_AddERFlashings(result, flashingDirection, wallInfo, wallOpposite);
                    }
            }   // foreach (wallOpposite in ...)
        }




        /// <summary>
        /// If there is an opening intersecting the corner, then add an ER Flashing, or subtract flashing from intersecting walls
        /// </summary>
        /// <param name="result"></param>
        /// <param name="flashingDirection"></param>
        /// <param name="wall"></param>
        /// <param name="intersectingWall"></param>
        private void DoBuildFlashingInfo_AddERFlashings(WallFlashingInfoCollection result, ModelAxisDirection flashingDirection, WallCornerWallInfo wallInfo, Wall intersectingWall)
        {
            double intersectingWallOriginH = this.GetEndHCoordinateForWall(intersectingWall);
            
            ModelSpan ySpanOverall = intersectingWall.GetYSpanAt(intersectingWallOriginH, WallBoundsType.Sheeting, GeometryType.AsConstructed, C_INTERSECTION_TOLERANCE);
            ModelSpanCollection ySpans = intersectingWall.GetYSpansAt(intersectingWallOriginH, WallBoundsType.Sheeting, GeometryType.AsConstructed, C_INTERSECTION_TOLERANCE);

            ModelSpanCollection ySpansOpenings = new ModelSpanCollection(ySpanOverall);
            ySpansOpenings.Subtract(ySpans);
            if (ySpansOpenings.IsEmpty)
                return;


            if (!ySpansOpenings.IsEmpty)
            {
                foreach (ModelSpan ySpanOpening in ySpansOpenings)
                {
                    WallFlashingType flashingType = (flashingDirection.GetAxis() == ModelAxis.X && flashingDirection == intersectingWall.WallFaceDirection)
                        ? WallFlashingType.ER
                        : WallFlashingType.NoFlashing;


                    WallFlashingInfo erFlashing = new WallFlashingInfo(
                            this,
                            wallInfo.Wall,
                            flashingDirection,
                            flashingType,
                            wallInfo.FlashingOrientation,
                            this.FlashingFinish,
                            ySpanOpening.Min,
                            ySpanOpening.Max,
                            wallInfo.FlashingOriginPoint
                            );
                    erFlashing.TopAdditionalSupplied = 50.0;       // Add 50mm for "underlap" under sheet above door. Material List generator will add 100mm on top of this, for a total of 150mm extra (requested by YLSM)

                    result.Add(erFlashing);
                }
            }


            //// Determine whether there are any openings where "ER" flashing should be added
            //ModelSpan otherWallYSpanOverall = wallOpposite.GetYSpanAt(wallOppositeH, WallBoundsType.Sheeting, GeometryType.AsConstructed, C_INTERSECTION_TOLERANCE);
            //ModelSpanCollection otherWallYSpans = wallOpposite.GetYSpansAt(wallOppositeH, WallBoundsType.Sheeting, GeometryType.AsConstructed, C_INTERSECTION_TOLERANCE);
            //if (!otherWallYSpanOverall.IsEmpty)
            //{
            //    ModelSpanCollection otherWallYSpansOpenings = new ModelSpanCollection(otherWallYSpanOverall);
            //    otherWallYSpansOpenings.Subtract(otherWallYSpans);

            //    // If there is an opening intersecting the corner, then add an ER Flashing
            //    if (!otherWallYSpansOpenings.IsEmpty)
            //    {
            //        foreach (ModelSpan ySpanOpening in otherWallYSpansOpenings)
            //        {
            //            result.Add(
            //                new WallFlashingInfo(
            //                    wall,
            //                    flashingDirection,
            //                    WallFlashingType.ER,
            //                    wallHandedness,
            //                    null,
            //                    ySpanOpening.Min,
            //                    ySpanOpening.Max,
            //                    originPoint
            //                    )
            //            );
            //        }
            //    }
            //}


        }



        public static WallFlashingOrientation GetFlashingOrientation(Wall wall, ModelAxisDirection flashingDirection)
        {
            // Left and Right Hand (which are used to refer to flashing orientation) are relative 
            // to a direction looking along a wall towards the "end" in question. This direction 
            // is also the direction used to refer to the flashing collection.
            //
            //                  ^  Left / Right are relative to flashing direction
            //                  |
            //                  |
            //
            //  Left Hand <--  < ++-+  --> Right Hand
            //                 < |  |
            //                 < |+-+
            //                 < |
            //   Wall Sheeting < |
            //   (This wall is a "Left Hand" wall)
            // 
            ModelAxisDirection leftHandDirection = flashingDirection.AtHorizontalAngle(270);
            ModelAxisDirection rightHandDirection = flashingDirection.AtHorizontalAngle(90);
            ModelAxisDirection wallFaceDirection = wall.WallFaceDirection;


            if (wallFaceDirection == leftHandDirection)
                return WallFlashingOrientation.LeftHand;

            if (wallFaceDirection == rightHandDirection)
                return WallFlashingOrientation.RightHand;

            throw new ArgumentException(String.Format("Wall \"{0}\" does not have its face oriented in any expected direction. Cannot calculate flashing orientation for {1} collection.", Entity.GetTitleOrNameOrIdentity(wall), flashingDirection.ToString()));
        }





        //TODO add girt offset logic and rename to UpdateWallOffsets
        /*protected void UpdateWallSheetingOffset(ModelAxisDirection referenceDirection)
        {
            Wall wallReference = GetWalls(referenceDirection);
            Wall wall90 = GetWalls(referenceDirection.AtAngle(90));
            Wall wall180 = GetWalls(referenceDirection.AtAngle(180));
            Wall wall270 = GetWalls(referenceDirection.AtAngle(270));

            if (wallReference == null || wallReference == wall180)
                return;

            if (wallReference.End1WallCorner != this && wallReference.End2WallCorner != this)
                return;

            ModelAxisDirection wallRefenceSheetDir = wallReference == null ? ModelAxisDirection.NONE : wallReference.WallFaceDirection;
            ModelAxisDirection wall90SheetDir = wall90 == null ? ModelAxisDirection.NONE : wall90.WallFaceDirection;
            ModelAxisDirection wall180SheetDir = wall180 == null ? ModelAxisDirection.NONE : wall180.WallFaceDirection;
            ModelAxisDirection wall270SheetDir = wall270 == null ? ModelAxisDirection.NONE : wall270.WallFaceDirection;

            double girtOffset = Building.GirtHeight;
            double supportOffset = 0;
            if (referenceDirection == ModelAxisDirection.Rear || referenceDirection == ModelAxisDirection.Front)
                supportOffset = -((SupportFrontZCoord - SupportRearZCoord) + girtOffset);
            else
                supportOffset = -(Building.FramingProfileBreadth + girtOffset);

            //Test for inside corner
            double offset = 0;
            WallCornerFlashingType flashing = WallCornerFlashingType.NONE;
            if (wallRefenceSheetDir == referenceDirection.AtAngle(90))
                flashing = GetFlashingType(referenceDirection);
            else if (wallRefenceSheetDir == referenceDirection.AtAngle(270))
                flashing = GetFlashingType(referenceDirection.AtAngle(270));

            if (flashing == WallCornerFlashingType.InsideCorner)
            {
                offset = supportOffset;
            }
            else
            {
                //Test for outside corner
                if (wallRefenceSheetDir == referenceDirection.AtAngle(90))
                    flashing = GetFlashingType(referenceDirection.AtAngle(90));
                else if (wallRefenceSheetDir == referenceDirection.AtAngle(270))
                    flashing = GetFlashingType(referenceDirection.AtAngle(180));

                if (flashing == WallCornerFlashingType.OutsideCorner)
                    offset = girtOffset;
            }

            switch (referenceDirection)
            {
                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Left:
                    //wallReference.SetSimplePropertyValue(Wall.EntityType.PROPNAME_End2SheetOffset, offset,
                    //                                     PropertySetArgs.SystemSpecifiedValue);
                    break;

                case ModelAxisDirection.Front:
                case ModelAxisDirection.Right:
                    //wallReference.SetSimplePropertyValue(Wall.EntityType.PROPNAME_End1SheetOffset, -offset,
                    //                                     PropertySetArgs.SystemSpecifiedValue);
                    break;
            }
        }*/

        #region Derived Properties

        public ModelPoint Origin
        {
            get
            {
                ModelPoint orgPt = new ModelPoint();
                orgPt.Y = 0;
                orgPt.X = this.GridlineX.Coordinate;
                orgPt.Z = (this.Support.SupportFrontZCoordinate + this.Support.SupportRearZCoordinate) / 2;     // (average of two points)

                return orgPt;
            }
        }

        #endregion // Derived Properties
        


        #region Public Methods

        ///// <summary>
        ///// Returns the X-coordinate where the wall girts of the specified 
        ///// side-wall should end.
        ///// </summary>
        ///// <param name="wall"></param>
        ///// <returns></returns>
        //public double GetGirtEndXCoordinate(SideWall wall)
        //{
        //    throw new NotImplementedException();
        //}

        ///// <summary>
        ///// Returns the X-coordinate where the wall sheeting of the specified 
        ///// side-wall should end (taking into account intersecting walls)
        ///// </summary>
        ///// <param name="wall"></param>
        ///// <returns></returns>
        //public double GetSheetingEndXCoordinate(SideWall wall)
        //{
        //    throw new NotImplementedException();
        //}


        //public double GetGirtEndZCoordinate(EndWall wall)
        //{
        //    throw new NotImplementedException();
        //}
        //public double GetSheetingEndZCoordinate(EndWall wall)
        //{
        //    throw new NotImplementedException();
        //}


        #endregion // Public Methods



        #region ViewModel Generation

        private void AppendFlashingPlanes(DrawingLayer layer, ref ModelPlaneCollection planes, ModelAxisDirection referenceDirection)
        {
            Color flashingColor = Color.FromRgb(0x9F, 0x93, 0x35);

            WallFlashingInfoCollection flashings = GetFlashingInfo(referenceDirection);
            if (flashings == null)
                return;

            foreach (WallFlashingInfo flashing in flashings)
            {
                planes.Add(flashing.GetFlashingPlanes(this.Building, this, layer, flashingColor));
            }
        }


        public override void AppendModelPlanesForOrtho(ModelPlaneCollection planes, DrawingController drawingController)
        {
            DrawingLayer layer = drawingController.DrawingLayers["walls"];

            AppendFlashingPlanes(layer, ref planes, ModelAxisDirection.Rear);
            AppendFlashingPlanes(layer, ref planes, ModelAxisDirection.Right);
            AppendFlashingPlanes(layer, ref planes, ModelAxisDirection.Front);
            AppendFlashingPlanes(layer, ref planes, ModelAxisDirection.Left);
        }

       
        public override void AppendModelPlanesForPlan(ModelPlaneCollection planes, DrawingController drawingController)
        {
            //return;
            DrawingLayer layer = drawingController.DrawingLayers["walls"];

            AppendFlashingPlanes(layer, ref planes, ModelAxisDirection.Rear);
            AppendFlashingPlanes(layer, ref planes, ModelAxisDirection.Right);
            AppendFlashingPlanes(layer, ref planes, ModelAxisDirection.Front);
            AppendFlashingPlanes(layer, ref planes, ModelAxisDirection.Left);
        }

        #endregion // ViewModel Generation



        #region CMF Methods


        protected override OperationResult DoInitializeExisting(CMFObjectInitArgs args)
        {
            // STEP 1: Delegate to base functionality and ABORT if unsuccessful
                OperationResult result = base.DoInitializeExisting(args);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: FLAG model is valid
                this.WallsCollectionsAreCurrent = true;
                this.FormattingIsCurrent = true;

            // RETURN: Union of base result and this result
            return result;
        }


        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "GridlineX":
                    value = this.GridlineX;
                    return true;

                case "GridlineZ":
                    value = this.GridlineZ;
                    return true;

                case "RearWalls":
                    value = this.RearWalls;
                    return true;

                case "FrontWalls":
                    value = this.FrontWalls;
                    return true;

                case "LeftWalls":
                    value = this.LeftWalls;
                    return true;

                case "RightWalls":
                    value = this.RightWalls;
                    return true;

                case "Support":
                    value = this.Support;
                    return true;

                case "FlashingFinish":
                    value = this.FlashingFinish;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "GridlineX":
                    this.DoSetGridline(ref _gridlineX, (Gridline)value);
                    return true;

                case "GridlineZ":
                    this.DoSetGridline(ref _gridlineZ, (Gridline)value);
                    return true;

                case "RearWalls":
                    this.RearWalls = (AssociativeCollectionPropertyValue)value;
                    return true;

                case "FrontWalls":
                    this.FrontWalls = (AssociativeCollectionPropertyValue)value;
                    return true;

                case "LeftWalls":
                    this.LeftWalls = (AssociativeCollectionPropertyValue)value;
                    return true;

                case "RightWalls":
                    this.RightWalls = (AssociativeCollectionPropertyValue)value;
                    return true;

                case "Support":
                    //this._setSupport(ref _support, (IWallSupport)value);
                    this._support = (IWallSupport)value;
                    return true;

                case "FlashingFinish":
                    this.FlashingFinish = (MetalFinish)value;
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        public override void Destroy()
        {
            base.Destroy();

            this.GridlineX = null;
            this.GridlineZ = null;
        }


        #endregion  // CMF Methods



        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidateWallCorner(this, Messages);
        }

        #endregion



        #region IAnchor Interface

        public event AnchorPositionChangedEventHandler AnchorPositionChanged;

        public double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            return (this.Support == null) ? 
                double.NaN : 
                this.Support.GetAnchorCoordinate(edge);
        }

        public Gridline GetAnchorGridline(ModelAxisDirection edge)
        {
            return (this.Support == null) ? 
                null : 
                this.Support.GetAnchorGridline(edge);

            //switch (edge)
            //{
            //    case ModelAxisDirection.Left:
            //    case ModelAxisDirection.Right:
            //        return this.GridlineX;

            //    case ModelAxisDirection.Front:
            //    case ModelAxisDirection.Rear:
            //        return this.GridlineZ;

            //    case ModelAxisDirection.Top:
            //        return this.Building.GridlineApex;

            //    case ModelAxisDirection.Bottom:
            //        return this.Building.GridlineBottom;

            //    default:
            //        throw new ArgumentOutOfRangeException("edge");
            //}
        }

        #endregion // IAnchor Interface

        #endregion // Instance Members





        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("DADEEA31-D57C-4AFE-A211-691FF951D9EF");
            public static readonly Guid CMF_SCHEMAID = new Guid("4A79896D-9C24-46E3-AFE3-F950854377BD");

            public const string CMF_CLASSNAME = "WallCorner"; //"DimensionedComponent.WallCorner"

            public const string PROPNAME_GridlineX = "WallCorner.GridlineX";
            public const string PROPNAME_GridlineZ = "WallCorner.GridlineZ";
            public const string PROPNAME_IsMergable = "WallCorner.IsMergable";
            public const string PROPNAME_Support = "WallCorner.Support";
            public const string PROPNAME_FlashingFinish = "WallCorner.FlashingFinish";
            public const string PROPNAME_RearWalls = "WallCorner.RearWalls";
            public const string PROPNAME_FrontWalls = "WallCorner.FrontWalls";
            public const string PROPNAME_LeftWalls = "WallCorner.LeftWalls";
            public const string PROPNAME_RightWalls = "WallCorner.RightWalls";
            

            public static readonly Guid PROPID_GridlineX = new Guid("707925C4-5FE5-445F-AA08-300393950143");
            public static readonly Guid PROPID_GridlineZ = new Guid("EF74015E-B9EB-43D9-9DC4-4964E75580D6");
            public static readonly Guid PROPID_IsMergable = new Guid("3B88BA30-DDB2-4E5E-BDF7-07ED235C6C75");
            public static readonly Guid PROPID_Support = new Guid("488F71E7-412B-4C8C-8FD2-1F2DCBD295E0");
            public static readonly Guid PROPID_FlashingFinish = new Guid("27CCA23C-1296-44B1-90A9-E09CD6E06DC5");
            public static readonly Guid PROPID_RearWalls = new Guid("6DCAC1E5-DA88-4D3E-AA53-062FB640E431");
            public static readonly Guid PROPID_FrontWalls = new Guid("A723F7E5-9895-4743-840B-518849DEA9A2");
            public static readonly Guid PROPID_LeftWalls = new Guid("3C49282D-1902-4466-894A-194B244ED05A");
            public static readonly Guid PROPID_RightWalls = new Guid("02E3E9D8-2EB7-4770-8285-BA0FC11AD4AC");


            //virtual
            public const string PROPNAME_ColumnCapType = "WallCorner.ColumnCapType";
            public const string PROPNAME_ColumnCapFinish = "WallCorner.ColumnCapFinish";
            public static readonly Guid PROPID_ColumnColumnCapType = new Guid("EC55E023-3ADD-4988-803D-D32AB2997B7D");
            public static readonly Guid PROPID_ColumnCapFinish = new Guid("BB4A733F-10DF-4E98-BD6D-B37DA3BA81CA");
            

            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }


            #region Virtual Properties Implementation
            protected override void DoRegisterVirtualProperties(Class entityClass)
            {
                CMFEnvironment environment = entityClass.Environment;
                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_ColumnColumnCapType,
                        Name = PROPNAME_ColumnCapType,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.Enum,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "ColumnCapType"
                    }
                );

                entityClass.RegisterVirtualProperty(
                    new Property(environment)
                    {
                        Id = PROPID_ColumnCapFinish,
                        Name = PROPNAME_ColumnCapFinish,
                        Domain = environment.Root,
                        InitialState = ObjectInitState.Virtual,

                        Type = PropertyTypes.Simple,
                        ValueType = ValueTypes.EntityLink,
                        Scope = PropertyScope.Entity,
                        StorageType = PropertyStorageType.CLRStorage,
                        ClrPropertyName = "ColumnCapFinish"
                    }
                );
            }


            protected override void DoRegisterVirtualPropertiesSettings(Class entityClass)
            {
                CMFEnvironment environment = entityClass.Environment;

                PropertySettings columnCapTypeSettings = environment.Properties[EnclosableWallSupportSchema.PROPID_CapType].Settings.Duplicate(ObjectInitState.Virtual) as PropertySettings;
                entityClass.GetProperty(PROPNAME_ColumnCapType).Settings = columnCapTypeSettings;

                PropertySettings columnCapFinishSettings = environment.Properties[EnclosableWallSupportSchema.PROPID_CapFinish].Settings.Duplicate(ObjectInitState.Virtual) as PropertySettings;
                entityClass.GetProperty(PROPNAME_ColumnCapFinish).Settings = columnCapFinishSettings;
            }
            #endregion // Virtual Properties Implementation

            

			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new WallCorner(environment, args);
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



        #region DISCARDS

        /*private void _setSupport(ref IWallSupport field, IWallSupport value)
        {
            if (field == value) return;
            field = value;

            if (!this.IsReading)
            {
                UpdateSupportDirection();
                UpdateSupportOffset();
            }
        }*/

        #endregion // DISCARDS
    }
}
