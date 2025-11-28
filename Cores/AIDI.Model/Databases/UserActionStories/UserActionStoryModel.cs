using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.UserActionStories
{
    [Table("UserActionStories")]
    public class UserActionStoryModel
    {
        public string ID { get; set; }

        public bool? IsLike { get; set; }

        public bool? IsFollow { get; set; }

        public decimal? Rating { get; set; }

        public string StoryID { get; set; }

        public string UserID { get; set; }

        public DateTime? CreatedDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime? ModifiedDate { get; set; }

        public string ModifiedBy { get; set; }
    }
}
