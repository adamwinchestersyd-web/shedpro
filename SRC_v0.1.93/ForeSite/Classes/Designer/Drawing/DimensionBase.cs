using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Input;

using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Tools;
using ForeSite.UI;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using ForeSite.Presentation.Controls.AssistantOptions;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;

namespace ForeSite.Designer.Drawing
{
    [Flags]
    public enum DimensionRegion : int
    {
        NONE = 0,
        DimensionBody = 1,
        DimensionText = 2,
        DimensionLockIcon = 4,              //TODO: Might be only used by GridDimension
        DimensionDragHandleEnd1 = 8,        //TODO: Currently only used by Grapples
        DimensionDragHandleEnd2 = 16,       //TODO: Currently only used by Grapples
        DEFAULT = DimensionBody | DimensionText,
        ALL = DimensionBody | DimensionText | DimensionLockIcon | DimensionDragHandleEnd1 | DimensionDragHandleEnd2
    }

    [Flags]
    public enum DimensionSizingMode : int
    {
        NONE = 0,
        FullyFlexible = 1,
        GridlineStopsOnly = 2,
        Draggable = 4               //TODO: Only used by Grapple
    }

    public enum DimensionEndType : int
    {
        Fixed,
        Movable
    }

    //LengthOnly is a positive value only dimension, any negative setting value resulting from
    //user dragging or editing will be converted to absolute value. LengthAndDirection allows
    //negative values.
    public enum DimensionLengthMode : int
    {
        LengthOnly = 0,
        LengthAndDirection = 1
    }

    public enum DimensionEnd : int
    {
        NONE = 0,
        End1 = 1,
        End2 = 2
    }

    public enum DimensionIconTextPlacement
    {
        Centered,
        Previous,
        Next,
        Stacked
    }

    public abstract class DimensionBase : DrawingElement, IInterativeElement, IComparable<DimensionBase>
    {
        #region Constants

        protected const double LOCK_ICON_WIDTH = 14;      //TODO: Decide if grapple is lockable and move this to GridDimension only
        protected const double LOCK_ICON_HEIGHT = 14;
        //private const double LOCK_ICON_PADDED_WIDTH = LOCK_ICON_WIDTH + DIM_TEXT_PADDING_SMALL * 2;

        //protected const int DIM_END_BTM_OFFSET = 2;
        //protected const int DIM_TEXT_PADDING_SMALL = 2;
        //private const int DIM_TEXT_PADDING_LARGE = 5;
        //private const int DIM_TEXT_HEIGHT_OFFSET = 3;
        //protected const int DIM_TEXT_FONT_SIZE = 12;

        #endregion // Constants


        #region Field Declarations

        // Dimension Id/Object Graph Properties

            /// <summary>
            /// Identifier for this dimension, specified by the Component or Gridlines that 
            /// instantiated it. Identifier is only used by the Component when 
            /// being notified of a change to this dimension.
            /// </summary>
            protected string _name;

            /// <summary>
            /// Unique (within the building design) ID for the dimension.
            /// Generated from Name of component or gridlines. Component names must 
            /// be predictable, non-changing names (e.g. Frame0, Frame1, AwningRearFr0-Fr3). 
            ///
            /// Actually, come to think of it, sequential names may be ok if undone 
            /// deletions are put back with the same names.
            /// </summary>
            protected string _id;

            /// <summary>
            /// A reference to the "parent" tier that this dimension is placed on
            /// </summary>
            protected DimensionTier _tier;

            /// <summary>
            /// A reference to the component that "owns" this dimension (and is responsible for getting / 
            /// setting its length)
            /// </summary>
            protected IDimensionSource _source;


        // Dimension Properties
            protected ModelAxis _axis;


        // Dimension Behaviour Properties
            protected double _lengthMinimum = 0;
            protected double _lengthMaximum = int.MaxValue;

            protected double _lengthMinimumSafe = 0;
            protected double _lengthMaximumSafe = int.MaxValue;

            protected DimensionSizingMode _sizingMode;
            protected DimensionLengthMode _lengthMode = DimensionLengthMode.LengthOnly;

            protected double _end1Offset;
            protected double _end2Offset;

            protected DimensionRegion _interactiveRegions = DimensionRegion.DEFAULT;
            protected DimensionRegion _drawingRegions = DimensionRegion.DEFAULT;

            // These are managed by the parent tier
            protected DimensionBase _previousNeighbor;
            protected DimensionBase _nextNeighbor;

            


        // Points that define the dimension
            //
            //                      _end1InnerPoint       _end2InnerPoint
            //                            |                    |
            //  _end1HeadPoint -> +       |                    |       + <- _end2HeadPoint
            //                    |       v                    v       |
            //      _end1Point -> +-------+ |[Icon] Text Here| +-------+ <- _end2Point
            //                    |                                    |
            //  _end1FootPoint -> +         |------- --------|         + <- _end2FootPoint 
            //                                      V
            //                          Label (Icon and Text together)

            protected bool _layoutDataIsCurrent;

            private double _thickness;
            private DimensionIconTextPlacement _iconTextPlacement;

            protected bool _positionDataIsCurrent;

            protected Point _end1Point;
            protected Point _end2Point;

            protected Point _end1HeadPoint; //Consider better names!
            protected Point _end1FootPoint;
            protected Point _end2HeadPoint;
            protected Point _end2FootPoint;

            protected Point _end1InnerPoint;
            protected Point _end2InnerPoint;

            protected Point _textOrigin;
            protected Point _iconOrigin;
            protected Point _labelOrigin;

            protected Rect _textBounds;
            protected Rect _iconBounds;
            protected Rect _labelBounds;



        // Other rendering related bounds and points
            private DrawingControllerViewInfo _drawingControllerViewInfo;

            protected double _gap;
            protected double _labelWidth;
            protected double _labelHeight;

            protected RotateTransform _textTransform;
            protected RotateTransform _iconTransform;

            protected FormattedText _text;
            protected Pen _pnStroke;
            protected Pen _pnDisabled;

            private double? _fontSize;
            private string _fontFamily;

            protected double _opacity = 1;


        // Dimension State
            private DrawingElementState _renderState;
            protected DimensionRegion _mouseDownTargetRegion;
            protected DimensionDrawingControl _textEntryControl;

            // TODO: Remove this dirty hack! 
            //       It is here only to allow assistant content to be 
            //       reverted to default content for the current tool. This is bad code however 
            //       as there is no guarantee that the active tool has not changed since it 
            //       was stored.
            protected Tool _activeTool;
        
            // Cache fields for Drawing Axis mapping
            private DrawingAxis _drawingAxis;
            private double _drawingAxisRelationship;

        // TODO: Consider whether to watch for changes in DrawingViewDirection from drawing controller 
            // (probably not necessary) since such a change would purge all dimensions anyway

        #endregion



        #region Constructors

        protected DimensionBase(ModelAxis axis, string name)
        {
            this._axis = axis;
            this.Name = name;
        }
        
        #endregion



        #region DrawingElement Implementation

        protected override void OnLinkedComponentChange(Component previousLinkedComponent, Component linkedComponent)
        {
            // STEP 1: Propagate change to Source property if value is of the correct type and 
            //         a Source property has not already been set. This will mean that by default, 
            //         the Source will be set to the LinkedComponent when the Dimension is first 
            //         initialised. Future changes to the LinkedComponent property will not 
            //         affect the source.
                var dimensionSource = linkedComponent as IDimensionSource;
                if ((this.Source == null) && (dimensionSource != null))
                {
                    this.Source = dimensionSource;
                }

            // STEP 2: Call on base functionality
                base.OnLinkedComponentChange(previousLinkedComponent, linkedComponent);

            // STEP 3: Refresh Id property
                this.RefreshId();
        }

        #endregion // DrawingElement Implementation




        #region Properties and helpers

        /// <summary>
        /// <para>A reference to the dimension "source" object (usually a DimensionedComponent), 
        /// which will provide the length value for this dimension and receive any length 
        /// changes.</para>
        /// <para>This property will be initialised from the LinkedComponent property wherever 
        /// possible (on initial set). Once a Source has been established, further changes to the 
        /// LinkedComponent property will not propagate to this property (and this Source 
        /// property and the LinkedComponent property will be separate)</para>
        /// </summary>
        public IDimensionSource Source
        {
            get { return this._source; }
            set
            {
                if (this._source == value)
                    return;

                this._source = value;

                this.RefreshId();
            }
        }

        /// <summary>
        /// Gets or sets the dimension Source as a Component.
        /// <returns>The object referenced by the Source property as a component. If the 
        /// source is not a component then NULL will be returned.</returns>
        /// <exception cref="ArgumentException">If an attempt is made to set this 
        /// property to a Component that does not implement IDimensionSource then an 
        /// ArgumentException will be raised</exception>
        /// </summary>
        public Component SourceComponent
        {
            get { return this._source as Component; }
            set
            {
                var source = value as IDimensionSource;
                if ((value != null) && (source == null))
                    throw new ArgumentException("Source Component must implement the IDimensionSource interface!");

                this.Source = source;
            }
        }

        /// <summary>
        /// Gets or sets the dimension's Name. The Name identifies the dimension relative 
        /// to it's "Source". The Name forms part of the dimension's Id (along with the Id 
        /// of the Source object).
        /// </summary>
        public string Name
        {
            get { return _name; }
            set
            {
                if (_name == value) return;

                _name = value;
                RefreshId();
            }
        }

        /// <summary>
        /// Gets the dimension's Id. The Id uniquely identifies the dimension (but not the 
        /// dimension instance) within the entire building model.
        /// </summary>
        public string Id
        {
            get { return _id; }
        }

        /// <summary>
        /// Returns the axis that the dimension runs along. E.G: For a dimension 
        /// between two X coordinates, this would be the X axis.
        /// </summary>
        public ModelAxis Axis
        {
            get { return _axis; }
        }

        /// <summary>
        /// Returns the length to display on the drawing. This is the distance between 
        /// the two dimension points (along the specified axis), plus or minus any 
        /// applied offsets for the ends.
        /// </summary>
        public int DisplayLength
        {
            get 
            {
                int displayLength = 0;
                displayLength = (int)(Math.Round(GetLengthSigned() + (End2Offset - End1Offset)));

                return (_lengthMode == DimensionLengthMode.LengthOnly) ?
                    Math.Abs(displayLength) :
                    displayLength;
            }
        }

        /// <summary>
        /// Returns the length to display on the drawing, appropriately formatted as text
        /// </summary>
        public virtual string DisplayLengthText
        {
            get { return Math.Abs(this.DisplayLength).ToString(CultureInfo.CurrentUICulture); }
        }

        /// <summary>
        /// Returns the raw length of the dimension (distance along the "Direction" 
        /// axis between the two end points)
        /// </summary>
        public double Length
        {
            get { return GetLength(); }
        }


        /// <summary>
        /// Gets or sets the minimum allowable length
        /// </summary>
        public double LengthMinimum
        {
            get { return _lengthMinimum; }
            set 
            {
                if (_lengthMinimum == value) return;
                _lengthMinimum = value;
                LengthMinimumSafe = Math.Max(_lengthMinimumSafe, value);  //Always resync with safe length

                LengthMinimumSet = true;
            }
        }

        /// <summary>
        /// Gets or sets the maximum allowable length
        /// </summary>
        public double LengthMaximum
        {
            get { return _lengthMaximum; }
            set 
            {
                if (_lengthMaximum == value) return;

                _lengthMaximum = value;
                LengthMaximumSafe = Math.Min(_lengthMaximumSafe, value); ;  //Always resync with safe length

                LengthMaximumSet = true;
            }
        }

        /// <summary>
        /// Gets or sets the minimum "safe" length (entering a value smaller than 
        /// this will cause other parts of the building to be moved to accomodate 
        /// the change)
        /// </summary>
        public double LengthMinimumSafe
        {
            get { return _lengthMinimumSafe; }
            set 
            {
                if (_lengthMinimumSafe == value) 
                    return;

                //if (!LengthMinimumSet)
                //    Debug.Print("LengthMinimum has not been set, setting a LengthMinimumSafe may have no effect.");
                
                //if(value < LengthMinimum)
                //    throw new Exception("LengthMinimumSafe can not be smaller than LengthMinimum.");

                _lengthMinimumSafe = Math.Max(value, _lengthMinimum);
            }
        }


        /// <summary>
        /// Gets or sets the maximum "safe" length (entering a value larger than 
        /// this will cause other parts of the building to be moved to accomodate 
        /// the change)
        /// </summary>
        public double LengthMaximumSafe
        {
            get { return _lengthMaximumSafe; }
            set 
            {
                if (_lengthMaximumSafe == value) 
                    return;

                //if (!LengthMaximumSet)
                //    Debug.Print("LengthMaximum has not been set, setting a LengthMaximumSetSafe may have no effect.");
                
                //if (value > LengthMaximum)
                //    throw new Exception("LengthMaximumSafe can not be larger than LengthMaximum.");

                _lengthMaximumSafe = Math.Min(value, _lengthMaximum);
            }
        }

        /// <summary>
        /// Returns TRUE if there is a "Maximum Safe Length" set.
        /// </summary>
        public bool LengthMinimumSet
        {
            get;
            private set;
        }

        /// <summary>
        /// Returns TRUE if there is a "Minimum Safe Length" set.
        /// </summary>
        public bool LengthMaximumSet
        {
            get;
            private set;
        }


        /// <summary>
        /// Gets or sets the sizing mode. This may be: Fully Flexible (user may enter any valid 
        /// length using a textbox), GridlineStopsOnly (user may choose only from specified lengths), 
        /// Draggable (user may set the dimension by dragging a handle with the mouse), or None 
        /// (user cannot resize the dimension).
        /// </summary>
        public virtual DimensionSizingMode SizingMode
        {
            get { return _sizingMode; }
            set 
            {
                _sizingMode = value;

                switch (_sizingMode)
                {
                    case DimensionSizingMode.FullyFlexible:
                    case DimensionSizingMode.GridlineStopsOnly:
                    case DimensionSizingMode.Draggable:
                        this.DrawingRegions = DimensionRegion.ALL;
                        this.InteractiveRegions = DimensionRegion.ALL;
                        break;

                    case DimensionSizingMode.NONE:
                        this.DrawingRegions = DimensionRegion.DEFAULT;
                        this.InteractiveRegions = DimensionRegion.NONE;
                        break;

                    default:
                        throw new ArgumentException("Invalid SizingMode setting for Dimension");
                }
            }
        }


        public DrawingElementState RenderState
        {
            get { return _renderState; }
            protected set
            {
                if ((value != DrawingElementState.UNDEFINED) && (value == _renderState)) return;

                _renderState = value;

                // Invalidate Layout on new value, or on UNDEFINED value
                InvalidatePosition();
            }
        }


        /// <summary>
        /// Specifies whether the dimension is directional or not
        /// </summary>
        public DimensionLengthMode LengthMode
        {
            get { return _lengthMode; }
            set { _lengthMode = value; }
        }



        /// <summary>
        /// Reference to the Dimension Tier that this dimension is placed on
        /// </summary>
        public DimensionTier Tier
        {
            get { return _tier; }
            internal set { this._tier = value; }
        }

        /// <summary>
        /// Bitmask of enabled interactive regions. Possible values are Body, Text, 
        /// LockIcon, DragHandleEnd1, DragHandleEnd2. Default interactive regions 
        /// are Body and Text.
        /// </summary>
        public virtual DimensionRegion InteractiveRegions
        {
            get { return _interactiveRegions; }
            set
            {
                if (_interactiveRegions == value) return;

                _interactiveRegions = value;

                if (this.DrawingController != null)
                    Draw(this.DrawingController);
            }
        }

        /// <summary>
        /// Bitmask of visible regions. Possible values are Body, Text, 
        /// LockIcon, DragHandleEnd1, DragHandleEnd2. Default interactive regions 
        /// are Body and Text.
        /// </summary>
        public virtual DimensionRegion DrawingRegions
        {
            get { return _drawingRegions; }
            set
            {
                if (_drawingRegions == value) 
                    return;

                _drawingRegions = value;

                if (this.DrawingController != null)
                    Draw(this.DrawingController);
            }
        }



        public string FontFamily
        {
            get
            {
                if (_fontFamily != null)
                    return _fontFamily;

                if (this.DrawingController != null && this.DrawingController.DrawingStyles != null)
                    return this.DrawingController.DrawingStyles.DimensionFontFamily;

                return "Segoe UI, Verdana, Arial";    // Default
            }
            set
            {
                if (_fontFamily == value) 
                    return;
                
                _fontFamily = value;

                if (this.DrawingController != null)
                    Draw(this.DrawingController);
            }
        }

        public double FontSize
        {
            get
            {
                if (_fontSize != null)
                    return _fontSize.Value;

                if (this.DrawingController != null && this.DrawingController.DrawingStyles != null)
                    return this.DrawingController.DrawingStyles.DimensionFontSize;
               
                return 12.0;    // Default
            }
            set
            {
                if (_fontSize == value) 
                    return;

                _fontSize = (value > 0) 
                    ? value 
                    : (double?)null;

                if (this.DrawingController != null)
                    Draw(this.DrawingController);
            }
        }

        public double EndCapOverhang
        {
            get
            {
                if (this.DrawingController != null && this.DrawingController.DrawingStyles != null)
                    return this.DrawingController.DrawingStyles.DimensionEndCapOverhang;

                return 2.0; // Default
            }
        }

        /// <summary>
        /// Gets the padding between the dimension text and the dimension's 
        /// "span line". Also the distance between text and lock icon.
        /// </summary>
        public double TextPadding
        {
            get
            {
                if (this.DrawingController != null && this.DrawingController.DrawingStyles != null)
                    return this.DrawingController.DrawingStyles.DimensionTextPadding;

                return 2.0; // Default
            }
        }

        /// <summary>
        /// Gets the "vertical" space between stacked dimension values
        /// </summary>
        public double TextStackSpacing
        {
            get
            {
                if (this.DrawingController != null && this.DrawingController.DrawingStyles != null)
                    return this.DrawingController.DrawingStyles.DimensionTextStackSpacing;

                return 3.0; // Default
            }
        }

        public double DimensionOpacity
        {
            get { return _opacity; }
            set
            {
                if (_opacity == value) return;

                _opacity = value;

                if (DrawingController != null)
                    Draw(this.DrawingController);
            }
        }



        public double End1Offset
        {
            get { return _end1Offset; }
            set { _end1Offset = value; }
        }

        public double End2Offset
        {
            get { return _end2Offset; }
            set { _end2Offset = value; }
        }

        /// <summary>
        /// Returns the "bound" coordinate of End1. This is normally the lower 
        /// coordinate, however directional (signed) dimensions may 
        /// have their ends reversed.
        /// </summary>
        public abstract double End1Coordinate { get; }


        /// <summary>
        /// Returns the coordinate of End1 as displayed on the drawing. This is 
        /// based on the bound coordinate and the specified display offset.
        /// </summary>
        public virtual double End1DisplayCoordinate
        {
            get { return this.End1Coordinate + this.End1Offset; }
        }


        /// <summary>
        /// Returns the coordinate of End2. This is normally greater 
        /// than or equal to End1Coordinate - however, directional 
        /// (signed) dimensions may have their ends reversed.
        /// </summary>
        public abstract double End2Coordinate { get; }


        public double GetEndCoordinate(DimensionEnd end)
        {
            switch (end)
            {
                case DimensionEnd.End1:
                    return this.End1Coordinate;
                case DimensionEnd.End2:
                    return this.End2Coordinate;
                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        public double GetEndDisplayCoordinate(DimensionEnd end)
        {
            switch (end)
            {
                case DimensionEnd.End1:
                    return this.End1DisplayCoordinate;
                case DimensionEnd.End2:
                    return this.End2DisplayCoordinate;
                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }

        public double GetEndOffset(DimensionEnd end)
        {
            switch (end)
            {
                case DimensionEnd.End1:
                    return this.End1Offset;
                case DimensionEnd.End2:
                    return this.End2Offset;
                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }
        public void SetEndOffset(DimensionEnd end, double value)
        {
            switch (end)
            {
                case DimensionEnd.End1:
                    this.End1Offset = value;
                    return;

                case DimensionEnd.End2:
                    this.End2Offset = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException("end");
            }
        }


        /// <summary>
        /// Returns the coordinate of End1 as displayed on the drawing. This is 
        /// based on the bound coordinate and the specified display offset.
        /// </summary>
        public virtual double End2DisplayCoordinate
        {
            get { return this.End2Coordinate + this.End2Offset; }
        }


        /// <summary>
        /// Gets the upper end coordinate. This may be End1 or End2 
        /// depending on the orientation of the dimension (in the case 
        /// of directional dimensions)
        /// </summary>
        public double UpperCoordinate 
        {
            get { return Math.Max(this.End1Coordinate, this.End2Coordinate); }
        }

        /// <summary>
        /// Gets the lower end coordinate. This may be End1 or End2 
        /// depending on the orientation of the dimension (in the case 
        /// of directional dimensions)
        /// </summary>
        public double LowerCoordinate
        {
            get { return Math.Min(this.End1Coordinate, this.End2Coordinate); }
        }


        /// <summary>
        /// Gets the upper end coordinate (taking into account the end offsets). 
        /// This may be End1 or End2 depending on the orientation of the dimension 
        /// (in the case of directional dimensions)
        /// </summary>
        public double UpperDisplayCoordinate
        {
            get { return Math.Max(this.End1DisplayCoordinate, this.End2DisplayCoordinate); }
        }

        /// <summary>
        /// Gets the lower end coordinate (taking into account the end offsets). 
        /// This may be End1 or End2 depending on the orientation of the dimension 
        /// (in the case of directional dimensions)
        /// </summary>
        public double LowerDisplayCoordinate
        {
            get { return Math.Min(this.End1DisplayCoordinate, this.End2DisplayCoordinate); }
        }



        /// <summary>
        /// Returns TRUE if this dimension overlaps the specified dimension. Dimensions 
        /// on different axes are considered to never overlap
        /// </summary>
        /// <param name="dimension"></param>
        /// <returns></returns>
        public bool Overlaps(DimensionBase dimension)
        {
            if (dimension.Axis != this.Axis)
                return false;

            return (
                this.UpperDisplayCoordinate.IsGT(dimension.LowerDisplayCoordinate, 1.0) &&
                this.LowerDisplayCoordinate.IsLT(dimension.UpperDisplayCoordinate, 1.0)
            );
        }

        /// <summary>
        /// Get a pre-prepared list of available values. Depending on the length mode, 
        /// these may be the only valid values for the dimension, or they may merely be 
        /// "suggested" lengths.
        /// </summary>
        public abstract List<int> LengthStopsDisplayList
        {
            get;
        }

        /// <summary>
        /// Compatibility with DrawingElement. For better control, this property should be set by 
        /// specifying a value for the InteractiveRegions property. This property will return TRUE 
        /// provided at least one interactive region is active.
        /// </summary>
        public override bool IsInteractive
        {
            get { return (this.InteractiveRegions != DimensionRegion.NONE); }
            set { this.InteractiveRegions = (value) ? DimensionRegion.ALL : DimensionRegion.NONE; }
        }


        /// <summary>
        /// Returns TRUE if the dimension is dragable. This requires that the sizing mode include 
        /// the Dragable flag, that a source component is set and that the dimension is not locked.
        /// </summary>
        public bool IsDraggable
        {
            get
            {
                return (
                    ((this.SizingMode & DimensionSizingMode.Draggable) == DimensionSizingMode.Draggable) &&
                    (this.Source != null) && !this.IsDimensionLocked
                    );
            }
        }


        /// <summary>
        /// Gets or sets a value that indicates whether this dimension is locked against indirect changes 
        /// and automatic changes by the system.
        /// </summary>
        public bool IsDimensionLocked
        {
            get
            {
                if (this.Source == null)
                    throw new InvalidOperationException("Cannot fetch dimension locked/unlocked state without a reference to a valid Dimension Source");

                if (String.IsNullOrEmpty(_name))
                    throw new InvalidOperationException("Cannot fetch dimension locked/unlocked state without a valid dimension name");

                return this.Source.IsDimensionLocked(this);
            }

            set
            {
                this.SetIsDimensionLocked(value, PropertySetArgs.SystemSpecifiedValue);
            }
        }

        /// <summary>
        /// Method to set locked state of dimension with PropertySetArgs parameter.
        /// </summary>
        /// <param name="locked"></param>
        /// <param name="propArgs"></param>
        public void SetIsDimensionLocked(bool locked, PropertySetArgs propArgs)
        {
            if (this.Source == null)
                throw new InvalidOperationException("Cannot set dimension locked/unlocked without a reference to a valid Dimension Source");

            if (String.IsNullOrEmpty(_name))
                throw new InvalidOperationException("Cannot set dimension locked/unlocked state without a valid dimension name");

            this.Source.SetDimensionLocked(this, locked, propArgs);
        }


        /// <summary>
        /// Returns TRUE if this dimension is locked due to the effect of other dimensions. This value 
        /// ignores the dimension's own lock status and treats it as unlocked (for the purposes of 
        /// measuring the combined effect of this dimension and it's linked dimensions).
        /// </summary>
        public abstract bool IsDimensionLockedImplicitly { get; }


        /// <summary>
        /// Returns TRUE if the dimension cannot be changed for any reason (either it is locked itself, 
        /// or dimensions around it prevent it being changed)
        /// </summary>
        public bool IsDimensionLockedEffectively
        {
            get { return this.IsDimensionLocked || this.IsDimensionLockedImplicitly; }
        }








        #region Deprecated
        ///// <summary>
        ///// Returns the drawing coordinate of the "upper end". This is defined as the 
        ///// end with the highest model coordinate. This may not always be the highest 
        ///// drawing coordinate (in cases where the drawing axis runs in the opposite 
        ///// direction to the model axis it maps to).
        ///// </summary>
        //public double DimensionUpperEndDrawingCoordinate
        //{
        //    get
        //    {
        //        return (this.End1Coordinate > this.End2Coordinate)
        //                   ? this.DimensionEnd1DrawingCoordinate
        //                   : this.DimensionEnd2DrawingCoordinate;
        //    }
        //}


        ///// <summary>
        ///// Returns the drawing coordinate of the "lower end". This is defined as the 
        ///// end with the lowest model coordinate. This may not always be the lowest 
        ///// drawing coordinate (in cases where the drawing axis runs in the opposite 
        ///// direction to the model axis it maps to).
        ///// </summary>
        //public double DimensionLowerEndDrawingCoordinate
        //{
        //    get
        //    {
        //        return (this.End1Coordinate <= this.End2Coordinate)
        //                   ? this.DimensionEnd1DrawingCoordinate
        //                   : this.DimensionEnd2DrawingCoordinate;
        //    }
        //}


        //public double DimensionEnd1DrawingCoordinate
        //{
        //    get
        //    {
        //        // STEP 1: Ensure end point is calculated
        //            this.EnsureLayout(this.DrawingController);

        //        // STEP 2: RETURN appropriate coordinate
        //            switch (this.DrawingAxis)
        //            {
        //                case DrawingAxis.X:
        //                    return _end1Point.X;
        //                case DrawingAxis.Y:
        //                    return _end1Point.Y;
        //                default:
        //                    return double.NaN;
        //            }
        //    }
        //}

        //public double DimensionEnd2DrawingCoordinate
        //{
        //    get
        //    {
        //        // STEP 1: Ensure end point is calculated
        //            this.EnsureLayout(this.DrawingController);

        //        // STEP 2: RETURN appropriate coordinate
        //            switch (this.DrawingAxis)
        //            {
        //                case DrawingAxis.X:
        //                    return _end2Point.X;
        //                case DrawingAxis.Y:
        //                    return _end2Point.Y;
        //                default:
        //                    return double.NaN;
        //            }
        //    }
        //}
        #endregion // Deprecated


       



        public double TextIconCombinedWidth
        {
            get { return _labelWidth; }
        }

        public DimensionIconTextPlacement IconTextPlacement
        {
            get { return _iconTextPlacement; }
            set
            {
                var previousValue = _iconTextPlacement;

                _iconTextPlacement = value;

                if (_iconTextPlacement == DimensionIconTextPlacement.Stacked)
                {
                    if (this.IconTextStackLevel == 0)
                    {
                        this.IconTextStackLevel = 1;    
                    }
                } else
                {
                    this.IconTextStackLevel = 0;
                }

                if (previousValue == value)
                    return;

                this.InvalidatePosition();
            }
        }

        /// <summary>
        /// Gets or sets the level of stacking when IconTextPlacement = DimensionIconTextPlacement.Stacked. 1 is the default, 2 stacks icon/text another row outward etc.
        /// </summary>
        public int IconTextStackLevel
        {
            get; 
            set;
        }

        protected void RefreshId()
        {
            this._id = GetDimensionId(this.Source, this._name);
        }




        #region Layout Properties
        // Layout properties are set during EnsureLayout and contain drawing sizes and relative 
        // positions, but not absolute positions (which are calculated on a second pass, because 
        // dimensions sizes are a factor in the position of the drawing origin on the canvas)


        /// <summary>
        /// Gets the (2D) drawing axis that the dimension resides on. This 
        /// will be either X or Y. The <see cref="DimensionBase.Axis">Direction</see> property specifies which Model 
        /// Axis (X, Y or Z) the dimension is on.
        /// </summary>
        public DrawingAxis DrawingAxis
        {
            get
            {
                if (this._drawingAxis == DrawingAxis.NONE)
                {
                    this.DrawingController.GetModelAxisMappingInfo(this.Axis, out this._drawingAxis, out this._drawingAxisRelationship);
                }

                return this._drawingAxis;
            }
        }

        public double DrawingAxisRelationship
        {
            get
            {
                if (double.IsNaN(this._drawingAxisRelationship))
                {
                    this.DrawingController.GetModelAxisMappingInfo(this.Axis, out this._drawingAxis, out this._drawingAxisRelationship);
                }

                return this._drawingAxisRelationship;
            }
        }



        public DimensionBase PreviousNeighbor
        {
            get
            {
                EnsureNeighborReferences();
                return _previousNeighbor;
            }
            set { _previousNeighbor = value; }
        }

        public DimensionBase NextNeighbor
        {
            get
            {
                EnsureNeighborReferences();
                return _nextNeighbor;
            }
            set { _nextNeighbor = value; }
        }


        private void EnsureNeighborReferences()
        {
            if (this.Tier == null)
                return;

            this.Tier.EnsureDimensionNeighborReferences();
        }


        protected NumericBounds DimensionDrawingAxisBounds
        {
            get
            {
                return new NumericBounds(
                    this.DimensionEnd1RelativeDrawingAxisCoordinate,
                    this.DimensionEnd2RelativeDrawingAxisCoordinate, ModelPoint.Precision);
            }
        }


        protected NumericBounds TextIconCombinedDrawingAxisBounds
        {
            get
            {
                return new NumericBounds(
                    (this.DimensionEnd1RelativeDrawingAxisCoordinate + this.DimensionEnd2RelativeDrawingAxisCoordinate - this.TextIconCombinedWidth) / 2.0,
                    (this.DimensionEnd1RelativeDrawingAxisCoordinate + this.DimensionEnd2RelativeDrawingAxisCoordinate + this.TextIconCombinedWidth) / 2.0, ModelPoint.Precision);
            }
        }



        /// <summary>
        /// Gets an unadjusted drawing coordinate from the drawing controller. This may not 
        /// be the final position of the dimension on the drawing, since the necessary 
        /// offsets may not yet have been calculated
        /// </summary>
        protected double DimensionEnd1RelativeDrawingAxisCoordinate
        {
            get { return this.GetDrawingCoordinate(this.End1DisplayCoordinate, this.Axis); }
        }

        /// <summary>
        /// Gets an unadjusted drawing coordinate from the drawing controller. This may not 
        /// be the final position of the dimension on the drawing, since the necessary 
        /// offsets may not yet have been calculated
        /// </summary>
        protected double DimensionEnd2RelativeDrawingAxisCoordinate
        {
            get { return this.GetDrawingCoordinate(this.End2DisplayCoordinate, this.Axis); }
        }

        /// <summary>
        /// Returns the drawing coordinate of the "upper end". This is defined as the 
        /// end with the highest model coordinate. This may not always be the highest 
        /// drawing coordinate (in cases where the drawing axis runs in the opposite 
        /// direction to the model axis it maps to).
        /// </summary>
        public double DimensionUpperEndRelativeDrawingAxisCoordinate
        {
            get
            {
                return (this.End1Coordinate > this.End2Coordinate)
                           ? this.DimensionEnd1RelativeDrawingAxisCoordinate
                           : this.DimensionEnd2RelativeDrawingAxisCoordinate;
            }
        }

        /// <summary>
        /// Returns the drawing coordinate of the "lower end". This is defined as the 
        /// end with the lowest model coordinate. This may not always be the lowest 
        /// drawing coordinate (in cases where the drawing axis runs in the opposite 
        /// direction to the model axis it maps to).
        /// </summary>
        public double DimensionLowerEndRelativeDrawingAxisCoordinate
        {
            get
            {
                return (this.End1Coordinate <= this.End2Coordinate)
                           ? this.DimensionEnd1RelativeDrawingAxisCoordinate
                           : this.DimensionEnd2RelativeDrawingAxisCoordinate;
            }
        }



        public double NextNeighbourGap
        {
            get
            {
                var neighbour = this.NextNeighbor;
                if (neighbour == null)
                    return double.PositiveInfinity;

                // Ensure neighbour has a drawing controller reference. This is a bit of a hack to 
                // get around the lack of a DrawingController reference until the neighbour 
                // dimension is rendered.
                if (neighbour.DrawingController == null)
                    neighbour.DrawingController = this.DrawingController;

                // RETURN: Distance between neighbouring adjacent dimension ends
                return neighbour.DimensionLowerEndRelativeDrawingAxisCoordinate - this.DimensionUpperEndRelativeDrawingAxisCoordinate;
            }
        }

        public double PreviousNeighbourGap
        {
            get
            {
                var neighbour = this.PreviousNeighbor;
                if (neighbour == null)
                    return double.PositiveInfinity;

                // Ensure neighbour has a drawing controller reference. This is a bit of a hack to 
                // get around the lack of a DrawingController reference until the neighbour 
                // dimension is rendered.
                if (neighbour.DrawingController == null)
                    neighbour.DrawingController = this.DrawingController;

                // RETURN: Distance between neighbouring adjacent dimension ends
                return this.DimensionLowerEndRelativeDrawingAxisCoordinate - neighbour.DimensionUpperEndRelativeDrawingAxisCoordinate;
            }
        }

        /// <summary>
        /// Gets the thickness required for the dimension (i.e. the "height" 
        /// perpendicular to the drawing axis the dimension runs along)
        /// </summary>
        public double Thickness
        {
            get
            {
                this.EnsureLayout(this.DrawingController);

                return _thickness;
            }
            protected set { _thickness = value; }
        }



        #endregion // Layout Properties

        #region Position Properties
        // Position Properties are set during EnsureLayout and contain absolute drawing coordinates

        /// <summary>
        /// Gets the bounds of the dimension text. This is used by Dimension controls 
        /// (such as DimensionTextbox and DimensionCombobox) to position themselves
        /// </summary>
        public Rect TextBounds
        {
            get { return _textBounds; }
        }


        #endregion


        #endregion



        #region User Interface Methods

        public bool IsUserInputValid(string userInput, bool cleanUpInput, out Message message, out int userInputParsed)
        {
            bool dummy;
            return IsUserInputValid(userInput, cleanUpInput, out message, out userInputParsed, out dummy);
        }

        /// <summary>
        /// Validates possible value for dimension and returns True if valid, or False if 
        /// invalid. This method can "clean up" user input by forcing it to comply with 
        /// dimension length restrictions.
        /// </summary>
        /// <param name="userInput">User input as string (direct from textbox)</param>
        /// <param name="cleanUpInput">Set to TRUE if this method should ignore out of range errors and force user input to "fit"</param>
        /// <param name="message">Returns details of any validation errors</param>
        /// <param name="userInputParsed">Returns user input (possibly "cleaned") as an int</param>
        /// <param name="userInputSameAsCurrentValue">Returns TRUE if the user input is the same as the present value (no change to the dimension)</param>
        /// <returns></returns>
        public bool IsUserInputValid(string userInput, bool cleanUpInput, out Message message, out int userInputParsed, out bool userInputSameAsCurrentValue)
        {
            message = new Message(MessageType.Information, "", "");
            userInputSameAsCurrentValue = false;

            // STEP 1: Ensure user has entered a number
                if (!Int32.TryParse(userInput, out userInputParsed))
                {
                    message = new Message(MessageType.ValidationError, "Dimension not valid", "Dimensions must be entered in millimetres. You can only enter whole, non-negative numbers");
                    return false;
                }

            // STEP 2: Determine whether user input represents any change to dimension size
                if (userInputParsed == DisplayLength)
                    userInputSameAsCurrentValue = true;

            // STEP 3: Ensure user has entered a number within the minimum and maximum sizes    
                // 3a) Ensure candidate length is under maximum length
                if (userInputParsed > LengthMaximum)
                {
                    if (cleanUpInput)
                    {
                        userInputParsed = (int)LengthMaximum;
                    }
                    else
                    {
                        message = new Message(MessageType.ValidationError, "Dimension too large", String.Format("The maximum size for this dimension is {0}mm.", LengthMaximum));
                        return false;
                    }
                }

                // 3b) Ensure candidate length is over minimum length
                if (userInputParsed < LengthMinimum)
                {
                    if (cleanUpInput)
                    {
                        userInputParsed = (int)LengthMinimum;
                    }
                    else
                    {
                        message = new Message(MessageType.ValidationError, "Dimension too small", String.Format("The smallest size you can enter for this dimension is {0}mm.", LengthMinimum));
                        return false;
                    }
                }

            

            // RETURN: TRUE to indicate that input is valid
            return true;
        }

        /// <summary>
        /// Displays a text entry control for users to resize the dimension
        /// This could be a TextBox or a ComboBox
        /// </summary>
        public abstract DimensionDrawingControl OpenTextInput();


        /// <summary>
        /// Display an input control for users to select text. This may be a textbox 
        /// or a combo box, depending on how the dimension is configured.
        /// </summary>
        /// <param name="useLengthStops"></param>
        /// <returns></returns>
        protected DimensionDrawingControl LaunchTextInput(bool useLengthStops)
        {
            if ((DrawingController == null) || (DrawingController.DrawingCanvas == null))
                return null;

            if (SizingMode == DimensionSizingMode.NONE)
                return null;

            if (useLengthStops)
                _textEntryControl = new DimensionComboBox(this);
            else
                _textEntryControl = new DimensionTextbox(this);


            DrawingController.AddPersistentElement(_textEntryControl);
            _textEntryControl.Focus();

            // This is required in order to display the control immediately (without it, control won't 
            // display when clicking a dimension that is already in a "selected" state)
            DrawingController.DrawingCanvas.InvalidateMeasure();

            // RETURN: A reference to the newly opened textcontrol
            return _textEntryControl;
        }

        /// <summary>
        /// Hides the text entry field used for inputting a new dimension size. Does 
        /// not apply any changes - this is up to other methods.
        /// </summary>
        public void CloseTextInput()
        {
            if ((DrawingController == null) || (DrawingController.DrawingCanvas == null))
                return;

            VisualCollection children = DrawingController.DrawingCanvas.ChildrenPersistent;
            int idx = 0;

            while (idx < children.Count)
            {
                Visual visual = DrawingController.DrawingCanvas.ChildrenPersistent[idx];

                var dimensionDrawingControl = visual as DimensionDrawingControl;
                if (dimensionDrawingControl != null)
                {
                    if (
                        //(dimensionDrawingControl.BuildingComponent == this.Source) ||         // This test was picking up other dimensions associated with the grid and causing problems where this method was being called from a dimension being rendered inactive due to being on another layer
                        (dimensionDrawingControl.Dimension.Name.ToLower() == _name.ToLower())
                        )
                    {
                        children.RemoveAt(idx);
                        (dimensionDrawingControl).Destroy();
                        continue;
                    }
                }
                idx++;
            }
        }

        public override void OnStateChange(DrawingElementState previousState, ref bool bCancelRedraw)
        {
            // STEP 1: Update RenderState, which will in turn invalidate layout / cached pens
                if (!(this.DrawingController != null && this.DrawingController.DrawingOutputMode == DrawingOutputMode.OutputModePrinting))
                {
                    this.RenderState = this.State;
                }

            // STEP 2: If we were selected, but are not any more, then close any open 
            //         input controls
                if (previousState == DrawingElementState.Selected)
                {
                    CloseTextInput();
                }
        }

        #endregion



        #region Drawing Methods

        protected abstract Point GetEnd1Point(DrawingController drawingController);
        protected abstract Point GetEnd2Point(DrawingController drawingController);


        public override void InvalidatePosition()
        {
            this._positionDataIsCurrent = false;
            this._layoutDataIsCurrent = false;
        }


        protected bool IsLayoutDataCurrent(DrawingController drawingController)
        {
            if (!_layoutDataIsCurrent)
                return false;

            if (this.DrawingController != drawingController)
                return false;

            return _drawingControllerViewInfo.IsCurrent;
        }

        protected bool IsPositionDataCurrent(DrawingController drawingController)
        {
            return (_positionDataIsCurrent && this.IsLayoutDataCurrent(drawingController));
        }

        /// <summary>
        /// Ensures that first-pass layout information (relative position only) 
        /// is current. Absolute positions can be calculated in a final pass 
        /// just prior to drawing.
        /// </summary>
        /// <param name="drawingController"> </param>
        /// <param name="forceRefresh"></param>
        protected virtual void EnsureLayout(DrawingController drawingController, bool forceRefresh = false)
        {
            // STEP 1: Abort if nothing to do
                if (!forceRefresh && this._layoutDataIsCurrent) 
                    return;

            // STEP 3: Set up Pen and Brush
                // 3a) Determine colour to render lines and text in
                this.RenderState = (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModePrinting) ?
                    DrawingElementState.Active :    // We are in "print" mode, so there should be no distinction between inactive, active and selected items
                    this.State;

                // 3b) Foreground colour
                Brush brForeground = null;
                brForeground = drawingController.DrawingStyles.GetBrush(this.RenderState);

                // 3c) Outline style
                _pnStroke = null;
                _pnStroke = drawingController.DrawingStyles.GetPen(this.RenderState, DrawingLineStyle.Outline);
                _pnStroke.Freeze();

                // DEBUG CODE
                //Debug.Assert(_pnStroke.Brush != null, "Null Brush in Dimension Stroke", "Dimension {0} has null brush in _pnStroke", new object[] { this });

                // 3d) Greyed out style for non-enabled areas of the dim
                Brush brDisabled = drawingController.DrawingStyles.GetBrush(DrawingElementState.Inactive);
                _pnDisabled = drawingController.DrawingStyles.GetPen(DrawingElementState.Inactive, DrawingLineStyle.Outline);
                _pnDisabled.Freeze();

                double textPadding = this.TextPadding;

            // STEP 4: Initialise Text object
                Brush textBrush = (drawingController.DrawingOutputMode == DrawingOutputMode.OutputModePrinting)
                                      ? brForeground
                                      : (InteractiveRegions.HasFlag(DimensionRegion.DimensionText))
                                            ? brForeground
                                            : brDisabled;

                _text = new FormattedText(
                                        this.DisplayLengthText,
                                        CultureInfo.CurrentUICulture,
                                        FlowDirection.LeftToRight,
                                        new Typeface(this.FontFamily), this.FontSize, textBrush);

            // STEP 5: Measure the text and icon width
                this._labelWidth = this.IsLockIconVisible
                    ? LOCK_ICON_WIDTH + _text.Width + (3 * textPadding)
                    : _text.Width + (2 * textPadding);

                this._labelHeight = Math.Max(_text.Height, LOCK_ICON_HEIGHT);


            // STEP 6: Determine position of label (text / icon)


                var dimensionWidth = Math.Abs(this.DimensionEnd2RelativeDrawingAxisCoordinate - this.DimensionEnd1RelativeDrawingAxisCoordinate);
                if (dimensionWidth >= _labelWidth)
                {
                    // PREFERENCE 1: Label centered within this dimension
                    this.IconTextPlacement = DimensionIconTextPlacement.Centered;
                }
                else if (this.NextNeighbor == null)
                {
                    // PREFERENCE 2a: Label placed at end of tier
                    this.IconTextPlacement = DimensionIconTextPlacement.Next;
                } 
                else if (this.PreviousNeighbor == null)
                {
                    // PREFERENCE 2b: Label placed at end of tier
                    this.IconTextPlacement = DimensionIconTextPlacement.Previous;
                }
                else if (this.NextNeighbourGap >= _labelWidth)
                {
                    // PREFERENCE 3a: Label placed in gap between this and neighbouring dimension
                    this.IconTextPlacement = DimensionIconTextPlacement.Next;
                }
                else if (this.PreviousNeighbourGap >= _labelWidth)
                {
                    // PREFERENCE 3b: Label placed in gap between this and neighbouring dimension
                    this.IconTextPlacement = DimensionIconTextPlacement.Previous;
                }
                else
                {
                    // PREFERENCE 4: Label stacked
                    this.IconTextPlacement = DimensionIconTextPlacement.Stacked;
                    this.IconTextStackLevel = GetIconTextStackLevel(this);  // Defaults to 1
                }

            // STEP 7: Determine overall thickness of dimension
                this.Thickness = this.DoGetThickness(drawingController);

                // DImension height:
                // Standard height (_text.Height / 2) + (2 * DIM_END_BTM_OFFSET);
                // Additional height: Standard + ((_labelHeight + DIM_TEXT_PADDING_SMALL) * this.IconTextStackLevel)

            // FLAG: Bounds Current
            this._layoutDataIsCurrent = true;
        }

        protected virtual double DoGetThickness(DrawingController drawingController)
        {
            // Standard height (_text.Height / 2) + (2 * DIM_END_BTM_OFFSET);
            // Additional height: Standard + ((_labelHeight + DIM_TEXT_PADDING_SMALL) * this.IconTextStackLevel)

            return
            (_text.Height / 2) + (2 * this.EndCapOverhang)                               // Base Thickness
            + ((_labelHeight + this.TextStackSpacing) * this.IconTextStackLevel);      // Additional Thickness            
        }


        //protected virtual void EnsureLabelSize()
        //{
        //    var drawingController = this.DrawingController;
        //    if (drawingController == null)
        //        throw new InvalidOperationException("Cannot get dimension bounds without a reference to a valid drawing controller");

        //    // STEP 1: Abort if nothing to do
        //        if (IsLayoutDataCurrent(drawingController)) return;

        //    // STEP 2: Ensure pre-requisites
        //        if (!this._dimensionBoundsCurrent) return;


        //    // FLAG: Label Size Current

        //}


        protected int GetIconTextStackLevel(DimensionBase targetDimension)
        {
            int stackLevel = 1;
            DoGetIconTextStackLevel(targetDimension, ref stackLevel, targetDimension);

            return stackLevel;
        }

        private static void DoGetIconTextStackLevel(DimensionBase targetDimension, ref int level, DimensionBase initialDimension, NumericBounds? initialDimensionLabelBounds = null, int steps = 0, HashSet<int> overlappedLevels = null )
        {
            // STEP 1: Get previous neighbour (in model axis order)
                var prevNeighbor = targetDimension.PreviousNeighbor;

            // STEP 2: Handle first dimension in tier
                if (prevNeighbor == null)
                {
                    // There is no previous neighbour. Abort here, keeping whatever stacking level we have established.

                    // We have found a neighbour that we do not overlap with. 
                    // If that neighbour is not the initial dimension's immediate neighbour and it 
                    // uses a lower stack level than the one we have identified, then we will drop 
                    // down to that same level. This will prevent ever-higher climbing dimension 
                    // texts.
                    //if (steps > 0 && (overlappedLevels == null || !overlappedLevels.Contains(prevNeighbor.IconTextStackLevel)))
                    //{
                    //    level = Math.Min(prevNeighbor.IconTextStackLevel, level);
                    //}
                    //else
                    //{
                    level = 1;
                    if (overlappedLevels != null)
                    {
                        while (overlappedLevels.Contains(level))
                        {
                            level++;
                        }
                    }
                    //}
                    return;
                }

            // STEP 3: Determine whether we overlap with the previous neighbour
                // 3a) If bounds have not yet been calculated for the initial dimension, then do it now
                    if (initialDimensionLabelBounds == null)
                    {
                        initialDimensionLabelBounds = initialDimension.TextIconCombinedDrawingAxisBounds;
                    }

                // 3b) Get bounds for the previous neighbour
                    var prevNeighborBounds = prevNeighbor.TextIconCombinedDrawingAxisBounds;


            // STEP 4: Increment stacking level if we overlap with our neighbour
                if (initialDimensionLabelBounds.Value.OverlapsOrAbuts(prevNeighborBounds))
                {
                    // Dimension texts overlap
                    if (overlappedLevels == null)
                    {
                        overlappedLevels = new HashSet<int>();
                    }
                    overlappedLevels.Add(prevNeighbor.IconTextStackLevel);      // This will in turn recurse from the neighbour dimension
                }

            // STEP 5: Recurse and check next neighbour in the tier
                DoGetIconTextStackLevel(prevNeighbor, ref level, initialDimension, initialDimensionLabelBounds, steps + 1, overlappedLevels);

        }


        /// <summary>
        /// Ensures that position data is up to date. This relies on "layout" data 
        /// (i.e. width/height and relative position of dimension, but not absolute 
        /// position) being up to date. Layout data will be updated if required.
        /// </summary>
        /// <param name="drawingController"></param>
        protected virtual void EnsurePosition(DrawingController drawingController, bool forceRefresh = false)
        {
            // STEP 1: Abort if nothing to do
                if (IsPositionDataCurrent(drawingController)) 
                    return;

            // STEP 2: Store reference to drawing controller and drawing controller state
                this.DrawingController = drawingController;
                this._drawingControllerViewInfo = new DrawingControllerViewInfo(this.DrawingController);

            // STEP 3: Calculate points for overall dimension
                this.EnsureLayout(drawingController, forceRefresh);

            // STEP 5: Calculate screen points for dimension
                //Map model points to on-canvas points
                _end1Point = _end1HeadPoint = _end1FootPoint = GetEnd1Point(drawingController);
                _end2Point = _end2HeadPoint = _end2FootPoint = GetEnd2Point(drawingController);

                double end1Coord;
                double end2Coord;
                switch (this.DrawingAxis)
                {
                    case DrawingAxis.X:
                        end1Coord = _end1Point.X;
                        end2Coord = _end2Point.X;
                        break;
                    case DrawingAxis.Y:
                        end1Coord = _end1Point.Y;
                        end2Coord = _end2Point.Y;
                        break;
                    default:
                        throw new InvalidOperationException("Dimension does not have a valid drawing axis (X or Y) set");
                }

                double upperEndCoord = Math.Max(end1Coord, end2Coord);
                double lowerEndCoord = Math.Min(end1Coord, end2Coord);

                // Calculate points for dimension ends
                //
                //  _end1Head -> +                +
                //               |                |
                //   _ptEnd1  -> +-------//-------+ (various end 2 points)
                //               |                |
                //  _end1Foot -> +                +
                //
                var endCapOverhang = this.EndCapOverhang;
                switch (drawingController.ToDrawingAxes(_axis)) //(this.DrawingDirection)
                {
                    case DrawingAxis.X:
                        _end1Point.Y = _end2Point.Y = _tier.OffsetCoordinate;
                        _end1HeadPoint.Y = _end2HeadPoint.Y = _tier.OffsetCoordinate - (_text.Height / 2) - endCapOverhang;
                        _end1FootPoint.Y = _end2FootPoint.Y = _tier.OffsetCoordinate + (_text.Height / 2) + endCapOverhang;
                        break;

                    case DrawingAxis.Y:
                        _end1Point.X = _end2Point.X = _tier.OffsetCoordinate;
                        _end1HeadPoint.X = _end2HeadPoint.X = _tier.OffsetCoordinate - (_text.Height / 2) - endCapOverhang;
                        _end1FootPoint.X = _end2FootPoint.X = _tier.OffsetCoordinate + (_text.Height / 2) + endCapOverhang;
                        break;

                    //default:
                    //  // Unsupported dimension direction (and dimension would be 
                    //  // invisible anyway)
                    //  break;
                }


            // STEP 6: Calculate coordinates to align label as per IconTextPlacement property
                double labelOriginPerpendicular;            // Axis independent "up/down" coordinate
                double labelOriginLateral = 0.0;            // Axis independent "left/right along dimension tier" coordinate
                double labelOriginLateralRelationship = 1.0;
                double drawingAxisRelationship = this.DrawingAxisRelationship;

                // Y screen coordinates run in the opposite "direction" to X coordinates. Adjust for 
                // the differences in "relative" coordinate direction between X and Y axis.
                if (this.DrawingAxis == DrawingAxis.Y)
                {
                    // Effectively "mirror" the label origin so that it remains at the same relative 
                    // position to the label ("upper left" corner of text/icon layout)
                    if (drawingAxisRelationship > 0.0)
                        labelOriginLateral += _labelWidth;

                    // FLAG that for the purposes of laying out dimensions, the axis coordinates are reversed
                    labelOriginLateralRelationship = -1.0;
                }
                else if (drawingAxisRelationship < 0.0)
                {
                    // Dimension is on the X drawing axis, with coordinates mapped in reverse
                    labelOriginLateral -= _labelWidth;
                }

                var textPadding = this.TextPadding;
                labelOriginPerpendicular = ((this.DrawingAxis == DrawingAxis.X) ? _end1Point.Y : _end1Point.X) - (_labelHeight / 2);
                switch (this.IconTextPlacement)
                {
                    case DimensionIconTextPlacement.Next:
                        labelOriginLateral += end2Coord + (textPadding * drawingAxisRelationship);
                        //labelOriginPerpendicular = ((this.DrawingDirection == DrawingAxis.X) ? _end1Point.Y : _end1Point.X) - _labelHeight - DIM_TEXT_PADDING_SMALL;
                        break;

                    case DimensionIconTextPlacement.Previous:
                        labelOriginLateral += end1Coord - ((_labelWidth + textPadding) * drawingAxisRelationship);
                        //labelOriginPerpendicular = ((this.DrawingDirection == DrawingAxis.X) ? _end1Point.Y : _end1Point.X) - _labelHeight - DIM_TEXT_PADDING_SMALL;
                        break;

                    case DimensionIconTextPlacement.Stacked:
                        labelOriginLateral += ((lowerEndCoord + upperEndCoord) / 2) - ((_labelWidth / 2) * drawingAxisRelationship);
                        labelOriginPerpendicular = ((this.DrawingAxis == DrawingAxis.X) ? _end1HeadPoint.Y : _end1HeadPoint.X) - ((_labelHeight + textPadding) * this.IconTextStackLevel);
                        break;

                    case DimensionIconTextPlacement.Centered:
                        labelOriginLateral += ((lowerEndCoord + upperEndCoord) / 2) - ((_labelWidth / 2) * drawingAxisRelationship);
                        //labelOriginPerpendicular = ((this.DrawingDirection == DrawingAxis.X) ? _end1Point.Y : _end1Point.X) - (_labelHeight / 2);
                        break;

                    default:
                        throw new Exception("Internal Error: Invalid Icon Text Placement");
                }




            // STEP 7: Calculate points for label and label elements
                double textOriginLateral = labelOriginLateral + (textPadding * labelOriginLateralRelationship);
                double iconOriginLateral = textOriginLateral;

                double textOriginPerpendicular = labelOriginPerpendicular + (_labelHeight / 2.0) - (_text.Height / 2.0);
                double iconOriginPerpendicular = labelOriginPerpendicular + (_labelHeight / 2.0) - (LOCK_ICON_HEIGHT / 2.0);

                // Offset text if icon is visible
                if (this.IsLockIconVisible)
                {
                    textOriginLateral += ((LOCK_ICON_WIDTH + textPadding) * labelOriginLateralRelationship);
                }


                switch (this.DrawingAxis)
                {
                    case DrawingAxis.X:
                        _labelOrigin.X = labelOriginLateral;
                        _labelOrigin.Y = labelOriginPerpendicular;

                        _iconOrigin.X = iconOriginLateral;
                        _iconOrigin.Y = iconOriginPerpendicular;

                        _textOrigin.X = textOriginLateral;
                        _textOrigin.Y = textOriginPerpendicular;

                        _labelBounds = new Rect(_labelOrigin.X, _labelOrigin.Y, _labelWidth, _labelHeight);
                        _textBounds = new Rect(_textOrigin.X, _textOrigin.Y, _text.Width, _text.Height);
                        _iconBounds = new Rect(_iconOrigin.X, _iconOrigin.Y, LOCK_ICON_WIDTH, LOCK_ICON_HEIGHT);

                        _textTransform = null;
                        _iconTransform = null;
                        break;

                    case DrawingAxis.Y:
                        _labelOrigin.Y = labelOriginLateral;
                        _labelOrigin.X = labelOriginPerpendicular;

                        _iconOrigin.Y = iconOriginLateral;
                        _iconOrigin.X = iconOriginPerpendicular;

                        _textOrigin.Y = textOriginLateral;
                        _textOrigin.X = textOriginPerpendicular;

                        _labelBounds = new Rect(_labelOrigin.X, _labelOrigin.Y - _labelWidth, _labelHeight, _labelWidth);
                        _textBounds = new Rect(_textOrigin.X, _textOrigin.Y - _text.Width, _text.Height, _text.Width);
                        _iconBounds = new Rect(_iconOrigin.X, _iconOrigin.Y - LOCK_ICON_WIDTH, LOCK_ICON_HEIGHT, LOCK_ICON_WIDTH);

                        //Transform for the Y drawing Axis
                        //_textTransform = null;
                        _textTransform = new RotateTransform(-90) { CenterX = _textOrigin.X, CenterY = _textOrigin.Y };

                        //_iconTransform = null;
                        _iconTransform = new RotateTransform(-90) { CenterX = _iconOrigin.X, CenterY = _iconOrigin.Y };
                        break;

                    default:
                        // Unsupported dimension direction (and dimension would be 
                        // invisible anyway)
                        break;
                }


            // STEP 8: Calculate inside points for dimensions with centred text
                if (this.IconTextPlacement == DimensionIconTextPlacement.Centered)
                {
                    // 8a) Get X or Y coordinates of end 1 / end 2
                        double end1LateralCoordinate = this.DimensionEnd1RelativeDrawingAxisCoordinate;
                        double end2LateralCoordinate = this.DimensionEnd2RelativeDrawingAxisCoordinate;

                    // 8b) Determine which order the ends are in on the drawing
                        double end2Direction = (end2LateralCoordinate > end1LateralCoordinate) ? 1.0 : -1.0;

                    // 8c) Calculate lateral coordinates for each end
                        double centerLateralCoordinate = (end1LateralCoordinate + end2LateralCoordinate) / 2;
                        double end1InnerLateralCoordinate = centerLateralCoordinate - (this._labelWidth / 2 * end2Direction);
                        double end2InnerLateralCoordinate = centerLateralCoordinate + (this._labelWidth / 2 * end2Direction);

                    // 8d) translate lateral coordinates into points
                        switch (this.DrawingAxis)
                        {
                            case DrawingAxis.X:
                                this._end1InnerPoint = new Point(end1InnerLateralCoordinate, this._end1Point.Y);
                                this._end2InnerPoint = new Point(end2InnerLateralCoordinate, this._end1Point.Y);
                                break;

                            case DrawingAxis.Y:
                                this._end1InnerPoint = new Point(this._end1Point.X, end1InnerLateralCoordinate);
                                this._end2InnerPoint = new Point(this._end1Point.X, end2InnerLateralCoordinate);
                                break;
                        }
                } 
                else
                {
                    this._end1InnerPoint = new Point(double.NaN, double.NaN);
                    this._end2InnerPoint = new Point(double.NaN, double.NaN);
                }

                #region Deprecated
            //switch (drawingController.ToDrawingAxis(_axis))
            //{
            //    case DrawingAxis.X:
            //        //bool largerCoordOnRight = drawingController.LargerModelCoordCorrespondsToLargerScreenCoord(_direction);
            //        _labelOrigin.Y = _end1Point.Y - _text.Height - DIM_TEXT_HEIGHT_OFFSET;

            //        //Position the text & icon
            //        //Priority 1: checked if the entire length can be fitted between/ inside the 2 ends of the dimension drawing distance
            //        //_gap = largerCoordOnRight ? (_ptEnd2.X - _ptEnd1.X) : (_ptEnd1.X - _ptEnd2.X);
            //        _gap = Math.Abs(_end2Point.X - _end1Point.X);
            //        if (_gap > _labelWidth)
            //        {
            //            _labelOrigin.X = ((_end1Point.X + _end2Point.X) / 2) - (_labelWidth / 2);
            //            IconTextPlacement = DimensionIconTextPlacement.Centered;
            //        }
            //        else
            //        {
            //            //Priority 2: If the Neighbour has enough space, then place the text in the neighbour's space, if there is a gap
            //            //between us and the neighbour, then utiliase that space too.
            //            if (CanFitTextAndIconBeforeEnd1(drawingController, initiatingDim))
            //            {
            //                _labelOrigin.X = Math.Min(_end1Point.X, _end2Point.X) - _labelWidth;
            //                IconTextPlacement = DimensionIconTextPlacement.Previous;
            //            }
            //            else if (CanFitTextAndIconAfterEnd2(drawingController, initiatingDim))
            //            {
            //                _labelOrigin.X = Math.Max(_end1Point.X, _end2Point.X);
            //                IconTextPlacement = DimensionIconTextPlacement.Next;
            //            }
            //            else
            //            {
            //                //Priority 3: stack the text
            //                _labelOrigin.X = ((_end1Point.X + _end2Point.X) / 2) - (_labelWidth / 2);
            //                _labelOrigin.Y = _end1Point.Y - _text.Height * 2;
            //                IconTextPlacement = DimensionIconTextPlacement.Stacked;
            //            }
            //        }

            //        _labelBounds = new Rect(_labelOrigin.X, _labelOrigin.Y, _labelWidth, _text.Height);

            //        if ((DrawingRegions & DimensionRegion.DimensionLockIcon) == DimensionRegion.DimensionLockIcon && drawingController.OutputMode != DrawingOutputMode.OutputModePrinting)
            //        {
            //            _iconOrigin.X = _labelOrigin.X + DIM_TEXT_PADDING_SMALL;
            //            _iconOrigin.Y = _labelOrigin.Y;
            //            _textOrigin.X = _labelOrigin.X + LOCK_ICON_PADDED_WIDTH;
            //            _textOrigin.Y = _labelOrigin.Y;

            //            _iconBounds = new Rect(_iconOrigin.X, _iconOrigin.Y, LOCK_ICON_WIDTH, LOCK_ICON_HEIGHT);
            //        }
            //        else
            //        {
            //            _textOrigin.X = _labelOrigin.X + DIM_TEXT_PADDING_SMALL;
            //            _textOrigin.Y = _labelOrigin.Y;
            //        }

            //        _textBounds = new Rect(_textOrigin.X, _textOrigin.Y, _text.Width, _text.Height);
            //        break;

            //    case DrawingAxis.Y:
            //        _labelOrigin.X = _end1Point.X - _text.Height - DIM_TEXT_HEIGHT_OFFSET;

            //        //Position the text
            //        //Priority 1: checked if the entire length can be fitted between/ inside the 2 ends of the dimension drawing distance
            //        _gap = Math.Abs(_end2Point.Y - _end1Point.Y);
            //        if (_gap > _labelWidth)
            //        {
            //            _labelOrigin.Y = ((_end1Point.Y + _end2Point.Y) / 2) + (_labelWidth / 2);
            //            IconTextPlacement = DimensionIconTextPlacement.Centered;
            //        }
            //        else
            //        {
            //            //Priority 2: If the Neighbour has enough space, then place the text in the neighbour's space, if there is a gap
            //            //between us and the neighbour, then utiliase that space too.
            //            if (CanFitTextAndIconBeforeEnd1(drawingController, initiatingDim))
            //            {
            //                _labelOrigin.Y = Math.Max(_end1Point.Y, _end2Point.Y) + _labelWidth;
            //                IconTextPlacement = DimensionIconTextPlacement.Previous;
            //            }
            //            else if (CanFitTextAndIconAfterEnd2(drawingController, initiatingDim))
            //            {
            //                _labelOrigin.Y = Math.Min(_end1Point.Y, _end2Point.Y);
            //                IconTextPlacement = DimensionIconTextPlacement.Next;
            //            }
            //            else
            //            {
            //                //Priority 3: stack the text
            //                _labelOrigin.Y = ((_end1Point.Y + _end2Point.Y) / 2) + (_labelWidth / 2);
            //                _labelOrigin.X = _end1Point.X - _text.Height * 2;   
            //                IconTextPlacement = DimensionIconTextPlacement.Stacked;
            //            }
            //        }

            //        _labelBounds = new Rect(new Point(_labelOrigin.X, _labelOrigin.Y),
            //                                           new Point(_labelOrigin.X + _text.Height, _labelOrigin.Y - _labelWidth));

            //        if ((DrawingRegions & DimensionRegion.DimensionLockIcon) == DimensionRegion.DimensionLockIcon && drawingController.OutputMode != DrawingOutputMode.OutputModePrinting)
            //        {
            //            _iconOrigin.X = _labelOrigin.X;
            //            _iconOrigin.Y = _labelOrigin.Y - DIM_TEXT_PADDING_SMALL;
            //            _textOrigin.X = _labelOrigin.X;
            //            _textOrigin.Y = _labelOrigin.Y - LOCK_ICON_PADDED_WIDTH;

            //            _iconBounds = new Rect(new Point(_iconOrigin.X, _iconOrigin.Y), new Point(_iconOrigin.X + LOCK_ICON_HEIGHT, _iconOrigin.Y - LOCK_ICON_WIDTH));
            //        }
            //        else
            //        {
            //            _textOrigin.X = _labelBounds.Left;
            //            _textOrigin.Y = _labelBounds.Bottom - DIM_TEXT_PADDING_SMALL;
            //        }
            //        _textBounds = new Rect(new Point(_textOrigin.X, _textOrigin.Y), new Point(_textOrigin.X + _text.Height, _textOrigin.Y - _text.Width));

            //        //Transform for the Y drawing Axis
            //        _textTransform = new RotateTransform(-90);
            //        _textTransform.CenterX = _textOrigin.X;
            //        _textTransform.CenterY = _textOrigin.Y;

            //        _iconTransform = new RotateTransform(-90);
            //        _iconTransform.CenterX = _iconOrigin.X;
            //        _iconTransform.CenterY = _iconOrigin.Y;
            //        break;

            //    default:
            //        // Unsupported dimension direction (and dimension would be 
            //        // invisible anyway)
            //        break;
            //}}
            #endregion // Deprecated

                _positionDataIsCurrent = true;
        }

        //public Rect GetTextAndIconBoundingBox(DrawingController drawingController, DrawingControllerViewInfo drawingControllerViewInfo, DimensionBase initiatingDim)
        //{
        //    if (!_drawingControllerViewInfo.IsCurrent || !_drawingControllerViewInfo.Equals(drawingControllerViewInfo))
        //        _layoutDataIsCurrent = false;

        //    SetupDimensionEnds(drawingController);
        //    DoLayout(drawingController, initiatingDim);
        //    return _iconTextBoundingBox;
        //}



        protected void DrawCommonElements(DrawingContext dc)
        {
            // DEBUG CODE: Break at dimensions that belong to portal frames
                //var thisGridDimension = this as GridDimension;
                //if (thisGridDimension != null)
                //{
                //    Class portalFrame = thisGridDimension.End2Gridline.Environment.Classes[PortalFrame.EntityType.CMF_CLASSID];
                //    if (thisGridDimension.End2Gridline.References.GetReferencesByType(portalFrame).Count > 0)
                //    {
                //        // Have a dimension related to a portal frame
                //        Debug.Print("Dimension \"{0}\" linked to a portal frame");
                //    }
                //}
                //Debug.Assert(_pnStroke.Brush != null, "Null Brush in Dimension Stroke", "Dimension {0} has null brush in _pnStroke", new object[] { this });
                //Debug.Assert(_pnDisabled.Brush != null, "Null Brush in Dimension Disabled Stroke", "Dimension {0} has null brush in _pnDisabled", new object[] { this });

            // STEP 1: ABORT if not possible to continue
                if (_pnStroke == null || _pnDisabled == null)
                {
                    return;
                }


            // STEP 2: Render Dimension Body |------|
                if (DrawingRegions.HasFlag(DimensionRegion.DimensionBody))
                {
                    // 2a) Determine which pen to use for dimension body
                        Pen dimPen = (DrawingController.DrawingOutputMode == DrawingOutputMode.OutputModePrinting)
                                     ? _pnStroke
                                     : (InteractiveRegions.HasFlag(DimensionRegion.DimensionBody) ? _pnStroke : _pnDisabled);

                    // 2b) Render Transparent Hit Target
                        dc.DrawRectangle(Brushes.Transparent, null, new Rect(_end1HeadPoint, _end2FootPoint));
                        //dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(122,200,200,255)), null, new Rect(_end1Top, _end2Btm));   // TEST CODE: Shade hit target with translucent blue

                    // 2c) Render Dimension Lines
                        if (DrawingRegions.HasFlag(DimensionRegion.DimensionText) && (this.IconTextPlacement == DimensionIconTextPlacement.Centered))
                        {
                            // Render Dimension Lines Broken |-----    ------|    
                            dc.DrawLine(dimPen, _end1Point, _end1InnerPoint);
                            dc.DrawLine(dimPen, _end2Point, _end2InnerPoint);
                        } else
                        {
                            // Render Dimension Line Unbroken |------------|
                            dc.DrawLine(dimPen, _end1Point, _end2Point);
                        }

                    // 2d) Render Dimension End Caps
                        dc.DrawLine(dimPen, _end1HeadPoint, _end1FootPoint);
                        dc.DrawLine(dimPen, _end2HeadPoint, _end2FootPoint);
                } 

            // STEP 3: Render Dimension Text
                //Debug
                //dc.DrawRectangle(Brushes.Bisque, new Pen(Brushes.Green, 1.0), this._labelBounds);
                //dc.DrawRectangle(null, new Pen(Brushes.Tomato, 1.0), this._textBounds);

                if (DrawingRegions.HasFlag(DimensionRegion.DimensionText))
                {
                    //Debug
                    //dc.DrawRectangle(Brushes.Aqua, null, new Rect(_rectText.TopLeft, _rectText.BottomRight));

                    // Render dimension text
                    if ((DisplayLength == 0) && (IsDraggable))
                    {
                        // Dimension is 0 size and draggable. Don't show "0" value as it will overlap 
                        // the drag handle. Let users set the dimension by dragging.
                    }
                    else
                    {
                        // Render dimension length text
                        if (_textTransform != null)
                            dc.PushTransform(_textTransform);

                        dc.DrawText(_text, _textOrigin);

                        if (_textTransform != null)
                            dc.Pop();
                    }
                }

            // STEP 4: Draw dimension lock icon
                //Debug
                //dc.DrawRectangle(null, new Pen(Brushes.Tan, 1.0), this._iconBounds);
                //dc.PushOpacity(0.25);

                if (this.IsLockIconVisible)
                {
                    Pen lockPen = InteractiveRegions.HasFlag(DimensionRegion.DimensionLockIcon) ? _pnStroke : _pnDisabled;

                    if (IsDimensionLocked)
                        DrawIconLocked(dc, _iconOrigin, _iconTransform, lockPen, Brushes.LightGray);
                    else
                        DrawIconUnlocked(dc, _iconOrigin, _iconTransform, lockPen, Brushes.White);
                }

                // Debug
                //dc.Pop();
        }


        public virtual bool IsLockIconVisible
        {
            get
            {
                return
                    this.RenderState != DrawingElementState.Inactive &&
                    this.DrawingController.DrawingOutputMode == DrawingOutputMode.OutputModeInteractive &&
                    this.DrawingRegions.HasFlag(DimensionRegion.DimensionLockIcon);
            }
        }

        /// <summary>
        /// Draw a visual representation of this dimension
        /// </summary>
        /// <param name="drawingController"></param>
        public override void Draw(DrawingController drawingController)
        {
            // STEP 1: Ensure position information is current
            EnsurePosition(drawingController);  // aborts immediately if nothing to do

            DrawingContext dc = RenderOpen();
            if (_opacity != 1.0)
                dc.PushOpacity(_opacity);

            DrawCommonElements(dc);

            if (_opacity != 1.0)
                dc.Pop();

            if (dc != null)
                dc.Close();
        }

        public static void DrawIconLocked(DrawingContext dc, Point origin, Transform transform, Pen pnStroke, Brush backgroundBrush)
        {
            if (transform != null)
                dc.PushTransform(transform);

            // Draw Border
            dc.DrawRectangle(backgroundBrush, pnStroke, new Rect(origin.X, origin.Y, LOCK_ICON_WIDTH, LOCK_ICON_HEIGHT));

            // Draw Lock Body
            GradientStopCollection brLockFillStops = new GradientStopCollection(3);
            brLockFillStops.Add(new GradientStop(Color.FromRgb(0xEC, 0xEC, 0xEC), 0.0));
            brLockFillStops.Add(new GradientStop(Colors.White, 0.2));
            brLockFillStops.Add(new GradientStop(Color.FromRgb(0x66, 0x66, 0x66), 1.0));
            LinearGradientBrush brLockFill = new LinearGradientBrush(brLockFillStops, 0);
            dc.DrawRectangle(brLockFill, pnStroke, new Rect(origin.X + 3, origin.Y + 6, 8, 5));

            // Draw hasp
            PathSegmentCollection haspSegments = new PathSegmentCollection(3);
            haspSegments.Add(new LineSegment(new Point(origin.X + 4, origin.Y + 5), true));
            haspSegments.Add(new ArcSegment(new Point(origin.X + LOCK_ICON_WIDTH - 4, origin.Y + 5), new Size(3, 3), 0, false, SweepDirection.Clockwise, true));
            haspSegments.Add(new LineSegment(new Point(origin.X + LOCK_ICON_WIDTH - 4, origin.Y + 6), true));
            PathFigure hasp = new PathFigure(new Point(origin.X + 4, origin.Y + 6), haspSegments, false);   // origin for segments above
            dc.DrawGeometry(null, pnStroke, new PathGeometry(new PathFigure[] { hasp }));

            if (transform != null)
                dc.Pop();

        }

        public static void DrawIconUnlocked(DrawingContext dc, Point origin, Transform transform, Pen pnStroke, Brush backgroundBrush)
        {
            if (transform != null)
                dc.PushTransform(transform);

            // Draw Border
            dc.DrawRectangle(backgroundBrush, pnStroke, new Rect(origin.X, origin.Y, LOCK_ICON_WIDTH, LOCK_ICON_HEIGHT));

            // Draw Lock Body
            dc.DrawRectangle(Brushes.White, pnStroke, new Rect(origin.X + 2, origin.Y + 6, 6, 5));

            // Draw hasp
            PathSegmentCollection haspSegments = new PathSegmentCollection(3);
            haspSegments.Add(new LineSegment(new Point(origin.X + 5, origin.Y + 5), true));
            haspSegments.Add(new ArcSegment(new Point(origin.X + 11, origin.Y + 5), new Size(3, 3), 0, false, SweepDirection.Clockwise, true));
            haspSegments.Add(new LineSegment(new Point(origin.X + 11, origin.Y + 6), true));
            PathFigure hasp = new PathFigure(new Point(origin.X + 5, origin.Y + 6), haspSegments, false);   // origin for segments above
            dc.DrawGeometry(null, pnStroke, new PathGeometry(new PathFigure[] { hasp }));

            if (transform != null)
                dc.Pop();
        }

        #endregion



        #region Static Helper Methods

        /// <summary>
        /// Builds a unique identifier, which will identify a particular dimension 
        /// instance for a given component.
        /// </summary>
        /// <param name="dimensionSource"></param>
        /// <param name="dimensionName"></param>
        /// <returns></returns>
        public static string GetDimensionId(IDimensionSource dimensionSource, string dimensionName)
        {
            return (dimensionSource != null) ?
                String.Concat(dimensionSource.Name, "/", dimensionName) : 
                String.Concat("(NULLCOMPONENT)/", dimensionName);
        }

        #endregion



        #region Helper Methods

        public abstract double GetLengthSigned();

        public double GetLength()
        {
            double length = GetLengthSigned();

            //length = Math.Round(length);
            return (_lengthMode == DimensionLengthMode.LengthOnly) ? 
                (Math.Abs(length)) : 
                length;
        }


        public double DisplayLengthToActualLength(double displayLength)
        {
            if(LengthMode == DimensionLengthMode.LengthOnly)
                return Math.Abs(displayLength - (End2Offset - End1Offset));
            else
                return displayLength - (End2Offset - End1Offset);
        }

        protected abstract int GetLengthStepForDisplay(double lengthStep);

        protected void SetIsLockedWithCommand(bool isLocked, BuildingDesignEnvironment environment)
        {
            if (environment == null)
                throw new ArgumentNullException("environment");


            // STEP 1: Attempt to get a reference to the queue
            CommandQueue queue = ((DrawingController != null) && (DrawingController.Environment != null)) ? DrawingController.Environment.CommandQueue : null;

            // STEP 2: Create a command and execute it
            Command command;

            if (isLocked)
            {
                command = new DimensionLockCommand(
                    String.Format("Set {0} {1} dimension lock", new object[] { this.Source.Name, Name }),
                    "",
                    environment,
                    this,
                    PropertySetArgs.UserSpecifiedValue
                );
            }
            else
            {
                command = new DimensionUnLockCommand(
                    String.Format("Set {0} {1} dimension unlock", new object[] { this.Source.Name, Name }),
                    "",
                    environment,
                    this,
                    PropertySetArgs.UserSpecifiedValue
                );
            }

            command.ExecuteInBatch = true;
            command.Execute();

            // STEP 3: If the command was successful, add the command to the undo queue 
            //         (if possible) ELSE display errors
            if ((command.Result & OperationResult.Success) == OperationResult.Success)
            {
                // OPTION 3a: Command was successful. Add to queue (if possible)
                if (queue != null)
                    queue.AddCommand(command);
            }
            else if (command.ResultMessagesCount > 0)
            {
                // OPTION 3b: Command failed! Show error messages to user
                foreach (Message resultMessage in command.ResultMessages)
                {
                    MessageBox.Show(resultMessage.Title + "\n" + resultMessage.Description, "Error", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                }
            }
        }

        protected virtual DimensionRegion GetDimensionRegion(Point mousePosition)
        {
            if (_iconBounds.Contains(mousePosition))
                return DimensionRegion.DimensionLockIcon;

            if (_textBounds.Contains(mousePosition))
                return DimensionRegion.DimensionText;

            return DimensionRegion.DimensionBody;
        }

        #endregion



        #region IInterativeElement Members

        public Cursor GetCursor(Point mousePosition, Tool tool)
        {
            DimensionRegion activeRegion = GetDimensionRegion(mousePosition);
            if ((InteractiveRegions & activeRegion) == activeRegion)
            {
                switch (GetDimensionRegion(mousePosition))
                {
                    case DimensionRegion.DimensionLockIcon:
                        return Cursors.Hand;

                    case DimensionRegion.DimensionText:
                        if (SizingMode == DimensionSizingMode.NONE)
                            return Cursors.Arrow;
                        else
                            return Cursors.IBeam;

                    case DimensionRegion.DimensionDragHandleEnd1:
                    case DimensionRegion.DimensionDragHandleEnd2:
                        if (this.DrawingAxis == DrawingAxis.X)
                            return Cursors.SizeWE;
                        else if (this.DrawingAxis == DrawingAxis.Y)
                            return Cursors.SizeNS;
                        else
                            return Cursors.SizeAll;

                    default:
                        return Cursors.Arrow;
                }
            }
            else
                return Cursors.Arrow;
        }

        public void OnMouseDown(MouseButtonEventArgs e, Tool tool, ref bool handled)
        {
            // STEP 1: Get a reference to the drawing canvas that this dimension 
            //         is hosted by
            DrawingCanvas canvas = GetDrawingCanvas();
            if (canvas == null)
                return;

            // STEP 2: FLAG that the button is down
            _mouseDownTargetRegion = GetDimensionRegion(e.GetPosition(canvas));

            //Debug.Print("Mouse Down Region =" + _mouseDownTargetRegion.ToString());
        }

        public virtual void OnMouseUp(MouseButtonEventArgs e, Tool tool, ref bool handled)
        {
            // Reset the tool's clamped drawing element
            tool.ReleaseInputCapture(this);

            // Respond to click
            ProcessDimensionRegionOnMouseUp(_mouseDownTargetRegion, tool, ref handled);

            // Clear region flag
            _mouseDownTargetRegion = DimensionRegion.NONE;
        }

        public virtual void OnMouseMove(MouseEventArgs e, Tool tool, ref bool handled)
        {
            //DO NOTHING
        }

        protected virtual void ProcessDimensionRegionOnMouseUp(DimensionRegion region, Tool tool, ref bool handled)
        {
            _activeTool = tool;

            switch (region)
            {
                // Dimension Lock Toggle (click on Dimension Lock Icon)
                case DimensionRegion.DimensionLockIcon:
                    if ((InteractiveRegions & DimensionRegion.DimensionLockIcon) == DimensionRegion.DimensionLockIcon)
                    {
                        // User clicked the lock icon. Toggle locked status
                        SetIsLockedWithCommand(!this.IsDimensionLocked, tool.Environment);
                    }
                    break;

                // Dimension length set with textbox (click on Dimension Text)
                case DimensionRegion.DimensionText:
                    if ((InteractiveRegions & DimensionRegion.DimensionText) == DimensionRegion.DimensionText)
                    {
                        // User clicked the dimension size. Open text input
                        OpenTextInput();

                        ISelectionSource selectionTool = tool as ISelectionSource;

                        if (selectionTool != null)
                        {
                            // TODO: Replace this DIRTY HACK with something architecturally cleaner!
                            GridDimension gdim = this as GridDimension;
                            if ((gdim != null) && gdim.IsDimensionLockedImplicitly)      // NOTE: Current IsLockedImplicitly method is really "Is Locked Functionally". A method to determine whether a dimension is locked implicitly (regardless of whether that dimension iteself is locked) is required.
                            {
                                AssistantContent content = new AssistantContent(
                                    "Linked Dimensions Locked",
                                    "This dimension cannot be modified because other, linked, dimensions are locked.\n\nIn order to resize this dimension you must unlock the dimensions that prevent it from moving.",
                                    null,
                                    AssistantContentStyle.Error,
                                    false
                                );
                                tool.ExternalAssistantContentSet(content, AssistantContentPriority.Required);
                                _textEntryControl.DrawingControlFinished += new DimensionDrawingControlFinishedHandler(_textEntryControl_DrawingControlFinished);
                                break;
                            }

                            if ((this is GridlineGrapple) || LengthMinimumSet || LengthMaximumSet)
                            {
                                DimensionSetOptions options = new DimensionSetOptions(this, tool);
                                AssistantContent content = new AssistantContent(
                                    "Set Dimension Length",
                                    "",//_dimension.Name.ToString()
                                    options
                                );

                                _textEntryControl.DrawingControlFinished += new DimensionDrawingControlFinishedHandler(options.HandleTextEntryControlFinished);
                                //selectionTool.SelectionChanged += new SelectionChangedHandler(_options.HandleToolSelectionChanged);
                                tool.ExternalAssistantContentSet(content, AssistantContentPriority.Required);
                            }
                        }
                    }
                    break;
            }
        }

        void _textEntryControl_DrawingControlFinished(DimensionDrawingControl sender)
        {
            if (_activeTool != null)
                _activeTool.ResetDefaultAssistantContent();
        }

        public void OnMouseLeave(MouseEventArgs e, Tool tool, ref bool handled)
        {
            // Do Nothing
        }

        public void OnMouseEnter(MouseEventArgs e, Tool tool, ref bool handled)
        {
            // Do Nothing
        }

        public void OnKeyDown(KeyEventArgs e, Tool tool, ref bool handled)
        {
            // Do Nothing
        }

        public void OnKeyUp(KeyEventArgs e, Tool tool, ref bool handled)
        {
            // Do Nothing
        }

        public void OnGotFocus(Tool tool)
        {
            // Do Nothing
        }

        public void OnLostFocus(Tool tool)
        {
            // Do Nothing
        }

        #endregion

        public int CompareTo(DimensionBase other)
        {
            if (other.Axis != this.Axis)
                throw new InvalidOperationException("Cannot compare dimension instances because they are on different axes");

            // STEP 1: Test lower coordinates
                int result = this.LowerCoordinate.CompareToModelDimension(other.LowerCoordinate);

            // STEP 2: If lower coordinates are equal, then dimensions are ordered on 
            //         their upper coordinate
                if (result == 0)
                    result = this.UpperCoordinate.CompareToModelDimension(other.UpperCoordinate);

            // RETURN: Comparison
            return result;
        }
    }
}




//public bool CanFitTextAndIconBeforeEnd1(DrawingController drawingController, DimensionBase initiatingDim)
//{
//    DrawingAxis drawingDir = drawingController.ToDrawingAxis(_direction);
//    if (!_prevNeighbourSet)
//        PrevNeighbour = FindPrevNeighbour(drawingController, drawingDir, this);

//    if (_prevNeighbour == null)
//    {
//        return true;
//    }
//    else if (_prevNeighbour == initiatingDim)
//    {
//        //To prevent infinite loop/ stack over flow, we always give priority to the more 'previous' dimension.
//        //If we reach this condition, we can deduct:
//        //- the current dimension text/icon is too wide for it's own gap
//        //- the initiatingDim is the current dim's previous neighbour and it's layout has yet to be done (because it was relying on us to finish first)
//        //- the prev neighbour/ initiatingDim is known to be too small to fit in it's own gap or before it's end 1 side.
//        //- we may still be able to fit both our own and prev neighbour's text/icon if there is a wide enough gap between us
//        //- but we can't rely on the prev neighbour's layout data (cause it's dont done yet, and if we do call it, an infinite loop will occour)
//        //- because we are the 'next' dimension, we need to yield to the initiatingDim's priority

//        double neighbourLimit = 0;
//        double thisLimit = 0;
//        double gap = 0;
//        switch (drawingDir)
//        {
//            case DrawingAxis.X:
//                thisLimit = Math.Min(_ptEnd1.X, _ptEnd2.X);
//                neighbourLimit = Math.Max(_prevNeighbour._ptEnd1.X, _prevNeighbour._ptEnd2.X);
//                gap = thisLimit - neighbourLimit;
//                break;

//            case DrawingAxis.Y:
//                thisLimit = Math.Max(_ptEnd1.Y, _ptEnd2.Y);
//                neighbourLimit = Math.Min(_prevNeighbour._ptEnd1.Y, _prevNeighbour._ptEnd2.Y);
//                gap = neighbourLimit - thisLimit;
//                break;

//            default:
//                // Unsupported dimension direction (and dimension would be 
//                // invisible anyway)
//                break;
//        }

//        if (gap >= _iconTextCombinedWidth + _prevNeighbour.TextIconCombinedWidth)
//            return true;
//        else
//            return false;
//    }
//    else
//    {
//        //Get the text/icon bounding Rect of the neighbour
//        Rect neighbourTextAndIconBoundingBox = _prevNeighbour.GetTextAndIconBoundingBox(drawingController, _drawingControllerViewInfo, this);

//        double neighbourLimit = 0;
//        double thisLimit = 0;
//        double gap = 0;
//        switch (drawingDir)
//        {
//            case DrawingAxis.X:
//                thisLimit = Math.Min(_ptEnd1.X, _ptEnd2.X);
//                //If the previous neighbour has to place ITS icon/text before it's End1, that means we should not make incursing into it's
//                //space at all, hence the limit here is the neighbour's End2
//                if (_prevNeighbour.IconTextPlacement == DimensionIconTextPlacement.Previous)
//                    neighbourLimit = Math.Max(_prevNeighbour._ptEnd1.X, _prevNeighbour._ptEnd2.X);             
//                else
//                    neighbourLimit = neighbourTextAndIconBoundingBox.Right;

//                gap = thisLimit - neighbourLimit;
//                break;

//            case DrawingAxis.Y:
//                thisLimit = Math.Max(_ptEnd1.Y, _ptEnd2.Y);
//                if (_prevNeighbour.IconTextPlacement == DimensionIconTextPlacement.Previous)
//                    neighbourLimit = Math.Min(_prevNeighbour._ptEnd1.Y, _prevNeighbour._ptEnd2.Y);    
//                else
//                    neighbourLimit = neighbourTextAndIconBoundingBox.Top;

//                gap = neighbourLimit - thisLimit;
//                break;

//            default:
//                // Unsupported dimension direction (and dimension would be 
//                // invisible anyway)
//                break;
//        }

//        if (gap > _iconTextCombinedWidth)
//            return true;
//        else
//            return false;
//    }
//}

//public bool CanFitTextAndIconAfterEnd2(DrawingController drawingController, DimensionBase initiatingDim)
//{
//    DrawingAxis drawingDir = drawingController.ToDrawingAxis(_direction);
//    if (!_nextNeighbourSet)
//        NextNeighbour = FindNextNeighbour(drawingController, drawingDir, this);

//    if (_nextNeighbour == null)
//    {
//        return true;
//    }
//    else if (_nextNeighbour == initiatingDim)
//    {
//        //To prevent infinite loop/ stack over flow, we always give priority to the more 'previous' dimension.
//        //If we reach this condition, we can deduct:
//        //- the current dimension text/icon is too wide for it's own gap
//        //- it's also too wide for placing just before end1
//        //- the initiatingDim is the current dim's next neighbour and it's layout has yet to be done (because it was relying on us to finish first)
//        //- the next neighbour/ initiatingDim is known to be too small to fit in it's own gap
//        //- we may still be able to fit both our own and next neighbour's text/icon if there is a wide enough gap between us
//        //- but we can't rely on the next neighbour's layout data (cause it's dont done yet, and if we do call it, an infinite loop will occour)
//        //- because we are the 'previous' dimension compared to the initiating dimension, we get the priority to place our text/icon first

//        double neighbourLimit = 0;
//        double thisLimit = 0;
//        double gap = 0;
//        switch (drawingDir)
//        {
//            case DrawingAxis.X:
//                thisLimit = Math.Max(_ptEnd1.X, _ptEnd2.X);
//                neighbourLimit = Math.Min(_prevNeighbour._ptEnd1.X, _prevNeighbour._ptEnd2.X);
//                gap = neighbourLimit - thisLimit;
//                break;

//            case DrawingAxis.Y:
//                thisLimit = Math.Min(_ptEnd1.Y, _ptEnd2.Y);
//                neighbourLimit = Math.Max(_prevNeighbour._ptEnd1.Y, _prevNeighbour._ptEnd2.Y);
//                gap = thisLimit - neighbourLimit;
//                break;

//            default:
//                // Unsupported dimension direction (and dimension would be 
//                // invisible anyway)
//                break;
//        }

//        if (gap >= _iconTextCombinedWidth)
//            return true;
//        else
//            return false;
//    }
//    else
//    {
//        //Get the text/icon bounding Rect of the neighbour
//        Rect neighbourTextAndIconBoundingBox = _nextNeighbour.GetTextAndIconBoundingBox(drawingController, _drawingControllerViewInfo, this);

//        double neighbourLimit = 0;
//        double thisLimit = 0;
//        double gap = 0;
//        switch (drawingDir)
//        {
//            case DrawingAxis.X:
//                thisLimit = Math.Max(_ptEnd1.X, _ptEnd2.X);
//                //If the next neighbour has to place ITS icon/text after it's End2, that means we should not make incursion into it's
//                //space at all, hence the limit here is the neighbour's End1
//                if (_nextNeighbour.IconTextPlacement == DimensionIconTextPlacement.Next)
//                    neighbourLimit = Math.Min(_nextNeighbour._ptEnd1.X, _nextNeighbour._ptEnd2.X);
//                else
//                    neighbourLimit = neighbourTextAndIconBoundingBox.Left;

//                gap = neighbourLimit - thisLimit;
//                break;

//            case DrawingAxis.Y:
//                thisLimit = Math.Min(_ptEnd1.Y, _ptEnd2.Y);
//                if (_nextNeighbour.IconTextPlacement == DimensionIconTextPlacement.Next)
//                    neighbourLimit = Math.Max(_nextNeighbour._ptEnd1.Y, _nextNeighbour._ptEnd2.Y);
//                else
//                    neighbourLimit = neighbourTextAndIconBoundingBox.Bottom;

//                gap = thisLimit - neighbourLimit;
//                break;

//            default:
//                // Unsupported dimension direction (and dimension would be 
//                // invisible anyway)
//                break;
//        }

//        if (gap > _iconTextCombinedWidth)
//            return true;
//        else
//            return false;
//    }
//}

//private DimensionBase FindPrevNeighbour(DrawingController drawingController, DrawingAxis drawingDirection, DimensionBase initiatingDim)
//{
//    Point ptDimEnd1;
//    Point ptDimEnd2;

//    DimensionBase neighbour = null;
//    bool found = false;
//    foreach(DimensionBase dim in _tier.Dimensions)
//    {
//        if (dim != this && dim is GridDimension)    //TODO: do we need to consider grapples ont eh same tier?
//        {
//            ptDimEnd1 = dim.GetEnd1Point(drawingController);
//            ptDimEnd2 = dim.GetEnd2Point(drawingController);

//            double closest = double.MinValue;
//            double thisEnd = 0;
//            double dimEnd = 0;

//            switch (drawingDirection)
//            {
//                case DrawingAxis.X:
//                    thisEnd = Math.Min(_ptEnd1.X, _ptEnd2.X);
//                    dimEnd = Math.Max(ptDimEnd1.X, ptDimEnd2.X);
//                    if (Math.Round(dimEnd, 2) == Math.Round(thisEnd, 2))
//                    {
//                        neighbour = dim;
//                        found = true;
//                    }
//                    else if (dimEnd < thisEnd)
//                    {
//                        if (dimEnd > closest)
//                        {
//                            closest = dimEnd;
//                            neighbour = dim;
//                        }
//                    }
//                    break;

//                case DrawingAxis.Y:
//                    thisEnd = Math.Max(_ptEnd1.Y, _ptEnd2.Y);
//                    dimEnd = Math.Min(ptDimEnd1.Y, ptDimEnd2.Y);
//                    if (Math.Round(dimEnd, 2) == Math.Round(thisEnd, 2))
//                    {
//                        neighbour = dim;
//                        found = true;
//                    }
//                    else if (dimEnd > thisEnd)
//                    {
//                        if (dimEnd < closest)
//                        {
//                            closest = dimEnd;
//                            neighbour = dim;
//                        }
//                    }
//                    break;

//                default:
//                    throw new Exception("Invalid DrawingAxis");
//            }
//        }

//        if (found)
//            break;
//    }

//    if (initiatingDim == neighbour)
//        throw new Exception("");

//    if (neighbour != null)
//        neighbour.NextNeighbour = initiatingDim;            

//    return neighbour;
//}

//private DimensionBase FindNextNeighbour(DrawingController drawingController, DrawingAxis drawingDirection, DimensionBase initiatingDim)
//{
//    Point ptDimEnd1;
//    Point ptDimEnd2;

//    DimensionBase neighbour = null;
//    bool found = false;
//    foreach (DimensionBase dim in _tier.Dimensions)
//    {
//        if (dim != this)
//        {
//            ptDimEnd1 = dim.GetEnd1Point(drawingController);
//            ptDimEnd2 = dim.GetEnd2Point(drawingController);

//            double closest = double.MaxValue;
//            double thisEnd = 0;
//            double dimEnd = 0;

//            switch (drawingDirection)
//            {
//                case DrawingAxis.X:
//                    thisEnd = Math.Max(_ptEnd1.X, _ptEnd2.X);
//                    dimEnd = Math.Min(ptDimEnd1.X, ptDimEnd2.X);
//                    if (Math.Round(thisEnd, 2) == Math.Round(dimEnd, 2))
//                    {
//                        neighbour = dim;
//                        found = true;
//                    }
//                    else if (dimEnd > thisEnd)
//                    {
//                        if (dimEnd < closest)
//                        {
//                            closest = dimEnd;
//                            neighbour = dim;
//                        }
//                    }
//                    break;

//                case DrawingAxis.Y:
//                    thisEnd = Math.Min(_ptEnd1.Y, _ptEnd2.Y);
//                    dimEnd = Math.Max(ptDimEnd1.Y, ptDimEnd2.Y);
//                    if (Math.Round(thisEnd, 2) == Math.Round(dimEnd, 2))
//                    {
//                        neighbour = dim;
//                        found = true;
//                    }
//                    else if (dimEnd < thisEnd)
//                    {
//                        if (dimEnd > closest)
//                        {
//                            closest = dimEnd;
//                            neighbour = dim;
//                        }
//                    }
//                    break;

//                default:
//                    throw new Exception("Invalid DrawingAxis");
//            }

//        }

//        if (found)
//            break;
//    }

//    if (initiatingDim == neighbour)
//        throw new Exception("");

//    if (neighbour != null)
//        neighbour.PrevNeighbour = initiatingDim;

//    return neighbour;
//}