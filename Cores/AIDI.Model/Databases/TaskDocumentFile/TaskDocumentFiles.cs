using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.TaskDocumentFile
{
    public class TaskDocumentFileModel
    {
        public string ID { get; set; }
        public string File { get; set; }
        public string FileName { get; set; }
        public string TaskID { get; set; }
        public string TaskDocumentID { get; set; }
        public DateTime? CreatedDate { get; set; }
        public double? Size { get; set; }
        public string Extension { get; set; }
        public bool? IsDeleted { get; set; }
        public int? Type { get; set; }
        public int TypeFile { get; set; }
        public string CreatedBy { get; set; }
    }
}
