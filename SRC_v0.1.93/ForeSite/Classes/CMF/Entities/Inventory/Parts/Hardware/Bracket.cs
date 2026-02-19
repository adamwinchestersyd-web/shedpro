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
    public class Bracket : Part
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
        public Bracket(CMFEnvironment environment, EntityInitArgs args = null)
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
            return new GenericPartUsage(environment);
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

            public const string CMF_ClassName = "ForeSite.Inventory.Bracket";

            public static readonly Guid CMF_ClassId = new Guid("7D29F442-3324-4554-B712-D0A5BD64DD7F");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new Bracket(environment, args);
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

                    Title = "Bracket",
                    Description = "Brackets that are used to join steel",
                    EntityTypeClass = typeof(EntityType),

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
                // RETURN: SUCCESS
                return OperationResult.Success;
            }

            #endregion // Entity Storage Initialisation




            #region Base Data

            // Fascia Purlin Plate (Main Building Eave Purlin)
            public static readonly Guid ENTITYID_PFPP100 = new Guid("0A6CF853-13FC-4FA0-BA3C-C6F9D15BADD1");
            public static readonly Guid ENTITYID_PFPP150 = new Guid("941B67E0-DA04-464E-99A1-CB8917E1817B");

            // Base Plate
            public static readonly Guid ENTITYID_PBP150 = new Guid("DBD09763-9609-4B7E-A933-6DFD9887AAF8");
            public static readonly Guid ENTITYID_PBP200 = new Guid("0EC80F26-8B63-4032-AA98-69685323F392");
            public static readonly Guid ENTITYID_PBP250 = new Guid("6399F3F6-D73A-4B23-8783-E938648A76FF");
            public static readonly Guid ENTITYID_PBP300 = new Guid("AC9B4EAE-ECB6-4FBE-9CBD-DAD28E4C2578");
            public static readonly Guid ENTITYID_PBP350 = new Guid("8E73086B-D292-4290-A7B5-2758C6820A4B");
            public static readonly Guid ENTITYID_PBP400 = new Guid("911E629A-C693-4F7C-AE0C-38016336F055");


            // Cast-in Base Plate
            public static readonly Guid ENTITYID_CBP150 = new Guid("3361ACB6-5892-4351-A405-A5AB40CD7A8F");
            public static readonly Guid ENTITYID_CBP200 = new Guid("D87B533E-2060-4AD5-95BC-B4C13886D470");
            public static readonly Guid ENTITYID_CBP250 = new Guid("6A3EDF41-7286-4A31-BB97-499493014453");
            public static readonly Guid ENTITYID_CBP300 = new Guid("2D89D6DC-4E40-4110-A330-E39267AE499C");
            public static readonly Guid ENTITYID_CBP350 = new Guid("BF44EBBB-A1A1-4EE4-85DE-CEE66B68255D");
            public static readonly Guid ENTITYID_CBP400 = new Guid("1295F6B0-3A0D-49CB-B62E-563B6FECD183");


            // Knee Plates
            public static readonly Guid ENTITYID_PKP15010G = new Guid("71AAB156-9F81-4E25-8D9C-A73B28AC7E98");
            public static readonly Guid ENTITYID_PKP15010R = new Guid("F28F071C-59FA-428F-BA77-B13720219286");
            public static readonly Guid ENTITYID_PKP15015G = new Guid("F0EE4088-5E99-486B-811C-57DB0DFE524F");
            public static readonly Guid ENTITYID_PKP15015R = new Guid("17CB4FBC-1934-46CF-A402-E80F7819E452");
            public static readonly Guid ENTITYID_PKP15020G = new Guid("87D15435-772E-4837-9F99-439B9F8C8F40");
            public static readonly Guid ENTITYID_PKP15020R = new Guid("79683D04-F500-4621-AC94-AB397EDA7097");
            public static readonly Guid ENTITYID_PKP15025G = new Guid("DFF75B0A-9155-4D45-ABB6-394402C79E8D");
            public static readonly Guid ENTITYID_PKP15025R = new Guid("24F129D1-35D8-4B6B-86BC-D42B2B4401FD");
            public static readonly Guid ENTITYID_PKP15030G = new Guid("09C62434-50A3-4C7D-887D-A1A7E4F9D83F");
            public static readonly Guid ENTITYID_PKP15030R = new Guid("3B861807-8714-4BCA-AB30-D51BD76F9D4B");

            public static readonly Guid ENTITYID_PKP20010G = new Guid("243AD867-4E31-4FBE-BB0D-19A1A85D156E");
            public static readonly Guid ENTITYID_PKP20010R = new Guid("8815CF28-DAEC-4CE5-803D-217879EEBD2B");
            public static readonly Guid ENTITYID_PKP20015G = new Guid("F06927BD-0A7C-49AC-9908-87FC734F37B9");
            public static readonly Guid ENTITYID_PKP20015R = new Guid("7E41BD1A-ACDB-4454-9E27-4A4E4C78B117");
            public static readonly Guid ENTITYID_PKP20020G = new Guid("9F5B47A1-AC6D-47B3-979B-C8B95072888A");
            public static readonly Guid ENTITYID_PKP20020R = new Guid("5F95F7C5-14E8-42FB-A294-DAB49F0E3D7C");
            public static readonly Guid ENTITYID_PKP20025G = new Guid("A1E16D75-0945-423C-8D4C-6D2DF2D6C95E");
            public static readonly Guid ENTITYID_PKP20025R = new Guid("AD4A3F62-4E0E-47C6-B287-49EAC5FF6BD1");
            public static readonly Guid ENTITYID_PKP20030G = new Guid("83B3663E-170E-4C57-9DDD-2CB9F0F54719");
            public static readonly Guid ENTITYID_PKP20030R = new Guid("B28AD960-2FC1-4008-AE0A-B72275398B24");

            public static readonly Guid ENTITYID_PKP25010G = new Guid("5A0E1C65-24F3-4E58-BB38-6C949229256D");
            public static readonly Guid ENTITYID_PKP25010R = new Guid("B86CCA13-437C-4834-B7BE-FEC5BB03BF23");
            public static readonly Guid ENTITYID_PKP25015G = new Guid("C673668B-5B86-47AF-B4CD-F5835D82E61A");
            public static readonly Guid ENTITYID_PKP25015R = new Guid("F3CBC419-E2FE-4093-B97D-3CE3EFE558BF");
            public static readonly Guid ENTITYID_PKP25020G = new Guid("2571DEDA-4260-4E4D-B350-03138ABB2C7C");
            public static readonly Guid ENTITYID_PKP25020R = new Guid("05BB0D72-0050-4956-A56D-4516094C9DB3");
            public static readonly Guid ENTITYID_PKP25025G = new Guid("F720819A-1685-43D1-A7CA-EE7F4FCDD668");
            public static readonly Guid ENTITYID_PKP25025R = new Guid("B9A74BA3-3783-4043-BBC8-913FB39146F2");
            public static readonly Guid ENTITYID_PKP25030G = new Guid("0DDFF3C7-3DCC-41D0-BB6C-3763F3906DFF");
            public static readonly Guid ENTITYID_PKP25030R = new Guid("7E851269-7E59-4A8E-AAF6-CC3A079499E7");

            public static readonly Guid ENTITYID_PKP30010G = new Guid("DC51592D-918F-4B2B-B686-E2CCBB3ADA2A");
            public static readonly Guid ENTITYID_PKP30010R = new Guid("78DB42A1-6B32-4CAA-A059-329C796AB699");
            public static readonly Guid ENTITYID_PKP30015G = new Guid("AC840B70-33E7-478E-BFE0-34156EFBE054");
            public static readonly Guid ENTITYID_PKP30015R = new Guid("123411C6-AFCC-428E-8E5D-A4D14CFC07C8");
            public static readonly Guid ENTITYID_PKP30020G = new Guid("6E3FF694-6546-44E0-AA8A-E8B5AABA4A2D");
            public static readonly Guid ENTITYID_PKP30020R = new Guid("AF33F6F7-E7F0-407C-9724-98EC2B87F732");
            public static readonly Guid ENTITYID_PKP30025G = new Guid("99AEE721-3D13-40B5-B1F8-0A5CAD876D3C");
            public static readonly Guid ENTITYID_PKP30025R = new Guid("3B4B6BCC-0067-4430-989C-769BFD40C39D");
            public static readonly Guid ENTITYID_PKP30030G = new Guid("CA12BA39-2447-4AC3-80C2-A88FE9C9A433");
            public static readonly Guid ENTITYID_PKP30030R = new Guid("3E3A6CA2-4D37-4AFF-ACAE-9B0ABA91A956");

            public static readonly Guid ENTITYID_PKP35010G = new Guid("9DDDEBD7-1D4A-4CE3-807B-9EAB097A1894");
            public static readonly Guid ENTITYID_PKP35010R = new Guid("F46ADD97-EC26-48CD-9182-728AC900AA13");
            public static readonly Guid ENTITYID_PKP35015G = new Guid("AA46948E-90EF-4C82-987E-B4FE96D2206A");
            public static readonly Guid ENTITYID_PKP35015R = new Guid("AD7222EE-A95F-4575-9162-CF0F709AB34B");
            public static readonly Guid ENTITYID_PKP35020G = new Guid("F3F28FF0-60FD-4FE3-815B-6037A03AFD04");
            public static readonly Guid ENTITYID_PKP35020R = new Guid("6CB612A2-14FD-4B33-8A63-1C3971A2717E");
            public static readonly Guid ENTITYID_PKP35025G = new Guid("49DC439E-1570-4C0F-A4CE-A8C7FF0AD446");
            public static readonly Guid ENTITYID_PKP35025R = new Guid("ED1C233A-986E-412C-BC83-E1072FB3AF05");
            public static readonly Guid ENTITYID_PKP35030G = new Guid("39EC2885-5A44-4F48-B172-1F1FE84228AE");
            public static readonly Guid ENTITYID_PKP35030R = new Guid("58108A0F-D00A-4D64-979E-446CBCCC8BFC");

            public static readonly Guid ENTITYID_PKP40010G = new Guid("0C0BA62D-6868-4499-AFF0-C558CE4C3F3E");
            public static readonly Guid ENTITYID_PKP40010R = new Guid("170D4085-4866-4D99-AE30-3CD65E7BAA1A");
            public static readonly Guid ENTITYID_PKP40015G = new Guid("D2896D56-FD27-4A31-82CB-7ECAF1798B6E");
            public static readonly Guid ENTITYID_PKP40015R = new Guid("21CC7D79-98D6-4F7B-806D-5649207B1CF3");
            public static readonly Guid ENTITYID_PKP40020G = new Guid("882F9195-E0DE-4F1D-A1B5-2530AD420AE9");
            public static readonly Guid ENTITYID_PKP40020R = new Guid("F963CA5E-A4BF-48A2-B1D3-D8EFAC6CAB3B");
            public static readonly Guid ENTITYID_PKP40025G = new Guid("478A9D99-9F5E-4743-8877-A92C17890CEC");
            public static readonly Guid ENTITYID_PKP40025R = new Guid("1B95994F-2F3D-48F0-9F01-931D6738A98A");
            public static readonly Guid ENTITYID_PKP40030G = new Guid("ED20C89E-8A4D-49C3-951E-DE01D19E51F7");
            public static readonly Guid ENTITYID_PKP40030R = new Guid("B1079E0B-5307-4284-BEF7-BE40AA769802");


            // Apex Plates
            public static readonly Guid ENTITYID_PAP15010 = new Guid("6E98D4A4-0491-4AED-A04E-E8F6C70F530D");
            public static readonly Guid ENTITYID_PAP15015 = new Guid("8F221210-9887-40F6-8F0B-3D4C2A4A6EC2");
            public static readonly Guid ENTITYID_PAP15020 = new Guid("4717311D-C665-4576-81C9-8DF4E3DF78ED");
            public static readonly Guid ENTITYID_PAP15025 = new Guid("547242D5-BE50-402C-935A-8775579528C0");
            public static readonly Guid ENTITYID_PAP15030 = new Guid("25CA01CA-B54D-4B5B-AA05-AD23B9293BDB");
            
            public static readonly Guid ENTITYID_PAP20010 = new Guid("AFA9B4DA-BA5F-4C4F-8EDE-1B6518E5BB21");
            public static readonly Guid ENTITYID_PAP20015 = new Guid("FF819348-D1FE-443A-B4A7-6E33AF60C3B3");
            public static readonly Guid ENTITYID_PAP20020 = new Guid("28EF1A25-9F1B-42F5-81E6-9FF51ED775D2");
            public static readonly Guid ENTITYID_PAP20025 = new Guid("E1219010-D264-466F-B1FE-01555267A189");
            public static readonly Guid ENTITYID_PAP20030 = new Guid("BC2F5AA5-76DD-45E8-9F3C-31877B50F7F4");

            public static readonly Guid ENTITYID_PAP25010 = new Guid("71C38E8C-EA56-4AEE-8977-8CC3A911D46D");
            public static readonly Guid ENTITYID_PAP25015 = new Guid("01335025-43A1-4DDB-B8CE-3231EE12DAF2");
            public static readonly Guid ENTITYID_PAP25020 = new Guid("C8E1D7C8-3F7E-462E-8DA0-675AC2D19903");
            public static readonly Guid ENTITYID_PAP25025 = new Guid("028F91F4-DAB2-4B7D-966E-179834EB0DDA");
            public static readonly Guid ENTITYID_PAP25030 = new Guid("99A0EF61-55DE-4843-8A3A-EAA2468D3FF3");

            public static readonly Guid ENTITYID_PAP30010 = new Guid("466A4778-5853-4014-B20C-C83231BA863B");
            public static readonly Guid ENTITYID_PAP30015 = new Guid("5E5BC707-E260-4036-BFEB-0C1E4218F174");
            public static readonly Guid ENTITYID_PAP30020 = new Guid("108D18B6-696C-4F49-9395-BADEBFEAE50B");
            public static readonly Guid ENTITYID_PAP30025 = new Guid("B3416A12-0809-4421-AF07-30D31658B1D4");
            public static readonly Guid ENTITYID_PAP30030 = new Guid("EACA9D55-49F9-4C13-8CA8-90296DD4A235");

            public static readonly Guid ENTITYID_PAP35010 = new Guid("CB2E22E3-6C42-4F34-AFBB-A71C4ED3C4E5");
            public static readonly Guid ENTITYID_PAP35015 = new Guid("8D8C6A04-6358-4F48-93F3-C04870BC9BBE");
            public static readonly Guid ENTITYID_PAP35020 = new Guid("ED3C32B0-A43F-48B7-B694-DC60873A2511");
            public static readonly Guid ENTITYID_PAP35025 = new Guid("87AB6721-3AA6-4A1D-99F8-C46CA28426CE");
            public static readonly Guid ENTITYID_PAP35030 = new Guid("020620A0-8244-4E69-A9A2-F72165CEA69B");

            public static readonly Guid ENTITYID_PAP40010 = new Guid("4B27BCE7-C75E-45BF-A407-C9FFE7AADD1F");
            public static readonly Guid ENTITYID_PAP40015 = new Guid("53F88CCF-D61F-477D-9B6B-D470E1A93925");
            public static readonly Guid ENTITYID_PAP40020 = new Guid("C995A44F-C9B9-45B7-9929-35AB7F919174");
            public static readonly Guid ENTITYID_PAP40025 = new Guid("50B85214-0DCC-4F0F-94A7-C735DB3DE5CE");
            public static readonly Guid ENTITYID_PAP40030 = new Guid("66E3C5C2-5D05-4E0B-8FEE-F86FA0287DF1");


            // Raking Beam Corner Plates
            public static readonly Guid ENTITYID_PRBCP150G = new Guid("5B86A06C-7F1F-4080-A035-4AC2921153EB");
            public static readonly Guid ENTITYID_PRBCP150R = new Guid("943E1BF5-F379-41B3-AA0B-576100239895");
            public static readonly Guid ENTITYID_PRBCP200G = new Guid("2DC865E3-A437-49D0-8A93-E61C91AC73D2");
            public static readonly Guid ENTITYID_PRBCP200R = new Guid("5F91C5F8-CB44-4348-962A-A83ABEE6F0EA");
            public static readonly Guid ENTITYID_PRBCP250G = new Guid("AF06D64C-69D7-4A5B-A720-6D5A40DA19EF");
            public static readonly Guid ENTITYID_PRBCP250R = new Guid("B9884249-83A2-4268-AFE4-696B46E44712");
            public static readonly Guid ENTITYID_PRBCP300G = new Guid("DB464B65-430A-4B74-81FB-06CCABCFA4CE");
            public static readonly Guid ENTITYID_PRBCP300R = new Guid("8AF82A07-5359-4D82-9D9E-5A384C66C2D0");
            public static readonly Guid ENTITYID_PRBCP350G = new Guid("AEE508B2-60EA-414B-89D7-0728E0203E23");
            public static readonly Guid ENTITYID_PRBCP350R = new Guid("29A40D53-06C3-4425-BFE2-8F05F2A8C13D");
            public static readonly Guid ENTITYID_PRBCP400G = new Guid("F1D241C2-B0EB-45C7-B509-87B1FA230A5E");
            public static readonly Guid ENTITYID_PRBCP400R = new Guid("6A374944-DD45-4AAB-946E-9AB7BE4CF288");

            // Raking Beam Rafter Plates
            public static readonly Guid ENTITYID_PRBRP15010G = new Guid("8302E79A-7630-4BAF-BE09-6DADA9F5CD9C");
            public static readonly Guid ENTITYID_PRBRP15010R = new Guid("0BD0651D-AD88-47B4-A4FE-2C6F1DF485DB");
            public static readonly Guid ENTITYID_PRBRP15015G = new Guid("65848C59-CE29-4AC6-AE36-F4000796408A");
            public static readonly Guid ENTITYID_PRBRP15015R = new Guid("7F2F6467-65B5-40D0-B9F3-AC6B17DD5693");
            public static readonly Guid ENTITYID_PRBRP15020G = new Guid("FC47D87F-C6A6-4EF7-B6E9-7D0CE030690D");
            public static readonly Guid ENTITYID_PRBRP15020R = new Guid("91941D2A-F024-4F63-A916-E3D823EEC4E2");
            public static readonly Guid ENTITYID_PRBRP15025G = new Guid("A38C04D1-3425-4B5C-B24B-B2649600B932");
            public static readonly Guid ENTITYID_PRBRP15025R = new Guid("97A217B6-3372-436B-94D9-B2C179F9D039");
            public static readonly Guid ENTITYID_PRBRP15030G = new Guid("A833AF0A-2AD3-4A71-9FE5-8C2CB6D09475");
            public static readonly Guid ENTITYID_PRBRP15030R = new Guid("0F4552E5-202D-4E0D-8BD1-B8221067F98A");

            public static readonly Guid ENTITYID_PRBRP20010G = new Guid("2D0E7F45-B9C1-4183-BEB4-ACFAFE7DC3BB");
            public static readonly Guid ENTITYID_PRBRP20010R = new Guid("4DD9A477-911F-4021-B713-0BADE082C093");
            public static readonly Guid ENTITYID_PRBRP20015G = new Guid("99D94A94-CCE3-4C45-8E40-52F71900F076");
            public static readonly Guid ENTITYID_PRBRP20015R = new Guid("29E15D40-2FB0-4B2C-A61A-FDE32263953A");
            public static readonly Guid ENTITYID_PRBRP20020G = new Guid("76F98CE0-6E67-4F5D-AA81-6F2CA7E785DF");
            public static readonly Guid ENTITYID_PRBRP20020R = new Guid("343EA000-9E83-4243-8F8F-0DC251DC2B36");
            public static readonly Guid ENTITYID_PRBRP20025G = new Guid("F32AF920-02F1-493E-A803-D6AB43C6C474");
            public static readonly Guid ENTITYID_PRBRP20025R = new Guid("569B0B99-6398-49B3-999D-26A526199437");
            public static readonly Guid ENTITYID_PRBRP20030G = new Guid("DBFB007E-F484-4044-A0DC-9DE982A3031A");
            public static readonly Guid ENTITYID_PRBRP20030R = new Guid("45583698-F853-4524-A96F-D171A4DF2DC7");

            public static readonly Guid ENTITYID_PRBRP25010G = new Guid("F7360D68-59E6-4661-A45C-E0178EA00790");
            public static readonly Guid ENTITYID_PRBRP25010R = new Guid("8C65A324-54C6-457B-AF12-19A11A34F220");
            public static readonly Guid ENTITYID_PRBRP25015G = new Guid("A79D3362-5485-4A56-A2F3-E107D304F51D");
            public static readonly Guid ENTITYID_PRBRP25015R = new Guid("467D6158-E2B2-4763-BF8E-AC43CFC1DAE9");
            public static readonly Guid ENTITYID_PRBRP25020G = new Guid("52B02EC2-E042-42C9-98AD-A66A0F1E34BE");
            public static readonly Guid ENTITYID_PRBRP25020R = new Guid("A1029EC4-2E7D-4F60-967F-A3B16A9B1E98");
            public static readonly Guid ENTITYID_PRBRP25025G = new Guid("7BAEB274-708E-42F7-BCD0-536EC1C85743");
            public static readonly Guid ENTITYID_PRBRP25025R = new Guid("949D18FE-64F4-4CA6-B87B-3DFEAAC7D68E");
            public static readonly Guid ENTITYID_PRBRP25030G = new Guid("7142A861-CD5C-446E-9F7B-61B0AD6D48F5");
            public static readonly Guid ENTITYID_PRBRP25030R = new Guid("497F9C1A-4F52-48E9-8ADB-1AAB333643E6");

            public static readonly Guid ENTITYID_PRBRP30010G = new Guid("960E4FB0-E9C3-4F70-BF27-C896EA40C05A");
            public static readonly Guid ENTITYID_PRBRP30010R = new Guid("0F28FE51-0E29-48C6-9C3E-415D12B2E9B8");
            public static readonly Guid ENTITYID_PRBRP30015G = new Guid("24090B90-E932-4CEC-8EB8-789F529F3EB2");
            public static readonly Guid ENTITYID_PRBRP30015R = new Guid("EFE9D659-0AAE-4BD8-91E2-F6EAEDCAA1AC");
            public static readonly Guid ENTITYID_PRBRP30020G = new Guid("22FB457F-834D-44B6-9225-7C4D5D82DD75");
            public static readonly Guid ENTITYID_PRBRP30020R = new Guid("58709A56-D686-4474-B027-64DC910A08E2");
            public static readonly Guid ENTITYID_PRBRP30025G = new Guid("9FFEE544-357D-4656-BB4E-1B76544A550F");
            public static readonly Guid ENTITYID_PRBRP30025R = new Guid("235C7A38-E77C-4465-A535-FCC3605BD3F9");
            public static readonly Guid ENTITYID_PRBRP30030G = new Guid("58A6C514-27E2-48B5-89F9-0650DA1F30CD");
            public static readonly Guid ENTITYID_PRBRP30030R = new Guid("FCC995F0-3B0A-4BBF-B0FE-288846D26837");

            public static readonly Guid ENTITYID_PRBRP35010G = new Guid("151B1C3D-C42E-4878-BBFB-63ABCB853C58");
            public static readonly Guid ENTITYID_PRBRP35010R = new Guid("F5485FF1-E3BD-400F-A033-03F70A68472D");
            public static readonly Guid ENTITYID_PRBRP35015G = new Guid("F5DAD152-862F-4C00-B5C2-D325C111A13B");
            public static readonly Guid ENTITYID_PRBRP35015R = new Guid("49B703DB-F944-4AC5-A6CE-4FD1CFC35225");
            public static readonly Guid ENTITYID_PRBRP35020G = new Guid("5D80F1B3-EEC2-4E83-A487-47DCCDF3B6C2");
            public static readonly Guid ENTITYID_PRBRP35020R = new Guid("A6D06CDC-51AC-4FD2-9355-0AE2E1870070");
            public static readonly Guid ENTITYID_PRBRP35025G = new Guid("8714B257-E375-4C04-AE2F-F8E4CC331C37");
            public static readonly Guid ENTITYID_PRBRP35025R = new Guid("46AAD7F7-55F9-4BD4-AB77-E05AF6F246D2");
            public static readonly Guid ENTITYID_PRBRP35030G = new Guid("6DBF3754-35F4-4400-B0B6-30FE60541E75");
            public static readonly Guid ENTITYID_PRBRP35030R = new Guid("662B5DC4-2C70-4561-B02C-908A1149CADB");

            public static readonly Guid ENTITYID_PRBRP40010G = new Guid("A883006C-7DE3-4885-895D-FA6E8603F187");
            public static readonly Guid ENTITYID_PRBRP40010R = new Guid("A07B2272-3FBB-46A6-9DC6-9DDEA61686E6");
            public static readonly Guid ENTITYID_PRBRP40015G = new Guid("5ABAB2F9-76C2-4479-AA5F-8CD485DB1195");
            public static readonly Guid ENTITYID_PRBRP40015R = new Guid("9C8F6B57-612B-45EB-9546-76F8F667C72C");
            public static readonly Guid ENTITYID_PRBRP40020G = new Guid("CF0B8B02-9391-4A22-BEC9-F65F95FC59D1");
            public static readonly Guid ENTITYID_PRBRP40020R = new Guid("9FE7CF4A-4384-445F-ACDD-03AA2C8FEA9E");
            public static readonly Guid ENTITYID_PRBRP40025G = new Guid("8C00DF7E-FDEB-4E56-8BCD-BC3CF5606437");
            public static readonly Guid ENTITYID_PRBRP40025R = new Guid("D2573862-A241-4A81-8FB9-8598737401B4");
            public static readonly Guid ENTITYID_PRBRP40030G = new Guid("939234D1-156A-4B69-B4DF-FA8EF9E45353");
            public static readonly Guid ENTITYID_PRBRP40030R = new Guid("099230ED-B1DE-4115-B49F-828E9817EDF5");


            public static readonly Guid ENTITYID_ACB100 = new Guid("48000158-17F8-49F1-84BF-B04A8CAB3D0B");
            public static readonly Guid ENTITYID_ACB150 = new Guid("3079130E-03DB-46B6-92DB-CAA207456447");
            public static readonly Guid ENTITYID_ACB200 = new Guid("E16742AC-FF89-47BE-B640-D4D60CFEB934");
            public static readonly Guid ENTITYID_ACB250 = new Guid("95D41D71-FC95-4D0B-8926-4D35ECBB329C");
            public static readonly Guid ENTITYID_ACB300 = new Guid("7AF0E645-230F-4DA1-AA40-BD2912027C6E");
            public static readonly Guid ENTITYID_ACB350 = new Guid("102621EB-65ED-4172-9382-966352FA047A"); // Unused at present, but configured in part schedules for high wind codes (if ever using large size profiles)
            public static readonly Guid ENTITYID_ACB400 = new Guid("D2FADB82-27D9-46D7-A0F7-AE328FA4F40E"); // Unused at present, but configured in part schedules for high wind codes (if ever using large size profiles)


            public static readonly Guid ENTITYID_GPB100 = new Guid("E116E38E-C85A-4C30-AF72-19A871A1C9A4");
            public static readonly Guid ENTITYID_GPB150 = new Guid("13F930C5-BBCE-4241-846B-6520963EC50B");
            public static readonly Guid ENTITYID_GPB200 = new Guid("78CE8691-8F72-41CB-A6A2-0AD12488F56D");
            public static readonly Guid ENTITYID_GPB250 = new Guid("9E27864D-40C5-40FE-B91A-891A9782F85A");
            public static readonly Guid ENTITYID_GPB300 = new Guid("1B2CBF1E-7150-4C51-A877-ED00EFBF74FC");
            public static readonly Guid ENTITYID_GPB350_Unused = new Guid("9AFCE685-94F9-4472-8FCA-D2787D33BDF3");
            public static readonly Guid ENTITYID_GPB400_Unused = new Guid("B288FD6F-D6FA-4305-8BEB-01EFBAA31002");



            public static readonly Guid ENTITYID_QuadHiGutterBracket = new Guid("D0118F62-0A31-42BB-8BA4-AD7CC3D677F3");
            public static readonly Guid ENTITYID_QuadLoGutterBracket_Unused = new Guid("7925E719-5AD0-4EE9-B977-09057B890B55");
            public static readonly Guid ENTITYID_TrimlineGutterBracket = new Guid("85E0D09E-8DAD-4FFB-8FC5-9C0A84D1AF75");

            public static readonly Guid ENTITYID_LB15 = new Guid("0B6A116A-71D3-4F18-9E5D-4F197DB3A759");
            public static readonly Guid ENTITYID_LB20 = new Guid("D526A69A-E436-434B-B045-7A7D6B87B205");
            public static readonly Guid ENTITYID_LB25 = new Guid("292FE812-0612-4B3E-A7D6-8C756559E2B3");
            public static readonly Guid ENTITYID_LB30 = new Guid("6B0BBFE5-123F-46D6-B853-F03C7D2BE86E");
            public static readonly Guid ENTITYID_LB35 = new Guid("729639C2-ABFA-4BAC-88D7-41EF5D5F503D");
            public static readonly Guid ENTITYID_LB40 = new Guid("E484AAAB-C303-4FEA-B986-EA4D924B0EF1");

            /// <summary>
            /// Initialises standard brackets
            /// </summary>
            /// <param name="environment"></param>
            public static void CreateBaseData(StorageSchemaStatusInfo status, CMFEnvironment environment)
            {
                CMFObjectSaveArgs recursiveSaveArgs = new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllChildren};

                new Bracket(environment)
                {
                    Id = ENTITYID_PFPP100,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PFPP100",
                    PartTitle = "Eave Purlin Bracket: 100mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PFPP150,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PFPP150",
                    PartTitle = "Eave Purlin Bracket: 150mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                // Base Plates
                new Bracket(environment)
                {
                    Id = ENTITYID_PBP150,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PBP150",
                    PartTitle = "Base Plate: 150mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PBP200,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PBP200",
                    PartTitle = "Base Plate: 200mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PBP250,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PBP250",
                    PartTitle = "Base Plate: 250mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PBP300,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PBP300",
                    PartTitle = "Base Plate: 300mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PBP350,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PBP350",
                    PartTitle = "Base Plate: 350mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PBP400,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PBP400",
                    PartTitle = "Base Plate: 400mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);


                // Cast-in Base Plates
                new Bracket(environment)
                {
                    Id = ENTITYID_CBP150,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "CBP150",
                    PartTitle = "Cast-in Base Plate: 150mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_CBP200,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "CBP200",
                    PartTitle = "Cast-in Base Plate: 200mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_CBP250,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "CBP250",
                    PartTitle = "Cast-in Base Plate: 250mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_CBP300,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "CBP300",
                    PartTitle = "Cast-in Base Plate: 300mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_CBP350,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "CBP350",
                    PartTitle = "Cast-in Base Plate: 350mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_CBP400,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "CBP400",
                    PartTitle = "Cast-in Base Plate: 400mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);


                // Knee Plates: 150mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP15010G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP15010G",
                    PartTitle = "Knee Plate: 150mm Profile, 10 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP15010R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP15010R",
                    PartTitle = "Knee Plate: 150mm Profile, 10 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PKP15015G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP15015G",
                    PartTitle = "Knee Plate: 150mm Profile, 15 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP15015R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP15015R",
                    PartTitle = "Knee Plate: 150mm Profile, 15 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PKP15020G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP15020G",
                    PartTitle = "Knee Plate: 150mm Profile, 20 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP15020R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP15020R",
                    PartTitle = "Knee Plate: 150mm Profile, 20 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PKP15025G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP15025G",
                    PartTitle = "Knee Plate: 150mm Profile, 25 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP15025R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP15025R",
                    PartTitle = "Knee Plate: 150mm Profile, 25 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PKP15030G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP15030G",
                    PartTitle = "Knee Plate: 150mm Profile, 30 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP15030R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP15030R",
                    PartTitle = "Knee Plate: 150mm Profile, 30 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);



                // Knee Plates: 200mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP20010G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP20010G",
                    PartTitle = "Knee Plate: 200mm Profile, 10 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP20010R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP20010R",
                    PartTitle = "Knee Plate: 200mm Profile, 10 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PKP20015G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP20015G",
                    PartTitle = "Knee Plate: 200mm Profile, 15 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP20015R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP20015R",
                    PartTitle = "Knee Plate: 200mm Profile, 15 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PKP20020G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP20020G",
                    PartTitle = "Knee Plate: 200mm Profile, 20 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP20020R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP20020R",
                    PartTitle = "Knee Plate: 200mm Profile, 20 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PKP20025G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP20025G",
                    PartTitle = "Knee Plate: 200mm Profile, 25 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP20025R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP20025R",
                    PartTitle = "Knee Plate: 200mm Profile, 25 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PKP20030G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP20030G",
                    PartTitle = "Knee Plate: 200mm Profile, 30 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP20030R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP20030R",
                    PartTitle = "Knee Plate: 200mm Profile, 30 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);



                // Knee Plates: 250mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP25010G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP25010G",
                    PartTitle = "Knee Plate: 250mm Profile, 10 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP25010R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP25010R",
                    PartTitle = "Knee Plate: 250mm Profile, 10 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PKP25015G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP25015G",
                    PartTitle = "Knee Plate: 250mm Profile, 15 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP25015R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP25015R",
                    PartTitle = "Knee Plate: 250mm Profile, 15 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PKP25020G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP25020G",
                    PartTitle = "Knee Plate: 250mm Profile, 20 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP25020R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP25020R",
                    PartTitle = "Knee Plate: 250mm Profile, 20 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PKP25025G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP25025G",
                    PartTitle = "Knee Plate: 250mm Profile, 25 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP25025R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP25025R",
                    PartTitle = "Knee Plate: 250mm Profile, 25 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PKP25030G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP25030G",
                    PartTitle = "Knee Plate: 250mm Profile, 30 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP25030R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP25030R",
                    PartTitle = "Knee Plate: 250mm Profile, 30 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);



                // Knee Plates: 300mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP30010G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP30010G",
                    PartTitle = "Knee Plate: 300mm Profile, 10 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP30010R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP30010R",
                    PartTitle = "Knee Plate: 300mm Profile, 10 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);


                // Knee Plates: 350mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP35010G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP35010G",
                    PartTitle = "Knee Plate: 350mm Profile, 10 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP35010R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP35010R",
                    PartTitle = "Knee Plate: 350mm Profile, 10 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                // Knee Plates: 400mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP40010G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP40010G",
                    PartTitle = "Knee Plate: 400mm Profile, 10 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PKP40010R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PKP40010R",
                    PartTitle = "Knee Plate: 400mm Profile, 10 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);



                // Apex Plates: 150mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP15010,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP15010",
                    PartTitle = "Apex Plate: 150mm Profile, 10 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP15015,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP15015",
                    PartTitle = "Apex Plate: 150mm Profile, 15 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP15020,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP15020",
                    PartTitle = "Apex Plate: 150mm Profile, 20 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP15025,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP15025",
                    PartTitle = "Apex Plate: 150mm Profile, 25 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP15030,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP15030",
                    PartTitle = "Apex Plate: 150mm Profile, 30 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);


                // Apex Plates: 200mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP20010,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP20010",
                    PartTitle = "Apex Plate: 200mm Profile, 10 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP20015,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP20015",
                    PartTitle = "Apex Plate: 200mm Profile, 15 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP20020,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP20020",
                    PartTitle = "Apex Plate: 200mm Profile, 20 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP20025,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP20025",
                    PartTitle = "Apex Plate: 200mm Profile, 25 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP20030,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP20030",
                    PartTitle = "Apex Plate: 200mm Profile, 30 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                // Apex Plates: 250mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP25010,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP25010",
                    PartTitle = "Apex Plate: 250mm Profile, 10 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP25015,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP25015",
                    PartTitle = "Apex Plate: 250mm Profile, 15 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP25020,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP25020",
                    PartTitle = "Apex Plate: 250mm Profile, 20 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP25025,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP25025",
                    PartTitle = "Apex Plate: 250mm Profile, 25 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP25030,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP25030",
                    PartTitle = "Apex Plate: 250mm Profile, 30 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);


                // Apex Plates: 300mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP30010,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP30010",
                    PartTitle = "Apex Plate: 300mm Profile, 10 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                // Apex Plates: 350mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP35010,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP35010",
                    PartTitle = "Apex Plate: 350mm Profile, 10 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                // Apex Plates: 400mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PAP40010,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PAP40010",
                    PartTitle = "Apex Plate: 400mm Profile, 10 degree Pitch",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);



                #region Raking Beam Column Plates
                // --------------------------------------------------------------------------

                // Raking Beam Column Plates: 150mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBCP150G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBCP150G",
                    PartTitle = "Raking Beam Column Plate: 150mm Profile, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBCP150R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBCP150R",
                    PartTitle = "Raking Beam Column Plate: 150mm Profile, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                // Raking Beam Column Plates: 200mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBCP200G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBCP200G",
                    PartTitle = "Raking Beam Column Plate: 200mm Profile, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBCP200R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBCP200R",
                    PartTitle = "Raking Beam Column Plate: 200mm Profile, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                // Raking Beam Column Plates: 250mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBCP250G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBCP250G",
                    PartTitle = "Raking Beam Column Plate: 250mm Profile, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBCP250R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBCP250R",
                    PartTitle = "Raking Beam Column Plate: 250mm Profile, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                // Raking Beam Column Plates: 300mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBCP300G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBCP300G",
                    PartTitle = "Raking Beam Column Plate: 300mm Profile, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBCP300R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBCP300R",
                    PartTitle = "Raking Beam Column Plate: 300mm Profile, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                // Raking Beam Column Plates: 350mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBCP350G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBCP350G",
                    PartTitle = "Raking Beam Column Plate: 350mm Profile, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBCP350R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBCP350R",
                    PartTitle = "Raking Beam Column Plate: 350mm Profile, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                // Raking Beam Column Plates: 400mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBCP400G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBCP400G",
                    PartTitle = "Raking Beam Column Plate: 400mm Profile, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBCP400R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBCP400R",
                    PartTitle = "Raking Beam Column Plate: 400mm Profile, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                #endregion // Raking Beam Column Plates


                #region Raking Beam Rafter Plates
                // --------------------------------------------------------------------------

                #region Raking Beam Rafter Plates: 150mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP15010G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP15010G",
                    PartTitle = "Raking Beam Rafter Plate: 150mm Profile, 10 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP15010R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP15010R",
                    PartTitle = "Raking Beam Rafter Plate: 150mm Profile, 10 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP15015G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP15015G",
                    PartTitle = "Raking Beam Rafter Plate: 150mm Profile, 15 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP15015R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP15015R",
                    PartTitle = "Raking Beam Rafter Plate: 150mm Profile, 15 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP15020G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP15020G",
                    PartTitle = "Raking Beam Rafter Plate: 150mm Profile, 20 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP15020R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP15020R",
                    PartTitle = "Raking Beam Rafter Plate: 150mm Profile, 20 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP15025G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP15025G",
                    PartTitle = "Raking Beam Rafter Plate: 150mm Profile, 25 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP15025R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP15025R",
                    PartTitle = "Raking Beam Rafter Plate: 150mm Profile, 25 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP15030G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP15030G",
                    PartTitle = "Raking Beam Rafter Plate: 150mm Profile, 30 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP15030R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP15030R",
                    PartTitle = "Raking Beam Rafter Plate: 150mm Profile, 30 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                #endregion // Raking Beam Rafter Plates: 150mm Profile


                #region Raking Beam Rafter Plates: 200mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP20010G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP20010G",
                    PartTitle = "Raking Beam Rafter Plate: 200mm Profile, 10 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP20010R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP20010R",
                    PartTitle = "Raking Beam Rafter Plate: 200mm Profile, 10 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP20015G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP20015G",
                    PartTitle = "Raking Beam Rafter Plate: 200mm Profile, 15 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP20015R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP20015R",
                    PartTitle = "Raking Beam Rafter Plate: 200mm Profile, 15 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP20020G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP20020G",
                    PartTitle = "Raking Beam Rafter Plate: 200mm Profile, 20 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP20020R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP20020R",
                    PartTitle = "Raking Beam Rafter Plate: 200mm Profile, 20 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP20025G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP20025G",
                    PartTitle = "Raking Beam Rafter Plate: 200mm Profile, 25 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP20025R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP20025R",
                    PartTitle = "Raking Beam Rafter Plate: 200mm Profile, 25 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP20030G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP20030G",
                    PartTitle = "Raking Beam Rafter Plate: 200mm Profile, 30 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP20030R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP20030R",
                    PartTitle = "Raking Beam Rafter Plate: 200mm Profile, 30 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                #endregion Raking Beam Rafter Plates: 200mm Profile

                #region Raking Beam Rafter Plates: 250mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP25010G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP25010G",
                    PartTitle = "Raking Beam Rafter Plate: 250mm Profile, 10 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP25010R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP25010R",
                    PartTitle = "Raking Beam Rafter Plate: 250mm Profile, 10 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP25015G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP25015G",
                    PartTitle = "Raking Beam Rafter Plate: 250mm Profile, 15 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP25015R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP25015R",
                    PartTitle = "Raking Beam Rafter Plate: 250mm Profile, 15 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP25020G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP25020G",
                    PartTitle = "Raking Beam Rafter Plate: 250mm Profile, 20 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP25020R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP25020R",
                    PartTitle = "Raking Beam Rafter Plate: 250mm Profile, 20 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP25025G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP25025G",
                    PartTitle = "Raking Beam Rafter Plate: 250mm Profile, 25 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP25025R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP25025R",
                    PartTitle = "Raking Beam Rafter Plate: 250mm Profile, 25 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP25030G,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP25030G",
                    PartTitle = "Raking Beam Rafter Plate: 250mm Profile, 30 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP25030R,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "PRBRP25030R",
                    PartTitle = "Raking Beam Rafter Plate: 250mm Profile, 30 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                #endregion // Raking Beam Rafter Plates: 250mm Profile


                #region Raking Beam Rafter Plates: 300mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP30010G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP30010G",
                    PartTitle = "Raking Beam Rafter Plate: 300mm Profile, 10 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP30010R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP30010R",
                    PartTitle = "Raking Beam Rafter Plate: 300mm Profile, 10 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP30015G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP30015G",
                    PartTitle = "Raking Beam Rafter Plate: 300mm Profile, 15 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP30015R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP30015R",
                    PartTitle = "Raking Beam Rafter Plate: 300mm Profile, 15 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP30020G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP30020G",
                    PartTitle = "Raking Beam Rafter Plate: 300mm Profile, 20 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP30020R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP30020R",
                    PartTitle = "Raking Beam Rafter Plate: 300mm Profile, 20 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP30025G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP30025G",
                    PartTitle = "Raking Beam Rafter Plate: 300mm Profile, 25 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP30025R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP30025R",
                    PartTitle = "Raking Beam Rafter Plate: 300mm Profile, 25 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP30030G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP30030G",
                    PartTitle = "Raking Beam Rafter Plate: 300mm Profile, 30 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP30030R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP30030R",
                    PartTitle = "Raking Beam Rafter Plate: 300mm Profile, 30 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                #endregion // Raking Beam Rafter Plates: 300mm Profile


                #region Raking Beam Rafter Plates: 350mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP35010G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP35010G",
                    PartTitle = "Raking Beam Rafter Plate: 350mm Profile, 10 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP35010R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP35010R",
                    PartTitle = "Raking Beam Rafter Plate: 350mm Profile, 10 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP35015G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP35015G",
                    PartTitle = "Raking Beam Rafter Plate: 350mm Profile, 15 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP35015R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP35015R",
                    PartTitle = "Raking Beam Rafter Plate: 350mm Profile, 15 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP35020G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP35020G",
                    PartTitle = "Raking Beam Rafter Plate: 350mm Profile, 20 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP35020R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP35020R",
                    PartTitle = "Raking Beam Rafter Plate: 350mm Profile, 20 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP35025G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP35025G",
                    PartTitle = "Raking Beam Rafter Plate: 350mm Profile, 25 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP35025R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP35025R",
                    PartTitle = "Raking Beam Rafter Plate: 350mm Profile, 25 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP35030G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP35030G",
                    PartTitle = "Raking Beam Rafter Plate: 350mm Profile, 30 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP35030R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP35030R",
                    PartTitle = "Raking Beam Rafter Plate: 350mm Profile, 30 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                #endregion // Raking Beam Rafter Plates: 350mm Profile


                #region Raking Beam Rafter Plates: 400mm Profile
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP40010G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP40010G",
                    PartTitle = "Raking Beam Rafter Plate: 400mm Profile, 10 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP40010R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP40010R",
                    PartTitle = "Raking Beam Rafter Plate: 400mm Profile, 10 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP40015G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP40015G",
                    PartTitle = "Raking Beam Rafter Plate: 400mm Profile, 15 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP40015R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP40015R",
                    PartTitle = "Raking Beam Rafter Plate: 400mm Profile, 15 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP40020G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP40020G",
                    PartTitle = "Raking Beam Rafter Plate: 400mm Profile, 20 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP40020R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP40020R",
                    PartTitle = "Raking Beam Rafter Plate: 400mm Profile, 20 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP40025G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP40025G",
                    PartTitle = "Raking Beam Rafter Plate: 400mm Profile, 25 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP40025R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP40025R",
                    PartTitle = "Raking Beam Rafter Plate: 400mm Profile, 25 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP40030G,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP40030G",
                    PartTitle = "Raking Beam Rafter Plate: 400mm Profile, 30 degree Pitch, \"Green\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_PRBRP40030R,
                    InitialState = ObjectInitState.New,
                    PartNumber = "PRBRP40030R",
                    PartTitle = "Raking Beam Rafter Plate: 400mm Profile, 30 degree Pitch, \"Red\" orientation",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                #endregion // Raking Beam Rafter Plates: 400mm Profile

                #endregion // Raking Beam Rafter Plates


                #region AC Brackets

                new Bracket(environment)
                {
                    Id = ENTITYID_ACB100,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "ACB100",
                    PartTitle = "Angle Connector: 100mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_ACB150,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "ACB150",
                    PartTitle = "Angle Connector: 150mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_ACB200,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "ACB200",
                    PartTitle = "Angle Connector: 200mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_ACB250,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "ACB250",
                    PartTitle = "Angle Connector: 250mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_ACB300,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "ACB300",
                    PartTitle = "Angle Connector: 300mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_ACB350,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "ACB350",
                    PartTitle = "Angle Connector: 350mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_ACB400,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "ACB400",
                    PartTitle = "Angle Connector: 400mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                #endregion // AC Brackets


                #region GP Brackets

                new Bracket(environment)
                {
                    Id = ENTITYID_GPB100,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "GPB100",
                    PartTitle = "General Purpose Bracket: 100mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_GPB150,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "GPB150",
                    PartTitle = "General Purpose Bracket: 150mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_GPB200,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "GPB200",
                    PartTitle = "General Purpose Bracket: 200mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_GPB250,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "GPB250",
                    PartTitle = "General Purpose Bracket: 250mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_GPB300,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "GPB300",
                    PartTitle = "General Purpose Bracket: 300mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_GPB350_Unused,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "GPB350",
                    PartTitle = "General Purpose Bracket: 350mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_GPB400_Unused,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "GPB400",
                    PartTitle = "General Purpose Bracket: 400mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);


                new Bracket(environment)
                {
                    Id = ENTITYID_QuadHiGutterBracket,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "GTB-QH",
                    PartTitle = "Gutter Bracket: Hi-Front Quad",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_QuadLoGutterBracket_Unused,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "GTB-QL",
                    PartTitle = "Gutter Bracket: Lo-Front Quad",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                new Bracket(environment)
                {
                    Id = ENTITYID_TrimlineGutterBracket,
                    InitialState = ObjectInitState.New,
                    PartNumber =  "GTB-TL",
                    PartTitle = "Gutter Bracket: Trimline",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                #endregion // GP Brackets


                #region Lateral Braces

                new Bracket(environment)
                {
                    Id = ENTITYID_LB15,
                    InitialState = ObjectInitState.New,
                    PartNumber = "LB15",
                    PartTitle = "Lateral Brace: 150mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_LB20,
                    InitialState = ObjectInitState.New,
                    PartNumber = "LB20",
                    PartTitle = "Lateral Brace: 200mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_LB25,
                    InitialState = ObjectInitState.New,
                    PartNumber = "LB25",
                    PartTitle = "Lateral Brace: 250mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_LB30,
                    InitialState = ObjectInitState.New,
                    PartNumber = "LB30",
                    PartTitle = "Lateral Brace: 300mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_LB35,
                    InitialState = ObjectInitState.New,
                    PartNumber = "LB35",
                    PartTitle = "Lateral Brace: 350mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);
                new Bracket(environment)
                {
                    Id = ENTITYID_LB40,
                    InitialState = ObjectInitState.New,
                    PartNumber = "LB40",
                    PartTitle = "Lateral Brace: 400mm Profile",
                    PricingModel = PricingModel.Count
                }.Save(recursiveSaveArgs);

                #endregion // Lateral Braces

            }


            #endregion // Base Data


            #endregion EntityType Implementation




        }

        #endregion // Entity Type Declaration
    }
}
