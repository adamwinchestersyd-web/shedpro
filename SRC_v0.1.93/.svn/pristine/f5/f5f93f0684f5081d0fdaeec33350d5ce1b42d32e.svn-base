 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
 using ForeSite.CMF.Entities.Inventory.SupplierParts;
 using ForeSite.Designer.BuildingModel;
 using ForeSite.Designer.Commanding;
 using ForeSite.Presentation.Controls.AssistantOptions;
 using ForeSite.UI;
 using Resolv.CMF;
 using Resolv.CMF.Schema;

namespace ForeSite.Designer.Tools
{
    public class AddOpeningSlidingGlassDoorTool: AddOpeningFixedTool
    {

        #region Constructors

        public AddOpeningSlidingGlassDoorTool() 
            : base()
        {
            _icon = System.Windows.Application.Current.Resources["icon_toolbox_openings_addslidingglassdoortool"] as DrawingImage;

            this.OpeningYAnchor = ModelAxisDirection.Top;
            this.OpeningYTop = 2100;
        }

        #endregion Constructors




        #region AddOpeningTool Implementation

        public override string Label
        {
            get { return "Add Sliding Glass Door"; }
        }

        public override string Description
        {
            get { return "Insert an aluminium framed sliding glass door into an existing wall"; }
        }

        protected override AssistantContent GetAssistantContentForStep1()
        {
            return new AssistantContent(
                "Add Sliding Door",
                "Select a point on the plan at which you would like to insert the new door.",
                new FixedOpeningAddOptions() { Tool = this },
                AssistantContentStyle.Normal,
                true
            );
        }

        protected override AssistantContent GetAssistantContentForStep2()
        {
            return new AssistantContent(
                "Confirm Sliding Door Placement",
                "You may adjust the size of the new door. When you are ready to commit, click Done.",
                new FixedOpeningAddOptions() { Tool = this },
                AssistantContentStyle.Normal,
                true
            );
        }

        protected override Resolv.CMF.CMFName OpeningClassName
        {
            get { return new ClassName(this.GetSystem(), this.Environment.Root.Id, SlidingGlassDoor.EntityType.CMF_CLASSNAME); }
        }

        protected override OpeningArgs DoNewOpeningCreateCommandArgs(Building building)
        {
            return new OpeningWindowCreateCommandArgs(building);
        }

        protected override OpeningCreateCommand DoNewOpeningCreateCommand(OpeningArgs args)
        {
            return new OpeningWindowCreateCommand((OpeningWindowCreateCommandArgs)args, null);
        }

        public override bool RakingBeamInsertionPointsEnabled
        {
            get { return false; }
        }

        #region FixedOpeningAddTool Implementation

        /// <summary>
        /// Gets the name of the Opening Definition (Supplier Part) Class used for this tool
        /// </summary>
        public override string OpeningDefinitionClassName { get { return SlidingGlassDoorSupplierPart.EntityType.CMF_CLASSNAME; } }

        /// <summary>
        /// Gets the descriptive name of the opening definition class (e.g. "window" or "pa door" or "sliding door")
        /// </summary>
        public override string OpeningDefinitionLabel { get { return "Sliding Glass Door"; } }

        /// <summary>
        /// Gets the label to display against the OpeningFinish property (e.g. 
        /// "PA Door Finish" or "Window Frame Finish")
        /// </summary>
        public override string OpeningFinishLabel { get { return "Door Frame Finish"; } }

        #endregion // FixedOpeningAddTool Implementation

        #endregion // AddOpeningTool Implementation

    }
}
