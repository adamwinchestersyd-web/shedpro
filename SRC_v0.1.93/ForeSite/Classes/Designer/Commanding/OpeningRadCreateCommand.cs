using ForeSite.Designer.BuildingModel;
using Resolv.CMF.Commanding;
using Resolv.Extensions.System;

namespace ForeSite.Designer.Commanding
{

    public sealed class OpeningRadCreateCommand : OpeningResizableCreateCommand
    {
        #region Constructors

        //public RadCreateCommand(Building building) 
        //    : base(building, null)
        //{
        //}

        public OpeningRadCreateCommand(RADArgs args, Command redoCommand = null)
            : base(args, redoCommand)
        {
        }

        #endregion // Constructors



        public RADArgs ArgsNative { get { return this.Args as RADArgs; } }


        protected override void SetOpeningProperties(Opening opening, OpeningArgs args)
        {
            // STEP 1: Call on base functionality
                base.SetOpeningProperties(opening, args);

            // STEP 2: Perform opening specific initialisation
                RAD rad = Converters.CastTo<RAD>(opening);
                var argsNative = Converters.CastTo<RADArgs>(args);
                
                if (rad != null && args != null)
                {
                    rad.DriveSide = argsNative.DriveSide;
                    rad.DrivePreference = argsNative.DrivePreference;
                    rad.DriveType = argsNative.DriveSupplierPart;

                    rad.IsWindlocked = argsNative.IsWindlocked;
                    rad.RadDefinition = argsNative.RadDefinition;
                }
        }


    }
}
