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
    public sealed class FSInventorySchemaV4 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSInventory", 4, 4);

        #region Constructor

        public FSInventorySchemaV4(bool isActiveVersion)
            : base(Identifier, previousVersionId: FSInventorySchemaV3.Identifier, isActiveVersion: isActiveVersion)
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

            // STEP 2: Apply Updates
                // Update PADoor Parts as per V4 schema
                resultBase.CombineLinked(InitializeEntityType<PADoorPart.EntityType>(status, environment, StorageSchemaInitializeArgs.Instances));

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