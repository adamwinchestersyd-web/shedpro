using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using Resolv.CMF;
using Resolv.CMF.Entities;

namespace ForeSite.CMF.Entities.Inventory
{
    public interface IPartDefinition : IEntity, ITitledObject
    {
        /// <summary>
        /// Gets or sets the unique part identifier
        /// </summary>
        string PartNumber { get; set; }

        /// <summary>
        /// Gets or sets a brief descriptive title for the part
        /// </summary>
        string PartTitle { get; set; }

        /// <summary>
        /// Gets the price model used for the part (e.g. by length unit, by count etc)
        /// </summary>
        PricingModel PricingModel { get; }

        /// <summary>
        /// Returns TRUE if the quantity forms a paremeter to a usage of this part (i.e. 
        /// materials that must be cut to a specific length, such as steel). Materials 
        /// supplied by count (e.g. screws) do not need to be grouped by quantity.
        /// </summary>
        bool IsGroupedByQuantity { get; }
    }
}
