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
    public sealed class OpeningWindowCreateCommandArgs : OpeningFixedArgs
    {
        public OpeningWindowCreateCommandArgs(Building building)
            : base(building)
        {
        }

        protected override double DoGetJambHSize(WallEnd end, LinearMetal jambMaterial)
        {
            LFlashing jambMaterialNative = jambMaterial as LFlashing;
            if (jambMaterialNative == null || jambMaterialNative.ProfileOverallBreadth == null)
                return 0.0;

            return jambMaterialNative.ProfileOverallBreadth.Value;
        }
    }



    public sealed class OpeningWindowCreateCommand : OpeningFixedCreateCommand
    {
        #region Constructors

        //public RadCreateCommand(Building building) 
        //    : base(building, null)
        //{
        //}

        public OpeningWindowCreateCommand(OpeningWindowCreateCommandArgs args, Command redoCommand)
            : base(args, redoCommand)
        {
        }

        #endregion // Constructors



        public OpeningWindowCreateCommandArgs ArgsNative { get { return this.Args as OpeningWindowCreateCommandArgs; } }


        //protected override OperationResult PerformCommand(ref MessageCollection messages)
        //{
        //    // STEP 1: Delegate to base functionality
        //        var result = base.PerformCommand(ref messages);
        //        if (!result.IsSuccess())
        //            return result;

        //    // STEP 2: Perform opening specific initialisation
        //        var resultOpening = this.ResultOpening as Window;
        //        var args = this.ArgsNative;
        //        if (resultOpening != null && args != null)
        //        {
        //            result |= OperationResult.DataChanged;

        //            resultOpening.OpeningFinish = args.WindowFinish;
        //        }

        //    // RETURN: SUCCESS
        //    return result;
        //}


    }
}