using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Windows;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF;
using Resolv.CMF.Entities;

namespace ForeSite.Presentation.Printing
{
    public sealed class BuildingOpeningsInfo
    {


        public BuildingOpeningsInfo(Dictionary<string, OpeningInfoGroup> items)
        {
            const int IDX_SUPPLIEDOPENINGS = 0;
            const int IDX_CUSTOMERSUPPLIEDOPENINGS = 1;


            // STEP 1: Create Collection containing all openings grouped by unique 
            //         properties - regardless of supplier
                this.AllOpenings = new OpeningInfoGroupCollection(items);

            // STEP 2: Create collections containing openings grouped by unique 
            //         properties, split into two collections (supplied with 
            //         kit -vs- customer supplied)
                this.CustomerSuppliedOpenings = new OpeningInfoGroupCollection();
                this.SuppliedOpenings = new OpeningInfoGroupCollection();

                foreach (OpeningInfoGroup openingInfoGroup in items.Values)
                {
                    // Prepare up to two OpeningInfoGroups: one for supplied 
                    // parts, one for customer-supplied parts
                    OpeningInfoGroup[] itemsGrouped = new OpeningInfoGroup[2];

                    // Sort all openings into separate groups
                    foreach (OpeningInfo openingInfo in openingInfoGroup.Items)
                    {
                        int idx = openingInfo.Opening.IsCustomerSuppliedOpeningPart ? IDX_CUSTOMERSUPPLIEDOPENINGS : IDX_SUPPLIEDOPENINGS;

                        if (itemsGrouped[idx] == null)
                            itemsGrouped[idx] = new OpeningInfoGroup(openingInfo);
                        else
                        {
                            itemsGrouped[idx].Items.Add(openingInfo);
                        }
                    }

                    // Append non-null groups to customer supplied and supplied collections
                    if (itemsGrouped[IDX_CUSTOMERSUPPLIEDOPENINGS] != null)
                    {
                        this.CustomerSuppliedOpenings.Add(itemsGrouped[IDX_CUSTOMERSUPPLIEDOPENINGS]);
                    }

                    if (itemsGrouped[IDX_SUPPLIEDOPENINGS] != null)
                    {
                        this.SuppliedOpenings.Add(itemsGrouped[IDX_SUPPLIEDOPENINGS]);
                    }
                }
        }


        public OpeningInfoGroupCollection AllOpenings { get; private set; }

        public OpeningInfoGroupCollection CustomerSuppliedOpenings { get; private set; }
        public OpeningInfoGroupCollection SuppliedOpenings { get; private set; }


        public Visibility SuppliedOpeningsVisibility
        {
            get { return this.SuppliedOpenings.Count > 0 ? Visibility.Visible : Visibility.Collapsed; }
        }

        public Visibility CustomerSuppliedOpeningsVisibility
        {
            get { return this.CustomerSuppliedOpenings.Count > 0 ? Visibility.Visible : Visibility.Collapsed; }
        }

    }


    public sealed class OpeningInfoGroupCollection : Collection<OpeningInfoGroup>
    {
        public OpeningInfoGroupCollection()
        {
        }

        public OpeningInfoGroupCollection(Dictionary<string, OpeningInfoGroup> items)
        {
            foreach (var item in items.Values)
            {
                this.Add(item);
            }
        }
    }


    public class OpeningInfoGroup
    {
        public OpeningInfoGroup(OpeningInfo firstItem)
        {
            if (firstItem == null)
                throw new ArgumentNullException("firstItem");

            this.Key = firstItem.Key;

            this.Items = new OpeningInfoCollection();
            this.Items.Add(firstItem);
        }


        public string Key { get; private set; }

        public int ItemCount
        {
            get { return this.Items.Count; }
        }

        public string ItemLabel
        {
            get { return this.Items[0].DefinitionLabel; }
        }

        public string ItemDetailsLabel
        {
            get { return this.Items[0].DetailsLabel; }
        }

        public OpeningInfoCollection Items { get; private set; }
    }


    public sealed class OpeningInfoCollection : Collection<OpeningInfo>
    {
    }


    public class OpeningInfo
    {
        #region Static Helper Methods

        public static OpeningInfoGroupCollection NewOpeningInfoGroupCollection(Building building)
        {
            Dictionary<string, OpeningInfoGroup> items = GetOpeningInfoGroups(building);
            return new OpeningInfoGroupCollection(items);
        }


        public static OpeningInfoGroupCollection NewOpeningInfoGroupCollection(Building building, out Dictionary<string, OpeningInfoGroup> items)
        {
            items = GetOpeningInfoGroups(building);
            return new OpeningInfoGroupCollection(items);
        }


        public static Dictionary<string, OpeningInfoGroup> GetOpeningInfoGroups(Building building)
        {
            Dictionary<string, OpeningInfoGroup> result = new Dictionary<string, OpeningInfoGroup>();

            foreach (Opening opening in building.GetOpenings())
            {
                if (opening is ClearOpening)
                {
                    continue;
                }

                OpeningInfo openingInfo = null;

                RAD rad = opening as RAD;
                if (rad != null)
                {
                    openingInfo = new RadInfo(rad);
                }

                if (openingInfo == null)
                {
                    openingInfo = new OpeningInfo(opening);
                }

                OpeningInfoGroup group;
                if (result.TryGetValue(openingInfo.Key, out group))
                {
                    group.Items.Add(openingInfo);
                }
                else
                {
                    group = new OpeningInfoGroup(openingInfo);
                    result.Add(group.Key, group);
                }
            }

            return result;
        }

        #endregion // Static Helper Methods


        private Opening _opening;

        public OpeningInfo(Opening opening)
        {
            this.Opening = opening;
        }


        public Opening Opening
        {
            get { return _opening; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "OpeningInfo.Opening must not be null");

                _opening = value;
            }
        }

        public virtual string Key
        {
            get
            {
                return String.Format("D.{0}:W{1}xH{2}:F.{3}", this.DefinitionName, this.Opening.Width, this.Opening.Height, this.FinishCode);
            }
        }


        public string DefinitionName
        {
            get
            {
                return this.Opening.Definition != null 
                    ? this.Opening.Definition.Name 
                    : "NULL";
            }
        }


        public virtual string DefinitionLabel
        {
            get
            {
                return Entity.GetProperty(this.Opening.Definition, Part.EntityType.PROPNAME_PartTitle, "", "(Unspecified Opening)");
            }
        }

        public virtual string DetailsLabel
        {
            get
            {
                return String.Concat(
                    "Finish: ", this.FinishLabel
                );
            }
        }

        public string HeightLabel
        {
            get { return String.Format("{0:n0}mm", this.Opening.Height); }
        }

        public string WidthLabel
        {
            get { return String.Format("{0:n0}mm", this.Opening.Width); }
        }

        public string FinishCode
        {
            get { return NamedCMFObject.GetNameOrIdentity(this.Opening.OpeningFinishEffective); }
        }

        public string FinishLabel
        {
            get { return NamedCMFObject.GetTitleOrName(this.Opening.OpeningFinishEffective, "(Finish Not Specified)"); }
        }
    }

    public class RadInfo : OpeningInfo
    {
        public RadInfo(RAD rad)
            : base(rad)
        {
        }

        public RAD Rad
        {
            get { return (RAD)this.Opening; }
        }


        public override string Key
        {
            get
            {
                return String.Format("{0}:Drv.{1}", base.Key, NamedCMFObject.GetNameOrIdentity(this.Rad.DriveSupplierPart));
            }
        }


        public override string DetailsLabel
        {
            get
            {
                string result = String.Concat(
                    this.WidthLabel, "(w) x ", this.HeightLabel, "(h)",
                    "\r\n",
                    "Finish: ", this.FinishLabel
                );

                if (this.Rad.DrivePart != null && this.Rad.DrivePart.Id != RadDrivePart.NoDriveId)
                {
                    result = String.Concat(result, "\r\n", "Drive: ", Entity.GetProperty(this.Rad.DriveSupplierPart, Part.EntityType.PROPNAME_PartTitle, "(ERR)", "(Not Specified)"));
                }

                return result;
            }
        }

    }
}
