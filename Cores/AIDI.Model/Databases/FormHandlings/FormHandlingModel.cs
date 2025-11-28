using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.FormHandlings
{
    [Table("FormHandling")]
    public class FormHandlingModel
    {
        public string ID { get; set; }
        public string Code { get; set; }
        public string FormID { get; set; }
        public string DepartmentID { get; set; }
        public string UserID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Status { get; set; }
        public string ConfirmBy { get; set; }
        public DateTime? ConfirmDate { get; set; }
        [NotMapped]
        public string FormName { get; set; }
        [NotMapped]
        public int FormType { get; set; }
        [NotMapped]
        public string FullName { get; set; }
        public string Form { get; set; }
        public string RoleName { get; set; }
        public string Avatar { get; set; }
    }
}
