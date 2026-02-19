using System;
using System.Linq.Expressions;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.ComponentModel;

namespace Resolv.Extensions.System
{
    public static class TypeExtensions
    {
        /// <summary>
        /// Returns a Default value for the type - functionally equivalent to something 
        /// like default(bool). For reference types null is returned.
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        public static object GetDefaultValue(this Type t)
        {
            if (t.IsValueType && Nullable.GetUnderlyingType(t) == null)
            {
                return Activator.CreateInstance(t);
            }

            return null;
        }



        /// <summary>
        /// <para>Returns the string member name of a method or property reference. Usage requires a 
        /// lambda expression.</para>
        /// <para>Example:</para>
        /// <code>
        /// class Person 
        /// {
        ///     public int Age { get; set; }
        ///     public void IncreaseAge() { this.Age++; }
        /// }
        /// 
        /// Person person = new Person();
        /// Debug.Print(TypeExtensions.GetMemberName(() => person.Age));    // prints "Age"
        /// Debug.Print(TypeExtensions.GetMemberName(() => person.IncreaseAge));   // prints "IncreaseAge"
        /// </code>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="expression"></param>
        /// <returns></returns>
        public static string GetMemberName<T>(Expression<Func<T>> expression)
        {
            return GetMemberName(expression.Body);
        }

        public static string GetMemberName(Expression<Action> expression)
        {
            return GetMemberName(expression.Body);
        }

        public static string GetMemberName<T>()
        {
            return typeof(T).Name;
        }


        private static string GetMemberName(Expression expression)
        {
            switch (expression.NodeType)
            {
                case ExpressionType.MemberAccess:
                    var memberExpression = (MemberExpression)expression;
                    var supername = GetMemberName(memberExpression.Expression);

                    return String.IsNullOrEmpty(supername) 
                        ? memberExpression.Member.Name 
                        : String.Concat(supername, '.', memberExpression.Member.Name);

                case ExpressionType.Call:
                    var callExpression = (MethodCallExpression)expression;
                    return callExpression.Method.Name;

                case ExpressionType.Convert:
                    var unaryExpression = (UnaryExpression)expression;
                    return GetMemberName(unaryExpression.Operand);

                case ExpressionType.Constant:
                case ExpressionType.Parameter:
                    return String.Empty;

                default:
                    throw new ArgumentException("The expression is not a member access or method call expression");
            }
        }


        /// <summary>
        /// Translate short names for generic types from CLR format (e.g. List`1) to 
        /// c# style (e.g. List&lt;string&gt;)
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static string GetGenericTypeName(this Type type)
        {
            // STEP 1: ABORT if nothing to do
                if (!type.IsGenericType)
                {
                    return type.Name;
                }

            // STEP 2: Identify parts of Generic Name
                // 2a) Type Name
                    string genericTypeName = type.GetGenericTypeDefinition().Name;
                    genericTypeName = genericTypeName.Substring(0, genericTypeName.IndexOf('`'));

                // 2b) Type Parameters
                    string genericArgs = string.Join(
                                                separator: ",", 
                                                value: type.GetGenericArguments().Select(ta => GetGenericTypeName(ta)).ToArray()
                                            );

            // RETURN Generic Type Name in the form TypeName<T1,T2,...>
            return genericTypeName + "<" + genericArgs + ">";
        }



        //private static string DumpValuesRecursive(this object target, ObjectDumperOptions options = null, IEnumerable<Type> ignoredTypes = null, IEnumerable<ObjectDumperPropertyReference> ignoredProperties = null )
        //{
        //    return ObjectDumper.Dump(target, options, ignoredTypes, ignoredProperties);
        //}




        #region Object Properties to Dictionary conversion

        // Based on code from: http://www.ablogaboutcoding.com/2017/08/12/converting-object-routevaluedictionary-i-dont-list-properties-mvc-view/


        /// <summary>
        /// Returns a dictionary containing all properties of the source object. Useful for 
        /// converting data objects, or dynamic objects to dictionaries
        /// </summary>
        /// <typeparam name="TDictionary"></typeparam>
        /// <param name="source"></param>
        /// <returns></returns>
        public static TDictionary ToDictionary<TDictionary>(this object source)
            where TDictionary : IDictionary<string, object>, new()
        {
            return source.ToDictionary<TDictionary, object>();
        }

        /// <summary>
        /// Returns a dictionary containing all properties of the source object. Useful for 
        /// converting data objects, or dynamic objects to dictionaries
        /// </summary>
        /// <typeparam name="TDictionary"></typeparam>
        /// <typeparam name="TValue">Type of values the result dictionary will contain</typeparam>
        /// <param name="source"></param>
        /// <returns></returns>
        public static TDictionary ToDictionary<TDictionary, TValue>(this object source)
            where TDictionary : IDictionary<string, TValue>, new()
        {
            // STEP 1: Validate args
                if (source == null)
                {
                    throw new ArgumentNullException(nameof(source));
                }

            // STEP 2: Initialise result
                TDictionary dictionary = new TDictionary();

            // STEP 3: Populate result dictionary by iterating over source properties using reflection
                foreach (PropertyDescriptor property in TypeDescriptor.GetProperties(source))
                {
                    DoAddPropertyToDictionary(source, property, dictionary);
                }

            // RETURN: Dictionary (of the specified type) containing keys that match the 
            //         source object's property names, containing the source object's 
            //         property values
            return dictionary;
        }

        private static void DoAddPropertyToDictionary<T>(object source, PropertyDescriptor property, IDictionary<string, T> dictionary)
        {
            // STEP 1: Get value of specified property of object SOURCE.
                object value = property.GetValue(source);

            // STEP 2: Process value, converting if required
                if (value is DateTime)
                {
                    // NOTE: The original intended use for this code was converting anonymous objects used 
                    //       to hold ASP.Net MVC Route values to a RouteValueDictionary. Presumably this date 
                    //       conversion has something to do with the way dates tend to be written in code 
                    //       using the object { property = somevalue, property2 = someValue2 } syntax.
                    value = string.Format("{0:dd/MM/yyyy}", value);
                }
                else if (!(value is T))
                {
                    // Cannot add value to dictionary
                    return;
                    
                }
                //else if (value != null && typeof(T).Equals(typeof(string)))
                //{
                //    dictionary.Add(property.Name, (T)value.ToString());
                //}

            // STEP 3: Add value to dictionary
                dictionary.Add(property.Name, (T)value);
        }


        #endregion // Object Properties to Dictionary conversion


        /// <summary>
        /// Returns TRUE if the specified Type implements the specified Interface.
        /// 
        /// Usages:
        ///     if (!myObj.GetType().Implements<IFeature>()) ...
        ///     if (!typeof(TGenericTypeParam).Implements<IFeature>()) ...
        /// </summary>
        /// <typeparam name="TInterface"></typeparam>
        /// <param name="type"></param>
        /// <returns></returns>
        public static bool Implements<TInterface>(this Type type) where TInterface : class
        {
            // Code from: https://stackoverflow.com/a/5976618/949129
            Type interfaceType = typeof(TInterface);
            return Implements(type, interfaceType);
        }


        public static bool Implements(this Type type, Type interfaceType)
        {
            // Code from: https://stackoverflow.com/a/5976618/949129
            if (!interfaceType.IsInterface)
                throw new InvalidOperationException("Only interfaces can be implemented.");

            return (interfaceType.IsAssignableFrom(type));
        }


        //public static bool Implements<I>(this Type type, I @interface) where I : class
        //{
        //    // Code from: https://stackoverflow.com/a/1469442/949129

            //    if (((@interface as Type) == null) || !(@interface as Type).IsInterface)
            //    {
            //        throw new ArgumentException("Only interfaces can be 'implemented'.");
            //    }

            //    return (@interface as Type).IsAssignableFrom(type);
            //}

    }
}
