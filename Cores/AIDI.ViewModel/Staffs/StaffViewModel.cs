using AIDI.Model.Databases.Staffs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.ViewModel.Staffs
{
    public class StaffViewModel : StaffModel
    {
        public string UserName { get; set; }

        public string FullName { get; set; }

        public int? Status { get; set; }

        public string JobName { get; set; }

        public string ProvinceName { get; set; }

        public string DistrictName { get; set; }

        public string WardName { get; set; }

        public string DepartmentID { get; set; }

        public dynamic StaffFiles { get; set; }

        public string RoleName { get; set; }
    }
}
