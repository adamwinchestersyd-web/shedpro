using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using Resolv.CMF.AccessControl;
using Resolv.WPF.MVVM;
using Resolv.Extensions.System;

namespace Resolv.CMF.MVVM
{
    public abstract class CMFUnorderedCollectionViewModel<TModelItem, TViewModelItem> 
        : ObservableCollection<TViewModelItem>
        where TModelItem : class
        where TViewModelItem : IModelSource<TModelItem>
    {
        private IEnumerable<TModelItem> _sourceCollection;


        /// <summary>
        /// NOTE: sourceCollection MUST implement INotifyUnorderedCollectionChanged
        /// </summary>
        /// <param name="sourceCollection"></param>
        protected CMFUnorderedCollectionViewModel(INotifyUnorderedCollectionChanged sourceCollection)
        {
            if (sourceCollection == null)
                throw new ArgumentNullException("sourceCollection");

            var collection = sourceCollection as IEnumerable<TModelItem>;
            if (collection == null)
                throw new ArgumentException("sourceCollection MUST implement IEnumerable<TModelItem>!", "sourceCollection");

            this.SourceCollection = collection;
        }


        public IEnumerable<TModelItem> SourceCollection
        {
            get { return _sourceCollection; }
            protected set
            {
                if (_sourceCollection == value)
                    return;


                var oldEventSource = _sourceCollection as INotifyUnorderedCollectionChanged;
                if (oldEventSource != null)
                {
                    oldEventSource.UnorderedCollectionChanged -= this.OnSourceCollectionChanged;
                }

                _sourceCollection = value;

                if (_sourceCollection != null)
                {
                    var newEventSource = _sourceCollection as INotifyUnorderedCollectionChanged;
                    if (newEventSource == null)
                        throw new ArgumentException("Cannot use specified source collection because it does not implement INotifyUnorderedCollectionChanged");

                    newEventSource.UnorderedCollectionChanged += this.OnSourceCollectionChanged;
                }

                RefreshEntries();
            }
        }

        void OnSourceCollectionChanged(object sender, UnorderedCollectionChangedEventArgs e)
        {
            switch (e.Action)
            {
                case NotifyCollectionChangedAction.Add:
                    {
                        var modelItem = e.Value as TModelItem;
                        if (modelItem != null)
                        {
                            this.Add(NewItemViewModel(modelItem));
                        }                        
                    }
                    break;

                case NotifyCollectionChangedAction.Remove:
                    {
                        var modelItem = e.ValuePrevious as TModelItem;
                        int i = 0;
                        while (i < this.Count)
                        {
                            if (this[i].ModelNative.Equals(modelItem))
                            {
                                this.RemoveAt(i);
                                continue;
                            }

                            i++;
                        }
                    }
                    break;

                case NotifyCollectionChangedAction.Replace:
                    {
                        var modelItem = e.ValuePrevious as TModelItem;
                        var modelItemNew = e.Value as TModelItem;
                        int i = 0;
                        while (i < this.Count)
                        {
                            if (this[i].ModelNative.Equals(modelItem))
                            {
                                this[i] = NewItemViewModel(modelItemNew);
                                continue;
                            }

                            i++;
                        }
                    }
                    break;

                //case NotifyCollectionChangedAction.Move:
                    // TODO: Consider how to deal with a move (important if we're sorting)

                case NotifyCollectionChangedAction.Reset:
                    RefreshEntries();
                    break;
            }
        }

        protected void RefreshEntries()
        {
            this.Clear();

            if (this.SourceCollection == null)
                return;

            foreach (TModelItem entry in this.SourceCollection)
            {
                this.Add(NewItemViewModel(entry));
            }
        }


        protected abstract TViewModelItem NewItemViewModel(TModelItem modelItem);

    }


}
