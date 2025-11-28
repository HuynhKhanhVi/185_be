using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Logs
{
    [Table("Logs")]
    public class LogModel
    {
        [Key]
        [Required]
        public int Id { get; set; }

        public string UserName { get; set; }

        public DateTime? LogTime { get; set; }

        public string Actions { get; set; }

        public string CustomerID { get; set; }

        public string UserID { get; set; }
    }
}
