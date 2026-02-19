using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Resolv.CMF
{
    #region Supporting Types

    [Flags]
    public enum ReferenceInfo
    {
        UNDEFINED = 0x0,

        TargetIsChild = 0x1,
        TargetIsParent = 0x2,
        TargetIsBackpointer = 0x4,

        TargetIsSourceDependency = 0x10,
        SourceIsTargetDependency = 0x20,

        /// <summary>
        /// All value. Used for specifying filter conditions
        /// </summary>
        ALL = TargetIsChild | TargetIsParent | TargetIsBackpointer | TargetIsSourceDependency | SourceIsTargetDependency
    }

    #endregion // Supporting Types





    #region ObjectReferenceCollection

    public sealed class CMFObjectReferenceCollection : Collection<CMFObjectReference>
    {
        private delegate IndexedObjectReference IndexedObjectReferenceFactory(CMFObject item);
        private static IndexedObjectReferenceFactory _newIndexedObjectReference;

        private CMFObject _base;
        private Dictionary<CMFIdentifier, IndexedObjectReference> _targetObjectsById;
        private Dictionary<CMFIdentifier, IndexedObjectReference> _sourceObjectsById;

        #region Constructors


        static CMFObjectReferenceCollection()
        {
            IndexedObjectReference.Initialize();
        }

        public CMFObjectReferenceCollection(CMFObject baseObject)
        {
            this._base = baseObject;
        }

        public CMFObjectReferenceCollection(CMFObject baseObject, IEnumerable<CMFObjectReference> items)
            : this(baseObject)
        {
            foreach (CMFObjectReference item in items)
            {
                this.Add(item);
            }
        }

        #endregion // Constructors



        #region Public Properties

        /// <summary>
        /// Specifies the starting object, from which all references were followed
        /// </summary>
        public CMFObject Base
        {
            get { return _base; }
        }


        public IEnumerable<CMFObject> ReferencedObjects
        {
            get
            {
                foreach (IndexedObjectReference item in this.TargetObjectsById.Values)
                {
                    yield return item.Item;
                }
            }
        }

        public IEnumerable<CMFObject> SourceObjects
        {
            get
            {
                foreach (IndexedObjectReference item in this.SourceObjectsById.Values)
                {
                    yield return item.Item;
                }
            }
        }



        #endregion // Public Properties



        #region Public Methods

        /// <summary>
        /// Returns TRUE if the specified object is recorded as a "source" for any reference.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool ObjectIsSource(CMFObject obj)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");

            CMFIdentifier id = obj.Identifier;
            return _sourceObjectsById.ContainsKey(id);
        }


        /// <summary>
        /// Returns TRUE if the specified object is referenced by any objects in the collection
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool ObjectIsTarget(CMFObject obj)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");

            CMFIdentifier id = obj.Identifier;
            return _targetObjectsById.ContainsKey(id);
        }

        /// <summary>
        /// Returns TRUE if the specified object is the "starting point" for this references collection
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public bool ObjectIsBase(CMFObject obj)
        {
            if (obj == null)
                throw new ArgumentNullException("obj");

            return obj.Equals(this.Base);
        }


        #endregion // Public Methods



        #region Collection<> Implementation

        protected override void InsertItem(int index, CMFObjectReference item)
        {
            // STEP 1: Validate input
            _validateItem(item);

            // STEP 2: Add item to this list
            base.InsertItem(index, item);

            // Add item to dictionaries
            _addIndexedObject(this.SourceObjectsById, item.Source);
            _addIndexedObject(this.TargetObjectsById, item.Target);
        }

        protected override void RemoveItem(int index)
        {
            base.RemoveItem(index);
        }


        protected override void SetItem(int index, CMFObjectReference item)
        {
            // STEP 1: Validate input
            _validateItem(item);

            // STEP 2: Get existing reference and decrement object reference 
            //         counts for source/target
            CMFObjectReference prevValue = this[index];
            _removeIndexedObject(this.SourceObjectsById, prevValue.Source);
            _removeIndexedObject(this.TargetObjectsById, prevValue.Target);

            // STEP 3: Add CMFObjectReference to this list
            base.SetItem(index, item);

            // STEP 4: Increment source/target reference counts
            _addIndexedObject(this.SourceObjectsById, item.Source);
            _addIndexedObject(this.TargetObjectsById, item.Target);
        }


        protected override void ClearItems()
        {
            base.ClearItems();

            this._sourceObjectsById = null;
            this._targetObjectsById = null;
        }

        #endregion // Collection<> Implementation




        #region Private Members


        private Dictionary<CMFIdentifier, IndexedObjectReference> TargetObjectsById
        {
            get
            {
                if (_targetObjectsById == null)
                    _targetObjectsById = new Dictionary<CMFIdentifier, IndexedObjectReference>();

                return _targetObjectsById;
            }
        }

        private Dictionary<CMFIdentifier, IndexedObjectReference> SourceObjectsById
        {
            get
            {
                if (_sourceObjectsById == null)
                    _sourceObjectsById = new Dictionary<CMFIdentifier, IndexedObjectReference>();

                return _sourceObjectsById;
            }
        }



        private void _validateItem(CMFObjectReference item)
        {
            if (item.Source == null)
                throw new ArgumentNullException("item.Source");

            if (item.Target == null)
                throw new ArgumentNullException("item.Target");
        }


        private void _removeIndexedObject(Dictionary<CMFIdentifier, IndexedObjectReference> collection, CMFObject item)
        {
            IndexedObjectReference dictionaryItem;
            CMFIdentifier id = item.Identifier;

            if (collection.TryGetValue(id, out dictionaryItem))
            {
                dictionaryItem.Count--;

                if (dictionaryItem.Count <= 0)
                {
                    collection.Remove(id);
                }
            }
        }


        private void _addIndexedObject(Dictionary<CMFIdentifier, IndexedObjectReference> collection, CMFObject item)
        {
            IndexedObjectReference dictionaryItem;
            CMFIdentifier id = item.Identifier;

            if (collection.TryGetValue(id, out dictionaryItem))
            {
                dictionaryItem.Count++;
            }
            else
            {
                dictionaryItem = _newIndexedObjectReference(item);
                collection.Add(id, dictionaryItem);
            }
        }

        #endregion



        #region Supporting Types

        /// <summary>
        /// Data class for tracking referenced and referencing objects by Id
        /// </summary>
        public class IndexedObjectReference
        {
            #region Static helper methods

            private static IndexedObjectReference NewIndexedObjectReference(CMFObject item)
            {
                return new IndexedObjectReference(item, 1);
            }

            #endregion // Static Helper Methods


            #region Constructors

            internal static void Initialize()
            {
                // Set object creation delegate
                CMFObjectReferenceCollection._newIndexedObjectReference = NewIndexedObjectReference;
            }

            private IndexedObjectReference(CMFObject item, int count)
            {
                this.Item = item;
                this.Count = count;
            }

            #endregion // Constructors



            #region Public properties

            public CMFObject Item
            {
                get;
                set;
            }

            public int Count
            {
                get;
                set;
            }

            #endregion // Public properties
        }

        #endregion // Supporting Types

    }

    #endregion // ObjectReferenceCollection

    
    
    
    
    public struct CMFObjectReference
    {

        public CMFObjectReference(CMFObject source, CMFObject target, ReferenceInfo info)
            : this()
        {
            // STEP 1; Validate input
            if (source == null)
                throw new ArgumentNullException("source", "source must be a valid CMFObject reference");

            if (target == null)
                throw new ArgumentNullException("target", "target must be a valid CMFObject reference");


            this.Source = source;
            this.Target = target;
            this.Info = info;
        }

        public CMFObject Source { get; private set; }
        public CMFObject Target { get; private set; }

        public ReferenceInfo Info { get; private set; }

    }

}
