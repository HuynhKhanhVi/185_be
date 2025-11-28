using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.Roles;

namespace AIDI.Core.Services.Roles
{
    public interface IFunctionService : IEntityService<Function>
    {
    }
    public class FunctionService : EntityService<Function>, IFunctionService
    {
        public FunctionService() { }
        public FunctionService(IDbConnection db) : base(db) { }
    }
}
