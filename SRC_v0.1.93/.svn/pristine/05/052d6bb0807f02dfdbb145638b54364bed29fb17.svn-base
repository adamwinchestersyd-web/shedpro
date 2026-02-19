using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.MaterialList.PartUsageQuantities;
using ForeSite.Designer.WindCode;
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
    public sealed class FSEngineeringSchemaV2 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier(FSEngineeringSchema.SchemaName, 2, 2);
        //public static readonly StorageSchemaIdentifier PreviousVersionIdentifier = new StorageSchemaIdentifier(FSEngineeringSchema.SchemaName, 1, 1);


        #region Constructor

        public FSEngineeringSchemaV2(bool isActiveVersion)
            : base(Identifier, StorageSchemaIdentifier.Empty, isActiveVersion)
        {
        }

        #endregion


        #region StorageSchemaInfo Implementation

        protected override StorageSchemaStatusInfo DoGetStatus(CMFEnvironment environment)
        {
            StorageSchemaStatusInfo result = base.DoGetStatus(environment);
            return FSEngineeringSchema.GetSchemaStatus(environment, result);        // Further process loaded status information to deduce versions prior to version 3
        }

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
                // STEP 2: Initialise entity classes


                // Initialise Condition schemata
                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.BuildingBaySizeCondition, status, environment);
                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.BuildingSpanCondition, status, environment);
                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.BuildingHeightCondition, status, environment);
                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.BuildingRoofPitchCondition, status, environment);
                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.AwningSpanCondition, status, environment);
                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.LinearMetalProfileCondition, status, environment);
                InitializeSchema(new ForeSite.Designer.WindCode.CMFSchema.LinearMetalProfileDepthCondition(), status, environment);
                InitializeSchema(new ForeSite.Designer.WindCode.CMFSchema.MullionAlignmentCondition(), status, environment);
                InitializeSchema(new ForeSite.Designer.WindCode.CMFSchema.WallAlignmentCondition(), status, environment);

                // Initialise common WindCode properties/schemata etc
                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.ConditionalBoolean, status, environment);
                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.ConditionalPart, status, environment);
                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.ConditionalFloat, status, environment);
                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.ConditionalInteger, status, environment);

                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.LateralBracingSpecification, status, environment);

                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.FootingSpecificationBaseProperties, status, environment);
                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.MassFootingSpecification, status, environment);
                InitializeSchema(ForeSite.Designer.WindCode.SchemaObjects.BoredPierFootingSpecification, status, environment);


                // Condition-Derived classes

                // UprightProfileCondition-derived classes
                InitializeEntityType(typeof(UprightProfileCondition.EntityType), status, environment);

                // UprightProfileDepthCondition-derived classes
                InitializeEntityType(typeof(UprightProfileDepthCondition.EntityType), status, environment);

                // BuildingSpanCondition-Derived Classes
                InitializeEntityType(typeof(BuildingSpanCondition.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingSpanAndHeightCondition.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingSpanAndHeightConditionalPart.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingApexTieSchedule.EntityType), status, environment);
                InitializeEntityType(typeof(BuildingKneeBraceSchedule.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingSpanConditionalPart.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingColumnAndRafterSchedule.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingRakingBeamSchedule.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingBaySizeMaxSchedule.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingPurlinAndGirtLateralBracingSchedule.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingRafterLateralBracingSchedule.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingBoredPierFootingSchedule.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingMassFootingSchedule.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingEngineeringClassCondition.EntityType), status, environment);

                // Building Condition classes
                InitializeEntityType(typeof(BuildingVolumeCondition.EntityType), status, environment);
                //InitializeEntityType(typeof(BuildingAreaCondition.EntityType), status, environment);

                // BuildingHeightCondition-derived classes
                InitializeEntityType(typeof(BuildingHeightCondition.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingColumnLateralBracingSchedule.EntityType), status, environment);

                // BuildingRoofPitchCondition-derived classes
                InitializeEntityType(typeof(BuildingRoofPitchCondition.EntityType), status, environment);

                // BuildingColumnProfileCondition-derived classes
                InitializeEntityType(typeof(BuildingColumnProfileCondition.EntityType), status, environment);

                // BuildingColumnProfileDepthCondition-derived classes
                InitializeEntityType(typeof(BuildingColumnProfileDepthCondition.EntityType), status, environment);

                // BuildingRafterProfileCondition-derived classes
                InitializeEntityType(typeof(BuildingRafterProfileCondition.EntityType), status, environment);

                // BuildingRafterProfileDepthCondition-derived classes
                InitializeEntityType(typeof(BuildingRafterProfileDepthCondition.EntityType), status, environment);

                // BuildingMullionProfileCondition-derived classes
                InitializeEntityType(typeof(BuildingMullionProfileCondition.EntityType), status, environment);

                // BuildingMullionProfileDepthCondition-derived classes
                InitializeEntityType(typeof(BuildingMullionProfileDepthCondition.EntityType), status, environment);

                // BuildingMullionProfileCondition-derived classes
                InitializeEntityType(typeof(BuildingMullionHeightMaxCondition.EntityType), status, environment);

                InitializeEntityType(typeof(BuildingMullionSchedule.EntityType), status, environment);

                // AwningColumnAndRafterProfileCondition-derived classes
                InitializeEntityType(typeof(AwningColumnAndRafterProfileCondition.EntityType), status, environment);

                // AwningColumnAndRafterProfileDepthCondition-derived classes
                InitializeEntityType(typeof(AwningColumnAndRafterProfileDepthCondition.EntityType), status, environment);

                // MullionAlignmentCondition-derived classes
                InitializeEntityType(typeof(MullionAlignmentCondition.EntityType), status, environment);

                // BuildingGirtProfileCondition-derived classes
                InitializeEntityType(typeof(BuildingGirtProfileCondition.EntityType), status, environment);

                // GirtAlignmentCondition-derived classes
                InitializeEntityType(typeof(GirtAlignmentCondition.EntityType), status, environment);

                // AwningSpanCondition-Derived Classes
                InitializeEntityType(typeof(Designer.WindCode.AwningSpanCondition.EntityType), status, environment);

                InitializeEntityType(typeof(Designer.WindCode.AwningSpanConditionalPart.EntityType), status, environment);

                InitializeEntityType(typeof(Designer.WindCode.AwningColumnAndRafterSchedule.EntityType), status, environment);

                InitializeEntityType(typeof(Designer.WindCode.AwningPurlinSchedule.EntityType), status, environment);

                InitializeEntityType(typeof(Designer.WindCode.AwningRakingBeamSchedule.EntityType), status, environment);

                InitializeEntityType(typeof(Designer.WindCode.AwningFootingSchedule.EntityType), status, environment);

                // Other Conditions
                InitializeEntityType(typeof(DesignSlabAreaCondition.EntityType), status, environment);

                // Supplier Part Variation Conditions
                InitializeEntityType<RadWidthCondition.EntityType>(status, environment);
                InitializeEntityType<RadHeightCondition.EntityType>(status, environment);
                InitializeEntityType<OpeningPartIncludedCondition.EntityType>(status, environment);
                InitializeEntityType<MetalFinishTypeCondition.EntityType>(status, environment);
                InitializeEntityType<MetalFinishCondition.EntityType>(status, environment);

                // PartQuantity-Derived Classes
                InitializeEntityType(typeof(PartQuantity.EntityType), status, environment);

                InitializeEntityType(typeof(PartUsageQuantity.EntityType), status, environment);
                    InitializeEntityType(typeof(BuildingVolumeQuantity.EntityType), status, environment);
                    InitializeEntityType(typeof(BuildingAreaQuantity.EntityType), status, environment);
                    InitializeEntityType(typeof(AwningLengthQuantity.EntityType), status, environment);
                    InitializeEntityType(typeof(RakingBeamLengthQuantity.EntityType), status, environment);
                    InitializeEntityType(typeof(WallSpanAreaQuantity.EntityType), status, environment);

                InitializeEntityType(typeof(ConditionalPartQuantity.EntityType), status, environment);


                


                // SheetMetalEngineeringProfile (engineering parameters mapped to sheet metal type)
                InitializeEntityType(typeof(SheetMetalEngineeringProfile.EntityType), status, environment);

                // Parts Schedule
                InitializeEntityType(typeof(PartSchedule.EntityType), status, environment);
                PartSchedule.EntityType.CreateBaseData(status, environment);





                // Wind Code
                InitializeEntityType<WindCodeSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);
                InitializeEntityType<WindCode.EntityType>(status, environment, StorageSchemaInitializeArgs.SchemaObjects);

                InitializeEntityType<WindCodeSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);
                InitializeEntityType<WindCode.EntityType>(status, environment, StorageSchemaInitializeArgs.PropertySettings | StorageSchemaInitializeArgs.ValueSettings);

                InitializeEntityType<WindCodeSettings.EntityType>(status, environment, StorageSchemaInitializeArgs.Instances);
                InitializeEntityType<WindCode.EntityType>(status, environment, StorageSchemaInitializeArgs.Instances);


            return OperationResult.Success | OperationResult.DataChanged;
        }

        #endregion



        #region Schema Objects Initialisation (to move to EntityType classes)
        #endregion // Schema Objects Initialisation (to move to EntityType classes)
    }
}

// Restore Obsolete Warnings
// (612: Obsolete without message, 618: Obsolete with message)
#pragma warning restore 612, 618 