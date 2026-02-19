using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingValidation.Solutions;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingValidation.ValidationMessages
{
    class PropertyInvalidMessage : ValidationMessage
    {
        public const int MESSAGEID = 5000;


        public PropertyInvalidMessage(BuildingDesignEnvironment environment, Component target, PropertyValue targetPropertyValue, PropertyValuePolicy targetPropertyValuePolicy, string labelTemplate = "{2} is invalid in <Hyperlink NavigateUri=\"component:{1}\">{0}</Hyperlink>", string description = "")
            : base(environment, target, MESSAGEID, ValidationMessageType.Error, "", description)
        {
            // STEP 1: Validate arguments
                if (targetPropertyValue == null)
                    throw new ArgumentNullException("targetPropertyValue");

                var targetProperty = targetPropertyValue.Property;
                if (targetProperty == null)
                    throw new ArgumentException("Property Value not initialised correctly with a reference to the associated property definition");

                if (targetPropertyValuePolicy == null)
                {
                    targetPropertyValuePolicy = target.GetPropertyValuePolicy(targetProperty);
                    if (targetPropertyValuePolicy == null)
                    {
                        throw new InvalidOperationException(String.Format("Could not get Property Value Policy for property \"{0}\". Cannot initialise a PropertyInvalidMessage for this property.", targetProperty.Name));
                    }
                }

            // STEP 2: Store reference to target dim and descriptive label (overridable)
                this.Target = target;
                this.TargetProperty = targetProperty;
                this.TargetPropertyValue = targetPropertyValue;
                this.TargetPropertyValuePolicy = targetPropertyValuePolicy;
                
            // STEP 3: Prepare Message
                string targetTitle = Entity.GetTitleOrName(this.Target);
                if (String.IsNullOrEmpty(targetTitle))
                {
                    targetTitle = this.Target.Class.Title;
                }

                this.Label = string.Format(
                                labelTemplate,
                                targetTitle,
                                this.Target.Name,
                                this.TargetProperty.GetTitleOrName(),
                                this.Target.GetTitleOrName()
                             );

                if (!String.IsNullOrWhiteSpace(description))
                {
                    this.Description = description;
                } else
                {
                    RefreshDescription();
                }

                
                
        }

        protected void RefreshDescription()
        {
            MessageCollection messages = new MessageCollection();
            this.TargetPropertyValuePolicy.IsValueValid(this.TargetPropertyValue, ref messages);

            if (messages == null || messages.Count == 0)
            {
                this.Description = "";
                return;
            }

            StringBuilder description = new StringBuilder();
            for (int idx = 0; idx < messages.Count; idx++)
            {
                if (idx > 0)
                {
                    description.Append("\r\n");
                }

                var message = messages[idx];

                if (!String.IsNullOrEmpty(message.Title))
                {
                    description.AppendLine(message.Title);
                }

                if (!String.IsNullOrEmpty(message.Description))
                {
                    description.AppendLine(message.Description);
                }
            }
            this.Description = description.ToString();

        }


        #region Public Properties

        public PropertyValue TargetPropertyValue { get; protected set; }
        public Property TargetProperty { get; protected set; }
        public PropertyValuePolicy TargetPropertyValuePolicy { get; protected set; }

        #endregion // Public Properties



        protected override void InitializeSolutions(List<Solution> solutions)
        {
            // SOLUTION 1: Assign one of a fixed list of valid values
                Property property = this.TargetProperty;
                SimplePropertyValuePolicy simplePropertyValuePolicy = this.TargetPropertyValuePolicy as SimplePropertyValuePolicy;


                if (simplePropertyValuePolicy == null) 
                    return;

                var valuePolicy = simplePropertyValuePolicy.ValuePolicy;
                var valuePolicyFixedOptions = valuePolicy as IValueOptionsList;

                if (valuePolicyFixedOptions == null) 
                    return;

                foreach (var value in valuePolicyFixedOptions.ValueOptions)
                {
                    string solutionLabel = String.Concat("Set to ", value.Label);
                    string commandLabel = String.Format("Set {0} to {1}", TargetProperty.GetTitleOrName(), value.Label);


                    CMFSimplePropertySetCommand command = new CMFSimplePropertySetCommand(
                        commandLabel,
                        "",
                        this.Target,
                        this.TargetProperty.Name,
                        value.Value,
                        PropertySetArgs.UserSpecifiedValue
                        );

                    solutions.Add(
                        new CommandSolution(
                            this,
                            solutionLabel,
                            "",
                            command
                            )
                        );
                }
        }
    }
}
