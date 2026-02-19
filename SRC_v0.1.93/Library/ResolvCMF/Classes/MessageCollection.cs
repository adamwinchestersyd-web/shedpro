using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;



namespace Resolv.CMF
{
    /// <summary>
    /// Represents a collection of messages
    /// </summary>
    public class MessageCollection : Collection<Message>
    {
        #region Constructors

        public MessageCollection()
            : base()
        {
        }

        public MessageCollection(int capacity)
            : base(new List<Message>(capacity))
        {
        }

        public MessageCollection(IEnumerable<Message> messages)
            : base(new List<Message>(messages))
        {
        }

        #endregion


        #region Public Methods

        /// <summary>
        /// Helper method to instantiate and add a new message to the collection. Messages 
        /// list will be initialised automatically if necessary.
        /// </summary>
        /// <param name="type"></param>
        /// <param name="title"></param>
        /// <param name="description"></param>
        /// <param name="code">(optional) machine identifier for the message</param>
        /// <returns>Integer index of the new message in the Messages collection</returns>
        public int Add(MessageType type, string title, string description, string code)
        {
            this.Add(new Message(type, title, description, code));
            return this.Count - 1;
        }

        public void Add(IEnumerable<Message> range) {
            if (range == null)
                return;

            foreach (Message message in range)
            {
                this.Add(message);
            }
        }

        public string ToString(bool includeMessageTypes, bool includeMessageCodes, bool includeMessageDescriptions)
        {
            var result = new StringBuilder();

            foreach (var message in this)
            {
                if (this.Count > 1)
                    result.Append("* ");
                
                result.Append(message.ToString(includeMessageTypes, includeMessageCodes, includeMessageDescriptions));

                if (this.Count > 1)
                    result.Append("\r\n");
            }

            return result.ToString();
        }

        #endregion


        public static string GetMessageString(MessageCollection messages, bool includeDescription = false, int messageCount = -1)
        {
            if (messages == null || messages.Count == 0)
                return "";

            messageCount = (messageCount == -1) 
                ? messages.Count 
                : Math.Min(messageCount, messages.Count);

            StringBuilder result = new StringBuilder();
            for (int i = 0; i < messageCount; i++)
            {
                Message message = messages[i];
                result.AppendLine(message.Title);
                if (includeDescription && !string.IsNullOrEmpty(message.Description))
                {
                    result.AppendLine(message.Description);
                }
                result.AppendLine();
            }

            return result.ToString();
        }


        /// <summary>
        /// Returns a message collection with the specified message appended. If the message collection provided 
        /// in the arguments is null then a new message collection is insantiated.
        /// </summary>
        /// <param name="messageCollection"></param>
        /// <param name="message"></param>
        /// <returns></returns>
        public static int Append(ref MessageCollection messageCollection, Message message)
        {
            if (messageCollection == null)
                messageCollection = new MessageCollection();

            messageCollection.Add(message);

            return messageCollection.Count;
        }

        /// <summary>
        /// Returns a message collection with the specified message contents appended.
        /// 
        /// This method works in one of two ways: if createMessageCollection is FALSE 
        /// and the specified messageCollection is not initialised (i.e. is null) then 
        /// no action will be taken. If a null message collection is passed and 
        /// createMessagesCollection is TRUE then one will be created and returned.
        /// </summary>
        /// <param name="messageCollection"></param>
        /// <param name="type"></param>
        /// <param name="title"></param>
        /// <param name="description"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static MessageCollection Append(MessageCollection messageCollection, MessageType type, string title, string description = null, string code = null, bool createMessagesCollection = true)
        {
            if (messageCollection == null)
            {
                if (!createMessagesCollection)
                    return null;

                messageCollection = new MessageCollection();
            }

            messageCollection.Add(type, title, description, code);

            return messageCollection;
        }

        /// <summary>
        /// Returns a message collection with the specified message contents appended. If the message collection provided 
        /// in the arguments is null then a new message collection is insantiated.
        /// </summary>
        /// <param name="messageCollection"></param>
        /// <param name="type"></param>
        /// <param name="title"></param>
        /// <param name="description"></param>
        /// <param name="code"></param>
        /// <returns></returns>
        public static bool Append(ref MessageCollection messageCollection, MessageType type, string title, string description = null, string code = null)
        {
            bool collectionCreated = (messageCollection == null);
            if (collectionCreated)
            {
                messageCollection = new MessageCollection();
            }
                
            messageCollection.Add(type, title, description, code);

            return collectionCreated;
        }

    }
}
