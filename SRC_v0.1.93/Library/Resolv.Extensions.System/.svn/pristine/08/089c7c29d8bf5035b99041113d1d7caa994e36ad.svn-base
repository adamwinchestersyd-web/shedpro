using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.Exceptions
{
    /// <summary>
    /// Basic implementation of IUserException
    /// </summary>
    public class UserException : Exception, IUserException
    {
        #region Constructors

        public UserException() : base()
        {
            
        }

        public UserException(string message, string description, string title, bool isIgnorable = false, bool isFatal = false) 
            : base(message)
        {
            this.InitFields(description, title, isIgnorable, isFatal);
        }

        public UserException(string message, string description, string title, Exception innerException, bool isIgnorable = false, bool isFatal = false)
            : base(message, innerException)
        {
            this.InitFields(description, title, isIgnorable, isFatal);
        }

        private void InitFields(string description, string title, bool isIgnorable, bool isFatal)
        {
            this.Title = title;
            this.Description = description;

            this.IsFatal = isFatal;
            this.IsIgnorable = isIgnorable;
        }

        #endregion // Constructors


        public bool IsIgnorable { get; set; }

        public bool IsFatal { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }
    }
}
