using System;
using System.Globalization;
using System.Text;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using ForeSite.CMF.Entities.Inventory.Parts.Openings;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public enum FloorLabelType : int
    {
        UNSPECIFIED = 0,
        ShortLabel = 1,
        ShortLabelWithFootnote = 2,
        DescriptiveLabel = 3
    }


    public abstract class FloorSupplierPart : SupplierPart
    {
        #region Constants

        #endregion


        #region Constructors

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected FloorSupplierPart(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors


        #region Rendering Methods

        public virtual string GetLabel(FloorSection floorSection, FloorLabelType labelType = FloorLabelType.ShortLabel, Footnote footnote = null)
        {
            double stepDown = floorSection.TopYOffset;

            string stepDownLabel = "";
            string stepDownLabelSeparator = "";
            
            switch (labelType)
            {
                case FloorLabelType.ShortLabel:
                    stepDownLabel = (stepDown > 0)
                        ? String.Format("{0}mm step & fall", stepDown)
                        : "";
                    stepDownLabelSeparator = "\r\n";
                    break;

                case FloorLabelType.ShortLabelWithFootnote:
                    stepDownLabel = (stepDown > 0)
                        ? String.Format("{0}mm step & fall", stepDown)
                        : "";

                    if ((stepDown > 0) && (footnote != null))
                    {
                        if (!String.IsNullOrWhiteSpace(stepDownLabel))
                        {
                            stepDownLabel = String.Concat(stepDownLabel, "\r\n");
                        }

                        stepDownLabel = String.Concat(stepDownLabel, " (see note #", footnote.Number.ToString(CultureInfo.InvariantCulture), ")");    
                    }

                    stepDownLabelSeparator = "\r\n";
                    break;

                case FloorLabelType.DescriptiveLabel:
                    stepDownLabel = (stepDown > 0)
                        ? String.Format("{0}mm step down and fall to column location(s)", stepDown)
                        : "";

                    stepDownLabelSeparator = "\r\n\r\n";
                    break;

                default:
                    throw new ArgumentOutOfRangeException("labelType");
            }

            return String.Concat(this.DoGetFloorTypeLabel(floorSection), stepDownLabelSeparator, stepDownLabel);

        }

        protected abstract string DoGetFloorTypeLabel(FloorSection floorSection);

        public abstract ModelPlane[] GetModelPlanesForOrtho(FloorSection floorSection, DrawingLayer layer, DrawingController drawingController);

        public abstract ModelPlane[] GetModelPlanesForPlan(FloorSection floorSection, DrawingLayer layer, DrawingController drawingController);

        //public abstract bool IsRenderable { get; }

        #endregion Rendering Methods



        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("0DEBF7A9-2990-40D4-956D-4522F52DDA78");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.FloorSupplierPart";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return null;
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

                    BaseId = SupplierPart.EntityType.CMF_CLASSID,

                    Title = "Supplier Floor Part",
                    Description = "Supplier-specific version of a floor part (such as concrete slab, or footings)",

                    IsAbstract = true,

                    EntityTypeClass = typeof(EntityType),

                }.Save(new CMFObjectSaveArgs { Depth = ObjectTreeDepth.AllReferenced });


                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            protected override OperationResult DoInitializeStoragePropertySettings(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                var propertySettings = environment.Properties[SupplierPart.EntityType.PROPID_Variations].Settings;

                PropertySettings.SetClassPropertySettings(
                    environment,
                    CMF_CLASSID,
                    SupplierPart.EntityType.PROPID_Variations,
                    propertySettings.Duplicate() as PropertySettings
                );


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
