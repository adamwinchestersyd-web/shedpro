using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;

namespace Resolv.Extensions.System.Net
{
    /// <summary>
    /// Extended version of System.Net.WebClient, which supports a 
    /// configurable request timeout
    /// </summary>
    public class ExtendedWebClient : WebClient
    {
        public ExtendedWebClient() 
            : base()
        {
            this.Timeout = 60000;
        }


        /// <summary>
        /// Time (in Milliseconds) before the request will time-out with a WebException
        /// </summary>
        public int Timeout { get; set; }


        /// <summary>
        /// Method called internally by WebClient when making a request. Initialises and 
        /// configures the request object.
        /// </summary>
        /// <param name="uri"></param>
        /// <returns></returns>
        protected override WebRequest GetWebRequest(Uri uri)
        {
            // STEP 1: Call on base implementation to initialise a WebRequest-derived object
                WebRequest result = base.GetWebRequest(uri);

            // STEP 2: Attempt to set the Timeout property
                try
                {
                    // This may throw an exception if the WebRequest returned by the base method does not support this property
                    result.Timeout = this.Timeout;
                }
                catch { }

            // STEP 3: If the WebRequest implementation returned by the base method is an HttpWebRequest 
            //         object, ensure its ReadWriteTimeout is at least as much as the overall timeout.
                HttpWebRequest resultHttpRequest = result as HttpWebRequest;
                if (resultHttpRequest != null)
                {
                    resultHttpRequest.ReadWriteTimeout = Math.Max(this.Timeout, resultHttpRequest.ReadWriteTimeout);
                }

            // RETURN: WebRequest, with adjusted Timeouts
            return result;
        }

    }
}
