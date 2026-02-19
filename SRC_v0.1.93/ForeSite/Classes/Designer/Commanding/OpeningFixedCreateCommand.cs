using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF.Commanding;
using Resolv.Extensions.System;

namespace ForeSite.Designer.Commanding
{
    public abstract class OpeningFixedCreateCommand : OpeningCreateCommand
    {
        #region Constructors
        protected OpeningFixedCreateCommand(OpeningFixedArgs args, Command redoCommand) 
            : base(args, redoCommand)
        {
        }

        #endregion // Constructors
    }
}
