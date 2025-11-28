using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.MonumentHistories
{
    [Table("MonumentHistories")]
    public class MonumentHistoryModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string ConfirmedBy { get; set; }

        public DateTime? ConfirmedDate { get; set; }

        public DateTime? RequestedDate { get; set; }

        public string RequestedBy { get; set; }

        public string MonumentID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public int? Status { get; set; }

        public int? Level { get; set; }

        public string Reason { get; set; }
    }
}
