using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.AssetFiles
{
    [Table("AssetFiles")]
    public class AssetFileModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string File { get; set; }

        public string FileName { get; set; }

        public string AssetID { get; set; }

        public string Extension { get; set; }

        public double? Size { get; set; }
    }
}
