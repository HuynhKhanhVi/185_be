using AIDI.Core.Caches;
using AIDI.Core.SendEmails;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.SendEmails;
using AIDI.Model.Databases.LogSendEmails;
using AIDI.Model.Databases.Templates;
using AIDI.Model.Databases.TemplateSendEmails;
using AIDI.Model.Systems.SendEmails;
using AIDI.Model.Systems.TemplateSendEmails;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.LogSendEmails
{
    public interface ILogSendEmailService : IEntityService<LogSendEmailModel>
    {
        string Create(string subject, string content, LogSendEmailConstants.Statuses status, string from, string tos, string metaData, string templateSendEmailID, string userId);

        bool UpdateSuccess(string id, string userId);

        bool UpdateFailure(string id, string userId);
    }

    public class LogSendEmailService : EntityService<LogSendEmailModel>, ILogSendEmailService
    {
        private readonly ICore2Context _iCore2Context;  

        public LogSendEmailService() { }

        public LogSendEmailService(IDbConnection db) : base(db) { }

        public LogSendEmailService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public string Create(string subject, string content, LogSendEmailConstants.Statuses status, string from, string tos, string metaData, string templateSendEmailID, string userId)
        {
            string id = Guid.NewGuid().ToString();

            int execute = _iCore2Context.Execute("INSERT INTO LogSendEmails (ID, Subject, [Content], [Status], [From], Tos, MetaData, TemplateSendEmailID, CreatedDate, CreatedBy) VALUES (@ID, @Subject, @Content, @Status, @From, @Tos, @MetaData, @TemplateSendEmailID, @CreatedDate, @CreatedBy)", new
            {
                ID = id,
                Subject = subject,
                Content = content,
                Status = (int)status,
                From = from,
                Tos = tos,
                MetaData = metaData,
                TemplateSendEmailID = templateSendEmailID,
                CreatedDate = DateTime.Now,
                CreatedBy = userId
            });

            if (execute == 1)
            {
                return id;
            }

            return null;
        }

        public bool UpdateFailure(string id, string userId)
        {
            int execute = _iCore2Context.Execute("UPDATE LogSendEmails SET Status = @Status, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID", new
            {
                ID = id,
                Status = (int)LogSendEmailConstants.Statuses.Failure,
                ModifiedDate = DateTime.Now,
                ModifiedBy = userId
            });

            if (execute == 1)
            {
                return true;
            }

            return false;
        }

        public bool UpdateSuccess(string id, string userId)
        {
            int execute = _iCore2Context.Execute("UPDATE LogSendEmails SET Status = @Status, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE ID = @ID", new
            {
                ID = id,
                Status = (int)LogSendEmailConstants.Statuses.Success,
                ModifiedDate = DateTime.Now,
                ModifiedBy = userId
            });

            if (execute == 1)
            {
                return true;
            }

            return false;
        }
    }
}
