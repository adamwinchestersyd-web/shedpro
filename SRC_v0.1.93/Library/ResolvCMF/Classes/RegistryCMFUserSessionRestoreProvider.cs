using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.Win32;

namespace Resolv.CMF
{

    public sealed class RegistryCMFUserSessionRestoreProvider : ICMFUserSessonRestoreProvider
    {
        private string _baseRegistryKeyPath;
        private RegistryHive _baseRegistryHive;

        private string _lastSessionIdValueName;
        private string _lastUsernameValueName;
        private string _lastUserTokenValueName;
        private string _lastDomainIdValueName;

        
        public RegistryCMFUserSessionRestoreProvider(string baseKey, RegistryHive baseHive = RegistryHive.CurrentUser)
        {
            this._baseRegistryHive = baseHive;
            this._baseRegistryKeyPath = baseKey;
        }



        public string LastSessionIdValueName
        {
            get { return _lastSessionIdValueName ?? "RSCMF_LastSessionId"; }
            set { _lastSessionIdValueName = value; }
        }



        public string LastDomainIdValueName
        {
            get { return _lastDomainIdValueName ?? "RSCMF_LastSessionDomain"; }
            set { _lastDomainIdValueName = value; }
        }

        public string LastUsernameValueName
        {
            get { return _lastUsernameValueName ?? "RSCMF_LastSessionUsername"; }
            set { _lastUsernameValueName = value; }
        }
        
        public string LastUserTokenValueName
        {
            get { return _lastUserTokenValueName ?? "RSCMF_LastSessionUserToken"; }
            set { _lastUserTokenValueName = value; }
        }


        /// <summary>
        /// Opens and returns the base registry key
        /// </summary>
        private RegistryKey BaseRegistryKey
        {
            get
            {
                var baseKey = RegistryKey.OpenBaseKey(this._baseRegistryHive, RegistryView.Default);

                var result = baseKey.CreateSubKey(this._baseRegistryKeyPath, RegistryKeyPermissionCheck.ReadWriteSubTree);
                if (result == null)
                    throw new Exception("Can not create or access registry key for stored user sessions");

                return result;
            }
        }


        #region Implementation of ICMFUserSessonRestoreProvider

        ///// <summary>
        ///// Returns a stored Session Id for a session saved in the system (which 
        ///// can be used by the system to determine the user who owns the session).
        ///// </summary>
        ///// <param name="savedSessionId"></param>
        ///// <returns></returns>
        //public bool TryGetCurrentSavedSession(out Guid savedSessionId)
        //{
        //    savedSessionId = (Guid)(this.BaseRegistryKey.GetValue(this.LastSessionIdValueName, Guid.Empty));
        //    return savedSessionId != Guid.Empty;
        //}

        /// <summary>
        /// Returns a previously calculated username and validity token, which can 
        /// be used to begin a new session
        /// </summary>
        /// <param name="username"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public bool TryGetCurrentSavedSessionDetails(out Guid domainId, out string username, out string token)
        {
            Guid.TryParse((string) (this.BaseRegistryKey.GetValue(this.LastDomainIdValueName, null)), out domainId);
            username = (string)(this.BaseRegistryKey.GetValue(this.LastUsernameValueName, null));
            token = (string)(this.BaseRegistryKey.GetValue(this.LastUserTokenValueName, null));

            return (domainId != Guid.Empty) && !String.IsNullOrEmpty(username) && !String.IsNullOrEmpty(token);
        }

        public bool SaveSessionDetails(Guid domainId, string username, string token)
        {
            this.BaseRegistryKey.SetValue(this.LastDomainIdValueName, domainId.ToString(), RegistryValueKind.String);
            this.BaseRegistryKey.SetValue(this.LastUsernameValueName, username, RegistryValueKind.String);
            this.BaseRegistryKey.SetValue(this.LastUserTokenValueName, token, RegistryValueKind.String);
            return true;
        }

        //public bool SaveSession(Guid sessionId)
        //{
        //    this.BaseRegistryKey.SetValue(this.LastSessionIdValueName, sessionId, RegistryValueKind.Binary);
        //    return true;
        //}

        #endregion
    }
}
