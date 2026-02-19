using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace Resolv.CMF
{
    public class CMFObjectReadArgs : EventArgs
    {
        private ObjectTreeDepth _depth = ObjectTreeDepth.Root;
        private string[] _loadSelection;
        private ObjectDetailLevel _loadDetail;


        #region Constructors

        public CMFObjectReadArgs()
        {
        }

        public CMFObjectReadArgs(ObjectDetailLevel loadDetail)
        {
            this.LoadDetail = loadDetail;
        }

        // ReSharper disable ParameterTypeCanBeEnumerable.Local
        public CMFObjectReadArgs(ObjectDetailLevel loadDetail, string[] loadSelection)
            : this(loadDetail)
        {
            this.SetLoadSelection(loadSelection);
        }
        // ReSharper restore ParameterTypeCanBeEnumerable.Local

        public CMFObjectReadArgs(ObjectDetailLevel loadDetail, IEnumerable<string> loadSelection)
            : this(loadDetail)
        {
            // Ensure that the list of properties is not somehow linked to an 
            // external object (such as a list), by copying its items to a new array.
            this.SetLoadSelection(loadSelection);
        }

        #endregion // Constructors


        #region Public Properties


        /// <summary>
        /// Gets or sets a value that indicates whether the properties of this 
        /// args object are locked. Shared instances (such as the static "enum" 
        /// instances) should set this to prevent code from inadvertently changing 
        /// the default args
        /// </summary>
        public bool IsLocked { get; set; }


        /// <summary>
        /// Specifies the level of detail to load. This may be modified by PerformRead implementations 
        /// to reflect the level of detail actually loaded
        /// </summary>
        public ObjectDetailLevel LoadDetail
        {
            get { return _loadDetail; }
            protected set
            {
                if (_loadDetail == value)
                    return;

                if (this.IsLocked)
                    throw new ReadOnlyException();

                _loadDetail = value;
            }
        }



        /// <summary>
        /// If specifying a custom load detail then the properties to load may be mapped here. This is 
        /// used for refreshing selected properties / elements only.
        /// </summary>
        public string[] LoadSelection
        {
            get { return _loadSelection; }
            protected set
            {
                if (_loadSelection == value)
                    return;

                if (this.IsLocked)
                    throw new ReadOnlyException();

                _loadSelection = value;
            }
        }


        /// <summary>
        /// Specifies the depth that the read operation will recurse. 
        /// NOTE: This is not presently used.
        /// </summary>
        public ObjectTreeDepth Depth
        {
            // TODO: Consider retiring this property, in favour of using the LoadDetail argument's various root/rootchildren/allchildren to control recursion
            get { return _depth; }
            set
            {
                if (_depth == value)
                    return;

                if (this.IsLocked)
                    throw new ReadOnlyException();

                _depth = value;
            }
        }


        public void SetLoadSelection(IEnumerable<string> value)
        {
            this.LoadSelection = (value != null) ? value.ToArray() : null;
        }

        public void SetLoadSelection(string[] value)
        {
            this.LoadSelection = value;
        }

        #endregion // Public Properties



        #region Pre-populated "enum" objects

        public static readonly CMFObjectReadArgs All = new CMFObjectReadArgs(ObjectDetailLevel.ALL) { IsLocked = true };
        public static readonly CMFObjectReadArgs Summary = new CMFObjectReadArgs(ObjectDetailLevel.Summary) { IsLocked = true };
        //public static readonly CMFObjectReadArgs AllShallowProperties = new CMFObjectReadArgs(ObjectDetailLevel.AllShallowProperties) { IsLocked = true };

        #endregion


        public override bool Equals(object obj)
        {
            return this.Equals(obj as CMFObjectReadArgs);
        }

        public virtual bool Equals(CMFObjectReadArgs args)
        {
            if (args == null)
                return false;

            if (args.Depth != this.Depth)
                return false;

            if (args.LoadDetail != this.LoadDetail)
                return false;

            if (args.LoadSelection != this.LoadSelection)
                return false;

            return true;
        }
    }
}
