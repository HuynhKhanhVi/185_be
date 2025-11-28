using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AIDI.Core.Authorize;
using AIDI.Core.Caches;
using AIDI.Core.Services.Permissions;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.Users;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Helpers;
using AIDI.Model.Config;
using AIDI.Model.Databases.Roles;
using AIDI.Model.Databases.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AIDI.CMS.Controllers.Users
{
    //[Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IAIDIContext _aidiContext;
        private readonly IRoleService _roleService;
        private readonly IPermissionService _permissionService;
        private readonly IUserService _userService;
        private readonly ICacheService _cacheService;
        private readonly User _userCurrent;

        public RoleController(IRoleService roleService,
            IPermissionService permissionService,
            IAIDIContext aidiContext,
            IUserService userService,
            ICacheService cacheService)
        {
            _roleService = roleService;
            _permissionService = permissionService;
            _aidiContext = aidiContext;
            _userService = userService;
            _cacheService = cacheService;

            _userCurrent = _userService.GetUserCurrent();
        }

        //#region Get
        //[HttpGet("get/{id}")]
        //// [ClaimRequirement(FunctionCode.Roles, PermissionAction.View)]
        //public IActionResult Get(string id)
        //{
        //    try
        //    {
        //        ResultJs result = new ResultJs
        //        {
        //            status = 200,
        //            message = "Get success",
        //            data = _roleService.Get(id)
        //        };
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}

        //[HttpPost("getall")]
        ////[ClaimRequirement(FunctionCode.Roles, PermissionAction.View)]
        //public IActionResult GetAll([FromBody] SearchModel model)
        //{
        //    try
        //    {
        //        model.search = model.search ?? "";
        //        model.filter = model.filter ?? "";
        //        string where = $@"(Name like N'%{model.search}%' or NormalizedName like N'%{model.search.RemoveAccents()}%')
        //                        and ID !='1' AND ISNULL(IsDeleted, 0) = 0 ";
        //        var roles = _roleService.GetAll(where, new { },
        //            string.IsNullOrWhiteSpace(model.orderBy) ? "Name" : model.orderBy, model.page, model.limit).ToList();
        //        var count = _roleService.Count("", where);

        //        ResultJs result = new ResultJs
        //        {
        //            status = 200,
        //            message = "Get success",
        //            data = new
        //            {
        //                roles,
        //                total = count
        //            }
        //        };

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}

        //[HttpGet("GetListComboBoxForUser")]
        ////[ClaimRequirement(FunctionCode.Roles, PermissionAction.View)]
        //public IActionResult GetListComboBoxForUser()
        //{
        //    try
        //    {
        //        string where = $@"ID !='1'";
        //        var roles = _roleService.GetAll(where, new { },
        //            "Name", 0, 100).ToList();
        //        var count = _roleService.Count("", where);

        //        ResultJs result = new ResultJs
        //        {
        //            status = 200,
        //            message = "Get success",
        //            data = new
        //            {
        //                roles,
        //                total = count
        //            }
        //        };

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}

        //#endregion

        //#region Function
        //[HttpGet("TouchDisable")]
        //[ClaimRequirement(FunctionCode.Roles, PermissionAction.Confirm)]
        //public IActionResult TouchDisable(string id)
        //{
        //    ResultJs result = new ResultJs();
        //    try
        //    {
        //        var role = _aidiContext.Get<Role>(id);
        //        if (role == null)
        //        {
        //            result.message = "không tìm thấy phân quyền";
        //            goto Final;
        //        }

        //        role.IsDeleted = (role.IsDeleted ?? false) == true ? false : true;
        //        _aidiContext.Update(role);

        //        _permissionService.ClearCache(role.ID);

        //        result.status = 200;
        //        result.message = "cập nhật thành công";
        //    Final:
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
        //[ClaimRequirement(FunctionCode.Roles, PermissionAction.Create)]
        //public IActionResult Create([FromBody] RoleJs model)
        //{
        //    ResultJs result = new ResultJs();
        //    try
        //    {
        //        model.ID = Guid.NewGuid().ToString();

        //        model.Name = model.Name.Trim();
        //        var roleEx = _roleService.Find("Name LIKE @Name",
        //           new { model.Name });
        //        if (roleEx != null)
        //        {
        //            result.message = "Tên nhóm quyền đã tồn tại";
        //            goto Error;
        //        }
        //        Role role = new Role();
        //        PropertyCopier<RoleJs, Role>.Copy(model, role);
        //        role.NormalizedName = role.Name.RemoveAccents();
        //        role.IsDeleted = false;
        //        role.CreatedBy = _userCurrent.Id;
        //        role.CreatedDate = DateTime.Now;

        //        var isOk = _aidiContext.Insert(role);
        //        if (isOk)
        //        {
        //            _logService.SaveLog("Thêm nhóm quyền " + model.Name);
        //            result.status = 200;
        //            result.message = "Tạo tài khoản thành công";
        //            result.data = new { id = model.ID };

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

        //[HttpPost("Update")]
        //[ClaimRequirement(FunctionCode.Roles, PermissionAction.Update)]
        //public IActionResult Update([FromBody] RoleJs model)
        //{
        //    ResultJs result = new ResultJs();
        //    try
        //    {

        //        var role = _roleService.Get(model.ID);
        //        if (role == null)
        //        {
        //            result.message = "nhóm quyền không tồn tại";
        //            goto Error;
        //        }

        //        role.Name = model.Name.Trim();
        //        var roleEx = _roleService.Find("ID <> @id and Name LIKE @Name",
        //           new { id = role.ID, role.Name });
        //        if (roleEx != null)
        //        {
        //            result.message = "Tên nhóm quyền đã tồn tại";
        //            goto Error;
        //        }
        //        role.NormalizedName = role.Name.RemoveAccents();
        //        role.ModifiedBy = _userCurrent.Id;
        //        role.ModifiedDate = DateTime.Now;

        //        var isOk = _aidiContext.Update(role);
        //        if (isOk > 0)
        //        {
        //            _permissionService.ClearCache(role.ID);
        //            _logService.SaveLog("Sửa nhóm quyền " + role.Name);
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
        //[ClaimRequirement(FunctionCode.Roles, PermissionAction.Delete)]
        //public IActionResult Delete(string id)
        //{
        //    ResultJs result = new ResultJs();
        //    try
        //    {
        //        Role role = _roleService.Get(id);

        //        if (role == null)
        //        {
        //            result.message = "Không tìm thấy  nhóm quyền";
        //            goto Error;
        //        }

        //        List<User> users = _aidiContext.GetAll<User>("RoleID = @ID", role).ToList();
        //        if (users.Count > 0)
        //        {
        //            result.message = "Không Thể xoá vì dữ liệu đã được sử dụng";
        //            goto Error;
        //        }

        //        role.IsDeleted = true;

        //        _aidiContext.Update(role);

        //        // _roleService.Delete(id);
        //        result.status = 200;
        //        result.message = "Xoá nhóm quyền thành công";
        //        _logService.SaveLog("Xoá người dùng " + role.Name);
        //        return Ok(result);

        //    Error:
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
