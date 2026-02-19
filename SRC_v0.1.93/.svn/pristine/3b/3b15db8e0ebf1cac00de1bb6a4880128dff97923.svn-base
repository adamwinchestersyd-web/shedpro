using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF.Commanding;
using Resolv.Extensions.System;

namespace ForeSite.Designer.Commanding
{
    public abstract class OpeningResizableCreateCommand : OpeningCreateCommand
    {
        #region Constructors
        protected OpeningResizableCreateCommand(OpeningResizableArgs args, Command redoCommand) 
            : base(args, redoCommand)
        {
        }

        #endregion // Constructors

        protected override void SetOpeningProperties(Opening opening, OpeningArgs args)
        {
            // STEP 1: Call on base functionality
                base.SetOpeningProperties(opening, args);

            // STEP 2: Perform opening specific initialisation
                OpeningResizable openingNative = Converters.CastTo<OpeningResizable>(opening);
                var argsNative = Converters.CastTo<OpeningResizableArgs>(args);

                if (openingNative != null && argsNative != null)
                {
                    openingNative.HeightMode = argsNative.HeightMode;
                    openingNative.WidthMode = argsNative.WidthMode;
                }
        }
    }
}
