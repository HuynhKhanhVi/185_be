using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Packages
{
    [Table("Packages")]
    public class PackageModel
    {
        [Key]
        public string ID { get; set; }

        public string Title { get; set; }

        public decimal Price { get; set; }

        public int TimeType { get;set; }

        public int Time { get; set; }

        public bool? IsDeleted { get; set; }

        public int? Status { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }
    }
}
