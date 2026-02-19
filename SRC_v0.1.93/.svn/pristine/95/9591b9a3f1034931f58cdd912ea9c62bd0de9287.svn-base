using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.BuildingModel
{
    public sealed class AnchorLinkArgs : CopyableObject<AnchorLinkArgs>
    {
        private IAnchor _sourceAnchor;
        private IAnchor _targetAnchor;


        public AnchorLink ToAnchorLink(CMFEnvironment environment, Domain domain = null, ObjectInitState initState = ObjectInitState.New, Guid? id = null)
        {
            var args = new EntityInitArgs(initState);
            if (domain != null)
                args.DomainId = domain.Id;

            if (id != null)
                args.EntityId = new EntityId(environment.System, id.Value);

            return this.ToAnchorLink(environment, args);
        }

        public AnchorLink ToAnchorLink(CMFEnvironment environment, EntityInitArgs args)
        {
            var result = new AnchorLink(environment, args);
            this.FillAnchorLink(result);

            return result;
        }

        public void FillAnchorLink(AnchorLink anchorLink)
        {
            anchorLink.SourceAnchor = this.SourceAnchor;
            anchorLink.TargetAnchor = this.TargetAnchor;

            anchorLink.TargetAnchorEdge = this.TargetAnchorEdge;
            anchorLink.Offset = this.Offset;
            anchorLink.OffsetIsLocked = this.OffsetIsLocked;
        }


        #region Data Properties

        public IAnchor SourceAnchor
        {
            get { return _sourceAnchor; }
            set { DoSetAnchorReference(ref _sourceAnchor, value); }
        }

        public IAnchor TargetAnchor
        {
            get { return _targetAnchor; }
            set { DoSetAnchorReference(ref _targetAnchor, value); }
        }


        /// <summary>
        /// Specifies the direction that this link will "attach" to the target anchor.
        /// </summary>
        public ModelAxisDirection TargetAnchorEdge { get; set; }


        /// <summary>
        /// Specifies the desired offset between the two anchors. For the current Actual 
        /// offset between the anchor points, see the ActualOffset property.
        /// </summary>
        public double Offset { get; set; }

        /// <summary>
        /// Specifies whether the anchor offset is "locked" (and should not be changed)
        /// </summary>
        public bool OffsetIsLocked { get; set; }

        #endregion // Data Properties


        #region Derived Properties

        public Component TargetAnchorComponent
        {
            get { return _targetAnchor as Component; }
            set { DoSetAnchorReference(ref _targetAnchor, value); }
        }

        public Component SourceAnchorComponent
        {
            get { return _sourceAnchor as Component; }
            set { DoSetAnchorReference(ref _sourceAnchor, value); }
        }

        public double TargetAnchorCoordinate
        {
            get
            {
                if (this.TargetAnchor == null)
                    return double.NaN;

                return this.TargetAnchor.GetAnchorCoordinate(this.TargetAnchorEdge);
            }
        }


        public double SourceAnchorCoordinate
        {
            get
            {
                if (this.SourceAnchor == null)
                    return double.NaN;

                return this.SourceAnchor.GetAnchorCoordinate(this.TargetAnchorEdge.AtHorizontalAngle(180));
            }
        }


        public double ActualOffset
        {
            get { return Math.Abs(this.TargetAnchorCoordinate - this.SourceAnchorCoordinate); }
        }

        #endregion // Derived Properties


        #region Private Methods

        private bool DoSetAnchorReference(ref IAnchor field, Component value)
        {
            var valueAnchor = value as IAnchor;
            if (value != null && valueAnchor == null)
                throw new ArgumentException("Invalid Anchor. Specified entity does not expose the IAnchor interface");

            if (field == valueAnchor)
                return false;

            field = valueAnchor;

            return true;
        }


        private bool DoSetAnchorReference(ref IAnchor field, IAnchor value)
        {
            if (value != null && !(value is Component))
                throw new ArgumentException("Invalid Anchor. Only component anchors are allowed");

            if (field == value)
                return false;

            field = value;

            return true;
        }

        #endregion // Private Methods


        #region Overrides of CopyableObject<AnchorLinkArgs>

        protected override AnchorLinkArgs DoNewCopyInstance(CopyDepth depth)
        {
            return new AnchorLinkArgs();
        }

        protected override void DoFillCopyInstance(AnchorLinkArgs target, CopyDepth depth)
        {
            target.SourceAnchor = this.SourceAnchor;
            target.TargetAnchor = this.TargetAnchor;

            target.TargetAnchorEdge = this.TargetAnchorEdge;
            target.Offset = this.Offset;
            target.OffsetIsLocked = this.OffsetIsLocked;
        }

        #endregion
    }


    /// <summary>
    /// Represents a link to an anchor, with an associated (lockable) offset
    /// </summary>
    public sealed class AnchorLink : Entity
    {
        #region Fields

        private AnchorLinkArgs _args;

        #endregion


        #region Constructors

        /// <summary>
        /// Instantiate a new instance of this Entity type, using the default Entity class (if no other class 
        /// is specified within the args argument)
        /// </summary>
        /// <param name="environment">
        /// Reference to the environment that will contain the entity instance
        /// </param>
        /// <param name="args">
        /// Optional entity initialisation args. This can be used to initialise an 
        /// existing object from storage, or specify whether a new object should be virtual. The 
        /// CMF class associated with the entity can also be overriden using the .Class property.
        /// </param>
        public AnchorLink(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
            
        }

        #endregion // Constructors







        #region CMF Properties

        public IAnchor SourceAnchor
        {
            get { return _args.SourceAnchor; }
            set { _args.SourceAnchor = value; }
        }

        public IAnchor TargetAnchor
        {
            get { return _args.TargetAnchor; }
            set { _args.TargetAnchor = value; }
        }



        /// <summary>
        /// Specifies the direction that this link will "attach" to the target anchor.
        /// </summary>
        public ModelAxisDirection TargetAnchorEdge
        {
            get { return _args.TargetAnchorEdge; }
            set { _args.TargetAnchorEdge = value; }
        }


        /// <summary>
        /// Specifies the desired offset between the two anchors. For the current Actual 
        /// offset between the anchor points, see the ActualOffset property.
        /// </summary>
        public double Offset
        {
            get { return _args.Offset; }
            set { _args.Offset = value; }
        }

        /// <summary>
        /// Specifies whether the anchor offset is "locked" (and should not be changed)
        /// </summary>
        public bool OffsetIsLocked
        {
            get { return _args.OffsetIsLocked; }
            set { _args.OffsetIsLocked = value; }
        }

        #endregion


        #region Derived Properties

        public Component SourceAnchorComponent
        {
            get { return _args.SourceAnchor as Component; }
            set { _args.SourceAnchorComponent = value; }
        }

        public Component TargetAnchorComponent
        {
            get { return _args.TargetAnchorComponent; }
            set { _args.TargetAnchorComponent = value; }
        }

        public double TargetAnchorCoordinate
        {
            get { return _args.TargetAnchorCoordinate; }
        }


        public double SourceAnchorCoordinate
        {
            get { return _args.SourceAnchorCoordinate; }
        }

        public double ActualOffset
        {
            get { return _args.ActualOffset; }
        }

        #endregion // Derived Properties


        #region Public Methods

        public AnchorLinkArgs ToAnchorLinkArgs()
        {
            return this._args.Copy(CopyDepth.InstanceAndProperties);
        }

        #endregion



        protected override OperationResult DoPreInitialize(CMFObjectInitArgs args)
        {
            // STEP 1: Perform class-specific initialisation
                this._args = new AnchorLinkArgs();

            // STEP 2: Call on base functionality
            return base.DoPreInitialize(args) | OperationResult.DataChanged;
        }


        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("E4DBE548-7A17-4B83-B759-3C535154C72F");
            public static readonly Guid CMF_SCHEMAID = new Guid("1235EE2C-13A8-4CD2-A1D2-F1112A277C98");

            public const string CMF_CLASSNAME = "AnchorLink";

            public const string PROPNAME_SourceAnchor = "AnchorLink.SourceAnchor";

            public const string PROPNAME_TargetAnchor = "AnchorLink.TargetAnchor";
            public const string PROPNAME_TargetAnchorEdge = "AnchorLink.TargetAnchorEdge";

            public const string PROPNAME_Offset = "AnchorLink.Offset";
            public const string PROPNAME_OffsetIsLocked = "AnchorLink.OffsetIsLocked";

            public static readonly Guid PROPID_SourceAnchor = new Guid("13B09C31-3A4B-48B0-B1E7-86B8F362EA46");

            public static readonly Guid PROPID_TargetAnchorEdge = new Guid("8CD9F029-BF52-4D91-A1CE-A20F468CEDAC");
            public static readonly Guid PROPID_TargetAnchor = new Guid("03F72949-D7A5-4016-A01F-060F6C04B78B");
            public static readonly Guid PROPID_Offset = new Guid("84B21116-C00E-40CD-8CEE-BCD01759D9AF");
            public static readonly Guid PROPID_OffsetIsLocked = new Guid("EAE40849-3B20-496B-8813-36A1F95B06D1");
            

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new AnchorLink(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Entity Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                //new Property(environment)
                //{
                //    Id = PROPID_MyFloatProperty,
                //    Domain = environment.Root,
                //    Name = PROPNAME_MyFloatProperty,
                //    InitialState = ObjectInitState.New,

                //    Type = SimplePropertyType.Instance,
                //    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.Float,
                //    StorageType = PropertyStorageType.CMFStorage,
                //}.Save();

                //new Property(environment)
                //{
                //    Id = PROPID_MyEntityProperty,
                //    Domain = environment.Root,
                //    Name = PROPNAME_MyEntityProperty,
                //    InitialState = ObjectInitState.New,

                //    Type = OrderedChildEntityPropertyType.Instance,
                //    ValueType = Resolv.CMF.Schema.RSCMFV1.ValueTypes.EntityLink,
                //    StorageType = PropertyStorageType.CMFStorage,
                //}.Save();

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                //new Resolv.CMF.Schema.Schema(environment)
                //{
                //    Id = CMF_SchemaId,
                //    Domain = environment.Root,
                //    Name = CMF_SchemaName,
                //    InitialState = ObjectInitState.New,

                //    Title = "xxx_Title_xxx",
                //    Description = "",

                //    PropertiesList = new[] 
                //                    {
                //                        environment.Properties[PROPID_MyFloatProperty],
                //                        environment.Properties[PROPID_MyEntityProperty],
                //                    }
                //}.Save();

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                //new Class(environment)
                //{
                //    Id = CMF_ClassId,
                //    Domain = environment.Root,
                //    Name = CMF_ClassName,
                //    InitialState = ObjectInitState.New,

                //    BaseId = Entity.EntityType.CMF_CLASSID,

                //    Title = schema.Title,
                //    Description = schema.Description,
                //    EntityTypeClass = typeof(MyEntity.EntityType),

                //    SchemataList = new[]
                //                    {
                //                        environment.Schemata[CMF_SchemaId],
                //                    }
                //}.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                //PropertySettings.SetDefaultPropertySettings(
                //    PROPID_MyFloatProperty,
                //    new SimplePropertySettings(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        Title = "xxx_Title_xxx",
                //        Description = "xxx_Description_xxx",
                //        IsUserVisible = true,
                //        IsUserEditable = true,
                //        IsReadOnly = false,
                //        IsGroupSettable = true,
                //        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                //        //DefaultValue = null,
                //    }
                //);

                //PropertySettings.SetDefaultPropertySettings(
                //    PROPID_MyEntityProperty,
                //    new CollectionPropertySettings(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        Title = "xxx_Title_xxx",
                //        Description = "xxx_Description_xxx",
                //        IsUserVisible = true,
                //        IsUserEditable = true,
                //        IsReadOnly = false,
                //        IsGroupSettable = false,
                //        DisplaySuggestion = PropertyDisplaySuggestion.Textbox,
                //        MinimumItems = 1,
                //        MaximumItems = 10,
                //        //DefaultValue = null,
                //    }
                //);

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Create new objects
                //ValueSettings.SetDefaultValueSettings(
                //    PROPID_MyEntityProperty,
                //    new NumericValueSettings(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        AllowedRange = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 100000, "xxx_Label_OPTIONAL_xxx")
                //    }
                //);

                //ValueSettings.SetDefaultValueSettings(
                //    PROPID_MyEntityProperty,
                //    new EntityValueSettings(environment)
                //    {
                //        InitialState = ObjectInitState.New,
                //        AllowedClassNamesList = new[]
                //                {
                //                    MyOtherEntity.EntityType.CMF_CLASSNAME
                //                }
                //    }
                //);

                // RETURN: SUCCESS
                //return OperationResult.Success | OperationResult.DataChanged;
                return OperationResult.Success;
            }

            #endregion // Entity Storage Initialisation
        }

        #endregion
    }
}
