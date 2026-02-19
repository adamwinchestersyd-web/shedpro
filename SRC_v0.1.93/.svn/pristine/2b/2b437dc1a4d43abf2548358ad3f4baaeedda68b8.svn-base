using System;
using System.Collections.Generic;
using ForeSite.CMF.Entities.Inventory.Parts.Hardware;
using ForeSite.Designer.BuildingModel.Conditions;
using ForeSite.Designer.MaterialList;
using Resolv.CMF;
using Resolv.CMF.Entities;
using Resolv.CMF.Schema;
using Resolv.CMF.Schema.RSCMFV1;
using Resolv.CMF.Storage;
using Resolv.Extensions.System;
using System.Linq;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public sealed class RadDriveSupplierPart : SupplierPart
    {
        #region Constants

        #endregion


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
        public RadDriveSupplierPart(CMFEnvironment environment, EntityInitArgs args = null)
            : base(environment, environment.Root.Id, EntityType.CMF_CLASSNAME, args)
        {

        }

        #endregion // Constructors


        #region Properties

        #endregion


        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("412DDA89-9418-4D80-834C-429DEEC0281D");
            public static readonly string CMF_CLASSNAME = "ForeSite.Inventory.RadDriveSupplierPart";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                return new RadDriveSupplierPart(environment, args);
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

                    Title = "Rad Drive Supplier Part",
                    Description = "Supplier-specific version of a Rad Drive Tyep (e.g. Direct Chain Drive, Planetary Geared Chain Drive, Remote Control etc)",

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
                    new CollectionPropertySettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        Title = "Variations",
                        Description = "Variations are not supported for this part type",
                        IsUserVisible = false,
                        IsUserEditable = false,
                        IsReadOnly = false,
                        IsGroupSettable = false,
                        DisplaySuggestion = PropertyDisplaySuggestion.ComboBox,
                        MaximumItems = 0,
                        //DefaultValue = null,
                    }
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
                    SupplierPart.EntityType.PROPID_Variations,
                    new EntityValueSettings(environment)
                    {
                        InitialState = ObjectInitState.New,
                        IsOptional = true,
                    }
                );

                // RETURN: SUCCESS
                return OperationResult.Success | OperationResult.DataChanged;
            }

            #endregion // Storage Initialisation
        }

        #endregion // Entity Type Implementation


        #region Static Helper Methods


        public static RadDriveSupplierPart GetDriveSupplierPartEffective(Entity driveTypePreference, RadSupplierPart radDefinition, IRadPartVariation radVariation)
        {
            if (radDefinition == null)
            {
                throw new ArgumentNullException("radDefinition");
            }
            var environment = radDefinition.Environment;
            if (environment == null)
            {
                throw new ArgumentException("Internal error: radDefinition is not correctly initialised");
            }

            // STEP 1: Try to establish preferred drive supplier part
                // 1a) Get preferred supplier part and/or master part
                    RadDriveSupplierPart driveSupplierPartPreference;
                    RadDrivePart drivePartPreference;
                    RadDriveSupplierPart.TryGetRadDrivePartsFromDriveType(
                        driveType: driveTypePreference, 
                        radDefinition: radDefinition, 
                        radVariation: radVariation, 
                        radDrivePart: out drivePartPreference, 
                        radDriveSupplierPart: out driveSupplierPartPreference
                    );

                // 1b) If preferred supplier part could be identified, then return it (if it is valid)
                    if (driveSupplierPartPreference != null)
                    {
                        if (RadDriveSupplierPart.GetRadDriveSupplierPartsSupported(radDefinition, radVariation).Contains(driveSupplierPartPreference))
                        {
                            return driveSupplierPartPreference;
                        }
                    }

                // 1c) If preferred master part was identified, then RETURN matching supplier part (if valid)
                    if (drivePartPreference != null)
                    {
                        if (RadDriveSupplierPart.GetRadDrivePartsSupported(radDefinition, radVariation).Contains(drivePartPreference))
                        {
                            return RadDriveSupplierPart.GetRadDriveSupplierPartFromDrivePart(drivePartPreference, radDefinition, radVariation);
                        }
                    }

            // STEP 2: If there is no drive type preference, then use the drive type 
            //         supplied (if one is supplied)
                if (radVariation != null && radVariation.DrivePartSupplied != null)
                {
                    return radVariation.DrivePartSupplied;
                }

                if (radDefinition.DrivePartSupplied != null)
                {
                    return radDefinition.DrivePartSupplied;
                }

            // RETURN: No drive
            RadDrivePart noDrivePart = environment.GetEntityAs<RadDrivePart>(RadDrivePart.NoDriveId);
            RadDriveSupplierPart noDriveSupplierPart = RadDriveSupplierPart.GetRadDriveSupplierPartFromDrivePart(noDrivePart, radDefinition, radVariation);
            return noDriveSupplierPart;
        }


        public static bool TryGetRadDrivePartsFromDriveType(Entity driveType, RadSupplierPart radDefinition, IRadPartVariation radVariation, out RadDrivePart radDrivePart, out RadDriveSupplierPart radDriveSupplierPart)
        {
            // STEP 1: RETURN NULL if input is NULL
                if (driveType == null)
                {
                    radDrivePart = null;
                    radDriveSupplierPart = null;
                    return true;
                }

            // STEP 2: Initialise Drive Master Part result if driveType contains a master part
                radDrivePart = driveType as RadDrivePart;

            // STEP 3: Determine drive supplier part (reagrdless of whether driveType contains 
            //         a reference to a supplier-specific part, or a master part)
                radDriveSupplierPart = GetRadDriveSupplierPartFromDriveType(driveType, radDefinition, radVariation);

            // STEP 4: Establish final value for drive master part
                if (radDriveSupplierPart != null)
                {
                    if (radDrivePart != null && radDriveSupplierPart.Part != radDrivePart)
                    {
                        throw new ArgumentException("Internal Error: RAD Drive Supplier Part definition does not match specified DriveType master part");
                    }

                    if (radDrivePart == null)
                    {
                        radDrivePart = radDriveSupplierPart.Part as RadDrivePart;    
                    }
                }

            //RETURN: TRUE if both supplier specific part and master part could be identified
            return (radDriveSupplierPart != null && radDrivePart != null);
        }


        /// <summary>
        /// Gets the RadDriveSupplierPart (supplier part) from a DriveType reference pointing to 
        /// either: a RadDrivePart or a RadDriveSupplierPart.
        /// </summary>
        /// <param name="driveType"></param>
        /// <param name="radDefinition"> </param>
        /// <param name="radVariation"> </param>
        /// <returns></returns>
        public static RadDriveSupplierPart GetRadDriveSupplierPartFromDriveType(Entity driveType, RadSupplierPart radDefinition, IRadPartVariation radVariation)
        {
            // STEP 1: ABORT if we don't need to continue
                if (driveType == null)
                    return null;

            // STEP 2: RETURN supplier part if directly referenced
                var driveSupplierPart = driveType as RadDriveSupplierPart;
                if (driveSupplierPart != null)
                {
                    return driveSupplierPart;
                }

            // STEP 3: Ensure that DriveType refers to a master part
                var drivePart = Converters.CastTo<RadDrivePart>(
                    driveType,
                    "GetRadDriveSupplierPartFromDriveType: Could not determine RadDrivePart from DriveType reference. DriveType did not reference a RadDriveSupplierPart or RadDrivePart. Instead it referenced a {1}"
                );

            // RETURN: Best matching supplier drive part for rad+variation
            return GetRadDriveSupplierPartFromDrivePart(drivePart, radDefinition, radVariation);
        }


        /// <summary>
        /// Gets the most appropriate Rad Drive Supplier part for the specified 
        /// door/variation based on available supplier parts that are compatible 
        /// with the door. E.g. can resolve a master "motor drive" part into a 
        /// specific "commercial motor drive" supplier part that is linked in 
        /// the list of compatible drive parts from the Rad Supplier Part.
        /// </summary>
        /// <param name="drivePart"></param>
        /// <param name="radDefinition"></param>
        /// <param name="radVariation"></param>
        /// <returns></returns>
        public static RadDriveSupplierPart GetRadDriveSupplierPartFromDrivePart(RadDrivePart drivePart, RadSupplierPart radDefinition, IRadPartVariation radVariation)
        {
            // STEP 1: ABORT if we don't need to continue
                if (drivePart == null)
                    return null;

            // STEP 2: Get applicable supplier parts
                // TEMP CODE - this shouldn't be needed after inheritance code
                RadDriveSupplierPart[] radDriveSupplierParts = GetRadDriveSupplierPartsSupported(radDefinition, radVariation);

            // STEP 3: Find matching supplier part for master part
                if (radDriveSupplierParts != null)
                {
                    foreach (var radDriveSupplierPart in radDriveSupplierParts)
                    {
                        if (Entity.EntityReferencesAreEqual(radDriveSupplierPart.Part, drivePart))
                        {
                            // RETURN: Matching supplier part
                            return radDriveSupplierPart;
                        }
                    }
                }

            // RETURN: NULL (Not found)
            return null;
        }


        public static RadDriveSupplierPart[] GetRadDriveSupplierPartsSupported(RadSupplierPart radDefinition, IRadPartVariation radVariation)
        {
            RadDriveSupplierPart[] result = null;
            if (radVariation != null && radVariation.DrivePartsSupported != null && radVariation.DrivePartsSupported.Count > 0)
            {
                result = radVariation.DrivePartsSupportedList;
            }
            else if (radDefinition != null)
            {
                result = radDefinition.DrivePartsSupportedList;
            }

            return result;
        }


        /// <summary>
        /// Returns a list of allowed drive type master parts
        /// </summary>
        /// <param name="radDefinition"></param>
        /// <param name="radVariation"></param>
        /// <returns></returns>
        public static RadDrivePart[] GetRadDrivePartsSupported(RadSupplierPart radDefinition, IRadPartVariation radVariation)
        {
            RadDriveSupplierPart[] supplierPartsSupported = GetRadDriveSupplierPartsSupported(radDefinition, radVariation);
            Dictionary<Guid,RadDrivePart> resultUnique = new Dictionary<Guid, RadDrivePart>(supplierPartsSupported.Length);

            for (int index = 0; index < supplierPartsSupported.Length; index++)
            {
                var supplierPart = supplierPartsSupported[index];
                var part = supplierPart != null ? supplierPart.Part as RadDrivePart : null;
                
                if (part != null)
                {
                    resultUnique[part.Id] = part;
                }
            }

            RadDrivePart[] result = new RadDrivePart[resultUnique.Count];
            resultUnique.Values.CopyTo(result, 0);

            return result;
        }


        #endregion // Static Helper Methods

    }
}
