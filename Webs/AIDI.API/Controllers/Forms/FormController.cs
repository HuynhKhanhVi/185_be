using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.Extensions;
using AIDI.Core.Languages;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Chats;
using AIDI.JS.Forms;
using AIDI.Model.Config;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Data;
using System;
using AIDI.Core.Services.Forms;
using AIDI.Model.Databases.Forms;
using AIDI.Core.Services.FormUsers;
using AIDI.Helpers;
using AIDI.Model.Systems.CloudCDNs;
using System.Threading.Tasks;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Utils;
using AIDI.Model.Databases.FormUsers;

namespace AIDI.API.Controllers.Forms
{
    public class FormController : CMSController
    {
        private readonly ICore2Context _iCore2Context;
        private readonly IFormServices _iFormServices;
        private readonly IFormUserServices _iFormUserServices;
        private ICloudCDNCreateQueueService _iCloudCDNCreateQueueService;
        public FormController(
            IHttpContextAccessor accessor,
            ICore2Context iCore2Context,
            IFormServices iFormServices,
            IFormUserServices iFormUserServices,
            ICloudCDNCreateQueueService iCloudCDNCreateQueueService
            ) : base(accessor)
        {
            _iCore2Context = iCore2Context;
            _iFormServices = iFormServices;
            _iFormUserServices = iFormUserServices;
            _iCloudCDNCreateQueueService = iCloudCDNCreateQueueService;
        }

        /// <summary>
        /// Lấy danh sách
        /// </summary>
        [HttpPost("GetList")]
        [Authorize]
        public IActionResult GetList(GetListFormsJS getListFormsJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                IEnumerable<FormModel> listForms = _iFormServices.GetList(getListFormsJS);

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
        [Authorize]
        public IActionResult GetDetail(string ID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                FormModel formModel = _iFormServices.GetDetail(ID);

                IEnumerable<FormUserModel> formUsers = _iFormUserServices.GetDetailByFormID(ID);

                resultJs.data = new { formModel, formUsers };
                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Tạo biểu mẫu
        /// </summary>
        [HttpPost("Create")]
        [Authorize(FunctionConstants.Formmanagement, ActionConstants.Add)]
        public IActionResult Create(CreateFormJS createFormJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                createFormJS.CreateBy = currentUserID;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        string idForm = _iFormServices.Create(createFormJS, iDBTransaction);

                        bool excuteFormUsers = createFormJS.Personnal == (int)FormConstants.Personnal.All || _iFormUserServices.CreateBatch(createFormJS.FormUsers, idForm, iDBTransaction);

                        if (!string.IsNullOrEmpty(idForm) && excuteFormUsers)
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

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Cập nhật biểu mẫu
        /// </summary>
        [HttpPost("Update")]
        [Authorize(FunctionConstants.Formmanagement, ActionConstants.Edit)]
        public IActionResult Update(CreateFormJS createFormJS)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                FormModel formModel = _iFormServices.GetDetail(createFormJS.ID);

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteUpdate = _iFormServices.Update(createFormJS, iDBTransaction);

                        bool excuteDeleteFormUsers = formModel.Personnal == createFormJS.Personnal || _iFormServices.DeleteUser(createFormJS.ID, iDBTransaction);

                        bool excuteCreateFormUsers = !(formModel.Personnal != createFormJS.Personnal && createFormJS.Personnal != (int)FormConstants.Personnal.All) || _iFormUserServices.CreateBatch(createFormJS.FormUsers, formModel.ID, iDBTransaction);

                        if (excuteUpdate && excuteDeleteFormUsers && excuteCreateFormUsers)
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

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Ghim hoặc bỏ ghim biểu mẫu
        /// </summary>
        [HttpGet("PinOrUnPin")]
        [Authorize]
        public IActionResult PinOrUnPin(string formID, bool isPin)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excutePin = _iFormServices.PinOrUnpin(formID, isPin, iDBTransaction);

                        if (excutePin)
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

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xóa biểu mẫu
        /// </summary>
        [HttpGet("Delete")]
        [Authorize(FunctionConstants.Formmanagement, ActionConstants.Delete)]
        public IActionResult Delete(string formID)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                bool isUsed = _iFormServices.CheckIsUsed(formID);

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteDelete = isUsed ? _iFormServices.UpdateStatus(formID, (int)FormConstants.Status.Cancelled, iDBTransaction) : _iFormServices.Delete(formID, iDBTransaction);

                        if (excuteDelete)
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

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        /// <summary>
        /// Xóa nhiều biểu mẫu
        /// </summary>
        [HttpPost("DeleteMulti")]
        [Authorize(FunctionConstants.Formmanagement, ActionConstants.Delete)]
        public IActionResult DeleteMulti([FromBody] List<string> formIDs)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                string currentUserID = CurrentUser.UserID;

                List<string> lstUsed = [];
                List<string> lstNotUsed = [];

                foreach (var item in formIDs)
                {
                    bool isUsed = _iFormServices.CheckIsUsed(item);

                    if (isUsed)
                        lstUsed.Add(item);
                    else
                        lstNotUsed.Add(item);
                }

                using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
                {
                    try
                    {
                        bool excuteDeletes = lstNotUsed.Count == 0 || _iFormServices.DeleteMulti(lstNotUsed, iDBTransaction);

                        bool excuteUpdateStatus = lstUsed.Count == 0 || _iFormServices.UpdateStatusMulti(lstNotUsed, (int)FormConstants.Status.Cancelled, iDBTransaction);

                        if (excuteDeletes && excuteUpdateStatus)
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

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Global.GetDataSuccessfully, headerLanguage), data: resultJs);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("CreateFile")]
        [Authorize]
        public async Task<IActionResult> CreateFile(string fileName)
        {
            try
            {
                if (string.IsNullOrEmpty(fileName))
                {
                    return ResponseServerExtension.Failure(this, message: "Vui lòng nhập tên file");
                }

                string newFileName = StringHelper.RemoveSign4VietnameseString(fileName).ToLower().Trim();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                string docID = Guid.NewGuid().ToString();

                CreateFileCloudJS createFileCloudJS = new CreateFileCloudJS();

                createFileCloudJS.Path = PathConstant.Forms.File.Replace("{0}", docID) + "/" + newFileName + ".docx";
                createFileCloudJS.IsPrivate = true;
                createFileCloudJS.Token = HttpContext.GetCreateFileModelToken().Token;

                ResponseCreateFileModel data = await _iCloudCDNCreateQueueService.QueueCreateTask(createFileCloudJS);

                object res = new
                {
                    data = data.Data,
                    id = docID
                };

                return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateDocumentSuccessfully, headerLanguage), data: res);
            }
            catch (Exception ex)
            {
                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }
    }
}
