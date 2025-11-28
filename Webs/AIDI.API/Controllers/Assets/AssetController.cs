using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Provinces;
using AIDI.Core.Services.Staffs;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Core.Services.Users;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Staffs;
using AIDI.Model.Config;
using AIDI.Model.Databases.Staffs;
using AIDI.Model.Databases.UserConcurrentlies;
using AIDI.Model.Databases.Users;
using AIDI.ViewModel.Staffs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIDI.API.Controllers.Assets
{
    //[AuthenticateJWT]
    //[ClaimRequirement(role: RoleConstants.Roles.Admin)]
    public class AssetController : CMSController
    {
        private readonly IProvinceService _iProvinceService;
        private readonly IDistrictService _iDistrictService;
        private readonly IWardService _iWardService;
        private readonly IStaffService _iStaffService;
        private readonly IUserService _iUserService;
        private readonly IWebHostEnvironment _iWebHostEnvironment;
        private readonly ILogActionService _iLogActionService;
        private readonly ICore2Context _iCore2Context;
        private readonly IUserConcurrentlyService _iUserConcurrentlyService;

        public AssetController(IHttpContextAccessor accessor, IProvinceService iProvinceService, IDistrictService iDistrictService, IWardService iWardService, IStaffService iStaffService, IUserService iUserService, IWebHostEnvironment iWebHostEnvironment, ILogActionService iLogActionService, ICore2Context iCore2Context, IUserConcurrentlyService iUserConcurrentlyService) : base(accessor)
        {
            _iProvinceService = iProvinceService;
            _iDistrictService = iDistrictService;
            _iWardService = iWardService;
            _iStaffService = iStaffService;
            _iUserService = iUserService;
            _iLogActionService = iLogActionService;
            _iCore2Context = iCore2Context;
            _iUserConcurrentlyService = iUserConcurrentlyService;
        }


        /// <summary>
        /// Lấy danh sách tài khoản/nhân viên
        /// </summary>
        [HttpGet("GetList")]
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
        /// Lấy chi tiết tài khoản/nhân viên
        /// </summary>
        [HttpGet("GetDetail")]
        public IActionResult GetDetail(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                StaffViewModel staff = _iStaffService.GetDetail(id);

                List<UserConcurrentlyModel> userConcurrentlies = _iUserConcurrentlyService.GetByUser(staff.UserID);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    staff = staff,
                    userConcurrentlies = userConcurrentlies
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
        /// Tạo tài khoản/nhân viên
        /// </summary>
        [HttpPost("Create")]
        public IActionResult Create([FromForm] StaffCreateJs staffCreateJs)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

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

                List<UserConcurrentlyModel> userConcurrentlies = new List<UserConcurrentlyModel>();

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
                        ID = positionModels[i].ID,
                        RoleID = positionModels[i].RoleID,
                        DepartmentID = positionModels[i].DepartmentID,
                        OrganizationID = positionModels[i].OrganizationID
                    });
                }

                string staffId = Guid.NewGuid().ToString();

                string avatar = "";
                string sign = "";
                string stamp = "";

                try
                {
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

                    if (!FileUtil.CheckValidImage(avatarFile))
                    {
                        string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                        return ResponseServerExtension.Failure(this, message: message);
                    }

                    string folder = PathConstant.Staff.Avatar.Replace("{0}", staffId);

                    avatar = FileUtil.SaveFileImage(avatarFile, _iWebHostEnvironment.WebRootPath, folder).Item1;
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyAvatarFile, headerLanguage));
                }

                try
                {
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

                    sign = FileUtil.SaveFileImage(signFile, _iWebHostEnvironment.WebRootPath, folder).Item1;
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptySignFile, headerLanguage));
                }

                try
                {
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

                    stamp = FileUtil.SaveFileImage(stampFile, _iWebHostEnvironment.WebRootPath, folder).Item1;
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyStampFile, headerLanguage));
                }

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
                    CreatedBy = currentUser.ID,
                    CreatedDate = DateTime.Now
                };

                staffId = _iStaffService.Create(staffModel);

                if (string.IsNullOrEmpty(staffId))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
                }

                string roleId = string.Join("|", positionModels.Select(p => p.RoleID));

                UserModel userModel = new UserModel
                {
                    FullName = staffModel.FirstName + " " + staffModel.LastName,
                    UserName = staffCreateJs.UserName,
                    PasswordHash = PasswordUtil.CreateMD5Hash(staffCreateJs.Password),
                    Status = staffCreateJs.Status,
                    CreatedBy = currentUser.ID,
                    CreatedDate = DateTime.Now,
                    RoleID = roleId
                };

                string userId = _iUserService.Create(userModel);

                if (string.IsNullOrEmpty(userId))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
                }

                bool execute = _iStaffService.UpdateUserID(staffId, userId);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
                }

                execute = _iUserConcurrentlyService.Create(userConcurrentlies);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Staff, ActionConstants.Create), LogActionConstants.Content.Staff.Create(currentUser.ID, staffId), DateTime.Now, HttpContext, staffId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = null;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateSuccessfully, headerLanguage), data: resultJs);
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
        public IActionResult Update([FromForm] StaffUpdateJs staffUpdateJs)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                Dictionary<string, string> errors = new Dictionary<string, string>();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                if (staffUpdateJs == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.DataInvalid, headerLanguage));
                }

                if (string.IsNullOrEmpty(staffUpdateJs.ID))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.NotExist, headerLanguage));
                }

                StaffModel staff = _iCore2Context.Query<StaffModel>("SELECT ID, UserID, Avatar, Sign, Stamp, UserID FROM Staffs WHERE ID = @ID", new
                {
                    ID = staffUpdateJs.ID
                }).FirstOrDefault();

                if (staff == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.NotExist, headerLanguage));
                }

                if (!string.IsNullOrEmpty(staffUpdateJs.UserName))
                {
                    if (!UserNameUtil.CheckValid(staffUpdateJs.UserName))
                    {
                        string message = CheckDataMessageConstants.Global.USERNAME_INVALID();

                        errors.Add(UserModel.NameOf_UserName, message);
                    }
                    else
                    {
                        bool checkExistUsername = _iUserService.CheckExistUserNameWithoutID(staffUpdateJs.UserName, staff.UserID);

                        if (checkExistUsername)
                        {
                            errors.Add(UserModel.NameOf_UserName, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.ExistUsername, headerLanguage));
                        }
                    }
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
                        bool checkExistPhoneNumber = _iUserService.CheckExistPhoneNumberWithoutID(staffUpdateJs.PhoneNumber, staff.ID);

                        if (checkExistPhoneNumber)
                        {
                            errors.Add(StaffModel.NameOf_PhoneNumber, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.ExistPhoneNumber, headerLanguage));
                        }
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
                        bool checkExistEmail = _iUserService.CheckExistEmailWithoutID(staffUpdateJs.Email, staff.ID);

                        if (checkExistEmail)
                        {
                            errors.Add(StaffModel.NameOf_Email, LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.ExistEmail, headerLanguage));
                        }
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
                            ID = positionModels[i].ID,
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

                string staffId = staffUpdateJs.ID;

                string avatar = staff.Avatar;
                string sign = staff.Sign;
                string stamp = staff.Stamp;

                try
                {
                    IFormFile avatarFile = Request.Form.Files["avatar"];

                    if (avatarFile != null)
                    {
                        if (!FileUtil.CheckSizeImage(avatarFile))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_SIZE_MB_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        if (!FileUtil.CheckValidImage(avatarFile))
                        {
                            string message = CheckDataMessageConstants.Global.FILE_IMAGE_EXTENSION_INVALID();

                            return ResponseServerExtension.Failure(this, message: message);
                        }

                        string folder = PathConstant.Staff.Avatar.Replace("{0}", staffId);

                        avatar = FileUtil.SaveFileImage(avatarFile, _iWebHostEnvironment.WebRootPath, folder).Item1;
                    }
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyAvatarFile, headerLanguage));
                }

                try
                {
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

                        string folder = PathConstant.Staff.Sign.Replace("{0}", staffId);

                        sign = FileUtil.SaveFileImage(signFile, _iWebHostEnvironment.WebRootPath, folder).Item1;
                    }
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptySignFile, headerLanguage));
                }

                try
                {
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

                        string folder = PathConstant.Staff.Stamp.Replace("{0}", staffId);

                        stamp = FileUtil.SaveFileImage(stampFile, _iWebHostEnvironment.WebRootPath, folder).Item1;
                    }
                }
                catch
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.EmptyStampFile, headerLanguage));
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
                    Avatar = avatar,
                    Stamp = stamp,
                    Sign = sign,
                    ModifiedBy = currentUser.ID,
                    ModifiedDate = DateTime.Now
                };

                bool executeStaff = _iStaffService.Update(staffModel);

                if (!executeStaff)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.UpdateFailure, headerLanguage));
                }

                UserModel userModel = new UserModel
                {
                    UserName = staffUpdateJs.UserName,
                    ID = staff.UserID,
                    FullName = staffModel.FirstName + " " + staffModel.LastName,
                    Status = staffUpdateJs.Status,
                    ModifiedBy = currentUser.ID,
                    ModifiedDate = DateTime.Now
                };

                if (!string.IsNullOrEmpty(staffUpdateJs.Password))
                {
                    userModel.PasswordHash = PasswordUtil.CreateMD5Hash(staffUpdateJs.Password);
                }

                bool executeUser = _iUserService.Update(userModel);

                if (!executeUser)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.UpdateFailure, headerLanguage));
                }

                _iUserConcurrentlyService.DeleteByUser(userModel.ID);

                bool execute = _iUserConcurrentlyService.Create(userConcurrentlies);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.CreateFailure, headerLanguage));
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
        /// Xóa tài khoản/nhân viên
        /// </summary>
        [HttpDelete("Delete")]
        public IActionResult Delete(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                bool execute = _iStaffService.Delete(id, currentUser.ID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Staff.DeleteFailure, headerLanguage), data: resultJs);
                }

                _iLogActionService.SaveLog(currentUser.ID, LogActionConstants.GenerateType(FunctionConstants.Staff, ActionConstants.Delete), LogActionConstants.Content.Staff.Delete(currentUser.ID, id), DateTime.Now, HttpContext, id);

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
    }
}
