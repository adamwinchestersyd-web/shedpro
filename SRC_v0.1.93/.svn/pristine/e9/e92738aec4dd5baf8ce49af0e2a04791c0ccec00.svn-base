using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Tools;
using ForeSite.Designer.WindCode;
using Resolv.Extensions.System;
using Resolv.WPF.MVVM;

namespace ForeSite.Presentation.Controls.AssistantOptions
{
    public abstract class ToolViewModel<TTool> : ViewModel<Tool> where TTool : Tool
    {
        #region Field Declarations

        private TTool _tool;

        #endregion // Field Declarations


        #region Constructors

        protected ToolViewModel(Tool tool)
            : base(tool)
        {
        }

        #endregion // Constructors


        #region Public Properties (General)


        public BuildingDesignEnvironment Environment
        {
            get
            {
                const string C_ERROR_MESSAGE = "Internal Error: Cannot get reference to BuildingDesignEnvironment in OpeningAddOptionsViewModel";

                if (this.Tool == null)
                    throw new Exception(String.Concat(C_ERROR_MESSAGE, ". Tool reference is null"));

                var env = this.Tool.Environment;
                if (env == null)
                    throw new Exception(String.Concat(C_ERROR_MESSAGE, ". Tool is not initialised with an environment"));

                var result = env as BuildingDesignEnvironment;
                if (result == null)
                    throw new Exception(String.Concat(C_ERROR_MESSAGE, ". Tool environment is not a BuildingDesignEnvironment"));

                return result;
            }
        }

        public Building Building
        {
            get
            {
                const string C_ERROR_MESSAGE = "Internal Error: Cannot get reference to Building in OpeningAddOptionsViewModel";

                var result = this.Environment.Building;
                if (result == null)
                    throw new Exception(String.Concat(C_ERROR_MESSAGE, ". Environment building reference is not set"));

                return result;
            }
        }


        public WindCode WindCode
        {
            get
            {
                const string C_ERROR_MESSAGE = "Internal Error: Cannot get reference to Wind Code in OpeningAddOptionsViewModel";

                var result = this.Building.WindCode;
                if (result == null)
                    throw new Exception(String.Concat(C_ERROR_MESSAGE, ". Building is not correctly initialised. There is no have Wind Code set"));

                return result;
            }
        }

        public WindCodeSettings WindCodeSettings
        {
            get
            {
                const string C_ERROR_MESSAGE = "Internal Error: Cannot get reference to Wind Code Settings in OpeningAddOptionsViewModel";

                var result = this.WindCode.Settings;
                if (result == null)
                    throw new Exception(String.Concat(C_ERROR_MESSAGE, ". Building Wind Code does not contain a Settings object"));

                return result;
            }
        }








        public TTool Tool
        {
            get { return Converters.CastTo<TTool>(this.ModelNative, "ToolViewModel has been passed incorrect Tool type as a Model. Was expecting a {0} but got {1}"); }
        }

        #endregion // Public Properties (General)
    }
}
