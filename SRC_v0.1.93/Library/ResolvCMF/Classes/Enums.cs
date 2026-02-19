using System;
using System.ComponentModel;
using Resolv.CMF.Storage;

namespace Resolv.CMF
{
    public enum ObjectInitState : int
    {
        UNINITIALIZED = 0x0,

        Virtual = 0x1,

        New = 0x2,
        Existing = 0x4
    }

    [Flags]
    public enum ObjectState : int
    {
        UNINITIALIZED = 0x0,

        Virtual = 0x1,

        New = 0x2,
        Existing = 0x4,
        
        // When combined with Existing flag, object is in a state of "pending delete". Once saved and "synchronized", the object is removed from persistent storage
        Deleted = 0x8,


        // Set when object is validated. Unset when a property is changed and validation is queued for a later time.
        Validated = 0x100,

        // Set to show the object is valid
        Valid = 0x200,


        // Set when object is populating in-memory fields from persistent storage (or cloning operation)
        Reading = 0x1000,

        // Set when object is writing data to persistent storage
        Writing = 0x2000,

        // Set when object is writing data to persistent storage
        Deleting = 0x4000,

        // Set when object is in sync with storage (i.e. not changed & requiring save)
        Synchronized = 0x8000,
    }

    [Flags]
    public enum ObjectDetailLevel : int
    {
        NONE = 0x0,
        ALL = -1,

        /// <summary>
        /// Key has been specified, no details loaded from storage
        /// </summary>
        Key = FlagKey,

        /// <summary>
        /// Core details loaded from storage (e.g. date modified, Name etc)
        /// </summary>
        Summary = FlagSummary | FlagKey, 

        /// <summary>
        /// Only load specified properties (this must be used in conjunction with a 
        /// LoadSelection)
        /// </summary>
        SelectedProperties = FlagPropertiesSelected | FlagSummary | FlagKey,

        ///// <summary>
        ///// All "Shallow" properties have been loaded. Shallow properties are properties 
        ///// whose entire storage fits within the "schema" table (and thus incur little 
        ///// overhead to load)
        ///// </summary>
        //AllShallowProperties = 0x20,

        /// <summary>
        /// All properties are loaded. This includes "complex" properties such as 
        /// collections, which may have their own storage table(s).
        /// </summary>
        AllProperties = FlagPropertiesAll | FlagSummary | FlagKey,

        /// <summary>
        /// All properties are loaded and references to child entities are also 
        /// fully loaded recursively.
        /// </summary>
        AllPropertiesAndChildren = FlagReferencedChildren | FlagPropertiesAll | FlagSummary | FlagKey,
        /*
        /// <summary>
        /// Objects referenced by the entity are also loaded recursively
        /// </summary>
        AllReferencedObjects = 0x100
        */
        // TODO: Consider providing a separate ObjectTreeDepth parameter for init existing and removing this AllReferencedObjects value
        // TODO: Consider replacing Depth property with additional flags here (RootChildSummary/RootChildPropertiesAll/AllChildrenSummary/AllChildrenPropertiesAll)

        
        FlagSummary = 0x2,
        FlagKey = 0x1,
        FlagPropertiesSelected = 0x10,
        FlagPropertiesAll = 0x40,
        FlagReferencedChildren = 0x80,

    }

    /// <summary>
    /// Specifies a depth to recurse "up" a hierarchy of objects
    /// </summary>
    public enum ObjectBackpointerDepth
    {
        UNSPECIFIED = 0,

        /// <summary>
        /// Do not recurse into any parents (stay at the source object)
        /// </summary>
        Source = 0x1,

        /// <summary>
        /// Take only the immediate parent (first backpointer)
        /// </summary>
        Parent = 0x2,

        /// <summary>
        /// Scan recursively to the very top of the chain of backpointers
        /// </summary>
        Root = 0x3
    }

    [Flags]
    public enum ObjectTreeDepth
    {
        UNSPECIFIED = 0,

        /// <summary>
        /// Root object only. Do not load/save objects referenced by the root
        /// </summary>
        Root = 0x1,

        ///// <summary>
        ///// Includes root object + immediate children of the root object (and will not recurse into "grandchildren").
        ///// </summary>
        RootChildren = Root | 0x2,

        /// <summary>
        /// Includes root object + all children (recursively)
        /// </summary>
        AllChildren = Root | RootChildren | 0x4,
        
        ///// <summary>
        ///// Includes root object + all objects referenced by the root object (including children) - but does not recurse beyond a single level
        ///// </summary>
        RootReferenced = Root | RootChildren | 0x8,

        /// <summary>
        /// Includes root object + all children (recursively) + all referenced objects (recursively)
        /// </summary>
        AllReferenced = Root | AllChildren | RootReferenced | 0x10
    }

    public enum WriteOperationType
    {
        Create = 0x1,
        Update = 0x2,
        Delete = 0x4

        // This flag is set when there is nothing to actually change in the 
        // storage (such as when deleting an object that has never been saved)
        //NoChange = 0x8
    }

    public enum ContactType : int
    {
        [Description("An Individual")]
        Individual,

        [Description("An Organisation")]
        Organization
    }

    [Flags]
    public enum OperationResult : int
    {
        UNINITIALIZED = 0x0,

        /// <summary>
        /// Operation completed successfully (i.e. with no errors)
        /// </summary>
        Success = 0x1,

        /// <summary>
        /// One or more errors were encountered
        /// </summary>
        Failure = 0x2,


        /// <summary>
        /// Operation was cancelled as there was nothing to do. This flag is set in addition to success or failure.
        /// </summary>
        Cancelled = 0x10,

        /// <summary>
        /// Operation made some sort of change (in the case of actions that set or save 
        /// something). In the case of read operations, something was found and thus 
        /// local copies of data may need to be updated.
        /// </summary>
        DataChanged = 0x100,

        /// <summary>
        /// One or more validation errors occurred
        /// </summary>
        ValidationError = 0x1000,

        /// <summary>
        /// Something internal to the operation failed (unexpected error - serious!)
        /// </summary>
        SystemError = 0x2000
    }

    [Flags]
    public enum PropertySetArgs : int
    {
        /// <summary>
        /// Change should not be subject to external validation
        /// </summary>
        BypassValidation = 0x1,

        /// <summary>
        /// Change should not trigger property change event
        /// </summary>
        SuppressChangeNotifications = 0x2,

        /// <summary>
        /// Property value was changed due to user change
        /// </summary>
        UserSpecifiedValue = 0x4,

        /// <summary>
        /// Property value was changed due to system change
        /// </summary>
        SystemSpecifiedValue = 0x8,

        /// <summary>
        /// Property value was changed due to refresh from storage
        /// </summary>
        SystemLoadedValue = 0x10,
    }



    /// <summary>
    /// Generic comparison operator suitable for numeric values as well as strings
    /// </summary>
    public enum ComparisonOperator : int 
    {
        NONE = 0,

        /// <summary>
        /// Less-than
        /// </summary>
        LT = 1,

        /// <summary>
        /// Less-than or equal
        /// </summary>
        LTE = 2,

        /// <summary>
        /// Equal
        /// </summary>
        EQ = 3,

        /// <summary>
        /// Greater-than or equal
        /// </summary>
        GTE = 4,

        /// <summary>
        /// Greater-than
        /// </summary>
        GT = 5
    }





    public static class EnumExtensions
    {
        public static CMFSystemStorageState CombineLinked(this CMFSystemStorageState value, CMFSystemStorageState linkedValue)
        {
            // STEP 1: Carry through "deal-breakers" that will break aggregate compatibility
            if (linkedValue.HasFlag(CMFSystemStorageState.SchemaIncompatible) || value.HasFlag(CMFSystemStorageState.SchemaIncompatible))
                return CMFSystemStorageState.SchemaIncompatible;

            if (linkedValue.HasFlag(CMFSystemStorageState.SchemaUninitialized) || value.HasFlag(CMFSystemStorageState.SchemaUninitialized))
                return CMFSystemStorageState.SchemaUninitialized | CMFSystemStorageState.SchemaUpgradeRequired | CMFSystemStorageState.SchemaUpgradeAvailable;

            if (linkedValue.HasFlag(CMFSystemStorageState.SchemaUpgradeRequired) || value.HasFlag(CMFSystemStorageState.SchemaUpgradeRequired))
                return CMFSystemStorageState.SchemaUpgradeRequired | CMFSystemStorageState.SchemaUpgradeAvailable;

            // STEP 2: Combine additional flags from linked value with value
            // 2a) Combine UpgradeAvailable flag if set
            return value | (linkedValue & CMFSystemStorageState.SchemaUpgradeAvailable);
        }


        public static CMFSystemStorageState ToSystemStorageState(this StorageSchemaStatus value)
        {
            // STEP 1: Check for NonExistent
            if (!value.HasFlag(StorageSchemaStatus.Exists))
            {
                return CMFSystemStorageState.SchemaUninitialized;
            }

            // STEP 2: Check for exact schema match
            if (value.HasFlag(StorageSchemaStatus.ExistingVersionCurrent))
            {
                return CMFSystemStorageState.SchemaCompatible;
            }

            // STEP 3: Handle non-compatible schema
            //CMFSystemStorageState result = CMFSystemStorageState.UNDEFINED;
            if (!value.HasFlag(StorageSchemaStatus.ExistingVersionCompatible))
            {
                return (value.HasFlag(StorageSchemaStatus.ExistingVersionPrevious | StorageSchemaStatus.ExistingVersionUpgradable)) 
                    ? CMFSystemStorageState.SchemaUpgradeRequired | CMFSystemStorageState.SchemaUpgradeAvailable      // Not compatible, but the existing schema can be upgraded
                    : CMFSystemStorageState.SchemaIncompatible;         // NOT compatible, and the existing schema is later than the one we have knowledge of. Cannot upgrade
            }

            // STEP 4: Handle compatible, but not exact schema
            CMFSystemStorageState result = CMFSystemStorageState.SchemaCompatible;
            if (value.HasFlag(StorageSchemaStatus.ExistingVersionPrevious | StorageSchemaStatus.ExistingVersionUpgradable))
            {
                return result | CMFSystemStorageState.SchemaUpgradeAvailable;
            }


            // Schema is later version than the active version and we cannot downgrade, but it is compatible
            return result;      // Upgrade (downgrade) is not available
        }



        /// <summary>
        /// Extension method that formats a ComparisonOperator Enum as a symbol (e.g. &lt; or &lt;=).
        /// </summary>
        /// <param name="op"></param>
        /// <returns></returns>
        public static string ToStringOperatorSymbol(this ComparisonOperator op)
        {
            switch (op)
            {
                case ComparisonOperator.NONE:
                    return "";
                case ComparisonOperator.GT:
                    return ">";
                case ComparisonOperator.GTE:
                    return ">=";
                case ComparisonOperator.LT:
                    return "<";
                case ComparisonOperator.LTE:
                    return "<=";
                default:
                    throw new ArgumentOutOfRangeException(nameof(op));
            }
        }

        /// <summary>
        /// Tests the comparison operator and returns TRUE if it contains a valid 
        /// (recognised) value. Returns FALSE if the value is not valid, but does not throw any exceptions.
        /// </summary>
        /// <param name="op"></param>
        /// <returns></returns>
        public static bool IsValid(this ComparisonOperator op)
        {
            switch (op)
            {
                case ComparisonOperator.NONE:
                case ComparisonOperator.GT:
                case ComparisonOperator.GTE:
                case ComparisonOperator.LT:
                case ComparisonOperator.LTE:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Validates the Comparison Operator, throwing an exception if it is not a recognised value
        /// </summary>
        /// <param name="op"></param>
        /// <param name="argumentName"></param>
        public static void Validate(this ComparisonOperator op, string argumentName = "comparisonOperator")
        {
            if (!op.IsValid())
            {
                throw new ArgumentOutOfRangeException(argumentName, string.Format("\"{0}\" ({1}) is not a recognised comparison", op.ToString(), (int)op));
            }
        }


        /// <summary>
        /// Extension method that produces a "summary" of two linked operations, flagging data changed if 
        /// applicable and failing if one of the results is a failure.
        /// </summary>
        /// <param name="resultBase"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public static OperationResult CombineLinked(this OperationResult resultBase, OperationResult linkedResult)
        {
            OperationResult result;

            // STEP 1: Validate input
            if (((int)resultBase == 0) || ((int)linkedResult == 0))
                throw new ArgumentException("Cannot combine operation results when one result is uninitialised");

            // STEP 2: Record base success / failure flag, failing if either operation is a failure
            if (resultBase.IsSuccess() && linkedResult.IsSuccess())
                result = OperationResult.Success;
            else
                result = OperationResult.Failure;

            // STEP 3: Merge flags (ensuring that DataChanged, SystemError and Cancelled are set if either of the results include them)
            result |= (
                (resultBase | linkedResult) & 
                (OperationResult.DataChanged | OperationResult.SystemError | OperationResult.ValidationError | OperationResult.Cancelled)
            );

            // STEP 4: Perform further validation. If DataChanged is set, then Cancelled can not also be set!
            if (result.HasFlag(OperationResult.DataChanged))
                result &= (~OperationResult.Cancelled);

            return result;
        }

        public static bool IsSuccess(this OperationResult resultBase)
        {
            return (resultBase & OperationResult.Success) == OperationResult.Success;
        }


        /// <summary>
        /// Returns TRUE if the specified OperationResult contains one of the required success or failure flags
        /// </summary>
        /// <param name="resultBase"></param>
        /// <returns></returns>
        public static bool IsValidResult(this OperationResult resultBase)
        {
            return ((resultBase & OperationResult.Failure) == OperationResult.Failure) ||
                   ((resultBase & OperationResult.Success) == OperationResult.Success);
        }


        public static bool IsDataChanged(this OperationResult resultBase)
        {
            return ((resultBase & OperationResult.DataChanged) == OperationResult.DataChanged);
        }

        public static bool IsCancelled(this OperationResult resultBase)
        {
            return ((resultBase & OperationResult.Cancelled) == OperationResult.Cancelled);
        }



        #region ObjectState Enum

        public static bool IsInitialized(this ObjectState state)
        {
            return ((state & (ObjectState.Existing | ObjectState.Virtual | ObjectState.New)) != ObjectState.UNINITIALIZED);
        }

        public static bool IsNew(this ObjectState state)
        {
            return ((state & ObjectState.New) == ObjectState.New);
        }

        public static bool IsVirtual(this ObjectState state)
        {
            return ((state & ObjectState.Virtual) == ObjectState.Virtual);
        }

        public static bool IsExisting(this ObjectState state)
        {
            return ((state & ObjectState.Existing) == ObjectState.Existing);
        }

        public static bool IsSynchronized(this ObjectState state)
        {
            return ((state & ObjectState.Synchronized) == ObjectState.Synchronized);
        }

        public static bool IsValidated(this ObjectState state)
        {
            return ((state & ObjectState.Validated) == ObjectState.Validated);
        }

        public static bool IsValid(this ObjectState state)
        {
            return ((state & ObjectState.Valid) == ObjectState.Valid);
        }


        public static bool IsDeleted(this ObjectState state)
        {
            return !state.IsExisting() && ((state & ObjectState.Deleted) == ObjectState.Deleted);
        }

        public static bool IsDeletePending(this ObjectState state)
        {
            return state.IsExisting() && ((state & ObjectState.Deleted) == ObjectState.Deleted);
        }


        public static bool IsReading(this ObjectState state)
        {
            return ((state & ObjectState.Reading) == ObjectState.Reading);
        }

        public static bool IsWriting(this ObjectState state)
        {
            return ((state & ObjectState.Writing) == ObjectState.Writing);
        }

        public static bool IsDeleting(this ObjectState state)
        {
            return ((state & ObjectState.Deleting) == ObjectState.Deleting);
        }


        public static ObjectInitState ToObjectInitState(this ObjectState state)
        {
            if ((state & ObjectState.New) == ObjectState.New)
                return ObjectInitState.New;
            
            if ((state & ObjectState.Existing) == ObjectState.Existing)
                return ObjectInitState.Existing;

            if ((state & ObjectState.Virtual) == ObjectState.Virtual)
                return ObjectInitState.Virtual;

            if (state == ObjectState.UNINITIALIZED)
                return ObjectInitState.UNINITIALIZED;

            throw new InvalidOperationException(String.Format("Invalid Object State ({0}). Object state was not one of: Uninitialized, New, Existing or Virtual", state));
        }


        #endregion // ObjectState Enum
    }
}