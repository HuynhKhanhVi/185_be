using AIDI.Core.Caches;
using AIDI.Dapper.Interfaces;
using AIDI.Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using AIDI.Model.Databases.Staffs;
using Dapper;
using AIDI.ViewModel.Staffs;
using AIDI.Helpers;
using AIDI.Model.Databases.SettingSendEmails;

namespace AIDI.Core.Services.SettingSendEmails
{
    public interface ISettingSendEmailService : IEntityService<SettingSendEmailModel>
    {
        public SettingSendEmailModel Get();
    }

    public class SettingSendEmailService : EntityService<SettingSendEmailModel>, ISettingSendEmailService
    {
        private readonly ICacheService _iCacheService;

        public SettingSendEmailService() { }

        public SettingSendEmailService(IDbConnection db) : base(db) { }

        public SettingSendEmailService(ICacheService iCacheService)
        {
            _iCacheService = iCacheService;
        }

        public SettingSendEmailModel Get()
        {
            SettingSendEmailModel settingSendEmail = _connection.Query<SettingSendEmailModel>("SELECT TOP 1 * FROM SettingSendEmails").FirstOrDefault();

            return settingSendEmail;
        }
    }
}
