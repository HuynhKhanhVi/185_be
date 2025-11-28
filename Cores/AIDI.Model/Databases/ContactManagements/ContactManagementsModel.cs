using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.ContactManagements
{
    [Table("ContactManagements")]
    public class ContactManagementsModel
    {
        [Key]
        public string ID { get; set; }
        public string Message { get; set; }
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }
        public int Status { get; set; }
        public string Mail { get; set; }
        public string MessageForHandling { get; set; }
        public string HandlingBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string UpdatedBy { get; set; }

        [NotMapped]
        public string FullName { get; set; }
    }
}
