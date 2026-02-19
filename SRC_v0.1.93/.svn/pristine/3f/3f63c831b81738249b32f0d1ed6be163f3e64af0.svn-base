using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using Resolv.CMF;
using Resolv.CMF.Entities;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public interface ISupplierPartsCatalogEntry : IEntity, ITitledObject
    {
        SupplierPartsCatalog SupplierCatalog { get; set; }

        Part Part { get; set; }

        SupplierPart this[int index] { get; }

        int SupplierPartsCount { get; }
    }
}
