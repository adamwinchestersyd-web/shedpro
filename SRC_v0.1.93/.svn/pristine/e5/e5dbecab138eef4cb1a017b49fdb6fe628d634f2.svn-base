using System;
using System.Collections.Generic;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;

namespace ForeSite.Designer.BuildingModel
{
    #region Supporting Types
    #endregion // Supporting Types


    public abstract class OpeningArgs : IOpeningArgs, IAnchor
    {
        #region Fields

        private Building _building;
        private ComponentReferenceByName _wall;
        private Opening _resultOpening;


        private OpeningSupplierPart _openingDefinition;

        private double _y;
        private OpeningPositionMode _yMode;
        private double _height;

        private double? _hCoordinate;
        private OpeningPositionMode _hCoordinateMode;
        private double _hCoordinateOffset;
        private double _width;

        private bool? _end1JambIsRequired;
        private bool? _end2JambIsRequired;

        private LinearMetal _end1JambMaterial;
        private LinearMetal _end2JambMaterial;

        private double _end1ClearanceMin;   // Minimum clearance allowed at end1 (taken from edge of opening)
        private double _end2ClearanceMin;   // Minimum clearance allowed at end2 (taken from edge of opening)


        private List<AnchorLinkArgs> _end1AnchorLinks;
        private List<AnchorLinkArgs> _end2AnchorLinks;

        private bool? _end1AnchorLinksContainsLock;
        private bool? _end2AnchorLinksContainsLock;


        private ComponentReferenceByName _previousOpening;
        private ComponentReferenceByName _nextOpening;
        private double _previousOpeningOffset;
        private bool _previousOpeningOffsetIsLocked;


        private bool _openingBoundsConstraintIsSet;
        private ModelVerticalRect _openingBoundsConstraint;
        private WallSectionCollection _openingBoundsConstraintWalls;

        private NumericRange? _widthConstraint;
        private NumericRange? _heightConstraint;

        private NumericRange? _openingDefinitionHeightConstraint;
        private NumericRange? _openingDefinitionWidthConstraint;

        #endregion // Fields

        #region Constructors

        protected OpeningArgs(Building building)
        {
            this.Building = building;
            this._end1AnchorLinks = new List<AnchorLinkArgs>();
            this._end2AnchorLinks = new List<AnchorLinkArgs>();
        }

        #endregion // Constructors



        /// <summary>
        /// Resets cached information
        /// </summary>
        protected virtual void InvalidateCachedData()
        {
            this._end1JambIsRequired = null;
            this._end2JambIsRequired = null;

            this._openingBoundsConstraintIsSet = false;
            this._openingBoundsConstraintWalls = null;

            this._widthConstraint = null;
            this._heightConstraint = null;

            this._end1AnchorLinksContainsLock = null;
            this._end2AnchorLinksContainsLock = null;

            this._end1LinkedNeighbors = null;
            this._end2LinkedNeighbors = null;
            this._linkedSet = null;

            this._hCoordinateMode = OpeningPositionMode.UNKNOWN;
        }

        /// <summary>
        /// Invalidates the "layout", flagging that the position/size of this opening may not 
        /// be current and should be recalculated.
        /// </summary>
        public void InvalidateLayout()
        {
            this.InvalidateCachedData();
            this.LayoutisValid = false;
        }

        protected bool LayoutisValid { get; private set; }



        #region Public Properties

        public BuildingDesignEnvironment Environment
        {
            get { return (this.Building != null) ? this.Building.BuildingDesignEnvironment : null; }
        }


        public Building Building
        {
            get { return _building; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "OpeningCreateCommandArgs.Building cannot be null");

                var oldBuilding = this._building;
                this._building = value;

                this.OnBuildingSet(oldBuilding, this._building);
            }
        }


        /// <summary>
        /// This property is set when the args are joined to an Opening Group.
        /// </summary>
        public OpeningGroup ParentGroup { get; set; }


        /// <summary>
        /// This property is set when the args are joined to a Set within an Opening Group
        /// </summary>
        public OpeningSet ParentSet { get; set; }


        /// <summary>
        /// Gets or sets the Id for the existing opening
        /// </summary>
        public Guid Id { get; set; }

        

        /// <summary>
        /// Gets or sets an existing opening that is the result of these creation arguments
        /// </summary>
        public Opening ResultOpening
        {
            get { return _resultOpening; }
            set
            {
                _resultOpening = value;
                this.Id = this._resultOpening != null ? this._resultOpening.Id : Guid.Empty;
            }
        }


        public List<AnchorLinkArgs> GetAnchorLinks(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this._end1AnchorLinks;
                case WallEnd.End2:
                    return this._end2AnchorLinks;
                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }


        double IOpeningArgs.HCoordinate
        {
            get
            {
                return (this.HCoordinate != null)
                           ? this.HCoordinate.Value
                           : double.NaN;
            }
            set
            {
                this.HCoordinate = (!double.IsNaN(value)) 
                    ? value 
                    : (double?)null;
            }
        }


        ModelAxis IOpeningArgs.Axis
        {
            get { return this.Wall.Axis; }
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

        public IAnchor GetEndAnchor(WallEnd end, int index = 0)
        {
            int anchorsCount = this.GetEndAnchorLinksCount(end);
            if (index >= anchorsCount || index < 0)
                return null;

            return this.GetEndAnchorLinkArgs(end, index).TargetAnchor;
        }

        public AnchorLinkArgs GetEndAnchorLinkArgs(WallEnd end, int index = 0)
        {
            return this.GetAnchorLinks(end)[index];
        }

        public void SetEndAnchorLinkArgs(WallEnd end, AnchorLinkArgs link, int anchorIndex = 0)
        {
            var links = this.GetAnchorLinks(end);

            if (anchorIndex == links.Count)
            {
                links.Add(link);
            }
            else
            {
                links[anchorIndex] = link;
            }

            // Clear cached data
            this.InvalidateLayout();
        }

        public AnchorLinkArgs SetEndAnchor(WallEnd end, IAnchor targetAnchor, double offset = 0.0, bool offsetIsLocked = false, int anchorIndex = 0)
        {
            var links = this.GetAnchorLinks(end);

            if (this.Wall == null)
                throw new InvalidOperationException("Cannot set end anchor in OpeningCreateArgs until Wall property is set");

            var wallAxis = this.Wall.Axis;
            if (!wallAxis.IsSingleHorizontalAxis())
                throw new ArgumentException("Wall in OpeningCreateArgs does not have an axis defined");

            // STEP 1: Get or create AnchorLink
                if (anchorIndex > links.Count + 1)
                    throw new ArgumentOutOfRangeException("anchorIndex");

                AnchorLinkArgs link;
                if (anchorIndex == links.Count)
                {
                    link = new AnchorLinkArgs();
                    links.Add(link);
                } else
                {
                    link = links[anchorIndex];
                }
                

            // STEP 2: Apply properties
                link.SourceAnchor = this.ResultOpening;
                
                link.TargetAnchor = targetAnchor;
                link.TargetAnchorEdge = Opening.GetEndAnchorLinkTargetEdge(this, end);
                link.Offset = offset;
                link.OffsetIsLocked = offsetIsLocked;

            // STEP 3: Clear cached data
                this.InvalidateLayout();

            // RETURN: Created or Updated AnchorLinkArgs
            return link;
        }

        


        protected virtual void OnBuildingSet(Building previousBuilding, Building building)
        {
            this.InvalidateCachedData();
        }


        public double PreviousOpeningOffset
        {
            get { return _previousOpeningOffset; }
            set
            {
                if (_previousOpeningOffset == value)
                    return;

                _previousOpeningOffset = value;

                this.InvalidateLayout();
            }
        }


        public bool PreviousOpeningOffsetIsLocked
        {
            get { return _previousOpeningOffsetIsLocked; }
            set
            {
                if (_previousOpeningOffsetIsLocked == value)
                    return;

                _previousOpeningOffsetIsLocked = value;

                this.InvalidateLayout();
            }
        }

        


        public Opening PreviousOpening
        {
            get { return _previousOpening.Component as Opening; }
            set
            {
                if (ComponentReferenceByName.AssignComponentReference(ref _previousOpening, value))
                {
                    this.InvalidateLayout();    
                }
            }
        }

        public Opening NextOpening
        {
            get { return _nextOpening.Component as Opening; }
            set
            {
                if (ComponentReferenceByName.AssignComponentReference(ref _nextOpening, value))
                {
                    this.InvalidateLayout();    
                }
            }
        }

        /// <summary>
        /// Points to the next opening args in an Opening Group
        /// </summary>
        public OpeningArgs NextOpeningArgs { get; set; }

        /// <summary>
        /// Points to the previous opening args in an Opening Group
        /// </summary>
        public OpeningArgs PreviousOpeningArgs { get; set; }


        /// <summary>
        /// Returns the next component along the wall in the specified direction. This may be the 
        /// neighbouring opening, or it could be the anchor at the end of the opening set.
        /// </summary>
        /// <returns></returns>
        public IAnchor GetAdjacentComponent(WallEnd end)
        {
            // STEP 1: Get neighbouring opening
                var neighborArgs = this.GetAdjacentOpeningArgs(end);
                if (neighborArgs != null)
                    return neighborArgs;


            // STEP 2: TRY to get neighbouring opening
                var neighborOpening = this.GetAdjacentOpening(end);
                if (neighborOpening != null)
                    return neighborOpening;


            // STEP 3: RETURN innermost anchor
            return this.GetEndAnchor(end);
        }


        public Opening GetAdjacentOpening(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.PreviousOpening;

                case WallEnd.End2:
                    return this.NextOpening;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        public void SetAdjacentOpening(WallEnd end, Opening value)
        {
            switch (end)
            {
                case WallEnd.End1:
                    this.PreviousOpening = value;
                    break;

                case WallEnd.End2:
                    this.NextOpening = value;
                    break;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        public OpeningArgs GetAdjacentOpeningArgs(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.PreviousOpeningArgs;

                case WallEnd.End2:
                    return this.NextOpeningArgs;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        public void SetAdjacentOpeningArgs(WallEnd end, OpeningArgs value)
        {
            switch (end)
            {
                case WallEnd.End1:
                    this.PreviousOpeningArgs = value;
                    break;

                case WallEnd.End2:
                    this.NextOpeningArgs = value;
                    break;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

       

        /// <summary>
        /// Reference to parent Wall to which the opening will be added
        /// </summary>
        public Wall Wall { 
            get { return _wall.Component as Wall; }
            set
            {
                if (ComponentReferenceByName.AssignComponentReference(ref _wall, value))
                {
                    this.InvalidateCachedData();    
                }
                
            }
        }





        /// <summary>
        /// Y coordinate of the center of the opening
        /// </summary>
        public double Y
        {
            get { return _y; }
            set
            {
                if (_y == value)
                    return;
                
                _y = value;

                this.InvalidateLayout();
            }
        }


        /// <summary>
        /// Y coordinate of the center of the opening
        /// </summary>
        public OpeningPositionMode YMode
        {
            get { return _yMode; }
            set
            {
                if (_yMode == value)
                    return;

                _yMode = value;

                this.InvalidateLayout();
            }
        }

        

        /// <summary>
        /// Desired width of the new opening - for resizable openings.
        /// </summary>
        public double Width
        {
            get { return _width; }
            set
            {
                if (_width == value)
                    return;

                _width = value;

                this.InvalidateLayout();
            }
        }

        

        /// <summary>
        /// Desired height of the new opening - for resizable openings.
        /// </summary>
        public double Height
        {
            get { return _height; }
            set
            {
                if (_height == value)
                    return;

                _height = value;

                this.InvalidateLayout();
            }
        }

        /// <summary>
        /// Specifies a support to be removed in order to place the opening between the two anchors
        /// </summary>
        public ISupport SupportToRemove { get; set; }


        public Class OpeningClass
        {
            get { return this.Building.Environment.Classes.GetItem(this.OpeningClassName.DomainEID, this.OpeningClassName.Name); } 
            set
            {
                this.OpeningClassName = new ClassName(value.System, value.Domain.Id, value.Name);
                this.InvalidateCachedData();
            }
        }

        public CMFName OpeningClassName { get; set; }


        /// <summary>
        /// Set to TRUE to include the actual opening part (door, window, roll-a-door curtain + tracks) 
        /// in the opening. If set to FALSE then the part will be flagged as "customer to supply"
        /// </summary>
        public bool IncludeOpeningInPartsList { get; set; }


        
        public OpeningSupplierPart OpeningDefinition
        {
            get { return _openingDefinition; }
            set
            {
                if (_openingDefinition == value)
                    return;

                _openingDefinition = value;

                this.InvalidateCachedData();
            }
        }

        public MetalFinish FlashingFinish { get; set; }

        public MetalFinish OpeningFinish { get; set; }

        public MetalFinish OpeningFinishEffective
        {
            get { return Opening.GetOpeningFinishEffective(this.OpeningFinish, this.Building); }
        }



        /// <summary>
        /// Records information about the opening's current position (if 
        /// these args represent an existing opening)
        /// </summary>
        public virtual double? HCoordinate
        {
            get { return _hCoordinate; }
            internal set
            {
                if (_hCoordinate == value)
                    return;

                _hCoordinate = value;

                this.InvalidateCachedData();
            }
        }

        public double HCoordinateEffective
        {
            get
            {
                if (this.HCoordinate == null)
                    return double.NaN;

                return this.HCoordinate.Value + this.HCoordinateOffset;
            }
            set
            {
                this.HCoordinate = value - this.HCoordinateOffset;
            }
        }

        
        public virtual double HCoordinateOffset
        {
            get { return _hCoordinateOffset; }
            set
            {
                if (_hCoordinateOffset == value)
                    return;

                _hCoordinateOffset = value;

                this.InvalidateCachedData();
            }
        }

        public virtual double End1HCoordinate 
        { 
            get { 
                return (this.HCoordinate == null) 
                    ? double.NaN
                    : Opening.GetEnd1HCoordinate(this.HCoordinateEffective, this.Width); 
            }
        }

        public virtual double End2HCoordinate
        {
            get
            {
                return (this.HCoordinate == null)
                    ? double.NaN
                    : Opening.GetEnd2HCoordinate(this.HCoordinateEffective, this.Width);
            }
        }

        /// <summary>
        /// Minimum clearance required for end 1 (taken from edge of opening in sheetmetal)
        /// </summary>
        public virtual double End1ClearanceMin
        {
            get { return _end1ClearanceMin; }
            set { _end1ClearanceMin = value; }
        }

        /// <summary>
        /// Minimum clearance required for end 2 (taken from edge of opening in sheetmetal)
        /// </summary>
        public virtual double End2ClearanceMin
        {
            get { return _end2ClearanceMin; }
            set { _end2ClearanceMin = value; }
        }

        
        public virtual LinearMetal End1JambMaterial
        {
            get { return _end1JambMaterial; }
            set { _end1JambMaterial = value; }
        }


        public virtual LinearMetal End2JambMaterial
        {
            get { return _end2JambMaterial; }
            set { _end2JambMaterial = value; }
        }



        public virtual double HeadClearanceMin { get; set; }



        public bool GetJambIsRequired(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.End1JambIsRequired;

                case WallEnd.End2:
                    return this.End2JambIsRequired;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        /// <summary>
        /// Gets whether a Jamb is mandatory at End1. If false, then the door 
        /// track can be affixed directly to a neighbouring support member
        /// </summary>
        public bool End1JambIsRequired
        {
            get
            {
                if (_end1JambIsRequired == null)
                {
                    this._end1JambIsRequired = this.DoGetJambIsRequired(WallEnd.End1);
                }
                
                return _end1JambIsRequired.Value;
            }
        }

        /// <summary>
        /// Gets whether a Jamb is mandatory at End2. If false, then the door 
        /// track can be affixed directly to a neighbouring support member
        /// </summary>
        public bool End2JambIsRequired
        {
            get
            {
                if (_end2JambIsRequired == null)
                {
                    this._end2JambIsRequired = this.DoGetJambIsRequired(WallEnd.End2);
                }
                
                return _end2JambIsRequired.Value;
            }
        }


        public double End1JambHSize
        {
            get { return this.GetJambHSize(WallEnd.End1); }
        }
        public double End2JambHSize
        {
            get { return this.GetJambHSize(WallEnd.End2); }
        }

        public double GetJambHSize(WallEnd end)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return this.DoGetJambHSize(end, this.End1JambMaterial);
                case WallEnd.End2:
                    return this.DoGetJambHSize(end, this.End2JambMaterial);
                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        #endregion // Public Properties


        ///// <summary>
        ///// Refresh positions of all openings in this opening's group
        ///// </summary>
        //protected void RefreshGroupPositions()
        //{
        //    // STEP 1: ABORT if it's not possible to continue
        //        if (Building == null)
        //            throw new InvalidOperationException("Cannot refresh group positions in OpeningCreateCommandArgs until Building reference is set");

        //    // STEP 2: Create or re-use an Opening Group
        //        var group = this.Group ?? new OpeningGroup(this);       // If group reference is already set then the existing group will 
        //                                                                // be used, otherwise a new one will be created
        //    // STEP 3: Call on OpeningGroup to re-calculate positions
        //        group.RefreshPositions();
        //}


        /// <summary>
        /// Synchronises the specified opening, applying 
        /// </summary>
        /// <param name="target"></param>
        public virtual void FillOpening(Opening target)
        {
            target.Definition = this.OpeningDefinition;

            if (this.HCoordinate.HasValue)
            {
                target.HCoordinateOffset = this.HCoordinateOffset;
                target.HCoordinate = this.HCoordinate.Value;
            }

            target.Y = this.Y;
            target.YMode = this.YMode;
        }


        #region Private Methods



        #endregion // Private Methods




        /// <summary>
        /// Refreshes the Width (which ensures that dynamic-width openings' Width 
        /// properties reflect their calculated width) and the End1/End2 ClearanceMin 
        /// properties.
        /// </summary>
        public void RefreshWidth()
        {
            this.DoRefreshWidth();

            this.End1ClearanceMin = this.DoGetClearanceMin(WallEnd.End1);
            this.End2ClearanceMin = this.DoGetClearanceMin(WallEnd.End2);
        }

        public void RefreshHeight()
        {
            this.DoRefreshHeight();
        }


        ///// <summary>
        ///// Refreshes the horizontal position
        ///// </summary>
        //public void RefreshHPosition()
        //{
        //    // TODO: Implement method to refresh default position (centered between anchors / next opening etc)
        //}

        ///// <summary>
        ///// Refreshes the horizontal position
        ///// </summary>
        //public void RefreshYPosition()
        //{

        //}


        /// <summary>
        /// Determines whether a jamb is required at the specified end
        /// </summary>
        /// <param name="end"></param>
        /// <returns></returns>
        protected abstract bool DoGetJambIsRequired(WallEnd end);



        /// <summary>
        /// Returns the range of allowable widths for the current height 
        /// and other arguments in this object
        /// </summary>
        public NumericRange WidthConstraint
        {
            get
            {
                if (_widthConstraint == null)
                {
                    _widthConstraint = new NumericRange(ComparisonOperator.GTE, this.DoGetMinimumWidth(), ComparisonOperator.LTE, this.DoGetMaximumWidth());                    
                }
                return _widthConstraint.Value;
            }
        }


        protected abstract double DoGetMinimumWidth();
        protected abstract double DoGetMinimumHeight();

        /// <summary>
        /// Returns the range of allowable widths for the current height 
        /// and other arguments in this object
        /// </summary>
        public NumericRange HeightConstraint
        {
            get
            {
                if (_heightConstraint == null)
                {
                    _heightConstraint = new NumericRange(ComparisonOperator.GTE, this.DoGetMinimumHeight(), ComparisonOperator.LTE, this.DoGetMaximumHeight());
                }
                return _heightConstraint.Value;
            }
        }


        protected abstract double DoGetMaximumWidth();
        protected abstract double DoGetMaximumHeight();



        /// <summary>
        /// Returns the range of allowable openingDefinitionWidths for the current openingDefinitionHeight 
        /// and other arguments in this object
        /// </summary>
        public NumericRange OpeningDefinitionWidthConstraint
        {
            get
            {
                if (_openingDefinitionWidthConstraint == null)
                {
                    _openingDefinitionWidthConstraint = new NumericRange(ComparisonOperator.GTE, this.DoGetMinimumOpeningDefinitionWidth(), ComparisonOperator.LTE, this.DoGetMaximumOpeningDefinitionWidth());
                }
                return _openingDefinitionWidthConstraint.Value;
            }
        }




        protected abstract double DoGetMinimumOpeningDefinitionWidth();
        protected abstract double DoGetMinimumOpeningDefinitionHeight();

        /// <summary>
        /// Returns the range of allowable openingDefinitionWidths for the current openingDefinitionHeight 
        /// and other arguments in this object
        /// </summary>
        public NumericRange OpeningDefinitionHeightConstraint
        {
            get
            {
                if (_openingDefinitionHeightConstraint == null)
                {
                    _openingDefinitionHeightConstraint = new NumericRange(ComparisonOperator.GTE, this.DoGetMinimumOpeningDefinitionHeight(), ComparisonOperator.LTE, this.DoGetMaximumOpeningDefinitionHeight());
                }
                return _openingDefinitionHeightConstraint.Value;
            }
        }



        public abstract bool IsDynamicWidth { get; }

        public abstract bool IsDynamicHeight { get; }


        /// <summary>
        /// Returns the minimum spacing (from the outside of the jamb) to the next anchor 
        /// on the wall (either the neighbouring opening, or the inner anchor)
        /// </summary>
        /// <param name="end"></param>
        /// <returns></returns>
        protected abstract double DoGetSpacingMin(WallEnd end);


        /// <summary>
        /// Returns the horizontal size of the jamb on the specified side of the opening.
        /// </summary>
        /// <param name="end"></param>
        /// <param name="jambMaterial"></param>
        /// <returns></returns>
        protected abstract double DoGetJambHSize(WallEnd end, LinearMetal jambMaterial);


        protected virtual double DoGetClearanceMin(WallEnd end)
        {
            double result = this.GetJambIsRequired(end) ? this.GetJambHSize(end) : 0.0;
            result += this.DoGetSpacingMin(end);

            return result;
        }

        protected abstract bool DoRefreshWidth();

        protected abstract bool DoRefreshHeight();

        protected abstract double DoGetMaximumOpeningDefinitionWidth();
        protected abstract double DoGetMaximumOpeningDefinitionHeight();





        /// <summary>
        /// Returns an array of all openings linked to this 
        /// one (which will move with it)
        /// </summary>
        public OpeningArgs[] LinkedSet
        {
            get
            {
                if (_linkedSet == null)
                {
                    var end1Neighbors = this.GetLinkedNeighbors(WallEnd.End1);
                    var end2Neighbors = this.GetLinkedNeighbors(WallEnd.End2);

                    this._linkedSet = new OpeningArgs[end1Neighbors.Length + end2Neighbors.Length + 1];

                    if (end1Neighbors.Length > 0)
                    {
                        Array.Copy(end1Neighbors, this._linkedSet, end1Neighbors.Length);    
                    }

                    this._linkedSet[end1Neighbors.Length] = this;

                    if (end2Neighbors.Length > 0)
                    {
                        Array.Copy(end2Neighbors, 0, this._linkedSet, end1Neighbors.Length + 1, end2Neighbors.Length);    
                    }
                }

                return this._linkedSet;
            }
        }
        private OpeningArgs[] _linkedSet;


        ///// <summary>
        ///// Gets neighboring openings that are "locked" to this one
        ///// </summary>
        //public OpeningCreateCommandArgs[] End1LinkedNeighbors
        //{
        //    get { return this.GetLinkedNeighbors(WallEnd.End1); }
        //}
        private OpeningArgs[] _end1LinkedNeighbors;

        ///// <summary>
        ///// Gets neighboring openings that are "locked" to this one
        ///// </summary>
        //public OpeningCreateCommandArgs[] End2LinkedNeighbors
        //{
        //    get { return this.GetLinkedNeighbors(WallEnd.End2); }
        //}
        private OpeningArgs[] _end2LinkedNeighbors;

        /// <summary>
        /// Gets neighboring openings that are "locked" to this one
        /// </summary>
        public OpeningArgs[] GetLinkedNeighbors(WallEnd end, bool forceRefresh = false)
        {
            switch (end)
            {
                case WallEnd.End1:
                    return (!forceRefresh && _end1LinkedNeighbors != null)
                               ? this._end1LinkedNeighbors
                               : (this._end1LinkedNeighbors = this.DoGetLinkedNeighbors(WallEnd.End1));

                case WallEnd.End2:
                    return (!forceRefresh && _end2LinkedNeighbors != null)
                               ? this._end2LinkedNeighbors
                               : (this._end2LinkedNeighbors = this.DoGetLinkedNeighbors(WallEnd.End2));

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        private OpeningArgs[] DoGetLinkedNeighbors(WallEnd end)
        {
            List<OpeningArgs> result = new List<OpeningArgs>();
            this.DoFillLinkedNeighbors(end, result, 0);

            return result.ToArray();
        }
        private bool DoFillLinkedNeighbors(WallEnd end, List<OpeningArgs> result, int recurseCount)
        {
            // STEP 1: Check Arguments
                if (!end.IsValidSingleEnd())
                {
                    throw new ArgumentOutOfRangeException("end");
                }

                if (recurseCount > 100)
                {
                    return false;
                }

            // STEP 2: Get Neighbour and ABORT if there is no neighbour
                var neighbour = this.GetAdjacentOpeningArgs(end);
                if (neighbour == null)
                    return true;


            // STEP 3: Determine if offset between this opening and 
            //         neighbour is locked. ABORT if it is not.
                bool isLocked = (end == WallEnd.End1)
                                    ? this.PreviousOpeningOffsetIsLocked
                                    : neighbour.PreviousOpeningOffsetIsLocked;

                if (!isLocked)
                    return true;
            

            // STEP 4: Append Locked opening to the result
                result.Add(neighbour);

            // STEP 5: RECURSE
            return neighbour.DoFillLinkedNeighbors(end, result, recurseCount + 1);
        }


        public bool AnchorLinksContainsLock
        {
            get { return this.GetAnchorLinksContainsLock(WallEnd.End1) || this.GetAnchorLinksContainsLock(WallEnd.End2); }
        }
        public bool End2AnchorLinksContainsLock
        {
            get
            {
                if (this._end2AnchorLinksContainsLock == null)
                {
                    this._end2AnchorLinksContainsLock = this.DoGetAnchorLinksContainsLock(WallEnd.End2);
                }

                return this._end2AnchorLinksContainsLock.Value;
            }
        }


        public bool GetAnchorLinksContainsLock(WallEnd openingEnd, bool forceRefresh = false)
        {
            switch (openingEnd)
            {
                case WallEnd.End1:
                    return (!forceRefresh && this._end1AnchorLinksContainsLock != null)
                               ? this._end1AnchorLinksContainsLock.Value
                               : (this._end1AnchorLinksContainsLock = this.DoGetAnchorLinksContainsLock(WallEnd.End1)).Value;

                case WallEnd.End2:
                    return (!forceRefresh && this._end2AnchorLinksContainsLock != null)
                               ? this._end2AnchorLinksContainsLock.Value
                               : (this._end2AnchorLinksContainsLock = this.DoGetAnchorLinksContainsLock(WallEnd.End2)).Value;

                default:
                    throw new ArgumentOutOfRangeException("openingEnd");
            }
        }
        private bool DoGetAnchorLinksContainsLock(WallEnd openingEnd)
        {
            // RETURN: TRUE if at least one anchor link is locked
                double dummyH;
                return OpeningArgs.TryGetPositionFromLockedEndAnchor(this, openingEnd, 0, out dummyH);
        }


        public OpeningPositionMode HCoordinateMode
        {
            get
            {
                if (_hCoordinateMode == OpeningPositionMode.UNKNOWN)
                {
                    bool isLocked = this.GetAnchorLinksEffectiveLock(WallEnd.End1) || this.GetAnchorLinksEffectiveLock(WallEnd.End2);

                    this._hCoordinateMode = (isLocked)
                                                ? OpeningPositionMode.SpecifiedPosition
                                                : OpeningPositionMode.Automatic;
                }

                return this._hCoordinateMode;
            }
        }

        /// <summary>
        /// Returns TRUE if this opening, or one of the linked neighbours in 
        /// the specified direction are locked
        /// </summary>
        /// <param name="end"></param>
        /// <returns></returns>
        public bool GetAnchorLinksEffectiveLock(WallEnd end)
        {
            // STEP 1: Determine whether there are any locked anchor links
                if (this.AnchorLinksContainsLock)
                {
                    return true;
                }

            // STEP 2: Check Neighbours
                return this.GetLinkedSetNeighborsLock(end);
        }

        /// <summary>
        /// Returns TRUE if this opening, or one of the linked neighbours in 
        /// the specified direction are locked
        /// </summary>
        /// <param name="end"></param>
        /// <returns></returns>
        public bool GetLinkedSetNeighborsLock(WallEnd end)
        {
            // STEP 1: Check Neighbours: Get linked neighbours in the specified direction
            var linkedNeighbors = this.GetLinkedNeighbors(end, true);

            // STEP 2: Check for locks anywhere in the linked neighbours
            return ContainsLockedOpening(linkedNeighbors);
        }



        /// <summary>
        /// Returns TRUE if any of the 
        /// </summary>
        /// <param name="items"></param>
        /// <returns></returns>
        public static bool ContainsLockedOpening(IList<OpeningArgs> items)
        {
            foreach (var item in items)
            {
                if (item.AnchorLinksContainsLock)
                {
                    return true;
                }
            }

            return false;
        }



        #region Position Calculation


        #endregion // Position Calculation



        #region IAnchor Interface

        public double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            return this.GetBoundingCoordinate(edge);
        }

        public Gridline GetAnchorGridline(ModelAxisDirection edge)
        {
            return this.GetBoundingGridline(edge);
        }

        public event AnchorPositionChangedEventHandler AnchorPositionChanged;


        public bool IsRenderable
        {
            get { return this.Wall != null && this.Wall.IsRenderable; }
        }

        public bool GetHasBoundingGridlines(ModelAxis axis, ComponentBoundsType boundsType = null)
        {
            switch (axis)
            {
                case ModelAxis.X:
                    return this.Wall != null && this.Wall.Axis == ModelAxis.Z;

                case ModelAxis.Z:
                    return this.Wall != null && this.Wall.Axis == ModelAxis.X;

                case ModelAxis.Y:
                    return false;

                default:
                    throw new ArgumentOutOfRangeException("axis");
            }
        }

        public Gridline GetBoundingGridline(ModelAxisDirection direction, ComponentBoundsType boundsType = null)
        {
            var parentWall = this.Wall;
            if (parentWall == null)
                return null;

            switch (direction)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                    return (parentWall.Axis == ModelAxis.X)
                               ? parentWall.GetBoundingGridline(direction, boundsType)
                               : null;

                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    return (parentWall.Axis == ModelAxis.Z)
                               ? parentWall.GetBoundingGridline(direction, boundsType)
                               : null;

                case ModelAxisDirection.Bottom:
                case ModelAxisDirection.Top:
                    return null;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        public double GetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType = null)
        {
            var parentWall = this.Wall;
            if (parentWall == null)
                return double.NaN;

            var wallAxis = this.Wall.Axis;
            if (!wallAxis.IsSingleHorizontalAxis())
                return double.NaN;


            switch (direction)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                    switch (parentWall.Axis)
                    {
                        case ModelAxis.X:
                            // Side Wall Opening
                            return parentWall.GetBoundingCoordinate(direction, boundsType);

                        case ModelAxis.Z:
                            // End Wall Opening
                            return (direction == ModelAxisDirection.Front)
                                       ? this.End2HCoordinate
                                       : this.End1HCoordinate;

                        default:
                            return double.NaN;
                    }

                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    switch (parentWall.Axis)
                    {
                        case ModelAxis.X:
                            // Side Wall Opening
                            return (direction == ModelAxisDirection.Right)
                                       ? this.End2HCoordinate
                                       : this.End1HCoordinate;

                        case ModelAxis.Z:
                            // End Wall Opening
                            return parentWall.GetBoundingCoordinate(direction, boundsType);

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

        public ModelVerticalRect GetVerticalFaceBounds(ModelAxis horizontalAxis, ComponentBoundsType boundsType = null)
        {
            return Component.GetComponentVerticalFaceBounds(this, horizontalAxis, boundsType);
        }

        #endregion IAnchor Interface



        #region Helper Methods


        public WallSectionCollection OpeningBoundsConstraintWalls
        {
            get {
                return _openingBoundsConstraintWalls ??
                       (_openingBoundsConstraintWalls = this.Wall.WallSpan.GetWallBounds(this.DoGetOpeningBoundsConstraintWallBoundsType(), GeometryType.AsConstructed));
            }
        }


        /// <summary>
        /// Returns a ModelVerticalRect representing the area that the opening must fit within. This is intended 
        /// to further constrain openings from what the basic Wallspan bounds constraint allows (and must be 
        /// intersected with those bounds)
        /// </summary>
        /// <returns></returns>
        public ModelVerticalRect OpeningBoundsConstraint
        {
            get
            {
                if (!this._openingBoundsConstraintIsSet)
                {
                    this._openingBoundsConstraint = this.DoGetOpeningBoundsConstraint();
                    this._openingBoundsConstraintIsSet = true;
                }

                // RETURN: Opening bounds constraint rectangle
                return this._openingBoundsConstraint;
            }
        }

        /// <summary>
        /// Returns the wall bounds type that should be taken from the parent wallspan in order 
        /// to compute allowable bounds for this opening. RADs use a special bounds type
        /// </summary>
        /// <returns></returns>
        protected virtual WallBoundsType DoGetOpeningBoundsConstraintWallBoundsType()
        {
            return WallBoundsType.FramingBehind;
        } 

        protected virtual ModelVerticalRect DoGetOpeningBoundsConstraint()
        {
            // STEP 1: Get horizontal range available
                double end1H = Opening.GetEnd1HLimit(this.Wall, Opening.GetEndAnchor(this, WallEnd.End1), this.PreviousOpening, allowNeighbourComponentMovement: false);
                double end2H = Opening.GetEnd2HLimit(this.Wall, Opening.GetEndAnchor(this, WallEnd.End2), this.NextOpening, allowNeighbourComponentMovement: false);

            // STEP 2: Get height range above horizontal area of door insertion point
                //var wallspanSections = this.Wall.WallSpan.GetWallSections(WallBoundsType.Framing);
                WallSectionCollection wallSections = this.OpeningBoundsConstraintWalls;

                var topEdgeHeightRange = wallSections.GetYRangeBetween(end1H, end2H, WallSectionYPosition.Upper);
                var bottomEdgeHeightRange = wallSections.GetYRangeBetween(end1H, end2H, WallSectionYPosition.Lower);

                double constraintTop = topEdgeHeightRange.Max;

            // STEP 3: SPECIAL CASE: Openings in building perimeter side walls under 
            //                       raking beams and barn awnings
                var end1PortalFrame = Opening.GetEndAnchor(this, WallEnd.End1) as PortalFrame;
                var end2PortalFrame = Opening.GetEndAnchor(this, WallEnd.End2) as PortalFrame;

                ModelAxisDirection onShedSideWallDirection = ModelAxisDirection.NONE;
                if ((this.Wall.Axis == ModelAxis.X) && (this.Wall.AxisGridline == this.Building.GridlineFront))
                    onShedSideWallDirection = ModelAxisDirection.Front;

                if ((this.Wall.Axis == ModelAxis.X) && (this.Wall.AxisGridline == this.Building.GridlineRear))
                    onShedSideWallDirection = ModelAxisDirection.Rear;


                if ((onShedSideWallDirection != ModelAxisDirection.NONE) && (end1PortalFrame != null) && (end2PortalFrame != null))
                {
                    // Check for under raking beam
                    if (Math.Abs(end2PortalFrame.Index - end1PortalFrame.Index) == 2)
                    {
                        // Opening is positioned between two portal frames either side of a central frame
                        var middleFrame = this.Building.Frames.GetValueAs<PortalFrame>((end2PortalFrame.Index + end1PortalFrame.Index) / 2);
                        var support = middleFrame.GetSupport(onShedSideWallDirection);
                        if (support.SupportIsSpan || this.SupportToRemove != null)
                        {
                            constraintTop -= 300.0;
                        }
                    }

                    // Check for under portal frame
                    var end1BarnAwning = end1PortalFrame.GetAwning(onShedSideWallDirection) as BarnAwning;
                    var end2BarnAwning = end2PortalFrame.GetAwning(onShedSideWallDirection) as BarnAwning;
                    if (end1BarnAwning != null && end2BarnAwning != null && this.Y <= end1BarnAwning.RoofApexHeight)
                    {
                        constraintTop = Math.Min(end1BarnAwning.RoofApexHeight, end2BarnAwning.RoofApexHeight);
                    }
                }

            // RETURN: Bounds Available
            return new ModelVerticalRect(
                        this.Wall.Axis,
                        end1H,
                        bottomEdgeHeightRange.Min,
                        end2H - end1H,
                        constraintTop - bottomEdgeHeightRange.Min
                    );
        }



        public static bool TryGetPositionFromLockedEndAnchor(OpeningArgs openingArgs, WallEnd openingEnd, double widthProposed, out double hCoordinateEffective)
        {
            // TODO: Consider encapsulating an OpeningArgs object inside every Opening Entity so that this code can be shared between live and proposed openings
            if (openingArgs == null)
                throw new ArgumentNullException("openingArgs");


            var anchorLinks = openingArgs.GetAnchorLinks(openingEnd);

            double direction = (openingEnd == WallEnd.End2) ? -1.0 : 1.0;

            foreach (AnchorLinkArgs linkArgs in anchorLinks)
            {
                if (!linkArgs.OffsetIsLocked)
                    continue;

                hCoordinateEffective = linkArgs.TargetAnchorCoordinate + ((linkArgs.Offset + (widthProposed / 2.0)) * direction);
                return true;
            }

            // RETURN: No locked anchors
            hCoordinateEffective = double.NaN;
            return false;
        }

        #endregion //  Helper Methods

    }
}
