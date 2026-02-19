using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

using System.Collections;

using Resolv.CMF.Schema;

namespace Resolv.CMF.Entities
{
    public sealed class EntityReferenceInfoCollection : IEnumerable<EntityReferenceInfo>
    {
        private Dictionary<Guid, EntityReferenceInfo> _references;
        private Dictionary<Guid, EntityReferenceInfo[]> _referencesByPropertyId;
        private Dictionary<Guid, EntityReferenceInfo[]> _referencesByClassId;
 
        private Entity _target;


        public EntityReferenceInfoCollection(Entity target)
        {
            _target = target;

            // TODO: Change this to only instantiate dictionary once first reference is added
            _references = new Dictionary<Guid, EntityReferenceInfo>();
        }


        public Entity Target
        {
            get { return _target; }
        }

        public int Count
        {
            get { return _references.Count; }
        }

        public void AddReference(Entity source, Property property, object fieldKey) 
        {
            EntityReferenceInfo reference;
            if (TryGetReference(source, out reference))
            {
                // OPTION 1: The target entity is already referenced by the specified source 
                //           (possibly in a different property). We will update the existing 
                //           reference to include the specified property. If the property is 
                //           already named in the reference the AddProperty method will 
                //           silently abort.
                    reference.AddPropertyReference(property, fieldKey);   // Include the specified property
            }
            else
            {
                // OPTION 2: The target entity is not yet referenced by the specified source
                    reference = new EntityReferenceInfo(source, this.Target, property);
                    _references.Add(source.Id, reference);

                    // Subscribe to future changes in the entity reference
                    reference.PropertyChanged += new System.ComponentModel.PropertyChangedEventHandler(reference_PropertyChanged);

                    // Clear any caches dependent on the master list of references
                    this.InvalidateCaches();
            }
        }


        /// <summary>
        /// Removes the specified reference. If the source entity is being deleted and it 
        /// is desired that *all* references from the specified entity be removed 
        /// (regardless of which property), then a null value for property can be passed.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="property"></param>
        /// <param name="fieldKey"> </param>
        public bool RemoveReference(Entity source, Property property, object fieldKey)
        {
            return RemoveReference(source, true, property, fieldKey);
        }

        /// <summary>
        /// Remove all references from the source entity.
        /// </summary>
        /// <param name="source"></param>
        public bool RemoveReferences(Entity source)
        {
            return RemoveReference(source, false, null, null);
        }


        private bool RemoveReference(Entity source, bool removeSpecificPropertyReference, Property property, object fieldKey)
        {
            // STEP 1: Validate args
                if (removeSpecificPropertyReference && property == null)
                {
                    throw new ArgumentNullException("property");
                }

            // STEP 2: Attempt to get reference info from the source
                EntityReferenceInfo reference;
                bool deleteReference = true;
                if (!_references.TryGetValue(source.Id, out reference))
                {
                    return false;
                }

            // STEP 3: Remove reference(s)
                // 3a) A reference was found
                    if (removeSpecificPropertyReference)
                    {
                        reference.RemovePropertyReference(property, fieldKey);
                        deleteReference = (reference.SourceEntityUsagesCount == 0);  // Remove entity reference entirely if no properties reference the target anymore
                    }

                // 3b) Remove EntityReference entirely if no property references remain
                    if (deleteReference)
                    {
                        _references.Remove(source.Id);

                        // Subscribe to future changes in the entity reference
                        reference.PropertyChanged -= new System.ComponentModel.PropertyChangedEventHandler(reference_PropertyChanged);
                    }

            // STEP 4: Invalidate cached information dependent on references collection
                this.InvalidateCaches();

            // RETURN: Reference found
            return true;
        }



        public bool TryGetReference(Entity source, out EntityReferenceInfo reference)
        {
            return _references.TryGetValue(source.Id, out reference);
        }

        /// <summary>
        /// Gets an enumerable list of entity references from entities refering to the target via a 
        /// specified property. Returns the number of matching references as the result.
        /// </summary>
        /// <param name="property"></param>
        /// <param name="references"></param>
        /// <returns></returns>
        public int GetReferencesByProperty(Property property, out EntityReferenceInfo[] references)
        {
            EntityReferenceInfo[] result;

            // STEP 1: If a result has not been previously cached, then build a list of matching entity references
                if (_referencesByPropertyId == null || !_referencesByPropertyId.TryGetValue(property.Id, out result))
                {
                    var resultWorking = new List<EntityReferenceInfo>();
                    foreach (EntityReferenceInfo reference in _references.Values)
                    {
                        if (reference.IsReferencedByProperty(property))
                        {
                            // Include this reference in the result
                            resultWorking.Add(reference);
                        }
                    }

                    if (_referencesByPropertyId == null)
                        _referencesByPropertyId = new Dictionary<Guid, EntityReferenceInfo[]>();

                    result = resultWorking.ToArray();
                    _referencesByPropertyId.Add(property.Id, result);
                }

            // RETURN: Array of EntityReference objects
            references = result;

            // RETURN: Number of matching references
            return result.Length;
        }


        /// <summary>
        /// Gets an enumerable list of entity references from entities refering to the target via a 
        /// specified property. Returns the number of matching references as the result.
        /// </summary>
        /// <param name="property"></param>
        /// <param name="references"></param>
        /// <returns></returns>
        public EntityReferenceInfo[] GetReferencesByProperty(Property property)
        {
            EntityReferenceInfo[] result;
            this.GetReferencesByProperty(property, out result);

            return result;
        }


        /// <summary>
        /// Gets an enumerable list of entity references from entities of a specific type. Returns the 
        /// number of matching references as the result.
        /// </summary>
        /// <param name="entityClass"></param>
        /// <param name="references"></param>
        /// <returns></returns>
        public int GetReferencesByType(Class entityClass, out EntityReferenceInfo[] references)
        {
            EntityReferenceInfo[] result;

            // STEP 1: If a result has not been previously cached, then build a list of matching entity references
                if (_referencesByClassId == null || !_referencesByClassId.TryGetValue(entityClass.Id, out result))
                {
                    var resultWorking = new List<EntityReferenceInfo>();
                    foreach (EntityReferenceInfo reference in _references.Values)
                    {
                        if (reference.SourceEntity.Class.Equals(entityClass))
                        {
                            // Include this reference in the result
                            resultWorking.Add(reference);
                        }
                    }

                    if (_referencesByClassId == null)
                        _referencesByClassId = new Dictionary<Guid, EntityReferenceInfo[]>();

                    result = resultWorking.ToArray();
                    _referencesByClassId.Add(entityClass.Id, result);
                }

            // RETURN: Array of EntityReference objects
            references = result;

            // RETURN: Number of matching references
            return result.Length;
        }


        /// <summary>
        /// Gets an enumerable list of entity references from entities of a specific type. Returns the 
        /// number of matching references as the result.
        /// </summary>
        /// <param name="entityClass"></param>
        /// <returns></returns>
        public EntityReferenceInfo[] GetReferencesByType(Class entityClass)
        {
            EntityReferenceInfo[] result;
            this.GetReferencesByType(entityClass, out result);

            return result;
        }


        /// <summary>
        /// Returns TRUE if the target entity is referenced by the specified source 
        /// entity (in any property)
        /// </summary>
        /// <param name="source"></param>
        /// <returns></returns>
        public bool IsReferencedBy(Entity source)
        {
            return _references.ContainsKey(source.Id);
        }


        /// <summary>
        /// Returns TRUE if the target entity is referenced by the specified source in the 
        /// property provided.
        /// </summary>
        /// <param name="source"></param>
        /// <param name="property"></param>
        /// <returns></returns>
        public bool IsReferencedBy(Entity source, Property property)
        {
            EntityReferenceInfo reference;
            if (this.TryGetReference(source, out reference))
            {
                return (property == null) || reference.IsReferencedByProperty(property);
            }

            return false;
        }

        
        /// <summary>
        /// Returns TRUE if the target entity is referenced by at least one entity of the 
        /// specified type
        /// </summary>
        /// <param name="sourceClass"></param>
        /// <param name="property"></param>
        /// <returns></returns>
        public bool IsReferencedByType(Class sourceClass, Property property)
        {
            foreach (EntityReferenceInfo reference in _references.Values)
            {
                if (reference.SourceEntity.Class != sourceClass) 
                    continue;

                return (property == null) || reference.IsReferencedByProperty(property);
            }

            return false;
        }


        public bool IsReferencedByType(Class sourceClass)
        {
            return this.IsReferencedByType(sourceClass, null);
        }


        internal void InvalidateCaches()
        {
            _referencesByClassId = null;
            _referencesByPropertyId = null;
        }



        #region IEnumerable Implementation

        public IEnumerator<EntityReferenceInfo> GetEnumerator()
        {
            IEnumerable<EntityReferenceInfo> values = _references.Values;
            return values.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return _references.Values.GetEnumerator();
        }


        #endregion // IEnumerable Implementation



        public EntityReferenceInfo[] ToArray()
        {
            var result = new EntityReferenceInfo[this.Count];
            int i = 0;
            foreach (var entry in this._references)
            {
                result[i] = entry.Value;
                i++;
            }
            return result;
        }


        #region Event Handlers

        /// <summary>
        /// Responds to changes in member EntityReference objects (in the collection).
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void reference_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            // Clear any caches dependent on the master list of references
            this.InvalidateCaches();
        }

        #endregion // Event Handlers
    }
}
