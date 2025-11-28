
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDI.Model.Databases.Roles
{
    [Table("ActionInFunctions")]
    public partial class ActionInFunctions
    {
        [Key]
        public string ID { get; set; }

        public string FunctionID { get; set; }

        public string ActionID { get; set; }
    }
}
