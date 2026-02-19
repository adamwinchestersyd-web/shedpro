using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ForeSite.Presentation.Controls.UI
{
    public enum ZoomMode
    {
        NONE = 0,

        /// <summary>
        /// Specifies that the zoom factor will be constant
        /// </summary>
        FixedFactor = 1,

        /// <summary>
        /// Specifies that the document should automatically scale the contents to fit the viewport as it resizes
        /// </summary>
        ToFitFactor = 2,
    }

    public interface IZoomableDocument
    {
        ZoomMode[] ZoomModesSupported { get; }

        /// <summary>
        /// Gets or sets the current zoom mode
        /// </summary>
        ZoomMode ZoomMode { get; set; }

        /// <summary>
        /// Gets or sets the current scaling factor
        /// </summary>
        double ZoomFactor { get; set; }

        /// <summary>
        /// Returns the scaling factor required to "fit" the contents to the available viewport
        /// </summary>
        double ZoomFactorToFit { get; }
    }
}
