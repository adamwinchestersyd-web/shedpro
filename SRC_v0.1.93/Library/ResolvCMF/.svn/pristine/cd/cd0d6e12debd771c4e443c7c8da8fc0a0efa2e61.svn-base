using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Resolv.CMF.Storage
{
    public sealed class StorageSchemaInfoCollection 
        : KeyedCollection<StorageSchemaIdentifier, StorageSchemaInfo>
    {
        private readonly CMFSystem _system;

        public StorageSchemaInfoCollection(CMFSystem system)
        {
            if (system == null)
            {
                throw new ArgumentNullException("system");
            }
            this._system = system;
        }


        public CMFSystem System
        {
            get { return _system; }
        }


        #region Helper Methods


        public StorageSchemaStatus GetSchemaStatus(StorageSchemaIdentifier existingVersion, StorageSchemaIdentifier requiredVersion)
        {
            if (existingVersion.IsEmpty)
                return StorageSchemaStatus.NonExistent;

            if (!StorageSchemaIdentifier.AreCorrespondingSchema(existingVersion, requiredVersion))
                return StorageSchemaStatus.UNKNOWN;


            StorageSchemaStatus result = StorageSchemaStatus.Exists;

            if (existingVersion.Version == requiredVersion.Version)
            {
                // Version in storage device exactly matches this one
                result |= StorageSchemaStatus.ExistingVersionCompatible |
                          StorageSchemaStatus.ExistingVersionCurrent;
            }
            else if (requiredVersion.Version > existingVersion.Version)
            {
                // Version in storage device is earlier than required one
                result |= StorageSchemaStatus.ExistingVersionPrevious;

                // Determine whether schema is usable as is
                if (requiredVersion.VersionCompatible <= existingVersion.Version)
                {
                    result |= StorageSchemaStatus.ExistingVersionCompatible;
                }

                if (this.IsSchemaUpgradable(existingVersion, requiredVersion))
                {
                    result |= StorageSchemaStatus.ExistingVersionUpgradable;
                }
            }
            else
            {
                // Version in storage device is later than this one
                result |= StorageSchemaStatus.ExistingVersionLater;

                // Set Compatibility Flag
                if (existingVersion.VersionCompatible > 0 && existingVersion.VersionCompatible <= requiredVersion.Version)
                    result |= StorageSchemaStatus.ExistingVersionCompatible;

                // If existing schema is not backward compatible then we cannot "downgrade" (as it is later than our 
                // required version and downgrades are not supported)
            }

            return result;
        }


        /// <summary>
        /// Follows a contiguous sequence of schema version numbers in this collection to identify whether 
        /// the specified version can be upgraded to the required version.
        /// </summary>
        /// <param name="version"></param>
        /// <param name="requiredVersion"></param>
        /// <returns></returns>
        public bool IsSchemaUpgradable(StorageSchemaIdentifier version, StorageSchemaIdentifier requiredVersion)
        {
            // Work back from required version
            return this.DoGetIsSchemaUpgradable(version, requiredVersion);
        }


        private bool DoGetIsSchemaUpgradable(StorageSchemaIdentifier version, StorageSchemaIdentifier requiredVersion, int recurseLevel = 0)
        {
            if (recurseLevel > 1024)
            {
                throw new Exception("Recursed too many times checking version compatibility in schema info");
            }

            // STEP 1: Check for required and test version being the same
                if (requiredVersion.Equals(version))
                    return true;

            // STEP 2: Get information about required Schema, and allow schema-specific 
            //         override of default behaviour
                StorageSchemaInfo requiredSchema = this[requiredVersion];       // Will throw an exception if the required version is not found
                bool? isUpgradable = requiredSchema.DoGetIsSchemaUpgradableFrom(version);
                if (isUpgradable != null)
                {
                    // RETURN: Result of custom override
                    return isUpgradable.Value;
                }

            // STEP 3: Check to see if required schema has a previous version
                StorageSchemaIdentifier requiredVersionPrevious = requiredSchema.PreviousVersionId;
                if (requiredVersionPrevious.IsEmpty)
                {
                    // RETURN: No upgrade path available (schema does not support upgrading)
                    return false;
                }

            // STEP 4: Check whether required version's previous version exactly matches the test version.
                if (requiredVersionPrevious.Equals(version))
                {
                    // RETURN: Upgrade path found
                    return true;
                }

            // STEP 5: Recurse into previous version
                return this.DoGetIsSchemaUpgradable(version, requiredVersionPrevious, recurseLevel + 1);
        }



        public List<StorageSchemaInfo> GetUpgradePath(CMFEnvironment environment, StorageSchemaInfo targetSchema, bool forceRefresh = false)
        {
            var targetSchemaStatus = targetSchema.GetStatus(environment, forceRefresh);
            return this.GetUpgradePath(targetSchemaStatus.ExistingVersion, targetSchema);
        }

        public List<StorageSchemaInfo> GetUpgradePath(StorageSchemaIdentifier currentSchemaVersion, StorageSchemaInfo targetSchema)
        {
            List<StorageSchemaInfo> result = new List<StorageSchemaInfo>();
            this.DoFillUpgradePathList(result, currentSchemaVersion, targetSchema);
            return result;
        }

        private void DoFillUpgradePathList(List<StorageSchemaInfo> result, StorageSchemaIdentifier currentSchemaVersion, StorageSchemaInfo targetSchema, int recurseLevel = 0)
        {
            // STEP 1: Infinite recursion check
                if (recurseLevel > 1024)
                {
                    throw new Exception("Recursed too many times filling upgrade path in schema info");
                }

            // STEP 2: Stop recursing when we get back to the current version
                if (!currentSchemaVersion.IsEmpty && !StorageSchemaIdentifier.AreCorrespondingSchema(currentSchemaVersion, targetSchema.Id))
                {
                    throw new InvalidOperationException(
                        String.Format(
                            "Misconfiguration in schema {0} upgrade path. Incorrect Schema {1} encountered in upgrade path from current version of {2}. A version has been skipped in configuration.", 
                            targetSchema.Id.Name, 
                            currentSchemaVersion.Name, 
                            currentSchemaVersion.ToString()
                        )
                    );
                }

                if (!currentSchemaVersion.IsEmpty && targetSchema.Id.Equals(currentSchemaVersion))
                {
                    // ABORT
                    return;
                }

                if (currentSchemaVersion.Version >= targetSchema.Id.Version)
                {
                    throw new InvalidOperationException(
                        String.Format(
                            "Misconfiguration in schema {0} upgrade path. Version {1} encountered in upgrade path from current version of {2}. A version has been skipped in configuration.", 
                            targetSchema.Id.Name, 
                            targetSchema.Id.Version, 
                            currentSchemaVersion.Version
                        )
                    );
                }



            // STEP 3: Check for end of upgrade and recurse up to furthest parent
                if (!targetSchema.PreviousVersionId.IsEmpty)
                {
                    // 3a) Check that previous schema is in the collection
                        StorageSchemaInfo previousVersionSchema;
                        if (!this.TryGetSchema(targetSchema.PreviousVersionId, out previousVersionSchema))
                        {
                            throw new InvalidOperationException(String.Format("Could not get previous version of schema {0} for upgrade path", targetSchema.VID));
                        }

                    // 3b) Recurse into previous version - to ensure items are added in 
                    //     "ascending" order, even though we are recursing backwards
                        this.DoFillUpgradePathList(result, currentSchemaVersion, previousVersionSchema, recurseLevel + 1);
                }
                
            // STEP 4: Append schema to upgrade path
                result.Add(targetSchema);
        }



        public CMFSystemStorageState GetStorageState()
        {
            // STEP 1: Get list of incompatible / non-exact schema only
                List<StorageSchemaStatusInfo> schemaRequiringUpgrades = this.GetSchemataRequiringUpgrade(true);

            // STEP 2: Initialise result (NOTE: If there are no incompatible or non-exact 
            //         schemata then we must be completely up to date)
                CMFSystemStorageState result = CMFSystemStorageState.SchemaCompatible;

            // STEP 3: Agreggate statuses
                foreach (StorageSchemaStatusInfo status in schemaRequiringUpgrades)
                {
                    CMFSystemStorageState storageState = status.Status.ToSystemStorageState();
                    result = storageState.CombineLinked(result);
                }

            // RETURN: Aggregate result of all "active schema" statuses
            return result;
        }


        /// <summary>
        /// Gets information about all known schemata, or all schemata in the current "active" collection of schemata.
        /// </summary>
        /// <param name="activeSchemataOnly">Only return information about "current" schemata (do not include 
        /// information about old versions that are kept in the "known" 
        /// schemata collection)</param>
        /// <returns></returns>
        public List<StorageSchemaStatusInfo> GetSchemataStatusInfo(bool activeSchemataOnly = true)
        {
            List<StorageSchemaStatusInfo> result = new List<StorageSchemaStatusInfo>(this.Count);
            foreach (StorageSchemaInfo schema in this)
            {
                if (activeSchemataOnly && !schema.IsActiveVersion)
                    continue;

                result.Add(schema.GetStatus(this.System.Global));
            }

            return result;
        }

        /// <summary>
        /// Gets a list of all schemata, which either require upgrading or creating
        /// </summary>
        /// <param name="upgradeAll">Specify TRUE to flag all superceded schemata as "requiring upgrade" - even 
        /// those that are compatible with the active versions</param>
        /// <returns></returns>
        public List<StorageSchemaStatusInfo> GetSchemataRequiringUpgrade(bool upgradeAll)
        {
            // STEP 1: Get all schema info
                List<StorageSchemaStatusInfo> result = this.GetSchemataStatusInfo(activeSchemataOnly:true);

            // STEP 2: Filter out schema info that does not require an upgrade
                int index = 0;
                while (index < result.Count)
                {
                    StorageSchemaStatusInfo schemaInfo = result[index];
                    StorageSchemaStatus schemaStatus = schemaInfo.Status;

                    if (
                        schemaStatus.HasFlag(StorageSchemaStatus.Exists)
                        && (
                                schemaStatus.HasFlag(StorageSchemaStatus.ExistingVersionCurrent)        // Schema is up to date
                                || (schemaStatus.HasFlag(StorageSchemaStatus.ExistingVersionCompatible) && !upgradeAll) // Schema is compatible with required version 
                            )
                        )
                    {
                        // Schema is either: up to date, or compatible with required version (and we have *not* been told to upgrade all upgradable)
                        result.RemoveAt(index);     // Remove schema from result
                        continue;   // Continue at current index
                    }

                    // The current schema requires creating or upgrading, continue to next item
                    index++;
                }

            // RETURN: List of schemata, which must either be created or upgraded
            return result;
        }

        #endregion 


        #region Overrides of KeyedCollection<string,StorageSchemaInfo>

        protected override StorageSchemaIdentifier GetKeyForItem(StorageSchemaInfo item)
        {
            return item.Id;
        }

        public bool TryGetSchema(StorageSchemaIdentifier id, out StorageSchemaInfo schema)
        {
            if (!this.Contains(id))
            {
                schema = null;
                return false;
            }

            schema = this[id];
            return true;
        }
        
        #endregion
    }
}
