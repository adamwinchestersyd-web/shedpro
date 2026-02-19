using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using Resolv.CMF;
using Resolv.CMF.Entities;

namespace ForeSite.CMF.Entities.Inventory
{
    public interface IPart : IPartDefinition
    {
        SupplierPartsCatalog SupplierCatalog { get; }


        /// <summary>
        /// Options for the part, such as whether it must be ordered in multiples of a 
        /// fixed size, or whether a custom length/area/volume can be ordered, and 
        /// whether the minimum quantity is per-order, or per-item.
        /// </summary>
        UnitOptions? UnitOptions { get; set; }


        /// <summary>
        /// Specifies either: The smallest length/area/volume that can be produced 
        /// for a single item -or- the smallest length/area/volume/quantity that can 
        /// be ordered from the supplier in a single order. The UnitOptions property 
        /// controls what this property represents.
        /// </summary>
        double? MinimumQuantity { get; set; }



        /// <summary>
        /// Gets or sets the price per N units (as determined by UnitQuantity)
        /// </summary>
        double? UnitPrice { get; set; }

        /// <summary>
        /// Specifies the number of units that the UnitPrice refers to. E.g. if a length 
        /// based item is sold per metre then the PriceQuantity should be 1000 (mm).
        /// </summary>
        double? UnitPriceQuantity { get; set; }


        /// <summary>
        /// Specifies the smallest number of units that can be purchased. E.g. for 
        /// screws that are sold in boxes of 100, then this increment would be 100 
        /// (and the UnitPriceQuantity would also be 100). For length based items 
        /// sold in fixed lengths then this increment would reflect the fixed 
        /// length (as it is not possible to supply part of an item). E.g. 
        /// downpipes available in 2.4m lengths would use a 2400 increment.
        /// </summary>
        double? UnitIncrement { get; set; }
    }
}
