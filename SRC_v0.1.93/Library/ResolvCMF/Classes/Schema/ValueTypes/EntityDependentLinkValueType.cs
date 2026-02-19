using System;
using Resolv.CMF.Entities;


namespace Resolv.CMF.Schema.ValueTypes
{
    public class EntityDependentLinkValueType : EntityValueType
    {
        #region Singleton code

        public static readonly EntityDependentLinkValueType Instance;

        /// <summary>
        /// Static constructor instantiates singleton
        /// </summary>
        static EntityDependentLinkValueType()
        {
            Instance = new EntityDependentLinkValueType();
        }

        /// <summary>
        /// Private constructor ensures that this class cannot be instantiated
        /// </summary>
        private EntityDependentLinkValueType()
        {
        }

        #endregion



        public override int Id
        {
            get { return 104; }
        }

        public override string Name
        {
            get { return "reference_entity_link_dependent"; }
        }


        public override string Title
        {
            get { return "Entity Reference (to a dependent object)"; }
        }


        public override PropertyValueTypeSemantics Semantics
        {
            get
            {
                return base.Semantics | PropertyValueTypeSemantics.ReferenceIsLink | PropertyValueTypeSemantics.ReferenceDeleteCascadingUnreferenced;
            }
        }

        protected override ValuePolicy DoGetDefaultValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new EntityValuePolicy(targetProperty, targetFieldKey, targetEntities);
        }
    }
}
