using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.WindCode;

namespace ForeSite.Designer.BuildingModel
{
    public abstract class PositionCandidate : IComparable<PositionCandidate>
    {
        private Building _building;

        protected PositionCandidate(Building building, ModelAxis positionAxis)
        {
            this.Building = building;
            this.PositionAxis = positionAxis;
            
            this._positionIsMovable = true;
            this._positionIsFixedFraming = false;
            this._positionIsOptional = false;
            this.PositionIsDimensionable = true;
        }


        #region Instance Members

        public Building Building
        {
            get { return _building; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "PositionCandidate.Building must not be null");
                _building = value;
            }
        }

        /// <summary>
        /// Allows an arbitrary piece of data to be associated with the candidate
        /// </summary>
        public string Tag { get; set; }

        /// <summary>
        /// Performs a case-insensitive match against the candidate's tag
        /// </summary>
        /// <param name="tag"></param>
        /// <returns></returns>
        public bool TagEquals(string tag)
        {
            return String.Equals(this.Tag, tag, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Gets the axis on which the position coordinate is placed. This 
        /// can only be set via the constructor.
        /// </summary>
        public ModelAxis PositionAxis { get; private set; }


        /// <summary>
        /// Gets the coordinates spanned by this position
        /// </summary>
        public ModelSpan PositionSpan
        {
            get
            {
                return new ModelSpan(
                    this.PositionAxis, 
                    this.PositionCoordinate - this.PositionSpanLowerPadding, 
                    this.PositionCoordinate + this.PositionSpanUpperPadding
                );
            }
        }

        /// <summary>
        /// Gets the upper or lower position span offset based on a specified 
        /// direction along the position axis.
        /// </summary>
        /// <param name="direction"></param>
        /// <returns></returns>
        public double GetPositionSpanPadding(ModelAxisIncrement direction)
        {
            switch (direction)
            {
                case ModelAxisIncrement.Up:
                    return this.PositionSpanUpperPadding;
                    
                case ModelAxisIncrement.Down:
                    return this.PositionSpanLowerPadding;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        /// <summary>
        /// Gets or sets the distance that the position candidate's span 
        /// extends below the "coordinate". Positive values move 
        /// down the axis "away/outward" from the position coordinate.
        /// </summary>
        public double PositionSpanLowerPadding { get; set; }

        /// <summary>
        /// Gets or sets the distance that the position candidate's span 
        /// extends above the "coordinate". Positive values move up the axis
        /// "away/outward" from the position coordinate
        /// </summary>
        public double PositionSpanUpperPadding { get; set; }


        /// <summary>
        /// Gets or sets the absolute coordinate of the position candidate
        /// </summary>
        public virtual double PositionCoordinate { get; set; }

        /// <summary>
        /// Overall range of movement allowable based on spacing restrictions 
        /// and hard position range "constraint"
        /// </summary>
        public ModelSpanCollection PositionRangesAllowable { get; set; }

        /// <summary>
        /// Represents a hard constraint on position (due to fixed, immovable 
        /// objects). This is not refreshed like the PositionRangeAllowable property is.
        /// </summary>
        public ModelSpan PositionRangeConstraint { get; set; }


        /// <summary>
        /// Gets or sets a range considered "optimal" for the position (whereby the 
        /// smallest number of candidates will be required either side of the 
        /// candidate in order to satisfy maximum spacing limits)
        /// </summary>
        public ModelSpan PositionRangeOptimal { get; set; }


        /// <summary>
        /// Returns TRUE if the position candidate is allowed to be repositioned
        /// </summary>
        public virtual bool PositionIsMovable
        {
            get { return _positionIsMovable; }
            set
            {
                _positionIsMovable = value;

                if (this._positionIsMovable)
                {
                    this.PositionIsFixedFraming = false;
                }
            }
        }
        private bool _positionIsMovable;



        /// <summary>
        /// Gets or sets whether a position is optional and may be removed 
        /// provided the proximity of neighbouring position candidates on 
        /// either side allows.
        /// </summary>
        public virtual bool PositionIsOptional
        {
            get { return _positionIsOptional; }
            set { _positionIsOptional = value; }
        }
        private bool _positionIsOptional;


        /// <summary>
        /// Gets or sets whether the position is dimensionable on framing diagrams. 
        /// Certain types of "fixed framing" positions should not be labelled (e.g. 
        /// rafters on wall framing diagrams).
        /// </summary>
        public bool PositionIsDimensionable { get; set; }

        /// <summary>
        /// Specifies whether this is a position that does not actually represent 
        /// a position candidate, but is another structural member that serves the 
        /// function of a position candidate (girt/mullion etc depending on the 
        /// implementation). 
        /// 
        /// Examples of fixed framing are columns, awning columns, mullions at 
        /// wall corners, rafters (for girts) etc.
        /// </summary>
        public bool PositionIsFixedFraming
        {
            get { return _positionIsFixedFraming; }
            set
            {
                _positionIsFixedFraming = value;

                if (_positionIsFixedFraming)
                {
                    this.PositionIsMovable = false;
                    this.PositionIsDimensionable = false;
                }
            }
        }
        private bool _positionIsFixedFraming;


        //public PositionCandidate NextFixedCandidate { get; set; }

        //public PositionCandidate PreviousFixedCandidate { get; set; }


        #region Implementation of IComparable<in PositionCandidate>

        /// <summary>
        /// Compares the current object with another object of the same type.
        /// </summary>
        /// <returns>
        /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public int CompareTo(PositionCandidate other)
        {
            if (other == null)
                return 1;

            return this.PositionCoordinate.CompareTo(other.PositionCoordinate);
        }

        #endregion


        #endregion // Instance Members

    }
}
