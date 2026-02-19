using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
using System.Security.Cryptography;

namespace Resolv.Extensions.System.Hashing
{
    public static class HashExtensions
    {
        /// <summary>
        /// Create an MD5 hash from an array of byte data. Useful for computing MD5 hashes of file contents.
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static string GetMD5(byte[] inputBytes)
        {
            // From: https://msdn.microsoft.com/en-us/library/system.security.cryptography.md5%28v=vs.110%29.aspx
            // Discussion: https://stackoverflow.com/a/24031467/949129

            // TODO: This method is unlikely to be useful for security purposes. Research adding a salt to the method

            // Use input string to calculate MD5 hash
            using (MD5 md5 = MD5.Create())
            {
                byte[] hashBytes = md5.ComputeHash(inputBytes);

                // Convert the byte array to hexadecimal string
                StringBuilder result = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    result.Append(hashBytes[i].ToString("X2"));
                }
                return result.ToString();
            }
        }




        public static string GetMD5(string input)
        {
            // From: https://msdn.microsoft.com/en-us/library/system.security.cryptography.md5%28v=vs.110%29.aspx
            // Discussion: https://stackoverflow.com/a/24031467/949129

            // TODO: This method is unlikely to be useful for security purposes. Research adding a salt to the method

            byte[] inputBytes = global::System.Text.Encoding.UTF8.GetBytes(input);
            return GetMD5(inputBytes);
        }
    }
}