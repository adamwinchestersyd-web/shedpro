using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF;
using Resolv.CMF.Commanding;

namespace ForeSite.Designer.Commanding
{
    public sealed class OpeningRemoveCommandArgs
    {
        private ComponentReferenceByName _targetReference;

        public OpeningRemoveCommandArgs(Opening target)
        {
            this.Target = target;
        }

        /// <summary>
        /// Gets the 
        /// </summary>
        public Opening Target 
        { 
            get
            {
                return this._targetReference.Component as Opening;
            }
            set
            {
                this._targetReference = new ComponentReferenceByName(value);
            }
        }
    }



    public sealed class OpeningRemoveCommand : Command
    {
        #region Constructors

        //public RadCreateCommand(Building building) 
        //    : base(building, null)
        //{
        //}

        public OpeningRemoveCommand(OpeningRemoveCommandArgs args, Command redoCommand = null)
            : base("Remove Opening", "", redoCommand, args.Target.Environment)
        {
            this.Args = args;
        }

        #endregion // Constructors



        public OpeningRemoveCommandArgs Args { get; set; }


        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            // STEP 1: Perform opening specific initialisation
                var opening = this.Args.Target;

            // STEP 2: If opening has next/previous references then update openings on either side
                var nextOpening = opening.NextOpening;
                var prevOpening = opening.PreviousOpening;

                if (nextOpening != null && nextOpening.PreviousOpening == opening)
                    nextOpening.PreviousOpening = prevOpening;

                if (prevOpening != null && prevOpening.NextOpening == opening)
                    prevOpening.NextOpening = nextOpening;

            // STEP 3: Remove opening from parent wall's Openings collection
                var result = opening.ParentWall.Openings.DeleteValue(opening.Id.ToString(), PropertySetArgs.SystemSpecifiedValue);

            // STEP 4: FLAG opening for deletion
                result.CombineLinked(opening.Delete(commitImmediately: false));

            // RETURN: Result of all operations
            return result;
        }


    }
}
