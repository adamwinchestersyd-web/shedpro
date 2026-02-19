using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.Extensions.System.UI;

namespace Resolv.CMF.UI
{
    /// <summary>
    /// Provides a Title/Value pair for use in UI and DataBinding applications 
    /// where it is necessary to associate a label with an entity - or 
    /// a null reference.
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    public class EntityOptionWrapper<TEntity> : OptionWrapper<TEntity>
        where TEntity : Entity
    {
        public EntityOptionWrapper(TEntity value, string title = null)
            : base(value, title)
        {
        }

        public override string Title
        {
            get { return base.Title ?? NamedCMFObject.GetTitleOrNameOrIdentity(this.Value); }
            set { base.Title = value; }
        }



        public static EntityOptionWrapper<T>[] GetEntityOptions<T>(Class entityClass, bool includeDefaultOption, T defaultValue = null, string defaultTitle = "")
            where T : Entity
        {

                int offset = includeDefaultOption ? 1 : 0;

                var env = entityClass.Environment;
                var entities = env.Entities.GetEntities(entityClass.Domain, entityClass);

                EntityOptionWrapper<T>[] result = new EntityOptionWrapper<T>[entities.Count + offset];

                if (includeDefaultOption)
                {
                    result[0] = new EntityOptionWrapper<T>(defaultValue, defaultTitle);
                }

                for (int i = 0; i < entities.Count; i++)
                {
                    var item = entities[i] as T;
                    string itemTitle = item != null ? null : String.Format("(Error: Could not get {0})", entityClass.Title);

                    result[i + offset] = new EntityOptionWrapper<T>(item, itemTitle);
                }

            return result;
        }


        public static EntityOptionWrapper<T>[] GetEntityOptions<T>(ref EntityOptionWrapper<T>[] cachedResult, Class entityClass, bool includeDefaultOption, T defaultValue = null, string defaultTitle = "")
            where T : Entity
        {
            return cachedResult ??
                   (cachedResult = GetEntityOptions(entityClass, includeDefaultOption, defaultValue, defaultTitle));
        }


        public static EntityOptionWrapper<T>[] GetEntityOptions<T>(IList<T> entities, bool includeDefaultOption, T defaultValue = null, string defaultTitle = "")
            where T : Entity
        {
            int offset = includeDefaultOption ? 1 : 0;
            var result = new EntityOptionWrapper<T>[entities.Count + offset];

            if (includeDefaultOption)
            {
                result[0] = new EntityOptionWrapper<T>(defaultValue, defaultTitle);
            }

            for (int i = 0; i < entities.Count; i++)
            {
                result[i + offset] = new EntityOptionWrapper<T>(entities[i]);
            }

            return result;
        }


        public static EntityOptionWrapper<T>[] GetEntityOptions<T>(ref EntityOptionWrapper<T>[] cachedResult, IList<T> entities, bool includeDefaultOption, T defaultValue = null, string defaultTitle = "")
            where T : Entity
        {
            return cachedResult ?? GetEntityOptions(entities, includeDefaultOption, defaultValue, defaultTitle);
        }



    }
}
