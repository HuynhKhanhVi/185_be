using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.JS.Forms;
using AIDI.JS.Tasks;
using AIDI.Model.Databases.FormUsers;
using AIDI.Model.Databases.TaskFiles;
using Dapper;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.FormUsers
{
    public interface IFormUserServices
    {
        bool CreateBatch(List<CreateFormUserJS> formUsers, string idForm, IDbTransaction iDBTransaction = null, string taskResultID = null);
        IEnumerable<FormUserModel> GetDetailByFormID(string formID);
    }
    public class FormUserServices: IFormUserServices
    {
        private readonly ICore2Context _iCore2Context;
        public FormUserServices(ICore2Context iCore2Context) 
        {
            _iCore2Context = iCore2Context;
        }

        public IEnumerable<FormUserModel> GetDetailByFormID(string formID) 
        {
            return _iCore2Context.Query<FormUserModel>(
                                              @"select FU.* from FormUser FU where FU.FormID = @formID",
                                                                               new { formID });
        }

        public bool CreateBatch(List<CreateFormUserJS> formUsers, string idForm, IDbTransaction iDBTransaction = null, string taskResultID = null)
        {
            if (formUsers == null || !formUsers.Any())
                return false;

            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("FormID", typeof(string));
            dt.Columns.Add("UserID", typeof(string));
            dt.Columns.Add("DepartmentID", typeof(string));

            foreach (var form in formUsers)
            {
                dt.Rows.Add(
                    Guid.NewGuid().ToString(),
                    idForm ?? (object)DBNull.Value,
                    form.UserID ?? (object)DBNull.Value,
                    form.DepartmentID ?? (object)DBNull.Value
                );
            }

            var parameters = new DynamicParameters();
            parameters.Add("@FormUser", dt.AsTableValuedParameter("dbo.FormUserType"));

            int rowsAffected = _iCore2Context.ExecuteWithTransaction("dbo.SP_InsertFormUser", parameters, iDBTransaction, commandType: CommandType.StoredProcedure);
            return rowsAffected > 0;
        }
    }
}
