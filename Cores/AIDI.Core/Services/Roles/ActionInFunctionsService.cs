using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using AIDI.Dapper;
using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.Roles;

namespace AIDI.Core.Services.Roles
{
    public interface IActionInFunctionsService : IEntityService<ActionInFunctions>
    {
       
    }

    public class ActionInFunctionsService : EntityService<ActionInFunctions>, IActionInFunctionsService
    {
        public ActionInFunctionsService() { }

        public ActionInFunctionsService(IDbConnection db) : base(db) { }


        private readonly IAIDIContext _coreContext;

        public ActionInFunctionsService(IAIDIContext coreContext)
        {
            _coreContext = coreContext;
        }
    }
}
