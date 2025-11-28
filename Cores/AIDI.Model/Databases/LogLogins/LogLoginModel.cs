using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.LogModels
{
    [Table("LogLogins")]
    public partial class LogLoginModel
    {
        [Key]
        [Required]
        public int ID { get; set; }

        public string UserID { get; set; }

        public string IP { get; set; }

        public string DeviceID { get; set; }

        public string DeviceName { get; set; }

        public string SystemOS { get; set; }

        public string BuildID { get; set; }

        public string SystemVersion { get; set; }

        public string AppVersion { get; set; }

        public DateTime? LoginDate { get; set; }
    }
}
