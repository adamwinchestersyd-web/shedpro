using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ForeSite.CMF.Entities;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using Resolv.CMF;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.ValueTypes;
using Resolv.CMF.Storage;

using ForeSite.CMF.Storage;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.WindCode;
using ForeSite.Presentation.Wizards.Common;
using ForeSite.Presentation.Wizards.ProjectWizard;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.CMF.Entities.Contact;
using Resolv.CMF.Entities.Location;
using Resolv.CMF.UI.WPF;
using Resolv.Extensions.System;


namespace ForeSite.CMF
{
    public class FSSystem : CMFSystem
    {
        #region Static Factory Methods

        public static FSSystem NewSystemDesktop(string dataFilePath)
        {
            // STEP 1: Initialise Storage Device
                SQLite storageDevice = new SQLite(
                    String.Format("Data Source={0}", dataFilePath)
                );

            // STEP 2: Initialise System
                FSSystem system = new FSSystem(storageDevice);

            return system;
        }

        #endregion // Static Factory Methods




        #region Instance Members

        #region Field Declarations

        private FSCoreSchemaV1 _storageSchema_fsCoreV1;


        private FSInventorySchemaV1 _storageSchema_fsInventorySchemaV1;
        private FSInventorySchemaV2 _storageSchema_fsInventorySchemaV2;
        private FSInventorySchemaV3 _storageSchema_fsInventorySchemaV3;
        private FSInventorySchemaV4 _storageSchema_fsInventorySchemaV4;


        private FSSupplierInventorySchemaV1 _storageSchema_fsSupplierInventorySchemaV1;
        private FSSupplierInventorySchemaV2 _storageSchema_fsSupplierInventorySchemaV2;
        private FSSupplierInventorySchemaV3 _storageSchema_fsSupplierInventorySchemaV3;
        private FSSupplierInventorySchemaV4 _storageSchema_fsSupplierInventorySchemaV4;
        private FSSupplierInventorySchemaV5 _storageSchema_fsSupplierInventorySchemaV5;
        //private FSSupplierInventorySchemaV6 _storageSchema_fsSupplierInventorySchemaV6;   // For future releases (if needed)

        private FSSupplierInventoryDataCommonSchemaV1 _storageSchema_fsSupplierInventoryDataCommonSchemaV1;

        private FSSupplierInventoryDataStramitSchemaV1 _storageSchema_fsSupplierInventoryDataStramitSchemaV1;
        private FSSupplierInventoryDataStramitSchemaV2 _storageSchema_fsSupplierInventoryDataStramitSchemaV2;
        private FSSupplierInventoryDataStramitSchemaV3 _storageSchema_fsSupplierInventoryDataStramitSchemaV3;
        private FSSupplierInventoryDataStramitSchemaV4 _storageSchema_fsSupplierInventoryDataStramitSchemaV4;
        private FSSupplierInventoryDataStramitSchemaV5 _storageSchema_fsSupplierInventoryDataStramitSchemaV5;


        private FSEngineeringSchemaV2 _storageSchema_FsEngineeringSchemaV2;
        private FSEngineeringSchemaV3 _storageSchema_FsEngineeringSchemaV3;
        private FSEngineeringSchemaV4 _storageSchema_FsEngineeringSchemaV4;
        private FSEngineeringSchemaV5 _storageSchema_FsEngineeringSchemaV5;
        private FSEngineeringSchemaV6 _storageSchema_FsEngineeringSchemaV6;
        private FSEngineeringSchemaV7 _storageSchema_FsEngineeringSchemaV7;


        private FSBuildingModelSchemaV1 _storageSchema_fsBuildingModelSchemaV1;
        private FSBuildingModelSchemaV2 _storageSchema_fsBuildingModelSchemaV2;
        private FSBuildingModelSchemaV3 _storageSchema_fsBuildingModelSchemaV3;


        private RSCMFConditionsSchemaV1 _storageSchema_rsCmfConditionsSchemaV1;

        #endregion


        #region Constructor

        public FSSystem(StorageDevice storageDevice)
            : base(storageDevice)
        {
        }

        #endregion // Constructor




        #region Public Properties

        public RSCMFConditionsSchemaV1 StorageSchema_RSCMFConditionsSchemaV1
        {
            get { return _storageSchema_rsCmfConditionsSchemaV1 ?? (_storageSchema_rsCmfConditionsSchemaV1 = new RSCMFConditionsSchemaV1(true)); }
        }



        public FSCoreSchemaV1 StorageSchema_FSCoreV1
        {
            get { return _storageSchema_fsCoreV1 ?? (_storageSchema_fsCoreV1 = new FSCoreSchemaV1(true)); }
        }



        public FSInventorySchemaV1 StorageSchema_FSInventorySchemaV1
        {
            get { return _storageSchema_fsInventorySchemaV1 ?? (_storageSchema_fsInventorySchemaV1 = new FSInventorySchemaV1(false)); }
        }

        public FSInventorySchemaV2 StorageSchema_FSInventorySchemaV2
        {
            get { return _storageSchema_fsInventorySchemaV2 ?? (_storageSchema_fsInventorySchemaV2 = new FSInventorySchemaV2(false)); }
        }

        public FSInventorySchemaV3 StorageSchema_FSInventorySchemaV3
        {
            get { return _storageSchema_fsInventorySchemaV3 ?? (_storageSchema_fsInventorySchemaV3 = new FSInventorySchemaV3(false)); }
        }

        public FSInventorySchemaV4 StorageSchema_FSInventorySchemaV4
        {
            get { return _storageSchema_fsInventorySchemaV4 ?? (_storageSchema_fsInventorySchemaV4 = new FSInventorySchemaV4(true)); }
        }



        public FSSupplierInventorySchemaV1 StorageSchema_FSSupplierInventorySchemaV1
        {
            get { return _storageSchema_fsSupplierInventorySchemaV1 ?? (_storageSchema_fsSupplierInventorySchemaV1 = new FSSupplierInventorySchemaV1(isActiveVersion: false)); }
        }
        public FSSupplierInventorySchemaV2 StorageSchema_FSSupplierInventorySchemaV2
        {
            get { return _storageSchema_fsSupplierInventorySchemaV2 ?? (_storageSchema_fsSupplierInventorySchemaV2 = new FSSupplierInventorySchemaV2(isActiveVersion: false)); }
        }
        public FSSupplierInventorySchemaV3 StorageSchema_FSSupplierInventorySchemaV3
        {
            get { return _storageSchema_fsSupplierInventorySchemaV3 ?? (_storageSchema_fsSupplierInventorySchemaV3 = new FSSupplierInventorySchemaV3(isActiveVersion: false)); }
        }

        public FSSupplierInventorySchemaV4 StorageSchema_FSSupplierInventorySchemaV4
        {
            get { return _storageSchema_fsSupplierInventorySchemaV4 ?? (_storageSchema_fsSupplierInventorySchemaV4 = new FSSupplierInventorySchemaV4(isActiveVersion: false)); }
        }

        public FSSupplierInventorySchemaV5 StorageSchema_FSSupplierInventorySchemaV5
        {
            get { return _storageSchema_fsSupplierInventorySchemaV5 ?? (_storageSchema_fsSupplierInventorySchemaV5 = new FSSupplierInventorySchemaV5(isActiveVersion: true)); }
        }

        //public FSSupplierInventorySchemaV6 StorageSchema_FSSupplierInventorySchemaV6
        //{
        //    get { return _storageSchema_fsSupplierInventorySchemaV6 ?? (_storageSchema_fsSupplierInventorySchemaV6 = new FSSupplierInventorySchemaV6(isActiveVersion: false)); }
        //}


        public FSSupplierInventoryDataCommonSchemaV1 StorageSchema_FSSupplierInventoryDataCommonSchemaV1
        {
            get { return _storageSchema_fsSupplierInventoryDataCommonSchemaV1 ?? (_storageSchema_fsSupplierInventoryDataCommonSchemaV1 = new FSSupplierInventoryDataCommonSchemaV1(isActiveVersion: true)); }
        }

        public FSSupplierInventoryDataStramitSchemaV1 StorageSchema_FSSupplierInventoryDataStramitSchemaV1
        {
            get { return _storageSchema_fsSupplierInventoryDataStramitSchemaV1 ?? (_storageSchema_fsSupplierInventoryDataStramitSchemaV1 = new FSSupplierInventoryDataStramitSchemaV1(isActiveVersion: false)); }
        }
        public FSSupplierInventoryDataStramitSchemaV2 StorageSchema_FSSupplierInventoryDataStramitSchemaV2
        {
            get { return _storageSchema_fsSupplierInventoryDataStramitSchemaV2 ?? (_storageSchema_fsSupplierInventoryDataStramitSchemaV2 = new FSSupplierInventoryDataStramitSchemaV2(isActiveVersion: false)); }
        }
        public FSSupplierInventoryDataStramitSchemaV3 StorageSchema_FSSupplierInventoryDataStramitSchemaV3
        {
            get { return _storageSchema_fsSupplierInventoryDataStramitSchemaV3 ?? (_storageSchema_fsSupplierInventoryDataStramitSchemaV3 = new FSSupplierInventoryDataStramitSchemaV3(isActiveVersion: false)); }
        }
        public FSSupplierInventoryDataStramitSchemaV4 StorageSchema_FSSupplierInventoryDataStramitSchemaV4
        {
            get { return _storageSchema_fsSupplierInventoryDataStramitSchemaV4 ?? (_storageSchema_fsSupplierInventoryDataStramitSchemaV4 = new FSSupplierInventoryDataStramitSchemaV4(isActiveVersion: false)); }
        }

        public FSSupplierInventoryDataStramitSchemaV5 StorageSchema_FSSupplierInventoryDataStramitSchemaV5 {
            get { return _storageSchema_fsSupplierInventoryDataStramitSchemaV5 ?? (_storageSchema_fsSupplierInventoryDataStramitSchemaV5 = new FSSupplierInventoryDataStramitSchemaV5(isActiveVersion: true)); }
        }


        public FSEngineeringSchemaV2 StorageSchemaFsEngineeringSchemaV2
        {
            get { return _storageSchema_FsEngineeringSchemaV2 ?? (_storageSchema_FsEngineeringSchemaV2 = new FSEngineeringSchemaV2(false)); }
        }

        public FSEngineeringSchemaV3 StorageSchemaFsEngineeringSchemaV3
        {
            get { return _storageSchema_FsEngineeringSchemaV3 ?? (_storageSchema_FsEngineeringSchemaV3 = new FSEngineeringSchemaV3(false)); }
        }

        public FSEngineeringSchemaV4 StorageSchemaFsEngineeringSchemaV4
        {
            get { return _storageSchema_FsEngineeringSchemaV4 ?? (_storageSchema_FsEngineeringSchemaV4 = new FSEngineeringSchemaV4(false)); }
        }

        public FSEngineeringSchemaV5 StorageSchemaFsEngineeringSchemaV5
        {
            get { return _storageSchema_FsEngineeringSchemaV5 ?? (_storageSchema_FsEngineeringSchemaV5 = new FSEngineeringSchemaV5(false)); }
        }

        public FSEngineeringSchemaV6 StorageSchemaFsEngineeringSchemaV6
        {
            get { return _storageSchema_FsEngineeringSchemaV6 ?? (_storageSchema_FsEngineeringSchemaV6 = new FSEngineeringSchemaV6(true)); }
        }


        public FSEngineeringSchemaV7 StorageSchemaFsEngineeringSchemaV7
        {
            get { return _storageSchema_FsEngineeringSchemaV7 ?? (_storageSchema_FsEngineeringSchemaV7 = new FSEngineeringSchemaV7(true)); }
        }















        public FSBuildingModelSchemaV1 StorageSchema_FSBuildingModelSchemaV1
        {
            get { return _storageSchema_fsBuildingModelSchemaV1 ?? (_storageSchema_fsBuildingModelSchemaV1 = new FSBuildingModelSchemaV1(false)); }
        }

        public FSBuildingModelSchemaV2 StorageSchema_FSBuildingModelSchemaV2
        {
            get { return _storageSchema_fsBuildingModelSchemaV2 ?? (_storageSchema_fsBuildingModelSchemaV2 = new FSBuildingModelSchemaV2(false)); }
        }

        public FSBuildingModelSchemaV3 StorageSchema_FSBuildingModelSchemaV3
        {
            get { return _storageSchema_fsBuildingModelSchemaV3 ?? (_storageSchema_fsBuildingModelSchemaV3 = new FSBuildingModelSchemaV3(true)); }
        }

        #endregion



        protected override void DoStorageSchemaMetaDataInitialize()
        {
            // STEP 1: Allow base functionality to run first
                base.DoStorageSchemaMetaDataInitialize();

            // STEP 2: Optional parts of RS CMF
                StorageSchema.Add(this.StorageSchema_RSCMFConditionsSchemaV1);

            // STEP 3: ForeSite Core Schema Version 1.0
                StorageSchema.Add(this.StorageSchema_FSCoreV1);

                StorageSchema.Add(this.StorageSchema_FSInventorySchemaV1);
                StorageSchema.Add(this.StorageSchema_FSInventorySchemaV2);
                StorageSchema.Add(this.StorageSchema_FSInventorySchemaV3);
                StorageSchema.Add(this.StorageSchema_FSInventorySchemaV4);

                StorageSchema.Add(this.StorageSchemaFsEngineeringSchemaV2);
                StorageSchema.Add(this.StorageSchemaFsEngineeringSchemaV3);
                StorageSchema.Add(this.StorageSchemaFsEngineeringSchemaV4);
                StorageSchema.Add(this.StorageSchemaFsEngineeringSchemaV5);
                StorageSchema.Add(this.StorageSchemaFsEngineeringSchemaV6);
                //StorageSchema.Add(this.StorageSchemaFsEngineeringSchemaV7);       // For Next Release

                StorageSchema.Add(this.StorageSchema_FSSupplierInventorySchemaV1);
                StorageSchema.Add(this.StorageSchema_FSSupplierInventorySchemaV2);
                StorageSchema.Add(this.StorageSchema_FSSupplierInventorySchemaV3);
                StorageSchema.Add(this.StorageSchema_FSSupplierInventorySchemaV4);
                StorageSchema.Add(this.StorageSchema_FSSupplierInventorySchemaV5);
                //StorageSchema.Add(this.StorageSchema_FSSupplierInventorySchemaV6);       // For Next Release (if needed)

                StorageSchema.Add(this.StorageSchema_FSSupplierInventoryDataCommonSchemaV1);
                StorageSchema.Add(this.StorageSchema_FSSupplierInventoryDataStramitSchemaV1);   // Base
                StorageSchema.Add(this.StorageSchema_FSSupplierInventoryDataStramitSchemaV2);   
                StorageSchema.Add(this.StorageSchema_FSSupplierInventoryDataStramitSchemaV3);
                StorageSchema.Add(this.StorageSchema_FSSupplierInventoryDataStramitSchemaV4);   // Release
                StorageSchema.Add(this.StorageSchema_FSSupplierInventoryDataStramitSchemaV5);   // Release

                StorageSchema.Add(this.StorageSchema_FSBuildingModelSchemaV1);
                StorageSchema.Add(this.StorageSchema_FSBuildingModelSchemaV2);
                StorageSchema.Add(this.StorageSchema_FSBuildingModelSchemaV3);
        }

        protected override CMFEnvironment DoNewEnvironment(CMFUserSession session, bool isGlobal, string id)
        {
            return new BasicEnvironment(session, isGlobal, id);
        }


        protected override void OnSchemaInitialized(CMFSystemSchemaEventArgs e)
        {
            // STEP 1: Call on base functionality
                base.OnSchemaInitialized(e);

            // STEP 2: Special actions on schema init
                if (e.Schema.Id.Equals(StorageSchema_FSBuildingModelSchemaV1.Id))
                {
                    // Create Customer in intitialisation of new schema, so we know it is a new schema (by looking for special customer Id)
                    this.DoCreateTestData1();        // Debug builds only   
                }

                if (e.Schema.Id.Equals(StorageSchema_FSBuildingModelSchemaV3.Id))
                {
                    // Delay creation of building until BuildingModelSchema is compatible with codebase
                    this.DoCreateTestData2();        // Debug builds only   
                }                
        }

        protected static readonly Guid TestDataCustomerId = new Guid("CE90A8FC-34E8-45CE-8E7E-790E207DD914");


        [Conditional("DEBUG")]
        protected void DoCreateTestData1()
        {
            CMFUserSession session = new CMFUserSession(this, FSCoreSchemaV1.OrgId_YLSM, "administrator");
            BuildingDesignEnvironment environment = new BuildingDesignEnvironment(session);

            // Create Customer in intitialisation of new schema, so we know it is a new schema
                var contact = new Contact(environment);
                contact.Id = TestDataCustomerId;
                contact.InitialState = ObjectInitState.New;
                contact.NameFirst = "Joe";
                contact.NameLast = "Bloggs";
                contact.Email = "j.bloggs@resolv.net.au";
                contact.AddressWork = new Address(environment)
                {
                    InitialState = ObjectInitState.New,
                    Street2 = "123 Some St",
                    City = "COFFS HARBOUR",
                    RegionLevel2 = "NSW",
                    PostalCode = "2345",
                    Country = Country.GetCountry(environment, "AU")
                };

                contact.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllReferenced});
        }


        [Conditional("DEBUG")]
        protected void DoCreateTestData2()
        {
            // TEST CODE: Reset global environment prior to performing work
            this.NewGlobalEnvironment();

            // Display a message to the user
            this.OnNotice(new CMFSystemNoticeEventArgs(CMFNotice.SchemaCoreDataInitializingMessageId, StorageSchema_FSBuildingModelSchemaV3));

            //CMFUserSession session = new CMFUserSession(this, User.SystemUserId);
            CMFUserSession session = new CMFUserSession(this, FSCoreSchemaV1.OrgId_YLSM, "administrator");

            //User ownerUser = this.Global.GetEntityAs<User>(FSCoreSchemaV1.OrgId_YLSM, User.UserIdentifierToName("administrator"));
            //CMFUserSession session = new CMFUserSession(this, ownerUser);

            BuildingDesignEnvironment environment = new BuildingDesignEnvironment(session);


            Contact customerContact;
            if (!environment.TryGetEntityAs(TestDataCustomerId, out customerContact, ObjectDetailLevel.ALL))
            {
                // We are dealing with an upgrade, not a new data file. There is no need to create test data, as it will already be created.
                return;
            }


            User ownerUser = environment.GetEntityAs<User>(session.UserId);
            Contact ownerContact = Converters.CastTo<Contact>(ownerUser.Details);
            Organization ownerOrganization = environment.GetEntityAs<Organization>(FSCoreSchemaV1.OrgId_NorthCoastShedMarket);



            ProjectWizardViewModel projectWizard = new ProjectWizardViewModel(environment);

            var stepCustomerOptionSelect = new CustomerOptionSelectViewModel(projectWizard);
            stepCustomerOptionSelect.Option = ContactOption.Existing;
            stepCustomerOptionSelect.UpdateWizardModel();

            //var stepCustomerCreate = new CustomerCreateViewModel(projectWizard);
            //stepCustomerCreate.Contact.NameFirst = "Joe";
            //stepCustomerCreate.Contact.NameLast = "Bloggs";
            //stepCustomerCreate.Contact.Email = "j.bloggs@resolv.net.au";
            //stepCustomerCreate.Contact.AddressWork = new Address(environment)
            //{
            //    InitialState = ObjectInitState.New,
            //    Street2 = "123 Some St",
            //    City = "COFFS HARBOUR",
            //    RegionLevel2 = "NSW",
            //    PostalCode = "2345",
            //    Country = Country.GetCountry(environment, "AU")
            //};
            //stepCustomerCreate.UpdateWizardModel();

            var stepCustomerSelect = new CustomerSelectViewModel(projectWizard);
            stepCustomerSelect.Contact = customerContact;
            stepCustomerSelect.UpdateWizardModel();


            var stepCustomerLiasonSelect = new CustomerLiasonOptionSelectViewModel(projectWizard);
            stepCustomerLiasonSelect.Option = ContactOption.Linked;
            stepCustomerLiasonSelect.UpdateWizardModel();



            var stepProjectDetails = new ProjectDetailsViewModel(projectWizard);
            stepProjectDetails.Project.DomainId = FSCoreSchemaV1.OrgId_NorthCoastShedMarket;
            stepProjectDetails.ProjectLabel = "Test Sheds";
            stepProjectDetails.Project.Staff = ownerContact;
            stepProjectDetails.Project.Agent = ownerOrganization;
            stepProjectDetails.UpdateWizardModel();


            var stepBuildingDetails = projectWizard.BuildingDetails;

            stepBuildingDetails.WindCode = environment.GetEntityAs<WindCode>(WindCode.EntityType.ENTITYID_N2);

            stepBuildingDetails.BuildingLength = "12000";
            stepBuildingDetails.BuildingWidth = "8500";
            stepBuildingDetails.BuildingHeight = "3200";
            stepBuildingDetails.BuildingRoofPitch = 15;

            stepBuildingDetails.RoofProfile = environment.GetEntityAs<SheetMetal>(SheetMetal.EntityType.ENTITYID_TrimDek);
            stepBuildingDetails.RoofFinish = environment.GetEntityAs<MetalFinish>(MetalFinishIds.ColorbondCove);
            stepBuildingDetails.GutterFinish = environment.GetEntityAs<MetalFinish>(MetalFinishIds.ColorbondMangrove);

            stepBuildingDetails.DownpipeProfile = environment.GetEntityAs<Downpipe>(Downpipe.RectangularDownpipe100x75Id);
            stepBuildingDetails.DownpipeFinish = null;      // Same as wall

            stepBuildingDetails.WallProfile = environment.GetEntityAs<SheetMetal>(SheetMetal.EntityType.ENTITYID_TrimWall);
            stepBuildingDetails.WallFinish = environment.GetEntityAs<MetalFinish>(MetalFinishIds.ColorbondPaperbark);

            stepBuildingDetails.FrontAwningType = BuildingDetailsAwningType.Standard;
            stepBuildingDetails.FrontAwningIsEnclosed = false;
            stepBuildingDetails.FrontAwningWidthValue = 3500;

            stepBuildingDetails.UpdateWizardModel();

            projectWizard.CreateProjectAndBuildingDesign();


            // Display a message to the user
            this.OnNotice(new CMFSystemNoticeEventArgs(CMFNotice.SchemaCoreDataInitializedSuccessfullyMessageId, StorageSchema_FSBuildingModelSchemaV3));
        }

        //case C_PAGEKEY_CUSTOMER_OPTION:
        //    return new ContactOptionSelectPage(new CustomerOptionSelectViewModel(this), C_PAGEKEY_CUSTOMER_OPTION, "step 1: select customer");

        //case C_PAGEKEY_CUSTOMER_CREATE:
        //    return new ContactCreatePage(new CustomerCreateViewModel(this), C_PAGEKEY_CUSTOMER_CREATE, "step 1: enter new customer details");

        //case C_PAGEKEY_CUSTOMER_SELECT:
        //    return new ContactSelectPage(new CustomerSelectViewModel(this), C_PAGEKEY_CUSTOMER_SELECT, "step 1: select existing customer");


        //case C_PAGEKEY_LIASON_OPTION:
        //    return new ContactOptionSelectPage(new CustomerLiasonOptionSelectViewModel(this), C_PAGEKEY_LIASON_OPTION, "step 2: select customer contact");

        //case C_PAGEKEY_LIASON_CREATE:
        //    return new ContactCreatePage(new CustomerLiasonCreateViewModel(this), C_PAGEKEY_LIASON_CREATE, "step 2: enter new customer contact details");

        //case C_PAGEKEY_LIASON_SELECT:
        //    return new ContactSelectPage(new CustomerLiasonSelectViewModel(this), C_PAGEKEY_LIASON_SELECT, "step 2: select existing customer contact");


        //case C_PAGEKEY_PROJECT:
        //    return new ProjectDetailsPage(new ProjectDetailsViewModel(this), C_PAGEKEY_PROJECT, "step 3: project details");

        //case C_PAGEKEY_BUILDING:
        //    return new BuildingDetailsPage(this.BuildingDetails, C_PAGEKEY_BUILDING, "step 4: building details");



        #endregion // Instance Members
    }
}
