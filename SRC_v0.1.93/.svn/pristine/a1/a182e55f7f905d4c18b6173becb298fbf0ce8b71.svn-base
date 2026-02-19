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
    class AddOpeningWindowTool: AddOpeningFixedTool
    {

        #region Constructors

        public AddOpeningWindowTool() 
            : base()
        {
            _icon = System.Windows.Application.Current.Resources["icon_toolbox_openings_addwindowtool"] as DrawingImage;

            this.OpeningYAnchor = ModelAxisDirection.Top;
            this.OpeningYTop = 2100;
        }

        #endregion Constructors




        #region AddOpeningTool Implementation

        public override string Label
        {
            get { return "Add Window"; }
        }

        public override string Description
        {
            get { return "Insert an aluminium framed window or sliding-glass door into an existing wall"; }
        }

        protected override AssistantContent GetAssistantContentForStep1()
        {
            return new AssistantContent(
                "Add Window",
                "Select a point on the plan at which you would like to insert the new Window.",
                new FixedOpeningAddOptions() { Tool = this },
                AssistantContentStyle.Normal,
                true
            );
        }

        protected override AssistantContent GetAssistantContentForStep2()
        {
            return new AssistantContent(
                "Confirm Window Placement",
                "You may adjust the size of the new window. When you are ready to commit, click Done.",
                new FixedOpeningAddOptions() { Tool = this },
                AssistantContentStyle.Normal,
                true
            );
        }

        protected override Resolv.CMF.CMFName OpeningClassName
        {
            get { return new ClassName(this.GetSystem(), this.Environment.Root.Id, Window.EntityType.CMF_CLASSNAME); }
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
        public override string OpeningDefinitionClassName { get { return WindowSupplierPart.EntityType.CMF_CLASSNAME; } }

        /// <summary>
        /// Gets the descriptive name of the opening definition class (e.g. "window" or "pa door" or "sliding door")
        /// </summary>
        public override string OpeningDefinitionLabel { get { return "Window"; } }

        /// <summary>
        /// Gets the label to display against the OpeningFinish property (e.g. 
        /// "PA Door Finish" or "Window Frame Finish")
        /// </summary>
        public override string OpeningFinishLabel { get { return "Window Frame Finish"; } }

        #endregion // FixedOpeningAddTool Implementation


        #endregion // AddOpeningTool Implementation

    }
}
