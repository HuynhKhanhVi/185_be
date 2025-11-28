using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AIDI.Model.Databases.Languages
{
    [Table("Languages")]
    public class LanguageModel
    {
        public int Id { get; set; }

        public string Key { get; set; }

        public string VN { get; set; }

        public string EN { get; set; }
    }
}
