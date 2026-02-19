//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using Resolv.CMF;
//using Resolv.CMF.Schema;
//using Resolv.CMF.Schema.RSCMFV1;
//using Resolv.CMF.Storage;

//namespace ForeSite.CMF.Entities.Quotations
//{
//    //class QuotationOptionsSchema

//    public class QuotationOptionsSchema : IStorageInitializer
//    {
//        public static readonly string CMF_SchemaName = "Conditions.QuotationOptions";
//        public static readonly Guid CMF_SchemaId = new Guid("C0476028-3E4C-4318-B543-03DBE6529042");

//        internal const string C_PROPNAME_ItemsCategoryMap = "QuotationOptions.CategoriesIncluded";


//        public static readonly string PROPNAME_ItemsCategoryMap = C_PROPNAME_ItemsCategoryMap;
//        public static readonly Guid PROPID_ItemsCategoryMap = new Guid("9C19005A-FAA3-4B89-B6F8-49F3C8D85B4E");



//        #region Implementation of IStorageInitializer

//        public OperationResult InitializeStorage(StorageSchemaIdentifier version, CMFEnvironment environment,
//                                                 StorageSchemaInitializeArgs args = StorageSchemaInitializeArgs.ALL)
//        {
//            // Initialise working variables
//            var recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllReferenced };


//            // STEP 1: Properties
//            new Property(environment)
//            {
//                Id = PROPID_Condition,
//                Domain = environment.Root,
//                Name = PROPNAME_Condition,
//                InitialState = ObjectInitState.New,

//                Type = PropertyTypes.OrderedCollection,
//                ValueType = ValueTypes.EntityLink,
//                StorageType = PropertyStorageType.CMFStorage,

//                Settings = new CollectionPropertySettings(environment)
//                {
//                    InitialState = ObjectInitState.New,

//                    Title = "Condition(s)",
//                    Description = "One or more alternative entity values to be matched",
//                    IsUserVisible = true,
//                    IsUserEditable = true,
//                    IsReadOnly = false,
//                    IsGroupSettable = true,
//                }

//            }.Save(recursiveSaveArgs);



//            // STEP 2: Schemata
//            new Resolv.CMF.Schema.Schema(environment)
//            {
//                Id = CMF_SchemaId,
//                Domain = environment.Root,
//                Name = CMF_SchemaName,
//                InitialState = ObjectInitState.New,

//                Title = "Entity Condition",
//                Description = "Selection of alternative entity values to be used as criteria for a conditional expression",

//                PropertiesList = new[]
//                                             {
//                                                 environment.Properties[PROPID_Condition],
//                                             }
//            }.Save(recursiveSaveArgs);

//            return OperationResult.Success | OperationResult.DataChanged;
//        }

//        #endregion
//    }

//}
