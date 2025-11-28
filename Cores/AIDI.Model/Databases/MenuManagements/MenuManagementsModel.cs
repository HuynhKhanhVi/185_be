using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.MenuManagements
{
    [Table("MenuManagements")]
    public class MenuManagementsModel
    {
        [Key]
        public string ID { get; set; }
        public string Title { get; set; }
        public string RelationID { get; set; }
        public bool IsActive { get; set; }
        public string Link { get; set; }
        public bool IsDeleted { get; set; }
        public string CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
    }
}
