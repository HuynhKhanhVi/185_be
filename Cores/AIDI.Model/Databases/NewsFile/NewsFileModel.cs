using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.NewsFile
{
    [Table("NewsFile")]
    public class NewsFileModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string File { get; set; }

        public string FileName { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public string NewsID { get; set; }

        public string Extension { get; set; }

        public double? Size { get; set; }

        public bool? IsDeleted { get; set; }

        public int Type { get; set; }
        public bool IsShare { get; set; } = false;
        public bool IsChange { get; set; }

    }
}
