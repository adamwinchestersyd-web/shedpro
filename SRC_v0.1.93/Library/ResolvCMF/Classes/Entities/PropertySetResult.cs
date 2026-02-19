using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Entities
{
    public class PropertySetResult : Result
    {

        #region Instance Members


        #region Field Declarations

        // TODO: Find out if this was referenced in any of the PropertySheet rebuild from 2010?
        //private MessageCollection _messages;

        #endregion



        #region Constructors

        public PropertySetResult(PropertySetResult result) 
            : base(result)
        {
            this.PreviousValue = result.PreviousValue;
        }

        public PropertySetResult(OperationResult status, PropertyValue previousValue)
            : base(status)
        {
            this.PreviousValue = previousValue;
        }

        public PropertySetResult(OperationResult status, PropertyValue previousValue, MessageCollection messages)
            : base(status, messages)
        {
            this.PreviousValue = previousValue;
        }

        public PropertySetResult(OperationResult result, PropertyValue previousValue, MessageType messageType, string messageTitle, string messageDescription, string messageCode)
            : base(result, messageType, messageTitle, messageDescription, messageCode)
        {
            this.PreviousValue = previousValue;
        }


        #endregion



        #region Public Properties

        /// <summary>
        /// Gets the previous value of the property, before the new value was applied
        /// </summary>
        public PropertyValue PreviousValue
        {
            get;
            private set;
        }

        #endregion // Public Properties



        #region Public Methods

        /// <summary>
        /// Combines a linked operation result (which depends on this result for 
        /// success), returning a new PropertySetResult without affecting this result.
        /// </summary>
        /// <param name="result"></param>
        /// <returns></returns>
        public override Result CombineLinked(Result result)
        {
            var newResult = new PropertySetResult(this);
            newResult.Merge(result);

            return newResult;
        }

        #endregion // Public Methods


        #endregion // Instance Members
    }
}
