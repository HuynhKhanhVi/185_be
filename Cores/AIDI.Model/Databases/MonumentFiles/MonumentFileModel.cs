using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.MonumentFiles
{
    [Table("MonumentFiles")]
    public class MonumentFileModel
    {
        [Key]
        [Required]
        [Column("ID")]
        public string ID { get; set; }

        [Column("FileName")]
        public string FileName { get; set; }

        [Column("Link")]
        public string Link { get; set; }

        [Column("Type")]
        public int? Type { get; set; }

        [Column("Size")]
        public double? Size { get; set; }

        [Column("Mode")]
        public int? Mode { get; set; }

        [Column("MonumentID")]
        public string MonumentID { get; set; }

        [Required]
        [Column("CreatedDate")]
        public DateTime CreatedDate { get; set; }

        [Required]
        [Column("CreatedBy")]
        public string CreatedBy { get; set; }

        [Column("Extension")]
        public string Extension { get; set; }
    }
}
