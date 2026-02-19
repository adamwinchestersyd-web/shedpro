using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Component = ForeSite.Designer.BuildingModel.Component;

namespace ForeSite.Designer.Commanding
{
    public abstract class OpeningCreateCommand : Command
    {
        private OpeningArgs _args;

        #region Constructors

        //public OpeningCreateCommand(OpeningCreateCommandArgs args)
        //    : this(args, null)
        //{

        //}

        protected OpeningCreateCommand(OpeningArgs args, Command redoCommand) 
            : base("Add Opening", "", redoCommand, args.Building.Environment)
        {
            this.Args = args;

            // TODO: Implement OpeningRemoveCommand
            // Create Undo command if necessary. If this is an 'Undo' command (with a reference back to a "redo" command then we will not create an "undo of undo")
            //if (redoCommand == null)
            //    new OpeningRemoveCommand(args, this);
        }

        #endregion // Constructors



        #region Public Properties

        public OpeningArgs Args
        {
            get { return _args; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "Command Args cannot be null!");

                _args = value;
            }
        }

        public Opening ResultOpening { get; protected set; }


        #endregion // Public Properties


        #region Command Implementation

        protected override OperationResult PerformCommand(ref MessageCollection messages)
        {
            // STEP 1: Get references
                var args = this.Args;
                var wall = args.Wall;

            // STEP 2: Instantiate new opening
                var opening = args.OpeningClass.NewEntity() as Opening;
                if (opening == null)
                    throw new Exception(String.Format("Internal Error. Could not instantiate new opening of the specified type ({0})", this.Args.OpeningClass.Name));

            // STEP 3: Initialise opening properties
                opening.InitialState = ObjectInitState.New;
                this.SetOpeningProperties(opening, args);
            

            // STEP 4: Change wall alignment if required
                if (opening is RAD && wall.Axis == ModelAxis.Z)
                {
                    // We are adding a RAD to an end wall
                    wall.WallAlignment = WallAlignment.Flush;
                }

            // STEP 5: ADD new opening to model
                wall.Openings.AppendValue(opening.Id.ToString(), opening, PropertySetArgs.SystemSpecifiedValue);

            // RETURN: SUCCESS + Reference to new opening
            this.ResultOpening = opening;
            return OperationResult.Success | OperationResult.DataChanged;
        }

        protected virtual void SetOpeningProperties(Opening opening, OpeningArgs args)
        {
            opening.Definition = args.OpeningDefinition;

            if (!opening.IsFixedSize)
            {
                opening.Width = args.Width;
                opening.Height = args.Height;
            }

            opening.Y = args.Y;

            if (args.OpeningFinish != null)
                opening.OpeningFinish = args.OpeningFinish;

            if (args.FlashingFinish != null)
                opening.FlashingFinish = args.FlashingFinish;

            SetOpeningProperties_SetEndAnchorLinks(opening, WallEnd.End1, args);
            SetOpeningProperties_SetEndAnchorLinks(opening, WallEnd.End2, args);

            // TEST: See whether this helps with errors due to group refresh 
            // D.Scott: 26-Jan-2015: Commented this out as it was joining openings to the Building Model before wall.Openings was updated
            //opening.Parent = args.Wall;

            opening.PreviousOpening = args.PreviousOpening;
            if (opening.PreviousOpeningOffsetIsLocked)
            {
                opening.PreviousOpeningOffset = args.PreviousOpeningOffset;
                opening.PreviousOpeningOffsetIsLocked = true;
            }

            opening.NextOpening = args.NextOpening;

            // Set whether or not to include opening part (door/window/rad curtain+tracks) in 
            opening.IncludeOpeningInPartsList = args.IncludeOpeningInPartsList;
        }

        private void SetOpeningProperties_SetEndAnchorLinks(Opening resultOpening, WallEnd end, OpeningArgs args)
        {
            var links = resultOpening.GetEndAnchorLinks(end);

            var linksArgs = args.GetAnchorLinks(end);
            for (int i = 0; i < linksArgs.Count; i++)
            {
                var linkArgs = linksArgs[i];
                linkArgs.SourceAnchor = resultOpening;

                var link = linkArgs.ToAnchorLink(resultOpening.Environment, resultOpening.Domain);
                links[i] = link;
            }
        }

        #endregion // Command Implementation

    }
}
