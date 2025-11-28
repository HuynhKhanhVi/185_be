using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.MonumentSections
{
    [Table("MonumentSections")]
    public class MonumentSectionModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public int? Type { get; set; }

        public string Content { get; set; }

        public string FileLink { get; set; }

        public string FileExtension { get; set; }

        public string FileName { get; set; }

        public double? FileSize { get; set; }

        public string MonumentID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }

        public DateTime DeletedDate { get; set; }

        public string DeletedBy { get; set; }

        public bool? IsDeleted { get; set; }

        public int? FileType { get; set; }

        public int? Order { get; set; }
    }
}
