using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Artifacts
{
    [Table("Artifacts")]
    public class ArtifactModel
    {
        [Key]
        public string ID { get; set; }

        public string Name { get; set; }

        public string Image { get; set; }

        public bool? Status { get; set; }

        public bool? IsDeleted { get; set; }

        public string ObjectID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }
    }
}
