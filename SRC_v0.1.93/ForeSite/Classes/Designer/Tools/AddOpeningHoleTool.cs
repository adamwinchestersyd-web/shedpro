using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.ViewModel;
using ForeSite.Presentation.Controls.AssistantOptions;
using ForeSite.UI;
using Resolv.CMF;
using Resolv.CMF.Schema;

namespace ForeSite.Designer.Tools
{
    public sealed class AddOpeningHoleTool : AddOpeningResizableTool
    {
        #region Constructors

        public AddOpeningHoleTool() 
            : base()
        {
            _icon = global::System.Windows.Application.Current.Resources["icon_toolbox_openings_addholetool"] as DrawingImage;
        }

        #endregion Constructors




        #region AddOpeningTool Implementation

        public override string Label
        {
            get { return "Punch Hole"; }
        }

        public override string Description
        {
            get { return "Punch a hole into one of the walls in the building. The hole will be finished with flashings on three sides."; }
        }

        public override bool OpeningInsertionPointsAvoidSupports
        {
            get { return false; }
        }

        protected override AssistantContent GetAssistantContentForStep1()
        {
            return new AssistantContent(
                "Punch Hole",
                "Select a point on the plan at which you would like to insert the new opening.",
                new ClearOpeningAddOptions() { Tool = this },
                AssistantContentStyle.Normal,
                true
            );
        }

        protected override AssistantContent GetAssistantContentForStep2()
        {
            return new AssistantContent(
                "Confirm Opening Placement",
                "You may adjust the size of the new opening using the options below or the dimensions on the drawing. When you're ready to commit, click Done.",
                new ClearOpeningAddOptions() { Tool = this },
                AssistantContentStyle.Normal,
                true
            );
        }

        protected override Resolv.CMF.CMFName OpeningClassName
        {
            get { return new ClassName(this.GetSystem(), this.Environment.Root.Id, ClearOpening.EntityType.CMF_CLASSNAME); }
        }

        public override bool OpeningIsFixedSize
        {
            get { return false; }
        }


        protected override OpeningArgs DoNewOpeningCreateCommandArgs(Building building)
        {
            return new ClearOpeningArgs(building);
        }

        protected override OpeningCreateCommand DoNewOpeningCreateCommand(OpeningArgs args)
        {
            return new OpeningClearCreateCommand((ClearOpeningArgs)args, null);
        }

        /// <summary>
        /// Instantiates/Initialises a new opening view model based on this tool
        /// </summary>
        /// <returns></returns>
        public override OpeningAddOptionsViewModel GetNewOptionsViewModel()
        {
            if (this.Environment == null)
                throw new InvalidOperationException("AddOpeningFixedTool is not properly initialised with an Environment reference. Cannot get New Options View Model");

            // RETURN: View model, initialised with criteria for generating a list 
            //         of available openings
            return new OpeningClearAddOptionsViewModel(this);
        }

        public override bool RakingBeamInsertionPointsEnabled
        {
            get { return true; }
        }

        #endregion

    }
}
