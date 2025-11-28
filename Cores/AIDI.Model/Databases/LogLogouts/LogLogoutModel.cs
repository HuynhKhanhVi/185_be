using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.LogLogouts
{
    [Table("LOGLOGOUTS")]
    public partial class LogLogoutModel
    {
        [Key]
        [Required]
        public int ID { get; set; }

        public string USERID { get; set; }

        public string IP { get; set; }

        public string DEVICEID { get; set; }

        public string DEVICENAME { get; set; }

        public string OS { get; set; }

        public string BUILDID { get; set; }

        public string SYSTEMVERSION { get; set; }

        public string VERSION { get; set; }

        public DateTime? CREATEDDATE { get; set; }

        public string CREATEDBY { get; set; }
    }
}
