using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System
{
    public static class CopyableObject
    {
        #region Static Helper Methods

        public static Dictionary<TKey, TValue> CopyDictionaryValues<TKey, TValue>(Dictionary<TKey, TValue> source, CopyDepth depth = CopyDepth.InstanceAndPropertiesAndChildren)
            where TValue : class, ICopyable
        {
            if (source == null)
                return null;

            var result = new Dictionary<TKey, TValue>(source.Count);

            foreach (KeyValuePair<TKey, TValue> item in source)
            {
                result.Add(item.Key, (TValue)item.Value.CopyObject(depth));
            }

            return result;
        }

        public static List<TValue> CopyListValues<TValue>(IList<TValue> source, CopyDepth depth = CopyDepth.InstanceAndPropertiesAndChildren)
            where TValue : class, ICopyable
        {
            if (source == null)
                return null;

            var result = new List<TValue>(source.Count);
            foreach (TValue item in source)
            {
                result.Add((TValue)item.CopyObject(depth));
            }

            return result;
        }

        public static List<TValue> CopyListValues<TValue>(IEnumerable<TValue> source, CopyDepth depth = CopyDepth.InstanceAndPropertiesAndChildren)
            where TValue : class, ICopyable
        {
            if (source == null)
                return null;

            var result = new List<TValue>();
            foreach (TValue item in source)
            {
                result.Add((TValue)item.CopyObject(depth));
            }

            return result;
        }


        public static T Copy<T>(T source, CopyDepth depth = CopyDepth.InstanceAndPropertiesAndChildren)
            where T : class, ICopyable<T>
        {
            return (source != null)
                ? source.CopyAs<T>(depth)
                : null;
        }

        #endregion // Static Helper Methods
    }


    public abstract class CopyableObject<T> : ICopyable<T>
        where T : class, ICopyable<T>
    {
        #region ICopyable Implementation

        public ICopyable CopyObject(CopyDepth depth)
        {
            return CopyAs<T>(depth);
        }

        #endregion // ICopyable Implementation


        #region ICopyable<T> Implementation

        public T Copy(CopyDepth depth)
        {
            return CopyAs<T>(depth);
        }

        public TResult CopyAs<TResult>(CopyDepth depth)
            where TResult : class, T
        {
            // STEP 1: Instantiate new copy
                var copy = this.DoNewCopyInstance(depth);
                if (copy == null)
                    throw new Exception("Error during object Copy. DoNewCopyInstance() implementation returned null");

            // STEP 2: Ensure new copy instance is of correct type
                var result = copy as TResult;
                if (result == null)
                    throw new Exception(String.Format("Error during object Copy. DoNewCopyInstance() returned object of an unexpected type. Expecting object derived from {0} but got {1}", typeof(TResult).Name, copy.GetType().Name));

            // STEP 3: Fill new copy instance, if requested
                if (depth == CopyDepth.InstanceAndProperties || depth == CopyDepth.InstanceAndPropertiesAndChildren)
                    this.DoFillCopyInstance(result, depth);
                else if (depth != CopyDepth.Instance)
                    throw new ArgumentException("Invalid value for [copy] depth parameter.");

            // RETURN: A copy of this object
                return result;
        }

        #endregion // ICopyable<T> Implementation



        #region CopyableObject<T> Implementation

        protected abstract T DoNewCopyInstance(CopyDepth depth);

        protected abstract void DoFillCopyInstance(T target, CopyDepth depth);

        #endregion // CopyableObject<T> Implementation


        #region Protected Helper Methods


        /// <summary>
        /// Attempts to cast the provided object to a specified type. Guarantees a non-null result ands throws 
        /// a descriptive exception on failure
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="target"></param>
        /// <returns></returns>
        protected TResult GetFillCopyInstanceAs<TResult>(T target)
            where TResult : class, T
        {
            return Converters.CastTo<TResult>(
                    target,
                    "Unexpected taget type during CMFObjectInitArgs ICMFCopyable Copy operation. Expected {0} but got {1}",
                    ensureNonNull: true
                );
        }

        #endregion
    }
}
