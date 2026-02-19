using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ForeSite.Designer.Drawing
{
    public class CurrentLayerChangedArgs
    {
        public CurrentLayerChangedArgs(DrawingLayer previousCurrentLayer)
        {
            PreviousCurrentLayer = previousCurrentLayer;
        }

        public DrawingLayer PreviousCurrentLayer
        {
            get;
            set;
        }
    }

    public delegate void CurrentLayerChangedHandler(DrawingLayerCollection sender, CurrentLayerChangedArgs args);

    public class DrawingLayerCollection : Dictionary<string, DrawingLayer>
    {
        public event CurrentLayerChangedHandler CurrentLayerChanged;
        private DrawingLayer _currentLayer;

        #region Constructors

        public DrawingLayerCollection()
            : base()
        {
        }

        #endregion

        public DrawingLayer CurrentLayer
        {
            get { return _currentLayer; }
            set 
            {
                if (_currentLayer != value)
                {
                    DrawingLayer previousCurrentLayer = _currentLayer;
                    _currentLayer = value;

                    OnCurrentLayerChanged(new CurrentLayerChangedArgs(previousCurrentLayer));
                }
            
            }
        }

        public string CurrentLayerName
        {
            get { return (_currentLayer != null) ? _currentLayer.Name : ""; }
            set
            {
                // STEP 1: Attempt to get a reference to the specified Layer
                DrawingLayer layer = this[value];

                // STEP 2: Set current layer
                CurrentLayer = layer;                
            }
        }


        protected void OnCurrentLayerChanged(CurrentLayerChangedArgs args) 
        {
            if (CurrentLayerChanged != null)
                CurrentLayerChanged(this, args);
        }

    }
}
