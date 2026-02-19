using System;
using System.Collections.Generic;

using System.Windows;
using System.Windows.Media;

using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Dimensioning;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;


namespace ForeSite.Designer.BuildingModel
{

    #region Supporting Types

    public struct AnchorPair : IEquatable<AnchorPair>
    {
        public AnchorPair(IAnchor anchor1, IAnchor anchor2, ModelAxis axis)
            : this()
        {
            this.Anchor1 = anchor1;
            this.Anchor2 = anchor2;
            this.Axis = axis;
        }


        public IAnchor Anchor1 { get; set; }
        public IAnchor Anchor2 { get; set; }

        public ModelAxis Axis { get; set; }



        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (obj.GetType() != typeof(AnchorPair)) return false;
            return Equals((AnchorPair)obj);
        }


        public bool Equals(AnchorPair other)
        {
            return ReferenceEquals(other.Anchor1, Anchor1) && ReferenceEquals(other.Anchor2, Anchor2) && (other.Axis == Axis);
        }

        public override int GetHashCode()
        {
            unchecked
            {
                int result = (Anchor1 != null ? Anchor1.GetHashCode() : 0);
                result = (result * 397) ^ (Anchor2 != null ? Anchor2.GetHashCode() : 0);
                result = (result * 397) ^ Axis.GetHashCode();
                return result;
            }
        }
    }

    public class AnchorPositionChangedEventArgs : EventArgs
    {
        public AnchorPositionChangedEventArgs(ModelAxis changedAxis)
        {
            this.ChangedAnchors = changedAxis.GetDirections();
        }


        public AnchorPositionChangedEventArgs(ModelAxisDirection changedAnchors)
        {
            this.ChangedAnchors = changedAnchors;
        }

        public ModelAxis ChangedAxis { get { return this.ChangedAnchors.GetAxis(); }}

        public ModelAxisDirection ChangedAnchors { get; private set; }
    }

    public delegate void AnchorPositionChangedEventHandler(IAnchor source, AnchorPositionChangedEventArgs e);

    #endregion // Supporting Types


    public interface IAnchor : IComponent
    {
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
        double GetAnchorCoordinate(ModelAxisDirection edge);

        Gridline GetAnchorGridline(ModelAxisDirection edge);

        event AnchorPositionChangedEventHandler AnchorPositionChanged;
    }
}
