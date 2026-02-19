using Resolv.Extensions.System.Collections;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.IO
{
    public static class FileSystem
    {
        /// <summary>
        /// Returns TRUE if the specified directory has no 
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static bool DirectoryIsEmpty(string path)
        {
            return !Directory.EnumerateFileSystemEntries(path).Any();
        }


        /// <summary>
        /// Copies an entire directory structure (including all files and subdirectories) 
        /// from one location to another.
        /// </summary>
        /// <param name="sourceDirName"></param>
        /// <param name="destDirName"></param>
        /// <param name="copySubDirs"></param>
        /// <param name="allowSilentOverwrite"></param>
        public static void DirectoryCopy(string sourceDirName, string destDirName, bool copySubDirs, bool allowSilentOverwrite = false)
        {
            // Get the subdirectories for the specified directory.
            DirectoryInfo dir = new DirectoryInfo(sourceDirName);
            DirectoryInfo[] dirs = dir.GetDirectories();

            if (!dir.Exists)
            {
                throw new DirectoryNotFoundException(
                    "Source directory does not exist or could not be found: "
                    + sourceDirName);
            }

            // If the destination directory doesn't exist, create it. 
            if (!Directory.Exists(destDirName))
            {
                Directory.CreateDirectory(destDirName);
            }

            // Get the files in the directory and copy them to the new location.
            FileInfo[] files = dir.GetFiles();
            foreach (FileInfo file in files)
            {
                string temppath = Path.Combine(destDirName, file.Name);
                file.CopyTo(temppath, allowSilentOverwrite);
            }

            // If copying subdirectories, copy them and their contents to new location. 
            if (copySubDirs)
            {
                foreach (DirectoryInfo subdir in dirs)
                {
                    string temppath = Path.Combine(destDirName, subdir.Name);
                    DirectoryCopy(subdir.FullName, temppath, true, allowSilentOverwrite);
                }
            }
        }


        /// <summary>
        /// Deletes all files with names matching a certain pattern from a directory.
        /// </summary>
        /// <param name="directory"></param>
        /// <param name="fileMask"></param>
        /// <param name="deleteReadOnlyFiles">If set to TRUE then read-only files will be changed to read/write and deleted along with other files. If FALSE then read-only files will be left untouched</param>
        /// <param name="raiseExceptions"> </param>
        /// <param name="failedPaths">Optional: If a list is supplied, then any files that fail to delete will be appended to this list, along with a reason for the failure, separated by a pipe (filepath|error code|error description). Supplying a list for this argument implies that exceptions will not be raised.</param>
        /// <returns></returns>
        public static int DeleteFiles(string directory, string fileMask = "*", bool deleteReadOnlyFiles = true, bool raiseExceptions = false, List<string> failedPaths = null)
        {
            // STEP 1: Ensure directory exists
                if (!Directory.Exists(directory))
                    return -1;

            // STEP 2: Initialise working variables
                // 2a) Get all files
                    string[] filenames = Directory.GetFiles(directory, fileMask);

                // 2b) Initialise result
                    int fileDeletedCount = 0;

                // 2c) Ensure that raiseExceptions is FALSE when a failure list is provided
                    if (failedPaths != null)
                    {
                        raiseExceptions = false;
                    }

            // STEP 3: Delete each file in turn
                foreach (string filename in filenames)
                {
                    // Get the attributes of the file
                    FileAttributes attr = File.GetAttributes(filename);

                    // Is this file marked as 'read-only'?
                    if (attr.HasFlag(FileAttributes.ReadOnly))
                    {
                        if (!deleteReadOnlyFiles)
                            continue;

                        // Yes... Remove the 'read-only' attribute, then
                        File.SetAttributes(filename, attr ^ FileAttributes.ReadOnly);
                    }

                    // Delete the file (using exception handling if we have been 
                    // asked to suppress errors)
                    if (!raiseExceptions)
                    {
                        try
                        {
                            File.Delete(filename);
                            fileDeletedCount++;
                        }
                        catch (Exception ex)
                        {
                            if (failedPaths != null)
                            {
                                failedPaths.Add(DoGetFailedPathDetails(filename, ex));
                            }
                        }
                    }
                    else
                    {
                        File.Delete(filename);
                        fileDeletedCount++;
                    }
                }

            // RETURN: Number of deleted files
            return filenames.Length;
        }

        /// <summary>
        /// Deletes the specified directory and all subdirectories
        /// </summary>
        /// <param name="directory">full path to the directory to be deleted</param>
        /// <param name="recursive"></param>
        /// <param name="filemask"></param>
        /// <param name="deleteReadOnlyFiles"></param>
        /// <param name="raiseExceptions"></param>
        /// <param name="failedPaths"></param>
        /// <returns></returns>
        public static int DeleteDirectory(string directory, bool recursive, string filemask = "*", bool deleteReadOnlyFiles = true, bool raiseExceptions = false, List<string> failedPaths = null)
        {
            int maxDepth = (recursive) ? 1024 : 0;

            return DoEmptyDirectory(directory, filemask, deleteReadOnlyFiles, raiseExceptions, maxDepth, deleteDirectoriesFromDepth:0, deleteEmptyDirectoriesOnly:false, failedPaths:failedPaths);
        }

        /// <summary>
        /// Recursively deletes files (and optionally empty subdirectories) in the specified directory
        /// </summary>
        /// <param name="directory"></param>
        /// <param name="deleteEmptySubDirectories"></param>
        /// <param name="filemask"></param>
        /// <param name="deleteReadOnlyFiles"></param>
        /// <param name="raiseExceptions"></param>
        /// <param name="failedPaths"></param>
        /// <returns></returns>
        public static int EmptyDirectory(string directory, bool deleteEmptySubDirectories, string filemask = "*", bool deleteReadOnlyFiles = true, bool raiseExceptions = false, List<string> failedPaths = null)
        {
            int deleteEmptyDirectoriesFromDepth = (deleteEmptySubDirectories) ? 1 : 1024;

            return DoEmptyDirectory(
                path: directory, 
                fileMask: filemask, 
                deleteReadOnlyFiles: deleteReadOnlyFiles, 
                raiseExceptions: raiseExceptions, 
                deleteDirectoriesFromDepth: deleteEmptyDirectoriesFromDepth,
                deleteEmptyDirectoriesOnly: true,
                failedPaths: failedPaths
            );
        }


        private static int DoEmptyDirectory(string path, string fileMask = "*", bool deleteReadOnlyFiles = true, bool raiseExceptions = false, int maxDepth = 1024, int deleteDirectoriesFromDepth = 0, bool deleteEmptyDirectoriesOnly = false, List<string> failedPaths = null, int currentDepth = 0)
        {
            // STEP 1: Ensure directory exists
                if (!Directory.Exists(path))
                    return -1;

            // STEP 2: ABORT if we have recursed too deep
                if (currentDepth > maxDepth)
                {
                    return -1;
                }

            // STEP 3: Initialise Working Values
                // 3a) Ensure that raiseExceptions is FALSE when a failure list is provided
                    if (failedPaths != null)
                    {
                        raiseExceptions = false;
                    }

                // 3b) Initialise result
                    int deletedFileCount = 0;

            // STEP 4: Delete all files and sub-folders?
                if (currentDepth < maxDepth) {
                    string[] subDirectories = Directory.GetDirectories(path);
                    foreach (string subDirectory in subDirectories)
                    {
                        int deletedSubDirFiles = DoEmptyDirectory(subDirectory, fileMask, deleteReadOnlyFiles, raiseExceptions, maxDepth, deleteDirectoriesFromDepth, deleteEmptyDirectoriesOnly, failedPaths, currentDepth + 1);
                        if (deletedSubDirFiles > -1)
                        {
                            deletedFileCount += deletedSubDirFiles;
                        }
                    }
                }

            // STEP 5: Delete all files in the directory
                DeleteFiles(path, fileMask, deleteReadOnlyFiles, raiseExceptions, failedPaths);

            // STEP 6: Remove empty directory, provided we have recursed enough 
            //         times (if the deleteEmptyDirectoriesFromDepth argument has 
            //         been specified)
                if (currentDepth >= deleteDirectoriesFromDepth)
                {
                    if (!DirectoryIsEmpty(path) && deleteEmptyDirectoriesOnly)
                    {
                        // Directory is not empty. We'll skip it (and optionally log this as a failure)
                        if (failedPaths != null)
                        {
                            failedPaths.Add(DoGetFailedPathDetails(path, "IOException", "The directory is not empty"));
                        }
                    }
                    else
                    {
                        // Directory is empty, attempt to remove it
                        if (!raiseExceptions)
                        {
                            try
                            {
                                Directory.Delete(path);
                            }
                            catch (Exception ex)
                            {
                                if (failedPaths != null)
                                {
                                    failedPaths.Add(DoGetFailedPathDetails(path, ex));
                                }
                            }
                        }
                        else
                        {
                            Directory.Delete(path);
                        }
                    } 
                }
            

            // RETURN: Count of deleted files in whole tree
            return deletedFileCount;
        }



        private static string DoGetFailedPathDetails(string path, Exception ex)
        {
            string errCode;
            if (ex is ArgumentException)
            {
                errCode = "BadPathFormat";
            }
            else if (ex is PathTooLongException)
            {
                errCode = "PathTooLongException";
            }
            else if (ex is DirectoryNotFoundException)
            {
                errCode = "UnauthorizedAccessException";
            }
            else if (ex is NotSupportedException)
            {
                errCode = "BadPathFormat";
            }
            else if (ex is UnauthorizedAccessException)
            {
                errCode = "UnauthorizedAccessException";
            }
            else if (ex is IOException)
            {
                errCode = "IOException";
            }
            else
            {
                errCode = "UNKNOWN";
            }

            return DoGetFailedPathDetails(path, errCode, ex.Message);
        }

        private static string DoGetFailedPathDetails(string path, string errorCode, string errorDescription)
        {
            return String.Concat(path, "|", errorCode, "|", errorDescription);
        }



        /// <summary>
        /// Creates a new, uniquely named, temporary file in the current user's temp path. The file will 
        /// have the specified extension (e.g. txt, csv etc)
        /// </summary>
        /// <param name="extension"></param>
        /// <param name="maxAttempts"></param>
        /// <returns></returns>
        public static string GetTempFileName(string extension, int maxAttempts = 10)
        {
            return GetTempFileName(Path.GetTempPath(), extension);
        }



        /// <summary>
        /// Creates a new, uniquely named, temporary file in the specified path, having the specified 
        /// extension (e.g. txt, csv etc)
        /// </summary>
        /// <param name="path"></param>
        /// <param name="extension"></param>
        /// <param name="maxAttempts"></param>
        /// <returns></returns>
        public static string GetTempFileName(string path, string extension, int maxAttempts = 10)
        {
            string fileName;
            int attempt = 0;

            while (true)
            {
                fileName = Path.GetRandomFileName();
                fileName = Path.ChangeExtension(fileName, extension);
                fileName = Path.Combine(path, fileName);

                try
                {
                    using (new FileStream(fileName, FileMode.CreateNew)) { }

                    break;
                }
                catch (IOException ex)
                {
                    if (++attempt == maxAttempts)
                        throw new IOException("No unique temporary file name is available.", ex);
                }

            }

            return fileName;
        }





        /// <summary>
        /// Creates a new, uniquely named file in the specified path, having the specified 
        /// extension (e.g. txt, csv etc). The base filename will either be used as-is (if 
        /// there is no existing file with that name), or will have a sequential number 
        /// appended to it.
        /// </summary>
        /// <param name="path">Directory that the file will be created in</param>
        /// <param name="filename">Base filename, without extension</param>
        /// <param name="extension">Desired extension</param>
        /// <param name="outUniqueFilename">RETURN: Verified-unique filename (without extension)</param>
        /// <param name="maxAttempts">Maximum number of attempts to increment sequence number</param>
        /// <param name="touchFile">If TRUE, then a file with the returned unique name (and extension) will be "touched" so that it exists on disk. This will ensure that the filename remains unique between method calls/threads etc.</param>
        /// <param name="uniqueFilenameFormat">String format for the base filename and sequence. Base filename is token 0, Sequence is 1</param>
        /// <param name="uniqueNumberFormat">Format to be applied to the sequence number (useful for padding left with leading zeros)</param>
        /// <returns></returns>
        public static bool TryGetUniqueFileName(string path, string filename, string extension, out string outUniqueFilename, int maxAttempts = 99, bool touchFile = false, string uniqueFilenameFormat = "{0}_{1}", string uniqueNumberFormat="00")
        {
            string filePath;


            // TODO: Using uniqueFilenameFormat, it would be possible to swap in "*" for the unique number part, 
            //       and find matching files in the source directory. This would allow a quick determination on 
            //       what the next unique number would be.

            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {

                outUniqueFilename = (attempt > 0) 
                    ? String.Format(    format: uniqueFilenameFormat, 
                                        arg0: filename, 
                                        arg1: (attempt + 1).ToString(uniqueNumberFormat)
                                    ) 
                    : filename;

                filePath = Path.ChangeExtension(outUniqueFilename, extension);
                filePath = Path.Combine(path, filePath);


                if (touchFile)
                {
                    try
                    {
                        using (new FileStream(filePath, FileMode.CreateNew)) { }
                        return true;
                    }
                    catch (IOException ex)
                    {
                        continue;
                    }
                }
                else
                {
                    FileInfo fileInfo = new FileInfo(filePath);
                    if (!fileInfo.Exists)
                    {
                        return true;
                    }
                }

            }

            outUniqueFilename = "";
            return false;
        }



        public static string GetUniqueFileName(string path, string filename, string extension, int maxAttempts = 99, bool touchFile = false, string uniqueFilenameFormat = "{0}_{1}", string uniqueNumberFormat = "00")
        {
            string result;
            if (TryGetUniqueFileName(path, filename, extension, out result, maxAttempts, touchFile, uniqueFilenameFormat, uniqueNumberFormat))
            {
                return result;
            }

            throw new ArgumentException(
                message: String.Format(
                    "Could not get a unique filename for \"{0}\" within path \"{1}\". There were at least {2} other files with the same/sequential name.",
                    filename,
                    path,
                    maxAttempts + 1
                ),
                paramName: nameof(filename)
            );
        }






        public static FileInfo GetLatestFileModifiedBefore(string path, DateTimeOffset date, string searchPattern = "*", SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            DirectoryInfo directory = DoGetDirectory(path, "GetLatestFileModifiedBefore(String, DateTimeOffset, ...)");
            return GetLatestFileModifiedBefore(directory, date, searchPattern, searchOption);
        }

        public static FileInfo GetLatestFileModifiedBeforeNow(string path, string searchPattern = "*", SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            DirectoryInfo directory = DoGetDirectory(path, "GetLatestFileModifiedBeforeNow(String, ...)");
            return GetLatestFileModifiedBefore(directory, DateTimeOffset.UtcNow, searchPattern, searchOption);
        }



        public static FileInfo GetLatestFileModifiedBeforeNow(DirectoryInfo targetDirectory, string searchPattern = "*", SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            return GetLatestFileModifiedBefore(targetDirectory, DateTimeOffset.UtcNow, searchPattern, searchOption);
        }

        public static FileInfo GetLatestFileModifiedBefore(DirectoryInfo targetDirectory, DateTimeOffset date, string searchPattern = "*", SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            FileInfo[] files = targetDirectory.GetFiles(searchPattern, searchOption);
            return GetLatestFileModifiedBefore(files, date, filesAreSortedDescendingDate: false);
        }

        public static FileInfo GetLatestFileModifiedBefore(FileInfo[] files, DateTimeOffset date, bool filesAreSortedDescendingDate = false)
        {
            // STEP 1: ABORT if nothing to do
                if (files.IsEmptyList())
                {
                    return null;
                }

            // STEP 2: SORT files if required
                if (!filesAreSortedDescendingDate)
                {
                    SortFilesByDateModified(files, descendingOrder: true);
                }

            // STEP 3: Find latest file before or at specified date
                DateTime dateUtc = date.UtcDateTime;
                foreach (FileInfo file in files)
                {
                    if (file.LastWriteTimeUtc <= dateUtc)
                    {
                        return file;
                    }
                }

            // RETURN: NO MATCH
            return null;
        }




        public static FileInfo[] GetFiles(string targetDirectoryPath, string searchPattern = "*", SearchOption searchOption = SearchOption.TopDirectoryOnly)
        {
            DirectoryInfo targetDirectory = new DirectoryInfo(targetDirectoryPath);
            if (!targetDirectory.Exists)
            {
                throw new ArgumentException(String.Format("Directory \"{0}\" does not exist", targetDirectoryPath), nameof(targetDirectoryPath));
            }

            return targetDirectory.GetFiles(searchPattern, searchOption);
        }



        public static void SortFilesByDateModified(FileInfo[] files, bool descendingOrder = false)
        {
            if (descendingOrder)
            {
                Array.Sort<FileInfo>(
                    array: files,
                    comparison: delegate (FileInfo a, FileInfo b) { return b.LastWriteTime.CompareTo(a.LastWriteTime); }
                );
            }
            else
            {
                Array.Sort<FileInfo>(
                    array: files,
                    comparison: delegate (FileInfo a, FileInfo b) { return a.LastWriteTime.CompareTo(b.LastWriteTime); }
                );
            }

        }









        //public static FileInfo GetLastFileModifiedBefore(FileInfo[] files, DateTimeOffset date, bool filesAreSortedDescendingDate = false)
        //{
        //    // STEP 1: ABORT if nothing to do
        //        if (files.IsEmptyList())
        //        {
        //            return null;
        //        }


        //    // STEP 2: SORT files if required
        //        if (!filesAreSortedDescendingDate)
        //        {
        //            SortFilesByDateModified(files, descendingOrder: true);
        //        }

        //    // STEP 2: Find latest file before or at specified date
        //        DateTime dateUtc = date.UtcDateTime;
        //        foreach (FileInfo file in files)
        //        {
        //            if (file.LastWriteTimeUtc <= dateUtc)
        //            {
        //                return file;
        //            }
        //        }

        //    // RETURN: NO MATCH
        //    return null;
        //}


        private static DirectoryInfo DoGetDirectory(string path, string methodName = "DoGetDirectory()")
        {
            if (string.IsNullOrEmpty(path))
            {
                throw new ArgumentException(String.Format("{0} requires a path", methodName), nameof(path));
            }

            var directory = new DirectoryInfo(path);
            if (!directory.Exists)
            {
                throw new ArgumentException(String.Format("{0} requires a valid path. Path \"{0}\" does not exist.", methodName, path), nameof(path));
            }

            return directory;
        }

    }
}
