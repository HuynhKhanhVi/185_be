using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Stories
{
    [Table("Stories")]
    public class StoryModel
    {
        [Key]
        public string ID { get; set; }

        public string Title { get; set; }

        public int? TotalChapter { get; set; }

        public string Introduce { get; set; }

        public string Thumbnail { get; set; }

        public bool? IsHot { get; set; }

        public int? TotalView { get; set; }

        public string CategoryID { get; set; }

        public bool? IsDeleted { get; set; }

        public int? Status { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }
    }
}
