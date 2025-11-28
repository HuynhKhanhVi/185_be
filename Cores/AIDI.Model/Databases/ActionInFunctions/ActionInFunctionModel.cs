using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.ActionInFunctions
{
    [Table("ActionInFunctions")]
    public class ActionInFunctionModel
    {
        [Key]
        [Required]
        public string ID { get; set; }

        public string FunctionID { get; set; }

        public string ActionID { get; set; }
    }
}
