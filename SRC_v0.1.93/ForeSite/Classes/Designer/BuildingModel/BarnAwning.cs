using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using ForeSite.Designer.Commanding;
using Resolv.CMF;
using Resolv.CMF.Commanding;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.BuildingValidation;
using Resolv.CMF.Storage;


namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// Defines behaviour for fixed-size openings
    /// </summary>
    public class BarnAwning : Awning
    {
        private int _roofbaseHeight; //(ie, the actual 'height' of the awning)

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
        public BarnAwning(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors



        #region Awning Implementation

        protected override string TitleBase
        {
            get { return "Barn Awning"; }
        }

        public override double RafterInsideCenterZCoordinate
        {
            get
            {
                // Begin at edge of column (inset from eave purlin)
                return ((this.Building.Width / 2.0) - this.Building.GirtDepth + (this.RafterProfileZDelta / 2.0)) * (double)this.Orientation.GetAxisIncrement();
            }
        }
        public override double RafterInsideCenterYCoordinate
        {
            get { return this.RoofApexHeight - (this.RafterProfileYDelta / 2); }
        }

        #endregion // Awning Implementation


        #region CMF Properties

        public override int RoofApexHeight
        {
            get { return RoofBaseHeight + RoofApexAdditionalHeight; }
        }

        public override int RoofBaseHeight
        {
            get { return _roofbaseHeight; }
            set { _roofbaseHeight = value; }
        }

        public override bool ObfuscatesShedGutter
        {
            get { return false; }
        }

        public TopSideWall TopSideWall { get; set; }

        public override AwningRafterAttachmentLocation RafterAttachmentType
        {
            get { return AwningRafterAttachmentLocation.Column; }
        }

        #endregion



        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidateBarnAwning(this, Messages);
        }

        #endregion



        #region IGridlineCoordinateSource interface

        public override double GetCoordinate(Gridline gridline)
        {
            processCommonGridlineRequest(gridline);

            if (gridline == GridlineEave)
                return RoofBaseHeight;
            else if (gridline == GridlineApex)
                return RoofApexHeight;
            else
                throw new Exception("Requested gridline not found, no coordinate can be found via IGridlineCoordinateSource");
        }

        public override PropertySetResult SetCoordinate(Gridline gridline, double coordinate, PropertySetArgs propertySetArgs)
        {
            processCommonGridlineRequest(gridline);

            PropertySetResult propSetResult;

            if (gridline == GridlineEave)
                propSetResult = SetSimplePropertyValue(EntityType.PROPNAME_RoofBaseHeight, (int)(coordinate), propertySetArgs);
            else if (gridline == GridlineApex)
                throw new Exception("Invalid Request. BarnAwning's ApexGridline Coordinate can not be set.");
                
            else
                throw new Exception("Requested gridline not found, no coordinate can be found via IGridlineCoordinateSource");

            return propSetResult;
        }

        #endregion

        //TODO: Find a way to prevent new gridlines being created and addded if an exisiting one is already in place 
        //(mostly due to loading exisiting design)
        protected override void InitializeComponentSourceGridlines(Grid grid)
        {
            PropertySetArgs propSetArgs = PropertySetArgs.BypassValidation | PropertySetArgs.SystemSpecifiedValue | PropertySetArgs.SuppressChangeNotifications;

            base.InitializeComponentSourceGridlines(grid);

            Gridline gridline;

            if (this.GridlineEave == null)
            {
                gridline = new BoundGridline(this.Environment.Root, ModelAxis.Y, GridlinePositionMode.Relative, _gridlineBottom, this);
                this.SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineEave, gridline, propSetArgs);
                grid.RegisterGridline(gridline);
            }
            ((BoundGridline)GridlineEave).CoordinateSourceWatchedProperty = EntityType.PROPNAME_RoofBaseHeight;

            if (this.GridlineApex == null)
            {
                gridline = new BoundGridline(this.Environment.Root, ModelAxis.Y, GridlinePositionMode.Relative, _gridlineEave, this);
                this.SetSimplePropertyValue(Awning.EntityType.PROPNAME_GridlineApex, gridline, propSetArgs);
                grid.RegisterGridline(gridline);
            }
            ((BoundGridline)GridlineApex).CoordinateSourceWatchedProperty = EntityType.PROPNAME_RoofBaseHeight;
        }


        protected override void OnComponentAdded(Building building)
        {
            base.OnComponentAdded(building);
            
            //Create top side wall
            if(this.TopSideWall == null)
            {
                Command command = new WallCreateSequenceCommand("Create TopSideWall",
                                                                "Create TopSide Wall above Barn Awning", Building,
                                                                this.LeftFrameIndex, this.RightFrameIndex,
                                                                this.GridlineInner.Name,
                                                                this.GridlineInner.Name, 
                                                                0, 0, null, this.RoofApexHeight,
                                                                Building.Environment.Classes[TopSideWall.EntityType.CMF_CLASSID],
                                                                this.Orientation, WallAlignment.UNSPECIFIED, true,
                                                                PropertySetArgs.SystemSpecifiedValue);
                OperationResult result = command.Execute();
                if ((result & OperationResult.Success) != OperationResult.Success)
                    throw new Exception("Failed to create Top Side Wall");
            }
        }

        protected override void OnComponentRemoved(Building building)
        {
            base.OnComponentRemoved(building);
            
            //Remove the TopSideWall from Building
            if(TopSideWall != null)
            {
                Command command = new WallRemoveCommand("RemoveTopSideWall", "Remove Top Side Wall for Barn Awning", building, TopSideWall.Name, PropertySetArgs.SystemSpecifiedValue);
                OperationResult result = command.Execute();
                if((result & OperationResult.Success) != OperationResult.Success)
                    throw new Exception("Failed to remove top[ side wall");
            }
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            if (e.Property != null && !this.IsReading)
            {
                switch (e.Property.Name)
                {
                    case BarnAwning.EntityType.PROPNAME_RoofBaseHeight:
                        this.OnWallParentStructureBoundsChanged();
                        break;
                }
            }

            base.OnEntityPropertyChanged(e);
        }


        #region Dimensioning Methods

        public override DimensionBase GetDimensionInstance(string name, DrawingController controller)
        {
            DimensionBase dim = null;
            Grid grid = Building.Grid;

            switch (name.ToLower())
            {
                case "lengthgrapple":
                    dim = new GridlineGrapple(GridlineLeft, GridlineRight, DimensionEndType.Movable, DimensionEndType.Movable, ModelAxis.X, "LengthGrapple", this);

                    int snapStartIdx = 0;
                    int snapEndIdx = Building.Frames.Count - 1;

                    Awning left = GetNextAwningLeft();
                    Awning right = GetNextAwningRight();

                    if (left != null)
                    {
                        if (left.Width == Width && left.RoofApexHeight == RoofApexHeight && left.GetType() == this.GetType())
                            snapStartIdx = left.RightFrameIndex;
                        else
                            snapStartIdx = left.RightFrameIndex + 1;
                    }
                    if (right != null)
                    {
                        if (right.Width == Width && right.RoofApexHeight == RoofApexHeight && right.GetType() == this.GetType())
                            snapEndIdx = right.LeftFrameIndex;
                        else
                            snapEndIdx = right.LeftFrameIndex - 1;
                    }

                    List<Gridline> stops = new List<Gridline>();
                    for (int i = snapStartIdx; i <= snapEndIdx; i++)
                        stops.Add((Building.Frames[i] as PortalFrame).GridlineX);

                    ((GridlineGrapple)dim).GridlineStops = stops;
                    dim.SizingMode = DimensionSizingMode.GridlineStopsOnly | DimensionSizingMode.Draggable;

                    return dim;

                default:
                    return base.GetDimensionInstance(name, controller);
            }
        }

        //This should be deprecated
        /*public override PropertySetResult SetDimensionLength(string name, double length, double lengthDistribution, PropertySetArgs propertySetArgs)
        {
            Building bld = GetParentBuilding();    // Will throw error if reference cannot be obtained
            Awning awningNext = null;

            PropertySetResult propSetResult;
            switch (name.ToLower())
            {
                case "width":
                    propSetResult = SetSimplePropertyValue(PROP_Width, (int)length, propertySetArgs);
                    break;

                case "apexheight":
                    //YINGZ: MAY NEED TO TEST IF WE ARE IN THE AWNING TOOL - should not be allowed in the awning tool
                    //but allow this change in pointer tool mode and let the results filter through to the validator...

                    // DanielS: DO NOT put that kind of test here. It is up to the awning tool to decide what 
                    // dimensions to show / make editable. To put that kind of logic here would be the very WORST 
                    // kind of design!
                    if(GetNeighbourAwningLeft() != null || GetNeighbourAwningRight() != null)
                        throw new Exception(String.Format("BarnAwning '{0}' dimension can not differ from it's neighbour", name));
                    propSetResult = SetSimplePropertyValue(BarnAwning.PROP_RoofBaseHeight, (int)length, propertySetArgs);
                    break;

                case "widthadditive":
                    awningNext = this.GetNextAwningIn();

                    // Get "inner" z Coordinate
                    if (awningNext == null)
                        propSetResult = SetSimplePropertyValue(PROP_Width, (int)length, propertySetArgs);
                    else
                        propSetResult = SetSimplePropertyValue(PROP_Width, (int)(awningNext.Width + length), propertySetArgs);
                    break;

                case "heightadditive":
                case "height":
                    throw new Exception(String.Format("'{0}' dimension is read only", name));
                    break;

                case "leftdistribution":
                case "rightdistribution":
                case "length":
                    throw new Exception(String.Format("BarnAwning '{0}' dimension is not implemented yet", name));
                    break;

                default:
                    throw new ArgumentException(String.Format("No such dimension name '{0}'", name), "name");
            }

            return propSetResult;
        }*/

        public override void AppendDimensions(Dimensioner dimensioner, DimensionBuildEventArgs e)
        {
            dimensioner.DimensionBarnAwning(this, e);
        }

        #endregion



        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "RoofBaseHeight":
                    value = this.RoofBaseHeight;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                case "RoofBaseHeight":
                    this.RoofBaseHeight = (int)value;
                    return true;

                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }

        #endregion



        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {                    
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("90CC83DC-9E54-4E4E-ADD6-6AB32720A285");
            public static readonly Guid CMF_SCHEMAID = new Guid("FA6D74FD-D457-4864-98FA-3700F2973945");

            public const string CMF_CLASSNAME = "BarnAwning"; //"DimensionedComponent.BarnAwning"

            public const string PROPNAME_RoofBaseHeight = "BarnAwning.RoofBaseHeight";
            public const string PROPNAME_TopSideWall = "BarnAwning.TopSideWall";

            public static readonly Guid PROPID_RoofBaseHeight = new Guid("7FCB70ED-C7F5-414F-846C-C924A4222987");
            public static readonly Guid PROPID_TopSideWall = new Guid("91C15EF0-6C24-4585-85F5-63217C601281");
        
            #endregion


            public EntityType(CMFSystem system)
                : base(system)
            {
            }



            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
		    {
                return new BarnAwning(environment, args);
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



        #region IWallParentStructure Implementation

        // Currently implemented at base Awning class

        #endregion



        #region Awning Overrides

        public override AwningFrame NewAwningFrame()
        {
            return new BarnAwningFrame(this.Environment);
        }

        #endregion  // Awning Overrides

    }
}
