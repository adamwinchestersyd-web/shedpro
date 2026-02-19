using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ForeSite.Designer.Drawing
{
    public class DrawingLayer
    {
        public static readonly string AllLayersName = "ALL";

        public static readonly string BuildingLayerName = "building";
        public static readonly string FloorLayerName = "floor";
        public static readonly string WallsLayerName = "walls";
        public static readonly string OpeningsLayerName = "openings";
        public static readonly string MezzanineLayerName = "mezzanine";

        public static readonly string WallsInactiveLayerName = "wallsinactive";

        public static readonly string OptionsLayerName = "options";
        public static readonly string PartsListLayerName = "partslist";
        public static readonly string QuotationLayerName = "quotation";


        private string _name;
        private string _label;
        private string _description;
        private int _index;

        private bool _isCurrent;
        private bool _isUserSelectable;

        public string Name
        {
            get { return _name; }
            set 
            { 
                // TODO: Properly implement this
                _name = value;
            }
        }

        public string Label
        {
            get { return _label; }
            set
            {
                // TODO: Properly implement this
                _label = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                // TODO: Properly implement this
                _description = value;
            }
        }

        /// <summary>
        /// Numeric index of the layer
        /// </summary>
        public int Index
        {
            get { return _index; }
            set { throw new NotImplementedException(); }
        }

        public bool IsCurrent
        {
            get { return _isCurrent; }
            set { throw new NotImplementedException(); }
        }

        public bool IsUserSelectable
        {
            get { return _isUserSelectable; }
            set { throw new NotImplementedException(); }
        }


        public bool SupportsDeleteCommand { get; set; }


        public bool RebuildBuildingViewModelOnEnter { get; set; }
        public bool RebuildBuildingViewModelOnExit { get; set; }
    }
}
