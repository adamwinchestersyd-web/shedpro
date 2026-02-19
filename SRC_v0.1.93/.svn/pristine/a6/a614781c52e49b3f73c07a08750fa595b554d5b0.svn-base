using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace ForeSite.Designer.Drawing
{
    public sealed class Footnote : INotifyPropertyChanged
    {
        public readonly string NumberPropertyName = "Number";
        public readonly string ContentPropertyName = "Content";

        private int _number;
        private string _content;



        public Footnote(string id)
        {
            this.Id = id;
        }




        public string Id { get; private set; }

        
        public int Number
        {
            get { return _number; }
            internal set
            {
                if (_number == value)
                    return;

                _number = value;

                OnPropertyChanged(NumberPropertyName);
            }
        }

        
        public string Content
        {
            get { return _content; }
            set
            {
                if (_content == value)
                    return;

                _content = value;

                OnPropertyChanged(ContentPropertyName);
            }
        }



        #region Implementation of INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }

        private void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, e);
        }

        #endregion
    }
}
