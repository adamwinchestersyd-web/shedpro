using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Resolv.Extensions.System
{
    public static class UriExtensions
    {
    }



    public static class UriEx
    {

        /// <summary>
        /// Attempts to combine two Uri strings and returns NULL if unsuccessful. The baseUriString 
        /// must contain an absolute URI, and the relativeUriString must either be a 
        /// relative Uri, or empty.
        /// </summary>
        /// <param name="baseUriString"></param>
        /// <param name="relativeUriString"></param>
        /// <returns></returns>
        public static Uri Combine(string baseUriString, string relativeUriString)
        {
            return Combine(baseUriString, relativeUriString, false);
        }


        /// <summary>
        /// Attempts to combine two Uri strings and returns NULL if unsuccessful. The baseUriString 
        /// must contain an absolute URI, and the relativeUriString must either be a 
        /// relative Uri, or empty.
        /// </summary>
        /// <param name="baseUriString"></param>
        /// <param name="relativeUriString"></param>
        /// <param name="replaceBackslashes">If TRUE, then backslashes will be replaced with forward slashes in both Uri strings</param>
        /// <returns></returns>
        public static Uri Combine(string baseUriString, string relativeUriString, bool replaceBackslashes)
        {
            Uri result;
            TryCombine(baseUriString, relativeUriString, replaceBackslashes, out result);
            return result;
        }



        public static bool TryCombine(string baseUriString, string relativeUriString, bool replaceBackslashes, out Uri result)
        {
            SanitizeUrlString(ref baseUriString, replaceBackslashes);
            SanitizeUrlString(ref relativeUriString, replaceBackslashes);

            // Attempt to join Url parts using Uri class. This only works if the base 
            // Url is absolute

            Uri baseUri;
            if (!Uri.TryCreate(baseUriString, UriKind.Absolute, out baseUri))
            {
                result = null;
                return false;
            }

            if (String.IsNullOrEmpty(relativeUriString))
            {
                result = baseUri;
                return true;
            }

            return Uri.TryCreate(baseUri, relativeUriString, out result);
        }


        /// <summary>
        /// Combines two Url fragments using a simple string join (with a check for trailing 
        /// and leading slashes). This method does not require that the baseUrlString is 
        /// an absolute URI.
        /// </summary>
        /// <param name="baseUrlString"></param>
        /// <param name="relativeUrlString"></param>
        /// <param name="replaceBackslashes"></param>
        /// <returns></returns>
        public static string CombineAny(string baseUrlString, string relativeUrlString, bool replaceBackslashes)
        {
            SanitizeUrlString(ref baseUrlString, replaceBackslashes);
            SanitizeUrlString(ref relativeUrlString, replaceBackslashes);


            // RETURN: Simple concatenation as fallback
            relativeUrlString = relativeUrlString.StripStart("/");
            baseUrlString = baseUrlString.StripEnd("/");

            return String.Join("/", baseUrlString, relativeUrlString);
        }



        private static void SanitizeUrlString(ref string urlString, bool replaceBackslashes)
        {
            if (urlString == null)
            {
                urlString = "";
            }

            if (replaceBackslashes)
            {
                urlString = urlString.Replace('\\', '/');
            }
        }

    }
}
