using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.WebSitePages
{
    [Table("WebSitePages")]
    public class WebSitePagesModel
    {
        [Key]
        [Required]
        public string ID { get; set; }
        public string TitlePage { get; set; }
        public bool? IsDeleted { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string Key { get; set; }
    }
}
