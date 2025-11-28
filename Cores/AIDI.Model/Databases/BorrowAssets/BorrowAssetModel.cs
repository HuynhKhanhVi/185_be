using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.BorrowAssets
{
    [Table("BorrowAssets")]
    public class BorrowAssetModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public int? Status { get; set; }

        public DateTime? FromBorrowTime { get; set; }

        public DateTime? ToBorrowTime { get; set; }

        public string BorrowID { get; set; }

        public string AssetID { get; set; }

        public DateTime? ConfirmedBorrowDate { get; set; }

        public string ConfirmedBorrowBy { get; set; }

        public DateTime? ConfirmedPayDate { get; set; }

        public string ConfirmedPayBy { get; set; }

        [NotMapped]
        public string AssetName { get; set; }

        public string RefuseBorrowBy { get; set; }

        public DateTime? RefuseBorrowDate { get; set; }

        public DateTime? PayRequestDate { get; set; }
   }
}
