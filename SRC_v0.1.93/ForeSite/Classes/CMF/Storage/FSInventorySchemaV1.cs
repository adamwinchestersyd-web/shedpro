using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Floors;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingModel.Conditions;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Attribute = System.Attribute;

// Disable Obselete Warnings - this file is full of obsolute method usages for schema initialisation
// (612: Obsolete without message, 618: Obsolete with message)
#pragma warning disable 612, 618

namespace ForeSite.CMF.Storage
{
    public sealed class FSInventorySchemaV1 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSInventory", 1, 1);

        #region Constructor

        public FSInventorySchemaV1(bool isActiveVersion)
            : base(Identifier, StorageSchemaIdentifier.Empty, isActiveVersion)
        {

        }

        #endregion


        #region StorageSchemaInfo Implementation

        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any additional tables
            return OperationResult.Success;
        }


        protected override OperationResult DoInitialize(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            // STEP 1: Call on default initialiser (to initialise tables / indexes etc)
                OperationResult resultBase = base.DoInitialize(environment, status);
                if (!resultBase.IsSuccess())
                    return resultBase;

            // STEP 2: Initialise Inventory Parts Classes
               InitializeEntityType<Entities.Inventory.Attributes.Attribute.EntityType>(status, environment);
                    InitializeEntityType<MetalFinishType.EntityType>(status, environment);
                    InitializeEntityClass_MetalFinish(status, environment);

                    

                    InitializeEntityType<Part.EntityType>(status, environment);

                        InitializeEntityType<GenericPart.EntityType>(status, environment);

                        InitializeEntityType<LaborPart.EntityType>(status, environment);
                        //InitializeEntityType<ServicePart.EntityType>(status, environment);

                        InitializeEntityType<Fixing.EntityType>(status, environment);
                        Fixing.EntityType.CreateBaseData(status, environment);

                        InitializeEntityType<LinearMetal.EntityType>(status, environment);

                            InitializeEntityType<CSectionSteel.EntityType>(status, environment);
                            CSectionSteel.EntityType.CreateBaseData(status, environment);

                            InitializeEntityType<ZSectionSteel.EntityType>(status, environment);
                            ZSectionSteel.EntityType.CreateBaseData(status, environment);

                            InitializeEntityType<TopHatSteel.EntityType>(status, environment);
                            TopHatSteel.EntityType.CreateBaseData(status, environment);

                            InitializeEntityType<Flashing.EntityType>(status, environment);

                                InitializeEntityType<CFlashing.EntityType>(status, environment);
                                CFlashing.EntityType.CreateBaseData(status, environment);

                                InitializeEntityType<LFlashing.EntityType>(status, environment);
                                LFlashing.EntityType.CreateBaseData(status, environment);


                        InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.SheetMetalEngineering, status, environment);

                        InitializeEntityType<SheetMetal.EntityType>(status, environment);
                        SheetMetal.EntityType.CreateBaseData(status, environment);

                        InitializeEntityType<Bracket.EntityType>(status, environment);
                        Bracket.EntityType.CreateBaseData(status, environment);

                        

                        InitializeEntityType<RadDrivePart.EntityType>(status, environment);

                        InitializeEntityType<OpeningPart.EntityType>(status, environment);
                            InitializeEntityType<FixedOpeningPart.EntityType>(status, environment);
                                InitializeEntityType<PADoorPart.EntityType>(status, environment);
                                InitializeEntityType<WindowPart.EntityType>(status, environment);
                                InitializeEntityType<SlidingGlassDoorPart.EntityType>(status, environment);
                                InitializeEntityType<RadPart.EntityType>(status, environment);

                            InitializeEntityType<FloorPart.EntityType>(status, environment);
                                InitializeEntityType<SlabFloorPart.EntityType>(status, environment);
                                InitializeEntityType<FootingsFloorPart.EntityType>(status, environment);

                        
                        InitializeEntityType<Guttering.EntityType>(status, environment);

                        InitializeEntityType<Downpipe.EntityType>(status, environment);


            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion



        #region Schema Objects Initialisation (to move to EntityType classes)

        private void InitializeEntityClass_MetalFinish(StorageSchemaStatusInfo status, CMFEnvironment environment)
        {
            // STEP 1: Get existing schemata
                // nothing to do


            // STEP 2: Initialise new schemata
                // 2a) Properties ...
                    Property colorProperty = Property.NewProperty(
                        environment,
                        MetalFinish.EntityType.PROPID_Color,
                        environment.Root, MetalFinish.EntityType.PROPNAME_Color,
                        SimplePropertyType.Instance, StringValueType.Instance,
                        PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                          new SimplePropertySettings(environment)
                          {
                              InitialState = ObjectInitState.New,
                              Title = "Colour",
                              Description = "The colour of the finish. This is used when rendering parts that use this finish.",
                              IsUserVisible = true,
                              IsUserEditable = true,
                              IsReadOnly = false,
                              IsOptional = false,
                              IsGroupSettable = true,
                              ValueSettings = null,
                              DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                          },
                        true
                    );

                    Property typeProperty = Property.NewProperty(
                        environment,
                        MetalFinish.EntityType.PROPID_MetalFinishType,
                        environment.Root, MetalFinish.EntityType.PROPNAME_MetalFinishType,
                        SimplePropertyType.Instance, EntityLinkValueType.Instance,
                        PropertyScope.Entity, PropertyStorageType.CMFStorage, "",
                          new SimplePropertySettings(environment)
                          {
                              InitialState = ObjectInitState.New,
                              Title = "Type",
                              Description = "The basic type of finish. This is used to group similarly priced/ordered finishes together (e.g. ZincAlum vs Colourbond).",
                              IsUserVisible = true,
                              IsUserEditable = true,
                              IsReadOnly = false,
                              IsOptional = false,
                              IsGroupSettable = true,
                              ValueSettings = new EntityValueSettings(environment)
                                                  {
                                                      InitialState = ObjectInitState.New,
                                                      AllowedClassName = MetalFinishType.EntityType.CMF_CLASSNAME,
                                                      IsOptional = false
                                                  },
                              DisplaySuggestion = PropertyDisplaySuggestion.ComboBox
                          },
                        true
                    );


                // 2b) Schemata ...
                    Schema metalFinishSchema = Schema.NewSchema(
                        environment,
                        MetalFinish.EntityType.CMF_SCHEMAID,
                        environment.Root, MetalFinish.EntityType.CMF_CLASSNAME,
                        "Metal Finish Properties", "ForeSite metal finish properties.",
                        new Property[]
                            {
                                colorProperty,
                                typeProperty
                            },
                        true
                    );

            // STEP 3: Initialise class
                Class baseClass = environment.Classes[Entities.Inventory.Attributes.Attribute.EntityType.CMF_CLASSID];
                Class.NewClass(
                    MetalFinish.EntityType.CMF_CLASSID,
                    environment.Root, MetalFinish.EntityType.CMF_CLASSNAME,
                    "Metal Finish", "Describes a finish for sheet metal (e.g. a Colorbond colour, or other surface treatment, such as galvanised or Zincalume)",
                    baseClass, typeof(MetalFinish.EntityType),
                    new Schema[]
                        {
                            metalFinishSchema,
                        },
                    true
                    );


            // STEP 4: Create finishes
                InitializeEntityType<MetalFinish.EntityType>(status, environment, StorageSchemaInitializeArgs.Instances);
        }

        #endregion
    }
}

// Restore Obsolete Warnings
// (612: Obsolete without message, 618: Obsolete with message)
#pragma warning restore 612, 618 