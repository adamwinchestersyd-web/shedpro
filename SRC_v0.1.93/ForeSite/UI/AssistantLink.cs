namespace ForeSite.UI
{
    public delegate bool AssistantLinkClickHandler(AssistantLink sender);

    public struct AssistantLink
    {
        public AssistantLink(string label, AssistantLinkClickHandler onClickHandler, object onClickHandlerArgs)
            : this()
        {
            Label = label;

            if (onClickHandler != null)
                Click += onClickHandler;

            Args = onClickHandlerArgs;
        }

        public event AssistantLinkClickHandler Click;


        public string Label
        {
            get;
            set;
        }

        public object Args
        {
            get;
            set;
        }
    }
}
