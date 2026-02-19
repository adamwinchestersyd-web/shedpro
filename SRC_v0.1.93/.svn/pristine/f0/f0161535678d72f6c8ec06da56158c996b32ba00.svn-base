using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

using Resolv.CMF.Commanding;
using ForeSite.Designer.BuildingModel;

using Resolv.CMF;
using Resolv.CMF.Entities;

namespace ForeSite.Designer.BuildingValidation
{
    public enum ValidationMessageType : int
    {
        Information = 1,
        Warning = 2,
        Error = 3
    }


    public abstract class ValidationMessage
    {
        /// <summary>
        /// Inserts a clickable link to the specified component into the specified string 
        /// template at the {0} placeholder.
        /// </summary>
        /// <param name="template"></param>
        /// <param name="linkTarget"></param>
        /// <param name="linkText"></param>
        /// <returns></returns>
        public static string GetLabelWithLink(string template, Component linkTarget, string linkText = null)
        {
            // STEP 1: Determine markup for link
                string linkMarkup;

                // 1a) Set link text to target component name if possible
                    if (String.IsNullOrEmpty(linkText))
                    {
                        if (linkTarget != null)
                        {
                            linkText = NamedCMFObject.GetTitleOrNameOrIdentity(linkTarget);
                        }
                    }

                // 1b) Generate working link, or simply provide non-clickable 
                //     text based on the link text (if provided)
                    if (linkTarget != null && !String.IsNullOrEmpty(linkTarget.Name))
                    {
                        linkMarkup = String.Concat(
                            "<Hyperlink NavigateUri=\"component:", 
                            linkTarget.Name, 
                            "\">", 
                            linkText,
                            "</Hyperlink>"
                        );
                    }
                    else if (!String.IsNullOrEmpty(linkText))
                    {
                        linkMarkup = linkText;
                    }
                    else
                    {
                        linkMarkup = "";
                    }

            // RETURN: Link inserted wherever {0} token is placed
                return string.Format(
                    template,
                    linkMarkup
                );
        }



        /* TODO: Implement some sort of ValidationMessage class for the Resolv.CMF and 
                 derive from it to get a BuildingValidation.ValidationMessage class.
         */

        private ValidationMessageType _type;

        private string _componentName;
        private int _messageId;
        private string _label;
        private string _description;


        private List<Solution> _solutions;


        protected ValidationMessage(BuildingDesignEnvironment environment, Component target, int messageId, ValidationMessageType type, string label, string description)
        {
            this.Environment = environment;

            this._componentName = target.Name;
            if (String.IsNullOrEmpty(this._componentName))
            {
                this._componentName = target.Identifier.ToString();
            }

            this.Type = type;
            this._messageId = messageId;

            this._label = label;
            this._description = description;

            this.Target = target;
        }


        public BuildingDesignEnvironment Environment
        {
            get;
            protected set;
        }


        public ValidationMessageType Type
        {
            get { return _type; }
            protected set
            {
                switch (value)
                {
                    case ValidationMessageType.Information:
                    case ValidationMessageType.Warning:
                    case ValidationMessageType.Error:
                        _type = value;
                        return;

                    default:
                        throw new ArgumentOutOfRangeException("value", "ValidationMessage.Type must be a valid ValidationMessageType value");
                }
                
                
            }
        }

        /// <summary>
        /// Unique identifier for the message, consisting of the unique identifier 
        /// of the component that the message relates to - plus the ID of the 
        /// particular error/warning message. It is used to track which info or 
        /// warning messages have been "dismissed" by users.
        /// </summary>
        public string Name
        {
            get { return String.Concat(_componentName, "_", _messageId.ToString(CultureInfo.InvariantCulture)); }
        }

        public string Label
        {
            get { return _label; }
            set { _label = value; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        /// <summary>
        /// Used to store a list of CommandSets, which can be presented to the user as 
        /// "fixes" for whatever condition is described by the message
        /// </summary>
        public List<Solution> Solutions
        {
            get 
            {
                if (_solutions == null)
                {
                    _solutions = new List<Solution>();
                    InitializeSolutions(_solutions);
                }

                return _solutions;
            }
        }

        public Component Target
        {
            get;
            protected set;
        }


        protected abstract void InitializeSolutions(List<Solution> solutions);

    }
}
