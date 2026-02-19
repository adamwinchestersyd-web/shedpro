using System;
using Resolv.CMF.Entities;


namespace Resolv.CMF.Schema.ValueTypes
{
    public class EntityLinkValueType : EntityValueType
    {
        #region Singleton code

        public static readonly EntityLinkValueType Instance;

        /// <summary>
        /// Static constructor instantiates singleton
        /// </summary>
        static EntityLinkValueType()
        {
            Instance = new EntityLinkValueType();
        }

        /// <summary>
        /// Private constructor ensures that this class cannot be instantiated
        /// </summary>
        private EntityLinkValueType()
        {
        }
        #endregion



        public override int Id
        {
            get { return 101; }
        }

        public override string Name
        {
            get { return "reference_entity_link"; }
        }


        public override string Title
        {
            get { return "Entity Reference";  }
        }





        public override PropertyValueTypeSemantics Semantics
        {
            get
            {
                return base.Semantics | PropertyValueTypeSemantics.ReferenceIsLink;
            }
        }


        protected override ValuePolicy DoGetDefaultValuePolicy(Property targetProperty, string targetFieldKey, EntitySelection targetEntities)
        {
            return new EntityValuePolicy(targetProperty, targetFieldKey, targetEntities);
        }

    }
}
