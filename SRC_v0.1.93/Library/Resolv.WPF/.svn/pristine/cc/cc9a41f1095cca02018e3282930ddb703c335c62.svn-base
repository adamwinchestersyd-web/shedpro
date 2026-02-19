using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;

namespace Resolv.WPF.MVVM
{
    public abstract class ViewModelBase : INotifyPropertyChanged, IDataErrorInfo
    {
        #region Field Declarations

        private CultureInfo _culture;
        private bool? _isValid;
        private ViewModelErrorCollection _validationErrors;

        #endregion // Field Declarations


        #region Constructors

        protected ViewModelBase(CultureInfo culture = null)
        {
            this.Culture = culture ?? CultureInfo.CurrentCulture;
        }

        #endregion // Constructors


        #region Events

        public event EventHandler IsValidChanged;

        protected void OnIsValidChanged(EventArgs e)
        {
            EventHandler handler = IsValidChanged;
            if (handler != null) handler(this, e);
        }

        #endregion // Events



        #region Public Properties (General)

        public CultureInfo Culture
        {
            get { return _culture; }
            set
            {
                if (_culture == value) return;

                _culture = value;

                OnPropertyChanged("Culture");
            }
        }

        public bool IsValid
        {
            get
            {
                if (this._isValid == null)
                {
                    RefreshIsValid();
                }

                // ReSharper disable PossibleInvalidOperationException
                return this._isValid.Value;
                // ReSharper restore PossibleInvalidOperationException
            }
            set
            {
                if (this._isValid == value)
                    return;

                this._isValid = value;

                OnPropertyChanged("IsValid");
                OnIsValidChanged(new EventArgs());
            }
        }


        #region Public Properties (ModelView Properties)

        public ViewModelErrorCollection ValidationErrors
        {
            get
            {
                return this._validationErrors ?? (this._validationErrors = new ViewModelErrorCollection());
            }
        }

        #endregion // Public Properties (ModelView Properties)


        /// <summary>
        /// Sends property changed notifications for all view model properties
        /// </summary>
        public void RefreshBindings()
        {
            foreach (string propertyName in this.ViewModelPropertyNames)
            {
                this.OnPropertyChanged(propertyName);
            }
        }

        protected void RefreshIsValid()
        {
            // Refresh validity
            this.IsValid = DoGetIsValid();
        }

        protected virtual bool DoGetIsValid()
        {
            var propertyNames = this.ViewModelPropertyNames;
            if (propertyNames == null)
                return true;

            foreach (var propertyName in propertyNames)
            {
                if (!DoGetIsPropertyValid(propertyName))
                    return false;   // RETURN: Invalid
            }

            // All properties tested ok (0 errors each). RETURN: Valid
            return true;
        }


        public bool IsPropertyValid(string propertyName)
        {
            if (String.IsNullOrEmpty(propertyName))
                throw new ArgumentNullException("propertyName");

            return this.DoGetIsPropertyValid(propertyName);
        }

        public void CommitPropertyValue(string propertyName)
        {
            if (!DoTryCommitPropertyValue(propertyName))
            {
                throw new ArgumentOutOfRangeException(propertyName, String.Format("Property {0} is not recognised in ViewModel", propertyName));
            }
        }

        #endregion // Public Properties (General)






        #region ViewModel Implementation


        protected virtual bool DoGetIsPropertyValid(string propertyName)
        {
            return (this.ValidationErrors.GetErrors(propertyName, this.ValidatePropertyValue).Count == 0);
        }


        public abstract string[] ViewModelPropertyNames { get; }


        public bool ValidatePropertyValue(string propertyName)
        {
            // STEP 1: Ensure that the errors collection is cleared / initialised
                this.ValidationErrors.RemoveAllErrors(propertyName);

            // STEP 2: Attempt to validate property
                bool result;
                if (!DoTryValidatePropertyValue(propertyName, out result))
                {
                    throw new ArgumentOutOfRangeException("propertyName", String.Format("Property {0} is not recognised in ViewModel", propertyName));    
                }

            // RETURN: TRUE if the property is valid
            return result;
        }

        protected abstract bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid);


        protected abstract bool DoTryCommitPropertyValue(string propertyName);


        #endregion // ViewModel Implementation


        #region ViewModel Implementation Helpers


        #region String Parsable Field Getters/Setters



        protected string GetPropertyDisplayValue(string displayValue, string committedValue)
        {
            return displayValue ?? committedValue;
        }


        /// <summary>
        /// Checks to see whether the specified value is different to the current display or 
        /// committed value and, if so, FLAGs that the property requires validation. This method 
        /// will also update the specified displayValue field
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="newValue"></param>
        /// <param name="displayValue"></param>
        /// <param name="committedValue"></param>
        /// <returns></returns>
        protected bool TryFlagPropertyValue(string propertyName, string newValue, ref string displayValue, string committedValue)
        {
            // STEP 1: ABORT and RETURN FALSE if there is nothing to do
            if (String.Equals(GetPropertyDisplayValue(displayValue, committedValue), newValue, StringComparison.CurrentCulture))
                    return false;

            // STEP 2: Update "working" field
                displayValue = newValue;

            // STEP 3: FLAG that property needs validation
                this.FlagPropertyValue(propertyName);

            return true;
        }

        protected bool AssignPropertyValue(string propertyName, string newValue, ref string displayValue, string committedValue)
        {
            // STEP 1: Determine whether property value has changed
                if (!TryFlagPropertyValue(propertyName, newValue, ref displayValue, committedValue))
                    return false;

            // STEP 2: Validate property
                var validated = ValidatePropertyValue(propertyName);

            // STEP 3: Commit property value to model if valid
                if (validated)
                {
                    CommitPropertyValue(propertyName);
                    displayValue = null;
                }

            // STEP 4: RAISE PropertyChanged notification
                OnPropertyChanged(propertyName);

            // STEP 5: Refresh IsValid property
                RefreshIsValid();

            // RETURN: Property value changed
            return true;
        }


        #endregion // String Parsable Field Getters/Setters




        #region Strongly Typed Field Getters/Setters

        //protected delegate void PropertyValueFilter<T>(string propertyName, ref T value);


        protected T GetPropertyDisplayValue<T>(T displayValue, T committedValue, T emptyValue)
        {
            // OPTION 1: RETURN the working value if it is not empty
                if (!EqualityComparer<T>.Default.Equals(displayValue, emptyValue))
                    return displayValue;

            // OPTION 2: RETURN the backing value by default
                return committedValue;
        }


        protected bool AssignPropertyValue<T>(string propertyName, T newValue, ref T displayValue, T committedValue, T emptyValue)
        {
            // STEP 1: Determine whether property value has changed
                if (!TryFlagPropertyValue(propertyName, newValue, ref displayValue, committedValue, emptyValue))
                    return false;

            // STEP 2: Validate property
                var validated = ValidatePropertyValue(propertyName);

            // STEP 3: Commit property value to model if valid
                if (validated)
                {
                    CommitPropertyValue(propertyName);
                    displayValue = emptyValue;
                }

            // STEP 4: RAISE PropertyChanged notification
                OnPropertyChanged(propertyName);

            // STEP 5: Refresh IsValid property
                RefreshIsValid();

            // RETURN: Property value changed
            return true;
        }

        /// <summary>
        /// Checks to see whether the specified value is different to the current display or 
        /// committed value and, if so, FLAGs that the property requires validation. This method 
        /// will also update the specified displayValue field
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyName"></param>
        /// <param name="newValue"></param>
        /// <param name="displayValue"></param>
        /// <param name="committedValue"></param>
        /// <param name="emptyValue"> </param>
        /// <returns></returns>
        protected bool TryFlagPropertyValue<T>(string propertyName, T newValue, ref T displayValue, T committedValue, T emptyValue)
        {
            // STEP 1: ABORT and RETURN FALSE if there is nothing to do
                if (EqualityComparer<T>.Default.Equals(
                    GetPropertyDisplayValue(displayValue, committedValue, emptyValue), 
                    newValue)
                    )
                {
                    return false;   
                }

            // STEP 2: Update "working" field
                displayValue = newValue;

            // STEP 3: FLAG that property needs validation
                this.FlagPropertyValue(propertyName);

            // RETURN: Property has changed
            return true;
        }


        protected bool AssignPropertyValue<T>(string propertyName, T newValue, ref T displayValue)
        {
            // STEP 1: Determine whether property value has changed
                if (!TryFlagPropertyValue(propertyName, newValue, ref displayValue))
                    return false;

            // STEP 2: Validate property
                var validated = ValidatePropertyValue(propertyName);

            // STEP 3: RAISE PropertyChanged notification
                OnPropertyChanged(propertyName);

            // STEP 5: Refresh IsValid property
                if (this._isValid  == null || !(this._isValid.Value && validated))
                {
                    RefreshIsValid();
                }

            // RETURN: Property value changed
            return true;
        }

        /// <summary>
        /// Checks to see whether the specified value is different to the current display/committed 
        /// value and, if so, FLAGs that the property requires validation. This method 
        /// will also update the specified displayValue field
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="propertyName"></param>
        /// <param name="newValue"></param>
        /// <param name="displayValue"></param>
        /// <returns></returns>
        protected bool TryFlagPropertyValue<T>(string propertyName, T newValue, ref T displayValue)
        {
            // STEP 1: ABORT and RETURN FALSE if there is nothing to do
                if (EqualityComparer<T>.Default.Equals(displayValue, newValue))
                    return false;

            // STEP 2: Update "working" field
                displayValue = newValue;

            // STEP 3: FLAG that property needs validation
                this.FlagPropertyValue(propertyName);

            // RETURN: Property has changed
            return true;
        }




        #endregion // Strongly Typed Field Getters/Setters

        /// <summary>
        /// Explicitly flag that a property value needs validation (without checking its existing value)
        /// </summary>
        /// <param name="propertyName"></param>
        /// <param name="refreshIsValid"> </param>
        /// <param name="refreshBindings">Raise a property change event for the specified property, in order to refresh any bindings / show error templates on forms</param>
        protected void FlagPropertyValue(string propertyName, bool refreshIsValid = false, bool refreshBindings = false)
        {
            // STEP 1: FLAG that property needs validation
                this.ValidationErrors.FlagPropertyRequiresValidation(propertyName);

            // STEP 2: Refresh IsValid
                if (refreshIsValid)
                {
                    this.RefreshIsValid();
                }

            // STEP 3: Refresh bindings
                if (refreshBindings)
                {
                    this.OnPropertyChanged(propertyName);
                }
        }



        #endregion




        #region INotifyPropertyChanged Interface

        public event PropertyChangedEventHandler PropertyChanged;


        protected void OnPropertyChanged(string propertyName)
        {
            OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        protected void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, e);
        }

        #endregion // INotifyPropertyChanged Interface



        #region IErrorDataInfo Interface

        public virtual string this[string columnName]
        {
            get
            {
                bool dummy = this.IsValid;      // Ensure all properties are validated if they have not already been
                return this.ValidationErrors.GetErrorsText(columnName, this.ValidatePropertyValue);
            }
        }

        public virtual string Error
        {
            get
            {
                return this.IsValid ?
                    null :
                    "There are problems with one or more of the fields. Please check your selections and try again.";
            }
        }

        #endregion // IErrorDataInfo Interface

    }
}
