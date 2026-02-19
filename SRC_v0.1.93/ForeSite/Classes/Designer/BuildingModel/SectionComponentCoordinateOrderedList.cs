using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Entities;

namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// A collection of section components ordered by coordinates along a particular axis
    /// </summary>
    public sealed class SectionComponentCoordinateOrderedList : IEnumerable<SectionComponent>
    {
        private SortedList<double, SectionComponent> _items;
        private ModelAxis _axisSorted;

        #region Constructors

        /// <summary>
        /// Constructs an ordered list of section components that are bounded by - or intersected by - a gridline.
        /// </summary>
        /// <param name="sections"></param>
        /// <param name="gridline"></param>
        /// <param name="offset"></param>
        /// <param name="tolerance"></param>
        /// <param name="anchorDirection"></param>
        public SectionComponentCoordinateOrderedList(IEnumerable<Entity> sections, Gridline gridline, double offset, double tolerance, ModelAxisDirection anchorDirection) 
            : this()
        {
            // STEP 1: Validate parameters
                if (gridline.Axis != ModelAxis.X && gridline.Axis != ModelAxis.Z)
                    throw new ArgumentOutOfRangeException("gridline", "Gridline must be on the X or Z axis");

                if (anchorDirection.GetAxis() != gridline.Axis)
                    throw new ArgumentOutOfRangeException("frontDirection", "Front direction must be perpendicular to gridline");


            // STEP 2: Determine which coordinate to use to sort the sections
                this.AxisSorted = (gridline.Axis == ModelAxis.X ? ModelAxis.Z : ModelAxis.X);

                //ModelAxisDirection coordinateDirection = (this.AxisSorted == ModelAxis.X)
                //                                             ? ModelAxisDirection.Rear
                //                                             : ModelAxisDirection.Left;

            // STEP 3: Populate a list of sections that the specified gridline passes through
                foreach (SectionComponent section in sections)
                {
                    // TODO: This should not be necessary. If Sections cannot be rendered then they shouldn't be joined to the building model.
                    if (!section.IsRenderable)
                        continue;

                    //double sectionCoordinate = section.GetAnchorCoordinate(coordinateDirection);

                    // Test 1: Check to see if the gridline forms a "boundary" of the floor section
                    bool include = (section.GetAnchorGridline(anchorDirection) == gridline);

                    // Test 2: If the gridline is not a boundary of the section, check to see if it passes through the middle of the section (this is unlikely with 
                    //         the current validator setup which destroys sections that would be bisected by "interesting" gridlines 
                    if (!include)
                    {
                        include = 
                            section.IntersectsWith(gridline, offset, tolerance) 
                            && section.GetAnchorGridline(anchorDirection.AtHorizontalAngle(180)) != gridline;
                    }

                    if (include)
                        this.Add(section);
                }

        }

        protected SectionComponentCoordinateOrderedList()
        {
            // Common initialisation
            this._items = new SortedList<double, SectionComponent>();
        }


        public SectionComponentCoordinateOrderedList(ModelAxis axisSorted)
        {
            this.AxisSorted = axisSorted;
        }

        #endregion // Constructors



        public ModelAxis AxisSorted
        {
            get { return _axisSorted; }
            private set
            {
                if (value != ModelAxis.X && value != ModelAxis.Z && value != ModelAxis.Y)
                    throw new ArgumentOutOfRangeException("Sort axis must be X, Z or Y only.");

                _axisSorted = value;
            }
        }



        public SectionComponent this[int index]
        {
            get { return _items[_items.Keys[index]]; }
        }

        public int Count
        {
            get { return _items.Count; }
        }


        public double GetSortedAxisAnchorLowerCoordinate(SectionComponent section)
        {
            switch (this.AxisSorted)
            {
                case ModelAxis.X:
                    return section.GetCoordinate(ModelAxisDirection.Left);
                case ModelAxis.Z:
                    return section.GetCoordinate(ModelAxisDirection.Rear);
                case ModelAxis.Y:
                    return section.GetCoordinate(ModelAxisDirection.Bottom);
                default:
                    throw new Exception("Internal Error: SectionComponentCoordinateOrderedList not initialised correctly with a valid SortAxis");
            }
        }

        public double GetSortedAxisAnchorUpperCoordinate(SectionComponent section)
        {
            switch (this.AxisSorted)
            {
                case ModelAxis.X:
                    return section.GetCoordinate(ModelAxisDirection.Right);
                case ModelAxis.Z:
                    return section.GetCoordinate(ModelAxisDirection.Front);
                case ModelAxis.Y:
                    return section.GetCoordinate(ModelAxisDirection.Top);
                default:
                    throw new Exception("Internal Error: SectionComponentCoordinateOrderedList not initialised correctly with a valid SortAxis");
            }
        }

        ///// <summary>
        ///// Returns the next axis coordinate "right" from the specified coordinate. If the specified coordinate is within a 
        ///// Section, then the coordinate returned will be the "right" end of the section. If there is no section at the 
        ///// specified coordinate then the coordinate returned will be the "left" of the next section - or PositiveInfinity if no 
        ///// coordinate is found.
        ///// </summary>
        ///// <param name="axisCoordinate"></param>
        ///// <param name="sectionAtNextCoordinate">returns a reference to the section (if any) at the next identified coordinate</param>
        ///// <returns></returns>
        //public double GetNextAxisCoordinateFrom(double axisCoordinate, out SectionComponent sectionAtNextCoordinate)
        //{
        //    // STEP 1: Determine whether there is a section at the specified coordinate
        //        SectionComponent section = GetSectionAt(axisCoordinate);

        //    // RETURN: Next section / coordinate on.
        //    return GetNextAxisCoordinateFrom(axisCoordinate, section, out sectionAtNextCoordinate);
        //}

        //internal double GetNextAxisCoordinateFrom(double axisCoordinate, SectionComponent sectionAtCoordinate, out SectionComponent sectionAtNextCoordinate)
        //{
        //    // STEP 1: If the specified axis coordinate is within a Section then return that 
        //    //         section's upper coordinate
        //        if (sectionAtCoordinate != null)
        //        {
        //            if (!IsSectionAt(sectionAtCoordinate, axisCoordinate))
        //                throw new ArgumentException("Specified coordinate is not within the specified SectionComponent","axisCoordinate");

        //            sectionAtNextCoordinate = sectionAtCoordinate;

        //            return GetSortedAxisAnchorUpperCoordinate(sectionAtCoordinate);
        //        }

        //    // STEP 2: Section is null. Look for the next section from the specified coordinate
        //        foreach (double leftCoord in this._items.Keys)
        //        {
        //            if (leftCoord >= axisCoordinate)
        //            {
        //                sectionAtNextCoordinate = this._items[leftCoord];
        //                return leftCoord;                    
        //            }
        //        }

        //    // We were not in a section, and there are no further sections to the "right" of 
        //    // the specified axis coordinate
        //    sectionAtNextCoordinate = null;
        //    return double.PositiveInfinity;
        //}


        public int GetSectionIndexAt(double axisCoordinate, double tolerance = 0.5)
        {
            // TODO: Could optimise this by using a "shell sort" style of algorythm that "homed in" on the correct section from top and bottom of collection

            SectionComponent result = GetSectionAt(axisCoordinate, tolerance);

            return (result != null) ? this._items.IndexOfValue(result) : -1;
        }

        public SectionComponent GetSectionAt(double axisCoordinate, double tolerance = 0.5)
        {
            // TODO: Could optimise this by using a "shell sort" style of algorythm that "homed in" on the correct section from top and bottom of collection

            foreach (var item in this._items)
            {
                if (axisCoordinate <= (item.Key - (tolerance / 2)))
                {
                    // Items are sorted by ascending "left" coordinate. If the current item is to the "right" 
                    // of the axis coordinate then there are no remaining candidates
                    return null;    
                }
                    

                if ((GetSortedAxisAnchorUpperCoordinate(item.Value) + (tolerance / 2)) >= axisCoordinate)
                {
                    // Axis coordinate is between upper and lower bound of section. This section is "at" 
                    // the specified axis coordinate
                    return item.Value;
                }
            }

            // We will only get here if the axis coordinate is "outside" the range of the collection. No matches found.
            return null;
        }

        /// <summary>
        /// Tests whether the specified section encompasses the specified horizontal coordinate (along 
        /// the sorted axis)
        /// </summary>
        /// <param name="section"></param>
        /// <param name="axisCoordinate"></param>
        /// <param name="tolerance"></param>
        /// <returns></returns>
        public bool IsSectionAt(SectionComponent section, double axisCoordinate, double tolerance = 0.5)
        {
            return (GetSortedAxisAnchorLowerCoordinate(section) <= axisCoordinate + (tolerance/2)) &&
                   (GetSortedAxisAnchorUpperCoordinate(section) >= axisCoordinate - (tolerance/2));
        }


        public void Add(SectionComponent section)
        {
            var lowerCoordinate = GetSortedAxisAnchorLowerCoordinate(section);
            if (!this._items.ContainsKey(lowerCoordinate))
                this._items.Add(lowerCoordinate, section);
            else
                System.Diagnostics.Debug.Print("WARNING: Existing item in SectionComponentCoordinateOrderedList. Trying to add {0}, but {1} is already in the collection", section, this._items[lowerCoordinate]);
        }



        #region IEnumerable Interface

        public IEnumerator<SectionComponent> GetEnumerator()
        {
            foreach (SectionComponent item in _items.Values)
            {
                yield return item;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }


        #endregion // IEnumerable Interface



        public WallSectionLineCollection GetProfileLines(double axisCoordinateStart, double axisCoordinateFinish, double baseYCoordinate, ModelAxisDirection wallFaceDirection = ModelAxisDirection.NONE)
        {
            if (this.AxisSorted != ModelAxis.X && this.AxisSorted != ModelAxis.Z)
                throw new InvalidOperationException("Cannot get profile lines for collections sorted along Y axis");

            if (wallFaceDirection == ModelAxisDirection.NONE)
                wallFaceDirection = ((this.AxisSorted == ModelAxis.X) ? ModelAxisDirection.Front : ModelAxisDirection.Left);

            double axisCoordinate = axisCoordinateStart;
            int idx = this.GetSectionIndexAt(axisCoordinate);

            var result = new WallSectionLineCollection(
                this.AxisSorted, 
                0,
                wallFaceDirection
            );


            while (axisCoordinate < axisCoordinateFinish)
            {
                SectionComponent section = null;
                double yCoordinate = baseYCoordinate;

                // Point 1: "Left" of current section, or specified point outside of sections
                    if ((idx > -1)  && (idx < this.Count))
                        section = this._items[this._items.Keys[idx]];

                    if (section != null)
                        yCoordinate = section.TopYCoordinate;

                    var end1 = new WallSectionPoint(
                        axisCoordinate, 
                        yCoordinate, 
                        false
                    );


                // Point 2: Right of current section - or specified point outside of sections
                    if (section != null)
                    {
                        // We are "in" a section - look for the other end
                        axisCoordinate = Math.Min(this.GetSortedAxisAnchorUpperCoordinate(section), axisCoordinateFinish);
                        idx++; // Move to next section component
                    } 
                    else
                    {
                        // We are not in a section. Look for the next section's lower ("left") coordinate.
                        idx++;
                        section = (idx < this._items.Count) ? this._items[this._items.Keys[idx]] : null;

                        if (section != null)
                        {
                            // We have found a section to the "right" of our previous position.
                            axisCoordinate = Math.Min(this.GetSortedAxisAnchorLowerCoordinate(section), axisCoordinateFinish);
                        }
                        else
                        {
                            // There are no more sections to the "right" of our previous position
                            axisCoordinate = axisCoordinateFinish;
                        }

                        // Do not assign a new Y coordinate. Finish this "line" segment at the previous height
                    }

                    var end2 = new WallSectionPoint(
                        axisCoordinate,
                        yCoordinate,
                        false
                    );


                // Add line - provided there is some distance between the start H position and the end 
                // of the current section
                if (Math.Abs(end1.H - end2.H) > ModelPoint.Precision)
                {
                    // Horizontal positions are not "equal" - therefore there is some distance between them. This check 
                    // is required in cases where a section component *ends* at the axis start coordinate.
                    result.Add(new WallSectionLine(end1, end2, null));
                }
                
            }

            return result;
        }

    }   // end class
}
