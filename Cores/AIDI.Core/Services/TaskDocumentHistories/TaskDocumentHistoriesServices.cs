using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Tasks;
using AIDI.Model.Databases.Documents;
using AIDI.Model.Databases.TaskDocumentHistories;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.TaskDocumentHistories
{
    public interface ITaskDocumentHistoriesServices
    {
        string CreateDocumentHistories(DocumentHistories documentHistories, string taskDocumentID ,IDbTransaction iDBTransaction = null);
    }
    public class TaskDocumentHistoriesServices : ITaskDocumentHistoriesServices
    {
        private readonly ICore2Context _iCore2Context;
        public TaskDocumentHistoriesServices(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public string CreateDocumentHistories(DocumentHistories documentHistories, string taskDocumentID, IDbTransaction iDBTransaction = null)
        {
            string id = Guid.NewGuid().ToString();

            int execute = _iCore2Context.ExecuteWithTransaction(
                @"INSERT INTO DocumentHistories (ID, TaskID, TaskDocumentID, TaskName, DocumentStatus, UserID, FullName, RoleID, RoleName, IsDelete, CreateDate, [Type], Reason) " +
                  "VALUES (@ID, @TaskID, @TaskDocumentID, @TaskName, @DocumentStatus, @UserID, @FullName, @RoleID, @RoleName, @IsDelete, GETDATE(), 1, @Reason)", new
                  {

                      ID = id,
                      TaskID = documentHistories.TaskID,
                      TaskDocumentID = taskDocumentID,
                      TaskName = documentHistories.TaskName,
                      DocumentStatus = documentHistories.DocumentStatus,
                      UserID = documentHistories.UserID,
                      FullName = documentHistories.FullName,
                      RoleID = documentHistories.RoleID ,
                      RoleName = documentHistories.RoleName,
                      IsDelete = false,
                      Reason = documentHistories.Reason
                  }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }
    }
}
