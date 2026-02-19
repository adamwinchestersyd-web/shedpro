using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Tools;
using ForeSite.Presentation.Controls.AssistantOptions;
using Resolv.CMF;
using Resolv.CMF.Entities;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using Resolv.CMF.Schema;
using Resolv.Extensions.System;

namespace ForeSite.Designer.Tools
{
    public abstract class AddOpeningFixedTool : AddOpeningTool
    {
        #region constructors

        protected AddOpeningFixedTool()
            : base()
        {
        }

        #endregion

        public override bool OpeningIsFixedSize
        {
            get { return true; }
        }

        public override bool OpeningInsertionPointsAvoidSupports
        {
            get { return true; }
        }


        protected override void DoFillOpeningCreateCommandArgs(OpeningArgs args, Wall wall, IAnchor end1Anchor, IAnchor end2Anchor, Opening previousOpening, Opening nextOpening, double? openingWidth, double? openingHeight, double? openingY, ISupport supportToRemove = null, double end1AnchorOffset = 0, bool end1AnchorOffsetIsLocked = false, double end2AnchorOffset = 0, bool end2AnchorOffsetIsLocked = false)
        {
            // STEP 1: Add basic properties
                base.DoFillOpeningCreateCommandArgs(args, wall, end1Anchor, end2Anchor, previousOpening, nextOpening, openingWidth, openingHeight, openingY, supportToRemove, end1AnchorOffset, end1AnchorOffsetIsLocked, end2AnchorOffset, end2AnchorOffsetIsLocked);

            // STEP 2: Add fixed opening properties
                if (args.Width.IsEqualToModelDimension(0.0))
                    args.Width = this.OpeningWidth;

                if (args.Height.IsEqualToModelDimension(0.0))
                    args.Height = this.OpeningHeight;
        }

        //protected override void GetActionPoints_Fill_AnchorPair(List<Drawing.ActionPoint> result, Wall wall, AnchorPair anchors, Drawing.DrawingController controller, Drawing.DrawingLayer layer)
        //{
        //    // STEP 1: Check arguments
        //        if (wall == null)
        //            throw new ArgumentNullException("wall");

        //        if (result == null)
        //            throw new ArgumentNullException("result");

        //        var wallAxis = wall.Axis;
        //        var wallSpan = wall.WallSpan;

        //    // STEP 2: Determine whether we need to override default anchor insertion behaviour
        //        if (wallAxis == ModelAxis.X || wallSpan == null || wallSpan.Supports == null || wallSpan.Supports.Count == 0)
        //        {
        //            // Side walls use default algorythm
        //            base.GetActionPoints_Fill_AnchorPair(result, wall, anchors, controller, layer);
        //            return;
        //        }

        //    // STEP 3: Overrride standard behaviour for end walls
        //        foreach (var support in wallSpan.Supports.GetValuesAs<IWallSupport>())
        //        {
        //            var hMinSupport = wallSpan.Axis == ModelAxis.X
        //                                  ? support.SupportLeftXCoordinate
        //                                  : support.SupportRearZCoordinate;

        //            var hMaxSupport = wallSpan.Axis == ModelAxis.X
        //                                  ? support.SupportRightXCoordinate
        //                                  : support.SupportFrontZCoordinate;

        //            // Check for intersection
                    

        //        }
            
        //}



        protected override void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            // STEP 1: Delegate to base class
 	            base.OnPropertyChanged(e);

            // STEP 2: If OpeningDefinition has changed, and the opening is a 
            //         fixed width opening, then also RAISE changeevents for 
            //         width and height
                if (e.PropertyName == "OpeningDefinition")
                {
                    var openingDefinition = Converters.CastTo<FixedOpeningSupplierPart>(this.OpeningDefinition);

                    this.OpeningWidth = (this.OpeningDefinition != null) ? (int)openingDefinition.Width : 0;
                    this.OpeningHeight = (this.OpeningDefinition != null) ? (int)openingDefinition.Height : 0;

                    OnPropertyChanged("OpeningYTop");
                    OnPropertyChanged("OpeningY");

                    OnOpeningAttributeChanged();
                }
        }

        /// <summary>
        /// Gets the name of the Opening Definition (Supplier Part) Class used for this tool
        /// </summary>
        public abstract string OpeningDefinitionClassName { get; }

        /// <summary>
        /// Gets the descriptive name of the opening definition class (e.g. 
        /// "window" or "pa door" or "sliding door")
        /// </summary>
        public abstract string OpeningDefinitionLabel { get; }


        /// <summary>
        /// Gets the label to display against the OpeningFinish property (e.g. 
        /// "PA Door Finish" or "Window Frame Finish")
        /// </summary>
        public abstract string OpeningFinishLabel { get; }


        /// <summary>
        /// Instantiates/Initialises a new opening view model based on this tool
        /// </summary>
        /// <returns></returns>
        public override OpeningAddOptionsViewModel GetNewOptionsViewModel()
        {
            if (this.Environment == null)
                throw new InvalidOperationException("AddOpeningFixedTool is not properly initialised with an Environment reference. Cannot get New Options View Model");

            // STEP 1: Get a reference to the class of window definition
                var env = this.Environment;
                Class definitionClass = null;
                if (!env.Classes.TryGetItem(env.Root.Id, this.OpeningDefinitionClassName, out definitionClass))
                {
                    throw new InvalidOperationException("Cannot get specified opening definition class ({1}) from tool {0}");
                }

            // RETURN: View model, initialised with criteria for generating a list 
            //         of available openings
            return new OpeningFixedAddOptionsViewModel(this, definitionClass, this.OpeningDefinitionLabel, this.OpeningFinishLabel);
        }
    }
}
