using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.Collections
{
    public static class ListExtensions
    {
        #region IList<T> Extensions

        /// <summary>
        /// List-Native version of LINQ Any() extension
        /// </summary>
        /// <typeparam name="TElement"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool AnyInList<TElement>(this IList<TElement> sourceList)
        {
            return ((sourceList != null) && sourceList.Count > 0);
        }


        /// <summary>
        /// List-Native version of LINQ Any(func) extension
        /// </summary>
        /// <typeparam name="TElement"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool AnyInList<TElement>(this IList<TElement> sourceList, Func<TElement, bool> predicate)
        {
            predicate.ThrowIfNull(
                ownerObjectType: typeof(ListExtensions), 
                ownerMethodOrPropertyName: String.Concat(nameof(AnyInList), "(Func<TElement,bool>)"), 
                parameterName: nameof(predicate)
            );

            if (sourceList == null || sourceList.Count == 0)
            {
                return false;
            }

            for (int i = 0; i < sourceList.Count; i++)
            {
                if (predicate(sourceList[i]))
                {
                    return true;
                }
            }

            return false;
        }




        /// <summary>
        /// Returns TRUE if the specified list reference is NULL or its count is zero.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool IsEmptyList<TElement>(this IList<TElement> list)
        {
            return ((list == null) || list.Count == 0);
        }


        /// <summary>
        /// Returns the number of items in the list, allowing for null references (i.e. if called 
        /// on a Null list, will return zero)
        /// </summary>
        /// <typeparam name="TElement"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static int ListCount<TElement>(this IList<TElement> list)
        {
            if (list == null)
                return 0;

            return list.Count;
        }


        /// <summary>
        /// Return a modified version of one of the original lists which contains the combined items from both lists. The existing lists may 
        /// each (or both) be null. If both lists are null then null will be returned. 
        /// 
        /// <para>NOTE: ONE of the lists must be modifiable (IList.IsReadOnly=false) AND non-null</para>
        /// <para>NOTE: If the first list is NOT modifiable (e.g. it is a fixed size list such as an array) but the second list IS modifiable then the resulting items will be in order of List2 ... List1</para>
        /// </summary>
        /// <typeparam name="TElement"></typeparam>
        /// <param name="set1"></param>
        /// <param name="set2"></param>
        /// <param name="comparer"></param>
        /// <param name="returnNewList">If TRUE then </param>
        /// <param name="returnNullListIfEmpty"></param>
        /// <returns></returns>
        public static IList<TElement> JoinWithList<TElement>(this IList<TElement> list1, IList<TElement> list2)
        {
            // STEP 1: Get details of supplied lists. Determine whether we can proceed
                bool list1IsModifiable = (list1 != null && !list1.IsReadOnly);
                bool list1IsEmpty = list1.IsEmptyList();

                bool list2IsModifiable = (list2 != null && !list2.IsReadOnly);
                bool list2IsEmpty = list1.IsEmptyList();

            // STEP 2: Take shortcuts if possible
                // 2a) RETURN: an empty list or null if both lists are empty
                    if (list1IsEmpty && list2IsEmpty)
                    {
                        // Favour returning an empty list if possible
                        return list1 ?? list2;
                    }

                // 2b) RETURN: List2 if List1 is empty
                    if (list1IsEmpty)
                    {
                        // List2 MUST have items
                        return list2;
                    }

                // 2c) RETURN: List1 if List2 is empty
                    if (list2IsEmpty)
                    {
                        // List1 MUST have items
                        return list1;
                    }

            // STEP 3: Join the two lists, favouring the option of appending List2 to List1
                if (list1IsModifiable)
                {
                    // RETURN: List1 with list2 appended
                    DoAddList(list1, list2);
                    return list1;
                }

                if (list2IsModifiable)
                {
                    // RETURN: List2 with list1 appended
                    DoAddList(list2, list1);
                    return list2;
                }

            // STEP 4: ERROR: Both lists are fixed size (e.g. two arrays).
                throw new InvalidOperationException("IList.Join extension cannot join two fixed size lists");

        }


        /// <summary>
        /// Appends items to a list, sourced from another known-size list
        /// </summary>
        /// <typeparam name="TElement"></typeparam>
        /// <param name="list"></param>
        /// <param name="additionalItems"></param>
        /// <returns></returns>
        public static int AddList<TElement>(this IList<TElement> list, IList<TElement> additionalItems)
        {
            // STEP 1: Validate Arguments
                list.ThrowIfNull(nameof(list), "IList.AddList(IList) extension was called on a null list");

                if (list.IsReadOnly)
                {
                    throw new InvalidOperationException(String.Format("IList.AddList(IList) extension was called on a fixed-size list (of type {0})", list.GetType().Name));
                }

            // RETURN: Result of base method
            return DoAddList<TElement>(list, additionalItems);
        }




        #region IList<T> Extensions: Private Implementation

        /// <summary>
        /// Private list appending implementation. Call this only from methods that have already done 
        /// checks on the parameters. Public AddList method wraps this for safe calling.
        /// </summary>
        /// <typeparam name="TElement"></typeparam>
        /// <param name="list"></param>
        /// <param name="additionalItems"></param>
        /// <returns></returns>
        private static int DoAddList<TElement>(IList<TElement> list, IList<TElement> additionalItems)
        {
            // STEP 1: ABORT if nothing to do
            if (additionalItems.IsEmptyList())
            {
                // RETURN: Nothing added
                return 0;
            }

            // STEP 2: Add items from additionalItems to list
            // PERF: Use for loop to avoid any overhead from Iterator. This is MUCH faster on many types of list
            int additionalItemsCount = additionalItems.Count;
            for (int i = 0; i < additionalItemsCount; i++)
            {
                list.Add(additionalItems[i]);
            }

            // RETURN: Additional Items added
            return additionalItemsCount;
        }

        #endregion // IList<T> Extensions: Private Implementation




        #region Code to Re-Write and/or Complete

        //public static List<TElement> Union<TElement>(this IList<TElement> list1, IList<TElement> list2, bool returnNullListIfEmpty = false)
        //{
        //    // STEP 1: Use default Equality Comparer
        //        IEqualityComparer<TElement> comparer = EqualityComparer<TElement>.Default;

        //    // RETURN: List Union
        //    return Union<TElement>(list1, list2, comparer, returnNullListIfEmpty);
        //}


        ///// <summary>
        ///// Return a new list, which is the union of two existing ILists, using the specified EqualityComparer. The existing lists may each (or both) be null.
        ///// </summary>
        ///// <typeparam name="TElement"></typeparam>
        ///// <param name="list1"></param>
        ///// <param name="list2"></param>
        ///// <param name="comparer"></param>
        ///// <param name="returnNullListIfEmpty"></param>
        ///// <returns></returns>
        //public static List<TElement> Union<TElement>(this IList<TElement> list1, IList<TElement> list2, IEqualityComparer<TElement> comparer, bool returnNullListIfEmpty = false)
        //{
        //    // STEP 2: Take shortcuts if possible
        //        int combinedCount = list1.ListCount() + list2.ListCount();
        //        if (combinedCount == 0)
        //        {
        //            return (returnNullListIfEmpty) 
        //                ? null 
        //                : new List<TElement>();
        //        }

        //    // STEP 3: Calculate Additional Capacity for result list
        //        #region Deleted Code (Alternative)
        //        //int resultCapacity = (allocateAdditionalListCapacity < 0)
        //        //                        // We have been told to use a variable additional capacity
        //        //                        ? combinedCount + (
        //        //                                (allocateAdditionalListCapacity < -1)
        //        //                                                    // Caller has specified a fraction of the combined list size
        //        //                                                    ? Math.Max(50, combinedCount / Math.Abs(allocateAdditionalListCapacity))

        //        //                                                    // Caller wants to use a dynamic default
        //        //                                                    : Math.Max(50, combinedCount / 10)                          
        //        //                            )

        //        //                        // We have been told to use a fixed additional capacity, which may be zero
        //        //                        : combinedCount + allocateAdditionalListCapacity;
        //        #endregion // Deleted Code (Alternative)

        //    // STEP 4: Create the result list
        //        // Caller Does not care about list capacity. Use built-in methods for most efficient list 
        //        if (list1.IsEmptyList())
        //        {
        //            // List2 must have some items
        //            var result = new List<TElement>();
        //            result.Union()
        //        }
        //        else if (list2.IsEmptyList())
        //        {

        //        }
        //        else
        //        {
        //            // both lists contain items

        //        }




        //    if (list1 == null)
        //    {
        //        return (list2 == null) ?
        //            null :
        //            new List<TElement>(list2);
        //    }

        //    if (list2 == null)
        //        return new List<TElement>(list1);

        //    return new List<TElement>(list1.Union<TElement>(list2, comparer));
        //}

        #endregion // Code to Re-Write and/or Complete


        #endregion // IList<T> Extensions





        #region IEnumerable Extensions

        // TODO: Re-Write all of these for IList

        public static List<TElement> Union<TElement>(IEnumerable<TElement> set1, IEnumerable<TElement> set2)
        {
            if (set1 == null)
            {
                return (set2 == null) ? 
                    null : 
                    new List<TElement>(set2);
            }

            if (set2 == null)
                return new List<TElement>(set1);

            return new List<TElement>(set1.Union<TElement>(set2));
        }

        public static List<TElement> Union<TElement>(IEnumerable<TElement> set1, IEnumerable<TElement> set2, IEqualityComparer<TElement> comparer )
        {
            if (comparer == null)
                throw new ArgumentNullException("comparer");

            if (set1 == null)
            {
                return (set2 == null) ?
                    null :
                    new List<TElement>(set2);
            }

            if (set2 == null)
                return new List<TElement>(set1);

            return new List<TElement>(set1.Union<TElement>(set2, comparer));
        }


        public static List<TElement> Intersect<TElement>(IEnumerable<TElement> set1, IEnumerable<TElement> set2)
        {
            if ((set1 == null) && (set2 == null))
                return null;

            if ((set1 == null) || (set2 == null))
                return new List<TElement>();

            return new List<TElement>(set1.Intersect<TElement>(set2));
        }

        public static List<TElement> Intersect<TElement>(IEnumerable<TElement> set1, IEnumerable<TElement> set2, IEqualityComparer<TElement> comparer)
        {
            if (comparer == null)
                throw new ArgumentNullException("comparer");

            if ((set1 == null) && (set2 == null))
                return null;

            if ((set1 == null) || (set2 == null))
                return new List<TElement>();

            return new List<TElement>(set1.Intersect<TElement>(set2, comparer));
        }

        #endregion // IEnumerable Extensions





    }


    /// <summary>
    /// Static List/IList utility methods, which operate independently of an IList 
    /// reference (e.g. methods that instantiate lists)
    /// </summary>
    public static class ListEx
    {
        /// <summary>
        /// Returns TRUE if the specified list reference is NULL or its count is zero.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static bool IsEmpty<TElement>(IList<TElement> list)
        {
            return ((list == null) || list.Count == 0);
        }


        /// <summary>
        /// Returns the number of items in the list, allowing for null references (i.e. if called 
        /// on a Null list, will return zero)
        /// </summary>
        /// <typeparam name="TElement"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static int Count<TElement>(IList<TElement> list)
        {
            if (list == null)
                return 0;

            return list.Count;
        }


        /// <summary>
        /// Adds the specified item to an IList implementation, creating the list if required (i.e. 
        /// if the existing list reference is null)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <param name="item"></param>
        /// <param name="addEmptyItems"></param>
        /// <returns></returns>
        public static TItem Add<TList, TItem>(ref TList list, TItem item)
            where TList : class, IList<TItem>, new()
        {
            // STEP 1: Ensure the list is created
                if (list == null)
                {
                    list = new TList();
                }

            // STEP 2: Ensure the list can be added to
                if (list.IsReadOnly)
                {
                    throw new InvalidOperationException(String.Format("Utility Extension IList.Add(ref list, item) was called on a fixed-sized list of type {0}. Cannot append items to the list!", list.GetType().Name));
                }

            // STEP 3: Add the specified item
                list.Add(item);

            // RETURN: A reference to the created item (for chaining methods)
                return item;
        }


        /// <summary>
        /// Adds the specified item to an IList implementation, creating the list if required (i.e. 
        /// if the existing list reference is null)
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <param name="item"></param>
        /// <param name="addEmptyItems"></param>
        /// <returns></returns>
        public static TItem Add<TList, TItem>(ref TList list, TItem item, bool addNullItems)
            where TList : class, IList<TItem>, new()
            where TItem : class
        {
            // STEP 1: ABORT if nothing to do
                if (item == null && !addNullItems)
                {
                    return null;
                }

            // STEP 2: Ensure the list is created
                if (list == null)
                {
                    list = new TList();
                }

            // STEP 3: Ensure the list can be added to
                if (list.IsReadOnly)
                {
                    throw new InvalidOperationException(String.Format("Utility Extension IList.Add(ref list, item) was called on a fixed-sized list of type {0}. Cannot append items to the list!", list.GetType().Name));
                }

            // STEP 4: Add the specified item
                list.Add(item);

            // RETURN: A reference to the created item (for chaining methods)
            return item;
        }
    }
}
