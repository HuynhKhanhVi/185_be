using AIDI.Dapper.Interfaces;
using AIDI.JS.Forms;
using AIDI.Model.Databases.Forms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace AIDI.Core.Services.Forms
{
    public interface IFormServices
    {
        IEnumerable<FormModel> GetList(GetListFormsJS getListFormsJS);
        FormModel GetDetail(string ID);
        FormModel GetDetailByFormHanddingID(string formHanddingID);
        string Create(CreateFormJS createFormJS, IDbTransaction iDBTransaction);
        bool Update(CreateFormJS createFormJS, IDbTransaction iDBTransaction);
        bool DeleteUser(string ID, IDbTransaction iDBTransaction);
        bool Delete(string ID, IDbTransaction iDBTransaction);
        bool PinOrUnpin(string formID, bool isPin, IDbTransaction iDBTransaction);
        bool CheckIsUsed(string formID);
        bool UpdateStatus(string formID, int status, IDbTransaction iDBTransaction);
        bool UpdateStatusMulti(List<string> formIDs, int status, IDbTransaction iDBTransaction);
        bool DeleteMulti(List<string> IDs, IDbTransaction iDBTransaction);
    }
    public class FormServices : IFormServices
    {
        private readonly ICore2Context _iCore2Context;
        public FormServices(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public IEnumerable<FormModel> GetList(GetListFormsJS getListFormsJS)
        {
            return _iCore2Context.Query<FormModel>(
                @"EXEC SP_GetListForms 
                    @Page,
	                @PageSize,
	                @Type,
	                @Search,
	                @OrderBy,
                    @Status
",
                new { getListFormsJS.Page, getListFormsJS.PageSize, getListFormsJS.Type, getListFormsJS.Search, getListFormsJS.OrderBy, getListFormsJS.Status }
            );
        }

        public FormModel GetDetail(string ID)
        {
            return _iCore2Context.Query<FormModel>(
                               @"select F.* from Form F where F.ID = @ID",
                                  new { ID }).FirstOrDefault();
        }

        public string Create(CreateFormJS createFormJS, IDbTransaction iDBTransaction)
        {
            string ID = createFormJS.ID ?? Guid.NewGuid().ToString();

            int excute = _iCore2Context.ExecuteWithTransaction(
                @"insert into Form (ID, [Name], Code, [Description], Personnal, [Status], Form, [Type], CreatedBy)
                values (@ID, @Name, @Code, @Description, @Personnal, @Status, @Form, @Type, @CreatedBy)",
                new
                {
                    ID = ID,
                    Name = createFormJS.Name,
                    Code = createFormJS.Code,
                    Description = createFormJS.Description,
                    Personnal = createFormJS.Personnal,
                    Status = createFormJS.Status,
                    Form = createFormJS.Form,
                    Type = createFormJS.Type,
                    CreatedBy = createFormJS.CreateBy
                }
                , iDBTransaction);

            return excute > 0 ? ID : "";
        }

        public bool Update(CreateFormJS createFormJS, IDbTransaction iDBTransaction)
        {
            return _iCore2Context.ExecuteWithTransaction(@"
                update Form set [Name] = @Name,
				                Code = @Code,
				                [Description] = @Description,
				                Personnal = @Personnal,
				                Form = @Form,
				                [Type] = @Type,
				                [Status] = @Status
		        where ID = @ID",
                new
                {
                    createFormJS.ID,
                    createFormJS.Name,
                    createFormJS.Code,
                    createFormJS.Description,
                    createFormJS.Personnal,
                    createFormJS.Status,
                    createFormJS.Form,
                    createFormJS.Type,
                    createFormJS.CreateBy
                },
                iDBTransaction) > 0;
        }

        public bool DeleteUser(string ID, IDbTransaction iDBTransaction)
        {
            return _iCore2Context.ExecuteWithTransaction(
                               @"delete FormUser where FormID = @ID",
                                              new { ID }, iDBTransaction) > 0;
        }

        public bool Delete(string ID, IDbTransaction iDBTransaction)
        {
            return _iCore2Context.ExecuteWithTransaction(@"update Form set IsDeleted = 1 where ID = @ID", new { ID }, iDBTransaction) > 0;
        }

        public bool PinOrUnpin(string formID, bool isPin, IDbTransaction iDBTransaction)
        {
            int excute = _iCore2Context.ExecuteWithTransaction(
                               @"update Form 
                  set IsPin = @IsPin,
                      PinDate = CASE WHEN @IsPin = 1 THEN GETDATE() ELSE NULL END
                  where ID = @FormID",
                                              new
                                              {
                                                  FormID = formID,
                                                  IsPin = isPin
                                              }
                                                             , iDBTransaction);

            return excute > 0;
        }

        public bool CheckIsUsed(string formID)
        {
            return _iCore2Context.Execute(
                            @"SELECT 
                                CASE 
                                    WHEN FH.ID IS NOT NULL THEN 1 
                                    ELSE 0 
                                END AS IsUsed
                            FROM Form F
                            LEFT JOIN FormHandling FH ON FH.FormID = F.ID
                            WHERE F.ID = @formID",
                new { formID }) > 0;
        }

        public bool UpdateStatus(string formID, int status, IDbTransaction iDBTransaction)
        {
            return _iCore2Context.ExecuteWithTransaction(
                                              @"update Form 
                                                  set [Status] = @Status
                                                  where ID = @FormID",
                           new
                           {
                               FormID = formID,
                               Status = status
                           }
                    , iDBTransaction) > 0;
        }

        public bool UpdateStatusMulti(List<string> formIDs, int status, IDbTransaction iDBTransaction)
        {
            return _iCore2Context.ExecuteWithTransaction(
                               @"UPDATE F
                                  SET F.[Status] = @status
                                  FROM Form F
                                  Where ID in @formIDs",
                                           new { formIDs, status },
                            iDBTransaction) > 0;
        }

        public bool DeleteMulti(List<string> IDs, IDbTransaction iDBTransaction)
        {
            return _iCore2Context.ExecuteWithTransaction(
                               @"delete Form where ID in @IDs",
                                              new { IDs }, iDBTransaction) > 0;
        }

        public FormModel GetDetailByFormHanddingID(string formHanddingID)
        {
            return _iCore2Context.Query<FormModel>(
                                              @"select * from Form where ID = (select top 1 FormID from FormHandling where ID = @formHanddingID)",
                                                                               new { formHanddingID }).FirstOrDefault();
        }
    }
}
