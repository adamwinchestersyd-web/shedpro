using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using Resolv.CMF.Storage.Data;

namespace Resolv.CMF.Storage
{
    [Flags]
    public enum StorageTableRelationshipCardinality : int
    {
        OneToOne = 0x1,
        OneToZeroOrOne = 0x11,
        OneToMany = 0x2,
        OneToZeroOrMany = 0x12,

        ToOne = 0x1,
        ToMany = 0x2,
        ZeroAllowed = 0x10
    }


    public class StorageTableRelationship
    {
        public StorageTableRelationship(StorageTableInfo sourceTable, StorageTableInfo targetTable, StorageTableRelationshipCardinality cardinality, IList<StorageFieldInfo> sourceTableJoinFields, IList<StorageFieldInfo> targetTableJoinFields)
        {
            this.SourceTable = sourceTable;
            this.TargetTable = targetTable;

            this.Cardinality = cardinality;

            this.Fields = new StorageTableRelationshipFields(this);

            if ((sourceTableJoinFields != null) && (targetTableJoinFields != null))
            {
                if (sourceTableJoinFields.Count != targetTableJoinFields.Count)
                    throw new ArgumentException("Mismatch in number of source table and target table join fields", "targetTableJoinFields");

                for (int i = 0; i < sourceTableJoinFields.Count; i++)
                {
                    this.Fields.Add(new StorageTableRelationshipFieldPair(sourceTableJoinFields[i], targetTableJoinFields[i]));
                }
            }
        }

        public StorageTableInfo SourceTable { get; set; }
        public StorageTableInfo TargetTable { get; set; }
        public StorageTableRelationshipCardinality Cardinality { get; set; }

        public StorageTableRelationshipFields Fields { get; protected set; }



        /// <summary>
        /// Gets a value that indicates whether the "right" side of the relationship is optional (1 to 0 or more)
        /// </summary>
        public bool IsTargetTableRowOptional
        {
            get { return (this.Cardinality & StorageTableRelationshipCardinality.ZeroAllowed) == StorageTableRelationshipCardinality.ZeroAllowed; }
        }

        public bool IsTargetTableRowMany
        {
            get { return (this.Cardinality & StorageTableRelationshipCardinality.ToMany) == StorageTableRelationshipCardinality.ToMany; }
        }

    }


    public class StorageTableRelationshipFields : Collection<StorageTableRelationshipFieldPair>
    {
        internal StorageTableRelationshipFields(StorageTableRelationship relationship)
        {
            this.Relationship = relationship;
        }

        public StorageTableRelationship Relationship { get; protected set; }




        protected override void InsertItem(int index, StorageTableRelationshipFieldPair item)
        {
            _validateItem(item);
            base.InsertItem(index, item);
        }

        protected override void SetItem(int index, StorageTableRelationshipFieldPair item)
        {
            _validateItem(item);
            base.SetItem(index, item);
        }


        private void _validateItem(StorageTableRelationshipFieldPair item)
        {
            if ((item.SourceField == null) || (item.TargetField == null))
                throw new ArgumentException("Relationship is missing a source or target field", "item");

            if ((item.SourceField.Table != Relationship.SourceTable))
                throw new ArgumentException("Item's source field does not belong to source table", "item");

            if ((item.TargetField.Table != Relationship.TargetTable))
                throw new ArgumentException("Item's target field does not belong to source table", "item");
        }

    }


    public struct StorageTableRelationshipFieldPair
    {
        public StorageTableRelationshipFieldPair(StorageFieldInfo sourceField, StorageFieldInfo targetField) 
            : this(sourceField, targetField, ComparisonOperator.EQ)
        {
        }


        public StorageTableRelationshipFieldPair(StorageFieldInfo sourceField, StorageFieldInfo targetField, ComparisonOperator comparison) 
            : this()
        {
            if (comparison != ComparisonOperator.EQ)
                throw new NotImplementedException("Only EQ comparison supported at present.");

            this.SourceField = sourceField;
            this.TargetField = targetField;
            this.Comparison = comparison;
        }

        public StorageFieldInfo SourceField { get; private set; }

        public StorageFieldInfo TargetField { get; private set; }

        public ComparisonOperator Comparison
        {
            get; private set; 
        }

    }

}
