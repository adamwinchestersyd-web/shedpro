using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ForeSite.Designer.WindCode
{
    public enum FootingShape
    {
        UNSPECIFIED = 0,
        BoxFooting = 1,
        CylinderFooting = 2
    }

    public interface IFootingSpecification
    {
        double FootingLength { get; }
        double FootingWidth { get; }
        double FootingDepth { get; }

        FootingShape FootingShape { get; }
    }
}
