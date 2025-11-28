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
using static IdentityServer4.IdentityServerConstants;
using AIDI.Core.Services.Users;
using AIDI.Model.Databases.Roles;
using AIDI.Model.Databases.Users;

namespace AIDI.IdentityServer4.Users
{
    //[Authorize(LocalApi.PolicyName)]
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        #region Contructor
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;

        private readonly IAIDIContext _aidiContext;
        private readonly IUserService _userService;

        private IHttpContextAccessor _env;

        public UserController(
            UserManager<User> userManager,
            SignInManager<User> signInManager,
        IAIDIContext txngContext,
            IUserService userService,
            IHttpContextAccessor env,
            IAppSettings appSettings)
        {
            _userManager = userManager;
            _signInManager = signInManager;

            _aidiContext = txngContext;
            _userService = userService;
            _env = env;
        }
        #endregion End Contructor

        #region Get
        [HttpGet("get/{id?}")]
        //[ClaimRequirement(FunctionCode.Users, PermissionAction.View)]
        public IActionResult Get(string id)
        {
            ResultJs result = new ResultJs();
            try
            {
                var user = _aidiContext
                 .Query<object>($@"select *
                                    from Users 
                                    where id = @id",
                 new { id = id })
                 .FirstOrDefault();
                if (user == null)
                {
                    result.message = "không tìm thấy user";
                }
                else
                {
                    result.status = 200;
                    result.message = "lấy thông tin thành công";
                    result.data = user;
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex);
            }
        }

        #endregion

        //#region CRUD
        //[HttpPost("create")]
        ////[ClaimRequirement(FunctionCode.Users, PermissionAction.Create)]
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
        //        var userLogin = await _userManager.GetUserAsync(User);
        //        User user = new User();
        //        PropertyCopier<UserJs, User>.Copy(model, user);
        //        user.Status = 1;
        //        user.IsCustomer = false;
        //        user.CreatedDate = DateTime.Now;
        //        user.CreatedBy = userLogin == null ? "" : userLogin.FullName;

        //        //_userManager.UserValidators = new UserValidator<User>(_userManager)
        //        //{
        //        //    RequireUniqueEmail = false
        //        //};
        //        var rs = await _userManager.CreateAsync(user, model.PasswordHash);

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
        ////[ClaimRequirement(FunctionCode.Users, PermissionAction.Update)]
        //public async Task<IActionResult> Update([FromBody] UserJs model)
        //{
        //    ResultJs result = new ResultJs();
        //    try
        //    {
        //        #region Vaild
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

        //        var roles = _aidiContext.GetAll<Role>($@"ID = '{model.RoleID}'").ToList();
        //        if (roles.Count != model.RoleID.Split(',').Count())
        //        {
        //            result.message = "Nhóm quyền không tồn tại tồn tại";
        //            goto Error;
        //        }
        //        #endregion

        //        PropertyCopier<UserJs, User>.Copy(model, user);
        //        User userLogin = _userService.GetUserCurrent();
        //        user.Id = Guid.NewGuid().ToString();
        //        user.ModifiedDate = DateTime.Now;
        //        user.ModifiedBy = userLogin == null ? "" : userLogin.FullName;
        //        // var isOk = _aidiContext.Update<User>(user);

        //        if (!string.IsNullOrWhiteSpace(model.PasswordConfirm))
        //        {
        //            await _userManager.ChangePasswordAsync(user, user.PasswordHash, model.PasswordHash);
        //        }

        //        await _userManager.UpdateAsync(user);

        //        _userService.ClearCache(model.ID);
        //        //_permissionService.ClearCache(model.RoleID);
        //        _logService.SaveLog("Sửa người dùng " + user.FullName);
        //        result.status = 200;
        //        result.message = "Chỉnh sửa tài khoản thành công";

        //    Error:
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}

        //[HttpDelete("delete/{id}")]
        //// [ClaimRequirement(FunctionCode.Users, PermissionAction.Delete)]
        //public async Task<IActionResult> Delete(string id)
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

        //        if (user.RoleID == "1" || user.Id == "1")
        //        {
        //            result.message = "Không thể xoá admin";
        //            return Ok(result);
        //        }

        //        user.Status = 0;
        //        await _userManager.UpdateAsync(user);
        //        await _userManager.SetLockoutEnabledAsync(user, true);
        //        _userService.ClearCache(user.Id);
        //        _logService.SaveLog("Xoá user " + user.FullName);
        //        result.status = 200;
        //        result.message = "Xoá user thành công";
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}

        //#endregion End CRUD
    }
}
