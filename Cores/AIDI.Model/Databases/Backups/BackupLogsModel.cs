using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Backups
{
    [Table("BackupLogs")]
    public class BackupLogsModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string? Title { get; set; }

        public int? BackupType { get; set; }

        public decimal? Size { get; set; }

        public int? PathType { get; set; }

        public string? Path { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public string? CreatedBy { get; set; }

        public string DatabaseName { get; set; }

        public string Server { get; set; }


        [NotMapped]
        public string RestoreID { get; set; }

        [NotMapped]
        public string ActionType { get; set; }

        [NotMapped]
        public string Reasons { get; set; }

        [NotMapped]
        public string FullName { get; set; }

    }
}
