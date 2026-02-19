using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using Resolv.CMF.Storage.Data;

namespace Resolv.CMF
{
    /// <summary>
    /// Provides a list of CMF Objects, with monitoring of Object events 
    /// and automatic clean-up when objects are deleted.
    /// </summary>
    public class CMFObjectList<T> : Collection<T> 
        where T:CMFObject
    {
        public CMFObjectList()
        {
        }



        protected override void SetItem(int index, T item)
        {
            base.SetItem(index, item);

            // Attach event handlers
            SubscribeToEvents(item);
        }

        protected override void InsertItem(int index, T item)
        {
            base.InsertItem(index, item);

            // Attach event handlers
            SubscribeToEvents(item);
        }

        protected override void RemoveItem(int index)
        {
            var item = this[index];

            base.RemoveItem(index);

            // Remove event handlers
            UnsubscribeToEvents(item);
        }



        private void SubscribeToEvents(T item)
        {
            if (item == null)
                return;

            item.Deleted += ItemDeleted;
        }

        private void UnsubscribeToEvents(T item)
        {
            if (item == null)
                return;

            item.Deleted -= ItemDeleted;
        }



        void ItemDeleted(CMFObject sender, EventArgs e)
        {
            // Remove item from collection
            for (int i = 0; i < this.Count; i++ )
            {
                var item = this[i];
                if (item.Identifier == sender.Identifier)
                {
                    this.RemoveAt(i);
                    break;

                    // TODO: Consider adding a "deleted" collection
                }
            }
        }

        /// <summary>
        /// Fills the specified collection with information about the CMF objects referenced in the collection
        /// </summary>
        /// <param name="source">The object to use as a source for the object references.</param>
        /// <param name="referencedObjects"></param>
        /// <param name="itemReferenceInfo">The reference info to apply to every item reference </param>
        public void GetReferencedObjectsInfo(CMFObject source, List<CMFObjectReference> referencedObjects, ReferenceInfo itemReferenceInfo)
        {
            // STEP 1: Validate arguments
                if (referencedObjects == null)
                    throw new ArgumentNullException("referencedObjects");

            // STEP 2: Fill specified collection
                foreach (var item in this)
                {
                    referencedObjects.Add(new CMFObjectReference(
                        source,
                        item,
                        itemReferenceInfo
                        ));
                }
        }
    }
}
