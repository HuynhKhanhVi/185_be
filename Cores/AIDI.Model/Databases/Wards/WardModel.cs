using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Wards
{
    [Table("Wards")]
    public class WardModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string Name { get; set; }

        public string DistrictID { get; set; }

        public bool? IsDisabled { get; set; }
    }
}
