using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Media;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingValidation;
using ForeSite.Designer.Commanding;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;


namespace ForeSite.Designer.BuildingModel
{

    /// <summary>
    /// Personal Access Door component
    /// </summary>
    public class Window : OpeningFixed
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
        public Window(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region CMF Properties



        #endregion // CMF Properties







        #region Building Validation

        public override void Validate(Validator validator, ValidationMessageCollection messages)
        {
            validator.ValidateOpeningWindow(this, messages);
        }

        #endregion // Building Validation





        #region CMF Methods



        #endregion // CMF Methods





        #region Opening Implementation

        public override AutomaticYModeModel AutomaticYModeModel
        {
            get { return AutomaticYModeModel.HeadHeightAligned; }
        }

        public override bool AutomaticYTriesToAvoidGirts
        {
            get { return true; }
        }

        public override ModelSpan AutomaticYRange
        {
            get
            {
                return new ModelSpan(
                    ModelAxis.Y,
                    this.Building.WindowDefaultHeadHeightMin - this.Height,
                    this.Building.WindowDefaultHeadHeightMax - this.Height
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
                    ? wallSheet.WindowSideFlashingPart
                    : this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_WE);
            }
        }

        protected override int DoGetOpeningIndex()
        {
            IList<Window> openings = Opening.FindOpenings<Window>(this.Building);
            int result = openings.IndexOf(this);

            return (result >= 0) ? result : openings.Count;
        }


        protected override bool IsSupportBisectableDefault
        {
            get { return true; }
        }


        protected override OpeningArgs DoNewCreateArgs()
        {
            return new OpeningWindowCreateCommandArgs(this.Building);
        }

        public override bool ExcludesSheeting
        {
            get { return false; }
        }

        #endregion // Opening Implementation


        #region ViewModel Generation

        #endregion // ViewModel Generation

        #endregion // Instance Members





        #region EntityType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("CE1AA8A5-F22B-4D2A-ABB3-F9A6BDB727F6");
            public static readonly Guid CMF_SCHEMAID = new Guid("DD3FCC15-15E2-4D69-84DF-D2A20DF0B450");

            public static readonly string CMF_CLASSNAME = "Opening.Window";
            public static readonly string CMF_SCHEMANAME = CMF_CLASSNAME;

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new Window(environment, args);
			}

			protected override string DoGetDefaultClassName()
			{
				return CMF_CLASSNAME;
			}


			#region Entity Storage Initialisation

			protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
                    

                // RETURN: SUCCESS
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects


				// RETURN: SUCCESS
				return OperationResult.Success;
			}

			protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_CLASSID,
                        Domain = environment.Root,
                        Name = CMF_CLASSNAME,
                        InitialState = ObjectInitState.New,

                        BaseId = OpeningFixed.EntityType.CMF_CLASSID,

                        Title = "Window",
                        Description = "Sliding Aluminium-Framed Window",
                        EntityTypeClass = typeof(Window.EntityType),
                        IsAbstract = false,

                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

				// RETURN: SUCCESS
				return OperationResult.Success | OperationResult.DataChanged;
			}


			protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects

                // STEP 2: Override base class property settings
                    var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };

                    // 2a) YMode Override
                        //SimplePropertySettings yModeSettings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_CLASSID, Opening.EntityType.PROPID_YMode);

                    // 2b) OpeningFinish Override
                        SimplePropertySettings openingFinishSettings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_CLASSID, Building.EntityType.PROPID_OpeningFinish);
                        openingFinishSettings.Title = "Window Frame Finish";
                        openingFinishSettings.Description = "Specifies the type/colour of metal finish to be used on the window frame itself";
                        openingFinishSettings.Save(recursiveSaveArgs);

				// RETURN: SUCCESS
				return OperationResult.Success | OperationResult.DataChanged;
			}

			protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
                    ValueSettings.SetClassValueSettings(
                        environment,
                        Window.EntityType.CMF_CLASSID,
                        Opening.EntityType.PROPID_YMode,
                        new EnumValueSettings(environment)
                        {
                            InitialState = ObjectInitState.New,
                            ValuesList = new NamedValue<int>[]
                            {
                                new NamedValue<int>(
                                        (int)BuildingRadDefaultHeightMode.AutomaticSize, 
                                        "Automatic", 
                                        "Window head height will be automatically set within allowable range (specified at the building level) to fit window between consecutive wall girts wherever possible."
                                ), 
                                new NamedValue<int>(
                                        (int)BuildingRadDefaultHeightMode.SpecifiedSize, 
                                        "Specified Height", 
                                        "Window head height will be fixed at the specified height. If the window conflicts with wall girts then a validation error will be flagged."
                                ), 
                            },
                            DefaultValueNative = (int)BuildingRadDefaultHeightMode.AutomaticSize
                        }
                    );

				// RETURN: SUCCESS
				return OperationResult.Success | OperationResult.DataChanged;
			}

			#endregion // Entity Storage Initialisation
        }

        #endregion // EntityType Implementation
    }
}

