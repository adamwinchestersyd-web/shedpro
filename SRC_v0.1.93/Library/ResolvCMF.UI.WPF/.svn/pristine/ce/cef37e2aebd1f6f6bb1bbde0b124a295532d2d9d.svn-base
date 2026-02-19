using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

namespace Resolv.CMF.UI.WPF.Diagnostic
{
    public class EntityTreeView : TreeView
    {
        private Entity _dataSource;

        #region Constructors

        static EntityTreeView()
        {
            // Ensure we use styles targeted at this control by default
            // See: http://stackoverflow.com/questions/1729161/wpf-custom-derived-control-style
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(EntityTreeView),
                new FrameworkPropertyMetadata(typeof(EntityTreeView))
            );
        }

        #endregion


        public Entity DataSource
        {
            get { return _dataSource; }
            set
            {
                if (_dataSource == value)
                    return;

                _dataSource = value;
                var item = new EntityTreeViewModel.EntityTreeViewItemModel(null, _dataSource) { IsExpanded = true };
                item.Header = item.Label;

                this.DataSourceModel = new TreeViewItemModel[] { item };
            }
        }

        protected TreeViewItemModel[] DataSourceModel
        {
            get
            {
                return this.ItemsSource as TreeViewItemModel[];
            }
            set
            {
                var previousValue = this.DataSourceModel;

                this.ItemsSource = value;

                // Tear down previous model
                if (previousValue != null)
                {
                    foreach (var item in previousValue)
                    {
                        item.Dispose();
                    }
                }
            }
        }
    }


    #region Supporting Model Types

    namespace EntityTreeViewModel
    {

        public class EntityTreeViewItemModel : TreeViewItemModel
        {
            private Entity _source;
            private string _label;

            internal EntityTreeViewItemModel(TreeViewItemModel parent, Entity source)
                : base(parent, true, true)
            {
                this.Source = source;
            }


            public Entity Source
            {
                get { return _source; }
                set
                {
                    // Abort if nothing to do
                    if (this._source == value)
                        return;

                    // STEP 1: Unsubsribe from events of previous source
                    //if (this._source != null)
                    //    this._source.PropertyChanged -= new Entities.PropertyChangedEventHandler(_source_PropertyChanged);

                    // STEP 2: Update reference
                    this._source = value;
                    OnPropertyChanged("Source");

                    // STEP 3: Subscribe to events of new source
                    //if (this._source != null)
                    //    this._source.PropertyChanged += new Entities.PropertyChangedEventHandler(_source_PropertyChanged);

                    // STEP 4: Regenerate Label
                    this.Label = (this._source != null) ? this._source.ToString() : "(Null Entity Reference)";
                }
            }



            public string Label
            {
                get { return _label; }
                set
                {
                    if (_label == value)
                        return;

                    _label = value;

                    OnPropertyChanged("Label");
                }
            }



            protected override void DoFillChildren()
            {
                base.DoFillChildren();

                if (this._source != null)
                {
                    foreach (Property prop in _source.Class.Properties)
                    {
                        var propItem = _source.GetPropertyValue(prop, true, false);
                        this.Children.Add(new PropertyTreeViewItemModel(this, propItem));
                    }
                }
                else
                {
                    this.Children.Clear();
                }

            }



            protected override void DoDispose(bool disposing)
            {
                // STEP 1: Delegate to base implementation
                    base.DoDispose(disposing);

                // STEP 2: Clear references
                    this._source = null;

            }




        }

        internal class PropertyTreeViewItemModel : TreeViewItemModel
        {
            private PropertyValue _source;
            private Entity _sourceEntity;
            private string _label;

            internal PropertyTreeViewItemModel(TreeViewItemModel parent, PropertyValue source)
                : base(parent)
            {
                // STEP 1: Store a reference to the source data + Generate a suitable label/header
                this.Source = source;

                // STEP 2: Copy Label to Header
                this.Header = this.Label;
            }

            public PropertyValue Source
            {
                get { return this._source; }
                set
                {
                    if (this._source == value)
                        return;

                    this.SetSource(value, true, true, true);
                }
            }


            private void SetSource(PropertyValue source, bool raiseEvents, bool initChildren, bool refreshLabel)
            {
                // STEP 1: Update stored Source
                    this._source = source;
                    if (raiseEvents)
                    {
                        OnPropertyChanged("Source");
                        OnPropertyChanged("SourcePropertyName");
                        OnPropertyChanged("SourcePropertyValue");                    
                    }

                // STEP 2: Update source entity (will do nothing if new value matches existing one)
                    this.SetSourceEntity(
                        (this._source != null) 
                            ? this._source.Entity 
                            : null,
                        raiseEvents
                    );

                // STEP 3: [Re]generate Label
                    if (refreshLabel)
                    {
                        this.RefreshLabel();    
                    }

                // STEP 4: Reset Children collection
                    if (initChildren)
                    {
                        bool hasChildren = false;
                        if (this.Source is CollectionPropertyValue)
                            hasChildren = true;
                        else if (this.Source is SimplePropertyValue)
                            hasChildren = (this._source != null && this._source.Property.ValueType.Semantics.HasFlag(PropertyValueTypeSemantics.EntityReference));

                        this.InitChildren(hasChildren, true);                    
                    }

                // STEP 5: Refresh children if they are on display
                    if (initChildren && this.IsExpanded && this.ChildrenToLoad)
                        this.FillChildren();
            }


            public Entity SourceEntity
            {
                get { return this._sourceEntity; }
                set
                {
                    // Abort if nothing to do
                    if (this._sourceEntity == value)
                        return;

                    SetSourceEntity(value, true);
                }
            }


            private void SetSourceEntity(Entity entity, bool raiseEvents)
            {
                // STEP 1: Unsubsribe from events of previous source
                    if (this._sourceEntity != null)
                        this._sourceEntity.EntityPropertyChanged -= new Entities.EntityPropertyChangedEventHandler(_sourceEntity_PropertyChanged);

                // STEP 2: Update reference
                    this._sourceEntity = entity;
                    OnPropertyChanged("SourceEntity");

                // STEP 3: Subscribe to events of new source
                    if (this._sourceEntity != null)
                        this._sourceEntity.EntityPropertyChanged += new Entities.EntityPropertyChangedEventHandler(_sourceEntity_PropertyChanged);
            }


            void _sourceEntity_PropertyChanged(Entity sender, EntityPropertyChangedArgs e)
            {
                if (e.Property == null)
                    return;

                if (e.Entity != this.SourceEntity)
                    return;

                this.RefreshSource();
            }


            public void RefreshSource()
            {
                if (this.Source == null)
                    return;

                // STEP 1: Determine bound entity
                var entity = this.Source.Entity;
                if (entity == null)
                    return;

                // STEP 2: Get fresh property value
                this.Source = entity.GetPropertyValue(this.Source.Property, true, true);
            }

            public void RefreshLabel()
            {
                this.Label = String.Concat(
                    this.SourcePropertyName,
                    ": ",
                    this.SourcePropertyValue
                    );
            }


            public string SourcePropertyName
            {
                get { return ((this.Source != null) && (this.Source.Property != null)) ? this.Source.Property.Name : ""; }
            }

            public string SourcePropertyValue
            {
                get
                {
                    if (this.Source == null)
                        return "";

                    // OPTION 1: Collection Properties
                    if (this.Source is CollectionPropertyValue)
                        return String.Format("{0} ({1} items)", this.Source.Property.Type.Label, ((CollectionPropertyValue)this.Source).Count);

                    // OPTION 2: Simple Properties
                    var sourceSimplePropertyValue = this.Source as SimplePropertyValue;
                    if (sourceSimplePropertyValue != null)
                        return (sourceSimplePropertyValue.Value != null) ? sourceSimplePropertyValue.Value.ToString() : "(Null)";

                    // OPTION 3: Unrecognised Properties
                    return String.Concat(
                        this.Source.ToString(),
                        this.Source.Property.ValueType.Semantics.HasFlag(PropertyValueTypeSemantics.EntityReference) ?
                            " [Cannot show referenced object(s) detail: Unrecognised property type]" :
                            ""
                    );
                }
            }


            protected override void DoFillChildren()
            {
                base.DoFillChildren();

                if (this._source is CollectionPropertyValue)
                {
                    this.FillChildren_Collection();
                    return;
                }

                if ((this._source.Property.ValueType.Semantics & PropertyValueTypeSemantics.EntityReference) == PropertyValueTypeSemantics.EntityReference)
                {
                    this.FillChildren_EntityReference();
                    return;
                }

            }

            private void FillChildren_EntityReference()
            {
                if (!(this._source is SimplePropertyValue))
                    return;

                var entity = ((SimplePropertyValue)this._source).Value as Entity;
                if (entity == null)
                    return;

                // Create child nodes for each property value of the referenced entity directly beneath this property node (saves a pointless single entity node)
                foreach (Property prop in entity.Class.Properties)
                {
                    var propItem = entity.GetPropertyValue(prop, true, false);
                    this.Children.Add(new PropertyTreeViewItemModel(this, propItem));
                }
            }

            private void FillChildren_Collection()
            {
                CollectionPropertyValue value = this._source as CollectionPropertyValue;
                if (value == null)
                    return;

                foreach (KeyValuePair<object, object> item in value)
                {
                    this.Children.Add(new CollectionPropertyItemTreeViewItemModel(this, value, item.Key));
                }
            }



            public string Label
            {
                get { return _label; }
                set
                {
                    if (_label == value)
                        return;

                    _label = value;

                    OnPropertyChanged("Label");
                }
            }


            protected override void DoDispose(bool disposing)
            {
                // STEP 1: Delegate to base implementation
                    base.DoDispose(disposing);

                // STEP 2: Clear references
                    this.SetSource(null, false, false, false);
            }
        }


        public class CollectionPropertyItemTreeViewItemModel : TreeViewItemModel
        {
            private CollectionPropertyValue _source;
            private object _sourceKey;
            private object _sourceValue;

            private string _label;

            public CollectionPropertyItemTreeViewItemModel(TreeViewItemModel parent, CollectionPropertyValue source, object sourceKey)
                : base(parent)
            {
                // STEP 1: Store a reference to the source data
                    this.Source = source;
                    this.SourceKey = sourceKey;

                // STEP 2: Store a reference to the source data item value
                    this.SourceValue = source.GetValue(sourceKey);

                // STEP 3: Generate a suitable label
                    this.Label = String.Format("[{0}] {1}", this.SourceKey, this.SourceValue);

                // STEP 3: Copy Label to Header
                    this.Header = this.Label;
            }

            protected string Label
            {
                get { return _label; }
                set
                {
                    if (_label == value)
                        return;

                    _label = value;

                    OnPropertyChanged("Label");
                }
            }

            public CollectionPropertyValue Source
            {
                get { return this._source; }
                set
                {
                    if (this._source == value)
                        return;

                    this.SetSource(value, true, true);
                }
            }

            protected void SetSource(CollectionPropertyValue source, bool raiseEvents, bool initChildren)
            {

                this._source = source;

                if (raiseEvents)
                {
                    OnPropertyChanged("Source");    
                }
                
                if (initChildren)
                {
                    bool hasChildren = ((this._source.Property.ValueType.Semantics & PropertyValueTypeSemantics.EntityReference) == PropertyValueTypeSemantics.EntityReference);
                    this.InitChildren(hasChildren, true);                    
                }
            }


            public string SourceValueLabel
            {
                get { return (this.SourceValue != null) ? this.SourceValue.ToString() : "(Null)"; }
            }

            public object SourceValue
            {
                get { return this._sourceValue; }
                set
                {
                    if (this._sourceValue == value)
                        return;

                    this._sourceValue = value;
                    OnPropertyChanged("SourceValue");
                    OnPropertyChanged("SourceValueLabel");
                }
            }

            public string SourceKeyLabel
            {
                get
                {
                    return String.Concat(
                        "[",
                        (this.SourceKey is string) ?
                            String.Concat("\"", this.SourceKey.ToString(), "\"") :
                            this.SourceKey.ToString(),
                        "]"
                    );
                }
            }

            public object SourceKey
            {
                get { return this._sourceKey; }
                set
                {
                    if (this._sourceKey == value)
                        return;

                    this._sourceKey = value;
                    OnPropertyChanged("SourceKey");
                    OnPropertyChanged("SourceKeyLabel");
                }
            }

            protected override void DoFillChildren()
            {
                base.DoFillChildren();

                var entity = this.SourceValue as Entity;
                if (entity == null)
                    return;

                // Create child nodes for each property value of the referenced entity directly beneath this property node (saves a pointless single entity node)
                foreach (Property prop in entity.Class.Properties)
                {
                    var propItem = entity.GetPropertyValue(prop, true, false);
                    this.Children.Add(new PropertyTreeViewItemModel(this, propItem));
                }
            }


            protected override void DoDispose(bool disposing)
            {
                // STEP 1: Delegate to base implementation
                    base.DoDispose(disposing);

                // STEP 2: Clear references
                    this.SetSource(null, false, false);
                    this._sourceKey = null;
                    this._sourceValue = null;
            }

        }


    }   // Namespace

    #endregion // Supporting Model Types


}