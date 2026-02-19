using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Tools;
using Resolv.CMF;
using Resolv.CMF.Commanding;


namespace ForeSite.Designer.BuildingValidation.Solutions
{

    /// <summary>
    /// A solution provides a means to automatically resolve a validation issue
    /// </summary>
    public sealed class CommandSolution : Solution
    {
        #region Constructors

        public CommandSolution(ValidationMessage message, string label, string description, Command command) 
            : base(message, label, description)
        {
            this.Command = command;
            this.Command.Environment = this.Environment;
        }

        public CommandSolution(BuildingDesignEnvironment environment, string label, string description, Command command)
            : base(environment, label, description)
        {
            this.Command = command;
            this.Command.Environment = this.Environment;
        }

        #endregion // Constructors

        public Command Command
        {
            get;
            private set;
        }

        protected override bool PerformSolution()
        {
            // TODO: Execute command in building environment
            OperationResult result = this.Command.Execute();

            return ((result & OperationResult.Success) == OperationResult.Success);
        }

    }
}
