using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Documents
{
    [Table("DispatchList")]
    public class DispatchList
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string DispatchName { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
