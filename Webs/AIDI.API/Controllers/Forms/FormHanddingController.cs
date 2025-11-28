using AIDI.API.Controllers.CMSs;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Forms;
using AIDI.Model.Config;
using AIDI.Model.Databases.Forms;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;
using AIDI.Core.Authorize;
using AIDI.Core.Services.FormHandlings;
using AIDI.Model.Databases.FormHandlings;
using AIDI.Model.Databases.FormUsers;
using AIDI.Core.Services.FormHandlingResults;
using AIDI.Model.Databases.FormHanddingResults;
using System.Data;
using AIDI.JS.CloudCDNs;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.Core.Utils;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Services.Forms;
using System.Threading.Tasks;
using System.Linq;
using AIDI.JS.Notifications;
using AIDI.Model.Databases.TaskUsers;
using AIDI.JS.Tasks;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.Notifications;
using AIDI.Model.Databases.Users;
using AIDI.Core.Services.Users;
using AIDI.Core.SignalR;

namespace AIDI.API.Controllers.Forms
{
    public class FormHanddingController : CMSController
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IFormHandlingServices _iFormHandlingServices;
        private readonly IFormHandlingResultsServices _iFormHandlingResultsServices;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        private readonly IFormServices _iFormServices;
        private readonly IRoleService _iRoleService;
        private readonly INotificationService _iNotificationService;
        private readonly IUserService _iUserService;
        private readonly ISignalRHelperService _iSignalRHelperService;
        public FormHanddingController(
            IHttpContextAccessor accessor,
            ICore2Context iCore2Context,
            IFormHandlingServices iFormHandlingServices,
            IFormHandlingResultsServices iFormHandlingResultsServices,
            ICloudCDNUploadQueueService iCloudCDNUploadQueueService,
            IFormServices iFormServices,
            IRoleService iRoleService,
            INotificationService iNotificationService,
            IUserService iUserService,
            ISignalRHelperService iSignalRHelperService
            ) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iFormHandlingServices = iFormHandlingServices;
            _iFormHandlingResultsServices = iFormHandlingResultsServices;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
            _iFormServices = iFormServices;
            _iRoleService = iRoleService;
            _iNotificationService = iNotificationService;
            _iUserService = iUserService;
            _iSignalRHelperService = iSignalRHelperService;
        }

        /// <summary>
        /// Lấy danh sách
        /// </summary>
        [HttpPost("GetList")]
        [Authorize(FunctionConstants.Wordprocessing, ActionConstants.View)]
        public IActionResult GetList(GetListFormHanddingJS getListFormHanddingJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;
                getListFormHanddingJS.UserID = currentUserID;

                IEnumerable<FormHandlingModel> listForms = _iFormHandlingServices.GetList(getListFormHanddingJS);

                resultJs.data = listForms;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy danh sách
        /// </summary>
        [HttpGet("GetCountFormHandding")]
        [Authorize(FunctionConstants.Wordprocessing, ActionConstants.View)]
        public IActionResult GetCountFormHandding()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                IEnumerable<CountFormHanddingJS> listForms = _iFormHandlingServices.GetCountFormHandding(currentUserID);

                resultJs.data = listForms;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy chi tiết
        /// </summary>
        [HttpGet("GetDetail")]
        [Authorize(FunctionConstants.Wordprocessing, ActionConstants.View)]
        public IActionResult GetDetail(string ID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                FormHandlingModel formHandlingModel = _iFormHandlingServices.GetDetail(ID);

                IEnumerable<FormHanddingResultModel> FormHanddingResults = _iFormHandlingResultsServices.GetByFormHanndingID(ID);

                resultJs.data = new { formHandlingModel, FormHanddingResults };
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Lấy danh sách select
        /// </summary>
        [HttpPost("GetListDropDown")]
        [Authorize]
        public IActionResult GetListDropDown()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                IEnumerable<FormModel> listForms = _iFormHandlingServices.GetListDropdown(currentUserID);

                resultJs.data = listForms;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Sao chép form
        /// </summary>
        [HttpGet("CloneForm")]
        [Authorize]
        public async Task<IActionResult> CloneForm(string formID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                FormModel formHandlingModel = _iFormServices.GetDetail(formID);

                string newIdFormHandding = Guid.NewGuid().ToString();

                CloneFileJS cloneFileJS = HttpContext.GetCloneFileModelToken();
                cloneFileJS.Path = formHandlingModel.Form;
                cloneFileJS.UserID = currentUserID;
                cloneFileJS.Folder = PathConstant.FormsHandding.File.Replace("{0}", newIdFormHandding);

                ResponseCloneFileModel responseCloneFileModel = null;

                responseCloneFileModel = await _iCloudCDNUploadQueueService.QueueCloneTask(cloneFileJS);
                //Url = "https://185-cloud-cdn.daiquocviet.vn/formhanddings/3740eb43-c78c-4dfd-b92c-e0ada81dc6b0/files/bieu mau cong viec.docx"

                string ulrClone = Uri.TryCreate(responseCloneFileModel.Data.Url, UriKind.Absolute, out var u)
                        ? Uri.UnescapeDataString(u.AbsolutePath)
                        : "/" + responseCloneFileModel.Data.Url.TrimStart('/');

                resultJs.data = new { ulrClone = responseCloneFileModel.Data.Path, newIdFormHandding };
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Tạo mới
        /// </summary>
        [HttpPost("Create")]
        [Authorize(FunctionConstants.Wordprocessing, ActionConstants.Add)]
        public async Task<IActionResult> Create(CreateFormHanddingJS createFormHanddingJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                createFormHanddingJS.CreatedBy = currentUserID;
                //FormModel formHandlingModel = _iFormServices.GetDetail(createFormHanddingJS.FormID);

                //string newIdFormHandding = Guid.NewGuid().ToString();

                //CloneFileJS cloneFileJS = HttpContext.GetCloneFileModelToken();
                //cloneFileJS.Path = formHandlingModel.Form;
                //cloneFileJS.UserID = currentUserID;
                //cloneFileJS.Folder = PathConstant.FormsHandding.File.Replace("{0}", newIdFormHandding);

                //ResponseCloneFileModel responseCloneFileModel = null;

                //responseCloneFileModel = await _iCloudCDNUploadQueueService.QueueCloneTask(cloneFileJS);
                ////Url = "https://185-cloud-cdn.daiquocviet.vn/formhanddings/3740eb43-c78c-4dfd-b92c-e0ada81dc6b0/files/bieu mau cong viec.docx"

                //string ulrClone = Uri.TryCreate(responseCloneFileModel.Data.Url, UriKind.Absolute, out var u)
                //        ? Uri.UnescapeDataString(u.AbsolutePath)
                //        : "/" + responseCloneFileModel.Data.Url.TrimStart('/');

                //createFormHanddingJS.ID = newIdFormHandding;
                //createFormHanddingJS.Form = ulrClone;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string idFormHandding = _iFormHandlingServices.Create(createFormHanddingJS, iDBTransaction);
                        createFormHanddingJS.ID = idFormHandding;
                        //bool excuteFormUsers = createFormJS.Personnal == (int)FormConstants.Personnal.All || _iFormUserServices.CreateBatch(createFormJS.FormUsers, idForm, iDBTransaction);

                        bool excute = _iFormHandlingResultsServices.CreateBatch(createFormHanddingJS.FormHanddingResults, idFormHandding, iDBTransaction);

                        if (!string.IsNullOrEmpty(idFormHandding) && excute)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
                        }
                    }
                    catch (Exception ex)
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: ex.ToString());
                    }
                }

                #region Notifications
                if (createFormHanddingJS.Status != (int)FormConstants.Status.Draft)
                {
                    string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);
                    FormModel formModel = _iFormServices.GetDetail(createFormHanddingJS.FormID);
                    UserModel currentUser = _iUserService.GetUserCurrent2();
                    List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                    List<string> listUsers = createFormHanddingJS.FormHanddingResults.Select(x => x.UserID).ToList();
                    foreach (var item in listUsers)
                    {
                        string notiID = Guid.NewGuid().ToString();
                        NotificationCreateJS objNoti = new NotificationCreateJS
                        {
                            ID = notiID,
                            Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.FormHanddingTitle, headerLanguage),
                            Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.FormHandding, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", $"{formModel.Name}"),
                            Type = (int)NotificationsConstants.Type.Form,
                            RefID = createFormHanddingJS.ID,
                            Time = DateTime.Now,
                            From = CurrentUser.UserID,
                            To = item,
                            UniqueKey = FunctionConstants.Wordprocessing
                        };

                        _iSignalRHelperService.SendSingleNotification(item, objNoti);

                        notificationCreateJS.Add(objNoti);
                    }

                    _iNotificationService.CreateBatch(notificationCreateJS);
                }
                #endregion

                resultJs.data = null;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Update
        /// </summary>
        [HttpPost("Update")]
        [Authorize(FunctionConstants.Wordprocessing, ActionConstants.Update)]
        public async Task<IActionResult> Update(CreateFormHanddingJS createFormHanddingJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                FormModel formHandlingModel = _iFormServices.GetDetail(createFormHanddingJS.FormID);

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteDelete = _iFormHandlingResultsServices.DeleteByFormHanddingID(createFormHanddingJS.ID, iDBTransaction);

                        bool excuteCretae = _iFormHandlingResultsServices.CreateBatch(createFormHanddingJS.FormHanddingResults, createFormHanddingJS.ID, iDBTransaction);

                        bool excuteUpdateStatus = _iFormHandlingServices.UpdateStatus(createFormHanddingJS.ID, (int)FormHangdingConstants.Status.Sent, iDBTransaction);

                        if (excuteDelete && excuteCretae && excuteUpdateStatus)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
                        }
                    }
                    catch (Exception ex)
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: ex.ToString());
                    }
                }

                #region Notifications

                string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);
                FormModel formModel = _iFormServices.GetDetail(createFormHanddingJS.FormID);
                UserModel currentUser = _iUserService.GetUserCurrent2();
                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                List<string> listUsers = createFormHanddingJS.FormHanddingResults.Select(x => x.UserID).ToList();
                foreach (var item in listUsers)
                {
                    string notiID = Guid.NewGuid().ToString();
                    NotificationCreateJS objNoti = new NotificationCreateJS
                    {
                        ID = notiID,
                        Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.FormHanddingTitle, headerLanguage),
                        Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.FormHandding, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", $"{formModel.Name}"),
                        Type = (int)NotificationsConstants.Type.Form,
                        RefID = createFormHanddingJS.ID,
                        Time = DateTime.Now,
                        From = CurrentUser.UserID,
                        To = item,
                        UniqueKey = FunctionConstants.Wordprocessing
                    };

                    _iSignalRHelperService.SendSingleNotification(item, objNoti);

                    notificationCreateJS.Add(objNoti);
                }

                _iNotificationService.CreateBatch(notificationCreateJS);

                #endregion

                resultJs.data = null;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Duyệt 
        /// </summary>
        [HttpPost("Confirm")]
        [Authorize(FunctionConstants.Wordprocessing, ActionConstants.Verify)]
        public async Task<IActionResult> Confirm(FormHanddingConfirmJS formHanddingConfirmJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                formHanddingConfirmJS.UserID = currentUserID;

                bool isCanUpdateStatusSuccess = _iCore2Context.Query<int>(@"
                    select 1 from FormHanddingResult 
                    where FormHanddingID = @FormHanddingID 
                        and UserID != @UserID and IsResult is null",
                    new
                    {
                        FormHanddingID = formHanddingConfirmJS.FormHanddingID,
                        UserID = currentUserID
                    }
                ).FirstOrDefault() <= 0;

                bool isCanUpdateFail = formHanddingConfirmJS.IsResult == false;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteConfirm = _iFormHandlingResultsServices.CornfirmFormHanddingResult(formHanddingConfirmJS, iDBTransaction);

                        bool excuteStatusSuccess = true;
                        bool excuteStatusFailure = true;

                        if (isCanUpdateFail)
                        {
                            excuteStatusFailure = _iFormHandlingServices.UpdateStatus(formHanddingConfirmJS.FormHanddingID, (int)FormHangdingConstants.Status.Rejected, iDBTransaction);
                        }
                        else if (isCanUpdateStatusSuccess)
                        {
                            excuteStatusSuccess = _iFormHandlingServices.UpdateStatus(formHanddingConfirmJS.FormHanddingID, (int)FormHangdingConstants.Status.Approved, iDBTransaction);
                        }

                        if (excuteConfirm)
                        {
                            iDBTransaction.Commit();
                        }
                        else
                        {
                            iDBTransaction.Rollback();
                            return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
                        }
                    }
                    catch (Exception ex)
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: ex.ToString());
                    }
                }

                #region Notifications
                string roleName = _iRoleService.GetRoleNameByUserID(CurrentUser.UserID);
                FormModel formModel = _iFormServices.GetDetailByFormHanddingID(formHanddingConfirmJS.FormHanddingID);
                UserModel currentUser = _iUserService.GetUserCurrent2();
                FormHandlingModel formHandlingModel = _iFormHandlingServices.GetDetail(formHanddingConfirmJS.FormHanddingID);
                List<NotificationCreateJS> notificationCreateJS = new List<NotificationCreateJS>();
                string statusName = formHanddingConfirmJS.IsResult == true ? "Đồng ý" : "Từ chối";

                string notiID = Guid.NewGuid().ToString();
                NotificationCreateJS objNoti = new NotificationCreateJS
                {
                    ID = notiID,
                    Title = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.FormHanddingConfirmTitle, headerLanguage),
                    Content = LanguageService.TranslateFile(LanguageConstants.KeyFiles.Notifications.FormHanddingConfirm, headerLanguage).Replace("{0}", $"{roleName}").Replace("{1}", $"{currentUser.FullName}").Replace("{2}", $"{statusName}").Replace("{3}", $"{formModel.Name}"),
                    Type = (int)NotificationsConstants.Type.Form,
                    RefID = formHandlingModel.ID,
                    Time = DateTime.Now,
                    From = CurrentUser.UserID,
                    To = formHandlingModel.CreatedBy,
                    UniqueKey = FunctionConstants.Wordprocessing
                };

                _iSignalRHelperService.SendSingleNotification(formHandlingModel.CreatedBy, objNoti);

                notificationCreateJS.Add(objNoti);


                _iNotificationService.CreateBatch(notificationCreateJS);
                #endregion

                resultJs.data = null;
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
