using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System
{
    public delegate void UnorderedCollectionChangedEventHandler(object sender, UnorderedCollectionChangedEventArgs e);

    //public delegate void UnorderedCollectionChangedEventHandler<TKey, TValue>(IDictionary<TKey, TValue> sender, UnorderedCollectionChangedEventArgs<TKey, TValue> e);


    public class UnorderedCollectionChangedEventArgs
    {
        public UnorderedCollectionChangedEventArgs(object collection, NotifyCollectionChangedAction action, object key, object value, object keyPrevious = null, object valuePrevious = null)
        {
            this.Value = value;
            this.ValuePrevious = valuePrevious;

            this.Key = key;
            this.KeyPrevious = keyPrevious;

            this.Collection = collection;

            this.Action = action;            
        }

        public object Key { get; private set; }
        public object KeyPrevious { get; private set; }
        public object Value { get; private set; }
        public object ValuePrevious { get; private set; }

        public NotifyCollectionChangedAction Action { get; private set; }

        public object Collection { get; set; }

    }

    //public class UnorderedCollectionChangedEventArgs<TKey, TValue> : UnorderedCollectionChangedEventArgs
    //{
    //    public UnorderedCollectionChangedEventArgs(IDictionary<TKey, TValue> collection, NotifyCollectionChangedAction action, TKey key, TValue item) : base(collection, action, key, item)
    //    {

    //    }
    //}


    public interface INotifyUnorderedCollectionChanged
    {
        event UnorderedCollectionChangedEventHandler UnorderedCollectionChanged;
    }

    //public interface INotifyUnorderedCollectionChanged<TKey, TValue> 
    //    : INotifyUnorderedCollectionChanged
    //{
    //    event UnorderedCollectionChangedEventHandler<TKey, TValue> UnorderedCollectionChangedNative;
    //}
}
