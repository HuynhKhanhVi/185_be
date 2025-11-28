using System;
using System.Linq;
using AIDI.Core.Authorize;
using AIDI.Core.Services.Permissions;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.Users;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model;
using AIDI.Model.Config;
using AIDI.Model.Databases.Users;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AIDI.CMS.Controllers.Users
{
    [Core.Authorize.Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class RolePerminssionController : ControllerBase
    {
        #region Contructor
        private readonly IAIDIContext _aidiContext;
        private readonly IRoleService _roleService;
        private readonly IPermissionService _permissionService;
        private readonly IActionInFunctionsService _actionInFunctionsService;
        private readonly IUserService _userService;

        public RolePerminssionController(IRoleService roleService,
            IPermissionService permissionService,
            IAIDIContext txngContext,
            IActionInFunctionsService actionInFunctionsService,
            IUserService userService)
        {
            _userService = userService;
            _roleService = roleService;
            _permissionService = permissionService;
            _aidiContext = txngContext;
            _actionInFunctionsService = actionInFunctionsService;
        }
        #endregion
        /// <summary>
        /// id is RoleID
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        //[HttpGet("GetPermissonByRole/{id}")]
        ////[ClaimRequirement(FunctionCode.Permissions, PermissionAction.View)]
        //public IActionResult GetPermissonByRole(string id)
        //{
        //    ResultJs result = new ResultJs();
        //    try
        //    {
        //        result.data = _permissionService.GetAll("RoleID=@ID", new { ID = id }).ToList();
        //        result.status = 200;
        //        result.message = "get success";
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}

        //[HttpGet("GetPermissionFunctionView")]
        ////[ClaimRequirement(FunctionCode.Permissions, PermissionAction.View)]
        //public IActionResult GetPermissionFunctionView()
        //{
        //    ResultJs resultJs = new ResultJs();

        //    try
        //    {
        //        User user = _userService.GetUserCurrent();

        //        if (user == null)
        //        {
        //            resultJs.message = "Không tìm thấy người dùng này";

        //            return Ok(resultJs);
        //        }

        //        object data = null;

        //        if (user.Id == Constants.Data.ADMIN_ID)
        //        {
        //            data = _aidiContext.Query<object>("SELECT DISTINCT F.ID, F.Name, F.URL, F.ParentID, F.SortOrder, F.UniqueCode FROM Functions AS F WHERE F.Status = 1 ORDER BY F.SortOrder ASC", new { ROLEID = user.RoleID }).ToList();

        //            resultJs.data = new
        //            {
        //                isAdmin = true,
        //                data
        //            };

        //            resultJs.status = 200;

        //            resultJs.message = "Get Success";

        //            return Ok(resultJs);
        //        }

        //        data = _aidiContext.Query<object>("SELECT DISTINCT F.ID, F.Name, F.URL, F.ParentID, F.SortOrder, F.UniqueCode FROM Functions AS F, Permissions AS P WHERE (F.ID = P.FunctionID OR F.ParentID IS NULL OR F.ParentID = '') AND F.Status = 1 AND P.IsView = 1 AND P.RoleID = @ROLEID ORDER BY F.SortOrder ASC", new { ROLEID = user.RoleID }).ToList();

        //        resultJs.data = new
        //        {
        //            isAdmin = false,
        //            data
        //        };

        //        resultJs.status = 200;

        //        resultJs.message = "Get Success";

        //        return Ok(resultJs);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}

        ///// <summary>
        ///// get full Permission grid view
        ///// </summary>
        ///// <param name="id"></param>
        ///// <returns></returns>
        //[HttpGet("getGridView/{id}")]
        //[ClaimRequirement(FunctionCode.Permissions, PermissionAction.View)]
        //public IActionResult GetPermissonGridView(string id)
        //{
        //    try
        //    {
        //        ResultJs resultJs = new ResultJs { status = 200 };

        //        string select = @" b.ID as ID, a.Name as FunctionName, b.FunctionID, b.ActionID, a.UniqueCode as FunctionCode,
        //                        c.UniqueCode as ActionCode, a.ParentID, d.Name as GroupName, c.SortOrder AS SortOrderAction, a.SortOrder AS SortOrderFunction ";

        //        string from = @" Functions as a
        //                        left join ActionInFunctions as b on a.ID =b.FunctionID
        //                        left join Actions as c on b.ActionID = c.ID
        //                        left join Functions as d on a.ParentID = d.ID ";

        //        string where = " len(a.parentID) > 0 AND d.[Status] = 1 AND a.[Status] = 1 ";
        //        string orderBy = " b.ID ";

        //        var permissionViewModels = _aidiContext
        //            .GetAll<PermissionViewModel>(select, from, where, new { }, orderBy)
        //            .ToList();

        //        var permission = _permissionService
        //            .GetAll("RoleID=@ID", new { ID = id }).ToList();

        //        resultJs.data = new
        //        {
        //            gridView = permissionViewModels,
        //            permission
        //        };

        //        return Ok(resultJs);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}

        //[HttpPost("CheckFunc")]
        //[ClaimRequirement(FunctionCode.Permissions, PermissionAction.Update)]
        //public IActionResult CheckFunc(CheckFuncModel model)
        //{
        //    ResultJs result = new ResultJs();
        //    try
        //    {
        //        //var action = _actionInFunctionsService.GetPermissionName(model.id);
        //        //if (action == null)
        //        //{
        //        //    result.message = "Không tìm thấy quyền";
        //        //    goto Final;
        //        //}

        //        //var role = _roleService.Get(model.roleId);
        //        //if (role == null)
        //        //{
        //        //    result.message = "Không tìm thấy nhóm quyền";
        //        //    goto Final;
        //        //}

        //        //Permissions perrmission = _aidiContext
        //        //    .Find<Permissions>($@"RoleID = '{model.roleId}' and FunctionID = @FunctionID", action);

        //        //if (perrmission == null)
        //        //{
        //        //    perrmission = new Permissions
        //        //    {
        //        //        RoleID = model.roleId,
        //        //        FunctionID = action.FunctionID,
        //        //        IsView = false,
        //        //        IsAdd = false,
        //        //        IsEdit = false,
        //        //        IsDelete = false,
        //        //        IsConfirm = false,
        //        //        IsVerify = false
        //        //    };

        //        //    if (action.ActionID == PermissionAction.View)
        //        //        perrmission.IsView = true;
        //        //    else if (action.ActionID == PermissionAction.Create)
        //        //        perrmission.IsAdd = true;
        //        //    else if (action.ActionID == PermissionAction.Update)
        //        //        perrmission.IsEdit = true;
        //        //    else if (action.ActionID == PermissionAction.Delete)
        //        //        perrmission.IsDelete = true;
        //        //    else if (action.ActionID == PermissionAction.Confirm)
        //        //        perrmission.IsConfirm = true;
        //        //    else if (action.ActionID == PermissionAction.Verify)
        //        //        perrmission.IsVerify = true;

        //        //    _aidiContext.Insert(perrmission);

        //        //    result.data = perrmission;
        //        //    result.message = "thành công";
        //        //    result.status = 200;

        //        //    _logService.SaveLog(string.Format(Constants.Log.AssignPermission, action.ActionID, action.FunctionID, role.Name));
        //        //}
        //        //else
        //        //{

        //        //    if (action.ActionID == PermissionAction.View)
        //        //        perrmission.IsView = perrmission.IsView.Value ? false : true;

        //        //    else if (action.ActionID == PermissionAction.Create)
        //        //        perrmission.IsAdd = perrmission.IsAdd.Value ? false : true;

        //        //    else if (action.ActionID == PermissionAction.Update)
        //        //        perrmission.IsEdit = perrmission.IsEdit.Value ? false : true;

        //        //    else if (action.ActionID == PermissionAction.Delete)
        //        //        perrmission.IsDelete = perrmission.IsDelete.Value ? false : true;

        //        //    else if (action.ActionID == PermissionAction.Confirm)
        //        //        perrmission.IsConfirm = perrmission.IsConfirm.Value ? false : true;

        //        //    else if (action.ActionID == PermissionAction.Verify)
        //        //        perrmission.IsVerify = perrmission.IsVerify.Value ? false : true;

        //        //    _aidiContext.Update(perrmission);

        //        //    result.data = perrmission;
        //        //    result.message = "Huỷ quyền thành công";
        //        //    result.status = 200;
        //        //    _logService.SaveLog(string.Format(Constants.Log.UnassignPermission, action.ActionID, action.FunctionID, role.Name));
        //        //}

        //    Final:
        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(ex);
        //    }
        //}
    }
}
