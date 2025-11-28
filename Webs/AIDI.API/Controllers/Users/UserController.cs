using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.LogManipulations.Logs;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Providers;
using AIDI.Core.Services.TaskDepartmentService;
using AIDI.Core.Services.Users;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helper;
using AIDI.JS.Users;
using AIDI.Model.Config;
using AIDI.Model.Databases.Departments;
using AIDI.Model.Databases.Stories;
using AIDI.Model.Databases.Users;
using IdentityServer4.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using static AIDI.Define.LanguageConstants.KeyFiles;
using static IdentityServer4.Models.IdentityResources;

namespace AIDI.API.Controllers.Users
{
    public class UserController : CMSController
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IUserService _iUserService;
        private readonly ILogActionService _iLogActionService;
        private readonly ITaskDepartmentService _iTaskDepartmentService;

        public UserController(IHttpContextAccessor accessor, ICore2Context iCore2Context, IUserService iUserService, ILogActionService iLogActionService, ITaskDepartmentService taskDepartmentService) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iUserService = iUserService;
            _iLogActionService = iLogActionService;
            _iTaskDepartmentService = taskDepartmentService;
        }

        /// <summary>
        /// Lấy danh sách tài khoản dropdown
        /// </summary>
        [HttpGet("GetListDropdown")]
        public IActionResult GetListDropdown()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<UserModel> users = _iCore2Context.Query<UserModel>("EXEC SP_GetListUserDropdown", new
                {
                     
                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    users = users
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("GetListUserDropdownWithInfo")]
        public IActionResult GetListUserDropdownWithInfo(int FullRole = 0)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<UserModel> users = _iCore2Context.Query<UserModel>("EXEC SP_GetListUserDropdownWithInfo @FullRole", new
                {
                    FullRole
                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    users = users
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy danh sách tài khoản dropdown theo phong ban
        /// </summary>
        [HttpGet("GetListDropdownByDepartment")]
        public IActionResult GetListDropdownByDepartment(string departmentId)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<UserModel> users = _iCore2Context.Query<UserModel>("EXEC SP_GetListUserDropdownByDepartment @departmentId, @CurrentUserID", new
                {
                    departmentId = departmentId,
                    CurrentUserID = CurrentUser.UserID,
                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    users = users
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy danh sách tài khoản dropdown cấp trên theo phong ban
        /// </summary>
        [HttpGet("GetListDropdownByDepartmentBoss")]
        public IActionResult GetListDropdownByDepartmentBoss()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<UserModel> users = _iCore2Context.Query<UserModel>("EXEC SP_GetListUserDropdownByDepartment_Boss @CurrentUserID", new
                {
                    CurrentUserID = CurrentUser.UserID,
                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    users = users
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Thay đổi mật khẩu tài khoản
        /// </summary>
        /// <param name="changePasswordJS"></param>
        /// <returns></returns>
        [HttpPut("ChangePassword")]
        public IActionResult ChangePassword([FromBody] ChangePasswordJS changePasswordJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (currentUser == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.User.NotFound, headerLanguage));
                }

                if (changePasswordJS == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.DataInvalid, headerLanguage));
                }

                if (string.IsNullOrEmpty(changePasswordJS.PasswordNew))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ChangePassword.EmptyPasswordNew, headerLanguage));
                }

                if (string.IsNullOrEmpty(changePasswordJS.PasswordNewAgain))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ChangePassword.EmptyPasswordNewAgain, headerLanguage));
                }

                if (string.IsNullOrEmpty(changePasswordJS.PasswordOld))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ChangePassword.EmptyPasswordOld, headerLanguage));
                }

                if (!PasswordUtil.CheckValid(changePasswordJS.PasswordNew))
                {
                    string message = CheckDataMessageConstants.Global.PASSWORD_INVALID();

                    return ResponseServerExtension.Failure(this, message: message);
                }

                UserModel user = _iUserService.Get(currentUser.ID);

                if (user == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ChangePassword.UserNotFound, headerLanguage));
                }

                if (user.PasswordHash != PasswordUtil.CreateMD5Hash(changePasswordJS.PasswordOld))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ChangePassword.PasswordOldNotMatch, headerLanguage));
                }

                string passwordHash = PasswordUtil.CreateMD5Hash(changePasswordJS.PasswordNew);

                bool changePassword = _iUserService.ChangePassword(user.ID, passwordHash);

                if (!changePassword)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ChangePassword.Failure, headerLanguage));
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.User, ActionConstants.User.ChangePassword), LogActionConstants.Content.User.ChangePassword(currentUser.UserName), DateTime.Now, HttpContext, currentUser.ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ChangePassword.Successfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Cập nhật thông tin tài khoản
        /// </summary>
        /// <param name="updateInfoJS"></param>
        /// <returns></returns>
        [HttpPut("UpdateInfo")]
        public IActionResult UpdateInfo([FromBody] UpdateInfoJS updateInfoJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                UserModel currentUser = _iUserService.GetUserCurrent2();

                if (currentUser == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.User.NotFound, headerLanguage));
                }

                if (updateInfoJS == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.DataInvalid, headerLanguage));
                }

                if (string.IsNullOrEmpty(updateInfoJS.FullName))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.UpdateInfo.EmptyFullName, headerLanguage));
                }

                if (string.IsNullOrEmpty(updateInfoJS.PhoneNumber))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.UpdateInfo.EmptyPhoneNumber, headerLanguage));
                }

                if (string.IsNullOrEmpty(updateInfoJS.Email))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.UpdateInfo.EmptyEmail, headerLanguage));
                }

                if (string.IsNullOrEmpty(updateInfoJS.Address))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.UpdateInfo.EmptyAddress, headerLanguage));
                }

                int checkExistUser = _iCore2Context.Query<int>("SELECT COUNT(1) FROM Users WHERE ID = @ID", new
                {
                    ID = currentUser.ID
                }).FirstOrDefault();

                if (checkExistUser <= 0)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.UpdateInfo.UserNotFound, headerLanguage));
                }

                _iCore2Context.Execute("UPDATE Users SET FullName = @FullName, Email = @Email, Address = @Address, PhoneNumber = @PhoneNumber WHERE ID = @ID", new
                {
                    ID = currentUser.ID,
                    FullName = updateInfoJS.FullName,
                    Email = updateInfoJS.Email,
                    Address = updateInfoJS.Address,
                    PhoneNumber = updateInfoJS.PhoneNumber
                });

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.User, ActionConstants.User.UpdateInfo), LogActionConstants.Content.User.ChangePassword(currentUser.UserName), DateTime.Now, HttpContext, currentUser.ID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.UpdateInfo.Successfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("getlistuserdropdowncanassigntask")]
        public IActionResult Getlistuserdropdowncanassigntask()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<UserModel> users = _iCore2Context.Query<UserModel>("EXEC spGetlistuserdropdownCanassigntask", new
                {

                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    users = users
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy danh sách tài khoản dropdown cho chats
        /// </summary>
        [HttpGet("GetlistdropdownForChats")]
        public IActionResult GetlistdropdownForChats()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                List<UserModel> users = _iCore2Context.Query<UserModel>("EXEC SP_GetListUserDropdownForChats", new
                {

                }).ToList();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    users = users
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("GetUserIDLeadIsPOAD")]
        public IActionResult GetUserIDLeadIsPOAD()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userID = _iTaskDepartmentService.GetUserIDLeadIsPOAD();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = userID;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
