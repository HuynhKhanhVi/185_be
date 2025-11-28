using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.BusinessHours
{
    [Table("BusinessHours")]
    public class BusinessHourModel
    {
        [Key]
        public string ID { get; set; }

        public int? Day { get; set; }

        public string StartTime { get; set; }

        public string EndTime { get; set; }

        public bool? IsOff { get; set; }

        public string Note { get; set; }

        public string ObjectID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }
    }
}
