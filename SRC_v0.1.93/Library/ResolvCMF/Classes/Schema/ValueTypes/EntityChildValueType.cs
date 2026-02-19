using System;
using Resolv.CMF.Entities;


namespace Resolv.CMF.Schema.ValueTypes
{
    public class EntityChildValueType : EntityValueType
    {
        #region Singleton code

        public static readonly EntityChildValueType Instance;

        /// <summary>
        /// Static constructor instantiates singleton
        /// </summary>
        static EntityChildValueType()
        {
            Instance = new EntityChildValueType();
        }

        /// <summary>
        /// Private constructor ensures that this class cannot be instantiated
        /// </summary>
        protected EntityChildValueType()
        {
        }

        #endregion



        public override int Id
        {
            get { return 102; }
        }

        public override string Name
        {
            get { return "reference_entity_child"; }
        }



        public override string Title
        {
            get { return "Entity Reference (to a child entity)"; }
        }


        public override void OnSetValue(Entity entity, Property property, EntityPropertyChangeType changeType, object newFieldKey, object newValue, object previousFieldKey, object previousValue, PropertySetArgs args)
        {
            // STEP 1: Handle entity reference tracking
                base.OnSetValue(entity, property, changeType, newFieldKey, newValue, previousFieldKey, previousValue, args);

            // STEP 2: Set up entity parent/child relationships
                var newValueNative = newValue as Entity;
                if (newValueNative != null)
                    entity.AttachChild(newValueNative);

                var prevValueNative = previousValue as Entity;
                if (prevValueNative != null)
                    entity.DetachChild(prevValueNative);

            // STEP 3: Ensure that child entity belongs to the same domain as the parent object
                if (newValueNative != null && newValueNative.IsInitialized)
                {
                    Domain domain = (entity is Domain) ? (Domain)entity : entity.Domain;
                    if (domain != null && newValueNative.DomainId != domain.Id)
                    {
                        newValueNative.DomainId = domain.Id;
                    }
                }
        }


        public override PropertyValueTypeSemantics Semantics
        {
            get
            {
                return base.Semantics | PropertyValueTypeSemantics.ReferenceIsChild | PropertyValueTypeSemantics.ReferenceDeleteCascadingAlways;
            }
        }

        protected override ValuePolicy DoGetDefaultValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new EntityValuePolicy(targetProperty, targetFieldKey, targetEntities);
        }
    }
}
