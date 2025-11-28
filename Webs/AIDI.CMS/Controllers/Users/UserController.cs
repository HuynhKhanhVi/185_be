using System;
using System.Linq;
using AllowAnonymous = Microsoft.AspNetCore.Authorization.AllowAnonymousAttribute;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;
using Microsoft.AspNetCore.Http;
using AIDI.Model.Config;
using AIDI.Model;
using AIDI.Helpers;
using AIDI.Dapper.Interfaces;
using AIDI.Core.Authorize;
using AIDI.Define;
using AIDI.Core.Services.Roles;
using AIDI.Core.Providers;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using AIDI.Core.Services.Users;
using AIDI.Model.Databases.Roles;
using AIDI.Model.Databases.Users;
using AIDI.Core.Services.Permissions;

namespace AIDI.CMS.Controllers.Users
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        #region Contructor

        private readonly IAIDIContext _aidiContext;
        private readonly IUserService _userService;
        private readonly IPermissionService _permissionService;
        private readonly IDDoSProvider _dDoSProvider;
        private IHttpContextAccessor _env;

        public UserController(
        IAIDIContext txngContext,
            IUserService userService,
            IHttpContextAccessor env,
            IAppSettings appSettings,
            IDDoSProvider dDoSProvider,
             IPermissionService permissionService)
        {
            _aidiContext = txngContext;
            _userService = userService;
            _env = env;
            _dDoSProvider = dDoSProvider;
            _permissionService = permissionService;
        }
        #endregion End Contructor

        //#region Get
        //[HttpGet("get/{id?}")]
        ////[ClaimRequirement(FunctionCode.Users, PermissionAction.View)]
        //public IActionResult Get(string id)
        //{
        //    ResultJs result = new ResultJs();
        //    try
        //    {
        //        var user = _aidiContext
        //         .Query<object>($@"select *
        //                            from Users 
        //                            where id = @id",
        //         new { id })
        //         .FirstOrDefault();
        //        if (user == null)
        //        {
        //            result.message = "không tìm thấy user";
        //        }
        //        else
        //        {
        //            result.status = 200;
        //            result.message = "lấy thông tin thành công";
        //            result.data = user;
        //        }

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}

        //[HttpPost("getall")]
        ////[ClaimRequirement(FunctionCode.Users, PermissionAction.View)]
        //public IActionResult GetAll([FromBody] SearchModel model)
        //{
        //    ResultJs result = new ResultJs();
        //    try
        //    {
        //        string sql = $@" a.ID, a.Status, IsCustomer, UserName, A.FullName, B.[Name] as RoleName, A.IsCustomer";
        //        string from = $@" users as A
        //                        left join Roles as B with(nolock) on A.RoleID = B.ID
        //                        left join Customers C with(nolock) on A.CustomerID = C.ID";
        //        string where = $@"a.ID <> '1'";

        //        if (!string.IsNullOrWhiteSpace(model.filter))
        //        {
        //            where += $@" and ISNULL(IsCustomer, 0) = {model.filter}";
        //        }

        //        var users = _aidiContext.GetAll<UserViewModel>(sql, from, where, new { },
        //            string.IsNullOrWhiteSpace(model.orderBy) ? " A.[Status] DESC, A.IsCustomer, A.RoleID, A.FullName " : model.orderBy, model.page, model.limit).ToList();

        //        var count = _aidiContext.Count(from, where);
        //        if (users == null)
        //        {
        //            result.message = "không tìm thấy user";
        //        }
        //        else
        //        {
        //            result.status = 200;
        //            result.message = "lấy thông tin thành công";
        //            result.data = new
        //            {
        //                users,
        //                total = count
        //            };
        //        }
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}

        //#endregion

        //#region CRUD
        //[HttpPost("create")]
        //[ClaimRequirement(FunctionCode.Users, PermissionAction.Create)]
        //public async Task<IActionResult> Create([FromBody] UserJs model)
        //{
        //    ResultJs result = new ResultJs();

        //    try
        //    {
        //        #region Vaild
        //        if (model.UserName.Contains(" "))
        //        {
        //            result.message = "Tên đăng nhập không được chứa khoảng trắng";
        //            goto Error;
        //        }

        //        model.FullName = model.FullName.Trim();

        //        if (string.IsNullOrWhiteSpace(model.PasswordHash))
        //        {
        //            result.message = "Mật khẩu không được bỏ trống";
        //            goto Error;
        //        }

        //        if (model.PasswordHash != model.PasswordConfirm)
        //        {
        //            result.message = "Mật khẩu không khớp";
        //            goto Error;
        //        }

        //        var userEx = _aidiContext.Find<User>($@"UserName LIKE @UserName AND LEN(UserName) > 0", model);
        //        if (userEx != null)
        //        {
        //            result.message = "Tên đăng nhập đã tồn tại";
        //            goto Error;
        //        }

        //        var roles = _aidiContext.GetAll<Role>($@"ID = '{model.RoleID}'").ToList();
        //        if (roles.Count != model.RoleID.Split(',').Count())
        //        {
        //            result.message = "Nhóm quyền không tồn tại tồn tại";
        //            goto Error;
        //        }
        //        #endregion
        //        //var userLogin =  _userService.GetUserCurrent();

        //        var currentUser = User.Claims.FirstOrDefault(p => p.Type == "id");

        //        var userLogin = _aidiContext.Get<User>(currentUser.Value);
        //        User user = new User();
        //        PropertyCopier<UserJs, User>.Copy(model, user);
        //        user.Status = 1;
        //        user.IsCustomer = false;
        //        user.CreatedDate = DateTime.Now;
        //        user.CreatedBy = userLogin.FullName;
        //        user.Id = Guid.NewGuid().ToString();
        //        user.IsCustomer = false;
        //        user.IsOnline = false;

        //        //_userManager.UserValidators = new UserValidator<User>(_userManager)
        //        //{
        //        //    RequireUniqueEmail = false
        //        //};
        //        user.PasswordHash = model.PasswordHash.CreateMD5Hash();

        //        _aidiContext.Execute(" INSERT INTO Users (ID, RoleID, UserName, FullName, PasswordHash, Status, CreatedDate, CreatedBy, IsCustomer, IsOnline) VALUES (@ID, @RoleID, @UserName, @FullName, @PasswordHash, @Status, @CreatedDate, @CreatedBy, @IsCustomer, @IsOnline) ", user);

        //        // _aidiContext.Insert<User>(user);

        //        _logService.SaveLog("Thêm người dùng " + model.FullName);

        //        result.status = 200;

        //        result.message = "Tạo tài khoản thành công";

        //        result.data = new { id = user.Id };

        //    Error:
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}


        //[HttpPost("Update")]
        //[ClaimRequirement(FunctionCode.Users, PermissionAction.Update)]
        //public IActionResult Update([FromBody] UserJs model)
        //{
        //    ResultJs result = new ResultJs();
        //    try
        //    {
        //        #region Vaild
        //        if (!ModelState.IsValid)
        //        {
        //            result.message = ModelState.Values.
        //                SelectMany(x => x.Errors)
        //                .Select(x => x.ErrorMessage)
        //                .FirstOrDefault();
        //            goto Error;
        //        }

        //        var user = _userService.Get(model.ID);
        //        if (user == null)
        //        {
        //            result.message = "Tài khoản không tồn tại";
        //            goto Error;
        //        }


        //        if (model.UserName.Contains(" "))
        //        {
        //            result.message = "Tên đăng nhập không được chứa khoảng trắng";
        //            goto Error;
        //        }

        //        model.FullName = model.FullName.Trim();


        //        if (model.PasswordHash != model.PasswordConfirm && !string.IsNullOrWhiteSpace(model.PasswordConfirm))
        //        {
        //            result.message = "Mật khẩu không khớp";
        //            goto Error;
        //        }
        //        if (string.IsNullOrWhiteSpace(model.PasswordConfirm))
        //        {
        //            model.PasswordHash = user.PasswordHash;
        //        }
        //        else
        //        {
        //            var paswordvail = model.PasswordHash.IsPasswordValid();
        //            if (!paswordvail)
        //            {
        //                result.message = "Tối thiểu 8 ký tự, ít nhất một chữ cái viết hoa, viết thường và một số";
        //                goto Error;
        //            }
        //            model.PasswordHash = model.PasswordHash.CreateMD5Hash();
        //        }

        //        var userEx = _aidiContext.Find<User>($@"UserName LIKE @UserName AND LEN(UserName)>0 and ID<>@ID", model);
        //        if (userEx != null)
        //        {
        //            result.message = "Tên tài khoản đã tồn tại";
        //            goto Error;
        //        }

        //        List<string> roleIds = model.RoleID.Split(';').Where(p => !string.IsNullOrEmpty(p)).Select(p =>
        //        {
        //            return $"'{p}'";
        //        }).ToList();

        //        var roles = _aidiContext.GetAll<Role>($@"ID in ({string.Join(",", roleIds)})").ToList();
        //        if (roles.Count != model.RoleID.Split(',').Count())
        //        {
        //            result.message = "Nhóm quyền không tồn tại tồn tại";
        //            goto Error;
        //        }
        //        #endregion

        //        PropertyCopier<UserJs, User>.Copy(model, user);
        //        User userLogin = _userService.GetUserCurrent();
        //        user.ModifiedDate = DateTime.Now;
        //        user.ModifiedBy = userLogin.FullName;
        //        var isOk = _aidiContext.Update(user);
        //        if (isOk > 0)
        //        {
        //            _userService.ClearCache(model.ID);
        //            _permissionService.ClearCache(model.RoleID);
        //            _logService.SaveLog("Sửa người dùng " + user.FullName);
        //            result.status = 200;
        //            result.message = "Chỉnh sửa tài khoản thành công";
        //            return Ok(result);
        //        }
        //    Error:
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}

        //[HttpDelete("delete/{id}")]
        //[ClaimRequirement(FunctionCode.Users, PermissionAction.Delete)]
        //public IActionResult Delete(string id)
        //{
        //    ResultJs result = new ResultJs();
        //    try
        //    {
        //        User user = _userService.Get(id);
        //        if (user == null)
        //        {
        //            result.message = "Không tìm thấy user";
        //            return Ok(result);
        //        }

        //        if (user.RoleID == "1")
        //        {
        //            result.message = "Không thể xoá admin";
        //            return Ok(result);
        //        }

        //        user.Status = 0;
        //        _userService.Updates(user);
        //        _userService.ClearCache(user.Id);
        //        _logService.SaveLog("Xoá người dùng " + user.FullName);
        //        result.status = 200;
        //        result.message = "Xoá người dùng thành công";
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}
        //#endregion End CRUD

        //[HttpPost("login")]
        //public async Task<IActionResult> login([FromBody] AuthenticateRequest model)
        //{
        //    try
        //    {
        //        ResultJs result = new ResultJs();

        //        User user = _userService.Find("Username = @UserName AND IsCustomer = 0", model);
        //        if (user != null)
        //        {
        //            if (user.Status == 1)
        //            {
        //                if (user.PasswordHash != model.Password.CreateMD5Hash())
        //                {
        //                    var isLock = _dDoSProvider.CheckLockUser(model.UserName);
        //                    if (isLock)
        //                    {
        //                        user.Status = 0;
        //                        _aidiContext.Update(user);
        //                        result.message = "Nhập sai mật khẩu 5 lần liên tiếp. Tài khoản của bạn bị khóa";
        //                    }
        //                    else
        //                    {
        //                        result.message = "Mật khẩu không chính xác!";
        //                    }
        //                }
        //                else
        //                {
        //                    bool isOpenLockUser = _dDoSProvider.OpenLockUser(model.UserName);

        //                    Customer customer = _aidiContext.Get<Customer>(user.CustomerID);

        //                    user.LastLogin = DateTime.Now;
        //                    user.IsOnline = true;
        //                    _userService.Updates(user);
        //                    result.status = 200;
        //                    result.message = "đăng nhập thành công";
        //                    result.data = _userService.Authenticate(user, ipAddress(), SiteKeys.UrlAppMobile, customer);
        //                    _logService.LogIn(user);
        //                }
        //            }
        //            else
        //            {
        //                result.message = "Tài khoản đang bị khoá!";
        //            }
        //        }
        //        else
        //        {
        //            result.message = "Tài khoản không tồn tại! ";
        //        }

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        LogServerProvider.LogErrorAdmin(ex.Message);

        //        return BadRequest(ex);
        //    }
        //}

        //private string ipAddress()
        //{
        //    if (Request.Headers.ContainsKey("X-Forwarded-For"))
        //        return Request.Headers["X-Forwarded-For"];
        //    else
        //        return HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
        //}
    }
}
