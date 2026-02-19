using System;
using System.Collections.Generic;
using Resolv.CMF.Entities;
using Resolv.CMF.Storage;
using Resolv.CMF.Storage.Data;

namespace Resolv.CMF.Schema.ValueTypes
{
    public abstract class EntityValueType : ValueType
    {
        #region CMF Constants

        public const int CMF_STORAGETAG_ReferenceID = 1;
        public const int CMF_STORAGETAG_TargetRevisionID = 2;
        public const int CMF_STORAGETAG_TargetEntityID = 3;

        #endregion


        public override Type CLRType
        {
            get { return typeof(Entity); }
        }

        public override PropertyValueTypeSemantics Semantics
        {
            get { return PropertyValueTypeSemantics.EntityReference; }
        }


        public override int CompareValues(Property property, string fieldKey, object testValue, object compareValue)
        {
            // TODO: Use value settings to specify a default sort property

            var testValueNative = (Entity)testValue;
            var compareValueNative = (Entity)compareValue;

            if (Entity.EntityReferencesAreEqual(testValueNative, compareValueNative))
                return 0;

            int nameCompareResult = testValueNative.Name.CompareTo(compareValueNative);
            if (nameCompareResult != 0)
                return nameCompareResult;

            return testValueNative.Id.CompareTo(compareValueNative.Id);
        }


        #region Storage Schema Metadata

        public override PropertyStorageInfo GetStorageInfo(CMFSystem system, Schema schema, Property property, StorageTableInfo masterTable)
        {
            // STEP 1: Initialise result
                var result = new PropertyStorageInfo(1, 0, masterTable, schema, property);

            // STEP 2: Generate entry for value field
                result.AddField(
                    CMF_STORAGETAG_ReferenceID,
                    new StorageFieldInfo(
                        SchemaStorageInfo.FilterStorageObjectName(String.Concat(property.Name, "_ReferenceID")), 
                        StorageFieldType.Guid, 0, 
                        true, false, false, 
                        StorageCollationType.SYSTEMDEFAULT
                    ),
                    null
                );

                // TODO: Insert one or the other of these fields depending on property settings (whether property should target specific revision, or head revision of target entity)
                result.AddField(
                    CMF_STORAGETAG_TargetRevisionID,
                    new StorageFieldInfo(
                        SchemaStorageInfo.FilterStorageObjectName(String.Concat(property.Name, "_TargetRID")),
                        StorageFieldType.Guid, 0,
                        true, false, false,
                        StorageCollationType.SYSTEMDEFAULT
                    ),
                    null
                );

                result.AddField(
                    CMF_STORAGETAG_TargetEntityID,
                    new StorageFieldInfo(
                        SchemaStorageInfo.FilterStorageObjectName(String.Concat(property.Name, "_TargetEID")),
                        StorageFieldType.Guid, 0,
                        true, false, false,
                        StorageCollationType.SYSTEMDEFAULT
                    ),
                    null
                );

            // TODO: Should every Entity Reference Value Type hand back details of the Entity References table? 
            //       Probably not, since it is a core table in the system and should be initialised anyway.

            // RETURN: Information about fields and indexes used by this value
            return result;

        }

        #endregion Storage Schema Metadata



        #region Entity Property Value Storage Implementation


        public override void OnSetValue(Entity entity, Property property, EntityPropertyChangeType changeType, object newFieldKey, object newValue, object previousFieldKey, object previousValue, PropertySetArgs args)
        {
            // STEP 1: Check arguments / cast to Entity
                var newTarget = newValue as Entity;
                var previousTarget = previousValue as Entity;

                if (newTarget == null && newValue != null)
                    throw new ArgumentException("Type Mismatch: Entity value expected by EntityValueType, but got object of another type", "newValue");

                if (previousTarget == null && previousValue != null)
                    throw new ArgumentException("Type Mismatch: Entity previous value expected by EntityValueType, but got object of another type", "previousValue");

            // STEP 2: Update entity reference backpointers
                EntityReferenceInfo.SetEntityReferenceSingleBackpointer(entity, property, newFieldKey, newTarget, previousFieldKey, previousTarget);

        }

        public override void GetReferencedObjectsInfo(Entity entity, object value, List<CMFObjectReference> referencedObjects)
        {
            Entity valueNative = value as Entity;
            if (valueNative == null)
                return;

            // Get information about reference semantics
                PropertyValueTypeSemantics semantics = this.Semantics;
                ReferenceInfo info = ReferenceInfo.TargetIsSourceDependency;

                // Flag child object
                if (semantics.HasFlag(PropertyValueTypeSemantics.ReferenceIsChild))
                    info |= ReferenceInfo.TargetIsChild;
                    //info |= (ReferenceInfo.TargetIsChild | ReferenceInfo.SourceIsTargetDependency);

                // Flag circular dependency
                //if (semantics.HasFlag(PropertyValueTypeSemantics.ReferenceIsDependent))
                //    info |= ReferenceInfo.SourceIsTargetDependency;

                // Flag backpointer
                if (semantics.HasFlag(PropertyValueTypeSemantics.ReferenceIsBackpointer))
                    info |= ReferenceInfo.TargetIsBackpointer;

            // Build reference information
                referencedObjects.Add(new CMFObjectReference(entity, valueNative, info));
        }


        public override OperationResult DoReadValueProcessData(Entities.Entity entity, PropertyStorageInfo valueStorageInfo, StorageTableData data, out object value, EntityReadArgs args)
        {
            Guid revisionId = data.GetValue<Guid>(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_TargetRevisionID), Guid.Empty);
            Guid entityId = data.GetValue<Guid>(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_TargetEntityID), Guid.Empty);


            OperationResult result = OperationResult.UNINITIALIZED;
            value = (Entity)null;

            if (entityId != Guid.Empty)
            {
                // We have an Entity Reference
                ObjectDetailLevel targetDetail =
                    (args.LoadDetail.HasFlag(ObjectDetailLevel.FlagReferencedChildren) &&
                     this.Semantics.HasFlag(PropertyValueTypeSemantics.ReferenceIsChild))
                        ? ObjectDetailLevel.ALL
                        : ObjectDetailLevel.Summary;

                Entity valueNative;
                if (entity.Environment.TryGetEntityAs(entityId, out valueNative, targetDetail))
                {
                    // Entity Reference could be found
                    value = valueNative;
                    result = OperationResult.Success | OperationResult.DataChanged;
                }
                else
                {
                    // Entity Reference could NOT be found
                    result = OperationResult.Failure;
                }
            }
            else
            {
                // We have a NULL reference
                result = OperationResult.Success | OperationResult.DataChanged;
            }

            return result;
        }


        public override OperationResult DoCreateValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowCreateArgs masterTableOperation)
        {
            return EntityWrite(WriteOperationType.Create, value, valueStorageInfo, operations, masterTableOperation.Row);
        }


        public override OperationResult DoUpdateValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowUpdateArgs masterTableOperation)
        {
            return EntityWrite(WriteOperationType.Update, value, valueStorageInfo, operations, masterTableOperation.Row);
        }


        public override OperationResult DoDeleteValue(object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, RowDeleteArgs masterTableOperation)
        {
            // TODO: Implement deletion of Entity Reference from References table

            // Nothing to do for delete operation
            return (OperationResult.Success | OperationResult.DataChanged);
        }


        private OperationResult EntityWrite(WriteOperationType operationType, object value, PropertyStorageInfo valueStorageInfo, IList<RowOperationArgs> operations, Row masterTableRow)
        {
            Entity valueNative = value as Entity;
            Guid? targetRID = (valueNative != null) ? valueNative.RevisionId : (Guid?)null;
            Guid? targetEID = (valueNative != null) ? valueNative.Id : (Guid?)null;
            Guid? referenceId = (valueNative != null) ? Guid.NewGuid() : (Guid?)null;

            if (valueNative != null)
            {
                // Add a "reference" to the references table

                // TODO: Implement Entity References Table
            }


            masterTableRow.Values.Add(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_TargetRevisionID), targetRID);
            masterTableRow.Values.Add(valueStorageInfo.GetFieldByTag(CMF_STORAGETAG_TargetEntityID), targetEID);

            return (OperationResult.Success | OperationResult.DataChanged);
        }

        #endregion // Entity Property Value Storage Implementation



        #region String Conversion

        // TODO: Need domain reference passed to this method. Consider making it part of a PropertyValuePolicy and ValuePolicy object's "context"

        public override OperationResult TryParse(string input, ValuePolicy policy, out object result, MessageCollection messages)
        {
            // STEP 1: Handle null references
                if (string.IsNullOrWhiteSpace(input))
                {
                    result = (Entity) null;
                    return OperationResult.Success;
                }

            // STEP 2: Attempt to find named entity
                var targetEntities = policy.TargetEntities;

                Entity entity;
                if (targetEntities.Environment.Entities.TryGetItem(targetEntities.Domain.Id, input, out entity))
                {
                    // SUCCESS: Entity Found
                    result = entity;
                    return OperationResult.Success | OperationResult.DataChanged;
                }
                
            // RETURN: FAILURE
            messages.Add(
                MessageType.ValidationError,
                String.Format("Could not find entity \"{0}\"", input),
                "",
                "ERR_OUTOFRANGE"
            );
            result = null;
            return OperationResult.Failure | OperationResult.ValidationError;
        }

        protected override string DoValueToString(object value, ValuePolicy policy)
        {
            if (value == null)
            {
                return (policy != null && policy.NullLabel != null) 
                    ? policy.NullLabel 
                    : "(NULL)";
            }

            var data = value as Entity;
            if (data == null)
                throw new ArgumentException("Value is of wrong type. Must be Entity");

            var policyNative = policy as EntityValuePolicy;
            if (policyNative != null && !String.IsNullOrEmpty(policyNative.TextLabelPropertyName))
            {
                string label = data.GetSimplePropertyValue(policyNative.TextLabelPropertyName, "");
                if (!String.IsNullOrEmpty(label))
                    return label;
            }

            return data.GetTitleOrNameOrIdentity();
        }


        public override string ValueToStringDiagnostic(object value, ValuePolicy policy, int recurseLevel, int recurseLevelMax, Dictionary<Guid, Entity> entitiesListed)
        {
            if (value == null)
                return "(NULL)";

            Entity valueNative = (Entity)value;
            if (valueNative == null)
                throw new ArgumentException("(Value is of wrong type. Must be Entity)");


            if (this.Semantics.HasFlag(PropertyValueTypeSemantics.ReferenceIsBackpointer))
            {
                return String.Concat(valueNative.Name, " (Backpointer)");
            }
            
            if (entitiesListed.ContainsKey(valueNative.Id)) {
                return String.Concat(valueNative.Name, " (Recursion)");
            }
            
            if ((this.Semantics & PropertyValueTypeSemantics.ReferenceIsChild) == PropertyValueTypeSemantics.ReferenceIsChild) {
                if ((recurseLevelMax < 0) || (recurseLevel < recurseLevelMax))
                    return String.Concat("\r\n", valueNative.ToStringDiagnostic((recurseLevel + 1), recurseLevelMax, entitiesListed));
                else
                    return String.Concat(valueNative.Name, " (Reached Specified Depth Limit)");
            }

            return String.Concat(valueNative.Name, " (Link)");
        }


        #endregion // String Conversion

    }
}
