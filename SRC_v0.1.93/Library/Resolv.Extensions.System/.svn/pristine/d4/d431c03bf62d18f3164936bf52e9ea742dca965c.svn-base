using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System
{
    #region Supporting Types

    #region Supporting Delegates

    /// <summary>
    /// Delegate for performing intersection (copy/intersect of instance properties)
    /// </summary>
    /// <param name="target"></param>
    /// <param name="objectB"></param>
    public delegate void IntersectionImplementation<T>(T target, T objectB)
        where T : class, IIntersectable<T>;

    /// <summary>
    /// Delegate for performing validation of second object for "intersection". 
    /// Intended to be used with an instance method on the "first" object to be 
    /// intersected.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="objectB"></param>
    /// <returns></returns>
    public delegate bool IntersectionValidator<T>(T objectB)
        where T : class, IIntersectable<T>;

    #endregion Supporting Delegates


    /// <summary>
    /// Static methods for working with IIntersectable objects
    /// </summary>
    public static class IntersectableObject
    {
        public static T Intersect<T>(T objectA, T objectB) 
            where T : class, IIntersectable<T>
        {
            if (objectB != null)
                return objectB.Intersect(objectA);

            if (objectA != null)
                return objectA.Intersect(null);

            return null;
        }


        /// <summary>
        /// Perform an intersection of two IIntersectable objects, calling specified delegates to 
        /// perform the actual work of validating arguments and calculating the intersection 
        /// of the objects.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="objectA"></param>
        /// <param name="objectAIntersector"></param>
        /// <param name="objectAValidator"></param>
        /// <param name="objectB"></param>
        /// <param name="objectBIntersector"></param>
        /// <param name="objectBValidator"></param>
        /// <returns></returns>
        public static T IntersectAs<T>(T objectA, IntersectionImplementation<T> objectAIntersector, IntersectionValidator<T> objectAValidator, T objectB, IntersectionImplementation<T> objectBIntersector, IntersectionValidator<T> objectBValidator)
            where T : class, IIntersectable<T>
        {
            // STEP 1: Check Arguments + ABORT if both sides are NULL
                if (objectA == null && objectB == null)
                    return null;

            // STEP 2: If one of the objects is null, simply return a copy of the non-null object
                if (objectA == null)
                    return Converters.CastTo<T>(objectB.Copy(CopyDepth.InstanceAndPropertiesAndChildren));
                if (objectB == null)
                    return Converters.CastTo<T>(objectA.Copy(CopyDepth.InstanceAndPropertiesAndChildren));

            // STEP 3: Perform intersection, using most appropriate implementation of 
            //         DoIntersect
                // 3a) Determine whether this policy, and other policy are type 
                //     compatible
                    Type objectAType = objectA.GetType();
                    Type objectBType = objectB.GetType();

                // 3b) Use this policy's DoIntersect implementation if this is a 
                //     subclass, or the same class, as the other policy
                    if ((objectAType == objectBType) || objectAType.IsSubclassOf(objectBType))
                    {
                        // Use the Merge method in the more specific class
                        return IntersectAs(objectA, objectAIntersector, objectAValidator, objectB);
                    }

                // 3c) Use the other policy's DoIntersect implementation if it 
                //     is derived from this class.
                    if (objectBType.IsSubclassOf(objectAType))
                    {
                        // Use the Merge method in the more specific class
                        return IntersectAs(objectB, objectBIntersector, objectBValidator, objectA);
                    }

            // STEP 4: THROW exception if this policy and the specified policy cannot be intersected
                throw new ArgumentException(
                    String.Format(
                        "Cannot intersect PropertyValuePolicies that are not related through inheritence. {0} is not a {1} (or vice-versa).",
                        objectAType.Name,
                        objectBType.Name
                        )
                    , "objectB"
                    );
        }


        private static T IntersectAs<T>(T objectA, IntersectionImplementation<T> objectAIntersector, IntersectionValidator<T> objectAValidator, T objectB)
            where T : class, IIntersectable<T>
        {
            // STEP 1: Validate the second object - ensuring it can be validated with the first
                if (!objectAValidator(objectB))
                {
                    throw new InvalidOperationException("Cannot intersect objects. The ValidateIntersectionObject implementation for this class returned false.");
                }

            // STEP 2: Perform intersection, using ObjectA's intersector implementation
                var result = Converters.CastTo<T>(objectA.Copy(CopyDepth.Instance));

                objectAIntersector(result, objectB);
            
            // RETURN: Result of intersection
            return result;
        }

    }

    #endregion // Supporting Types



    public abstract class IntersectableObject<T> : CopyableObject<T>, IIntersectable<T>
        where T : IntersectableObject<T>
    {

        /// <summary>
        /// Checks the specified object to ensure it can be intersected with the current object. Throws an exception if not.
        /// </summary>
        /// <param name="objectB"></param>
        /// <returns></returns>
        protected abstract bool DoValidateIntersectionObject(T objectB);


        protected abstract void DoFillIntersectInstance(T target, T objectB);



        #region Implementation of IIntersectable

        public TResult IntersectAs<TResult>(TResult objectB)
            where TResult : T, IIntersectable<TResult>
        {
            return IntersectableObject.IntersectAs<TResult>(this as TResult, this.DoFillIntersectInstance,
                                                   this.DoValidateIntersectionObject, objectB,
                                                   objectB.DoFillIntersectInstance, objectB.DoValidateIntersectionObject);
        }

        public T Intersect(T objectB)
        {
            return this.IntersectAs<T>(objectB);
        }


        public static T Intersect(T objectA, T objectB)
        {
            return IntersectableObject.Intersect(objectA, objectB);
        } 

        #endregion
    }
}
