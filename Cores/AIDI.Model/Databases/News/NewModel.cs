using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.News
{
    [Table("News")]
    public class NewModel
    {
        [Key]
        public string ID { get; set; }
        public string Title { get; set; }
        public string WebsitePageId { get; set; }
        public DateTime? PublicationTime { get; set; }
        public string Location { get; set; }
        public string Content { get; set; }
        public int Status { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public string CreatedBy { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public string WebsiteName { get; set; }
        public string Files { get; set; }
    }
}
