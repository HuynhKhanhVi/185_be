using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Documents;
using AIDI.JS.Tasks;
using AIDI.Model.Databases.Archives;
using AIDI.Model.Databases.Departments;
using AIDI.Model.Databases.Documents;
using AIDI.Model.Databases.TaskDocumentFile;
using AIDI.Model.Databases.TaskDocuments;
using AIDI.Model.Databases.TaskFiles;
using AIDI.Model.Databases.TaskHistories;
using AIDI.Model.Databases.Tasks;
using AIDI.Model.Databases.TaskUsers;
using AIDI.Model.Databases.UrgencyLevel;
using AIDI.ViewModel.Staffs;
using Dapper;
using Microsoft.AspNetCore.Http.HttpResults;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.Archives
{
    public interface IArchiveService
    {
        IEnumerable<ArchivesModel> GetDocumentAdvise(string departmentID, string activeTab, DateTime? fromTime, DateTime? toTime, string searchKey, string orderBy);
        IEnumerable<DeptsModel> GetDepartmentIDByUserID(string id);
        IEnumerable<DepartmentModel> GetDepartment();

        bool MoveDocument(string deptProcessingID, string deptID, string categoryID, IDbTransaction iDBTransaction = null);
        bool DeleteDocument(string documentId, IDbTransaction iDBTransaction = null);


        //IEnumerable<UrgencyLevelModel> GetUrgencyLevel();
        //IEnumerable<HandSignatureDocument> GetListSig();
        //IEnumerable<TaskDocumentPendingModel> GetListPendingDocument(string tab);
        //IEnumerable<TaskDocumentPendingModel> GetInternalDocuments(string departmentID);
        //IEnumerable<TaskDocumentPendingModel> GetDepartmentDocuments(string departmentID, string tab);
        //IEnumerable<TaskDocumentPendingModel> GetDocumentDetails(string ID);
        //IEnumerable<TotalDocument> GetDocumentCount();
        //IEnumerable<TotalDocument> GetTotalDocumentGoandArrives(string departmentID);
        //IEnumerable<TotalDocument> GetToTalTaskDocumentsInternal(string departmentID);
        //IEnumerable<DocumentHistories> GetDocumentHistory(string ID);
        //IEnumerable<TaskDocumentModel> GetTaskID(string ID);
        //IEnumerable<TaskDocumentFileModel> GetFiles(string ID);
        //IEnumerable<TaskDocumentPendingModel> GetDocument(string ID);
        //IEnumerable<StaffViewModel> GetDepartmentIDByUserID(string staffID);
        //string Create(InternalDocuments internalDocuments, IDbTransaction iDBTransaction = null);
        //bool CreateFiles(List<InternalDocumentsFiles> internalDocumentsFiles, IDbTransaction iDBTransaction = null);
        //public bool CreateBatch(List<ProcessingDepartmentJS> processingDepartments, string Id, IDbTransaction iDBTransaction = null);
        //bool CreateSignature(List<HandSignatureDocument> handSignatureDocument, IDbTransaction iDBTransaction = null);
        //bool UpdateDocument(string ID, IDbTransaction iDBTransaction = null);
        //bool payAgain(string ID, IDbTransaction iDBTransaction = null);
        //bool Submitted(string ID, IDbTransaction iDBTransaction = null);
        //bool Approval(string ID, IDbTransaction iDBTransaction = null);
        //bool Signature(string ID, IDbTransaction iDBTransaction = null);
        //bool Cancel(string ID, IDbTransaction iDBTransaction = null);
        //bool DeleteSignature(string signatureId, IDbTransaction iDBTransaction = null);
    }
    public class ArchiveService : IArchiveService
    {
        private readonly ICore2Context _iCore2Context;

        public ArchiveService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public IEnumerable<ArchivesModel> GetDocumentAdvise(string departmentID, string activeTab, DateTime? fromTime, DateTime? toTime, string searchKey, string orderBy)
        {
            return _iCore2Context.Query<ArchivesModel>("EXEC spGetDocumentAdvise @departmentID, @activeTab, @fromTime, @toTime, @searchKey, @orderBy", new { departmentID, activeTab, fromTime, toTime, searchKey, orderBy }).ToList();
        }

        public IEnumerable<DeptsModel> GetDepartmentIDByUserID(string id)
        {
            return _iCore2Context.Query<DeptsModel>("EXEC spGetDepartments @USERID", new { USERID = id }).ToList();
        }

        public IEnumerable<DepartmentModel> GetDepartment()
        {
            return _iCore2Context.Query<DepartmentModel>("SELECT * FROM Departments", new {  }).ToList();
        }

        public bool MoveDocument(string deptProcessingID, string deptID, string categoryID, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("EXEC spMoveDocument @deptProcessingID, @deptID, @categoryID", new
            {
                deptID = deptID,
                categoryID = categoryID,
                deptProcessingID = deptProcessingID,
            }, iDBTransaction);

            return execute > 0;
        }

        public bool DeleteDocument(string documentId, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE TaskDocuments SET IsDeleted = 1 WHERE ID = @documentId", new
            {
                documentId = documentId,
            }, iDBTransaction);

            return execute > 0;
        }
    }
}
