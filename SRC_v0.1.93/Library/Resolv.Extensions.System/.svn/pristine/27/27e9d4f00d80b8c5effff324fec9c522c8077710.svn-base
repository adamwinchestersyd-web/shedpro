using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.UI
{
    /// <summary>
    /// Provides a Title/Value pair for use in UI and DataBinding applications 
    /// where it is necessary to associate a label with some data/value - or 
    /// a null value.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class OptionWrapper<T>
    {
        private string _title;

        public OptionWrapper(T value, string title = null)
        {
            this.Value = value;
            this._title = title;
        }

        public virtual string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public T Value { get; set; }

        public override string ToString()
        {
            return this.Title;
        }
    }
}
