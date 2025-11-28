using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.UrgencyLevel
{
    [Table("UrgencyLevel")]
    public class UrgencyLevelModel
    {
        [Key]
        [Required]
        public Guid ID { get; set; }

        public string UrgencyName { get; set; }

        public bool? IsDeleted { get; set; }
    }
}
