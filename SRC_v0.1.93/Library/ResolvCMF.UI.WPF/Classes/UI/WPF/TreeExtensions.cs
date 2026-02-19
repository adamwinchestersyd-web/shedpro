using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Resolv.WPF;

namespace Resolv.CMF.UI.WPF
{
    /// <summary>
    /// Helper methods for UI-related tasks.
    /// </summary>
    public static class TreeExtensions
    {
        /// <summary>
        /// Analyzes both visual and logical tree in order to find all elements of a given
        /// type that are descendants of the <paramref name="source"/> item.
        /// </summary>
        /// <param name="source">The root element that marks the source of the search. If the
        /// source is already of the requested type, it will not be included in the result.</param>
        /// <returns>All descendants of <paramref name="source"/> that match the requested type.</returns>
        public static IEnumerable<IPropertyValueDisplay> FindChildPropertyControls(this DependencyObject source)
        {
            if (source != null)
            {
                var children = source.GetChildObjects();
                foreach (DependencyObject child in children)
                {
                    //analyze if children match the requested type
                    if (child != null && child is IPropertyValueDisplay)
                    {
                        yield return child as IPropertyValueDisplay;
                    }

                    //recurse tree
                    foreach (IPropertyValueDisplay descendant in FindChildPropertyControls(child))
                    {
                        yield return descendant;
                    }
                }
            }
        }
    }
}

