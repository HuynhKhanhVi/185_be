using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.BorrowAssetHistories
{
    [Table("BorrowAssetHistories")]
    public class BorrowAssetHistoryModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public DateTime? RequestedDate { get; set; }

        public string ReasonRefusePay { get; set; }

        public DateTime? RefusePayDate { get; set; }

        public string RefuseBy { get; set; }

        public string BorrowID { get; set; }
    }
}
