using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;

namespace ForeSite.Designer.Drawing
{
    // TODO: Investigate performance of iterating over a dictionary and consider dropping 
    //       the private List<Dimension> collection

    /// <summary>
    /// The DimensionSet contains all visible dimensions in the drawing, grouped by tiers
    /// </summary>
    public sealed class AnnotationCollection
    {
        #region Field Declarations
        private DrawingController _drawingController;

        private Dictionary<string, DimensionTier> _tiersAvailable;

        private DimensionTierCollection _tiersTop;
        private DimensionTierCollection _tiersBottom;
        private DimensionTierCollection _tiersLeft;
        private DimensionTierCollection _tiersRight;

        //private List<DimensionBase> _dimensions;
        private Dictionary<string, List<DimensionBase>> _dimensionsById;
        private Dictionary<ModelAxis, List<DimensionBase>> _dimensionsByAxis;

        private Thickness _tiersThickness = new Thickness(0);
        private bool _tiersThicknessInvalid;
        private bool _layoutIsValid;

        /// <summary>
        /// Collection of all other (non dimension) annotations
        /// </summary>
        private List<DrawingElement> _annotations;

        #endregion


        #region Constructors

        public AnnotationCollection(DrawingController controller)
        {
            _tiersAvailable = new Dictionary<string, DimensionTier>();

            //_dimensions = new List<DimensionBase>();
            _dimensionsById = new Dictionary<string, List<DimensionBase>>();

            _dimensionsByAxis = new Dictionary<ModelAxis, List<DimensionBase>>(3);
            _dimensionsByAxis[ModelAxis.X] = new List<DimensionBase>();
            _dimensionsByAxis[ModelAxis.Y] = new List<DimensionBase>();
            _dimensionsByAxis[ModelAxis.Z] = new List<DimensionBase>();

            this.DrawingController = controller;

            _tiersTop = new DimensionTierCollection(this, DrawingAxis.X);
            _tiersBottom = new DimensionTierCollection(this, DrawingAxis.X);
            _tiersLeft = new DimensionTierCollection(this, DrawingAxis.Y);
            _tiersRight = new DimensionTierCollection(this, DrawingAxis.Y);

            this._annotations = new List<DrawingElement>();
            this.Footnotes = new FootnoteCollection();
        }

        #endregion  // Constructors


        public FootnoteCollection Footnotes { get; private set; }


        internal void FlagLayoutInvalid()
        {
            this._layoutIsValid = false;
            this._tiersThicknessInvalid = true;
        }



        public void Clear()
        {
            // STEP 1: Clear Tier Dimensions references
                foreach (DimensionTier tier in _tiersAvailable.Values)
                {
                    tier.ClearDimensions();
                }

            // STEP 2: Clear Tiers
                _tiersAvailable.Clear();
                _tiersTop.Clear();
                _tiersBottom.Clear();
                _tiersLeft.Clear();
                _tiersRight.Clear();

            // STEP 3: Clear Dimensions collection
                foreach (var dim in this.Dimensions)
                {
                    dim.Tier = null;
                    dim.Destroy();
                }
                _dimensionsByAxis[ModelAxis.X].Clear();
                _dimensionsByAxis[ModelAxis.Y].Clear();
                _dimensionsByAxis[ModelAxis.Z].Clear();

                this._dimensionsById.Clear();

            // STEP 4: Clear annotations collection
                this._annotations.Clear();

            // STEP 5: Clear footnotes
                this.Footnotes.Clear();
        }


        public Thickness TiersThickness
        {
            get
            {
                if (_tiersThicknessInvalid)
                {
                    CalculateTiersThickness();
                }
                    

                return _tiersThickness;
            }
        }


        /// <summary>
        /// Calculates the space required on the top, bottom, left and right of the drawing in 
        /// order to accomodate all of the dimension tiers
        /// </summary>
        private void CalculateTiersThickness()
        {
            //System.Diagnostics.Debug.Print("[DimensionSet]._calculateTiersThickness()");

            // STEP 1: Check State
                if (_drawingController == null)
                    throw new Exception("Cannot calculate tier space requirements without a reference to a valid DrawingController");

            // STEP 1: Ensure offsets are correct
                double top = CalculateTierOffsets(_tiersTop);
                double bottom = CalculateTierOffsets(_tiersBottom);
                double left = CalculateTierOffsets(_tiersLeft);
                double right = CalculateTierOffsets(_tiersRight);

            // STEP 2: Add a bit of space for the actual size taken by the dimensions
                // TODO: Implement a better way of doing this
                top = top > 0 ? top + 20 : top;
                left = left > 0 ? left + 20 : left;

                // No need to allow space for dimension text in these tiers
                bottom = bottom > 0 ? bottom + 5 : bottom;
                right = right > 0 ? right + 5 : right;

            // STEP 3: Store the values in the Thickness field
                _tiersThickness = new Thickness(left, top, right, bottom);
                //System.Diagnostics.Debug.Print("Got Tiers Thicknesses (Left={0}, Top={1}, Right={2}, Bottom={3}", new object[] { _tiersThickness.Left, _tiersThickness.Top, _tiersThickness.Right, _tiersThickness.Bottom });

            // STEP 4: FLAG calculation complete
                _tiersThicknessInvalid = false;

        }

        /// <summary>
        /// Calculates the offsets, based on the DrawingStyles distance between tiers
        /// </summary>
        private double CalculateTierOffsets(DimensionTierCollection tierStack)
        {
            // STEP 1: Init Variables
                double spacing = _drawingController.DrawingStyles.DimensionTierSpacing;
                double padding = _drawingController.DrawingStyles.DimensionTierPadding;
                double offset = 0.0;

            // STEP 2: Iterate over specified stack, assigning offset values based on 
            //         how many tiers there are *before* each tier in the stack
                foreach (DimensionTier tier in tierStack)
                {
                    // Skip empty tiers (do not add padding for them)
                    if (tier.DimensionsCount <= 0) 
                        continue;

                    // Add padding to first non-empty tier
                    if (padding > 0.0)
                    {
                        offset += padding;
                        padding = 0.0;
                    }

                    tier.SetLayout(this.DrawingController, offset);

                    offset += (spacing + tier.Thickness);
                }

            // RETURN: Maximum offset (i.e offset for last tier + 1, where a 
            //         new tier would be appended).
            return offset;
        }

        /// <summary>
        /// Ensures position data is up to date. Calculates coordinates of tiers, based on drawing bounds and tier offsets. 
        /// CalculateTiersThickness() must be called before this function can be run.
        /// </summary>
        public void RefreshPosition(bool forceRefresh = false)
        {
            // STEP 1: Ensure offsets have been calculated for every dimension tier
                if (forceRefresh)
                {
                    CalculateTiersThickness();
                }
                Thickness tiersThickness = TiersThickness;

            // STEP 2: Get drawing bounds
                Rect drawingBounds = _drawingController.DrawingBounds;

            // STEP 3: Calculate X or Y position based on appropriate bound and tier 
            //         offset
                foreach (DimensionTier tier in _tiersAvailable.Values)
                {
                    switch (tier.Alignment)
                    {
                        case DrawingAxisDirection.Left:
                            tier.SetPosition(_drawingController, drawingBounds.Left + tiersThickness.Left);
                            break;

                        case DrawingAxisDirection.Right:
                            tier.SetPosition(_drawingController, drawingBounds.Right - TiersThickness.Right);
                            break;

                        case DrawingAxisDirection.Top:
                            tier.SetPosition(_drawingController, drawingBounds.Top + TiersThickness.Top);
                            break;

                        case DrawingAxisDirection.Bottom:
                            tier.SetPosition(_drawingController, drawingBounds.Bottom - TiersThickness.Bottom);
                            break;

                        default:
                            throw new Exception("Invalid dimension tier alignment setting. Cannot calculate tier position");
                    }
                }

            // STEP 3: Invalidate layout of every annotation
                foreach (var annotation in this.Annotations)
                {
                    annotation.InvalidatePosition();
                }

        }




        public DrawingController DrawingController
        {
            get { return _drawingController; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "DimensionSet DrawingController must not be null");

                if (value == this._drawingController)
                    return;

                this._drawingController = value;

                this.FlagLayoutInvalid();
            }
        }

        /// <summary>
        /// Returns an enumeration of all dimensions in the dimension set
        /// </summary>
        public IEnumerable<DimensionBase> Dimensions
        {
            get
            {
                foreach (var dimensions in _dimensionsByAxis.Values)
                {
                    foreach (var dimension in dimensions)
                    {
                        yield return dimension;
                    }
                }
            }
        }

        /// <summary>
        /// Returns an enumeration of all dimensions of a particular type 
        /// in the dimensions set
        /// </summary>
        /// <typeparam name="TDimension"></typeparam>
        /// <returns></returns>
        public IEnumerable<TDimension> GetDimensions<TDimension>() 
            where TDimension : DimensionBase
        {
            foreach (var dimension in this.Dimensions)
            {
                var result = dimension as TDimension;
                if (result != null)
                    yield return result;
            }
        }

        /// <summary>
        /// Return all dimension on a particular axis
        /// </summary>
        /// <param name="axis"></param>
        /// <returns></returns>
        public List<DimensionBase> GetDimensions(ModelAxis axis)
        {
            return this._dimensionsByAxis[axis];
        }

        /// <summary>
        /// Return an enumeration of dimensions on a particular axis, of the specified type
        /// </summary>
        /// <typeparam name="TDimension"></typeparam>
        /// <param name="axis"></param>
        /// <returns></returns>
        public IEnumerable<TDimension> GetDimensions<TDimension>(ModelAxis axis) 
            where TDimension : DimensionBase
        {
            foreach (var dimension in this._dimensionsByAxis[axis])
            {
                var result = dimension as TDimension;
                if (result != null)
                    yield return result;
            }
        }


        public string[] GetTierNames()
        {
            string[] result = new string[_tiersAvailable.Count];

            _tiersAvailable.Keys.CopyTo(result, 0);

            return result;
        }

        public DimensionTier GetTier(string name)
        {
            return _tiersAvailable[name];
        }

        public bool TryGetTier(string name, out DimensionTier tier)
        {
            return _tiersAvailable.TryGetValue(name, out tier);
        }


        private DimensionTierCollection GetTierCollection(DrawingAxisDirection alignment, DrawingAxis drawingAxis)
        {
            if (alignment == DrawingAxisDirection.NONE)
            {
                alignment = DimensionTier.GetDefaultAlignment(drawingAxis);
            }

            return this.GetTierCollection(alignment);
        }


        private DimensionTierCollection GetTierCollection(DrawingAxisDirection alignment)
        {
            switch (alignment)
            {
                case DrawingAxisDirection.Top:
                    return _tiersTop;

                case DrawingAxisDirection.Bottom:
                    return _tiersBottom;

                case DrawingAxisDirection.Left:
                    return _tiersLeft;

                case DrawingAxisDirection.Right:
                    return _tiersRight;

                default:
                    throw new ArgumentException(String.Format("Invalid tier alignment. Must be Top, Bottom, Left or Right only. Cannot get tier at {0}", alignment));
            }
        }



        public void AddTier(DimensionTier tier)
        {
            // STEP 1: Determine which tier collection the tier would be destined for
                DimensionTierCollection tierCollection = this.GetTierCollection(tier.Alignment);

            // STEP 2: Determine whether tier already exists and apply properties 
            //         of new tier to existing tier
                DimensionTier tierExisting;
                if (this._tiersAvailable.TryGetValue(tier.Name, out tierExisting))
                {
                    DimensionTierCollection tierCollectionExisting = this.GetTierCollection(tierExisting.Alignment);

                    if (tierExisting.Weight != tier.Weight)
                    {
                        // Apply new tier properties to existing tier
                        tierExisting.Weight = tier.Weight;
                        tierCollectionExisting.FlagLayoutInvalid();
                    }

                    if (tierExisting.Alignment != tier.Alignment)
                    {
                        // Move existing tier to new collection
                        tierCollection.Add(tierExisting);
                        tierCollectionExisting.Remove(tierExisting);
                    }

                    // Copy dimensions from new tier to existing tier (merging tiers)
                    foreach (var dimension in tier.Dimensions)
                    {
                        if (!tierExisting.ContainsDimension(dimension))
                        {
                            tierExisting.AddDimension(dimension);    
                        }
                    }

                    // ABORT: Nothing to do
                    return;
                }

            // STEP 3: Place the tier into one of our four "drawing edge" stacks.
                tierCollection.Add(tier);

            // STEP 4: Add tier to name-based dictionary
                _tiersAvailable.Add(tier.Name, tier);

            // STEP 5: FLAG Change
                this.FlagLayoutInvalid();
        }


        /// <summary>
        /// Creates a new tier and adds it to the collection if it would be visible in 
        /// the bound view.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="modelAxis"></param>
        /// <param name="weight"></param>
        /// <returns>A reference to the new tier, or NULL if the tier would not be visible in the bound view.</returns>
        public DimensionTier AddTier(string name, ModelAxis modelAxis, int weight)
        {
            return this.AddTier(name, modelAxis, weight, DrawingAxisDirection.NONE, ModelAxisDirection.ALL);
        }

        /// <summary>
        /// Creates a new tier and adds it to the collection if it would be visible in 
        /// the bound view.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="modelAxis"></param>
        /// <param name="weight"></param>
        /// <param name="alignment">Alignment (respective to model). If NONE is specified then the default alignment is used</param>
        /// <param name="visibleDirections">A bitmask of all directions that the dimension 
        /// tier will be visible from. If the view is from a direction not included in the bitmask then 
        /// the tier will not be included in the set. Set to ModelAxisDirection.ALL to make the tier visible 
        /// from all directions</param>
        /// <returns>A reference to the new tier, or NULL if the tier would not be visible in the bound view.</returns>
        public DimensionTier AddTier(string name, ModelAxis modelAxis, int weight, ModelAxisDirection alignment, ModelAxisDirection visibleDirections = ModelAxisDirection.ALL)
        {
            return this.AddTier(name, modelAxis, weight, this.ToTierAlignmentDirection(modelAxis, alignment), visibleDirections);
        }


        /// <summary>
        /// Creates a new tier and adds it to the collection if it would be visible in 
        /// the bound view.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="modelAxis"></param>
        /// <param name="weight"></param>
        /// <param name="alignment">Alignment (respective to drawing). If NONE is specified then the default alignment is used</param>
        /// <param name="visibleDirections">A bitmask of all directions that the dimension 
        /// tier will be visible from. If the view is from a direction not included in the bitmask then 
        /// the tier will not be included in the set. Set to ModelAxisDirection.ALL to make the tier visible 
        /// from all directions</param>
        /// <returns>A reference to the new tier, or NULL if the tier would not be visible in the bound view.</returns>
        public DimensionTier AddTier(string name, ModelAxis modelAxis, int weight, DrawingAxisDirection alignment, ModelAxisDirection visibleDirections = ModelAxisDirection.ALL)
        {
            // STEP 1: Determine orientation of dimension tier on current drawing
                DrawingAxis drawingAxis = _drawingController.ToDrawingAxes(modelAxis);

            // STEP 2: ABORT if dimension tier is perpendicular to drawing projection plane (and 
            //         would not be visible in the current drawing) - or if tier has a 
            //         visibleDirections mask applied and should not be visible from the 
            //         current view direction
                if (drawingAxis == DrawingAxis.ZOrder)
                    return null;

                if ((visibleDirections & this.DrawingController.DrawingViewDirection) == ModelAxisDirection.NONE)
                    return null;

            // STEP 3: Initialise dimension tier
                // 3a) Create tier and specify weight, and optionally alignment (if alignment is 
                //     "NONE" then default alignment for drawing axis will be used)
                var tier = new DimensionTier(this.GetTierCollection(alignment, drawingAxis), name, modelAxis, drawingAxis, alignment)
                {
                    Weight = weight,                         // Specify weight
                    VisibleDirections = visibleDirections    // Apply visible directions
                };

            // STEP 4: Add tier to set
                this.AddTier(tier);

            // RETURN: A reference to the new tier
            return tier;
        }



        /// <summary>
        /// Creates a new tier (if it does not already exist) and adds it to the collection if 
        /// it would be visible in the bound view.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="modelAxis"></param>
        /// <param name="weight"></param>
        /// <returns>A reference to the new tier, or NULL if the tier would not be visible in the bound view.</returns>
        public DimensionTier EnsureTier(string name, ModelAxis modelAxis, int weight)
        {
            return this.EnsureTier(name, modelAxis, weight, DrawingAxisDirection.NONE, ModelAxisDirection.ALL);
        }



        /// <summary>
        /// Creates a new tier (if it does not already exist) and adds it to the collection if 
        /// it would be visible in the bound view.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="modelAxis"></param>
        /// <param name="weight"></param>
        /// <param name="alignment"></param>
        /// <param name="visibleDirections">A bitmask of all directions that the dimension 
        /// tier will be visible from. If the view is from a direction not included in the bitmask then 
        /// the tier will not be included in the set. Set to ModelAxisDirection.ALL to make the tier visible 
        /// from all directions</param>
        /// <returns>A reference to the new tier, or NULL if the tier would not be visible in the bound view.</returns>
        public DimensionTier EnsureTier(string name, ModelAxis modelAxis, int weight, ModelAxisDirection alignment, ModelAxisDirection visibleDirections = ModelAxisDirection.ALL)
        {
            // RETURN: A reference to the new (or existing) tier - or NULL if the tier is not visible in the bound view
            return this.EnsureTier(name, modelAxis, weight, this.ToTierAlignmentDirection(modelAxis, alignment), visibleDirections);
        }


        /// <summary>
        /// Creates a new tier (if it does not already exist) and adds it to the collection if 
        /// it would be visible in the bound view.
        /// </summary>
        /// <param name="name"></param>
        /// <param name="modelAxis"></param>
        /// <param name="weight"></param>
        /// <param name="alignment"></param>
        /// <param name="visibleDirections">A bitmask of all directions that the dimension 
        /// tier will be visible from. If the view is from a direction not included in the bitmask then 
        /// the tier will not be included in the set. Set to ModelAxisDirection.ALL to make the tier visible 
        /// from all directions</param>
        /// <returns>A reference to the new tier, or NULL if the tier would not be visible in the bound view.</returns>
        public DimensionTier EnsureTier(string name, ModelAxis modelAxis, int weight, DrawingAxisDirection alignment, ModelAxisDirection visibleDirections = ModelAxisDirection.ALL)
        {
            // STEP 1: Fetch existing tier (and configure), or create new tier
                DimensionTier tier;
                if (_tiersAvailable.TryGetValue(name, out tier))
                {
                    // OPTION 1a: Validate / Configure existing tier
                        // Validate tier: Ensure tier is on correct axis
                        if (tier.DrawingAxis != this.DrawingController.ToDrawingAxes(modelAxis))
                            throw new ArgumentException("Dimension Tier already exists on a different axis", "name");

                        // Ensure existing tier alignment matches the preferred alignment specified
                        if ((alignment != DrawingAxisDirection.NONE) && (tier.Alignment != alignment))
                            this.SetTierAlignment(name, alignment);

                        // Ensure tier weight matches
                        if (weight != tier.Weight)
                            this.SetTierWeight(name, weight);

                        // Ensure tier would be visible in the current view
                        tier.VisibleDirections = visibleDirections;
                        if ((tier.VisibleDirections & this.DrawingController.DrawingViewDirection) == ModelAxisDirection.NONE)
                        {
                            // The tier is not visible. Remove it!
                            this.RemoveTier(tier.Name);
                            tier = null;
                        }
                }
                else
                {
                    // OPTION 1b: Create non-existent tier
                        tier = this.AddTier(name, modelAxis, weight, alignment, visibleDirections);
                }

            // RETURN: A reference to the new tier
            return tier;
        }






        /// <summary>
        /// Removes the specified tier from the collection
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public DimensionTier RemoveTier(string name)
        {
            DimensionTier tier = null;

            // STEP 1: Check Input + Attempt to get reference to specified tier
                if (!_tiersAvailable.TryGetValue(name, out tier))
                    throw new ArgumentException(String.Format("Tier '{0}' not found", name), "name");

            // STEP 2: Remove tier from appropriate collection
                this.GetTierCollection(tier.Alignment).Remove(tier);

            // STEP 3: Remove tier from TiersAvailable dictionary
                _tiersAvailable.Remove(tier.Name);

            // STEP 4: FLAG that collections have changed
                this.FlagLayoutInvalid();

            // RETURN: Reference to the removed tier
            return tier;
        }


        public void SetTierAlignment(string name, ModelAxisDirection alignment)
        {
            // STEP 1: Get a reference to the specified tier
                var tier = _tiersAvailable[name];

            // STEP 2: Convert ModelAxisDirection to alignment
                var drawingAlignment = this.ToTierAlignmentDirection(tier.ModelAxis, alignment);

            // STEP 3: Set tier alignment
                SetTierAlignment(tier, drawingAlignment);
        }


        public void SetTierAlignment(string name, DrawingAxisDirection alignment)
        {
            // STEP 1: Get a reference to the specified tier
                var tier = _tiersAvailable[name];

            // STEP 2: Set tier alignment
                this.SetTierAlignment(tier, alignment);
        }

        private void SetTierAlignment(DimensionTier tier, DrawingAxisDirection alignment)
        {
            // STEP 1: ABORT if nothing to do
                if (tier.Alignment == alignment)
                    return;

            // STEP 2: Remove tier from previous alignment collection
                RemoveTier(tier.Name);

            // STEP 3: Update tier alignment property
                tier.Alignment = alignment;

            // STEP 4: Add tier to new alignment collection
                this.AddTier(tier);
        }


        public void SetTierWeight(string name, int weight)
        {
            // STEP 1: ABORT if nothing to do
                if (_tiersAvailable[name].Weight == weight)
                    return;

            // STEP 2: Remove tier from previous alignment collection
                DimensionTier tier = RemoveTier(name);

            // STEP 3: Update tier alignment property
                tier.Weight = weight;

            // STEP 4: Add tier to new alignment collection
                this.AddTier(tier);
        }



        /// <summary>
        /// Converts a model axis direction (that may contain bitflags) into a single DrawingAlignment direction
        /// </summary>
        /// <param name="tierModelAxis">The Model Axis of the tier that the alignment is being calculated for</param>
        /// <param name="alignment">The Model Direction that has been specified as an alignment direction for the 
        /// tier (left/right/front/rear/top/bottom). May be a bitmask of multiple directions.</param>
        /// <returns></returns>
        public DrawingAxisDirection ToTierAlignmentDirection(ModelAxis tierModelAxis, ModelAxisDirection alignment)
        {
            // STEP 1: Check input / ABORT if nothing to do
                if (alignment == ModelAxisDirection.NONE)
                    return DrawingAxisDirection.NONE;

            // STEP 2: Check state
                if (this.DrawingController == null)
                    throw new InvalidOperationException("DimensionSet Cannot set tier alignment using model axis without a reference to a valid Drawing Controller");

            // STEP 3: Determine drawing alignment direction
                var drawingAlignment = this.DrawingController.ToDrawingDirection(alignment);
                drawingAlignment &= ~(DrawingAxisDirection.ZOrderUp | DrawingAxisDirection.ZOrderDown);   // Clear flags

            // STEP 4: Validate alignment
                if ((drawingAlignment != DrawingAxisDirection.NONE) && !drawingAlignment.IsSingleDirection())
                {
                    var tierDrawingAxis = _drawingController.ToDrawingAxes(tierModelAxis);

                    // Abort if tier will not show up on the drawing anyway
                    if (tierDrawingAxis == DrawingAxis.ZOrder)
                    {
                        return DrawingAxisDirection.NONE;
                    }

                    // Attempt simple clean ups (removing options that are clearly not valid)
                    if (tierModelAxis == ModelAxis.Y)
                    {
                        // Y Axis would never use bottom or top alignment
                        drawingAlignment &= ~(DrawingAxisDirection.Bottom | DrawingAxisDirection.Top);
                    }
                    else if (this.DrawingController.DrawingViewDirection.GetAxis() != ModelAxis.Y)
                    {
                        // View is a side view of some kind, and tier Model Axis is Z or X (both 
                        // "horizontal" axes). Left and Right would never be valid options.
                        drawingAlignment &= ~(DrawingAxisDirection.Left | DrawingAxisDirection.Right);
                    }
                        
                    // Re-Validate
                    if (!drawingAlignment.IsSingleDirection())
                        throw new InvalidOperationException(String.Format("Dimension Tier Alignment Invalid. ModelAxisDirection ({0}) converts to multiple valid drawing alignment directions", alignment));
                }

            // RETURN: Drawing alignment
            return drawingAlignment;
        }




        public void AddDimensions(ICollection<DimensionBase> dimensions, string dimensionTierNameBase, DrawingLayer layer = null, bool autoCreateAdditionalTiers = true)
        {
            this.AddDimensions(dimensions, dimensionTierNameBase, 0, layer, autoCreateAdditionalTiers);
        }

        public void AddDimension(DimensionBase dimension, string dimensionTierName, DrawingLayer layer = null, bool autoCreateAdditionalTiers = true)
        {
            // STEP 1: Check input
                if (dimension == null)
                    return;

            // STEP 2: Delegate to private method
                // TODO: If performance is an issue using an array of dimensions then a copy of the AddDimensions method will be needed for a single dimension
                this.AddDimensions(new DimensionBase[] { dimension }, dimensionTierName, 0, layer, autoCreateAdditionalTiers);
        }


        private void AddDimensions(ICollection<DimensionBase> dimensions, string dimensionTierNameBase, int dimensionTierStackedCount, DrawingLayer layer, bool autoCreateAdditionalTiers)
        {
            // STEP 1: Check input
                if ((dimensions == null) || (dimensions.Count == 0))
                    return;

            // STEP 2: Attempt to find the specified tier. ABORT if the tier is not in 
            //         the drawing.
                string dimensionTierName = (dimensionTierStackedCount > 0)
                    ? String.Concat(dimensionTierNameBase, "/", dimensionTierStackedCount.ToString(CultureInfo.InvariantCulture))
                    : dimensionTierNameBase;

                DimensionTier tier = null;
                if (!_tiersAvailable.TryGetValue(dimensionTierName, out tier))
                    return;

            // STEP 3: Create a new tier(s) if required - recursively
                if (autoCreateAdditionalTiers && tier.Overlaps(dimensions))
                {
                    // 3a) Increment "additional tier count" + generate new tier name
                        dimensionTierStackedCount++;
                        string nextDimensionTierName = String.Concat(dimensionTierNameBase, "/", dimensionTierStackedCount.ToString());

                    // 6b) Auto create tier
                        if (!this._tiersAvailable.ContainsKey(nextDimensionTierName))
                        {
                            // Create tier
                            this.AddTier(nextDimensionTierName, tier.ModelAxis, tier.Weight + 1, tier.Alignment, tier.VisibleDirections);

                            // Ensure auto creation worked
                            if (!this._tiersAvailable.ContainsKey(nextDimensionTierName))
                            {
                                Debug.Assert(false, "Dimension Tier Auto Create Failed", "Dimension Tier \"{0}\" was not auto created successfully!", new object[] { nextDimensionTierName });
                                return;
                            }
                        }

                    // 6c) RECURSE into this method with new tier
                        this.AddDimensions(dimensions, dimensionTierNameBase, dimensionTierStackedCount, layer, true);
                        return;
                }

            // STEP 7: Add the specified dimensions
                foreach (var dimension in dimensions)
                {
                    this.AddDimension(dimension, tier, layer);
                }

        }


        private void AddDimension(DimensionBase dimension, DimensionTier tier, DrawingLayer layer)
        {
            // STEP 1: Check arguments / ABORT if nothing to do
                // 1a) If specified tier already contains an instance of the 
                //     dimension, then ABORT (with no error)
                    if (tier.ContainsDimension(dimension))
                    {
                        //Debug.Print("DimensionSet.AddDimension(): Tier " + tier.Name + " already contains instance of dimension " + dimension.Id);
                        return;
                    }

            // STEP 2: Apply specified properties to dimension instance
                // 2a) Set dimension layer (if supplied)
                    if (layer != null)
                        dimension.DrawingLayer = layer;

            // STEP 3: Determine whether adding the dimension will have any effect on the dimension tier's offset
                    if (tier.DimensionsCount == 0)
                    {
                        // FLAG that tiers thickness is now invalid
                        //System.Diagnostics.Debug.Print("[DimensionSet].AddDimension(): Invalidating _tiersThickness");
                        this.FlagLayoutInvalid();
                    }

            // STEP 4: Add the dimension to the specified tier
                tier.AddDimension(dimension);

            // STEP 5: Add the dimension to our collection if its tier was found
                _dimensionsByAxis[dimension.Axis].Add(dimension);

                if (_dimensionsById.ContainsKey(dimension.Id))
                    _dimensionsById[dimension.Id].Add(dimension);
                else
                {
                    var dimList = new List<DimensionBase>();
                    dimList.Add(dimension);
                    _dimensionsById.Add(dimension.Id, dimList);
                }
        }



        public void RemoveDimension(DimensionBase dimension)
        {
            // STEP 1: Determine whether the specified Dimension is 
            //         actually in the set
                List<DimensionBase> dimList;
                if (!_dimensionsById.TryGetValue(dimension.Id, out dimList))
                    throw new ArgumentException("Specified dimension is not in the collection");

            // STEP 2: Remove dimension from "all dimensions" collection
                // TODO: Implement a more efficient method for removal of dimensions. 
                //       Low priority as, at present, nothing actually calls this RemoveDimension() method
                _dimensionsByAxis[dimension.Axis].Remove(dimension);

            // STEP 3: Remove the specific dimension instance (there may be multiple instances 
            //         of the same dimension, differently configured, but sharing the same ID)
                dimList.Remove(dimension);

            // STEP 4: Remove dimension collection for ID if there are no other 
            //         instances sharing the ID remaining
                if (dimList.Count == 0)
                    _dimensionsById.Remove(dimension.Id);

            // STEP 5: Remove dimension from parent tier
                if (dimension.Tier != null)
                {
                    // TODO: Implement more efficient method here
                    //       Low priority since tiers shouldn't contain too many dimensions)
                    _tiersAvailable[dimension.Tier.Name].RemoveDimension(dimension);
                }
        }

        public void RemoveDimensions(string id)
        {
            // STEP 1: Check specified ID can be found in this Dimension Set
                List<DimensionBase> dimList;
                if (!_dimensionsById.TryGetValue(id, out dimList))
                    throw new ArgumentException("Specified dimensions list is not in the collection");

            // STEP 2: Remove every dimension instance matching the specified 
            //         ID from the collections
                foreach (DimensionBase dim in dimList)
                {
                    // 2a) Remove the dimension instance from the "by Axis" collection
                    _dimensionsByAxis[dim.Axis].Remove(dim);

                    // 2b) Remove the dimension instance from its parent tier
                    if (dim.Tier != null)
                    {
                        // TODO: Implement more efficient method here
                        //       Low priority since tiers shouldn't contain too many dimensions)
                        _tiersAvailable[dim.Tier.Name].RemoveDimension(dim);
                    }
                }
                dimList.Clear();

            // STEP 3: Remove the entry from the "by ID" dictionary
                _dimensionsById.Remove(id);
        }

        public List<TDimension> GetDimensionsById<TDimension>(string id)
            where TDimension : DimensionBase
        {
            List<TDimension> result;

            return this.TryGetDimensionsById(id, out result) ? 
                result : 
                new List<TDimension>(0);
        }


        public bool TryGetDimensionsById<TDimension>(string id, out List<TDimension> dimensions) 
            where TDimension : DimensionBase
        {
            // STEP 1: Determine whether the specified dimension ID exists in the set
                List<DimensionBase> dimensionsWrk;
                if (!_dimensionsById.TryGetValue(id, out dimensionsWrk))
                {
                    // RETURN: FAILURE (Dimension not found)
                    dimensions = null;
                    return false;
                }

            // STEP 2: Filter the specified instances by the specified type
                dimensions = new List<TDimension>(dimensionsWrk.Count);
                foreach (var dimension in dimensionsWrk)
                {
                    var dimensionResult = dimension as TDimension;
                    if (dimensionResult == null) continue;

                    dimensions.Add(dimensionResult);
                }

            // RETURN: SUCCESS
            return true;
        }


        public bool TryGetDimensionsById(string id, out List<DimensionBase> dimensions)
        {
            return _dimensionsById.TryGetValue(id, out dimensions);
        }

        public bool ContainsDimension(string id)
        {
            List<DimensionBase> dims;
            return TryGetDimensionsById(id, out dims);
        }


        /// <summary>
        /// Adds every dimension in this collection to the specified DrawingCanvas
        /// </summary>
        /// <param name="drawingController">
        /// A reference to the drawing controller that owns the drawing that the 
        /// dimensions are to be appended to
        /// </param>
        public void AppendAllElementsToDrawing(DrawingController drawingController)
        {
            if (drawingController == null)
                throw new ArgumentNullException("drawingController");

            foreach (DimensionBase dimension in this.Dimensions)
            {
                drawingController.AddDrawingElement(dimension);
            }

            foreach (DrawingElement element in this._annotations)
            {
                drawingController.AddDrawingElement(element);
            }
        }


        /// <summary>
        /// Gets a list of all (non dimension) annotations
        /// </summary>
        public IList<DrawingElement> Annotations
        {
            get { return this._annotations.AsReadOnly(); }
        }


        public void AddAnnotation(DrawingElement annotation)
        {
            this._annotations.Add(annotation);

            // Ensure dimension has a valid drawing controller reference
            if (annotation.DrawingController == null)
            {
                annotation.DrawingController = this.DrawingController;
            }
        }

        public void RemoveAnnotation(DrawingElement annotation)
        {
            this._annotations.Remove(annotation);
        }

        public void RemoveAnnotationAt(int index)
        {
            this._annotations.RemoveAt(index);
        }

    }


}
