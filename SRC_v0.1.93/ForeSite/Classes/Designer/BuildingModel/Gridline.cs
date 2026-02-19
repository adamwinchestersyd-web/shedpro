using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Media;

using ForeSite.Designer;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;

using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
    #region Supporting Types and Interfaces

    public interface IGridlineCoordinateSource
    {
        double GetCoordinate(Gridline gridline);
        PropertySetResult SetCoordinate(Gridline gridline, double coordinate, PropertySetArgs propertySetArgs);

        /// <summary>
        /// Converts a property value to a coordinate for the specified gridline
        /// </summary>
        /// <param name="gridline"></param>
        /// <param name="propertyValue"></param>
        /// <returns></returns>
        double CoordinateSourceToCoordinate(Gridline gridline, double propertyValue);

        /// <summary>
        /// Converts a coordinate to a property value for the specified gridline
        /// </summary>
        /// <param name="gridline"></param>
        /// <param name="coordinate"></param>
        /// <returns></returns>
        double CoordinateSourceToPropertyValue(Gridline gridline, double coordinate);
    }

    public enum GridlinePositionMode : int
    {
        Fixed,
        Relative,
        Absolute
    }

    /// <summary>
    /// Specifies the nature of a relationship between gridlines.
    /// </summary>
    [Flags]
    public enum GridlineRelationshipType : int
    {
        NONE = 0x0,

        /// <summary>
        /// Gridlines are linked and will move together - this does not necessarily mean that 
        /// the distance between them is fixed - merely that a change in the source gridline 
        /// will update the linked gridline. This relationship is typically one-way. Locked 
        /// gridlines are also linked gridlines.
        /// </summary>
        Linked = 0x1,

        /// <summary>
        /// The distance between the two gridlines is locked. The gridlines will move 
        /// together, and changes that would change the distance between the two 
        /// gridlines will be blocked!
        /// </summary>
        Locked = 0x3
    }


    public struct RelatedGridline
    {
        public RelatedGridline(Gridline gridline, GridlineRelationshipType relationshipType) 
            : this()
        {
            this.Gridline = gridline;
            this.RelationshipType = relationshipType;
        }

        public Gridline Gridline { get; private set; }
        public GridlineRelationshipType RelationshipType { get; private set; }

    }

    /// <summary>
    /// A collection of gridlines that are related (either as linked or locked) to 
    /// a source gridline.
    /// </summary>
    public sealed class RelatedGridlineCollection : IList<RelatedGridline>
    {
        private LinkedGridlineCollection _linkedGridlines;
        private LinkedGridlineCollection _lockedGridlines;

        public RelatedGridlineCollection(Gridline sourceGridline)
        {
            this.SourceGridline = sourceGridline;
            //this.GridAxis = sourceGridline.GridAxis;

            // Initialise collections
            this.Clear();
        }

        public Gridline SourceGridline { get; private set; }

        //public GridAxis GridAxis { get; private set; }

        /// <summary>
        /// Returns all related gridlines matching a particular relationship type. This 
        /// is based from cached collections and is an inexpensive operation.
        /// </summary>
        /// <param name="relationshipType"></param>
        /// <returns></returns>
        public LinkedGridlineCollection GetGridlines(GridlineRelationshipType relationshipType)
        {
            switch (relationshipType)
            {
                case GridlineRelationshipType.Linked:
                    return _linkedGridlines;

                case GridlineRelationshipType.Locked:
                    return _lockedGridlines;

                default:
                    throw new ArgumentOutOfRangeException("relationshipType");
            }
        }

        /// <summary>
        /// Adds a related gridline, with the specified relationship types
        /// </summary>
        /// <param name="gridline"></param>
        /// <param name="relationshipTypes"></param>
        public void Add(Gridline gridline, GridlineRelationshipType relationshipTypes)
        {
            if (relationshipTypes.HasFlag(GridlineRelationshipType.Linked) && !_linkedGridlines.Contains(gridline))
                _linkedGridlines.Add(gridline);

            if (relationshipTypes.HasFlag(GridlineRelationshipType.Locked) && !_lockedGridlines.Contains(gridline))
                _lockedGridlines.Add(gridline);
        }

        public void Remove(Gridline gridline)
        {
            _linkedGridlines.Remove(gridline);
            _lockedGridlines.Remove(gridline);
        }


        /// <summary>
        /// Returns TRUE if the specified gridline is related (in any way) 
        /// to the source gridline
        /// </summary>
        /// <param name="gridline"></param>
        /// <returns></returns>
        public bool Contains(Gridline gridline)
        {
            return _linkedGridlines.Contains(gridline);
        }


        public GridlineRelationshipType GetRelationshipType(Gridline gridline)
        {
            return this.Contains(gridline) ? 
                GetRelationshipTypeForLinkedGridline(gridline) : 
                GridlineRelationshipType.NONE;
        }


        /// <summary>
        /// Establishes the relationship type for a gridline that is already known to 
        /// be a related gridline (so checks that the gridline exists in the Linked 
        /// collection are bypassed)
        /// </summary>
        /// <param name="gridline"></param>
        /// <returns></returns>
        private GridlineRelationshipType GetRelationshipTypeForLinkedGridline(Gridline gridline)
        {
            var result = GridlineRelationshipType.Linked;

            if (_lockedGridlines.Contains(gridline))
                result |= GridlineRelationshipType.Locked;

            return result;
        }


        #region Implementation of IEnumerable

        public IEnumerator<RelatedGridline> GetEnumerator()
        {
            foreach (var gridline in _linkedGridlines)
            {
                yield return new RelatedGridline(gridline, GetRelationshipTypeForLinkedGridline(gridline));
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        #endregion

        #region Implementation of ICollection<RelatedGridline>

        public void Add(RelatedGridline item)
        {
            this.Add(item.Gridline, item.RelationshipType);
        }

        public void Clear()
        {
            this._linkedGridlines = new LinkedGridlineCollection();
            this._lockedGridlines = new LinkedGridlineCollection();
        }

        public bool Contains(RelatedGridline item)
        {
            if (item.Gridline == null || item.RelationshipType == GridlineRelationshipType.NONE) return false;

            switch (item.RelationshipType)
            {
                case GridlineRelationshipType.Locked:
                    return _lockedGridlines.Contains(item.Gridline);
                case GridlineRelationshipType.Linked:
                    return _linkedGridlines.Contains(item.Gridline);
                default:
                    throw new ArgumentOutOfRangeException("item", "Unrecognised relationship type");
            }

        }

        public void CopyTo(RelatedGridline[] array, int arrayIndex)
        {
            throw new NotImplementedException();
        }

        public bool Remove(RelatedGridline item)
        {
            if (this.Contains(item))
            {
                this.Remove(item.Gridline);
                return true;
            }

            return false;
        }

        public int Count
        {
            get { return _linkedGridlines.Count; }
        }

        public bool IsReadOnly
        {
            get { return false;  }
        }

        #endregion

        #region Implementation of IList<RelatedGridline>

        public int IndexOf(RelatedGridline item)
        {
            return _linkedGridlines.IndexOf(item.Gridline);
        }

        public void Insert(int index, RelatedGridline item)
        {
            throw new NotSupportedException();
        }

        public void RemoveAt(int index)
        {
            var gridline = _linkedGridlines[index];
            this.Remove(gridline);
        }

        public RelatedGridline this[int index]
        {
            get 
            { 
                var gridline = _linkedGridlines[index];

                return new RelatedGridline(gridline, GetRelationshipTypeForLinkedGridline(gridline));
            }
            set { throw new NotImplementedException(); }
        }

        #endregion
    }


    public sealed class LinkedGridlineCollection : KeyedCollection<Guid, Gridline>
    {
        protected override Guid GetKeyForItem(Gridline item)
        {
            if (item == null) throw new ArgumentNullException("item", "LinkedGridlineCollection items must not be null");

            return item.Id;
        }
    }


    #endregion // Supporting Types and Interfaces






    public abstract class Gridline : DimensionedComponent, IAnchor
    {
        #region Field Declarations

        /// <summary>
        /// Added as a safeguard to throw exception when we try to remove a 
        /// gridline that's not registered with the Grid. If this would have 
        /// be left unintialised, it would return 0 when requested. Wrong
        /// gridline could be removed from collection due to this!
        /// I found it VERY easy to MISS/NOT regist a newly created gridline.
        /// </summary>
        private int _index = -1; 

        /// <summary>
        /// This indicates the axis the gridline is ALONG on, not ALIGNED with.
        /// ie, a gridline with _axis == X is placed along the shed's X axis and 
        /// can be visualised as a line running from front to back (i.e. parallel 
        /// to the Z axis). 
        /// </summary>
        private ModelAxis _axis;

        private ModelAxisDirection _primaryWallDirection;

        private GridlinePositionMode _positionMode;
        private Gridline _relativeSource;
        private bool _isLocked;

        // Cached Data
        private RelatedGridlineCollection _relatedGridlines;
        private RelatedGridlineCollection _relatedGridlinesDirect;
        private bool _isLockedIsCurrent;

        //private bool _lockedForImplicitLock;
        //private List<Gridline> _linkedGridlinesForImplicitLock = new List<Gridline>();

        #endregion // Field Declarations



        #region Constructors

        protected Gridline(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
            // Class-specific initialisation
            PrimaryWallDirectionModifiable = true;
        }

        
        /// <summary>
        /// Constructs a new, unsaved, Gridline with the specified properties
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="className"></param>
        /// <param name="axis"></param>
        /// <param name="positionMode"></param>
        /// <param name="relativeSource"></param>
        protected Gridline(CMFEnvironment environment, CMFName className, ModelAxis axis, GridlinePositionMode positionMode, Gridline relativeSource)
            : this(environment, className.DomainEID, className.Name, null)
        {
            // STEP 1: Check input
                if (positionMode == GridlinePositionMode.Relative && relativeSource == null)
                    throw new ArgumentException("Relative Positioned Gridlines require a RelativeSource reference", "relativeSource");

                if (positionMode != GridlinePositionMode.Relative && relativeSource != null)
                    throw new ArgumentException("Cannot set a RelativeSource for a Gridline that does not use Relative positioning", "relativeSource");

            // STEP 2: Initialise CMF to allow for CMF property sets
                this.InitialState = ObjectInitState.New;

            // STEP 3: Init basic properties
                this.Axis = axis;
                this.PositionMode = positionMode;

            // STEP 4: Set RelativeSource reference using CMF to ensure reference tracking is updated
                if (relativeSource != null)
                {
                    // Ensure that reference tracking is updated by performing property set via CMF
                    SetSimplePropertyValue(EntityType.PROPNAME_RelativeSource, relativeSource, (PropertySetArgs.BypassValidation | PropertySetArgs.SystemSpecifiedValue));
                }
        }

        #endregion // Constructors



        #region Bounding Gridline Properties

        public override bool DoGetHasBoundingXGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }

        public override bool DoGetHasBoundingZGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }

        public override bool DoGetHasBoundingYGridlines(ComponentBoundsType boundsType)
        {
            return false;
        }

        #endregion


        #region Bounding Coordinate Implementation

        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            switch (direction)
            {
                case ModelAxisDirection.Front:
                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                case ModelAxisDirection.Bottom:
                case ModelAxisDirection.Top:
                    return (this.Axis == direction.GetAxis())
                               ? this.Coordinate
                               : (direction.GetAxisIncrement() == ModelAxisIncrement.Up)
                                     ? double.MaxValue
                                     : double.MinValue;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        #endregion // Bounding Coordinate Implementation


        #region CMF Properties

        public int Index
        {
            get { return _index; }
            set { _index = value; }
        }

        public ModelAxis Axis
        {
            get { return _axis; }
            set { _axis = value; }
        }


        /// <summary>
        /// Gets or sets the position mode of the gridline - either: Fixed, Absolute or 
        /// Relative. Fixed gridlines cannot be moved, Absolute gridlines are positioned 
        /// at a specified coordinate, while Relative gridlines are positioned at a 
        /// specified offset from another gridline.
        /// </summary>
        public GridlinePositionMode PositionMode
        {
            get { return _positionMode; }
            set { _positionMode = value; }
        }


        /// <summary>
        /// Specifies the reference "source" gridline for a Relative positioned gridline. This 
        /// gridline's position (if PositionMode = Relative) will be the specified 
        /// RelativeSource gridline's coordinate, plus an offset (calculated automatically 
        /// on update of coordinate) 
        /// </summary>
        public virtual Gridline RelativeSource
        {
            get { return _relativeSource; }
            set
            {
                _relativeSource = value;
            }
        }

        /// <summary>
        /// Only used by gridlines on Z axis to determine wall layouts
        /// </summary>
        public ModelAxisDirection PrimaryWallDirection
        {
            get { return _primaryWallDirection; }
            set
            {
                if (PrimaryWallDirectionModifiable && _primaryWallDirection != value)
                    _primaryWallDirection = value;
            }
        }


        public bool PrimaryWallDirectionModifiable
        {
            get;
            set;
        }

        public ModelAxisDirection PrimaryWallDirectionEffective
        {
            get
            {
                if (this.PrimaryWallDirection == ModelAxisDirection.NONE)
                    return (this.Axis == ModelAxis.Z) ? ModelAxisDirection.Rear : ModelAxisDirection.NONE;

                return this.PrimaryWallDirection;
            }
        }

        /// <summary>
        /// Gets or sets the absolute coordinate of the gridline. If 
        /// this gridline uses a Relative position mode then changing 
        /// this property will update the Offset from the 
        /// RelativeSource gridline.
        /// </summary>
        public double Coordinate
        {
            get { return DoGetCoordinate(); }
            set { DoSetCoordinate(value, PropertySetArgs.UserSpecifiedValue); }
        }


        /// <summary>
        /// Gets the parent grid axis
        /// </summary>
        public GridAxis GridAxis
        {
            get { return Parent as GridAxis; }
        }


        /// <summary>
        /// Gets or sets a value that specifies whether this gridline can be moved. Fixed 
        /// gridlines are implicitly locked.
        /// </summary>
        public bool IsLocked
        {
            get 
            {
                if (this.PositionMode == GridlinePositionMode.Fixed) 
                    return true;

                if (!this._isLockedIsCurrent)
                    this.GridAxis.RefreshGridlines();

                return _isLocked; 
            }

            set
            {
                _isLocked = value;
                this._isLockedIsCurrent = true;
            }
        }

        /// <summary>
        /// Collection of gridlines that are related directly to this gridline via locked 
        /// dimensions and/or relative source references (i.e. where 
        /// this gridline is the relative source of the related gridline)
        /// </summary>
        public RelatedGridlineCollection RelatedGridlinesDirect
        {
            get
            {
                if (_relatedGridlinesDirect == null)
                    GridAxis.RefreshGridlines();

                return _relatedGridlinesDirect;

            }
        }

        /// <summary>
        /// Collection of gridlines that are related directly, or indirectly to this 
        /// gridline via locked dimensions or relative source references (i.e. where 
        /// this gridline is the relative source of the related gridline). This collection 
        /// contains all of the gridlines in the RelatedGridlinesDirect collection, plus 
        /// a fully recursive collection of all gridlines related to those.
        /// </summary>
        public RelatedGridlineCollection RelatedGridlines
        {
            get 
            {
                if (_relatedGridlines == null)
                {
                    if (this.GridAxis != null)
                        GridAxis.RefreshGridlines();
                    else
                    {
                        // If outside code happens to try to examine this collection 
                        // for a gridline that is not yet properly joined to the 
                        // building then we need to initialise an empty collection
                        _relatedGridlines = new RelatedGridlineCollection(this);
                    }
                        
                }
                    

                return _relatedGridlines; 
            }
        }


        public void InvalidateCachedData()
        {
            this._isLockedIsCurrent = false;
 
            _relatedGridlines = null;
            _relatedGridlinesDirect = null;
        }

        public void ClearLinkedGridlines()
        {
            _relatedGridlines = new RelatedGridlineCollection(this);
            _relatedGridlinesDirect = new RelatedGridlineCollection(this);
        }

        public void SetLocked(bool locked)
        {
            _isLocked = locked;
        }
        

        #endregion


        /// <summary>
        /// Implementation-specific code for setting coordinate value. This might set a property (as in a 
        /// simple gridline), or may apply the coordinate value to some other objects (as in a bound gridline)
        /// </summary>
        /// <param name="coord"></param>
        /// <param name="propertySetArgs"></param>
        /// <returns></returns>
        protected abstract PropertySetResult DoSetCoordinate(double coord, PropertySetArgs propertySetArgs);

        
        /// <summary>
        /// Returns the absolute coordinate of the gridline, calculated from whatever source data is 
        /// applicable for the implementation
        /// </summary>
        /// <returns></returns>
        protected abstract double DoGetCoordinate();


        protected struct GridlineTargetPosition
        {
            public GridlineTargetPosition(Gridline gridline, double targetCoordinate) 
                : this()
            {
                this.Gridline = gridline;
                this.TargetCoordinate = targetCoordinate;
            }

            public Gridline Gridline { get; private set; }
            public double TargetCoordinate { get; private set; }

        }

        //YingZ: the diff param is passed in so that, even if the gridline itself doesnt need to move, if there is a difference, the
        //linked gridlines will still be updated. See Redmine issue 208 for possible scenarios.
        public PropertySetResult SetCoordinate(double coord, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Get movement amount and abort if the gridline will not be moved
                double prevCoordinate = this.Coordinate;
                double coordinateChange = coord - prevCoordinate;
                if (Math.Abs(coordinateChange) < ModelPoint.Precision)
                {
                    return new PropertySetResult(
                        OperationResult.Success | OperationResult.Cancelled,
                        new SimplePropertyValue(this, this.Class.GetProperty(EntityType.PROPNAME_Coordinate), prevCoordinate)
                    );                    
                }
            
            // STEP 2: Apply the new coordinate to this gridline
                PropertySetResult result = DoSetCoordinate(coord, propertySetArgs);

            // STEP 3: Propagate changes to linked gridlines and raise PropertyChange event
                if (!this.IsReading)
                {
                    OnCoordinateChange(prevCoordinate, coord, propertySetArgs, result, true);    
                }

            // RETURN: Result of coordinate set operation
            return result;
        }

        protected virtual List<GridlineTargetPosition> GetLinkedGridlineTargetCoordinates(double coordinateChange)
        {
            var result = new List<GridlineTargetPosition>();

            foreach (Gridline linked in this.RelatedGridlines.GetGridlines(GridlineRelationshipType.Linked))
            {
                result.Add(new GridlineTargetPosition(linked, linked.Coordinate + coordinateChange));
            }

            return result;
        }


        protected virtual void OnCoordinateChange(double previousCoordinate, double currentCoordinate, PropertySetArgs propertySetArgs, PropertySetResult result, bool raiseEvents = true)
        {
            // STEP 1: Initialise working variables
                double coordinateChange = currentCoordinate - previousCoordinate;

            // STEP 2: Update linked gridlines
                if (RelatedGridlines.Count > 0)
                {
                    // 2a) Calculate new coordinates for linked gridlines
                    var linkedGridlinesIntendedNewCoords = this.GetLinkedGridlineTargetCoordinates(coordinateChange);

                    // 2b) Apply new coordinates to linked  gridlines
                    var linkedResult = SetLinkedGridlineCoordinates(linkedGridlinesIntendedNewCoords, propertySetArgs);
                    if (result != null)
                        result.Merge(linkedResult);
                }

            // STEP 3: Raise change event if requested
                if (raiseEvents)
                {
                    var property = this.Class.GetProperty(Gridline.EntityType.PROPNAME_Coordinate);

                    // 3a) Raise change for THIS gridline
                        this.OnEntityPropertyChanged(
                            new SimplePropertyChangedArgs(
                                this,
                                property,
                                new SimplePropertyValue(this, property, previousCoordinate), 
                                new SimplePropertyValue(this, property, currentCoordinate),
                                EntityPropertyChangeType.ItemValueChanged,
                                propertySetArgs
                            )
                        );


                    // 3b) Raise change for any linked Relative positioned gridlines
                        foreach (Gridline linkedGridline in this.RelatedGridlines.GetGridlines(GridlineRelationshipType.Linked))
                        {
                            // Skip linked/locked gridlines that do not derive their position from this 
                            // gridline via a RelativeSource reference
                            if ((linkedGridline.PositionMode != GridlinePositionMode.Relative) || (linkedGridline.RelativeSource != this))
                                continue;

                            // Raise property change from relative-positioned gridlines
                            var linkedGridlineCoordinate = linkedGridline.Coordinate;
                            linkedGridline.OnEntityPropertyChanged(
                                new SimplePropertyChangedArgs(
                                    linkedGridline,
                                    property,
                                    new SimplePropertyValue(linkedGridline, property, linkedGridlineCoordinate - coordinateChange),
                                    new SimplePropertyValue(linkedGridline, property, linkedGridlineCoordinate),
                                    EntityPropertyChangeType.ItemValueChanged,
                                    propertySetArgs
                                )
                            );
                        }

                    // 3c) Raise AnchorChanged event
                        this.OnAnchorPositionChanged(new AnchorPositionChangedEventArgs(this.Axis));
                }
        }



        protected PropertySetResult SetLinkedGridlineCoordinates(List<GridlineTargetPosition> linkedGridlineTargetCoordinates, PropertySetArgs propertySetArgs)
        {
            // STEP 1: Initialise result
                var result = new PropertySetResult(OperationResult.Success, null);

            // STEP 2: Update each linked gridline's coordinate to the value specified 
            //         in the intendedCoords list
                foreach (var linkedGridlinePosition in linkedGridlineTargetCoordinates)
                {
                    Gridline gridline = linkedGridlinePosition.Gridline;

                    // Skip gridlines that cannot be moved
                    if (gridline.IsLocked) continue;

                    // Relative positioned gridlines will move automatically with this 
                    // gridline, there is no need to apply any new value to them
                    if ((gridline.PositionMode == GridlinePositionMode.Relative) && (gridline.RelativeSource == this))
                        continue;

                    // Skip gridlines that are already at the target position
                    if (gridline.Coordinate.IsEQ(linkedGridlinePosition.TargetCoordinate, ModelPoint.EqualityTolerance))
                        continue;

                    // Apply new coordinate to linked gridline
                    result.Merge(gridline.DoSetCoordinate(linkedGridlinePosition.TargetCoordinate, propertySetArgs));
                    if (!result.IsSuccess())
                        throw new Exception("UpdatedLinkedGridlineCoordinate failed");
                }

            // RETURN: A PropertySetResult indicating success, or failure - containing any messages 
            //         raised by the various gridlines' SetCoordinate() method.
            return result;
        }




        #region Dimensioning Methods

        public override string[] GetAvailableDimensionNames()
        {
            return new string[] { "WallGrappleX", "WallGrappleZ" };
        }

        public override bool IsGridlineGrappleLocked(string name)
        {
            return false;
        }

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            switch (name.ToLower())
            {
                case "wallgrapplez":
                {
                    if (Axis != ModelAxis.Z)
                        throw new ArgumentOutOfRangeException(name, "Can only request WallGrappleZ from gridlines on Z Axis");

                    return WallCornerRelocateSequenceCommand.GetWallCornerGrapple(this, "WallGrappleZ", DimensionSizingMode.FullyFlexible);
                }

                case "wallgrapplex":
                {
                    if (Axis != ModelAxis.X)
                        throw new ArgumentOutOfRangeException(name, "Can only request WallGrappleX from gridlines on X Axis");

                    return WallCornerRelocateSequenceCommand.GetWallCornerGrapple(this, "WallGrappleX", DimensionSizingMode.GridlineStopsOnly);
                }
                
                default:
                    throw new ArgumentException(String.Format("No such dimension name '{0}'", name), "name");
            }
        }

        public override PropertySetResult SetGrappleEnd(string name, DimensionEnd end, Gridline newGridline, double newCoord, Resolv.CMF.PropertySetArgs propertySetArgs)
        {
            PropertySetResult propSetResult = new PropertySetResult(OperationResult.Success, null);
            switch (name.ToLower())
            {
                case "wallgrapplez":
                case "wallgrapplex":
                    if (newGridline != this)
                    {
                        PropertySetArgs propSetArgs = PropertySetArgs.SystemSpecifiedValue;
                        var command = new WallCornerRelocateSequenceCommand("Relocating WallCorners",
                                                                            "Relocating WallCorners",
                                                                            Building,
                                                                            this.Name,
                                                                            newGridline == null
                                                                                ? null
                                                                                : newGridline.Name,
                                                                            newCoord,
                                                                            propSetArgs);

                        //command.Environment = this.Environment;
                        command.ExecuteInBatch = true;
                        command.Execute();
                    }   
                    break;

                default:
                    throw new ArgumentException(String.Format("No such dimension name '{0}'", name), "name");
            }

            return propSetResult;
        }

        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            dimensioner.DimensionGridline(this, e);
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

                case "Axis":
                    value = this.Axis;
                    return true;

                case "PositionMode":
                    value = this.PositionMode;
                    return true;

                case "Coordinate":
                    value = this.Coordinate;
                    return true;

                case "RelativeSource":
                    value = this.RelativeSource;
                    return true;

                case "PrimaryWallDirection":
                    value = this.PrimaryWallDirection;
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

                case "Axis":
                    this.Axis = (ModelAxis)value;
                    return true;

                case "PositionMode":
                    this.PositionMode = (GridlinePositionMode)value;
                    return true;

                case "Coordinate":
                    if (!this.IsReading)
                        throw new InvalidOperationException("Read Only");

                    this.SetCoordinate(
                        Converters.ToDouble(value),
                        (PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.BypassValidation)
                    );
                    return true;

                case "RelativeSource":
                    this.RelativeSource = (Gridline)value;
                    return true;

                case "PrimaryWallDirection":
                    this.PrimaryWallDirection = (ModelAxisDirection)value;
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("87FFD7AE-8614-41E3-8233-A8138DBF681F");
            public static readonly Guid CMF_SCHEMAID = new Guid("5C0F804E-33F7-47A5-94E1-448976F9DEBC");

            public const string CMF_CLASSNAME = "Gridline";

            public const string PROPNAME_Index = "Gridline.Index";
            public const string PROPNAME_Axis = "Gridline.Axis";
            public const string PROPNAME_PositionMode = "Gridline.PositionMode";
            public const string PROPNAME_Coordinate = "Gridline.Coordinate";
            public const string PROPNAME_RelativeSource = "Gridline.RelativeSource";
            public const string PROPNAME_PrimaryWallDirection = "Gridline.PrimaryWallDirection";

            public static readonly Guid PROPID_Index = new Guid("6EF7D909-95DA-4236-BA2A-1BE4C2F02DD4");
            public static readonly Guid PROPID_Axis = new Guid("CFAB3A1D-37D7-4002-8C1C-80D2DB7FDF57");
            public static readonly Guid PROPID_PositionMode = new Guid("98CD7A59-6F9E-4A7B-BDD3-3B73D71A7612");
            public static readonly Guid PROPID_Coordinate = new Guid("AD78BD92-6A3C-4B17-807B-BB279594D28F");
            public static readonly Guid PROPID_RelativeSource = new Guid("4129B487-A5DB-4B86-81F1-DEF9B4BA7E30");
            public static readonly Guid PROPID_PrimaryWallDirection = new Guid("6E5F47E6-E6EC-4F52-BBA5-DDC945A373FD");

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


        public override string ToString()
        {
            return String.Concat(
                new String[] {
                    "{",
                    this.GetType().Name,
                    ": Axis=",
                    this.Axis.ToString(),
                    ", Index=",
                    this.Index.ToString(),
                    "}"
                }
            );
        }

        #region Implementation of IAnchor

        /// <summary>
        /// Returns the coordinate (X, Y, or Z) of the anchor point in the given 
        /// direction. If an Anchor component can be thought of as a 3D box, then 
        /// this method returns (for example) the X coordinate value of the right 
        /// face when invoked with ModelAxisDirection.Right as an argument.
        /// </summary>
        /// <param name="edge">The face direction for which to return the coordinate. 
        /// The coordinate returned will be a point along the Axis of whichever 
        /// direction is requested (i.e. Right/Left will return an X axis coordinate, 
        /// Top/Bottom will return a Y axis coordinate and Front/Rear will return a 
        /// Z axis coordinate)</param>
        /// <returns></returns>
        public double GetAnchorCoordinate(ModelAxisDirection edge)
        {
            if (edge.GetAxis() == this.Axis)
                return this.Coordinate;

            return double.NaN;
        }

        public Gridline GetAnchorGridline(ModelAxisDirection edge)
        {
            if (edge.GetAxis() == this.Axis)
                return this;

            return null;
        }

        public event AnchorPositionChangedEventHandler AnchorPositionChanged;

        protected virtual void OnAnchorPositionChanged(AnchorPositionChangedEventArgs e)
        {
            AnchorPositionChangedEventHandler handler = AnchorPositionChanged;
            if (handler != null) 
                handler(this, e);
        }

        #endregion
    }
}
