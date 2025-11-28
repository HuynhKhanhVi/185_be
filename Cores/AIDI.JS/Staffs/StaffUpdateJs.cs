using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.JS.Staffs
{
    public class StaffUpdateJs
    {
        public string ID { get; set; }

        public string UserName { get; set; }

        public string Password { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }

        public string ProvinceID { get; set; }

        public string DistrictID { get; set; }

        public string WardID { get; set; }

        public string Address { get; set; }

        public string Positions { get; set; }

        public int? Status { get; set; }

        public IFormFile Avatar { get; set; }

        public IFormFile Sign { get; set; }

        public IFormFile Stamp { get; set; }
    }
}
