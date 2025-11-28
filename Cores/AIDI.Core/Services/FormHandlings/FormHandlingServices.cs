using AIDI.Dapper.Interfaces;
using AIDI.JS.Forms;
using AIDI.Model.Databases.FormHandlings;
using AIDI.Model.Databases.Forms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.FormHandlings
{
    public interface IFormHandlingServices
    {
        IEnumerable<FormHandlingModel> GetList(GetListFormHanddingJS getListFormHanddingJS);
        IEnumerable<CountFormHanddingJS> GetCountFormHandding(string UserID);
        FormHandlingModel GetDetail(string ID);
        string Create(CreateFormHanddingJS createFormHanddingJS, IDbTransaction iDBTransaction = null);
        IEnumerable<FormModel> GetListDropdown(string UserID);
        bool UpdateStatus(string formHanddingID, int status, IDbTransaction iDBTransaction = null);
    }
    public class FormHandlingServices : IFormHandlingServices
    {
        private readonly ICore2Context _iCore2Context;
        public FormHandlingServices(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public IEnumerable<FormHandlingModel> GetList(GetListFormHanddingJS getListFormHanddingJS)
        {
            return _iCore2Context.Query<FormHandlingModel>(@"
                    exec SP_GetListFormHandding 
                        @Page,
	                    @PageSize,
	                    @Type,
	                    @Status,
	                    @OrderBy,
	                    @UserID,
	                    @Search
                        ", new
            {
                getListFormHanddingJS.Page,
                getListFormHanddingJS.PageSize,
                getListFormHanddingJS.Type,
                getListFormHanddingJS.Status,
                getListFormHanddingJS.OrderBy,
                getListFormHanddingJS.UserID,
                getListFormHanddingJS.Search
            });
        }

        public IEnumerable<CountFormHanddingJS> GetCountFormHandding(string UserID)
        {
            return _iCore2Context.Query<CountFormHanddingJS>(@"
                    exec SP_GetCountStatusFormHandding
                        @UserID
                        ", new
            {
                UserID
            });
        }

        public FormHandlingModel GetDetail(string ID)
        {
            return _iCore2Context.Query<FormHandlingModel>(@"
                    select FH.*, F.[Name] as FormName, F.code, F.Type as formType, U.FullName, dbo.fn_GetTopRoleNameByUserID(U.ID) as RoleName, SF.[File] as Avatar
                    from FormHandling FH
                        left join Form F on F.ID = FH.FormID
                        left join Users U on FH.CreatedBy = U.ID
	                    left join Staffs S on U.ID = S.UserID
	                    left join StaffFiles SF on SF.StaffID = S.ID and isnull(SF.IsDeleted, 0) = 0 and SF.TypeFile = 0
                        where FH.ID = @ID
                        ",
                        new { ID }).FirstOrDefault();
        }

        public string Create(CreateFormHanddingJS createFormHanddingJS, IDbTransaction iDBTransaction = null)
        {
            string ID = Guid.NewGuid().ToString();

            bool excute = _iCore2Context.ExecuteWithTransaction(
                    @" 
                        insert into FormHandling(ID, FormID, DepartmentID, UserID, CreatedBy, [Status], Form)
                        values (@ID, @FormID, @DepartmentID, @UserID, @CreatedBy, @Status, @Form)
                    "
                , new
                {
                    ID,
                    FormID = createFormHanddingJS.FormID,
                    DepartmentID = createFormHanddingJS.DepartmentID,
                    UserID = createFormHanddingJS.UserID,
                    CreatedBy = createFormHanddingJS.CreatedBy,
                    Status = createFormHanddingJS.Status,
                    Form = createFormHanddingJS.Form
                }, iDBTransaction) > 0;

            return excute ? ID : "";
        }

        public IEnumerable<FormModel> GetListDropdown(string UserID) 
        {
            return _iCore2Context.Query<FormModel>(
                @"exec SP_GetListTemplatesDropDown @UserID
    ", new { UserID });
        }

        public bool UpdateStatus(string formHanddingID, int status, IDbTransaction iDBTransaction = null) {
            return _iCore2Context.ExecuteWithTransaction(@"update FormHandling set Status = @status where ID = @formHanddingID", new {formHanddingID, status}, iDBTransaction) > 0;
        }
    }
}
