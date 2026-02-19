using global::System;
using global::System.Collections.Generic;
using global::System.ComponentModel;
using System.Linq;
using System.Text;

using Resolv.CMF.Schema;

namespace Resolv.CMF.Entities
{
    public struct EntityReferenceInstanceInfo
    {
        public EntityReferenceInstanceInfo(Property property, object fieldKey)
            : this()
        {
            this.Property = property;
            this.FieldKey = fieldKey;
        }

        public Property Property { get; private set; }
        public object FieldKey { get; private set; }

        public bool IsEmpty { get { return this.Property == null; } }
    }

    public sealed class EntityReferenceInfo : INotifyPropertyChanged
    {
        #region Supporting Types



        #endregion

        #region Field Declarations

        private Dictionary<Guid, List<object>> _propertiesAndKeys;

        //private List<EntityReferenceInstanceInfo> _propertiesAndKeys;
        private Entity _targetEntity;
        private Entity _sourceEntity;

        private Property[] _usageProperties;
        private IList<EntityReferenceInstanceInfo> _usages;
        private int _usageCount;

        #endregion


        #region Event Declarations and Invocators

        public event global::System.ComponentModel.PropertyChangedEventHandler PropertyChanged;


        private void OnPropertyChanged(string propertyName)
        {
            this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
        }
        private void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            global::System.ComponentModel.PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null) handler(this, e);
        }

        #endregion // Event Declarations and Invocators


        #region Constructors

        public EntityReferenceInfo(Entity sourceEntity, Entity targetEntity, Property property, object fieldKey = null)
            : this(sourceEntity, targetEntity)
        {
            if (property == null)
                throw new ArgumentNullException("property");

            this._propertiesAndKeys = new Dictionary<Guid, List<object>>();

            var usageInfo = new List<object>() {fieldKey};
            this._propertiesAndKeys.Add(property.Id, usageInfo);

            this._usageCount = 1;
        }

        private EntityReferenceInfo(Entity sourceEntity, Entity targetEntity)
        {
            this.SourceEntity = sourceEntity;
            this.TargetEntity = targetEntity;
        }

        #endregion // Constructors



        /// <summary>
        /// The source entity (that references the target entity, which is 
        /// the owner of the collection of EntityReferences)
        /// </summary>
        public Entity SourceEntity
        {
            get { return _sourceEntity; }
            private set
            {
                if (_sourceEntity == value)
                    return;

                _sourceEntity = value;

                OnPropertyChanged("SourceEntity");
            }
        }


        /// <summary>
        /// Gets a list of the current properties where the target 
        /// entity is referencd by the source entity
        /// </summary>
        public Property[] SourceEntityProperties
        {
            get
            {
                if (this._usageProperties == null)
                {
                    if (this._propertiesAndKeys != null)
                    {
                        var properties = new Property[this._propertiesAndKeys.Count];
                        int idx = 0;
                        foreach (var item in this._propertiesAndKeys)
                        {
                            properties[idx] = this.TargetEntity.Environment.Properties[item.Key];
                            idx++;
                        }

                        this._usageProperties = properties;
                    }
                    else
                    {
                        this._usageProperties = new Property[0];
                    }
                }

                return this._usageProperties;
            }
        }

        /// <summary>
        /// Gets a list of the current properties and fields where the 
        /// target entity is referenced by the source entity.
        /// </summary>
        public IList<EntityReferenceInstanceInfo> SourceEntityUsages
        {
            get
            {
                if (this._usages == null)
                {
                    if (this._propertiesAndKeys != null)
                    {
                        var usages = new List<EntityReferenceInstanceInfo>(this._propertiesAndKeys.Count * 2);
                        foreach (var item in this._propertiesAndKeys)
                        {
                            var property = this.TargetEntity.Environment.Properties[item.Key];
                            foreach (var key in item.Value)
                            {
                                usages.Add(new EntityReferenceInstanceInfo(property, key));
                            }
                        }

                        this._usages = usages.AsReadOnly();
                    } 
                    else
                    {
                        this._usages = new EntityReferenceInstanceInfo[0];
                    }
                }

                return this._usages;
            }
        }


        /// <summary>
        /// Gets an enumerable list of all properties where the target 
        /// entity is referenced by the source
        /// </summary>
        public int SourceEntityUsagesCount
        {
            get { return this._usageCount; }
        }


        public EntityReferenceInstanceInfo GetFirstUsage()
        {
            // STEP 1: Shortcut: Use pre-built list if possible
            if (this._usages != null)
            {
                return this._usages[0];
            }

            // STEP 2: If list has not been built, don't bother to build the entire thing - just stop at item #1
            if (this._propertiesAndKeys != null)
            {
                foreach (var item in this._propertiesAndKeys)
                {
                    if (item.Value.Count == 0)
                        continue;

                    return new EntityReferenceInstanceInfo(this.SourceEntity.Environment.Properties[item.Key], item.Value[0]);
                }
            }

            // RETURN: No first usage
            return new EntityReferenceInstanceInfo();
        }


        private void OnSourceEntityUsagesChanged()
        {
            this._usages = null;
            OnPropertyChanged("SourceEntityUsages");
            OnPropertyChanged("SourceEntityUsagesCount");
        }


        private void OnSourceEntityPropertiesChanged()
        {
            this._usageProperties = null;
            OnPropertyChanged("SourceEntityProperties");
        }



        /// <summary>
        /// Gets or sets the target entity (right hand side) of this reference. EntityReferencesCollection 
        /// objects contain collections of EntityReferences with a common Target Entity.
        /// </summary>
        public Entity TargetEntity
        {
            get { return _targetEntity; }
            private set
            {
                if (_targetEntity == value)
                    return;

                _targetEntity = value;

                OnPropertyChanged("TargetEntity");
            }
        }


        public bool IsReferencedByProperty(Property property)
        {
            return _propertiesAndKeys.ContainsKey(property.Id);
        }

        public void AddPropertyReference(Property property, object fieldKey)
        {
            List<object> usagesList;
            bool propertiesListChanged = false;
            bool usagesListChanged = false;

            if ((this._propertiesAndKeys == null) || !_propertiesAndKeys.TryGetValue(property.Id, out usagesList))
            {
                if (this._propertiesAndKeys == null)
                {
                    this._propertiesAndKeys = new Dictionary<Guid, List<object>>();
                }

                usagesList = new List<object>();
                _propertiesAndKeys.Add(property.Id, usagesList);
                propertiesListChanged = true;
            }

            if (!usagesList.Contains(fieldKey))
            {
                usagesList.Add(fieldKey);
                this._usageCount++;
                usagesListChanged = true;
            }

            // RAISE events
            if (propertiesListChanged)
            {
                OnSourceEntityPropertiesChanged();
            }
            if (usagesListChanged)
            {
                OnSourceEntityUsagesChanged();
            }
        }

        public bool RemovePropertyReference(Property property, object fieldKey)
        {
            List<object> usagesList;

            if ((this._propertiesAndKeys == null) || !_propertiesAndKeys.TryGetValue(property.Id, out usagesList))
            {
                return false;
            }

            int idx = usagesList.IndexOf(fieldKey);
            if (idx == -1)
                return false;

            usagesList.RemoveAt(idx);
            this._usageCount--;

            if (usagesList.Count == 0)
            {
                this._propertiesAndKeys.Remove(property.Id);
                OnSourceEntityPropertiesChanged();
            }

            OnSourceEntityUsagesChanged();
            return true;
        }



        #region Static Helper Methods

        /// <summary>
        /// Helper method to update a single entity reference (i.e. in a simple property, or a single item within a collection property)
        /// </summary>
        /// <param name="source"></param>
        /// <param name="property"></param>
        /// <param name="newFieldKey"> </param>
        /// <param name="newTarget">The actual property value "payload" (.Value property of most PropertyValue-derived types)</param>
        /// <param name="previousFieldKey"> </param>
        /// <param name="previousTarget">The previous property value "payload" (.Value property of most PropertyValue-derived types)</param>
        /// <returns></returns>
        public static bool SetEntityReferenceSingleBackpointer(Entity source, Property property, object newFieldKey, Entity newTarget, object previousFieldKey, Entity previousTarget)
        {
            // STEP 1: Ensure that we have a "source" entity for the reference (PropertyValue objects can be initialised 
            //         in a sort of "virtual" state within editor controls and the like, where they are not bound to a 
            //         particular entity).
                if (source == null)
                    return false;

            // STEP 2: Ensure that we have an Entity Reference property
                if ((property.ValueType.Semantics & PropertyValueTypeSemantics.EntityReference) != PropertyValueTypeSemantics.EntityReference)
                    return false;

            // STEP 3: Update reference "backpointers" at target entity
                // Add "reference backpointer" for newly referenced entity
                if (
                    newTarget != null 
                    && (
                        (newTarget != previousTarget)
                        || (newFieldKey != previousFieldKey)
                        )
                    )
                {
                    newTarget.References.AddReference(source, property, newFieldKey);
                }
                    

                // Remove "reference backpointer" for previously referenced entity
                if (
                    previousTarget != null 
                    && (
                        (newTarget != previousTarget)
                        || (newFieldKey != previousFieldKey)
                        )
                    )
                {
                    previousTarget.References.RemoveReference(source, property, previousFieldKey);
                }
                //else if ((newTarget != null) && previousFieldKey != null && previousFieldKey != newFieldKey)
                //{
                //    // This shouldn't be executed - as all changes to field keys would be 
                //    // taken care of by the previous IF clause (key changes should have new 
                //    // and previous targets set to the same object)
                //    newTarget.References.RemoveReference(source, property, previousFieldKey);
                //}

            // RETURN: Success
            return true;
        }


        #endregion

        
    }
}
