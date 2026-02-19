using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using PropertyChangedEventHandler = System.ComponentModel.PropertyChangedEventHandler;
using ValueType = Resolv.CMF.Schema.ValueTypes.ValueType;

namespace Resolv.CMF.UI.WPF.ValueEditors
{
    public class ValueEditorAdapter : INotifyPropertyChanged
    {
        public event EventHandler Committed;
        public event EventHandler Reverted;

        public event EventHandler ValueWorkingChanged;

        public event EventHandler ValueCommittedChanged;

        /// <summary>
        /// Raised when the displayed value has changed. This is a cue for 
        /// value editor controls to refresh their display
        /// </summary>
        public event EventHandler ValueDisplayChanged;

        /// <summary>
        /// Raised when the Value Policy is updated
        /// </summary>
        public event EventHandler ValuePolicyChanged;




        private MessageCollection _validationMessages;

        private bool _valueCommittedIsSet;
        private object _valueCommitted;
        private object _valueWorking;

        private ValueType _valueType;
        private ValuePolicy _valuePolicy;

        private PropertyValue _propertyValue;

        private bool _valueWorkingIsValid;
        private bool _valueWorkingIsChanged;


        public ValueEditorAdapter(PropertyValue propertyValue, ValuePolicy valuePolicy)
        {
            if (valuePolicy == null)
                throw new ArgumentNullException("valuePolicy");
            if (propertyValue == null)
                throw new ArgumentNullException("propertyValue");

            this.ValuePolicy = valuePolicy;
            this.PropertyValue = propertyValue;
            this.ValueType = this.PropertyValue.Property.ValueType;
        }

        
        public ValueType ValueType
        {
            get { return _valueType; }
            protected set
            {
                if (_valueType == value)
                    return;

                _valueType = value;

                OnPropertyChanged("ValueType");
            }
        }

        /// <summary>
        /// Gets or sets the ValuePolicy that determines which values are valid
        /// </summary>
        public ValuePolicy ValuePolicy
        {
            get { return _valuePolicy; }
            set
            {
                if (_valuePolicy == value)
                    return;

                bool contentsEqual = object.Equals(_valuePolicy, value);
                _valuePolicy = value;
                
                OnValuePolicyChanged(EventArgs.Empty);
                OnPropertyChanged("ValuePolicy");
            }
        }


        /// <summary>
        /// Gets or sets a reference to the parent property value associated with the value "field".
        /// </summary>
        public PropertyValue PropertyValue
        {
            get { return _propertyValue; }
            set
            {
                if (_propertyValue == value)
                    return;

                _propertyValue = value;

                OnPropertyChanged("PropertyValue");
            }
        }


        public EntitySelection Entities
        {
            get 
            {
                if (this.PropertyValue != null)
                    return this.PropertyValue.Entities;

                if (this.ValuePolicy != null)
                    return this.ValuePolicy.TargetEntities;

                return null;
            }
        }


        /// <summary>
        /// Gets a value that indicates whether the (working) value of the editor is different 
        /// to the currently stored in-memory value. This is in effect a "needs commit" flag.
        /// </summary>
        /// <returns></returns>
        public bool ValueIsChanged 
        {
            get { return _valueWorkingIsChanged; } 
            protected set
            {
                if (_valueWorkingIsChanged == value)
                    return;

                _valueWorkingIsChanged = value;

                OnPropertyChanged("ValueIsChanged");
            }
        }
       

        /// <summary>
        /// Gets a collection of error/warning messages from built-in validation (if such 
        /// validation is performed within the editor control prior to any attempt to 
        /// commit).
        /// </summary>
        public MessageCollection ValidationMessages
        {
            get { return _validationMessages; }
            protected set { _validationMessages = value; }
        }



        /// <summary>
        /// Gets / sets a copy of the current value stored in the underlying Entity, 
        /// providing a baseline of what is "current"
        /// </summary>
        public object ValueCommitted
        {
            get { return _valueCommitted; }
            set
            {
                if (_valueCommittedIsSet && (_valueCommitted == value))
                    return;

                _valueCommitted = value;
                _valueCommittedIsSet = true;

                // Commit (and revert to new committed value) automatically when working value is equal to committed value
                if (object.Equals(_valueCommitted, _valueWorking))
                {
                    this.Commit();
                }

                OnValueCommittedChanged(new EventArgs());
            }
        }

        /// <summary>
        /// Gets or sets the working value as a string, performing parsing on set if necessary
        /// </summary>
        public string ValueWorkingString
        {
            get { return _valueWorking.ToString(); }
            set 
            { 
                // STEP 1: If there is no ValueType linked, then throw an exceptiuon
                    if (this.ValueType == null)
                        throw new InvalidOperationException("Cannot set ValueWorkingString on a ValueEditorAdapter if the adapter has no ValueType reference to perform parsing");

                // STEP 2: Attempt to parse string and ABORT + FLAG failure if the operation fails
                    object valueNative;
                    if (this.ValidationMessages != null)
                        this.ValidationMessages.Clear();
                    else
                        this.ValidationMessages = new MessageCollection();

                    if (!this.ValueType.TryParse(value, this.ValuePolicy, out valueNative, this.ValidationMessages).IsSuccess())
                    {
                        // String parsing FAILED.
                        // FLAG that first step (parsing) failed
                        this._valueWorking = value;

                        this.ValueWorkingIsValid = false;
                        this.ValueIsChanged = true;

                        OnValueWorkingChanged(new EventArgs());

                        return;
                    }

                // STEP 3: Perform ValueWorking assignment using native value
                    this.ValueWorking = valueNative;
            }
        }


        /// <summary>
        /// Gets or sets the "working" (or currently displayed value)
        /// </summary>
        public object ValueWorking
        {
            get { return _valueWorking; }
            set
            {
                if (this._valueWorking == value && this.ValueCommitted == value) 
				{
                    return;
                }

                _valueWorking = value;

                // This is now done within OnValueWorkingChanged(e)
                //OnEntityPropertyChanged("ValueWorking");

                // FLAG that the user is modifying the property, and that the changes are not yet committed
                //this.ValueIsChanged = true;

                // FLAG that the working value has changed - if the working value is different to the committed value
                this.ValueIsChanged = !Object.Equals(value, this.ValueCommitted);

                // If working value differs, then we need to re-validate. If working 
                // value is the same as the committed value then we will take it as 
                // read that the value is valid.

                    this.ValueWorkingIsValid =
                        (!this.ValueIsChanged)                  // We expect the committed value to be valid
                        || (this.ValuePolicy == null)           // There is no ValuePolicy to use for validation, so we will accept any value
                        //|| (this.ValueWorking == null)          
                        || this.ValuePolicy.IsValueValid(this.PropertyValue, this.ValueWorking, ref this._validationMessages);                    

                // RAISE: A Working Value Changed event
                OnValueWorkingChanged(new EventArgs());

                // This code was used to detect when the working value was equal to 
                // the committed value and revert the control automatically. This causes 
                // peculiar behaviour when users type additional characters but their text 
                // parses to a value equivalent to the current committed value (e.g. 
                // adding a decimal point to the end of a number)

                //// RAISE: A reverted event
                //if (!this.ValueIsChanged)
                //    Revert();
            }
        }


        /// <summary>
        /// Returns true if the current working value is valid
        /// </summary>
        public bool ValueWorkingIsValid
        {
            get { return _valueWorkingIsValid; } 
            protected set
            {
                if (_valueWorkingIsValid == value)
                    return;

                _valueWorkingIsValid = value;

                OnPropertyChanged("ValueWorkingIsValid");
            }
        }


        /// <summary>
        /// Gets the value that should be displayed at the current 
        /// time (an "in progress" working value, or the committed value")
        /// </summary>
        public object ValueDisplay
        {
            get { return this.ValueIsChanged ? this.ValueWorking : this.ValueCommitted; }
        }

        public object ValueDisplayString
        {
            get
            {
                if (this.ValueIsChanged)
                {
                    return this.ValueWorking != null ? this.ValueWorking.ToString() : "";
                }

                return this.ValueCommitted != null ? this.ValueCommitted.ToString() : "(empty)";
            }
        }




        /// <summary>
        /// Revert to the committed value
        /// </summary>
        public void Commit()
        {
            bool changed = (this.ValueIsChanged);

            this.ValueIsChanged = false;
            this.ValueWorkingIsValid = true;

            if (changed)
                OnCommitted(new EventArgs());
        }


        protected void OnCommitted(EventArgs e)
        {
            EventHandler handler = Committed;
            if (handler != null)
            {
                handler(this, e);
            }

            OnPropertyChanged("ValueIsChanged");
            OnPropertyChanged("ValueWorkingIsValid");

            // As we have committed the previous working value, there is no need to 
            // update the display (as we will now be displaying the same value as 
            // the "committed" value as we were previously while it was a "working" 
            // value)
        }

        protected void OnReverted(EventArgs e)
        {
            EventHandler handler = Reverted;
            if (handler != null) handler(this, e);

            OnPropertyChanged("ValueIsChanged");
            OnPropertyChanged("ValueWorkingIsValid");

            // We have reverted to the committed value, so the display value has changed
            OnValueDisplayChanged(EventArgs.Empty);
        }

        protected void OnValueWorkingChanged(EventArgs e)
        {
            EventHandler handler = ValueWorkingChanged;
            if (handler != null) handler(this, e);

            OnPropertyChanged("ValueWorking");
            OnPropertyChanged("ValueWorkingString");

            if (this.ValueIsChanged)
                OnValueDisplayChanged(EventArgs.Empty);
        }

        protected void OnValueDisplayChanged(EventArgs e)
        {
            EventHandler handler = ValueDisplayChanged;
            if (handler != null) handler(this, e);

            OnPropertyChanged("ValueDisplay");
            OnPropertyChanged("ValueDisplayString");
        }


        protected void OnValueCommittedChanged(EventArgs e)
        {
            EventHandler handler = ValueCommittedChanged;
            if (handler != null) handler(this, e);

            OnPropertyChanged("ValueCommitted");

            // If there is no "in progress" edit, then tell listeners to refresh 
            // the display
            if (!this.ValueIsChanged)
                OnValueDisplayChanged(EventArgs.Empty);
        }


        public void OnValuePolicyChanged(EventArgs e)
        {
            EventHandler handler = ValuePolicyChanged;
            if (handler != null) handler(this, e);
        }



        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;


        protected void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }
        protected void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            var handler = this.PropertyChanged;
            if (handler != null)
                handler(this, e);
        }

        #endregion INotifyPropertyChanged


        
    }
}
