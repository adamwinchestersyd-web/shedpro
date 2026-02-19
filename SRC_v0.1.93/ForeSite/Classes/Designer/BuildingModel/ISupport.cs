using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.ViewModel;

namespace ForeSite.Designer.BuildingModel
{
    public interface ISupport : IAnchor
    {
        /// <summary>
        /// Retuirns TRUE if the support is a span (e.g. a raking beam)
        /// </summary>
        bool SupportIsSpan { get; }

        /// <summary>
        /// Returns TRUE if the support type requires a footing
        /// </summary>
        bool SupportRequiresFooting { get; }

        /// <summary>
        /// Returns TRUE if the support type requires a concrete pad (but not 
        /// necessarily a large-volume footing)
        /// </summary>
        bool SupportRequiresPad { get; }

        /// <summary>
        /// Returns TRUE if the support position can be spanned. In the case of a support 
        /// that is a span (e.g. a raking beam) this will return TRUE.
        /// </summary>
        bool SupportPositionCanBeSpanned { get; }

        /// <summary>
        /// Returns the direction (front or rear) that the support is aligned with.
        /// </summary>
        ModelAxisDirection SupportPosition { get; }

        /// <summary>
        /// Gets the parent (supported frame)
        /// </summary>
        ISupportedFrame SupportFrame { get; }

        /// <summary>
        /// Gets the portal frame that the support is positioned along
        /// </summary>
        PortalFrame SupportPortalFrame { get; }

        double SupportRearZCoordinate { get; }
        double SupportFrontZCoordinate { get; }

        double SupportLeftXCoordinate { get; }
        double SupportRightXCoordinate { get; }

        double SupportBottomYCoordinate { get; }
        double SupportTopYCoordinate { get; }


        double SupportZSize { get; }

        double SupportXSize { get; }


        double SupportOriginZCoordinate { get; }

        double SupportOriginXCoordinate { get; }


        /// <summary>
        /// Returns the X gridline that the support is aligned to
        /// </summary>
        Gridline SupportOriginXGridline { get; }


        /// <summary>
        /// Returns the Z gridline that the support is aligned to
        /// </summary>
        Gridline SupportOriginZGridline { get; }
    }
}
