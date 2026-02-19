using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resolv.Extensions.System
{
    /// <summary>
    /// Provides an interface for mapping one or more instances of a source type to a single 
    /// target item. 
    /// The exact mechanics of the mapping are left for the implementation, so the mapping 
    /// may either be a one-to-one mapping, or a one-to-many mapping. The only requirement 
    /// is that there is only one source item that can be mapped to a given target item
    /// </summary>
    /// <typeparam name="TSourceItem"></typeparam>
    /// <typeparam name="TTargetItem"></typeparam>
    public interface IItemMap<TSourceItem, TTargetItem>
        where TSourceItem : class
        where TTargetItem : class
    {
        /// <summary>
        /// Create a mapping from the target back to the source. This could be via some kind of 
        /// internal mapping table, or it could be achieved by creating a reference in the target 
        /// item back to the source (e.g. if the target item supports some kind of property 
        /// reference to an item of the source type, or contains an extensible dictionary etc). 
        /// <para>There is no assumption about the cardinality of the mapping, except that each target 
        /// may only reference one source (this allows for one-to-one, or one-to-many 
        /// relationships, but not many-to-one or many-to-many).</para>
        /// <para>WARNING: Some implementations may throw an exception if an existing mapping for 
        /// another source item already exists to the target. Callers should call GetMapping 
        /// first to check there is not already an object mapped</para>
        /// </summary>
        /// <param name="source"></param>
        /// <param name="target"></param>
        /// <returns>TRUE if the mapping was created or modified (i.e. another item was already 
        /// mapped to the target and the mapping was overwritten). False if the mapping already 
        /// existed (and nothing has changed).</returns>
        bool MapItem(TSourceItem source, TTargetItem target);


        /// <summary>
        /// Returns an existing source item (or a wrapper around an existing source item) from the 
        /// specified target. This will NOT create a new source item, but will locate an 
        /// existing (mapped) instance. If there is no source item mapped 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="source"></param>
        /// <returns>TRUE if a source item was mapped to the target. FALSE if there was no mapping</returns>
        bool TryGetItem(TTargetItem target, out TSourceItem source);
    }
}
