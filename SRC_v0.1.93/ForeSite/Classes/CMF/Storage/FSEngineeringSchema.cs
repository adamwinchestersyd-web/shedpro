using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ForeSite.Designer.WindCode;
using Resolv.CMF;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace ForeSite.CMF.Storage
{
    public static class FSEngineeringSchema
    {
        public static readonly string SchemaName = "FSEngineering";


        /// <summary>
        /// Filters schema status read from database and deduces missing version information. 
        /// 
        /// NOTE: This is a workarouind for a lack of previous version information saved to 
        /// storage in previous releases.
        /// </summary>
        /// <param name="status"></param>
        /// <param name="environment"></param>
        /// <returns></returns>
        public static StorageSchemaStatusInfo GetSchemaStatus(CMFEnvironment environment, StorageSchemaStatusInfo status)
        {
            StorageSchemaIdentifier currentVersion = GetExistingSchemaVersion(environment, status.ExistingVersion);
            return currentVersion.Equals(status.ExistingVersion) 
                ? status 
                : new StorageSchemaStatusInfo(environment.System.StorageSchema, currentVersion, status.RequiredVersion);
        }

        public static StorageSchemaIdentifier GetExistingSchemaVersion(CMFEnvironment environment, StorageSchemaIdentifier existingIdentifier)
        {
            // STEP 1: ABORT if nothing to do
                if (existingIdentifier.Version != 1 || existingIdentifier.IsEmpty)
                    return existingIdentifier;

            // STEP 2: Existing version is version 1. Deduce what version is actually in use
                // 2a) Ensure that (at a minimum) version 1 is in place
                    Class awningSpanConditionClass;
                    if (!environment.Classes.TryGetItem(AwningSpanCondition.EntityType.CMF_CLASSID, out awningSpanConditionClass))
                    {
                        // RETURN: UNKNOWN
                        return new StorageSchemaIdentifier(existingIdentifier.Name, 0, 0);
                    }

                // 2b) Awning Span Condition class exists. Check to see if the (recently added) property "AwningIsEnclosedCondition" exists
                    Property awningIsEnclosedConditionProperty;
                    if (
                        environment.Properties.TryGetItem(
                            ForeSite.Designer.WindCode.CMFSchema.AwningSpanCondition.PROPID_AwningIsEnclosedCondition,
                            out awningIsEnclosedConditionProperty))
                    {
                        return new StorageSchemaIdentifier(existingIdentifier.Name, 2, 2);
                    }

            // RETURN: Version 1
            return existingIdentifier;
        }
    }
}
