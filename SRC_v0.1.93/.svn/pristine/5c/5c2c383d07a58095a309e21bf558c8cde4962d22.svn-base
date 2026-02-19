using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using ForeSite.CMF.Entities.Inventory.Attributes;
using ForeSite.CMF.Entities.Inventory.Parts;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;
using ForeSite.CMF.Entities.Inventory.Parts.SheetMetal;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.CMF.Operations;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList.PartUsageQuantities;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;
using Condition = Resolv.CMF.Entities.Conditions.Condition;
using Resolv.CMF.Schema.DataTypes;

namespace ForeSite.CMF.Storage
{
    public class FSSupplierInventoryDataLysaghtSchemaV1 : FSSupplierInventoryDataSchemaBase
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSSupplierInventoryDataLysaght", 1, 1);

        #region Constructor

        public FSSupplierInventoryDataLysaghtSchemaV1(bool isActiveVersion)
            : base(id: Identifier, previousVersionId: StorageSchemaIdentifier.Empty, isActiveVersion: isActiveVersion)
        {

        }

        #endregion


        protected override OperationResult DoInitializeMetadata()
        {
            // This schema does not use any additional tables
            return OperationResult.Success;
        }



        #region StorageSchemaInfo Implementation

        protected override OperationResult DoInitializeBaseData(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            throw new NotImplementedException();
        }

        protected override OperationResult DoInitializeSuppliers(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            var steelSupplier = new Supplier(environment)
            {
                Id = Supplier.LysaghtSupplierId,
                InitialState = ObjectInitState.New,
                ContactType = ContactType.Organization,
                OrganizationName = "Lysaght"
            };
            steelSupplier.Save(CMFObjectSaveArgs.SaveAllChildren);

            return OperationResult.Success | OperationResult.DataChanged;
        }


        protected override OperationResult DoInitializeSupplierPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            Supplier steelSupplier = environment.GetEntityAs<Supplier>(Supplier.LysaghtSupplierId);

            #region Lysaght Steel

            var lysaghtCatalog = new SupplierPartsCatalog(environment)
            {
                Id = SupplierPartsCatalog.LysaghtCatalogId,
                InitialState = ObjectInitState.New,
                Title = "Lysaght: PA Doors, Sheeting and Steel Framing",
                Supplier = steelSupplier,
            };

            #region Lysaght PA Doors
            PADoorSupplierPart paDoorPart;
            string paDoorTitle;

            paDoorTitle = "Standard PA Door, 820mm Wide";
            paDoorPart = new PADoorSupplierPart(environment)
            {
                InitialState = ObjectInitState.New,
                Width = 830.0,
                Height = 2100.0,
                PartNumber = "PADOOR-STD",
                PartTitle = paDoorTitle,

                VariationsList = new SupplierPartVariation[]
                {
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(paDoorTitle, " (ZincAlume)"),
                            PartNumber = "247900101",
                            UnitPrice = 152.40,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(paDoorTitle, " (ColorBond)"),
                            PartNumber = "248900101",
                            UnitPrice = 152.43,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                }
                            }
                        }
                }
            };
            lysaghtCatalog.AddSupplierPart(environment.GetEntityAs<PADoorPart>(PADoorPart.StandardPADoorId), paDoorPart);

            paDoorTitle = "Disabled Access PA Door. 900mm wide";
            paDoorPart = new PADoorSupplierPart(environment)
            {
                InitialState = ObjectInitState.New,
                Width = 910.0,
                Height = 2100.0,
                PartNumber = "PADOOR-WIDE",
                PartTitle = paDoorTitle,

                VariationsList = new SupplierPartVariation[]
                {
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(paDoorTitle, " (ZincAlume)"),
                            PartNumber = "247900101",
                            UnitPrice = 152.40,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(paDoorTitle, " (ColorBond)"),
                            PartNumber = "248900101",
                            UnitPrice = 152.43,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                }
                            }
                        }
                }
            };
            lysaghtCatalog.AddSupplierPart(environment.GetEntityAs<PADoorPart>(PADoorPart.WidePADoorId), paDoorPart);
            #endregion // Lysaght PA Doors


            #region Lysaght Sheeting

            GenericSupplierPart sheetPart;
            SheetMetal sheetMasterPart;


            sheetMasterPart = environment.GetEntityAs<SheetMetal>(SheetMetal.EntityType.ENTITYID_MultiClad);
            sheetPart = new GenericSupplierPart(environment)
            {
                InitialState = ObjectInitState.New,


                VariationsList = new SupplierPartVariation[]
                {
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            // PartNumber = "SHT-MC-035-ZA",
                            PartTitle = String.Concat(sheetMasterPart.PartTitle, " (ZincAlume)"),
                            PartNumber = "13635101",
                            UnitPrice = 11.86,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                    }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            //// PartNumber = "SHT-MC-035-CB",
                            PartTitle = String.Concat(sheetMasterPart.PartTitle, " (ColorBond)"),
                            PartNumber = "13735101",
                            UnitPrice = 13.05,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                    }
                            }
                        }
                }
            };
            lysaghtCatalog.AddSupplierPart(sheetMasterPart, sheetPart);


            sheetMasterPart = environment.GetEntityAs<SheetMetal>(SheetMetal.EntityType.ENTITYID_TrimWall);
            sheetPart = new GenericSupplierPart(environment)
            {
                InitialState = ObjectInitState.New,


                VariationsList = new SupplierPartVariation[]
                {
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            // PartNumber = "SHT-TW-035-ZA",
                            PartTitle = String.Concat(sheetMasterPart.PartTitle, " (ZincAlume)"),
                            PartNumber = "01635101",
                            UnitPrice = 12.70,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                    }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            // PartNumber = "SHT-TW-035-CB",
                            PartTitle = String.Concat(sheetMasterPart.PartTitle, " (ColorBond)"),
                            PartNumber = "01735101",
                            UnitPrice = 12.57,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                    }
                            }
                        }
                }
            };
            lysaghtCatalog.AddSupplierPart(sheetMasterPart, sheetPart);



            sheetMasterPart = environment.GetEntityAs<SheetMetal>(SheetMetal.EntityType.ENTITYID_TrimDek);
            sheetPart = new GenericSupplierPart(environment)
            {
                InitialState = ObjectInitState.New,

                VariationsList = new[]
                {
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            // PartNumber = "SHT-TW-042-ZA",
                            PartTitle = String.Concat(sheetMasterPart.PartTitle, " (ZincAlume)"),
                            PartNumber = "02042101",
                            UnitPrice = 13.08,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                    }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            // PartNumber = "SHT-TW-042-CB",
                            PartTitle = String.Concat(sheetMasterPart.PartTitle, " (ColorBond)"),
                            PartNumber = "02142101",
                            UnitPrice = 13.80,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                    }
                            }
                        }
                    }
            };
            lysaghtCatalog.AddSupplierPart(sheetMasterPart, sheetPart);



            sheetMasterPart = environment.GetEntityAs<SheetMetal>(SheetMetal.EntityType.ENTITYID_CustomOrb);
            sheetPart = new GenericSupplierPart(environment)
            {
                InitialState = ObjectInitState.New,

                VariationsList = new[]
                {
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            // PartNumber = "SHT-CO-042-ZA",
                            PartTitle = String.Concat(sheetMasterPart.PartTitle, " (ZincAlume)"),
                            PartNumber = "00142101",
                            UnitPrice = 13.08,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                    }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            // PartNumber = "SHT-CO-042-CB",
                            PartTitle = String.Concat(sheetMasterPart.PartTitle, " (ColorBond)"),
                            PartNumber = "00242101",
                            UnitPrice = 13.80,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                    }
                            }
                        }
                    }
            };
            lysaghtCatalog.AddSupplierPart(sheetMasterPart, sheetPart);


            #endregion // Lysaght Sheeting


            #region Lysaght Brackets, Steel Framing and Accessories

            string data =
                @"SupplierPartNumber,PartNumber,PartTitle,PartDescription,PricingModel,UOM,UnitQty,UnitPrice,UnitIncrement,MinimumQuantity,UnitOptions
780907100,PFPP100,,,Count,EA,1,4.04
780907150,PFPP150,,,Count,EA,1,4.26
,,,,,,,
780908150,PBP150,,,Count,EA,1,3.90
780908200,PBP200,,,Count,EA,1,4.26
780908250,PBP250,,,Count,EA,1,4.69
780908300,PBP300,,,Count,EA,1,6.56
780908350,PBP350,,,Count,EA,1,8.29
780908400,PBP400,,,Count,EA,1,9.80
,,,,,,,
780909010,PKP15010G,,,Count,EA,1,17.17
780909010,PKP15010R,,,Count,EA,1,17.17
780909015,PKP15015G,,,Count,EA,1,22.86
780909015,PKP15015R,,,Count,EA,1,22.86
780909016,PKP15020G,,,Count,EA,1,22.86
780909016,PKP15020R,,,Count,EA,1,22.86
780909017,PKP15025G,,,Count,EA,1,22.86
780909017,PKP15025R,,,Count,EA,1,22.86
780909018,PKP15030G,,,Count,EA,1,24.29
780909018,PKP15030R,,,Count,EA,1,24.29
,,,,,,,
780909020,PKP20010G,,,Count,EA,1,22.86
780909020,PKP20010R,,,Count,EA,1,22.86
780909215,PKP20015G,,,Count,EA,1,22.86
780909215,PKP20015R,,,Count,EA,1,22.86
780909216,PKP20020G,,,Count,EA,1,28.13
780909216,PKP20020R,,,Count,EA,1,28.13
780909217,PKP20025G,,,Count,EA,1,31.29
780909217,PKP20025R,,,Count,EA,1,31.29
780909218,PKP20030G,,,Count,EA,1,41.46
780909218,PKP20030R,,,Count,EA,1,41.46
,,,,,,,
780909250,PKP25010G,,,Count,EA,1,28.34
780909250,PKP25010R,,,Count,EA,1,28.34
780909251,PKP25015G,,,Count,EA,1,30.00
780909251,PKP25015R,,,Count,EA,1,30.00
780909252,PKP25020G,,,Count,EA,1,31.65
780909252,PKP25020R,,,Count,EA,1,31.65
780909253,PKP25025G,,,Count,EA,1,34.25
780909253,PKP25025R,,,Count,EA,1,34.25
780909254,PKP25030G,,,Count,EA,1,34.25
780909254,PKP25030R,,,Count,EA,1,34.25
,,,,,,,
780909300,PKP30010G,,,Count,EA,1,70.30
780909300,PKP30010R,,,Count,EA,1,70.30
,,,,,,,
780909350,PKP35010G,,,Count,EA,1,72.38
780909350,PKP35010R,,,Count,EA,1,72.38
,,,,,,,
780909400,PKP40010G,,,Count,EA,1,77.28
780909400,PKP40010R,,,Count,EA,1,77.28
,,,,,,,
780911500,PAP15010,,,Count,EA,1,22.86
780911505,PAP15015,,,Count,EA,1,24.29
780911510,PAP15020,,,Count,EA,1,28.13
780911512,PAP15025,,,Count,EA,1,28.13
780911513,PAP15030,,,Count,EA,1,31.29
,,,,,,,
780912010,PAP20010,,,Count,EA,1,28.13
780912015,PAP20015,,,Count,EA,1,31.29
780912020,PAP20020,,,Count,EA,1,41.46
780912025,PAP20025,,,Count,EA,1,41.46
780912030,PAP20030,,,Count,EA,1,41.46
,,,,,,,
780912510,PAP25010,,,Count,EA,1,31.37
780912515,PAP25015,,,Count,EA,1,31.37
780912520,PAP25020,,,Count,EA,1,33.31
780912525,PAP25025,,,Count,EA,1,41.46
780912530,PAP25030,,,Count,EA,1,45.78
,,,,,,,
780913010,PAP30010,,,Count,EA,1,86.16
,,,,,,,
780913510,PAP35010,,,Count,EA,1,89.75
,,,,,,,
780914010,PAP40010,,,Count,EA,1,98.05
,,,,,,,
780911520,PRBCP150G,,,Count,EA,1,8.58
780911520,PRBCP150R,,,Count,EA,1,8.58
780911525,PRBCP200G,,,Count,EA,1,10.31
780911525,PRBCP200R,,,Count,EA,1,10.31
780911530,PRBCP250G,,,Count,EA,1,12.85
780911530,PRBCP250R,,,Count,EA,1,12.85
780911535,PRBCP300G,,,Count,EA,1,20.91
780911535,PRBCP300R,,,Count,EA,1,20.91
780911540,PRBCP350G,,,Count,EA,1,26.89
780911540,PRBCP350R,,,Count,EA,1,26.89
780911545,PRBCP400G,,,Count,EA,1,30.44
780911545,PRBCP400R,,,Count,EA,1,30.44
,,,,,,,
780913151,PRBRP15010G,,,Count,EA,1,15.50
780913151,PRBRP15010R,,,Count,EA,1,15.50
780913152,PRBRP15015G,,,Count,EA,1,15.50
780913152,PRBRP15015R,,,Count,EA,1,15.50
780913153,PRBRP15020G,,,Count,EA,1,15.50
780913153,PRBRP15020R,,,Count,EA,1,15.50
780913154,PRBRP15025G,,,Count,EA,1,18.61
780913154,PRBRP15025R,,,Count,EA,1,18.61
780913155,PRBRP15030G,,,Count,EA,1,18.61
780913155,PRBRP15030R,,,Count,EA,1,18.61
,,,,,,,
780913200,PRBRP20010G,,,Count,EA,1,17.23
780913200,PRBRP20010R,,,Count,EA,1,17.23
780913201,PRBRP20015G,,,Count,EA,1,17.23
780913201,PRBRP20015R,,,Count,EA,1,17.23
780913202,PRBRP20020G,,,Count,EA,1,17.23
780913202,PRBRP20020R,,,Count,EA,1,17.23
780913203,PRBRP20025G,,,Count,EA,1,18.61
780913203,PRBRP20025R,,,Count,EA,1,18.61
780913204,PRBRP20030G,,,Count,EA,1,22.79
780913204,PRBRP20030R,,,Count,EA,1,22.79
,,,,,,,
780913250,PRBRP25010G,,,Count,EA,1,22.79
780913250,PRBRP25010R,,,Count,EA,1,22.79
780913251,PRBRP25015G,,,Count,EA,1,22.79
780913251,PRBRP25015R,,,Count,EA,1,22.79
780913252,PRBRP25020G,,,Count,EA,1,22.79
780913252,PRBRP25020R,,,Count,EA,1,22.79
780913253,PRBRP25025G,,,Count,EA,1,27.11
780913253,PRBRP25025R,,,Count,EA,1,27.11
780913254,PRBRP25030G,,,Count,EA,1,27.34
780913254,PRBRP25030R,,,Count,EA,1,27.34
,,,,,,,
780913301,PRBRP30010G,,,Count,EA,1,37.20
780913301,PRBRP30010R,,,Count,EA,1,37.20
,,,,,,,
780913351,PRBRP35010G,,,Count,EA,1,41.97
780913351,PRBRP35010R,,,Count,EA,1,41.97
,,,,,,,
780913401,PRBRP40010G,,,Count,EA,1,45.21
780913401,PRBRP40010R,,,Count,EA,1,45.21
,,,,,,,
650912060,EB-M12x60,DYNABOLT M12 x 60MM,,Count,EA,1,0.66
650912100,EB-M12x100,DYNABOLT M12 x 100MM,,Count,EA,1,0.90
650912130,EB-M12x130,DYNABOLT M12 x 130MM,,Count,EA,1,1.72
,,,,,,,
775312000,PW12,PW12 WASHERS,,Count,HU,100,9.21
,,,,,,,
650112210,TEKM12x20,SH 12X20 NO NEO UNPAINTED,Tek Screws,Count,HU,100,10.38
,,,,,,,
650112550,TEKM12x55,12X55 UNPAINTED,Tek Screws,Count,THOU,1000,157.25
,,,,,,,
775212301,PB-M12x30,Purlin Bolt M12x30,Purlin Bolts,Count,HU,100,52.48
,,,,,,,
650583201,RIVET-32AL,Blind Rivet: 3.2mm Aluminium,,Count,HU,100,4.83
,,,,,,,
305100102,Z10010,,Standard Z100 10,Length,LM,1000,4.83,1,300,2
305100122,Z10012,,Standard Z100 12,Length,LM,1000,5.58,1,300,2
305100152,Z10015,,Standard Z100 15,Length,LM,1000,6.89,1,300,2
305100192,Z10019,,Standard Z100 19,Length,LM,1000,8.67,1,300,2
,,,,,,,
305150122,Z15012,,Supa Z150 12,Length,LM,1000,6.93,1,300,2
305150152,Z15015,,Supa Z150 15,Length,LM,1000,8.16,1,300,2
305150192,Z15019,,Supa Z150 19,Length,LM,1000,10.29,1,300,2
305150242,Z15024,,Supa Z150 24,Length,LM,1000,13.20,1,300,2
,,,,,,,
305200152,Z20015,,Supa Z200 15,Length,LM,1000,10.25,1,300,2
305200192,Z20019,,,Length,LM,1000,13.06,1,300,2
305200242,Z20024,,,Length,LM,1000,16.88,1,300,2
,,,,,,,
305250152,Z25015,,,Length,LM,1000,12.97,1,300,2
305250192,Z25019,,,Length,LM,1000,16.51,1,300,2
305250242,Z25024,,,Length,LM,1000,20.76,1,300,2
,,,,,,,
305100102,C10010,,,Length,LM,1000,4.83,1,300,2
305100122,C10012,,,Length,LM,1000,5.58,1,300,2
305100152,C10015,,,Length,LM,1000,6.89,1,300,2
305100192,C10019,,,Length,LM,1000,8.67,1,300,2
,,,,,,,
305150122,C15012,,,Length,LM,1000,6.93,1,300,2
305150152,C15015,,,Length,LM,1000,8.16,1,300,2
305150192,C15019,,,Length,LM,1000,10.29,1,300,2
305150242,C15024,,,Length,LM,1000,13.20,1,300,2
,,,,,,,
305200152,C20015,,,Length,LM,1000,10.25,1,300,2
305200192,C20019,,,Length,LM,1000,13.06,1,300,2
305200242,C20024,,,Length,LM,1000,16.88,1,300,2
,,,,,,,
305250152,C25015,,,Length,LM,1000,12.97,1,300,2
305250192,C25019,,,Length,LM,1000,16.51,1,300,2
305250242,C25024,,,Length,LM,1000,20.76,1,300,2
,,,,,,,
36061751,TS6175,,Topspan 61 .75 ZincAlum,Length,LM,1000,3.88,1,300,2
36061101,TS6110,,Topspan 61 1.0 ZincAlum,Length,LM,1000,4.90,1,300,2
,,,,,,,
341200152,SC20015,,Supa C200 15,Length,LM,1000,10.25,1,300,2
341200192,SC20019,,Supa C200 19,Length,LM,1000,13.06,1,300,2
341200242,SC20024,,Supa C200 24,Length,LM,1000,16.88,1,300,2
,,,,,,,
341250152,SC25015,,Supa C250 15,Length,LM,1000,12.97,1,300,2
341250192,SC25019,,Supa C250 19,Length,LM,1000,16.51,1,300,2
341250242,SC25024,,Supa C250 24,Length,LM,1000,20.76,1,300,2
,,,,,,,
341300192,SC30019,,Supa C300 19,Length,LM,1000,20.36,1,300,2
341300242,SC30024,,Supa C300 24,Length,LM,1000,25.23,1,300,2
341300302,SC30030,,Supa C300 30,Length,LM,1000,31.61,1,300,2
,,,,,,,
341350242,SC35024,,Supa C350 24,Length,LM,1000,44.47,1,300,2
341350302,SC35030,,Supa C350 30,Length,LM,1000,47.57,1,300,2

236101101,TA-ZL,,Trim Angle 1.0BMT - 100 GIRTH - 1 FOLD ZL/GA,Length,LM,1000,7.15

230990239,DJ-ZL,,PA Door Jamb 1.0BMT,Length,LM,1000,14.58

775400010,ACB100,,Purlin Angle Connector (100mm),Count,EA,1,3.64
775400010,ACB150,,Purlin Angle Connector (150mm),Count,EA,1,3.64
775400010,ACB200,,Purlin Angle Connector (200mm),Count,EA,1,3.64
775400010,ACB250,,Purlin Angle Connector (250mm),Count,EA,1,3.64
775430010,ACB300,,Purlin Angle Connector (300mm),Count,EA,1,4.37
775430010,ACB350,,Purlin Angle Connector (300mm),Count,EA,1,4.37
775430010,ACB400,,Purlin Angle Connector (300mm),Count,EA,1,4.37

775990010,GPB100,,Purlin General Purpose Bracket (100mm),Count,EA,1,4.24
775990010,GPB150,,Purlin General Purpose Bracket (150mm),Count,EA,1,4.24
775990010,GPB200,,Purlin General Purpose Bracket (200mm),Count,EA,1,4.24
775990010,GPB250,,Purlin General Purpose Bracket (250mm),Count,EA,1,4.24
775430010,GPB300,,Purlin General Purpose Bracket (300mm),Count,EA,1,8.37
775430010,GPB350,,Purlin General Purpose Bracket (300mm),Count,EA,1,8.37
775430010,GPB400,,Purlin General Purpose Bracket (300mm),Count,EA,1,8.37

71050301,GTB-TL,,Gutter Bracket: Trimline (Zincalume),Count,EA,1,1.34
71010301,GTB-QH,,Gutter Bracket: Hi-Front Quad: 115 INT/EXT (Zincalume),Count,EA,1,1.30
71011301,GTB-QL,,Gutter Bracket: Lo-Front Quad:  115 (Zincalume),Count,EA,1,1.19
700291071,POP-100x75,,Gutter Pop: 100x75 Loose ZL/GA,Count,EA,1,3.53

230990240,LB15,,Lateral Brace: 150mm Profile,Count,EA,1,1.98
230990241,LB20,,Lateral Brace: 200mm Profile,Count,EA,1,2.33
230990242,LB25,,Lateral Brace: 250mm Profile,Count,EA,1,2.69
230990243,LB30,,Lateral Brace: 300mm Profile,Count,EA,1,2.78
230990244,LB35,,Lateral Brace: 350mm Profile,Count,EA,1,2.95
230990245,LB40,,Lateral Brace: 400mm Profile,Count,EA,1,3.24

990900010,PADOORLOCK,,PA Door Lockset,Count,EA,1,31.22

";
            //230990240,LB15,,Lateral Brace: 150mm Profile,Count,EA,1,19.84
            //230990241,LB20,,Lateral Brace: 200mm Profile,Count,EA,1,23.36
            //230990242,LB25,,Lateral Brace: 250mm Profile,Count,EA,1,26.93
            //230990243,LB30,,Lateral Brace: 300mm Profile,Count,EA,1,27.82
            //230990244,LB35,,Lateral Brace: 350mm Profile,Count,EA,1,29.59
            //230990245,LB40,,Lateral Brace: 400mm Profile,Count,EA,1,8.24

            //,,,,,,,
            //341150122,SC15012,,Supa C150 12,Length,LM,1000,6.93
            //341150152,SC15015,,Supa C150 15,Length,LM,1000,8.16
            //341150192,SC15019,,Supa C150 19,Length,LM,1000,10.29
            //341150242,SC15024,,Supa C150 24,Length,LM,1000,13.20


            //236101101,TA-ZL,Trim Angle Flashing,Trim Angle 1.0BMT - 100 GIRTH - 1 FOLD ZL/GA,Length,LM,1000,7.15

            lysaghtCatalog.ImportParts(data);

            #endregion // Lysaght Brackets, Steel Framing and Accessories


            #region Lysaght Flashings

            GenericSupplierPart flashingPart;
            Flashing flashingMasterPart;


            #region Ridge Cap - Roll Top
            flashingMasterPart = environment.GetEntityAs<Flashing>(Flashing.EntityType.ENTITYID_RC_RT);
            flashingPart = new GenericSupplierPart(environment)
            {
                InitialState = ObjectInitState.New,

                VariationsList = new SupplierPartVariation[]
                {
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " (ZincAlume)"),
                            PartNumber = "224553901",
                            UnitPrice = 9.24,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " (ColorBond)"),
                            PartNumber = "225553901",
                            UnitPrice = 8.68,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                }
                            }
                        }
                }
            };
            lysaghtCatalog.AddSupplierPart(flashingMasterPart, flashingPart);
            #endregion // Ridge Cap - Roll Top

            #region Ridge Cap - Three Break
            // Used for TrimDek
            flashingMasterPart = environment.GetEntityAs<Flashing>(Flashing.EntityType.ENTITYID_RC_TB);
            flashingPart = new GenericSupplierPart(environment)
            {
                InitialState = ObjectInitState.New,

                VariationsList = new SupplierPartVariation[]
                {
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " (ZincAlume)"),
                            PartNumber = "230425521",
                            UnitPrice = 12.36,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " (ColorBond)"),
                            PartNumber = "231425521",
                            UnitPrice = 11.25,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                }
                            }
                        }
                }
            };
            lysaghtCatalog.AddSupplierPart(flashingMasterPart, flashingPart);
            #endregion // Ridge Cap - Three Break


            #region Barge Cap
            flashingMasterPart = environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_BC);
            flashingPart = new GenericSupplierPart(environment)
            {
                InitialState = ObjectInitState.New,

                VariationsList = new SupplierPartVariation[]
                {
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " (ZincAlume)"),
                            PartNumber = "230990200",
                            UnitPrice = 10.26,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " (ColorBond)"),
                            PartNumber = "231990200",
                            UnitPrice = 10.30,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                }
                            }
                        }
                }
            };
            lysaghtCatalog.AddSupplierPart(flashingMasterPart, flashingPart);
            #endregion // Barge Cap


            #region Wall Opening Flashing

            lysaghtCatalog.AddSupplierPartWithFinishVariations(LFlashing.EntityType.ENTITYID_YLSM_WOC, "230990224", 8.28, "231990224", 8.32);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(LFlashing.EntityType.ENTITYID_YLSM_WOH, "230990225", 8.28, "231990225", 8.31);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(LFlashing.EntityType.ENTITYID_YLSM_WOL, "230990226", 8.28, "231990226", 8.31);

            #endregion // Wall Opening Flashing


            #region Corner Flashing

            lysaghtCatalog.AddSupplierPartWithFinishVariations(LFlashing.EntityType.ENTITYID_YLSM_COC, "230990216", 9.07, "231990216", 9.10);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(LFlashing.EntityType.ENTITYID_YLSM_COH, "230990217", 9.07, "231990217", 9.10);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(LFlashing.EntityType.ENTITYID_YLSM_COL, "230990218", 9.07, "231990218", 9.10);

            #endregion // Corner Flashing


            #region RAD Side Flashing

            lysaghtCatalog.AddSupplierPartWithFinishVariations(LFlashing.EntityType.ENTITYID_YLSM_RSC, "230990219", 8.28, "231990219", 8.31);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(LFlashing.EntityType.ENTITYID_YLSM_RSH, "230990220", 8.28, "231990220", 8.31);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(LFlashing.EntityType.ENTITYID_YLSM_RSL, "230990221", 8.28, "231990221", 8.31);

            #endregion // RAD Side Flashing


            #region Window Edge Flashing
            flashingMasterPart = environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_WE);
            flashingPart = new GenericSupplierPart(environment)
            {
                InitialState = ObjectInitState.New,

                VariationsList = new SupplierPartVariation[]
                {
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " (ZincAlume)"),
                            PartNumber = "230990223",
                            UnitPrice = 5.82,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " (ColorBond)"),
                            PartNumber = "231990223",
                            UnitPrice = 5.85,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                }
                            }
                        }
                }
            };
            lysaghtCatalog.AddSupplierPart(flashingMasterPart, flashingPart);
            #endregion //  Window Edge Flashing


            #region Door Side Flashing
            flashingMasterPart = environment.GetEntityAs<Flashing>(LFlashing.EntityType.ENTITYID_YLSM_DS);
            flashingPart = new GenericSupplierPart(environment)
            {
                InitialState = ObjectInitState.New,

                VariationsList = new SupplierPartVariation[]
                {
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " (ZincAlume)"),
                            PartNumber = "230990222",
                            UnitPrice = 5.82,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " (ColorBond)"),
                            PartNumber = "231990222",
                            UnitPrice = 5.85,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                }
                            }
                        }
                }
            };
            lysaghtCatalog.AddSupplierPart(flashingMasterPart, flashingPart);
            #endregion // Door Side Flashing


            #region Head Flashing

            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_HEH, "230990201", 6.38, "231990201", 6.41);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_HEC, "230990202", 6.38, "231990202", 6.41);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_HEL, "230990203", 6.38, "231990203", 6.41);

            #endregion // Head Flashing


            #region Apron Flashing

            lysaghtCatalog.AddSupplierPartWithFinishVariations(LFlashing.EntityType.ENTITYID_YLSM_APC, "230255201", 8.17, "231255201", 8.76);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(LFlashing.EntityType.ENTITYID_YLSM_APH, "230255201", 8.17, "231255201", 8.76);
            //lysaghtCatalog.AddSupplierPartWithFinishVariations(LFlashing.EntityType.XXX, "zincalume", 0.00, "colorbond", 0.00);

            #endregion // Apron Flashing


            #region Awning Eave Flashing

            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_AE10, "230990208", 9.27, "231990208", 9.31);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_AE15, "230990209", 11.40, "231990209", 11.43);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_AE20, "230990210", 14.69, "231990210", 14.73);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_AE25, "230990211", 14.69, "231990211", 14.73);

            #endregion // Awning Eave Flashing

            #region Awning Side Flashing

            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_AS10, "230990212", 11.40, "231990212", 11.43);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_AS15, "230990213", 11.40, "231990213", 11.43);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_AS20, "230990214", 14.69, "231990214", 14.73);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_AS25, "230990215", 17.23, "231990215", 17.26);

            #endregion // Awning Side Flashing

            #region Column Cap Flashing

            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_CC10, "230990204", 12.50, "231990204", 12.85);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_CC15, "230990205", 14.18, "231990205", 16.23);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_CC20, "230990206", 15.80, "231990206", 16.23);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_CC25, "230990207", 18.36, "231990207", 18.85);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_CC30, "230990250", 18.89, "231990250", 20.67);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_CC35, "230990251", 22.07, "231990251", 25.06);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_CC40, "230990252", 22.07, "231990252", 25.06);

            #endregion // Awning Side Flashing


            #region End RAD Flashing

            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER15H, "230990237", 14.40, "231990237", 14.79);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER15L, "230990229", 14.40, "231990229", 14.79);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER15C, "230990234", 14.40, "231990234", 14.79);

            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER20H, "230990227", 17.80, "231990227", 18.28);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER20L, "230990230", 17.80, "231990230", 18.28);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER20C, "230990235", 17.80, "231990235", 18.85);

            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER25H, "230990228", 19.91, "231990228", 20.75);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER25L, "230990231", 19.91, "231990231", 20.75);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER25C, "230990236", 20.58, "231990236", 21.32);

            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER30H, "230990253", 21.51, "231990253", 24.48);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER30L, "230990256", 21.51, "231990256", 24.48);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER30C, "230990259", 22.07, "231990259", 25.06);

            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER35H, "230990254", 21.51, "231990254", 24.48);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER35L, "230990257", 21.51, "231990257", 24.48);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER35C, "230990260", 22.07, "231990260", 25.06);

            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER40H, "230990255", 21.05, "231990255", 24.48);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER40L, "230990258", 21.51, "231990258", 24.48);
            lysaghtCatalog.AddSupplierPartWithFinishVariations(CFlashing.EntityType.ENTITYID_YLSM_ER40C, "230990261", 22.07, "231990261", 25.06);

            #endregion // Awning Side Flashing


            #region Flashing TEMPLATE
            //flashingMasterPart = environment.GetEntityAs<Flashing>(LFlashing.EntityType.XXX);
            //flashingPart = new GenericSupplierPart(environment)
            //{
            //    InitialState = ObjectInitState.New,

            //    VariationsList = new SupplierPartVariation[]
            //    {
            //        new GenericSupplierPartVariation(environment)
            //        {
            //            InitialState = ObjectInitState.New,
            //            PartTitle = String.Concat(flashingMasterPart.PartTitle, " (ZincAlume)"),
            //            PartNumber = ZZZ,
            //            UnitPrice = AAA,

            //            ConditionsList = new Condition[]
            //            {
            //                new MetalFinishTypeCondition(environment)
            //                {
            //                    InitialState = ObjectInitState.New,
            //                    Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
            //                }
            //            }
            //        },
            //        new GenericSupplierPartVariation(environment)
            //        {
            //            InitialState = ObjectInitState.New,
            //            PartTitle = String.Concat(flashingMasterPart.PartTitle, " (ColorBond)"),
            //            PartNumber = YYY,
            //            UnitPrice = BBB,

            //            ConditionsList = new Condition[]
            //            {
            //                new MetalFinishTypeCondition(environment)
            //                {
            //                    InitialState = ObjectInitState.New,
            //                    Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
            //                }
            //            }
            //        }
            //    }
            //};
            //lysaghtCatalog.AddSupplierPart(flashingMasterPart, flashingPart);
            #endregion // Flashing TEMPLATE


            #region Guttering

            GenericSupplierPart gutterPart;
            Guttering gutterMasterPart;


            lysaghtCatalog.AddSupplierPartWithFinishVariations(
                masterPartId: Guttering.QuadHiFrontId,

                zincalumePartNumber: "20610421",
                zincalumePrice: 6.91,

                colorbondPartNumber: "20710421",
                colorbondPrice: 6.68,

                zincalumeMinimumQuantity: 300,
                colorbondMinimumQuantity: 300
            );

            lysaghtCatalog.AddSupplierPartWithFinishVariations(
                masterPartId: Guttering.QuadLoFrontId_Unused,

                zincalumePartNumber: "20611421",
                zincalumePrice: 6.04,

                colorbondPartNumber: "20711421",
                colorbondPrice: 6.41,

                zincalumeMinimumQuantity: 300,
                colorbondMinimumQuantity: 300
            );


            lysaghtCatalog.AddSupplierPartWithFinishVariations(
                masterPartId: Guttering.MPatternId,

                zincalumePartNumber: "21242101",
                zincalumePrice: 8.83,

                colorbondPartNumber: "21342101",
                colorbondPrice: 8.62,

                zincalumeMinimumQuantity: 300,
                colorbondMinimumQuantity: 300
            );

            #endregion // Guttering


            #region Guttering End Caps

            lysaghtCatalog.AddSupplierPartWithFinishVariations(
                masterPartId: Flashing.EntityType.ENTITYID_QuadHiEndStop,

                zincalumePartNumber: "71010211",
                zincalumePrice: 4.53,
                zincalumeUnitIncrement: 2,
                zincalumeUnitPriceQuantity: 2,


                colorbondPartNumber: "71110205",
                colorbondPrice: 3.72,
                colorbondUnitIncrement: 2,
                colorbondUnitPriceQuantity: 2
            );


            lysaghtCatalog.AddSupplierPartWithFinishVariations(masterPartId: Flashing.EntityType.ENTITYID_QuadLoEndStop_Unused,

                zincalumePartNumber: "71011215",
                zincalumePrice: 5.45,
                zincalumeUnitIncrement: 2,
                zincalumeUnitPriceQuantity: 2,


                colorbondPartNumber: "71111205",
                colorbondPrice: 5.14,
                colorbondUnitIncrement: 2,
                colorbondUnitPriceQuantity: 2
            );


            lysaghtCatalog.AddSupplierPartWithFinishVariations(masterPartId: Flashing.EntityType.ENTITYID_TrimlineEndStop,

                zincalumePartNumber: "71050202",
                zincalumePrice: 2.86,
                zincalumeUnitIncrement: 2,
                zincalumeUnitPriceQuantity: 2,


                colorbondPartNumber: "71150301",
                colorbondPrice: 2.70,
                colorbondUnitIncrement: 2,
                colorbondUnitPriceQuantity: 2
            );

            #endregion // Guttering End Caps


            #region Downpipes

            flashingMasterPart = environment.GetEntityAs<Downpipe>(Downpipe.RectangularDownpipe100x75Id);
            flashingPart = new GenericSupplierPart(environment)
            {
                InitialState = ObjectInitState.New,

                VariationsList = new SupplierPartVariation[]
                {
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " x1800 Long (ZincAlume)"),
                            PartNumber = "250411071",

                            UnitOptions = UnitOptions.FixedQuantityAndPerOrderMinimum,
                            UnitIncrement = 1800,

                            UnitPrice = 14.47,
                            UnitPriceQuantity = 1800,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " x1800 Long (ColorBond)"),
                            PartNumber = "251410711",

                            UnitOptions = UnitOptions.FixedQuantityAndPerOrderMinimum,
                            UnitIncrement = 1800,

                            UnitPrice = 15.13,
                            UnitPriceQuantity = 1800,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " x2400 Long (ZincAlume)"),
                            PartNumber = "250411072",

                            UnitOptions = UnitOptions.FixedQuantityAndPerOrderMinimum,
                            UnitIncrement = 2400,

                            UnitPrice = 19.01,
                            UnitPriceQuantity = 2400,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ZincAlumeId, ObjectDetailLevel.Summary)
                                }
                            }
                        },
                        new GenericSupplierPartVariation(environment)
                        {
                            InitialState = ObjectInitState.New,
                            PartTitle = String.Concat(flashingMasterPart.PartTitle, " x2400 Long (ColorBond)"),
                            PartNumber = "251410721",

                            UnitOptions = UnitOptions.FixedQuantityAndPerOrderMinimum,
                            UnitIncrement = 2400,

                            UnitPrice = 19.95,
                            UnitPriceQuantity = 2400,

                            ConditionsList = new Condition[]
                            {
                                new MetalFinishTypeCondition(environment)
                                {
                                    InitialState = ObjectInitState.New,
                                    Condition = environment.GetEntity(MetalFinishType.ColorbondId, ObjectDetailLevel.Summary)
                                }
                            }
                        }
                }
            };
            lysaghtCatalog.AddSupplierPart(flashingMasterPart, flashingPart);

            #endregion


            #endregion // Lysaght Flashings


            #region Lysaght Fixings

            // Roof Zips
            lysaghtCatalog.AddSupplierPartWithFinishVariations(Fixing.EntityType.ENTITYID_RoofZipScrew50, "650112470", 11.55, "650112471", 14.13, 100, 100, 100, 100);

            // Wall Screws (M10 x 16mm)
            //lysaghtCatalog.AddSupplierPartWithFinishVariations(Fixing.EntityType.ENTITYID_TekScrewM10x16, "650110162", 50.63, "650110164", 7.98, 1000, 100);        // These are the "no neoprene" versions
            lysaghtCatalog.AddSupplierPartWithFinishVariations(Fixing.EntityType.ENTITYID_TekScrewM10x16, "650110160", 77.00, "650110170", 7.70, 1000, 100, 1000, 100);        // These are the "no neoprene" versions

            // Tek Screws 12x35
            lysaghtCatalog.AddSupplierPartWithFinishVariations(Fixing.EntityType.ENTITYID_TekScrewM12x35Unused, "650112350", 118.49, "650112351", 147.11, 1000, 1000, 1000, 1000);

            // Tek Screws 12x45
            lysaghtCatalog.AddSupplierPartWithFinishVariations(Fixing.EntityType.ENTITYID_TekScrewM12x45Unused, "650112450", 139.62, "650112451", 139.62, 1000, 1000, 1000, 1000);


            #endregion // Lysaght Fixings

            lysaghtCatalog.Save(CMFObjectSaveArgs.SaveAllChildren);

            #endregion // Lysaght Steel


            // Perform Pricing Updates
            // NOTE: Alternative to load directly from embedded resource. Note, Buld action will have to be changed from NONE to Embedded Resource
            //using (Stream pricingData = Assembly.GetExecutingAssembly().GetManifestResourceStream("ForeSite.Resources.Data.PricingLysaght201802.csv"))
            DoInitialize_SetLysaghtPricing(environment, SupplierPartsCatalog.LysaghtCatalogId, ForeSite.Properties.Resources.PricingLysaght201802, "Lysaght: PA Doors, Sheeting and Steel Framing (Feb 2018)");
            DoInitialize_SetLysaghtPricing(environment, SupplierPartsCatalog.LysaghtRadCatalogId, ForeSite.Properties.Resources.PricingLysaghtRads201802, "Lysaght: Roller Doors (Feb 2018)");

            return OperationResult.Success | OperationResult.DataChanged;
        }

        protected override OperationResult DoInitializeDomainPartsCatalogs(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            throw new NotImplementedException();
        }

        #endregion


        #region Schema-Specific Helper Methods

        private void DoInitialize_SetLysaghtPricing(CMFEnvironment environment, Guid catalogId, string csvData, string title = null)
        {
            // STEP 1: Get reference to catalog (throws exception if not found)
                SupplierPartsCatalog catalog = environment.GetEntityAs<SupplierPartsCatalog>(catalogId, ObjectDetailLevel.ALL);

            // STEP 2: Update catalog title
                if (title != null)
                {
                    catalog.Title = title;
                }

            // STEP 3: Instantiate and perform operation
                var operation = new SupplierPricingImportOperation(catalog);
                operation.CSVContents = csvData;
                operation.Import(forceImport: false);
                operation.Apply(saveCatalog: true);
        }

            protected OperationResult DoInitializeEntities_RADs_BD(StorageSchemaIdentifier version, CMFEnvironment environment)
            {
                #region B&D Roll-a-Doors

                var radSupplier = new Supplier(environment)
                {
                    Id = Supplier.BDFirmadoorSupplierId,
                    InitialState = ObjectInitState.New,
                    ContactType = ContactType.Organization,
                    OrganizationName = "B&D Firmadoor"
                };
                radSupplier.Save();


                var radCatalog = new SupplierPartsCatalog(environment)
                {
                    Id = SupplierPartsCatalog.BDRadCatalogId,
                    InitialState = ObjectInitState.New,
                    Title = "Firmadoor Roll-a-Doors 2013/2014",
                    Supplier = radSupplier,
                };


                #region RAD Drives

                Guid driveIdNone = new Guid("35F81F4E-DE6F-4B8A-B299-1A4545039343");
                Guid driveIdDirectDrive = new Guid("D155E58A-4C8B-4A45-A16B-3815ED4DF63A");
                Guid driveIdPlanetaryGearedDrive = new Guid("123E70C5-8080-4D5F-BE01-EB3CBF2FB352");
                Guid driveIdCommercialRemoteDrive = new Guid("E7FDA265-FBFB-4283-B183-053EB44E3D7A");
                Guid driveIdResidentialRemoteDrive = new Guid("10C0AB54-9F34-4261-B94F-1CA4B5E4BCA5");

                var noDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = driveIdNone,
                    InitialState = ObjectInitState.New
                };
                radCatalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.NoDriveId),
                    noDrivePart
                );


                var directChainDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = driveIdDirectDrive,
                    InitialState = ObjectInitState.New,
                    PartTitle = "Direct Chain Drive"
                };
                radCatalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.ChainDriveId),
                    directChainDrivePart
                );

                var planetaryChainDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = driveIdPlanetaryGearedDrive,
                    InitialState = ObjectInitState.New,
                    PartTitle = "Planetary Gear Chain Drive"
                };
                radCatalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.ChainDriveId),
                    planetaryChainDrivePart
                );


                var commercialMotorDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = driveIdCommercialRemoteDrive,
                    InitialState = ObjectInitState.New,
                    PartTitle = "Remote Control (Commercial)"
                };
                radCatalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.MotorDriveId),
                    commercialMotorDrivePart
                );

                var residentialMotorDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = driveIdResidentialRemoteDrive,
                    InitialState = ObjectInitState.New,
                    PartTitle = "Remote Control (Residential)"
                };
                radCatalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.MotorDriveId),
                    residentialMotorDrivePart
                );

                #endregion // RAD Drives


                var colorbondFinishType = environment.GetEntityAs<MetalFinishType>(MetalFinishType.ColorbondId);
                var zincAlumeFinishType = environment.GetEntityAs<MetalFinishType>(MetalFinishType.ZincAlumeId);

                var radMasterPart = environment.GetEntityAs<RadPart>(RadPart.DomesticRadId);

                // Series 1 Doors
                #region Series 1 Doors
                {
                    var radPart = new RadSupplierPart(environment)
                    {
                        InitialState = ObjectInitState.New,
                        PartNumber = "RAD-S1-RES",
                        Title = "Firmadoor Series 1 \"Residential\"",
                        WidthConstraint =
                            new NumericRange(ComparisonOperator.GTE, 850.0, ComparisonOperator.LTE, 3150),
                        HeightConstraint =
                            new NumericRange(ComparisonOperator.GTE, 500.0, ComparisonOperator.LTE, 3000),

                        DoorTopOverlap = 80.0,
                        DoorSideOverlap = 25.0,
                        TrackProfileBreadth = 25.0,
                        TrackProfileDepth = 30.0,

                        JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z10010),
                        JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),

                        DrivePartsSupportedList = new[]
                        {
                            noDrivePart,
                            directChainDrivePart,
                            residentialMotorDrivePart
                        },

                        #region Pricing

                        VariationsList = new SupplierPartVariation[]
                        {
                            #region Heights from 0 to 2200

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 302.82,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 950.0, ComparisonOperator.LTE, 2515.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 2200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 319.04,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 950.0, ComparisonOperator.LTE, 2515.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 2200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 329.86,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2515.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 2200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 346.08,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2515.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 2200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 427.19,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 2200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 443.42,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 2200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            #endregion // Heights from 0 to 2200

                            #region Heights from 2200 to 2500

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 356.90,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 950.0, ComparisonOperator.LTE, 2515.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2200.0, ComparisonOperator.LTE, 2500.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 373.12,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 950.0, ComparisonOperator.LTE, 2515.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2200.0, ComparisonOperator.LTE, 2500.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 389.34,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2515.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2200.0, ComparisonOperator.LTE, 2500.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 405.56,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2515.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2200.0, ComparisonOperator.LTE, 2500.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 470.45,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2200.0, ComparisonOperator.LTE, 2500.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 486.68,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2200.0, ComparisonOperator.LTE, 2500.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            #endregion // Heights from 2200 to 2500

                            #region Heights from 2500 to 3000

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 432.60,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 950.0, ComparisonOperator.LTE, 2515.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2500.0, ComparisonOperator.LTE, 3000.0)
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 448.82,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 950.0, ComparisonOperator.LTE, 2515.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2500.0, ComparisonOperator.LTE, 3000.0)
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 454.23,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2515.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2500.0, ComparisonOperator.LTE, 3000.0)
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 470.45,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2515.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2500.0, ComparisonOperator.LTE, 3000.0)
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 519.12,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2500.0, ComparisonOperator.LTE, 3000.0)
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 535.34,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2500.0, ComparisonOperator.LTE, 3000.0)
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            #endregion // Heights from 2500 to 3000
                        }

                        #endregion // Pricing
                    };
                    radCatalog.AddSupplierPart(radMasterPart, radPart);
                }

                {
                    var radPart = new RadSupplierPart(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Firmadoor Series 1 \"Residential\" Windlocked",
                        WidthConstraint =
                            new NumericRange(ComparisonOperator.GTE, 850.0, ComparisonOperator.LTE, 3150),
                        HeightConstraint =
                            new NumericRange(ComparisonOperator.GTE, 500.0, ComparisonOperator.LTE, 3000),
                        IsWindlocked = true,

                        DoorTopOverlap = 80.0,
                        DoorSideOverlap = 65.0,
                        TrackProfileBreadth = 25.0,
                        TrackProfileDepth = 127.0,

                        JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),
                        JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),

                        DrivePartsSupportedList = new[]
                        {
                            noDrivePart,
                            directChainDrivePart,
                            residentialMotorDrivePart
                        },

                        #region Pricing

                        VariationsList = new SupplierPartVariation[]
                        {
                            #region Heights from 0 to 2200

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 584.01,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 950.0, ComparisonOperator.LTE, 2515.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 2200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 600.23,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 950.0, ComparisonOperator.LTE, 2515.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 2200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 611.05,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2515.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 2200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 627.27,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2515.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 2200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 708.38,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 2200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 724.61,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 2200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            #endregion // Heights from 0 to 2200

                            #region Heights from 2200 to 2500

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 659.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 950.0, ComparisonOperator.LTE, 2515.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2200.0, ComparisonOperator.LTE, 2500.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 675.94,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 950.0, ComparisonOperator.LTE, 2515.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2200.0, ComparisonOperator.LTE, 2500.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 692.16,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2515.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2200.0, ComparisonOperator.LTE, 2500.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 708.38,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2515.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2200.0, ComparisonOperator.LTE, 2500.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 773.27,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2200.0, ComparisonOperator.LTE, 2500.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 789.50,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2200.0, ComparisonOperator.LTE, 2500.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            #endregion // Heights from 2200 to 2500

                            #region Heights from 2500 to 3000

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 773.27,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 950.0, ComparisonOperator.LTE, 2515.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2500.0, ComparisonOperator.LTE, 3000.0)
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 789.49,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 950.0, ComparisonOperator.LTE, 2515.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2500.0, ComparisonOperator.LTE, 3000.0)
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 794.90,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2515.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2500.0, ComparisonOperator.LTE, 3000.0)
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 811.12,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2515.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2500.0, ComparisonOperator.LTE, 3000.0)
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 859.79,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2500.0, ComparisonOperator.LTE, 3000.0)
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 876.01,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2500.0, ComparisonOperator.LTE, 3000.0)
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            #endregion // Heights from 2500 to 3000
                        }

                        #endregion // Pricing
                    };
                    radCatalog.AddSupplierPart(radMasterPart, radPart);
                }
                #endregion // Series 1 Doors

                // Series 3 "Maxi" Door
                #region Series 3 Doors
                radMasterPart = environment.GetEntityAs<RadPart>(RadPart.DomesticMaxiRadId);
                {
                    var radPart = new RadSupplierPart(environment)
                    {
                        InitialState = ObjectInitState.New,
                        PartNumber = "RAD-S3-MAXI",
                        Title = "Firmadoor Series 3 \"Maxi\"",
                        WidthConstraint =
                            new NumericRange(ComparisonOperator.GTE, 2500.0, ComparisonOperator.LTE, 5100),
                        HeightConstraint =
                            new NumericRange(ComparisonOperator.GTE, 500.0, ComparisonOperator.LTE, 3000),

                        DoorSideOverlap = 50.0,
                        TrackProfileBreadth = 25.0,
                        TrackProfileDepth = 127.0,

                        JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),
                        JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z25015),

                        DrivePartsSupportedList = new[]
                        {
                            noDrivePart,
                            directChainDrivePart,
                            residentialMotorDrivePart
                        },

                        #region Pricing
                        VariationsList = new SupplierPartVariation[]
                        {
                            #region Heights from 0 to 1800

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 638.09,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2500.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1800.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 573.20,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2500.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1800.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 665.12,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1800.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 594.83,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1800.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 719.20,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3900.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1800.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 648.90,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3900.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1800.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 757.05,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1800.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 681.35,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1800.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 816.53,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4800.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1800.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 735.42,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4800.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1800.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            #endregion // Heights from 0 to 1800

                            #region Heights from 1800 to 2100

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 681.35,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2500.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1800.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 611.05,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2500.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1800.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 724.61,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1800.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 654.31,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1800.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 784.09,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3900.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1800.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 702.98,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3900.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1800.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 854.39,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1800.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 767.87,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1800.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 903.05,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4800.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1800.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 811.13,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4800.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1800.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            #endregion // Heights from 1800 to 2100

                            #region Heights from 2100 to 2400

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 719.20,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2500.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 648.90,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2500.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 751.64,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 675.94,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 821.94,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3900.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 740.83,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3900.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 897.65,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 805.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 951.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4800.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 854.39,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4800.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            #endregion // Heights from 2100 to 2400

                            #region Heights from 2400 to 2700

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 735.42,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2500.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 2700.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 665.12,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2500.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 2700.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 773.27,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 2700.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 697.57,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 2700.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 848.98,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3900.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 2700.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 762.46,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3900.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 2700.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 919.28,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 2700.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 827.35,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 2700.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 984.17,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4800.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 2700.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 886.83,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4800.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 2700.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            #endregion // Heights from 2400 to 2700

                            #region Heights from 2700 to 3000

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 854.39,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2500.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2700.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 767.87,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2500.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2700.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },


                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 903.05,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2700.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 811.13,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2700.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 951.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3900.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2700.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 854.39,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3900.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2700.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1027.43,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2700.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 924.68,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2700.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1103.13,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4800.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2700.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                            },
                           new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 994.98,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4800.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2700.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                            },

                            #endregion // Heights from 2700 to 3000
                        }
                        #endregion // Pricing
                    };

                    radCatalog.AddSupplierPart(radMasterPart, radPart);
                }
                #endregion // Series 3 Doors

                // Series 2 "Commercial" Doors
                #region Series 2 Doors
                radMasterPart = environment.GetEntityAs<RadPart>(RadPart.CommercialRadId);
                {
                    var radPart = new RadSupplierPart(environment)
                    {
                        InitialState = ObjectInitState.New,
                        PartNumber = "RAD-S2-IND",
                        Title = "Firmadoor Series 2 \"Commercial\"",
                        WidthConstraint =
                            new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 5100),
                        HeightConstraint =
                            new NumericRange(ComparisonOperator.GTE, 500.0, ComparisonOperator.LTE, 5100),

                        DoorSideOverlap = 50.0,
                        TrackProfileBreadth = 25.0,
                        TrackProfileDepth = 127.0,

                        JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),
                        JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z25015),

                        DrivePartsSupportedList = new[]
                        {
                            noDrivePart,
                            directChainDrivePart,
                            planetaryChainDrivePart,
                            commercialMotorDrivePart
                        },

                        #region Pricing
                        VariationsList = new SupplierPartVariation[]
                        {
                            #region Heights from 0 to 1450

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 611.05,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 546.16,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 670.53,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 594.83,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 713.79,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 632.68,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 746.24,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 665.12,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 757.05,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 675.94,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 784.09,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 692.16,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 800.31,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 708.38,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 848.98,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 757.05,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 908.46,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 805.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 951.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 848.98,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },

                            #endregion // Heights from 0 to 1450

                            #region Heights from 1450 to 2100

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 697.57,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 616.46,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 757.05,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 675.94,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 805.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 708.38,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 843.57,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 757.05,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 870.61,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 778.68,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 903.05,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 805.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 935.50,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 832.76,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1000.39,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 886.83,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1059.87,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 940.91,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1113.95,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 994.98,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },

                            #endregion // Heights from 1450 to 2100

                            #region Heights from 2100 to 2400

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 751.64,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 659.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 816.53,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 735.42,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 870.61,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 767.87,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 908.46,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 816.53,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 967.94,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 854.39,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1005.80,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 886.83,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1043.65,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 951.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1086.91,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 984.17,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1168.02,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1049.06,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1265.36,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1108.54,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },

                            #endregion // Heights from 2100 to 2400

                            #region Heights from 2400 to 3000

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 951.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 865.20,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1016.61,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 919.28,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1065.28,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 957.13,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1081.50,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 978.76,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1097.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 989.57,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1205.87,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1092.32,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1276.17,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1146.39,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1330.25,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1200.47,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1416.77,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1281.58,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1443.80,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1357.28,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },

                            #endregion // Heights from 2400 to 3000

                            #region Heights from 3000 to 3300

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1000.39,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 908.46,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1097.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 973.35,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1140.98,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1022.02,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1189.65,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1043.65,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1205.87,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1065.28,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1297.80,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1178.84,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1346.47,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1227.50,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1405.95,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1281.58,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1462.19,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1330.25,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1519.51,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1378.91,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },

                            #endregion // Heights from 3000 to 3300

                            #region Heights from 3300 to 3600

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1054.46,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 951.72,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1178.84,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1065.28,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1254.54,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1135.58,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1297.80,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1168.02,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1351.88,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1211.28,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1389.73,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1243.73,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1460.03,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1314.02,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1524.92,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1368.10,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1584.40,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1422.17,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1643.88,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1476.25,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },

                            #endregion // Heights from 3300 to 3600

                            #region Heights from 3600 to 4200

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1200.47,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1081.50,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1259.95,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1140.98,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1314.02,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1184.24,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1357.28,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1222.10,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1378.91,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1238.32,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1541.14,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1389.73,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1616.84,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1470.84,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1697.96,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1535.73,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1768.25,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1589.81,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1833.14,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1649.29,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },

                            #endregion // Heights from 3600 to 4200

                            #region Heights from 4200 to 5100

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1389.73,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1265.36,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1481.66,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1351.88,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1551.95,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1411.36,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1606.03,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1449.21,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1627.66,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1465.43,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1784.48,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1611.44,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1827.74,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1719.59,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1979.15,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1779.07,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2060.26,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1854.77,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2098.11,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 1925.07,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },

                            #endregion // Heights from 4200 to 5100

                        }
                        #endregion // Pricing
                    };

                    radCatalog.AddSupplierPart(radMasterPart, radPart);
                }

                {
                    var radPart = new RadSupplierPart(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Firmadoor Series 2 \"Commercial\" Windlocked",
                        WidthConstraint =
                            new NumericRange(ComparisonOperator.GTE, 1125.0, ComparisonOperator.LTE, 5500),
                        HeightConstraint =
                            new NumericRange(ComparisonOperator.GTE, 500.0, ComparisonOperator.LTE, 5100),

                        IsWindlocked = true,

                        DoorSideOverlap = 50.0,
                        TrackProfileBreadth = 25.0,
                        TrackProfileDepth = 127.0,

                        JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z20015),
                        JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z25015),

                        DrivePartsSupportedList = new[]
                        {
                            noDrivePart,
                            directChainDrivePart,
                            planetaryChainDrivePart,
                            commercialMotorDrivePart
                        },

                        #region Pricing
                        VariationsList = new SupplierPartVariation[]
                        {
                            #region Heights from 0 to 1450

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 0.0, ComparisonOperator.LTE, 1450.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },

                            #endregion // Heights from 0 to 1450

                            #region Heights from 1450 to 2100

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 1450.0, ComparisonOperator.LTE, 2100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },

                            #endregion // Heights from 1450 to 2100

                            #region Heights from 2100 to 2400

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2100.0, ComparisonOperator.LTE, 2400.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = null,
                                DrivePartsSupportedList = new[]
                                {
                                    noDrivePart,
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            #endregion // Heights from 2100 to 2400

                            #region Heights from 2400 to 3000

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2400.0, ComparisonOperator.LTE, 3000.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = directChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    directChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            #endregion // Heights from 2400 to 3000

                            #region Heights from 3000 to 3300

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3000.0, ComparisonOperator.LTE, 3300.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            #endregion // Heights from 3000 to 3300

                            #region Heights from 3300 to 3600

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3300.0, ComparisonOperator.LTE, 3600.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            #endregion // Heights from 3300 to 3600

                            #region Heights from 3600 to 4200

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3600.0, ComparisonOperator.LTE, 4200.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            #endregion // Heights from 3600 to 4200

                            #region Heights from 4200 to 5100

                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 2800.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 2800.0, ComparisonOperator.LTE, 3150.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3150.0, ComparisonOperator.LTE, 3400.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3400.0, ComparisonOperator.LTE, 3550.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3550.0, ComparisonOperator.LTE, 3760.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 3760.0, ComparisonOperator.LTE, 4050.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4050.0, ComparisonOperator.LTE, 4370.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4370.0, ComparisonOperator.LTE, 4600.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4600.0, ComparisonOperator.LTE, 4900.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4900.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5100.0, ComparisonOperator.LTE, 5300.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = colorbondFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },
                            new RadSupplierPartVariation(environment)
                            {
                                InitialState = ObjectInitState.New,
                                UnitPrice = 2222.0,
                                ConditionsList = new Condition[]
                                {
                                    new RadWidthCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 5300.0, ComparisonOperator.LTE, 5500.0),
                                    },
                                    new RadHeightCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = new NumericRange(ComparisonOperator.GT, 4200.0, ComparisonOperator.LTE, 5100.0),
                                    },
                                    new MetalFinishTypeCondition(environment)
                                    {
                                        InitialState = ObjectInitState.New,
                                        Condition = zincAlumeFinishType
                                    },
                                },
                                DrivePartSupplied = planetaryChainDrivePart,
                                DrivePartsSupportedList = new[]
                                {
                                    planetaryChainDrivePart,
                                    commercialMotorDrivePart
                                }
                            },

                            #endregion // Heights from 4200 to 5100

                        }
                        #endregion // Pricing
                    };
                    radCatalog.AddSupplierPart(radMasterPart, radPart);
                }
                #endregion // Series 2 Doors

                radCatalog.Save(CMFObjectSaveArgs.SaveAllChildren);

                #endregion // B&D Roll-a-Doors

                return OperationResult.Success | OperationResult.DataChanged;
            }




            protected OperationResult DoInitializeEntities_RADs_Lysaght(StorageSchemaIdentifier version, CMFEnvironment environment)
            {
                #region Lysaght Roll-a-Doors


                Supplier radSupplier = environment.GetEntityAs<Supplier>(Supplier.LysaghtSupplierId);
                SupplierPartsCatalog radCatalog = new SupplierPartsCatalog(environment)
                {
                    Id = SupplierPartsCatalog.LysaghtRadCatalogId,
                    InitialState = ObjectInitState.New,
                    Title = "Lysaght Roller Doors 2016/2017",
                    Supplier = radSupplier,
                };


                #region RAD Drives

                //Dictionary<string, RadDriveSupplierPart> drivePartsMap = new Dictionary<string, RadDriveSupplierPart>();

                RadDriveSupplierPart noDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = LysaghtSupplierParts.LysaghtDriveIdNone,
                    InitialState = ObjectInitState.New,
                    PartNumber = LysaghtSupplierParts.LysaghtDrivePartNumberNone
                };
                radCatalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.NoDriveId),
                    noDrivePart
                );
                //drivePartsMap.Add(LysaghtDrivePartNumberNone, noDrivePart);


                RadDriveSupplierPart directChainDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = LysaghtSupplierParts.LysaghtDriveIdDirectDrive,
                    InitialState = ObjectInitState.New,
                    PartTitle = "Direct Chain Drive",
                    PartNumber = LysaghtSupplierParts.LysaghtDrivePartNumberDirectDrive
                };
                radCatalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.ChainDriveId),
                    directChainDrivePart
                );
                //drivePartsMap.Add(LysaghtDrivePartNumberDirectDrive, directChainDrivePart);

                RadDriveSupplierPart planetaryChainDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = LysaghtSupplierParts.LysaghtDriveIdPlanetaryGearedDrive,
                    InitialState = ObjectInitState.New,
                    PartTitle = "Planetary Gear Chain Drive",
                    PartNumber = LysaghtSupplierParts.LysaghtDrivePartNumberPlanetaryGearedDrive
                };
                radCatalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.ChainDriveId),
                    planetaryChainDrivePart
                );
                //drivePartsMap.Add(LysaghtDrivePartNumberPlanetaryGearedDrive, planetaryChainDrivePart);


                RadDriveSupplierPart commercialMotorDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = LysaghtSupplierParts.LysaghtDriveIdCommercialRemoteDrive,
                    InitialState = ObjectInitState.New,
                    PartTitle = "Remote Control (Commercial)",
                    PartNumber = LysaghtSupplierParts.LysaghtDrivePartNumberCommercialRemoteDrive
                };
                radCatalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.MotorDriveId),
                    commercialMotorDrivePart
                );
                //drivePartsMap.Add(LysaghtDrivePartNumberCommercialRemoteDrive, commercialMotorDrivePart);

                RadDriveSupplierPart residentialMotorDrivePart = new RadDriveSupplierPart(environment)
                {
                    Id = LysaghtSupplierParts.LysaghtDriveIdResidentialRemoteDrive,
                    InitialState = ObjectInitState.New,
                    PartTitle = "Remote Control (Residential)",
                    PartNumber = LysaghtSupplierParts.LysaghtDrivePartNumberResidentialRemoteDrive
                };
                radCatalog.AddSupplierPart(
                    environment.GetEntityAs<RadDrivePart>(RadDrivePart.MotorDriveId),
                    residentialMotorDrivePart
                );
                //drivePartsMap.Add(LysaghtDrivePartNumberResidentialRemoteDrive, residentialMotorDrivePart);

                radCatalog.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

                #endregion // RAD Drives



                Dictionary<string, RadDriveSupplierPart> drivePartsMap = LysaghtRadVariationImporter.GetDrivePartsMapLysaght(environment);
                var radMasterPart = environment.GetEntityAs<RadPart>(RadPart.DomesticRadId);

                // Series 1 Doors
                #region Series 1 Doors
                {
                    var radPart = new RadSupplierPart(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Firmadoor Series 1 \"Residential\"",
                        WidthConstraint =
                            new NumericRange(ComparisonOperator.GTE, 850.0, ComparisonOperator.LTE, 3150),
                        HeightConstraint =
                            new NumericRange(ComparisonOperator.GTE, 500.0, ComparisonOperator.LTE, 3000),

                        DoorTopOverlap = 80.0,
                        DoorSideOverlap = 25.0,
                        TrackProfileBreadth = 25.0,
                        TrackProfileDepth = 30.0,

                        JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z10010),
                        JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),

                        DrivePartsSupportedList = new[]
                        {
                            noDrivePart,
                            directChainDrivePart,
                            residentialMotorDrivePart
                        },
                    };


                    #region Data

                    string data = 
@"680404121,FRMADR SER1 <1200HX<1250W CB  ,367.98,,
680404122,FRMADR SER1 <2200HX<1250W CB  ,367.97,,
680404123,FRMADR SER1 <2500HX<1250W CB  ,433.75,,
680404124,FRMADR SER1 <3000HX<1250W CB  ,525.78,,
680404181,FRMADR SER1 <1200HX<1850W CB  ,368.05,,
680404182,FRMADR SER1 <2200HX<1850W CB  ,368.01,,
680404183,FRMADR SER1 <2500HX<1850W CB  ,433.77,,
680404184,FRMADR SER1 <3000HX<1850W CB  ,525.74,,
680404251,FRMADR SER1 <1200HX<2515W CB  ,368.05,,
680404252,FRMADR SER1 <2200HX<2515W CB  ,368.02,,
680404253,FRMADR SER1 <2500HX<2515W CB  ,433.77,,
680404254,FRMADR SER1 <3000HX<2515W CB  ,525.7,,
680404281,FRMADR SER1 <1200HX<2800W CB  ,400.83,,
680404282,FRMADR SER1 <2200HX<2800W CB  ,400.91,,
680404283,FRMADR SER1 <2500HX<2800W CB  ,473.21,,
680404284,FRMADR SER1 <3000HX<2800W CB  ,552.02,,
680404311,FRMADR SER1 <1200HX<3150W CB  ,519.15,,
680404312,FRMADR SER1 <2200HX<3150W CB  ,519.18,,
680404313,FRMADR SER1 <2500HX<3150W CB  ,571.78,,
680404314,FRMADR SER1 <3000HX<3150W CB  ,630.94,,
680405121,FRMADR SER1 <1200HX<1250W ZL  ,387.71,,
680405122,FRMADR SER1 <2200HX<1250W ZL  ,387.72,,
680405123,FRMADR SER1 <2500HX<1250W ZL  ,453.49,,
680405124,FRMADR SER1 <3000HX<1250W ZL  ,545.4,,
680405181,FRMADR SER1 <1200HX<1850W ZL  ,387.69,,
680405182,FRMADR SER1 <2200HX<1850W ZL  ,387.77,,
680405183,FRMADR SER1 <2500HX<1850W ZL  ,453.47,,
680405184,FRMADR SER1 <3000HX<1850W ZL  ,545.4,,
680405251,FRMADR SER1 <1200HX<2515W ZL  ,387.75,,
680405252,FRMADR SER1 <2200HX<2515W ZL  ,387.75,,
680405253,FRMADR SER1 <2500HX<2515W ZL  ,453.48,,
680405254,FRMADR SER1 <3000HX<2515W ZL  ,545.49,,
680405281,FRMADR SER1 <1200HX<2800W ZL  ,420.61,,
680405282,FRMADR SER1 <2200HX<2800W ZL  ,420.55,,
680405283,FRMADR SER1 <2500HX<2800W ZL  ,492.9,,
680405284,FRMADR SER1 <3000HX<2800W ZL  ,571.8,,
680405311,FRMADR SER1 <1200HX<3150W ZL  ,538.93,,
680405312,FRMADR SER1 <2200HX<3150W ZL  ,538.82,,
680405313,FRMADR SER1 <2500HX<3150W ZL  ,591.48,,
680405314,FRMADR SER1 <3000HX<3150W ZL  ,650.62,,
";
                    LysaghtRadVariationImporter.Import(radPart, data, drivePartsMap);
                    radPart.Save(new CMFObjectSaveArgs() {Depth = ObjectTreeDepth.AllChildren});
                    #endregion 


                    radCatalog.AddSupplierPart(radMasterPart, radPart);
                }

                {
                    var radPart = new RadSupplierPart(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Firmadoor Series 1 \"Residential\" Windlocked",
                        WidthConstraint =
                            new NumericRange(ComparisonOperator.GTE, 850.0, ComparisonOperator.LTE, 3150),
                        HeightConstraint =
                            new NumericRange(ComparisonOperator.GTE, 500.0, ComparisonOperator.LTE, 3000),
                        IsWindlocked = true,

                        DoorTopOverlap = 80.0,
                        DoorSideOverlap = 65.0,
                        TrackProfileBreadth = 25.0,
                        TrackProfileDepth = 127.0,

                        JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),
                        JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),

                        DrivePartsSupportedList = new[]
                        {
                            noDrivePart,
                            directChainDrivePart,
                            residentialMotorDrivePart
                        },
                    };

                    #region Variation Data

                    string data
= @"680406121,FRMADR SER1 WL<1200HX<1250W CB,688.65,,
680406122,FRMADR SER1 WL<2200HX<1250W CB,725.97,,
680406123,FRMADR SER1 WL<2500HX<1250W CB,782.58,,
680406124,FRMADR SER1 WL<3000HX<1250W CB,883.48,,
680406181,FRMADR SER1 WL<1200HX<1850W CB,710.4,,
680406182,FRMADR SER1 WL<2200HX<1850W CB,749.35,,
680406183,FRMADR SER1 WL<2500HX<1850W CB,809.65,,
680406184,FRMADR SER1 WL<3000HX<1850W CB,914.65,,
680406251,FRMADR SER1 WL<1200HX<2515W CB,734.59,,
680406252,FRMADR SER1 WL<2200HX<2515W CB,754.28,,
680406253,FRMADR SER1 WL<2500HX<2515W CB,844.51,,
680406254,FRMADR SER1 WL<3000HX<2515W CB,943.36,,
680406281,FRMADR SER1 WL<1200HX<2800W CB,789.96,,
680406282,FRMADR SER1 WL<2200HX<2800W CB,828.11,,
680406283,FRMADR SER1 WL<2500HX<2800W CB,888.81,,
680406284,FRMADR SER1 WL<3000HX<2800W CB,986.83,,
680406311,FRMADR SER1 WL<1200HX<3150W CB,837.53,,
680406312,FRMADR SER1 WL<2200HX<3150W CB,873.22,,
680406313,FRMADR SER1 WL<2500HX<3150W CB,939.67,,
680406314,FRMADR SER1 WL<3000HX<3150W CB,1038.51,,
680407121,FRMADR SER1 WL<1200HX<1250W ZL,653.79,,
680407122,FRMADR SER1 WL<2200HX<1250W ZL,684.97,,
680407123,FRMADR SER1 WL<2500HX<1250W ZL,741.56,,
680407124,FRMADR SER1 WL<3000HX<1250W ZL,832.2,,
680407181,FRMADR SER1 WL<1200HX<1850W ZL,671.43,,
680407182,FRMADR SER1 WL<2200HX<1850W ZL,708.75,,
680407183,FRMADR SER1 WL<2500HX<1850W ZL,764.94,,
680407184,FRMADR SER1 WL<3000HX<1850W ZL,862.56,,
680407251,FRMADR SER1 WL<1200HX<2515W ZL,694.81,,
680407252,FRMADR SER1 WL<2200HX<2515W ZL,712.44,,
680407253,FRMADR SER1 WL<2500HX<2515W ZL,796.11,,
680407254,FRMADR SER1 WL<3000HX<2515W ZL,886.35,,
680407281,FRMADR SER1 WL<1200HX<2800W ZL,745.25,,
680407282,FRMADR SER1 WL<2200HX<2800W ZL,780.11,,
680407283,FRMADR SER1 WL<2500HX<2800W ZL,835.08,,
680407284,FRMADR SER1 WL<3000HX<2800W ZL,927.36,,
680407311,FRMADR SER1 WL<1200HX<3150W ZL,787.5,,
680407312,FRMADR SER1 WL<2200HX<3150W ZL,819.49,,
680407313,FRMADR SER1 WL<2500HX<3150W ZL,881.43,,
680407314,FRMADR SER1 WL<3000HX<3150W ZL,973.3,,
";

                    LysaghtRadVariationImporter.Import(radPart, data, drivePartsMap);
                    radPart.Save(CMFObjectSaveArgs.SaveAllChildren);

                    #endregion // Variation Data

                    radCatalog.AddSupplierPart(radMasterPart, radPart);
                }
                #endregion // Series 1 Doors

                // Series 3 "Maxi" Door
                #region Series 3 Doors
                radMasterPart = environment.GetEntityAs<RadPart>(RadPart.DomesticMaxiRadId);
                {
                    var radPart = new RadSupplierPart(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Firmadoor Series 3 \"Maxi\"",
                        WidthConstraint =
                            new NumericRange(ComparisonOperator.GTE, 2500.0, ComparisonOperator.LTE, 5100),
                        HeightConstraint =
                            new NumericRange(ComparisonOperator.GTE, 500.0, ComparisonOperator.LTE, 3000),

                        DoorSideOverlap = 50.0,
                        TrackProfileBreadth = 25.0,
                        TrackProfileDepth = 127.0,

                        JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),
                        JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z25015),

                        DrivePartsSupportedList = new[]
                        {
                            noDrivePart,
                            directChainDrivePart,
                            residentialMotorDrivePart
                        },
                    };

                    #region Variation Data

                    string data
= @"680412484,FRMADR SER3 <2700HX<4800W CB  ,1114.28,,
680412485,FRMADR SER3 <3000HX<4800W CB  ,1240.98,,
680412511,FRMADR SER3 <1200HX<5100W CB  ,0,,
680412512,FRMADR SER3 <2100HX<5100W CB  ,1095.13,,
680412513,FRMADR SER3 <2400HX<5100W CB  ,1152.25,,
680412514,FRMADR SER3 <2700HX<5100W CB  ,1190.28,,
680412515,FRMADR SER3 <3000HX<5100W CB  ,1329.94,,
680413341,FRMADR SER3 <1200HX<3400W ZL  ,0,,
680413342,FRMADR SER3 <2100HX<3400W ZL  ,752.82,,
680413343,FRMADR SER3 <2400HX<3400W ZL  ,797.17,,
680413344,FRMADR SER3 <2700HX<3400W ZL  ,816.12,,
680413345,FRMADR SER3 <3000HX<3400W ZL  ,936.58,,
680413391,FRMADR SER3 <1200HX<3900W ZL  ,0,,
680413392,FRMADR SER3 <2100HX<3900W ZL  ,803.51,,
680413393,FRMADR SER3 <2400HX<3900W ZL  ,828.78,,
680413394,FRMADR SER3 <2700HX<3900W ZL  ,854.21,,
680413395,FRMADR SER3 <3000HX<3900W ZL  ,987.31,,
680413431,FRMADR SER3 <1200HX<4370W ZL  ,0,,
680413432,FRMADR SER3 <2100HX<4370W ZL  ,860.59,,
680413433,FRMADR SER3 <2400HX<4370W ZL  ,905.04,,
680413434,FRMADR SER3 <2700HX<4370W ZL  ,930.42,,
680413435,FRMADR SER3 <3000HX<4370W ZL  ,1038.11,,
680413481,FRMADR SER3 <1200HX<4800W ZL  ,0,,
680413482,FRMADR SER3 <2100HX<4800W ZL  ,936.58,,
680413483,FRMADR SER3 <2400HX<4800W ZL  ,981.1,,
680413484,FRMADR SER3 <2700HX<4800W ZL  ,1006.52,,
680413485,FRMADR SER3 <3000HX<4800W ZL  ,1120.59,,
680413511,FRMADR SER3 <1200HX<5100W ZL  ,0,,
680413512,FRMADR SER3 <2100HX<5100W ZL  ,987.31,,
680413513,FRMADR SER3 <2400HX<5100W ZL  ,1038.11,,
680413514,FRMADR SER3 <2700HX<5100W ZL  ,1076.14,,
680413515,FRMADR SER3 <3000HX<5100W ZL  ,1202.89,,
";

                    LysaghtRadVariationImporter.Import(radPart, data, drivePartsMap);
                    radPart.Save(CMFObjectSaveArgs.SaveAllChildren);

                    #endregion // Variation Data

                    radCatalog.AddSupplierPart(radMasterPart, radPart);
                }
                #endregion // Series 3 Doors

                // Series 2 "Commercial" Doors
                #region Series 2 Doors
                radMasterPart = environment.GetEntityAs<RadPart>(RadPart.CommercialRadId);
                {
                    var radPart = new RadSupplierPart(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Firmadoor Series 2 \"Industrial\"",
                        WidthConstraint =
                            new NumericRange(ComparisonOperator.GTE, 2000.0, ComparisonOperator.LTE, 5100),
                        HeightConstraint =
                            new NumericRange(ComparisonOperator.GTE, 500.0, ComparisonOperator.LTE, 5100),

                        DoorSideOverlap = 50.0,
                        TrackProfileBreadth = 25.0,
                        TrackProfileDepth = 127.0,

                        JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z15012),
                        JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z25015),

                        DrivePartsSupportedList = new[]
                        {
                            noDrivePart,
                            directChainDrivePart,
                            planetaryChainDrivePart,
                            commercialMotorDrivePart
                        },

                    };

                    #region Variation Data

                    string data
= @"680420281,FRMADR SER2 <1450HX<2800W CB  ,843.26,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420282,FRMADR SER2 <2100HX<2800W CB  ,929.79,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420283,FRMADR SER2 <2400HX<2800W CB  ,985.22,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420284,FRMADR SER2 <3000HX<2800W CB  ,1193.69,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420285,FRMADR SER2 <3300HX<2800W CB  ,1247.83,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420286,FRMADR SER2 <3600HX<2800W CB  ,1302.39,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420287,FRMADR SER2 <4200HX<2800W CB  ,1452.04,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420288,FRMADR SER2 <5100HX<2800W CB  ,1649.42,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420311,FRMADR SER2 <1450HX<3150W CB  ,903.36,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420312,FRMADR SER2 <2100HX<3150W CB  ,995.44,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420313,FRMADR SER2 <2400HX<3150W CB  ,1052.58,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420314,FRMADR SER2 <3000HX<3150W CB  ,1259.76,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420315,FRMADR SER2 <3300HX<3150W CB  ,1343.75,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420316,FRMADR SER2 <3600HX<3150W CB  ,1430.71,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420317,FRMADR SER2 <4200HX<3150W CB  ,1513.85,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420318,FRMADR SER2 <5100HX<3150W CB  ,1744.48,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420341,FRMADR SER2 <1450HX<3400W CB  ,946.85,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420342,FRMADR SER2 <2100HX<3400W CB  ,1044.05,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420343,FRMADR SER2 <2400HX<3400W CB  ,1110.13,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420344,FRMADR SER2 <3000HX<3400W CB  ,1310.5,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420345,FRMADR SER2 <3300HX<3400W CB  ,1393.63,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420346,FRMADR SER2 <3600HX<3400W CB  ,1510.02,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420347,FRMADR SER2 <4200HX<3400W CB  ,1568.85,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420348,FRMADR SER2 <5100HX<3400W CB  ,1817.39,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420351,FRMADR SER2 <1450HX<3550W CB  ,981.8,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420352,FRMADR SER2 <2100HX<3550W CB  ,1086.26,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420353,FRMADR SER2 <2400HX<3550W CB  ,1152.33,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420354,FRMADR SER2 <3000HX<3550W CB  ,1331.39,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420355,FRMADR SER2 <3300HX<3550W CB  ,1443.08,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420356,FRMADR SER2 <3600HX<3550W CB  ,1555.63,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420357,FRMADR SER2 <4200HX<3550W CB  ,1612.33,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420358,FRMADR SER2 <5100HX<3550W CB  ,1870.67,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420371,FRMADR SER2 <1450HX<3760W CB  ,993.75,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420372,FRMADR SER2 <2100HX<3760W CB  ,1111.41,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420373,FRMADR SER2 <2400HX<3760W CB  ,1209.89,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420374,FRMADR SER2 <3000HX<3760W CB  ,1346.73,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420375,FRMADR SER2 <3300HX<3760W CB  ,1458.86,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420376,FRMADR SER2 <3600HX<3760W CB  ,1607.21,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420377,FRMADR SER2 <4200HX<3760W CB  ,1637.49,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420378,FRMADR SER2 <5100HX<3760W CB  ,1893.7,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420401,FRMADR SER2 <1450HX<4050W CB  ,1019.32,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420402,FRMADR SER2 <2100HX<4050W CB  ,1144.66,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420403,FRMADR SER2 <2400HX<4050W CB  ,1252.52,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420404,FRMADR SER2 <3000HX<4050W CB  ,1459.7,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420405,FRMADR SER2 <3300HX<4050W CB  ,1553.92,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420406,FRMADR SER2 <3600HX<4050W CB  ,1646,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420407,FRMADR SER2 <4200HX<4050W CB  ,1805.02,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420408,FRMADR SER2 <5100HX<4050W CB  ,2057.83,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420431,FRMADR SER2 <1450HX<4370W CB  ,1038.08,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420432,FRMADR SER2 <2100HX<4370W CB  ,1180.05,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420433,FRMADR SER2 <2400HX<4370W CB  ,1293.02,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420434,FRMADR SER2 <3000HX<4370W CB  ,1529.19,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420435,FRMADR SER2 <3300HX<4370W CB  ,1604.66,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420436,FRMADR SER2 <3600HX<4370W CB  ,1723.6,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420437,FRMADR SER2 <4200HX<4370W CB  ,1883.89,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420438,FRMADR SER2 <5100HX<4370W CB  ,2173.78,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420461,FRMADR SER2 <1450HX<4600W CB  ,1090.52,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420462,FRMADR SER2 <2100HX<4600W CB  ,1243.57,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420463,FRMADR SER2 <2400HX<4600W CB  ,1334.37,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420464,FRMADR SER2 <3000HX<4600W CB  ,1586.33,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420465,FRMADR SER2 <3300HX<4600W CB  ,1665.62,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420466,FRMADR SER2 <3600HX<4600W CB  ,1785.84,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420467,FRMADR SER2 <4200HX<4600W CB  ,1969.58,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420468,FRMADR SER2 <5100HX<4600W CB  ,2258.2,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420491,FRMADR SER2 <1450HX<4900W CB  ,1147.64,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420492,FRMADR SER2 <2100HX<4900W CB  ,1304.95,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420493,FRMADR SER2 <2400HX<4900W CB  ,1418.36,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420494,FRMADR SER2 <3000HX<4900W CB  ,1675.42,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420495,FRMADR SER2 <3300HX<4900W CB  ,1727,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420496,FRMADR SER2 <3600HX<4900W CB  ,1848.94,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420497,FRMADR SER2 <4200HX<4900W CB  ,2039.5,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420498,FRMADR SER2 <5100HX<4900W CB  ,2343.46,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420511,FRMADR SER2 <1450HX<5100W CB  ,1192.41,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420512,FRMADR SER2 <2100HX<5100W CB  ,1362.93,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420513,FRMADR SER2 <2400HX<5100W CB  ,1518.11,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420514,FRMADR SER2 <3000HX<5100W CB  ,1706.97,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680420515,FRMADR SER2 <3300HX<5100W CB  ,1782,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420516,FRMADR SER2 <3600HX<5100W CB  ,1910.32,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420517,FRMADR SER2 <4200HX<5100W CB  ,2105.58,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680420518,FRMADR SER2 <5100HX<5100W CB  ,2427.87,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421281,FRMADR SER2 <1450HX<2800W ZL  ,773.77,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421282,FRMADR SER2 <2100HX<2800W ZL  ,850.93,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421283,FRMADR SER2 <2400HX<2800W ZL  ,893.98,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421284,FRMADR SER2 <3000HX<2800W ZL  ,1105.01,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421285,FRMADR SER2 <3300HX<2800W ZL  ,1149.77,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421286,FRMADR SER2 <3600HX<2800W ZL  ,1194.11,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421287,FRMADR SER2 <4200HX<2800W ZL  ,1331.81,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421288,FRMADR SER2 <5100HX<2800W ZL  ,1521.1,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421311,FRMADR SER2 <1450HX<3150W ZL  ,827.05,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421312,FRMADR SER2 <2100HX<3150W ZL  ,910.62,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421313,FRMADR SER2 <2400HX<3150W ZL  ,970.29,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421314,FRMADR SER2 <3000HX<3150W ZL  ,1160.01,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421315,FRMADR SER2 <3300HX<3150W ZL  ,1218.41,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421316,FRMADR SER2 <3600HX<3150W ZL  ,1310.5,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421317,FRMADR SER2 <4200HX<3150W ZL  ,1389.79,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421318,FRMADR SER2 <5100HX<3150W ZL  ,1607.21,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421341,FRMADR SER2 <1450HX<3400W ZL  ,866.7,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421342,FRMADR SER2 <2100HX<3400W ZL  ,943.87,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421343,FRMADR SER2 <2400HX<3400W ZL  ,1003.12,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421344,FRMADR SER2 <3000HX<3400W ZL  ,1202.64,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421345,FRMADR SER2 <3300HX<3400W ZL  ,1267.87,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421346,FRMADR SER2 <3600HX<3400W ZL  ,1386.39,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421347,FRMADR SER2 <4200HX<3400W ZL  ,1435.84,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421348,FRMADR SER2 <5100HX<3400W ZL  ,1671.17,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421351,FRMADR SER2 <1450HX<3550W ZL  ,897.4,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421352,FRMADR SER2 <2100HX<3550W ZL  ,992.89,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421353,FRMADR SER2 <2400HX<3550W ZL  ,1052.58,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421354,FRMADR SER2 <3000HX<3550W ZL  ,1224.38,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421355,FRMADR SER2 <3300HX<3550W ZL  ,1293.02,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421356,FRMADR SER2 <3600HX<3550W ZL  ,1420.49,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421357,FRMADR SER2 <4200HX<3550W ZL  ,1475.05,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421358,FRMADR SER2 <5100HX<3550W ZL  ,1709.96,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421371,FRMADR SER2 <1450HX<3760W ZL  ,910.62,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421372,FRMADR SER2 <2100HX<3760W ZL  ,1014.63,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421373,FRMADR SER2 <2400HX<3760W ZL  ,1093.5,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421374,FRMADR SER2 <3000HX<3760W ZL  ,1235.9,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421375,FRMADR SER2 <3300HX<3760W ZL  ,1310.5,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421376,FRMADR SER2 <3600HX<3760W ZL  ,1464.83,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421377,FRMADR SER2 <4200HX<3760W ZL  ,1489.55,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421378,FRMADR SER2 <5100HX<3760W ZL  ,1725.31,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421401,FRMADR SER2 <1450HX<4050W ZL  ,927.24,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421402,FRMADR SER2 <2100HX<4050W ZL  ,1043.62,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421403,FRMADR SER2 <2400HX<4050W ZL  ,1126.76,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421404,FRMADR SER2 <3000HX<4050W ZL  ,1341.2,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421405,FRMADR SER2 <3300HX<4050W ZL  ,1432.85,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421406,FRMADR SER2 <3600HX<4050W ZL  ,1499.78,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421407,FRMADR SER2 <4200HX<4050W ZL  ,1648.56,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421408,FRMADR SER2 <5100HX<4050W ZL  ,1878.78,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421431,FRMADR SER2 <1450HX<4370W ZL  ,944.72,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421432,FRMADR SER2 <2100HX<4370W ZL  ,1073.46,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421433,FRMADR SER2 <2400HX<4370W ZL  ,1192.83,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421434,FRMADR SER2 <3000HX<4370W ZL  ,1398.74,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421435,FRMADR SER2 <3300HX<4370W ZL  ,1479.32,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421436,FRMADR SER2 <3600HX<4370W ZL  ,1567.56,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421437,FRMADR SER2 <4200HX<4370W ZL  ,1733.82,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421438,FRMADR SER2 <5100HX<4370W ZL  ,1987.48,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421461,FRMADR SER2 <1450HX<4600W ZL  ,993.75,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421462,FRMADR SER2 <2100HX<4600W ZL  ,1126.76,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421463,FRMADR SER2 <2400HX<4600W ZL  ,1226.94,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421464,FRMADR SER2 <3000HX<4600W ZL  ,1454.17,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421465,FRMADR SER2 <3300HX<4600W ZL  ,1536.87,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421466,FRMADR SER2 <3600HX<4600W ZL  ,1624.69,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421467,FRMADR SER2 <4200HX<4600W ZL  ,1795.64,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421468,FRMADR SER2 <5100HX<4600W ZL  ,2053.57,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421491,FRMADR SER2 <1450HX<4900W ZL  ,1046.18,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421492,FRMADR SER2 <2100HX<4900W ZL  ,1184.74,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421493,FRMADR SER2 <2400HX<4900W ZL  ,1293.02,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421494,FRMADR SER2 <3000HX<4900W ZL  ,1537.3,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421495,FRMADR SER2 <3300HX<4900W ZL  ,1589.31,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421496,FRMADR SER2 <3600HX<4900W ZL  ,1684.37,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421497,FRMADR SER2 <4200HX<4900W ZL  ,1857.89,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421498,FRMADR SER2 <5100HX<4900W ZL  ,2129.03,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421511,FRMADR SER2 <1450HX<5100W ZL  ,1090.52,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421512,FRMADR SER2 <2100HX<5100W ZL  ,1239.3,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421513,FRMADR SER2 <2400HX<5100W ZL  ,1359.53,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421514,FRMADR SER2 <3000HX<5100W ZL  ,1612.33,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680421515,FRMADR SER2 <3300HX<5100W ZL  ,1638.76,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421516,FRMADR SER2 <3600HX<5100W ZL  ,1736.82,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421517,FRMADR SER2 <4200HX<5100W ZL  ,1915.01,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680421518,FRMADR SER2 <5100HX<5100W ZL  ,2201.5,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
";

                    LysaghtRadVariationImporter.Import(radPart, data, drivePartsMap);
                    radPart.Save(CMFObjectSaveArgs.SaveAllChildren);

                    #endregion // Variation Data

                    radCatalog.AddSupplierPart(radMasterPart, radPart);
                }

                {
                    var radPart = new RadSupplierPart(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Firmadoor Series 2 \"Industrial\" Windlocked",
                        WidthConstraint =
                            new NumericRange(ComparisonOperator.GTE, 1125.0, ComparisonOperator.LTE, 5500),
                        HeightConstraint =
                            new NumericRange(ComparisonOperator.GTE, 500.0, ComparisonOperator.LTE, 5100),

                        IsWindlocked = true,

                        DoorSideOverlap = 50.0,
                        TrackProfileBreadth = 25.0,
                        TrackProfileDepth = 127.0,

                        JambPartNonDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z20015),
                        JambPartDriveSide = environment.GetEntityAs<ZSectionSteel>(ZSectionSteel.EntityType.ENTITYID_Z25015),

                        DrivePartsSupportedList = new[]
                        {
                            noDrivePart,
                            directChainDrivePart,
                            planetaryChainDrivePart,
                            commercialMotorDrivePart
                        },
                    };

                    #region Variation Data

                    string data
= @"680424281,RLADR SER2I WL<1450HX<2800W CB,1253.35,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424282,RLADR SER2I WL<2100HX<2800W CB,1368.15,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424283,RLADR SER2I WL<2400HX<2800W CB,1427.73,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424284,RLADR SER2I WL<3000HX<2800W CB,1656.45,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424285,RLADR SER2I WL<3300HX<2800W CB,1763.36,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424286,RLADR SER2I WL<3600HX<2800W CB,1895.69,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424287,RLADR SER2I WL<4200HX<2800W CB,2060.44,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424288,RLADR SER2I WL<5100HX<2800W CB,2392.99,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424311,RLADR SER2I WL<1450HX<3150W CB,1323.01,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424312,RLADR SER2I WL<2100HX<3150W CB,1419.41,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424313,RLADR SER2I WL<2400HX<3150W CB,1482.94,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424314,RLADR SER2I WL<3000HX<3150W CB,1697.64,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424315,RLADR SER2I WL<3300HX<3150W CB,1814.19,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424316,RLADR SER2I WL<3600HX<3150W CB,1950.46,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424317,RLADR SER2I WL<4200HX<3150W CB,2131.85,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424318,RLADR SER2I WL<5100HX<3150W CB,2462.66,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424341,RLADR SER2I WL<1450HX<3400W CB,1372.96,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424342,RLADR SER2I WL<2100HX<3400W CB,1473.3,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424343,RLADR SER2I WL<2400HX<3400W CB,1541.66,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424344,RLADR SER2I WL<3000HX<3400W CB,1742.77,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424345,RLADR SER2I WL<3300HX<3400W CB,1868.08,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424346,RLADR SER2I WL<3600HX<3400W CB,2033.71,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424347,RLADR SER2I WL<4200HX<3400W CB,2196.26,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424348,RLADR SER2I WL<5100HX<3400W CB,2539.78,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424351,RLADR SER2I WL<1450HX<3550W CB,1409.77,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424352,RLADR SER2I WL<2100HX<3550W CB,1528.08,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424353,RLADR SER2I WL<2400HX<3550W CB,1582.84,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424354,RLADR SER2I WL<3000HX<3550W CB,1788.77,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424355,RLADR SER2I WL<3300HX<3550W CB,1923.73,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424356,RLADR SER2I WL<3600HX<3550W CB,2079.28,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424357,RLADR SER2I WL<4200HX<3550W CB,2242.27,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424358,RLADR SER2I WL<5100HX<3550W CB,2594.99,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424371,RLADR SER2I WL<1450HX<3760W CB,1432.56,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424372,RLADR SER2I WL<2100HX<3760W CB,1551.29,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424373,RLADR SER2I WL<2400HX<3760W CB,1628.84,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424374,RLADR SER2I WL<3000HX<3760W CB,1825.14,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424375,RLADR SER2I WL<3300HX<3760W CB,1973.68,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424376,RLADR SER2I WL<3600HX<3760W CB,2119.59,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424377,RLADR SER2I WL<4200HX<3760W CB,2284.33,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424378,RLADR SER2I WL<5100HX<3760W CB,2645.81,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424401,RLADR SER2I WL<1450HX<4050W CB,1459.28,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424402,RLADR SER2I WL<2100HX<4050W CB,1610.44,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424403,RLADR SER2I WL<2400HX<4050W CB,1688,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424404,RLADR SER2I WL<3000HX<4050W CB,1922.41,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424405,RLADR SER2I WL<3300HX<4050W CB,2110.39,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424406,RLADR SER2I WL<3600HX<4050W CB,2214.66,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424407,RLADR SER2I WL<4200HX<4050W CB,2439,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424408,RLADR SER2I WL<5100HX<4050W CB,2790.84,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424431,RLADR SER2I WL<1450HX<4370W CB,1482.94,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424432,RLADR SER2I WL<2100HX<4370W CB,1641.99,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424433,RLADR SER2I WL<2400HX<4370W CB,1742.77,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424434,RLADR SER2I WL<3000HX<4370W CB,2017.05,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424435,RLADR SER2I WL<3300HX<4370W CB,2189.26,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424436,RLADR SER2I WL<3600HX<4370W CB,2307.12,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424437,RLADR SER2I WL<4200HX<4370W CB,2594.11,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424438,RLADR SER2I WL<5100HX<4370W CB,2928.87,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424461,RLADR SER2I WL<1450HX<4600W CB,1537.71,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424462,RLADR SER2I WL<2100HX<4600W CB,1706.41,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424463,RLADR SER2I WL<2400HX<4600W CB,1821.63,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424464,RLADR SER2I WL<3000HX<4600W CB,2076.65,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424465,RLADR SER2I WL<3300HX<4600W CB,2251.91,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424466,RLADR SER2I WL<3600HX<4600W CB,2371.96,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424467,RLADR SER2I WL<4200HX<4600W CB,2667.73,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424468,RLADR SER2I WL<5100HX<4600W CB,3015.62,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424491,RLADR SER2I WL<1450HX<4900W CB,1596.86,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424492,RLADR SER2I WL<2100HX<4900W CB,1771.25,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424493,RLADR SER2I WL<2400HX<4900W CB,1907.52,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424494,RLADR SER2I WL<3000HX<4900W CB,2168.66,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424495,RLADR SER2I WL<3300HX<4900W CB,2316.32,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424496,RLADR SER2I WL<3600HX<4900W CB,2435.5,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424497,RLADR SER2I WL<4200HX<4900W CB,2740.45,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424498,RLADR SER2I WL<5100HX<4900W CB,3102.37,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424511,RLADR SER2I WL<1450HX<5100W CB,1641.99,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424512,RLADR SER2I WL<2100HX<5100W CB,1830.4,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424513,RLADR SER2I WL<2400HX<5100W CB,1981.13,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424514,RLADR SER2I WL<3000HX<5100W CB,2200.21,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424515,RLADR SER2I WL<3300HX<5100W CB,2371.96,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424516,RLADR SER2I WL<3600HX<5100W CB,2499.03,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424517,RLADR SER2I WL<4200HX<5100W CB,2809.24,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424518,RLADR SER2I WL<5100HX<5100W CB,3189.56,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424531,RLADR SER2I WL<1450HX<5300W CB,1697.64,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424532,RLADR SER2I WL<2100HX<5300W CB,1889.55,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424533,RLADR SER2I WL<2400HX<5300W CB,2036.33,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424534,RLADR SER2I WL<3000HX<5300W CB,2264.18,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424535,RLADR SER2I WL<3300HX<5300W CB,2425.86,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424536,RLADR SER2I WL<3600HX<5300W CB,2565.19,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424537,RLADR SER2I WL<4200HX<5300W CB,2883.3,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424538,RLADR SER2I WL<5100HX<5300W CB,3272.82,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424551,RLADR SER2I WL<1450HX<5500W CB,1742.77,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424552,RLADR SER2I WL<2100HX<5500W CB,1948.7,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424553,RLADR SER2I WL<2400HX<5500W CB,2109.07,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424554,RLADR SER2I WL<3000HX<5500W CB,2338.22,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680424555,RLADR SER2I WL<3300HX<5500W CB,2491.14,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424556,RLADR SER2I WL<3600HX<5500W CB,2633.55,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424557,RLADR SER2I WL<4200HX<5500W CB,2959.53,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680424558,RLADR SER2I WL<5100HX<5500W CB,3359.14,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425281,RLADR SER2I WL<1450HX<2800W ZL,1180.17,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425282,RLADR SER2I WL<2100HX<2800W ZL,1287.09,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425283,RLADR SER2I WL<2400HX<2800W ZL,1341.41,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425284,RLADR SER2I WL<3000HX<2800W ZL,1565.32,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425285,RLADR SER2I WL<3300HX<2800W ZL,1671.79,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425286,RLADR SER2I WL<3600HX<2800W ZL,1785.71,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425287,RLADR SER2I WL<4200HX<2800W ZL,1936,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425288,RLADR SER2I WL<5100HX<2800W ZL,2260.67,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425311,RLADR SER2I WL<1450HX<3150W ZL,1244.58,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425312,RLADR SER2I WL<2100HX<3150W ZL,1332.66,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425313,RLADR SER2I WL<2400HX<3150W ZL,1391.81,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425314,RLADR SER2I WL<3000HX<3150W ZL,1596.86,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425315,RLADR SER2I WL<3300HX<3150W ZL,1712.53,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425316,RLADR SER2I WL<3600HX<3150W ZL,1827.77,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425317,RLADR SER2I WL<4200HX<3150W ZL,2004.35,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425318,RLADR SER2I WL<5100HX<3150W ZL,2320.27,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425341,RLADR SER2I WL<1450HX<3400W ZL,1290.6,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425342,RLADR SER2I WL<2100HX<3400W ZL,1382.61,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425343,RLADR SER2I WL<2400HX<3400W ZL,1443.07,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425344,RLADR SER2I WL<3000HX<3400W ZL,1638.05,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425345,RLADR SER2I WL<3300HX<3400W ZL,1763.36,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425346,RLADR SER2I WL<3600HX<3400W ZL,1904.89,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425347,RLADR SER2I WL<4200HX<3400W ZL,2060.44,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425348,RLADR SER2I WL<5100HX<3400W ZL,2389.93,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425351,RLADR SER2I WL<1450HX<3550W ZL,1323.01,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425352,RLADR SER2I WL<2100HX<3550W ZL,1432.56,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425353,RLADR SER2I WL<2400HX<3550W ZL,1477.68,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425354,RLADR SER2I WL<3000HX<3550W ZL,1679.24,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425355,RLADR SER2I WL<3300HX<3550W ZL,1810.25,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425356,RLADR SER2I WL<3600HX<3550W ZL,1941.69,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425357,RLADR SER2I WL<4200HX<3550W ZL,2101.62,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425358,RLADR SER2I WL<5100HX<3550W ZL,2430.23,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425371,RLADR SER2I WL<1450HX<3760W ZL,1345.36,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425372,RLADR SER2I WL<2100HX<3760W ZL,1450.08,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425373,RLADR SER2I WL<2400HX<3760W ZL,1518.88,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425374,RLADR SER2I WL<3000HX<3760W ZL,1710.79,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425375,RLADR SER2I WL<3300HX<3760W ZL,1854.49,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425376,RLADR SER2I WL<3600HX<3760W ZL,1973.68,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425377,RLADR SER2I WL<4200HX<3760W ZL,2131.85,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425378,RLADR SER2I WL<5100HX<3760W ZL,2471.43,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425401,RLADR SER2I WL<1450HX<4050W ZL,1372.96,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425402,RLADR SER2I WL<2100HX<4050W ZL,1506.17,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425403,RLADR SER2I WL<2400HX<4050W ZL,1574.95,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425404,RLADR SER2I WL<3000HX<4050W ZL,1797.97,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425405,RLADR SER2I WL<3300HX<4050W ZL,1986.82,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425406,RLADR SER2I WL<3600HX<4050W ZL,2066.13,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425407,RLADR SER2I WL<4200HX<4050W ZL,2278.2,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425408,RLADR SER2I WL<5100HX<4050W ZL,2609.01,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425431,RLADR SER2I WL<1450HX<4370W ZL,1386.11,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425432,RLADR SER2I WL<2100HX<4370W ZL,1533.33,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425433,RLADR SER2I WL<2400HX<4370W ZL,1624.9,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425434,RLADR SER2I WL<3000HX<4370W ZL,1884.74,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425435,RLADR SER2I WL<3300HX<4370W ZL,2059.99,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425436,RLADR SER2I WL<3600HX<4370W ZL,2147.19,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425437,RLADR SER2I WL<4200HX<4370W ZL,2425.42,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425438,RLADR SER2I WL<5100HX<4370W ZL,2736.95,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425461,RLADR SER2I WL<1450HX<4600W ZL,1436.5,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425462,RLADR SER2I WL<2100HX<4600W ZL,1587.66,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425463,RLADR SER2I WL<2400HX<4600W ZL,1692.38,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425464,RLADR SER2I WL<3000HX<4600W ZL,1941.26,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425465,RLADR SER2I WL<3300HX<4600W ZL,2119.59,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425466,RLADR SER2I WL<3600HX<4600W ZL,2206.34,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425467,RLADR SER2I WL<4200HX<4600W ZL,2489.39,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425468,RLADR SER2I WL<5100HX<4600W ZL,2804.86,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425491,RLADR SER2I WL<1450HX<4900W ZL,1492.14,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425492,RLADR SER2I WL<2100HX<4900W ZL,1648.13,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425493,RLADR SER2I WL<2400HX<4900W ZL,1771.25,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425494,RLADR SER2I WL<3000HX<4900W ZL,2026.7,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425495,RLADR SER2I WL<3300HX<4900W ZL,2174.8,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425496,RLADR SER2I WL<3600HX<4900W ZL,2266.37,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425497,RLADR SER2I WL<4200HX<4900W ZL,2553.36,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425498,RLADR SER2I WL<5100HX<4900W ZL,2883.73,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425511,RLADR SER2I WL<1450HX<5100W ZL,1537.71,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425512,RLADR SER2I WL<2100HX<5100W ZL,1702.46,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425513,RLADR SER2I WL<2400HX<5100W ZL,1840.04,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425514,RLADR SER2I WL<3000HX<5100W ZL,2104.25,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425515,RLADR SER2I WL<3300HX<5100W ZL,2224.75,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425516,RLADR SER2I WL<3600HX<5100W ZL,2321.13,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425517,RLADR SER2I WL<4200HX<5100W ZL,2613.39,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425518,RLADR SER2I WL<5100HX<5100W ZL,2956.02,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425531,RLADR SER2I WL<1450HX<5300W ZL,1587.66,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425532,RLADR SER2I WL<2100HX<5300W ZL,1587.66,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425533,RLADR SER2I WL<2400HX<5300W ZL,1884.74,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425534,RLADR SER2I WL<3000HX<5300W ZL,2109.07,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425535,RLADR SER2I WL<3300HX<5300W ZL,2270.75,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425536,RLADR SER2I WL<3600HX<5300W ZL,2381.6,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425537,RLADR SER2I WL<4200HX<5300W ZL,2680.42,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425538,RLADR SER2I WL<5100HX<5300W ZL,3031.39,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425551,RLADR SER2I WL<1450HX<5500W ZL,1624.9,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425552,RLADR SER2I WL<2100HX<5500W ZL,1808.05,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425553,RLADR SER2I WL<2400HX<5500W ZL,1953.52,LS-DRV-NONE,LS-DRV-NONE|LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425554,RLADR SER2I WL<3000HX<5500W ZL,2177.86,LS-DRV-DIRECT,LS-DRV-DIRECT|LS-DRV-REMOTE-C
680425555,RLADR SER2I WL<3300HX<5500W ZL,2330.34,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425556,RLADR SER2I WL<3600HX<5500W ZL,2443.82,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425557,RLADR SER2I WL<4200HX<5500W ZL,2750.09,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
680425558,RLADR SER2I WL<5100HX<5500W ZL,3108.95,LS-DRV-PLANETARY,LS-DRV-PLANETARY|LS-DRV-REMOTE-C
";

                    LysaghtRadVariationImporter.Import(radPart, data, drivePartsMap);
                    radPart.Save(CMFObjectSaveArgs.SaveAllChildren);

                    #endregion // Variation Data

                    radCatalog.AddSupplierPart(radMasterPart, radPart);
                }
                #endregion // Series 2 Doors

                radCatalog.Save(new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced });

                #endregion // Lysaght Roll-a-Doors

                return OperationResult.Success | OperationResult.DataChanged;
            }


        #endregion // Schema-Specific Helper Methods
    }
}