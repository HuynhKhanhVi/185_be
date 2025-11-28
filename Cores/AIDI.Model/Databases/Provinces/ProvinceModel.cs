using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Provinces
{
    [Table("Provinces")]
    public class ProvinceModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Name { get; set; }

        public bool? IsDisabled { get; set; }
    }
}
