using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.Entities;

namespace Resolv.CMF.Schema
{



    public interface IEntityFilterExpression
    {
        /// <summary>
        /// Returns the number of conditions in this expression
        /// </summary>
        int SubExpressionsCount { get; }

        /// <summary>
        /// Gets or sets the specified sub expression. Index is zero-based.
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        IEntityFilterExpression GetSubExpression(int index);



        /// <summary>
        /// Returns TRUE if the specified entity matches the filter expression
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        bool Matches(Entity entity);
    }
}
