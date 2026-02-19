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

namespace ForeSite.Presentation.Printing.WallDiagrams
{
    public abstract class WallDiagramsPrintSection : PrintSection
    {

        #region Constructors

        protected WallDiagramsPrintSection(PrintBatch parentBatch, Building model) 
            : base(parentBatch, model)
        {
        }

        #endregion // Constructors


        #region PrintSection Implementation

        public override string DefaultTitle
        {
            get { return "Wall Layouts"; }
        }

        /// <summary>
        /// CLR Type from which layout templates for this section will be taken
        /// </summary>
        public override Type LayoutType
        {
            get { return typeof(WallDiagramsPrintLayout); }
        }

        /// <summary>
        /// Minimum number of layouts that must be detected for the section to 
        /// be available to print. This would generally be zero, or one.
        /// </summary>
        public override int MinimumLayouts
        {
            get { return 1; }
        }

        /// <summary>
        /// Full path to base registry key for print section options
        /// </summary>
        protected override string OptionsBaseRegistrySubKeyName
        {
            get { return "WallSheetingDiagrams"; }
        }

        protected override FixedDocument DoGetOutputDocument(object template)
        {
            // STEP 1: Create Output Document Context and initiate processing
                WallDiagramsDocumentContext documentContext = this.NewDocumentContext(this.Building, new FixedDocument(), initializeDocumentContext: true, fillDocument: true);

            // RETURN: FixedDocument
                return documentContext.Document;
        }

        public abstract WallDiagramsDocumentContext NewDocumentContext(Building model, FixedDocument document, bool initializeDocumentContext, bool fillDocument);
        //var documentContext = new WallSheetingDiagramsDocumentContext(this.Building, new FixedDocument(), this, initializeDocumentContext:true, fillDocument:true );

        #endregion // PrintSection Implementation


        #region Options
        #endregion // Options


        protected override void OnModelSet(object model)
        {
            // STEP 1: Perform base actions
                base.OnModelSet(model);

            // STEP 2: Validate Model
                var building = this.Building;
        }

        public Building Building
        {
            get
            {
                return Resolv.Extensions.System.Converters.CastTo<Building>(
                    this.Model,
                    exceptionTemplate: "Invalid Model/Building in BuildingDrawingsPrintSection. Expecting a {0} type, but got a {1}.",
                    ensureNonNull: true
                );
            }
        }
    }
}
