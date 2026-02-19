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
    public sealed class OpeningPADoorCreateCommandArgs : OpeningFixedArgs
    {
        public OpeningPADoorCreateCommandArgs(Building building)
            : base(building)
        {
            this.HingeSide = OpeningSide.Left;
        }

        public OpeningSide HingeSide { get; set; }


        protected override double DoGetJambHSize(WallEnd end, CMF.Entities.Inventory.Parts.LinearMetal.LinearMetal jambMaterial)
        {
            LFlashing jambMaterialNative = jambMaterial as LFlashing;
            if (jambMaterialNative == null || jambMaterialNative.ProfileOverallBreadth == null)
                return 0.0;

            return jambMaterialNative.ProfileOverallBreadth.Value;
        }
    }



    public sealed class OpeningPADoorCreateCommand : OpeningFixedCreateCommand
    {
        #region Constructors

        //public RadCreateCommand(Building building) 
        //    : base(building, null)
        //{
        //}

        public OpeningPADoorCreateCommand(OpeningPADoorCreateCommandArgs args, Command redoCommand)
            : base(args, redoCommand)
        {
        }

        #endregion // Constructors



        public OpeningPADoorCreateCommandArgs ArgsNative { get { return this.Args as OpeningPADoorCreateCommandArgs; } }


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            // STEP 1: Delegate to base functionality
                var result = base.PerformCommand(ref messages);
                if (!result.IsSuccess())
                    return result;

            // STEP 2: Perform opening specific initialisation
                var resultOpening = this.ResultOpening as PADoor;
                var args = this.ArgsNative;
                if (resultOpening != null && args != null)
                {
                    result |= OperationResult.DataChanged;

                    resultOpening.HingeSide = args.HingeSide;
                }

            // RETURN: SUCCESS
            return result;
        }


    }
}
