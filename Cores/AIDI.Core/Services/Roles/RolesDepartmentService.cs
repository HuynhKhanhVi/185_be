using AIDI.Dapper.Interfaces;
using AIDI.Model.Databases.RolesDepartments;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Core.Services.Roles
{
    public interface IRolesDepartmentService
    {
        bool Create(List<RolesDepartments> roleConcurrentlies, IDbTransaction iDBTransaction = null);

    }
    public class RolesDepartmentService : IRolesDepartmentService
    {
        private readonly ICore2Context _iCore2Context;
        public RolesDepartmentService(ICore2Context iCore2Context)
        {
            _iCore2Context = iCore2Context;
        }

        public bool Create(List<RolesDepartments> roleConcurrentlies, IDbTransaction iDBTransaction = null)
        {
            int count = 0;

            for (int i = 0; i < roleConcurrentlies.Count; i++)
            {
                if (!string.IsNullOrEmpty(_iCore2Context.Insert<RolesDepartments>(roleConcurrentlies[i])))
                {
                    count++;
                }
            }

            return count == roleConcurrentlies.Count ? true : false;
        }
    }
}
