using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.UI.WPF.Diagnostic.SystemTreeViewModel;
using Resolv.Extensions.System;

namespace Resolv.CMF.UI.WPF.Diagnostic
{


    public class SystemTreeView: TreeView, IEntityEditor
    {
        #region Field Declarations

        private EntitySelection _rootEntities;

        private bool _environmentDisposeOnClose;
        //private bool _enforcePermissions;

        #endregion // Field Declarations


        #region Constructors


        static SystemTreeView()
        {
            // Ensure we use styles targeted at this control by default
            // See: http://stackoverflow.com/questions/1729161/wpf-custom-derived-control-style
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(SystemTreeView),
                new FrameworkPropertyMetadata(typeof(SystemTreeView))
            );
        }


        #endregion // Constructors

        
        //public bool EnforcePermissions
        //{
        //    get { return _enforcePermissions; }
        //    set
        //    {
        //        if (_enforcePermissions == value)
        //            return;
                
        //        _enforcePermissions = value;

        //        this.Refresh();
        //    }
        //}

        #region Public Properties and Methods

        private ISystemTreeViewModelProvider _modelProvider;

        public ISystemTreeViewModelProvider ModelProvider
        {
            get { return _modelProvider ?? (_modelProvider = new DefaultSystemTreeViewModelProvider()); }
            set
            {
                if (_modelProvider == value)
                    return;
                
                _modelProvider = value;

                this.Refresh();
            }
        }


        public void Refresh()
        {
            if (this.Environment == null)
            {
                this.ItemsSource = null;
                return;
            }

            this.ItemsSource = this.ModelProvider.GetRootNodes(this.EntityEditorTarget);
        }

        public CMFObject SelectedCMFObject
        {
            get
            {
                // STEP 1: deal with empty selection
                    if (this.SelectedItem == null)
                        return null;

                // STEP 2: Determine if the current TreeViewItemModel relates to a specific object
                    NamedCMFObjectTreeViewItemModel treeItem = this.SelectedItem as NamedCMFObjectTreeViewItemModel;

                // RETURN: Source object or null
                return (treeItem != null) ? treeItem.Source : null;
            }

            set
            {
                //DependencyObject dObject = this.ItemContainerGenerator.ContainerFromItem();
                NamedCMFObject valueNative = value as NamedCMFObject;
                if (valueNative != null)
                {
                    NamedCMFObjectTreeViewItemModel treeItem = this.GetModelItemFor(valueNative, searchUnloadedChildren:false);
                    if (treeItem != null)
                    {
                        treeItem.IsSelected = true;
                    }
                }
            }
        }

        private NamedCMFObjectTreeViewItemModel GetModelItemFor(NamedCMFObject obj, bool searchUnloadedChildren = false)
        {
            if (obj == null)
                return null;

            foreach (object item in this.ItemsSource)
            {
                TreeViewItemModel treeItem = item as TreeViewItemModel;
                if (treeItem != null)
                {
                    NamedCMFObjectTreeViewItemModel result = GetModelItemFor(obj, treeItem, searchUnloadedChildren);
                    if (result != null)
                        return result;
                }
            }

            // RETURN: Not found
            return null;
        }

        private NamedCMFObjectTreeViewItemModel GetModelItemFor(NamedCMFObject obj, TreeViewItemModel modelItem, bool searchUnloadedChildren = false)
        {
            // STEP 1: ABORT if we cannot continue
                if (modelItem == null)
                    return null;

            // STEP 2: Test specified Tree node for association with target object
                NamedCMFObjectTreeViewItemModel cmfModelItem = modelItem as NamedCMFObjectTreeViewItemModel;
                if (cmfModelItem != null && (cmfModelItem.Source.Id == obj.Id))
                {
                    return cmfModelItem;
                }

            // STEP 3: If not found, recurse into children
                if (modelItem.HasChildren)
                {
                    if (!modelItem.ChildrenToLoad || searchUnloadedChildren)
                    {
                        foreach (TreeViewItemModel item in modelItem.Children)
                        {
                            var result = GetModelItemFor(obj, item, searchUnloadedChildren);
                            if (result != null)
                            {
                                return result;
                            }
                        }
                    }
                }

            // RETURN: Not Found
            return null;
        }

        #endregion // Public Properties and Methods





        #region Implementation of ICMFViewer

        public CMFEnvironment Environment
        {
            get { return (_rootEntities != null) ? _rootEntities.Environment : null; }
            set
            {
                if (_rootEntities != null && _rootEntities.Environment == value)
                    return;

                //DetachEntityWriteHandlers();
                this.EntityEditorTarget = (value != null)
                    ? new EntitySelection((Entity)value.Root, autoRemoveDeletedEntities: true)
                    : null;

                //AttachEntityWriteHandlers();

            }
        }


        //private void AttachEntityWriteHandlers()
        //{
        //    if (_environment == null)
        //        return;

        //    _environment.AddCMFObjectsWriteHandler(OnPropertyWrite, _environment.System.CMFTypeOf<Property.CMFType>());
        //    _environment.AddCMFObjectsWriteHandler(OnSchemaWrite, _environment.System.CMFTypeOf<Schema.Schema.CMFType>());
        //    _environment.AddEntitiesWriteHandler(OnPropertySettingsWrite, _environment.Classes[PropertySettings.EntityType.CMF_CLASSID].EntityType);

        //}

        //private void DetachEntityWriteHandlers()
        //{
        //    if (_environment == null)
        //        return;

        //    _environment.RemoveCMFObjectsWriteHandler(OnPropertyWrite, _environment.System.CMFTypeOf<Property.CMFType>());
        //    _environment.RemoveCMFObjectsWriteHandler(OnSchemaWrite, _environment.System.CMFTypeOf<Schema.Schema.CMFType>());
        //    _environment.RemoveEntitiesWriteHandler(OnPropertySettingsWrite, _environment.Classes[PropertySettings.EntityType.CMF_CLASSID].EntityType);
        //}




        //private void OnSchemaWrite(CMFObject sender, CMFObjectWriteArgs cmfObjectWriteArgs)
        //{
        //    throw new NotImplementedException();
        //}

        //private void OnPropertyWrite(CMFObject sender, CMFObjectWriteArgs cmfObjectWriteArgs)
        //{
        //    throw new NotImplementedException();
        //}

        //private void OnPropertySettingsWrite(CMFObject sender, CMFObjectWriteArgs cmfObjectWriteArgs)
        //{
        //    throw new NotImplementedException();
        //}








        public bool EnvironmentDisposeOnClose
        {
            get { return this._environmentDisposeOnClose; }
            set { this._environmentDisposeOnClose = value; }
        }

        public bool EnvironmentDisposeOnCloseIsSupported
        {
            get { return true; }
        }

        public bool CMFViewerClose(bool forceClose)
        {
            // STEP 1: Detach event listeners
            this.Environment = null;

            // STEP 2: Dipose of environment (if requested)
            if (this.EnvironmentDisposeOnClose)
            {
                var environment = this.Environment;
                if (environment != null)
                    environment.Dispose();
            }

            // RETURN: Success
            return true;
        }


        #endregion

        public EntitySelectionType EntityEditorSelectionTypesAllowed
        {
            get { return this.ModelProvider.EntityEditorSelectionTypesAllowed; }
        }

        public Entity RootEntity
        {
            get
            {
                return (this.EntityEditorTarget != null && this.EntityEditorTarget.Count > 0)
                           ? this.EntityEditorTarget[0]
                           : null;
            }
            set
            {
                this.EntityEditorTarget = new EntitySelection(value);
            }
        }

        public IEnumerable<Entity> RootEntities
        {
            get {
                if (this.EntityEditorTarget == null)
                    yield break;

                foreach (var entity in this.EntityEditorTarget)
                {
                    yield return entity;
                }
            }
            set
            {
                this.EntityEditorTarget = new EntitySelection(value);
            }
        }
        
        public EntitySelection EntityEditorTarget
        {
            get { return _rootEntities; }
            set
            {
                if (_rootEntities == value || (_rootEntities != null && _rootEntities.SequenceEquals(value)))
                    return;

                _rootEntities = value;

                this.Refresh();

                var handler = this.EntityEditorTargetChanged;
                if (handler != null)
                {
                    handler(this, EventArgs.Empty);
                }
            }
        }

        public event EntityEditorTargetChangedEventHandler EntityEditorTargetChanged;

        public OperationResult CMFObjectEditorCommit()
        {
            throw new NotImplementedException();
        }

        public OperationResult CMFObjectEditorRollback()
        {
            throw new NotImplementedException();
        }
    }


    #region Supporting Types


    /// <summary>
    /// Generates a full tree-view, showing domains/users/roles as well as schema items (properties, 
    /// schemata and classes)
    /// </summary>
    public sealed class DefaultSystemTreeViewModelProvider : ISystemTreeViewModelProvider
    {
        public DefaultSystemTreeViewModelProvider()
        {
            this.ShowChildDomains = true;

            this.ShowDomainRoles = true;
            this.ShowDomainUsers = true;

            this.ShowDomainProperties = true;
            this.ShowDomainSchemata = true;
            this.ShowDomainClasses = true;
        }


        #region Customisable Options

        public bool ShowDomainProperties { get; set; }
        public bool ShowDomainSchemata { get; set; }
        public bool ShowDomainClasses { get; set; }

        public bool ShowDomainUsers { get; set; }
        public bool ShowDomainRoles { get; set; }
        public bool ShowChildDomains { get; set; }

        #endregion // Customisable Options



        #region ISystemTreeViewModelProvider Implementation

        public EntitySelectionType EntityEditorSelectionTypesAllowed { get { return EntitySelectionType.SingleSelection; } }

        public IEnumerable<TreeViewItemModel> GetRootNodes(EntitySelection rootEntities)
        {
            // STEP 1: Validate arguments
                if (rootEntities == null || rootEntities.Count == 0)
                    return null;

                if (rootEntities.SelectionType != this.EntityEditorSelectionTypesAllowed)
                    throw new ArgumentException("Multiple selection not allowed");

                var rootDomain = rootEntities[0] as Domain;
                if (rootDomain == null)
                {
                    throw new ArgumentException("DefaultSystemTreeViewModelProvider only accepts a domain as the root entity");
                }

            // STEP 2: Instantiate and RETURN root node
                return new TreeViewItemModel[]
                {
                    new DomainTreeViewItemModel(
                        null, 
                        rootDomain, 
                        showChildProperties:this.ShowDomainProperties,
                        showChildSchemata:this.ShowDomainSchemata,
                        showChildClasses:this.ShowDomainClasses,
                        showChildUsers:this.ShowDomainUsers,
                        showChildRoles:this.ShowDomainRoles,
                        showChildDomains:this.ShowChildDomains
                    )
                };
        }

        #endregion // ISystemTreeViewModelProvider Implementation
    }


    /// <summary>
    /// Generates a treeview containing domains, roles and users only
    /// </summary>
    public sealed class UserManagerTreeViewModelProvider : ISystemTreeViewModelProvider
    {
        public UserManagerTreeViewModelProvider()
                {
            this.ShowChildDomains = true;

            this.ShowDomainRoles = true;
            this.ShowDomainUsers = true;
        }


        #region Customisable Options

        public bool ShowDomainUsers { get; set; }
        public bool ShowDomainRoles { get; set; }
        public bool ShowChildDomains { get; set; }

        #endregion // Customisable Options



        #region ISystemTreeViewModelProvider Implementation

        public EntitySelectionType EntityEditorSelectionTypesAllowed { get { return EntitySelectionType.SingleSelection; } }

        public IEnumerable<TreeViewItemModel> GetRootNodes(EntitySelection rootEntities)
        {
            // STEP 1: Validate arguments
                if (rootEntities == null || rootEntities.Count == 0)
                    return null;

                if (rootEntities.SelectionType != this.EntityEditorSelectionTypesAllowed)
                    throw new ArgumentException("Multiple selection not allowed");

                var rootDomain = rootEntities[0] as Domain;
                if (rootDomain == null)
                {
                    throw new ArgumentException("DefaultSystemTreeViewModelProvider only accepts a domain as the root entity");
                }

            // STEP 2: Instantiate and RETURN root node
                return new TreeViewItemModel[]
                {
                    new DomainTreeViewItemModel(
                        null, 
                        rootDomain, 
                        showChildProperties:false,
                        showChildSchemata:false,
                        showChildClasses:false,
                        showChildUsers:this.ShowDomainUsers,
                        showChildRoles:this.ShowDomainRoles,
                        showChildDomains:this.ShowChildDomains
                    )
                };
        }

        #endregion // ISystemTreeViewModelProvider Implementation
    }



    namespace SystemTreeViewModel
    {
        public interface ISystemTreeViewModelProvider
        {
            IEnumerable<TreeViewItemModel> GetRootNodes(EntitySelection rootEntities);
            EntitySelectionType EntityEditorSelectionTypesAllowed { get; }
        }


        /// <summary>
        /// Domain Node (with Properties/Schemata/Classes/Users/Roles etc child nodes)
        /// </summary>
        public class DomainTreeViewItemModel : EntityTreeViewItemModel
        {
            public DomainTreeViewItemModel(TreeViewItemModel parent, Domain source, bool showChildProperties = true, bool showChildSchemata = true, bool showChildClasses = true, bool showChildUsers = true, bool showChildRoles = true, bool showChildDomains = true)
                : base(parent, null)
            {
                this.ShowChildProperties = showChildProperties;
                this.ShowChildSchemata = showChildSchemata;
                this.ShowChildClasses = showChildClasses;
                this.ShowChildUsers = showChildUsers;
                this.ShowChildRoles = showChildRoles;
                this.ShowChildDomains = showChildDomains;

                // Trigger re-calculation of "has children"
                this.Source = source;
            }


            public bool ShowChildProperties { get; set; }
            public bool ShowChildSchemata { get; set; }
            public bool ShowChildClasses { get; set; }

            public bool ShowChildUsers { get; set; }
            public bool ShowChildRoles { get; set; }
            public bool ShowChildDomains { get; set; }


            protected override void DoFillChildren()
            {
                // STEP 1: Delegate to base functionality
                    base.DoFillChildren();

                // STEP 2: Add nodes for Properties, Schemata, Classes and Entity Instances
                    var domain = Converters.CastTo<Domain>(this.Source, ensureNonNull:false);
                    if (domain != null)
                    {
                        if (this.ShowChildProperties)
                        {
                            this.Children.Add(new DomainPropertiesTreeViewItemModel(this, domain));        
                        }

                        if (this.ShowChildSchemata)
                        {
                            this.Children.Add(new DomainSchemataTreeViewItemModel(this, domain));    
                        }

                        if (this.ShowChildClasses)
                        {
                            this.Children.Add(new DomainClassesTreeViewItemModel(this, domain));        
                        }
                        

                        // Get Users
                        if (this.ShowChildUsers)
                        {
                            this.Children.Add(new EntitiesTreeViewItemModel(this, domain, this.Environment.Classes[User.EntityType.CMF_ClassId], label: "Users"));    
                        }

                        // Get Roles
                        if (this.ShowChildRoles)
                        {
                            this.Children.Add(new EntitiesTreeViewItemModel(this, domain, this.Environment.Classes[Role.EntityType.CMF_ClassId], label: "Roles"));    
                        }
                        

                        // Add child domains as direct child nodes
                        if (this.ShowChildDomains)
                        {
                            var subdomains = domain.GetSubDomains(levels: 1, includeThisDomain: false);
                            foreach (var subdomain in subdomains)
                            {
                                this.Children.Add(
                                    new DomainTreeViewItemModel(
                                        this, 
                                        subdomain, 
                                        showChildProperties:this.ShowChildProperties,
                                        showChildSchemata:this.ShowChildSchemata,
                                        showChildClasses:this.ShowChildClasses,
                                        showChildUsers:this.ShowChildUsers,
                                        showChildRoles:this.ShowChildRoles,
                                        showChildDomains:this.ShowChildDomains
                                    )
                                );
                            }                            
                        }

                    }

                    

            }






            protected override bool DoGetHasChildren()
            {
                return this.ShowChildDomains || this.ShowChildUsers || this.ShowChildRoles || this.ShowChildProperties || this.ShowChildSchemata || this.ShowChildClasses;
            }

        }





        /// <summary>
        /// Domain Properties Collection Node
        /// </summary>
        public class DomainPropertiesTreeViewItemModel : DomainLibraryTreeViewItemModel<Property>
        {
            public DomainPropertiesTreeViewItemModel(TreeViewItemModel parent, Domain parentDomain)
                : base(parent, parentDomain.Environment.Properties, parentDomain, "Entity Properties")
            {
            }

            protected override TreeViewItemModel DoGetNewChildItemModel(Property target)
            {
                return new PropertyTreeViewItemModel(this, target);
            }
        }



        /// <summary>
        /// Domain Schemata Collection Node
        /// </summary>
        public class DomainSchemataTreeViewItemModel : DomainLibraryTreeViewItemModel<Schema.Schema>
        {
            public DomainSchemataTreeViewItemModel(TreeViewItemModel parent, Domain parentDomain)
                : base(parent, parentDomain.Environment.Schemata, parentDomain, "Entity Schemata")
            {
            }

            protected override TreeViewItemModel DoGetNewChildItemModel(Schema.Schema target)
            {
                return new SchemaTreeViewItemModel(this, target);
            }
        }


        /// <summary>
        /// Domain Properties Collection Node
        /// </summary>
        public class DomainClassesTreeViewItemModel : DomainLibraryTreeViewItemModel<Class>
        {
            public DomainClassesTreeViewItemModel(TreeViewItemModel parent, Domain parentDomain)
                : base(parent, parentDomain.Environment.Classes, parentDomain, "Entity Classes")
            {
            }

            protected override TreeViewItemModel DoGetNewChildItemModel(Class target)
            {
                return new ClassTreeViewItemModel(this, target);
            }
        }




        /// <summary>
        /// Tree Item for Property Definition
        /// </summary>
        public class PropertyTreeViewItemModel : NamedCMFObjectTreeViewItemModel<Property>
        {
            public PropertyTreeViewItemModel(TreeViewItemModel parent, Property source, bool enforcePermissions = true) 
                : base(parent, source)
            {
            }

            #region Overrides of NamedCMFObjectTreeViewItemModel


            protected override void DoFillChildren()
            {
                // STEP 1: Delegate to base functionality
                    base.DoFillChildren();

                // STEP 2: Add property settings
                    if (this.SourceNative.SettingsEID != Guid.Empty)
                    {
                        this.Children.Add(new PropertySettingsTreeViewItemModel(this, this.SourceNative.Settings, "Default Settings"));
                    }
            }

            protected override bool DoGetHasChildren()
            {
                return this.SourceNative.SettingsEID != Guid.Empty;
            }

            protected override void RefreshLabel()
            {
                this.Label = NamedCMFObject.GetTitleAndIdentity(this.SourceNative, includeType: false);
            }

            #endregion
        }



        /// <summary>
        /// Tree Item for Schema Definition
        /// </summary>
        public class SchemaTreeViewItemModel : NamedCMFObjectTreeViewItemModel<Schema.Schema>
        {
            public SchemaTreeViewItemModel(TreeViewItemModel parent, Schema.Schema source)
                : base(parent, source)
            {

            }

            #region Overrides of NamedCMFObjectTreeViewItemModel

            protected override bool DoGetHasChildren()
            {
                var schema = this.SourceNative;
                return schema != null && schema.Properties.Count > 0;
            }

            protected override void DoFillChildren()
            {
                var schema = this.SourceNative;
                if (schema != null)
                {
                    foreach (var property in schema.Properties)
                    {
                        Children.Add(new PropertyTreeViewItemModel(this, property));
                    }
                }
            }

            #endregion
        }

        /// <summary>
        /// Tree Item for Class Definition. Generates children: "Base Class", "All Properties", "Class Properties by Schema" and "Property Settings Overrides"
        /// </summary>
        public class ClassTreeViewItemModel : NamedCMFObjectTreeViewItemModel<Class>
        {
            public ClassTreeViewItemModel(TreeViewItemModel parent, Class source)
                : base(parent, source)
            {

            }

            #region Overrides of NamedCMFObjectTreeViewItemModel

            protected override bool DoGetHasChildren()
            {
                return true;
            }

            protected override void DoFillChildren()
            {
                // STEP 1: Add all Properties Node
                this.Children.Add(new ClassPropertiesCompleteTreeViewItemModel(this, this.SourceNative));

                // STEP 2: Add Schemata Node
                this.Children.Add(new ClassSchemataTreeViewItemModel(this, this.SourceNative));

                // STEP 3: Add Property Settings Node
                this.Children.Add(new ClassPropertySettingsTreeViewItemModel(this, this.SourceNative));

                // STEP 4: Add Base Class (recursive) node
                var baseClass = this.SourceNative.Base;
                if (baseClass != null && baseClass != this.SourceNative)
                {
                    var baseClassNode = new ClassTreeViewItemModel(this, baseClass)
                    {
                        Label = String.Concat(
                            "Base Class: \"",
                                NamedCMFObject.GetTitleOrName(baseClass),
                                "\""
                        )
                    };
                    this.Children.Add(baseClassNode);
                }
                
            }

            protected override void RefreshLabel()
            {
                this.Label = NamedCMFObject.GetTitleAndIdentity(this.SourceNative, includeType:false);
            }

            #endregion
        }

        /// <summary>
        /// Tree Item for Class Definition
        /// </summary>
        public class ClassPropertiesCompleteTreeViewItemModel : NamedCMFObjectTreeViewItemModel<Class>
        {
            public ClassPropertiesCompleteTreeViewItemModel(TreeViewItemModel parent, Class source)
                : base(parent, source)
            {
                this.Label = "All Properties";
            }

            #region Overrides of NamedCMFObjectTreeViewItemModel

            protected override bool DoGetHasChildren()
            {
                var cmfClass = this.SourceNative;
                return cmfClass != null && cmfClass.Properties.Count > 0;
            }

            protected override void DoFillChildren()
            {
                var cmfClass = this.SourceNative;
                if (cmfClass != null)
                {
                    foreach (var property in cmfClass.Properties)
                    {
                        Children.Add(new PropertyTreeViewItemModel(this, property));
                    }
                }
            }

            #endregion
        }


        /// <summary>
        /// Tree Item for Class Definition
        /// </summary>
        public class ClassSchemataTreeViewItemModel : NamedCMFObjectTreeViewItemModel<Class>
        {
            public ClassSchemataTreeViewItemModel(TreeViewItemModel parent, Class source)
                : base(parent, source)
            {
                this.Label = "Schemata";
            }

            #region Overrides of NamedCMFObjectTreeViewItemModel

            protected override bool DoGetHasChildren()
            {
                var cmfClass = this.SourceNative;
                return cmfClass != null && cmfClass.Schemata.Count > 0;
            }

            protected override void DoFillChildren()
            {
                var cmfClass = this.SourceNative;
                if (cmfClass != null)
                {
                    foreach (var item in cmfClass.Schemata)
                    {
                        Children.Add(new SchemaTreeViewItemModel(this, item));
                    }
                }
            }

            #endregion
        }


        /// <summary>
        /// Tree Item for Class Definition
        /// </summary>
        public class ClassPropertySettingsTreeViewItemModel : NamedCMFObjectTreeViewItemModel<Class>
        {
            public ClassPropertySettingsTreeViewItemModel(TreeViewItemModel parent, Class source)
                : base(parent, source)
            {
                this.Label = "Property Settings";
            }

            #region Overrides of NamedCMFObjectTreeViewItemModel

            protected override bool DoGetHasChildren()
            {
                var cmfClass = this.SourceNative;
                return cmfClass != null && cmfClass.PropertiesSettings.Count > 0;
            }

            protected override void DoFillChildren()
            {
                var cmfClass = this.SourceNative;
                if (cmfClass != null)
                {
                    foreach (var settingsItem in cmfClass.PropertiesSettings)
                    {
                        
                        Property property;

                        string propertyLabel = (this.Environment.Properties.TryGetItem(settingsItem.Key, out property))
                                                   ? String.Concat("\"", property.Name, "\" Settings Override")
                                                   : "(Property Removed) Settings Override";

                        var node = new PropertySettingsTreeViewItemModel(this, settingsItem.Value as PropertySettings, propertyLabel);
                        this.Children.Add(node);
                    }
                }
            }

            #endregion
        }


        /// <summary>
        /// Domain Node (with Properties/Schemata/Classes/Users/Roles etc child nodes)
        /// </summary>
        public class PropertySettingsTreeViewItemModel : EntityTreeViewItemModel
        {
            private string _labelPrefix;


            public PropertySettingsTreeViewItemModel(TreeViewItemModel parent, PropertySettings source, string labelPrefix = null)
                : base(parent, source)
            {
                this.LabelPrefix = labelPrefix;
            }




            public string LabelPrefix
            {
                get { return _labelPrefix; }
                set
                {
                    if (_labelPrefix == value)
                        return;

                    _labelPrefix = value;

                    OnPropertyChanged("LabelPrefix");
                    RefreshLabel();
                }
            }



            protected override bool DoGetHasChildren()
            {
                var propertySettings = this.SourceNative as PropertySettings;
                if (propertySettings == null)
                    return false;

                var keys = propertySettings.GetValueSettingsFieldKeys();
                return (keys != null && keys.Count > 0);
            }

            protected override void DoFillChildren()
            {
                // STEP 1: Delegate to base functionality
                    base.DoFillChildren();

                // STEP 2: Add nodes for Properties, Schemata, Classes and Entity Instances
                    var propertySettings = this.SourceNative as PropertySettings;
                    if (propertySettings == null)
                        return;

                    var keys = propertySettings.GetValueSettingsFieldKeys();
                    foreach (string key in keys)
                    {
                        this.Children.Add(new ValueSettingsTreeViewItemModel(this, key, propertySettings.GetValueSettings(key)));
                    }
            }



            protected override void RefreshLabel()
            {
                this.Label = (!String.IsNullOrEmpty(this.LabelPrefix)) 
                    ? String.Concat(this.LabelPrefix, " >> ", Entity.GetTitleAndIdentity(this.SourceNative))
                    : Entity.GetTitleAndIdentity(this.SourceNative);
            }







        }

        /// <summary>
        /// Domain Node (with Properties/Schemata/Classes/Users/Roles etc child nodes)
        /// </summary>
        public class ValueSettingsTreeViewItemModel : EntityTreeViewItemModel
        {
            private string _fieldKey;

            public ValueSettingsTreeViewItemModel(TreeViewItemModel parent, string fieldKey, ValueSettings source)
                : base(parent, source)
            {
                this.FieldKey = fieldKey;
            }


            public string FieldKey
            {
                get { return _fieldKey; }
                set
                {
                    if (_fieldKey == value)
                        return;

                    _fieldKey = value;

                    OnPropertyChanged("FieldKey");
                    RefreshLabel();
                }
            }

            protected override void RefreshLabel()
            {
                var fieldKey = this.FieldKey;
                if (string.IsNullOrEmpty(fieldKey))
                {
                    fieldKey = "(default)";
                }

                this.Label = String.Concat("Value Settings [", fieldKey, "] >> ", Entity.GetTitleAndIdentity(this.SourceNative));
            }


            protected override bool DoGetHasChildren()
            {
                return false;
            }

        }






        /// <summary>
        /// Generic Entity Item
        /// </summary>
        public class EntityTreeViewItemModel : Diagnostic.EntityTreeViewItemModel
        {
            public EntityTreeViewItemModel(TreeViewItemModel parent, Entity source) 
                : base(parent, source)
            {
            }

            protected override bool DoGetHasChildren()
            {
                return false;
            }

        }

    }   // End Namespace

    #endregion

}
