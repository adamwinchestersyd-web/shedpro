using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF
{
    public enum MessageType
    {
        Warning = 2,
        Information = 1,
        ValidationError = 3,
        SystemError = 4
    }


    /// <summary>
    /// Represents a single message, which may be displayed to the user. Various operations 
    /// will return a collection of such messages for the presentation layer to show to 
    /// the user.
    /// </summary>
    public class Message
    {
        public Message(MessageType type, string title, string description) 
        {
            Type = type;
            Title = title;
            Description = description;
        }

        public Message(MessageType type, string title, string description, string code)
            : this(type, title, description)
        {
            Code = code;
        }


        /// <summary>
        /// Enum value identifying the basic nature of the message (validation error vs warning vs information-only etc)
        /// </summary>
        public MessageType Type
        {
            get;
            set;
        }

        /// <summary>
        /// Internal identifier for the message/error
        /// </summary>
        public string Code
        {
            get;
            set;
        }

        /// <summary>
        /// Short version of the message (e.g. "Angle value invalid")
        /// </summary>
        public string Title
        {
            get;
            set;
        }

        /// <summary>
        /// Detailed / "helpful" version of the message (e.g. "The angle must be a whole number between 0 and 360")
        /// </summary>
        public string Description
        {
            get;
            set;
        }


        public override string ToString()
        {
            return this.ToString(true, true, false);
        }

        /// <summary>
        /// Gets a string representation of the message contents for display, optionally including 
        /// the message type and code and description. If includeDescription is set to false then 
        /// the description may still be included, if the message has no title.
        /// </summary>
        /// <param name="includeType"></param>
        /// <param name="includeCode"></param>
        /// <param name="includeDescription"> </param>
        /// <returns></returns>
        public string ToString(bool includeType, bool includeCode, bool includeDescription)
        { 
            var result = new StringBuilder();

            if (includeType)
            {
                result.Append("[");
                result.Append(this.Type.ToString());
                result.Append("] ");   
            }

            if (includeCode && !String.IsNullOrEmpty(this.Code))
            {
                result.Append(this.Code);
                result.Append(": ");                    
            }

            if (!String.IsNullOrEmpty(this.Title))
            {
                result.Append(this.Title);
            }

            if (!String.IsNullOrEmpty(this.Description))
            {
                if (includeDescription && !String.IsNullOrEmpty(this.Title))
                    result.Append(". ");

                if (includeDescription || String.IsNullOrEmpty(this.Title))
                    result.Append(this.Description);
            }

            return result.ToString();
        }
    }
}
