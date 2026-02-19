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
    public class SlidingGlassDoor : OpeningFixed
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
        public SlidingGlassDoor(CMFEnvironment environment, EntityInitArgs args = null) 
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {
        }

        #endregion // Constructors


        #region CMF Properties

        #endregion // CMF Properties



        #region Building Validation

        public override void Validate(Validator validator, ValidationMessageCollection messages)
        {
            validator.ValidateOpeningSlidingGlassDoor(this, messages);
        }

        #endregion // Building Validation



        #region CMF Methods

        #endregion // CMF Methods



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
                    ? wallSheet.WindowSideFlashingPart
                    : this.Environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_WE);
            }
        }

        protected override int DoGetOpeningIndex()
        {
            IList<SlidingGlassDoor> openings = Opening.FindOpenings<SlidingGlassDoor>(this.Building);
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

        public override LinearMetal JambMaterial
        {
            get
            {
                return this.Environment.GetEntityAs<LinearMetal>(LFlashing.EntityType.ENTITYID_PADoorJamb);
            }
        }

        #endregion // Opening Implementation



        #region ViewModel Generation

        protected override void AppendModelPlanesForOrtho_SupportHorizontalFraming(GeometryType geometryType, ModelPlaneCollection planes, DrawingController drawingController, DrawingLayer layer)
        {
            // STEP 1: Call on base functionality
                base.AppendModelPlanesForOrtho_SupportHorizontalFraming(geometryType, planes, drawingController, layer);

            // STEP 2: Append Door Header
                var building = this.Building;
                var parentWallSpan = this.ParentWallSpan;
                if (building == null || parentWallSpan == null)
                    return;

                var bounds = this.GetBounds(WallBoundsType.OpeningPart);
                var origin = new ModelPoint(
                    parentWallSpan.Axis,
                    (parentWallSpan.Axis == ModelAxis.X) ? bounds.HMax : bounds.HMin,
                    bounds.YMax + building.GirtBreadth / 2.0,
                    parentWallSpan.InnerCoordinate
                );

                var headerPlanes = ModelShapes.BuildTopHatSection(this, layer, origin, bounds.HMax - bounds.HMin, building.GirtMaterial, Colors.LightGray);

                if (parentWallSpan.Axis == ModelAxis.X)
                {
                    ModelPlane.RotateOnAxis(headerPlanes, origin, ModelAxis.Y, 90);
                }

                // APPEND: Door Header Planes
                planes.Add(headerPlanes);
        }

        #endregion // ViewModel Generation



        #endregion // Instance Members





        #region EntityType Implementation

        public new class EntityType : EntityTypeBase
        {
            #region Property Name Constants

            public static readonly Guid CMF_CLASSID = new Guid("4D28D30B-AB69-4A07-8BD2-FA7096843F94");
            //public static readonly Guid CMF_SCHEMAID = new Guid("83D4153B-45D6-457C-A186-247466B49536");

            public static readonly string CMF_CLASSNAME = "Opening.SlidingGlassDoor";
            public static readonly string CMF_SCHEMANAME = CMF_CLASSNAME;

            #endregion

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


			protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
			{
                return new SlidingGlassDoor(environment, args);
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
				return OperationResult.Success | OperationResult.DataChanged;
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

                        Title = "Sliding Glass Door",
                        Description = "Sliding Aluminium-Framed Door",
                        EntityTypeClass = typeof(SlidingGlassDoor.EntityType),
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

                    SimplePropertySettings openingFinishSettings = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_CLASSID, Building.EntityType.PROPID_OpeningFinish);
                    openingFinishSettings.Title = "Door Frame Finish";
                    openingFinishSettings.Description = "Specifies the type/colour of metal finish to be used on the sliding glass door frame itself";
                    openingFinishSettings.Save(recursiveSaveArgs);

				// RETURN: SUCCESS
				return OperationResult.Success | OperationResult.DataChanged;
			}

			protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
			{
				// STEP 1: Create new objects
				// RETURN: SUCCESS
				return OperationResult.Success;
			}

			#endregion // Entity Storage Initialisation
        }

        #endregion // EntityType Implementation
    }
}

