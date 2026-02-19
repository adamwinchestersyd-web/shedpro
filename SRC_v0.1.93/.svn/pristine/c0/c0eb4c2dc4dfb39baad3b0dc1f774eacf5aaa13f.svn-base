using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace ForeSite.Designer.Tools
{
    public class Toolbox : KeyedCollection<string, Tool>
    {
        private const string C_GLOBAL_LAYER_NAME = "GLOBAL";

        private Dictionary<string, string> _defaultToolNamesByLayer;
        private Dictionary<string, List<Tool>> _layerTools;

        public Toolbox()
            : base()
        {
            _resetDataCache();
            _defaultToolNamesByLayer = new Dictionary<string, string>();
        }


        public void SetDefaultToolName(string toolName, string layerName = C_GLOBAL_LAYER_NAME)
        {
            _defaultToolNamesByLayer[layerName] = toolName;
        }

        public string GetDefaultToolName(string layerName)
        {
            string toolName;

            // STEP 1: Get the name of the default tool - first trying the layer default, then 
            //         falling back to the global default
                if (_defaultToolNamesByLayer.TryGetValue(layerName, out toolName))
                    return toolName;

            // STEP 2: Get the name of the global default
                if (_defaultToolNamesByLayer.TryGetValue(C_GLOBAL_LAYER_NAME, out toolName))
                    return toolName;

            // RETURN: failure
                return "";
        }

        public Tool GetDefaultTool(string layerName)
        {
            // STEP 1: Find the default tool name for the specified layer
                string toolName = GetDefaultToolName(layerName);
                if (String.IsNullOrEmpty(toolName))
                    return null;

            // STEP 2: Check that the named tool exists
                if (!this.Contains(toolName))
                    return null;

            // RETURN: The default tool for the specified layer
                return this[toolName];
        }


        private void _resetDataCache()
        {
            // STEP 1: Initialise layer tools cache if it is either uninitialised, or 
            //         contains existing (stale?) data
            if ((_layerTools == null) || (_layerTools.Count > 0))
                _layerTools = new Dictionary<string, List<Tool>>();
        }

        public List<Tool> GetLayerTools(string layerName)
        {
            List<Tool> result;

            // STEP 1: Attempt to get cached list
                if (_layerTools.TryGetValue(layerName, out result))
                    return result;

            // STEP 2: Build list of tools for the layer
                result = new List<Tool>();
                foreach (Tool tool in this.Items)
                {
                    if (tool.IsActiveInLayer(layerName))
                    {
                        result.Add(tool);
                    }
                }

            // STEP 3: Append list to cache
                _layerTools.Add(layerName, result);

            return result;
        }

        protected override void InsertItem(int index, Tool item)
        {
            base.InsertItem(index, item);
            _resetDataCache();
        }

        protected override void SetItem(int index, Tool item)
        {
            base.SetItem(index, item);
            _resetDataCache();
        }

        protected override void RemoveItem(int index)
        {
            base.RemoveItem(index);
            _resetDataCache();
        }

        protected override string GetKeyForItem(Tool item)
        {
            return item.Name;
        }

    }
}
