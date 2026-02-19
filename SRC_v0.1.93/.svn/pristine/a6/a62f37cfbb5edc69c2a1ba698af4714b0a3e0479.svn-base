using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.Tools;
using Resolv.CMF.Entities;
using Resolv.CMF.MVVM.Validation;
using Resolv.CMF.Schema;
using Resolv.WPF.MVVM.Validation;

namespace ForeSite.Presentation.Controls.AssistantOptions
{
    public class OpeningFixedAddOptionsViewModel : OpeningAddOptionsViewModel
    {
        #region Constructors

        public OpeningFixedAddOptionsViewModel(AddOpeningTool tool, Class openingDefinitionClass, string openingDefinitionLabel = "Opening", string openingFinishLabel = "Frame Finish") 
            : base(tool)
        {
            this.OpeningDefinitionClass = openingDefinitionClass;
            this.OpeningDefinitionLabel = openingDefinitionLabel;
            this.OpeningFinishLabel = openingFinishLabel;
        }

        #endregion // Constructors

        public string OpeningFinishLabel { get; protected set; }

        public virtual string IncludePartLabel 
        { 
            get { return String.Format("Include {0} in Parts List", this.OpeningDefinitionLabel); }
        }

        public string OpeningDefinitionLabel { get; protected set; }

        public Class OpeningDefinitionClass { get; set; }


        public IList<SupplierPart> OpeningDefinitions
        {
            get
            {
                IList<SupplierPart> items = null;
                if (this.OpeningDefinitionClass != null)
                {
                    items = DomainPartsCatalog.GetSupplierPartsAs<SupplierPart>(this.OpeningDefinitionClass, this.Building.ProjectDomain);
                }

                return items;
            }
        }

        #region ViewModel Implementation


        protected override bool DoTryValidatePropertyValue(string propertyName, out bool propertyIsValid)
        {
            // Override default validation behaviour for fixed sized openings
            switch (propertyName)
            {
                case "OpeningDefinition":
                    propertyIsValid = EntityValidation.Validate(this.ValidationErrors, propertyName, this.OpeningDefinition, emptyIsAllowed: false);
                    return true;

                case "OpeningFinish":
                    propertyIsValid = EntityValidation.Validate(this.ValidationErrors, propertyName, this.OpeningDefinition, emptyIsAllowed: true);
                    return true;

                default:
                    return base.DoTryValidatePropertyValue(propertyName, out propertyIsValid);

            }
        }

        #endregion

    }
}
