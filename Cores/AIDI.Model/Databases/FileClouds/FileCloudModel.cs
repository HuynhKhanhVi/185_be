using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.FileClouds
{
    [Table("FileClouds")]
    public class FileCloudModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Url { get; set; }

        public long MaxSizeDisk { get; set; }

        public long CurrentSizeOnDisk { get; set; }

        public int? Status { get; set; }

        public bool? IsDeleted { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }
    }
}
