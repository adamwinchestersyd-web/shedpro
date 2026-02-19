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

namespace ForeSite.Presentation.Printing.BuildingDrawings
{
    public sealed class BuildingDrawingsPrintSection : PrintSection
    {
        private const string C_PROPNAME_ShowNotForSubmissionWatermark = "ShowNotForSubmissionWatermark";
        private const string C_PROPNAME_ShowColorElevations = "ShowColorElevations";
        private const string C_PROPNAME_DrawingOutputScaleMode = "DrawingOutputScaleMode";



        private bool _showNotForSubmissionWatermark;
        private bool _showColorElevations;
        private bool _showNotForSubmissionWatermarkIsUserEditable;


        #region Constructors

        public BuildingDrawingsPrintSection(PrintBatch parentBatch, Building model) 
            : base(parentBatch, model)
        {
            
        }

        #endregion // Constructors


        #region PrintSection Implementation

        public override string DefaultTitle
        {
            get { return "Building Drawings"; }
        }

        /// <summary>
        /// CLR Type from which layout templates for this section will be taken
        /// </summary>
        public override Type LayoutType
        {
            get { return typeof(BuildingDrawingsPrintLayout); }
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
            get { return "BuildingDrawings"; }
        }

        protected override FixedDocument DoGetOutputDocument(object template)
        {
            // STEP 1: Ensure references to layout, template and building/project
                // 1a) Layout and Template
                        var layout = Resolv.Extensions.System.Converters.CastTo<BuildingDrawingsPrintLayout>(
                        this.Layout, 
                        exceptionTemplate: "Empty or invalid layout selected in BuildingDrawingsPrintSection. Expecting a {0} type, but got a {1}.", 
                        ensureNonNull:true
                    );

                // 1b) Get new instance of template to use as the basis for the new output document
                    var outputDocument = Resolv.Extensions.System.Converters.CastTo<FixedDocument>(
                        template,
                        exceptionTemplate: String.Concat(
                            "Invalid template specified in layout \"", 
                            layout.Label, 
                            "\" selected in BuildingDrawingsPrintSection. Expecting a {0} type, but got a {1}."
                        ),
                        ensureNonNull: true
                    );

                // 1b) Create Output Document Context and Process (Initialise) Document
                    var documentContext = new BuildingDrawingsDocumentContext(
                        model:this.Building, 
                        printSection:this, 
                        document:outputDocument, 
                        fillDocument:true
                    );

            // RETURN: Initialised document
            return outputDocument;
        }

        protected override void DoSaveSettings(Microsoft.Win32.RegistryKey key)
        {
            // STEP 1: Call base functionality
                base.DoSaveSettings(key);

            // STEP 2: Load class-specific settings
                // PROPERTY: ShowNotForSubmissionWatermark
                key.SetValue(C_PROPNAME_ShowNotForSubmissionWatermark, this.ShowNotForSubmissionWatermark);

                // PROPERTY: ShowColorElevations
                key.SetValue(C_PROPNAME_ShowColorElevations, this.ShowColorElevations);

                // PROPERTY: DrawingOutputScaleMode
                key.SetValue(C_PROPNAME_DrawingOutputScaleMode, (int)this.ScaleMode);
        }

        protected override void DoLoadSettings(Microsoft.Win32.RegistryKey key)
        {
            // STEP 1: Call base functionality
                base.DoLoadSettings(key);

            // STEP 2: Save class-specific settings
                // PROPERTY: ShowNotForSubmissionWatermark
                this.ShowNotForSubmissionWatermark = Resolv.Extensions.System.Converters.ToBool(key.GetValue(C_PROPNAME_ShowNotForSubmissionWatermark, true));

                // PROPERTY: ShowColorElevations
                this.ShowColorElevations = Resolv.Extensions.System.Converters.ToBool(key.GetValue(C_PROPNAME_ShowColorElevations, true));

                // PROPERTY: DrawingOutputScaleMode
                this.ScaleMode = (DrawingOutputScaleMode)Resolv.Extensions.System.Converters.ToInt32(key.GetValue(C_PROPNAME_DrawingOutputScaleMode, DrawingOutputScaleMode.UseFriendlyScale));
        }

        #endregion // PrintSection Implementation


        #region Options


        /// <summary>
        /// FALSE if the Show Not for Submission Watermark option is not user editable and is forced on
        /// </summary>
        public bool ShowNotForSubmissionWatermarkIsUserEditable
        {
            get { return _showNotForSubmissionWatermarkIsUserEditable; }
            set
            {
                bool changed = (_showNotForSubmissionWatermarkIsUserEditable != value);

                _showNotForSubmissionWatermarkIsUserEditable = value;

                if (!_showNotForSubmissionWatermarkIsUserEditable)
                {
                    this.ShowNotForSubmissionWatermark = true;
                }

                if (changed)
                {
                    OnPropertyChanged("ShowNotForSubmissionWatermarkIsUserEditable");
                }

                // Force ShowNotForSubmissionWatermark property to refresh
                this.ShowNotForSubmissionWatermark = this.ShowNotForSubmissionWatermark;
            }
        }

        public bool ShowNotForSubmissionWatermark
        {
            get { return _showNotForSubmissionWatermark; }
            set
            {
                // STEP 1: Force watermark on when user has no permission to change setting
                    bool valueFiltered = !(this.ShowNotForSubmissionWatermarkIsUserEditable) || value;

                // STEP 2: ABORT if no change
                    if (this._showNotForSubmissionWatermark == valueFiltered)
                        return;

                // STEP 3: Store value
                    this._showNotForSubmissionWatermark = valueFiltered;

                // STEP 4: Update watermark text accordingly
                        this.PlanWatermarkText = (this._showNotForSubmissionWatermark) 
                        ? "Not for Council Submission" 
                        : this.PlanWatermarkTextCustom; // Defaults to empty

                // STEP 5: RAISE property changed event
                    this.OnPropertyChanged("ShowNotForSubmissionWatermark");
            }
        }


        public string PlanWatermarkText { get; set; }

        public string PlanWatermarkTextCustom { get; set; }



        public bool ShowColorElevations
        {
            get { return _showColorElevations; }
            set
            {
                if (_showColorElevations == value)
                    return;

                _showColorElevations = value;

                this.OnPropertyChanged("ShowColorElevations");
            }
        }


        public bool ScaleModeIsFriendlyScale
        {
            get { return this.ScaleMode == DrawingOutputScaleMode.UseFriendlyScale; }
            set
            {
                this.ScaleMode = (value) ? DrawingOutputScaleMode.UseFriendlyScale : DrawingOutputScaleMode.UseLargestScale;
            }
        }

        public bool ScaleModeIsLargestScale
        {
            get { return this.ScaleMode == DrawingOutputScaleMode.UseLargestScale; }
            set
            {
                this.ScaleMode = (value) ? DrawingOutputScaleMode.UseLargestScale : DrawingOutputScaleMode.UseFriendlyScale;
            }
        }


        private DrawingOutputScaleMode _scaleMode;
        public DrawingOutputScaleMode ScaleMode
        {
            get { return _scaleMode; }
            set
            {
                if (_scaleMode == value)
                    return;

                _scaleMode = value;

                OnPropertyChanged("ScaleMode");
                OnPropertyChanged("ScaleModeIsLargestScale");
                OnPropertyChanged("ScaleModeIsFriendlyScale");
            }
        }

        #endregion // Options


        protected override void OnModelSet(object model)
        {
            // STEP 1: Perform base actions
                base.OnModelSet(model);

            // STEP 2: Validate Model
                var building = this.Building;

            // STEP 3: Apply user-based security
                // 3a) Initialise working variables and result(s)
                    var environment = building.BuildingDesignEnvironment;
                    bool watermarkOverrideAllowed = false;

                // 3b) Get building domain
                    if (environment != null && environment.Building != null && environment.Building.Domain != null)
                    {
                        watermarkOverrideAllowed = (environment.CurrentUser.HasPermission(environment.Building.Domain, Permissions.UiOverrideNotForSubmissionWatermark));
                    }

                // 3c) Apply options
                this.ShowNotForSubmissionWatermarkIsUserEditable = watermarkOverrideAllowed;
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
