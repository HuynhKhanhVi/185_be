using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.FileData
{
    [Table("FileDatas")]
    public class FileDataModel
    {
        [Key]
        [Required]
        public string ID
        {
            get; set;
        }
        public string File
        {
            get; set;
        }

        public string File2
        {
            get; set;
        }

        public string FileName
        {
            get; set;
        }

        public bool? IsDeleted
        {
            get; set;
        }
        public string Extension
        {
            get; set;
        }
        public double? Size
        {
            get; set;
        }
        public string FileID { get; set; }
    }
}
