using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;

namespace Resolv.CMF.UI.WPF.Diagnostic
{
    /// <summary>
    /// Base class for Tree View Item Models that relate to a specific entity
    /// </summary>
    public abstract class EntityTreeViewItemModel : NamedCMFObjectTreeViewItemModel<Entity>
    {
        protected EntityTreeViewItemModel(TreeViewItemModel parent, Entity source)
            : base(parent, source)
        {
        }


        protected virtual void OnSourcePropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Property.Name == TitledEntity.EntityType.PROPNAME_Title)
            {
                RefreshLabel();
            }
        }

        protected override void OnSourceChanged(NamedCMFObject previousSource, NamedCMFObject currentSource)
        {
            // STEP 1: Call Base actions
                base.OnSourceChanged(previousSource, currentSource);

            // STEP 2: Call entity-specific actions
                OnSourceEntityChanged(
                    Converters.CastTo<Entity>(previousSource, ensureNonNull: false), 
                    Converters.CastTo<Entity>(currentSource, ensureNonNull: false)
                );
        }


        protected virtual void OnSourceEntityChanged(Entity previousSource, Entity currentSource)
        {
            // STEP 1: Unsubscribe to events from previous source
                if (previousSource != null)
                {
                    previousSource.Environment.RemoveEntityPropertyChangeHandler(previousSource, this.OnSourcePropertyChanged);
                }

            // STEP 2: Subscribe to events from new source
                if (currentSource != null)
                {
                    currentSource.Environment.AddEntityPropertyChangeHandler(currentSource, this.OnSourcePropertyChanged);
                }
        }


        protected override void RefreshLabel()
        {
            this.Label = Entity.GetTitleAndIdentity(this.SourceNative);
        }

    }
}
