using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts.Hardware
{
    public class Fixing : Part
    {
        /// <summary>
        /// Instantiate a new C-Section Part, using the default Entity class (if no other class 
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
        public Fixing(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }


        #region Part Implementation

        /// <summary>
        /// Gets the supplier part classes which may override this one. This is used by the 
        /// UI to instantiate the correct type of supplier part/part variations for parts 
        /// of this type.
        /// </summary>
        public override IList<Class> SupplierPartClasses
        {
            get { return new Class[] { this.Environment.Classes[GenericSupplierPart.EntityType.CMF_CLASSID] }; }
        }

        /// <summary>
        /// Gets the relationship between this part definition and supplier part implementations.
        /// </summary>
        public override SupplierPartRelationship SupplierPartRelationship
        {
            get { return SupplierPartRelationship.OneToOne; }
        }

        protected override PartUsage DoNewPartUsage(CMFEnvironment environment)
        {
            return new FixingPartUsage(environment);
        }

        protected override Class DoGetSupplierPartClass(CMFEnvironment environment)
        {
            return environment.Classes[GenericSupplierPart.EntityType.CMF_CLASSID];
        }

        #endregion // Part Implementation


        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.Fixing";

            public static readonly Guid CMF_ClassId = new Guid("92817A82-35DB-42AA-A3EF-D9BEBEC4F3B4");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new Fixing(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_ClassName;
            }



            #region Entity Storage Initialisation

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

                // STEP 2: Get reference to base class
                //var baseClass = environment.Classes[LinearMetal.EntityType.CMF_CLASSID];

                // STEP 2: Create new objects
                new Class(environment)
                    {
                        Id = CMF_ClassId,
                        Domain = environment.Root,
                        Name = CMF_ClassName,
                        InitialState = ObjectInitState.New,

                        BaseId = Part.EntityType.CMF_CLASSID,

                        Title = "Fixing",
                        Description = "Parts that are used to make joints, such as; bolts, screws, and glue",
                        EntityTypeClass = typeof (EntityType),

                    }.Save(new CMFObjectSaveArgs {Depth = ObjectTreeDepth.AllReferenced});

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Entity Storage Initialisation


            #region Base Data

            

            public static readonly Guid ENTITYID_DynaboltM12x60 = new Guid("D328B0CE-2127-4703-A168-104EAE132C32");
            public static readonly Guid ENTITYID_DynaboltM12x100 = new Guid("EC1D9401-0B1B-472A-80FE-FFBEB6B5BB05");
            public static readonly Guid ENTITYID_DynaboltM12x130 = new Guid("9FB02087-A26D-4B89-BAB3-9E6E389E6536");

            public static readonly Guid ENTITYID_PurlinBoltM12x30 = new Guid("697A0A55-8C46-4491-AC32-2C98FECDE1F2");


            public static readonly Guid ENTITYID_TekScrewM10x16 = new Guid("DB092D4E-AE4E-4E53-84DC-FBF5EB079657");     // Wall Sheeting

            public static readonly Guid ENTITYID_TekScrewM12x20 = new Guid("CD299DE3-BFDA-4999-ABFA-5FDCB279743A");     // Used in various frame fixing

            public static readonly Guid ENTITYID_TekScrewM12x35Unused = new Guid("124CEB25-4671-40F8-B942-C79BE871E7D5");     // Not used at present?
            public static readonly Guid ENTITYID_TekScrewM12x45Unused = new Guid("04A47E1B-445A-48FC-AD26-C8C8BEE7E504");     // Not used at present?
            public static readonly Guid ENTITYID_TekScrewM12x55Unused = new Guid("3D652A8C-A64B-4608-9347-7155DED14442");     // Not used at present?

            public static readonly Guid ENTITYID_RoofZipScrew50 = new Guid("A7547AE9-C147-48BA-9FB7-882F0D55E972");     // Roof Sheeting
            public static readonly Guid ENTITYID_RoofZipCyclonic50 = new Guid("83D9DB0C-F21B-4C7A-B737-A9BB9E3E2FC9");     // Roof Sheeting
            public static readonly Guid ENTITYID_RoofZipCyclonic65 = new Guid("955D1221-549B-41F9-B1D2-4191D6ADAF99");     // Roof Sheeting

            public static readonly Guid ENTITYID_WasherPW12 = new Guid("64885E9D-00A6-423A-8DDD-C49D4913554A");


            public static readonly Guid ENTITYID_PopRivetAl32mm = new Guid("812EA6BB-FC70-4A10-A2DD-CEBF54861E5A");     // Pop Rivets (3.2mm Al)


            /// <summary>
            /// Initialises standard fixings
            /// </summary>
            /// <param name="environment"></param>
            public static void CreateBaseData(StorageSchemaStatusInfo status, CMFEnvironment environment)
            {
                CMFObjectSaveArgs recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllChildren};


                new Fixing(environment)
                {
                    Id = ENTITYID_DynaboltM12x60,
                    InitialState = ObjectInitState.New,
                    PartNumber = "EB-M12x60",
                    PartTitle = "Dynabolt: M12 x 60mm",
                    Description = "Dynabolt: 12mm diameter, 60mm length",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Fixing(environment)
                {
                    Id = ENTITYID_DynaboltM12x100,
                    InitialState = ObjectInitState.New,
                    PartNumber = "EB-M12x100",
                    PartTitle = "Dynabolt: M12 x 100mm",
                    Description = "Dynabolt: 12mm diameter, 100mm length",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Fixing(environment)
                {
                    Id = ENTITYID_DynaboltM12x130,
                    InitialState = ObjectInitState.New,
                    PartNumber = "EB-M12x130",
                    PartTitle = "Dynabolt: M12 x 130mm",
                    Description = "Dynabolt: 12mm diameter, 130mm length",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);


                new Fixing(environment)
                {
                    Id = ENTITYID_PurlinBoltM12x30,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PB-M12x30",
                    PartTitle = "Purlin Bolt: M12 x 30mm",
                    Description = "Purlin Bolt: 12mm diameter, 30mm length",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);


                new Fixing(environment)
                {
                    Id = ENTITYID_WasherPW12,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PW12",
                    PartTitle = "Washer: PW12",
                    Description = "Washer: PW12",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);


                new Fixing(environment)
                {
                    Id = ENTITYID_TekScrewM10x16,
                    InitialState = ObjectInitState.New,
                    PartNumber = "TEKM10x16",
                    PartTitle = "Tek Screw: M10 x 16mm (No Neoprene)",
                    Description = "Tek Screw: 12mm diameter, 16mm length, No Neoprene",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Fixing(environment)
                {
                    Id = ENTITYID_TekScrewM12x20,
                    InitialState = ObjectInitState.New,
                    PartNumber = "TEKM12x20",
                    PartTitle = "Tek Screw: M12 x 20mm",
                    Description = "Tek Screw: 12mm diameter, 20mm length",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Fixing(environment)
                {
                    Id = ENTITYID_TekScrewM12x35Unused,
                    InitialState = ObjectInitState.New,
                    PartNumber = "TEKM12x35",
                    PartTitle = "Tek Screw: M12 x 35mm",
                    Description = "Tek Screw: 12mm diameter, 35mm length",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Fixing(environment)
                {
                    Id = ENTITYID_TekScrewM12x45Unused,
                    InitialState = ObjectInitState.New,
                    PartNumber = "TEKM12x45",
                    PartTitle = "Tek Screw: M12 x 45mm",
                    Description = "Tek Screw: 12mm diameter, 45mm length",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Fixing(environment)
                {
                    Id = ENTITYID_TekScrewM12x55Unused,
                    InitialState = ObjectInitState.New,
                    PartNumber = "TEKM12x55",
                    PartTitle = "Tek Screw: M12 x 55mm",
                    Description = "Tek Screw: 12mm diameter, 55mm length",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Fixing(environment)
                {
                    Id = ENTITYID_RoofZipScrew50,
                    InitialState = ObjectInitState.New,
                    PartNumber = "RFZIP50",
                    PartTitle = "Roof Zip: 50mm",
                    Description = "Roof Zip Screw: 50mm length, plain or painted finish",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Fixing(environment)
                {
                    Id = ENTITYID_PopRivetAl32mm,
                    InitialState = ObjectInitState.New,
                    PartNumber = "RIVET-32AL",
                    PartTitle = "Pop Rivet: 3.2mm Aluminium",
                    Description = "Pop Rivet: 3.2mm, aluminium, plain finish",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
            }

            #endregion // Base Data


            #endregion EntityType Implementation

        }

        #endregion // Entity Type Declaration
    }
}
