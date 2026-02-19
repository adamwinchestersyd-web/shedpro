using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace Resolv.WPF
{
    public static class Extensions
    {
        /// <summary>
        /// Performs the rotate transformation on a specified Rect, returning a rotated 
        /// version of the Rect. NOTE that this only works accurately when rotation angle 
        /// is a multiple of 90 degrees.
        /// </summary>
        /// <param name="transform"></param>
        /// <param name="rect"></param>
        /// <returns></returns>
        public static Rect Transform(this RotateTransform transform, Rect rect)
        {
            Point topLeft = transform.Transform(rect.TopLeft);
            Point bottomRight = transform.Transform(rect.BottomRight);

            return new Rect(topLeft, bottomRight);
        }


        #region find from point

        /// <summary>
        /// Tries to locate a given item within the visual tree,
        /// starting with the dependency object at a given position. 
        /// </summary>
        /// <typeparam name="T">The type of the element to be found
        /// on the visual tree of the element at the given location.</typeparam>
        /// <param name="reference">The main element which is used to perform
        /// hit testing.</param>
        /// <param name="point">The position to be evaluated on the origin.</param>
        public static T TryFindFromPoint<T>(UIElement reference, Point point)
            where T : DependencyObject
        {
            DependencyObject element = reference.InputHitTest(point) as DependencyObject;

            if (element == null) return null;
            else if (element is T) return (T)element;
            else return element.TryFindVisualParent<T>();
        }

        #endregion



        #region FindDependencyObjectUpTree

        //TODO: Check if we need to modify this so it searches both logic AND visual tree
        /// <summary>
        /// FindDependencyObjectUpDtream
        /// </summary>
        /// <param name="child"></param>
        /// <param name="name"></param>
        /// <returns></returns>
        public static DependencyObject FindDependencyObjectUpLogicalTree(this DependencyObject child, string name)
        {
            // Get parent item
            DependencyObject parentObject = System.Windows.LogicalTreeHelper.GetParent(child);

            // We've reached the "top" of the tree
            if (parentObject == null) return null;

            // TODO: For now I have made ValueEditorController inherit from FrameWorkElement, because 
            //       LogicalTreeHelper.FindLogicalNode doesn't seem to work with x:Name, find out why or if 
            //       there is a way around this.

            /*
             * From Daniel: You would probably need to use the visual tree to pick up elements not derived from 
             * FrameworkElement. See documentation at:
             * http://msdn.microsoft.com/en-us/library/system.windows.frameworkelement%28v=vs.85%29.aspx
             * 
             * Specifically the paragraph that reads:
             * 
             * FrameworkElement extends UIElement and adds the following capabilities:
             * ...
             * The logical tree: The general WPF programming model is often expressed in terms of being a tree of 
             * elements. Support for expressing the tree of elements as a logical tree, and accompanying support 
             * for defining that tree in markup is implemented at the FrameworkElement level. Note however that 
             * FrameworkElement deliberately does not define a content model, and leaves that responsibility to 
             * derived classes. For more information, see Element Tree.
             */

            // Check if the parent has the wanted ValueEditorController as a child
            var dependencyObject = System.Windows.LogicalTreeHelper.FindLogicalNode(parentObject, name);
            if (dependencyObject != null)
            {
                return dependencyObject;
            }
            else
            {
                // Use recursion to proceed with next level
                return FindDependencyObjectUpLogicalTree(parentObject, name);
            }
        }

        #endregion


        /// <summary>
        /// Converts a string to a literal safe to use in XAML markup, replacing angle brackets, ampersands 
        /// and quotes with Xaml/XML/HTML encoded equivalents.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string XamlEncode(this string input)
        {
            string result = input.Replace(">", "&gt;");
            result = result.Replace("<", "&lt;");
            result = result.Replace("&", "&amp;");
            result = result.Replace("\"", "&quot;");

            return result;
        }
    }
}
