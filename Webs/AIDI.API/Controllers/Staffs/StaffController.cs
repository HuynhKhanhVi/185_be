using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Configurations;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Permissions;
using AIDI.Core.Services.Provinces;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.StaffFiles;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Staffs;
using AIDI.Model.Config;
using AIDI.Model.Databases.Roles;
using AIDI.Model.Databases.RolesDepartments;
using AIDI.Model.Databases.StaffFiles;
using AIDI.Model.Databases.Staffs;
using AIDI.Model.Databases.TaskFiles;
using AIDI.Model.Databases.TaskHistories;
using AIDI.Model.Databases.Tasks;
using AIDI.Model.Databases.UserConcurrentlies;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.Model.Systems.Staffs;
using AIDI.ViewModel.Staffs;
using IdentityModel.Client;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace AIDI.API.Controllers.Staffs
{
    //[AuthenticateJWT]
    //[ClaimRequirement(role: RoleConstants.Roles.Admin)]
    public class StaffController : CMSController
    {
        private readonly IConfiguration _configuration;
        private readonly IProvinceService _iProvinceService;
        private readonly IDistrictService _iDistrictService;
        private readonly IWardService _iWardService;
        private readonly IStaffService _iStaffService;
        private readonly IUserService _iUserService;
        private readonly IWebHostEnvironment _iWebHostEnvironment;
        private readonly ILogActionService _iLogActionService;
        private readonly ICore2Context _iCore2Context;
        private readonly IUserConcurrentlyService _iUserConcurrentlyService;
        private readonly IPermissionService _iPermissionService;
        private readonly IRolesDepartmentService _iRolesDepartmentService;
        private readonly IStaffFileService _iStaffFileService;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        private readonly ISignalRHelperService _iSignalRHelperService;
        private readonly IAppSettings _iAppSettings;

        public StaffController(
            IHttpContextAccessor accessor,
            IConfiguration configuration,
            IProvinceService iProvinceService,
            IDistrictService iDistrictService,
            IWardService iWardService,
            IStaffService iStaffService,
            IUserService iUserService,
            IWebHostEnvironment iWebHostEnvironment,
            ILogActionService iLogActionService,
            ICore2Context iCore2Context,
            IUserConcurrentlyService iUserConcurrentlyService,
            IPermissionService iPermissionService,
            IRolesDepartmentService iRolesDepartmentService,
            IStaffFileService iStaffFileService,
            ICloudCDNUploadQueueService iCloudCDNUploadQueueService,
            ISignalRHelperService iSignalRHelperService,
            IAppSettings iAppSettings
            ) : base(accessor)
        {
            _configuration = configuration;
            _iProvinceService = iProvinceService;
            _iDistrictService = iDistrictService;
            _iWardService = iWardService;
            _iStaffService = iStaffService;
            _iUserService = iUserService;
            _iWebHostEnvironment = iWebHostEnvironment;
            _iLogActionService = iLogActionService;
            _iCore2Context = iCore2Context;
            _iUserConcurrentlyService = iUserConcurrentlyService;
            _iPermissionService = iPermissionService;
            _iRolesDepartmentService = iRolesDepartmentService;
            _iStaffFileService = iStaffFileService;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
            _iSignalRHelperService = iSignalRHelperService;
            _iAppSettings = iAppSettings;
        }

        /// <summary>
        /// Lấy danh sách người dùng để hiển thị bộ lọc thư mục
        /// </summary>
        [HttpGet("GetListDropdown_FilterFolder")]
        [Authorize]
        public IActionResult GetListDropdown_FilterFolder()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<StaffModel> users = _iStaffService.GetListDropdown_FilterFolder();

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
        /// Sửa tài khoản/nhân viên
        /// </summary>
        [HttpPut("Update")]
        [Authorize(FunctionConstants.Staff, ActionConstants.Edit)]
        public async Task<IActionResult> Update([FromForm] StaffUpdateJs staffUpdateJs)
        {
            try
            {

                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                bool checkIsDirector = false;

                if (staffUpdateJs == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.DataInvalid, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffUpdateJs.ID))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.NotExist, headerLanguage));
                }

                StaffModel staff = _iCore2Context.Query<StaffModel>("SELECT ID, UserID, Avatar, Sign, Stamp, UserID, SignEncrypted, StampEncrypted, Email FROM Staffs WHERE ID = @ID", new
                {
                    ID = staffUpdateJs.ID
                }).FirstOrDefault();

                UserModel user = _iCore2Context.Query<UserModel>("SELECT ID, UserName, [Status] FROM Users WHERE ID = @ID", new
                {
                    ID = staff.UserID
                }).FirstOrDefault();

                if (staff == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.NotExist, headerLanguage));
                }

                if (!string.IsNullOrEmpty(staffUpdateJs.UserName))
                {
                    //if (!UserNameUtil.CheckValid(staffUpdateJs.UserName))
                    //{
                    //    string message = CheckDataMessageConstants.Global.USERNAME_INVALID();

                    //    errors.Add(UserModel.NameOf_UserName, message);
                    //}
                    //else
                    //{
                    //    bool checkExistUsername = _iUserService.CheckExistUserNameWithoutID(staffUpdateJs.UserName, staff.UserID);

                    //    if (checkExistUsername)
                    //    {
                    //        errors.Add(UserModel.NameOf_UserName, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.ExistUsername, headerLanguage));
                    //    }
                    //}
                }
                else
                {
                    errors.Add(UserModel.NameOf_UserName, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyUserName, headerLanguage));
                }

                if (!string.IsNullOrEmpty(staffUpdateJs.Password))
                {
                    if (!PasswordUtil.CheckValid(staffUpdateJs.Password))
                    {
                        string message = CheckDataMessageConstants.Global.PASSWORD_INVALID();

                        errors.Add(UserModel.NameOf_PasswordHash, message);
                    }
                }

                if (string.IsNullOrEmpty(staffUpdateJs.FirstName))
                {
                    errors.Add(StaffModel.NameOf_FirstName, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyFirstName, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffUpdateJs.LastName))
                {
                    errors.Add(StaffModel.NameOf_LastName, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyLastName, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffUpdateJs.PhoneNumber))
                {
                    errors.Add(StaffModel.NameOf_PhoneNumber, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPhoneNumber, headerLanguage));
                }
                else
                {
                    if (!PhoneNumberUtil.CheckValidVietnamese(staffUpdateJs.PhoneNumber))
                    {
                        errors.Add(StaffModel.NameOf_PhoneNumber, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.InvalidPhoneNumber, headerLanguage));
                    }
                    else
                    {
                        //bool checkExistPhoneNumber = _iUserService.CheckExistPhoneNumberWithoutID(staffUpdateJs.PhoneNumber, staff.ID);

                        //if (checkExistPhoneNumber)
                        //{
                        //    errors.Add(StaffModel.NameOf_PhoneNumber, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.ExistPhoneNumber, headerLanguage));
                        //}
                    }
                }

                if (string.IsNullOrEmpty(staffUpdateJs.Email))
                {
                    errors.Add(StaffModel.NameOf_Email, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyEmail, headerLanguage));
                }
                else
                {
                    if (!EmailUtil.CheckValid(staffUpdateJs.Email))
                    {
                        errors.Add(StaffModel.NameOf_Email, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.InvalidEmail, headerLanguage));
                    }
                    else
                    {
                        //bool checkExistEmail = _iUserService.CheckExistEmailWithoutID(staffUpdateJs.Email, staff.ID);

                        //if (checkExistEmail)
                        //{
                        //    errors.Add(StaffModel.NameOf_Email, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.ExistEmail, headerLanguage));
                        //}
                    }
                }

                if (string.IsNullOrEmpty(staffUpdateJs.ProvinceID))
                {
                    errors.Add(StaffModel.NameOf_ProvinceID, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyProvince, headerLanguage));
                }
                else
                {
                    bool checkExistProvince = _iProvinceService.CheckExist(staffUpdateJs.ProvinceID);

                    if (!checkExistProvince)
                    {
                        errors.Add(StaffModel.NameOf_ProvinceID, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.NotExistProvince, headerLanguage));
                    }
                }

                if (string.IsNullOrEmpty(staffUpdateJs.DistrictID))
                {
                    errors.Add(StaffModel.NameOf_DistrictID, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyDistrict, headerLanguage));
                }
                else
                {
                    bool checkExistDistrict = _iDistrictService.CheckExist(staffUpdateJs.DistrictID);

                    if (!checkExistDistrict)
                    {
                        errors.Add(StaffModel.NameOf_DistrictID, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.NotExistDistrict, headerLanguage));
                    }
                }

                if (string.IsNullOrEmpty(staffUpdateJs.WardID))
                {
                    errors.Add(StaffModel.NameOf_WardID, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyWard, headerLanguage));
                }
                else
                {
                    bool checkExistWard = _iWardService.CheckExist(staffUpdateJs.WardID);

                    if (!checkExistWard)
                    {
                        errors.Add(StaffModel.NameOf_WardID, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.NotExistWard, headerLanguage));
                    }
                }

                if (string.IsNullOrEmpty(staffUpdateJs.Address))
                {
                    errors.Add(StaffModel.NameOf_Address, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyAddress, headerLanguage));
                }

                List<UserConcurrentlyModel> userConcurrentlies = new List<UserConcurrentlyModel>();

                List<RoleModel> roles = _iCore2Context.Query<RoleModel>("EXEC SP_GetListRole", new
                {

                }).ToList();

                if (string.IsNullOrEmpty(staffUpdateJs.Positions))
                {
                    errors.Add(StaffModel.NameOf_Position, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPosition, headerLanguage));
                }
                else
                {
                    List<PositionCreateJs> positionModels = JsonConvert.DeserializeObject<List<PositionCreateJs>>(staffUpdateJs.Positions);

                    if (positionModels == null || positionModels.Count <= 0)
                    {
                        errors.Add(StaffModel.NameOf_Position, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPosition, headerLanguage));
                    }


                    for (int i = 0; i < positionModels.Count; i++)
                    {
                        foreach (var itemRoles in roles)
                        {
                            if (itemRoles.ID == positionModels[i].RoleID)
                            {
                                if (itemRoles.IsDirector == true)
                                {
                                    checkIsDirector = true;
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(positionModels[i].RoleID))
                        {
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPositionJob, headerLanguage));
                        }

                        if (string.IsNullOrEmpty(positionModels[i].OrganizationID))
                        {
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPositionOrganization, headerLanguage));
                        }

                        if (!checkIsDirector && string.IsNullOrEmpty(positionModels[i].DepartmentID))
                        {
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPositionDepartment, headerLanguage));
                        }

                        userConcurrentlies.Add(new UserConcurrentlyModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            UserID = staff.UserID,
                            RoleID = positionModels[i].RoleID,
                            DepartmentID = positionModels[i].DepartmentID,
                            OrganizationID = positionModels[i].OrganizationID
                        });
                    }
                }

                if (errors.Count > 0)
                {
                    return ResponseServerExtension.Failure2(this, message: null, errors: errors);
                }

                #region Update identity
                if (user.Status != staffUpdateJs.Status || staff.Email != staffUpdateJs.Email)
                {
                    var apiConfiguration = _configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>();

                    var obj = new
                    {
                        Id = user.ID,
                        IsEnabled = staffUpdateJs.Status == 1,
                        Email= staffUpdateJs.Email,
                        NormalizedEmail = staffUpdateJs.Email.ToUpper()
                    };

                    var request = HttpContext.Request;

                    var token = request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

                    HttpClient httpClient = new HttpClient();

                    httpClient.BaseAddress = new Uri(apiConfiguration.AdminApiUlr);

                    httpClient.SetBearerToken(token);

                    string jsonContent = JsonConvert.SerializeObject(obj);

                    StringContent httpContent = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

                    var response = await httpClient.PostAsync(string.Format(ApiServerContanst.USER_UPDATE), httpContent);

                    var resultCall = response;

                    var json = resultCall.Content.ReadAsStringAsync().Result;

                    var resultData = JsonConvert.DeserializeObject<object>(json);

                    var resultCheckData = JsonConvert.DeserializeObject<ServerResult>(json);

                    var stringData = (resultData ?? "").ToString();

                    var jsonData = System.Text.Json.JsonSerializer.Deserialize<object>(stringData);

                    if (staffUpdateJs.Status == 0 && response.IsSuccessStatusCode && resultCheckData.StatusCode == 200)
                    {
                        await _iSignalRHelperService.SendNotificationForLogout(staff.UserID, "LOGOUT");
                    }
                }
                #endregion

                string staffId = staffUpdateJs.ID;

                //string avatar = staff.Avatar;
                //string sign = staff.Sign;
                //string stamp = staff.Stamp;




                List<StaffFileModel> staffFiles = new List<StaffFileModel>();

                List<int> listDeleteFiles = new List<int>();

                try
                {
                    ResponseUploadFileModel responseUploadFile = null;
                    UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                    IFormFile avatarFile = Request.Form.Files["avatar"];

                    if (avatarFile != null)
                    {
                        if (!FileUtil.CheckSizeImage(avatarFile))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        if (!FileUtil.CheckValidImageAvatar(avatarFile))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_AVATAR_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        listDeleteFiles.Add((int)StaffConstants.TypeFile.Avatar);

                        string folder = PathConstant.Staff.Avatar.Replace("{0}", staffId);

                        uploadFileJS.File = avatarFile;
                        uploadFileJS.IsPrivate = false;
                        uploadFileJS.Folder = folder;
                        responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);
                        if (responseUploadFile.Status == 200)
                        {
                            staffFiles.Add
                            (
                            new StaffFileModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                StaffID = staffId,
                                File = responseUploadFile.Data.Path,
                                FileName = responseUploadFile.Data.Name,
                                Size = FileUtil.GetSizeMB(avatarFile),
                                Extension = FileUtil.GetExtension(avatarFile),
                                CreatedBy = CurrentUser.UserID,
                                Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(avatarFile)),
                                TypeFile = (int)StaffConstants.TypeFile.Avatar
                            });
                        }
                        else
                        {
                            return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                        }
                    }
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyAvatarFile, headerLanguage));
                }

                string signEncrypted = staff.SignEncrypted;
                string stampEncrypted = staff.StampEncrypted;
                if (checkIsDirector)
                {
                    try
                    {
                        ResponseUploadFileModel responseUploadFile = null;
                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                        IFormFile signFile = Request.Form.Files["sign"];

                        if (signFile != null)
                        {
                            if (!FileUtil.CheckSizeImage(signFile))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            if (!FileUtil.CheckValidImage(signFile))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            listDeleteFiles.Add((int)StaffConstants.TypeFile.Sign);

                            string folder = PathConstant.Staff.Sign.Replace("{0}", staffId);

                            uploadFileJS.File = signFile;
                            uploadFileJS.IsPrivate = false;
                            uploadFileJS.Folder = folder;
                            uploadFileJS.Type = (int)CloudConstants.UploadTypes.Sign;
                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);
                            if (responseUploadFile.Status == 200)
                            {
                                string metaData = responseUploadFile.Data.MetaData;

                                SignModel staffSign = null;

                                if (!string.IsNullOrEmpty(metaData))
                                {
                                    try
                                    {
                                        staffSign = JsonConvert.DeserializeObject<SignModel>(metaData);

                                        signEncrypted = staffSign.Encrypted;

                                        responseUploadFile.Data.Path = staffSign.Path;
                                    }
                                    catch { }
                                }

                                staffFiles.Add
                                (
                                new StaffFileModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    StaffID = staffId,
                                    File = responseUploadFile.Data.Path,
                                    FileName = responseUploadFile.Data.Name,
                                    Size = FileUtil.GetSizeMB(signFile),
                                    Extension = FileUtil.GetExtension(signFile),
                                    CreatedBy = CurrentUser.UserID,
                                    Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(signFile)),
                                    TypeFile = (int)StaffConstants.TypeFile.Sign
                                });
                            }
                            else
                            {
                                return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                            }
                        }
                    }
                    catch
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptySignFile, headerLanguage));
                    }
                   
                    try
                    {
                        ResponseUploadFileModel responseUploadFile = null;
                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();
                      
                        IFormFile stampFile = Request.Form.Files["stamp"];

                        if (stampFile != null)
                        {
                            if (!FileUtil.CheckSizeImage(stampFile))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            if (!FileUtil.CheckValidImage(stampFile))
                            {
                                string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                                return ResponseServerExtension.Failure(this, message: message);
                            }

                            listDeleteFiles.Add((int)StaffConstants.TypeFile.Stamp);

                            string folder = PathConstant.Staff.Stamp.Replace("{0}", staffId);

                            uploadFileJS.File = stampFile;
                            uploadFileJS.IsPrivate = false;
                            uploadFileJS.Folder = folder;
                            uploadFileJS.Type = (int)CloudConstants.UploadTypes.Stamp;
                            responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);
                            if (responseUploadFile.Status == 200)
                            {
                                string metaData = responseUploadFile.Data.MetaData;

                                StampModel staffStamp = null;

                                if (!string.IsNullOrEmpty(metaData))
                                {
                                    try
                                    {
                                        staffStamp = JsonConvert.DeserializeObject<StampModel>(metaData);

                                        stampEncrypted = staffStamp.Encrypted;

                                        responseUploadFile.Data.Path = staffStamp.Path;
                                    }
                                    catch { }
                                }

                                staffFiles.Add
                                (
                                new StaffFileModel
                                {
                                    ID = Guid.NewGuid().ToString(),
                                    StaffID = staffId,
                                    File = responseUploadFile.Data.Path,
                                    FileName = responseUploadFile.Data.Name,
                                    Size = FileUtil.GetSizeMB(stampFile),
                                    Extension = FileUtil.GetExtension(stampFile),
                                    CreatedBy = CurrentUser.UserID,
                                    Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(stampFile)),
                                    TypeFile = (int)StaffConstants.TypeFile.Stamp
                                });
                            }
                            else
                            {
                                return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                            }
                        }
                    }
                    catch
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyStampFile, headerLanguage));
                    }
                }
                StaffModel staffModel = new StaffModel
                {
                    ID = staffUpdateJs.ID,
                    FirstName = staffUpdateJs.FirstName,
                    LastName = staffUpdateJs.LastName,
                    PhoneNumber = staffUpdateJs.PhoneNumber,
                    Email = staffUpdateJs.Email,
                    Address = staffUpdateJs.Address,
                    ProvinceID = staffUpdateJs.ProvinceID,
                    DistrictID = staffUpdateJs.DistrictID,
                    WardID = staffUpdateJs.WardID,
                    //Avatar = avatar,
                    //Stamp = stamp,
                    //Sign = sign,
                    ModifiedBy = currentUser.ID,
                    ModifiedDate = DateTime.Now,
                    SignEncrypted = signEncrypted,
                    StampEncrypted = stampEncrypted
                };


                //if (!executeStaff)
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.UpdateFailure, headerLanguage));
                //}

                UserModel userModel = new UserModel
                {
                    UserName = staffUpdateJs.UserName,
                    ID = staff.UserID,
                    FullName = staffModel.FirstName + " " + staffModel.LastName,
                    Status = staffUpdateJs.Status,
                    ModifiedBy = currentUser.ID,
                    ModifiedDate = DateTime.Now,
                    RoleID = string.Join("|", userConcurrentlies.Select(p => p.RoleID))
                };

                if (!string.IsNullOrEmpty(staffUpdateJs.Password))
                {
                    userModel.PasswordHash = PasswordUtil.CreateMD5Hash(staffUpdateJs.Password);
                }

                //bool executeUser = _iUserService.Update(userModel);

                //if (!executeUser)
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.UpdateFailure, headerLanguage));
                //}





                //if (!execute)
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
                //}

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool executeStaff = _iStaffService.Update(staffModel, iDBTransaction);

                        bool executeUser = _iUserService.Update(userModel, iDBTransaction);

                        bool excuteDeleteConcurrently = _iUserConcurrentlyService.DeleteByUser(userModel.ID, iDBTransaction);

                        bool executeCreateConcurrently = _iUserConcurrentlyService.CreateBatch(userConcurrentlies, iDBTransaction);

                        //bool executeDeleteStaffFiles = listDeleteFiles.Count() == 0 || _iStaffFileService.DeleteBatch(staffId, listDeleteFiles, iDBTransaction);

                        if (staffFiles.Count > 0)
                        {
                            _iStaffFileService.DeleteBatch(staffId, listDeleteFiles, iDBTransaction);
                        }

                        bool executeCreateStaffFiles = staffFiles.Count == 0 || _iStaffFileService.CreateBatch(staffFiles, iDBTransaction);

                        if (executeStaff && executeUser && executeCreateConcurrently && excuteDeleteConcurrently && executeCreateStaffFiles)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
                    }
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Staff, ActionConstants.Update), LogActionConstants.Content.Staff.Update(currentUser.ID, staffId), DateTime.Now, HttpContext, staffId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.UpdateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy chi tiết tài khoản/nhân viên
        /// </summary>
        [HttpGet("GetDetail")]
        [Authorize]
        public IActionResult GetDetail(string id, bool isInfo = false)
        {
            try
            {
                List<PermissionsConfig> permissions = new List<PermissionsConfig>();
                if (isInfo)
                {
                    id = CurrentUser.UserID;

                    permissions = _iPermissionService.GetPermissionsByUserId(id);
                }

                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                StaffViewModel staff = new StaffViewModel();

                staff = isInfo ? _iStaffService.GetDetailByUser(id) : _iStaffService.GetDetail(id);

                List<UserConcurrentlyModel> userConcurrentlies = new List<UserConcurrentlyModel>();

                Role roleInfo = new Role();

                if (staff != null)
                {
                    userConcurrentlies = _iUserConcurrentlyService.GetByUser(staff.UserID);
                    roleInfo = _iStaffService.GetRoleInfoByUserID(staff.UserID);
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    staff = staff,
                    userConcurrentlies = userConcurrentlies,
                    roleInfo = roleInfo,
                    permissions = isInfo ? permissions : []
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
        /// Lấy danh sách tài khoản/nhân viên
        /// </summary>
        [HttpGet("GetList")]
        [Authorize(FunctionConstants.Staff, ActionConstants.View)]
        public IActionResult GetList(int page = 1, int pageSize = PageSizeConstants.STAFF, string keyword = "")
        {
            try
            {
                page = page < 1 ? 1 : page;
                pageSize = pageSize < 1 ? PageSizeConstants.STAFF : pageSize;

                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<StaffViewModel>, int> data = _iStaffService.GetList(page, pageSize, keyword);

                List<StaffViewModel> staffs = data.Item1;
                int total = data.Item2;

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    staffs = staffs,
                    total = total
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
        /// Xóa tài khoản/nhân viên
        /// </summary>
        [HttpDelete("Delete")]
        [Authorize(FunctionConstants.Staff, ActionConstants.Delete)]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                #region Update identity

                var apiConfiguration = _configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>();

                string userID = _iStaffService.GetUserIDByStaffID(id);

                var obj = new
                {
                    Id = userID,
                    IsEnabled = false
                };

                var request = HttpContext.Request;

                var token = request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

                HttpClient httpClient = new HttpClient();

                httpClient.BaseAddress = new Uri(apiConfiguration.AdminApiUlr);

                httpClient.SetBearerToken(token);

                string jsonContent = JsonConvert.SerializeObject(obj);

                StringContent httpContent = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(string.Format(ApiServerContanst.USER_UPDATE), httpContent);

                var resultCall = response;

                var json = resultCall.Content.ReadAsStringAsync().Result;

                var resultData = JsonConvert.DeserializeObject<object>(json);

                var resultCheckData = JsonConvert.DeserializeObject<ServerResult>(json);

                var stringData = (resultData ?? "").ToString();

                var jsonData = System.Text.Json.JsonSerializer.Deserialize<object>(stringData);

                //--------

                //var apiConfiguration = _configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>();

                //var request = HttpContext.Request;

                //var token = request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();


                //HttpClient httpClient = new HttpClient();

                //httpClient.BaseAddress = new Uri(apiConfiguration.AdminApiUlr);
                //httpClient.SetBearerToken(token);



                //var obj = new
                //{
                //    Id = userID,
                //    IsEnabled = false
                //};

                //string jsonContent = JsonConvert.SerializeObject(obj);

                //StringContent httpContent = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

                //var response = await httpClient.PostAsync(string.Format(ApiServerContanst.USER_UPDATE), httpContent);

                //var resultCall = response;

                //var json = resultCall.Content.ReadAsStringAsync().Result;

                //var resultData = JsonConvert.DeserializeObject<object>(json);

                //var stringData = (resultData ?? "").ToString();

                //var jsonData = System.Text.Json.JsonSerializer.Deserialize<object>(stringData);

                #endregion



                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (response.IsSuccessStatusCode)
                {
                    bool execute = _iStaffService.Delete(id, CurrentUser.UserID);
                    if (!execute)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.DeleteFailure, headerLanguage), data: resultJs);
                    }
                }
                else
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.DeleteFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(CurrentUser.UserID, LogActionConstants.GenerateType(FunctionConstants.Staff, ActionConstants.Delete), LogActionConstants.Content.Staff.Delete(CurrentUser.UserID, id), DateTime.Now, HttpContext, id);

                await _iSignalRHelperService.SendNotificationForLogout(userID, "LOGOUT");

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.DeleteSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Tạo tài khoản/nhân viên
        /// </summary>
        [HttpPost("Create")]
        [Authorize(FunctionConstants.Staff, ActionConstants.Add)]
        public async Task<IActionResult> Create([FromForm] StaffCreateJs staffCreateJs)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (staffCreateJs == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.DataInvalid, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffCreateJs.UserName))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyUserName, headerLanguage));
                }

                if (!UserNameUtil.CheckValid(staffCreateJs.UserName))
                {
                    string message = CheckDataMessageConstants.Global.USERNAME_INVALID();

                    return ResponseServerExtension.Failure(this, message: message);
                }

                bool checkExistUsername = _iUserService.CheckExistUserName(staffCreateJs.UserName);

                if (checkExistUsername)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.ExistUsername, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffCreateJs.Password))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPassword, headerLanguage));
                }

                if (!PasswordUtil.CheckValid(staffCreateJs.Password))
                {
                    string message = CheckDataMessageConstants.Global.PASSWORD_INVALID();

                    return ResponseServerExtension.Failure(this, message: message);
                }

                if (string.IsNullOrEmpty(staffCreateJs.FirstName))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyFirstName, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffCreateJs.LastName))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyLastName, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffCreateJs.PhoneNumber))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPhoneNumber, headerLanguage));
                }

                if (!PhoneNumberUtil.CheckValidVietnamese(staffCreateJs.PhoneNumber))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.InvalidPhoneNumber, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffCreateJs.Email))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyEmail, headerLanguage));
                }

                if (!EmailUtil.CheckValid(staffCreateJs.Email))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.InvalidEmail, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffCreateJs.ProvinceID))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyProvince, headerLanguage));
                }

                bool checkExistProvince = _iProvinceService.CheckExist(staffCreateJs.ProvinceID);

                if (!checkExistProvince)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.NotExistProvince, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffCreateJs.DistrictID))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyDistrict, headerLanguage));
                }

                bool checkExistDistrict = _iDistrictService.CheckExist(staffCreateJs.DistrictID);

                if (!checkExistDistrict)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.NotExistDistrict, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffCreateJs.WardID))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyWard, headerLanguage));
                }

                bool checkExistWard = _iWardService.CheckExist(staffCreateJs.WardID);

                if (!checkExistWard)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.NotExistWard, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffCreateJs.Address))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyAddress, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffCreateJs.Positions))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPosition, headerLanguage));
                }

                List<PositionCreateJs> positionModels = JsonConvert.DeserializeObject<List<PositionCreateJs>>(staffCreateJs.Positions);

                if (positionModels == null || positionModels.Count <= 0)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPosition, headerLanguage));
                }

                string userId = Guid.NewGuid().ToString();
                List<UserConcurrentlyModel> userConcurrentlies = new List<UserConcurrentlyModel>();

                List<RolesDepartments> rolesDepartments = new List<RolesDepartments>();

                for (int i = 0; i < positionModels.Count; i++)
                {
                    if (string.IsNullOrEmpty(positionModels[i].RoleID))
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPositionJob, headerLanguage));
                    }

                    if (string.IsNullOrEmpty(positionModels[i].OrganizationID))
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPositionOrganization, headerLanguage));
                    }

                    if (string.IsNullOrEmpty(positionModels[i].DepartmentID))
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyPositionDepartment, headerLanguage));
                    }

                    userConcurrentlies.Add(new UserConcurrentlyModel
                    {
                        ID = Guid.NewGuid().ToString(),
                        UserID = userId,
                        RoleID = positionModels[i].RoleID,
                        DepartmentID = positionModels[i].DepartmentID,
                        OrganizationID = positionModels[i].OrganizationID
                    });

                    rolesDepartments.Add(new RolesDepartments
                    {
                        ID = Guid.NewGuid().ToString(),
                        RoleID = positionModels[i].RoleID,
                        DepartmentID = positionModels[i].DepartmentID,
                    });
                }

                string staffId = Guid.NewGuid().ToString();

                string avatar = "";
                string sign = "";
                string stamp = "";

                List<RoleModel> roles = _iCore2Context.Query<RoleModel>("EXEC SP_GetListRole", new
                {

                }).ToList();

                bool checkIsDirector = false;
                foreach (var item in userConcurrentlies)
                {
                    foreach (var itemRoles in roles)
                    {
                        if (itemRoles.ID == item.RoleID)
                        {
                            if (itemRoles.IsDirector == true)
                            {
                                checkIsDirector = true;
                            }
                        }
                    }
                }

                List<StaffFileModel> staffFiles = new List<StaffFileModel>();

                try
                {
                    ResponseUploadFileModel responseUploadFile = null;
                    UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                    IFormFile avatarFile = Request.Form.Files["avatar"];

                    if (avatarFile == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyAvatarFile, headerLanguage));
                    }

                    if (!FileUtil.CheckSizeImage(avatarFile))
                    {
                        string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                        return ResponseServerExtension.Failure(this, message: message);
                    }

                    if (!FileUtil.CheckValidImageAvatar(avatarFile))
                    {
                        string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_AVATAR_INVALID();

                        return ResponseServerExtension.Failure(this, message: message);
                    }

                    string folder = PathConstant.Staff.Avatar.Replace("{0}", staffId);

                    uploadFileJS.File = avatarFile;
                    uploadFileJS.IsPrivate = false;
                    uploadFileJS.Folder = folder;
                    responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);
                    if (responseUploadFile.Status == 200)
                    {
                        staffFiles.Add
                        (
                        new StaffFileModel
                        {
                            ID = Guid.NewGuid().ToString(),
                            StaffID = staffId,
                            File = responseUploadFile.Data.Path,
                            FileName = responseUploadFile.Data.Name,
                            Size = FileUtil.GetSizeMB(avatarFile),
                            Extension = FileUtil.GetExtension(avatarFile),
                            CreatedBy = CurrentUser.UserID,
                            Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(avatarFile)),
                            TypeFile = (int)StaffConstants.TypeFile.Avatar
                        });
                    }
                    else
                    {
                        return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                    }
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyAvatarFile, headerLanguage));
                }

                string signEncrypted = "";
                string stampEncrypted = "";
                if (checkIsDirector)
                {
                    try
                    {
                        ResponseUploadFileModel responseUploadFile = null;
                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                        IFormFile signFile = Request.Form.Files["sign"];

                        if (signFile == null)
                        {
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptySignFile, headerLanguage));
                        }

                        if (!FileUtil.CheckSizeImage(signFile))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        if (!FileUtil.CheckValidImage(signFile))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        string folder = PathConstant.Staff.Sign.Replace("{0}", staffId);

                        uploadFileJS.File = signFile;
                        uploadFileJS.IsPrivate = false;
                        uploadFileJS.Folder = folder;
                        uploadFileJS.Type = (int)CloudConstants.UploadTypes.Sign;

                        responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);
                        if (responseUploadFile.Status == 200)
                        {
                            string metaData = responseUploadFile.Data.MetaData;

                            SignModel staffSign = null;

                            if (!string.IsNullOrEmpty(metaData))
                            {
                                try
                                {
                                    staffSign = JsonConvert.DeserializeObject<SignModel>(metaData);

                                    signEncrypted = staffSign.Encrypted;

                                    responseUploadFile.Data.Path = staffSign.Path;
                                }
                                catch { }
                            }

                            staffFiles.Add
                            (
                            new StaffFileModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                StaffID = staffId,
                                File = responseUploadFile.Data.Path,
                                FileName = responseUploadFile.Data.Name,
                                Size = FileUtil.GetSizeMB(signFile),
                                Extension = FileUtil.GetExtension(signFile),
                                CreatedBy = CurrentUser.UserID,
                                Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(signFile)),
                                TypeFile = (int)StaffConstants.TypeFile.Sign
                            });
                        }
                        else
                        {
                            return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptySignFile, headerLanguage));
                    }


                    try
                    {
                        ResponseUploadFileModel responseUploadFile = null;
                        UploadFileJS uploadFileJS = HttpContext.GetUploadFileModelToken();

                        IFormFile stampFile = Request.Form.Files["stamp"];

                        if (stampFile == null)
                        {
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyStampFile, headerLanguage));
                        }

                        if (!FileUtil.CheckSizeImage(stampFile))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        if (!FileUtil.CheckValidImage(stampFile))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        string folder = PathConstant.Staff.Stamp.Replace("{0}", staffId);

                        uploadFileJS.File = stampFile;
                        uploadFileJS.IsPrivate = false;
                        uploadFileJS.Folder = folder;
                        uploadFileJS.Type = (int)CloudConstants.UploadTypes.Stamp;
                        responseUploadFile = await _iCloudCDNUploadQueueService.QueueUploadTask(uploadFileJS);
                        if (responseUploadFile.Status == 200)
                        {
                            string metaData = responseUploadFile.Data.MetaData;

                            StampModel staffStamp = null;

                            if (!string.IsNullOrEmpty(metaData))
                            {
                                try
                                {
                                    staffStamp = JsonConvert.DeserializeObject<StampModel>(metaData);

                                    stampEncrypted = staffStamp.Encrypted; // ← THÊM DÒNG NÀY

                                    responseUploadFile.Data.Path = staffStamp.Path;
                                }
                                catch { }
                            }

                            staffFiles.Add
                            (
                            new StaffFileModel
                            {
                                ID = Guid.NewGuid().ToString(),
                                StaffID = staffId,
                                File = responseUploadFile.Data.Path,
                                FileName = responseUploadFile.Data.Name,
                                Size = FileUtil.GetSizeMB(stampFile),
                                Extension = FileUtil.GetExtension(stampFile),
                                CreatedBy = CurrentUser.UserID,
                                Type = (int)FileUtil.GetFileType(FileUtil.GetExtension(stampFile)),
                                TypeFile = (int)StaffConstants.TypeFile.Stamp
                            });
                        }
                        else
                        {
                            return ResponseServerExtension.Failure(this, message: responseUploadFile.Message ?? LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.UploadFileFailure, headerLanguage), data: resultJs);
                        }

                    }
                    catch
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyStampFile, headerLanguage));
                    }
                }



                //if (!executeStaffFile)
                //{
                //    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
                //}

                StaffModel staffModel = new StaffModel
                {
                    FirstName = staffCreateJs.FirstName,
                    LastName = staffCreateJs.LastName,
                    PhoneNumber = staffCreateJs.PhoneNumber,
                    Email = staffCreateJs.Email,
                    Address = staffCreateJs.Address,
                    ProvinceID = staffCreateJs.ProvinceID,
                    DistrictID = staffCreateJs.DistrictID,
                    WardID = staffCreateJs.WardID,
                    Avatar = avatar,
                    Stamp = stamp,
                    Sign = sign,
                    UserID = "",
                    CreatedBy = CurrentUser.UserID,
                    CreatedDate = DateTime.Now,
                    ID = staffId,
                    SignEncrypted = signEncrypted,
                    StampEncrypted = stampEncrypted
                };


                if (string.IsNullOrEmpty(staffId))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
                }

                string roleId = string.Join("|", positionModels.Select(p => p.RoleID));

                UserModel userModel = new UserModel
                {
                    ID = userId,
                    FullName = staffModel.FirstName + " " + staffModel.LastName,
                    UserName = staffCreateJs.UserName,
                    PasswordHash = PasswordUtil.CreateMD5Hash(staffCreateJs.Password),
                    Status = staffCreateJs.Status,
                    CreatedBy = CurrentUser.UserID,
                    CreatedDate = DateTime.Now,
                    RoleID = roleId
                };

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool executeStaffFile = _iStaffFileService.CreateBatch(staffFiles, iDBTransaction);
                        staffId = _iStaffService.Create(staffModel, iDBTransaction);
                        userId = _iUserService.Create(userModel, iDBTransaction);

                        if (!string.IsNullOrEmpty(staffId) && executeStaffFile && !string.IsNullOrEmpty(userId))
                        {
                            iDBTransaction.Commit();
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
                    }
                }

                #region Create User Identity
                var apiConfiguration = _configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>();

                UserModelCreate userModelCreate = new UserModelCreate
                {
                    Id = userId,
                    UserName = staffCreateJs.UserName,
                    Password = staffCreateJs.Password,
                    ConfirmPassword = staffCreateJs.Password,
                    Email = staffCreateJs.Email,
                };

                var request = HttpContext.Request;

                var token = request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

                HttpClient httpClient = new HttpClient();

                httpClient.BaseAddress = new Uri(apiConfiguration.AdminApiUlr);

                httpClient.SetBearerToken(token);

                string jsonContent = JsonConvert.SerializeObject(userModelCreate);

                StringContent httpContent = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(string.Format(ApiServerContanst.USER), httpContent);

                var resultCall = response;

                var json = resultCall.Content.ReadAsStringAsync().Result;

                var resultData = JsonConvert.DeserializeObject<object>(json);

                var resultCheckData = JsonConvert.DeserializeObject<ServerResult>(json);

                var stringData = (resultData ?? "").ToString();

                var jsonData = System.Text.Json.JsonSerializer.Deserialize<object>(stringData);

                #endregion

                if (response.IsSuccessStatusCode && resultCheckData.StatusCode == 200)
                {


                    if (string.IsNullOrEmpty(userId))
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
                    }

                    bool execute = _iStaffService.UpdateUserID(staffId, userId);

                    execute = _iUserConcurrentlyService.Create(userConcurrentlies);
                    execute = _iRolesDepartmentService.Create(rolesDepartments);


                    if (!execute)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
                    }

                    _iLogActionService.SaveLog(CurrentUser.UserID, LogActionConstants.GenerateType(FunctionConstants.Staff, ActionConstants.Create), LogActionConstants.Content.Staff.Create(CurrentUser.UserID, staffId), DateTime.Now, HttpContext, staffId);

                    resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                    resultJs.data = null;

                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateSuccessfully, headerLanguage), data: resultJs);
                }
                else
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
                }


            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("ForgotPassword")]
        [Authorize]
        public async Task<IActionResult> ForgotPassword(string id)
        {
            ResultJs resultJs = new ResultJs();

            string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

            StaffModel staff = _iCore2Context.Query<StaffModel>("SELECT ID, UserID, Avatar, Sign, Stamp, UserID, SignEncrypted, StampEncrypted, Email FROM Staffs WHERE ID = @ID", new
            {
                ID = id
            }).FirstOrDefault();

            #region Create User Identity
            var apiConfiguration = _configuration.GetSection(nameof(ApiConfiguration)).Get<ApiConfiguration>();

            string urlClient = _iAppSettings.UrlClient;

            var payload = new
            {
                Email = staff.Email,
                ClientAppBaseUrl = urlClient
            };

            var request = HttpContext.Request;

            var token = request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();

            HttpClient httpClient = new HttpClient();

            httpClient.BaseAddress = new Uri(apiConfiguration.AdminApiUlr);

            httpClient.SetBearerToken(token);

            string jsonContent = JsonConvert.SerializeObject(payload);

            StringContent httpContent = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

            var response = await httpClient.PostAsync(string.Format(ApiServerContanst.USER_FORGOT_PASSWORD), httpContent);

            var resultCall = response;

            var json = resultCall.Content.ReadAsStringAsync().Result;

            var resultData = JsonConvert.DeserializeObject<object>(json);

            var resultCheckData = JsonConvert.DeserializeObject<ServerResult>(json);

            var stringData = (resultData ?? "").ToString();

            var jsonData = System.Text.Json.JsonSerializer.Deserialize<object>(stringData);

            #endregion

            if (response.IsSuccessStatusCode && resultCheckData.StatusCode == 200)
            {

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateSuccessfully, headerLanguage), data: resultJs);
            }
            else
            {
                return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
            }
        }

        [HttpGet("UpdateEmailPersonal")]
        [Authorize]
        public IActionResult UpdateEmailPersonal(string email)
        {
            ResultJs resultJs = new ResultJs();

            string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

            string currentUser = CurrentUser.UserID;

            if (string.IsNullOrEmpty(email))
            {
                return ResponseServerExtension.Failure(this, message: "Email không được bỏ trống");
            }

            try
            {
                bool execute = _iCore2Context.Execute("UPDATE Staffs SET EmailPersonal = @Email WHERE UserID = @UserID", new
                {
                    Email = email,
                    UserID = currentUser
                }) > 0;

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: "Lỗi cập nhật email");
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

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