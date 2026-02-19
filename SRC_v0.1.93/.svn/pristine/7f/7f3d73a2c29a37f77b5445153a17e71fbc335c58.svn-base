using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;

namespace ForeSite.Designer.BuildingModel
{
    public interface IOpeningArgs
    {
        int GetEndAnchorLinksCount(WallEnd end);
        AnchorLinkArgs GetEndAnchorLinkArgs(WallEnd end, int index = 0);
        void SetEndAnchorLinkArgs(WallEnd end, AnchorLinkArgs link, int index = 0);

        Wall Wall { get; set; }

        ModelAxis Axis { get; }

        double Width { get; set; }
        double Height { get; set; }

        OpeningPositionMode HCoordinateMode { get; }
        double HCoordinate { get; set; }
        double HCoordinateEffective { get; set; }
        double HCoordinateOffset { get; set; }

        OpeningPositionMode YMode { get; set; }
        double Y { get; set; }


        bool End1JambIsRequired { get; }
        LinearMetal End1JambMaterial { get; set; }
        double End1ClearanceMin { get; set; }

        bool End2JambIsRequired { get; }
        LinearMetal End2JambMaterial { get; set; }
        double End2ClearanceMin { get; set; }

        double HeadClearanceMin { get; set; }
    }
}
