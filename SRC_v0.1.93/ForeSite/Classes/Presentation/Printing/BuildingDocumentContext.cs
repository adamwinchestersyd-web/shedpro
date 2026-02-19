using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Documents;
using ForeSite.CMF.Entities.Projects;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Presentation.Printing.BuildingDrawings;

namespace ForeSite.Presentation.Printing
{
    public abstract class BuildingDocumentContext<TPrintSection, TPrintLayout> : DocumentContext<Building>
        where TPrintSection : PrintSection
        where TPrintLayout : PrintLayout
    {

        private const string DefaultViewInfoPropertyName = "DefaultViewInfo";


        #region Field Declarations

        private DrawingInfo _defaultViewInfo;

        private double[] _niceScales;
        
        #endregion // Field Declarations



        #region Constructors

        protected BuildingDocumentContext(Building model, FixedDocument document, TPrintSection printSection, TPrintLayout printLayout, bool initializeDocumentContext, bool fillDocument) 
        : base(model, document, printSection, printLayout, initializeDocumentContext, fillDocument)
        {

        }

        #endregion // Constructors




        #region Public Layout Properties

        public double[] NiceScales
        {
            get { return this._niceScales ?? (this._niceScales = this.DoGetNiceScales()); }
        }

        public TPrintLayout PrintLayoutNative
        {
            get { return this.GetPrintLayoutNative(this.PrintLayout); }
        }


        public virtual double DefaultDimensionFontSize
        {
            get
            {
                const double DIMENSION_FONTSIZE_MIN = 8.5;
                const double DIMENSION_FONTSIZE_MAX = 12.0;

                var shortSide = Math.Min(this.PrintableWidth, this.PrintableHeight);
                if (shortSide <= 0.0)
                    return (DIMENSION_FONTSIZE_MIN + DIMENSION_FONTSIZE_MAX) / 2.0;

                // A4 short side = 796.8 Device independent units (8.3" x 96dpi)
                // A3 short side = 1123.2 DIU (11.7 x 96 dpi)
                // A2 short side = 1593.6           1527.401 Printable       Margins = 66

                // 132.75  (127.28 printable factor)

                var result = Math.Max(DIMENSION_FONTSIZE_MIN, Math.Ceiling(shortSide / 127.28));
                result = Math.Min(DIMENSION_FONTSIZE_MAX, result);

                return result;
            }
        }

        public virtual double DefaultAnnotationFontSize
        {
            get
            {
                const double ANNOTATION_FONTSIZE_MIN = 7.5;
                const double ANNOTATION_FONTSIZE_MAX = 11.0;

                var shortSide = Math.Min(this.PrintableWidth, this.PrintableHeight);
                if (shortSide <= 0.0)
                    return (ANNOTATION_FONTSIZE_MIN + ANNOTATION_FONTSIZE_MAX) / 2.0;

                var result = Math.Max(ANNOTATION_FONTSIZE_MIN, Math.Ceiling(shortSide / 127.28) - 1.0);
                result = Math.Min(ANNOTATION_FONTSIZE_MAX, result);

                return result;
            }
        }

        #endregion // Public Layout Properties



        #region ForeSite Building Model Properties

        public DrawingInfo DefaultViewInfo
        {
            get { return this._defaultViewInfo; }
            set
            {
                if (this._defaultViewInfo == value)
                    return;

                this._defaultViewInfo = value;

                OnPropertyChanged(DefaultViewInfoPropertyName);
            }
        }

        public BuildingInfo BuildingInfo
        {
            get
            {
                if (_buildingInfo == null)
                {
                    this._buildingInfo = new BuildingInfo(this.BoundBuilding.BuildingDesign);
                }

                return this._buildingInfo;
            }
        }
        private const string BuildingInfoPropertyName = "BuildingInfo";
        private BuildingInfo _buildingInfo;


        public BuildingDesignEnvironment BoundEnvironment
        {
            get
            {
                var building = this.ModelNative;
                return (building != null) ? building.BuildingDesignEnvironment : null;
            }
        }

        public Building BoundBuilding
        {
            get { return this.ModelNative; }
        }

        public BuildingDesignResource BoundBuildingDesign
        {
            get
            {
                var building = this.ModelNative;
                return (building != null) ? building.BuildingDesign : null;
            }
        }

        public Project BoundProject
        {
            get
            {
                var buildingDesign = this.BoundBuildingDesign;
                return (buildingDesign != null) ? buildingDesign.Parent : null;
            }
        }


        public virtual PageInfo GetDefaultPageInfo()
        {
            // STEP 1: Initialise default page info
                PageInfo result = new PageInfo()
                {
                    SectionTitle = this.DoGetDefaultPageInfoSectionTitle(),
                    PageTitle = this.DoGetDefaultPageInfoPageTitle(1),
                    SectionPageNumber = 1,
                    SectionPageCount = this.PrintLayoutNative.TemplatePageCount,
                
                };

            // STEP 2: Apply contract information if applicable
                CMF.Entities.Quotations.Quotation quotation = (this.BoundBuildingDesign != null)
                    ? this.BoundBuildingDesign.PublishedQuotation
                    : null;

                if (quotation != null)
                {
                    result.PublishedDate = quotation.Date;
                    result.ValidityDate = quotation.ExpiryDate;
                    result.ContractNumber = quotation.ContractNumber;
                }
                else
                {
                    result.PrintDateIsVisible = true;
                    result.PublishedDate = null;
                    result.ValidityDate = null;
                }

            // RETURN: Page Info, initialised and ready for customisation
            return result;
        }

        protected abstract string DoGetDefaultPageInfoSectionTitle();

        protected abstract string DoGetDefaultPageInfoPageTitle(int pageNumber);

        #endregion // ForeSite Building Model Properties



        #region DocumentContext Implementation

        protected override void OnPrintLayoutSetting(PrintLayout currentPrintLayout, PrintLayout proposedPrintLayout)
        {
            // STEP 1: Validate proposed print layout 
                var printLayout = GetPrintLayoutNative(proposedPrintLayout);    // Exception will be raised if print layout is wrong type

            // STEP 2: Call on base functionality
                base.OnPrintLayoutSetting(currentPrintLayout, proposedPrintLayout);
        }

        protected override void OnInitialize(PrintSection printSection)
        {
            // STEP 1: Perform core initialisation
                base.OnInitialize(printSection);

            // STEP 2: Call implementation-specific initialisation
                this.OnInitialize(GetPrintSectionNative(printSection));
        }

        protected abstract void OnInitialize(TPrintSection printSection);

        protected override void OnModelSet(Building model)
        {
            // STEP 1: Perform core actions
                base.OnModelSet(model);

            // STEP 2: Initialise default view info
                this.DefaultViewInfo = new DrawingInfo(model);

            // STEP 3: Alert bindings that BuildingInfo has changed
                this.OnPropertyChanged(BuildingInfoPropertyName);
        }

        #endregion // DocumentContext Implementation



        #region Protected Methods


        protected TPrintLayout GetPrintLayoutNative(PrintLayout printLayout)
        {
            return Resolv.Extensions.System.Converters.CastTo<TPrintLayout>(
                source: printLayout,
                exceptionTemplate: String.Format("Invalid PrintLayout passed to {0}.Initialize(...). PrintLayout must be of type {{0}}. Received a {{1}}", this.GetType().Name),
                ensureNonNull: this.IsPrintLayoutRequired
            );
        }

        protected TPrintSection GetPrintSectionNative(PrintSection printSection)
        {
            return Resolv.Extensions.System.Converters.CastTo<TPrintSection>(
                source: printSection,
                exceptionTemplate: String.Format("Invalid PrintSection passed to {0}.Initialize(...). PrintSection must be of type {{0}}. Received a {{1}}", this.GetType().Name),
                ensureNonNull: this.IsPrintSectionRequired
            );
        }

        protected virtual double[] DoGetNiceScales()
        {
            return new double[]
                    {
                        1.0, 1.0/2, 1.0/4, 1.0/5, 1.0/8, 1.0/10, 
                        1.0/20, 1.0/25, 1.0/40, 1.0/50, 1.0/80, 1.0/100, 
                        1.0/200, 1.0/250, 1.0/300, 1.0/400, 1.0/500, 1.0/600, 1.0/700, 1.0/800, 1.0/900, 1.0/1000
                    };
        }

        /// <summary>
        /// Method that can be overridden to perform scale adjustments
        /// </summary>
        /// <param name="scales"></param>
        protected virtual void DoScaleAdjustment(Dictionary<string, double> scales, IList<string[]> canvasScaleGroups)
        {
            // STEP 1: Check State
                if ((canvasScaleGroups == null) || (canvasScaleGroups.Count == 0))
                    return;

            // STEP 2: Equalise scales if instructed
                foreach (string[] names in canvasScaleGroups)
                {
                    double scaleMin = double.MaxValue;

                    // Get smallest value across all canvases in set
                    foreach (string name in names)
                    {
                        scaleMin = Math.Min(scales[name], scaleMin);
                    }

                    // Apply smallest value to all
                    foreach (string name in names)
                    {
                        scales[name] = scaleMin;
                    }
                }
        }


        protected double DoSnapToScale(double scale)
        {
            double resultScale = scale;
            var niceScales = this.NiceScales;

            //snap to these scales: 1:1, 1:2, 1:5, 1:10, 1:20, 1:25, 1:50, 1:100, 1:200, 1:250, 1:500, 1:1000
            //any smaller might be meaningless upon printing so just clip
            for (int i = 0; i < niceScales.Length; i++)
            {
                if (scale > niceScales[i])
                {
                    resultScale = niceScales[i];
                    break;
                }
            }

            // Don't allow smaller scales than the smallest defined scale (i.e. last array element)
            if (scale < niceScales[niceScales.Length - 1])
            {
                resultScale = niceScales[niceScales.Length - 1];
            }

            return resultScale;
        }

        #endregion // Protected Methods
    }
}
