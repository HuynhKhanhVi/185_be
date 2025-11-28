using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Documents;
using AIDI.JS.Tasks;
using AIDI.Model.Databases.TaskDocuments;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.TaskDocuments
{
    public interface ITaskDocumentService
    {
        IEnumerable<TaskDocumentModel> GetList(string taskID, bool isTaskWork = false);
        TaskDocumentModel GetDetail(string id, string taskID, bool isTaskWork = false, string userID = null);
        string Create(CreateTaskDocumentJS taskDocumentModel, IDbTransaction iDBTransaction = null);
        IEnumerable<TaskDocumentModel> GetTaskDocument(string ID);
        bool UpdateStatus(string id, int status, IDbTransaction iDBTransaction = null);
        bool Confirm(ConfirmTaskDocumentJS confirmTaskDocumentJS, IDbTransaction iDBTransaction = null);
        bool AwaitSign(string id, IDbTransaction iDBTransaction = null);
        public bool CreateBatch(List<ProcessingDepartmentJS> processingDepartments, string Id, IDbTransaction iDBTransaction = null);
        TaskDocumentModel Get(string id);
        public bool Update(UpdateTaskDocumentJS taskDocumentModel, IDbTransaction iDBTransaction = null);
        bool DeleteBatch(List<string> documentFileIds, IDbTransaction iDBTransaction = null);
        List<TaskDocumentModel> GetDropDown();
    }
    public class TaskDocumentService : ITaskDocumentService
    {
        private readonly ICore2Context _iCore2Context;

        public TaskDocumentService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public IEnumerable<TaskDocumentModel> GetList(string TaskID, bool isTaskWork = false)
        {
            IEnumerable<TaskDocumentModel> data = _iCore2Context.Query<TaskDocumentModel>(@"
            SELECT TD.*, SF.[File] as Avatar, U.FullName as CreatedName FROM TaskDocuments TD
            LEFT JOIN Users U on U.ID = TD.CreatedBy
            LEFT JOIN Staffs S on S.UserID = TD.CreatedBy
            LEFT JOIN StaffFiles SF on S.ID = SF.StaffID and ISNULL(SF.IsDeleted,0) = 0 and SF.TypeFile = 0
            WHERE " + (isTaskWork ? @" TD.TaskWorkID " : @" TD.TaskID ") + @" = @TaskID and ISNULL(TD.IsDeleted, 0) = 0", new { TaskID });
            return data;
        }

        public IEnumerable<TaskDocumentModel> GetTaskDocument(string ID)
        {
            IEnumerable<TaskDocumentModel> data = _iCore2Context.Query<TaskDocumentModel>(@"
                SELECT * FROM TaskDocuments WHERE ID = @ID", new { ID });
            return data;
        }

        public TaskDocumentModel GetDetail(string id, string taskID, bool isTaskWork = false, string userID = null)
        {
            return _iCore2Context.Query<TaskDocumentModel>(@"
                SELECT TD.*, SF.[File] as Avatar, U.FullName as CreatedName, TDC.[Status] as TaskDocumentConfirmStatus FROM TaskDocuments TD
                LEFT JOIN Users U on U.ID = TD.CreatedBy
                LEFT JOIN Staffs S on S.UserID = TD.CreatedBy
                LEFT JOIN StaffFiles SF on S.ID = SF.StaffID and ISNULL(SF.IsDeleted,0) = 0 and SF.TypeFile = 0
                LEFT JOIN TaskDocumentConfirm TDC ON TDC.TaskDocumentID = TD.ID AND TDC.ConfirmBy = @UserID
                WHERE " + (isTaskWork ? @" TD.TaskWorkID " : @" TD.TaskID ") + @" = @TaskID
                and ISNULL(TD.IsDeleted, 0) = 0 and TD.ID = @ID
                ", new { ID = id, TaskID = taskID, UserID = userID }).FirstOrDefault();
        }

        public string Create(CreateTaskDocumentJS taskDocumentModel, IDbTransaction iDBTransaction = null)
        {
            string id = string.IsNullOrEmpty(taskDocumentModel.ID) ? Guid.NewGuid().ToString() : taskDocumentModel.ID;

            int execute = _iCore2Context.ExecuteWithTransaction(@"
                                INSERT INTO TaskDocuments (
                                    ID,
                                    Name,
                                    Content,
                                    CreatedBy,
                                    TaskID,
                                    TaskWorkID,
                                    Status,
                                    DocumentID,
                                    DocumentNumber,
                                    DocumentTypeID,
                                    FromTime,
                                    ToTime,
                                    Pin,
                                    [Classification],
                                    UrgencyLevel,
                                    IsTimeLimit,
                                    IsInternal,
                                    IsDepartmentGo,
                                    IsDepartmentArrives,
                                    IsAllDepartments ,
                                    OrganizationName,
                                    OrganizationAddress,
                                    RelatedID,
                                    SupersededID
                                )
                                VALUES (
                                    @ID,
                                    @Name,
                                    @Content,
                                    @CreatedBy,
                                    @TaskID,
                                    @TaskWorkID,
                                    @Status,
                                    @DocumentID,
                                    @DocumentNumber,
                                    @DocumentTypeID,
                                    @FromTime,
                                    @ToTime,
                                    @Pin,
                                    @Classification,
                                    @UrgencyLevel,
                                    @IsTimeLimit,
                                    @IsInternal,
                                    @IsDepartmentGo,
                                    @IsDepartmentArrives,
                                    @IsAllDepartments,
                                    @OrganizationName,
                                    @OrganizationAddress,
                                    @RelatedID,
                                    @SupersededID
                                );

                            ",
            new
            {
                ID = id,
                Name = taskDocumentModel.Name,
                Content = taskDocumentModel.Content,
                CreatedBy = taskDocumentModel.CreatedBy,
                TaskID = taskDocumentModel.TaskID,
                TaskWorkID = taskDocumentModel.TaskWorkID,
                Status = (int)TaskDocumentConstants.Statuses.Draft,
                DocumentID = taskDocumentModel.DocumentID,
                DocumentNumber = taskDocumentModel.DocumentNumber,
                DocumentTypeID = taskDocumentModel.DocumentTypeID,
                //DocumentAssociated = taskDocumentModel.DocumentAssociated,
                //DocumentSuperseded = taskDocumentModel.DocumentSuperseded,
                Fromtime = taskDocumentModel.FromTime,
                Totime = taskDocumentModel.ToTime,
                Pin = taskDocumentModel.Pin,
                Classification = taskDocumentModel.Classification,
                UrgencyLevel = taskDocumentModel.UrgencyLevel,
                IsTimeLimit = taskDocumentModel.IsTimeLimit ? 1 : 0,
                IsInternal = taskDocumentModel.IsInternal ? 1 : 0,
                IsDepartmentGo = taskDocumentModel.IsDepartmentGo ? 1 : 0,
                IsDepartmentArrives = taskDocumentModel.IsDepartmentArrives ? 1 : 0,
                IsAllDepartments = taskDocumentModel.IsAllDepartments ? 1 : 0,
                OrganizationName = taskDocumentModel.OrganizationName,
                OrganizationAddress = taskDocumentModel.OrganizationAddress,
                RelatedID = taskDocumentModel.RelatedID,
                SupersededID = taskDocumentModel.SupersededID
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public bool Update(UpdateTaskDocumentJS taskDocumentModel, IDbTransaction iDBTransaction = null)
        {
            if (string.IsNullOrEmpty(taskDocumentModel.ID))
                return false;

            var sql = @"
                    UPDATE TaskDocuments
                    SET
                        Name                 = @Name,
                        Content              = @Content,
                        TaskID               = @TaskID,
                        TaskWorkID           = @TaskWorkID,
                        Status               = @Status,
                        DocumentID           = @DocumentID,
                        DocumentNumber       = @DocumentNumber,
                        DocumentTypeID       = @DocumentTypeID,
                        FromTime             = @FromTime,
                        ToTime               = @ToTime,
                        Pin                  = @Pin,
                        [Classification]     = @Classification,
                        UrgencyLevel         = @UrgencyLevel,
                        IsTimeLimit          = @IsTimeLimit,
                        IsInternal           = @IsInternal,
                        IsDepartmentGo       = @IsDepartmentGo,
                        IsDepartmentArrives  = @IsDepartmentArrives,
                        IsAllDepartments     = @IsAllDepartments,
                        OrganizationName     = @OrganizationName,
                        OrganizationAddress  = @OrganizationAddress,
                        ModifiedDate         = GETDATE(),
                        CreatedBy           = @ModifiedBy,
                        RelatedID           = @RelatedID,
                        SupersededID        = @SupersededID
                    WHERE ID = @ID;
                ";

            var affected = _iCore2Context.ExecuteWithTransaction(sql, new
            {
                ID = taskDocumentModel.ID,
                Name = taskDocumentModel.Name,
                Content = taskDocumentModel.Content,
                TaskID = taskDocumentModel.TaskID,
                TaskWorkID = taskDocumentModel.TaskWorkID,
                Status = taskDocumentModel.Status, // hoặc giữ nguyên nếu bạn không cho đổi
                DocumentID = taskDocumentModel.DocumentID,
                DocumentNumber = taskDocumentModel.DocumentNumber,
                DocumentTypeID = taskDocumentModel.DocumentTypeID,
                //DocumentAssociated = taskDocumentModel.DocumentAssociated,
                //DocumentSuperseded = taskDocumentModel.DocumentSuperseded,
                FromTime = taskDocumentModel.FromTime,
                ToTime = taskDocumentModel.ToTime,
                Pin = taskDocumentModel.Pin,
                Classification = taskDocumentModel.Classification,
                UrgencyLevel = taskDocumentModel.UrgencyLevel,
                IsTimeLimit = taskDocumentModel.IsTimeLimit ? 1 : 0,
                IsInternal = taskDocumentModel.IsInternal ? 1 : 0,
                IsDepartmentGo = taskDocumentModel.IsDepartmentGo ? 1 : 0,
                IsDepartmentArrives = taskDocumentModel.IsDepartmentArrives ? 1 : 0,
                IsAllDepartments = taskDocumentModel.IsAllDepartments ? 1 : 0,
                OrganizationName = taskDocumentModel.OrganizationName,
                OrganizationAddress = taskDocumentModel.OrganizationAddress,
                ModifiedBy = taskDocumentModel.CreatedBy,
                RelatedID = taskDocumentModel.RelatedID,
                SupersededID = taskDocumentModel.SupersededID
            }, iDBTransaction);

            return affected > 0;
        }

        public bool UpdateStatus(string id, int status, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"
                            UPDATE TaskDocuments
                            SET [Status] = @Status
                            WHERE ID = @ID", new
            {
                ID = id,
                Status = status,
            }, iDBTransaction) > 0;
        }

        public bool Confirm(ConfirmTaskDocumentJS confirmTaskDocumentJS, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"
                            UPDATE TaskDocuments
                            SET [Status] = @Status,
                            Reason = @Reason
                            WHERE ID = @ID", new
            {
                ID = confirmTaskDocumentJS.ID,
                Status = (int)TaskDocumentConstants.Statuses.Approved,
                Reason = confirmTaskDocumentJS.Reason
            }, iDBTransaction) > 0;
        }

        public bool AwaitSign(string id, IDbTransaction iDBTransaction = null)
        {
            return _iCore2Context.ExecuteWithTransaction(@"
                    update TaskDocuments set IsNeedSign = 1 where ID = @ID", new
            {
                ID = id
            }, iDBTransaction) > 0;
        }

        public bool CreateBatch(List<ProcessingDepartmentJS> processingDepartments, string Id, IDbTransaction iDBTransaction = null)
        {
            if (processingDepartments == null || !processingDepartments.Any() || processingDepartments.Count == 0)
                return false;

            // Tạo DataTable tương ứng với TaskUserType trong SQL Server
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("TaskDocumentID", typeof(string));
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

        public TaskDocumentModel Get(string id)
        {
            return _iCore2Context.Query<TaskDocumentModel>(@"
                SELECT * FROM TaskDocuments WHERE ID = @ID", new { ID = id }).FirstOrDefault();
        }

        public bool DeleteBatch(List<string> documentFileIds, IDbTransaction iDBTransaction = null)
        {
            if (documentFileIds == null || !documentFileIds.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));

            foreach (var id in documentFileIds)
            {
                dt.Rows.Add(id);
            }

            var parameters = new DynamicParameters();
            parameters.Add("@DocumentFileIDs", dt.AsTableValuedParameter("dbo.DocumentFileIDType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_DeleteDocumentFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public List<TaskDocumentModel> GetDropDown()
        {
            List<TaskDocumentModel> tasks = _iCore2Context.Query<TaskDocumentModel>($@"select * from TaskDocuments where isnull(IsDeleted, 0) = 0").ToList();
            return tasks;
        } 
    }
}
