using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.MaterialList.CMFSchema;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.Designer.MaterialList
{
    public sealed class RadPartUsage : OpeningPartUsage
    {
        #region Constants
        #endregion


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
        public RadPartUsage(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors


        #region Properties

        public int? Width
        {
            get { return GetSimplePropertyValue(PartUsageOpeningSizeSchema.PROPNAME_OpeningPartWidth, (int?)null); }
            set { SetSimplePropertyValue(PartUsageOpeningSizeSchema.PROPNAME_OpeningPartWidth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public int? Height
        {
            get { return GetSimplePropertyValue(PartUsageOpeningSizeSchema.PROPNAME_OpeningPartHeight, (int?)null); }
            set { SetSimplePropertyValue(PartUsageOpeningSizeSchema.PROPNAME_OpeningPartHeight, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion


        #region PartUsage Implementation

        protected override int DoGetOptionsCount()
        {
            // TODO: Consider refactoring, this is a near-duplicate of base class code
            return (this.IsCustomerSuppliedPart) ? 4 : 3;
        }

        protected override void DoAppendOptions(List<KeyValuePair<string, string>> options)
        {
            int? width = this.Width;
            string widthTitle = (width != null) ? width.Value.ToString(CultureInfo.InvariantCulture) : "(Not Specified)";

            int? height = this.Height;
            string heightTitle = (height != null) ? height.Value.ToString(CultureInfo.InvariantCulture) : "(Not Specified)";

            IRadPartVariation radVariation = this.SupplierPart as IRadPartVariation;
            if (radVariation != null && height != null)
            {
                double doorHeight = RadSupplierPartVariation.GetVariationHeight((double) height, radVariation);
                if (!doorHeight.IsEQ(double.MinValue, FloatValueType.Instance.PrecisionDefault) && !double.IsNaN(doorHeight))
                {
                    heightTitle = doorHeight.ToString(CultureInfo.InvariantCulture);
                }
            }

            options.Add(new KeyValuePair<string, string>("Width", widthTitle));
            options.Add(new KeyValuePair<string, string>("Height", heightTitle));
            options.Add(new KeyValuePair<string, string>("Finish", NamedCMFObject.GetTitleOrName(this.Finish, "(NOT SPECIFIED)")));

            if (this.IsCustomerSuppliedPart)
            {
                options.Add(new KeyValuePair<string, string>("Source", "To be Supplied by Customer"));
            }
        }

        #endregion // PartUsage Implementation







        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("DAF21A10-74A8-4B86-A02F-27811EBF37CB");
            public static readonly string CMF_CLASSNAME = "ForeSite.Designer.MaterialList.RadPartUsage";


            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new RadPartUsage(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageSchemata(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    BaseId = OpeningPartUsage.EntityType.CMF_CLASSID,

                    Title = "RAD Part Usage",
                    Description = "Part usage information for a Roll-a-Door",

                    EntityTypeClass = typeof(EntityType),

                    SchemataList = new []
                    {
                        environment.Schemata[CMFSchema.PartUsageOpeningSizeSchema.CMF_SchemaId]
                    }

                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Override default settings for shared schema properties
                    SimplePropertySettings settingsOverride;

                    settingsOverride = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_CLASSID, PartUsageOpeningSizeSchema.PROPID_OpeningPartHeight);
                    settingsOverride.Title = "Door Height";
                    settingsOverride.Description = "Height of door curtain";
                    settingsOverride.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren });

                    settingsOverride = PropertySettings.SetClassPropertySettingsOverrideAs<SimplePropertySettings>(environment, CMF_CLASSID, PartUsageOpeningSizeSchema.PROPID_OpeningPartWidth);
                    settingsOverride.Title = "Door Width";
                    settingsOverride.Description = "Width of door curtain";
                    settingsOverride.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren });

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Storage Initialisation
        }

        #endregion // Entity Type Implementation

    }
}
