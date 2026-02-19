using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Resolv.CMF.AccessControl;
using Resolv.CMF.Entities;
using Resolv.Extensions.System;


namespace Resolv.CMF
{
    /// <summary>
    /// Holds details of a user session, allowing new environments to be instantiated
    /// </summary>
    public class CMFUserSession
    {
        private Guid _userId;
        private User _user;

        private Guid _domainId;
        private Domain _domain;

        private CMFSystem _system;




        public CMFUserSession(CMFSystem system, Domain domain, User user)
        {
            this.System = system;
            this.Domain = domain;
            this.User = user;
        }

        public CMFUserSession(CMFSystem system, Guid domainId, Guid userId)
        {
            this.System = system;
            this.DomainId = domainId;
            this.UserId = userId;
        }

        public CMFUserSession(CMFSystem system, Guid domainId, string userIdentifier)
        {
            this.System = system;
            this.DomainId = domainId;
            this.UserIdentifier = userIdentifier;
        }


        public CMFUserSession(CMFSystem system, User user)
        {
            this.System = system;
            this.User = user;
        }

        public CMFUserSession(CMFSystem system, Guid userId)
        {
            this.System = system;
            this.DomainId = (system != null) ? system.RootDomainId : Guid.Empty;
            this.UserId = userId;
        }


        public bool Save(ICMFUserSessonRestoreProvider restoreProvider)
        {
            return SaveSession(this.Domain, this.User, restoreProvider);
        }



        protected User User
        {
            get
            {
                return Entity.GetCachedEntityReference(this.System.Global, this._userId, ref this._user, ObjectDetailLevel.ALL);
            }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "CMFUserSession.User cannot be null");

                Entity.SetCachedEntityReference(ref this._userId, value, ref this._user);
            }
        }


        public string UserIdentifier
        {
            get
            {
                User user = this.User;
                if (user == null)
                    return "";

                return user.UserIdentifier;
            }
            set
            {
                if (this.Domain == null)
                {
                    throw new InvalidOperationException(
                        "Cannot set User Identifier for Session, as a Domain has not been specified");
                }


                User user = this.System.Global.GetEntityByNameAs<User>(this.DomainId, User.UserIdentifierToName(value));
                this.User = user;
            }
        }


        public Guid UserId
        {
            get { return this._userId; }
            private set
            {
                if (value == Guid.Empty)
                    value = User.AnonymousUserId;

                Entity.SetCachedEntityReference(ref this._userId, value, ref this._user);
            }
        }



        protected Domain Domain
        {
            get
            {
                return Entity.GetCachedEntityReference(this.System.Global, this._domainId, ref this._domain, ObjectDetailLevel.ALL);
            }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "CMFUserSession.Domain cannot be null");

                Entity.SetCachedEntityReference(ref this._domainId, value, ref this._domain);
            }
        }

        public Guid DomainId
        {
            get { return this._domainId; }
            private set
            {
                Entity.SetCachedEntityReference(ref this._domainId, value, ref this._domain);
            }
        }


        
        public CMFSystem System
        {
            get { return _system; }
            private set
            {
                if (value == null)
                    throw new ArgumentNullException("value", "CMFUserSession.System cannot be null");

                _system = value;
            }
        }


        /// <summary>
        /// Creates a user session token for the specified username. The session token 
        /// is not encrypted and can be matched with a crypted token returned from the 
        /// saved session store
        /// </summary>
        /// <param name="system"></param>
        /// <param name="username"></param>
        /// <returns></returns>
        private static string GetSessionUserTokenRaw(CMFSystem system, string username)
        {
            return GetSessionUserTokenRaw(GetUser(system, username));
        }


        private static User GetUser(CMFSystem system, string username)
        {
            EntityName oUsername;
            if (!EntityName.TryStringToEntityName(system, username, out oUsername))
                return null;

            Entity userEntity;
            if (!system.Global.Entities.TryGetItem(oUsername, out userEntity))
                return null;

            User user = Converters.CastTo<User>(userEntity);

            return user;
        }

        private static string GetSessionUserTokenRaw(User user)
        {
            return String.Concat(user.Id.ToString(), "|", user.PasswordHash);
        }



        public static bool SaveSession(Domain domain, User user, ICMFUserSessonRestoreProvider restoreProvider)
        {
            // STEP 1: Check args
                if (user == null)
                    throw new ArgumentNullException("user");

                if (domain == null)
                    throw new ArgumentNullException("domain");

                if (restoreProvider == null)
                    throw new ArgumentNullException("restoreProvider");

            // STEP 2: Save session Id
                // TODO: Implement this
                bool result = true;

            // STEP 3: Save session username and token
                var tokenRaw = GetSessionUserTokenRaw(user);
                string token = Password.GetHash(tokenRaw);

                string username = EntityName.EntityNameToString(user);

                result &= restoreProvider.SaveSessionDetails(domain.Id, username, token);

            // RETURN: TRUE if all operations succeeded
            return result;
        }


        public static bool ClearSavedSession(ICMFUserSessonRestoreProvider restoreProvider)
        {
            // STEP 1: Check args
                if (restoreProvider == null)
                    throw new ArgumentNullException("restoreProvider");

            // STEP 2: Clear session Id
                // TODO: Implement this
                bool result = true;

            // STEP 3: Save session username and token
                result &= restoreProvider.SaveSessionDetails(Guid.Empty, "", "");

            // RETURN: TRUE if all operations succeeded
            return result;
        }


        public static bool TryRestoreUserSessionDetails(CMFSystem system, ICMFUserSessonRestoreProvider restoreProvider, out Domain domain, out User user, out string token, out bool tokenIsValid)
        {
            if (restoreProvider == null)
                throw new ArgumentNullException("restoreProvider");

            // STEP 1: Attempt to read details of saved session (then check DB for associated user)
                // TODO: Implement this

            // STEP 2: If no saved session is available, check for user name/token to re-commence session
                // TODO: Add expiry mechanism to tokens
                tokenIsValid = false;
                user = null;
                domain = null;

                // Get domain, username and token from session storage
                string username;
                Guid domainId;
                if (!restoreProvider.TryGetCurrentSavedSessionDetails(out domainId, out username, out token))
                {
                    return false;
                }
                    
                // Validate username
                user = GetUser(system, username);
                if (user == null)
                {
                    return false;
                }
                    
                // Validate Domain
                if (!system.Global.TryGetEntityAs<Domain>(domainId, out domain))
                {
                    return false;
                }

                // Validate Token
                string tokenRaw = GetSessionUserTokenRaw(system, username);
                tokenIsValid = Password.ValidatePassword(tokenRaw, token);

            // RETURN: Success (there is a session)
            return true;
        }

        public static Result TryRestoreUserSession(CMFSystem system, ICMFUserSessonRestoreProvider restoreProvider, out CMFUserSession userSession)
        {
            if (restoreProvider == null)
                throw new ArgumentNullException("restoreProvider");

            // Init result
                userSession = null;

            // STEP 1: Attempt to get user session details
                Domain domain;
                User user;
                string token;
                bool tokenIsValid;
                if (!TryRestoreUserSessionDetails(system, restoreProvider, out domain, out user, out token, out tokenIsValid))
                {
                    return new Result(OperationResult.Failure, MessageType.Information, "No Saved Session", "There is no saved session to restore", "ERR.SAVEDLOGIN.NO_SESSION");
                }
                    
            // STEP 2: Validate token to ensure session is authorised
                if (!tokenIsValid)
                {
                    return new Result(OperationResult.Failure, MessageType.SystemError, "Saved Session Not Valid", "The saved session is not valid. Either the user has changed their password, or the saved session information has been tampered with. You must log in again.", "ERR.SAVEDLOGIN.INVALID_SESSION_TOKEN");
                }

            // STEP 3: Session is ok, set up a new CMF user session for the user
                userSession = new CMFUserSession(system, domain, user);

            // RETURN: SUCCESS
            return new Result(OperationResult.Success);
        }



        public static Result TryNewUserSession(CMFSystem system, Guid domainId, string userIdentifier, string password, out CMFUserSession userSession)
        {
            Result result = null;            

            // STEP 1: Attempt to get specified domain
                Domain domain;
                bool domainInvalid = !system.Global.TryGetEntityAs(domainId, out domain);

                if (domainInvalid)
                {
                    result = new Result(OperationResult.Failure, MessageType.ValidationError, "Log in Error", "The selected domain is not valid", "ERR.LOGIN.DOMAIN_INVALID");
                }

                
            // STEP 2: Attempt to get specified user
                User user = null;
                if (result == null)
                {
                    var userName = new EntityName(system, domainId, User.UserIdentifierToName(userIdentifier));
                    Entity userEntity;

                    bool userNameInvalid = !system.Global.Entities.TryGetItem(userName, out userEntity);
                    user = userEntity as User;

                    userNameInvalid |= (user == null);

                    if (userNameInvalid)
                    {
                        result = new Result(OperationResult.Failure, MessageType.ValidationError, "Log in Error", "The user name was not recognised", "ERR.LOGIN.USERNAME_INVALID");
                    }                    
                }

            // STEP 3: Check password
                // 3a) Handle built-in users
                if (result == null)
                {
                    if (user.Id == User.SystemUserId)
                    {
                        result = new Result(OperationResult.Failure, MessageType.ValidationError, "Cannot log in as System", "You cannot log in with the special System user account", "ERR.LOGIN.NO_SYSTEM_LOGIN");
                    }                    
                    else if (user.Id == User.AnonymousUserId)
                    {
                        // User can log in as anonymous if they really want to
                        result = new Result(OperationResult.Success);
                    }
                }

                // 3b) Handle normal user logins
                if (result == null)
                {
                    result = user.CheckPassword(password)
                                 ? new Result(OperationResult.Success)
                                 : new Result(OperationResult.Failure, MessageType.ValidationError, "Log in Error", "The password was incorrect", "ERR_LOGIN.PASSWORD_INVALID");
                }

            // STEP 4: Get environment if result is success
                if (result == null)
                {
                    throw new Exception("Internal Error: TryNewEnvironment failed to generate a result");
                }

                userSession = (result.IsSuccess()) 
                    ? new CMFUserSession(system, domain.Id, user.Id) 
                    : null;

            // RETURN: Success/Failure result
            return result;
        }


        public CMFEnvironment NewEnvironment(string id = null)
        {
            return this.System.NewEnvironment(session:this, isGlobal: false, id:id);
        }


    }
}
