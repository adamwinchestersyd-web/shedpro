using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF;
using Resolv.CMF.Commanding;

namespace ForeSite.Designer.Commanding
{
    public sealed class OpeningClearCreateCommand : OpeningResizableCreateCommand
    {
        #region Constructors

        //public RadCreateCommand(Building building) 
        //    : base(building, null)
        //{
        //}

        public OpeningClearCreateCommand(ClearOpeningArgs args, Command redoCommand)
            : base(args, redoCommand)
        {
        }

        #endregion // Constructors



        public ClearOpeningArgs ArgsNative { get { return this.Args as ClearOpeningArgs; } }


        //protected override OperationResult PerformCommand(ref MessageCollection messages)
        //{
        //    // STEP 1: Delegate to base functionality
        //        var result = base.PerformCommand(ref messages);
        //        if (!result.IsSuccess())
        //            return result;

        //    // STEP 2: Perform opening specific initialisation
        //        var resultOpening = this.ResultOpening as ClearOpening;
        //        var args = this.ArgsNative;
        //        if (resultOpening != null && args != null)
        //        {
        //            result |= OperationResult.DataChanged;

        //            resultOpening.Finish = args.DoorFinish;
        //        }

        //    // RETURN: SUCCESS
        //    return result;
        //}


    }
}
