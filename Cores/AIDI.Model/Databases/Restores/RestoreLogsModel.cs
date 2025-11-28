using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Restores
{
    [Table("RestoreLogs")]
    public class RestoreLogsModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string? Title { get; set; }

        public string? Path { get; set; }

        public string? DatabaseName { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string? CreatedBy { get; set; }

        public string? Server { get; set; }

        public int? PathType { get; set; }

        public string? Reasons { get; set; }

        public string? BackupID { get; set; }
    }
}
