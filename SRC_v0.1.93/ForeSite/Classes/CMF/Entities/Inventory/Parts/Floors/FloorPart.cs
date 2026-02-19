using System;
using System.Collections.Generic;
using ForeSite.CMF.Entities.Inventory.SupplierParts;
using ForeSite.Designer.BuildingModel;
using ForeSite.Designer.Drawing;
using ForeSite.Designer.MaterialList;
using ForeSite.Designer.ViewModel;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Entities.Inventory.Parts.Floors
{

    #region Supporting Types

    public enum FloorFootingType : int
    {
        UNSPECIFIED = 0,
        NoSlab = 1,
        Slab = 2
    }

    #endregion // Supporting Types


    public abstract class FloorPart : Part
    {
        #region Constructors

        /// <summary>
        /// Constructor available to subclasses for instantiation using default entity class
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId">Default domain ID for entity and class reference</param>
        /// <param name="defaultClassName">Default class name to use. If a class is specified in the EntityInitArgs it will be used instead</param>
        /// <param name="args"></param>
        protected FloorPart(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors



        /// <summary>
        /// <para>When aligning neighbouring floor sections (so that one section is placed under the 
        /// columns/mullions etc at the intersection of the floor sections), an order of 
        /// priority is established on the following rules: </para>
        /// <para>1 - Highest floor section takes precedence, </para>
        /// <para>2 - If floor sections are the same height then the floor section priority is used, </para>
        /// <para>3 - if priorities are identical then rear, or left section is expanded to cover the bordering supports.</para>
        /// </summary>
        public abstract int FloorTypePriority { get; }


        protected override PartUsage DoNewPartUsage(CMFEnvironment environment)
        {
            return new GenericPartUsage(environment);
        }



        #region Entity Type Declaration

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public const string CMF_ClassName = "ForeSite.Inventory.FloorPart";

            public static readonly Guid CMF_ClassId = new Guid("3F827774-B3DC-405D-BA88-3217FCDDBB0E");

            #endregion


            #region EntityType Implementation

            public EntityType(CMFSystem system)
                : base(system)
            {
            }


            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                string className = (args != null && args.Class != null) ? args.Class.Name : CMF_ClassName;
                throw new InvalidOperationException(String.Format("Cannot create a new entity of the type \"{0}\", because the class is abstract!", className));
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
                    IsAbstract = true,

                    Title = "Floor Type (Master Definition)",
                    Description = "",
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

            protected override OperationResult DoInitializeEntities(StorageSchemaIdentifier schemaVersion, StorageSchemaStatusInfo schemaStatus, CMFEnvironment environment)
            {
                CMFObjectSaveArgs recursiveSaveArgs = new CMFObjectSaveArgs() { Depth = ObjectTreeDepth.AllChildren };



                return OperationResult.Success | OperationResult.DataChanged;
            }


            #endregion // Base Data


            #endregion EntityType Implementation




        }

        #endregion // Entity Type Declaration
    }
}
