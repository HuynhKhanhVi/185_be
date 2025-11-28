using AIDI.Model.Config;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Roles
{
    [Table("Roles")]
    public partial class Role : CMSEntity
    {
        public string Name { get; set; }
        public string NormalizedName { get; set; }
        public string ConcurrencyStamp { get; set; }
        public int Level { get; set; }
        public bool? IsDeleted { get; set; }
        public bool? IsAdmin { get; set; } = false;
        public bool? CanReceiveTask { get; set; } = false;
        public bool CanAssignTask { get; set; } = false;
        public bool? CanSeeDepartmentTasks { get; set; } = false;
        public bool? IsViceDirector { get; set; } = false;
        public bool IsDirector { get; set; } = false;
        [NotMapped]
        public string RoleName { get; set; }
        [NotMapped]
        public bool IsPOAD { get; set; } = false;
    }
}
