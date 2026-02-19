using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Microsoft.Win32;

namespace Resolv.Extensions.System
{
    public static class RegistryExtensions
    {
        /// <summary>
        /// Opens (optionally creating if necessary) the specified registry key for use. Key names 
        /// are absolute names beginning with the name of a Hive Key (e.g. HKEY_CURRENT_USER)
        /// </summary>
        /// <param name="keyName"></param>
        /// <param name="autoCreate"></param>
        /// <param name="requiredPermissions"></param>
        /// <param name="raiseExceptions"></param>
        /// <returns></returns>
        public static RegistryKey OpenKey(string keyName, bool autoCreate, RegistryKeyPermissionCheck requiredPermissions = RegistryKeyPermissionCheck.Default, bool raiseExceptions = false)
        {
            // STEP 1: Split full HKEY_XXX\abc\def name into HKEY name and remainder of path
                string hiveKeyName;
                string subKeyName;
                if (!TryParseRegistryKeyName(keyName, out hiveKeyName, out subKeyName))
                {
                    if (raiseExceptions)
                    {
                        throw new ArgumentException(string.Format("Invalid registry key name. Could not identify hive key name (HKEY...) in path {0}", keyName), "keyName");
                    }
                    return null;
                }

            // STEP 2: Get Hive Key
                RegistryKey hiveKey = OpenHiveKey(hiveKeyName, raiseExceptions);
                if (hiveKey == null)
                {
                    return null;
                }

            // STEP 3: Open or Create key
                RegistryKey result = (autoCreate) 
                    ? hiveKey.CreateSubKey(subKeyName, requiredPermissions) 
                    : hiveKey.OpenSubKey(subKeyName, requiredPermissions);

            // STEP 4: Raise an exception if requested
                if (raiseExceptions && result == null)
                {
                    if (autoCreate)
                        throw new ArgumentOutOfRangeException("keyName", String.Format("Could not open or create registry key \"{0}\". Perhaps the key name is not an absolute name (beginning with HKEY...)", keyName));    
                    else
                        throw new ArgumentOutOfRangeException("keyName", String.Format("Could not open registry key \"{0}\". The key does not exist.", keyName));    
                }

            // RETURN: Registry key, or null
            return result;
        }

        /// <summary>
        /// Split full HKEY_XXX\abc\def name into HKEY name and remainder of path
        /// </summary>
        /// <param name="keyName"></param>
        /// <param name="hiveKeyName"></param>
        /// <param name="subKeyName"></param>
        /// <returns></returns>
        public static bool TryParseRegistryKeyName(string keyName, out string hiveKeyName, out string subKeyName)
        {
            // STEP 1: Split key name
                string[] keyNameElements = keyName.Split(new char[] { '\\' }, 2);

            // STEP 2: Return parts of key
                hiveKeyName = keyNameElements.Length > 0 ? keyNameElements[0] : null;
                subKeyName = keyNameElements.Length > 1 ? keyNameElements[1] : null;

            // RETURN: Success if two parts were found
                return keyNameElements.Length > 1;
        }


        /// <summary>
        /// Returns the appropriate registry hive key based on its string name (e.g. HKEY_CURRENT_USER)
        /// </summary>
        /// <param name="hiveKeyName"></param>
        /// <param name="raiseExceptions"></param>
        /// <returns></returns>
        public static RegistryKey OpenHiveKey(string hiveKeyName, bool raiseExceptions = false)
        {
            switch (hiveKeyName.ToUpper())
            {
                case "HKEY_LOCAL_MACHINE":
                    return Registry.LocalMachine;

                case "HKEY_CURRENT_CONFIG":
                    return Registry.CurrentConfig;

                case "HKEY_CLASSES_ROOT":
                    return Registry.ClassesRoot;

                case "HKEY_CURRENT_USER":
                    return Registry.CurrentUser;

                case "HKEY_USERS":
                    return Registry.Users;

                case "HKEY_PERFORMANCE_DATA":
                    return Registry.PerformanceData;

                default:
                    if (raiseExceptions)
                    {
                        throw new ArgumentOutOfRangeException("hiveKeyName", "Registry Hive Key not found");
                    }
                    return null;
            }
        }
    }
}
