using AIDI.Dapper.Interfaces;
using AIDI.Define;
using AIDI.Model.Databases.ContactManagements;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AIDI.Core.Services.Websites
{
    public interface IContactManagementsService
    {
        Tuple<List<ContactManagementsModel>, int> GetList(
            int page = 1,
            int pageSize = 20,
            string searchKey = "",
            string fromDate = null,
            string toDate = null,
            string[] statusList = null,
            int sortType = 3
        );

        bool DeleteMultiple(List<string> contactIds);

        ContactManagementsModel GetById(string id);

        bool ChangeStatusSuccess(string id, string reason, string userId);

        bool ChangeStatusSpam(string id, string userId);
    }
    public class ContactManagementsService : IContactManagementsService
    {
        private readonly ICore2Context _iCore2Context;
        public ContactManagementsService(
            ICore2Context iCore2Context
        )
        {
            _iCore2Context = iCore2Context;
        }

        public Tuple<List<ContactManagementsModel>, int> GetList(int page = 1, int pageSize = 20, string searchKey = "", string fromDate = null, string toDate = null, string[] statusList = null, int sortType = 3)
        {
            DateTime? from = null;
            if (!string.IsNullOrEmpty(fromDate))
            {
                from = DateTime.Parse(fromDate);
            }

            DateTime? to = null;
            if (!string.IsNullOrEmpty(toDate))
            {
                to = DateTime.Parse(toDate);
            }

            string statusCsv = statusList != null && statusList.Length > 0
            ? string.Join(",", statusList)
            : null;

                    int total = _iCore2Context.Query<int>(
                        @"
                            DECLARE @Result INT;
                            EXEC SP_GetContactManagementsCount 
                                @SearchKey, 
                                @StatusCsv, 
                                @FromTime, 
                                @ToTime, 
                                @Result OUTPUT;
                            SELECT @Result;
                        ",
                        new
                        {
                            SearchKey = searchKey,
                            StatusCsv = statusCsv,
                            FromTime = from,
                            ToTime = to
                        }
                    ).FirstOrDefault();

                    List<ContactManagementsModel> list = _iCore2Context.Query<ContactManagementsModel>(
                        @"
                            EXEC SP_GetContactManagements 
                                @SearchKey, 
                                @StatusCsv, 
                                @FromTime, 
                                @ToTime, 
                                @SortType, 
                                @Page, 
                                @PageSize;
                        ",
                        new
                        {
                            SearchKey = searchKey,
                            StatusCsv = statusCsv,
                            FromTime = from,
                            ToTime = to,
                            SortType = sortType,
                            Page = page,
                            PageSize = pageSize
                        }
                    ).ToList();


            return new Tuple<List<ContactManagementsModel>, int>(list, total);
        }

        //public bool DeleteMultiple(List<string> contactIds)
        //{
        //    var idsStr = string.Join(", ", contactIds.Select(id => $"'{id}'"));
        //    int exec = _iCore2Context.Execute($@"
        //        UPDATE ContactManagements
        //            SET IsDeleted = 1
        //            WHERE ID IN ({idsStr});

        //    ");
        //    return exec > 0;
        //}

        public bool DeleteMultiple(List<string> contactIds)
        {
            string sql = @"
                UPDATE ContactManagements
                SET IsDeleted = 1
                WHERE ID IN @Ids;
            ";

            int exec = _iCore2Context.Execute(sql, new
            {
                Ids = contactIds
            });

            return exec > 0;
        }


        public ContactManagementsModel GetById(string id)
        {
            ContactManagementsModel data = _iCore2Context.Query<ContactManagementsModel>($@"
                SELECT c.*, u.FullName 
                FROM ContactManagements c
                LEFT JOIN Users u ON c.HandlingBy = u.ID AND ISNULL(u.IsDeleted, 0) = 0 
                WHERE c.ID = @ID
            ", new { ID = id }).FirstOrDefault();

            return data;
        }

        public bool ChangeStatusSuccess(string id, string reason, string userId)
        {
            int exec = _iCore2Context.Execute($@"
                UPDATE ContactManagements 
                SET 
                    Status = @Status, 
                    MessageForHandling = @Reason,
                    HandlingBy = @HandlingBy,
                    UpdatedDate = GETDATE(),
                    UpdatedBy = @HandlingBy
                WHERE ID = @ID",
                    new
                    {
                        Status = WebsiteManagementsConstants.Status.Success,
                        Reason = reason,
                        ID = id,
                        HandlingBy = userId
                    });

            return exec > 0;
        }

        public bool ChangeStatusSpam(string id, string userId)
        {
            int exec = _iCore2Context.Execute($@"
                UPDATE ContactManagements 
                SET 
                    Status = @Status,
                    UpdatedDate = GETDATE(),
                    UpdatedBy = @UserId
                WHERE ID = @ID
            ", new { Status = WebsiteManagementsConstants.Status.Spam, ID = id, UserId = userId });

            return exec > 0;
        }
    }
}