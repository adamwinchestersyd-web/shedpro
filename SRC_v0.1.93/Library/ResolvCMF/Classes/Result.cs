using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF
{
    public class Result
    {
        #region Instance Members


        #region Field Declarations

        private MessageCollection _messages;

        #endregion



        #region Constructors


        public Result(Result result)
        {
            if (result == null)
                throw new ArgumentNullException("result");

            this.Status = result.Status;

            if (result.MessageCount > 0)
                this._messages = new MessageCollection(result.Messages);
        }

        public Result(OperationResult status)
        {
            this.Status = status;
        }

        public Result(OperationResult status, MessageCollection messages)
            : this(status)
        {
            this._messages = messages;
        }

        public Result(OperationResult status, MessageType messageType, string messageTitle, string messageDescription, string messageCode)
            : this(status)
        {
            this.Messages.Add(messageType, messageTitle, messageDescription, messageCode);
        }


        #endregion



        #region Public Properties

        /// <summary>
        /// Gets or sets the status of the property set operation. This is a set of enum flags 
        /// recording whether the assignment was successful, and whether the property 
        /// was changed (i.e. if the new value was different from the previous value)
        /// </summary>
        public OperationResult Status
        {
            get;
            set;
        }


        /// <summary>
        /// The number of messages returned. Use this property rather than 
        /// the Messages.Count property to avoid instantiating the internal 
        /// List unnecessarily if there are no messages.
        /// </summary>
        public int MessageCount
        {
            get {
                return (_messages != null) ? _messages.Count : 0;
            }
        }


        /// <summary>
        /// Messages (such as validation errors) to be displayed to the user. Avoid calling 
        /// Messages.Count unless there are messages, as this will (uncessarily) instantiate 
        /// a List collection. Use the MessagesCount property instead.
        /// </summary>
        public MessageCollection Messages
        {
            get
            {
                if (_messages == null)
                    _messages = new MessageCollection();

                return _messages;
            }
        }


        public string MessagesToString(bool includeMessageTypes = false, bool includeMessageCodes = false, bool includeMessageDescriptions = false)
        {
            return (_messages != null)
                ? _messages.ToString(includeMessageTypes, includeMessageCodes, includeMessageDescriptions)
                : "";

        }

        #endregion



        #region Public Methods

        /// <summary>
        /// Returns true if the result is a success. This is a method to match 
        /// the extension method used on OperationResult
        /// </summary>
        /// <returns></returns>
        public bool IsSuccess()
        {
            if (!this.Status.IsValidResult())
                return false;

            return this.Status.IsSuccess();
        }

        public bool IsDataChanged()
        {
            return this.Status.IsDataChanged();
        }

        public bool IsCancelled()
        {
            return this.Status.IsCancelled();
        }



        //public void AppendResult(PropertySetResult resultToAppend)
        //{
        //    this.Result = this.Result.CombineLinked(resultToAppend.Result);
        //    this.Messages.Add(resultToAppend.Messages);
        //}

        public virtual void Merge(Result result)
        {
            // STEP 1: Clone / Combine messages
                if (result.MessageCount > 0)
                {
                    foreach (Message msg in result.Messages)
                    {
                        this.Messages.Add(msg);
                    }
                }

            // STEP 2: Merge result
                this.Status = this.Status.CombineLinked(result.Status);
        }


        public virtual Result CombineLinked(Result result)
        {
            var newResult = new Result(this);
            newResult.Merge(result);

            return newResult;
        }


        #endregion

        #endregion // Instance Members


        
    }
}
