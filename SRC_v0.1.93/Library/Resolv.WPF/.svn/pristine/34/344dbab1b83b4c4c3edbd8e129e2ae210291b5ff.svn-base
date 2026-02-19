using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Documents;

namespace Resolv.WPF.UI
{
    public static class UIShellHelper
    {
        /// <summary>
        /// Opens a specified directory in Windows Explorer, optionally creating the directory 
        /// if it does not exist
        /// </summary>
        /// <param name="directory"></param>
        /// <param name="autoCreate"></param>
        /// <returns></returns>
        public static bool OpenDirectory(string directory, bool autoCreate)
        {
            Uri pathUri;
            var pathUriIsValid = Uri.TryCreate(directory, UriKind.Absolute, out pathUri);
            var pathUriScheme = (pathUriIsValid && pathUri != null) ? pathUri.Scheme.ToLower() : "";

            if (pathUriIsValid && pathUri != null && pathUri.IsFile && pathUri.IsLoopback)
            {
                //MessageBox.Show("The folder \"{0}\" does not exist. It will be created during processing. If you have not yet ")
                if (!Directory.Exists(directory))
                {
                    if (autoCreate)
                    {
                        Directory.CreateDirectory(directory);
                    }
                    else
                    {
                        MessageBox.Show(
                            String.Format("The path \"{0}\" could not be found on this computer", directory),
                            "Cannot open location",
                            MessageBoxButton.OK,
                            MessageBoxImage.Exclamation
                        );
                        return false;
                    }
                }
            }
            else
            {
                MessageBox.Show(
                    String.Format("The path \"{0}\" is not a valid URL or directory on this computer. Is it a valid path?", directory),
                    "Cannot open location",
                    MessageBoxButton.OK,
                    MessageBoxImage.Exclamation
                );
                return false;
            }

            Process.Start(directory);
            return true;
        }

        /// <summary>
        /// Opens the target of a Hyperlink (as specified in its Tag property) in either: The 
        /// system Internet browser (if the Tag contains a URL), or Windows Explorer (if the 
        /// tag contains a filesystem path)
        /// </summary>
        /// <param name="link"></param>
        public static void OpenHyperlinkTag(Hyperlink link)
        {
            // STEP 1: Ensure Hyperlink has a Tag value
                string path = link.Tag as String;
                OpenUrlOrPath(path);
        }


        /// <summary>
        /// Opens a specified local path or URL in either: The 
        /// system Internet browser (if the path is a URL), or Windows Explorer (if the 
        /// path is a filesystem path)
        /// </summary>
        /// <param name="value"></param>
        public static void OpenUrlOrPath(string value)
        {
            if (String.IsNullOrEmpty(value))
            {
                MessageBox.Show("Could not determine the path to navigate to", "Error", MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            // STEP 2: Parse Tag in order to determine whether it's a URL, or a file path
                Uri pathUri;
                var pathUriIsValid = Uri.TryCreate(value, UriKind.Absolute, out pathUri);
                var pathUriScheme = (pathUriIsValid && pathUri != null) ? pathUri.Scheme.ToLower() : "";

            // STEP 3: If the Tag was a URL then tell windows to open it with the default browser
                if (pathUriScheme == "http" || pathUriScheme == "https")
                {
                    // Path is valid, no need to create a local directory
                    Process.Start(value);
                    return;
                }

            // STEP 4: The Tag must be a file/directory path. Delegate to OpenDirectory()
                OpenDirectory(value, autoCreate: true);
        }

    }
}
