using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.Extensions.System;

namespace Resolv.CMF.UI.WPF.Diagnostic
{
    public abstract class NamedCMFObjectTreeViewItemModel : CMFTreeViewItemModel
    {
        private NamedCMFObject _source;
        private string _label;

        protected NamedCMFObjectTreeViewItemModel(TreeViewItemModel parent, NamedCMFObject source)
            : base(parent, (source != null) ? source.Environment : null)
        {
            this.Source = source;
        }


        public NamedCMFObject Source
        {
            get { return _source; }
            set
            {
                // Abort if nothing to do
                if (this._source == value)
                    return;

                // STEP 1: Update reference
                    var oldSource = this._source;
                    this._source = value;

                // STEP 2: Update Environment (do this after quietly updating source so that source and environment will be in sync)
                    this.Environment = (value != null) ? value.Environment : null;

                // STEP 3: Perform custom actions
                    this.OnSourceChanged(oldSource, this._source);
            }
        }

        protected virtual void OnSourceWrite(CMFObject sender, CMFObjectWriteArgs cmfObjectWriteArgs)
        {
            // Default implementation: do nothing
        }

        protected virtual void OnSourceChanged(NamedCMFObject previousSource, NamedCMFObject currentSource)
        {
            // STEP 1: Unsubscribe to events from previous source
                if (previousSource != null)
                {
                    previousSource.Environment.RemoveCMFObjectWriteHandler(previousSource, this.OnSourceWrite);
                }

            // STEP 2: RAISE property changed event
                OnPropertyChanged("Source");

            // STEP 3: Initialise child collection class
                this.InitChildren(this.DoGetHasChildren(), !this.IsExpanded);

            // STEP 4: Regenerate Label
                RefreshLabel();

            // STEP 5: Subscribe to events from new source
                if (currentSource != null)
                {
                    currentSource.Environment.AddCMFObjectWriteHandler(currentSource, this.OnSourceWrite);
                }
        }


        protected virtual void RefreshLabel()
        {
            this.Label = NamedCMFObject.GetTitleAndIdentity(this._source);
        }


        protected abstract bool DoGetHasChildren();


        public string Label
        {
            get { return _label; }
            set
            {
                if (_label == value)
                    return;

                var syncHeader = this.Header == null || this.Header.Equals(_label);

                _label = value;

                OnPropertyChanged("Label");

                if (syncHeader)
                {
                    this.Header = value;
                }
            }
        }

    }


    public abstract class NamedCMFObjectTreeViewItemModel<T> : NamedCMFObjectTreeViewItemModel 
        where T:NamedCMFObject
    {
        protected NamedCMFObjectTreeViewItemModel(TreeViewItemModel parent, T source)
            : base(parent, source)
        {
        }


        public T SourceNative
        {
            get { return Converters.CastTo<T>(this.Source, ensureNonNull: false); }
            set { this.Source = value; }
        }

    }
}
