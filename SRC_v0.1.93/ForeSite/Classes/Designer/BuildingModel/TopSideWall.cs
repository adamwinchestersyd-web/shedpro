using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;

using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Commanding;

using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.Dimensioning;
using ForeSite.Designer.Commanding;
using Resolv.CMF.Storage;


namespace ForeSite.Designer.BuildingModel
{
    public sealed class TopSideWall : SideWall
    {
        private BarnAwning _barnAwning;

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
        public TopSideWall(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region Properties

        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            base.OnEntityPropertyChanged(e);

            switch (e.Property.Name)
            {
                case Wall.EntityType.PROPNAME_End1Corner:
                case Wall.EntityType.PROPNAME_End2Corner:
                    if (!this.IsBuildingModelReading)
                    {
                        this.RefreshBarnAwning();
                        this.ResyncWithBarnAwning();
                    }
                    break;
            }
        }

        protected override void OnWallCornerPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            base.OnWallCornerPropertyChanged(sender, e);

            switch (e.Property.Name)
            {
                case WallCorner.EntityType.PROPNAME_GridlineX:
                case WallCorner.EntityType.PROPNAME_GridlineZ:
                    if (!sender.IsReading && !this.IsBuildingModelReading)
                    {
                        this.RefreshBarnAwning();
                        this.ResyncWithBarnAwning();
                    }
                    break;
            }
        }


        private void OnBarnAwningPropertyChanged(Entity sender, EntityPropertyChangedArgs e)
        {
            if (e.Entity != sender) 
                return; // Only react to changes from the barn awning itself

            if (sender == null || sender.IsReading) 
                return;

            this.ResyncWithBarnAwning();
        }

        private void OnBarnAwningDeleted(CMFObject sender, EventArgs e)
        {
            this.RefreshBarnAwning();
        }



        public BarnAwning BarnAwning
        {
            get { return _barnAwning; }
            protected set
            {
                if (_barnAwning == value)
                    return;

                // Remove event handler and backpointer from old barn awning
                if (_barnAwning != null)
                {
                    _barnAwning.Deleted -= this.OnBarnAwningDeleted;
                    _barnAwning.EntityPropertyChanged -= this.OnBarnAwningPropertyChanged;
                    _barnAwning.TopSideWall = null;
                }

                _barnAwning = value;

                // Add event handler and backpointer to new barn awning
                if (_barnAwning != null)
                {
                    if (!this.IsBuildingModelReading && (_barnAwning.TopSideWall != null) && (_barnAwning.TopSideWall != this))
                        throw new Exception("BarnAwning already has a top side wall");

                    _barnAwning.Deleted += this.OnBarnAwningDeleted;
                    _barnAwning.EntityPropertyChanged += this.OnBarnAwningPropertyChanged;
                    _barnAwning.TopSideWall = this;
                }
            }
        }



        public override bool IsUserRelocatable
        {
            get { return false; }
        }

        public override bool IsSplittable
        {
            get { return false; }
        }

        public override PlanDisplayMode PlanDisplayMode
        {
            get
            {
                return PlanDisplayMode.Ghosted;
            }
        }


        public override string TitlePrefix
        {
            get { return "Top SideWall Section"; }
        }


        #endregion


        //TODO: better name
        private void ResyncWithBarnAwning()
        {
            // STEP 1: Abort if objects not property initialised, or if reading data from storage
                if (this.IsBuildingModelReading) 
                    return;

                if ((this.BarnAwning == null) || (this.BarnAwning.Building == null)) 
                    return;

            // STEP 2: Sync Properties
                // 2a) Bottom Height 
                    this.BottomHeight = BarnAwning.RoofApexHeight;

                // 2b) Check if this wall is still lined up with the barn awning
                    this.AlignToBarnAwning(WallEnd.End1);
                    this.AlignToBarnAwning(WallEnd.End2);
        }

        private void AlignToBarnAwning(WallEnd end)
        {
            if (Building == null || this.BarnAwning == null)
                return;

            if (end == WallEnd.NONE)
                throw new ArgumentOutOfRangeException("end");

            Gridline axisGridline = end == WallEnd.End1 ? this.End1WallCorner.GridlineX : this.End2WallCorner.GridlineX;
            Gridline zGridline = end == WallEnd.End1 ? this.End1WallCorner.GridlineZ : this.End2WallCorner.GridlineZ;
            Gridline barnAwningEndGridline = end == WallEnd.End1 ? BarnAwning.GridlineLeft : BarnAwning.GridlineRight;
            Gridline barnAwningZGridline = BarnAwning.GridlineInner;

            if (barnAwningEndGridline == axisGridline && barnAwningZGridline == zGridline) return;

            //Check if there is an existing wall corner on the new crossing
            string cornerKey = WallCorner.GetKey(barnAwningEndGridline, barnAwningZGridline);
            Object wallCorner = null;
            if (!Building.WallCorners.TryGetValue(cornerKey, out wallCorner))
            {
                Command command = new WallCornerCreateCommand("Create and add new WallCorner",
                                                              "Create and add new WallCorner for wall end",
                                                              Building,
                                                              barnAwningEndGridline.Name,
                                                              barnAwningZGridline.Name,
                                                              true,
                                                              PropertySetArgs.SystemSpecifiedValue);

                OperationResult result = command.Execute();
                if (!result.IsSuccess())
                    throw new Exception("Failed to create new wall corner");

                wallCorner = ((WallCornerCreateCommand)command).ResultWallCorner;
                if (wallCorner == null)
                    throw new Exception("Can not get valid reference to WallCorner");
            }
            else
            {
                ((WallCorner) wallCorner).IsMergable = true;
            }

            //Assign new wall corner for this wall
            SetWallCorner(end, (WallCorner)wallCorner);
        }

        //When End1 / End2 is set, the TopSideWall will attempt to find a barn awning that it 'seals' and
        //set it in Property
        private void RefreshBarnAwning()
        {
            if (this.End1WallCorner == null || this.End2WallCorner == null)
            {
                this.BarnAwning = null;
                return;
            }

            Building bld = End1WallCorner.Building;
            foreach (BarnAwning awning in bld.Awnings.GetValuesEntitiesAs<BarnAwning>())
            {
                if(awning.GridlineLeft == End1Gridline
                   && awning.GridlineRight == End2Gridline
                   && awning.GridlineInner == AxisGridline)
                {
                    this.BarnAwning = awning;
                    return;
                }
            }

            // No barn awning found
            this.BarnAwning = null;
        }


        #region Component Deletion

        protected override bool DoGetIsThisRemovable()
        {
            return false;
        }

        protected override IList<Component> DoGetRemovalCascadedTargets()
        {
            return null;
        }

        protected override Resolv.CMF.Commanding.Command DoGetThisRemovalCommand()
        {
            return null;
        }

        #endregion // Component Deletion


        #region Validation

        public override void Validate(Validator Validator, ValidationMessageCollection Messages)
        {
            Validator.ValidateTopSideWall(this, Messages);
        }

        #endregion



        #region CMF Methods

        protected override bool DoTryGetClrPropertyValue(string clrPropertyName, out object value)
        {
            switch (clrPropertyName)
            {
                case "BarnAwning":
                    value = this.BarnAwning;
                    return true;

                default:
                    return base.DoTryGetClrPropertyValue(clrPropertyName, out value);
            }
        }

        protected override bool DoTrySetClrPropertyValue(string clrPropertyName, object value)
        {
            switch (clrPropertyName)
            {
                default:
                    return base.DoTrySetClrPropertyValue(clrPropertyName, value);
            }
        }


        #endregion 
        


        #region CMFType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("7144CB16-5787-4AAD-808D-43AE58E67499");
            public static readonly Guid CMF_SCHEMAID = new Guid("AE194884-86C8-42E8-87CE-AD25ACC7A4BF");

            public const string CMF_CLASSNAME = "TopSideWall";

            public const string PROPNAME_BarnAwning = "TopSideWall.BarnAwning";
            public static readonly Guid PROPID_BarnAwning = new Guid("90CE7979-F7FF-40A5-97C4-B4E43E05B7CE");

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new TopSideWall(environment, args);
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