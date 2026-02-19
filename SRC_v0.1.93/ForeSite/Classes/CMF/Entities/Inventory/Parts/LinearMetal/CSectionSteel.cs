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
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts.LinearMetal
{
    public class CSectionSteel : LinearMetal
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
        public CSectionSteel(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_ClassName, args)
        {
        }



        public double ProfileDepth
        {
            get { return GetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileDepth, 0.0); }
            set { SetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileDepth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double ProfileBreadth
        {
            get { return GetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileBreadth, 0.0); }
            set { SetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileBreadth, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public double ProfileLip
        {
            get { return GetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileLip, 0.0); }
            set { SetSimplePropertyValue(LinearMetal.EntityType.PROPNAME_ProfileLip, value, PropertySetArgs.SystemSpecifiedValue); }
        }



        protected void RefreshTitle()
        {
            // Get Depth to nearest 50 mm
            int depth = 50 * (int)Math.Round(this.ProfileDepth / 50.0);
            int thickness = (int)Math.Truncate(this.Thickness * 10.0);

            this.PartNumber = string.Format("C{0:000}{1:00}", depth, thickness);

            this.PartTitle = String.Format(
                "C-Section Steel: {0}mm (D) x {1}mm (B), {2:0.0}mm BMT.", 
                this.ProfileDepth, 
                this.ProfileBreadth, 
                this.Thickness
            );

            this.Description = String.Format(
                "{0}mm (D)epth x {1}mm (B)readth, {2:0.0}mm Base Metal Thickness",
                this.ProfileDepth,
                this.ProfileBreadth,
                this.Thickness
            );
        }


        protected override void OnEntityPropertyChanged(EntityPropertyChangedArgs e)
        {
            base.OnEntityPropertyChanged(e);

            // Re-Generate Title based on dependencies
            var propertyName = (e != null && e.Property != null) ? e.Property.Name : "";
            if (
                (propertyName == LinearMetal.EntityType.PROPNAME_Thickness)
                || (propertyName == LinearMetal.EntityType.PROPNAME_ProfileDepth)
                || (propertyName == LinearMetal.EntityType.PROPNAME_ProfileBreadth)
                )
            {
                RefreshTitle();
            }
                
        }

        protected override PartUsage DoNewPartUsage(CMFEnvironment environment)
        {
            return new GenericPartUsage(environment);
        }

        protected override Class DoGetSupplierPartClass(CMFEnvironment environment)
        {
            return environment.Classes[GenericSupplierPart.EntityType.CMF_CLASSID];
        }


        #region Entity Type Declaration

        public new class EntityType : Entity.EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.CSectionSteel";

            public static readonly Guid CMF_ClassId = new Guid("FF38DA0A-25E3-4A72-BDF9-5FC199C7F91C");
            public static readonly Guid CMF_SchemaId = new Guid("0107B79E-558D-47A3-9D4D-B167A3185B8E");


            public static readonly Guid ENTITYID_C10010 = new Guid("B16CFD79-DB78-40F8-914A-C9D06EDACD80");
            public static readonly Guid ENTITYID_C10012 = new Guid("30E15127-F4CF-4F6F-868F-5B43DBFBC1AE");
            public static readonly Guid ENTITYID_C10015 = new Guid("46ECAC8D-B482-4741-9D97-D0CED706111F");
            public static readonly Guid ENTITYID_C10019 = new Guid("C9280086-744A-4A05-B5AC-4431793921A1");

            public static readonly Guid ENTITYID_C15012 = new Guid("F7757842-A02A-4BF9-BDCB-BC6CAB2F78D0");
            public static readonly Guid ENTITYID_C15015 = new Guid("E65A9EBC-7DA9-4DA0-9F11-99BAF2F602FF");
            public static readonly Guid ENTITYID_C15019 = new Guid("73C2D5CD-EC47-4431-84B4-FB72804017C9");
            public static readonly Guid ENTITYID_C15024 = new Guid("8EA15B8D-7386-4FE9-981D-DD14C2BAF1D7");

            public static readonly Guid ENTITYID_C20015 = new Guid("5048DD7E-85A9-4B3F-9B5C-89719CA6D9BC");
            public static readonly Guid ENTITYID_C20019 = new Guid("BFD7A54B-D4EB-4899-AF31-A837306F5147");
            public static readonly Guid ENTITYID_C20024 = new Guid("5F5267B6-EF8D-46CE-9FD1-A25990095EBC");

            public static readonly Guid ENTITYID_C25015 = new Guid("BF6F6266-1A8B-4513-A5CA-263811248CE0");
            public static readonly Guid ENTITYID_C25019 = new Guid("D1BA6848-2774-4531-BBB4-322D981AFA3F");
            public static readonly Guid ENTITYID_C25024 = new Guid("54ED7AFD-2861-4705-895B-86F7DA1EAB30");

            public static readonly Guid ENTITYID_C30024 = new Guid("A7DC5353-9383-42BB-94F1-EC53F5462E9E");
            public static readonly Guid ENTITYID_C30030 = new Guid("B9F57F05-4F36-4CE6-8DF4-78F6F83235A1");

            public static readonly Guid ENTITYID_C35030 = new Guid("3EA3933E-94B0-41A0-80BB-178ED74940B8");

            public static readonly Guid ENTITYID_SC20012_Unused = new Guid("4C18C1D6-636B-4C64-B957-799AAA0FE285");
            public static readonly Guid ENTITYID_SC20015_Unused = new Guid("2154D8D7-BE74-4C8C-A005-EC2B62E80E6D");
            public static readonly Guid ENTITYID_SC20019_Unused = new Guid("EBD086BF-5AF5-4ABA-8A63-970B6E1915F2");
            public static readonly Guid ENTITYID_SC20024 = new Guid("D55676B5-BDDF-4BAB-A13E-73E7A9513E92");            // Used in S1 for Columns/Rafters

            public static readonly Guid ENTITYID_SC25015_Unused = new Guid("0307C216-57C7-4B41-B52E-7AFBFF794F44");
            public static readonly Guid ENTITYID_SC25019_Unused = new Guid("DD9B4462-9F23-4B52-B526-4C17681DC6BF");
            public static readonly Guid ENTITYID_SC25024 = new Guid("08AD760C-F7AF-46B2-B28D-D89CB50746CD");            // Used in S1 for Columns/Rafters

            public static readonly Guid ENTITYID_SC30019 = new Guid("227602C9-2AC1-4D91-BBCC-14B404C7DE67");            // Unused/To Remove from Parts Schedules Criteria
            public static readonly Guid ENTITYID_SC30024 = new Guid("DC037D4D-6E23-48BF-AF92-498E0E9D0679");            // Used in S2 for Columns/Rafters
            public static readonly Guid ENTITYID_SC30030 = new Guid("15301F6C-6F0B-4D4B-971E-C65582F86B9F");            // Used in S1 for Columns/Rafters

            public static readonly Guid ENTITYID_SC35024 = new Guid("676189D2-01D7-4DD2-9AD2-0A32D51C4B3C");            // USed in future wind code C60 (do not delete)
            public static readonly Guid ENTITYID_SC35030 = new Guid("CBCF3E74-0239-400B-805D-23272DA26F2C");            // Used in C50 wind code and S2

            public static readonly Guid ENTITYID_SC40024 = new Guid("52CAA764-C745-4A81-8D4C-D7480860826A");            // Future Use? Is in Spreadsheet
            public static readonly Guid ENTITYID_SC40030 = new Guid("279E95C3-C5E2-4C75-A9F3-5944E033F2E4");            // Used in future wind code C60
            public static readonly Guid ENTITYID_SC40032 = new Guid("AE960D94-EDDD-462B-9EB4-F2A4035C7D24");            // Future Use? Is in Spreadsheet

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new CSectionSteel(environment, args);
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
                // STEP 1: Get references to dependencies
                    var profileBreadthProperty = environment.Properties[LinearMetal.EntityType.PROPID_ProfileBreadth];
                    var profileDepthProperty = environment.Properties[LinearMetal.EntityType.PROPID_ProfileDepth];
                    var profileLipProperty = environment.Properties[LinearMetal.EntityType.PROPID_ProfileLip];

                // STEP 2: Create new objects
                    new Resolv.CMF.Schema.Schema(environment)
                    {
                        Id = CMF_SchemaId,
                        Domain = environment.Root,
                        Name = CMF_ClassName,
                        InitialState = ObjectInitState.New,

                        Title = "C-Section Steel",
                        Description = "Master Part Details for C-Section Steel",

                        PropertiesList = new[] 
                            {
                                profileBreadthProperty,
                                profileDepthProperty,
                                profileLipProperty
                            }
                    }.Save();

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageClasses(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                    var schema = environment.Schemata[CMF_SchemaId];

                // STEP 2: Get reference to base class
                    //var baseClass = environment.Classes[LinearMetal.EntityType.CMF_CLASSID];

                // STEP 2: Create new objects
                    new Class(environment)
                    {
                        Id = CMF_ClassId,
                        Domain = environment.Root,
                        Name = CMF_ClassName,
                        InitialState = ObjectInitState.New,

                        BaseId = LinearMetal.EntityType.CMF_CLASSID,

                        Title = schema.Title,
                        Description = schema.Description,
                        EntityTypeClass = typeof(CSectionSteel.EntityType),

                        SchemataList = new[]
                            {
                                schema,
                            }
                    }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });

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
                // STEP 1: Get references to dependencies
                //var firstPropertySettings = environment.Properties[PROPID_First].Settings as SimplePropertySettings;
                //var secondPropertySettings = environment.Properties[PROPID_Second].Settings as CollectionPropertySettings;

                // STEP 2: Create new objects

                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Entity Storage Initialisation

            #endregion EntityType Implementation



            
            /// <summary>
            /// Initialises standard C-Section sizes
            /// </summary>
            /// <param name="environment"></param>
            public static void CreateBaseData(StorageSchemaStatusInfo status, CMFEnvironment environment)
            {
                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C10010,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 51,
                    ProfileDepth = 102,
                    ProfileLip = 12.5,
                    Thickness = 1.0,
                }.Save();

                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C10012,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 51,
                    ProfileDepth = 102,
                    ProfileLip = 12.5,
                    Thickness = 1.2,
                }.Save();
                
                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C10015,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 51,
                    ProfileDepth = 102,
                    ProfileLip = 13.5,
                    Thickness = 1.5,
                }.Save();
                
                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C10019,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 51,
                    ProfileDepth = 102,
                    ProfileLip = 14.5,
                    Thickness = 1.9,
                }.Save();
                


                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C15012,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 64.0,
                    ProfileDepth = 152.0,
                    ProfileLip = 14.5,
                    Thickness = 1.2,
                }.Save();
                
                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C15015,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 64.0,
                    ProfileDepth = 152.0,
                    ProfileLip = 15.5,
                    Thickness = 1.5,
                }.Save();
                
                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C15019,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 64.0,
                    ProfileDepth = 152.0,
                    ProfileLip = 16.5,
                    Thickness = 1.9,
                }.Save();
                
                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C15024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 64.0,
                    ProfileDepth = 152.0,
                    ProfileLip = 18.5,
                    Thickness = 2.4,
                }.Save();
                


                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C20015,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 76.0,
                    ProfileDepth = 203.0,
                    ProfileLip = 15.5,
                    Thickness = 1.5,
                }.Save();
                
                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C20019,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 76.0,
                    ProfileDepth = 203.0,
                    ProfileLip = 19.0,
                    Thickness = 1.9,
                }.Save();
                
                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C20024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 76.0,
                    ProfileDepth = 203.0,
                    ProfileLip = 21.0,
                    Thickness = 2.4,
                }.Save();


                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C25015,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 76.0,
                    ProfileDepth = 254.0,
                    ProfileLip = 16.5,
                    Thickness = 1.5,
                }.Save();

                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C25019,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 76.0,
                    ProfileDepth = 254.0,
                    ProfileLip = 18.5,
                    Thickness = 1.9,
                }.Save();
                
                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C25024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 76.0,
                    ProfileDepth = 254.0,
                    ProfileLip = 20.5,
                    Thickness = 2.4,
                }.Save();
                



                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C30024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 96.0,
                    ProfileDepth = 300.0,
                    ProfileLip = 27.5,
                    Thickness = 2.4,
                }.Save();
                
                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C30030,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 96.0,
                    ProfileDepth = 300.0,
                    ProfileLip = 31.5,
                    Thickness = 3.0,
                }.Save();
                


                new CSectionSteel(environment)
                {
                    Id = ENTITYID_C35030,
                    InitialState = ObjectInitState.New,
                    
                    ProfileBreadth = 125.0,
                    ProfileDepth = 350.0,
                    ProfileLip = 30.0,
                    Thickness = 3.0,
                }.Save();


                CSectionSteel item;


                item = new CSectionSteel(environment)
                {
                    Id = ENTITYID_SC20012_Unused,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 70.0,
                    ProfileDepth = 203.0,
                    ProfileLip = 21.0,
                    Thickness = 1.2,
                };
                item.PartNumber = "S" + item.PartNumber;
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new CSectionSteel(environment)
                {
                    Id = ENTITYID_SC20015_Unused,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 70.5,
                    ProfileDepth = 203.0,
                    ProfileLip = 21.5,
                    Thickness = 1.5,
                };
                item.PartNumber = "S" + item.PartNumber;
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new CSectionSteel(environment)
                {
                    Id = ENTITYID_SC20019_Unused,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 73.0,
                    ProfileDepth = 203.0,
                    ProfileLip = 23.0,
                    Thickness = 1.9,
                };
                item.PartNumber = "S" + item.PartNumber;
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new CSectionSteel(environment)
                {
                    Id = ENTITYID_SC20024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 74.5,
                    ProfileDepth = 203.0,
                    ProfileLip = 24.0,
                    Thickness = 2.4,
                };
                item.PartNumber = "S" + item.PartNumber;
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();



                item = new CSectionSteel(environment)
                {
                    Id = ENTITYID_SC25015_Unused,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 72.0,
                    ProfileDepth = 254.0,
                    ProfileLip = 22.5,
                    Thickness = 1.5,
                };
                item.PartNumber = "S" + item.PartNumber;
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new CSectionSteel(environment)
                {
                    Id = ENTITYID_SC25019_Unused,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 72.5,
                    ProfileDepth = 254.0,
                    ProfileLip = 23.0,
                    Thickness = 1.9,
                };
                item.PartNumber = "S" + item.PartNumber;
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new CSectionSteel(environment)
                {
                    Id = ENTITYID_SC25024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 74.0,
                    ProfileDepth = 254.0,
                    ProfileLip = 24.0,
                    Thickness = 2.4,
                };
                item.PartNumber = "S" + item.PartNumber;
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();





                item = new CSectionSteel(environment)
                {
                    Id = ENTITYID_SC30019,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 97.5,
                    ProfileDepth = 300.0,
                    ProfileLip = 27.5,
                    Thickness = 1.9,

                    PartNumber = "SC30019",
                };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new CSectionSteel(environment)
                {
                    Id = ENTITYID_SC30024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 99,
                    ProfileDepth = 300.0,
                    ProfileLip = 28.5,
                    Thickness = 2.4,

                    PartNumber = "SC30024",
                };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new CSectionSteel(environment)
                {
                    Id = ENTITYID_SC30030,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 100.5,
                    ProfileDepth = 300.0,
                    ProfileLip = 29.5,
                    Thickness = 3.0,

                    PartNumber = "SC30030",
                };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();



                item = new CSectionSteel(environment)
                {
                    Id = ENTITYID_SC35024,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 124.0,
                    ProfileDepth = 350.0,
                    ProfileLip = 33.5,
                    Thickness = 2.4,

                    PartNumber = "SC35024",
                };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new CSectionSteel(environment)
                {
                    Id = ENTITYID_SC35030,
                    InitialState = ObjectInitState.New,

                    
                    ProfileBreadth = 125.5,
                    ProfileDepth = 350.0,
                    ProfileLip = 34.5,
                    Thickness = 3.0,

                    PartNumber = "SC35030",
                };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();



                item = new CSectionSteel(environment)
                           {
                               Id = ENTITYID_SC40024,
                               InitialState = ObjectInitState.New,

                               
                               ProfileBreadth = 124.0,
                               ProfileDepth = 400.0,
                               ProfileLip = 33.5,
                               Thickness = 2.4,

                               PartNumber = "SC40024",
                           };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new CSectionSteel(environment)
                           {
                               Id = ENTITYID_SC40030,
                               InitialState = ObjectInitState.New,

                               
                               ProfileBreadth = 125.5,
                               ProfileDepth = 400.0,
                               ProfileLip = 34.5,
                               Thickness = 3.0,

                               PartNumber = "SC40030",
                           };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

                item = new CSectionSteel(environment)
                           {
                               Id = ENTITYID_SC40032,
                               InitialState = ObjectInitState.New,

                               
                               ProfileBreadth = 126.5,
                               ProfileDepth = 400.0,
                               ProfileLip = 34.5,
                               Thickness = 3.2,

                               PartNumber = "SC40032",
                           };
                item.PartTitle = "Supa " + item.PartTitle;
                item.Save();

            }
        }

        #endregion
    }
}
