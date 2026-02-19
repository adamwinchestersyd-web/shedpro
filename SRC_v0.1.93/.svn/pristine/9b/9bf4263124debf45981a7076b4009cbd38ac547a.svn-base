using System;
using System.Collections.Generic;
using System.Windows;

namespace ForeSite.UI
{
    public enum AssistantContentPriority : int
    {
        Optional = 1,
        Required = 2
    }

    public enum AssistantContentStyle : int
    {
        Normal = 1,
        Warning = 2,
        Error = 3
    }

    public class AssistantContent
    {
        protected string _title;
        protected object _information;
        protected FrameworkElement _optionsControl;

        private List<AssistantLink> _links;


        public AssistantContent()
        {
        }

        public AssistantContent(string title, string information)
            : this()
        {
            Title = title;
            Information = information;
        }

        public AssistantContent(string title, Object information, FrameworkElement optionsControl)
            : this()
        {
            Title = title;
            Information = information;
            OptionsControl = optionsControl;
        }

        public AssistantContent(string title, Object information, FrameworkElement optionsControl, AssistantContentStyle style, bool isInteractive)
            : this(title, information, optionsControl)
        {
            Style = style;
            IsInteractive = isInteractive;
        }



        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }


        public Object Information
        {
            get { return _information; }
            set
            {
                if ((value is string) || (value is FrameworkElement))
                {
                    _information = value;
                }
                else
                {
                    throw new ArgumentException("Information must be a valid WPF FrameworkElement - or a String");
                }

            }
        }

        public FrameworkElement OptionsControl
        {
            get { return _optionsControl; }
            set { _optionsControl = value; }
        }

        public List<AssistantLink> Links
        {
            get
            {
                if (_links == null)
                    _links = new List<AssistantLink>();

                return _links;
            }
        }

        public int LinksCount
        {
            get
            {
                if (_links == null)
                    return 0;
                else
                    return _links.Count;
            }
        }


        public AssistantContentStyle Style
        {
            get;
            set;
        }

        public bool IsInteractive
        {
            get;
            set;
        }
    }
}
