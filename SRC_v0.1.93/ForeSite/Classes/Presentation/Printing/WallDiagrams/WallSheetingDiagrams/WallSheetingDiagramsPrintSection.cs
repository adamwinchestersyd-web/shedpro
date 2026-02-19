using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Resources;
using ForeSite.CMF.AccessControl;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Drawing;

namespace ForeSite.Presentation.Printing.WallDiagrams.WallSheetingDiagrams
{
    public sealed class WallSheetingDiagramsPrintSection : WallDiagramsPrintSection
    {

        #region Constructors

        public WallSheetingDiagramsPrintSection(PrintBatch parentBatch, Building model) 
            : base(parentBatch, model)
        {
        }

        #endregion // Constructors


        #region PrintSection Implementation

        public override string DefaultTitle
        {
            get { return "Wall Sheeting Layouts"; }
        }

        /// <summary>
        /// Full path to base registry key for print section options
        /// </summary>
        protected override string OptionsBaseRegistrySubKeyName
        {
            get { return "WallSheetingDiagrams"; }
        }


        public override WallDiagramsDocumentContext NewDocumentContext(Building model, FixedDocument document, bool initializeDocumentContext, bool fillDocument)
        {
            return new WallSheetingDiagramsDocumentContext(model, document, this, initializeDocumentContext, fillDocument);
        }

        #endregion // PrintSection Implementation


        #region Options
        #endregion // Options
    }
}
