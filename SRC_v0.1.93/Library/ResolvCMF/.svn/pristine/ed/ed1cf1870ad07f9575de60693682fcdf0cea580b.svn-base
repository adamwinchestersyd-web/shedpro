using System;
using Resolv.CMF.Entities;


namespace Resolv.CMF.Schema.ValueTypes
{
    public class EntityBackpointerValueType : EntityValueType
    {
        #region Singleton code

        public static readonly EntityBackpointerValueType Instance;

        /// <summary>
        /// Static constructor instantiates singleton
        /// </summary>
        static EntityBackpointerValueType()
        {
            Instance = new EntityBackpointerValueType();
        }

        /// <summary>
        /// Private constructor ensures that this class cannot be instantiated
        /// </summary>
        protected EntityBackpointerValueType()
        {
        }

        #endregion



        public override int Id
        {
            get { return 103; }
        }

        public override string Name
        {
            get { return "reference_entity_backpointer"; }
        }

        public override string Title
        {
            get { return "Entity Reference (backpointer)"; }
        }

        public override PropertyValueTypeSemantics Semantics
        {
            get
            {
                return base.Semantics | PropertyValueTypeSemantics.ReferenceIsBackpointer;
            }
        }


        protected override ValuePolicy DoGetDefaultValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new EntityValuePolicy(targetProperty, targetFieldKey, targetEntities);     // New BooleanValuePolicy is initialised with defaults
        }

    }
}
