using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.FileShares
{
    [Table("FileShares")]
    public class FileShareModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string FileID { get; set; }

        public string FolderID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }
    }
}
