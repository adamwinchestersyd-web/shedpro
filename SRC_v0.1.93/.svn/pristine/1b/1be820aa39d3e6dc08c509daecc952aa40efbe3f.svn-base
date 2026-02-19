using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Markup;

namespace ForeSite.Presentation
{

    public static class SharedResources
    {
        #region MergedDictionaries

        public static readonly DependencyProperty MergedDictionariesProperty =
            DependencyProperty.RegisterAttached("MergedDictionaries",
                typeof(string), typeof(SharedResources),
                new FrameworkPropertyMetadata((string)null,
                    new PropertyChangedCallback(OnMergedDictionariesChanged)));

        public static string GetMergedDictionaries(DependencyObject d)
        {
            return (string)d.GetValue(MergedDictionariesProperty);
        }

        public static void SetMergedDictionaries(DependencyObject d, string value)
        {
            d.SetValue(MergedDictionariesProperty, value);
        }

        private static void OnMergedDictionariesChanged(DependencyObject d,
            DependencyPropertyChangedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.NewValue as string))
            {
                foreach (string dictionaryName in (e.NewValue as string).Split(';'))
                {
                    ResourceDictionary dictionary =
                        GetResourceDictionary(dictionaryName);
                    if (dictionary != null)
                    {
                        if (d is FrameworkElement)
                        {
                            (d as FrameworkElement).Resources
                                .MergedDictionaries.Add(dictionary);
                        }
                        else if (d is FrameworkContentElement)
                        {
                            (d as FrameworkContentElement).Resources
                                .MergedDictionaries.Add(dictionary);
                        }
                    }
                }
            }
        }

        #endregion

        private static ResourceDictionary GetResourceDictionary(string dictionaryName)
        {
            ResourceDictionary result = null;
            if (_sharedDictionaries.ContainsKey(dictionaryName))
            {
                result = _sharedDictionaries[dictionaryName].Target as ResourceDictionary;
            }
            if (result == null)
            {
                string assemblyName = System.IO.Path.GetFileNameWithoutExtension(
                    Assembly.GetExecutingAssembly().ManifestModule.Name);
                result = System.Windows.Application.LoadComponent(new Uri(assemblyName
                    + ";component/Resources/" + dictionaryName + ".xaml",
                    UriKind.Relative)) as ResourceDictionary;
                _sharedDictionaries[dictionaryName] = new WeakReference(result);
            }
            return result;
        }

        private static Dictionary<string, WeakReference> _sharedDictionaries
            = new Dictionary<string, WeakReference>();
    }



    ///// <summary>
    ///// The shared resource dictionary is a specialized resource dictionary
    ///// that loads it content only once. If a second instance with the same source
    ///// is created, it only merges the resources from the cache.
    ///// </summary>
    //public class SharedResourceDictionary : ResourceDictionary
    //{
    //    /// <summary>
    //    /// Internal cache of loaded dictionaries 
    //    /// </summary>
    //    public static readonly Dictionary<Uri, ResourceDictionary> SharedDictionaries = new Dictionary<Uri, ResourceDictionary>();

    //    /// <summary>
    //    /// Local member of the source uri
    //    /// </summary>
    //    private Uri _sourceUri;

    //    /// <summary>
    //    /// Gets or sets the uniform resource identifier (URI) to load resources from.
    //    /// </summary>
    //    public new Uri Source
    //    {
    //        get { return IsInDesignMode ? base.Source : _sourceUri; }
    //        set
    //        {
    //            // Use default functionality when in the WPF designer (this avoids exceptions being thrown)
    //            //if (IsInDesignMode)
    //            //{
    //            //    base.Source = value;    
    //            //    return;
    //            //}

    //            _sourceUri = new Uri(value.OriginalString);

    //            if (!SharedDictionaries.ContainsKey(value))
    //            {
    //                // If the dictionary is not yet loaded, load it by setting
    //                // the source of the base class
    //                base.Source = value;

    //                // add it to the cache
    //                SharedDictionaries.Add(value, this);
    //            }
    //            else
    //            {
    //                // If the dictionary is already loaded, get it from the cache
    //                MergedDictionaries.Add(SharedDictionaries[value]);
    //            }
    //        }
    //    }

    //    /// <summary>
    //    /// Returns TRUE if this class is being used within the Visual Studio Designer
    //    /// </summary>
    //    private static bool IsInDesignMode
    //    {
    //        get
    //        {
    //            return (bool)DependencyPropertyDescriptor.FromProperty(DesignerProperties.IsInDesignModeProperty, typeof(DependencyObject)).Metadata.DefaultValue;
    //        }
    //    } 

    //}
}
