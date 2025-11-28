
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace AIDI.Model.Config
{
    public class CMSEntity
    {
        public CMSEntity()
        {
            ID = Guid.NewGuid().ToString();
        }

        [Key]
        [Required]
        public string ID { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedDate { get; set; }
        public string ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
    }
}
