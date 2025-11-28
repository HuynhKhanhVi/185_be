using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Documents;
using AIDI.JS.Tasks;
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
namespace AIDI.Core.Services.DocumentService
{
    public interface IDocumentService
    {
        IEnumerable<DispatchList> GetList();
        IEnumerable<UrgencyLevelModel> GetUrgencyLevel();
        IEnumerable<HandSignatureDocument> GetListSig();
        IEnumerable<TaskDocumentPendingModel> GetListPendingDocument(string tab, string searchKey, string orderBy);
        IEnumerable<TaskDocumentPendingModel> GetInternalDocuments(string departmentID, string statusTypes, DateTime? fromTime, DateTime? toTime, string searchKey, string orderBy);
        IEnumerable<TaskDocumentPendingModel> GetDepartmentDocuments(string departmentID, string tab, string searchKey, string orderBy);
        IEnumerable<TaskDocumentPendingModel> GetDocumentDetails(string ID);
        IEnumerable<TotalDocument> GetDocumentCount();
        IEnumerable<TotalDocument> GetTotalDocumentGoandArrives(string departmentID);
        IEnumerable<TotalDocument> GetToTalTaskDocumentsInternal(string departmentID);
        IEnumerable<DocumentHistories> GetDocumentHistory(string ID);
        IEnumerable<TaskDocumentModel> GetTaskID(string ID);
        IEnumerable<TaskDocumentFileModel> GetFiles(string ID);
        IEnumerable<TaskDocumentPendingModel> GetDocument(string ID);
        IEnumerable<StaffViewModel> GetDepartmentIDByUserID(string staffID);
        string Create(InternalDocuments internalDocuments, IDbTransaction iDBTransaction = null);
        bool CreateFiles(List<InternalDocumentsFiles> internalDocumentsFiles, IDbTransaction iDBTransaction = null);
        public bool CreateBatch(List<ProcessingDepartmentJS> processingDepartments, string Id, IDbTransaction iDBTransaction = null);
        bool CreateSignature(List<HandSignatureDocument> handSignatureDocument, IDbTransaction iDBTransaction = null);
        bool UpdateDocument(string ID, IDbTransaction iDBTransaction = null);
        bool payAgain(string ID, IDbTransaction iDBTransaction = null);
        bool Submitted(string ID, IDbTransaction iDBTransaction = null);
        bool Approval(string ID, IDbTransaction iDBTransaction = null);
        bool Signature(string ID, IDbTransaction iDBTransaction = null);
        bool Cancel(string ID, IDbTransaction iDBTransaction = null);
        bool DeleteSignature(string signatureId, IDbTransaction iDBTransaction = null);
    }
    public class DocumentService : IDocumentService
    {
        private readonly ICore2Context _iCore2Context;

        public DocumentService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public IEnumerable<DispatchList> GetList()
        {
            IEnumerable<DispatchList> data = _iCore2Context.Query<DispatchList>(@"
            SELECT * FROM DispatchList");
            return data;
        }

        public IEnumerable<UrgencyLevelModel> GetUrgencyLevel()
        {
            IEnumerable<UrgencyLevelModel> data = _iCore2Context.Query<UrgencyLevelModel>(@"
            SELECT * FROM UrgencyLevel");
            return data;
        }

        public IEnumerable<HandSignatureDocument> GetListSig()
        {
            IEnumerable<HandSignatureDocument> data = _iCore2Context.Query<HandSignatureDocument>(@"
            SELECT * FROM HandSignature");
            return data;
        }

        public IEnumerable<TaskDocumentPendingModel> GetListPendingDocument(string tab, string searchKey, string orderBy)
        {
            return _iCore2Context.Query<TaskDocumentPendingModel>("EXEC spGetTaskDocumentsGetPending @tab, 5, @searchKey, @orderBy", new { tab = tab, searchKey, orderBy }).ToList();
        }

        public IEnumerable<TaskDocumentPendingModel> GetInternalDocuments(string departmentID, string statusTypes, DateTime? fromTime, DateTime? toTime, string searchKey, string orderBy)
        {
            return _iCore2Context.Query<TaskDocumentPendingModel>("EXEC spGetDocumentInternal @departmentID, @StatusTypes, @FromTime, @ToTime, @SearchKey, @OrderBy",
                new { departmentID = departmentID, statusTypes, fromTime, toTime, searchKey, orderBy }).ToList();
        }
        public IEnumerable<TaskDocumentPendingModel> GetDocumentDetails(string ID)
        {
            return _iCore2Context.Query<TaskDocumentPendingModel>("EXEC spGetDetailTaskDocuments @ID", new { ID = ID }).ToList();
        }

        public IEnumerable<TaskDocumentPendingModel> GetDocument(string ID)
        {
            return _iCore2Context.Query<TaskDocumentPendingModel>("EXEC spGetTaskDocuments @ID", new { ID = ID }).ToList();
        }
        public IEnumerable<TaskDocumentPendingModel> GetDepartmentDocuments(string departmentID, string tab, string searchKey, string orderBy)
        {
            return _iCore2Context.Query<TaskDocumentPendingModel>("EXEC spGetDepartmentDocuments @departmentID, @tab, @searchKey, @orderBy", new { departmentID = departmentID, tab = tab, searchKey, orderBy}).ToList();
        }
        public IEnumerable<StaffViewModel> GetDepartmentIDByUserID(string staffID)
        {
            return _iCore2Context.Query<StaffViewModel>("EXEC spGetDepartmentIDByUserID @staffID", new { staffID = staffID }).ToList();
        }
        public string Create(InternalDocuments internalDocuments, IDbTransaction iDBTransaction = null)
        {

            string id = internalDocuments.ID;

            int execute = _iCore2Context.ExecuteWithTransaction("" +
                "INSERT INTO InternalDocuments (ID, [fileName], documentId, documentNumber, [classification], urgencyLevel, relatedDocuments, replacedDocuments, description, status) " +
                "VALUES (@ID, @fileName, @documentId, @documentNumber, @classification, @urgencyLevel, @relatedDocuments, @replacedDocuments, @description, 1)", new
            {
                    id,
                    //departmentsID = internalDocuments.DepartmentsID,
                    fileName = internalDocuments.FileName ?? (object)DBNull.Value,
                    documentId = internalDocuments.DocumentId ?? (object)DBNull.Value,
                    documentNumber = internalDocuments.DocumentNumber ?? (object)DBNull.Value,
                    classification = internalDocuments.Classification ?? (object)DBNull.Value,
                    urgencyLevel = internalDocuments.UrgencyLevel ?? (object)DBNull.Value,
                    relatedDocuments = internalDocuments.RelatedDocuments ?? (object)DBNull.Value,
                    replacedDocuments = internalDocuments.ReplacedDocuments ?? (object)DBNull.Value,
                    description = internalDocuments.Description ?? (object)DBNull.Value


                }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool CreateFiles(List<InternalDocumentsFiles> internalDocumentsFiles, IDbTransaction iDBTransaction = null)
        {
            if (internalDocumentsFiles == null || !internalDocumentsFiles.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("InternalDocumentsID", typeof(string));
            dt.Columns.Add("File", typeof(string));
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));
            dt.Columns.Add("Size", typeof(decimal));
            dt.Columns.Add("Extension", typeof(string));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("Type", typeof(bool));
            dt.Columns.Add("TypeFile", typeof(string));
            dt.Columns.Add("CreatedBy", typeof(string));

            foreach (var file in internalDocumentsFiles)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    file.InternalDocumentsID ?? (object)DBNull.Value,
                    file.File ?? (object)DBNull.Value,
                    file.FileName ?? (object)DBNull.Value,
                    file.CreatedDate ?? DateTime.Now,
                    file.Size ?? (object)DBNull.Value,
                    file.Extension ?? (object)DBNull.Value,
                    false,
                    file.Type,
                    file.TypeFile,
                    file.CreatedBy ?? (object)DBNull.Value

                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@InternalDocumentsFiles", dt.AsTableValuedParameter("dbo.InternalDocumentsFilesType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.spInsertInternalDocumentsFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public bool CreateBatch(List<ProcessingDepartmentJS> processingDepartments, string Id, IDbTransaction iDBTransaction = null)
        {
            if (processingDepartments == null || !processingDepartments.Any())
                return false;

            // Tạo DataTable tương ứng với TaskUserType trong SQL Server
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));  
            dt.Columns.Add("InternalDocumentsID", typeof(string));
            dt.Columns.Add("departmentsID", typeof(string));
            dt.Columns.Add("classification", typeof(string));

            // Duyệt danh sách để thêm dữ liệu vào DataTable
            foreach (var model in processingDepartments)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    Id,
                    string.IsNullOrEmpty(model.Classification) ? (object)DBNull.Value : model.Classification,
                    string.IsNullOrEmpty(model.DepartmentID) ? (object)DBNull.Value : model.DepartmentID
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@ProcessingDepartment", dt.AsTableValuedParameter("dbo.ProcessingDepartmentType"));

            try
            {
                int rowsAffected = _iCore2Context.ExecuteWithTransaction(
                    "spInsertProcessingDepartment", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Batch insert ERROR: " + ex.Message);
                throw;
            }
        }

        public bool CreateSignature(List<HandSignatureDocument> handSignatureDocuments, IDbTransaction iDBTransaction = null)
        {

           if (handSignatureDocuments == null || !handSignatureDocuments.Any())
                return false;
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("SfaffID", typeof(string));
            dt.Columns.Add("SignatureFile", typeof(string));
            dt.Columns.Add("SignatureFileName", typeof(string));
            dt.Columns.Add("Extension", typeof(string));
            dt.Columns.Add("Size", typeof(long));
            foreach (var signature in handSignatureDocuments)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    signature.SfaffID ?? (object)DBNull.Value,
                    signature.SignatureFile ?? (object)DBNull.Value,
                    signature.SignatureFileName ?? (object)DBNull.Value,
                    signature.Extension ?? (object)DBNull.Value,
                    signature.Size
                );
            }
            var parameters = new DynamicParameters();
            parameters.Add("@HandSignatureDocument", dt.AsTableValuedParameter("dbo.HandSignatureDocumentType"));
            try
           {
                int rowsAffected = _iCore2Context.ExecuteWithTransaction("spInsertHandSignatureDocument", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Batch insert ERROR: " + ex.Message);
                throw;
            }
        }

        public bool UpdateDocument(string ID, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE TaskDocuments SET [Status] = @Status WHERE ID = @ID", new
            {
                Status = (int)TaskDocumentConstants.Statuses.Signed,
                ID = ID
            }, iDBTransaction);

            return execute > 0;
        }

        public bool payAgain(string ID, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE TaskDocuments SET [Status] = @Status WHERE ID = @ID", new
            {
                Status = (int)TaskDocumentConstants.Statuses.Draft,
                ID = ID
            }, iDBTransaction);

            return execute > 0;
        }

        public IEnumerable<TotalDocument> GetDocumentCount()
        {
            return _iCore2Context.Query<TotalDocument>("EXEC spGetToTalTaskDocuments", new { }).ToList();
        }

        public IEnumerable<TotalDocument> GetTotalDocumentGoandArrives(string departmentID)
        {
            return _iCore2Context.Query<TotalDocument>("EXEC spGetToTalTaskDocumentsGoAndArrives @departmentID", new { departmentID }).ToList();
        }
        public IEnumerable<TotalDocument> GetToTalTaskDocumentsInternal(string departmentID)
        {
            return _iCore2Context.Query<TotalDocument>("EXEC spGetToTalTaskDocumentsInternal @departmentID", new { departmentID }).ToList();
        }

        public IEnumerable<DocumentHistories> GetDocumentHistory(string ID)
        {
            IEnumerable<DocumentHistories> data = _iCore2Context.Query<DocumentHistories>(@"
            SELECT * FROM DocumentHistories WHERE TaskDocumentID = @ID ORDER BY CreateDate DESC", new
            {
              ID = ID
            });
            return data;
        }

        public IEnumerable<TaskDocumentModel> GetTaskID(string ID)
        {
            IEnumerable<TaskDocumentModel> data = _iCore2Context.Query<TaskDocumentModel>(@"
            SELECT * FROM TaskDocuments WHERE ID = @ID", new
            {
                ID = ID
            });
            return data;
        }

        public IEnumerable<TaskDocumentFileModel> GetFiles(string ID)
        {
            IEnumerable<TaskDocumentFileModel> data = _iCore2Context.Query<TaskDocumentFileModel>(@"
            select * from TaskDocuments TD
                left join TaskDocumentFiles TF on TF.TaskDocumentID = TD.ID
                where TD.ID = @ID", new
            {
                ID = ID
            });
            return data;
        }

        public bool Submitted(string ID, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE TaskDocuments SET [Status] = @Status WHERE ID = @ID", new
            {
                Status = (int)TaskDocumentConstants.Statuses.Submitted,
                ID = ID
            }, iDBTransaction);

            return execute > 0;
        }
        public bool Approval(string ID, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE TaskDocuments SET [Status] = @Status WHERE ID = @ID", new
            {
                Status = (int)TaskDocumentConstants.Statuses.Approved,
                ID = ID
            }, iDBTransaction);

            return execute > 0;
        }
        public bool Signature(string ID, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE TaskDocuments SET [Status] = @Status, IsNeedSign = 1 WHERE ID = @ID", new
            {
                Status = (int)TaskDocumentConstants.Statuses.AwaitingSign,
                ID = ID
            }, iDBTransaction);

            return execute > 0;
        }
        public bool Cancel(string ID, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE TaskDocuments SET [Status] = @Status WHERE ID = @ID", new
            {
                Status = (int)TaskDocumentConstants.Statuses.Cancelled,
                ID = ID
            }, iDBTransaction);

            return execute > 0;
        }

        public bool DeleteSignature(string ID, IDbTransaction iDBTransaction = null)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("DELETE FROM HandSignature WHERE SfaffID = @SfaffID", new
            {
                SfaffID = ID
            }, iDBTransaction);

            return execute > 0;
        }
    }
}

