using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace Resolv.WPF
{
    public static class TreeExtensions
    {

        private enum WpfTreeType : int
        {
            VisualTree = 1,
            LogicalTree = 2
        }


        #region Get or Find Parent(s)

        /// <summary>
        /// This method is an alternative to WPF's
        /// <see cref="VisualTreeHelper.GetParent"/> method, which also
        /// supports content elements. Keep in mind that for content element,
        /// this method falls back to the logical tree of the element!
        /// </summary>
        /// <param name="child">The item to be processed.</param>
        /// <returns>The submitted item's parent, if available. Otherwise
        /// null.</returns>
        public static DependencyObject GetVisualParentObject(this DependencyObject child)
        {
            return GetParentObject(child, WpfTreeType.VisualTree);
        }



        /// <summary>
        /// This method is an alternative to WPF's
        /// <see cref="VisualTreeHelper.GetParent"/> method, which also
        /// supports content elements. Keep in mind that for content element,
        /// this method falls back to the logical tree of the element!
        /// </summary>
        /// <param name="child">The item to be processed.</param>
        /// <returns>The submitted item's parent, if available. Otherwise
        /// null.</returns>
        public static DependencyObject GetLogicalParentObject(this DependencyObject child)
        {
            return GetParentObject(child, WpfTreeType.LogicalTree);
        }



        private static DependencyObject GetParentObject(DependencyObject child, WpfTreeType treeType)
        {
            // STEP 1: Handle null child
                if (child == null) 
                    return null;

            // STEP 2: Handle content elements separately
                ContentElement contentElement = child as ContentElement;
                if (contentElement != null)
                {
                    DependencyObject parent = ContentOperations.GetParent(contentElement);
                    if (parent != null) return parent;

                    FrameworkContentElement fce = contentElement as FrameworkContentElement;
                    return fce != null ? fce.Parent : null;
                }

            // STEP 2: Also try searching for parent in framework elements (such as DockPanel, etc)
                FrameworkElement frameworkElement = child as FrameworkElement;
                if (frameworkElement != null)
                {
                    DependencyObject parent = frameworkElement.Parent;
                    if (parent != null) return parent;
                }

            // STEP 3: Fall back on visual or logical tree as instructed
                switch (treeType)
                {
                    case WpfTreeType.VisualTree:
                        return VisualTreeHelper.GetParent(child);

                    case WpfTreeType.LogicalTree:
                        return LogicalTreeHelper.GetParent(child);

                    default:
                        throw new ArgumentOutOfRangeException("treeType");
                }
            

        }



        /// <summary>
        /// Finds a parent of a given item on the visual tree.
        /// </summary>
        /// <typeparam name="T">The type of the queried item.</typeparam>
        /// <param name="child">A direct or indirect child of the
        /// queried item.</param>
        /// <returns>The first parent item that matches the submitted
        /// type parameter. If not matching item can be found, a null
        /// reference is being returned.</returns>
        public static T TryFindVisualParent<T>(this DependencyObject child)
            where T : DependencyObject
        {
            return TryFindParent<T>(child, WpfTreeType.VisualTree);
        }


        /// <summary>
        /// Finds a parent of a given item on the logical tree.
        /// </summary>
        /// <typeparam name="T">The type of the queried item.</typeparam>
        /// <param name="child">A direct or indirect child of the
        /// queried item.</param>
        /// <returns>The first parent item that matches the submitted
        /// type parameter. If not matching item can be found, a null
        /// reference is being returned.</returns>
        public static T TryFindLogicalParent<T>(this DependencyObject child)
            where T : DependencyObject
        {
            return TryFindParent<T>(child, WpfTreeType.LogicalTree);
        }


        private static T TryFindParent<T>(DependencyObject child, WpfTreeType treeType)
            where T : DependencyObject
        {
            // STEP 1: Get parent item
            DependencyObject parentObject = GetParentObject(child, treeType);

            //we've reached the end of the tree
            if (parentObject == null)
                return null;

            //check if the parent matches the type we're looking for
            T parent = parentObject as T;
            if (parent != null)
            {
                return parent;
            }

            //use recursion to proceed with next level
            return TryFindParent<T>(parentObject, treeType);
        }


        private static readonly PropertyInfo InheritanceContextProp = typeof(DependencyObject).GetProperty("InheritanceContext", BindingFlags.NonPublic | BindingFlags.Instance);


        /// <summary>
        /// Attempts to find a parent of the specified type by working up the 
        /// visual tree *AND* various other paths (such as content parents and 
        /// InheritanceContexts, which are used by controls such as ListView to 
        /// pick up GridViewColumn templates).
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="child"></param>
        /// <returns></returns>
        public static T TryFindLogicalParentByAllRoutes<T>(this DependencyObject child)
            where T : DependencyObject
        {
            foreach (var parentObject in child.GetLogicalParentsByAllRoutes())
            {
                //we've reached the end of the tree
                if (parentObject == null)
                    return null;

                //check if the parent matches the type we're looking for
                T parent = parentObject as T;
                if (parent != null)
                {
                    return parent;
                }
            }

            // RETURN: FAILURE
            return null;
        }


        /// <summary>
        /// Enumerates all logical parents, following other paths, such as inheritance 
        /// contexts (as used by ListView to GridViewColumn relationships).
        /// </summary>
        /// <param name="child"></param>
        /// <returns></returns>
        public static IEnumerable<DependencyObject> GetLogicalParentsByAllRoutes(this DependencyObject child)
        {
            while (child != null)
            {
                var parent = LogicalTreeHelper.GetParent(child);
                if (parent == null)
                {
                    if (child is FrameworkElement)
                    {
                        parent = VisualTreeHelper.GetParent(child);
                    }
                    if (parent == null && child is ContentElement)
                    {
                        parent = ContentOperations.GetParent((ContentElement)child);
                    }
                    if (parent == null)
                    {
                        parent = InheritanceContextProp.GetValue(child, null) as DependencyObject;
                    }
                }
                child = parent;
                yield return parent;
            }
        }


        #endregion // Get or Find Parent(s)





        #region Find Children

        /// <summary>
        /// Analyzes both visual and logical tree in order to find all elements of a given
        /// type that are descendants of the <paramref name="source"/> item.
        /// </summary>
        /// <typeparam name="T">The type of the queried items.</typeparam>
        /// <param name="source">The root element that marks the source of the search. If the
        /// source is already of the requested type, it will not be included in the result.</param>
        /// <returns>All descendants of <paramref name="source"/> that match the requested type.</returns>
        public static IEnumerable<T> FindChildren<T>(this DependencyObject source) where T : DependencyObject
        {
            if (source != null)
            {
                var childs = GetChildObjects(source);
                foreach (DependencyObject child in childs)
                {
                    //analyze if children match the requested type
                    if (child != null && child is T)
                    {
                        yield return (T)child;
                    }

                    //recurse tree
                    foreach (T descendant in FindChildren<T>(child))
                    {
                        yield return descendant;
                    }
                }
            }
        }



        /// <summary>
        /// This method is an alternative to WPF's
        /// <see cref="VisualTreeHelper.GetChild"/> method, which also
        /// supports content elements. Keep in mind that for content elements,
        /// this method falls back to the logical tree of the element.
        /// </summary>
        /// <param name="parent">The item to be processed.</param>
        /// <returns>The submitted item's child elements, if available.</returns>
        public static IEnumerable<DependencyObject> GetChildObjects(this DependencyObject parent)
        {
            if (parent == null) yield break;

            if (parent is ContentElement || parent is FrameworkElement)
            {
                //use the logical tree for content / framework elements
                foreach (object obj in System.Windows.LogicalTreeHelper.GetChildren(parent))
                {
                    var depObj = obj as DependencyObject;
                    if (depObj != null) yield return (DependencyObject)obj;
                }
            }
            else
            {
                //use the visual tree per default
                int count = VisualTreeHelper.GetChildrenCount(parent);
                for (int i = 0; i < count; i++)
                {
                    yield return VisualTreeHelper.GetChild(parent, i);
                }
            }
        }


        #endregion // Find Children


    }
}
