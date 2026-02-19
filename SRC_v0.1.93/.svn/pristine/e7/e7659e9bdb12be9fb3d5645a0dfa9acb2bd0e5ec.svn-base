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
    public abstract class AwningSupport : DimensionedComponent, ISupport
    {

        #region Constructors

        protected AwningSupport(CMFEnvironment environment, Guid domainEID, string className, EntityInitArgs args)
            : base(environment, domainEID, className, args)
        {
        }

        #endregion



        #region Public Properties and Methods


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
                    case ModelAxisDirection.Front:
                        return this.ParentAwning.GetBoundingGridline(this.SupportPosition);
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
                return this.ParentAwning.GridlineBottom;
            }
            protected override Gridline DoGetTopBoundingGridline(ComponentBoundsType boundsType)
            {
                return this.ParentAwning.GridlineEave;
            }


            #endregion // Bounding Gridline Properties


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

            result.Append("ParentAwningOrientation=");
            var parentAwning = this.ParentAwning;
            result.Append(parentAwning != null ? this.ParentAwning.Orientation.ToString() : "[NULL]");
            result.Append(", ");

            result.Append("Id=");
            result.Append(this.Id.ToString());

            result.Append("}");

            return result.ToString();
        }


        /// <summary>
        /// Gets the parent awning.
        /// </summary>
        public Awning ParentAwning
        {
            get
            {
                Awning awning = this.ParentAwningFrame.ParentAwning;
                if (awning == null)
                    throw new Exception("Awning Support parent not initialised correctly. Could not get parent Awning from parent Awning Frame");

                return awning;
            }
        }


        /// <summary>
        /// Gets the portal frame that owns the (immediate) parent awning frame. This is the portal 
        /// frame whose awning frame is supported by the support.
        /// </summary>
        public PortalFrame SupportPortalFrame
        {
            get
            {
                PortalFrame frame = this.ParentAwningFrame.Parent as PortalFrame;
                if (frame == null)
                    throw new Exception("Awning Raking beam parent not initialised correctly. Could not get parent Portal Frame from parent Awning Frame.");

                return frame;
            }
        }


        /// <summary>
        /// Gets the parent awning frame. This is the frame supported by the support. For raking 
        /// beams this is the awning frame in the center of the two bay span.
        /// </summary>
        public AwningFrame ParentAwningFrame
        {
            get
            {
                AwningFrame awningFrame = this.Parent as AwningFrame;
                if (awningFrame == null)
                    throw new Exception("Awning support not initialised correctly. Could not get parent AwningFrame");

                return awningFrame;
            }
        }


        /// <summary>
        /// Gets a neighbouring support, a specified offset from this support. The 
        /// immediate left neighbour would be at offset = -1 and the immediate right 
        /// neighbour would be at offset 1.
        /// </summary>
        /// <param name="portalFrameIndexOffset"></param>
        /// <returns></returns>
        public AwningSupport GetNeighbourSupport(int portalFrameIndexOffset)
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

            // STEP 3: Get a reference to the awning frame (if any) associated with 
            //         the neighbouring portal frame
                var neighbourAwningFrame = neighbourFrame.GetAwningFrame(this.SupportPosition);
                if (neighbourAwningFrame == null)
                    return null;    // There is no awning frame attached to the appropriate side 
                                    // of the neighbour portal frame. There is therefore no 
                                    // neighbouring awning support.

            // RETURN: Suppot attached to neighbouring awning frame
            return neighbourAwningFrame.Support;
        }


        #endregion // Public Properties and Methods



        #region ISupport Interface

        public abstract bool SupportIsSpan { get; }

        public abstract bool SupportRequiresFooting { get; }

        public abstract bool SupportRequiresPad { get; }

        public virtual bool SupportPositionCanBeSpanned
        {
            get 
            { 
                // STEP 1: Get left and right supports
                    AwningSupport leftSupport = this.GetNeighbourSupport(-1);
                    AwningSupport rightSupport = this.GetNeighbourSupport(1);

                // STEP 2: If either neighbour is missing (e.g. we are on the first 
                //         or last frame) then we cannot be spanned!
                    if (leftSupport == null || rightSupport == null)
                        return false;

                // STEP 3: If this support is at the end of a span (i.e. either the 
                //         left or right support is a span) then we cannot be spanned!
                    if (leftSupport.SupportIsSpan || rightSupport.SupportIsSpan)
                        return false;

                // STEP 4: If either of the neighbour frames are not along the same 
                //         gridline (i.e. we are at the boundary of two different 
                //         width awnings) then it is not possible to span.
                    if (leftSupport.SupportOriginZGridline != rightSupport.SupportOriginZGridline)
                        return false;

                    if (leftSupport.SupportOriginZGridline != this.SupportOriginZGridline)
                        return false;

                    if (rightSupport.SupportOriginZGridline != this.SupportOriginZGridline)
                        return false;

                // STEP 5: If the parent awnings of each neighbour and this awning 
                //         are different types then it is not possible to span
                    var leftSupportAwning = leftSupport.ParentAwning;
                    var rightSupportAwning = rightSupport.ParentAwning;
                    var thisSupportAwning = this.ParentAwning;

                    if (leftSupportAwning.GetType() != rightSupportAwning.GetType())
                        return false;

                    if (leftSupportAwning.GetType() != thisSupportAwning.GetType())
                        return false;

                    if (rightSupportAwning.GetType() != thisSupportAwning.GetType())
                        return false;

                // STEP 6: Check that roof base height is the same for each awning the 
                //         span would pass through. This is particularly important with 
                //         barn awnings, where the width of two awnings may be the 
                //         same, but their heights may differ.
                    if (leftSupportAwning.RoofBaseHeight != rightSupportAwning.RoofBaseHeight)
                        return false;

                    if (leftSupportAwning.RoofBaseHeight != thisSupportAwning.RoofBaseHeight)
                        return false;

                    if (rightSupportAwning.RoofBaseHeight != thisSupportAwning.RoofBaseHeight)
                        return false;


                // STEP 7: If two walls meet at this support then we cannot be spanned!
                    EntityReferenceInfo[] refs;
                    Property wallCornerSupportProperty = this.Environment.Properties[WallCorner.EntityType.PROPID_Support];
                    if (this.References.GetReferencesByProperty(wallCornerSupportProperty, out refs) > 0)
                        return false;

                // RETURN: TRUE (We can be spanned)
                return true;
            }
        }

        public virtual ModelAxisDirection SupportPosition
        {
            get { return this.ParentAwning.Orientation; }
        }

        public abstract double SupportRearZCoordinate { get; }
        public abstract double SupportFrontZCoordinate { get; }
        public abstract double SupportLeftXCoordinate { get; }
        public abstract double SupportRightXCoordinate { get; }
        public abstract double SupportBottomYCoordinate { get; }
        public abstract double SupportTopYCoordinate { get; }

        public abstract double SupportZSize { get; }
        public abstract double SupportXSize { get; }

        public abstract double SupportOriginZCoordinate { get; }
        public abstract double SupportOriginXCoordinate { get; }

        public virtual Gridline SupportOriginXGridline
        {
            get 
            {
                return (this.ParentAwningFrame != null)
                   ? this.ParentAwningFrame.MullionsGridlineX
                   : null;    
            }
        }

        public virtual Gridline SupportOriginZGridline
        {
            get
            {
                return (this.ParentAwningFrame != null)
                           ? this.ParentAwningFrame.EaveZGridline
                           : null;
            }
        }


        /// <summary>
        /// Gets the parent (supported frame), in this case a reference to the parent awning frame
        /// </summary>
        public ISupportedFrame SupportFrame 
        {
            get { return this.ParentAwningFrame; } 
        }

        #endregion // ISupport Interface


        #region Protected Methods


        /// <summary>
        /// Returns the awning frame to the left or right of this support (based on offset value + or -).
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        protected AwningFrame GetAwningFrameAt(int offset)
        {
            PortalFrame portalFrame = this.GetPortalFrameAt(offset);
            if (portalFrame == null)
                return null;

            return portalFrame.GetAwningFrame(this.ParentAwning.Orientation);
        }


        /// <summary>
        /// Returns the portal frame to the left or right of this support (based on offset value + or -).
        /// </summary>
        /// <param name="offset"></param>
        /// <returns></returns>
        protected PortalFrame GetPortalFrameAt(int offset)
        {
            if (this.ParentAwning == null)
                return null;

            return this.Building.Frames.GetValueAs<PortalFrame>(this.SupportPortalFrame.Index + offset);
        }

        #endregion // Protected Methods


        #region IAnchor Interface

        public abstract double GetAnchorCoordinate(ModelAxisDirection edge);

        public abstract Gridline GetAnchorGridline(ModelAxisDirection edge);

        public event AnchorPositionChangedEventHandler AnchorPositionChanged;

        #endregion IAnchor Interface



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("4A504074-D90C-4820-9397-BBC2F5C0700A");
            public static readonly Guid CMF_SCHEMAID = new Guid("371924BF-56CE-4A76-8AF3-18712D71BC16");

            public const string CMF_CLASSNAME = "AwningSupport"; //"DimensionedComponent.AwningSupport"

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

    }
}
