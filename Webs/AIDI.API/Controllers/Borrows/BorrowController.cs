using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Filters;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogActions;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Assets;
using AIDI.Core.Services.Departments;
using AIDI.Core.Services.UserConcurrentlies;
using AIDI.Core.Services.Users;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Borrows;
using AIDI.Model.Config;
using AIDI.Model.Databases.Assets;
using AIDI.Model.Databases.BorrowAssetHistories;
using AIDI.Model.Databases.BorrowAssets;
using AIDI.Model.Databases.Borrows;
using AIDI.Model.Databases.Users;
using AIDI.ViewModel.Staffs;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using static AIDI.Define.LanguageConstants.KeyFiles;
using static AIDI.Define.PathConstant;

namespace AIDI.API.Controllers.Calendars
{
    public class BorrowController : CMSController
    {
        private ICore2Context _iCore2Context;
        private IUserService _iUserService;
        private ILogActionService _iLogActionService;
        private IWebHostEnvironment _iWebHostEnvironment;
        private IAssetService _iAssetService;
        private IBorrowService _iBorrowService;
        private IBorrowAssetService _iBorrowAssetService;
        private IDepartmentService _iDepartmentService;
        private IUserConcurrentlyService _iUserConcurrentlyService;
        private IBorrowAssetHistoryService _iBorrowAssetHistoryService;

        public BorrowController(IHttpContextAccessor accessor, ICore2Context iCore2Context, IUserService iUserService, ILogActionService iLogActionService, IWebHostEnvironment iWebHostEnvironment, IAssetService iAssetService, IBorrowService iBorrowService, IBorrowAssetService iBorrowAssetService, IDepartmentService iDepartmentService, IUserConcurrentlyService iUserConcurrentlyService, IBorrowAssetHistoryService iBorrowAssetHistoryService) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iUserService = iUserService;
            _iLogActionService = iLogActionService;
            _iWebHostEnvironment = iWebHostEnvironment;
            _iAssetService = iAssetService;
            _iBorrowService = iBorrowService;
            _iBorrowAssetService = iBorrowAssetService;
            _iDepartmentService = iDepartmentService;
            _iUserConcurrentlyService = iUserConcurrentlyService;
            _iBorrowAssetHistoryService = iBorrowAssetHistoryService;
        }

        /// <summary>
        /// Yêu cầu mượn
        /// </summary>
        [HttpGet("GetList")]
        public IActionResult GetList(int page = 1, int pageSize = PageSizeConstants.BORROW, string keyword = "")
        {
            try
            {
                page = page < 1 ? 1 : page;
                pageSize = pageSize < 1 ? PageSizeConstants.BORROW : pageSize;

                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Tuple<List<BorrowModel>, int> data = _iBorrowService.GetList(page, pageSize, currentUser.ID, keyword);

                List<BorrowModel> borrows = data.Item1;
                int total = data.Item2;

                resultJs.data = new
                {
                    borrows = borrows,
                    total = total
                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Yêu cầu mượn
        /// </summary>
        [HttpPost("Request")]
        [ValidateModel]
        public IActionResult Request([FromBody] BorrowRequestJS borrowRequestJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                List<BorrowAssetModel> borrowAssets = new List<BorrowAssetModel>();

                List<AssetModel> assets = _iAssetService.Gets(borrowRequestJS.BorrowAssets.Select(p => p.AssetID).ToList());

                AssetModel asset = null;

                string borrowId = Guid.NewGuid().ToString();

                if (borrowRequestJS.Type == (int)AssetConstants.Types.Department)
                {
                    bool checkExist = _iDepartmentService.CheckExist(borrowRequestJS.DepartmentID);

                    if (!checkExist)
                    {
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.DepartmentNotExist, headerLanguage), data: resultJs);
                    }
                }
                else if (borrowRequestJS.Type == (int)AssetConstants.Types.User)
                {
                    bool checkExist = _iUserService.CheckExist(borrowRequestJS.UserID);

                    if (!checkExist)
                    {
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.UserNotExist, headerLanguage), data: resultJs);
                    }
                }
                else
                {
                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.TypeInvalid, headerLanguage), data: resultJs);
                }

                for (int i = 0; i < borrowRequestJS.BorrowAssets.Count; i++)
                {
                    asset = assets.FirstOrDefault(p => p.ID == borrowRequestJS.BorrowAssets[i].AssetID);

                    if (asset == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.AssetNotExist, headerLanguage).Replace("{0}", borrowRequestJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                    else if (asset.Status == (int)AssetConstants.Statuses.Using || asset.Status == (int)AssetConstants.Statuses.Borrowed)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.AssetUsingBorrow, headerLanguage).Replace("{0}", borrowRequestJS.BorrowAssets[i].AssetName), data: resultJs);
                    }

                    borrowAssets.Add(new BorrowAssetModel
                    {
                        ID = Guid.NewGuid().ToString(),
                        BorrowID = borrowId,
                        AssetID = borrowRequestJS.BorrowAssets[i].AssetID,
                        Status = (int)BorrowConstants.Statuses.RequestBorrow,
                        FromBorrowTime = borrowRequestJS.BorrowAssets[i].FromBorrowTime,
                        ToBorrowTime = borrowRequestJS.BorrowAssets[i].ToBorrowTime,
                    });
                }

                BorrowModel borrow = new BorrowModel
                {
                    ID = borrowId,
                    UserBorrowID = currentUser.ID,
                    Status = (int)BorrowConstants.Statuses.RequestBorrow,
                    RequestedDate = DateTime.Now,
                    CreatedBy = currentUser.ID,
                    CreatedDate = DateTime.Now,
                    DepartmentID = borrowRequestJS.DepartmentID,
                    UserID = borrowRequestJS.UserID,
                    Type = borrowRequestJS.Type,
                    ModifiedBy = currentUser.ID,
                    ModifiedDate = DateTime.Now,
                };

                borrowId = _iBorrowService.Create(borrow);

                if (string.IsNullOrEmpty(borrowId))
                {
                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.RequestFailule, headerLanguage), data: resultJs);
                }

                bool execute = _iBorrowAssetService.Create(borrowAssets);

                if (!execute)
                {
                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.RequestFailule, headerLanguage), data: resultJs);
                }

                resultJs.data = new
                {

                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.RequestSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy chi tiết 
        /// </summary>
        [HttpGet("Detail")]
        public IActionResult Detail(string id) 
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                BorrowModel borrow = _iBorrowService.Get(id);
                List<BorrowAssetModel> borrowAssets = _iBorrowAssetService.GetByBorrow(id);

                resultJs.data = new
                {
                    borrow = borrow,   
                    borrowAssets = borrowAssets
                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Duyệt cho mượn
        /// </summary>
        [HttpPut("ApproveBorrow")]
        [ValidateModel]
        public IActionResult ApproveBorrow([FromBody] BorrowApproveJS borrowApproveJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                BorrowModel borrow = _iBorrowService.Get(borrowApproveJS.ID);

                if (borrow == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.NotExist, headerLanguage), data: resultJs);
                }

                if (borrow.Type == (int)AssetConstants.Types.Department)
                {
                    bool checkExistRole = _iUserConcurrentlyService.CheckExist(borrow.DepartmentID, currentUser.ID);

                    if (!checkExistRole)
                    {
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.UserNotRoleApprove, headerLanguage), data: resultJs);
                    }
                }
                else if (borrow.Type == (int)AssetConstants.Types.User)
                {
                    if (borrow.UserID != currentUser.ID)
                    {
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.UserNotRoleApprove, headerLanguage), data: resultJs);
                    }
                }
                else
                {
                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.TypeInvalid, headerLanguage), data: resultJs);
                }

                List<AssetModel> assets = _iAssetService.Gets(borrowApproveJS.BorrowAssets.Select(p => p.AssetID).ToList());
                AssetModel asset = null;

                for (int i = 0; i < borrowApproveJS.BorrowAssets.Count; i++)
                {
                    asset = assets.FirstOrDefault(p => p.ID == borrowApproveJS.BorrowAssets[i].AssetID);

                    if (asset == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.AssetNotExist, headerLanguage).Replace("{0}", borrowApproveJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                    else if (asset.Status == (int)AssetConstants.Statuses.Using || asset.Status == (int)AssetConstants.Statuses.Borrowed)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.AssetUsingBorrow, headerLanguage).Replace("{0}", borrowApproveJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                }

                bool execute = _iBorrowService.UpdateApproveBorrow(borrowApproveJS.ID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.ApproveBorrowFailure, headerLanguage), data: resultJs);
                }

                execute = _iAssetService.UpdateApproveBorrows(borrowApproveJS.BorrowAssets.Select(p => p.AssetID).ToList());

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.ApproveBorrowFailure, headerLanguage), data: resultJs);
                }

                execute = _iBorrowAssetService.UpdateApproveBorrows(borrowApproveJS.BorrowAssets.Select(p => p.AssetID).ToList(), currentUser.ID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.ApproveBorrowFailure, headerLanguage), data: resultJs);
                }
                 
                resultJs.data = new
                {
                    
                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.ApproveBorrowSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Từ chối cho mượn
        /// </summary>
        [HttpPut("RefuseBorrow")]
        [ValidateModel]
        public IActionResult RefuseBorrow([FromBody] BorrowRefuseJS borrowRefuseJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                BorrowModel borrow = _iBorrowService.Get(borrowRefuseJS.ID);

                if (borrow == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.NotExist, headerLanguage), data: resultJs);
                }

                if (borrow.Type == (int)AssetConstants.Types.Department)
                {
                    bool checkExistRole = _iUserConcurrentlyService.CheckExist(borrow.DepartmentID, currentUser.ID);

                    if (!checkExistRole)
                    {
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.UserNotRoleApprove, headerLanguage), data: resultJs);
                    }
                }
                else if (borrow.Type == (int)AssetConstants.Types.User)
                {
                    if (borrow.UserID != currentUser.ID)
                    {
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.UserNotRoleApprove, headerLanguage), data: resultJs);
                    }
                }
                else
                {
                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.TypeInvalid, headerLanguage), data: resultJs);
                }

                List<AssetModel> assets = _iAssetService.Gets(borrowRefuseJS.BorrowAssets.Select(p => p.AssetID).ToList());
                AssetModel asset = null;

                for (int i = 0; i < borrowRefuseJS.BorrowAssets.Count; i++)
                {
                    asset = assets.FirstOrDefault(p => p.ID == borrowRefuseJS.BorrowAssets[i].AssetID);

                    if (asset == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.AssetNotExist, headerLanguage).Replace("{0}", borrowRefuseJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                }

                bool execute = _iBorrowService.UpdateRefuseBorrow(borrowRefuseJS.ID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.RefuseBorrowFailure, headerLanguage), data: resultJs);
                }

                execute = _iBorrowAssetService.UpdateRefuseBorrows(borrowRefuseJS.BorrowAssets.Select(p => p.AssetID).ToList(), currentUser.ID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.RefuseBorrowFailure, headerLanguage), data: resultJs);
                }

                resultJs.data = new
                {

                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.RefuseBorrowSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Trả tài sản
        /// </summary>
        [HttpPut("Pay")]
        [ValidateModel]
        public IActionResult Pay([FromBody] BorrowPayJS borrowPayJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                BorrowModel borrow = _iBorrowService.Get(borrowPayJS.ID);

                if (borrow == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.NotExist, headerLanguage), data: resultJs);
                }

                if (borrow.UserBorrowID != currentUser.ID)
                {
                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.UserNotRolePay, headerLanguage), data: resultJs);
                }

                List<AssetModel> assets = _iAssetService.Gets(borrowPayJS.BorrowAssets.Select(p => p.AssetID).ToList());
                List<BorrowAssetModel> borrowAssets = _iBorrowAssetService.Gets(borrowPayJS.BorrowAssets.Select(p => p.ID).ToList());
                AssetModel asset = null;
                BorrowAssetModel borrowAsset = null;

                for (int i = 0; i < borrowPayJS.BorrowAssets.Count; i++)
                {
                    asset = assets.FirstOrDefault(p => p.ID == borrowPayJS.BorrowAssets[i].AssetID);

                    if (asset == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.AssetNotExist, headerLanguage).Replace("{0}", borrowPayJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                    else if (!(asset.Status == (int)AssetConstants.Statuses.Using || asset.Status == (int)AssetConstants.Statuses.Borrowed))
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.AssetNotUsingBorrow, headerLanguage).Replace("{0}", borrowPayJS.BorrowAssets[i].AssetName), data: resultJs);
                    }

                    borrowAsset = borrowAssets.FirstOrDefault(p => p.ID == borrowPayJS.BorrowAssets[i].AssetID);

                    if (borrowAsset == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.BorrowAssetNotExist, headerLanguage).Replace("{0}", borrowPayJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                    else if (!(borrowAsset.Status == (int)BorrowAssetConstants.Statues.Verified || borrowAsset.Status == (int)BorrowAssetConstants.Statues.RefusePay))
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.BorrowAssetNotVerify, headerLanguage).Replace("{0}", borrowPayJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                }

                bool execute = _iBorrowService.UpdatePay(borrowPayJS.ID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.PayFailure, headerLanguage), data: resultJs);
                }

                execute = _iBorrowAssetService.UpdatePays(borrowPayJS.BorrowAssets.Select(p => p.AssetID).ToList());

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.PayFailure, headerLanguage), data: resultJs);
                }

                resultJs.data = new
                {
                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.PaySuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Duyệt trả
        /// </summary>
        [HttpPut("ApprovePay")]
        [ValidateModel]
        public IActionResult ApprovePay([FromBody] BorrowApprovePayJS borrowApprovePayJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                BorrowModel borrow = _iBorrowService.Get(borrowApprovePayJS.ID);

                if (borrow == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.NotExist, headerLanguage), data: resultJs);
                }

                if (borrow.Type == (int)AssetConstants.Types.Department)
                {
                    bool checkExistRole = _iUserConcurrentlyService.CheckExist(borrow.DepartmentID, currentUser.ID);

                    if (!checkExistRole)
                    {
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.UserNotRoleApprove, headerLanguage), data: resultJs);
                    }
                }
                else if (borrow.Type == (int)AssetConstants.Types.User)
                {
                    if (borrow.UserID != currentUser.ID)
                    {
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.UserNotRoleApprove, headerLanguage), data: resultJs);
                    }
                }
                else
                {
                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.TypeInvalid, headerLanguage), data: resultJs);
                }

                List<AssetModel> assets = _iAssetService.Gets(borrowApprovePayJS.BorrowAssets.Select(p => p.AssetID).ToList());
                List<BorrowAssetModel> borrowAssets = _iBorrowAssetService.Gets(borrowApprovePayJS.BorrowAssets.Select(p => p.ID).ToList());
                AssetModel asset = null;
                BorrowAssetModel borrowAsset = null;

                for (int i = 0; i < borrowApprovePayJS.BorrowAssets.Count; i++)
                {
                    asset = assets.FirstOrDefault(p => p.ID == borrowApprovePayJS.BorrowAssets[i].AssetID);

                    if (asset == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.AssetNotExist, headerLanguage).Replace("{0}", borrowApprovePayJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                    else if (asset.Status == (int)AssetConstants.Statuses.Using || asset.Status == (int)AssetConstants.Statuses.Borrowed)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.AssetUsingBorrow, headerLanguage).Replace("{0}", borrowApprovePayJS.BorrowAssets[i].AssetName), data: resultJs);
                    }

                    borrowAsset = borrowAssets.FirstOrDefault(p => p.ID == borrowApprovePayJS.BorrowAssets[i].AssetID);

                    if (borrowAsset == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.BorrowAssetNotExist, headerLanguage).Replace("{0}", borrowApprovePayJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                    else if (borrowAsset.Status != (int)BorrowAssetConstants.Statues.RequestPay)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.BorrowAssetNotRequestPay, headerLanguage).Replace("{0}", borrowApprovePayJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                }

                bool execute = _iBorrowService.UpdateApprovePay(borrowApprovePayJS.ID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.ApprovePayFailure, headerLanguage), data: resultJs);
                }

                execute = _iAssetService.UpdateApprovePay(borrowApprovePayJS.BorrowAssets.Select(p => p.AssetID).ToList());

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.ApprovePayFailure, headerLanguage), data: resultJs);
                }

                execute = _iBorrowAssetService.UpdateApprovePay(borrowApprovePayJS.BorrowAssets.Select(p => p.AssetID).ToList(), currentUser.ID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.ApprovePayFailure, headerLanguage), data: resultJs);
                }

                resultJs.data = new
                {

                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.ApprovePaySuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Từ chối cho trả
        /// </summary>
        [HttpPut("RefusePay")]
        [ValidateModel]
        public IActionResult RefusePay([FromBody] BorrowRefusePayJS borrowRefusePayJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                UserModel currentUser = _iUserService.GetUserCurrent2();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                BorrowModel borrow = _iBorrowService.Get(borrowRefusePayJS.ID);

                if (borrow == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.NotExist, headerLanguage), data: resultJs);
                }

                if (borrow.Type == (int)AssetConstants.Types.Department)
                {
                    bool checkExistRole = _iUserConcurrentlyService.CheckExist(borrow.DepartmentID, currentUser.ID);

                    if (!checkExistRole)
                    {
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.UserNotRoleApprove, headerLanguage), data: resultJs);
                    }
                }
                else if (borrow.Type == (int)AssetConstants.Types.User)
                {
                    if (borrow.UserID != currentUser.ID)
                    {
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.UserNotRoleApprove, headerLanguage), data: resultJs);
                    }
                }
                else
                {
                    return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.TypeInvalid, headerLanguage), data: resultJs);
                }

                List<AssetModel> assets = _iAssetService.Gets(borrowRefusePayJS.BorrowAssets.Select(p => p.AssetID).ToList());
                List<BorrowAssetModel> borrowAssets = _iBorrowAssetService.Gets(borrowRefusePayJS.BorrowAssets.Select(p => p.ID).ToList());
                AssetModel asset = null;
                BorrowAssetModel borrowAsset = null;

                for (int i = 0; i < borrowRefusePayJS.BorrowAssets.Count; i++)
                {
                    asset = assets.FirstOrDefault(p => p.ID == borrowRefusePayJS.BorrowAssets[i].AssetID);

                    if (asset == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.AssetNotExist, headerLanguage).Replace("{0}", borrowRefusePayJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                    else if (asset.Status == (int)AssetConstants.Statuses.Using || asset.Status == (int)AssetConstants.Statuses.Borrowed)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.AssetUsingBorrow, headerLanguage).Replace("{0}", borrowRefusePayJS.BorrowAssets[i].AssetName), data: resultJs);
                    }

                    borrowAsset = borrowAssets.FirstOrDefault(p => p.ID == borrowRefusePayJS.BorrowAssets[i].AssetID);

                    if (borrowAsset == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.BorrowAssetNotExist, headerLanguage).Replace("{0}", borrowRefusePayJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                    else if (borrowAsset.Status != (int)BorrowAssetConstants.Statues.RequestPay)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.BorrowAssetNotRequestPay, headerLanguage).Replace("{0}", borrowRefusePayJS.BorrowAssets[i].AssetName), data: resultJs);
                    }
                }

                bool execute = _iBorrowService.UpdateRefusePay(borrowRefusePayJS.ID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.RefusePayFailure, headerLanguage), data: resultJs);
                }

                execute = _iBorrowAssetService.UpdateApprovePay(borrowRefusePayJS.BorrowAssets.Select(p => p.AssetID).ToList(), currentUser.ID);

                if (!execute)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.RefusePayFailure, headerLanguage), data: resultJs);
                }

                BorrowAssetHistoryModel borrowAssetHistory = new BorrowAssetHistoryModel
                {
                    ID = Guid.NewGuid().ToString(),
                    ReasonRefusePay = borrowRefusePayJS.RefuseContent,
                    RefuseBy = currentUser.ID,
                    RefusePayDate = DateTime.Now,
                    RequestedDate = borrowAssets[0].PayRequestDate,
                    BorrowID = borrowRefusePayJS.ID
                };

                string borrowAssetHistoryId = _iBorrowAssetHistoryService.Create(borrowAssetHistory);

                if (string.IsNullOrEmpty(borrowAssetHistoryId))
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.RefusePayFailure, headerLanguage), data: resultJs);
                }

                resultJs.data = new
                {

                };

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Borrow.RefusePaySuccessfully, headerLanguage), data: resultJs); 
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
