using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF;

namespace Resolv.CMF.UI
{
    /// <summary>
    /// Event arguments for property value editor's ValueChanged event
    /// </summary>
    public class PVEValueChangedArgs : EventArgs
    {
        public PVEValueChangedArgs(Property property, PropertyValue previousValue, PropertyValue currentValue) 
        {
            this.Property = property;
            this.PreviousValue = previousValue;
            this.CurrentValue = currentValue;
        }

        public Property Property 
        {
            get;
            set;
        }

        public PropertyValue PreviousValue 
        {
            get;
            set;
        }

        public PropertyValue CurrentValue 
        {
            get;
            set;
        }
    }


    public delegate void PVECompletedOperationEventHandler(object sender, CompletedOperationArgs args);


    public interface IPropertyValueDisplay
    {
        // Value to display
        PropertyValue Value { get; set; }
    }

    public interface ILinkedPropertyValueDisplay
    {
        // Value to display
        PropertyValue LinkedPropertyValue { get; set; }
    }


    /// <summary>
    /// Interface for controls that act as property value editors
    /// </summary>
    public interface IPropertyValueEditor : IPropertyValueDisplay
    {
        /// <summary>
        /// Provides access to a "controller" object that binds the 
        /// control to an underlying property and entity/entities.
        /// </summary>
        PropertyValueEditorEntityBinding DataSource { get; set; }

        /// <summary>
        /// Gets a value that indicates whether the display value of the control is 
        /// being updated (by the system, rather than directly from user input). This 
        /// allows certain event handlers to avoid recursive loops by "re-committing" 
        /// system generated changes.
        /// </summary>
        bool IsDisplayValueChanging { get; }

        /// <summary>
        /// Gets a value that indicates whether the (working) value of the editor is different 
        /// to the currently stored in-memory value. This is in effect a "needs commit" flag.
        /// </summary>
        /// <returns></returns>
        bool IsValueChanged { get; }

        /// <summary>
        /// Returns true if the current working value is valid
        /// </summary>
        bool IsValueValid { get; }

        /// <summary>
        /// Gets a collection of error/warning messages from built-in validation (if such 
        /// validation is performed within the editor control prior to any attempt to 
        /// commit).
        /// </summary>
        MessageCollection ValidationMessages { get; }


        /// <summary>
        /// Raised when the (working) value in the control changes
        /// </summary>
        event ValueChangedEventHandler ValueChanged;

        /* 
        //Deprecate
        /// <summary>
        /// Name of the property to bind to (optional - alternatively a reference can be 
        /// provided directly to the data source)
        /// </summary>
        string BoundPropertyName { get; set; }
         * */
        
        /*
        /// <summary>
        /// Event raise by control when the user has pressed some key that should be 
        /// considered to move the focus to the previous control
        /// </summary>
        event EventHandler TabPrevious;
         */

        /*
        /// <summary>
        /// Event raised by control when the user has pressed some key that should 
        /// be considered as a request to move focus to the next control on the 
        /// "page"
        /// </summary>
        event EventHandler TabNext;
        */
    }
}
