using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Resolv.CMF
{
    /// <summary>
    /// Provides two methods of storing/resuming sessions: Saving a specific login session, and 
    /// </summary>
    public interface ICMFUserSessonRestoreProvider
    {
        /// <summary>
        /// Returns a stored Session Id for a session saved in the system (which 
        /// can be used by the system to determine the user who owns the session).
        /// </summary>
        /// <param name="savedSessionId"></param>
        /// <returns></returns>
        //bool TryGetCurrentSavedSession(out Guid savedSessionId);

        /// <summary>
        /// Returns a previously calculated username and validity token, which can 
        /// be used to begin a new session
        /// </summary>
        /// <param name="domainId">The login domain from the saved session</param>
        /// <param name="username">The username associated with the saved session</param>
        /// <param name="token"></param>
        /// <returns></returns>
        bool TryGetCurrentSavedSessionDetails(out Guid domainId, out string username, out string token);

        /// <summary>
        /// Writes details from the current session to the underlying storage
        /// </summary>
        /// <param name="domainId"></param>
        /// <param name="username"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        bool SaveSessionDetails(Guid domainId, string username, string token);

        //bool SaveSession(Guid sessionId);
    }
}
