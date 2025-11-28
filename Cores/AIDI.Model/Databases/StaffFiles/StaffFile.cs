using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.StaffFiles
{
    [Table("StaffFiles")]
    public class StaffFileModel
    {
        public string ID { get; set; }
        public string StaffID { get; set; }
        public string File { get; set; }
        public string FileName { get; set; }
        public int Type { get; set; }
        public double? Size { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string Extension { get; set; }
        public string IsDeleted { get; set; }
        public int TypeFile { get; set; }
    }

    public class DeleteFiles
    {
        public string StaffID { get; set; }
        public int TypeFile { get; set; }
    }
}
