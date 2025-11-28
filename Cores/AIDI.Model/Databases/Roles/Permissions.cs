
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Roles
{
    [Table("Permissions")]
    public partial class Permissions
    {
        public Permissions()
        {
            ID = Guid.NewGuid().ToString();
        }
        [Key]
        [Required]
        public string ID { get; set; }

        public string RoleID { get; set; }

        public string FunctionID { get; set; }

        //[NotMapped]
        //public string Function { get; set; }

        public bool? IsView { get; set; }

        public bool? IsAdd { get; set; }

        public bool? IsEdit { get; set; }

        public bool? IsDelete { get; set; }

        public bool? IsConfirm { get; set; }

        public bool? IsVerify { get; set; }

        [NotMapped]
        public string Name { get; set; }
        [NotMapped]
        public string URL { get; set; }
        [NotMapped]
        public byte SortOrder { get; set; }
        [NotMapped]
        public byte Status { get; set; }

    }
}
