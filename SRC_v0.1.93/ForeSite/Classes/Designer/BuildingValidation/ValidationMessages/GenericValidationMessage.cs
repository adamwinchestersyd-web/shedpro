using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.BuildingModel;

namespace ForeSite.Designer.BuildingValidation.ValidationMessages
{
    public sealed class GenericValidationMessage : ValidationMessage
    {
        internal const int DEFAULTMESSAGEID = 100000;


        public GenericValidationMessage(BuildingDesignEnvironment environment, Component target, ValidationMessageType type, string label, string description, int messageId = DEFAULTMESSAGEID)
            : base(environment, target, messageId, type, label, description)
        {
        }



        protected override void InitializeSolutions(List<Solution> solutions)
        {
            // Do nothing
            
        }
    }
}
