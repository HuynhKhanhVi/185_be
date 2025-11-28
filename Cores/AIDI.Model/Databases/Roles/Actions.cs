
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Roles
{
    [Table("Actions")]
    public partial class Actions
    {
        [Key]
        public string ID { get; set; }

        public string Name { get; set; }

        public byte SortOrder { get; set; }

        public string UniqueCode { get; set; }
    }
}
