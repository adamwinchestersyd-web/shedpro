using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace Resolv.Extensions.System.Net
{
    public static class AddressExtensions
    {
        /// <summary>
        /// Returns TRUE if the string contains a valid email address
        /// </summary>
        /// <param name="address"></param>
        /// <returns></returns>
        public static bool IsValidEmailAddress(this string address, bool strictMode = false, bool domainDnsLookup = false, bool allowEmpty = false)
        {
            bool result;

            // STEP 1: Handle empty values
                if (String.IsNullOrEmpty(address))
                {
                    return allowEmpty;
                }

            // STEP 2: Validate email address
                if (strictMode)
                {
                    // VB.Net http://emailregex.com/  (allows me@local) :(
                    //Regex pattern = new Regex("^[_a-z0-9-]+(.[a-z0-9-]+)@[a-z0-9-]+(.[a-z0-9-]+)*(.[a-z]{2,4})$");

                    // .Net General Pattern Match http://emailregex.com/ (seems quite good. Doesn't allow d.@somewhere.com)
                    //Regex pattern = new Regex(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$");

                    // General Email Regex (RFC 5322 Official Standard) http://emailregex.com/
                    Regex pattern = new Regex(@"(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*|""(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21\x23-\x5b\x5d-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])*"")@(?:(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?|\[(?:(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(?:25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?|[a-z0-9-]*[a-z0-9]:(?:[\x01-\x08\x0b\x0c\x0e-\x1f\x21-\x5a\x53-\x7f]|\\[\x01-\x09\x0b\x0c\x0e-\x7f])+)\])");
                    // @"^(?(\")(".+?(?<!\\)\"@)|(([0-9a-z]((\.(?!\.))|[-!#\$%&'\*\+/=\?\^`\{\}\|~\w])*)(?<=[0-9a-z])@))(?(\[)(\[(\d{1,3}\.){3}\d{1,3}\])|(([0-9a-z][-\w]*[0-9a-z]*\.)+[a-z0-9][\-a-z0-9]{0,22}[a-z0-9]))$"

                    result = pattern.IsMatch(address);
                }
                else
                {
                    try
                    {
                        new MailAddress(address);
                        result = true;
                    }
                    catch (FormatException)
                    {
                        // invalid
                        result = false;
                    }
                }

            // STEP 3: Validate domain
                if (result && domainDnsLookup)
                {
                    string[] host = (address.Split('@'));
                    string hostname = host[1];

                    result &= IsExistingDomain(hostname);
                }

            // RETURN: TRUE if valid
            return result;
        }


        /// <summary>
        /// Returns TRUE if the string is a valid domain name that exists on the internet 
        /// (or intranet). The computer's DNS server is queried in order to verify the 
        /// domain exists
        /// </summary>
        /// <param name="hostname"></param>
        /// <param name="testConnectionPort">Port number to attempt a TCP connection on. Specify a non-zero port number to require that the hostname accepts connections on that port in order to return TRUE.</param>
        /// <returns></returns>
        public static bool IsExistingDomain(this string hostname, int testConnectionPort = 0)
        {
            // From: https://stackoverflow.com/a/1000782/949129

            bool isReal = false;
            try
            {
                IPHostEntry IPhst = Dns.GetHostEntry(hostname);

                if (testConnectionPort > 0)
                {
                    IPEndPoint endPt = new IPEndPoint(IPhst.AddressList[0], testConnectionPort);

                    Socket s = new Socket(endPt.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                    s.Connect(endPt);
                    s.Close();                    
                }

                isReal = true;
            }
            catch (Exception ex)
            {
            }

            return isReal;
        }
    }
}
