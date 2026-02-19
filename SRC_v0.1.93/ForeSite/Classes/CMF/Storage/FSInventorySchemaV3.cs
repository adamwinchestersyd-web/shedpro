using System;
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



namespace ForeSite.CMF.Storage
{
    /// <summary>
    /// Changeover to Stramit
    /// </summary>
    public sealed class FSInventorySchemaV3 : StorageSchemaInfo
    {
        public static readonly StorageSchemaIdentifier Identifier = new StorageSchemaIdentifier("FSInventory", 3, 3);

        #region Constructor

        public FSInventorySchemaV3(bool isActiveVersion)
            : base(Identifier, FSInventorySchemaV2.Identifier, isActiveVersion)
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

            // STEP 2: Change names and properties of master parts
                // 2a) Sheet Metal
                    // Name Change: MonoClad (0.35) to MonoWall
                        SheetMetal trimWall = environment.GetEntityAs<SheetMetal>(SheetMetal.EntityType.ENTITYID_TrimWall);
                        trimWall.Title = "MonoWall";
                        trimWall.Save();


                // 2c) Flashings: Gutters
                    Guttering mPatternGuttering = environment.GetEntityAs<Guttering>(Guttering.MPatternId);
                    mPatternGuttering.PartNumber = "GUTTER-MPATTERN";       // NOTE: This must be changed when STRAMIT Part Catalogue is introduced
                    //mPatternGuttering.PartTitle = "M Pattern Gutter";
                    //mPatternGuttering.Description = "Square profile gutter with concealed fixings";
                    //mPatternGuttering.ProfileBreadth = 123.0;         
                    //mPatternGuttering.ProfileDepthRear = 85.0;        
                    //mPatternGuttering.ProfileDepthFront = 140.0;      
                    mPatternGuttering.Save();

            // RETURN: SUCCESS
            return OperationResult.Success | OperationResult.DataChanged;
        }


        #endregion
    }
}