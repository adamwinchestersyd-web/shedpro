using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace Resolv.Extensions.System.IO
{
    public static class PathExtensions
    {
        private static HashSet<char> _invalidFilenameChars;



        private static HashSet<char> InvalidFilenameChars
        {
            get
            {
                if (_invalidFilenameChars == null)
                {
                    _invalidFilenameChars = new HashSet<char>(Path.GetInvalidFileNameChars());
                    foreach (char c in Path.GetInvalidPathChars())
                    {
                        _invalidFilenameChars.Add(c);
                    }
                }
                
                return _invalidFilenameChars;
            }
        }


        /// <summary>Replaces characters in <c>text</c> that are not allowed in file names with the 
        /// specified replacement character.</summary>
        /// <param name="text">Text to make into a valid filename. The same string is returned if 
        /// it is valid already.</param>
        /// <param name="replacement">Replacement character, or NULL to remove bad characters.</param>
        /// <param name="fancyReplacements">TRUE to replace quotes and slashes with the non-ASCII characters ” and ⁄.</param>
        /// <returns>A string that can be used as a filename. If the output string would otherwise be empty, "_" is returned.</returns>
        public static string ToValidFilename(this string text, char? replacement = '_', bool fancyReplacements = true)
        {
            StringBuilder sb = new StringBuilder(text.Length);
            HashSet<char> invalids = InvalidFilenameChars;
            bool changed = false;

            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (invalids.Contains(c))
                {
                    changed = true;
                    char repl = replacement ?? '\0';
                    if (fancyReplacements)
                    {
                        if (c == '"') repl = '”'; // U+201D right double quotation mark
                        else if (c == '\'') repl = '’'; // U+2019 right single quotation mark
                        else if (c == '/') repl = '⁄'; // U+2044 fraction slash
                    }
                    if (repl != '\0')
                    {
                        sb.Append(repl);
                    }
                        
                }
                else
                {
                    sb.Append(c);
                }
            }

            if (sb.Length == 0)
            {
                return "_";
            }

            return changed ? sb.ToString() : text;
        }




        /// <summary>
        /// Returns TRUE if the specified path is a valid, local filesystem path.
        /// </summary>
        /// <param name="pathString"></param>
        /// <returns></returns>
        public static bool IsValidLocalPath(this string pathString)
        {
            // From solution at https://stackoverflow.com/a/11636052/949129
            Uri pathUri;
            Boolean isValidUri = Uri.TryCreate(pathString, UriKind.Absolute, out pathUri);
            return isValidUri && pathUri != null && pathUri.IsLoopback;
        }




        /// <summary>
        /// Calculates a relative path from an absolute base path to a second 
        /// absolute path.
        /// 
        /// NOTE: If the second path is INSIDE the base path, the relative path will 
        ///       begin with a relative reference to the base (i.e. ".\" on windows).
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="targetPath"></param>
        /// <returns></returns>
        public static string GetRelativePathTo(this string basePath, string targetPath)
        {
            int fromAttr = GetPathAttribute(basePath);
            int toAttr = GetPathAttribute(targetPath);

            StringBuilder path = new StringBuilder(260); // MAX_PATH
            if (PathRelativePathTo(
                path,
                basePath,
                fromAttr,
                targetPath,
                toAttr) == 0)
            {
                throw new ArgumentException("Paths must have a common prefix");
            }
            return path.ToString();
        }



        /// <summary>
        /// Calculates a relative path from an absolute base path to a second 
        /// absolute path. Optionally, an exception will be thrown if the target 
        /// path is not *within* the base path. Additionally, leading self-references 
        /// (e.g. .\xxx or ./xxx) can be (optionally) removed from relative paths 
        /// to targets within the base path.
        /// </summary>
        /// <param name="baseDirectory"></param>
        /// <param name="targetPath"></param>
        /// <param name="removeBaseDirectoryReference"></param>
        /// <param name="allowPathsOutsideBase"></param>
        /// <param name="pathOutsideBaseExceptionTemplate"></param>
        /// <returns></returns>
        public static string GetRelativePathTo(this DirectoryInfo baseDirectory, string targetPath, bool removeBaseDirectoryReference = true, bool allowPathsOutsideBase = false, string pathOutsideBaseExceptionTemplate = "Path \"{0}\" is outside the base at \"{1}\"")
        {
            baseDirectory.ThrowIfNull(typeof(PathExtensions), nameof(GetRelativePathTo), nameof(baseDirectory));
            return GetRelativePathTo(baseDirectory.FullName, targetPath, removeBaseDirectoryReference, allowPathsOutsideBase, pathOutsideBaseExceptionTemplate);
        }



        /// <summary>
        /// Calculates a relative path from an absolute base path to a second 
        /// absolute path. Optionally, an exception will be thrown if the target 
        /// path is not *within* the base path. Additionally, leading self-references 
        /// (e.g. .\xxx or ./xxx) can be (optionally) removed from relative paths 
        /// to targets within the base path.
        /// </summary>
        /// <param name="basePath"></param>
        /// <param name="targetPath"></param>
        /// <param name="removeBaseDirectoryReference"></param>
        /// <param name="allowPathsOutsideBase"></param>
        /// <param name="pathOutsideBaseExceptionTemplate"></param>
        /// <returns></returns>
        public static string GetRelativePathTo(this string basePath, string targetPath, bool removeBaseDirectoryReference = true, bool allowPathsOutsideBase = false, string pathOutsideBaseExceptionTemplate = "Path \"{0}\" is outside the base at \"{1}\"")
        {
            // STEP 1: Handle empty input / validate args
                if (String.IsNullOrWhiteSpace(targetPath))
                {
                    return "";
                }

                if (String.IsNullOrWhiteSpace(basePath))
                {
                    throw new ArgumentException("GetRelativePathTo(...) requires a valid base path", nameof(basePath));
                }

            // STEP 2: Get relative path from base path to specified image path
                string relativePath = GetRelativePathTo(basePath, targetPath);

            // STEP 3: Handle image paths OUTSIDE the base
                string parentDirectoryReference = String.Concat("..", Path.DirectorySeparatorChar);
                if (relativePath.StartsWith(parentDirectoryReference, StringComparison.OrdinalIgnoreCase))
                {
                    if (allowPathsOutsideBase)
                    {
                        return relativePath;
                    }
                    throw new ArgumentException(String.Format(pathOutsideBaseExceptionTemplate, targetPath, basePath), nameof(targetPath));
                }

            // STEP 4: Strip leading .\ from paths INSIDE the base
                if (removeBaseDirectoryReference)
                {
                    string relativeChildPath;
                    string baseDirectoryReference = String.Concat(".", Path.DirectorySeparatorChar);        // ".\" on Windows
                    if (relativePath.TryStripStart(".\\", out relativeChildPath))
                    {
                        // Path is within the base directory
                        return relativeChildPath;
                    }
                }

            // RETURN: Un-modified relative path
            return relativePath;
        }



        /// <summary>
        /// Returns an array of relative paths (from a specified base) that is 
        /// index-matched to a source list of files
        /// </summary>
        /// <param name="files">List of FileInfo objects</param>
        /// <param name="basePath">Base path, from which relative paths to each FileInfo will be calculated</param>
        /// <param name="outputDirectorySeparator">If specified, overrides the source directory separator and normalises all result paths to use the specified separator</param>
        /// <param name="removeBaseDirectoryReference">Strips the leading ./ or .\ from the resulting paths</param>
        /// <returns></returns>
        public static string[] ToRelativePathsArray(this IList<FileInfo> files, string basePath, string outputDirectorySeparator = null, bool removeBaseDirectoryReference = true)
        {
            // STEP 1: ABORT if nothing to do
                if (files == null)
                {
                    return new string[0];
                }

            // STEP 2: Initialise result array
                string[] result = new string[files.Count];

            // STEP 3: Populate result array
                FillRelativePathsList(result, files, basePath, outputDirectorySeparator, removeBaseDirectoryReference);

            // RETURN: Array of relative paths
            return result;
        }



        /// <summary>
        /// Returns a list of relative paths (from a specified base) that is 
        /// index-matched to a source list of files
        /// </summary>
        /// <param name="files">List of FileInfo objects</param>
        /// <param name="basePath">Base path, from which relative paths to each FileInfo will be calculated</param>
        /// <param name="outputDirectorySeparator">If specified, overrides the source directory separator and normalises all result paths to use the specified separator</param>
        /// <param name="removeBaseDirectoryReference">Strips the leading ./ or .\ from the resulting paths</param>
        /// <returns></returns>
        public static List<string> ToRelativePathsList(this IList<FileInfo> files, string basePath, string outputDirectorySeparator = null, bool removeBaseDirectoryReference = true)
        {
            // STEP 1: ABORT if nothing to do
                if (files == null)
                {
                    return new List<string>();
                }

            // STEP 2: Initialise result array
                int additionalCapacity = Math.Max(50, files.Count / 10);   // Allow an additional 10% for expansion without list internal-array reassignment
                List<string> result = new List<string>(files.Count + additionalCapacity);

            // STEP 3: Populate result array
                FillRelativePathsList(result, files, basePath, outputDirectorySeparator, removeBaseDirectoryReference);

            // RETURN: Array of relative paths
            return result;
        }



        private static void FillRelativePathsList(IList<string> targetList, IList<FileInfo> files, string basePath, string outputDirectorySeparator = null, bool removeBaseDirectoryReference = true)
        {
            string filesPathSeparator = Path.DirectorySeparatorChar.ToString();

            for (int idx = 0; idx < files.Count; idx++)
            {
                string relativePath = GetRelativePathTo(
                    basePath: basePath, 
                    targetPath: files[idx].FullName, 
                    removeBaseDirectoryReference: removeBaseDirectoryReference, 
                    allowPathsOutsideBase: true
                );

                // Replace file system path separator with specified string (e.g. to output 
                // a URL style path from a windows filesystem path)
                if (outputDirectorySeparator != null)
                {
                    relativePath = relativePath.Replace(filesPathSeparator, outputDirectorySeparator);
                }

                targetList[idx] = relativePath;
            }
        }




        private static int GetPathAttribute(string path)
        {
            DirectoryInfo di = new DirectoryInfo(path);
            if (di.Exists)
            {
                return FILE_ATTRIBUTE_DIRECTORY;
            }

            FileInfo fi = new FileInfo(path);
            if (fi.Exists)
            {
                return FILE_ATTRIBUTE_NORMAL;
            }

            throw new FileNotFoundException();
        }

        private const int FILE_ATTRIBUTE_DIRECTORY = 0x10;
        private const int FILE_ATTRIBUTE_NORMAL = 0x80;

        [DllImport("shlwapi.dll", SetLastError = true)]
        private static extern int PathRelativePathTo(StringBuilder pszPath, string pszFrom, int dwAttrFrom, string pszTo, int dwAttrTo);
        // Info on Win32 API function: https://www.pinvoke.net/default.aspx/shlwapi.pathrelativepathto
        // Good info on long paths (> 260 chars): https://stackoverflow.com/questions/58774168/restrictions-on-arguments-to-pathrelativepathto-in-a-long-path-aware-environme
        // EXCELLENT info on long paths: (? 260 chars): https://blogs.msdn.microsoft.com/jeremykuhne/2016/07/30/net-4-6-2-and-long-paths-on-windows-10/
    }
}



#region Reference: Native C# implementation of PathRelativePathTo
    // .Net Native Equivalient to Win32 API function
    // From: https://weblogs.asp.net/pwelter34/create-a-relative-path-code-snippet


        ///// <summary>
        ///// Creates a relative path from one file
        ///// or folder to another.
        ///// </summary>
        ///// <param name="fromDirectory">
        ///// Contains the directory that defines the
        ///// start of the relative path.
        ///// </param>
        ///// <param name="toPath">
        ///// Contains the path that defines the
        ///// endpoint of the relative path.
        ///// </param>
        ///// <returns>
        ///// The relative path from the start
        ///// directory to the end path.
        ///// </returns>
        ///// <exception cref="ArgumentNullException"></exception>
        //public static string RelativePathTo(
        //    string fromDirectory, string toPath)
        //{
        //    if (fromDirectory == null)
        //        throw new ArgumentNullException("fromDirectory");

        //    if (toPath == null)
        //        throw new ArgumentNullException("toPath");

        //    bool isRooted = Path.IsPathRooted(fromDirectory)
        //        && Path.IsPathRooted(toPath);

        //    if (isRooted)
        //    {
        //        bool isDifferentRoot = string.Compare(
        //            Path.GetPathRoot(fromDirectory),
        //            Path.GetPathRoot(toPath), true) != 0;

        //        if (isDifferentRoot)
        //            return toPath;
        //    }

        //    StringCollection relativePath = new StringCollection();
        //    string[] fromDirectories = fromDirectory.Split(
        //        Path.DirectorySeparatorChar);

        //    string[] toDirectories = toPath.Split(
        //        Path.DirectorySeparatorChar);

        //    int length = Math.Min(
        //        fromDirectories.Length,
        //        toDirectories.Length);

        //    int lastCommonRoot = -1;

        //    // find common root
        //    for (int x = 0; x < length; x++)
        //    {
        //        if (string.Compare(fromDirectories[x],
        //            toDirectories[x], true) != 0)
        //            break;

        //        lastCommonRoot = x;
        //    }
        //    if (lastCommonRoot == -1)
        //        return toPath;

        //    // add relative folders in from path
        //    for (int x = lastCommonRoot + 1; x < fromDirectories.Length; x++)
        //        if (fromDirectories[x].Length > 0)
        //            relativePath.Add("..");

        //    // add to folders to path
        //    for (int x = lastCommonRoot + 1; x < toDirectories.Length; x++)
        //        relativePath.Add(toDirectories[x]);

        //    // create relative path
        //    string[] relativeParts = new string[relativePath.Count];
        //    relativePath.CopyTo(relativeParts, 0);

        //    string newPath = string.Join(
        //        Path.DirectorySeparatorChar.ToString(),
        //        relativeParts);

        //    return newPath;
        //}
#endregion // Reference: Native C# implementation of PathRelativePathTo