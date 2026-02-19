using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Tools;
using Resolv.CMF;
using Resolv.CMF.Commanding;


namespace ForeSite.Designer.BuildingValidation.Solutions
{
    //TODO: THis is just a place holder and doesn't do anything right now. Implement this when the UNDO/REDO queue is fixed
    //Maybe we can expand this to roll back a certain number of steps?
    
    /// <summary>
    /// A solutionthat undoes the last change, thus, roll back in command queue.
    /// </summary>
    public sealed class UndoSolution : Solution
    {
        #region Constructors

        public UndoSolution(ValidationMessage message, string label, string description) 
            : base(message, label, description)
        {
            //TODO
        }

        public UndoSolution(BuildingDesignEnvironment environemnt, string label, string description)
            : base(environemnt, label, description)
        {
            //TODO
        }

        #endregion // Constructors

        protected override bool PerformSolution()
        {
            //TODO
            return true;
        }

    }
}
