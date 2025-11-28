using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.LogActions
{
    [Table("LogActions")]
    public class LogActionModel
    {
        [Key]
        [Required]
        public int ID { get; set; }

        public string Type { get; set; }

        public string Content { get; set; }

        public string UserID { get; set; }

        public string DeviceID { get; set; }

        public string DeviceName { get; set; }

        public string SystemOS { get; set; }

        public string BuildID { get; set; }

        public string SystemVersion { get; set; }

        public string AppVersion { get; set; }

        public string IP { get; set; }

        public DateTime? CreatedDate { get; set; }

        public bool Status { get; set; } = true;
    }
}
