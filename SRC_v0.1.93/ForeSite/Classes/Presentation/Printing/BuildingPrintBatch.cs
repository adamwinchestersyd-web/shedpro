using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer.BuildingModel;
using ForeSite.Presentation.Printing.BuildingDrawings;
using ForeSite.Presentation.Printing.Quotation;
using ForeSite.Presentation.Printing.RoofDiagrams;
using ForeSite.Presentation.Printing.WallDiagrams.WallFramingDiagrams;
using ForeSite.Presentation.Printing.WallDiagrams.WallSheetingDiagrams;
using Resolv.Extensions.System.IO;

namespace ForeSite.Presentation.Printing
{
    public class BuildingPrintBatch : PrintBatch
    {
        public static readonly string RegistryKey = "HKEY_CURRENT_USER\\Software\\YLSM\\ForeSite\\Print\\BuildingPrint\\Default";
        
        private Building _building;


        #region Constructors

        public BuildingPrintBatch(Building building) 
            : base(RegistryKey, callInitialize:false)
        {
            this.Building = building;
            this.Initialize();
        }

        #endregion // Constructors


        public Building Building
        {
            get { return _building; }
            private set
            {
                if (_building == value)
                    throw new ArgumentNullException("BuildingPrintBatch.Building cannot be null");
                
                _building = value;
            }
        }


        #region Print Sections

        public BuildingDrawingsPrintSection BuildingDrawingsPrintSection { get; private set; }

        public WallSheetingDiagramsPrintSection WallSheetingDiagramsPrintSection { get; private set; }

        public WallFramingDiagramsPrintSection WallFramingDiagramsPrintSection { get; private set; }

        public RoofDiagramsPrintSection RoofDiagramsPrintSection { get; private set; }

        public QuotationPrintSection QuotationPrintSection { get; private set; }

        #endregion // Print Sections



        #region Overrides of ViewModelBase

        public override string[] ViewModelPropertyNames
        {
            get { return null; }
        }

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            propertyIsValid = true;
            return true;
        }

        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            return true;
        }

        #endregion



        #region Overrides of PrintBatch

        protected override void DoInitializeSections(ObservableCollection<PrintSection> sections)
        {
            this.BuildingDrawingsPrintSection = new BuildingDrawingsPrintSection(this, this.Building);
            this.WallSheetingDiagramsPrintSection = new WallSheetingDiagramsPrintSection(this, this.Building);
            this.WallFramingDiagramsPrintSection = new WallFramingDiagramsPrintSection(this, this.Building);
            this.RoofDiagramsPrintSection = new RoofDiagramsPrintSection(this, this.Building);
            this.QuotationPrintSection = new QuotationPrintSection(this, this.Building);

            sections.Add(this.BuildingDrawingsPrintSection);
            sections.Add(this.WallSheetingDiagramsPrintSection);
            sections.Add(this.WallFramingDiagramsPrintSection);
            sections.Add(this.RoofDiagramsPrintSection);
            sections.Add(this.QuotationPrintSection);
        }


        /// <summary>
        /// Returns the appropriate title for the print job
        /// </summary>
        /// <returns></returns>
        protected override string DoGetPrintBatchTitle()
        {
            var environment = this.Building.BuildingDesignEnvironment;
            int designCount = this.Building.ParentProject.GetResourceCount(environment.Classes[BuildingDesignResource.EntityType.CMF_ClassId]);

            string result = (designCount > 1) 
                ? String.Concat(this.Building.ParentProject.Title, " (", this.Building.BuildingTitle , ")")
                : this.Building.ParentProject.Title;

            return result.ToValidFilename(null, fancyReplacements: false);
        }

        /// <summary>
        /// Returns a 
        /// </summary>
        /// <returns></returns>
        protected override Control DoGetSettingsControl(bool newInstance)
        {
            return new ForesitePrintDialog(this);
        }

        protected override string DoGetSettingsDialogKey()
        {
            return "ForesiteBuildingPrintDialog";
        }

        #endregion
    }
}
