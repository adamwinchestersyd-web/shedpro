using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace ForeSite.Designer.Drawing
{
    public class FootnoteCollection : KeyedCollection<string, Footnote>, INotifyPropertyChanged
    {
        public static readonly string TextPropertyName = "Text";

        #region Overrides of KeyedCollection<string,Footnote>

        /// <summary>
        /// When implemented in a derived class, extracts the key from the specified element.
        /// </summary>
        /// <returns>
        /// The key for the specified element.
        /// </returns>
        /// <param name="item">The element from which to extract the key.</param>
        protected override string GetKeyForItem(Footnote item)
        {
            return item.Id;
        }

        protected override void InsertItem(int index, Footnote item)
        {
            base.InsertItem(index, item);
            RenumberItems();
            OnPropertyChanged("Count");
            OnPropertyChanged("Text");
        }

        protected override void SetItem(int index, Footnote item)
        {
            base.SetItem(index, item);
            RenumberItems();
            OnPropertyChanged("Text");
        }

        protected override void RemoveItem(int index)
        {
            base.RemoveItem(index);
            RenumberItems();
            OnPropertyChanged("Count");
            OnPropertyChanged("Text");
        }



        //private void OnItemAdded(Footnote item)
        //{
            
        //}

        //private void OnItemRemoved(Footnote item)
        //{
            
        //}

        #endregion


        public bool TryGetItem(string footnoteId, out Footnote footnote)
        {
            if (this.Dictionary == null)
            {
                footnote = null;
                return false;
            }

            return this.Dictionary.TryGetValue(footnoteId, out footnote);
            
        }

        public Footnote EnsureFootnote(string id, string content, bool replaceContent = false)
        {
            // STEP 1: Attempt to get an existing footnote with the specified id
                Footnote result;
                if (this.TryGetItem(id, out result))
                {
                    if (replaceContent)
                    {
                        result.Content = content;
                    }
                    return result;
                }

            // STEP 2: Create a new footnote and apply the text content
                result = new Footnote(id) { Content = content};
                this.Add(result);

            // RETURN: Existing, or new Footnote
            return result;
        }



        private void RenumberItems()
        {
            for (int idx = 0; idx < this.Items.Count; idx++)
            {
                this.Items[idx].Number = idx + 1;
            }

            this.OnPropertyChanged(TextPropertyName);
        }


        public string Text
        {
            get
            {
                StringBuilder result = new StringBuilder();

                int count = 0;
                foreach (var footnote in this.Items)
                {
                    if (count > 0)
                    {
                        result.Append("\r\n\r\n");
                    }

                    result.Append(footnote.Number);
                    result.Append(": ");
                    result.Append(footnote.Content);
                    count++;
                }

                return result.ToString();
            }
        }


        //private void RenumberItems()
        //{
        //    this.InvalidateItemsByOrder();

        //    int number = 0;
        //    bool reSort = false;
        //    foreach (var footnote in this.SortedItems)
        //    {
        //        number++;

        //        if (footnote.Number != number)
        //        {
        //            footnote.Number = number;
        //            reSort = true;
        //        }
        //    }

        //    if (reSort)
        //    {
        //        this.InvalidateItemsByOrder();
        //    }

        //}

        //private void InvalidateItemsByOrder()
        //{
        //    this._sortedItems = null;
        //}

        //private List<Footnote> _sortedItems;
        //public IList<Footnote> SortedItems
        //{
        //    get
        //    {
        //        if (_sortedItems == null)
        //        {
        //            _sortedItems = new List<Footnote>(this.Dictionary.Values);
        //            _sortedItems.Sort(CompareItemsByNumber);
        //        }

        //        return this._sortedItems.AsReadOnly();
        //    }
        //}

        //private int CompareItemsByNumber(Footnote footnote, Footnote footnote1)
        //{
        //    if (footnote == null && footnote1 == null)
        //        return 0;

        //    if (footnote == null)
        //        return -1;

        //    if (footnote1 == null)
        //        return 1;

        //    return footnote.Number.CompareTo(footnote1.Number);
        //}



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
