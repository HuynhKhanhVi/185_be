using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Banners
{
    [Table("Banners")]
    public class BannerModel
    {
        [Key]
        public string ID { get; set; }

        public bool? IsShow { get; set; }

        public bool? IsDeleted { get; set; }

        public string Thumbnail { get; set; }

        public int? Order { get; set; }

        public string StoryID { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }
    }
}
