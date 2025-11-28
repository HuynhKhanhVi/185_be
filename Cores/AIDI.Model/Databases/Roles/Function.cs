
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Roles
{
    [Table("Functions")]
    public partial class Function
    {
        [Key]
        public string ID { get; set; }

        public string Name { get; set; }

        public string URL { get; set; }

        public string ParentID { get; set; }

        public string Icon { get; set; }

        public byte SortOrder { get; set; }

        public byte Status { get; set; }

        public byte IsCompany { get; set; }

        public string UniqueCode { get; set; }
    }
}
