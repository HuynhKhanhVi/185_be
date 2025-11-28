using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.EmailFiles
{
    [Table("EmailFiles")]
    public class EmailFilesModel
    {
        [Key]
        [Required]
        public string Id { get; set; }
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public string EmailId { get; set; }
        public string Extension { get; set; }
        public decimal? fileSize { get; set; }
        public DateTime CreatedDate { get; set; }

    }
}
