using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

using System.Windows.Media;

namespace ForeSite.UI
{
    /// <summary>
    /// Provides information about a single panel
    /// </summary>
    public sealed class PanelMetaData
    {
        private string _id;
        //private bool _isCurrent;
        //private bool _isVisible;

        public PanelMetaData(string id, string label, string description)
        {
            _id = id;
            Label = label;
            Description = description;
        }

        public PanelMetaData(string id, string label, string description, ImageSource icon) 
            : this(id, label, description)
        {
            Icon = icon;
        }

        public string Id
        {
            get { return _id; }
        }

        public string Label
        {
            get;
            set;
        }

        public string Description
        {
            get;
            set;
        }

        public ImageSource Icon
        {
            get;
            set;
        }

        public string[] LinkedPanelIds
        {
            get;
            set;
        }
    }


    public class PanelMetaDataCollection : ObservableCollection<PanelMetaData>
    {
        public PanelMetaDataCollection()
            : base()
        {
        }

        public PanelMetaDataCollection(IEnumerable<PanelMetaData> collection)
            : base(collection)
        {
        }


        public bool TryGetItemById(string id, out PanelMetaData result)
        {
            id = id.ToLower();

            foreach (PanelMetaData item in this)
            {
                if (item.Id.ToLower() == id)
                {
                    result = item;
                    return true;
                }
            }

            // RETURN: Not found
            result = null;
            return false;
        }

        public PanelMetaData GetItemById(string id)
        {
            PanelMetaData result;
            if (TryGetItemById(id, out result))
                return result;

            throw new ArgumentException("Panel not found in collection", "id");
        }

        public PanelMetaData[] GetItemLinkedPanelsInfo(PanelMetaData panelInfo)
        {
            if (panelInfo == null)
                throw new ArgumentException("panelInfo cannot be null");


            if ((panelInfo.LinkedPanelIds == null) || (panelInfo.LinkedPanelIds.Length == 0))
                return null;

            int idx = 0;
            PanelMetaData[] result = new PanelMetaData[panelInfo.LinkedPanelIds.Length];
            foreach (string id in panelInfo.LinkedPanelIds)
            {
                result[idx] = GetItemById(id);
                idx++;
            }

            return result;
        }


        public PanelMetaData Add(string id, string label, string description)
        {
            PanelMetaData item = new PanelMetaData(id, label, description, null);
            Add(item);

            return item;
        }

        public PanelMetaData Add(string id, string label, string description, ImageSource icon)
        {
            PanelMetaData item = new PanelMetaData(id, label, description, icon);
            Add(item);

            return item;
        }



    }

}
