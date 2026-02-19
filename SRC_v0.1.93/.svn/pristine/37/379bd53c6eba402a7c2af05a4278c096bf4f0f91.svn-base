using System;
using System.Collections;
using System.ComponentModel;
using System.Diagnostics;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows;
using System.Windows.Media;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;


namespace ForeSite.Designer.BuildingModel
{
    #region Supporting Types

    public struct SectionComponentSpan : IComparable<SectionComponentSpan>
    {
        #region Constructors

        public SectionComponentSpan(SectionComponent section, ModelAxis spanAxis) 
            : this()
        {
            this.Section = section;
            this.Span = section.GetSpan(spanAxis);
        }


        public SectionComponentSpan(SectionComponent section, ModelSpan span) 
            : this()
        {
            this.Section = section;
            this.Span = span;
        }

        #endregion // Constructors


        #region Properties

        public SectionComponent Section { get; private set; }

        public ModelSpan Span { get; private set; }

        #endregion // Properties

        #region Implementation of IComparable<in SectionComponentSpan>

        /// <summary>
        /// Compares the current object with another object of the same type.
        /// </summary>
        /// <returns>
        /// A value that indicates the relative order of the objects being compared. The return value has the following meanings: Value Meaning Less than zero This object is less than the <paramref name="other"/> parameter.Zero This object is equal to <paramref name="other"/>. Greater than zero This object is greater than <paramref name="other"/>. 
        /// </returns>
        /// <param name="other">An object to compare with this object.</param>
        public int CompareTo(SectionComponentSpan other)
        {
            return this.Span.CompareTo(other.Span);
        }

        #endregion
    }


    public struct SectionOverlapDetail
    {
        #region Constructors

        public SectionOverlapDetail(ModelAxisDirection direction, SectionComponent section, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
            : this()
        {
            this.Section = section;
            this.Intersection = section.GetOverlapBounds(direction, section, tolerance, toleranceMode);
        }


        public SectionOverlapDetail(SectionComponent section, ModelRect intersection)
            : this()
        {
            this.Section = section;
            this.Intersection = intersection;
        }

        #endregion // Constructors


        #region Properties

        public SectionComponent Section { get; private set; }

        public ModelRect Intersection { get; private set; }

        #endregion // Properties
    }

    /// <summary>
    /// Sorts/Compares SectionOverlapDetails instances along a specified axis
    /// </summary>
    public sealed class SectionOverlapDetailAxisComparer : IComparer<SectionOverlapDetail>
    {
        public SectionOverlapDetailAxisComparer(ModelAxis axis)
        {
            this.Axis = axis;
        }

        public ModelAxis Axis { get; private set; }

        #region Implementation of IComparer<in SectionOverlapDetail>

        /// <summary>
        /// Compares two objects and returns a value indicating whether one is less than, equal to, or greater than the other.
        /// </summary>
        /// <returns>
        /// A signed integer that indicates the relative values of <paramref name="x"/> and <paramref name="y"/>, as shown in the following table.Value Meaning Less than zero<paramref name="x"/> is less than <paramref name="y"/>.Zero<paramref name="x"/> equals <paramref name="y"/>.Greater than zero<paramref name="x"/> is greater than <paramref name="y"/>.
        /// </returns>
        /// <param name="x">The first object to compare.</param><param name="y">The second object to compare.</param>
        public int Compare(SectionOverlapDetail x, SectionOverlapDetail y)
        {
            var xSpan = x.Intersection.GetSpan(this.Axis);
            var ySpan = y.Intersection.GetSpan(this.Axis);

            return xSpan.CompareTo(ySpan);
        }

        #endregion
    }



    public class SectionComponentComparer : IComparer<SectionComponent>
    {
        public SectionComponentComparer(ModelAxis axis)
        {
            this.Axis = axis;
        }


        private ModelAxis _axis;
        public ModelAxis Axis
        {
            get { return _axis; }
            set
            {
                if (!value.IsSingleAxis())
                    throw new ArgumentOutOfRangeException("value", "Axis must refer to a valid single axis");

                _axis = value;
            }
        }

        #region Implementation of IComparer<in SectionComponent>

        /// <summary>
        /// Compares two objects and returns a value indicating whether one is less than, equal to, or greater than the other.
        /// </summary>
        /// <returns>
        /// A signed integer that indicates the relative values of <paramref name="x"/> and <paramref name="y"/>, as shown in the following table.
        /// 
        /// Value Meaning Less than zero<paramref name="x"/> is less than <paramref name="y"/>.
        /// Zero<paramref name="x"/> equals <paramref name="y"/>.
        /// Greater than zero<paramref name="x"/> is greater than <paramref name="y"/>.
        /// </returns>
        /// <param name="x">The first object to compare.</param><param name="y">The second object to compare.</param>
        public int Compare(SectionComponent x, SectionComponent y)
        {
            var lowerDirection = this.Axis.GetDirection(ModelAxisIncrement.Down);
            var xMinAxisCoord = x.GetCoordinate(lowerDirection);
            var yMinAxisCoord = y.GetCoordinate(lowerDirection);

            if (xMinAxisCoord.IsEqualToModelDimension(yMinAxisCoord))
            {
                var upperDirection = this.Axis.GetDirection(ModelAxisIncrement.Up);
                var xMaxAxisCoord = x.GetCoordinate(upperDirection);
                var yMaxAxisCoord = y.GetCoordinate(upperDirection);

                if (xMaxAxisCoord.IsEqualToModelDimension(yMaxAxisCoord))
                    return 0;

                return (xMaxAxisCoord > yMaxAxisCoord) ? 1 : -1;
            } 

            return (xMinAxisCoord > yMinAxisCoord) ? 1 : -1;
        }

        #endregion
    }

    public class SectionComponentAnchor : ICloneable
    {        
        private ComponentReferenceByName _componentRef;
        private Component _component;
        private bool _referenceByName = false;



        #region Constructors

        protected SectionComponentAnchor(Component component, bool referenceByName)
        {
            _referenceByName = referenceByName;

            if (_referenceByName)
                _componentRef = new ComponentReferenceByName(component);
            else
                _component = component;
        }

        protected SectionComponentAnchor(IEntityNamespace nameSpace, string name, bool referenceByName)
        {
            _referenceByName = referenceByName;

            if (_referenceByName)
                _componentRef = new ComponentReferenceByName(nameSpace, name);
            else
                _component = nameSpace.GetEntityByName(name) as Component;
        }

        /// <summary>
        /// Initialises a new section component anchor
        /// </summary>
        /// <param name="component">Specifies the component that the anchor will be aligned to</param>
        /// <param name="alignment">Specifies which "edge" of the component this achor will be aligned to.</param>
        /// <param name="offset">Specifies a distance (along the X or Z axis, depending on the alignment) that the 
        /// anchor will be offset from the component's edge. Negative or positive values are allowed and 
        /// direction is relative to the axis coordinates</param>
        /// <param name="referenceByName"><para>
        /// Specifies whether a "hard" object reference is held to the component -- or whether the component's name 
        /// only is stored. 
        /// </para>
        /// <para>
        /// Name references are useful for when the component anchor will be stored in a command queue and the 
        /// existence of the current Component instance cannot be guaranteed (such as when components are being 
        /// destroyed and re-created through undo/redo operations).
        /// </para>
        /// <para>Set this to TRUE to store a name-only reference. Set to FALSE to store a hard-link to the component</para>
        /// </param>
        public SectionComponentAnchor(Component component, ModelAxisDirection alignment, double offset, bool referenceByName)
            : this(component, referenceByName)
        {
            Alignment = alignment;
            Offset = offset;
        }

        /// <summary>
        /// Initialises a new section component anchor, using a name-based reference
        /// </summary>
        /// <param name="nameSpace"></param>
        /// <param name="name"></param>
        /// <param name="alignment"></param>
        /// <param name="offset">Specifies a distance (along the X or Z axis, depending on the alignment) that the 
        /// anchor will be offset from the component's edge. Negative or positive values are allowed and 
        /// direction is relative to the axis coordinates
        /// </param>
        /// <param name="referenceByName"><para>
        /// Specifies whether a "hard" object reference is held to the component -- or whether the component's name 
        /// only is stored. If a hard object reference is requested then the specified namespace/name pair will be 
        /// resolved to a current object reference.
        /// </para>
        /// <para>
        /// Name references are useful for when the component anchor will be stored in a command queue and the 
        /// existence of the current Component instance cannot be guaranteed (such as when components are being 
        /// destroyed and re-created through undo/redo operations).
        /// </para>
        /// <para>Set this to TRUE to store a name-only reference. Set to FALSE to store a hard-link to the component</para>
        /// </param>
        public SectionComponentAnchor(IEntityNamespace nameSpace, string name, ModelAxisDirection alignment, double offset, bool referenceByName)
            : this(nameSpace, name, referenceByName)
        {
            Alignment = alignment;
            Offset = offset;
        }


        #endregion



        #region Public Properties

        /// <summary>
        /// Gets or sets the edge of the referenced component that the 
        /// anchor will be aligned to
        /// </summary>
        public ModelAxisDirection Alignment { get; set; }


        /// <summary>
        /// Gets or sets a distance that the anchor will be offset from 
        /// the specified edge of the referenced component
        /// </summary>
        public double Offset { get; set; }


        /// <summary>
        /// Controls whether the component reference is held as a hard 
        /// object link (to a specific instance of the component) - or as 
        /// a name reference, which will return the current instance of 
        /// the component (if any)
        /// </summary>
        public bool ReferenceByName
        {
            get { return _referenceByName; }
            set
            {
                if (_referenceByName == value)
                    return;

                if (value)
                {
                    // We are switching to name-based reference
                    _componentRef = new ComponentReferenceByName(_component);
                    _component = null;
                }
                else
                {
                    // We are switching to a hard reference
                    _component = _componentRef.Component;
                }

            }
        }

        /// <summary>
        /// Gets or sets the referenced component. Depending on the ReferenceByName property, this 
        /// reference may be stored as a hard (object) link, or just the component name may be 
        /// stored.
        /// <seealso cref="ReferenceByName"/>
        /// </summary>
        public Component Component
        {
            get {
                return (_referenceByName)
                    ? _componentRef.Component       // We are holding a "loose" name-based reference
                    : _component;                   // We are holding a "hard" object reference
            }
            set
            {
                var valueIAnchor = value as IAnchor;
                if (value != null && valueIAnchor == null)
                {
                    throw new ArgumentException(String.Format("Component \"{0}\" cannot be used as an anchor, because it does not implement the IAnchor interface", value.GetNameOrIdentity()), "value");
                }

                if (_referenceByName)
                {
                    // We are holding a "loose" name-based reference
                    _componentRef = new ComponentReferenceByName(value);
                }
                else
                {
                    // We are holding a "hard" object reference
                    _component = value;
                }
            }

        }

        #endregion



        public double GetCoordinate()
        {
            switch (Alignment)
            {
                case ModelAxisDirection.Left:
                    return ((IAnchor) Component).GetAnchorCoordinate(ModelAxisDirection.Left);

                case ModelAxisDirection.Right:
                    return ((IAnchor) Component).GetAnchorCoordinate(ModelAxisDirection.Right);

                case ModelAxisDirection.Front:
                    return ((IAnchor) Component).GetAnchorCoordinate(ModelAxisDirection.Front);

                case ModelAxisDirection.Rear:
                    return ((IAnchor) Component).GetAnchorCoordinate(ModelAxisDirection.Rear);

                case ModelAxisDirection.Top:
                    return ((IAnchor) Component).GetAnchorCoordinate(ModelAxisDirection.Top);

                case ModelAxisDirection.Bottom:
                    return ((IAnchor) Component).GetAnchorCoordinate(ModelAxisDirection.Bottom);


                default:
                    throw new Exception("Invalid Alignment in Section Component Anchor");
            }
        }


        public Gridline GetGridline()
        {
            switch (Alignment)
            {
                case ModelAxisDirection.Left:
                    return ((IAnchor) Component).GetAnchorGridline(ModelAxisDirection.Left);

                case ModelAxisDirection.Right:
                    return ((IAnchor) Component).GetAnchorGridline(ModelAxisDirection.Right);

                case ModelAxisDirection.Front:
                    return ((IAnchor) Component).GetAnchorGridline(ModelAxisDirection.Front);

                case ModelAxisDirection.Rear:
                    return ((IAnchor) Component).GetAnchorGridline(ModelAxisDirection.Rear);

                case ModelAxisDirection.Top:
                    return ((IAnchor) Component).GetAnchorGridline(ModelAxisDirection.Top);

                case ModelAxisDirection.Bottom:
                    return ((IAnchor) Component).GetAnchorGridline(ModelAxisDirection.Bottom);

                default:
                    return null;
            }
        }



        #region ICloneable Members

        public object Clone()
        {
            return Clone(_referenceByName);
        }

        /// <summary>
        /// Clones this object, and optionally modifies the type of reference held 
        /// in the copy.
        /// </summary>
        /// <param name="referenceByName">Sets the ReferenceByName property in the clone object 
        /// (does not affect this object)</param>
        /// <returns></returns>
        public SectionComponentAnchor Clone(bool referenceByName)
        {
            if (_referenceByName)
            {
                // We currently have a name-based reference. Save a little bit of processing by not 
                // resolving the name reference and then re-creating it in the copy
                return new SectionComponentAnchor(_componentRef.Namespace, _componentRef.ComponentName, this.Alignment, this.Offset, referenceByName);
            }
            else
            {
                // Clone the object using our current object reference
                return new SectionComponentAnchor(_component, this.Alignment, this.Offset, referenceByName);
            }
        }

        #endregion


        #region Equality Testing


        public class TargetAndAlignmentEqualityComparer : IEqualityComparer<SectionComponentAnchor>
        {
            #region Implementation of IEqualityComparer<in SectionComponentAnchor>

            /// <summary>
            /// Determines whether the specified objects are equal.
            /// </summary>
            /// <returns>
            /// true if the specified objects are equal; otherwise, false.
            /// </returns>
            /// <param name="x">The first object of type <paramref name="T"/> to compare.</param><param name="y">The second object of type <paramref name="T"/> to compare.</param>
            public bool Equals(SectionComponentAnchor x, SectionComponentAnchor y)
            {
                if (x == null && y == null)
                    return true;

                if (x == null || y == null)
                    return false;

                if (x.Alignment != y.Alignment)
                    return false;

                if (!Entity.EntityReferencesAreEqual(x.Component, y.Component))
                    return false;

                return true;
            }

            /// <summary>
            /// Returns a hash code for the specified object.
            /// </summary>
            /// <returns>
            /// A hash code for the specified object.
            /// </returns>
            /// <param name="obj">The <see cref="T:System.Object"/> for which a hash code is to be returned.</param><exception cref="T:System.ArgumentNullException">The type of <paramref name="obj"/> is a reference type and <paramref name="obj"/> is null.</exception>
            public int GetHashCode(SectionComponentAnchor obj)
            {
                if (obj == null)
                    return 17;

                if (obj.Component == null)
                    return 23;

                return obj.Component.Id.GetHashCode() + (31 * obj.Alignment.GetHashCode());
            }

            #endregion
        }


        public class TargetEqualityComparer : IEqualityComparer<SectionComponentAnchor>
        {
            #region Implementation of IEqualityComparer<in SectionComponentAnchor>

            /// <summary>
            /// Determines whether the specified objects are equal.
            /// </summary>
            /// <returns>
            /// true if the specified objects are equal; otherwise, false.
            /// </returns>
            /// <param name="x">The first object of type <paramref name="T"/> to compare.</param><param name="y">The second object of type <paramref name="T"/> to compare.</param>
            public bool Equals(SectionComponentAnchor x, SectionComponentAnchor y)
            {
                // Treat null components and null anchors as the same
                if (x == null && y == null)
                    return true;
                
                if ((x == null && y.Component == null)
                    || (y == null && x.Component == null))
                    return true;

                // If we get to here then only one anchor can be null and the other must contain a non-null component reference
                if (x == null || y == null)
                    return false;

                return Entity.EntityReferencesAreEqual(x.Component, y.Component);
            }

            /// <summary>
            /// Returns a hash code for the specified object.
            /// </summary>
            /// <returns>
            /// A hash code for the specified object.
            /// </returns>
            /// <param name="obj">The <see cref="T:System.Object"/> for which a hash code is to be returned.</param><exception cref="T:System.ArgumentNullException">The type of <paramref name="obj"/> is a reference type and <paramref name="obj"/> is null.</exception>
            public int GetHashCode(SectionComponentAnchor obj)
            {
                // Treat null components and null anchors as the same
                if (obj == null || obj.Component == null)
                    return 3;

                return obj.Component.Id.GetHashCode();
            }

            #endregion
        }


        #endregion
    }


    public class SectionComponentAnchors : ICloneable
    {
        private static EqualityComparer _targetEqualityComparer;
        public static EqualityComparer TargetEqualityComparer
        {
            get
            {
                return _targetEqualityComparer ?? (_targetEqualityComparer = new EqualityComparer(new SectionComponentAnchor.TargetEqualityComparer()));
            } 
        }

        private static EqualityComparer _targetAndAlignmentEqualityComparer;
        public static EqualityComparer TargetAndAlignmentEqualityComparer
        {
            get
            {
                return _targetAndAlignmentEqualityComparer ?? (_targetAndAlignmentEqualityComparer = new EqualityComparer(new SectionComponentAnchor.TargetAndAlignmentEqualityComparer()));
            }
        }


        public SectionComponentAnchor LeftAnchor { get; set; }
        public SectionComponentAnchor RightAnchor { get; set; }
        public SectionComponentAnchor FrontAnchor { get; set; }
        public SectionComponentAnchor RearAnchor { get; set; }
        public SectionComponentAnchor TopAnchor { get; set; }
        public SectionComponentAnchor BottomAnchor { get; set; }

        public SectionComponentAnchors(SectionComponentAnchor leftAnchor,
            SectionComponentAnchor rightAnchor,
            SectionComponentAnchor frontAnchor,
            SectionComponentAnchor rearAnchor,
            SectionComponentAnchor topAnchor,
            SectionComponentAnchor bottomAnchor)
        {
            LeftAnchor = leftAnchor;
            RightAnchor = rightAnchor;
            FrontAnchor = frontAnchor;
            RearAnchor = rearAnchor;
            TopAnchor = topAnchor;
            BottomAnchor = bottomAnchor;
        }


        /// <summary>
        /// Tests whether these anchors "interfere" with another set of anchors 
        /// (either enclosing them, intersecting with them, or intersecting or abutting them).
        /// </summary>
        /// <param name="anchors"></param>
        /// <param name="testType"></param>
        /// <param name="testMethod">Only ByGridline method is supported. This ignores anchor directions and offsets</param>
        /// <param name="testAxes"></param>
        /// <returns></returns>
        public bool InterferesWithAnchors(SectionComponentAnchors anchors, ComponentInterferenceTestType testType, ComponentInterferenceTestMethod testMethod = ComponentInterferenceTestMethod.ByBoundingGridlines, ModelAxis testAxes = ModelAxis.X | ModelAxis.Y | ModelAxis.Z)
        {
            if (testMethod != ComponentInterferenceTestMethod.ByBoundingGridlines)
                throw new NotSupportedException("Only ByBoundingGridline tests are supported in SectionComponentAnchors.InterferesWithAnchors(...)");

            if ((testAxes & (ModelAxis.Y | ModelAxis.Z | ModelAxis.X)) == ModelAxis.NONE)
                throw new ArgumentException("At least one test axis must be specified", "testAxes");

            bool result = true;
            if (testAxes.HasFlag(ModelAxis.X))
                result &= this.InterferesWithAnchorsOnAxisByGridline(anchors, testType, ModelAxis.X);

            if (testAxes.HasFlag(ModelAxis.Y))
                result &= this.InterferesWithAnchorsOnAxisByGridline(anchors, testType, ModelAxis.Y);

            if (testAxes.HasFlag(ModelAxis.Z))
                result &= this.InterferesWithAnchorsOnAxisByGridline(anchors, testType, ModelAxis.Z);

            return result;
        }


        private bool InterferesWithAnchorsOnAxisByGridline(SectionComponentAnchors anchors, ComponentInterferenceTestType testType, ModelAxis axis)
        {
            // STEP 1: Get gridlines on axis
                var lowerDir = axis.GetDirection(ModelAxisIncrement.Down);
                var upperDir = axis.GetDirection(ModelAxisIncrement.Up);

                var thisLowerGridline = this.GetAnchorGridline(lowerDir);
                var otherLowerGridline = anchors.GetAnchorGridline(lowerDir);

                var thisUpperGridline = this.GetAnchorGridline(upperDir);
                var otherUpperGridline = anchors.GetAnchorGridline(upperDir);

            // Ensure we can determine an interference
                if (thisLowerGridline == null || otherLowerGridline == null || thisUpperGridline == null || otherUpperGridline == null)
                    return false;

            // RETURN: Result of test
            return Component.GetComponentInterferenceByBoundingGridlines(
                testType, 
                thisLowerGridline.Index, 
                thisUpperGridline.Index, 
                otherLowerGridline.Index, 
                otherUpperGridline.Index
            );
        }


        public SectionComponentAnchor GetAnchor(ModelAxisDirection direction)
        {
            switch (direction)
            {
                case ModelAxisDirection.Rear:
                    return this.RearAnchor;
                case ModelAxisDirection.Front:
                    return this.FrontAnchor;
                case ModelAxisDirection.Left:
                    return this.LeftAnchor;
                case ModelAxisDirection.Right:
                    return this.RightAnchor;
                case ModelAxisDirection.Bottom:
                    return this.BottomAnchor;
                case ModelAxisDirection.Top:
                    return this.TopAnchor;
                default:
                    throw new ArgumentOutOfRangeException("direction", "Direction must be front, rear, left, right, top or bottom only.");
            }
        }

        public Gridline GetAnchorGridline(ModelAxisDirection direction)
        {
            var anchorComponentEdge = this.GetAnchorAlignment(direction);
            var anchorComponent = this.GetAnchorComponent(direction) as IAnchor;

            if (anchorComponent == null)
                return null;

            return anchorComponent.GetAnchorGridline(anchorComponentEdge);
        }

        public Component GetAnchorComponent(ModelAxisDirection direction)
        {
            SectionComponentAnchor anchor = GetAnchor(direction);
            return (anchor != null) ? anchor.Component : null;
        }

        public ModelAxisDirection GetAnchorAlignment(ModelAxisDirection direction)
        {
            SectionComponentAnchor anchor = GetAnchor(direction);
            return (anchor != null) ? anchor.Alignment : ModelAxisDirection.NONE;
        }

        public double GetAnchorOffset(ModelAxisDirection direction)
        {
            SectionComponentAnchor anchor = GetAnchor(direction);
            return (anchor != null) ? anchor.Offset : 0.0;
        }

        #region ICloneable Members

        public object Clone()
        {
            return new SectionComponentAnchors(
                (SectionComponentAnchor)LeftAnchor.Clone(),
                (SectionComponentAnchor)RightAnchor.Clone(),
                (SectionComponentAnchor)FrontAnchor.Clone(),
                (SectionComponentAnchor)RearAnchor.Clone(),
                (SectionComponentAnchor)TopAnchor.Clone(),
                (SectionComponentAnchor)BottomAnchor.Clone()
            );
        }

        /// <summary>
        /// Clones this object, and optionally modifies the type of references held 
        /// in the copy.
        /// </summary>
        /// <param name="referenceByName">Sets the ReferenceByName property in the clone 
        /// object's anchors (does not affect this object)</param>
        /// <returns></returns>
        public SectionComponentAnchors Clone(bool referenceByName)
        {
            return new SectionComponentAnchors(
                LeftAnchor != null?  LeftAnchor.Clone(referenceByName) : null,
                RightAnchor != null?  RightAnchor.Clone(referenceByName) : null,
                FrontAnchor != null?  FrontAnchor.Clone(referenceByName) : null,
                RearAnchor != null?  RearAnchor.Clone(referenceByName) : null,
                TopAnchor != null?  TopAnchor.Clone(referenceByName) : null,
                BottomAnchor != null ? BottomAnchor.Clone(referenceByName) : null
            );
        }

        #endregion


        #region Equality Testing

        public class EqualityComparer : IEqualityComparer<SectionComponentAnchors>
        {
            public EqualityComparer(IEqualityComparer<SectionComponentAnchor> anchorEqualityComparer)
            {
                this.AnchorEqualityComparer = anchorEqualityComparer;
            }


            private IEqualityComparer<SectionComponentAnchor> _anchorEqualityComparer;
            protected IEqualityComparer<SectionComponentAnchor> AnchorEqualityComparer
            {
                get { return _anchorEqualityComparer; }
                set
                {
                    if (value == null)
                        throw new ArgumentNullException("anchorEqualityComparer");

                    _anchorEqualityComparer = value;
                }
            }

            #region Implementation of IEqualityComparer<in SectionComponentAnchors>

            /// <summary>
            /// Determines whether the specified objects are equal.
            /// </summary>
            /// <returns>
            /// true if the specified objects are equal; otherwise, false.
            /// </returns>
            /// <param name="x">The first object of type <paramref name="T"/> to compare.</param><param name="y">The second object of type <paramref name="T"/> to compare.</param>
            public bool Equals(SectionComponentAnchors x, SectionComponentAnchors y)
            {
                if (x == null && y == null)
                    return true;

                if (x == null || y == null)
                    return false;

                if (!AnchorEqualityComparer.Equals(x.FrontAnchor, y.FrontAnchor))
                    return false;

                if (!AnchorEqualityComparer.Equals(x.RearAnchor, y.RearAnchor))
                    return false;

                if (!AnchorEqualityComparer.Equals(x.LeftAnchor, y.LeftAnchor))
                    return false;

                if (!AnchorEqualityComparer.Equals(x.RightAnchor, y.RightAnchor))
                    return false;

                if (!AnchorEqualityComparer.Equals(x.TopAnchor, y.TopAnchor))
                    return false;

                if (!AnchorEqualityComparer.Equals(x.BottomAnchor, y.BottomAnchor))
                    return false;

                return true;
            }

            /// <summary>
            /// Returns a hash code for the specified object.
            /// </summary>
            /// <returns>
            /// A hash code for the specified object.
            /// </returns>
            /// <param name="obj">The <see cref="T:System.Object"/> for which a hash code is to be returned.</param><exception cref="T:System.ArgumentNullException">The type of <paramref name="obj"/> is a reference type and <paramref name="obj"/> is null.</exception>
            public int GetHashCode(SectionComponentAnchors obj)
            {
                /* 
                   // OPTION 1 for hashing algorythm - see C# in a nutshell, chapter 6. Works with 2 or more fields
                   int result = 17;    // 17 = prime number "seed"
                   result = result*31 + _domainEID.GetHashCode();      // 31 = another prime number
                   result = result*31 + _name.GetHashCode();
                   return result;
                */
                int result = 3;        // 3 = prime number "seed"
                if (obj != null)
                {
                    result = result * 17 + this.AnchorEqualityComparer.GetHashCode(obj.FrontAnchor);
                    result = result * 17 + this.AnchorEqualityComparer.GetHashCode(obj.RearAnchor);
                    result = result * 17 + this.AnchorEqualityComparer.GetHashCode(obj.LeftAnchor);
                    result = result * 17 + this.AnchorEqualityComparer.GetHashCode(obj.RightAnchor);
                    result = result * 17 + this.AnchorEqualityComparer.GetHashCode(obj.TopAnchor);
                    result = result * 17 + this.AnchorEqualityComparer.GetHashCode(obj.BottomAnchor);
                }

                return result;
            }

            #endregion
        }

        #endregion // Equality Testing


        #region Static Helper Methods

        public static Component GetAnchorComponent(SectionComponentAnchors anchors, ModelAxisDirection direction)
        {
            return (anchors == null) 
                ? null : 
                anchors.GetAnchorComponent(direction);
        }

        public static ModelAxisDirection GetAnchorAlignment(SectionComponentAnchors anchors, ModelAxisDirection direction)
        {
            return (anchors == null)
                ? ModelAxisDirection.NONE 
                : anchors.GetAnchorAlignment(direction);
        }

        public static double GetAnchorOffset(SectionComponentAnchors anchors, ModelAxisDirection direction)
        {
            return (anchors == null)
                ? 0.0 :
                anchors.GetAnchorOffset(direction);
        }

        #endregion
    }



    #endregion // Supporting Types




    public abstract class SectionComponent : DimensionedComponent
    {

        #region Constants

        internal const string C_CLRPROPNAME_LeftAnchorComponent = "LeftAnchorComponent";
        internal const string C_CLRPROPNAME_RightAnchorComponent = "RightAnchorComponent";
        internal const string C_CLRPROPNAME_RearAnchorComponent = "RearAnchorComponent";
        internal const string C_CLRPROPNAME_FrontAnchorComponent = "FrontAnchorComponent";

        internal const string C_CLRPROPNAME_BottomAnchorComponent = "BottomAnchorComponent";
        internal const string C_CLRPROPNAME_TopAnchorComponent = "TopAnchorComponent";


        internal const string C_CLRPROPNAME_LeftAnchorAlignment = "LeftAnchorAlignment";
        internal const string C_CLRPROPNAME_RightAnchorAlignment = "RightAnchorAlignment";
        internal const string C_CLRPROPNAME_RearAnchorAlignment = "RearAnchorAlignment";
        internal const string C_CLRPROPNAME_FrontAnchorAlignment = "FrontAnchorAlignment";

        internal const string C_CLRPROPNAME_BottomAnchorAlignment = "BottomAnchorAlignment";
        internal const string C_CLRPROPNAME_TopAnchorAlignment = "TopAnchorAlignment";


        internal const string C_CLRPROPNAME_LeftAnchorOffset = "LeftAnchorOffset";
        internal const string C_CLRPROPNAME_RightAnchorOffset = "RightAnchorOffset";
        internal const string C_CLRPROPNAME_RearAnchorOffset = "RearAnchorOffset";
        internal const string C_CLRPROPNAME_FrontAnchorOffset = "FrontAnchorOffset";

        internal const string C_CLRPROPNAME_BottomAnchorOffset = "BottomAnchorOffset";
        internal const string C_CLRPROPNAME_TopAnchorOffset = "TopAnchorOffset";


        internal const string C_PROPNAME_LeftAnchorComponent = "SectionComponent.LeftAnchorComponent";
        internal const string C_PROPNAME_RightAnchorComponent = "SectionComponent.RightAnchorComponent";
        internal const string C_PROPNAME_FrontAnchorComponent = "SectionComponent.FrontAnchorComponent";
        internal const string C_PROPNAME_RearAnchorComponent = "SectionComponent.RearAnchorComponent";
        internal const string C_PROPNAME_TopAnchorComponent = "SectionComponent.TopAnchorComponent";
        internal const string C_PROPNAME_BottomAnchorComponent = "SectionComponent.BottomAnchorComponent";

        internal const string C_PROPNAME_LeftAnchorAlignment = "SectionComponent.LeftAnchorAlignment";
        internal const string C_PROPNAME_RightAnchorAlignment = "SectionComponent.RightAnchorAlignment";
        internal const string C_PROPNAME_FrontAnchorAlignment = "SectionComponent.FrontAnchorAlignment";
        internal const string C_PROPNAME_RearAnchorAlignment = "SectionComponent.RearAnchorAlignment";
        internal const string C_PROPNAME_BottomAnchorAlignment = "SectionComponent.BottomAnchorAlignment";
        internal const string C_PROPNAME_TopAnchorAlignment = "SectionComponent.TopAnchorAlignment";

        internal const string C_PROPNAME_LeftAnchorOffset = "SectionComponent.LeftAnchorOffset";
        internal const string C_PROPNAME_RightAnchorOffset = "SectionComponent.RightAnchorOffset";
        internal const string C_PROPNAME_FrontAnchorOffset = "SectionComponent.FrontAnchorOffset";
        internal const string C_PROPNAME_RearAnchorOffset = "SectionComponent.RearAnchorOffset";
        internal const string C_PROPNAME_BottomAnchorOffset = "SectionComponent.BottomAnchorOffset";
        internal const string C_PROPNAME_TopAnchorOffset = "SectionComponent.TopAnchorOffset";

        #endregion

        #region Field Declarations

        private SectionComponentAnchors _anchors;

        private List<SectionComponent> _cachedLeftNeighbours;
        private List<SectionComponent> _cachedRightNeighbours;
        private List<SectionComponent> _cachedFrontNeighbours;
        private List<SectionComponent> _cachedRearNeighbours;
        private List<SectionComponent> _cachedTopNeighbours;
        private List<SectionComponent> _cachedBottomNeighbours;

        private bool _cachedNeighboursValid = false;

        #endregion



        #region Constructors

        protected SectionComponent(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
            // Ensure that a base (empty) set of anchors are defined in order to prevent null reference 
            // exceptions on loading, and cloning
            this._anchors = new SectionComponentAnchors(
                new SectionComponentAnchor(null, ModelAxisDirection.Right, 0, false),        // Left
                new SectionComponentAnchor(null, ModelAxisDirection.Left, 0, false),         // Right
                new SectionComponentAnchor(null, ModelAxisDirection.Rear, 0, false),        // Front
                new SectionComponentAnchor(null, ModelAxisDirection.Front, 0, false),       // Rear
                new SectionComponentAnchor(null, ModelAxisDirection.Bottom, 0, false),      // Top
                new SectionComponentAnchor(null, ModelAxisDirection.Top, 0, false)          // Bottom
            ); 
        }

        #endregion



        #region Public Methods

        /// <summary>
        /// Returns TRUE if any wall(s) are located at the edge of this 
        /// section (partially or fully overlapping the section)
        /// </summary>
        /// <param name="edgeDirection"></param>
        /// <param name="testType"> </param>
        /// <returns></returns>
        public bool IsWallAtEdge(ModelAxisDirection edgeDirection, ComponentInterferenceTestType testType = ComponentInterferenceTestType.IntersectsOrAbutsComponent)
        {
            // Test to see whether one or more walls are located along the 
            // edge of this section (without building a full list of 
            // matching walls)
            return this.FillWallsAtEdge(null, edgeDirection, testType);
        }


        /// <summary>
        /// Returns a list of wall(s) that are located at the edge of this 
        /// section (partially or fully overlapping the section)
        /// </summary>
        /// <param name="edgeDirection"></param>
        /// <param name="testType"> </param>
        /// <returns></returns>
        public IList<Wall> GetWallsAtEdge(ModelAxisDirection edgeDirection, ComponentInterferenceTestType testType = ComponentInterferenceTestType.IntersectsOrAbutsComponent)
        {
            var result = new List<Wall>();
            this.FillWallsAtEdge(result, edgeDirection, testType);

            return result;
        }


        private bool FillWallsAtEdge(List<Wall> resultWalls, ModelAxisDirection edgeDirection, ComponentInterferenceTestType testType)
        {
            // STEP 1: Get axis gridline for walls
                var axisGridline = this.GetAnchorGridline(edgeDirection);

            // STEP 2: get bounding gridlines at 90 degrees to section edge/wall axis gridline
                Gridline lowerBoundGridline;
                Gridline upperBoundGridline;
                this.GetHorizontalEdgeBoundingGridlines(edgeDirection, out lowerBoundGridline, out upperBoundGridline);

            // RETURN: TRUE if any wall(s) along the edge of this section intersect the span 
            //         between the lower and upper bounding gridlines.
            return Wall.FillWallsAlongAxis(this.Building, resultWalls, axisGridline, lowerBoundGridline, upperBoundGridline, testType);
        }

        /// <summary>
        /// Returns the gridlines that bound the specified edge (perpendicular gridlines)
        /// </summary>
        /// <param name="edgeDirection"></param>
        /// <param name="edgeLowerBoundingGridline"></param>
        /// <param name="edgeUpperBoundingGridline"></param>
        public void GetHorizontalEdgeBoundingGridlines(ModelAxisDirection edgeDirection, out Gridline edgeLowerBoundingGridline, out Gridline edgeUpperBoundingGridline)
        {
            switch (edgeDirection)
            {
                case ModelAxisDirection.Left:
                case ModelAxisDirection.Right:
                    edgeLowerBoundingGridline = this.GetAnchorGridline(ModelAxisDirection.Rear);
                    edgeUpperBoundingGridline = this.GetAnchorGridline(ModelAxisDirection.Front);
                    break;

                case ModelAxisDirection.Rear:
                case ModelAxisDirection.Front:
                    edgeLowerBoundingGridline = this.GetAnchorGridline(ModelAxisDirection.Left);
                    edgeUpperBoundingGridline = this.GetAnchorGridline(ModelAxisDirection.Right);
                    break;

                default:
                    throw new ArgumentOutOfRangeException("edgeDirection", "Edge direction must be a horizontal direction: left, right, front or rear");
            }
        }


        

        #endregion



        #region Bounding Coordinate Implementation

        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            switch (direction)
            {
                case ModelAxisDirection.Front:
                    return this.FrontZCoordinate;

                case ModelAxisDirection.Rear:
                    return this.RearZCoordinate;

                case ModelAxisDirection.Left:
                    return this.LeftXCoordinate;

                case ModelAxisDirection.Right:
                    return this.RightXCoordinate;

                case ModelAxisDirection.Bottom:
                    return this.BottomYCoordinate;

                case ModelAxisDirection.Top:
                    return this.TopYCoordinate;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        #endregion // Bounding Coordinate Implementation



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
            // Y Bounds are optional
            return
                this.GetAnchorGridline(ModelAxisDirection.Bottom) != null
                && this.GetAnchorGridline(ModelAxisDirection.Top) != null;
        }

        protected override Gridline DoGetLeftBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GetAnchorGridline(ModelAxisDirection.Left);
        }
        protected override Gridline DoGetRightBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GetAnchorGridline(ModelAxisDirection.Right);
        }

        protected override Gridline DoGetRearBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GetAnchorGridline(ModelAxisDirection.Rear);
        }
        protected override Gridline DoGetFrontBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GetAnchorGridline(ModelAxisDirection.Front);
        }

        protected override Gridline DoGetBottomBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GetAnchorGridline(ModelAxisDirection.Bottom);
        }
        protected override Gridline DoGetTopBoundingGridline(ComponentBoundsType boundsType)
        {
            return this.GetAnchorGridline(ModelAxisDirection.Top);
        }


        #endregion



        #region Building Component Implementation

        public override bool IsRenderable
        {
            get
            {
                if (!base.IsRenderable)
                    return false;

                if (this.LeftAnchorComponent == null || this.RightAnchorComponent == null || this.FrontAnchorComponent == null || this.RearAnchorComponent == null)
                    return false;

                return (
                           this.LeftAnchorComponent.IsRenderable
                           && this.RightAnchorComponent.IsRenderable
                           && this.RearAnchorComponent.IsRenderable
                           && this.FrontAnchorComponent.IsRenderable
                       );
            }
        }

        #endregion // Building Component Implementation


        #region CMF Properties


        #region Section Component Anchors

        public SectionComponentAnchor GetAnchor(ModelAxisDirection direction)
        {
            return (this.Anchors != null) 
                ? this.Anchors.GetAnchor(direction) 
                : null;
        }

        public SectionComponentAnchors Anchors
        {
            get { return _anchors; }
            set
            {
                // Set anchors using CMF to ensure reference tracking is in place
                this.LeftAnchorComponent = SectionComponentAnchors.GetAnchorComponent(value, ModelAxisDirection.Left);
                this.LeftAnchorAlignment = SectionComponentAnchors.GetAnchorAlignment(value, ModelAxisDirection.Left);
                this.LeftAnchorOffset = SectionComponentAnchors.GetAnchorOffset(value, ModelAxisDirection.Left);

                this.RightAnchorComponent = SectionComponentAnchors.GetAnchorComponent(value, ModelAxisDirection.Right);
                this.RightAnchorAlignment = SectionComponentAnchors.GetAnchorAlignment(value, ModelAxisDirection.Right);
                this.RightAnchorOffset = SectionComponentAnchors.GetAnchorOffset(value, ModelAxisDirection.Right);


                this.RearAnchorComponent = SectionComponentAnchors.GetAnchorComponent(value, ModelAxisDirection.Rear);
                this.RearAnchorAlignment = SectionComponentAnchors.GetAnchorAlignment(value, ModelAxisDirection.Rear);
                this.RearAnchorOffset = SectionComponentAnchors.GetAnchorOffset(value, ModelAxisDirection.Rear);

                this.FrontAnchorComponent = SectionComponentAnchors.GetAnchorComponent(value, ModelAxisDirection.Front);
                this.FrontAnchorAlignment = SectionComponentAnchors.GetAnchorAlignment(value, ModelAxisDirection.Front);
                this.FrontAnchorOffset = SectionComponentAnchors.GetAnchorOffset(value, ModelAxisDirection.Front);


                this.BottomAnchorComponent = SectionComponentAnchors.GetAnchorComponent(value, ModelAxisDirection.Bottom);
                this.BottomAnchorAlignment = SectionComponentAnchors.GetAnchorAlignment(value, ModelAxisDirection.Bottom);
                this.BottomAnchorOffset = SectionComponentAnchors.GetAnchorOffset(value, ModelAxisDirection.Bottom);

                this.TopAnchorComponent = SectionComponentAnchors.GetAnchorComponent(value, ModelAxisDirection.Top);
                this.TopAnchorAlignment = SectionComponentAnchors.GetAnchorAlignment(value, ModelAxisDirection.Top);
                this.TopAnchorOffset = SectionComponentAnchors.GetAnchorOffset(value, ModelAxisDirection.Top);


            }
        }


        #region Anchor Components

        public Component GetAnchorComponent(ModelAxisDirection direction)
        {
            return (this.Anchors != null) 
                ? this.Anchors.GetAnchorComponent(direction) 
                : null;
        }
        public PropertySetResult SetAnchorComponent(ModelAxisDirection direction, Component value, PropertySetArgs args = PropertySetArgs.SystemSpecifiedValue)
        {
            switch (direction)
            {
                case ModelAxisDirection.Rear:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_RearAnchorComponent, value, args);
                case ModelAxisDirection.Front:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_FrontAnchorComponent, value, args);

                case ModelAxisDirection.Right:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_RightAnchorComponent, value, args);
                case ModelAxisDirection.Left:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_LeftAnchorComponent, value, args);

                case ModelAxisDirection.Top:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_TopAnchorComponent, value, args);

                case ModelAxisDirection.Bottom:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_BottomAnchorComponent, value, args);

                default:
                    throw new ArgumentOutOfRangeException("direction", "Direction must be left, right, front, rear, top or bottom only");
            }
        }

        public Component LeftAnchorComponent
        {
            get { return _anchors.LeftAnchor.Component; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_LeftAnchorComponent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Component RightAnchorComponent
        {
            get { return _anchors.RightAnchor.Component; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_RightAnchorComponent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Component FrontAnchorComponent
        {
            get { return _anchors.FrontAnchor.Component; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_FrontAnchorComponent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Component RearAnchorComponent
        {
            get { return _anchors.RearAnchor.Component; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_RearAnchorComponent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Component TopAnchorComponent
        {
            get { return _anchors.TopAnchor.Component; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_TopAnchorComponent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public Component BottomAnchorComponent
        {
            get { return _anchors.BottomAnchor.Component; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_BottomAnchorComponent, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // Anchor Components


        #region Anchor Alignments

        public ModelAxisDirection GetAnchorAlignment(ModelAxisDirection direction)
        {
            return (this.Anchors != null) 
                ? this.Anchors.GetAnchorAlignment(direction) 
                : ModelAxisDirection.NONE;
        }
        public PropertySetResult SetAnchorAlignmen(ModelAxisDirection direction, ModelAxisDirection value, PropertySetArgs args = PropertySetArgs.SystemSpecifiedValue)
        {
            switch (direction)
            {
                case ModelAxisDirection.Rear:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_RearAnchorAlignment, value, args);
                case ModelAxisDirection.Front:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_FrontAnchorAlignment, value, args);

                case ModelAxisDirection.Right:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_RightAnchorAlignment, value, args);
                case ModelAxisDirection.Left:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_LeftAnchorAlignment, value, args);

                case ModelAxisDirection.Top:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_TopAnchorAlignment, value, args);

                case ModelAxisDirection.Bottom:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_BottomAnchorAlignment, value, args);

                default:
                    throw new ArgumentOutOfRangeException("direction", "Direction must be left, right, front, rear, top or bottom only");
            }
        }

        public ModelAxisDirection LeftAnchorAlignment
        {
            get { return _anchors.LeftAnchor.Alignment; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_LeftAnchorAlignment, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public ModelAxisDirection RightAnchorAlignment
        {
            get { return _anchors.RightAnchor.Alignment; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_RightAnchorAlignment, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public ModelAxisDirection FrontAnchorAlignment
        {
            get { return _anchors.FrontAnchor.Alignment; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_FrontAnchorAlignment, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public ModelAxisDirection RearAnchorAlignment
        {
            get { return _anchors.RearAnchor.Alignment; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_RearAnchorAlignment, value, PropertySetArgs.SystemSpecifiedValue); }
        }


        public ModelAxisDirection TopAnchorAlignment
        {
            get { return _anchors.TopAnchor.Alignment; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_TopAnchorAlignment, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public ModelAxisDirection BottomAnchorAlignment
        {
            get { return _anchors.BottomAnchor.Alignment; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_BottomAnchorAlignment, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // Anchor Alignments


        #region Anchor Offsets

        public double GetAnchorOffset(ModelAxisDirection direction)
        {
            return (this.Anchors != null) ? _anchors.GetAnchorOffset(direction): 0.0;
        }
        public PropertySetResult SetAnchorOffset(ModelAxisDirection direction, double value, PropertySetArgs args = PropertySetArgs.SystemSpecifiedValue)
        {
            switch (direction)
            {
                case ModelAxisDirection.Rear:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_RearAnchorOffset, value, args);
                case ModelAxisDirection.Front:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_FrontAnchorOffset, value, args);

                case ModelAxisDirection.Right:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_RightAnchorOffset, value, args);
                case ModelAxisDirection.Left:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_LeftAnchorOffset, value, args);

                case ModelAxisDirection.Top:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_TopAnchorOffset, value, args);

                case ModelAxisDirection.Bottom:
                    return this.SetSimplePropertyValue(EntityType.PROPNAME_BottomAnchorOffset, value, args);

                default:
                    throw new ArgumentOutOfRangeException("direction", "Direction must be left, right, front, rear, top or bottom only");
            }
        }

        public double LeftAnchorOffset
        {
            get { return _anchors.LeftAnchor.Offset; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_LeftAnchorOffset, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double RightAnchorOffset
        {
            get { return _anchors.RightAnchor.Offset; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_RightAnchorOffset, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double FrontAnchorOffset
        {
            get { return _anchors.FrontAnchor.Offset; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_FrontAnchorOffset, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double RearAnchorOffset
        {
            get { return _anchors.RearAnchor.Offset; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_RearAnchorOffset, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double TopAnchorOffset
        {
            get { return _anchors.TopAnchor.Offset; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_TopAnchorOffset, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double BottomAnchorOffset
        {
            get { return _anchors.BottomAnchor.Offset; }
            set { this.SetSimplePropertyValue(EntityType.PROPNAME_BottomAnchorOffset, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // Anchor Offsets

        #endregion // Section Component Anchors


        #endregion  // CMF Properties



        #region Derived Properties

        public Gridline GetAnchorGridline(ModelAxisDirection direction)
        {
            SectionComponentAnchor anchor = this.GetAnchor(direction);
            return (anchor != null) ? anchor.GetGridline() : null;
        }

        public double GetAnchorCoordinate(ModelAxisDirection direction)
        {
            switch (direction)
            {
                case ModelAxisDirection.Rear:
                    return this.RearAnchorZCoordinate;
                case ModelAxisDirection.Front:
                    return this.FrontAnchorZCoordinate;
                case ModelAxisDirection.Right:
                    return this.RightAnchorXCoordinate;
                case ModelAxisDirection.Left:
                    return this.LeftAnchorXCoordinate;
                case ModelAxisDirection.Top:
                    return this.TopAnchorYCoordinate;
                case ModelAxisDirection.Bottom:
                    return this.BottomAnchorYCoordinate;
                default:
                    throw new ArgumentOutOfRangeException("direction", "Direction must be left, right, front, rear, top or bottom only");
            }
        }

        public double LeftAnchorXCoordinate
        {
            get { return _anchors.LeftAnchor.GetCoordinate(); }
        }

        public double RightAnchorXCoordinate
        {
            get { return _anchors.RightAnchor.GetCoordinate(); }
        }

        public double FrontAnchorZCoordinate
        {
            get { return _anchors.FrontAnchor.GetCoordinate(); }
        }

        public double RearAnchorZCoordinate
        {
            get { return _anchors.RearAnchor.GetCoordinate(); }
        }

        public double TopAnchorYCoordinate
        {
            get { return _anchors.TopAnchor.GetCoordinate(); }
        }

        public double BottomAnchorYCoordinate
        {
            get { return _anchors.BottomAnchor.GetCoordinate(); }
        }



        public Gridline LeftAnchorXGridline
        {
            get { return (_anchors.LeftAnchor != null) ? _anchors.LeftAnchor.GetGridline() : null; }
        }

        public Gridline RightAnchorXGridline
        {
            get { return (_anchors.RightAnchor != null) ? _anchors.RightAnchor.GetGridline() : null; }
        }

        public Gridline FrontAnchorZGridline
        {
            get { return (_anchors.FrontAnchor != null) ? _anchors.FrontAnchor.GetGridline() : null; }
        }

        public Gridline RearAnchorZGridline
        {
            get { return (_anchors.RearAnchor != null) ? _anchors.RearAnchor.GetGridline() : null; }
        }

        public Gridline TopAnchorYGridline
        {
            get { return (_anchors.TopAnchor != null) ? _anchors.TopAnchor.GetGridline() : null; }
        }

        public Gridline BottomAnchorYGridline
        {
            get { return (_anchors.BottomAnchor != null) ? _anchors.BottomAnchor.GetGridline() : null; }
        }


        public ModelPoint CenterPoint
        {
            get
            {
                return new ModelPoint(
                    (this.LeftXCoordinate + this.RightXCoordinate) / 2.0,
                    (this.BottomYCoordinate + this.TopYCoordinate) / 2.0,
                    (this.RearZCoordinate + this.FrontZCoordinate) / 2.0
                );
            }
        }


        public ModelPoint RearLeftPoint
        {
            get
            {
                ModelPoint pt = new ModelPoint();

                if (LeftAnchorComponent != null)
                    pt.X = LeftXCoordinate;

                if (RearAnchorComponent != null)
                    pt.Z = RearZCoordinate;

                return pt;
            }
        }

        public ModelPoint RearRightPoint
        {
            get
            {
                ModelPoint pt = new ModelPoint();
                pt.X = RightXCoordinate;
                pt.Z = RearZCoordinate;
                return pt;
            }
        }

        public ModelPoint FrontLeftPoint
        {
            get
            {
                ModelPoint pt = new ModelPoint();
                pt.X = LeftXCoordinate;
                pt.Z = FrontZCoordinate;
                return pt;
            }
        }

        public ModelPoint FrontRightPoint
        {
            get
            {
                ModelPoint pt = new ModelPoint();
                pt.X = RightXCoordinate;
                pt.Z = FrontZCoordinate;
                return pt;
            }
        }



        /// <summary>
        /// Gets the outer coordinate in the specified direction. This is the "final display" coordinate 
        /// (i.e. Anchor coordinate +/- any offset specified)
        /// </summary>
        /// <param name="direction"></param>
        /// <returns></returns>
        public double GetCoordinate(ModelAxisDirection direction)
        {
            switch (direction)
            {
                case ModelAxisDirection.Rear:
                    return this.RearZCoordinate;
                case ModelAxisDirection.Front:
                    return this.FrontZCoordinate;
                case ModelAxisDirection.Right:
                    return this.RightXCoordinate;
                case ModelAxisDirection.Left:
                    return this.LeftXCoordinate;
                case ModelAxisDirection.Top:
                    return this.TopYCoordinate;
                case ModelAxisDirection.Bottom:
                    return this.BottomYCoordinate;
                default:
                    throw new ArgumentOutOfRangeException("direction", "Direction must be left, right, front, rear, top or bottom only");
            }
        }







        public ModelSpan GetSpan(ModelAxis axis)
        {
            if (!this.IsRenderable)
                return new ModelSpan();

            switch (axis)
            {
                case ModelAxis.X:
                    return new ModelSpan(ModelAxis.X, this.LeftXCoordinate, this.RightXCoordinate);
                case ModelAxis.Y:
                    return new ModelSpan(ModelAxis.Y, this.BottomYCoordinate, this.TopYCoordinate);
                case ModelAxis.Z:
                    return new ModelSpan(ModelAxis.Z, this.RearZCoordinate, this.FrontZCoordinate);
                default:
                    throw new ArgumentOutOfRangeException("axis");
            }
        }


        public ModelRect GetRect(ModelAxisDirection direction)
        {
            if (!direction.IsSingleDirection())
                throw new ArgumentException("Direction must refer to a single direction only");

            if (!this.IsRenderable)
                return new ModelRect();

            var faceCoordinate = GetCoordinate(direction);
            switch (direction.GetAxis())
            {
                case ModelAxis.X:
                    return new ModelRect(
                        new ModelPoint(faceCoordinate, this.BottomYCoordinate, this.RearZCoordinate), 
                        new ModelPoint(faceCoordinate, this.TopYCoordinate, this.FrontZCoordinate)
                        );
                case ModelAxis.Y:
                    return new ModelRect(
                        new ModelPoint(this.LeftXCoordinate, faceCoordinate, this.RearZCoordinate),
                        new ModelPoint(this.RightXCoordinate, faceCoordinate, this.FrontZCoordinate)
                        );
                case ModelAxis.Z:
                    return new ModelRect(
                        new ModelPoint(this.LeftXCoordinate, this.BottomYCoordinate, faceCoordinate),
                        new ModelPoint(this.RightXCoordinate, this.TopYCoordinate, faceCoordinate)
                        );
                default:
                    throw new ArgumentOutOfRangeException("direction", "direction did not relate to a valid Model Axis!");
            }
        }



        public virtual double LeftXCoordinate
        {
            get
            {
                return this.LeftAnchorXCoordinate + LeftAnchorOffset;
            }
        }

        public virtual double RightXCoordinate
        {
            get
            {
                return this.RightAnchorXCoordinate + RightAnchorOffset;
            }
        }

        public virtual double FrontZCoordinate
        {
            get
            {
                return this.FrontAnchorZCoordinate + FrontAnchorOffset;
            }
        }

        public virtual double RearZCoordinate
        {
            get
            {
                return this.RearAnchorZCoordinate + RearAnchorOffset;
            }
        }

        public virtual double BottomYCoordinate
        {
            get
            {
                return this.BottomAnchorYCoordinate + BottomAnchorOffset;
            }
        }

        public virtual double TopYCoordinate
        {
            get
            {
                return this.TopAnchorYCoordinate + TopAnchorOffset;
            }
        }




        public double Width
        {
            get
            {
                return Math.Abs(FrontRightPoint.Z - RearLeftPoint.Z);
            }
        }

        public double Length
        {
            get
            {
                return Math.Abs(FrontRightPoint.X - RearLeftPoint.X);
            }
        }



        #region Neighbor Semantics Implementation

        protected abstract ComponentInterferenceTestMethod DoGetNeighborsTestMethod(ModelAxisDirection direction);

        protected virtual bool DoGetNeighborsAreSorted(ModelAxisDirection direction, ComponentInterferenceTestMethod testMethod)
        {
            return true;
        }

        protected virtual ModelAxis DoGetNeighborsSortAxis(ModelAxisDirection direction, ComponentInterferenceTestMethod testMethod)
        {
            return GetDefaultNeighborSortAxis(direction);
        }

        protected virtual ModelAxis DoGetNeighborsOverlapTestAxes(ModelAxisDirection direction, ComponentInterferenceTestMethod testMethod)
        {
            // Default implementation - test all remaining axes
                return (ModelAxis.Z | ModelAxis.Y | ModelAxis.X) & ~(direction.GetAxis());
        }

        #endregion // Neighbor Semantics Implementation


        #region Region/Parent Relationship Implementation


        public ISectionComponentRegionSource<TSectionComponent> GetRegionSource<TSectionComponent>() 
            where TSectionComponent : SectionComponent
        {
            // STEP 1: Ensure type is correct
                if (!this.GetType().IsAssignableFrom(typeof(TSectionComponent)))
                {
                    throw new ArgumentException(String.Format("Invalid type specified in GetRegionSource. Type specified must be of type {0}. {1} was specified.", this.GetType().Name, typeof(TSectionComponent).Name));
                }

            // STEP 2: Call on implementation
                return DoGetRegionSource<TSectionComponent>();
        }

        protected abstract ISectionComponentRegionSource<TSectionComponent> DoGetRegionSource<TSectionComponent>()
            where TSectionComponent : SectionComponent;

        #endregion // Region/Parent Relationship Implementation


        public List<SectionComponent> GetJoinedNeighbors(ModelAxisDirection direction)
        {
            switch (direction)
            {
                case ModelAxisDirection.Left:
                    return LeftJoinedNeighbors;
                case ModelAxisDirection.Right:
                    return RightJoinedNeighbors;
                case ModelAxisDirection.Front:
                    return FrontJoinedNeighbors;
                case ModelAxisDirection.Rear:
                    return RearJoinedNeighbors;
                case ModelAxisDirection.Top:
                    return TopJoinedNeighbors;
                case ModelAxisDirection.Bottom:
                    return BottomJoinedNeighbors;
                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        public List<SectionComponent> LeftJoinedNeighbors
        {
            get { return GetJoinedNeighbors(ref _cachedLeftNeighbours, ModelAxisDirection.Left); }
        }

        public List<SectionComponent> RightJoinedNeighbors
        {
            get { return GetJoinedNeighbors(ref _cachedRightNeighbours, ModelAxisDirection.Right); }
        }

        public List<SectionComponent> FrontJoinedNeighbors
        {
            get { return GetJoinedNeighbors(ref _cachedFrontNeighbours, ModelAxisDirection.Front); }
        }

        public List<SectionComponent> RearJoinedNeighbors
        {
            get { return GetJoinedNeighbors(ref _cachedRearNeighbours, ModelAxisDirection.Rear); }
        }

        public List<SectionComponent> TopJoinedNeighbors
        {
            get { return GetJoinedNeighbors(ref _cachedTopNeighbours, ModelAxisDirection.Top); }
        }

        public List<SectionComponent> BottomJoinedNeighbors
        {
            get { return GetJoinedNeighbors(ref _cachedBottomNeighbours, ModelAxisDirection.Bottom); }
        }



        public void GetEdgeIntersectionDetails(ModelAxisDirection direction, out List<SectionOverlapDetail> intersections, out List<ModelSpan> clearSpans, ModelAxis edgeAxis = ModelAxis.NONE)
        {
            if (edgeAxis == ModelAxis.NONE)
            {
                edgeAxis = direction.AtHorizontalAngle(90).GetAxis();   
            }

            var directionAxis = direction.GetAxis();
            var neighbors = this.GetJoinedNeighbors(direction);
            var thisBounds = this.GetRect(direction);
            var thisPerpendicularSpan = this.GetSpan(directionAxis);

            // STEP 2: Get intersections info
                intersections = new List<SectionOverlapDetail>(neighbors.Count);
                foreach (var neighbor in neighbors)
                {
                    // Ensure neighbours overlap or touch the edge
                    var neighborPerpendicularSpan = neighbor.GetSpan(directionAxis);
                    if (!neighborPerpendicularSpan.Overlaps(thisPerpendicularSpan))
                        continue;

                    // Get details of intersection (interface) area along specified edge face
                    var intersection = GetOverlapBounds(thisBounds, thisPerpendicularSpan, direction, neighbor, requireIntersection: false);
                    if (intersection.IsEmpty || intersection.IsZeroArea)
                        continue;

                    intersections.Add(new SectionOverlapDetail(neighbor, intersection));
                }

            // STEP 3: Sort intersecting neighbours
                intersections.Sort(new SectionOverlapDetailAxisComparer(edgeAxis));

            // STEP 4: Calculate clear spans
                clearSpans = new List<ModelSpan>();
                var minDir = edgeAxis.GetDirection(ModelAxisIncrement.Down);
                var maxDir = edgeAxis.GetDirection(ModelAxisIncrement.Up);

                var minCoord = this.GetCoordinate(minDir);
                var maxCoord = this.GetCoordinate(maxDir);

                double coord = minCoord;

                foreach (var intersection in intersections)
                {
                    var intersectionMinCoord = intersection.Intersection.GetCoordinate(minDir);
                    if (coord < intersectionMinCoord)
                    {
                        clearSpans.Add(new ModelSpan(edgeAxis, coord, intersectionMinCoord));
                    }

                    coord = intersection.Intersection.GetCoordinate(maxDir);
                }

                if (coord < maxCoord)
                {
                    clearSpans.Add(new ModelSpan(edgeAxis, coord, maxCoord));
                }
        }


        //public ModelRect GetIntersectBounds(ModelAxisDirection direction, SectionComponent section)
        //{

        //}

        public ModelRect GetOverlapBounds(ModelAxisDirection direction, SectionComponent section, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            var thisBounds = this.GetRect(direction);
            var thisPerpendicularSpan = this.GetSpan(direction.GetAxis());

            return this.GetOverlapBounds(thisBounds, thisPerpendicularSpan, direction, section, false, tolerance, toleranceMode);
        }


        private ModelRect GetOverlapBounds(ModelRect thisBounds, ModelSpan thisPerpendicularSpan, ModelAxisDirection direction, SectionComponent section, bool requireIntersection, double tolerance = ModelPoint.C_PRECISION, ToleranceMode toleranceMode = ToleranceMode.Inclusive)
        {
            if (thisBounds.IsEmpty || thisPerpendicularSpan.IsEmpty)
                return new ModelRect();

            // STEP 1: If the two sections don't intersect or abut then return 
            //         an empty intersection rect
                if (requireIntersection)
                {
                    var sectionSpan = section.GetSpan(direction.GetAxis());
                    if (sectionSpan.IsEmpty || !sectionSpan.Overlaps(thisPerpendicularSpan, tolerance, toleranceMode))
                        return new ModelRect();
                }

            // STEP 2: Calculate overlap bounds
                var sectionBounds = section.GetRect(direction.ToInverse());

            // RETURN: Overlapping area of two faces/cross-sections
            return thisBounds.Intersect(sectionBounds, tolerance, toleranceMode, ignoreFaceCoordinates: true);
        }




        public bool IntersectsWith(Gridline gridline, double offset, double tolerance)
        {
            if (gridline == null)
                return false;

            // STEP 1: Determine axis
                switch (gridline.Axis)
                {
                    case ModelAxis.X:
                        // Gridline is parallel to the Z axis, positioned with an X coordinate
                        return (gridline.Coordinate + offset) >= (this.LeftXCoordinate - (tolerance/2)) &&
                               (gridline.Coordinate + offset) <= (this.RightXCoordinate + (tolerance / 2));

                    case ModelAxis.Y:
                        // Gridline is parallel to the X axis, positioned with a Y coordinate
                        return (gridline.Coordinate + offset) >= (this.BottomYCoordinate - (tolerance / 2)) &&
                               (gridline.Coordinate + offset) <= (this.TopYCoordinate + (tolerance / 2));

                    case ModelAxis.Z:
                        // Gridline is parallel to the X axis, positioned with a Z coordinate
                        return (gridline.Coordinate + offset) >= (this.RearZCoordinate - (tolerance / 2)) &&
                               (gridline.Coordinate + offset) <= (this.FrontZCoordinate + (tolerance / 2));

                    default:
                        return false;
                }
        }


        public bool IsBoundedByGridline(Gridline gridline)
        {
            if (gridline.Axis == ModelAxis.X)
            {
                return GetAnchorGridline(ModelAxisDirection.Left) == gridline ||
                       this.GetAnchorGridline(ModelAxisDirection.Right) == gridline;
            }

            if (gridline.Axis == ModelAxis.Z)
            {
                return GetAnchorGridline(ModelAxisDirection.Front) == gridline ||
                       this.GetAnchorGridline(ModelAxisDirection.Rear) == gridline;
            }

            if (gridline.Axis == ModelAxis.Y)
            {
                return GetAnchorGridline(ModelAxisDirection.Top) == gridline ||
                       this.GetAnchorGridline(ModelAxisDirection.Bottom) == gridline;
            }

            return false;
        }

        #endregion



        #region Helper Methods

        public void InvalidatedCachedNeighbours()
        {
            this._cachedBottomNeighbours = null;
            this._cachedTopNeighbours = null;

            this._cachedLeftNeighbours = null;
            this._cachedRightNeighbours = null;

            this._cachedFrontNeighbours = null;
            this._cachedRearNeighbours = null;
        }

        /// <summary>
        /// Returns the building's collection of section components of the appropriate type
        /// </summary>
        /// <returns></returns>
        protected abstract OrderedChildEntityPropertyValue GetBuildingCollection();


        public bool OverlapsOnAxes(SectionComponent section, ModelAxis axes, ComponentInterferenceTestMethod testMethod = ComponentInterferenceTestMethod.ByBounds)
        {
            bool testPerformed = false;
            bool result = true;

            if (axes.HasFlag(ModelAxis.X))
            {
                result &= this.OverlapsOnAxis(section, ModelAxis.X);
                testPerformed = true;
            }

            if (axes.HasFlag(ModelAxis.Z))
            {
                result &= this.OverlapsOnAxis(section, ModelAxis.Z);
                testPerformed = true;
            }

            if (axes.HasFlag(ModelAxis.Y))
            {
                result &= this.OverlapsOnAxis(section, ModelAxis.Y);
                testPerformed = true;
            }

            if (!testPerformed)
                throw new ArgumentOutOfRangeException("axes", "Axes must contain at least one axis");

            return result;
        }




        public bool OverlapsOnAxis(SectionComponent section, ModelAxis axis, ComponentInterferenceTestMethod testMethod = ComponentInterferenceTestMethod.ByBounds)
        {
            // STEP 1: Check arguments
                if (!axis.IsSingleAxis())
                    throw new ArgumentException("axis must specify a single axis only");

            // STEP 2: Initialise Vars
                var upperDirection = axis.GetDirection(ModelAxisIncrement.Up);
                var lowerDirection = axis.GetDirection(ModelAxisIncrement.Down);

            // STEP 3: Perform overlap test
            switch (testMethod)
            {
                case ComponentInterferenceTestMethod.ByBounds:
                    return (
                               (this.GetCoordinate(upperDirection) > section.GetCoordinate(lowerDirection))
                               && (this.GetCoordinate(lowerDirection) < section.GetCoordinate(upperDirection))
                           );

                case ComponentInterferenceTestMethod.ByBoundingGridlines:
                    {
                        Gridline sectionLowerGridline = section.GetAnchorGridline(lowerDirection);
                        Gridline sectionUpperGridline = section.GetAnchorGridline(upperDirection);

                        if (sectionLowerGridline == null || sectionUpperGridline == null)
                            return false;

                        Gridline thisLowerGridline = this.GetAnchorGridline(lowerDirection);
                        Gridline thisUpperGridline = this.GetAnchorGridline(upperDirection);

                        if (thisLowerGridline == null || thisUpperGridline == null)
                            return false;

                        var sectionLowerIdx = sectionLowerGridline.Index;
                        var sectionUpperIdx = sectionUpperGridline.Index;
                        var thisLowerIdx = thisLowerGridline.Index;
                        var thisUpperIdx = thisUpperGridline.Index;

                        if ((sectionLowerIdx == sectionUpperIdx) || (thisLowerIdx == thisUpperIdx))
                        {
                            return (sectionLowerIdx <= thisUpperIdx) && (sectionUpperIdx >= thisLowerIdx);
                        }
                        else
                        {
                            return (sectionLowerIdx < thisUpperIdx) && (sectionUpperIdx > thisLowerIdx);
                        }
                    }
                    return false;

                default:
                    throw new ArgumentOutOfRangeException("testMethod");
            }


        }


        protected ModelAxis GetDefaultNeighborSortAxis(ModelAxisDirection direction)
        {
            switch (direction.GetAxis())
            {
                case ModelAxis.X:
                    return ModelAxis.Z;

                case ModelAxis.Y:
                case ModelAxis.Z:
                    return ModelAxis.X;

                default:
                    throw new Exception("Internal Error: directionAxis could not be determined");
            }
        }



        protected List<SectionComponent> GetJoinedNeighbors(ref List<SectionComponent> cachedResult, ModelAxisDirection direction)
        {
            if (cachedResult == null)
            {
                var neighborsTestMethod = DoGetNeighborsTestMethod(direction);
                bool neighborsAreSorted = DoGetNeighborsAreSorted(direction, neighborsTestMethod);
                ModelAxis neighborsSortAxis = neighborsAreSorted
                    ? this.DoGetNeighborsSortAxis(direction, neighborsTestMethod)
                    : ModelAxis.NONE;

                cachedResult = this.GetJoinedNeighbors(
                    this.GetBuildingCollection().GetValuesAs<SectionComponent>(),
                    direction,
                    resultIsSorted: neighborsAreSorted,
                    resultSortAxis: neighborsSortAxis,
                    overlapTestAxes: DoGetNeighborsOverlapTestAxes(direction, neighborsTestMethod),
                    testMethod: neighborsTestMethod
                );
            }

            return cachedResult;
        }


        /// <summary>
        /// Builds a list of "neighbours" along the specified side (direction). Neighbours 
        /// must touch or overlap the gridline on the specified edge of this section 
        /// component.
        /// </summary>
        /// <param name="sections"></param>
        /// <param name="direction"></param>
        /// <param name="overlapTestAxes"></param>
        /// <param name="resultIsSorted"></param>
        /// <param name="resultSortAxis"></param>
        /// <param name="testMethod"></param>
        /// <returns></returns>
        protected List<SectionComponent> GetJoinedNeighbors(IEnumerable<SectionComponent> sections, ModelAxisDirection direction, ModelAxis overlapTestAxes = ModelAxis.NONE, bool resultIsSorted = false, ModelAxis resultSortAxis = ModelAxis.NONE, ComponentInterferenceTestMethod testMethod = ComponentInterferenceTestMethod.ByBoundingGridlines)
        {
            // STEP 1: Validate arguments
                if (!direction.IsSingleDirection())
                    throw new ArgumentException("Direction argument must refer to a single direction only", "direction");


            // STEP 2: Initialise optional arguments
                var directionAxis = direction.GetAxis();

                // 2a) If we have been asked to perform a default test, then we will default 
                //     to testing the remaining axes (other than the test direction)
                    if (overlapTestAxes == ModelAxis.NONE)
                    {
                        overlapTestAxes = (ModelAxis.Z | ModelAxis.Y | ModelAxis.X) & ~(directionAxis);
                    }

                    if (overlapTestAxes.HasFlag(directionAxis))
                        throw new ArgumentException("overlapTestAxes may not contain the test direction's axis (e.g. if querying for left neighbours the overlap test axes must not contain the X axis)");

                // 2b) Determine axis to sort result on
                    if (resultIsSorted)
                    {
                        if (resultSortAxis == ModelAxis.NONE)
                        {
                            resultSortAxis = GetDefaultNeighborSortAxis(direction);
                        }

                        if (!resultSortAxis.IsSingleAxis())
                            throw new ArgumentException("SortAxis must contain a single axis if specifying that result should be sorted");
                    }

            // STEP 3: Look for neighbour section components
                List<SectionComponent> result = new List<SectionComponent>();
                var test1InverseDirection = direction.ToInverse();

                switch (testMethod)
                {
                    case ComponentInterferenceTestMethod.ByBoundingGridlines:
                        {
                            var test1ThisGridline = this.GetAnchorGridline(direction);
                            if (test1ThisGridline == null)
                                throw new Exception(String.Format("Cannot get neighbours in \"{0}\" direction for section component \"{1}\" by gridline because it has not been initialised with a gridline", direction, this.GetNameOrIdentity()));
                            int test1ThisGridlineIdx = test1ThisGridline.Index;

                            var test1ThisOppositeGridline = this.GetAnchorGridline(test1InverseDirection);


                            foreach (var section in sections)
                            {
                                // TEST 0: Avoid self
                                    if (section == this)
                                        continue;

                                // TEST 1: Does the section overlap or abut the specified edge?
                                    var test1OtherAdjacentGridline = section.GetBoundingGridline(test1InverseDirection);
                                    var test1OtherOppositeGridline = section.GetBoundingGridline(direction);


                                    if (test1OtherAdjacentGridline == null || test1OtherOppositeGridline == null)
                                        continue;

                                    if (!test1ThisGridlineIdx.IsWithin(test1OtherAdjacentGridline.Index, test1OtherOppositeGridline.Index, ToleranceMode.Inclusive))
                                        continue;

                                    // The previous test may pass for neighbours to either side of 
                                    // the edge being tested and on the same side of the edge as 
                                    // this section component. Weed them out ...
                                    if (test1ThisOppositeGridline.Index.IsWithin(test1OtherAdjacentGridline.Index, test1OtherOppositeGridline.Index, ToleranceMode.Inclusive))
                                        continue;

                                // TEST 2: Does the section overlap on any of the perpendicular axes?
                                    if (!this.OverlapsOnAxes(section, overlapTestAxes, testMethod))
                                        continue;

                                // Section matches all criteria. Add it to the result
                                result.Add(section);
                            } 
                        }
                        break;

                    case ComponentInterferenceTestMethod.ByBounds:
                        {
                            var test1ThisCoordinate = this.GetCoordinate(direction);
                            
                            foreach (var section in sections)
                            {
                                // TEST 0: Avoid self
                                    if (section == this)
                                    {
                                        continue;
                                    }

                                // TEST 1: Does the section overlap or abut the specified edge?
                                    if (
                                        !test1ThisCoordinate.IsWithin(
                                            section.GetCoordinate(direction), 
                                            section.GetCoordinate(test1InverseDirection), 
                                            ModelPoint.Precision, ToleranceMode.Inclusive
                                        )
                                    )
                                    {
                                        continue;    
                                    }

                                // TEST 2: Does the section overlap on any of the perpendicular axes?
                                    if (!this.OverlapsOnAxes(section, overlapTestAxes, testMethod))
                                    {
                                        continue;
                                    }

                                result.Add(section);
                            }                            
                        }
                        break;

                    default:
                        throw new ArgumentOutOfRangeException("testMethod");
                }


            // STEP 4: Sort the result as specified
                if (resultIsSorted && (result.Count > 0))
                {
                    result.Sort(new SectionComponentComparer(resultSortAxis));
                }

            // RETURN: List of neighbour axes
            return result;
        }

        #endregion

        

        #region CMF Methods


        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "LeftAnchor":
                    value = this.LeftAnchorComponent;
                    return true;

                case "RightAnchor":
                    value = this.RightAnchorComponent;
                    return true;

                case "FrontAnchor":
                    value = this.FrontAnchorComponent;
                    return true;

                case "RearAnchor":
                    value = this.RearAnchorComponent;
                    return true;

                case "LeftAlignment":
                    value = this.LeftAnchorAlignment;
                    return true;

                case "RightAlignment":
                    value = this.RightAnchorAlignment;
                    return true;

                case "FrontAlignment":
                    value = this.FrontAnchorAlignment;
                    return true;

                case "RearAlignment":
                    value = this.RearAnchorAlignment;
                    return true;

                case "LeftOffset":
                    value = this.LeftAnchorOffset;
                    return true;

                case "RightOffset":
                    value = this.RightAnchorOffset;
                    return true;

                case "FrontOffset":
                    value = this.FrontAnchorOffset;
                    return true;

                case "RearOffset":
                    value = this.RearAnchorOffset;
                    return true;

                case "TopOffset":
                    value = this.TopAnchorOffset;
                    return true;

                case "BottomOffset":
                    value = this.BottomAnchorOffset;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }




        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case C_CLRPROPNAME_LeftAnchorComponent:
                    this.Anchors.LeftAnchor.Component = (Component)value;
                    return true;

                case C_CLRPROPNAME_RightAnchorComponent:
                    this.Anchors.RightAnchor.Component = (Component)value;
                    return true;

                case C_CLRPROPNAME_RearAnchorComponent:
                    this.Anchors.RearAnchor.Component = (Component)value;
                    return true;

                case C_CLRPROPNAME_FrontAnchorComponent:
                    this.Anchors.FrontAnchor.Component = (Component)value;
                    return true;

                case C_CLRPROPNAME_BottomAnchorComponent:
                    this.Anchors.BottomAnchor.Component = (Component)value;
                    return true;

                case C_CLRPROPNAME_TopAnchorComponent:
                    this.Anchors.TopAnchor.Component = (Component)value;
                    return true;


                case C_CLRPROPNAME_LeftAnchorAlignment:
                    this.Anchors.LeftAnchor.Alignment = (ModelAxisDirection)value;
                    return true;

                case C_CLRPROPNAME_RightAnchorAlignment:
                    this.Anchors.RightAnchor.Alignment = (ModelAxisDirection)value;
                    return true;

                case C_CLRPROPNAME_RearAnchorAlignment:
                    this.Anchors.RearAnchor.Alignment = (ModelAxisDirection)value;
                    return true;

                case C_CLRPROPNAME_FrontAnchorAlignment:
                    this.Anchors.FrontAnchor.Alignment = (ModelAxisDirection)value;
                    return true;

                case C_CLRPROPNAME_BottomAnchorAlignment:
                    this.Anchors.BottomAnchor.Alignment = (ModelAxisDirection)value;
                    return true;

                case C_CLRPROPNAME_TopAnchorAlignment:
                    this.Anchors.TopAnchor.Alignment = (ModelAxisDirection)value;
                    return true;




                case C_CLRPROPNAME_LeftAnchorOffset:
                    this.Anchors.LeftAnchor.Offset = Converters.ToDouble(value);
                    return true;

                case C_CLRPROPNAME_RightAnchorOffset:
                    this.Anchors.RightAnchor.Offset = Converters.ToDouble(value);
                    return true;

                case C_CLRPROPNAME_RearAnchorOffset:
                    this.Anchors.RearAnchor.Offset = Converters.ToDouble(value);
                    return true;

                case C_CLRPROPNAME_FrontAnchorOffset:
                    this.Anchors.FrontAnchor.Offset = Converters.ToDouble(value);
                    return true;


                case C_CLRPROPNAME_BottomAnchorOffset:
                    this.Anchors.BottomAnchor.Offset = Converters.ToDouble(value);
                    return true;

                case C_CLRPROPNAME_TopAnchorOffset:
                    this.Anchors.TopAnchor.Offset = Converters.ToDouble(value);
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

            public static readonly Guid CMF_CLASSID = new Guid("91347F2C-1367-4C6A-9536-3208D6DAEAC3");
            public static readonly Guid CMF_SCHEMAID = new Guid("204C5D08-D670-4825-988E-5D6A482E46E6");

            public const string CMF_CLASSNAME = "SectionComponent"; //"DimensionedComponent.SectionComponent"

            public static readonly string PROPNAME_LeftAnchorComponent = C_PROPNAME_LeftAnchorComponent;
            public static readonly string PROPNAME_RightAnchorComponent = C_PROPNAME_RightAnchorComponent;
            public static readonly string PROPNAME_FrontAnchorComponent = C_PROPNAME_FrontAnchorComponent;
            public static readonly string PROPNAME_RearAnchorComponent = C_PROPNAME_RearAnchorComponent;
            public static readonly string PROPNAME_TopAnchorComponent = C_PROPNAME_TopAnchorComponent;
            public static readonly string PROPNAME_BottomAnchorComponent = C_PROPNAME_BottomAnchorComponent;

            public static readonly string PROPNAME_LeftAnchorAlignment = C_PROPNAME_LeftAnchorAlignment;
            public static readonly string PROPNAME_RightAnchorAlignment = C_PROPNAME_RightAnchorAlignment;
            public static readonly string PROPNAME_FrontAnchorAlignment = C_PROPNAME_FrontAnchorAlignment;
            public static readonly string PROPNAME_RearAnchorAlignment = C_PROPNAME_RearAnchorAlignment;
            public static readonly string PROPNAME_BottomAnchorAlignment = C_PROPNAME_BottomAnchorAlignment;
            public static readonly string PROPNAME_TopAnchorAlignment = C_PROPNAME_TopAnchorAlignment;

            public static readonly string PROPNAME_LeftAnchorOffset = C_PROPNAME_LeftAnchorOffset;
            public static readonly string PROPNAME_RightAnchorOffset = C_PROPNAME_RightAnchorOffset;
            public static readonly string PROPNAME_FrontAnchorOffset = C_PROPNAME_FrontAnchorOffset;
            public static readonly string PROPNAME_RearAnchorOffset = C_PROPNAME_RearAnchorOffset;
            public static readonly string PROPNAME_BottomAnchorOffset = C_PROPNAME_BottomAnchorOffset;
            public static readonly string PROPNAME_TopAnchorOffset = C_PROPNAME_TopAnchorOffset;

            public static readonly Guid PROPID_LeftAnchorComponent = new Guid("24DDAE98-45C5-4479-8DCB-9C4031F4F11D");
            public static readonly Guid PROPID_RightAnchorComponent = new Guid("D8FA79D4-0D2C-4E42-8971-169F50EDA846");
            public static readonly Guid PROPID_FrontAnchorComponent = new Guid("5812C1CF-C850-49B6-906B-B75F6BCA6A07");
            public static readonly Guid PROPID_RearAnchorComponent = new Guid("A48B3363-6485-4D92-B5DB-001893686464");
            public static readonly Guid PROPID_TopAnchorComponent = new Guid("F35E5BEE-A3D2-4585-951C-7B57064FE5F5");
            public static readonly Guid PROPID_BottomAnchorComponent = new Guid("D0B21FA4-2336-4B60-8297-876E61AE17F3");

            public static readonly Guid PROPID_LeftAnchorAlignment = new Guid("8DBE50C3-49BD-4D1C-BC30-EEDE4D9D1C29");
            public static readonly Guid PROPID_RightAnchorAlignment = new Guid("39BF390A-9703-49FD-95C3-421BFE0FB482");
            public static readonly Guid PROPID_FrontAnchorAlignment = new Guid("37250FA8-6829-42ED-BE48-F141915B005C");
            public static readonly Guid PROPID_RearAnchorAlignment = new Guid("3E8807CA-DADE-40EE-BCC4-D73A31F527EE");
            public static readonly Guid PROPID_BottomAnchorAlignment = new Guid("5D1ACE80-4833-4D9E-90D6-37C0CE9B244A");
            public static readonly Guid PROPID_TopAnchorAlignment = new Guid("49688384-7857-4A54-A853-E083DFDB77C3");

            public static readonly Guid PROPID_LeftAnchorOffset = new Guid("C63DAB83-38D3-4220-A2B0-1911BAE3BAD7");
            public static readonly Guid PROPID_RightAnchorOffset = new Guid("51E2FDAA-674A-410D-B9AA-3B4433A55527");
            public static readonly Guid PROPID_FrontAnchorOffset = new Guid("AC73E94D-F8F1-4018-B19B-276244ED0B8F");
            public static readonly Guid PROPID_RearAnchorOffset = new Guid("E1D3AA37-F6E1-4971-BA8D-3FAD83D04752");
            public static readonly Guid PROPID_BottomAnchorOffset = new Guid("43E3872B-84FB-4F4E-9D26-EC28E5066225");
            public static readonly Guid PROPID_TopAnchorOffset = new Guid("439049F4-DC18-432C-938F-0C7688932B1B");
        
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
    }
}
