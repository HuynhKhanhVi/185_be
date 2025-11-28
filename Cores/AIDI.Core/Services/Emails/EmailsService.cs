using AIDI.Core.Caches;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.EmailFiles;
using AIDI.Model.Databases.Emails;
using AIDI.Model.Databases.EmailSignatures;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using static AIDI.Define.PathConstant;


namespace AIDI.Core.Services.Emails
{
    public interface IEmailsService : IEntityService<EmailFilesModel>
    {
        string SendMail(Email email, IDbTransaction iDBTransaction = null, string ID = null);
        bool AttachmentsMail(List<EmailFilesModel> emailsFileModel, IDbTransaction iDBTransaction = null);
        bool AddEmailSignatures(EmailSignaturesModel emailsig, IDbTransaction iDBTransaction = null);
        bool Delete(string signatureId);
        bool Updates([FromForm] EmailSignaturesModel emailsig);
        bool SetDefaultSignal(string signatureId);
        bool SetSignalReplyAndForWard(string signatureId);
    }

    public class EmailsService : EntityService<EmailFilesModel>, IEmailsService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;
        public EmailsService() { }

        public EmailsService(IDbConnection db) : base(db) { }

        public EmailsService(ICacheService iCacheService, ICore2Context iCore2Context, string ID = null)
        {

            _iCacheService = iCacheService;
            _iCore2Context = iCore2Context;
        }

        public string SendMail(Email email, IDbTransaction iDBTransaction = null, string ID = null)
        {
            if (email == null) return null;

            DataTable dt = new DataTable();
            dt.Columns.Add("Id", typeof(string));
            dt.Columns.Add("Header", typeof(string));
            dt.Columns.Add("From", typeof(string));
            dt.Columns.Add("Body", typeof(string));
            dt.Columns.Add("To", typeof(string));
            dt.Columns.Add("Date", typeof(DateTime));
            dt.Columns.Add("CreatedBy", typeof(string));
            dt.Columns.Add("isStatus", typeof(bool));
            var emailId = Guid.NewGuid().ToString();

            // Không cần foreach nữa
            var row = dt.NewRow();
            row["Id"] = emailId;
            row["Header"] = email.Header ?? (object)DBNull.Value;
            row["From"] = email.From ?? (object)DBNull.Value;
            row["Body"] = email.Body ?? (object)DBNull.Value;
            row["To"] = email.To ?? (object)DBNull.Value;
            row["CreatedBy"] = email.CreatedBy ?? ID ?? (object)DBNull.Value;
            row["isStatus"] = true;
            dt.Rows.Add(row);

            var parameters = new DynamicParameters();
            parameters.Add("@Emails", dt.AsTableValuedParameter("dbo.EmailsType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction(
                "dbo.spInsertEmails", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            if (rowsAffected > 0)
                return emailId;
            return null;
        }

        public bool AttachmentsMail(List<EmailFilesModel> emailsFileModel, IDbTransaction iDBTransaction = null)
        {
            if (emailsFileModel == null || !emailsFileModel.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("EmailID", typeof(string));
            dt.Columns.Add("FilePath", typeof(string));
            dt.Columns.Add("FileName", typeof(string));
            dt.Columns.Add("fileSize", typeof(decimal));
            dt.Columns.Add("Extension", typeof(string));
            dt.Columns.Add("CreatedDate", typeof(DateTime));

            foreach (var file in emailsFileModel)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    file.EmailId ?? (object)DBNull.Value,
                    file.FilePath ?? (object)DBNull.Value,
                    file.FileName ?? (object)DBNull.Value,
                    file.fileSize ?? (object)DBNull.Value,
                    file.Extension ?? (object)DBNull.Value,
                    file.CreatedDate == default ? DateTime.Now : file.CreatedDate
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@EmailFiles", dt.AsTableValuedParameter("dbo.EmailFilesType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.spInsertEmailFiles", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public bool AddEmailSignatures([FromForm] EmailSignaturesModel emailsig, IDbTransaction iDBTransaction = null)
        {
            if (emailsig == null) return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("UserEmail", typeof(string));
            dt.Columns.Add("SignatureName", typeof(string));
            dt.Columns.Add("SignatureContent", typeof(string));
            dt.Columns.Add("IsDefault", typeof(bool));
            dt.Columns.Add("CreatedAt", typeof(DateTime));
            dt.Columns.Add("UpdatedAt", typeof(DateTime));
            dt.Columns.Add("IsDeleted", typeof(bool));
            dt.Columns.Add("IsReplyAndForward", typeof(bool));
            var row = dt.NewRow();
            row["ID"] = Guid.NewGuid().ToString();
            row["UserEmail"] = emailsig.UserEmail ?? (object)DBNull.Value;
            row["SignatureName"] = emailsig.SignatureName ?? (object)DBNull.Value;
            row["SignatureContent"] = emailsig.SignatureContent ?? (object)DBNull.Value;
            row["IsDefault"] = emailsig.IsDefault;
            row["CreatedAt"] = emailsig.CreatedAt;
            row["UpdatedAt"] = emailsig.UpdatedAt;
            row["IsDeleted"] = emailsig.IsDeleted;
            row["IsReplyAndForward"] = emailsig.IsReplyAndForward;

            dt.Rows.Add(row);

            var parameters = new DynamicParameters();
            parameters.Add("@EmailsSig", dt.AsTableValuedParameter("dbo.EmailSignaturesType"));

            try
            {
                int rowsAffected = _iCore2Context.ExecuteWithTransaction(
                    "dbo.spInsertEmailSignatures", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inserting email signature: " + ex.Message);
                return false;
            }
        }

        public bool Delete(string signatureId)
        {
            int execute = _connection.Execute("UPDATE EmailSignatures SET IsDeleted = 1 WHERE ID = @ID", new
            {
                ID = signatureId,
            });

            return execute > 0 ? true : false;
        }

        public bool Updates([FromForm] EmailSignaturesModel emailsig)
        {
            if (emailsig == null) return false;
            var parameters = new DynamicParameters();
            parameters.Add("@ID", emailsig.ID);
            parameters.Add("@UserEmail", emailsig.UserEmail ?? (object)DBNull.Value);
            parameters.Add("@SignatureName", emailsig.SignatureName ?? (object)DBNull.Value);
            parameters.Add("@SignatureContent", emailsig.SignatureContent ?? (object)DBNull.Value);
            parameters.Add("@IsDefault", emailsig.IsDefault);
            parameters.Add("@CreatedAt", emailsig.CreatedAt);
            parameters.Add("@UpdatedAt", DateTime.Now);
            parameters.Add("@IsDeleted", emailsig.IsDeleted);
            parameters.Add("@IsReplyAndForward", emailsig.IsReplyAndForward);    
            int rowsAffected = _connection.Execute("UPDATE EmailSignatures SET UserEmail = @UserEmail, SignatureName = @SignatureName, SignatureContent = @SignatureContent, IsDefault = @IsDefault, CreatedAt = @CreatedAt, UpdatedAt = @UpdatedAt, IsDeleted = @IsDeleted, IsReplyAndForward = @IsReplyAndForward WHERE ID = @ID", parameters);
            return rowsAffected > 0;
        }

        public bool SetDefaultSignal(string signatureId)
        {
            if (string.IsNullOrEmpty(signatureId)) return false;
            int rowsAffected = _connection.Execute("UPDATE EmailSignatures SET IsDefault = 1 WHERE ID = @ID", new
            {
                ID = signatureId
            });
            return rowsAffected > 0;
        }

        public bool SetSignalReplyAndForWard(string signatureId)
        {
            if (string.IsNullOrEmpty(signatureId)) return false;
            int rowsAffected = _connection.Execute("UPDATE EmailSignatures SET IsReplyAndForward = 1 WHERE ID = @ID", new
            {
                ID = signatureId
            });
            return rowsAffected > 0;
        }
    }
}
