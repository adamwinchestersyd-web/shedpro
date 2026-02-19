using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Commanding;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;

using ForeSite.Designer.ViewModel;
using ForeSite.Designer.Drawing;
using Resolv.CMF.Storage;


namespace ForeSite.Designer.BuildingModel
{
    /// <summary>
    /// Personal Access Door component
    /// </summary>
    public sealed class PADoor : OpeningFixed
    {
        #region Instance Members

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
        public PADoor(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region CMF Properties


        /// <summary>
        /// Side (Left / Right) that door is hinged from
        /// </summary>
        public OpeningSide HingeSide { get; set; }

        #endregion // CMF Properties


        #region Public Properties and Methods


        /// <summary>
        /// Returns the OpeningEnd that should have the hinge
        /// </summary>
        public WallEnd HingeEnd 
        { 
            get
            {
                var faceDirection = this.FaceDirection;
                if (faceDirection == ModelAxisDirection.NONE) return WallEnd.NONE;

                return this.HingeSide.GetOpeningEnd(faceDirection);
            }
        }



        #endregion


        #region Building Validation

        public override void Validate(Validator validator, ValidationMessageCollection messages)
        {
            validator.ValidateOpeningPADoor(this, messages);
        }

        #endregion // Building Validation


        #region Opening Implementation

        public override AutomaticYModeModel AutomaticYModeModel
        {
            get { return AutomaticYModeModel.FloorAligned; }
        }

        public override bool AutomaticYTriesToAvoidGirts
        {
            get { return false; }
        }

        public override ModelSpan AutomaticYRange
        {
            get
            {
                return new ModelSpan(
                    ModelAxis.Y,
                    this.Building.GroundPlaneMinY,
                    this.Building.GetHeightAtRafterBottom(0.0) - this.Height
                );
            }
        }

        public override bool HasFullHeightJambs
        {
            get { return false; }
        }

        public override Flashing SideFlashingType
        {
            get
            {
                var wallSheet = this.ParentWall.SheetingProfile;
                return (wallSheet != null)
                    ? wallSheet.PADoorSideFlashingPart
                    : this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_DS);
            }
        }

        protected override OpeningArgs DoNewCreateArgs()
        {
            return new OpeningPADoorCreateCommandArgs(this.Building);
        }

        public override ModelPoint GetLabelCenterPoint(ModelAxisDirection viewDirection)
        {
            var result = this.GetCenterPoint(WallBoundsType.Sheeting);

            if (this.ParentWall != null)
            {
                var coordinate = (viewDirection == ModelAxisDirection.Top)
                                     ? this.ParentWall.InnerCoordinate
                                     : this.ParentWall.OuterCoordinate;

                switch (this.Axis)
                {
                    case ModelAxis.Z:
                        result.X = coordinate;
                        break;
                    case ModelAxis.X:
                        result.Y = coordinate;
                        break;
                }
            }

            return result;
        }

        public override ModelAxisDirection GetLabelHangDirection(ModelAxisDirection viewDirection)
        {
            if (viewDirection != ModelAxisDirection.Top)
                return ModelAxisDirection.ALL;

            // Plan / top-down view
            return this.FaceDirection.AtHorizontalAngle(180);
        }

        public override string Label
        {
            get { return "P.A. Door"; }
        }

        protected override bool IsSupportBisectableDefault
        {
            get { return true; }
        }

        protected override int DoGetOpeningIndex()
        {
            IList<PADoor> openings = Opening.FindOpenings<PADoor>(this.Building);
            int result = openings.IndexOf(this);

            return (result >= 0) ? result : openings.Count;
        }

        public override bool ExcludesSheeting
        {
            get { return false; }
        }

        public override LinearMetal JambMaterial
        {
            get
            {
                return this.Environment.GetEntityAs<LinearMetal>(LFlashing.EntityType.ENTITYID_PADoorJamb);
            }
        }

        #endregion // Opening Implementation



        protected override OperationResult DoInitializeNew(CMFObjectInitArgs args)
        {
			// STEP 1: Delegate to base functionality and ABORT if unsuccessful
				var result = base.DoInitializeNew(args);
				if (!result.IsSuccess())
					return result;

			// STEP 2: Perform class-specific initialisation
                this.HingeSide = OpeningSide.Left;

			// RETURN: Union of base result and this result
			return result | OperationResult.DataChanged;

        }



        #region ViewModel Generation

        #endregion

        #endregion // Instance Members

        #region EntityType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("76E0FAD1-0C8A-49D2-B9F0-6597A56492CB");
            public static readonly Guid CMF_SCHEMAID = new Guid("C463991E-4502-4123-8AB4-19AF228A890A");

            public static readonly Guid PROPID_HingeSide = new Guid("A346876F-AFEA-4602-9217-F4EE3818BE23");
            public static readonly string PROPNAME_HingeSide = "PADoor.HingeSide";




            public const string CMF_CLASSNAME = "Opening.PADoor";

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new PADoor(environment, args);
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

        #endregion // EntityType Implementation
    }
}
