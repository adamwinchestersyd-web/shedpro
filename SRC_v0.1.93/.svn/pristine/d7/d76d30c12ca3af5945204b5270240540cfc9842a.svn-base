using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ForeSite.Designer.BuildingModel
{

    #region Supporting Types

    public sealed class SectionComponentRegion<TSectionComponent> 
        where TSectionComponent : SectionComponent
    {
        public SectionComponentRegion(SectionComponentAnchors anchors, IList<TSectionComponent> currentSectionComponents)
        {
            this.Anchors = anchors;

            this.CurrentSectionComponents = (currentSectionComponents == null || currentSectionComponents.Count == 0)
                ? null
                : currentSectionComponents.ToArray();
        }


        public SectionComponentAnchors Anchors { get; private set; }
        public TSectionComponent[] CurrentSectionComponents { get; private set; }
    }


    #endregion // Supporting Types

    //public interface ISectionComponentRegionSource
    //{
    //    bool IsSectionComponentSupported(Type sectionComponentType);
    //}

    public interface ISectionComponentRegionSource<TSectionComponent> : IComponent
        where TSectionComponent : SectionComponent
    {
        void AppendSectionComponentRegions(List<SectionComponentRegion<TSectionComponent>> regions) ;

        Gridline GetSectionComponentRegionSourceBoundingGridline(ModelAxisDirection direction, Type sectionComponentType);
    }
}
