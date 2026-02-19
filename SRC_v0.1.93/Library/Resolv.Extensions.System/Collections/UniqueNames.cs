using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.Extensions.System.Collections
{
    /// <summary>
    /// A collection of utility methods for generating unique names
    /// </summary>
    public static class UniqueNames
    {
        //public static string GetUniqueName(string baseName, IEnumerable<string> existingNames, string pattern = "{0} ({1})", int maxSuffix = 0)
        //{
                // TODO: Implement this method so that it iterates over the enumerable testing the base name (and assembling a list to pass to the list-based overload of this method).
        //}


        /// <summary>
        /// Modifies the base name specified by "baseName" by adding a sequential number, ensuring 
        /// that the name is unique. If the specified base names does not exist in the list of 
        /// existing names then it will be used without a "suffix".
        /// 
        /// NOTE: This method does not recognise patterns in the base name (to determine if the 
        /// base name is part of another sequence), so passing a base name of "test (2)" may 
        /// yield a result of "test (2) (2)", rather than "test (3)".
        /// </summary>
        /// <param name="baseName">Base name, which will be suffixed</param>
        /// <param name="existingNames">List of existing names, against which to check the base name for uniqueness</param>
        /// <param name="pattern">Pattern for suffixing base name. Should contain two .net placeholders: {0} for basename and {1} for suffix</param>
        /// <param name="maxSuffix">Highest allowable suffix. 0 for unlimited</param>
        /// <returns></returns>
        public static string GetUniqueName(string baseName, IList<string> existingNames, string pattern = "{0} ({1})", int maxSuffix = 0)
        {
            string result;

            // Set up for first iteration
            int nameSuffix = 1;
            string nameCandidate = baseName;        // Begin by testing base name

            do
            {
                // If we do not find an existing name then the next iteration will be the last
                result = nameCandidate;

                for (int index = 0; index < existingNames.Count; index++)
                {
                    string existingName = existingNames[index];
                    if (string.Equals(nameCandidate, existingName, StringComparison.OrdinalIgnoreCase))
                    {
                        // Name collision
                        nameSuffix++;

                        if (maxSuffix > 0 && nameSuffix > maxSuffix)
                        {
                            throw new Exception(String.Format("Could not find a unique name based on \"{0}\" after trying {1} unique combinations", baseName, nameSuffix - 1));
                        }

                        nameCandidate = String.Format(pattern, baseName, nameSuffix);

                        result = null;  // Ensure we loop again with the new name candidate
                        break;
                    }
                }
            } while (result == null);

            return result;
        }


    }
}
