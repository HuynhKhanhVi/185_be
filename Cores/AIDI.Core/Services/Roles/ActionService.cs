using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.Roles;

namespace AIDI.Core.Services.Roles
{
    public interface IActionService : IEntityService<Actions>
    {
    }
    public class ActionService : EntityService<Actions>, IActionService
    {
        public ActionService() { }
        public ActionService(IDbConnection db) : base(db) { }
    }
}
