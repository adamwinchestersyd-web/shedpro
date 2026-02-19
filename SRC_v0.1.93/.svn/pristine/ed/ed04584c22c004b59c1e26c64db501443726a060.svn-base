using System;
using ForeSite.CMF.Entities.Inventory.Parts.LinearMetal;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.DataTypes;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public sealed class RadSupplierPartVariation : SupplierPartVariation, IRadPartVariation
    {
        #region Constants

        #endregion

        /// <summary>
        /// Returns either: the upper height range of the specified variation (i.e. the door 
        /// curtain height as supplied), or the specified door curtain height (previously 
        /// calculated as the minimum curtain height required for the opening).
        /// </summary>
        /// <param name="doorHeight"></param>
        /// <param name="variation"></param>
        /// <returns></returns>
        public static double GetVariationHeight(double doorHeight, IRadPartVariation variation)
        {
            RadSupplierPartVariation radVariation = variation as RadSupplierPartVariation;
            if (radVariation == null)
            {
                return doorHeight;
            }

            double result = double.MinValue;
            foreach (RadHeightCondition heightCondition in radVariation.Conditions.GetValuesAs<RadHeightCondition>())
            {
                foreach (NumericRange condition in heightCondition.ConditionList)
                {
                    double maxHeight = condition.ToNumericBounds(1.0).UpperValue;
                    if (maxHeight.IsEqualToModelDimension(double.MaxValue))
                        continue;

                    result = Math.Max(maxHeight, result);
                }
            }

            if (result.IsEqualToModelDimension(double.MinValue))
                return doorHeight;

            return result;
        }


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
        public RadSupplierPartVariation(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors


        #region Properties



        #region IRadPartVariation

        public RadSupplierPart ParentRadSupplierPart
        {
            get { return Converters.CastTo<RadSupplierPart>(this.ParentSupplierPart, ensureNonNull:false); }
            set { this.ParentSupplierPart = value; }

        }


        public RadDriveSupplierPart DrivePartSupplied
        {
            get { return (RadDriveSupplierPart)GetSimplePropertyValue(RadSupplierPart.EntityType.PROPNAME_DrivePartSupplied, (RadDriveSupplierPart)null, loadUnloaded: true, resolveInheritedValues: true); }
            set { SetSimplePropertyValue(RadSupplierPart.EntityType.PROPNAME_DrivePartSupplied, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public OrderedCollectionPropertyValue DrivePartsSupported
        {
            get { return Converters.CastTo<OrderedCollectionPropertyValue>(GetPropertyValue(RadSupplierPart.EntityType.PROPNAME_DrivePartsSupported, loadUnloaded: true, resolveInheritedValues: true)); }
            set { SetPropertyValue(RadSupplierPart.EntityType.PROPNAME_DrivePartsSupported, value, PropertySetArgs.SystemSpecifiedValue); }
        }

        public RadDriveSupplierPart[] DrivePartsSupportedList
        {
            get
            {
                if (this.DrivePartsSupported != null && this.DrivePartsSupported.Count > 0)
                {
                    return this.DrivePartsSupported.ToArray<RadDriveSupplierPart>();    
                }
                
                if (this.ParentRadSupplierPart != null)
                {
                    return this.ParentRadSupplierPart.DrivePartsSupportedList;
                    
                }

                return new RadDriveSupplierPart[0];
            }
            set { this.DrivePartsSupported.SetValues(value, PropertySetArgs.SystemSpecifiedValue); }
        }

        #endregion // IRadPartVariation

        #endregion







        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("90E9DB26-D2E8-45BC-ADE3-729D218F8DD2");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.RadSupplierPartVariation";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new RadSupplierPartVariation(environment, args);
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

            protected override OperationResult DoInitializeStorageProperties(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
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

                    BaseId = OpeningSupplierPartVariation.EntityType.CMF_CLASSID,

                    Title = "Supplier Roll-a-Door Variation",
                    Description = "Supplier-specific Roll-a-Door part variation",

                    EntityTypeClass = typeof(EntityType),

                    SchemataList = new[]
                    {
                        environment.Schemata[RadSupplierPart.EntityType.CMF_SCHEMAID_RadSupplierPartSpecifications]
                    }

                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                var propertySettings = environment.Properties[SupplierPartVariation.EntityType.PROPID_Conditions].Settings;

                PropertySettings.SetClassPropertySettings(
                    environment,
                    CMF_CLASSID,
                    SupplierPartVariation.EntityType.PROPID_Conditions,
                    propertySettings.Duplicate() as PropertySettings
                );


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStorageValueSettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                // STEP 1: Get references to dependencies
                // STEP 2: Create new objects
                ValueSettings.SetClassValueSettings(
                    environment,
                    CMF_CLASSID,
                    SupplierPartVariation.EntityType.PROPID_Conditions,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = false,
                        AllowedClassNamesList = new[]
                        {
                            MetalFinishTypeCondition.EntityType.CMF_CLASSNAME,
                            MetalFinishCondition.EntityType.CMF_CLASSNAME,
                            
                            RadWidthCondition.EntityType.CMF_CLASSNAME,
                            RadHeightCondition.EntityType.CMF_CLASSNAME,
                        }
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation
        }

        #endregion // Entity Type Implementation

    }
}
