using AIDI.Core.Caches;
using AIDI.Core.Services.Monuments;
using AIDI.Core.Utils;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Config;
using AIDI.Model.Databases.Monuments;
using AIDI.Model.Databases.ShareLinks;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.ShareLinks
{
    public interface IShareLinkService : IEntityService<ShareLinkModel>
    {
        ShareLinkModel GetByRefID(string idrefId);

        string Create(ShareLinkModel shareLinkModel, IDbTransaction iDBTransaction);

        string GenerateToken(string refId);

        bool Update(ShareLinkModel shareLinkModel, IDbTransaction iDBTransaction);

        bool ChangeStatus(ShareLinkModel shareLinkModel, IDbTransaction iDBTransaction);
    }

    public class ShareLinkService : EntityService<ShareLinkModel>, IShareLinkService
    {
        private readonly ICacheService _iCacheService;
        private readonly ICore2Context _iCore2Context;
        private readonly IAppSettings _iAppSetting;

        public ShareLinkService(ICore2Context iCore2Context, ICacheService iCacheService, IAppSettings iAppSetting)
        {
            _iCore2Context = iCore2Context;
            _iCacheService = iCacheService;
            _iAppSetting = iAppSetting;
        }

        public bool ChangeStatus(ShareLinkModel shareLinkModel, IDbTransaction iDBTransaction)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE ShareLinks SET [Status] = @Status, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE RefID = @RefID", new
            {
                Status = shareLinkModel.Status,
                RefID = shareLinkModel.RefID,
                ModifiedDate = shareLinkModel.ModifiedDate,
                ModifiedBy = shareLinkModel.ModifiedBy
            }, iDBTransaction);

            return execute > 0;
        }

        public string Create(ShareLinkModel shareLinkModel, IDbTransaction iDBTransaction)
        {
            string id = string.IsNullOrEmpty(shareLinkModel.ID) ? Guid.NewGuid().ToString() : shareLinkModel.ID;

            int execute = _iCore2Context.ExecuteWithTransaction("INSERT INTO ShareLinks (ID, Password, [Token], RefID, UserID, CreatedDate, CreatedBy, [Status], [Type]) VALUES (@ID, @Password, @Token, @RefID, @UserID, @CreatedDate, @CreatedBy, @Status, @Type)", new
            {
                ID = shareLinkModel.ID,
                Password = shareLinkModel.Password,
                Token = shareLinkModel.Token,
                RefID = shareLinkModel.RefID,
                UserID = shareLinkModel.UserID,
                CreatedDate = shareLinkModel.CreatedDate,
                CreatedBy = shareLinkModel.CreatedBy,
                Status = shareLinkModel.Status,
                Type = shareLinkModel.Type
            }, iDBTransaction);

            if (execute <= 0)
            {
                return "";
            }

            return id;
        }

        public string GenerateToken(string refId)
        {
            string token = CryptUtil.EncryptAES2(refId, _iAppSetting.SecretKeyAES2);

            return token;
        }

        public ShareLinkModel GetByRefID(string refId)
        {
            ShareLinkModel shareLinkModel = _iCore2Context.Query<ShareLinkModel>("SELECT * FROM ShareLinks WHERE RefID = @RefID AND ISNULL(IsDeleted, 0) = 0", new
            {
                RefID = refId
            }).FirstOrDefault();

            return shareLinkModel;
        }

        public bool Update(ShareLinkModel shareLinkModel, IDbTransaction iDBTransaction)
        {
            int execute = _iCore2Context.ExecuteWithTransaction("UPDATE ShareLinks SET [Password] = @Password, ModifiedDate = @ModifiedDate, ModifiedBy = @ModifiedBy WHERE RefID = @RefID", new
            {
                Password = shareLinkModel.Password,
                RefID = shareLinkModel.RefID,
                ModifiedDate = shareLinkModel.ModifiedDate,
                ModifiedBy = shareLinkModel.ModifiedBy
            }, iDBTransaction);

            return execute > 0;
        }
    }
}
