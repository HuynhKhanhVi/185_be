using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.CategoryPlanTrips
{
    [Table("CategoryPlanTrips")]
    public class CategoryPlanTripModel
    {
        [Key]
        public string ID { get; set; }

        public string Title { get; set; }

        public string Image { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }

    }
}
