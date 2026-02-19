using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF;

namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// Common properties and methods for frames (e.g. awning frames and portal frames) 
    /// supported by columnar or span supports (columns and raking beams)
    /// </summary>
    public interface ISupportedFrame
    {
        /// <summary>
        /// Sets whether the support at the specified position is removed (replaced with a span of the appropriate type)
        /// </summary>
        /// <param name="supportPosition"></param>
        /// <param name="value"></param>
        OperationResult SetColumnIsRemoved(ModelAxisDirection supportPosition, bool value);

        bool GetColumnIsRemoved(ModelAxisDirection supportPosition);

        ISupport GetSupport(ModelAxisDirection supportPosition);
    }
}
