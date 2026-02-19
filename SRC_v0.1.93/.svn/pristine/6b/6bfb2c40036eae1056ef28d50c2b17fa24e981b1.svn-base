using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.UI;


// TODO: Move this into Resolv.CMF library
namespace ForeSite.Designer.Tools
{
    public delegate void SelectionChangedHandler(ISelectionSource sender);


    public interface ISelectionSource
    {
        event SelectionChangedHandler SelectionChanged;

        EntitySelection Selection
        {
            get;
        }

        void SelectionAdd(Entity item);
        void SelectionRemove(Entity item);
        void SelectionClear();
        void SelectionSet(Entity item);
        void SelectionSet(IList<Entity> items);
    }
}
