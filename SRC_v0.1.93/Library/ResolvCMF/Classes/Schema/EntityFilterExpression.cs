using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;

namespace Resolv.CMF.Schema
{
    public enum FilterConditionsCombinationOperator : int
    {
        UNSPECIFIED = 0,
        And = 1,
        Or = 2
    }


    public class EntityFilterExpression : Collection<IEntityFilterExpression>, IEntityFilterExpression
    {
        #region Static Helper Methods

        // TODO: Consider moving these to various Property types (e.g. EntityPropertyType)
        //private static void ValidatePropertyArgument(Property property, out CMFEnvironment environment)
        //{
        //    if (property == null)
        //        throw new ArgumentNullException("property");

        //    environment = property.Environment;
        //    if (environment == null)
        //        throw new ArgumentException("Specified property is invalid. It is not initialised with an Environment reference");
        //}

        //public static IEntityFilterExpression GetFilterExpressionContainingEntityIds(Property property, IList<Guid> values)
        //{
        //    // STEP 1: Validate property argument
        //        CMFEnvironment environment;
        //        ValidatePropertyArgument(property, out environment);

        //    // STEP 2: RETURN NULL if no values
        //        if (values == null || values.Count == 0)
        //            return null;

        //    // STEP 3: Build values
        //        var categoriesCriteria = new Entity[values.Count];
        //        for (int i = 0; i < values.Count; i++)
        //        {
        //            categoriesCriteria[i] = environment.GetEntity(categoriesIdCriteria[i], ObjectDetailLevel.Summary);
        //        }
            


        //    var categoriesIdCriteria = (this.ViewModelNative != null) ? this.ViewModelNative.ContactCategoryFilter : null;


        //    if (this.Environment != null && categoriesIdCriteria != null && categoriesIdCriteria.Length > 0)
        //    {


        //        var domain = this.ctlEntitySelector.FilterDomain ?? this.Environment.Root;
        //        var categoriesProperty = this.Environment.Properties.GetItem(Contact.EntityType.PROPID_Categories);

        //        var criteria = OrderedCollectionPropertyValue.GetFilterExpressionContainingAnyOf(categoriesProperty, categoriesCriteria);
        //        this.ctlEntitySelector.FilterExpression = criteria;
        //    }
        //}



        #endregion


        public EntityFilterExpression(FilterConditionsCombinationOperator combinationOperator)
        {
            this.CombinationOperator = combinationOperator;
        }

        private FilterConditionsCombinationOperator _combinationOperator;

        /// <summary>
        /// Gets or sets the operator that combines Sub-Expressions
        /// </summary>
        public FilterConditionsCombinationOperator CombinationOperator
        {
            get { return _combinationOperator; }
            set
            {
                if (value != FilterConditionsCombinationOperator.And && value != FilterConditionsCombinationOperator.Or)
                    throw new ArgumentOutOfRangeException("value", "Expression Combination Operator must be AND or OR");
                
                _combinationOperator = value;
            }
        }

        #region Implementation of IEntityFilterExpression

        /// <summary>
        /// Returns the number of conditions in this expression
        /// </summary>
        public int SubExpressionsCount
        {
            get { return this.Count; }
        }

        /// <summary>
        /// Gets or sets the specified sub expression. Index is zero-based.
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public IEntityFilterExpression GetSubExpression(int index)
        {
            return this[index];
        }

        /// <summary>
        /// Returns TRUE if the specified entity matches the filter expression
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public bool Matches(Entity entity)
        {
            foreach (var subexpression in this)
            {
                bool resultSubExp = subexpression.Matches(entity);
                switch (this.CombinationOperator)
                {
                    case FilterConditionsCombinationOperator.And:
                        if (!resultSubExp)
                        {
                            return false;
                        }
                        break;


                    case FilterConditionsCombinationOperator.Or:
                        if (resultSubExp)
                        {
                            return true;
                        }
                        break;

                    default:
                        throw new InvalidOperationException("Invalid Entity Property Test Combinaton strategy");
                }

            }


            return true;
        }

        #endregion
    }
}
