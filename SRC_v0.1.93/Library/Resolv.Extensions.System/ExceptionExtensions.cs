using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resolv.Extensions.System
{
    public static class ExceptionExtensions
    {
        #region Diagnostic Helpers: Full Exception Message Chain

        /// <summary>
        /// Returns the message from the specified exception, plus any nested inner exceptions
        /// </summary>
        /// <param name="ex"></param>
        /// <returns></returns>
        public static string GetFullMessage(this Exception ex, int maxRecurseCount = 32)
        {
            // STEP 1: Validate Args
                if (ex == null)
                {
                    return "(ERROR: Unable to get Exception detail. Null Exception passed to ExceptionExtensions.GetFullMessage)";
                }

            // STEP 2: Include base exception message
                StringBuilder result = new StringBuilder(ex.Message);

            // STEP 3: Recursively append all inner exception messages
                AppendInnerMessages(result, ex, 0, maxRecurseCount);

            // RETURN: Chain of exception messages, separated by <-- delimiter
            return result.ToString();
        }


        private static int AppendInnerMessages(StringBuilder result, Exception ex, int recurseCount, int maxRecurseCount)
        {
            // STEP 1: RETURN recursion depth reached if nothing to do
                if (ex.InnerException == null)
                {
                    return recurseCount;
                }

            // STEP 2: ABORT and RETURN recursion depth if we have recursed the maximum allowed depth
                if (recurseCount >= maxRecurseCount)
                {
                    // There is an inner exception (otherwise we would have aborted earlier). Indicate this with elipsis
                    result.Append(" ... (additional nested exceptions omitted)");
                    return recurseCount;
                }
            // STEP 3: Append details of inner exception
                result.Append(" <-- ");
                result.Append(ex.InnerException.Message);

            // STEP 4: RECURSE into InnerException and continue appending messages up to the maximum depth
            return AppendInnerMessages(result, ex.InnerException, recurseCount + 1, maxRecurseCount);
        }

        #endregion // Diagnostic Helpers: Full Exception Message Chain


        public static void Throw<TException>(this TException exception)
            where TException : Exception
        {
            if (exception == null)
            {
                throw new NullReferenceException(
                    "Null exception was passed to .Throw() extension. This exception is the result of an unknown exception that the caller was attempting to throw. See the call stack for more detail."
                );
            }
            throw exception;
        }
    }

    /// <summary>
    /// Exception Helper Methods that operate without an Exception instance
    /// </summary>
    public static class Ex
    {

        //public static void ThrowNotImplemented(this object ownerObject, string ownerMethodOrPropertyName, string messageAdditionalDescription = null)
        //{
        //    NotImplementedException exception = NotImplemented(ownerObject, ownerMethodOrPropertyName, messageAdditionalDescription);
        //    throw exception;
        //}


        /// <summary>
        /// Throw a Not Implemented Exception with useful details in the message
        /// </summary>
        /// <typeparam name="TOwnerObject"></typeparam>
        /// <param name="ownerObject">Useful shortcut that avoids calling the non-generic overload of this method with typeof(...) syntax</param>
        /// <param name="ownerMethodOrPropertyName"></param>
        /// <param name="messageAdditionalDescription"></param>
        public static NotImplementedException NotImplemented(this object ownerObject, string ownerMethodOrPropertyName, string messageAdditionalDescription = null)
        {
            ownerObject.ThrowIfNull(typeof(Ex), nameof(NotImplemented), nameof(ownerObject));

            return NotImplemented(ownerObject.GetType(), ownerMethodOrPropertyName, messageAdditionalDescription);
        }

        /// <summary>
        /// Throw a Not Implemented Exception with useful details in the message
        /// </summary>
        /// <param name="ownerType"></param>
        /// <param name="ownerMethodOrPropertyName"></param>
        /// <param name="messageAdditionalDescription"></param>
        public static NotImplementedException NotImplemented(Type ownerType, string ownerMethodOrPropertyName, string messageAdditionalDescription = null)
        {
            if (String.IsNullOrWhiteSpace(ownerMethodOrPropertyName))
            {
                // TODO: Is it possible to derive this from the call stack?
                ownerMethodOrPropertyName = "(Unspecified Member!)";
            }

            string message = String.Format("Type {0}.{1} is not yet implemented!", ownerType.Name, ownerMethodOrPropertyName);
            if (!messageAdditionalDescription.IsNullOrEmpty())
            {
                message = String.Concat(message, " (", messageAdditionalDescription, ")");
            }

            return new NotImplementedException(message);
        }


        /// <summary>
        /// Initialise a new ArgumentNullException.
        /// <para>
        /// Usage:
        /// 
        /// if (myParameter == null) {
        ///     throw Ex.ArgumentNull(this, nameof(this.MethodThatWeAreCallingFrom), nameof(myParameter));
        /// }
        /// </para>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="ownerObject"></param>
        /// <param name="ownerMethodName"></param>
        /// <param name="parameterName"></param>
        /// <returns></returns>
        public static ArgumentNullException ArgumentNull<TOwnerObject>(TOwnerObject ownerObject, string ownerMethodName, string parameterName)
        {
            return ArgumentNull(typeof(TOwnerObject), ownerMethodName, parameterName);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="ownerObjectType"></param>
        /// <param name="ownerMethodName"></param>
        /// <param name="parameterName"></param>
        /// <returns></returns>
        public static ArgumentNullException ArgumentNull(Type ownerObjectType, string ownerMethodName, string parameterName)
        {
            // STEP 1: Get information about caller
                // TODO: It may be worth checking whether ownerObject is "empty" and if it is 
                //       not, then call .GetType on the object (in case this method is called 
                //       using a variable of a type other than the obejct's own type)
                    string ownerTypeName = ownerObjectType != null ? ownerObjectType.Name : "(Unknown Type)";

            // STEP 2: Build Message
                string parameterDescription = String.IsNullOrEmpty(parameterName)
                    ? String.Concat("Parameter \"", parameterName, "\"")
                    : "Unnamed parameter";

                string message;
                if (string.IsNullOrEmpty(ownerMethodName))
                {
                    message = "Parameter {0} in {1} must not be null".FormatUsing(
                        parameterDescription, 
                        ownerTypeName
                    );
                }
                else
                {
                    message = "Parameter {0} in {1}.{2} must not be null".FormatUsing(
                        parameterDescription,
                        ownerTypeName,
                        ownerMethodName
                    );
                }

            // RETURN: Initialised Exception
            return new ArgumentNullException(parameterName, message);
        }



        /// <summary>
        /// Creates an ArgumentNullException for a property setter, applying the class and property name as the "parameter"
        /// </summary>
        /// <typeparam name="TOwnerObject"></typeparam>
        /// <param name="ownerObject"></param>
        /// <param name="ownerPropertyName"></param>
        /// <returns></returns>
        public static ArgumentNullException ArgumentNull<TOwnerObject>(TOwnerObject ownerObject, string ownerPropertyName)
        {
            return ArgumentNull(typeof(TOwnerObject), ownerPropertyName);
        }


        /// <summary>
        /// Creates an ArgumentNullException for a property setter, applying the class and property name as the "parameter"
        /// </summary>
        /// <param name="ownerObjectType"></param>
        /// <param name="ownerPropertyName"></param>
        /// <returns></returns>
        public static ArgumentNullException ArgumentNull(Type ownerObjectType, string ownerPropertyName)
        {
            // STEP 1: Get information about caller
                // TODO: It may be worth checking whether ownerObject is "empty" and if it is 
                //       not, then call .GetType on the object (in case this method is called 
                //       using a variable of a type other than the obejct's own type)
                string ownerTypeName = ownerObjectType != null ? ownerObjectType.Name : "(Unknown Type)";

            // STEP 2: Build Message
                if (string.IsNullOrEmpty(ownerPropertyName))
                {
                    return new ArgumentNullException("Unspecified property in class {0} must not be null".FormatUsing(ownerTypeName), (Exception)null);
                }
                else
                {
                    string propertyName = String.Concat(ownerTypeName, ".", ownerPropertyName);
                    string message = "Property {0} in {1} must not be null".FormatUsing(
                        ownerPropertyName,
                        ownerTypeName
                    );

                    return new ArgumentNullException(propertyName, message);
                }
        }





        /// <summary>
        /// Initialise a new ArgumentNullException
        /// </summary>
        /// <param name="parameterName"></param>
        /// <param name="exceptionMessageTemplate"></param>
        /// <param name="exceptionMessageTemplateArgs"></param>
        /// <returns></returns>
        public static ArgumentNullException ArgumentNull(string parameterName, string exceptionMessageTemplate, params object[] exceptionMessageTemplateArgs)
        {
            string message = exceptionMessageTemplate.FormatUsing(exceptionMessageTemplateArgs);

            if (String.IsNullOrEmpty(parameterName) && String.IsNullOrEmpty(message))
            {
                return new ArgumentNullException();
            }
            else if (String.IsNullOrEmpty(message))
            {
                return new ArgumentNullException(parameterName);
            }

            return new ArgumentNullException(parameterName, message);
        }
    }
}
