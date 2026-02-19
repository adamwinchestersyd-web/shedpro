using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;


namespace ForeSite.Designer.Drawing
{
    public sealed class DimensionTier : INotifyPropertyChanged
    {
        #region Instance Members

        #region Constants
        internal const string DimensionsPropertyName = "Dimensions";
        internal const string WeightPropertyName = "Dimensions";
        #endregion // Constants

        #region Field Declarations

        private string _name;
        private DrawingAxisDirection _alignment;
        private int _weight;  // "weight" of tier. Larger numbers place tier further towards outside of drawing.

        private DrawingAxis _drawingAxis;
        private ModelAxis _modelAxis;


        // Cached Data

        private double _offset;     // Offset from edge of drawing. Greater values place tier further towards the outside
        private double _x;
        private double _y;


        private bool _layoutIsValid;      // FLAGs whether cached position data is up to date
        private bool _positionIsValid;      // FLAGs whether cached position data is up to date
        private bool _dimensionsNeighbourReferencesStale;
        private bool _dimensionsUnsorted;
        private List<DimensionBase> _dimensions;

        private Dictionary<string, int> _dimensionIndexes;
        private bool _dimensionIndexesValid;

        #endregion // Field Declarations


        #region Constructors

        public DimensionTier(DimensionTierCollection parent, string name, ModelAxis modelAxis, DrawingAxis drawingAxis, DrawingAxisDirection alignment = DrawingAxisDirection.NONE)
        {
            this.Parent = parent;
            _name = name;
            _drawingAxis = drawingAxis;
            _modelAxis = modelAxis;

            this.Alignment = (alignment == DrawingAxisDirection.NONE) 
                ? GetDefaultAlignment(drawingAxis) 
                : alignment;
        }

        #endregion // Constructors



        #region Properties: Tier Identification

        public DrawingController DrawingController
        {
            get { return this.Parent != null ? this.Parent.DrawingController : null; }
        }

        /// <summary>
        /// Returns a reference to the parent tier collection
        /// </summary>
        public DimensionTierCollection Parent
        {
            get; 
            private set;
        }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }


        /// <summary>
        /// Bitmask of model directions (x, y and z) from which the tier will be 
        /// visible. Tiers are not visible when they are at 90 degrees to the view 
        /// direction (i.e. "end on" to the camera)
        /// </summary>
        public ModelAxisDirection VisibleDirections { get; set; }


        /// <summary>
        /// Specifies which model axis (X, Y or Z) this tier runs along. It 
        /// will remain fixed regardless of the drawing view direction (unlike 
        /// the DrawingAxis property)
        /// </summary>
        public ModelAxis ModelAxis
        {
            get { return _modelAxis; }
        }


        /// <summary>
        /// Specifies whether the tier runs horizontally across the drawing, or 
        /// vertically up one of the sides. These are relative to the drawing, 
        /// not the 3D model.
        /// </summary>
        public DrawingAxis DrawingAxis
        {
            get { return _drawingAxis; }
            set
            {
                if (_drawingAxis == value) return;

                _drawingAxis = value;

                // Update alignment if the current alignment is not valid for the new drawing axis
                if (!IsAlignmentValid(_drawingAxis, _alignment))
                {
                    this.Alignment = GetDefaultAlignment(_drawingAxis);
                }
            }
        }


        /// <summary>
        /// Specifies whether the tier is shown at the top/bottom/left/right of the drawing view
        /// </summary>
        public DrawingAxisDirection Alignment
        {
            get { return _alignment; }
            set
            {
                if (_alignment == value) 
                    return;

                if (!IsAlignmentValid(_drawingAxis, value))
                    throw new ArgumentException("Invalid alignment for this Tier's axis (direction)");

                _alignment = value;
            }
        }


        public int Weight
        {
            get { return _weight; }
            set { _weight = value; }
        }

        #endregion // Properties: Tier Identification




        #region Properties: Cached Layout Information

        /// <summary>
        /// Gets the relative offset outwards from the drawing
        /// </summary>
        public double Offset
        {
            get { return _offset; }
            private set { _offset = value; }
        }

        /// <summary>
        /// Gets the absolute coordinate of the tier's offset (i.e. the coordinate 
        /// perpendicular to the axis that the tier runs parallel to).
        /// </summary>
        public double OffsetCoordinate
        {
            get { return _x; }
            private set { _x = value; }
        }

        /// <summary>
        /// Gets the thickness (height for horizontal tie / width for vertical tier) of 
        /// this tier. This is based on the standard thickness, plus any space required 
        /// to stack dimension text.
        /// </summary>
        public double Thickness
        {
            get; 
            private set;
        }


        public double End1AxisCoordinate { get; private set; }
        public double End2AxisCoordinate { get; private set; }


        public void SetPosition(DrawingController controller, double drawingEdgeCoordinate)
        {
            double drawingAxisDirection = this.Alignment.GetAxisDirection();        // returns -1 or +1
            this.OffsetCoordinate = (this.Offset * drawingAxisDirection) + drawingEdgeCoordinate;

            this._positionIsValid = true;
        }

        public void SetLayout(DrawingController controller, double offset)
        {
            // STEP 1: Set offset of tier
                this.Offset = offset;

            // STEP 2: Calculate thickness
                double maxDimThickness = 0.0;
                foreach (var dimension in this.Dimensions)
                {
                    maxDimThickness = Math.Max(maxDimThickness, dimension.Thickness);
                }
                this.Thickness = maxDimThickness;

            // STEP 3: Adjust offset if this dimension tier is on one of the "upper" edges of the drawing (right side or bottom side)
                switch (this.Alignment)
                {
                    case DrawingAxisDirection.Bottom:
                    case DrawingAxisDirection.Right:
                        this.Offset += this.Thickness;
                        break;
                }
            

            // STEP 3: Calculate min and max axis coordinate
                // TODO: Calculate bounding box of overall dimension
                //double minAxisCoordinate = double.NaN;
                //double maxAxisCoordinate = double.NaN;
                //if (this.Dimensions.Count > 0)
                //{
                //    minAxisCoordinate = this.Dimensions[0].
                //}

            // FLAG: Layout Valid
            this._layoutIsValid = true;
        }

        #endregion // Properties: Cached Layout Information



        #region Dimensions Collection Content

        public int DimensionsCount
        {
            get
            {
                return (_dimensions == null) ? 0 : _dimensions.Count;
            }
        }

        public IList<DimensionBase> Dimensions
        {
            get
            {
                // Ensure that dimensions collection is initialised
                this.EnsureDimensions();

                // Ensure that dimensions collection is sorted by coordinate
                this.EnsureDimensionsSorted();

                // RETURN: Dimensions collection in ReadOnly wrapper
                return _dimensions.AsReadOnly();
            }
        }

        private void EnsureDimensions()
        {
            if (_dimensions != null) 
                return;

            _dimensions = new List<DimensionBase>();

            this.DimensionsAreUnsorted = false;
            this.DimensionsNeighborReferencesAreStale = true;
        }

        private void EnsureDimensionsSorted()
        {
            // STEP 1: RETURN if nothing to do
                if ((this._dimensions == null) || (this._dimensions.Count == 0) || !this.DimensionsAreUnsorted)
                    return;

            // STEP 2: SORT dimensions
                _dimensions.Sort();

            // STEP 3: Invalidate dimensions by-id index
                this._dimensionIndexesValid = false;

            // STEP 4: FLAG that dimensions are sorted
                this.DimensionsAreUnsorted = false;
                this.DimensionsNeighborReferencesAreStale = true;
        }

        internal void EnsureDimensionNeighborReferences()
        {
            // STEP 1: ABORT if nothing to do
                if (!DimensionsNeighborReferencesAreStale)
                    return;

            // STEP 2: Ensure dimensions are sorted by coordinate
                this.EnsureDimensionsSorted();

            // STEP 3: Iterate over dimensions, updating prev/next references
                for (int idx = 0; idx < this._dimensions.Count; idx++)
                {
                    var dim = this._dimensions[idx];

                    dim.PreviousNeighbor = (idx > 0) ? 
                        this._dimensions[idx - 1] :
                        null;

                    dim.NextNeighbor = (idx < (this._dimensions.Count - 1)) ?
                        this._dimensions[idx + 1] :
                        null;
                }

            // STEP 3: FLAG that neighbour references are now up to date
                this.DimensionsNeighborReferencesAreStale = false;
        }

        private bool DimensionsAreUnsorted
        {
            get { return _dimensionsUnsorted; }
            set 
            { 
                _dimensionsUnsorted = value;

                if (_dimensionsUnsorted)
                {
                    this._dimensionIndexesValid = false;
                    this.DimensionsNeighborReferencesAreStale = true;
                    this.Parent.FlagLayoutInvalid();
                }
            }
        }

        private bool DimensionsNeighborReferencesAreStale
        {
            get { return _dimensionsNeighbourReferencesStale; }
            set { _dimensionsNeighbourReferencesStale = value; }
        }


        public bool ContainsDimension(string dimensionId)
        {
            if (String.IsNullOrEmpty(dimensionId))
                return false;

            if (this.DimensionsCount == 0)
                return false;

            return this.DimensionIndexes.ContainsKey(dimensionId);
        }


        /// <summary>
        /// Returns TRUE if this tier contains an instance of the specified dimension. Note that 
        /// it is not necessary for the contained instance to be the same instance as the dimension 
        /// supplied as an argument. The match is performed on ID.
        /// </summary>
        /// <param name="dimension"></param>
        /// <returns></returns>
        public bool ContainsDimension(DimensionBase dimension)
        {
            if (dimension == null)
                return false;

            if (this.DimensionsCount == 0)
                return false;

            return this.DimensionIndexes.ContainsKey(dimension.Id);
        }

        private Dictionary<string, int> DimensionIndexes
        {
            get
            {
                if (_dimensionIndexes == null)
                {
                    // Initialise / Rebuild index
                    this._dimensionIndexes = new Dictionary<string, int>();
                    _dimensionIndexesValid = false;
                }

                if (!this._dimensionIndexesValid) 
                {
                    this.EnsureDimensionsSorted();

                    for (int idx = 0; idx < this.DimensionsCount; idx++)
                    {
                        this._dimensionIndexes[this.Dimensions[idx].Id] = idx;
                    }

                    _dimensionIndexesValid = true;
                }

                return _dimensionIndexes;
            }
        }


        public void ClearDimensions()
        {
            // STEP 1: Clear backpointers
                if (this._dimensions != null)
                {
                    foreach (var dimension in this._dimensions)
                    {
                        dimension.Tier = null;
                        dimension.Destroy();
                    }
                }

            // STEP 2: Clear Dimensions collection
                if (this._dimensions != null)
                    this._dimensions.Clear();

            // STEP 3: Invalidate Dimension ID/Index dictionary
                this._dimensionIndexes = null;
        }


        public void AddDimension(DimensionBase dimension)
        {
            // STEP 1: Abort if nothing to do
                if (dimension == null)
                    return;

            // STEP 2: Ensure dimension does not already exist in tier. ABORT if 
            //         it does (without error)
                if (this.DimensionIndexes.ContainsKey(dimension.Id))
                {
                    //Debug.Print("Dimension already exists in tier!");
                    return;
                }

            // STEP 3: Clear relation
                if (dimension.Tier != null)
                    dimension.Tier.RemoveDimension(dimension);

            // STEP 4: Initialise dimensions collection if required
                this.EnsureDimensions();

            // STEP 5: Determine whether appending the dimension will cause the 
            //         tier sorting to be invalidated
                bool outOfOrder = (this._dimensions != null) && 
                                    (this._dimensions.Count > 0) &&
                                    (this._dimensions[this._dimensions.Count - 1].CompareTo(dimension) > 0);

            // STEP 6: Ensure dimension has a valid drawing controller reference
                if (dimension.DrawingController == null)
                {
                    dimension.DrawingController = this.DrawingController;
                }

            // STEP 6: Add dimension to Dimensions collection and set backpointer
                int index = this._dimensions.Count;
                this._dimensions.Add(dimension);
                dimension.Tier = this;

            // STEP 7: If appended dimension does not follow the last item 
            //         (in sort order) then FLAG unsorted
                this.DimensionsAreUnsorted |= outOfOrder;

            // STEP 6: Append entry to id index, if we have not flagged that 
            //         dimensions are unsorted (which will invalidate indexes 
            //         anyway)
                if (this._dimensionIndexes != null && this._dimensionIndexesValid)
                {
                    this._dimensionIndexes[dimension.Id] = index;
                }
                
        }

        public void RemoveDimension(DimensionBase dimension)
        {
            // STEP 1: Abort if nothing to do
                if (dimension == null)
                    return;

            // STEP 2: ABORT if dimension is not in index
                int index;
                if (!this.DimensionIndexes.TryGetValue(dimension.Id, out index))
                    return;

            // STEP 3: Remove dimension from collection and CLEAR index (indexes 
            //         for any dimensions after the removed dimension will be stale)
                // 3a) Remove index entry
                    this._dimensionIndexes.Remove(dimension.Id);

                // 3b Determine whether we are trimming the last dimension, or 
                //    whether the dimension removal will affect other dimension 
                //    indexes
                    bool indexStale = (index < this.DimensionsCount - 1);   // Don't flush index if we are pruning the last item.

                // 3c) Remove dimension
                    if (this._dimensions != null)
                    {
                        this._dimensions.RemoveAt(index);
                    }

            // STEP 4: Clear backpointer in dimension
                dimension.Tier = null;

            // STEP 5: If by-id index is no longer valid then FLAG that index needs
            //         rebuilding
                if (indexStale)
                {
                    this._dimensionIndexesValid = false;
                }
                    
        }

        #endregion // Dimensions Collection Content


        /// <summary>
        /// Returns TRUE if any of the specified dimensions overlap with 
        /// any of the dimensions already on this tier.
        /// </summary>
        /// <param name="dimensions"></param>
        /// <returns></returns>
        public bool Overlaps(IEnumerable<DimensionBase> dimensions)
        {
            // TODO: Improve performance by pre-sorting Dimensions collection and homing in on likely overlapping dimensions
            foreach (var dimensionExisting in this.Dimensions)
            {
                foreach (var dimension in dimensions)
                {
                    if (dimensionExisting.Overlaps(dimension)) 
                        return true;        // RETURN: Overlap found
                }
            }

            // RETURN: Non Overlapping
            return false;
        }


        public bool Overlaps(DimensionBase dimension)
        {
            // TODO: Improve performance by pre-sorting Dimensions collection and homing in on likely overlapping dimensions
            foreach (var dim in this.Dimensions)
            {
                if (dim.Overlaps(dimension)) return true;
            }
            return false;
        }

        /// <summary>
        /// Selects the dimension tier on the appropriate side of the model bounds.
        /// </summary>
        /// <param name="point"></param>
        /// <param name="axis"></param>
        /// <param name="bounds">ModelBox representing the overall bounds of the view model</param>
        /// <param name="lowTierName">Name of the dimension tier at the "low" end of the axis (e.g. Left, Rear, Bottom)</param>
        /// <param name="highTierName">Name of the dimension tier at the "high" end of the axis (e.g. Right, Front, Top)</param>
        /// <returns></returns>
        public static string GetClosestTierName(ModelPoint point, ModelAxis axis, ModelBox bounds, string lowTierName, string highTierName)
        {
            // STEP 1: Determine which edge of the bounds is closest to the specified point
                var edgeDirection = bounds.GetNearestEdge(axis, point);

            // STEP 2: RETURN the High, or Low name as appropriate to the closest edge
                return edgeDirection.GetAxisIncrement() == ModelAxisIncrement.Down
                           ? lowTierName
                           : highTierName;
        }



        #region Implementation of INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        private void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, e);
        }

        #endregion

        #endregion // Instance Members



        #region Static Helper Methods

        public static bool IsAlignmentValid(DrawingAxis drawingAxis, DrawingAxisDirection alignment)
        {
            switch (drawingAxis)
            {
                case DrawingAxis.X:
                    return (alignment == DrawingAxisDirection.Bottom || alignment == DrawingAxisDirection.Top);
                case DrawingAxis.Y:
                    return (alignment == DrawingAxisDirection.Left || alignment == DrawingAxisDirection.Right);
                default:
                    return false;
            }
        }

        public static DrawingAxisDirection GetDefaultAlignment(DrawingAxis drawingAxis)
        {
            switch (drawingAxis)
            {
                case DrawingAxis.X:
                    return DrawingAxisDirection.Top;
                case DrawingAxis.Y:
                    return DrawingAxisDirection.Left;
                default:
                    throw new ArgumentException("Invalid axis. Can only return alignment for X or Y axis", "drawingAxis");
            }
        }

        #endregion // Static Helper Methods
    }
}
