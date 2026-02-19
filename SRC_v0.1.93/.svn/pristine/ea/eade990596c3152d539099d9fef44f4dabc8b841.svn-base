using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using ForeSite.Designer.ViewModel;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.Designer.BuildingModel
{
    public abstract class PortalFrameSupport : DimensionedComponent, ISupport

    {
        #region Field and Constant Declarations

        private ModelAxisDirection _supportPosition;

        #endregion



        #region Constructors

        protected PortalFrameSupport(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
        }

        #endregion


        #region Public Properties and Methods

        #region Bounding Gridline Properties

        public override bool DoGetHasBoundingXGridlines(ComponentBoundsType boundsType)
        {
            return true;
        }

        public override bool DoGetHasBoundingZGridlines(ComponentBoundsType boundsType)
        {
            return true;
        }

        public override bool DoGetHasBoundingYGridlines(ComponentBoundsType boundsType)
        {
            return true;
        }


        protected override Gridline DoGetLeftBoundingGridline(ComponentBoundsType boundsType)
            {
                return this.SupportPortalFrame.GridlineX;
            }
            protected override Gridline DoGetRightBoundingGridline(ComponentBoundsType boundsType)
            {
                return this.SupportPortalFrame.GridlineX;
            }

            protected override Gridline DoGetRearBoundingGridline(ComponentBoundsType boundsType)
            {
                switch (this.SupportPosition)
                {
                    case ModelAxisDirection.Rear:
                        return this.Building.GridlineRear;
                    case ModelAxisDirection.Front:
                        return this.Building.GridlineFront;
                    default:
                        return null;
                }
            }
            protected override Gridline DoGetFrontBoundingGridline(ComponentBoundsType boundsType)
            {
                return this.DoGetRearBoundingGridline(boundsType);
            }

            protected override Gridline DoGetBottomBoundingGridline(ComponentBoundsType boundsType)
            {
                return this.Building.GridlineBottom;
            }
            protected override Gridline DoGetTopBoundingGridline(ComponentBoundsType boundsType)
            {
                return this.Building.GridlineEave;
            }


            #endregion // Bounding Gridline Properties


        #region Bounding Coordinate Implementation

        protected override double DoGetBoundingCoordinate(ModelAxisDirection direction, ComponentBoundsType boundsType)
        {
            switch (direction)
            {
                case ModelAxisDirection.Front:
                    return this.SupportFrontZCoordinate;

                case ModelAxisDirection.Rear:
                    return this.SupportRearZCoordinate;

                case ModelAxisDirection.Left:
                    return this.SupportLeftXCoordinate;

                case ModelAxisDirection.Right:
                    return this.SupportRightXCoordinate;

                case ModelAxisDirection.Bottom:
                    return this.SupportBottomYCoordinate;

                case ModelAxisDirection.Top:
                    return this.SupportTopYCoordinate;

                default:
                    throw new ArgumentOutOfRangeException("direction");
            }
        }

        #endregion // Bounding Coordinate Implementation


        public override string ToString()
        {
            if (!this.IsRenderable)
                return base.ToString();

            var result = new StringBuilder("{");
            result.Append(this.Class.Title);
            result.Append(": ");

            var portalFrame = this.SupportPortalFrame;
            result.Append("PortalFrameIndex=");
            result.Append(portalFrame != null ? portalFrame.Index.ToString() : "[NULL]");
            result.Append(", ");

            result.Append("SupportPosition=");
            result.Append(this.SupportPosition);
            result.Append(", ");

            result.Append("Id=");
            result.Append(this.Id.ToString());

            result.Append("}");

            return result.ToString();
        }


        /// <summary>
        /// Gets a neighbouring support, a specified offset from this support. The 
        /// immediate left neighbour would be at offset = -1 and the immediate right 
        /// neighbour would be at offset 1.
        /// </summary>
        /// <param name="portalFrameIndexOffset"></param>
        /// <returns></returns>
        public ISupport GetNeighbourSupport(int portalFrameIndexOffset)
        {
            // STEP 1: Get a reference to this support's parent frame / ABORT 
            //         if not possible.
            var parentFrame = this.SupportPortalFrame;
            if (parentFrame == null)
                return null;

            // STEP 2: Get a reference to the portal frame at the specified 
            //         offset / ABORT if neighbour frame cannot be found (e.g. this 
            //         is the first or last frame and there are no neighbours)
            var neighbourFrame = parentFrame.GetNeighborFrame(portalFrameIndexOffset);
            if (neighbourFrame == null)
                return null;

            // RETURN: Appropriate (front or rear) support attached to neighbour frame
            return neighbourFrame.GetSupport(this.SupportPosition);
        }

        #endregion // Public Properties and Methods



        #region CMF Properties

        /// <summary>
        /// Specifies whether this is the "front" support, or the "rear" support
        /// </summary>
        public ModelAxisDirection SupportPosition
        {
            get { return _supportPosition; }
            set { _supportPosition = value; }
        }

        #endregion // CMF Properties



        #region CMF Methods

        protected override void OnParentAssigned(Component oldValue, Component parent)
        {
            // STEP 1: Perform base operations
                base.OnParentAssigned(oldValue, parent);

            // STEP 2: Subscribe to property change events
                Entity.AttachPropertyChangedEventHandler(parent, oldValue, OnParentFrameEntityPropertyChanged);
        }

        private void OnParentFrameEntityPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Property.Name == TitledEntity.EntityType.PROPNAME_Title)
            {
                this.RefreshTitle();
            }
        }

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "SupportPosition":
                    value = this.SupportPosition;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "SupportPosition":
                    this.SupportPosition = (ModelAxisDirection)value;
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion



        #region IAnchor Interface

        public abstract double GetAnchorCoordinate(ModelAxisDirection edge);

        public abstract Gridline GetAnchorGridline(ModelAxisDirection edge);

        public event AnchorPositionChangedEventHandler AnchorPositionChanged;

        #endregion IAnchor Interface



        protected override string DoGetTitle()
        {
            string position = this.SupportPosition.ToString();

            var frame = this.SupportPortalFrame;
            return (frame != null)
                       ? String.Concat(frame.Title, " ", position, " ", this.Class.Title)
                       : String.Concat("Unknown Frame, ", position, " ", this.Class.Title);
        }



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {            
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("87271456-00DB-4A44-BF44-3AF77CC75350");
            public static readonly Guid CMF_SCHEMAID = new Guid("CEC88FE2-4DAC-4071-B0F2-A19AC4482B7B");

            public const string CMF_CLASSNAME = "Support"; //"DimensionedComponent.Support"

            public const string PROPNAME_SupportPosition = "Support.SupportPosition";

            public static readonly Guid PROPID_SupportPosition = new Guid("95A2628C-2F62-4C9A-AE90-51CC72786B94");
        
            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                string className = (args != null && args.Class != null) ? args.Class.Name : CMF_CLASSNAME;
                throw new InvalidOperationException(String.Format("Cannot create a new entity of the type \"{0}\", because the class is abstract!", className));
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






        #region ISupport Interface

        public abstract bool SupportIsSpan { get; }

        public abstract bool SupportRequiresFooting { get; }

        public abstract bool SupportRequiresPad { get; }

        public virtual bool SupportPositionCanBeSpanned
        {
            get
            {
                // STEP 1: Get left and right supports
                    ISupport leftSupport = this.GetNeighbourSupport(-1);
                    ISupport rightSupport = this.GetNeighbourSupport(1);

                // STEP 2: If either neighbour is missing (e.g. we are on the first 
                //         or last frame) then we cannot be spanned!
                    if (leftSupport == null || rightSupport == null)
                        return false;

                // STEP 3: If this support is at the end of a span (i.e. either the 
                //         left or right support is a span) then we cannot be spanned!
                    if (leftSupport.SupportIsSpan || rightSupport.SupportIsSpan)
                        return false;

                // STEP 4: If we have a barn awning attached, then we cannot be spanned!
                    if (this.SupportPortalFrame.GetAwningFrame(this.SupportPosition) is BarnAwningFrame)
                        return false;

                // STEP 5: If two walls meet at this support then we cannot be spanned!
                    EntityReferenceInfo[] refs;
                    //Class wallCornerClass = this.Environment.Classes[WallCorner.EntityType.CMF_CLASSID];
                    Property wallCornerSupportProperty = this.Environment.Properties[WallCorner.EntityType.PROPID_Support];
                    if (this.References.GetReferencesByProperty(wallCornerSupportProperty, out refs) > 0)
                        return false;

                // RETURN: TRUE (We can be spanned)
                return true;
            }
        }

        public abstract double SupportXSize { get; }
        public abstract double SupportZSize { get; }

        public abstract double SupportRearZCoordinate { get; }
        public abstract double SupportFrontZCoordinate { get; }

        public abstract double SupportLeftXCoordinate { get; }
        public abstract double SupportRightXCoordinate { get; }

        public abstract double SupportBottomYCoordinate { get; }
        public abstract double SupportTopYCoordinate { get; }

        public abstract double SupportOriginZCoordinate { get; }

        public virtual double SupportOriginXCoordinate
        {
            get { return this.SupportPortalFrame.CenterXCoordinate; }
        }

        /// <summary>
        /// Returns the X gridline that the support is aligned to
        /// </summary>
        public virtual Gridline SupportOriginXGridline
        {
            get
            {
                return (this.SupportPortalFrame != null)
                    ? this.SupportPortalFrame.MullionsGridlineX
                    : null;
            }
        }


        /// <summary>
        /// Returns the Z gridline that the support is aligned to. This is the building front, or rear 
        /// gridline - depending on whether the support occupies the front or rear end of the 
        /// parent portal frame.
        /// </summary>
        public virtual Gridline SupportOriginZGridline
        {
            get
            {
                if (this.Building == null)
                    return null;

                if (this.SupportPosition == ModelAxisDirection.Front)
                    return this.Building.GridlineFront;

                if (this.SupportPosition == ModelAxisDirection.Rear)
                    return this.Building.GridlineRear;

                return null;
            }
        }


        public ISupportedFrame SupportFrame
        {
            get { return this.SupportPortalFrame; }
        }

        public PortalFrame SupportPortalFrame
        {
            get
            {
                var frame = this.Parent as PortalFrame;
                if ((frame == null) && (this.Parent != null))
                    throw new Exception("Support is not correctly initialised. Parent does not refer to a Portal Frame");

                return frame;
            }
        }


        #endregion // ISupport Interface




    }
}
