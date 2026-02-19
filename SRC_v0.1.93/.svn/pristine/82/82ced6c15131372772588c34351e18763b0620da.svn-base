using System;

namespace ForeSite.UI
{

    public delegate void AssistantContentSetHandler(object sender, AssistantContentArgs e);

    public interface IAssistantSource
    {
        event AssistantContentSetHandler AssistantContentSet;
    }


    public class AssistantContentArgs : EventArgs
    {
        public AssistantContentArgs(AssistantContent content) : base()
        {
            Content = content;
        }

        public AssistantContentArgs(AssistantContent content, AssistantContentPriority priority)
            : this(content)
        {
            Priority = priority;
        }

        public AssistantContent Content
        {
            get; set;
        }

        public AssistantContentPriority Priority
        {
            get;
            set;
        }

    }


}
