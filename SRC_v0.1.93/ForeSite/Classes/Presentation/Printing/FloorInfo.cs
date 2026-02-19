using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.Designer.BuildingModel;
using Resolv.CMF;
using Resolv.CMF.Entities;

namespace ForeSite.Presentation.Printing
{
    public sealed class FloorInfoGroupCollection : Collection<FloorInfoGroup>
    {
        public FloorInfoGroupCollection()
        {
        }

        public FloorInfoGroupCollection(Dictionary<string, FloorInfoGroup> items)
        {
            foreach (var item in items.Values)
            {
                this.Add(item);
            }
        }
    }


    public class FloorInfoGroup
    {
        public FloorInfoGroup(FloorInfo firstItem)
        {
            if (firstItem == null)
                throw new ArgumentNullException("firstItem");

            this.Key = firstItem.Key;

            this.Items = new FloorInfoCollection();
            this.Items.Add(firstItem);
        }


        public string Key { get; private set; }


        public string ItemAreaSquareMetersLabel
        {
            get { return String.Format("{0:n1}m2", this.ItemAreaSquareMeters); }
        }

        public double ItemAreaSquareMeters
        {
            get
            {
                double result = 0.0;
                foreach (var item in this.Items)
                {
                    result += item.Floor.AreaSquareMeters;
                }

                return result;
            }
        }

        public string ItemLabel
        {
            get { return this.Items[0].DefinitionLabel; }
        }

        public FloorInfoCollection Items { get; private set; }
    }


    public sealed class FloorInfoCollection : Collection<FloorInfo>
    {
    }


    public class FloorInfo
    {

        #region Static Helper Methods

        public static FloorInfoGroupCollection NewFloorInfoGroupCollection(Building building)
        {
            Dictionary<string, FloorInfoGroup> items = GetFloorInfoGroups(building);
            return new FloorInfoGroupCollection(items);
        }


        public static FloorInfoGroupCollection NewFloorInfoGroupCollection(Building building, out Dictionary<string, FloorInfoGroup> items)
        {
            items = GetFloorInfoGroups(building);
            return new FloorInfoGroupCollection(items);
        }

        public static Dictionary<string, FloorInfoGroup> GetFloorInfoGroups(Building building)
        {
            Dictionary<string, FloorInfoGroup> result = new Dictionary<string, FloorInfoGroup>();

            foreach (FloorSection floor in building.FloorSections.GetValuesAs<FloorSection>())
            {
                FloorInfo info = new FloorInfo(floor);

                FloorInfoGroup group;
                if (result.TryGetValue(info.Key, out group))
                {
                    group.Items.Add(info);
                }
                else
                {
                    group = new FloorInfoGroup(info);
                    result.Add(group.Key, group);
                }
            }

            return result;
        }

        #endregion // Static Helper Methods



        private FloorSection _floor;

        public FloorInfo(FloorSection floor)
        {
            this.Floor = floor;
        }


        public FloorSection Floor
        {
            get { return _floor; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "FloorInfo.Floor must not be null");

                _floor = value;
            }
        }

        public virtual string Key
        {
            get
            {
                return String.Format("D.{0}", NamedCMFObject.GetNameOrIdentity(this.Floor.Definition));
            }
        }


        public virtual string DefinitionLabel
        {
            get
            {
                return Entity.GetProperty(this.Floor.Definition, Part.EntityType.PROPNAME_PartTitle, "", "(Unspecified Floor)");
            }
        }

        public string WidthLabel
        {
            get { return String.Format("{0:n0}mm", this.Floor.Width); }
        }

        public string LengthLabel
        {
            get { return String.Format("{0:n0}mm", this.Floor.Length); }
        }
    }
}
