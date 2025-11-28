using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.ShareLinks;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.ShareLinks;
using AIDI.Model.Config;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.Folders;
using AIDI.Model.Databases.ShareLinks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;

namespace AIDI.API.Controllers.ShareLinks
{
    public class ShareLinkController : CMSController
    {
        private readonly IShareLinkService _iShareLinkService;
        private readonly IAppSettings _iAppSetting;
        private readonly ICore2Context _iCore2Context;
        private readonly IFolderService _iFolderService;
        private readonly IFileService _iFileService;

        public ShareLinkController(IHttpContextAccessor iHttpContextAccessor, IShareLinkService iShareLinkService, IAppSettings iAppSettings, ICore2Context iCore2Context, IFolderService iFolderService, IFileService iFileService) : base(iHttpContextAccessor)
        {
            _iShareLinkService = iShareLinkService;
            _iAppSetting = iAppSettings;
            _iFolderService = iFolderService;
            _iFileService = iFileService;
            _iCore2Context = iCore2Context;
        }

        /// <summary>
        /// Lấy liên kết theo id tham chiếu
        /// </summary>
        /// <returns></returns>
        // [Authorize]
        [HttpGet("GetByRefId")]
        [Authorize]
        public IActionResult GetByRefId(string refId)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                ShareLinkModel shareLink = _iShareLinkService.GetByRefID(refId);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    shareLink = shareLink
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
        /// Tạo liên kết
        /// </summary>
        /// <returns></returns>
        // [Authorize]
        [Authorize]
        [HttpPost("Create")]
        public IActionResult Create([FromBody] ShareLinkCreateJS shareLinkCreateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                if (shareLinkCreateJS.Type == (int)ShareLinkConstants.Types.Folder) 
                {
                    FolderModel folderModel = _iFolderService.Get(shareLinkCreateJS.RefID);

                    if (folderModel == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotExist, headerLanguage), data: resultJs);
                    }

                    if (folderModel.RefType == (int)FolderConstants.RefTypes.MonumentPrivate)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Folder.NotShare, headerLanguage), data: resultJs);
                    }
                }
                else if (shareLinkCreateJS.Type == (int)ShareLinkConstants.Types.File)
                {
                    FileModel fileModel = _iFileService.Get(shareLinkCreateJS.RefID);

                    if (fileModel == null)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotExist, headerLanguage), data: resultJs);
                    }

                    if (fileModel.RefType == (int)FolderConstants.RefTypes.MonumentPrivate)
                    {
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.File.NotShare, headerLanguage), data: resultJs);
                    }
                }

                if (!string.IsNullOrEmpty(shareLinkCreateJS.Password))
                {
                    if (!PasswordUtil.CheckValid(shareLinkCreateJS.Password))
                    {
                        errors.Add("Password", CheckDataMessageConstants.Global.PASSWORD_INVALID());
                    }
                    else
                    {
                        shareLinkCreateJS.Password = PasswordUtil.EncryptAES2(shareLinkCreateJS.Password, _iAppSetting.SecretKeyAES2);
                    }
                }

                if (errors.Count > 0)
                {
                    return ResponseServerExtension.Failure2(this, errors: errors, data: resultJs);
                }

                string id = Guid.NewGuid().ToString();

                string token = _iShareLinkService.GenerateToken(shareLinkCreateJS.RefID);

                ShareLinkModel shareLinkModel = new ShareLinkModel
                {
                    ID = id,
                    UserID = userId,
                    Password = shareLinkCreateJS.Password,
                    RefID = shareLinkCreateJS.RefID,
                    CreatedBy = userId,
                    CreatedDate = DateTime.Now,
                    Token = token,
                    Type = shareLinkCreateJS.Type,
                    Status = (int)ShareLinkConstants.Statuses.Enable
                };

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        id = _iShareLinkService.Create(shareLinkModel, iDBTransaction);

                        if (!string.IsNullOrEmpty(id))
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();

                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ShareLink.CreateFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();

                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ShareLink.CreateFailure, headerLanguage), data: resultJs);
                    }
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                    token = token
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ShareLink.CreateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Cập nhật liên kết
        /// </summary>
        /// <returns></returns>
        // [Authorize]
        [Authorize]
        [HttpPut("Update")]
        public IActionResult Update([FromBody] ShareLinkUpdateJS shareLinkUpdateJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                ShareLinkModel shareLink = _iShareLinkService.GetByRefID(shareLinkUpdateJS.RefID);

                if (shareLink == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ShareLink.NotExist, headerLanguage), data: resultJs);
                }

                Dictionary<string, string> errors = new Dictionary<string, string>();

                if (!string.IsNullOrEmpty(shareLinkUpdateJS.Password))
                {
                    if (!PasswordUtil.CheckValid(shareLinkUpdateJS.Password))
                    {
                        errors.Add("Password", CheckDataMessageConstants.Global.PASSWORD_INVALID());
                    }
                    else
                    {
                        shareLinkUpdateJS.Password = PasswordUtil.EncryptAES2(shareLinkUpdateJS.Password, _iAppSetting.SecretKeyAES2);
                    }
                }

                if (errors.Count > 0)
                {
                    return ResponseServerExtension.Failure2(this, errors: errors, data: resultJs);
                }

                shareLink.ModifiedBy = userId;
                shareLink.ModifiedDate = DateTime.Now;
                shareLink.Password = shareLinkUpdateJS.Password;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool execute = _iShareLinkService.Update(shareLink, iDBTransaction);

                        if (execute)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();

                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ShareLink.UpdateFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();

                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ShareLink.UpdateFailure, headerLanguage), data: resultJs);
                    }
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {
                   
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ShareLink.UpdateSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Thay đổi trạng thái chỉa sẻ liên kết
        /// </summary>
        /// <returns></returns>
        // [Authorize]
        [Authorize]
        [HttpPatch("ChangeStatus")]
        public IActionResult ChangeStatus([FromBody] ShareLinkChangeStatusJS shareLinkChangeStatusJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string userId = CurrentUser.UserID;

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                ShareLinkModel shareLink = _iShareLinkService.GetByRefID(shareLinkChangeStatusJS.RefID);

                if (shareLink == null)
                {
                    return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ShareLink.NotExist, headerLanguage), data: resultJs);
                }

                shareLink.ModifiedBy = userId;
                shareLink.ModifiedDate = DateTime.Now;
                shareLink.Status = shareLinkChangeStatusJS.Status;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool execute = _iShareLinkService.ChangeStatus(shareLink, iDBTransaction);

                        if (execute)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();

                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ShareLink.ChangeStatusFailure, headerLanguage), data: resultJs);
                        }
                    }
                    catch
                    {
                        iDBTransaction.Rollback();

                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ShareLink.ChangeStatusFailure, headerLanguage), data: resultJs);
                    }
                }

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = new
                {

                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.ShareLink.ChangeStatusSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
