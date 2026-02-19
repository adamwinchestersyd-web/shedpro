using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Tools;
using Resolv.CMF;
using Resolv.CMF.Commanding;

using System.Diagnostics;

namespace ForeSite.Designer.BuildingValidation.Solutions
{

    /// <summary>
    /// A solution provides a means to automatically resolve a validation issue
    /// </summary>
    public sealed class InsertBaySolution : Solution
    {
        private InsertPortalFrameToolStartArgs _toolArgs;

        #region Constructors

        public InsertBaySolution(ValidationMessage message, string label, string description, InsertPortalFrameToolStartArgs toolArgs) 
            : base(message, label, description)
        {
            _toolArgs = toolArgs;
        }

        #endregion // Constructors


        protected override bool PerformSolution()
        {
            Tool tool = this.LaunchTool("InsertPortalFrameTool", _toolArgs, this.HandleInsertPortalFrameToolFinish);

            return (tool != null);
        }


        private void HandleInsertPortalFrameToolFinish(Tool tool, ToolFinishedArgs args)
        {
            // This runs when user has completed or aborted the add portal frame command

            // DEBUG CODE:
            //Debug.Print("Got finished event from tool {0}", tool.Name);
        }

    }
}

