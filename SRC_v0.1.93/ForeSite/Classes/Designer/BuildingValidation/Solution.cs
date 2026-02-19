using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Tools;
using Resolv.CMF;


namespace ForeSite.Designer.BuildingValidation
{

    /// <summary>
    /// A solution provides a means to automatically resolve a validation issue
    /// </summary>
    public abstract class Solution
    {
        private BuildingDesignEnvironment _environment;

        #region Constructors

        protected Solution(ValidationMessage message, string label, string description)
        {
            this.Message = message;
            this.Label = label;
            this.Description = description;
        }

        //YingZ: maybe eventually we'll have access to a 'formatter' message class, which can provide
        //us with the correct BuildingDesignEnvironment. But for now, before the formatter is
        //in place, I'm adding this constuctor that takes a ref to environment directly.
        //See DimensionSetOptions for the reason why we need this
        protected Solution(BuildingDesignEnvironment environment, string label, string description)
        {
            this.Environment = environment;
            this.Label = label;
            this.Description = description;
        }

        #endregion // Constructors



        #region Public Properties


        public BuildingDesignEnvironment Environment
        {
            get { return (_environment != null) ? _environment : ((this.Message != null) ? this.Message.Environment : null); }
            private set { _environment = value; }
        }

        /// <summary>
        /// A reference to the validation message that is associated with this solution
        /// </summary>
        public ValidationMessage Message
        {
            get;
            protected set;
        }


        public string Label
        {
            get;
            set;
        }

        public string Description
        {
            get;
            set;
        }

        #endregion  // Public Properties


        #region Public Methods

        public OperationResult Perform()
        {
            bool result = PerformSolution();

            if (result)
                return OperationResult.Success;
            else
                return OperationResult.Failure;
        }


        #endregion // Public Methods


        #region Implementation Details

        // Performs the selected action
        protected abstract bool PerformSolution();

        #endregion // Implementation Details



        #region Private Members

        protected Tool LaunchTool(string toolName, ToolArgs toolArgs, ToolFinishedEventHandler toolFinishedCallback)
        {
            // STEP 1: Check State
                if (this.Environment == null)
                    throw new InvalidOperationException("Cannot launch tool from Solution without a valid Environment reference");

            // STEP 2: Raise event (via design environment) to launch tool
                Tool result = null;
                //this.Environment.RequestCurrentToolFinish();
                this.Environment.RequestToolStart(toolName, toolArgs, toolFinishedCallback, out result);

            // RETURN: Reference to launched tool
            return result;
        }

        #endregion // Private Members



    }
}
