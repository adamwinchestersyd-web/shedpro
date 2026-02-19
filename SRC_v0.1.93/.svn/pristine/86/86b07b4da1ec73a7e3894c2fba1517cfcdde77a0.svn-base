using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Text;

using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

using Resolv.CMF.Commanding;

using ForeSite.Designer;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Tools;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.UI;


namespace ForeSite.Presentation.Controls.Designer
{
    /// <summary>
    /// Interaction logic for ComponentDetails.xaml
    /// </summary>
    public partial class ComponentDetails : UserControl //, Resolv.CMF.Commanding.ICommandSource
    {
        private EntitySelection _itemsCollection;


        public ComponentDetails()
        {
            InitializeComponent();
        }



        public EntitySelection ItemsCollection
        {
            get { return _itemsCollection; }
            set
            {
                if (_itemsCollection == value)
                    return;

                if (_itemsCollection != null)
                    _itemsCollection.CollectionChanged -= new NotifyCollectionChangedEventHandler(_itemsCollection_CollectionChanged);

                _itemsCollection = value;
                ctlPropertySheetPanel.EntityEditorTarget = value;

                if (_itemsCollection != null)
                    _itemsCollection.CollectionChanged += new NotifyCollectionChangedEventHandler(_itemsCollection_CollectionChanged);

                RefreshDisplay();
            }
        }

        void _itemsCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            RefreshDisplay();
        }

        public void RefreshDisplay()
        {
            if (_itemsCollection == null)
            {
                txtComponentName.Text = "Nothing Selected";
                txtComponentDetails.Text = "Use the pointer tool to make a selection";
            }
            else if (_itemsCollection.Count == 0)
            {
                txtComponentName.Text = "Nothing Selected";
                txtComponentDetails.Text = "Select components by clicking the drawing";
            }
            else
            {
                string name, details;

                BuildSelectionDescription(_itemsCollection, out name, out details);

                txtComponentName.Text = name;
                txtComponentDetails.Text = details;
            }
        }


        public static void BuildSelectionDescription(EntitySelection itemsCollection, out string selectionLabel, out string selectionDescription) 
        {
            if (itemsCollection.Count == 1)
            {
                selectionLabel = itemsCollection[0].GetType().Name + ": " + itemsCollection[0].GetTitleOrName();
                selectionDescription = "";
            }
            else
            {
                selectionLabel = itemsCollection.Count.ToString() + " Items Selected";

                Dictionary<string, int> types = new Dictionary<string, int>(itemsCollection.Count);
                foreach (Component cpo in itemsCollection)
                {
                    string type = cpo.GetType().Name;
                    if (!types.ContainsKey(type))
                        types.Add(type, 1);
                    else
                        types[type] += 1;
                }
                string[] typeNames = new string[types.Count];
                int i = 0;
                foreach (KeyValuePair<string, int> type in types)
                {
                    typeNames[i] = type.Key + " x " + type.Value.ToString();
                    i++;
                }

                selectionDescription = String.Join(", ", typeNames);
            }
        }

        /*
        #region ICommandSource Members

        public CommandQueue CommandQueue
        {
            get
            {
                return ctlPropertySheetPanel.CommandQueue;
            }
            set
            {
                ctlPropertySheetPanel.CommandQueue = value;
            }
        }

        #endregion
         * */
    }
}
