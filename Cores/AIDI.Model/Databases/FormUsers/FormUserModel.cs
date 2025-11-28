using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.FormUsers
{
    [Table("FormUser")]
    public class FormUserModel
    {
        public string ID { get; set; }
        public string FormID { get; set; }
        public string UserID { get; set; }
        public string DepartmentID { get; set; }
    }
}
