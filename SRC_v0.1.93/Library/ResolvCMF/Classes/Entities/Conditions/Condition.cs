using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Resolv.CMF.Schema;
using Resolv.CMF.Storage;

namespace Resolv.CMF.Entities.Conditions
{
    public abstract class Condition : Entity, ITitledObject, IExpressionElement
    {

        #region Constructors

        /// <summary>
        /// 
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="defaultDomainId"></param>
        /// <param name="defaultClassName"></param>
        /// <param name="args"></param>
        protected Condition(CMFEnvironment environment, Guid defaultDomainId, string defaultClassName, EntityInitArgs args = null)
            : base(environment, defaultDomainId, defaultClassName, args)
        {
        }

        #endregion // Constructors




        #region Implementation of ITitledObject

        public string Title
        {
            get
            {
                StringBuilder result = new StringBuilder();
                DoFillTitle(result);
                return result.ToString();
            }
            set
            {
                throw new ReadOnlyException();
            }
        }

        public bool TitleIsEditable
        {
            get { return false; }
        }

        public string Description
        {
            get { return ""; }
            set { throw new ReadOnlyException(); }
        }

        public bool DescriptionIsEditable
        {
            get { return false; }
        }

        protected virtual void DoFillTitle(StringBuilder result)
        {
            // Default implementation: no text surrounding condition
            DoFillConditionTitle(result);
        }

        protected virtual void DoFillConditionTitle(StringBuilder result)
        {
            // Default implementation: "If " prefix
            result.Append("If ");
        }

        #endregion


        #region Condition Implementation

        /// <summary>
        /// Gets the Type of the class that provides context for matching 
        /// this condition
        /// </summary>
        public abstract Type ContextType { get; }


        /// <summary>
        /// Returns TRUE if the context for the expression element may be null.
        /// </summary>
        public virtual bool ContextCanBeNull { get { return false; } }


        /// <summary>
        /// Returns true if the specified context is a valid context for this condition 
        /// to be evaluated
        /// </summary>
        /// <param name="context"></param>
        /// <param name="raiseExceptions"></param>
        /// <returns></returns>
        public virtual bool ContextIsValid(object context, bool raiseExceptions = false)
        {
            if (context == null)
            {
                if (this.ContextCanBeNull)
                    return true;

                if (raiseExceptions)
                {
                    throw new ArgumentNullException("context", "Condition Context cannot be null");
                }
                return false;
            }

            if (this.ContextType.IsInstanceOfType(context))
            {
                return true;
            }

            if (raiseExceptions)
            {
                throw new ArgumentException(
                    String.Format(
                        "Condition Context is invalid. Valid contexts must be derived from {0}. The supplied context was a {1} instance.",
                        this.ContextType.Name,
                        context.GetType().Name
                    ), 
                    "context"
                );
            }

            return false;
        }

        public bool Evaluate(object context, bool raiseExceptions = false)
        {
            // STEP 1: Validate context
                if (!this.ContextIsValid(context, raiseExceptions))
                {
                    if (raiseExceptions)
                    {
                        throw new ArgumentException("Context supplied to condition was not of the correct type, or was null");
                    }
                    return false;
                }

            // STEP 2 Evaluate condition
                return this.DoEvaluate(context, raiseExceptions);
        }

        protected abstract bool DoEvaluate(object context, bool raiseExceptions);

        #endregion // Condition Implementation


        // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -
        #region Entity Type Definition

        public new class EntityType : EntityTypeBase
        {
            #region CMF Constants

            public static readonly Guid CMF_CLASSID = new Guid("73592502-8BC1-4A2B-BD36-2D4CB72D5A71");
            public static readonly string CMF_CLASSNAME = "CMF.Condition";

            #endregion // CMF Constants


            public EntityType(CMFSystem system)
                : base(system)
            {
            }

            protected override Entity DoNewEntity(CMFEnvironment environment, EntityInitArgs args)
            {
                throw new Exception("Cannot create instance of abstract entity class");
            }

            protected override string DoGetDefaultClassName()
            {
                return CMF_CLASSNAME;
            }

            #region Storage Initialisation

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

                // STEP 2: Create new objects
                new Class(environment)
                {
                    Id = CMF_CLASSID,
                    Domain = environment.Root,
                    Name = CMF_CLASSNAME,
                    InitialState = ObjectInitState.New,

                    Title = "Condition",
                    Description = "Defines a set of conditional values, which may be used with a conditional action.",
                    IsAbstract = true,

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

            #endregion // Storage Initialisation

        }

        #endregion // Entity Type Definition
        // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

        #region Static Helper Methods

        public static TCondition EvaluateFirstMatch<TCondition>(IEnumerable<TCondition> conditions, object context) 
            where TCondition : Condition
        {
            foreach (TCondition condition in conditions)
            {
                if (!condition.ContextIsValid(context))
                    continue;

                if (condition.Evaluate(context, raiseExceptions:false))
                {
                    return condition;
                }
            }

            // RETURN: NO MATCH
            return null;
        }

        #endregion  // Static Helper Methods
    }
}
