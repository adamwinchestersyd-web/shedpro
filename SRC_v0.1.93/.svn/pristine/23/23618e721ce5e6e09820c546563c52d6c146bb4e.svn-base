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
using Resolv.Extensions.System;
using Resolv.Extensions.System.UI;

namespace ForeSite.Presentation.Printing.WallDiagrams.WallFramingDiagrams
{
    public sealed class WallFramingDiagramsPrintSection : WallDiagramsPrintSection
    {
        private const string C_PROPNAME_GeometryType = "GeometryType";
        public static readonly string GeometryTypePropertyName = C_PROPNAME_GeometryType;

        private GeometryType _geometryType;
        private bool _geometryTypeOptionsAreUserEditable;

        #region Constructors

        public WallFramingDiagramsPrintSection(PrintBatch parentBatch, Building model) 
            : base(parentBatch, model)
        {
            // Default option
            this.GeometryType = GeometryType.AsSupplied;
        }

        #endregion // Constructors


        #region PrintSection Implementation

        public override string DefaultTitle
        {
            get { return "Wall Framing Layouts"; }
        }

        /// <summary>
        /// Full path to base registry key for print section options
        /// </summary>
        protected override string OptionsBaseRegistrySubKeyName
        {
            get { return "WallFramingDiagrams"; }
        }


        public override WallDiagramsDocumentContext NewDocumentContext(Building model, FixedDocument document, bool initializeDocumentContext, bool fillDocument)
        {
            var result = new WallFramingDiagramsDocumentContext(model, document, this, initializeDocumentContext, false);
            result.GeometryType = this.GeometryType;
            result.FillContent();

            return result;
        }

        #endregion // PrintSection Implementation


        #region Options

        
        public GeometryType GeometryType
        {
            get { return _geometryType; }
            set { AssignPropertyValue(GeometryTypePropertyName, value, ref _geometryType); }
        }


        public OptionWrapper<GeometryType>[] GeometryTypesAvailable
        {
            get
            {
                return new OptionWrapper<GeometryType>[]
                {
                    new OptionWrapper<GeometryType>(Designer.GeometryType.AsConstructed, "As Constructed"), 
                    new OptionWrapper<GeometryType>(Designer.GeometryType.AsSupplied, "As Supplied"), 
                };
            }
        }

        /// <summary>
        /// Gets the visibility of Geometry Type related options
        /// </summary>
        public Visibility GeometryTypeOptionsVisibility
        {
            get { return this.GeometryTypeOptionsAreUserEditable ? Visibility.Visible : Visibility.Collapsed; }
        }

        /// <summary>
        /// Gets or sets whether the Geometry Type option(s) should 
        /// be visible to the user
        /// </summary>
        public bool GeometryTypeOptionsAreUserEditable
        {
            get { return _geometryTypeOptionsAreUserEditable; }
            set
            {
                if (_geometryTypeOptionsAreUserEditable == value)
                    return;

                _geometryTypeOptionsAreUserEditable = value;

                this.OnPropertyChanged("GeometryTypeOptionsAreUserEditable");
                this.OnPropertyChanged("GeometryTypeOptionsAreUserVisibility");
            }
        }

        


        #endregion // Options


        protected override void DoSaveSettings(Microsoft.Win32.RegistryKey key)
        {
            // STEP 1: Save base settings
                base.DoSaveSettings(key);

            // STEP 2: Save implementation-specific settings
                // PROPERTY: GeometryType
                if (this.GeometryTypeOptionsAreUserEditable)
                {
                    key.SetValue(GeometryTypePropertyName, (int)this.GeometryType);    
                }
        }

        protected override void DoLoadSettings(Microsoft.Win32.RegistryKey key)
        {
            // STEP 1: Load base settings
                base.DoLoadSettings(key);

            // STEP 2: Load implementation-specific settings
                // PROPERTY: GeometryType
                if (this.GeometryTypeOptionsAreUserEditable)
                {
                    this.GeometryType = (GeometryType)(key.GetValue(GeometryTypePropertyName, GeometryType.AsSupplied));        
                }
                
        }




        #region ViewModel Implementation

        protected override void OnModelSet(object model)
        {
            // STEP 1: Perform base initialisation
                base.OnModelSet(model);

            // STEP 2: Refresh available options
                this.RefreshLayoutsAvailable();

            // STEP 3: Set Permissions Based Options
                var modelNative = model as Building;
                var environment = modelNative != null ? modelNative.Environment : null;

                // Refresh permission-based options
                this.GeometryTypeOptionsAreUserEditable =
                    (modelNative != null && environment != null)
                    && environment.CurrentUser.HasPermission(modelNative.Domain, Permissions.UiOverrideDrawingGeometryType);
        }

        protected override bool DoTryCommitPropertyValue(string propertyName)
        {
            switch (propertyName)
            {
                case C_PROPNAME_GeometryType:
                    return true;

                default:
                    return base.DoTryCommitPropertyValue(propertyName);

            }
        }

        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            switch (propertyName)
            {
                case C_PROPNAME_GeometryType:
                    propertyIsValid = true;
                    return true;

                default:
                    return base.DoTryValidatePropertyValue(propertyName, out propertyIsValid);

            }
        }

        public override string[] ViewModelPropertyNames
        {
            get
            {
                var result = ArrayExtensions.Combine(
                    base.ViewModelPropertyNames,
                    new string[] {C_PROPNAME_GeometryType}
                );

                return result;
            }
        }

        #endregion // ViewModel Implementation
    }
}
