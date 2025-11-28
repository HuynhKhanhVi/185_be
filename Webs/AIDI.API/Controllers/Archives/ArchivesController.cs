using AIDI.API.Controllers.CMSs;
using AIDI.Core.Authorize;
using AIDI.Core.CloudCDNs;
using AIDI.Core.Extensions;
using AIDI.Core.Filters;
using AIDI.Core.Languages;
using AIDI.Core.Logs.LogServers;
using AIDI.Core.Services.Archives;
using AIDI.Core.Services.DocumentService;
using AIDI.Core.Services.Folders;
using AIDI.Core.Services.Roles;
using AIDI.Core.Services.TaskDocumentFiles;
using AIDI.Core.Services.TaskDocumentHistories;
using AIDI.Core.Services.TaskDocuments;
using AIDI.Core.Services.Users;
using AIDI.Core.Utils;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.CloudCDNs;
using AIDI.JS.Documents;
using AIDI.JS.Notifications;
using AIDI.JS.Tasks;
using AIDI.Model.Config;
using AIDI.Model.Databases.Archives;
using AIDI.Model.Databases.Departments;
using AIDI.Model.Databases.Documents;
using AIDI.Model.Databases.FileData;
using AIDI.Model.Databases.Files;
using AIDI.Model.Databases.TaskDocumentFile;
using AIDI.Model.Databases.TaskDocuments;
using AIDI.Model.Databases.TaskFiles;
using AIDI.Model.Databases.TaskHistories;
using AIDI.Model.Databases.TaskLevel;
using AIDI.Model.Databases.Tasks;
using AIDI.Model.Databases.TaskUsers;
using AIDI.Model.Databases.UrgencyLevel;
using AIDI.Model.Databases.Users;
using AIDI.Model.Systems.CloudCDNs;
using AIDI.Model.Systems.Staffs;
using AIDI.ViewModel.Staffs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Stripe.Issuing;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
namespace AIDI.API.Controllers.Archives
{
    public class ArchivesController : CMSController
    {
        private readonly ITaskDocumentService _iTaskDocumentService;
        private readonly ICore2Context _iCore2Context;
        private IFileService _iFileService;
        private readonly IRoleService _iRoleService;
        private IFileDataService _iFileDataService;
        private readonly ITaskDocumentFileService _iTaskDocumentFileService;
        private readonly ITaskDocumentHistoriesServices _iTaskDocumentHistoriesServices;
        private ICloudCDNUploadQueueService _iCloudCDNUploadQueueService;
        private ICloudCDNCreateQueueService _iCloudCDNCreateQueueService;
        private readonly IDocumentService _iDocumentService;
        private readonly IUserService _iUserService;
        private readonly IArchiveService _iarchiveService;
        public ArchivesController(
            IHttpContextAccessor accessor,
            IUserService iUserService,
            ITaskDocumentService iTaskDocumentService,
            ICore2Context iCore2Context,
            IFileService iFileService,
            IFileDataService iFileDataService,
            ITaskDocumentHistoriesServices taskDocumentHistoriesServices,
            ICloudCDNUploadQueueService iCloudCDNUploadQueueService,
            ITaskDocumentFileService taskDocumentFileService,
            ICloudCDNCreateQueueService iCloudCDNCreateQueueService,
            IDocumentService iDocumentService,
            IRoleService roleService,
            IArchiveService archiveService

            ) : base(accessor)
        {
            _iTaskDocumentService = iTaskDocumentService;
            _iUserService = iUserService;
            _iCore2Context = iCore2Context;
            _iRoleService = roleService;
            _iFileService = iFileService;
            _iFileDataService = iFileDataService;
            _iCloudCDNUploadQueueService = iCloudCDNUploadQueueService;
            _iTaskDocumentFileService = taskDocumentFileService;
            _iCloudCDNCreateQueueService = iCloudCDNCreateQueueService;
            _iTaskDocumentHistoriesServices = taskDocumentHistoriesServices;
            _iDocumentService = iDocumentService;
            _iarchiveService = archiveService;
        }

        [HttpGet("GetDocumentAdvise")]
        [Authorize]
        public IActionResult GetDocumentAdvise(string departmentID, string activeTab, DateTime? fromTime, DateTime? toTime, string searchKey, string orderBy)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<ArchivesModel> archivesModel = _iarchiveService.GetDocumentAdvise(departmentID, activeTab, fromTime, toTime, searchKey, orderBy);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = archivesModel;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("GetDepartmentIDByUserID")]
        [Authorize]
        public IActionResult GetDepartmentIDByUserID(string id)
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<DeptsModel> deptsModels = _iarchiveService.GetDepartmentIDByUserID(id);

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = deptsModels;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("getDepartment")]
        [Authorize]
        public IActionResult GetDepartment()
        {
            try
            {
                ResultJs resultJs = new ResultJs();

                string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                Dictionary<string, string> errors = new Dictionary<string, string>();

                IEnumerable<DepartmentModel> deptsModels = _iarchiveService.GetDepartment();

                resultJs.status = (int)ResponseServerStatusCodeConstants.Success;

                resultJs.data = deptsModels;

                return ResponseServerExtension.Success(this, message: "lấy data thành công", data: resultJs);

            }
            catch (Exception ex)
            {
                LogServerService.LogError(ex.ToString());

                return ResponseServerExtension.Failure(this, message: ex.ToString());
            }
        }

        [HttpGet("MoveDocument")]
        [Authorize]
        public IActionResult MoveDocument(string deptProcessingID, string deptID, string categoryID)
        {
            using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
            {
                try
                {
                    ResultJs resultJs = new ResultJs();

                    string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                    Dictionary<string, string> errors = new Dictionary<string, string>();

                    bool moveDocument = _iarchiveService.MoveDocument(deptProcessingID, deptID, categoryID, iDBTransaction);
                    if (moveDocument)
                    {
                        iDBTransaction.Commit();
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateSuccessfully, headerLanguage));
                    }
                    else
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
                    }
                }
                catch (Exception ex)
                {
                    LogServerService.LogError(ex.ToString());
                    return ResponseServerExtension.Failure(this, message: ex.ToString());
                }

            }
        }

        [HttpGet("DeleteDocument")]
        [Authorize]
        public IActionResult DeleteDocument(string documentId)
        {
            using (IDbTransaction iDBTransaction = _iCore2Context.BeginTransaction())
            {
                try
                {
                    ResultJs resultJs = new ResultJs();

                    string headerLanguage = LanguageService.GetHeaderLanguage(HttpContext.Request);

                    Dictionary<string, string> errors = new Dictionary<string, string>();

                    bool deleteDocument = _iarchiveService.DeleteDocument(documentId, iDBTransaction);
                    if (deleteDocument)
                    {
                        iDBTransaction.Commit();
                        return ResponseServerExtension.Success(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateSuccessfully, headerLanguage));
                    }
                    else
                    {
                        iDBTransaction.Rollback();
                        return ResponseServerExtension.Failure(this, message: LanguageService.TranslateFile(LanguageConstants.KeyFiles.Task.CreateFailure, headerLanguage));
                    }
                }
                catch (Exception ex)
                {
                    LogServerService.LogError(ex.ToString());
                    return ResponseServerExtension.Failure(this, message: ex.ToString());
                }

            }
        }

    }
}
