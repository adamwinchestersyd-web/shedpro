using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.Commanding;
using ForeSite.Presentation.Controls.AssistantOptions;
using ForeSite.UI;
using Resolv.CMF;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF.Schema;

namespace ForeSite.Designer.Tools
{
    class AddOpeningPADoorTool : AddOpeningFixedTool
    {
        #region Constructors

        public AddOpeningPADoorTool() 
            : base()
        {
            _icon = global::System.Windows.Application.Current.Resources["icon_toolbox_openings_addpadoortool"] as DrawingImage;
        }

        #endregion Constructors




        #region AddOpeningTool Implementation

        public override string Label
        {
            get { return "Add Personal Access Door"; }
        }

        public override string Description
        {
            get { return "Insert a Personal Access (PA) Door into an existing wall"; }
        }

        protected override AssistantContent GetAssistantContentForStep1()
        {
            return new AssistantContent(
                "Add Personal Access Door",
                "Select a point on the plan at which you would like to insert the new personal access door.",
                new FixedOpeningAddOptions() { Tool = this },
                AssistantContentStyle.Normal,
                true
            );
        }

        protected override AssistantContent GetAssistantContentForStep2()
        {
            return new AssistantContent(
                "Confirm PA Door Placement",
                "You may adjust the size of the new personal access door. When you are ready to commit, click Done.",
                new FixedOpeningAddOptions() { Tool = this },
                AssistantContentStyle.Normal,
                true
            );
        }

        protected override Resolv.CMF.CMFName OpeningClassName
        {
            get { return new ClassName(this.GetSystem(), this.Environment.Root.Id, PADoor.EntityType.CMF_CLASSNAME); }
        }


        protected override OpeningArgs DoNewOpeningCreateCommandArgs(Building building)
        {
            return new OpeningPADoorCreateCommandArgs(building);
        }

        protected override OpeningCreateCommand DoNewOpeningCreateCommand(OpeningArgs args)
        {
            return new OpeningPADoorCreateCommand((OpeningPADoorCreateCommandArgs)args, null);
        }

        public override bool RakingBeamInsertionPointsEnabled
        {
            get { return false; }
        }

        #region FixedOpeningAddTool Implementation

        /// <summary>
        /// Gets the name of the Opening Definition (Supplier Part) Class used for this tool
        /// </summary>
        public override string OpeningDefinitionClassName { get { return PADoorSupplierPart.EntityType.CMF_CLASSNAME; } }

        /// <summary>
        /// Gets the descriptive name of the opening definition class (e.g. "window" or "pa door" or "sliding door")
        /// </summary>
        public override string OpeningDefinitionLabel { get { return "Door"; } }

        /// <summary>
        /// Gets the label to display against the OpeningFinish property (e.g. 
        /// "PA Door Finish" or "Window Frame Finish")
        /// </summary>
        public override string OpeningFinishLabel { get { return "Door Finish"; } }

        #endregion // FixedOpeningAddTool Implementation

        #endregion

    }
}
