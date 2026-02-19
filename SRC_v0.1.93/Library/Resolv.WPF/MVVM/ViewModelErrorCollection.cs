using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Resolv.WPF.MVVM
{
    public delegate bool ViewModelPropertyValidationDelegate(string propertyName);

    /// <summary>
    /// Collection of property errors, used in conjunction with a ViewModel-derived object
    /// </summary>
    public class ViewModelErrorCollection : KeyedCollection<string, ViewModelPropertyErrors>
    {
        protected override string GetKeyForItem(ViewModelPropertyErrors item)
        {
            return item.PropertyName;
        }


        public void FlagPropertyRequiresValidation(string propertyName)
        {
            this.Remove(propertyName);
        }

        /// <summary>
        /// Returns the errors collection for the specified property, creating a 
        /// new collection if necessary
        /// </summary>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public ViewModelPropertyErrors GetOrCreateErrors(string propertyName)
        {
            if (!this.Contains(propertyName))
                this.Add(new ViewModelPropertyErrors(propertyName));

            return this[propertyName];
        }

        public void AddError(string propertyName, ViewModelPropertyError error)
        {
            var errors = GetOrCreateErrors(propertyName);

            if (errors.Contains(error.Code))
                return;

            errors.Add(error);
        }

        public void AddError(string propertyName, string errorCode, string errorMessage)
        {
            var errors = GetOrCreateErrors(propertyName);

            if (errors.Contains(errorCode))
                return;

            errors.Add(new ViewModelPropertyError(errorCode, errorMessage));
        }

        public void RemoveError(string propertyName, string errorCode)
        {
            if (!this.Contains(propertyName))
            {
                this.Add(new ViewModelPropertyErrors(propertyName));
                return;  // No need to go any further. Collection will be empty
            }

            var errors = this[propertyName];
            if (!errors.Contains(errorCode)) return;

            errors.Remove(errorCode);
        }

        public void RemoveAllErrors(string propertyName)
        {
            if (!this.Contains(propertyName))
            {
                this.Add(new ViewModelPropertyErrors(propertyName));
                return; // No need to go any further. Collection will be empty
            }

            this[propertyName].Clear();
        }

        /// <summary>
        /// Returns the errors collection for the specified property, performing validation if required
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="validator"></param>
        /// <returns></returns>
        public ViewModelPropertyErrors GetErrors(string propertyName, ViewModelPropertyValidationDelegate validator)
        {
            if (validator == null)
                throw new ArgumentNullException("validator");

            if (!this.Contains(propertyName))
                validator(propertyName);

            return GetErrors(propertyName);
        }

        /// <summary>
        /// Returns the errors collection for the specified property. Will THROW an error if the 
        /// specified property has not been validated
        /// </summary>
        /// <param name="propertyName"></param>
        /// <returns></returns>
        public ViewModelPropertyErrors GetErrors(string propertyName)
        {
            if (!this.Contains(propertyName))
                throw new InvalidOperationException(String.Format("Validation status for property {0} is unknown!", propertyName));

            return this[propertyName];
        }


        public string GetErrorsText(string propertyName, ViewModelPropertyValidationDelegate validator, string errorFormat = "{0}", string errorSeparator = "\n")
        {
            var errors = GetErrors(propertyName, validator);
            return errors.GetText(errorFormat, errorSeparator);
        }


        public string GetErrorsText(string propertyName, string errorFormat = "{0}", string errorSeparator = "\n")
        {
            var errors = GetErrors(propertyName);
            return errors.GetText(errorFormat, errorSeparator);
        }

    }

    /// <summary>
    /// Collection of property-specific errors. Contained within a ViewModelErrorCollection.
    /// </summary>
    public sealed class ViewModelPropertyErrors : KeyedCollection<string, ViewModelPropertyError>
    {
        public ViewModelPropertyErrors(string propertyName)
        {
            this.PropertyName = propertyName;
        }


        public string PropertyName { get; private set; }

        protected override string GetKeyForItem(ViewModelPropertyError item)
        {
            return item.Code;
        }



        public void Add(string errorCode, string errorMessage)
        {
            if (this.Contains(errorCode))
                return;

            this.Add(new ViewModelPropertyError(errorCode, errorMessage));
        }

        public string GetText(string errorFormat = "{0}", string errorSeparator = "\n")
        {
            if (this.Count == 0)
                return null;

            var result = new StringBuilder();
            int count = 0;
            foreach (var error in this)
            {
                if (count > 0)
                    result.Append(errorSeparator);

                result.AppendFormat(errorFormat, error.Message);

                count++;
            }

            return result.ToString();
        }
    }

    /// <summary>
    /// An individual error message. Instances of this class are contained within a 
    /// per-property ViewModelPropertyErrors collection
    /// </summary>
    public class ViewModelPropertyError
    {
        public ViewModelPropertyError(string code, string message)
        {
            this.Code = code;
            this.Message = message;
        }


        public string Code { get; set; }
        public string Message { get; set; }

    }
}
