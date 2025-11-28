using AIDI.Dapper.Interfaces;
using AIDI.JS.Forms;
using AIDI.Model.Databases.FormHanddingResults;
using AIDI.Model.Databases.TaskFiles;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.FormHandlingResults
{
    public interface IFormHandlingResultsServices
    {
        IEnumerable<FormHanddingResultModel> GetByFormHanndingID(string formHanddingID);
        bool CreateBatch(List<FormHanddingResultJS> formHanddingResults, string idFormHandding, IDbTransaction iDBTransaction = null);
        bool DeleteByFormHanddingID(string formHanddingID, IDbTransaction iDBTransaction = null);
        bool CornfirmFormHanddingResult(FormHanddingConfirmJS formHanddingConfirmJS, IDbTransaction iDBTransaction = null);
    }
    public class FormHandlingResultsServices : IFormHandlingResultsServices
    {
        private readonly ICore2Context _iCore2Context;
        public FormHandlingResultsServices(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public IEnumerable<FormHanddingResultModel> GetByFormHanndingID(string formHanddingID)
        {
            return _iCore2Context.Query<FormHanddingResultModel>(
                @"select FHR.*, U.FullName, D.[Name] as DerpartmentName 
                        from FormHanddingResult FHR
                        left join Users U on U.ID = FHR.UserID
                        left join Departments D on D.ID = FHR.DerpartmentID
                        where FHR.FormHanddingID = @formHanddingID"
                , new { formHanddingID });
        }

        public bool CreateBatch(List<FormHanddingResultJS> formHanddingResults, string idFormHandding, IDbTransaction iDBTransaction = null)
        {
            if (formHanddingResults == null || !formHanddingResults.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("FormHanddingID", typeof(string));
            dt.Columns.Add("UserID", typeof(string));
            dt.Columns.Add("FormID", typeof(string));
            dt.Columns.Add("DerpartmentID", typeof(string));

            foreach (var f in formHanddingResults)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    idFormHandding,
                    f.UserID,
                    f.FormID,
                    f.DerpartmentID
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@FormHanddingResultTypes", dt.AsTableValuedParameter("dbo.FormHanddingResultType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertFormHanddingResults", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }

        public bool DeleteByFormHanddingID(string formHanddingID, IDbTransaction iDBTransaction = null)
        {
            int rowsAffected = _iCore2Context.ExecuteWithTransaction(
                               @"delete  FormHanddingResult where FormHanddingID = @formHanddingID",
                                              new { formHanddingID },
                                                             iDBTransaction
                                                                        );
            return rowsAffected > 0;
        }

        public bool CornfirmFormHanddingResult(FormHanddingConfirmJS formHanddingConfirmJS, IDbTransaction iDBTransaction = null)
        {
            int rowsAffected = _iCore2Context.ExecuteWithTransaction(
                                              @"update FormHanddingResult 
                                                    set IsResult = @IsResult,
                                                        Reason = @Reason
                                        where UserID = @UserID and FormHanddingID = @FormHanddingID",
                                           new
                                           {
                                               formHanddingConfirmJS.IsResult,
                                               formHanddingConfirmJS.Reason,
                                               formHanddingConfirmJS.UserID,
                                               formHanddingConfirmJS.FormHanddingID
                                           },
                                                                                                                                                                        iDBTransaction);
            return rowsAffected > 0;
        }
    }
}
