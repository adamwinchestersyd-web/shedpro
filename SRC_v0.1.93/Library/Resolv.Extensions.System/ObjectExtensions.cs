using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resolv.Extensions.System
{
    /// <summary>
    /// General extension methods designed to work on a wide range of objects (generally 
    /// these methods work on ALL objects and are extension methods to the base 
    /// object type)
    /// </summary>
    public static class ObjectExtensions
    {
        /// <summary>
        /// Equality test for unbounded generics. 
        /// <para>Usage: 
        /// 
        /// void SomeMethod(TObject myObject) {
        ///     if (myObject.EqualsDefaultValue(myObject)) {
        ///         throw new ArgumentException(nameof(myObject), "A value must be supplied");
        ///     }
        /// }
        /// </para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool EqualsDefaultValue<T>(this T value)
        {
            return EqualityComparer<T>.Default.Equals(value, default(T));
        }

        /// <summary>
        /// Performs an equality test on any unbounded generic type, using the 
        /// default equality comparer for the type
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="other"></param>
        /// <returns></returns>
        public static bool GenericEquals<T>(this T value, T other)
        {
            return EqualityComparer<T>.Default.Equals(value, other);
        }

        /// <summary>
        /// Performs an equality test on a nullable unbounded generic type, using 
        /// the default equality comparer for the value type wrapped by the 
        /// nullable
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="value"></param>
        /// <param name="other"></param>
        /// <returns></returns>
        public static bool GenericEquals<T>(this T? value, T? other)
            where T : struct
        {
            if (value == null && other == null)
            {
                return true;
            }

            if (value == null || other == null)
            {
                return false;
            }

            return EqualityComparer<T>.Default.Equals(value.Value, other.Value);
        }



        #region ThrowIfNull/ThrowIfEmpty

        /// <summary>
        /// Throw an ArgumentNullException if the target is null, with the specified parameter name and exception message
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="target"></param>
        /// <param name="parameterName"></param>
        /// <param name="exceptionMessageTemplate"></param>
        /// <param name="exceptionMessageTemplateArgs"></param>
        public static void ThrowIfNullWith<T>(this T target, string parameterName, string exceptionMessageTemplate, params object[] exceptionMessageTemplateArgs)
            where T : class
        {
            if (target != null)
            {
                return;
            }

            throw Ex.ArgumentNull(parameterName, exceptionMessageTemplate, exceptionMessageTemplateArgs);
        }


        /// <summary>
        /// Throw an ArgumentNullException if the target is null, with the specified parameter name and exception message
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="target"></param>
        /// <param name="parameterName"></param>
        /// <param name="exceptionMessageTemplate"></param>
        /// <param name="exceptionMessageTemplateArgs"></param>
        public static void ThrowIfNullWith<T>(this T? target, string parameterName, string exceptionMessageTemplate, params object[] exceptionMessageTemplateArgs)
            where T : struct
        {
            if (target != null)
            {
                return;
            }

            throw Ex.ArgumentNull(parameterName, exceptionMessageTemplate, exceptionMessageTemplateArgs);
        }



        /// <summary>
        /// Throw an ArgumentNullException if the target value is "empty" (i.e. it is equal to the default value for the type). The exception 
        /// is raised with the specified parameter name and exception message
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="target"></param>
        /// <param name="parameterName"></param>
        /// <param name="exceptionMessageTemplate"></param>
        /// <param name="exceptionMessageTemplateArgs"></param>
        public static void ThrowIfEmptyWith<T>(this T target, string parameterName, string exceptionMessageTemplate = null, params object[] exceptionMessageTemplateArgs)
        {
            // STEP 1: Check if target is "empty"
                if (!EqualsDefaultValue<T>(target))
                {
                    return;
                }

            // TODO: Raise an ArgumentException instead
            throw Ex.ArgumentNull(parameterName, exceptionMessageTemplate, exceptionMessageTemplateArgs);
        }

        #endregion // ThrowIfNull/ThrowIfEmpty



        // --------------------------------------------------------------------------------


        #region nullable.ThrowIfNull(...)

        /// <summary>
        /// Throw an ArgumentNullException if the target is null, with a descriptive exception message 
        /// containing details of the object type and the method or property where the exception originated
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TOwnerObject"></typeparam>
        /// <param name="target"></param>
        /// <param name="owner"></param>
        /// <param name="ownerMethodOrPropertyName"></param>
        public static void ThrowIfNull<T, TOwnerObject>(this T? target, TOwnerObject owner, string ownerMethodOrPropertyName)
            where T : struct
        {
            if (target != null)
            {
                return;
            }

            throw Ex.ArgumentNull<TOwnerObject>(owner, ownerMethodOrPropertyName);
        }


        /// <summary>
        /// Throw an ArgumentNullException if the target is null, with a descriptive exception message 
        /// containing details of the object type and the method or property where the exception originated
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="target"></param>
        /// <param name="ownerObjectType"></param>
        /// <param name="ownerMethodOrPropertyName"></param>
        public static void ThrowIfNull<T>(this T? target, Type ownerObjectType, string ownerMethodOrPropertyName)
            where T : struct
        {
            if (target != null)
            {
                return;
            }

            throw Ex.ArgumentNull(ownerObjectType, ownerMethodOrPropertyName);
        }


        /// <summary>
        /// Throw an ArgumentNullException if the target is null, with a descriptive exception message 
        /// containing details of the object type, the method and which of its parameters caused the exception
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TOwnerObject"></typeparam>
        /// <param name="target"></param>
        /// <param name="owner"></param>
        /// <param name="ownerMethodOrPropertyName"></param>
        /// <param name="parameterName"></param>
        public static void ThrowIfNull<T, TOwnerObject>(this T? target, TOwnerObject owner, string ownerMethodOrPropertyName, string parameterName)
            where T : struct
        {
            if (target != null)
            {
                return;
            }

            throw Ex.ArgumentNull<TOwnerObject>(owner, ownerMethodOrPropertyName, parameterName);
        }

        /// <summary>
        /// Throw an ArgumentNullException if the target is null, with a descriptive exception message 
        /// containing details of the object type, the method and which of its parameters caused the exception
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="target"></param>
        /// <param name="ownerObjectType"></param>
        /// <param name="ownerMethodOrPropertyName"></param>
        /// <param name="parameterName"></param>
        public static void ThrowIfNull<T>(this T? target, Type ownerObjectType, string ownerMethodOrPropertyName, string parameterName)
            where T : struct
        {
            if (target != null)
            {
                return;
            }

            throw Ex.ArgumentNull(ownerObjectType, ownerMethodOrPropertyName, parameterName);
        }


        #endregion // nullable.ThrowIfNull(...)


        // --------------------------------------------------------------------------------


        #region object.ThrowIfNull(...)

        /// <summary>
        /// Throw an ArgumentNullException if the target is null, with a descriptive exception message 
        /// containing details of the object type and the method or property where the exception originated
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TOwnerObject"></typeparam>
        /// <param name="target"></param>
        /// <param name="owner"></param>
        /// <param name="ownerMethodOrPropertyName"></param>
        public static void ThrowIfNull<T, TOwnerObject>(this T target, TOwnerObject owner, string ownerMethodOrPropertyName)
            where T : class
        {
            if (target != null)
            {
                return;
            }

            throw Ex.ArgumentNull<TOwnerObject>(owner, ownerMethodOrPropertyName);
        }


        /// <summary>
        /// Throw an ArgumentNullException if the target is null, with a descriptive exception message 
        /// containing details of the object type and the method or property where the exception originated
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="target"></param>
        /// <param name="ownerObjectType"></param>
        /// <param name="ownerMethodOrPropertyName"></param>
        public static void ThrowIfNull<T>(this T target, Type ownerObjectType, string ownerMethodOrPropertyName)
            where T : class
        {
            if (target != null)
            {
                return;
            }

            throw Ex.ArgumentNull(ownerObjectType, ownerMethodOrPropertyName);
        }


        /// <summary>
        /// Throw an ArgumentNullException if the target is null, with a descriptive exception message 
        /// containing details of the object type, the method and which of its parameters caused the exception
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="TOwnerObject"></typeparam>
        /// <param name="target"></param>
        /// <param name="owner"></param>
        /// <param name="ownerMethodOrPropertyName"></param>
        /// <param name="parameterName"></param>
        public static void ThrowIfNull<T, TOwnerObject>(this T target, TOwnerObject owner, string ownerMethodOrPropertyName, string parameterName)
            where T : class
        {
            if (target != null)
            {
                return;
            }

            throw Ex.ArgumentNull<TOwnerObject>(owner, ownerMethodOrPropertyName, parameterName);
        }

        /// <summary>
        /// Throw an ArgumentNullException if the target is null, with a descriptive exception message 
        /// containing details of the object type, the method and which of its parameters caused the exception
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="target"></param>
        /// <param name="ownerObjectType"></param>
        /// <param name="ownerMethodOrPropertyName"></param>
        /// <param name="parameterName"></param>
        public static void ThrowIfNull<T>(this T target, Type ownerObjectType, string ownerMethodOrPropertyName, string parameterName)
            where T : class
        {
            if (target != null)
            {
                return;
            }

            throw Ex.ArgumentNull(ownerObjectType, ownerMethodOrPropertyName, parameterName);
        }

        #endregion // object.ThrowIfNull(...)
    }




    /// <summary>
    /// General utility methods designed to work on a wide range of objects (generally 
    /// these methods work on any type of object).
    /// </summary>
    public static class Obj
    {
        /// <summary>
        /// Applies the specified value to a field and returns TRUE if the value is non-null
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="field"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool TrySetRequiredValue<T>(ref T field, T value)
            where T : class
        {
            if (value == null)
            {
                return false;
            }

            field = value;
            return true;
        }


        public static void SetRequiredProperty<T, TOwnerObject>(ref T field, T value, TOwnerObject owner, string propertyName)
            where T : class
        {
            // STEP 1: Attempt to set the value
                if (TrySetRequiredValue<T>(ref field, value))
                {
                    return;
                }

            // STEP 2: Throw an ArgumentNullException
                throw Ex.ArgumentNull<TOwnerObject>(owner, propertyName);
        }

        public static void SetRequiredProperty<T, TOwnerObject>(ref T field, T value, string exceptionMessageTemplate, params object[] exceptionMessageArgs)
            where T : class
        {
            // STEP 1: Attempt to set the value
                if (TrySetRequiredValue<T>(ref field, value))
                {
                    return;
                }

            // STEP 2: Throw an ArgumentNullException
                throw new ArgumentNullException(exceptionMessageTemplate.FormatUsing(exceptionMessageArgs), (Exception)null);
        }

        // TODO: Create bool UpdateValue<T>(ref T field, T value) method
        //       Method would do nothing if value == field, or would assign vaoue to field and return TRUE if value differed.

        // TODO: Create bool UpdateValue<T>(ref T field, T value, ValueValidator[] rules) method
        //       Method would do nothing if value == field, or would assign vaoue to field and return TRUE if value differed.
        //       ValueValidator would be a delegate in the form:
        //          void ValueValidator<T>(T value, ValueValidatorArgs args)
        //       ValidationExceptionArgs would be a base class whose derivatives would carry specific arguments to be fed to the validator as well as some context info (parameterName, ownerType, ownerPropertyName etc)
        //
        //       e.g. static void NotNull<T>(T value, ValueValidatorArgs args) ...
        


        public static bool TryDispose(object obj, bool catchExceptions = true)
        {
            IDisposable objDisposable = obj as IDisposable;
            if (objDisposable == null)
            {
                return false;
            }

            return TryDispose(objDisposable, catchExceptions);
        }


        public static bool TryDispose(IDisposable objDisposable, bool catchExceptions = true)
        {
            bool result = false;
            try
            {
                objDisposable.Dispose();
                result = true;
            }
            catch (Exception ex)
            {
                if (!catchExceptions)
                {
                    throw;
                }

                // Swallow exception. TODO: Consider allowing a callback
            }

            return result;
        }

    }
}
