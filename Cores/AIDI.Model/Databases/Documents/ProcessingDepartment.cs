using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Documents
{
    [Table("ProcessingDepartment")]
    public class ProcessingDepartment
    {
        [Key]
        [Required]
        public string ID { get; set; }

        //public string InternalDocumentsID { get; set; }

        public string DepartmentsID { get; set; }
        public string Classification { get; set; }

    }
}
