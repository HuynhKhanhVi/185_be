
using AIDI.Core.Caches;
using AIDI.Core.Configurations;
using AIDI.Core.Services.Permissions;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.JS.Auths;
using AIDI.Model.Config;
using AIDI.Model.Databases.Departments;
using AIDI.Model.Databases.UserConcurrentlies;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.DataAuthenticateResponses;
using AIDI.Model.Systems.Permissions;
using AIDI.Model.Systems.Users;
using AIDI.Redis;
using Dapper;
using Microsoft.AspNet.SignalR.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Twilio.TwiML.Voice;

namespace AIDI.Core.Services.Users
{
    public interface IUserService : IEntityService<User>
    {
        bool CheckExist(string id);

        AuthenticateResponseModel Authenticate(User user, string ip, string referer = null);

        AuthenticateResponseModel Authenticate(UserModel userModel, string ip, string referer = null);

        AuthenticateResponseModel RefreshToken(string token, string ip, string referer = null);

        User GetCacheUser(string id);

        UserModel GetCacheUser2(string id);

        User GetCacheByCusID(string customerId);

        void ClearCache(string id);

        User GetUserCurrent();

        UserModel GetUserCurrent2();

        User CheckForgotPass(string url);

        string[] GetPushNotificationToken(string customerId);

        string Currency(string id);

        // string SignUpClient(SignUpClientJS signUpClientJS, string passwordHash);

        void BlockPermanent(string id, UserConstants.BlockTypes blockType);

        void BlockTemporaryWrongPassword(string id);

        void SetCacheBlock(BlockUserModel blockUser);

        BlockUserModel GetCacheBlock(string userId);

        UserModel Get(string id);

        UserModel GetByUserName(string userName);

        bool ChangePassword(string id, string passwordHash);

        string Create(UserModel userModel, IDbTransaction iDBTransaction = null);

        bool CheckExistUserName(string username);

        bool CheckExistUserNameWithoutID(string username, string id);

        bool CheckExistEmailWithoutID(string email, string id);

        bool CheckExistPhoneNumberWithoutID(string phoneNumber, string id);

        bool Update(UserModel userModel, IDbTransaction iDBTransaction = null);

        string GetPassword(string id);

        Task<bool> CheckPassword(string userId, string password);

        List<UserModel> GetAllUsersButDiffCreatedBy(string createdBy);

        List<UserModel> GetAllUsers();

        string GetUserIdAdmin();
    }

    public class UserService : EntityService<User>, IUserService
    {
        private readonly IAppSettings _appSettings;
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly ICacheService _cacheService;
        private readonly IAIDIContext _context;
        private readonly ICore2Context _iCore2Context;
        private readonly IRoleService _iRoleService;
        private readonly IUserConcurrentlyService _iUserConcurrentlyService;
        private readonly IPermissionService _iPermissionService;
        private readonly ApiConfiguration _apiConfiguration;

        public UserService() { }
        public UserService(IDbConnection db) : base(db) { }
        public UserService(
            IAppSettings appSettings,
            IHttpContextAccessor contextAccessor,
            ICacheService cacheService,
            IAIDIContext context,
            ICore2Context iCore2Context,
            IRoleService iRoleService,
            IPermissionService iPermissionService,
            IUserConcurrentlyService iUserConcurrentlyService,
            ApiConfiguration apiConfiguration)
        {
            _context = context;
            _appSettings = appSettings;
            _contextAccessor = contextAccessor;
            _cacheService = cacheService;
            _iCore2Context = iCore2Context;
            _iRoleService = iRoleService;
            _iUserConcurrentlyService = iUserConcurrentlyService;
            _iPermissionService = iPermissionService;
            _apiConfiguration = apiConfiguration;
        }

        public string[] GetPushNotificationToken(string customerId)
        {
            string userId = _context.Query<string>(" SELECT ID FROM Users WHERE CustomerID = @CUSTOMERID ", new
            {
                CUSTOMERID = customerId
            }).FirstOrDefault();

            List<string> pushNotifications = _context.Query<string>($" EXEC dbo.PROC_GETPUSHNOTIFICATIONBYCUSTOMER_MOBILE @USERID ", new
            {
                USERID = userId
            }).ToList();

            return pushNotifications.ToArray();
        }

        #region Token
        public AuthenticateResponseModel Authenticate(User user, string ip, string referer)
        {
            // Authentication successful so generate jwt token
            var token = GenerateJwtToken(user, referer); // CreateAuthenticationTicket(user);

            var refreshToken = GenerateRefreshToken(ip, user.Id);

            SetCacheRefreshToken(refreshToken);

            var redis = new RedisDictionary();

            redis.Add(CacheKeyConstants.User.UserStartWith, string.Format(CacheKeyConstants.User.UserToken, user.Id), token);

            string claims = "";

            if (!string.IsNullOrWhiteSpace(user.RoleID))
            {
                // claims = JsonConvert.SerializeObject(new PermissionService().GetCachePermission(user.RoleID));
            }

            DataAuthenticateResponseModel dataAuthenticateResponseModel = new DataAuthenticateResponseModel
            {
                Id = user.Id,
                UserName = user.UserName,
                FullName = user.FullName,
                IsAdmin = user.RoleID == "1" ? true : false,
                Token = "",
                Status = user.Status,
                Claims = "",
                RefreshTokens = ""
            };

            return new AuthenticateResponseModel(dataAuthenticateResponseModel, token, refreshToken.Token, claims);
        }

        public AuthenticateResponseModel RefreshToken(string token, string ip, string referer)
        {
            RefreshToken refreshToken = GetCacheRefreshToken(token);

            // return null if no user found with token
            if (refreshToken == null)
            {
                return null;
            }

            // return null if token is no longer active
            if (!refreshToken.IsActive)
            {
                return null;
            }

            // replace old refresh token with a new one and save
            var newRefreshToken = GenerateRefreshToken(ip, refreshToken.Id);

            refreshToken.Revoked = DateTime.UtcNow;

            refreshToken.RevokedByIp = ip;

            refreshToken.ReplacedByToken = newRefreshToken.Token;

            SetCacheRefreshToken(refreshToken);

            User user = GetCacheUser(refreshToken.Id);

            DataAuthenticateResponseModel dataAuthenticateResponseModel = new DataAuthenticateResponseModel
            {
                Id = user.Id,
                UserName = user.UserName,
                FullName = user.FullName,
                IsAdmin = user.RoleID == "1" ? true : false,
                Token = "",
                Status = user.Status,
                Claims = "",
                RefreshTokens = ""
            };

            // generate new jwt
            var jwtToken = GenerateJwtToken(user, referer);

            return new AuthenticateResponseModel(dataAuthenticateResponseModel, jwtToken, newRefreshToken.Token, "");
        }

        private string GenerateJwtToken(User user, string referer)
        {
            // generate token that is valid for 7 days
            var tokenHandler = new JwtSecurityTokenHandler();

            var key = Encoding.ASCII.GetBytes(_appSettings.Secret);

            var claims = new[] {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim("id", user.Id),
                new Claim(ClaimTypes.Name, user.FullName??""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken
            (
                issuer: referer ?? "",
                audience: referer ?? "",
                claims: claims,
                expires: DateTime.UtcNow.AddDays(7),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            );

            // var token = tokenHandler.w(tokenDescriptor);
            // tokenHandler.CreateClaimsIdentity();

            return tokenHandler.WriteToken(token);
        }

        private RefreshToken GenerateRefreshToken(string ip, string userId)
        {
            using (RNGCryptoServiceProvider rngCryptoServiceProvider = new RNGCryptoServiceProvider())
            {
                byte[] randomBytes = new byte[64];

                rngCryptoServiceProvider.GetBytes(randomBytes);

                return new RefreshToken
                {
                    Id = userId,
                    Token = Convert.ToBase64String(randomBytes),
                    Expires = DateTime.UtcNow.AddDays(ConfigConstants.User.EXPIRED_LOGIN_DAY),
                    Created = DateTime.UtcNow,
                    CreatedByIp = ip
                };
            }
        }

        //public string CreateAuthenticationTicket(User user)
        //{
        //    HttpContext httpContext = _contextAccessor.HttpContext;
        //    var key = Encoding.ASCII.GetBytes(SiteKeys.Token);

        //    var JWToken = new JwtSecurityToken(
        //    issuer: SiteKeys.UrlAppMobile,
        //    audience: SiteKeys.UrlAppMobile,
        //    claims: GetUserClaims(user),
        //    // claims: new[] { new Claim("id", user.ID) },// GetUserClaims(user),
        //    notBefore: new DateTimeOffset(DateTime.Now).DateTime,
        //    expires: new DateTimeOffset(DateTime.Now.AddDays(7)).DateTime,
        //    signingCredentials: new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        //    );

        //    var token = new JwtSecurityTokenHandler().WriteToken(JWToken);
        //    httpContext.Session.SetString("JWToken", token);

        //    httpContext.Session.SetString("User", JsonConvert.SerializeObject(user));
        //    return token;
        //}

        private IEnumerable<Claim> GetUserClaims(User user)
        {
            Claim[] claims = new Claim[]
            {
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim("USERID", user.Id)
            };

            return claims.AsEnumerable();
        }
        #endregion End Token

        public AuthenticateResponseModel Authenticate(UserModel userModel, string ip, string referer)
        {
            // Authentication successful so generate jwt token
            string token = GenerateJwtToken(userModel, referer); // CreateAuthenticationTicket(user);

            RefreshToken refreshToken = GenerateRefreshToken(ip, userModel.ID.ToString());

            SetCacheRefreshToken(refreshToken);

            RedisDictionary redisDictionary = new RedisDictionary();

            redisDictionary.Add(CacheKeyConstants.User.UserStartWith, string.Format(CacheKeyConstants.User.UserToken, userModel.ID), token);

            string claims = "";

            bool isAdmin = false;

            List<UserConcurrentlyModel> userConcurrentlies = _iUserConcurrentlyService.GetRoleByUser(userModel.ID);

            if (userConcurrentlies != null && userConcurrentlies.Count > 0)
            {
                List<AIDI.Model.Databases.Permissions.PermissionModel> permissions = _iPermissionService.GetCachePermissionByRole(userConcurrentlies);

                claims = JsonConvert.SerializeObject(permissions);

                isAdmin = userConcurrentlies.Any(p => p.IsAdmin == true);
            }

            //if (!string.IsNullOrEmpty(userModel.RoleID))
            //{
            //    claims = JsonConvert.SerializeObject(_iPermissionService.GetCachePermissionByRole(userModel.RoleID.Split(""));
            //}

            DataAuthenticateResponseModel dataAuthenticateResponseModel = new DataAuthenticateResponseModel
            {
                Id = userModel.ID.ToString(),
                UserName = userModel.UserName,
                FullName = userModel.FullName,
                IsAdmin = isAdmin,
                Token = "",
                Status = Convert.ToByte(userModel.Status ?? 0),
                Claims = claims,
                RefreshTokens = ""
            };

            SetCacheUser(userModel);

            return new AuthenticateResponseModel(dataAuthenticateResponseModel, token, refreshToken.Token, claims);
        }

        public void SetCacheUser(UserModel user)
        {
            var userKey = string.Format(_appSettings.ApplicationId + CacheKeyConstants.User.UserLogin, user.ID);

            var dic = new Dictionary<string, UserModel> { { userKey, user } };

            new CacheService().Set(userKey, dic, CacheTimes.OneWeek);
        }

        public void SetCacheUser(User user)
        {
            var userKey = string.Format(CacheKeyConstants.User.UserLogin, user.Id);

            var dic = new Dictionary<string, User> { { userKey, user } };

            new CacheService().Set(userKey, dic, CacheTimes.OneWeek);
        }

        public User GetCacheUser(string id)
        {
            User user;

            string userKey = string.Format(_appSettings.ApplicationId + CacheKeyConstants.User.UserLogin, id);

            var userCacheKey = new CacheService().Get<Dictionary<string, User>>(userKey);

            if (userCacheKey != null)
            {
                user = userCacheKey.First().Value;
            }
            else
            {
                user = _iCore2Context.Query<User>("SELECT * FROM S200 WHERE ID = @ID", new
                {
                    ID = id
                }).FirstOrDefault();

                SetCacheUser(user);
            }

            return user;
        }

        public UserModel GetCacheUser2(string id)
        {
            UserModel userModel = null;

            string userKey = string.Format(_appSettings.ApplicationId + CacheKeyConstants.User.UserLogin, id);

            Dictionary<string, UserModel> userCacheKey = new CacheService().Get<Dictionary<string, UserModel>>(userKey);

            if (userCacheKey != null)
            {
                userModel = userCacheKey.First().Value;
            }
            else
            {
                userModel = _iCore2Context.Query<UserModel>("SELECT * FROM Users WHERE ID = @ID", new
                {
                    ID = id
                }).FirstOrDefault();

                SetCacheUser(userModel);
            }

            return userModel;
        }

        public User GetCacheByCusID(string cusId)
        {
            User result;

            var userKey = string.Format(CacheKeyConstants.User.CustomerID, cusId);

            var userCacheKey = new CacheService().Get<Dictionary<string, User>>(userKey);

            if (userCacheKey != null)
            {
                result = userCacheKey.First().Value;
            }
            else
            {
                result = new AIDIContext().Find<User>("CustomerID=@ID", new { ID = cusId });

                SetCacheUser(result);
            }

            return result;
        }

        public void SetCacheToken(string userID, string token)
        {
            var userKey = string.Format(CacheKeyConstants.User.UserToken, userID);

            var dic = new Dictionary<string, string> { { userKey, token } };

            new CacheService().Set(userKey, dic, CacheTimes.OneWeek);
        }

        public string GetCacheToken(string id)
        {
            string result = "";

            var userKey = string.Format(CacheKeyConstants.User.UserToken, id);

            var userCacheKey = new CacheService().Get<Dictionary<string, string>>(userKey);

            if (userCacheKey != null)
            {
                result = userCacheKey.First().Value;
            }

            return result;
        }

        public void SetCacheRefreshToken(RefreshToken refreshToken)
        {
            string userKey = string.Format(CacheKeyConstants.User.UserRefreshToken, refreshToken.Token);

            Dictionary<string, RefreshToken> dictionary = new Dictionary<string, RefreshToken> { { userKey, refreshToken } };

            new CacheService().Set(userKey, dictionary, ConfigConstants.User.CacheRefreshToken);
        }

        public void SetCacheBlock(BlockUserModel blockUser)
        {
            RedisDictionary redisDictionary = new RedisDictionary();

            redisDictionary.Add(CacheKeyConstants.User.UserBlock, blockUser.UserID, blockUser.Times);
        }

        public BlockUserModel GetCacheBlock(string userId)
        {
            RedisDictionary redisDictionary = new RedisDictionary();

            BlockUserModel blockUser = new BlockUserModel();

            blockUser.UserID = userId;

            int times = 0;

            redisDictionary.TryGetValue(CacheKeyConstants.User.UserBlock, blockUser.UserID,
                out times);

            blockUser.UserID = userId;
            blockUser.Times = times;

            return blockUser;
        }

        public RefreshToken GetCacheRefreshToken(string refreshToken)
        {
            RefreshToken result = new RefreshToken();

            var userKey = string.Format(CacheKeyConstants.User.UserRefreshToken, refreshToken);

            var userCacheKey = new CacheService().Get<Dictionary<string, RefreshToken>>(userKey);

            if (userCacheKey != null)
            {
                result = userCacheKey.First().Value;
            }

            return result;
        }

        private string GenerateJwtToken(UserModel userModel, string referer)
        {
            // Generate token that is valid for 7 days
            JwtSecurityTokenHandler jwtSecurityTokenHandler = new JwtSecurityTokenHandler();

            byte[] keys = Encoding.ASCII.GetBytes(_appSettings.Secret);

            Claim[] claims = new[] {
                new Claim(JwtRegisteredClaimNames.Sub, userModel.UserName),
                new Claim(ClaimTypes.NameIdentifier, userModel.ID.ToString()),
                new Claim("id", userModel.ID.ToString()),
                new Claim(ClaimTypes.Name, userModel.FullName ?? ""),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            JwtSecurityToken jwtSecurityToken = new JwtSecurityToken
            (
                issuer: referer ?? "",
                audience: referer ?? "",
                claims: claims,
                expires: DateTime.UtcNow.AddDays(ConfigConstants.User.EXPIRED_LOGIN_DAY),
                signingCredentials: new SigningCredentials(new SymmetricSecurityKey(keys), SecurityAlgorithms.HmacSha256Signature)
            );

            // var token = tokenHandler.w(tokenDescriptor);
            // tokenHandler.CreateClaimsIdentity();

            return jwtSecurityTokenHandler.WriteToken(jwtSecurityToken);
        }

        public void ClearCache(string id)
        {
            var Key = string.Format(CacheKeyConstants.User.UserLogin, id);

            _cacheService.ClearStartsWith(Key);
        }

        public User GetUserCurrent()
        {
            try
            {
                string userId = string.Empty;

                userId = _contextAccessor.HttpContext.User?.FindFirst("sub")?.Value;

                if (string.IsNullOrWhiteSpace(userId))
                {
                    userId = _contextAccessor.HttpContext.User.FindFirst("id")?.Value;
                }

                return GetCacheUser(userId);
            }
            catch (Exception ex)
            {
                return new User();
            }
        }

        public UserModel GetUserCurrent2()
        {
            try
            {
                string userId = string.Empty;

                userId = _contextAccessor.HttpContext.User?.FindFirst("sub")?.Value;

                if (string.IsNullOrWhiteSpace(userId))
                {
                    userId = _contextAccessor.HttpContext.User.FindFirst("id")?.Value;
                }

                return GetCacheUser2(userId);
            }
            catch (Exception ex)
            {
                return new UserModel();
            }
        }

        public User CheckForgotPass(string url)
        {
            try
            {
                var regexSlash = new Regex("%2f");

                var regexEqual = new Regex("%3d");

                url = regexSlash.Replace(url, "/");

                url = regexEqual.Replace(url, "=");

                List<string> args = StringHelper.DecrypParamUrl(ConfigConstants.KEY_CRYPTO, url);

                User user = Find(" (Email LIKE @SENDTO OR Phone LIKE @SENDTO) AND VerifyiedCode = @CODE AND LEN(VerifyiedCode) = 6 ",
                    new
                    {
                        SENDTO = args[0],
                        CODE = args[1]
                    });
                return user;
            }
            catch (Exception)
            {
                return null;
            }
        }

        public User UserCurrent()
        {
            return null;
        }

        public string Currency(string id)
        {
            string currency = _iCore2Context.Query<string>("SELECT N.Currency FROM Nations AS N LEFT JOIN Users AS U ON N.ID = U.NationID WHERE U.ID = @ID", new
            {
                ID = id
            }).FirstOrDefault();

            return string.IsNullOrEmpty(currency) ? NationConstants.Currency.Vnd : currency;
        }

        //public string SignUpClient(SignUpClientJS signUpClientJS, string passwordHash)
        //{
        //    string id = Guid.NewGuid().ToString();

        //    string roleId = _iRoleService.GetRoleIDClient();

        //    int insertUser = _iCore2Context.Execute("INSERT INTO Users (ID, UserName, PasswordHash, FullName, Email, PhoneNumber, [Status], Address, CreatedDate, CreatedBy, RoleID) VALUES (@Id, @UserName, @PasswordHash, @FullName, @Email, @PhoneNumber, @Status, @Address, @CreatedDate, @CreatedBy, @RoleID)", new
        //    {
        //        Id = id,
        //        UserName = signUpClientJS.UserName,
        //        PasswordHash = passwordHash,
        //        FullName = signUpClientJS.FullName,
        //        Email = signUpClientJS.Email,
        //        PhoneNumber = signUpClientJS.PhoneNumber,
        //        Status = (int)UserConstants.Statuses.Enable,
        //        Address = signUpClientJS.Address,
        //        CreatedDate = DateTime.Now,
        //        CreatedBy = id,
        //        RoleID = roleId
        //    });

        //    if (insertUser <= 0)
        //    {
        //        id = "";
        //    }

        //    return id;
        //}

        public void BlockPermanent(string id, UserConstants.BlockTypes blockType)
        {
            _iCore2Context.Execute("UPDATE Users SET BlockDate = @BlockDate, [Status] = @Status, BlockType = @BlockType WHERE ID = @ID", new
            {
                ID = id,
                Status = (int)UserConstants.Statuses.Disable,
                BlockDate = DateTime.Now,
                BlockType = (int)blockType
            });
        }

        public void BlockTemporaryWrongPassword(string id)
        {
            DateTime blockFromDate = DateTime.Now;
            DateTime blockToDate = blockFromDate.AddMinutes(ConfigConstants.User.BlockTemporaryMinuteWrongPassword);

            _iCore2Context.Execute("UPDATE Users SET BlockDate = @BlockDate, [Status] = @Status, BlockType = @BlockType WHERE ID = @ID", new
            {
                ID = id,
                Status = (int)UserConstants.Statuses.DisableTemporary,
                BlockDate = DateTime.Now,
                BlockType = (int)UserConstants.BlockTypes.WrongPassword,
                BlockFromDate = blockFromDate,
                BlockToDate = blockToDate
            });
        }

        public UserModel Get(string id)
        {
            return _iCore2Context.Query<UserModel>("SELECT * FROM Users WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();
        }

        public bool ChangePassword(string id, string passwordHash)
        {
            int changePassword = _iCore2Context.Execute("UPDATE Users SET PasswordHash = @PasswordHash, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID", new
            {
                ID = id,
                PasswordHash = passwordHash,
                ModifiedDate = DateTime.Now,
                ModifiedBy = id
            });

            return changePassword > 0 ? true : false;
        }

        public UserModel GetByUserName(string userName)
        {
            return _iCore2Context.Query<UserModel>("SELECT * FROM Users WHERE UserName = @UserName AND ISNULL(IsDeleted, 0) = 0", new
            {
                UserName = userName
            }).FirstOrDefault();
        }

        public string Create(UserModel userModel, IDbTransaction iDBTransaction = null)
        {
            string id = string.IsNullOrEmpty(userModel.ID) ? Guid.NewGuid().ToString() : userModel.ID;

            int execute = _iCore2Context.ExecuteWithTransaction("INSERT INTO Users (ID, Fullname, UserName, PasswordHash, [Status], RoleID, CreatedDate, CreatedBy) VALUES (@ID, @FullName, @UserName, @PasswordHash, @Status, @RoleID, @CreatedDate, @CreatedBy)", new
            {
                ID = id,
                FullName = userModel.FullName,
                UserName = userModel.UserName,
                PasswordHash = userModel.PasswordHash,
                Status = userModel.Status,
                RoleID = userModel.RoleID,
                CreatedDate = userModel.CreatedDate,
                CreatedBy = userModel.CreatedBy
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool CheckExistUserName(string username)
        {
            username = username.ToLower();

            int execute = _iCore2Context.Query<int>("SELECT COUNT(1) FROM Users WHERE LOWER(UserName) = @UserName AND ISNULL(IsDeleted, 0) = 0", new
            {
                UserName = username
            }).FirstOrDefault();

            return execute > 0 ? true : false;
        }

        public bool Update(UserModel userModel, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE Users SET FullName = @FullName, PasswordHash = @PasswordHash, [Status] = @Status, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy, UserName = @UserName, RoleID = @RoleID WHERE ID = @ID", new
            {
                ID = userModel.ID,
                FullName = userModel.FullName,
                PasswordHash = userModel.PasswordHash,
                Status = userModel.Status,
                ModifiedDate = userModel.ModifiedDate,
                ModifiedBy = userModel.ModifiedBy,
                UserName = userModel.UserName,
                RoleID = userModel.RoleID
            }, iDBTransaction);

            return execute > 0 ? true : false;
        }

        public bool CheckExistUserNameWithoutID(string username, string id)
        {
            username = username.ToLower();

            int execute = _iCore2Context.Query<int>("SELECT COUNT(1) FROM Users WHERE LOWER(UserName) = @UserName AND ISNULL(IsDeleted, 0) = 0 AND ID != @ID", new
            {
                UserName = username,
                ID = id
            }).FirstOrDefault();

            return execute > 0 ? true : false;
        }

        public bool CheckExistEmailWithoutID(string email, string id)
        {
            email = email.ToLower();

            int execute = _iCore2Context.Query<int>("SELECT COUNT(1) FROM Staffs AS S JOIN Users AS U ON U.ID = UserID WHERE LOWER(S.Email) = @Email AND S.ID !=  @ID AND ISNULL(U.IsDeleted, 0) = 0", new
            {
                Email = email,
                ID = id
            }).FirstOrDefault();

            return execute > 0 ? true : false;
        }

        public bool CheckExistPhoneNumberWithoutID(string phoneNumber, string id)
        {
            phoneNumber = phoneNumber.ToLower();

            int execute = _iCore2Context.Query<int>("SELECT COUNT(1) FROM Staffs AS S JOIN Users AS U ON U.ID = UserID WHERE LOWER(S.PhoneNumber) = @PhoneNumber AND S.ID !=  @ID AND ISNULL(U.IsDeleted, 0) = 0", new
            {
                PhoneNumber = phoneNumber,
                ID = id
            }).FirstOrDefault();

            return execute > 0 ? true : false;
        }

        public string GetPassword(string id)
        {
            string password = _iCore2Context.Query<string>("SELECT PasswordHash FROM Users WHERE ID = @ID", new
            {
                ID = id
            }).FirstOrDefault();

            return password;
        }

        public bool CheckExist(string id)
        {
            int count = _connection.Query<int>("SELECT COUNT(ID) FROM Users WHERE ID = @ID AND ISNULL(IsDeleted, 0) = 0", new
            {
                ID = id
            }).FirstOrDefault();

            return count > 0 ? true : false;
        }

        public async Task<bool> CheckPassword(string userId, string password)
        {
            try
            {
                string checkPasswordUrl = _apiConfiguration.ApiBaseUrl + "/CheckPassword";

                object body = new
                {
                    userId = userId,
                    password = password
                };

                string json = JsonConvert.SerializeObject(body);

                StringContent stringContent = new StringContent(json, Encoding.UTF8, "application/json");

                HttpClient httpClient = new HttpClient();

                HttpResponseMessage httpResponseMessage = await httpClient.PatchAsync(checkPasswordUrl, stringContent);

                httpResponseMessage.EnsureSuccessStatusCode();

                string result = await httpResponseMessage.Content.ReadAsStringAsync();

                bool isValidPassword = JsonConvert.DeserializeObject<bool>(result);

                return isValidPassword;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public List<UserModel> GetAllUsersButDiffCreatedBy(string createdBy)
        {
            List<UserModel> list = _iCore2Context.Query<UserModel>($@"
                SELECT * FROM Users WHERE ID != @createdBy AND ISNULL(IsDeleted, 0) = 0
            ", new
            {
                createdBy
            }).ToList();

            return list;
        }

        public List<UserModel> GetAllUsers()
        {
            List<UserModel> list = _iCore2Context.Query<UserModel>($@"
                SELECT * FROM Users WHERE ISNULL(IsDeleted, 0) = 0
            ").ToList();

            return list;
        }

        public string GetUserIdAdmin()
        {
            return _iCore2Context.Query<string>($@"
               select UserID from UserConcurrentlies UC
                left join Roles R on r.ID = uc.RoleID
                where R.IsAdmin = 1").FirstOrDefault();
        }
    }
}
