using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Tasks
{
    public class UserTaskJS
    {
        public string DepartmentID { get; set; }

        public string UserID { get; set; }

        public string TaskWorkID { get; set; }

        public int Status { get; set; }

        public bool Type { get; set; }
        public bool FromDepartment { get; set; }
    }

    public class UserCheckTaskJS
    {
        public string DepartmentID { get; set; }

        public string UserID { get; set; }

        public bool IsForDepartment { get; set; } = false;

    }

    public class Obj_UserRoleDepartmentID
    {
        public string DepartmentID { get; set; }
        public int UserRole { get; set; }
    }
}
